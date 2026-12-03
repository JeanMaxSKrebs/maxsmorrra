
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DungeonBuilderManager : MonoBehaviour
{
    DungeonGrid grid;
    DungeonBuildController controller;
    DungeonBuildItem[] items = new DungeonBuildItem[0];

    public DungeonBuildItem[] BuildItems => items;

    void Awake()
    {
        grid = GetComponentInChildren<DungeonGrid>();

        if (grid == null)
        {
            GameObject gridObject = new GameObject("DungeonGrid");
            gridObject.transform.SetParent(transform, false);
            grid = gridObject.AddComponent<DungeonGrid>();
        }

        controller = GetComponent<DungeonBuildController>();

        if (controller == null)
            controller = gameObject.AddComponent<DungeonBuildController>();

        LoadBuildItems();
    }

    void Start()
    {
        CreateBuildMenu();
    }

    void LoadBuildItems()
    {
        List<DungeonBuildItem> loadedItems = new List<DungeonBuildItem>();

        LoadCategory("KayKit/Dungeon", "Dungeon", loadedItems);
        LoadCategory("KayKit/RPGTools", "Ferramenta", loadedItems);
        LoadCategory("KayKit/ForestNature", "Natureza", loadedItems);

        items = loadedItems.ToArray();

        Debug.Log("MAXSMORRA: " + items.Length +
                  " itens de construção carregados.");
    }

    void LoadCategory(
        string resourcePath,
        string prefix,
        List<DungeonBuildItem> destination)
    {
        GameObject[] prefabs = Resources.LoadAll<GameObject>(resourcePath);

        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null)
                continue;

            GameObject catalogObject = new GameObject(
                prefix + " " + prefab.name
            );

            catalogObject.transform.SetParent(transform, false);
            catalogObject.SetActive(false);

            DungeonBuildItem item =
                catalogObject.AddComponent<DungeonBuildItem>();

            Vector3 footprint = Vector3.one;

            Renderer[] renderers =
                prefab.GetComponentsInChildren<Renderer>(true);

            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;

                foreach (Renderer renderer in renderers)
                    bounds.Encapsulate(renderer.bounds);

                footprint = new Vector3(
                    Mathf.Max(bounds.size.x, 0.25f),
                    Mathf.Max(bounds.size.y, 0.25f),
                    Mathf.Max(bounds.size.z, 0.25f)
                );
            }

            item.SetPublicData(
                prefix + " " + prefab.name,
                footprint,
                prefab
            );

            destination.Add(item);
        }
    }

    public void SelectItem(DungeonBuildItem item)
    {
        if (controller != null)
            controller.SelectItem(item);
    }

    public void RotatePreview()
    {
        if (controller != null)
            controller.RotatePreview();
    }

    public void ConfirmPreview()
    {
        if (controller != null)
            controller.ConfirmPlacement();
    }

    public void CancelPreview()
    {
        if (controller != null)
            controller.CancelPreview();
    }

    public void RemovePiece()
    {
        if (controller != null)
            controller.RemoveAtCenter();
    }

    void CreateBuildMenu()
    {
        if (GameObject.Find("DungeonBuildMenu") != null)
            return;

        GameObject canvasObject = new GameObject(
            "DungeonBuildMenu",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform rect =
            canvasObject.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(900f, 520f);
        rect.localScale = Vector3.one * 0.0012f;

        Camera camera = Camera.main;

        if (camera != null)
        {
            rect.position =
                camera.transform.position +
                camera.transform.forward * 2f +
                camera.transform.right * -0.8f;

            rect.rotation =
                Quaternion.LookRotation(
                    rect.position - camera.transform.position
                );
        }

        GameObject panel = new GameObject(
            "Panel",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().color =
            new Color(0.055f, 0.035f, 0.09f, 0.96f);

        CreateText(
            panel.transform,
            "ESTRUTURAS",
            new Vector2(-330f, 210f)
        );

        string[] categories =
        {
            "Estruturas",
            "Armadilhas",
            "Portais",
            "Premios",
            "Monstros"
        };

        for (int i = 0; i < categories.Length; i++)
        {
            CreateButton(
                panel.transform,
                categories[i],
                new Vector2(-330f, 130f - i * 65f),
                null
            );
        }

        string[] structures =
        {
            "Piso", "Parede", "Janela", "Pilar",
            "Escada", "Porta", "Tocha", "Decoracao"
        };

        for (int i = 0; i < structures.Length; i++)
        {
            string label = structures[i];

            CreateButton(
                panel.transform,
                label,
                new Vector2(
                    80f + i % 2 * 230f,
                    150f - i / 2 * 70f
                ),
                null
            );
        }

        CreateButton(
            panel.transform,
            "Girar",
            new Vector2(-180f, -210f),
            RotatePreview
        );

        CreateButton(
            panel.transform,
            "Construir",
            new Vector2(20f, -210f),
            ConfirmPreview
        );

        CreateButton(
            panel.transform,
            "Cancelar",
            new Vector2(220f, -210f),
            CancelPreview
        );

        CreateButton(
            panel.transform,
            "Remover",
            new Vector2(420f, -210f),
            RemovePiece
        );
    }

    void CreateText(
        Transform parent,
        string text,
        Vector2 position)
    {
        GameObject obj = new GameObject(
            text,
            typeof(RectTransform),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(300f, 50f);
        rect.anchoredPosition = position;

        Text label = obj.GetComponent<Text>();
        label.text = text;
        label.font =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        label.fontSize = 24;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(1f, 0.82f, 0.38f);
    }

    void CreateButton(
        Transform parent,
        string label,
        Vector2 position,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(
            label,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(210f, 54f);
        rect.anchoredPosition = position;

        obj.GetComponent<Image>().color =
            action == null
                ? new Color(0.16f, 0.15f, 0.22f, 0.75f)
                : new Color(0.13f, 0.12f, 0.20f, 1f);

        Button button = obj.GetComponent<Button>();
        button.interactable = action != null;

        if (action != null)
            button.onClick.AddListener(action);

        GameObject textObject = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(obj.transform, false);

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        text.fontSize = 20;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = action == null
            ? new Color(0.55f, 0.55f, 0.60f)
            : Color.white;
    }
}
