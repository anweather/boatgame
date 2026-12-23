using UnityEngine;
using UnityEngine.Rendering;

// The light through the leaves as every shader of a leaf reads it (Shaders/LeafLight.hlsl, #1122), written by the sky each frame from the true sun's height (LeafLight.Shown). With the look off its keyword is off, and a leaf's shader has none of it.
public static class LeafLightShown
{
    static readonly int Id = Shader.PropertyToID("_LeafLight");

    static readonly GlobalKeyword Lit = GlobalKeyword.Create("LEAF_LIT");

    static bool lit;

    public static void Set(float sunY)
    {
        bool on = LeafLight.Strength > 0f;
        if (on != lit) Shader.SetKeyword(Lit, lit = on);
        if (on) Shader.SetGlobalVector(Id, LeafLight.Shown(LeafLight.Strength, sunY));
    }
}
