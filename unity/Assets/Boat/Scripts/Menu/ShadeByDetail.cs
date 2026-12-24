using UnityEngine;
using UnityEngine.Rendering.Universal;

// What low detail leaves out of the shade (#1647): URP's soft shade in corners, with the whole first drawing of depth and slopes that only it needs, two of the sun's four rings of shadow, and of what is left the last of its reach (LowReach) and half its picture's side (LowDots). The build holds only shaders that ask for the soft shade (URP leaves the others out when every renderer has it), so with it off they are handed a white picture: no shade anywhere. Middle detail on a weak graphics card, and any with -shade-light (ShadeChoice), goes without the soft shade and the two rings, and keeps the reach and the dots; the rest draw all of it as the pipeline's asset says.
public static class ShadeByDetail
{
    public const int LowCascades = 2;
    public const float LowReach = 0.7f, LowDots = 0.5f;
    public const string LightFlag = "-shade-light";
    const string AsksForShade = "_SCREEN_SPACE_OCCLUSION";

    static readonly int ShadeId = Shader.PropertyToID("_ScreenSpaceOcclusionTexture"), ShadeParamId = Shader.PropertyToID("_AmbientOcclusionParam");

    static (int cascades, float reach, int dots) given;
    static ShadeDrawn now;

    public static ShadeDrawn Asked => ShadeChoice.For(Settings.Detail, Settings.DetailGiven, SettingsApplied.WeakCard, CommandLine.Has(LightFlag));

    public static void Apply(UniversalRenderPipelineAsset urp, ShadeDrawn to)
    {
        if (to == now) return;
        if (now == ShadeDrawn.Whole) given = (urp.shadowCascadeCount, urp.shadowDistance, urp.mainLightShadowmapResolution);
        now = to;
        bool light = now != ShadeDrawn.Whole, low = now == ShadeDrawn.Low;
        urp.shadowCascadeCount = light ? Mathf.Min(LowCascades, given.cascades) : given.cascades;
        urp.shadowDistance = low ? given.reach * LowReach : given.reach;
        urp.mainLightShadowmapResolution = low ? (int)(given.dots * LowDots) : given.dots;
        foreach (var renderer in urp.rendererDataList)
            foreach (var feature in renderer.rendererFeatures)
                if (feature is ScreenSpaceAmbientOcclusion) feature.SetActive(!light);
        if (light)
        {
            Shader.SetGlobalTexture(ShadeId, Texture2D.whiteTexture);
            Shader.SetGlobalVector(ShadeParamId, Vector4.zero);
            Shader.EnableKeyword(AsksForShade);
        }
        else Shader.DisableKeyword(AsksForShade);
    }
}
