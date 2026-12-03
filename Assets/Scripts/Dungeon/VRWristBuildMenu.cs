using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR;

public class VRWristBuildMenu : MonoBehaviour
{
    DungeonBuilderManager manager;
    RectTransform canvasRect;
    GraphicRaycaster raycaster;
    EventSystem eventSystem;
    LineRenderer laser;
    Text statusText;
    Transform panelTransform;
    readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    readonly List<Button> itemSlots = new List<Button>();
    InputDevice rightDevice;
    bool previousTrigger;
    bool tutorialVisible;
    float tutorialEndTime;
    string currentCategory = "Estruturas";
    TextMesh leftHint;
    TextMesh rightHint;

    public void Initialize(DungeonBuilderManager owner) { manager = owner; }

    void Start()
    {
        if (manager == null) manager = FindObjectOfType<DungeonBuilderManager>();
        EnsureEventSystem();
        BuildWristCanvas();
        BuildRightHandLaser();
        BuildHandTutorial();
        tutorialVisible = PlayerPrefs.GetInt("MAXSMORRA_HandTutorialDone", 0) != 1;
        tutorialEndTime = Time.time + 12f;
        if (statusText != null)
            statusText.text = "Mão esquerda: menu  |  Mão direita: apontar e apertar o gatilho";
    }

    void EnsureEventSystem()
    {
        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject obj = new GameObject("MAXSMORRA_EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem = obj.GetComponent<EventSystem>();
        }
    }

    void BuildWristCanvas()
    {
        GameObject root = new GameObject("MenuPresoNaMaoEsquerda", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        raycaster = root.GetComponent<GraphicRaycaster>();
        canvasRect = root.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(720f, 610f);
        canvasRect.localScale = Vector3.one * 0.00085f;

        GameObject panel = CreateUIObject("Painel", root.transform, new Vector2(720f, 610f), Vector2.zero, new Color(0.035f, 0.045f, 0.09f, 0.96f));
        panelTransform = panel.transform;
        CreateText(panelTransform, "MAXSMORRA  •  CONSTRUÇÃO", new Vector2(0f, 260f), new Vector2(680f, 52f), 28, new Color(1f, 0.78f, 0.32f));
        CreateText(panelTransform, "Jogador: " + PlayerPrefs.GetString("MAXSMORRA_PlayerName", "Aventureiro"), new Vector2(0f, 218f), new Vector2(680f, 38f), 18, Color.white);

        string[] categories = { "Estruturas", "Armadilhas", "Recompensas", "Ambiente", "Itens", "Vegetação", "Monstros" };
        for (int i = 0; i < categories.Length; i++)
        {
            string category = categories[i];
            float x = -240f + (i % 4) * 160f;
            float y = 155f - (i / 4) * 62f;
            CreateButton(panelTransform, category, new Vector2(x, y), new Vector2(150f, 48f), () => ShowCategory(category));
        }

        for (int i = 0; i < 12; i++)
        {
            float x = -240f + (i % 3) * 240f;
            float y = 15f - (i / 3) * 62f;
            Button slot = CreateButton(panelTransform, "—", new Vector2(x, y), new Vector2(220f, 48f), null);
            slot.gameObject.name = "ItemSlot_" + i;
            slot.interactable = false;
            itemSlots.Add(slot);
        }

        CreateButton(panelTransform, "GIRAR", new Vector2(-245f, -235f), new Vector2(145f, 52f), () => manager.RotatePreview());
        CreateButton(panelTransform, "COLOCAR", new Vector2(-80f, -235f), new Vector2(145f, 52f), () => manager.ConfirmPreview());
        CreateButton(panelTransform, "CANCELAR", new Vector2(85f, -235f), new Vector2(145f, 52f), () => manager.CancelPreview());
        CreateButton(panelTransform, "REMOVER", new Vector2(245f, -235f), new Vector2(145f, 52f), () => manager.RemovePiece());
        statusText = CreateText(panelTransform, "Aponte com a mão direita para escolher.", new Vector2(0f, -282f), new Vector2(680f, 42f), 17, new Color(0.55f, 0.9f, 1f));
        ShowCategory(currentCategory);
    }

    void BuildRightHandLaser()
    {
        GameObject lineObject = new GameObject("RaioDeSelecaoMaoDireita");
        laser = lineObject.AddComponent<LineRenderer>();
        laser.positionCount = 2;
        laser.startWidth = 0.008f;
        laser.endWidth = 0.003f;
        laser.material = new Material(Shader.Find("Sprites/Default"));
        laser.startColor = new Color(0.25f, 0.85f, 1f, 0.9f);
        laser.endColor = new Color(0.25f, 0.85f, 1f, 0.15f);
    }

    void BuildHandTutorial()
    {
        leftHint = CreateHandHint("TutorialMaoEsquerda", "MAO ESQUERDA\nMENU DE CONSTRUCAO", new Color(1f, 0.78f, 0.32f));
        rightHint = CreateHandHint("TutorialMaoDireita", "MAO DIREITA\nAPONTAR E SELECIONAR", new Color(0.35f, 0.85f, 1f));
    }

    TextMesh CreateHandHint(string objectName, string value, Color color)
    {
        GameObject obj = new GameObject(objectName);
        TextMesh text = obj.AddComponent<TextMesh>();
        text.text = value;
        text.fontSize = 48;
        text.characterSize = 0.012f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
        return text;
    }

    void Update()
    {
        UpdateWristPose();
        UpdateRightPointer();
        UpdateTutorialHints();
        if (tutorialVisible && Time.time >= tutorialEndTime)
        {
            tutorialVisible = false;
            PlayerPrefs.SetInt("MAXSMORRA_HandTutorialDone", 1);
            PlayerPrefs.Save();
        }
    }

    void UpdateWristPose()
    {
        if (canvasRect == null) return;
        if (TryGetHandPose(XRNode.LeftHand, out Vector3 position, out Quaternion rotation))
        {
            canvasRect.position = position + rotation * new Vector3(0.015f, 0.025f, 0.10f);
            canvasRect.rotation = rotation * Quaternion.Euler(48f, 0f, 0f);
        }
        else if (Camera.main != null)
        {
            Transform camera = Camera.main.transform;
            canvasRect.position = camera.position + camera.forward * 0.55f - camera.right * 0.32f - camera.up * 0.22f;
            canvasRect.rotation = Quaternion.LookRotation(canvasRect.position - camera.position);
        }
    }

    void UpdateRightPointer()
    {
        Ray ray;
        bool hasRightHand = TryGetHandPose(XRNode.RightHand, out Vector3 position, out Quaternion rotation);
        if (hasRightHand) ray = new Ray(position, rotation * Vector3.forward);
        else if (Camera.main != null) ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        else return;

        laser.SetPosition(0, ray.origin);
        laser.SetPosition(1, ray.origin + ray.direction * 8f);

        PointerEventData pointer = new PointerEventData(eventSystem);
        Plane menuPlane = new Plane(canvasRect.forward, canvasRect.position);
        if (menuPlane.Raycast(ray, out float distance) && distance > 0f)
        {
            Vector3 worldHit = ray.GetPoint(distance);
            Vector3 screen = Camera.main != null ? Camera.main.WorldToScreenPoint(worldHit) : Vector3.zero;
            pointer.position = new Vector2(screen.x, screen.y);
            uiHits.Clear();
            raycaster.Raycast(pointer, uiHits);
        }
        else uiHits.Clear();

        GameObject target = null;
        float nearest = float.MaxValue;
        for (int i = 0; i < uiHits.Count; i++)
        {
            if (uiHits[i].distance < nearest)
            {
                nearest = uiHits[i].distance;
                target = uiHits[i].gameObject;
            }
        }

        if (!rightDevice.isValid) rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        bool trigger = false;
        if (rightDevice.isValid) rightDevice.TryGetFeatureValue(CommonUsages.triggerButton, out trigger);
        else trigger = Input.GetMouseButton(0);

        if (target != null && trigger && !previousTrigger)
            ExecuteEvents.ExecuteHierarchy(target, pointer, ExecuteEvents.pointerClickHandler);
        previousTrigger = trigger;
    }

    void UpdateTutorialHints()
    {
        if (leftHint == null || rightHint == null) return;
        leftHint.gameObject.SetActive(tutorialVisible);
        rightHint.gameObject.SetActive(tutorialVisible);
        if (!tutorialVisible) return;
        if (TryGetHandPose(XRNode.LeftHand, out Vector3 leftPosition, out Quaternion leftRotation))
        {
            leftHint.transform.position = leftPosition + leftRotation * Vector3.up * 0.12f;
            leftHint.transform.rotation = leftRotation;
        }
        if (TryGetHandPose(XRNode.RightHand, out Vector3 rightPosition, out Quaternion rightRotation))
        {
            rightHint.transform.position = rightPosition + rightRotation * Vector3.up * 0.12f;
            rightHint.transform.rotation = rightRotation;
        }
    }

    bool TryGetHandPose(XRNode node, out Vector3 worldPosition, out Quaternion worldRotation)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (device.isValid &&
            device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) &&
            device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
        {
            Transform origin = Camera.main != null ? Camera.main.transform.root : transform;
            worldPosition = origin.TransformPoint(localPosition);
            worldRotation = origin.rotation * localRotation;
            return true;
        }
        worldPosition = Vector3.zero;
        worldRotation = Quaternion.identity;
        return false;
    }

    void ShowCategory(string category)
    {
        currentCategory = category;
        List<DungeonBuildItem> matches = new List<DungeonBuildItem>();
        if (manager != null)
            foreach (DungeonBuildItem item in manager.BuildItems)
                if (Matches(item.ItemName, category)) matches.Add(item);

        for (int i = 0; i < itemSlots.Count; i++)
        {
            Button slot = itemSlots[i];
            slot.onClick.RemoveAllListeners();
            if (i < matches.Count)
            {
                DungeonBuildItem item = matches[i];
                slot.gameObject.SetActive(true);
                slot.interactable = true;
                Text label = slot.GetComponentInChildren<Text>();
                if (label != null) label.text = ShortName(item.ItemName);
                slot.onClick.AddListener(() => manager.SelectItem(item));
            }
            else
            {
                slot.gameObject.SetActive(false);
                slot.interactable = false;
            }
        }
        if (statusText != null)
            statusText.text = matches.Count == 0
                ? "Sem pecas nesta categoria. Gere/importa os prefabs KayKit no Unity."
                : matches.Count + " pecas disponiveis • selecione com a mao direita.";
    }

    bool Matches(string itemName, string category)
    {
        if (category == "Monstros") return itemName.StartsWith("Monstro ", StringComparison.Ordinal);
        if (category == "Vegetação") return itemName.StartsWith("Natureza ", StringComparison.Ordinal) && ContainsAny(itemName, "Tree", "Bush", "Plant", "Flower", "Arvore");
        if (category == "Ambiente") return itemName.StartsWith("Natureza ", StringComparison.Ordinal) || itemName.StartsWith("Dungeon ", StringComparison.Ordinal);
        if (category == "Itens") return itemName.StartsWith("Ferramenta ", StringComparison.Ordinal);
        if (category == "Armadilhas") return ContainsAny(itemName, "Trap", "Spike", "Saw", "Fire");
        if (category == "Recompensas") return ContainsAny(itemName, "Chest", "Coin", "Gem", "Key", "Loot");
        return (itemName.StartsWith("Dungeon ", StringComparison.Ordinal) && !ContainsAny(itemName, "Trap", "Spike", "Saw", "Fire", "Chest", "Coin", "Gem", "Key", "Potion", "Loot", "Treasure")) || ContainsAny(itemName, "Floor", "Wall", "Door", "Window", "Roof", "Room", "Piso", "Parede", "Porta", "Janela", "Telhado", "Quarto", "Pilar", "Escada");
    }

    bool ContainsAny(string value, params string[] terms)
    {
        foreach (string term in terms)
            if (value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    string ShortName(string value)
    {
        return value.Length <= 25 ? value : value.Substring(0, 22) + "...";
    }

    GameObject CreateUIObject(string name, Transform parent, Vector2 size, Vector2 position, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    Text CreateText(Transform parent, string value, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        GameObject obj = new GameObject("Text_" + value, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        return text;
    }

    Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        obj.GetComponent<Image>().color = new Color(0.12f, 0.13f, 0.22f, 1f);
        Button button = obj.GetComponent<Button>();
        if (action != null) button.onClick.AddListener(action);
        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(obj.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(5f, 2f);
        textRect.offsetMax = new Vector2(-5f, -2f);
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return button;
    }
}
