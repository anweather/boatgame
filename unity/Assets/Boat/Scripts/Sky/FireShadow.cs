using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A big fire's one light casting shadows (X42, after Red Dead Redemption 2's campfires): soft, a little short of black so the night's own light still shows in them, and biased by the fire's own numbers rather than the pipeline's, so ground lying flat a metre under the flames does not shadow itself; its six faces at most 512 square (the pipeline's high tier, PC_RPAsset), so they fit the shadow atlas as they are and none is shrunk to fit. It also keeps which lights throw a shade of their own (Name, once each; 602), for what has been cut down to what the sun meets (VillageShade) is thrown whole while one of them reaches it: a fire looks at a house from below.
public static class FireShadow
{
    public const float Strength = 0.85f, NearPlane = 0.2f, Bias = 0.08f, NormalBias = 0.6f;

    public const string NoneFlag = "-no-fire-shadows";

    public static bool None { get; } = CommandLine.Has(NoneFlag);

    static readonly List<Light> named = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => named.Clear();

    public static void Name(Light light)
    {
        if (!named.Contains(light)) named.Add(light);
    }

    public static bool Reaches(Bounds what)
    {
        named.RemoveAll(gone);
        foreach (var light in named)
            if (light.isActiveAndEnabled && light.shadows != LightShadows.None && what.SqrDistance(light.transform.position) < light.range * light.range) return true;
        return false;
    }

    static readonly System.Predicate<Light> gone = light => light == null;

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
        Name(light);
    }
}
