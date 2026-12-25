using System.Collections.Generic;
using UnityEngine;

// The material a draw of many trees, palms or cliffs takes (#1647): as it is while everything in the draw is shown whole, and its twin that leaves dots out (STAND_IN_FADES) only while something in it fades. A shader that may leave a dot out costs the graphics card every leaf that lies behind another, drawn or not, so the word is compiled in for the half second it is needed and for no other.
public static class StandInFades
{
    public const string Word = "STAND_IN_FADES";

    static readonly Dictionary<Material, Material> twins = new();

    public static Material Of(Material whole, bool fades)
    {
        if (!fades || whole == null) return whole;
        if (!twins.TryGetValue(whole, out var twin) || twin == null) twins[whole] = twin = new Material(whole) { hideFlags = HideFlags.DontSave };
        twin.CopyPropertiesFromMaterial(whole);
        twin.EnableKeyword(Word);
        return twin;
    }

    public static void LetGo(Material whole)
    {
        if (ReferenceEquals(whole, null) || !twins.Remove(whole, out var twin) || twin == null) return;
        if (Application.isPlaying) Object.Destroy(twin);
        else Object.DestroyImmediate(twin);
    }
}
