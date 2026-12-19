// Builds the sailing test scene (U1; D1: scenes are made by builder scripts, never edited by hand): an empty scene, then every scene part each module brings (ScenePart, R02, D22), found by the builder itself and laid in their order (or a module scene's own list of them, ModuleScenes, R06); the file's ids made stable (T19). Run Boat > Build Sailing Test after changing a part; a module adds a part, and this file names none of them.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SailingTestBuilder
{
    const string Folder = SceneKit.Folder;
    public const string ScenePath = Folder + "/Scenes/SailingTest.unity";

    [MenuItem("Boat/Build Sailing Test")]
    public static void Build()
    {
        Lay(ScenePath);
        SceneKit.EnsureFolder(ModuleScenes.Folder);
        foreach (var s in LaidModules()) Lay(s.Path, s.Parts());
        var city = ModuleScenes.Named(CityScene.SceneName);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene(city.Path, true) };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    public static IEnumerable<ModuleScenes.Scene> LaidModules() => new[] { CityScene.SceneName, "CityWorkbench", ModuleScenes.TestGroundScene }.Select(ModuleScenes.Named);

    public static IEnumerable<string> Laid() => new[] { ScenePath }.Concat(LaidModules().Select(s => s.Path));

    public static List<ScenePart> Parts() => TypeCache.GetTypesDerivedFrom<ScenePart>()
        .Where(t => !t.IsAbstract)
        .Select(t => (ScenePart)Activator.CreateInstance(t))
        .Where(p => p.Wanted)
        .OrderBy(p => p.Order)
        .ThenBy(p => p.GetType().Name, StringComparer.Ordinal)
        .ToList();

    public static void Lay(string path) => Lay(path, Parts());

    public static void Lay(string path, List<ScenePart> parts)
    {
        SceneKit.EnsureFolder(Folder + "/Scenes");
        SceneKit.EnsureFolder(Folder + "/Materials");
        SceneKit.EnsureFolder(Folder + "/Textures");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var build = new SceneBuild();
        foreach (var part in parts) part.Lay(build);
        EditorSceneManager.SaveScene(scene, path);
        KeepIdsStable(path);
        if (path == ScenePath) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log($"Built {path}");
    }

    static void KeepIdsStable(string path)
    {
        var file = System.IO.Path.GetFullPath(path);
        var was = System.IO.File.ReadAllText(file);
        var made = SceneIds.Stable(was);
        if (made == was) return;
        System.IO.File.WriteAllText(file, made, new System.Text.UTF8Encoding(false));
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
    }
}
