using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// The tone curve of our own drawn (#1113): a screen pass on URP's Render Graph before the post-processing, on the picture still past white, through ToneCurve.shader (the glow then starts at ToneCurve.GlowFrom, GlowShown). Added to the URP renderer by the scene builder (CloudsPart).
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
        if (material == null || renderingData.cameraData.cameraType != CameraType.Game || CloudFeature.DepthAlone(renderingData.cameraData.camera)) return;
        material.SetFloat(KneeId, ToneCurve.Knee);
        material.SetFloat(SpreadId, ToneCurve.WhiteSpread);
        material.SetKeyword(new LocalKeyword(shader, "NIGHT_EYE"), DarkNights.Switched && Shader.GetGlobalVector(Sky.NightEyeId).x > 0f);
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
            desc.msaaSamples = MSAASamples.None;
            var curved = renderGraph.CreateTexture(desc);
            using (var curve = renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source, curved, material, 0), "Tone curve", returnBuilder: true, file: nameof(ToneCurveFeature)))
                if (resources.cameraDepthTexture.IsValid()) curve.UseTexture(resources.cameraDepthTexture);
            resources.cameraColor = curved;
        }
    }
}
