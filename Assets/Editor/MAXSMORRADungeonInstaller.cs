#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class MAXSMORRADungeonInstaller
{
    [MenuItem("MAXSMORRA/Preparar Cenas e Construção VR")]
    public static void Prepare()
    {
        EnsureFolders();
        string sample = FindSampleScene();
        if (string.IsNullOrEmpty(sample))
        {
            EditorUtility.DisplayDialog("MAXSMORRA", "SampleScene do XR Template não encontrada.", "OK");
            return;
        }

        string intro = "Assets/Scenes/00_Introduction.unity";
        string menu = "Assets/Scenes/01_MainMenu.unity";
        string dungeon = "Assets/Scenes/02_DungeonBuilder.unity";

        if (!File.Exists(intro)) AssetDatabase.CopyAsset(sample, intro);
        if (!File.Exists(menu)) AssetDatabase.CopyAsset(sample, menu);
        if (!File.Exists(dungeon)) AssetDatabase.CopyAsset(sample, dungeon);
        AssetDatabase.Refresh();

        PrepareMenuScene(menu);
        PrepareDungeonScene(dungeon);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(intro, true),
            new EditorBuildSettingsScene(menu, true),
            new EditorBuildSettingsScene(dungeon, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("MAXSMORRA", "Cenas VR preparadas: introdução, menu e masmorra.", "OK");
        EditorSceneManager.OpenScene(dungeon);
    }

    static string FindSampleScene()
    {
        string[] guids = AssetDatabase.FindAssets("t:Scene SampleScene");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith("SampleScene.unity")) return path;
        }
        return null;
    }

    static void EnsureFolders()
    {
        string[] folders = { "Assets/Scenes", "Assets/Prefabs/Dungeon", "Assets/Prefabs/UI", "Assets/Art/Dungeon" };
        foreach (string folder in folders)
        {
            if (AssetDatabase.IsValidFolder(folder)) continue;
            string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
            string name = Path.GetFileName(folder);
            if (!AssetDatabase.IsValidFolder(parent)) continue;
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    static void PrepareMenuScene(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path);
        RemoveObject("MAXSMORRA_Menu_Canvas");
        Camera camera = Camera.main;

        GameObject canvasObject = new GameObject("MAXSMORRA_Menu_Canvas", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        VRWorldCanvasUtility.Configure(canvas);
        RectTransform rect = canvasObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(900f, 520f);
        rect.localScale = Vector3.one * 0.0015f;
        if (camera != null)
        {
            rect.position = camera.transform.position + camera.transform.forward * 2f;
            rect.rotation = Quaternion.LookRotation(rect.position - camera.transform.position);
        }

        GameObject panel = new GameObject("MenuVisual", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<UnityEngine.UI.Image>().color = new Color(0.07f, 0.055f, 0.12f, 0.96f);

        CreateMenuButton(panel.transform, "MODO DEUS", new Vector2(0f, 10f));
        CreateMenuButton(panel.transform, "MODO SOBREVIVENCIA", new Vector2(0f, -70f));
        CreateMenuButton(panel.transform, "JOGAR", new Vector2(0f, -150f));
        CreateMenuButton(panel.transform, "COMO JOGAR", new Vector2(0f, -230f));
        CreateMenuButton(panel.transform, "SAIR", new Vector2(0f, -310f));

        GameObject instructions = new GameObject("ComoJogarVisual", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        instructions.transform.SetParent(canvasObject.transform, false);
        RectTransform instructionsRect = instructions.GetComponent<RectTransform>();
        instructionsRect.anchorMin = Vector2.zero;
        instructionsRect.anchorMax = Vector2.one;
        instructionsRect.offsetMin = Vector2.zero;
        instructionsRect.offsetMax = Vector2.zero;
        instructions.GetComponent<UnityEngine.UI.Image>().color = new Color(0.055f, 0.045f, 0.08f, 0.98f);

        GameObject instructionsText = new GameObject("Texto", typeof(RectTransform), typeof(UnityEngine.UI.Text));
        instructionsText.transform.SetParent(instructions.transform, false);
        RectTransform instructionsTextRect = instructionsText.GetComponent<RectTransform>();
        instructionsTextRect.anchorMin = Vector2.zero;
        instructionsTextRect.anchorMax = Vector2.one;
        instructionsTextRect.offsetMin = new Vector2(60f, 80f);
        instructionsTextRect.offsetMax = new Vector2(-60f, -60f);
        UnityEngine.UI.Text text = instructionsText.GetComponent<UnityEngine.UI.Text>();
        text.text = "MODO DEUS: construa livremente.\nMODO SOBREVIVENCIA: explore e administre recursos.\nUse o controle ou pinch para apontar e selecionar.";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 30;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        instructions.SetActive(false);

        GameObject manager = new GameObject("MAXSMORRA_Manager");
        manager.AddComponent<MAXSMORRAFlow>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void PrepareDungeonScene(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path);
        RemoveObject("DungeonBuilderManager");
        GameObject manager = new GameObject("DungeonBuilderManager");
        manager.AddComponent<DungeonBuilderManager>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void CreateMenuButton(Transform parent, string label, Vector2 position)
    {
        GameObject obj = new GameObject(label, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300f, 64f);
        rect.anchoredPosition = position;
        obj.GetComponent<UnityEngine.UI.Image>().color = new Color(0.13f, 0.12f, 0.20f, 1f);

        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(UnityEngine.UI.Text));
        textObject.transform.SetParent(obj.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        UnityEngine.UI.Text text = textObject.GetComponent<UnityEngine.UI.Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.82f, 0.38f);
    }

    static void RemoveObject(string name)
    {
        GameObject obj = GameObject.Find(name);
        if (obj != null) Object.DestroyImmediate(obj);
    }
}
#endif
