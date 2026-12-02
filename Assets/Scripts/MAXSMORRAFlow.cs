using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MAXSMORRAFlow : MonoBehaviour
{
    public string menuScene = "01_MainMenu";
    public string gameScene = "02_DungeonBuilder";

    InputField playerNameField;
    Text nameFeedback;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "00_Introduction")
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
        EnsureEventSystem();
        AddButton("JOGAR", PlayGame);
        AddButton("COMO JOGAR", ShowInstructions);
        AddButton("VOLTAR", BackToMenu);
        AddButton("SAIR", QuitGame);
        CreatePlayerNameField();
    }

    void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    void CreatePlayerNameField()
    {
        if (playerNameField != null) return;
        GameObject menu = GameObject.Find("MenuVisual");
        if (menu == null) return;

        CreateLabel(menu.transform, "COMO DEVEMOS TE CHAMAR?", new Vector2(0f, 190f), 24);
        GameObject field = new GameObject("PlayerNameInput", typeof(RectTransform), typeof(Image), typeof(InputField));
        field.transform.SetParent(menu.transform, false);
        RectTransform fieldRect = field.GetComponent<RectTransform>();
        fieldRect.sizeDelta = new Vector2(430f, 58f);
        fieldRect.anchoredPosition = new Vector2(0f, 115f);
        field.GetComponent<Image>().color = new Color(0.16f, 0.14f, 0.22f, 1f);

        GameObject valueText = CreateLabel(field.transform, "", Vector2.zero, 24);
        RectTransform valueRect = valueText.GetComponent<RectTransform>();
        valueRect.anchorMin = Vector2.zero;
        valueRect.anchorMax = Vector2.one;
        valueRect.offsetMin = new Vector2(16f, 4f);
        valueRect.offsetMax = new Vector2(-16f, -4f);
        Text text = valueText.GetComponent<Text>();
        text.alignment = TextAnchor.MiddleLeft;
        text.color = Color.white;

        GameObject placeholderObject = CreateLabel(field.transform, "Digite seu nome...", Vector2.zero, 22);
        RectTransform placeholderRect = placeholderObject.GetComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.offsetMin = new Vector2(16f, 4f);
        placeholderRect.offsetMax = new Vector2(-16f, -4f);
        Text placeholder = placeholderObject.GetComponent<Text>();
        placeholder.alignment = TextAnchor.MiddleLeft;
        placeholder.color = new Color(0.65f, 0.62f, 0.72f);

        playerNameField = field.GetComponent<InputField>();
        playerNameField.textComponent = text;
        playerNameField.placeholder = placeholder;
        playerNameField.characterLimit = 18;
        playerNameField.text = PlayerPrefs.GetString("MAXSMORRA_PlayerName", "");

        nameFeedback = CreateLabel(menu.transform, "", new Vector2(0f, 55f), 18).GetComponent<Text>();
        nameFeedback.color = new Color(1f, 0.72f, 0.35f);
    }

    GameObject CreateLabel(Transform parent, string value, Vector2 position, int fontSize)
    {
        GameObject obj = new GameObject("Label_" + value, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(600f, 48f);
        rect.anchoredPosition = position;
        Text label = obj.GetComponent<Text>();
        label.text = value;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(1f, 0.82f, 0.38f);
        return obj;
    }

    void AddButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = GameObject.Find(buttonName);
        if (obj == null) return;
        Button button = obj.GetComponent<Button>();
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    public void PlayGame()
    {
        string playerName = playerNameField != null ? playerNameField.text.Trim() : "";
        if (string.IsNullOrEmpty(playerName))
        {
            if (nameFeedback != null) nameFeedback.text = "Digite seu nome para começar!";
            if (playerNameField != null) playerNameField.Select();
            return;
        }

        PlayerPrefs.SetString("MAXSMORRA_PlayerName", playerName);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameScene);
    }

    public void ShowInstructions() { SetPanels(false, true); }
    public void BackToMenu() { SetPanels(true, false); }

    void SetPanels(bool menu, bool instructions)
    {
        GameObject menuObject = GameObject.Find("MenuVisual");
        GameObject instructionsObject = GameObject.Find("ComoJogarVisual");
        if (menuObject != null) menuObject.SetActive(menu);
        if (instructionsObject != null) instructionsObject.SetActive(instructions);
    }

    public void QuitGame() { Application.Quit(); }
}
