using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DungeonBuilderManager : MonoBehaviour
{
    DungeonGrid grid;
    DungeonBuildController controller;
    readonly List<DungeonBuildItem> buildItems = new List<DungeonBuildItem>();
    public List<DungeonBuildItem> BuildItems => buildItems;
    Transform buildItemPanel;
    readonly List<GameObject> categoryButtons = new List<GameObject>();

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
        if (controller == null) controller = gameObject.AddComponent<DungeonBuildController>();
    }

    void Start()
    {
        CreateRandomDungeon();
        CreateBuildItems();
        CreateBuildMenu();
    }

    public void SelectItem(DungeonBuildItem item)
    {
        if (controller != null) controller.SelectItem(item);
    }

    public void RotatePreview()
    {
        if (controller != null) controller.RotatePreview();
    }

    public void ConfirmPreview()
    {
        if (controller != null) controller.ConfirmPlacement();
    }

    public void CancelPreview()
    {
        if (controller != null) controller.CancelPreview();
    }

    public void RemovePiece()
    {
        if (controller != null) controller.RemoveAtCenter();
    }

    void CreateRandomDungeon()
    {
        Random.InitState(System.DateTime.Now.Millisecond);
        int width = Random.Range(6, 10);
        int depth = Random.Range(6, 10);

        Material floorMaterial = NewColorMaterial(new Color(0.18f, 0.16f, 0.22f));

        for (int x = -width / 2; x <= width / 2; x++)
        {
            for (int z = -depth / 2; z <= depth / 2; z++)
            {
                GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "DungeonFloor";
                floor.transform.SetParent(transform, false);
                floor.transform.position = new Vector3(x * 2f, -0.5f, z * 2f);
                floor.transform.localScale = new Vector3(1.95f, 0.1f, 1.95f);
                floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

                if (Random.value < 0.16f && Mathf.Abs(x) + Mathf.Abs(z) > 2)
                {
                    AddForestProp(x, z, floorMaterial);
                }
            }
        }

        PlaceLootAndMonsters(width, depth);
    }

    void AddForestProp(int x, int z, Material fallbackMaterial)
    {
        int kind = Random.Range(0, 3);
        string[] forestNames = kind == 0
            ? new[] { "Tree_1_A_Color1", "Tree_2_A_Color1", "Tree_3_A_Color1" }
            : kind == 1
                ? new[] { "Bush_1_A_Color1", "Bush_2_A_Color1", "Bush_3_A_Color1" }
                : new[] { "Rock_1_A_Color1", "Rock_2_A_Color1", "Rock_3_A_Color1" };
        foreach (string forestName in forestNames)
        {
            GameObject kayKitProp = Resources.Load<GameObject>("KayKit/ForestNature/" + forestName);
            if (kayKitProp == null) continue;
            GameObject prop = Instantiate(kayKitProp, new Vector3(x * 2f, 0f, z * 2f), Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            prop.name = kind == 0 ? "FlorestaArvore_KayKit" : kind == 1 ? "FlorestaArbusto_KayKit" : "FlorestaPedra_KayKit";
            prop.transform.localScale *= kind == 0 ? 1f : 0.75f;
            return;
        }
        GameObject fallbackProp = kind == 0
            ? GameObject.CreatePrimitive(PrimitiveType.Cylinder)
            : kind == 1
                ? GameObject.CreatePrimitive(PrimitiveType.Cube)
                : GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fallbackProp.name = kind == 0 ? "FlorestaArvore" : kind == 1 ? "FlorestaArbusto" : "FlorestaPedra";
        fallbackProp.transform.SetParent(transform, false);
        fallbackProp.transform.position = new Vector3(x * 2f, kind == 0 ? 1f : 0.35f, z * 2f);
        fallbackProp.transform.localScale = kind == 0
            ? new Vector3(0.55f, 1.5f, 0.55f)
            : kind == 1
                ? new Vector3(0.8f, 0.7f, 0.8f)
                : new Vector3(0.65f, 0.45f, 0.65f);
        fallbackProp.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        fallbackProp.GetComponent<Renderer>().sharedMaterial = fallbackMaterial;
    }

    void PlaceLootAndMonsters(int width, int depth)
    {
        string[] loot =
        {
            "Cofre",
            "Moedas",
            "Chave",
            "Espada",
            "Machado",
            "Picareta",
            "Martelo",
            "Lanterna"
        };

        for (int i = 0; i < loot.Length; i++)
        {
            float x = Random.Range(-width / 2 + 1, width / 2) * 2f;
            float z = Random.Range(-depth / 2 + 1, depth / 2) * 2f;
            GameObject item = CreateLootFallback(loot[i], new Vector3(x, 0.5f, z));
            item.name = "Tesouro_Item_" + i;
        }

        for (int i = 1; i <= 60; i++)
        {
            if (i % 2 != 0) continue;
            GameObject monster = Resources.Load<GameObject>("Monsters/M" + i.ToString("D3"));
            if (monster == null) continue;
            float x = Random.Range(-width / 2 + 1, width / 2) * 2f;
            float z = Random.Range(-depth / 2 + 1, depth / 2) * 2f;
            GameObject creature = Instantiate(monster, new Vector3(x, 0f, z), Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            creature.name = "MonstroAvulso_M" + i.ToString("D3");
            creature.transform.localScale *= 1.35f;
            if (creature.GetComponent<DungeonPlacedObject>() == null) creature.AddComponent<DungeonPlacedObject>();
        }
    }

    GameObject CreateLootFallback(string kind, Vector3 position)
    {
        PrimitiveType primitive = kind == "Cofre"
            ? PrimitiveType.Cube
            : kind == "Chave"
                ? PrimitiveType.Cylinder
                : kind == "Espada" || kind == "Machado"
                    ? PrimitiveType.Capsule
                    : PrimitiveType.Sphere;
        GameObject item = GameObject.CreatePrimitive(primitive);
        item.name = kind;
        item.transform.SetParent(transform, false);
        item.transform.position = position;
        item.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), kind == "Espada" ? 20f : 0f);
        item.transform.localScale = kind == "Cofre"
            ? new Vector3(1f, 0.6f, 0.7f)
            : kind == "Chave"
                ? new Vector3(0.12f, 0.8f, 0.12f)
                : kind == "Espada" || kind == "Machado"
                    ? new Vector3(0.14f, 1f, 0.14f)
                    : new Vector3(0.35f, 0.35f, 0.35f);
        item.GetComponent<Renderer>().sharedMaterial = NewColorMaterial(
            kind == "Chave" ? new Color(1f, 0.82f, 0.24f)
            : kind == "Cofre" ? new Color(0.55f, 0.35f, 0.12f)
            : new Color(0.72f, 0.72f, 0.76f));
        return item;
    }

    void CreateBuildItems()
    {
        buildItems.Clear();
        AddKayKitBuildItems("KayKit/Dungeon", "Dungeon ");
        AddKayKitBuildItems("KayKit/RPGTools", "Ferramenta ");
        AddKayKitBuildItems("KayKit/ForestNature", "Natureza ");
        string[] structureNames = { "Piso", "Parede", "Pilar", "Escada", "Porta", "Janela", "Telhado", "Quarto", "Tocha", "Decoracao", "Altar" };
        Vector3[] structureSizes =
        {
            new Vector3(2f, 0.15f, 2f),
            new Vector3(2f, 3f, 0.2f),
            new Vector3(0.45f, 3f, 0.45f),
            new Vector3(1.2f, 0.35f, 2f),
            new Vector3(1f, 2.2f, 0.18f),
            new Vector3(1.5f, 1.4f, 0.15f),
            new Vector3(2.2f, 0.25f, 2.2f),
            new Vector3(3f, 2.8f, 3f),
            new Vector3(0.2f, 1.2f, 0.2f),
            new Vector3(0.7f, 0.7f, 0.7f),
            new Vector3(1.5f, 0.8f, 1.5f)
        };
        for (int i = 0; i < structureNames.Length; i++)
        {
            PrimitiveType primitive = i == 2 || i == 8 ? PrimitiveType.Cylinder
                : i == 9 ? PrimitiveType.Sphere : PrimitiveType.Cube;
            GameObject visual = GameObject.CreatePrimitive(primitive);
            visual.name = structureNames[i];
            visual.transform.SetParent(transform, false);
            visual.transform.localScale = structureSizes[i];
            visual.GetComponent<Renderer>().sharedMaterial = NewColorMaterial(i % 2 == 0
                ? new Color(0.48f, 0.40f, 0.66f)
                : new Color(0.78f, 0.62f, 0.28f));
            Renderer visualRenderer = visual.GetComponent<Renderer>();
            if (visualRenderer != null) visualRenderer.enabled = false;
            Collider visualCollider = visual.GetComponent<Collider>();
            if (visualCollider != null) visualCollider.enabled = false;

            DungeonBuildItem item = visual.AddComponent<DungeonBuildItem>();
            item.SetPublicData(structureNames[i], structureSizes[i]);
            buildItems.Add(item);
        }

        for (int i = 1; i <= 60; i++)
        {
            GameObject monster = Resources.Load<GameObject>("Monsters/M" + i.ToString("D3"));
            if (monster == null) continue;

            GameObject holder = new GameObject("Monstro_M" + i.ToString("D3"));
            holder.transform.SetParent(transform, false);
            holder.SetActive(false);
            DungeonBuildItem item = holder.AddComponent<DungeonBuildItem>();
            item.SetPublicData("Monstro M" + i.ToString("D3"), new Vector3(1f, 1.7f, 1f), monster);
            buildItems.Add(item);
        }
    }

    void AddKayKitBuildItems(string resourceFolder, string labelPrefix)
    {
        GameObject[] prefabs = Resources.LoadAll<GameObject>(resourceFolder);
        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null) continue;
            GameObject holder = new GameObject(labelPrefix + prefab.name);
            holder.transform.SetParent(transform, false);
            holder.SetActive(false);
            DungeonBuildItem item = holder.AddComponent<DungeonBuildItem>();
            item.SetPublicData(labelPrefix + prefab.name, new Vector3(1f, 1.7f, 1f), prefab);
            buildItems.Add(item);
        }
    }

    Material NewColorMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
        Material material = new Material(shader) { color = color };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        return material;
    }

    void CreateBuildMenu()
    {
        if (GameObject.Find("MAXSMORRA_VRWristMenu") != null) return;
        GameObject menu = new GameObject("MAXSMORRA_VRWristMenu");
        VRWristBuildMenu wristMenu = menu.AddComponent<VRWristBuildMenu>();
        wristMenu.Initialize(this);
    }

    void SelectCategory(string category)
    {
        RefreshCategoryItems(category);
    }

    void RefreshCategoryItems(string category)
    {
        if (buildItemPanel == null) return;
        foreach (GameObject oldButton in categoryButtons)
        {
            if (oldButton != null) Destroy(oldButton);
        }
        categoryButtons.Clear();

        int shown = 0;
        foreach (DungeonBuildItem item in buildItems)
        {
            if (!ItemMatchesCategory(item, category)) continue;
            if (shown >= 16) break;

            int column = shown % 4;
            int row = shown / 4;
            Vector2 position = new Vector2(-220f + column * 210f, 180f - row * 70f);
            GameObject button = CreateButtonObject(buildItemPanel, item.ItemName, position, () => SelectItem(item));
            categoryButtons.Add(button);
            shown++;
        }
    }

    bool ItemMatchesCategory(DungeonBuildItem item, string category)
    {
        if (category == "Natureza") return item.ItemName.StartsWith("Natureza ", System.StringComparison.Ordinal);
        if (category == "Monstros") return item.ItemName.StartsWith("Monstro M", System.StringComparison.Ordinal);
        if (category == "Itens") return item.ItemName.StartsWith("Ferramenta ", System.StringComparison.Ordinal) || item.ItemName.StartsWith("Tesouro ", System.StringComparison.Ordinal);
        return item.ItemName.StartsWith("Dungeon ", System.StringComparison.Ordinal);
    }

    GameObject CreateButtonObject(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(190f, 54f);
        rect.anchoredPosition = position;
        obj.GetComponent<Image>().color = new Color(0.13f, 0.12f, 0.20f, 1f);
        Button button = obj.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(obj.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return obj;
    }

    void ReturnToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("01_MainMenu");
    }

    void CreateText(Transform parent, string text, Vector2 position)
    {
        GameObject obj = new GameObject(text, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(280f, 50f);
        rect.anchoredPosition = position;
        Text label = obj.GetComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 24;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(1f, 0.82f, 0.38f);
    }

    void CreateButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(190f, 54f);
        rect.anchoredPosition = position;
        obj.GetComponent<Image>().color = new Color(0.13f, 0.12f, 0.20f, 1f);
        Button button = obj.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(obj.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }
}
