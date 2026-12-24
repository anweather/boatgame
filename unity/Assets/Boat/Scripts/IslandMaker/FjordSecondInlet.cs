using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord island's second inlet (C168): its line bent once between mouth and head, its reaches wide and narrow, its sill and its bottom, and the lane a ship keeps in it.
public static class FjordSecondInlet
{
    public const float SecondMouthDeep = -42f, SecondHeadDeep = -20f, DeltaTop = 0.35f;
    public const float SecondSill = -7f, SecondNarrows = 0.42f, SecondNarrowsDeep = -13f, SecondWinds = 55f, SecondWave = 720f;

    internal static Vector2[] SecondLine(this FjordIsland f, float bend, out Vector2 apex)
    {
        var points = new List<Vector2> { f.secondMouth - f.secondWay * FjordIsland.SecondOut, f.secondMouth };
        var side = new Vector2(f.secondWay.y, -f.secondWay.x);
        float phase = Mathf.PI * (0.12f + 0.76f * f.U(12)), wave = SecondWave * (0.9f + 0.25f * f.U(13)), swing = SecondWinds * (0.8f + 0.4f * f.U(15));
        float turn = 0.5f * bend * Mathf.Deg2Rad / f.secondLength;
        Vector2 At(float s) => f.secondMouth + f.secondWay * s + side * (swing * (Mathf.Sin(2f * Mathf.PI * s / wave + phase) - Mathf.Sin(phase)) * Mathf.Clamp01(s / 200f) + 0.5f * turn * s * s);
        const float step = 25f;
        float run = 0f, next = step, u = 0f;
        var last = f.secondMouth;
        while (run < f.secondLength)
        {
            u += 1f;
            var at = At(u);
            run += Vector2.Distance(last, at);
            last = at;
            if (run >= next || run >= f.secondLength)
            {
                points.Add(at);
                next += step;
            }
        }
        var end = points[points.Count - 1];
        apex = end + (end - At(u - 30f)).normalized * FjordIsland.DeltaReach;
        points.Add(apex);
        return points.ToArray();
    }

    internal static Vector2[] SecondLane(this FjordIsland f)
    {
        var lane = new List<Vector2> { f.secondMouth - f.secondWay * FjordIsland.LaneSeaOut };
        for (float s = 0f; s <= f.secondLength * 0.5f; s += 25f) lane.Add(f.SecondAt(s));
        return lane.ToArray();
    }

    public static float SecondHalf(this FjordIsland f, float s, float side)
    {
        float t = Mathf.Clamp01(s / f.secondLength);
        float half = Mathf.Lerp(FjordIsland.SecondReach, FjordIsland.SecondHeadHalf, Mathf.Pow(t, 3f));
        half *= 1f + 0.14f * Mathf.Sin((360f * s / 310f + 400f * f.U(14)) * Mathf.Deg2Rad);
        half *= 1f - 0.38f * Mathf.Exp(-FjordIsland.Sq((s - SecondNarrows * f.secondLength) / 85f));
        half *= 1f - 0.3f * Mathf.Exp(-FjordIsland.Sq((s - f.secondShore) / 70f));
        half *= 1f + 0.24f * TestGround.Noise(s / 120f, side > 0f ? 2.3f : 6.1f, 1692) + 0.08f * TestGround.Noise(s / 40f, side > 0f ? 3.7f : 8.9f, 1693);
        return Mathf.Lerp(half, FjordIsland.SecondHeadHalf, FjordGround.Ease(Mathf.Clamp01((s - f.secondLength + 220f) / 200f)));
    }

    public static float SecondBottom(this FjordIsland f, float s)
    {
        float t = Mathf.Clamp01((s - f.secondShore) / (f.secondLength - f.secondShore));
        float bottom = Mathf.Lerp(-24f, SecondHeadDeep, t) + (SecondMouthDeep + 24f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(1.25f * t));
        bottom = Mathf.Lerp(bottom, SecondNarrowsDeep, Mathf.Exp(-FjordIsland.Sq((s - SecondNarrows * f.secondLength) / 60f)));
        return Mathf.Lerp(bottom, SecondSill, s < f.secondShore + 20f ? 1f : Mathf.Exp(-FjordIsland.Sq((s - f.secondShore - 20f) / 75f)));
    }

    public static Vector2 SecondAt(this FjordIsland f, float s)
    {
        float want = s + FjordIsland.SecondOut, run = 0f;
        for (int k = 1; k < f.secondLine.Length; k++)
        {
            float len = Vector2.Distance(f.secondLine[k - 1], f.secondLine[k]);
            if (run + len >= want || k == f.secondLine.Length - 1) return Vector2.LerpUnclamped(f.secondLine[k - 1], f.secondLine[k], (want - run) / len);
            run += len;
        }
        return f.secondLine[f.secondLine.Length - 1];
    }

    public static float Second(this FjordIsland f, Vector2 q, float fell, out float wall, out Vector2 down)
    {
        wall = 0f;
        down = Vector2.zero;
        float d = FjordValley.Nearest(f.secondLine, q, out float along, out var near);
        float s = along - FjordIsland.SecondOut;
        var ahead = f.SecondAt(s + 4f) - f.SecondAt(s - 4f);
        float side = ahead.x * (q.y - near.y) - ahead.y * (q.x - near.x);
        float half = f.SecondHalf(s, side);
        if (d > half * 1.9f) return 1e4f;
        float bottom = f.SecondBottom(s) + 1.5f * TestGround.Noise(q.x / 40f, q.y / 40f, 1690);
        var from = q - f.secondApex;
        float r = from.magnitude;
        var way = r > 1e-3f ? from / r : Vector2.up;
        float front = FjordIsland.DeltaReach * (1f + 0.18f * TestGround.Noise(way.x * 2.5f + 3.1f, way.y * 2.5f, 1697));
        float delta = r < front ? DeltaTop + 0.012f * (front - r) + 0.25f * TestGround.Noise(q.x / 15f, q.y / 15f, 1698) : DeltaTop - 0.35f * (r - front);
        float floor = FjordGround.SoftMax(bottom, delta, 4f);
        float flat = 0.3f + 0.25f * FjordGround.Ease(Mathf.Clamp01((s - f.secondLength + 160f) / 220f));
        float t = Mathf.Max(0f, d / half - flat) / (1f - flat);
        float rim = 0.9f * fell + 30f * FjordGround.Ridged(q.x / 170f + f.fellNoise.x, q.y / 170f, 1696);
        wall = Mathf.Clamp01((t - 0.2f) / 0.3f) * Mathf.Clamp01(1.5f - t);
        if (d > 1e-3f) down = (near - q) / d;
        return floor + (rim - floor) * Mathf.Pow(t, 2.2f);
    }
}
