using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the sailing test for Windows into unity/Builds/Windows, or for the Mac into unity/Builds/Mac (not in git):
// the Editor's frame times mislead, so 60 frames a second is judged on a build (tools/measure/bench.mjs runs its benchmark). A build has the shaders for none of the new looks, all of them and any other mix; those of one look alone too when SingleLooksAsked is set for it (tools/make/build.mjs --single-looks), for the next build alone, as DevelopmentAsked makes the next a development build (--development) and PlayedAsked one for the start files of a play build alone (--played); the first build after a change of mind makes its shaders' part again, for Unity keeps what it left out by the shaders alone.
public static class WindowsBuild
{
    public const string Exe = "Builds/Windows/Boat.exe";
    public const string MacApp = "Builds/Mac/Boat.app";
    public const string Version = "0.0.14";
    public const string SingleLooksDefine = "BOAT_SINGLE_LOOKS", SingleLooksAsked = "Boat.SingleLooks", SingleLooksBuilt = "Boat.SingleLooksBuilt", DevelopmentAsked = "Boat.DevelopmentAsked", MountainAsked = "Boat.Mountain", LowHazeAsked = "Boat.LowHaze", Direct3D12Asked = "Boat.Direct3D12", PlayedDefine = "BOAT_PLAYED", PlayedAsked = "Boat.Played";

    public static bool SingleLooks { get; private set; }

    public static bool Mountain { get; private set; }

    public static bool LowHaze { get; private set; }

    public static bool Played { get; private set; }

    [MenuItem("Boat/Build Windows")]
    public static void Build() => Build("Windows", Exe, BuildTarget.StandaloneWindows64);

    public static void BuildDevelopment() => Build("Windows", Exe, BuildTarget.StandaloneWindows64, BuildOptions.Development);

    [MenuItem("Boat/Build Mac")]
    public static void BuildMac() => Build("Mac", MacApp, BuildTarget.StandaloneOSX);

    public static string[] Scenes()
    {
        var scenes = new System.Collections.Generic.List<string> { SailingTestBuilder.ScenePath };
        foreach (var s in ModuleScenes.All)
            if (System.IO.File.Exists(System.IO.Path.GetFullPath(s.Path))) scenes.Add(s.Path);
        return scenes.ToArray();
    }

    static void Build(string machine, string path, BuildTarget target, BuildOptions extra = BuildOptions.None)
    {
        PlayerSettings.enableFrameTimingStats = true;
        PlayerSettings.productName = "Boat";
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        SingleLooks = SessionState.GetBool(SingleLooksAsked, false);
        SessionState.EraseBool(SingleLooksAsked);
        if (SessionState.GetBool(DevelopmentAsked, false)) extra |= BuildOptions.Development;
        SessionState.EraseBool(DevelopmentAsked);
        Mountain = SessionState.GetBool(MountainAsked, false);
        SessionState.EraseBool(MountainAsked);
        LowHaze = SessionState.GetBool(LowHazeAsked, true);
        SessionState.EraseBool(LowHazeAsked);
        Played = SessionState.GetBool(PlayedAsked, false);
        SessionState.EraseBool(PlayedAsked);
        bool newer = target == BuildTarget.StandaloneWindows64 && SessionState.GetBool(Direct3D12Asked, false);
        SessionState.EraseBool(Direct3D12Asked);
        string looks = (SingleLooks ? "single" : "whole") + (Mountain ? ", a mountain" : "") + (LowHaze ? ", low haze" : "") + (Played ? ", played" : "") + (newer ? ", Direct3D 12 alone" : "");
        if (EditorUserSettings.GetConfigValue(SingleLooksBuilt) != looks) extra |= BuildOptions.CleanBuildCache;
        EditorUserSettings.SetConfigValue(SingleLooksBuilt, looks);
        VariantsMet.Kept = VariantsMet.LeftOut = 0;
        var options = new BuildPlayerOptions
        {
            scenes = Scenes(),
            locationPathName = path,
            target = target,
            options = extra,
            extraScriptingDefines = System.Array.FindAll(new[] { SingleLooks ? SingleLooksDefine : null, Mountain ? CloudsBeforeLand.Define : null, LowHaze ? global::LowHaze.Define : null, Played ? PlayedDefine : null }, d => d != null),
        };
        VariantsMet.Kept = VariantsMet.LeftOut = 0;
        VariantsTold.Begin();
        using var list = new ShadersMetLeftOut(target, (extra & BuildOptions.Development) != 0);
        using var from = new BuiltFromKept();
        var apis = PlayerSettings.GetGraphicsAPIs(target);
        if (newer) PlayerSettings.SetGraphicsAPIs(target, new[] { UnityEngine.Rendering.GraphicsDeviceType.Direct3D12 });
        UnityEditor.Build.Reporting.BuildReport report;
        try { report = BuildPipeline.BuildPlayer(options); }
        finally
        {
            if (newer)
            {
                PlayerSettings.SetGraphicsAPIs(target, apis);
                AssetDatabase.SaveAssets();
            }
        }
        var s = report.summary;
        string told = $"Builds/shader-forms-{machine.ToLowerInvariant()}.txt";
        VariantsTold.Write(told);
        Debug.Log($"{machine} looks: {(SingleLooks ? "each by itself too (--single-looks)" : "none, all or mixed")}{(Mountain ? ", with the clouds before a mountain (--mountain)" : "")}{(LowHaze ? ", with haze that lies low (--low-haze)" : "")}{(Played ? ", for a play build's start files alone (--played)" : "")}; {VariantsMet.Kept} shader variants asked for, {VariantsMet.LeftOut} no player meets left out, by keyword in {told}");
        Debug.Log($"{machine} build: {s.result}, {s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0} s, {s.totalErrors} errors");
    }
}
