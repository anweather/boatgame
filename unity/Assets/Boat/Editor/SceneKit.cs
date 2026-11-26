// What every scene part makes its things with (R02): a material in the boat's folder made or brought up to date, a painted texture saved as a repeating PNG and loaded back, a motion out of a model file, a folder made if missing.
using UnityEditor;
using UnityEngine;

public static class SceneKit
{
    public const string Folder = "Assets/Boat";

    public static Shader Lit() => Shader.Find("Universal Render Pipeline/Lit");

    public static Shader Kit() => Shader.Find("Boat/Kit");

    public static Shader Palm() => Shader.Find("Boat/Palm");

    public static Material Mat(string name, Shader shader, Color color, float smoothness = 0.3f, Texture2D texture = null)
    {
        string path = $"{Folder}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = shader;
        if (shader != null && shader.name == "Boat/Kit") m.SetShaderPassEnabled("MotionVectors", false);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", texture);
        EditorUtility.SetDirty(m);
        return m;
    }

    public static Texture2D Tex(Texture2D painted, bool clampUp = false)
    {
        string path = $"{Folder}/Textures/{painted.name}.png";
        System.IO.File.WriteAllBytes(path, painted.EncodeToPNG());
        Object.DestroyImmediate(painted);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        if (clampUp) importer.wrapModeV = TextureWrapMode.Clamp;
        importer.anisoLevel = 4;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    public static AnimationClip Clip(string path)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is AnimationClip clip && !clip.name.StartsWith("__preview__")) return clip;
        return null;
    }

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }
}
