using UnityEngine;

// The nearest peak's cloud handed to what stands in it (PeakCloud.hlsl, D20) and to the tone curve (PeakCapForm.hlsl): the one writer of where it lies, of the noise it is made of and of the light on it. The sky fills it; land, trees, falling water and the far islands read it.
public static class PeakCloudShown
{
    public static readonly int CapId = Shader.PropertyToID("_PeakCap"), AtId = Shader.PropertyToID("_PeakCapAt"), WayId = Shader.PropertyToID("_PeakCapWay"), ReachId = Shader.PropertyToID("_PeakCapReach");
    static readonly int StuffId = Shader.PropertyToID("_PeakStuff"), SunId = Shader.PropertyToID("_PeakSun"), ToSunId = Shader.PropertyToID("_PeakToSun"), OverId = Shader.PropertyToID("_PeakOver"), UnderId = Shader.PropertyToID("_PeakUnder");

    public static void Lies(Vector4 cap, Vector4 at, Vector4 way, Vector4 reach)
    {
        Shader.SetGlobalVector(CapId, cap);
        Shader.SetGlobalVector(AtId, at);
        Shader.SetGlobalVector(WayId, way);
        Shader.SetGlobalVector(ReachId, reach);
    }

    public static void None() => Lies(Vector4.zero, Vector4.zero, Vector4.zero, Vector4.zero);

    public static void Stuff(Texture noise) => Shader.SetGlobalTexture(StuffId, noise);

    public static void Lit(Vector3 toSun, float density, Vector3 sun, float sunLeft, Vector3 over, Vector3 under)
    {
        Shader.SetGlobalVector(ToSunId, new Vector4(toSun.x, toSun.y, toSun.z, density));
        Shader.SetGlobalVector(SunId, new Vector4(sun.x, sun.y, sun.z, sunLeft));
        Shader.SetGlobalVector(OverId, over);
        Shader.SetGlobalVector(UnderId, under);
    }
}
