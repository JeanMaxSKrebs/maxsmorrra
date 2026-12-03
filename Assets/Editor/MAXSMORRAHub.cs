#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Centraliza as tarefas do MAXSMORRA em uma única janela do Unity Editor.
/// A geração do APK fica separada das tarefas de preparação.
/// </summary>
public sealed class MAXSMORRAHub : EditorWindow
{
    private int selectedTab;

    private readonly string[] tabs = { "Preparar jogo", "Gerar APK" };

    [MenuItem("MAXSMORRA/Central MAXSMORRA")]
    public static void Open()
    {
        MAXSMORRAHub window = GetWindow<MAXSMORRAHub>("MAXSMORRA");
        window.minSize = new Vector2(430, 330);
        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("MAXSMORRA | CENTRAL DE PROJETO", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Use esta central para preparar os arquivos, configurar o menu/VR, organizar os pacotes KayKit ou gerar o APK Quest.",
            MessageType.Info);

        selectedTab = GUILayout.Toolbar(selectedTab, tabs);
        EditorGUILayout.Space(12);

        if (selectedTab == 0)
            DrawPreparationTab();
        else
            DrawApkTab();
    }

    private void DrawPreparationTab()
    {
        EditorGUILayout.LabelField("Preparação do jogo", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Execute as três etapas conforme necessário. Seus arquivos e assets existentes não são apagados por esta central.", MessageType.None);

        if (GUILayout.Button("1. CARREGAR / ATUALIZAR ARQUIVOS DO JOGO", GUILayout.Height(42)))
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            AssetDatabase.SaveAssets();
            Debug.Log("MAXSMORRA: atualização dos arquivos do projeto solicitada.");
            EditorUtility.DisplayDialog("MAXSMORRA", "O Unity atualizou a leitura dos arquivos do projeto. Aguarde a importação e a compilação terminarem.", "OK");
        }

        EditorGUILayout.Space(8);

        if (GUILayout.Button("2. CARREGAR MENU E CONFIGURAÇÃO VR", GUILayout.Height(42)))
        {
            MAXSMORRAInstaller.Install();
        }

        EditorGUILayout.Space(8);

        if (GUILayout.Button("3. CARREGAR / ORGANIZAR KAYKIT", GUILayout.Height(42)))
        {
            KayKitAssetOrganizer.Organize();
        }

        EditorGUILayout.Space(12);
        EditorGUILayout.HelpBox(
            "Ordem sugerida: atualizar arquivos → instalar menu e cenas VR → organizar KayKit. Se o Unity pedir para aguardar a compilação, espere antes de executar a próxima etapa.",
            MessageType.Warning);
    }

    private void DrawApkTab()
    {
        EditorGUILayout.LabelField("Build Android / Meta Quest", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Esta etapa é independente da preparação. Ela configura o projeto e inicia a geração do APK Android para Meta Quest.",
            MessageType.Info);

        if (GUILayout.Button("GERAR APK DO MAXSMORRA", GUILayout.Height(54)))
        {
            if (EditorUtility.DisplayDialog(
                "Gerar APK MAXSMORRA",
                "Iniciar a preparação e a compilação Android? O processo pode levar alguns minutos.",
                "Gerar APK",
                "Cancelar"))
            {
                MAXSMORRASetupAndBuild.PrepareAndBuildFromEditor();
            }
        }

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Saída esperada: Builds/Android/MAXSMORRA.apk", EditorStyles.wordWrappedLabel);
        EditorGUILayout.LabelField("Para geração automatizada fora do Editor, continue usando GERAR_APK_2_CLIQUES.bat na pasta raiz do projeto.", EditorStyles.wordWrappedLabel);
    }
}
#endif
