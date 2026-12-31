using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A big fire's one light casting shadows (X42, after Red Dead Redemption 2's campfires): soft, a little short of black so the night's own light still shows in them, and biased by the fire's own numbers rather than the pipeline's, so ground lying flat a metre under the flames does not shadow itself; its six faces at most 512 square (the pipeline's high tier, PC_RPAsset), so they fit the shadow atlas as they are and none is shrunk to fit. It also keeps which lights throw a shade of their own (Name, once each; 602), for what has been cut down to what the sun meets (VillageShade) is thrown whole where one of them reaches it: a fire looks at a house from below. A fire that never moves (still) can have a shade worked out for it alone (614, FireShade): then the sun and the moon and every light that moves throw what is SunsOwn, that fire what is FiresOwn, and both all the rest, by Unity's shadow layers, which change nothing of what is lit.
public static class FireShadow
{
    public const float Strength = 0.85f, NearPlane = 0.2f, Bias = 0.08f, NormalBias = 0.6f;

    public const string NoneFlag = "-no-fire-shadows";

    public static bool None { get; } = CommandLine.Has(NoneFlag);

    public const uint Everything = 1u, SunsOwn = 1u << 4, FiresOwn = 1u << 5;

    static readonly List<(Light light, bool stands)> named = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => named.Clear();

    public static void Name(Light light, bool stands = false)
    {
        if (named.Exists(one => one.light == light)) return;
        named.Add((light, stands));
        Throws(light, Everything | SunsOwn);
    }

    public static void Throws(Light light, uint layers) => (light.GetUniversalAdditionalLightData().shadowRenderingLayers, light.GetUniversalAdditionalLightData().customShadowLayers) = (layers, true);

    public static Light StillIn(Bounds what) => named.Find(one => one.stands && one.light != null && what.Contains(one.light.transform.position)).light;

    public static bool Reaches(Bounds what, Light but = null)
    {
        named.RemoveAll(gone);
        foreach (var (light, _) in named)
            if (light != but && light.isActiveAndEnabled && light.shadows != LightShadows.None && what.SqrDistance(light.transform.position) < light.range * light.range) return true;
        return false;
    }

    static readonly System.Predicate<(Light light, bool stands)> gone = one => one.light == null;

    public static void Cast(Light light, float strength = Strength, bool stands = false)
    {
        if (None) return;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = strength;
        light.shadowNearPlane = NearPlane;
        light.shadowBias = Bias;
        light.shadowNormalBias = NormalBias;
        light.GetUniversalAdditionalLightData().usePipelineSettings = false;
        Name(light, stands);
    }
}
