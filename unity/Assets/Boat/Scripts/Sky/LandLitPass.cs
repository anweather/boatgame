using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

// The green under an island's cloud laid over the drawn sky (#1109, -find-the-way; LandUnder, Shaders/LandLit.hlsl): a pass of its own after the sky and before the sea, put in only while an island's lit cloud is near and seen from below, so that without it nothing is drawn and nothing asked.
public sealed class LandLitPass : ScriptableRenderPass
{
    public const int Index = 12;
    public static readonly bool On = CommandLine.Has(LandUnder.Flag);

    static readonly int CloudsId = Shader.PropertyToID("_CloudsOver"), SeenId = Shader.PropertyToID("_LandLitSeen"), UnderId = Shader.PropertyToID("_CloudLandUnder"), HighId = Shader.PropertyToID("_LandLitHigh");
    static readonly Vector4[] unders = new Vector4[4];
    static readonly MaterialPropertyBlock Inputs = new();

    Material material;
    System.Func<(RTHandle clouds, TextureHandle seen)> drawn;

    class Data
    {
        public Material material;
        public TextureHandle clouds, seen;
    }

    public LandLitPass() => renderPassEvent = RenderPassEvent.AfterRenderingSkybox;

    public static void Lay(int k, Vector4 under, float share)
    {
        unders[k] = new Vector4(under.x, under.y, under.z, under.w * share);
    }

    static bool AnyLit()
    {
        foreach (var u in unders)
            if (u.w > 0.004f) return true;
        return false;
    }

    public static void Put(ref LandLitPass pass, ScriptableRenderer renderer, Material material, System.Func<(RTHandle clouds, TextureHandle seen)> latest, float eye, float foot)
    {
        if (!On || !AnyLit() || eye >= foot) return;
        pass ??= new LandLitPass();
        pass.material = material;
        pass.drawn = latest;
        renderer.EnqueuePass(pass);
    }

    public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
    {
        var (latest, seen) = drawn();
        if (latest == null || !seen.IsValid()) return;
        var resources = frameData.Get<UniversalResourceData>();
        using var builder = renderGraph.AddRasterRenderPass<Data>("Clouds: lit by their island", out var data, file: nameof(LandLitPass));
        data.material = material;
        data.clouds = renderGraph.ImportTexture(latest);
        data.seen = seen;
        builder.UseTexture(data.clouds, AccessFlags.Read);
        builder.UseTexture(data.seen, AccessFlags.Read);
        builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
        builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.Read);
        builder.SetRenderFunc((Data d, RasterGraphContext ctx) =>
        {
            Inputs.Clear();
            Inputs.SetTexture(CloudsId, (Texture)(RTHandle)d.clouds);
            Inputs.SetTexture(SeenId, (Texture)(RTHandle)d.seen);
            Inputs.SetVectorArray(UnderId, unders);
            Inputs.SetFloat(HighId, LandUnder.FootHigh);
            ctx.cmd.DrawProcedural(Matrix4x4.identity, d.material, Index, MeshTopology.Triangles, 3, 1, Inputs);
        });
    }
}
