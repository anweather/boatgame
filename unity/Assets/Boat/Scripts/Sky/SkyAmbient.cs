using UnityEngine;
using UnityEngine.Rendering;

// The ambient light from the sky's reflection probe (Sky.cs): its cube projected into spherical harmonics on the graphics card and read back a few frames later, so the main thread never waits for the sky to be drawn again (DynamicGI.UpdateEnvironment did, 100 ms every 5 s).
public sealed class SkyAmbient : System.IDisposable
{
    const int Side = 64;
    readonly ComputeShader compute;
    readonly int kernel;
    ComputeBuffer sums;
    bool asked;

    static readonly int SkyId = Shader.PropertyToID("_Sky"), HarmonicsId = Shader.PropertyToID("_Harmonics"), SideId = Shader.PropertyToID("_Side");
    static readonly float[] BandScale = { 0.2820f, 0.3256f, 0.3256f, 0.3256f, 0.2730f, 0.2730f, 0.0788f, 0.2730f, 0.1365f };

    public SkyAmbient(ComputeShader compute)
    {
        this.compute = compute;
        kernel = compute.FindKernel("Project");
        sums = new ComputeBuffer(10, sizeof(float) * 4);
    }

    public bool Busy => asked;

    public void From(Texture cube)
    {
        if (asked || cube == null || sums == null) return;
        compute.SetTexture(kernel, SkyId, cube);
        compute.SetBuffer(kernel, HarmonicsId, sums);
        compute.SetInt(SideId, Side);
        compute.Dispatch(kernel, 1, 1, 1);
        asked = true;
        AsyncGPUReadback.Request(sums, Read);
    }

    void Read(AsyncGPUReadbackRequest r)
    {
        asked = false;
        if (r.hasError || sums == null) return;
        var v = r.GetData<Vector4>();
        float norm = 4f * Mathf.PI / Mathf.Max(v[9].x, 1e-6f);
        var sh = new SphericalHarmonicsL2();
        for (int k = 0; k < 9; k++)
        {
            float s = norm * BandScale[k];
            sh[0, k] = v[k].x * s;
            sh[1, k] = v[k].y * s;
            sh[2, k] = v[k].z * s;
        }
        RenderSettings.ambientProbe = sh;
    }

    public void Dispose()
    {
        sums?.Release();
        sums = null;
    }
}
