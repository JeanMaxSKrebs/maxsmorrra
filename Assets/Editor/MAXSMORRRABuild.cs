#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine;

public static class MAXSMORRABuild
{
    [MenuItem("MAXSMORRRA/Build/Windows EXE")]
    public static void BuildWindows()
    {
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/MAXSMORRA.exe");
    }

    [MenuItem("MAXSMORRRA/Build/Meta Quest APK")]
    public static void BuildAndroid()
    {
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.Mono2x);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        Build(BuildTarget.Android, BuildTargetGroup.Android, "Builds/Android/MAXSMORRA.apk");
    }

    static void Build(BuildTarget target, BuildTargetGroup group, string outputPath)
    {
        string[] scenes = { "Assets/Scenes/00_Introduction.unity", "Assets/Scenes/01_MainMenu.unity", "Assets/Scenes/02_DungeonBuilder.unity", "Assets/Scenes/SampleScene.unity" };
        string[] existingScenes = System.Array.FindAll(scenes, scene => File.Exists(scene));

        if (existingScenes.Length == 0)
        {
            Debug.LogError("Nenhuma cena MAXSMORRA encontrada. Execute o instalador primeiro.");
            return;
        }

        EditorBuildSettings.scenes = System.Array.ConvertAll(existingScenes, scene => new EditorBuildSettingsScene(scene, true));
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        EditorUserBuildSettings.SwitchActiveBuildTarget(group, target);

        if (target == BuildTarget.Android)
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        }

        BuildReport report = BuildPipeline.BuildPlayer(existingScenes, outputPath, target == BuildTarget.Android ? BuildTarget.Android : BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result == BuildResult.Succeeded)
            EditorUtility.DisplayDialog("MAXSMORRRA", "Build concluído:\n" + outputPath, "OK");
        else
            EditorUtility.DisplayDialog("MAXSMORRRA", "Build falhou: " + report.summary.result, "OK");
    }
}
#endif
