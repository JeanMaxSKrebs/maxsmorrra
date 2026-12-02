
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class MAXSMORRAInstaller : EditorWindow
{
    [MenuItem("MAXSMORRA/INSTALAR PROJETO AUTOMATICAMENTE")]
    public static void Install()
    {
        CreateFolders();
        CreateRuntimeScript();

        AssetDatabase.Refresh();

        if (System.Type.GetType("MAXSMORRAFlow, Assembly-CSharp") == null)
        {
            EditorUtility.DisplayDialog(
                "MAXSMORRA",
                "Os scripts foram criados! Aguarde o Unity terminar de compilar e execute novamente:\n\nMAXSMORRA > INSTALAR PROJETO AUTOMATICAMENTE",
                "OK"
            );
            return;
        }

        BuildScenes();
    }

    // Installs generated scenes without modal dialogs so CI/batch APK builds can bootstrap a fresh checkout.
    public static void InstallForBatch(bool forceRebuild = false)
    {
        CreateFolders();
        CreateRuntimeScript();
        AssetDatabase.Refresh();

        if (System.Type.GetType("MAXSMORRAFlow, Assembly-CSharp") == null)
            throw new System.InvalidOperationException(
                "MAXSMORRAFlow ainda nao foi compilado. Abra o projeto no Unity uma vez, aguarde a compilacao e tente novamente."
            );

        // BasicScene is the project's actual VR template scene (XR Origin + XR Interaction Manager).
        string templatePath = "Assets/Scenes/BasicScene.unity";
        if (!File.Exists(templatePath))
        {
            templatePath = AssetDatabase.FindAssets("BasicScene t:Scene")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault();
        }
        if (string.IsNullOrEmpty(templatePath))
            throw new System.IO.FileNotFoundException(
                "BasicScene do VR Template nao encontrada. Ela contem o XR Origin necessario para o Meta Quest."
            );

        string gamePath = "Assets/Scenes/02_DungeonBuilder.unity";
        string introPath = "Assets/Scenes/00_Introduction.unity";
        string menuPath = "Assets/Scenes/01_MainMenu.unity";

        // Close any old generated scene before backing it up and replacing its asset.
        EditorSceneManager.OpenScene(templatePath, OpenSceneMode.Single);

        if (forceRebuild)
        {
            const string backupFolder = "Assets/Scenes/BackupBeforeXRBuild";
            if (!AssetDatabase.IsValidFolder(backupFolder))
                AssetDatabase.CreateFolder("Assets/Scenes", "BackupBeforeXRBuild");

            BackupAndDeleteScene(gamePath, backupFolder);
            BackupAndDeleteScene(introPath, backupFolder);
            BackupAndDeleteScene(menuPath, backupFolder);
        }

        if (!File.Exists(gamePath) && !AssetDatabase.CopyAsset(templatePath, gamePath))
            throw new System.IO.IOException("Nao foi possivel criar " + gamePath);
        if (!File.Exists(introPath) && !AssetDatabase.CopyAsset(templatePath, introPath))
            throw new System.IO.IOException("Nao foi possivel criar " + introPath);
        if (!File.Exists(menuPath) && !AssetDatabase.CopyAsset(templatePath, menuPath))
            throw new System.IO.IOException("Nao foi possivel criar " + menuPath);

        AssetDatabase.Refresh();
        BuildIntroduction(introPath);
        BuildMenu(menuPath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(introPath, true),
            new EditorBuildSettingsScene(menuPath, true),
            new EditorBuildSettingsScene(gamePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MAXSMORRA: instalacao automatica sem interface concluida.");
    }

    static void BackupAndDeleteScene(string scenePath, string backupFolder)
    {
        if (!File.Exists(scenePath))
            return;

        string backupPath = AssetDatabase.GenerateUniqueAssetPath(
            backupFolder + "/" + Path.GetFileNameWithoutExtension(scenePath) + "_BeforeXRBuild.unity"
        );

        if (!AssetDatabase.CopyAsset(scenePath, backupPath))
            throw new System.IO.IOException("Nao foi possivel fazer backup da cena antes da correcao: " + scenePath);

        if (!AssetDatabase.DeleteAsset(scenePath))
            throw new System.IO.IOException("Nao foi possivel recriar a cena: " + scenePath);

        Debug.Log("MAXSMORRA: cena anterior preservada em " + backupPath);
    }

    static void CreateFolders()
    {
        string[] folders =
        {
            "Assets/Editor",
            "Assets/Scripts",
            "Assets/Scripts/Introduction",
            "Assets/Scripts/Menu",
            "Assets/Scripts/VR",
            "Assets/Scripts/Dungeon",
            "Assets/Scenes",
            "Assets/Prefabs",
            "Assets/Prefabs/UI",
            "Assets/Prefabs/Dungeon",
            "Assets/Art/Introduction",
            "Assets/Art/Menu",
            "Assets/Audio",
            "Assets/Audio/Music",
            "Assets/Audio/SFX"
        };

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
                string name = Path.GetFileName(folder);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    static void CreateRuntimeScript()
    {
        string path = "Assets/Scripts/MAXSMORRAFlow.cs";

        if (File.Exists(path))
            return;

        string code = @"
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MAXSMORRAFlow : MonoBehaviour
{
    public string menuScene = ""01_MainMenu"";
    public string gameScene = ""02_DungeonBuilder"";

    void Start()
    {
        if (SceneManager.GetActiveScene().name == ""00_Introduction"")
            StartCoroutine(Introduction());
        else
            SetupButtons();
    }

    IEnumerator Introduction()
    {
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene(menuScene);
    }

    void SetupButtons()
    {
        AddButton(""JOGAR"", PlayGame);
        AddButton(""COMO JOGAR"", ShowInstructions);
        AddButton(""VOLTAR"", BackToMenu);
        AddButton(""SAIR"", QuitGame);
    }

    void AddButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = GameObject.Find(buttonName);

        if (obj != null)
        {
            Button button = obj.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(action);
            }
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void ShowInstructions()
    {
        GameObject menu = GameObject.Find(""MenuVisual"");
        GameObject instructions = GameObject.Find(""ComoJogarVisual"");

        if (menu != null) menu.SetActive(false);
        if (instructions != null) instructions.SetActive(true);
    }

    public void BackToMenu()
    {
        GameObject menu = GameObject.Find(""MenuVisual"");
        GameObject instructions = GameObject.Find(""ComoJogarVisual"");

        if (menu != null) menu.SetActive(true);
        if (instructions != null) instructions.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}";

        File.WriteAllText(path, code);
    }

    static string FindImage(string fileName)
    {
        string[] results = AssetDatabase.FindAssets(
            Path.GetFileNameWithoutExtension(fileName) + " t:Texture"
        );

        foreach (string guid in results)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Path.GetFileName(path).ToLower() == fileName.ToLower())
                return path;
        }

        return null;
    }

    static void BuildScenes()
    {
        // Use BasicScene, not SampleScene: it contains the XR Origin and XR Interaction Manager.
        string templatePath = "Assets/Scenes/BasicScene.unity";
        if (!File.Exists(templatePath))
            templatePath = AssetDatabase.FindAssets("BasicScene t:Scene")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault();

        if (string.IsNullOrEmpty(templatePath))
        {
            EditorUtility.DisplayDialog(
                "Erro",
                "Nao encontrei BasicScene do VR Template, necessaria para o XR Origin.",
                "OK"
            );
            return;
        }

        string gamePath = "Assets/Scenes/02_DungeonBuilder.unity";
        string introPath = "Assets/Scenes/00_Introduction.unity";
        string menuPath = "Assets/Scenes/01_MainMenu.unity";

        if (!File.Exists(gamePath))
            AssetDatabase.CopyAsset(templatePath, gamePath);

        if (!File.Exists(introPath))
            AssetDatabase.CopyAsset(templatePath, introPath);

        if (!File.Exists(menuPath))
            AssetDatabase.CopyAsset(templatePath, menuPath);

        AssetDatabase.Refresh();

        BuildIntroduction(introPath);
        BuildMenu(menuPath);

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(introPath, true),
            new EditorBuildSettingsScene(menuPath, true),
            new EditorBuildSettingsScene(gamePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "MAXSMORRA instalado!",
            "Estrutura criada!\n\n" +
            "00_Introduction: abertura JMAX\n" +
            "01_MainMenu: menu e Como Jogar\n" +
            "02_DungeonBuilder: cópia da BasicScene com XR Origin e VR Template\n\n" +
            "Confira as imagens e teste as cenas antes de fazer o Build.",
            "Ótimo!"
        );

        EditorSceneManager.OpenScene(menuPath);
    }

    static void BuildIntroduction(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path);

        RemoveGeneratedObjects();

        Canvas canvas = CreateCanvas("IntroductionCanvas");
        GameObject panel = CreatePanel(canvas.transform, "IntroductionVisual");

        AddImage(
            panel,
            FindImage("JMAX_Intro.png")
        );

        CreateManager();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildMenu(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path);

        RemoveGeneratedObjects();

        Canvas canvas = CreateCanvas("MAXSMORRACanvas");

        GameObject menu = CreatePanel(canvas.transform, "MenuVisual");

        AddImage(menu, FindImage("MAXSMORRA_Menu.png"));

        CreateButton(menu.transform, "JOGAR", new Vector2(0, -120));
        CreateButton(menu.transform, "COMO JOGAR", new Vector2(0, -190));
        CreateButton(menu.transform, "SAIR", new Vector2(0, -260));

        GameObject instructions = CreatePanel(
            canvas.transform,
            "ComoJogarVisual"
        );

        AddImage(
            instructions,
            FindImage("MAXSMORRA_ComoJogar.png")
        );

        CreateButton(
            instructions.transform,
            "VOLTAR",
            new Vector2(0, -260)
        );

        instructions.SetActive(false);

        CreateManager();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static Canvas CreateCanvas(string name)
    {
        GameObject obj = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1000, 600);
        rect.localScale = Vector3.one * 0.0015f;

        Camera cam = Camera.main;

        if (cam == null)
            cam = Object.FindFirstObjectByType<Camera>();

        if (cam != null)
        {
            rect.position = cam.transform.position +
                            cam.transform.forward * 2f;

            rect.rotation = Quaternion.LookRotation(
                rect.position - cam.transform.position
            );
        }

        return canvas;
    }

    static GameObject CreatePanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(
            name,
            typeof(RectTransform)
        );

        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return panel;
    }

    static void AddImage(GameObject panel, string imagePath)
    {
        Image image = panel.AddComponent<Image>();

        if (!string.IsNullOrEmpty(imagePath))
        {
            Texture2D texture =
                AssetDatabase.LoadAssetAtPath<Texture2D>(imagePath);

            if (texture != null)
                image.sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
        }
        else
        {
            image.color = new Color(0.12f, 0.12f, 0.16f, 1f);

            Debug.LogWarning(
                "Imagem não encontrada. Confira o nome do arquivo."
            );
        }
    }

    static void CreateButton(
        Transform parent,
        string buttonName,
        Vector2 position
    )
    {
        GameObject obj = new GameObject(
            buttonName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(280, 55);
        rect.anchoredPosition = position;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.12f, 0.16f, 0.20f, 0.95f);

        GameObject textObj = new GameObject(
            "Texto",
            typeof(RectTransform),
            typeof(Text)
        );

        textObj.transform.SetParent(obj.transform, false);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObj.GetComponent<Text>();
        text.text = buttonName;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 24;
        text.color = Color.white;
    }

    static void CreateManager()
    {
        GameObject manager = new GameObject("MAXSMORRA_Manager");

        System.Type type =
            System.Type.GetType("MAXSMORRAFlow, Assembly-CSharp");

        if (type != null)
            manager.AddComponent(type);
    }

    static void RemoveGeneratedObjects()
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in objects)
        {
            // Destroying a generated parent invalidates its children in this snapshot.
            if (obj == null)
                continue;

            // Only remove generated roots; never inspect destroyed descendants.
            if (obj.transform.parent != null)
                continue;

            string objectName = obj.name;
            if (objectName == "IntroductionCanvas" ||
                objectName == "MAXSMORRACanvas" ||
                objectName == "MAXSMORRA_Manager")
            {
                Object.DestroyImmediate(obj);
            }
        }
    }
}
