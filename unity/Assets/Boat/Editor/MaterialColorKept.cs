using UnityEditor;
using UnityEngine;

// Before a material is saved, its old _Color is written as its _BaseColor is stored (T41): URP's Lit sets _Color from _BaseColor each time the material is imported, through a sum that rounds by the machine, so without this a save after a scene rebuild or a build wrote numbers like 0.35999998 on the Mac and 0.36 on the PC.
public class MaterialColorKept : AssetModificationProcessor
{
    public const string Kept = "_Color", From = "_BaseColor";

    static string[] OnWillSaveAssets(string[] paths)
    {
        foreach (string path in paths)
        {
            if (!path.EndsWith(".mat", System.StringComparison.OrdinalIgnoreCase)) continue;
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) Keep(material);
        }
        return paths;
    }

    public static bool Keep(Material material)
    {
        var colors = new SerializedObject(material).FindProperty("m_SavedProperties.m_Colors");
        if (colors == null) return false;
        SerializedProperty kept = null, from = null;
        for (int i = 0; i < colors.arraySize; i++)
        {
            var pair = colors.GetArrayElementAtIndex(i);
            string name = pair.FindPropertyRelative("first").stringValue;
            if (name == Kept) kept = pair.FindPropertyRelative("second");
            else if (name == From) from = pair.FindPropertyRelative("second");
        }
        if (kept == null || from == null || kept.colorValue.Equals(from.colorValue)) return false;
        kept.colorValue = from.colorValue;
        kept.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        return true;
    }
}
