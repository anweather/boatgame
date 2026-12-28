using System;
using System.Linq;
using UnityEngine;

// The way ashore from a city of hulks (#1794): a narrow walk on casks from a corner of the walk round the outside to the nearest beach, over the shortest water that no ship or float lies in, its last section aground where one steps off onto the sand. A city whose shore is too far has none, and is told so.
public static class HulkShoreWalk
{
    public const string Name = "the Shore Walk";
    public const float Longest = 170f, Half = 1.05f, Aground = -0.5f;
    const float Turned = 62f, Every = 4f, Pace = 1f;

    public static void Lay(HulkPack pack, Func<Vector2, float> under)
    {
        var p = pack.plan;
        float best = Longest;
        (Vector2 from, Vector2 to, float up) found = default;
        foreach (string walk in new[] { HulkPack.Windward, HulkPack.Leeward })
        {
            var w = p.Way(walk);
            float out_ = w.line[0].x < HulkLanding.FlagAt.x ? -1f : 1f;
            for (int k = 1; k < w.line.Length - 1; k++)
                for (float a = -Turned; a <= Turned; a += Every)
                {
                    var way = new Vector2(out_ * Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
                    float length = Reaches(p, w, w.line[k], way, best, under);
                    if (length >= best) continue;
                    (best, found) = (length, (w.line[k], w.line[k] + way * length, w.up[k]));
                }
        }
        if (best >= Longest) return;
        var step = (found.to - found.from).normalized;
        p.ways.Add(new HulkWay(Name, HulkWayKind.Low, Half, 0.8f, new[] { found.from + step * pack.recipe.pack.walk, found.from + step * 8f, found.to }, new[] { found.up, HulkLanding.LowUp + 0.05f, HulkLanding.LowUp }));
        p.places.Add(new HulkPlace("the beach", HulkUse.Gate, found.to, 3f));
    }

    static float Reaches(HulkLandingPlan p, HulkWay from, Vector2 at, Vector2 way, float most, Func<Vector2, float> under)
    {
        for (float s = 3f; s < most; s += Pace)
        {
            var q = at + way * s;
            if (p.OffHulls(q) < Half + 0.8f || s > 5f && p.ways.Any(o => o.Afloat && (o != from || s > 9f) && o.Off(q) < Half + 0.6f)) return float.MaxValue;
            if (under(q) < Aground) return s;
        }
        return float.MaxValue;
    }
}
