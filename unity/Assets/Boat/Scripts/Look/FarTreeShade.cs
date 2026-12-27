using UnityEngine;

// How strong the soft shade of the trees past the real shadows is (#1766, Shaders/StandInShade.hlsl): within a crown, on the ground under it, and at what share of its usual distances it begins.
public static class FarTreeShade
{
    static readonly int ShadeId = Shader.PropertyToID("_FarTreeShade");

    public static void Set(float crown, float ground, float from) => Shader.SetGlobalVector(ShadeId, new Vector4(crown, ground, from, 0f));
}
