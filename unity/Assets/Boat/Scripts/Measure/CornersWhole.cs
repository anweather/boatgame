using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The soft shade in corners worked out at the picture's whole size as before brief 602, with -corners-whole alone: for the PC to time what half its size is worth in one build. The size is a setting URP keeps to itself, so it is reached by its name.
public static class CornersWhole
{
    public const string Flag = "-corners-whole";
    const BindingFlags Kept = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CommandLine.Has(Flag) || GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp) return;
        int set = 0;
        foreach (var renderer in urp.rendererDataList)
            foreach (var feature in renderer.rendererFeatures)
                if (feature is ScreenSpaceAmbientOcclusion && Whole(feature)) set++;
        Debug.Log($"CORNERS worked out at the picture's whole size by {set} renderer(s)");
    }

    static bool Whole(ScriptableRendererFeature feature)
    {
        var settings = typeof(ScreenSpaceAmbientOcclusion).GetField("m_Settings", Kept)?.GetValue(feature);
        var half = settings?.GetType().GetField("Downsample", Kept);
        half?.SetValue(settings, false);
        return half != null;
    }
}
