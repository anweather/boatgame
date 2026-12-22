using UnityEngine;
using UnityEngine.Rendering;

// The ambient light from the sky's reflection probe (Sky.cs): its cube projected into spherical harmonics on the graphics card and read back a few frames later, so the main thread never waits for the sky to be drawn again (DynamicGI.UpdateEnvironment did, 100 ms every 5 s). The haze under the horizon counts at Below of its light and the whole is brought back to the brightness it had (Kept), so open shade is lit mostly by the sky above: blue at noon, gold at dawn and dusk, and a room no darker; dimmed as the eye takes a fire's light (Dimmed, Sky.FireDim, X42); with -sun-bounce (#1114) the sun thrown back off the ground under the eye added as one more lobe (SunBounce).
public sealed class SkyAmbient : System.IDisposable
{
    const int Side = 64;
    public const float Below = 0.15f;
    readonly ComputeShader compute;
    readonly int kernel;
    ComputeBuffer sums;
    bool asked;

    static readonly int SkyId = Shader.PropertyToID("_Sky"), HarmonicsId = Shader.PropertyToID("_Harmonics"), SideId = Shader.PropertyToID("_Side"), BelowId = Shader.PropertyToID("_Below");
    static readonly float[] BandScale = SunBounce.BandScale;
    static readonly ISky sky = SkyInScene.Handed;
    static readonly float[] bounce = new float[3 * SunBounce.Bands];

    public SkyAmbient(ComputeShader compute)
    {
        this.compute = compute;
        kernel = compute.FindKernel("Project");
        sums = new ComputeBuffer(11, sizeof(float) * 4);
    }

    public bool Busy => asked;

    public void From(Texture cube)
    {
        if (asked || cube == null || sums == null) return;
        compute.SetTexture(kernel, SkyId, cube);
        compute.SetBuffer(kernel, HarmonicsId, sums);
        compute.SetInt(SideId, Side);
        compute.SetFloat(BelowId, Below);
        compute.Dispatch(kernel, 1, 1, 1);
        asked = true;
        AsyncGPUReadback.Request(sums, Read);
    }

    void Read(AsyncGPUReadbackRequest r)
    {
        asked = false;
        if (r.hasError || sums == null) return;
        var v = r.GetData<Vector4>();
        float norm = 4f * Mathf.PI / Mathf.Max(v[9].x, 1e-6f) * Kept(v[0], v[10]);
        var sh = new SphericalHarmonicsL2();
        for (int k = 0; k < 9; k++)
        {
            float s = norm * BandScale[k];
            sh[0, k] = v[k].x * s;
            sh[1, k] = v[k].y * s;
            sh[2, k] = v[k].z * s;
        }
        if (SunBounce.On) Bounced(ref sh);
        last = sh;
        known = true;
        RenderSettings.ambientProbe = sh * dim;
    }

    static void Bounced(ref SphericalHarmonicsL2 sh)
    {
        var sun = RenderSettings.sun;
        var eye = Camera.main;
        if (!sky.Here || sun == null || eye == null) return;
        var light = sun.color.linear * sun.intensity;
        var at = eye.transform.position;
        SunBounce.Lobe(Sky.SunDirection(sky.Hour, sky.Latitude), new Vector3(light.r, light.g, light.b), SunBounce.AlbedoAt(new Vector2(at.x, at.z)), bounce);
        for (int k = 0; k < SunBounce.Bands; k++)
        {
            sh[0, k] += bounce[k];
            sh[1, k] += bounce[SunBounce.Bands + k];
            sh[2, k] += bounce[2 * SunBounce.Bands + k];
        }
    }

    SphericalHarmonicsL2 last;
    bool known;
    float dim = 1f;

    public void Dimmed(float by)
    {
        if (Mathf.Abs(by - dim) < 0.005f) return;
        dim = by;
        if (known) RenderSettings.ambientProbe = last * dim;
    }

    public static float Kept(Vector3 dimmed, Vector3 belowSum)
    {
        var whole = dimmed + belowSum * 0.282095f * (1f - Below);
        float was = Luma(whole), now = Luma(dimmed);
        return now > 1e-6f ? was / now : 1f;
    }

    static float Luma(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    public void Dispose()
    {
        sums?.Release();
        sums = null;
    }
}
