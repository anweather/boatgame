using UnityEngine;

// The clouds' wide fields drawn once into textures, so a look at a cloud reads each once instead of asking the noise for it (CloudPass.shader's passes of the same names, on the clouds' drifting map). For every sky (#1647, CloudBakes.hlsl): the flat slices of the noise that pull the weather and the sheets about, push the lumps and choose the kind of cloud. With the fluff on (CloudFluff, SkyCommon.hlsl PlainHeap) also where the gathered heaps stand and how high they swell over 120 km, and how far their places wander over 24 km. Drawn again when the graphics card has lost them or the fluff goes on or off.
public static class CloudFields
{
    public const int FieldsTexels = 1024, WanderTexels = 256, SliceTexels = CloudNoise.ShapeSize;

    const int FieldsPass = 5, WanderPass = 6, WarpPass = 7, PushPass = 8;

    static readonly int FieldsId = Shader.PropertyToID("_CloudFields"), WanderId = Shader.PropertyToID("_CloudWander"), WarpId = Shader.PropertyToID("_CloudWarp"), PushId = Shader.PropertyToID("_CloudPush");

    static RenderTexture fields, wander, warp, push;
    static bool fluffy;

    static bool Kept(RenderTexture t) => t != null && t.IsCreated();

    public static bool Made => Kept(warp) && Kept(push) && (!fluffy || Kept(fields) && Kept(wander));

    public static void Make(Material clouds, bool fluff)
    {
        if (fluff == fluffy && Made) return;
        fluffy = fluff;
        if (fluff)
        {
            Shader.SetGlobalTexture(FieldsId, fields = Drawn(fields, "Cloud fields", FieldsTexels, RenderTextureFormat.ARGBHalf, clouds, FieldsPass));
            Shader.SetGlobalTexture(WanderId, wander = Drawn(wander, "Cloud wander", WanderTexels, RenderTextureFormat.ARGBHalf, clouds, WanderPass));
        }
        Shader.SetGlobalTexture(WarpId, warp = Drawn(warp, "Cloud warp", SliceTexels, RenderTextureFormat.ARGBHalf, clouds, WarpPass));
        Shader.SetGlobalTexture(PushId, push = Drawn(push, "Cloud push", SliceTexels, RenderTextureFormat.ARGBHalf, clouds, PushPass));
    }

    public static void Again()
    {
        foreach (var t in new[] { fields, wander, warp, push })
            if (t != null) t.Release();
    }

    static RenderTexture Drawn(RenderTexture into, string name, int texels, RenderTextureFormat format, Material clouds, int pass)
    {
        if (into == null)
            into = new RenderTexture(texels, texels, 0, format, RenderTextureReadWrite.Linear)
            {
                name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };
        into.Create();
        Graphics.Blit(null, into, clouds, pass);
        return into;
    }
}
