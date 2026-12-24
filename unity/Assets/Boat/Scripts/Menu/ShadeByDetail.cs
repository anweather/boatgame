using UnityEngine;
using UnityEngine.Rendering.Universal;

// What low detail leaves out of the shade (#1647): URP's soft shade in corners, with the whole first drawing of depth and slopes that only it needs, two of the sun's four rings of shadow, and of what is left the last of its reach (LowReach) and half its picture's side (LowDots). The build holds only shaders that ask for the soft shade (URP leaves the others out when every renderer has it), so with it off they are handed a white picture: no shade anywhere. Any other detail draws all of it as the pipeline's asset says.
public static class ShadeByDetail
{
    public const int LowCascades = 2;
    public const float LowReach = 0.7f, LowDots = 0.5f;
    const string AsksForShade = "_SCREEN_SPACE_OCCLUSION";

    static readonly int ShadeId = Shader.PropertyToID("_ScreenSpaceOcclusionTexture"), ShadeParamId = Shader.PropertyToID("_AmbientOcclusionParam");

    static (int cascades, float reach, int dots) given;
    static bool low;

    public static void Apply(UniversalRenderPipelineAsset urp, bool toLow)
    {
        if (toLow == low) return;
        low = toLow;
        if (low) given = (urp.shadowCascadeCount, urp.shadowDistance, urp.mainLightShadowmapResolution);
        urp.shadowCascadeCount = low ? Mathf.Min(LowCascades, given.cascades) : given.cascades;
        urp.shadowDistance = low ? given.reach * LowReach : given.reach;
        urp.mainLightShadowmapResolution = low ? (int)(given.dots * LowDots) : given.dots;
        foreach (var renderer in urp.rendererDataList)
            foreach (var feature in renderer.rendererFeatures)
                if (feature is ScreenSpaceAmbientOcclusion) feature.SetActive(!low);
        if (low)
        {
            Shader.SetGlobalTexture(ShadeId, Texture2D.whiteTexture);
            Shader.SetGlobalVector(ShadeParamId, Vector4.zero);
            Shader.EnableKeyword(AsksForShade);
        }
        else Shader.DisableKeyword(AsksForShade);
    }
}
