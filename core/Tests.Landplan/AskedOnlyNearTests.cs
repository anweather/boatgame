// The helpers that leave out work (LineRuns, WithinReach, HeightBlocks, LandLook's bounds) against the whole search each stands in for: over many seeded places the nearest of a stream, what lies within reach, a height a block may hold and the grass and bare ground's sums are the same to the last bit.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class AskedOnlyNearTests
{
    static float U(int i, int k) => Seeded.Unit(77, i, k);

    static Vector2 Place(int i, float reach) => new Vector2(U(i, 1) - 0.5f, U(i, 2) - 0.5f) * (2f * reach);

    static GrownStream Winding(int points)
    {
        var s = new GrownStream();
        var at = new Vector2(-300f, 40f);
        for (int i = 0; i < points; i++)
        {
            float a = Mathf.Sin(i * 0.07f) * 1.9f;
            at += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 5f;
            s.at.Add(at);
            s.axis.Add(at);
            s.bed.Add(60f - i * 0.1f);
            s.floor.Add(4f + U(i, 3));
            s.side.Add(0.2f + U(i, 4));
            s.down.Add(i / (float)points);
        }
        return s;
    }

    [Test]
    public void TheNearestOfAStreamIsTheNearestOfAllItsSegments()
    {
        foreach (int points in new[] { 2, 13, 14, 260 })
        {
            var s = Winding(points);
            for (int i = 0; i < 4000; i++)
            {
                var p = Place(i, 900f);
                float d = GrownHome.Nearest(s, p, out float bed, out float floor, out float side, out float down);
                float best = float.MaxValue, wantBed = 0f, wantFloor = 0f, wantSide = 0f, wantDown = 0f;
                for (int k = 1; k < s.at.Count; k++)
                {
                    var a = s.at[k - 1];
                    var ab = s.at[k] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
                    float off = (p - (a + ab * t)).sqrMagnitude;
                    if (off >= best) continue;
                    best = off;
                    wantBed = Mathf.Lerp(s.bed[k - 1], s.bed[k], t);
                    wantFloor = Mathf.Lerp(s.floor[k - 1], s.floor[k], t);
                    wantSide = Mathf.Lerp(s.side[k - 1], s.side[k], t);
                    wantDown = Mathf.Lerp(s.down[k - 1], s.down[k], t);
                }
                Assert.AreEqual((Mathf.Sqrt(best), wantBed, wantFloor, wantSide, wantDown), (d, bed, floor, side, down), $"{points} points, {p}");
            }
        }
    }

    [Test]
    public void AStreamOfNoLengthIsNowhereNear() => Assert.AreEqual(Mathf.Sqrt(float.MaxValue), GrownHome.Nearest(new GrownStream(), Vector2.zero, out _));

    [Test]
    public void WhatLiesWithinReachIsAmongItsCells()
    {
        var things = new List<(Vector2 at, float reach)>();
        var index = new WithinReach<int>();
        for (int k = 0; k < 300; k++)
        {
            things.Add((Place(1000 + k, 100f), 0.3f + 9f * U(k, 5)));
            index.Add(things[k].at, things[k].reach, k);
        }
        for (int i = 0; i < 4000; i++)
        {
            var p = Place(i, 120f);
            var near = index.At(p).FindAll(k => (things[k].at - p).magnitude < things[k].reach);
            var all = new List<int>();
            for (int k = 0; k < things.Count; k++)
                if ((things[k].at - p).magnitude < things[k].reach) all.Add(k);
            Assert.AreEqual(all, near, p.ToString());
        }
    }

    [Test]
    public void ABlockPassedByHoldsNoSuchHeight()
    {
        const int n = 61;
        const float step = 2f, half = 60f;
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = 8f * Mathf.Sin(k % n * 0.21f) * Mathf.Cos(k / n * 0.17f) + U(k, 6);
        var blocks = new HeightBlocks(heights, n);
        int passed = 0;
        for (int i = 0; i < 20000; i++)
        {
            var at = Place(i, 64f);
            var from = new Vector2((at.x + half) / step, (at.y + half) / step);
            if (blocks.May(from, from + Vector2.one, 0.5f, 6f)) continue;
            passed++;
            for (int k = 0; k < 4; k++)
            {
                float h = BeachPlants.GroundAt(heights, n, step, half, at + new Vector2(U(i, 7 + k), U(i, 11 + k)) * step);
                Assert.That(h < 0.5f || h > 6f, $"{h} at {at}");
            }
        }
        Assert.Greater(passed, 500);
    }

    [Test]
    public void TheGrassAndTheBareGroundPastTheirBoundsAreAsTheirSumsSay()
    {
        for (int i = 0; i < 20000; i++)
        {
            var p = Place(i, 400f);
            Assert.AreEqual(0f, LandLook.GreenAt(p, LandLook.NeverGreenUnder + 1e-4f, 1f), p.ToString());
            Assert.AreEqual(1f, LandLook.GreenAt(p, LandLook.AlwaysGreenOver - 1e-4f, 1f), p.ToString());
            Assert.AreEqual(0f, LandLook.BareAt(p, 5f, LandLook.NeverBareFrom - 1e-4f), p.ToString());
            Assert.That(LandLook.HighWaterAt(p), Is.InRange(LandLook.HighWaterLowest, LandLook.HighWaterHighest));
        }
    }
}
