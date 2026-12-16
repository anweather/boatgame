using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// The tone curve of our own drawn (#1113): with our own curve (the default, or -tonemap ours), a screen pass on URP's Render Graph before the post-processing, on the picture still past white, through ToneCurve.shader (the glow then starts at ToneCurve.GlowFrom, GlowShown.Curve); with any other curve it is not added. Added to the URP renderer by the scene builder (CloudsPart).
public class ToneCurveFeature : ScriptableRendererFeature
{
    static readonly int KneeId = Shader.PropertyToID("_ToneKnee"), SpreadId = Shader.PropertyToID("_ToneWhiteSpread");

    public Shader shader;

    Material material;
    CurvePass pass;

    public override void Create()
    {
        if (shader == null) shader = Shader.Find("Hidden/Boat/Tone Curve");
        if (shader != null && material == null) material = CoreUtils.CreateEngineMaterial(shader);
        pass ??= new CurvePass { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material == null || ToneCurve.Now != ToneCurve.Kind.Ours || renderingData.cameraData.cameraType != CameraType.Game) return;
        material.SetFloat(KneeId, ToneCurve.Knee);
        material.SetFloat(SpreadId, ToneCurve.WhiteSpread);
        pass.material = material;
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
        material = null;
    }

    class CurvePass : ScriptableRenderPass
    {
        public Material material;

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resources = frameData.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;
            var source = resources.activeColorTexture;
            var desc = renderGraph.GetTextureDesc(source);
            desc.name = "Tone curved";
            desc.clearBuffer = false;
            var curved = renderGraph.CreateTexture(desc);
            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source, curved, material, 0), "Tone curve");
            resources.cameraColor = curved;
        }
    }
}
