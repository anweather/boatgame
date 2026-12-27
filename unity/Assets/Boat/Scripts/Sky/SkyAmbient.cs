using UnityEngine;
using UnityEngine.Rendering;

// The ambient light from the sky's reflection probe (Sky.cs): its cube projected into spherical harmonics on the graphics card and read back a few frames later, so the main thread never waits for the sky to be drawn again (DynamicGI.UpdateEnvironment did, 100 ms every 5 s). The haze under the horizon counts at Below of its light and the whole is brought back to the brightness it had (Kept), so open shade is lit mostly by the sky above: blue at noon, gold at dawn and dusk, and a room no darker (how much of it, ShadeKept, #1644); dimmed as the eye takes a fire's light (Dimmed, Sky.FireDim, X42).
public sealed class SkyAmbient : System.IDisposable
{
    const int Side = 64;
    public const float Below = 0.15f;
    readonly ComputeShader compute;
    readonly int kernel;
    ComputeBuffer sums;
    bool asked;

    static readonly int SkyId = Shader.PropertyToID("_Sky"), HarmonicsId = Shader.PropertyToID("_Harmonics"), SideId = Shader.PropertyToID("_Side"), BelowId = Shader.PropertyToID("_Below");
    static readonly float[] BandScale = { 0.2820f, 0.3256f, 0.3256f, 0.3256f, 0.2730f, 0.2730f, 0.0788f, 0.2730f, 0.1365f };

    public SkyAmbient(ComputeShader compute)
    {
        this.compute = compute;
        kernel = compute.FindKernel("Project");
        sums = new ComputeBuffer(11, sizeof(float) * 4);
    }

    public bool Busy => asked;

    public float ShadeLost => Mathf.Lerp(lostBefore, lostLast, SkyMirrored.Share(over));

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
        float kept = Kept(v[0], v[10]), norm = 4f * Mathf.PI / Mathf.Max(v[9].x, 1e-6f) * ShadeKept.Of(kept);
        (before, lostBefore) = known ? (Between(), ShadeLost) : (default, ShadeKept.Lost(kept));
        over = known ? 0f : 1f;
        lostLast = ShadeKept.Lost(kept);
        var sh = new SphericalHarmonicsL2();
        for (int k = 0; k < 9; k++)
        {
            float s = norm * BandScale[k];
            sh[0, k] = v[k].x * s;
            sh[1, k] = v[k].y * s;
            sh[2, k] = v[k].z * s;
        }
        last = sh;
        known = true;
        RenderSettings.ambientProbe = Shown();
    }

    SphericalHarmonicsL2 before, last;
    float over = 1f, lostBefore = 1f, lostLast = 1f;
    bool known;
    float dim = 1f;
    Vector3 tint = Vector3.one;

    public void Dimmed(float by, Vector3 tinted)
    {
        if (Mathf.Abs(by - dim) < 0.005f && (tinted - tint).sqrMagnitude < 2e-5f) return;
        dim = by;
        tint = tinted;
        if (known) RenderSettings.ambientProbe = Shown();
    }

    public void Onward(float seconds)
    {
        if (!known || over >= 1f) return;
        over = Mathf.Min(over + seconds / SkyMirrored.GoesOver, 1f);
        RenderSettings.ambientProbe = Shown();
    }

    SphericalHarmonicsL2 Between()
    {
        float k = SkyMirrored.Share(over);
        return before * (1f - k) + last * k;
    }

    SphericalHarmonicsL2 Shown()
    {
        var shown = Between() * dim;
        if (tint == Vector3.one) return shown;
        for (int c = 0; c < 3; c++)
            for (int k = 0; k < 9; k++) shown[c, k] *= tint[c];
        return shown;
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
