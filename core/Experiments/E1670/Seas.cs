using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A seed's sea as a crew without an arrow meets it (#1670): the made world's islands as the horizon census has them with home, the belts and the streams, and what of the land can be seen from a deck at an hour in an air: an island by the chart's own rule or standing out, and an island's day cloud as the sky draws it (the four nearest within 24 km).
public sealed class Seas
{
    public const float Clear = Air.ClearReach, Common = 42000f, Damp = Air.DampReach, Seen = 1.6094f;
    public const float Noticed = 0.0017f, StandsWide = 0.0087f, StandsHigh = 0.0035f, DarkFrom = 18.5f, DarkTo = 5.5f;

    public readonly int seed;
    public readonly List<Horizon.Spot> spots;
    public readonly SeaCurrents streams;
    public readonly WindBelts belts;
    readonly float[] over;
    public readonly bool[] everyCloud, cloudsBefore, clouds;

    public Seas(int seed)
    {
        this.seed = seed;
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        spots = Horizon.Spots(placed);
        var home = IslandPlan.Home(seed);
        var e = home.Extent;
        spots.Insert(0, new Horizon.Spot { at = home.centre, top = e.peak + Horizon.Trees, width = 2f * e.radius * Mathf.Sqrt(e.stretch) });
        var plans = placed.Select(p => MadeIslands.Outline(p)).ToArray();
        bool[] With(System.Func<IslandPlan, bool> cloud) => plans.Select(cloud).Prepend(true).ToArray();
        everyCloud = With(_ => true);
        cloudsBefore = With(p => p.peak * Mathf.InverseLerp(60f, 150f, Mathf.Max(p.radius, p.half * 0.6f)) >= 25f || Mathf.Max(p.radius, p.half * 0.6f) >= 220f);
        clouds = With(p => LandCloud.Stands(p.radius, p.peak));
        over = spots.Select(s => Mathf.Sqrt(2f * Horizon.WorldRadius * s.top)).ToArray();
        belts = new WindBelts(seed);
        streams = new SeaCurrents(belts, spots.Select(s => (s.at, s.width * 0.5f)));
    }

    public static bool Dark(float hour) => hour < DarkTo || hour > DarkFrom;

    public float Edge(int n, Vector2 eye) => Mathf.Max(1f, World.Distance(eye, spots[n].at) - spots[n].width * 0.5f);

    public bool Shows(int n, float d, float eyeHeight, float see) => d <= see && d <= Mathf.Sqrt(2f * Horizon.WorldRadius * eyeHeight) + over[n] && spots[n].width / d >= Noticed;

    public bool StandsOut(int n, float d, float eyeHeight, float see)
    {
        if (d > see || spots[n].width / d < StandsWide) return false;
        float past = Mathf.Max(0f, d - Mathf.Sqrt(2f * Horizon.WorldRadius * eyeHeight));
        return (spots[n].top - past * past / (2f * Horizon.WorldRadius)) / d > StandsHigh;
    }

    public static float CloudShare(float hour) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(9.5f, 13f, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(17.5f, 19.5f, hour)));
}
