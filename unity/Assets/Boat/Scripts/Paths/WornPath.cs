using System.Collections.Generic;
using UnityEngine;

// A worn path as the path kit takes it (C172): its middle line in the world's frame, its half width at each point of
// the line, how worn it is (0 a faint trail to 1 a footpath worn to bare earth; at each point where wearAt says it), the ground it crosses, its seed, whether flat stones are laid across it as steps where it climbs and whether stones lie in it at all; or
// a trodden area (a doorstep, a fire's ground, a yard): one point and its reach. Nothing here names an island.
public sealed class WornPath
{
    public readonly List<Vector2> line = new();
    public readonly List<float> halfWide = new(), wearAt = new();
    public float wear = 1f;
    public PathGround ground = PathGround.Lawn;
    public int seed;
    public int maker { get; set; }
    public bool steps, stony = true;

    public float WearAt(int point) => point < wearAt.Count ? wearAt[point] : wear;

    public bool Area => line.Count == 1;

    public static WornPath Along(IEnumerable<Vector2> points, float halfWide, float wear, PathGround ground, int seed)
    {
        var p = new WornPath { wear = wear, ground = ground, seed = seed };
        foreach (var at in points)
        {
            p.line.Add(at);
            p.halfWide.Add(halfWide);
        }
        return p;
    }

    public static WornPath Trodden(Vector2 middle, float reach, float wear, PathGround ground, int seed)
    {
        var p = new WornPath { wear = wear, ground = ground, seed = seed };
        p.line.Add(middle);
        p.halfWide.Add(reach);
        return p;
    }

    public float From(Vector2 at) => From(at, out _);

    public float From(Vector2 at, out float wide)
    {
        wide = halfWide.Count > 0 ? halfWide[0] : 0f;
        if (line.Count == 0) return float.MaxValue;
        if (line.Count == 1) return (at - line[0]).magnitude;
        float best = float.MaxValue;
        for (int i = 0; i + 1 < line.Count; i++)
        {
            float d = Segment(at, i, out float t);
            if (d < best)
            {
                best = d;
                wide = Mathf.Lerp(halfWide[i], halfWide[i + 1], t);
            }
        }
        return best;
    }

    public float Segment(Vector2 at, int i, out float t)
    {
        var a = line[i];
        var ab = line[i + 1] - a;
        t = Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return (a + ab * t - at).magnitude;
    }

    public void Bounds(ref Vector2 lo, ref Vector2 hi, float beyond)
    {
        for (int i = 0; i < line.Count; i++)
        {
            float reach = beyond + (line.Count == 1 ? halfWide[i] : 0f);
            lo = Vector2.Min(lo, line[i] - Vector2.one * reach);
            hi = Vector2.Max(hi, line[i] + Vector2.one * reach);
        }
    }
}
