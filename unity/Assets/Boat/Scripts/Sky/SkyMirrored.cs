using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// The sky as the water and all that shines mirrors it: a new picture of it is taken round the eye every two seconds (Sky.cs), and what is shown goes over to each in a second and a half. Shown at once, the sea grew a sixth darker in one frame under an eye that flew fast through the clouds.
public sealed class SkyMirrored : System.IDisposable
{
    public const float GoesOver = 1.4f, Every = 1f / 40f;

    const int Side = 128, Squares = 8, Faces = 6;

    static readonly Vector3 OutOfSight = new(0f, -50000f, 0f);

    static readonly int BeforeId = Shader.PropertyToID("_SkyBefore"), TakenId = Shader.PropertyToID("_SkyTaken"), ShownId = Shader.PropertyToID("_SkyShown"), SideId = Shader.PropertyToID("_ShownSide"), LevelId = Shader.PropertyToID("_ShownLevel"),
        ShareId = Shader.PropertyToID("_ShownShare");

    readonly RenderTexture from = Made("Sky mirrored before", TextureDimension.Cube), shown = Made("Sky mirrored", TextureDimension.Cube), drawn = Made("Sky mirrored, drawn", TextureDimension.Tex2DArray);
    readonly ReflectionProbe shows;
    readonly ComputeShader compute;
    readonly int kernel;
    float over = 1f, sinceDrawn;
    bool known;

    public bool Settled => over >= 1f;

    public static float Share(float over) => Mathf.SmoothStep(0f, 1f, over);

    Texture taken;

    public SkyMirrored(ComputeShader compute, ReflectionProbe takes)
    {
        this.compute = compute;
        var go = new GameObject("Sky mirrored") { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(takes.transform.parent, false);
        shows = go.AddComponent<ReflectionProbe>();
        shows.mode = ReflectionProbeMode.Custom;
        (shows.size, shows.importance) = (takes.size, takes.importance);
        shows.enabled = false;
        (takes.size, takes.center) = (Vector3.one, OutOfSight);
        kernel = compute.FindKernel("GoOver");
    }

    static RenderTexture Made(string name, TextureDimension dimension)
    {
        var made = new RenderTexture(Side, Side, 0, GraphicsFormat.R16G16B16A16_SFloat)
        {
            name = name, dimension = dimension, volumeDepth = dimension == TextureDimension.Cube ? 1 : Faces, useMipMap = true, autoGenerateMips = false, enableRandomWrite = dimension != TextureDimension.Cube, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave,
        };
        made.Create();
        return made;
    }

    public void Took(ReflectionProbe takes)
    {
        taken = takes.realtimeTexture;
        shows.transform.position = takes.transform.position;
        if (taken == null) return;
        if (known) Graphics.CopyTexture(shown, from);
        over = known ? 0f : 1f;
        if (known) return;
        known = true;
        Draw();
        shows.customBakedTexture = shown;
        shows.enabled = true;
    }

    public void Onward(float seconds)
    {
        if (Settled || taken == null) return;
        over = Mathf.Min(over + seconds / GoesOver, 1f);
        sinceDrawn += seconds;
        if (sinceDrawn < Every && !Settled) return;
        Draw();
    }

    void Draw()
    {
        sinceDrawn = 0f;
        compute.SetTexture(kernel, BeforeId, over >= 1f ? taken : from);
        compute.SetTexture(kernel, TakenId, taken);
        compute.SetFloat(ShareId, Share(over));
        for (int level = 0; level < shown.mipmapCount; level++)
        {
            int side = Mathf.Max(Side >> level, 1), squares = (side + Squares - 1) / Squares;
            compute.SetInt(SideId, side);
            compute.SetInt(LevelId, level);
            compute.SetTexture(kernel, ShownId, drawn, level);
            compute.Dispatch(kernel, squares, squares, 1);
            for (int face = 0; face < Faces; face++) Graphics.CopyTexture(drawn, face, level, shown, face, level);
        }
        shown.IncrementUpdateCount();
    }

    public void Dispose()
    {
        if (shows != null) Object.DestroyImmediate(shows.gameObject);
        foreach (var made in new[] { from, shown, drawn })
        {
            if (made == null) continue;
            made.Release();
            Object.DestroyImmediate(made);
        }
    }
}
