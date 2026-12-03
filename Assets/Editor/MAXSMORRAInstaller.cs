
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

    public static void InstallForBatch(bool rebuildXrScenes)
    {
        const string sourceScene = "Assets/Scenes/BasicScene.unity";
        const string scenesFolder = "Assets/Scenes";
        const string backupRoot = "Assets/Scenes/BackupBeforeXRBuild";

        if (!File.Exists(sourceScene))
            throw new FileNotFoundException(
                "BasicScene.unity nao encontrada. Nao foi possivel preparar as cenas XR."
            );

        if (!AssetDatabase.IsValidFolder(backupRoot))
            AssetDatabase.CreateFolder(scenesFolder, "BackupBeforeXRBuild");

        string backupFolder = backupRoot + "/" +
            System.DateTime.Now.ToString("yyyyMMdd_HHmmss");

        AssetDatabase.CreateFolder(backupRoot,
            System.DateTime.Now.ToString("yyyyMMdd_HHmmss"));

        string[] scenePaths =
        {
        "Assets/Scenes/00_Introduction.unity",
        "Assets/Scenes/01_MainMenu.unity",
        "Assets/Scenes/02_DungeonBuilder.unity"
    };

        // Faz backup das cenas atuais antes de substitui-las.
        foreach (string scenePath in scenePaths)
        {
            if (!File.Exists(scenePath))
                continue;

            string backupPath = backupFolder + "/" +
                Path.GetFileName(scenePath);

            if (!AssetDatabase.CopyAsset(scenePath, backupPath))
                throw new IOException(
                    "Nao foi possivel criar backup de: " + scenePath
                );
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Usa a BasicScene, que possui a estrutura XR do projeto.
        foreach (string scenePath in scenePaths)
        {
            if (File.Exists(scenePath))
                AssetDatabase.DeleteAsset(scenePath);

            if (!AssetDatabase.CopyAsset(sourceScene, scenePath))
                throw new IOException(
                    "Nao foi possivel criar a cena XR: " + scenePath
                );
        }

        AssetDatabase.Refresh();

        // Reconstrói introdução e menu, preservando o XR Origin.
        BuildIntroduction(scenePaths[0]);
        BuildMenu(scenePaths[1]);

        EditorBuildSettings.scenes = new[]
        {
        new EditorBuildSettingsScene(scenePaths[0], true),
        new EditorBuildSettingsScene(scenePaths[1], true),
        new EditorBuildSettingsScene(scenePaths[2], true)
    };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(
            "MAXSMORRA: cenas XR preparadas. Backup salvo em " +
            backupFolder
        );

        EditorSceneManager.OpenScene(
            scenePaths[2],
            OpenSceneMode.Single
        );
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
        string samplePath = AssetDatabase.FindAssets("SampleScene t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault();

        if (string.IsNullOrEmpty(samplePath))
        {
            EditorUtility.DisplayDialog(
                "Erro",
                "Não encontrei SampleScene. Verifique se a cena original do VR Template ainda existe.",
                "OK"
            );
            return;
        }

        string gamePath = "Assets/Scenes/02_DungeonBuilder.unity";
        string introPath = "Assets/Scenes/00_Introduction.unity";
        string menuPath = "Assets/Scenes/01_MainMenu.unity";

        if (!File.Exists(gamePath))
            AssetDatabase.CopyAsset(samplePath, gamePath);

        if (!File.Exists(introPath))
            AssetDatabase.CopyAsset(samplePath, introPath);

        if (!File.Exists(menuPath))
            AssetDatabase.CopyAsset(samplePath, menuPath);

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
            "02_DungeonBuilder: cópia da SampleScene com o VR Template\n\n" +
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
            cam = Object.FindAnyObjectByType<Camera>();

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
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            FindObjectsInactive.Exclude
        );

        foreach (GameObject obj in objects)
        {
            if (obj.name == "IntroductionCanvas" ||
                obj.name == "MAXSMORRACanvas" ||
                obj.name == "MAXSMORRA_Manager")
            {
                Object.DestroyImmediate(obj);
            }
        }
    }
}
