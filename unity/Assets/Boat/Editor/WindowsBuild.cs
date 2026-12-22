using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the sailing test for Windows into unity/Builds/Windows, or for the Mac into unity/Builds/Mac (not in git):
// the Editor's frame times mislead, so 60 frames a second is judged on a build (tools/measure/bench.mjs runs its benchmark).
public static class WindowsBuild
{
    public const string Exe = "Builds/Windows/Boat.exe";
    public const string MacApp = "Builds/Mac/Boat.app";
    public const string Version = "0.0.13";

    [MenuItem("Boat/Build Windows")]
    public static void Build() => Build("Windows", Exe, BuildTarget.StandaloneWindows64);

    public static void BuildDevelopment() => Build("Windows", Exe, BuildTarget.StandaloneWindows64, BuildOptions.Development);

    [MenuItem("Boat/Build Mac")]
    public static void BuildMac() => Build("Mac", MacApp, BuildTarget.StandaloneOSX);

    public const string MacIl2cppApp = "Builds/MacIl2cpp/Boat.app";
    public const string WindowsIl2cppExe = "Builds/WindowsIl2cpp/Boat.exe";

    [MenuItem("Boat/Build Mac IL2CPP (test)")]
    public static void BuildMacIl2cpp() => BuildIl2cpp("Mac IL2CPP", MacIl2cppApp, BuildTarget.StandaloneOSX);

    [MenuItem("Boat/Build Windows IL2CPP (test)")]
    public static void BuildWindowsIl2cpp() => BuildIl2cpp("Windows IL2CPP", WindowsIl2cppExe, BuildTarget.StandaloneWindows64);

    static void BuildIl2cpp(string machine, string path, BuildTarget target)
    {
        try { Build(machine, path, target, BuildOptions.None, ScriptingImplementation.IL2CPP); }
        finally { PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x); }
    }

    public static string[] Scenes()
    {
        var scenes = new System.Collections.Generic.List<string> { SailingTestBuilder.ScenePath };
        foreach (var s in ModuleScenes.All)
            if (System.IO.File.Exists(System.IO.Path.GetFullPath(s.Path))) scenes.Add(s.Path);
        return scenes.ToArray();
    }

    static void Build(string machine, string path, BuildTarget target, BuildOptions extra = BuildOptions.None, ScriptingImplementation backend = ScriptingImplementation.Mono2x)
    {
        PlayerSettings.enableFrameTimingStats = true;
        PlayerSettings.productName = "Boat";
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, backend);
        var options = new BuildPlayerOptions
        {
            scenes = Scenes(),
            locationPathName = path,
            target = target,
            options = extra,
        };
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        Debug.Log($"{machine} build: {s.result}, {s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0} s, {s.totalErrors} errors");
    }
}
