using UnityEngine;
using UnityEngine.Rendering.Universal;

// A big fire's one light casting shadows (X42, after Red Dead Redemption 2's campfires): soft, a little short of black so the night's own light still shows in them, and biased by the fire's own numbers rather than the pipeline's, so ground lying flat a metre under the flames does not shadow itself; its six faces at most 512 square (the pipeline's high tier, PC_RPAsset), so they fit the shadow atlas as they are and none is shrunk to fit.
public static class FireShadow
{
    public const float Strength = 0.85f, NearPlane = 0.2f, Bias = 0.08f, NormalBias = 0.6f;

    public const string NoneFlag = "-no-fire-shadows";

    public static bool None { get; } = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), NoneFlag) >= 0;

    public static void Cast(Light light, float strength = Strength)
    {
        if (None) return;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = strength;
        light.shadowNearPlane = NearPlane;
        light.shadowBias = Bias;
        light.shadowNormalBias = NormalBias;
        var data = light.GetUniversalAdditionalLightData();
        data.usePipelineSettings = false;
    }
}
