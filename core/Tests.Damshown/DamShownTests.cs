using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The dam's island as the game takes it (702, -dam-isle): off, nothing of it stands; on, one stands in every world with its own ground; nothing of the game's grows on its ways, its wall or under its lake; the lake's sheet covers all the water and lies clear of the wall; the overflow and the jets fall into the pool and not into the wall; the ground's sheets lie on the game's own squares.
public class DamShownTests
{
    static DamIsle isle => DamIslesHanded.Whole;

    [Test]
    public void OffNothingStandsAndNothingIsAsked()
    {
        Assert.IsFalse(DamSwitch.On);
        Assert.IsNull(DamIslesHanded.Current);
        Assert.IsFalse(KindsApart.Asked.HasFlag(NewKinds.Dam));
    }

    [Test]
    public void HandedInItIsAnIslandOfTheWorldWithItsOwnGround()
    {
        var world = new IslandWorld();
        var handed = new DamIslesHanded(world);
        world.StandBeside(handed);
        var plan = world.Spires(3).Single();
        Assert.AreSame(handed.Of(3).Ground, plan.made);
        foreach (var p in new[] { new Vector2(-13f, -190f), DamSite.Street, DamSite.Pool, DamSite.Lookout }) Assert.That(plan.Height(plan.centre + p), Is.EqualTo(isle.land.Height(p)).Within(0.7f), $"{p}");
    }

    [Test]
    public void NothingWildGrowsOnAWayOnTheWallOrUnderTheLake()
    {
        var spared = new DamSpared(isle);
        foreach (var w in isle.land.ways)
            foreach (var p in w.at) Assert.That(spared.Bare(new Vector2(p.x, p.z)), $"{w.name} {p}");
        for (float s = -36f; s < 37f; s += 4f) Assert.That(spared.Bare(DamSite.At(s, -3f)), $"the wall at {s}");
        for (float x = -30f; x < 40f; x += 10f) Assert.That(spared.Bare(new Vector2(x, 20f)), $"the bed at {x}");
        Assert.IsFalse(spared.Bare(new Vector2(-120f, 60f)));
    }

    [Test]
    public void TheLakesSheetCoversAllItsWaterAndNoneOfTheWall()
    {
        var sheet = DamSheets.Lake(isle.land);
        var tris = Enumerable.Range(0, sheet.tris.Count / 3).Select(k => new[] { 0, 1, 2 }.Select(c => sheet.at[sheet.tris[k * 3 + c]]).Select(v => new Vector2(v.x, v.z)).ToArray()).ToList();
        bool Covered(Vector2 p) => tris.Any(t =>
        {
            float Side(Vector2 a, Vector2 b) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
            float a = Side(t[0], t[1]), b = Side(t[1], t[2]), c = Side(t[2], t[0]);
            return a >= -1e-3f && b >= -1e-3f && c >= -1e-3f || a <= 1e-3f && b <= 1e-3f && c <= 1e-3f;
        });
        for (float z = -110f; z < 110f; z += 5f)
            for (float x = -90f; x < 90f; x += 5f)
            {
                var p = new Vector2(x, z);
                if (isle.cover.Basin(p) && DamSite.On(p).off > 3f && isle.land.Height(p) < DamWater.Full()) Assert.That(Covered(p), $"no water at {p}");
            }
        Assert.That(sheet.at.Min(v => DamSite.On(new Vector2(v.x, v.z)).off), Is.GreaterThan(0.5f), "none of it before the wall");
    }

    [Test]
    public void TheOverflowAndTheJetsComeDownInThePoolOrTheStreamAndAHighLakeThrowsFarther()
    {
        var falls = new DamFalls(isle);
        Assert.AreEqual(1 + 2 * DamFalls.Heads.Length, falls.all.Count);
        foreach (var f in falls.all)
        {
            var at = new Vector2(f.water.lands.x, f.water.lands.z);
            TestContext.Out?.WriteLine($"head {f.head}: {f.water.strands.Count} strands land at {at}, {f.water.falling.tris.Count / 3} + {f.water.mist.tris.Count / 3} triangles");
            Assert.That(isle.land.Height(at), Is.LessThan(DamFalls.PoolLies + 0.2f), $"head {f.head}: dry ground");
            Assert.That(isle.cover.OffStream(at) < 6f || (at - new Vector2(8f, -146f)).magnitude < 15f, $"head {f.head} lands at {at}");
        }
        float Far(int head) => falls.all.Where(f => f.head == head).Average(f => DamSite.At(DamSite.GateAt, DamSite.Face(DamSite.MouthSill)).y - f.water.lands.z);
        Assert.That(Far(0), Is.GreaterThan(Far(1)));
        Assert.That(Far(1), Is.GreaterThan(Far(2)));
    }

    [Test]
    public void WhatFallsIsSeenAsMuchAsItRuns()
    {
        var w = new DamWater(isle.stored);
        Assert.That(DamFalls.Seen(-1, w.level, w.over, w.through), Is.EqualTo(DamFalls.SpillShows).Within(0.01f));
        for (int h = 0; h < 3; h++) Assert.That(DamFalls.Seen(h, w.level, w.over, w.through), Is.Zero, "a shut gate lets nothing out");
        w.opened = 1f;
        for (int k = 0; k < 420; k++)
        {
            w.Step(1f);
            float jets = Enumerable.Range(0, 3).Sum(h => DamFalls.Seen(h, w.level, w.over, w.through));
            Assert.That(jets, Is.InRange(0.8f, 1.7f), $"at {w.level}");
        }
        Assert.That(DamFalls.Seen(-1, w.level, w.over, w.through), Is.Zero, "the overflow runs dry");
    }

    [Test]
    public void TheGroundsSheetsLieOnTheGamesOwnSquares()
    {
        var ground = new DamGround(isle);
        Assert.That(ground.pieces.Any(p => p.bed) && ground.pieces.Any(p => !p.bed));
        foreach (var p in ground.pieces)
            for (int k = 0; k < p.at.Count; k += 17) Assert.That(p.at[k].y - isle.land.Height(new Vector2(p.at[k].x, p.at[k].z)), Is.EqualTo(DamGround.Over).Within(1e-3f));
        Assert.That(ground.pieces.Where(p => p.bed).SelectMany(p => p.at.Where((_, k) => p.more[k].z > 0.5f)).Max(v => v.y), Is.LessThan(DamWater.Full() + 3f), "the bed ends at the shore");
        TestContext.Out?.WriteLine($"{ground.pieces.Count} sheets, {ground.pieces.Sum(p => p.tris.Count / 3)} triangles");
    }
}
