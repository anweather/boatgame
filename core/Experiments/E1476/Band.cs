// A cliff band round a made island's high ground (#1476): at a height from the seed the ground steps up a few metres at once, so the slope above can't be walked straight up to; one or two breaks, each a ramp of scree as steep as a stair, on bearings away from every landing so the way up is found, not given.
using System.Collections.Generic;
using UnityEngine;

public sealed class Band
{
    public const float Rise = 6f, Sheer = 0.01f, RampLong = 14f, BreakHalf = 5f, BreakFade = 6f, AwayFromLandings = 100f;
    const int Salt = 13020;

    public readonly IslandShape shape;
    public readonly float level;
    public readonly List<float> breaks = new();
    public bool onlyNearALanding;

    public Band(IslandShape shape, IList<Landing> landings)
    {
        this.shape = shape;
        int seed = shape.recipe.seed;
        level = shape.recipe.peak * Mathf.Lerp(0.5f, 0.65f, Seeded.Unit(seed, Salt));
        int want = 1 + (Seeded.Unit(seed, Salt + 1) < 0.5f ? 1 : 0);
        for (int k = 0; k < 72 && breaks.Count < want; k++)
        {
            float b = Mathf.Repeat(Seeded.Unit(seed, Salt + 2) * 360f + k * 137.5f, 360f);
            bool clear = true;
            foreach (var l in landings) clear &= Mathf.Abs(Mathf.DeltaAngle(b, l.bearing)) >= (k < 36 ? AwayFromLandings : AwayFromLandings * 0.5f);
            foreach (var o in breaks) clear &= Mathf.Abs(Mathf.DeltaAngle(b, o)) >= 90f;
            if (clear) breaks.Add(b);
        }
        if (breaks.Count > 0) return;
        float far = 0f, best = 0f;
        for (float b = 0f; b < 360f; b += 5f)
        {
            float near = 180f;
            foreach (var l in landings) near = Mathf.Min(near, Mathf.Abs(Mathf.DeltaAngle(b, l.bearing)));
            if (near > best)
            {
                best = near;
                far = b;
            }
        }
        breaks.Add(far);
        onlyNearALanding = true;
    }

    public float InBreak(Vector2 p)
    {
        float r = p.magnitude;
        if (r < 1f) return 0f;
        float at = IslandShape.Bearing(p), most = 0f;
        foreach (float b in breaks)
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(at, b)) * Mathf.Deg2Rad * r;
            most = Mathf.Max(most, 1f - IslandShape.Edge(BreakHalf, BreakHalf + BreakFade, off));
        }
        return most;
    }

    public float Height(Vector2 p)
    {
        float h = shape.Natural(p);
        if (h <= 0f) return h;
        float slope = Mathf.Max(Land2.Slope(shape.Natural, p, 1f), 0.02f);
        float across = Mathf.Lerp(Sheer, RampLong * slope * 0.5f, InBreak(p));
        return h + Rise * IslandShape.Edge(level - across, level + across, h);
    }
}
