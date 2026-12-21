using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public sealed class ConsoleSetup : IPreprocessBuildWithReport
{
    private const string Destination = "Assets/Resources/DebugConsole.prefab";
    public int callbackOrder { get { return 0; } }

    static ConsoleSetup()
    {
        EditorApplication.delayCall += () => Configure(false);
    }

    [MenuItem("Tools/Tactics/Configure console")]
    public static void ConfigureMenu() { Configure(true); }

    private static bool Configure(bool report)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(Destination) != null) return true;
        foreach (string path in AssetDatabase.GetAllAssetPaths())
        {
            if (!path.StartsWith("Packages/com.yasirkula.ingamedebugconsole/", StringComparison.OrdinalIgnoreCase) ||
                !path.EndsWith("/IngameDebugConsole.prefab", StringComparison.OrdinalIgnoreCase)) continue;
            if (AssetDatabase.CopyAsset(path, Destination))
            {
                AssetDatabase.SaveAssets();
                Debug.Log("In-game debug console configured.");
                return true;
            }
        }
        if (report) Debug.LogWarning("Ingame Debug Console package or prefab not found. Check Package Manager.");
        return false;
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (!Configure(true)) throw new BuildFailedException("Ingame Debug Console prefab is missing.");
    }

    [MenuItem("Tools/Tactics/Build current platform")]
    public static void Build()
    {
        if (!Configure(true)) return;
        string folder = EditorUtility.SaveFolderPanel("Choose build folder", "", "TacticsBuild");
        if (string.IsNullOrEmpty(folder)) return;
        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        string name = target == BuildTarget.StandaloneOSX ? "Tactics.app" :
            target == BuildTarget.StandaloneWindows || target == BuildTarget.StandaloneWindows64 ? "Tactics.exe" : "Tactics";
        BuildReport result = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Tactics.unity" },
            System.IO.Path.Combine(folder, name), target, BuildOptions.None);
        Debug.Log("Build result: " + result.summary.result);
    }
}
