// Earthwork (C144): a pad levelled on a slope is flat; the cut's face uphill is never steeper than the ground stands bare; the fill downhill is never left unheld (a retaining wall where it is deeper than a bank holds, a bank no steeper than loose earth stands); terraces stack up the fall line, each on its own floor with its wall on the one below; the same pads in any order give the same ground; the valley's proof has its scar, its wall and its stack.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GroundWorksTests
{
    static float Hill(float x, float z) => 0.3f * z + 0.4f * Mathf.Sin(x / 7f) + 0.25f * Mathf.Sin(z / 5f + x / 11f);

    static GroundWorks Works(params EarthPad[] pads) => new(Hill, (x, z) => GroundWorks.EarthStands, pads);

    static float Slope(GroundWorks w, float x, float z)
    {
        const float h = 0.05f;
        float dx = (w.Height(x + h, z) - w.Height(x - h, z)) / (2f * h);
        float dz = (w.Height(x, z + h) - w.Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    static readonly EarthPad Cut = new(new Vector2(50f, 50f), 10f, 8f, 0f, Hill(50f, 46f));
    static readonly EarthPad Filled = new(new Vector2(80f, 50f), 10f, 8f, 0f, Hill(80f, 54f));

    [Test]
    public void ALevelledPadIsFlatWithinTwoCentimetres()
    {
        var w = Works(Cut, Filled);
        foreach (var pad in new[] { Cut, Filled })
            for (float a = -0.49f; a <= 0.49f; a += 0.07f)
                for (float b = -0.49f; b <= 0.49f; b += 0.07f)
                {
                    var p = pad.World(new Vector2(a * pad.wide, b * pad.deep));
                    Assert.AreEqual(pad.floor, w.Height(p.x, p.y), 0.02f, $"{p}");
                }
    }

    [Test]
    public void NoCutFaceIsSteeperThanTheGroundStandsBare()
    {
        var w = Works(Cut, Filled);
        int scar = 0;
        float steepest = 0f, deepest = 0f;
        for (float x = 30f; x <= 100f; x += 0.37f)
            for (float z = 35f; z <= 70f; z += 0.37f)
            {
                var at = w.At(x, z);
                if (at.OnAPad || at.outside < 0.1f || at.Cut < 0.05f) continue;
                scar++;
                deepest = Mathf.Max(deepest, at.Cut);
                steepest = Mathf.Max(steepest, Slope(w, x, z));
            }
        TestContext.Out?.WriteLine($"scar: {scar} points, the deepest {deepest:0.00} m, the steepest {steepest:0.000}");
        Assert.Greater(scar, 50);
        Assert.Greater(deepest, 1.5f, "the cut leaves a scar");
        Assert.LessOrEqual(steepest, GroundWorks.EarthStands * 1.03f);
    }

    [Test]
    public void FillIsNeverLeftUnheld()
    {
        var w = Works(Cut, Filled);
        int walled = 0, banked = 0;
        for (float x = 30f; x <= 100f; x += 0.37f)
            for (float z = 35f; z <= 70f; z += 0.37f)
            {
                var at = w.At(x, z);
                if (at.OnAPad || at.Fill < 0.05f) continue;
                if (at.wall)
                {
                    walled++;
                    continue;
                }
                banked++;
                Assert.LessOrEqual(Slope(w, x, z), GroundWorks.BankStands * 1.05f, $"an unheld fill at {x:0.0}, {z:0.0}");
            }
        foreach (var pad in new[] { Cut, Filled })
            for (float a = -0.5f; a <= 0.5f; a += 0.05f)
            {
                var edge = pad.World(new Vector2(a * pad.wide, -pad.deep * 0.5f - 0.3f));
                var at = w.At(edge.x, edge.y);
                if (pad.floor - Hill(edge.x, edge.y) > GroundWorks.WallFrom + 0.1f) Assert.IsTrue(at.wall, $"no wall at {edge}");
            }
        TestContext.Out?.WriteLine($"fill: {walled} points in a wall, {banked} banked, {w.walls.Count} walls");
        Assert.Greater(walled, 20);
        Assert.IsTrue(w.walls.Exists(x => x.Highest > 2f), "the filled pad's wall holds over 2 m");
    }

    [Test]
    public void TerracesStackUpTheFallLineEachOnItsOwnFloor()
    {
        var pads = GroundWorks.Terraces(Hill, new Vector2(60f, 20f), 0f, 14f, 7f, 3, 2.2f);
        var w = new GroundWorks(Hill, (x, z) => GroundWorks.EarthStands, pads);
        for (int i = 0; i < pads.Count; i++)
        {
            var c = pads[i].centre;
            Assert.AreEqual(pads[i].floor, w.Height(c.x, c.y), 0.02f);
            if (i == 0) continue;
            Assert.Greater(pads[i].floor, pads[i - 1].floor + 1f, "each terrace higher");
            var between = (pads[i].centre + pads[i - 1].centre) * 0.5f;
            float h = w.Height(between.x, between.y);
            Assert.That(h, Is.InRange(pads[i - 1].floor - 0.01f, pads[i].floor + 0.01f), "the riser between them");
            Assert.IsTrue(w.walls.Exists(x => w.Pads[x.pad].floor == pads[i].floor && x.Highest > GroundWorks.WallFrom), $"terrace {i} holds its fill with a wall");
        }
    }

    [Test]
    public void TheSamePadsInAnyOrderGiveTheSameGround()
    {
        var pads = new List<EarthPad>(GroundWorks.Terraces(Hill, new Vector2(60f, 20f), 10f, 12f, 6f, 3, 2f)) { Cut, Filled };
        var a = new GroundWorks(Hill, (x, z) => GroundWorks.EarthStands, pads);
        pads.Reverse();
        var b = new GroundWorks(Hill, (x, z) => GroundWorks.EarthStands, pads);
        for (float x = 30f; x <= 100f; x += 1.3f)
            for (float z = 10f; z <= 70f; z += 1.3f)
                Assert.AreEqual(a.Height(x, z), b.Height(x, z), 1e-5f);
    }

    [Test]
    public void TheValleysProofHasItsScarItsWallAndItsStack()
    {
        var g = (WorkedGround)TestGrounds.Of(ValleyEarthwork.Key);
        var w = g.Works;
        Assert.AreEqual(5, w.Pads.Count);
        float scar = 0f;
        for (float x = ValleyEarthwork.CutAt.x - 8f; x <= ValleyEarthwork.CutAt.x + 8f; x += 0.5f)
            for (float z = ValleyEarthwork.CutAt.y; z <= ValleyEarthwork.CutAt.y + 12f; z += 0.5f)
                scar = Mathf.Max(scar, w.At(x, z).Cut);
        float wall = 0f;
        foreach (var x in w.walls) wall = Mathf.Max(wall, x.Highest);
        TestContext.Out?.WriteLine($"the valley's proof: the scar {scar:0.00} m, the highest wall {wall:0.00} m, {w.walls.Count} walls");
        Assert.Greater(scar, 1f);
        Assert.Greater(wall, 1.5f);
        Assert.Greater(g.Scatter().stones.Count, TestGroundScatter.Make().stones.Count / 2);
    }
}
