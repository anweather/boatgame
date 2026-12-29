using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The chalk city planned after its island's life (#1807): it stands clear of the oldest trees or makes a square under one, takes meadow for its fields and gardens and no marsh for anything, keeps its count of homes within a tenth and every promise its people cannot do without; and what its people changed is thicker with distance, stands on no street and in no house, and is small to keep.
public class LivingCityTests
{
    static readonly int[] Seeds = { 21, 18, 23, 7 };
    static readonly Dictionary<int, (FreshCity was, FreshCity now, GrownLand lived)> made = new();

    static (FreshCity was, FreshCity now, GrownLand lived) Of(int seed)
    {
        lock (made)
        {
            if (made.TryGetValue(seed, out var known)) return known;
            var now = Laid(seed, true);
            return made[seed] = (Laid(seed, false), now, LivingChanged.Of(now));
        }
    }

    static FreshCity Laid(int seed, bool life)
    {
        var chalk = CityRecipes.Kept("chalk");
        return new FreshCity(FreshIsland.Shape(chalk.land, seed), new Vector2(0.6f, 0.8f), seed, chalk, life);
    }

    [TestCaseSource(nameof(Seeds))]
    public void ItsHomesStayWithinATenthAndItsPromisesAreKept(int seed)
    {
        var (was, now, _) = Of(seed);
        Assert.That(now.plots.Houses, Is.EqualTo(was.plots.Houses).Within(10).Percent);
        CityPromises before = new(was), after = new(now);
        foreach (var p in after.all)
            if (System.Array.IndexOf(LandFirstCities.CannotDoWithout, p.name) >= 0) Assert.That(p.Kept, $"{p.name}: {string.Join("; ", p.wrong)}");
        TestContext.Out?.WriteLine($"seed {seed}: {before.all.Sum(p => p.wrong.Count)} faults before, now {after.all.Sum(p => p.wrong.Count)}: {string.Join("; ", after.all.SelectMany(p => p.wrong))} | {string.Join("; ", before.all.SelectMany(p => p.wrong))}");
        Assert.That(after.all.Sum(p => p.wrong.Count), Is.LessThanOrEqualTo(before.all.Sum(p => p.wrong.Count) + 2));
    }

    [TestCaseSource(nameof(Seeds))]
    public void NoHouseAndNoStreetStandsOnAnOldTreesRoots(int seed)
    {
        var now = Of(seed).now;
        foreach (var t in now.read.living.trees)
        {
            foreach (var p in now.plots.all) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(t.at), Is.GreaterThan(4f), $"{p.type} by {t.at}");
            foreach (var w in now.level.ways) Assert.That(w.Nearest(t.at, out _), Is.GreaterThan(w.half + t.stem), $"{w.name} by {t.at}");
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void ASquareUnderATreeHasTheTreeInItAndAStreetToIt(int seed)
    {
        var now = Of(seed).now;
        foreach (var c in now.level.courts.Where(c => c.kind == Levelled.UnderATree))
        {
            Assert.That(now.read.living.trees.Exists(t => c.Holds(t.at, t.crown * 0.5f)));
            Assert.That(now.level.ways.Exists(w => w.Within(c.at, c.radius)));
        }
        Assert.That(Seeds.Count(s => Of(s).now.ways.under != null), Is.GreaterThanOrEqualTo(2));
    }

    [TestCaseSource(nameof(Seeds))]
    public void FieldsAndGardensLieInTheMeadowAndNothingInTheMarsh(int seed)
    {
        var now = Of(seed).now;
        var living = now.read.living.living;
        Assert.That(living.At(now.districts.fields), Is.EqualTo(Grows.Meadow));
        foreach (var p in now.plots.all) Assert.That(living.At(p.at), Is.Not.EqualTo(Grows.Reed), p.type);
        foreach (var c in now.level.courts) Assert.That(living.At(c.at), Is.Not.EqualTo(Grows.Reed), c.name);
    }

    [TestCaseSource(nameof(Seeds))]
    public void AWayThatFollowsATrackIsNoSteeperThanTheEasiestWay(int seed)
    {
        var (was, now, _) = Of(seed);
        float Steepest(FreshWay w) => Enumerable.Range(1, w.line.Count - 1).Max(k => Mathf.Abs(w.line[k].y - w.line[k - 1].y) / (w.Flat(k) - w.Flat(k - 1)).magnitude);
        foreach (var w in now.ways.all.Where(w => w.why.EndsWith(MainWays.Beaten)))
            if (was.ways.all.Find(o => o.name == w.name) is { } plain) Assert.That(Steepest(w), Is.LessThan(Steepest(plain) + 0.06f), w.name);
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheWoodIsThickerWithDistance(int seed)
    {
        var (_, now, lived) = Of(seed);
        var living = now.read.living.living;
        float Left(float from, float to)
        {
            var at = Enumerable.Range(0, living.grows.Length).Where(c => living.grows[c] == Grows.Wood && living.read.slope.v[c] < 0.25f).Select(living.Land.At).Where(p => now.plots.all.Min(h => (h.at - p).magnitude) is var d && d > from && d < to).ToList();
            return at.Count == 0 ? float.NaN : at.Average(p => lived.At(p).Of(Grows.Wood));
        }
        float near = Left(0f, 60f), middle = Left(60f, 160f), far = Left(420f, 2000f);
        Assert.That(far, Is.GreaterThan(0.85f));
        Assert.That(near, Is.NaN.Or.LessThan(0.3f));
        Assert.That(middle, Is.NaN.Or.LessThan(far));
    }

    [TestCaseSource(nameof(Seeds))]
    public void WhatPeoplePlantedAndCutStandsOnNoStreetAndInNoHouse(int seed)
    {
        var (_, now, lived) = Of(seed);
        Assert.That(new[] { IslandPlant.Hawthorn, IslandPlant.ShelfStump, IslandPlant.Oak }.All(k => lived.stood.Count(s => s.kind == k) > 20));
        foreach (var s in lived.stood)
        {
            foreach (var w in now.level.ways) Assert.That(!w.Within(s.at, w.half + s.stem), $"{s.kind} on {w.name}");
            foreach (var p in now.plots.all) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(s.at), Is.GreaterThan(s.stem), $"{s.kind} in a {p.type}");
        }
        foreach (var t in lived.tracks)
            foreach (var q in t.line)
                foreach (var p in now.plots.all) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(q), Is.GreaterThan(0.5f));
        Assert.That(lived.Bytes, Is.LessThan(420 * 1024));
    }
}
