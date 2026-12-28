using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the sailing test for Windows into unity/Builds/Windows, or for the Mac into unity/Builds/Mac (not in git), the Mac's compiled ahead of time (IL2CPP, #1791: Mono on Apple's chips can fall when threads make first calls together; with Mono, to set beside it, when MonoAsked is set for the next build, tools/make/build.mjs --mono):
// the Editor's frame times mislead, so 60 frames a second is judged on a build (tools/measure/bench.mjs runs its benchmark). A build has the shaders for none of the new looks, all of them and any other mix; those of one look alone too when SingleLooksAsked is set for it (tools/make/build.mjs --single-looks), for the next build alone, as DevelopmentAsked makes the next a development build (--development); the first build after a change of mind makes its shaders' part again, for Unity keeps what it left out by the shaders alone.
public static class WindowsBuild
{
    public const string Exe = "Builds/Windows/Boat.exe";
    public const string MacApp = "Builds/Mac/Boat.app";
    public const string Version = "0.0.14";
    public const string SingleLooksDefine = "BOAT_SINGLE_LOOKS", SingleLooksAsked = "Boat.SingleLooks", SingleLooksBuilt = "Boat.SingleLooksBuilt", DevelopmentAsked = "Boat.DevelopmentAsked", MonoAsked = "Boat.MonoAsked";

    public static bool SingleLooks { get; private set; }

    [MenuItem("Boat/Build Windows")]
    public static void Build() => Build("Windows", Exe, BuildTarget.StandaloneWindows64);

    public static void BuildDevelopment() => Build("Windows", Exe, BuildTarget.StandaloneWindows64, BuildOptions.Development);

    [MenuItem("Boat/Build Mac")]
    public static void BuildMac()
    {
        bool mono = SessionState.GetBool(MonoAsked, false);
        SessionState.EraseBool(MonoAsked);
        try { Build("Mac", MacApp, BuildTarget.StandaloneOSX, BuildOptions.None, mono ? ScriptingImplementation.Mono2x : ScriptingImplementation.IL2CPP); }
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
        SingleLooks = SessionState.GetBool(SingleLooksAsked, false);
        SessionState.EraseBool(SingleLooksAsked);
        if (SessionState.GetBool(DevelopmentAsked, false)) extra |= BuildOptions.Development;
        SessionState.EraseBool(DevelopmentAsked);
        string looks = SingleLooks ? "single" : "whole";
        if (EditorUserSettings.GetConfigValue(SingleLooksBuilt) != looks) extra |= BuildOptions.CleanBuildCache;
        EditorUserSettings.SetConfigValue(SingleLooksBuilt, looks);
        VariantsMet.Kept = VariantsMet.LeftOut = 0;
        var options = new BuildPlayerOptions
        {
            scenes = Scenes(),
            locationPathName = path,
            target = target,
            options = extra,
            extraScriptingDefines = SingleLooks ? new[] { SingleLooksDefine } : new string[0],
        };
        VariantsMet.Kept = VariantsMet.LeftOut = 0;
        VariantsTold.Begin();
        using var list = new ShadersMetLeftOut(target);
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        string told = $"Builds/shader-forms-{machine.ToLowerInvariant()}.txt";
        VariantsTold.Write(told);
        Debug.Log($"{machine} looks: {(SingleLooks ? "each by itself too (--single-looks)" : "none, all or mixed")}; {VariantsMet.Kept} shader variants asked for, {VariantsMet.LeftOut} no player meets left out, by keyword in {told}");
        Debug.Log($"{machine} build: {s.result}, {s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0} s, {s.totalErrors} errors, {(backend == ScriptingImplementation.IL2CPP ? "compiled ahead (IL2CPP)" : "Mono")}");
    }
}
