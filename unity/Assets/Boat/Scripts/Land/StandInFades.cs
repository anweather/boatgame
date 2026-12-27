using System.Collections.Generic;
using UnityEngine;

// The material a draw of many trees, palms or cliffs takes (#1647): as it is while everything in the draw is shown whole, and its twin that leaves dots out (STAND_IN_FADES) only while something in it fades. A shader that may leave a dot out costs the graphics card every leaf that lies behind another, drawn or not, so the word is compiled in for the half second it is needed and for no other. The twin takes its original's numbers once a frame, however many draws ask for it: each copying costs the processor some hundredths of a millisecond.
public static class StandInFades
{
    public const string Word = "STAND_IN_FADES";

    sealed class Twin
    {
        public Material material;
        public int copiedAt = -1;
    }

    static readonly Dictionary<Material, Twin> twins = new();

    public static Material Of(Material whole, bool fades)
    {
        if (!fades || whole == null) return whole;
        if (!twins.TryGetValue(whole, out var twin)) twins[whole] = twin = new Twin();
        bool made = twin.material == null;
        if (made) twin.material = new Material(whole) { hideFlags = HideFlags.DontSave };
        if (!made && Application.isPlaying && twin.copiedAt == GameClock.Frame) return twin.material;
        twin.copiedAt = GameClock.Frame;
        twin.material.CopyPropertiesFromMaterial(whole);
        twin.material.EnableKeyword(Word);
        return twin.material;
    }

    public static void LetGo(Material whole)
    {
        if (ReferenceEquals(whole, null) || !twins.Remove(whole, out var twin) || twin.material == null) return;
        if (Application.isPlaying) Object.Destroy(twin.material);
        else Object.DestroyImmediate(twin.material);
    }
}
