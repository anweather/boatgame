using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The glow is the only post-processing (B420): no render pipeline asset brings a volume profile of its own (URP's sample one tonemapped, vignetted and blurred every frame once X36 turned post-processing on), and the project's default profile tonemaps, vignettes and blurs nothing, so a colour passes through untouched but for the glow.
public class GlowAloneTests
{
    static IEnumerable<UniversalRenderPipelineAsset> Pipelines()
    {
        if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset main) yield return main;
        for (int i = 0; i < QualitySettings.count; i++)
            if (QualitySettings.GetRenderPipelineAssetAt(i) is UniversalRenderPipelineAsset level) yield return level;
    }

    [Test]
    public void NoPipelineBringsAProfileOfItsOwn()
    {
        foreach (var pipeline in Pipelines())
            Assert.IsNull(pipeline.volumeProfile, pipeline.name);
    }

    [Test]
    public void TheDefaultProfileGradesNothing()
    {
        var profile = VolumeManager.instance.globalDefaultProfile;
        if (profile == null) Assert.Ignore("no default profile here");
        if (profile.TryGet<Tonemapping>(out var tone)) Assert.AreEqual(TonemappingMode.None, tone.mode.value);
        if (profile.TryGet<Vignette>(out var vignette)) Assert.AreEqual(0f, vignette.intensity.value);
        if (profile.TryGet<MotionBlur>(out var blur)) Assert.AreEqual(0f, blur.intensity.value);
        if (profile.TryGet<ColorAdjustments>(out var adjust))
        {
            Assert.AreEqual(0f, adjust.postExposure.value);
            Assert.AreEqual(0f, adjust.contrast.value);
            Assert.AreEqual(0f, adjust.saturation.value);
        }
        if (profile.TryGet<Bloom>(out var bloom)) Assert.AreEqual(0f, bloom.intensity.value);
    }
}
