// The sea's triangles are drawn from the middle out (#1647, SeaRings.NearFirst): every cell once and as it was split before, no ring before the one inside it, and by SeaShadings' count a card shades a gale's sea as seldom looking one way as the other, where in rows a look to the south cost a quarter more.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaShadingsTests
{
    const float Fine = 0.5f, FineHalf = 48f, Growth = 1.07f, Ahead = 19.2f;

    static (int[] triangles, Vector3[] positions, int n, int middle) Made(float height)
    {
        var stops = SeaRings.Stops(Fine, FineHalf, SeaRings.ReachFor(WorldShapes.Of(2000f)), Growth, height);
        var (positions, triangles, _) = SeaRings.Grid(stops);
        return (triangles, positions, stops.Count, stops.IndexOf(0f));
    }

    static int[] InRows(int n)
    {
        var all = new List<int>();
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int a = j * n + i;
                all.AddRange(new[] { a, a + n, a + 1, a + 1, a + n, a + n + 1 });
            }
        return all.ToArray();
    }

    static (int, int, int)[] Sorted(int[] triangles) =>
        Enumerable.Range(0, triangles.Length / 3).Select(t => (triangles[t * 3], triangles[t * 3 + 1], triangles[t * 3 + 2])).OrderBy(t => t).ToArray();

    [Test]
    public void EveryCellIsDrawnOnceAsItWasSplit()
    {
        var (triangles, _, n, _) = Made(256f);
        Assert.That(Sorted(triangles), Is.EqualTo(Sorted(InRows(n))));
        Assert.That(Sorted(SeaRings.NearFirst(6, -1)), Is.EqualTo(Sorted(InRows(6))), "a grid with no middle of its own");
        Assert.That(Sorted(SeaRings.NearFirst(6, 1)), Is.EqualTo(Sorted(InRows(6))), "a middle to one side");
    }

    [Test]
    public void NoRingIsDrawnBeforeTheOneInsideIt()
    {
        var (triangles, _, n, middle) = Made(0f);
        int was = 0;
        for (int t = 0; t < triangles.Length; t += 6)
        {
            int ring = SeaRings.RingOf(triangles[t], n, middle);
            Assert.That(ring, Is.InRange(was, was + 1));
            was = ring;
        }
    }

    [TestCase(0f)]
    [TestCase(90f)]
    [TestCase(180f)]
    [TestCase(270f)]
    public void AGaleIsShadedAsSeldomWhicheverWayOneLooks(float yaw)
    {
        var (triangles, positions, n, _) = Made(0f);
        var waves = new SeaWaves();
        waves.Build(1, SeaWeather.OfWind(4f));
        waves.Advance(1000.0);
        var at = SeaShadings.Waved(positions, waves, r => SeaRings.Spacing(r, Fine, FineHalf, Growth, 0f));
        var eye = new Vector3(-Mathf.Sin(yaw * Mathf.Deg2Rad) * Ahead, 5f, -Mathf.Cos(yaw * Mathf.Deg2Rad) * Ahead);
        var rows = SeaShadings.Of(at, InRows(n), eye, yaw, 0f, 60f, 1280, 720);
        var rings = SeaShadings.Of(at, triangles, eye, yaw, 0f, 60f, 1280, 720);
        TestContext.Out?.WriteLine($"yaw {yaw:0}: in rows {rows.APixel:0.00} shadings a pixel, {rows.QuadsAPixel:0.00} with a card's fours; near first {rings.APixel:0.00}, {rings.QuadsAPixel:0.00}");
        Assert.That(rings.near, Is.EqualTo(rows.near), "the same sea to the bit in every sample");
        Assert.That(rings.APixel, Is.LessThan(1.65f));
        Assert.That(rings.APixel, Is.LessThan(rows.APixel * 1.01f));
    }
}
