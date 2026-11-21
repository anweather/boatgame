using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

// Before Sky.mat is saved, the values the sky sets on it every frame (the cirrus) are put back as the file has them, so a scene rebuild, a build or an Editor opening leaves the file as it was (T27).
public class SkyMaterialKept : AssetModificationProcessor
{
    public const string SkyMaterialPath = "Assets/Boat/Materials/Sky.mat";
    public static readonly string[] DrivenEachFrame = { "_CirrusCover" };

    static string[] OnWillSaveAssets(string[] paths)
    {
        if (System.Array.IndexOf(paths, SkyMaterialPath) < 0 || !File.Exists(SkyMaterialPath)) return paths;
        var material = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);
        if (material == null) return paths;
        string onDisk = File.ReadAllText(SkyMaterialPath);
        foreach (string name in DrivenEachFrame)
            if (KeptValue(onDisk, name, out float kept)) material.SetFloat(name, kept);
        return paths;
    }

    public static bool KeptValue(string materialText, string name, out float value)
    {
        var m = Regex.Match(materialText, @"- " + Regex.Escape(name) + @": ([-+0-9.eE]+)");
        value = 0f;
        return m.Success && float.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
