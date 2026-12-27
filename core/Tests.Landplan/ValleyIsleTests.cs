// The valley isle fixed from home (I22, D55): one bearing and distance from the home island's middle, the same place in every world, clear of every other island (the plan's own squares, the hand-made ones, the island maker's islands with the great cities' grown land), its place kept whether or not its ground is handed in so the other islands are the same either way, and its landing the inlet's inner beach on the 135-degree ray, past the spit at its mouth, a boat coming in on the clear water nearest that bearing (I29).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ValleyIsleTests
{
    static readonly int[] Seeds = { 1, 6, 13, 15, 24 };

    static IslandWorld WithTheValley()
    {
        var world = new IslandWorld();
        world.ValleyGround = IsleFileGroundTests.Isle().Eased();
        return world;
    }

    static float Bearing(Vector2 from, Vector2 to) => IslandPlan.BearingOf(to - from);

    [Test]
    public void TheIsleStandsAtOnePlaceFromHomeInEverySeed()
    {
        var world = WithTheValley();
        foreach (int seed in Seeds)
        {
            var valley = world.Valley(seed);
            Assert.That(valley, Is.Not.Null, $"seed {seed}");
            Assert.That(valley.centre, Is.EqualTo(IslandPlan.ValleyCentre), $"seed {seed}");
            Assert.That(valley.half, Is.EqualTo(IsleFileGroundTests.Isle().Reach), $"seed {seed}: its square is the file's");
            Assert.That(valley.made, Is.SameAs(world.ValleyGround), $"seed {seed}");
            Assert.That(world.Valley(seed), Is.SameAs(valley), $"seed {seed}: kept");
            var near = new List<IslandPlan>();
            world.Near(seed, valley.centre, 100f, near);
            Assert.That(near, Has.Member(valley), $"seed {seed}: handed out near its middle");
        }
        Assert.That(Bearing(World.HomeCentre, IslandPlan.ValleyCentre), Is.EqualTo(IslandPlan.ValleyBearing).Within(0.01f));
        Assert.That((IslandPlan.ValleyCentre - World.HomeCentre).magnitude, Is.EqualTo(IslandPlan.ValleyAway).Within(0.5f));
        TestContext.Out?.WriteLine($"VALLEY at ({IslandPlan.ValleyCentre.x:0}, {IslandPlan.ValleyCentre.y:0}), {IslandPlan.ValleyAway:0} m at {IslandPlan.ValleyBearing:0} degrees from home's middle");
    }

    [Test]
    public void TheIsleIsClearOfEveryOtherIsland()
    {
        var world = WithTheValley();
        var at = IslandPlan.ValleyCentre;
        float reach = IslandPlan.ValleyReach;
        foreach (int seed in Seeds)
        {
            float nearest = float.MaxValue;
            string by = "";
            void Keep(float clear, string what)
            {
                if (clear >= nearest) return;
                nearest = clear;
                by = what;
            }
            foreach (var p in new[] { world.Home(seed), world.Wreck(seed), world.Forest(seed) }) Keep(World.Distance(p.centre, at) - p.half - reach, "a hand-made island");
            for (int j = -5; j <= 5; j++)
                for (int i = -5; i <= 5; i++)
                {
                    var p = world.For(seed, i, j);
                    if (p != null && p != world.Home(seed)) Keep(World.Distance(p.centre, at) - p.half - reach, $"the plan's square {i},{j}");
                }
            var placed = IslandLayout.All(seed, world.HandMade(seed));
            WorldSites.Make(seed, placed);
            foreach (var p in placed) Keep(World.Distance(p.centre, at) - p.recipe.LandReach - reach, $"the maker's island {p.key}{(p.recipe.Grown ? ", grown" : "")}");
            TestContext.Out?.WriteLine($"seed {seed}: {nearest:0} m clear, nearest {by}");
            Assert.That(nearest, Is.GreaterThanOrEqualTo(IslandPlan.ValleyClear), $"seed {seed}: {by}");
        }
    }

    [Test]
    public void TheOtherIslandsAreTheSameWithTheIsleAndWithout()
    {
        foreach (int seed in Seeds)
        {
            var with = WithTheValley();
            var without = new IslandWorld();
            var three = new List<Vector3>();
            foreach (var p in new[] { without.Home(seed), without.Wreck(seed), without.Forest(seed) }) three.Add(new Vector3(p.centre.x, p.centre.y, p.half));
            three.AddRange(EveningDoorPlace.Kept);
            var before = IslandLayout.All(seed, three);
            var after = IslandLayout.All(seed, with.HandMade(seed));
            Assert.That(after.Count, Is.EqualTo(before.Count), $"seed {seed}: the maker's islands");
            for (int k = 0; k < before.Count; k++)
            {
                Assert.That(after[k].key, Is.EqualTo(before[k].key), $"seed {seed}");
                Assert.That(after[k].centre, Is.EqualTo(before[k].centre), $"seed {seed}");
                Assert.That(after[k].recipe.seed, Is.EqualTo(before[k].recipe.seed), $"seed {seed}");
            }
            for (int j = -5; j <= 5; j++)
                for (int i = -5; i <= 5; i++)
                {
                    var a = with.For(seed, i, j);
                    var b = without.For(seed, i, j);
                    Assert.That(a == null, Is.EqualTo(b == null), $"seed {seed}: the plan's square {i},{j}");
                    if (a != null) Assert.That(a.centre, Is.EqualTo(b.centre), $"seed {seed}: the plan's square {i},{j}");
                }
            var near = new List<IslandPlan>();
            with.Near(seed, with.Home(seed).DockHead, 20000f, near);
            Assert.That(near.FindAll(p => p.made is IsleFileGround), Has.Count.EqualTo(1), $"seed {seed}: the isle once within 20 km of home");
            Assert.That(without.Valley(seed), Is.Null, "no isle without its ground");
        }
    }

    [Test]
    public void ItsLandingIsTheInletsInnerBeachPastTheSpit()
    {
        var valley = WithTheValley().Valley(1);
        var way = IslandPlan.Compass(IslandPlan.ValleyLanding);
        Func<Vector2, float> height = p => valley.Height(valley.centre + p);
        Func<Vector2, IslandGround> under = p => MadeGround.GroundOf(valley.made.GroundAt(p));
        IslandCheck.Landable(height, under, way, valley.half - 6f, out var spit);
        var shore = IslandPlan.ValleyShore(valley) - valley.centre;
        TestContext.Out?.WriteLine($"LANDING before ({spit.x:0}, {spit.y:0}) m from the isle's middle (the spit), now ({shore.x:0}, {shore.y:0}), world ({valley.centre.x + shore.x:0}, {valley.centre.y + shore.y:0})");
        Assert.That(height(shore), Is.GreaterThan(0f), "on land");
        Assert.That(height(shore + way * 2f), Is.LessThanOrEqualTo(0f), "the sea just off it");
        Assert.That(valley.made.GroundAt(shore - way * 2f), Is.EqualTo(MadeLook.Beach), "beach 2 m in");
        Assert.That(valley.made.GroundAt(shore + way * 2f), Is.EqualTo(MadeLook.Sea), "the inlet's sea off it");
        Assert.That(ValleyIsleDress.InTheValley(shore), Is.True, "the valley's own beach");
        Assert.That(spit.magnitude - shore.magnitude, Is.GreaterThan(100f), "inside the spit at the inlet's mouth");
        for (float t = shore.magnitude - 2f; t > 0f; t -= 2f)
            Assert.That(valley.made.GroundAt(way * t), Is.Not.EqualTo(MadeLook.Sea), $"no sea further in, {t:0} m out");
        bool land = false;
        for (float t = shore.magnitude + 2f; t < spit.magnitude; t += 2f) land |= height(way * t) > 0f;
        Assert.That(land, Is.True, "the spit lies between it and the open sea");
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(Bearing(IslandPlan.ValleyCentre, World.HomeCentre), IslandPlan.ValleyLanding)), Is.LessThan(1f), "the landing faces home");
    }

    [Test]
    public void ABoatComesInClearOfTheSpit()
    {
        var valley = WithTheValley().Valley(1);
        var shore = IslandPlan.ValleyShore(valley);
        float bearing = IslandPlan.ValleyApproach(valley, shore);
        var way = IslandPlan.Compass(bearing);
        TestContext.Out?.WriteLine($"APPROACH at {bearing:0} degrees, {IslandPlan.ValleyOff:0} m out");
        for (float r = IslandPlan.ValleyApproachNear; r <= IslandPlan.ValleyOff; r += 1f)
            Assert.That(valley.Height(shore + way * r), Is.LessThanOrEqualTo(-IslandPlan.ValleyApproachDepth), $"deep water {r:0} m out");
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(bearing, IslandPlan.ValleyLanding)), Is.LessThanOrEqualTo(IslandPlan.ValleyApproachMost), "near the landing's bearing");
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(bearing, IslandPlan.ValleyLanding)), Is.GreaterThan(0f), "the spit blocks the landing's own bearing");
    }
}
