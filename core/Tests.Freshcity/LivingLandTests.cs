using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What grows and lives on the chalk island before its city (#1807): every kind has its place, each where the ground bears it; the great trees are few, apart, on ground that holds them, each with its reason; the herds drink at water, and no track of theirs climbs what a deer cannot or runs through the sea; the same island gives the same to the bit; and what is kept after the planning is small.
public class LivingLandTests
{
    static readonly int[] Seeds = { 21, 18, 23, 7 };
    static readonly Dictionary<int, LivingLand> made = new();

    static LivingLand Of(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var living)) made[seed] = living = Made(seed);
            return living;
        }
    }

    static LivingLand Made(int seed)
    {
        var chalk = CityRecipes.Kept("chalk");
        return new LivingLand(new LandRead(new FreshLand(FreshIsland.Shape(chalk.land, seed), new Vector2(0.6f, 0.8f), chalk)));
    }

    static float Share(LivingLand living, Grows of) => living.grows.Count(g => g == of) / (float)living.grows.Count(g => g != Grows.Nothing);

    [TestCaseSource(nameof(Seeds))]
    public void EveryKindHasItsPlaceAndNoneHasAll(int seed)
    {
        var living = Of(seed);
        Assert.That(Share(living, Grows.Wood), Is.InRange(0.1f, 0.4f));
        Assert.That(Share(living, Grows.Scrub), Is.InRange(0.05f, 0.25f));
        Assert.That(Share(living, Grows.Meadow), Is.InRange(0.35f, 0.7f));
        Assert.That(Share(living, Grows.Reed), Is.InRange(0.003f, 0.06f));
        Assert.That(Share(living, Grows.Bare), Is.InRange(0.01f, 0.12f));
    }

    [TestCaseSource(nameof(Seeds))]
    public void ReedsStandInWetLevelGroundAndNoWoodInSaltOrOnAFace(int seed)
    {
        var living = Of(seed);
        for (int c = 0; c < living.grows.Length; c++)
        {
            if (living.grows[c] == Grows.Reed) Assert.That(living.read.slope.v[c], Is.LessThan(0.3f));
            if (living.grows[c] == Grows.Wood) Assert.That(living.salt.v[c], Is.LessThanOrEqualTo(LivingLand.SaltKills));
            if (living.grows[c] is Grows.Wood or Grows.Meadow) Assert.That(living.read.slope.v[c], Is.LessThan(LivingLand.BareSlope + 0.05f));
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheGreatTreesAreFewApartAndEachHasAReason(int seed)
    {
        var living = Of(seed);
        Assert.That(living.trees.Count, Is.InRange(8, 18));
        foreach (var t in living.trees)
        {
            Assert.That(t.why, Is.Not.Empty);
            Assert.That(living.read.Dry(t.at), $"{t.at}");
            Assert.That(living.read.slope[t.at], Is.LessThan(0.4f));
            foreach (var o in living.trees) Assert.That(o == t || (o.at - t.at).magnitude >= LivingLand.TreesApart);
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheHerdsDrinkAtWaterAndNoTrackCrossesACliffOrTheSea(int seed)
    {
        var living = Of(seed);
        Assert.That(living.beasts.Of(Haunt.Drink).All(p => living.read.toStream[p.at] < 10f));
        Assert.That(living.beasts.tracks, Is.Not.Empty);
        foreach (var t in living.beasts.tracks)
        {
            Assert.That(living.beasts.Steepest(t.line), Is.LessThan(0.55f), $"{t.from} to {t.to}");
            foreach (var p in t.line) Assert.That(living.Land[p] > 0.2f || living.read.toStream[p] < 6f, $"{p}");
        }
    }

    [Test]
    public void TheSameIslandGivesTheSameLifeToTheBit()
    {
        LivingLand a = Of(21), b = Made(21);
        Assert.That(b.grows, Is.EqualTo(a.grows));
        Assert.That(b.trees.ConvertAll(t => (t.at, t.size, t.why)), Is.EqualTo(a.trees.ConvertAll(t => (t.at, t.size, t.why))));
        Assert.That(b.beasts.tracks.SelectMany(t => t.line), Is.EqualTo(a.beasts.tracks.SelectMany(t => t.line)));
    }

    [Test]
    public void WhatIsKeptIsUnderHalfAMegabyte() => Assert.That(LivingTold.Of(Of(21)).Bytes, Is.LessThan(512 * 1024));
}
