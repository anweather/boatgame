using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The town in the caps as it is played (-cap-town): the stairs up its stems can be climbed to their landings, its lamps rise as the sun goes down, what is kept in its file is read back as it was made, and it is drawn in few enough draws.
public class CapTownPlayedTests
{
    const float Tall = 1.7f;
    static CapTownMade made, read;

    [OneTimeSetUp]
    public void Made()
    {
        string file = Path.Combine(Path.GetTempPath(), "cap-town-" + Guid.NewGuid().ToString("N") + ".bin");
        try
        {
            made = new CapTownMade(() => 0.0);
            CapTownKept.Write(made, file);
            read = new CapTownMade(new CapTownKept.CapTownOpened(file), () => 0.0);
        }
        finally { if (File.Exists(file)) File.Delete(file); }
    }

    static CapTree[] Stairs => CapLanding.Plan.caps.Where(c => c.stair).ToArray();

    static float[] Bridges(CapTree c)
    {
        var (mid, _) = CapLanding.StemAt(c, c.landing);
        return CapLanding.Plan.spans.Where(b => b.from == c.name || b.to == c.name).Select(b =>
        {
            var e = b.from == c.name ? b.a : b.b;
            return Mathf.Atan2(e.z - c.at.y - mid.z, e.x - c.at.x - mid.x);
        }).ToArray();
    }

    [Test]
    public void AStemsStairRisesByStepsAWalkerTakesAndStandsOutFromTheStem()
    {
        Assert.AreEqual(2, Stairs.Length);
        foreach (var c in Stairs)
        {
            var steps = CapStemStair.Steps(c, CapStemStair.Head(Bridges(c)));
            for (int k = 1; k < steps.Count; k++)
            {
                Assert.AreEqual(CapLandingKit.StepRise, steps[k].up - steps[k - 1].up, 1e-3f);
                Vector3 a = steps[k - 1].On(0.6f), b = steps[k].On(0.6f);
                Assert.Less(new Vector2(a.x - b.x, a.z - b.z).magnitude, 0.55f, $"{c.name}, step {k}");
            }
        }
    }

    [Test]
    public void NobodysHeadMeetsTheDeckAndTheWellTakesNoBridge()
    {
        foreach (var c in Stairs)
        {
            var bridges = Bridges(c);
            float head = CapStemStair.Head(bridges);
            var (from, to) = CapStemStair.WellOf(head);
            foreach (var s in CapStemStair.Steps(c, head).Where(s => c.landing - s.up < Tall + 0.5f)) Assert.GreaterOrEqual(s.turn, from, $"{c.name}: a step {c.landing - s.up:0.0} m under the deck");
            foreach (float b in bridges) Assert.Greater(Mathf.Abs(Mathf.DeltaAngle(b * Mathf.Rad2Deg, (from + to) * 0.5f * Mathf.Rad2Deg)), (to - from) * 0.5f * Mathf.Rad2Deg, $"{c.name}: a bridge over the well");
        }
    }

    [Test]
    public void TheLampsRiseFromTheAfternoonToNightfallAndSinkAtDawn()
    {
        Assert.AreEqual(0.25f, CapTownHours.At(12f).lamps, 1e-3f);
        Assert.Less(CapTownHours.At(16.9f).lamps, 0.6f);
        Assert.AreEqual(1.5f, CapTownHours.At(18.6f).lamps, 0.01f);
        Assert.AreEqual(CapTownHours.At(19f).lamps, CapTownHours.At(5f).lamps, 1e-3f);
        for (float h = 12f; h < 20f; h += 0.1f) Assert.GreaterOrEqual(CapTownHours.At(h + 0.1f).lamps, CapTownHours.At(h).lamps - 1e-4f);
        Assert.AreEqual(CapHour.Dusk, CapTownHours.FolkAt(16.5f));
    }

    static float OffAtMost(IReadOnlyList<Vector3> corners)
    {
        Vector3 lo = corners.Count > 0 ? corners[0] : Vector3.zero, hi = lo;
        foreach (var p in corners) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        float apart = CapTownKept.Fine, widest = Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z));
        while (widest >= apart * CapTownKept.Across) apart *= 2f;
        return Mathf.Sqrt(3f) * 0.5f * apart + 1e-4f;
    }

    [Test]
    public void WhatIsKeptIsReadBackAsItWasMade()
    {
        Assert.AreEqual(made.cells.Count, read.cells.Count);
        Assert.AreEqual(made.light.lamps.Count, read.light.lamps.Count);
        Assert.AreEqual(made.light.rooms.Count, read.light.rooms.Count);
        CollectionAssert.AreEqual(made.looks, read.looks);
        for (int i = 0; i < made.cells.Count; i++)
        {
            CapTownMade.CapTownCell a = made.cells[i], b = read.cells[i];
            Assert.AreEqual(a.at, b.at);
            Assert.AreEqual(a.near.Count, b.near.Count);
            for (int k = 0; k < a.near.Count; k++)
            {
                CollectionAssert.AreEqual(a.near[k].shape.triangles, b.near[k].shape.triangles);
                CollectionAssert.AreEqual(a.near[k].colours, b.near[k].colours);
                for (int v = 0; v < a.near[k].shape.vertices.Count; v += 97) Assert.Less((a.near[k].shape.vertices[v] - b.near[k].shape.vertices[v]).magnitude, OffAtMost(a.near[k].shape.vertices));
            }
        }
        foreach (var hour in made.folk.Keys)
        {
            Assert.AreEqual(made.folk[hour].walkers.Count, read.folk[hour].walkers.Count);
            Assert.AreEqual(made.folk[hour].standing.Count, read.folk[hour].standing.Count);
        }
    }

    [Test]
    public void TheTownIsDrawnInHundredsOfDrawsNotThousands()
    {
        Assert.Less(made.cells.Sum(c => c.near.Count + c.rooms.Count), 700);
        Assert.LessOrEqual(made.looks.Count, CapTownLot.MostLooks);
    }

    [Test]
    public void TheQuayIsWalkedOntoFromTheBeachWithNoStepAWalkerCannotTake()
    {
        var ground = CapTownGround.The;
        var tops = new System.Collections.Generic.SortedDictionary<int, float>();
        foreach (var c in made.cells)
            for (int k = 0; k < c.solidTriangles.Length; k += 3)
            {
                Vector3 a = c.solid[c.solidTriangles[k]] + c.foot, b = c.solid[c.solidTriangles[k + 1]] + c.foot, d = c.solid[c.solidTriangles[k + 2]] + c.foot;
                float x0 = Mathf.Min(a.x, Mathf.Min(b.x, d.x)), x1 = Mathf.Max(a.x, Mathf.Max(b.x, d.x)), z0 = Mathf.Min(a.z, Mathf.Min(b.z, d.z)), z1 = Mathf.Max(a.z, Mathf.Max(b.z, d.z)), top = Mathf.Max(a.y, Mathf.Max(b.y, d.y));
                if (x0 > 300f || x1 < 300f || z1 < 128f || z0 > 138f || top > 1.6f) continue;
                for (int z = Mathf.CeilToInt(z0 * 10f); z <= z1 * 10f; z++) tops[z] = Mathf.Max(top, tops.TryGetValue(z, out float was) ? was : -10f);
            }
        float last = CapLanding.DeckHigh;
        for (int z = 1290; z < 1380; z++)
        {
            float up = Enumerable.Range(z - 2, 5).Max(at => Mathf.Max(ground.HeightAt(300f, at * 0.1f), tops.TryGetValue(at, out float t) ? t : -10f));
            Assert.Less(Mathf.Abs(up - last), 0.2f, $"at {z * 0.1f:0.0}");
            last = up;
        }
    }

    [Test]
    public void TheSurfIsLeftBehindOnTheWayUpFromTheBeach()
    {
        var breaking = new Vector3(300f, 0f, 122f);
        float Land(float x, float z) => CapTownGround.The.LandBetween(new Vector3(x, 0f, z), breaking, 4f);
        Assert.AreEqual(0f, Land(300f, 106f), 1e-3f, "the quay");
        Assert.Less(Land(300f, 140f), 16f, "the square by the beach");
        Assert.Greater(Land(294.8f, 191f), 50f, "the market");
    }

    [Test]
    public void NoCornerIsBroken()
    {
        foreach (var c in made.cells)
            foreach (var l in c.near.Concat(c.rooms))
                foreach (var v in l.shape.vertices) Assert.IsFalse(float.IsNaN(v.x + v.y + v.z) || float.IsInfinity(v.x + v.y + v.z));
    }

    [Test]
    public void TheIsleIsThereOnlyWhenItsGroundIsHandedInAndCrowdsNoOther()
    {
        foreach (int seed in new[] { 1, 13, 77 })
        {
            var plain = new IslandWorld();
            var with = new IslandWorld { CapsIsleGround = new CapTownIsle() };
            var a = new System.Collections.Generic.List<IslandPlan>();
            var b = new System.Collections.Generic.List<IslandPlan>();
            plain.NearInWorld(seed, IslandPlan.CapsIsleCentre, 9000f, a);
            with.NearInWorld(seed, IslandPlan.CapsIsleCentre, 9000f, b);
            CollectionAssert.AreEqual(a.Select(p => p.centre), b.Where(p => p.made is not CapTownIsle).Select(p => p.centre), $"seed {seed}: the others stay");
            Assert.AreEqual(1, b.Count(p => p.made is CapTownIsle));
            Assert.IsFalse(a.Any(IslandPlan.CrowdsCapsIsle));
        }
    }
}
