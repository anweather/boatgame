using UnityEngine;

// The nearest peak's cloud handed to what stands in it (PeakCloud.hlsl, D20) and to the tone curve (PeakCapForm.hlsl): the one writer of where it lies, of the noise it is made of and of its light by direction. The sky fills it; land, trees, falling water and the far islands read it.
public static class PeakCloudShown
{
    public static readonly int CapId = Shader.PropertyToID("_PeakCap"), AtId = Shader.PropertyToID("_PeakCapAt"), WayId = Shader.PropertyToID("_PeakCapWay"), ReachId = Shader.PropertyToID("_PeakCapReach");
    static readonly int StuffId = Shader.PropertyToID("_PeakStuff"), DensityId = Shader.PropertyToID("_PeakDensity"), LightsId = Shader.PropertyToID("_PeakLights");

    public static void Lies(Vector4 cap, Vector4 at, Vector4 way, Vector4 reach)
    {
        Shader.SetGlobalVector(CapId, cap);
        Shader.SetGlobalVector(AtId, at);
        Shader.SetGlobalVector(WayId, way);
        Shader.SetGlobalVector(ReachId, reach);
    }

    public static void None() => Lies(Vector4.zero, Vector4.zero, Vector4.zero, Vector4.zero);

    public static void Stuff(Texture noise, float density)
    {
        Shader.SetGlobalTexture(StuffId, noise);
        Shader.SetGlobalFloat(DensityId, density);
    }

    public static void Lights(Texture byDirection) => Shader.SetGlobalTexture(LightsId, byDirection);
}
