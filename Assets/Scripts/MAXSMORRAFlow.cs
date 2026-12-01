using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MAXSMORRAFlow : MonoBehaviour
{
    public string menuScene = "01_MainMenu";
    public string gameScene = "02_DungeonBuilder";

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
        AddButton("JOGAR", PlayGame);
        AddButton("COMO JOGAR", ShowInstructions);
        AddButton("VOLTAR", BackToMenu);
        AddButton("SAIR", QuitGame);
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

    public void PlayGame() => SceneManager.LoadScene(gameScene);

    public void ShowInstructions()
    {
        SetPanels(false, true);
    }

    public void BackToMenu()
    {
        SetPanels(true, false);
    }

    void SetPanels(bool menu, bool instructions)
    {
        GameObject menuObject = GameObject.Find("MenuVisual");
        GameObject instructionsObject = GameObject.Find("ComoJogarVisual");
        if (menuObject != null) menuObject.SetActive(menu);
        if (instructionsObject != null) instructionsObject.SetActive(instructions);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
