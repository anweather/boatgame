using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the sailing test for Windows into unity/Builds/Windows (not in git): the Editor's frame
// times mislead, so 60 frames a second is judged on a build (tools/bench.sh runs its benchmark).
public static class WindowsBuild
{
    public const string Exe = "Builds/Windows/Boat.exe";
    /// <summary>The version a build carries (and its release is named by: tools/release.sh).</summary>
    public const string Version = "0.0.1";

    [MenuItem("Boat/Build Windows")]
    public static void Build()
    {
        PlayerSettings.enableFrameTimingStats = true;
        PlayerSettings.productName = "Boat";
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Boat/Scenes/SailingTest.unity" },
            locationPathName = Exe,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        Debug.Log($"Windows build: {s.result}, {s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0} s, {s.totalErrors} errors");
    }
}
