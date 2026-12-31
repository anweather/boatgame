using UnityEngine;

// The light through the leaves as every shader of a leaf reads it (Shaders/LeafLight.hlsl, #1122), written by the sky each frame from the true sun's height (LeafLight.Shown); with the look left out (-not leaf-light) all of it is 0 and a leaf's shader skips it.
public static class LeafLightShown
{
    static readonly int Id = Shader.PropertyToID("_LeafLight"), DuskId = Shader.PropertyToID("_LeafDusk");

    public static void Set(float sunY)
    {
        Shader.SetGlobalVector(Id, LeafLight.Shown(LeafLight.Strength, sunY, WoodsAtDusk.On));
        Shader.SetGlobalVector(DuskId, LeafLight.Dusked(LeafLight.Strength, sunY, WoodsAtDusk.On));
    }
}
