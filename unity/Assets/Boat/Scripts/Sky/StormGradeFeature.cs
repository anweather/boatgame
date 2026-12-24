using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// A storm's own light (B159, unity/docs/sky-and-light.md "A storm's own light"): a screen pass on URP's Render Graph that grades the game camera's picture cold and hard with a slight vignette by how near a storm is (Sky.GradeNow, SkyFigures.StormGrade); with no storm near it is not added at all, so a fair day's picture is untouched. Added to the URP renderer by the scene builder (CloudsPart).
public class StormGradeFeature : ScriptableRendererFeature
{
    public const float LeastGrade = 1f / 255f;
    public Shader shader;

    Material material;
    GradePass pass;

    public override void Create()
    {
        if (shader == null) shader = Shader.Find("Hidden/Boat/Storm Grade");
        if (shader != null && material == null) material = CoreUtils.CreateEngineMaterial(shader);
        pass ??= new GradePass { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material == null || Sky.GradeNow < LeastGrade || renderingData.cameraData.cameraType != CameraType.Game || CloudFeature.DepthAlone(renderingData.cameraData.camera)) return;
        pass.material = material;
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
        material = null;
    }

    class GradePass : ScriptableRenderPass
    {
        public Material material;

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resources = frameData.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;
            var source = resources.activeColorTexture;
            var desc = renderGraph.GetTextureDesc(source);
            desc.name = "Storm graded";
            desc.clearBuffer = false;
            desc.msaaSamples = MSAASamples.None;
            var graded = renderGraph.CreateTexture(desc);
            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source, graded, material, 0), "Storm grade", file: nameof(StormGradeFeature));
            resources.cameraColor = graded;
        }
    }
}
