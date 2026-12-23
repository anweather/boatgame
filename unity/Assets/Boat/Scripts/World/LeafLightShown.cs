using UnityEngine;

// The light through the leaves as every shader of a leaf reads it (Shaders/LeafLight.hlsl, #1122), written by the sky each frame from the true sun's height (LeafLight.Shown). All 0, a leaf is lit as it was.
public static class LeafLightShown
{
    static readonly int Id = Shader.PropertyToID("_LeafLight");

    public static void Set(float sunY) => Shader.SetGlobalVector(Id, LeafLight.Shown(LeafLight.Strength, sunY));
}
