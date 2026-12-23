using UnityEngine;

// The heaped clouds' wide fields drawn once into two textures: where the heaps stand and how high they swell over the clouds' 120 km map, and how far their places wander over 24 km, so a look at a fair sky's heap reads each once in place of eleven reads (CloudPass.shader Fields and Wander, read by SkyCommon.hlsl PlainHeap); asked for while the fluff is on (CloudFluff), and drawn again when the graphics card has lost them.
public static class CloudFields
{
    public const int FieldsTexels = 1024, WanderTexels = 256;

    const int FieldsPass = 5, WanderPass = 6;

    static readonly int FieldsId = Shader.PropertyToID("_CloudFields"), WanderId = Shader.PropertyToID("_CloudWander");

    static RenderTexture fields, wander;

    public static bool Made => fields != null && fields.IsCreated() && wander != null && wander.IsCreated();

    public static void Make(Material clouds)
    {
        if (Made) return;
        fields = Drawn(fields, "Cloud fields", FieldsTexels, clouds, FieldsPass);
        wander = Drawn(wander, "Cloud wander", WanderTexels, clouds, WanderPass);
        Shader.SetGlobalTexture(FieldsId, fields);
        Shader.SetGlobalTexture(WanderId, wander);
    }

    public static void Again()
    {
        if (fields != null) fields.Release();
        if (wander != null) wander.Release();
    }

    static RenderTexture Drawn(RenderTexture into, string name, int texels, Material clouds, int pass)
    {
        if (into == null)
            into = new RenderTexture(texels, texels, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };
        into.Create();
        Graphics.Blit(null, into, clouds, pass);
        return into;
    }
}
