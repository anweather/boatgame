using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The sky as the water and all that shines mirrors it: a new picture of it is taken round the eye every two seconds (Sky.cs), and what is shown goes over to each in a second and a half. Shown at once, the sea grew a sixth darker in one frame under an eye that flew fast through the clouds.
public sealed class SkyMirrored : System.IDisposable
{
    public const float GoesOver = 1.4f, Every = 1f / 40f;

    const int Side = 128, Squares = 8;

    static readonly int BeforeId = Shader.PropertyToID("_SkyBefore"), TakenId = Shader.PropertyToID("_SkyTaken"), ShownId = Shader.PropertyToID("_SkyShown"), SideId = Shader.PropertyToID("_ShownSide"), LevelId = Shader.PropertyToID("_ShownLevel"),
        ShareId = Shader.PropertyToID("_ShownShare");

    readonly RenderTexture taken = Cube("Sky taken"), from = Cube("Sky mirrored before"), shown = Cube("Sky mirrored");
    readonly ComputeShader compute;
    readonly int kernel;
    float over = 1f, sinceDrawn;
    bool known;

    public RenderTexture Taken => taken;

    public bool Settled => over >= 1f;

    public static float Share(float over) => Mathf.SmoothStep(0f, 1f, over);

    public SkyMirrored(ComputeShader compute)
    {
        this.compute = compute;
        kernel = compute.FindKernel("GoOver");
    }

    static RenderTexture Cube(string name)
    {
        var made = new RenderTexture(Side, Side, 0, GraphicsFormat.R16G16B16A16_SFloat)
        {
            name = name, dimension = UnityEngine.Rendering.TextureDimension.Cube, useMipMap = true, autoGenerateMips = false, enableRandomWrite = true, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave,
        };
        made.Create();
        return made;
    }

    public void Took(ReflectionProbe probe)
    {
        Graphics.CopyTexture(known ? shown : taken, from);
        over = known ? 0f : 1f;
        if (known) return;
        known = true;
        Draw();
        probe.realtimeTexture = shown;
    }

    public void Onward(float seconds)
    {
        if (Settled) return;
        over = Mathf.Min(over + seconds / GoesOver, 1f);
        sinceDrawn += seconds;
        if (sinceDrawn < Every && !Settled) return;
        Draw();
    }

    void Draw()
    {
        sinceDrawn = 0f;
        compute.SetTexture(kernel, BeforeId, from);
        compute.SetTexture(kernel, TakenId, taken);
        compute.SetFloat(ShareId, Share(over));
        for (int level = 0; level < shown.mipmapCount; level++)
        {
            int side = Mathf.Max(Side >> level, 1), squares = (side + Squares - 1) / Squares;
            compute.SetInt(SideId, side);
            compute.SetInt(LevelId, level);
            compute.SetTexture(kernel, ShownId, shown, level);
            compute.Dispatch(kernel, squares, squares, 1);
        }
        shown.IncrementUpdateCount();
    }

    public void Dispose()
    {
        foreach (var made in new[] { taken, from, shown })
        {
            if (made == null) continue;
            made.Release();
            Object.DestroyImmediate(made);
        }
    }
}
