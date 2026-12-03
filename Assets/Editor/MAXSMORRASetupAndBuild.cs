#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.Build;
public static class MAXSMORRASetupAndBuild
{
    static readonly string[] RequiredScenes =
    {
        "Assets/Scenes/00_Introduction.unity",
        "Assets/Scenes/01_MainMenu.unity",
        "Assets/Scenes/02_DungeonBuilder.unity"
    };

    [MenuItem("MAXSMORRA/Preparar projeto e gerar APK Quest")]
    public static void PrepareAndBuildFromEditor()
    {
        try
        {
            PrepareProject();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                EditorUtility.DisplayDialog("MAXSMORRA",
                    "A plataforma Android foi selecionada. Aguarde a troca terminar e execute novamente: MAXSMORRA > Preparar projeto e gerar APK Quest.",
                    "OK");
                return;
            }

            BuildReport report = BuildAndroid();
            EditorUtility.DisplayDialog("MAXSMORRA",
                report.summary.result == BuildResult.Succeeded
                    ? "APK criado em Builds/Android/MAXSMORRA.apk"
                    : "Build falhou. Consulte Builds/Android/MAXSMORRA_Build.log ou o Console.",
                "OK");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("MAXSMORRA - Erro", exception.Message, "OK");
        }
    }

    // Executado pelo arquivo GERAR_APK_2_CLIQUES.bat.
    public static void BuildAndroidBatch()
    {
        int exitCode = 1;
        try
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Unity nao iniciou na plataforma Android. Confira o comando -buildTarget Android.");

            PrepareProject();
            BuildReport report = BuildAndroid();
            exitCode = report.summary.result == BuildResult.Succeeded ? 0 : 1;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    static void PrepareProject()
    {
        // Import/organize extracted KayKit models into Resources so runtime menus can load them.
        KayKitAssetOrganizer.OrganizeForBatch();

        bool missingScene = false;
        foreach (string scenePath in RequiredScenes)
            if (!File.Exists(scenePath))
                missingScene = true;

        bool missingXRCamera =
            !SceneContainsCamera(RequiredScenes[1]) ||
            !SceneContainsCamera(RequiredScenes[2]);

        if (missingScene || missingXRCamera)
        {
            Debug.LogWarning("MAXSMORRA: cenas ausentes ou sem camera XR. Preparando novamente a partir da BasicScene; as cenas anteriores serao copiadas para BackupBeforeXRBuild.");
            MAXSMORRAInstaller.InstallForBatch(missingXRCamera);
        }

        foreach (string scenePath in RequiredScenes)
            if (!File.Exists(scenePath))
                throw new FileNotFoundException("A cena obrigatoria continua ausente depois da instalacao automatica: " + scenePath);

        PrepareIntroductionScene();
        PrepareMenuScene();
        PrepareGameScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(RequiredScenes[0], true),
            new EditorBuildSettingsScene(RequiredScenes[1], true),
            new EditorBuildSettingsScene(RequiredScenes[2], true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MAXSMORRA: cenas de Introducao, Menu e Dungeon Builder preparadas.");
    }

    static bool SceneContainsCamera(string scenePath)
    {
        if (!File.Exists(scenePath))
            return false;

        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.GetComponentInChildren<Camera>(true) != null)
                return true;

        return false;
    }

    static void PrepareIntroductionScene()
    {
        Scene scene = EditorSceneManager.OpenScene(RequiredScenes[0], OpenSceneMode.Single);
        RemoveTemplateDemoRoots(scene);

        Camera camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
        if (camera == null)
            throw new InvalidOperationException("A cena de introducao nao tem Camera XR.");

        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Canvas canvas in root.GetComponentsInChildren<Canvas>(true))
                if (canvas.name == "IntroductionCanvas")
                    canvas.worldCamera = camera;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void PrepareMenuScene()
    {
        Scene scene = EditorSceneManager.OpenScene(RequiredScenes[1], OpenSceneMode.Single);
        RemoveTemplateDemoRoots(scene);
        Canvas canvas = null;

        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Canvas candidate in root.GetComponentsInChildren<Canvas>(true))
                if (candidate.name == "MAXSMORRACanvas")
                    canvas = candidate;

        if (canvas == null)
            throw new InvalidOperationException("MAXSMORRACanvas nao encontrado. Execute primeiro MAXSMORRA > INSTALAR PROJETO AUTOMATICAMENTE.");

        Camera camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
        if (camera == null)
            throw new InvalidOperationException("A cena do menu nao tem Camera. Preserve a camera/XR Origin do VR Template.");

        if (camera.CompareTag("MainCamera") == false)
            camera.tag = "MainCamera";

        canvas.worldCamera = camera;
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        if (canvas.GetComponent<MAXSMORRAVRMenuPointer>() == null)
            canvas.gameObject.AddComponent<MAXSMORRAVRMenuPointer>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void PrepareGameScene()
    {
        Scene scene = EditorSceneManager.OpenScene(RequiredScenes[2], OpenSceneMode.Single);
        RemoveTemplateDemoRoots(scene);
        EnsureDungeonFloor();

        Camera camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
        if (camera == null)
            throw new InvalidOperationException("A cena 02_DungeonBuilder nao tem camera. Mantenha o XR Origin/Camera do VR Template.");

        if (!camera.CompareTag("MainCamera"))
            camera.tag = "MainCamera";

        DungeonBuilderManager manager = UnityEngine.Object.FindAnyObjectByType<DungeonBuilderManager>();
        if (manager == null)
        {
            GameObject runtime = new GameObject("MAXSMORRA_DungeonRuntime");
            manager = runtime.AddComponent<DungeonBuilderManager>();
            Debug.Log("MAXSMORRA: DungeonBuilderManager adicionado a cena.");
        }

        // Garante uma plataforma física no ponto inicial do XR Origin.
        if (manager.GetComponent<MAXSMORRASafetyFloor>() == null)
            manager.gameObject.AddComponent<MAXSMORRASafetyFloor>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // Remove apenas as raizes conhecidas do ambiente/tutorial do SampleScene.
    // XR Origin, EventSystem, locomocao, luzes e Teleport Area sao preservados.
    static void RemoveTemplateDemoRoots(Scene scene)
    {
        HashSet<string> demoRoots = new HashSet<string>
        {
            "Environment", "CoachingCardRoot", "Interactables", "UI", "Grid",
            "Card 1", "Card 2", "Card 3", "Card 4", "Card 5", "Card 6", "Card 7",
            "PanelOutline", "Button Front", "Button Back", "Text Poke Button Special"
        };

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (demoRoots.Contains(root.name))
            {
                Debug.Log("MAXSMORRA: removendo objeto de demonstracao da cena: " + root.name);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }
    }

    static void EnsureDungeonFloor()
    {
        if (GameObject.Find("MAXSMORRA_DungeonFloor") != null)
            return;

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "MAXSMORRA_DungeonFloor";
        floor.transform.position = new Vector3(0f, -0.025f, 0f);
        floor.transform.localScale = new Vector3(10f, 1f, 10f);

        Renderer renderer = floor.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial.color = new Color(0.12f, 0.13f, 0.16f, 1f);

        Debug.Log("MAXSMORRA: piso-base de 100 x 100 metros criado para o Dungeon Builder.");
    }

    static BuildReport BuildAndroid()
    {
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        // Keep the project's configured Android minimum SDK (currently API 34).
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.companyName = "JMAX LTDA";
        PlayerSettings.productName = "MAXSMORRA";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.jmaxltda.maxsmorra");

        Directory.CreateDirectory("Builds/Android");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = RequiredScenes,
            locationPathName = "Builds/Android/MAXSMORRA.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("MAXSMORRA: iniciando build Android ARM64/IL2CPP...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("MAXSMORRA build: " + report.summary.result +
            " | erros: " + report.summary.totalErrors +
            " | avisos: " + report.summary.totalWarnings +
            " | arquivo: Builds/Android/MAXSMORRA.apk");
        return report;
    }
}
#endif