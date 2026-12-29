// What each step of a fresh city promises (#1792), on three islands: the land runs down to the sea, the harbour holds a ship, each district says why, the main ways reach every place, what is dug is about what is raised, every block hangs together and no end is without a reason, each house stands at its street's height and in nobody's way, and the same island gives the same city. All of it with the island's life before the city too (#1807).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture(false), TestFixture(true)]
public class FreshCityTests
{
    static readonly int[] Seeds = { 18, 23, 7 };
    static readonly Dictionary<(int, bool), FreshCity> made = new();
    readonly bool lifeFirst;

    public FreshCityTests(bool lifeFirst) => this.lifeFirst = lifeFirst;

    FreshCity Of(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue((seed, lifeFirst), out var city)) made[(seed, lifeFirst)] = city = Made(seed);
            return city;
        }
    }

    FreshCity Made(int seed) => new(FreshIsland.Shape(Chalk.land, seed), new Vector2(0.6f, 0.8f), seed, Chalk, lifeFirst);

    static CityRecipe Chalk => CityRecipes.Kept("chalk");

    [TestCaseSource(nameof(Seeds))]
    public void EveryStreamRunsDownToTheSeaOrToAnother(int seed)
    {
        var land = Of(seed).land;
        Assert.That(land.streams.all, Is.Not.Empty);
        foreach (var s in land.streams.all)
            for (int k = 1; k < s.many; k++) Assert.That(s.bed[k], Is.LessThanOrEqualTo(s.bed[k - 1]));
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheHarbourHasShipsWaterAndNothingDryFloods(int seed)
    {
        var read = Of(seed).read;
        Assert.That(read.harbour.deepOff, Is.LessThan(read.LongestDredge * 2f));
        for (int c = 0; c < read.slope.v.Length; c += 7)
            if (read.Dry(read.slope.At(c))) Assert.That(read.land.worn[read.slope.At(c)], Is.GreaterThan(read.WavesReach));
    }

    [TestCaseSource(nameof(Seeds))]
    public void EveryDistrictSaysWhyAndTheGreatHouseLooksDownOnTheMarket(int seed)
    {
        var d = Of(seed).districts;
        foreach (var one in d.all) Assert.That(one.why, Is.Not.Empty, one.kind);
        Assert.That(d.read.Height(d.great), Is.GreaterThan(d.read.Height(d.market)));
        Assert.That((d.market - d.quay).magnitude, Is.InRange(d.Recipe.market.least, d.Recipe.market.most));
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheMainWaysReachEveryPlaceTheyAreFor(int seed)
    {
        var city = Of(seed);
        var d = city.districts;
        foreach (var (name, place) in new[] { ("quay", d.quay), ("market", d.market), ("great house", d.great), ("fields", d.fields), ("works", d.works) }) Assert.That(city.ways.all.Min(w => w.Nearest(place, out _)), Is.LessThan(6f), name);
        Assert.That(city.ways.all.All(w => w.why.Length > 0));
    }

    [TestCaseSource(nameof(Seeds))]
    public void WhatIsDugIsAboutWhatIsRaisedAndNoWallIsOverTall(int seed)
    {
        var l = Of(seed).level;
        Assert.That(l.cut / l.filled, Is.InRange(0.6f, 1.75f));
        foreach (var c in l.courts) Assert.That(l.ground[c.at], Is.EqualTo(c.y).Within(0.01f), c.name);
        foreach (var s in l.strips)
            for (int k = 2; k < s.way.line.Count - 2; k++)
                foreach (int side in new[] { 0, 1 })
                    if (s.deep[side][k] >= l.LeastDeep) Assert.That(Mathf.Abs(l.before[s.way.Flat(k) + Levelled.Side(s.way, k, side) * (s.way.half + 6f)] - s.way.line[k].y), Is.LessThan(l.CoreWallHigh + 1f));
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheStreetsAreOnePieceAndNoEndOrCornerIsWithoutAReason(int seed)
    {
        var s = Of(seed).streets;
        Assert.That(s.Pieces().Distinct().Count(), Is.EqualTo(1));
        foreach (var c in s.corners) Assert.That(c.reason, Is.Not.Null.And.Not.Empty);
        foreach (var (_, reason) in s.ends) Assert.That(reason, Is.Not.Empty);
    }

    [TestCaseSource(nameof(Seeds))]
    public void EachHouseStandsAtItsStreetsHeightAndInNobodysWay(int seed)
    {
        var city = Of(seed);
        var all = city.plots.all;
        Assert.That(city.plots.Houses, Is.GreaterThan(90));
        for (int i = 0; i < all.Count; i++)
        {
            var p = all[i];
            var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
            foreach (float x in new[] { -0.9f, 0f, 0.9f })
                foreach (float y in new[] { -0.9f, 0f, 0.9f }) Assert.That(city.level.ground[box.At(x, y)], Is.EqualTo(p.y).Within(0.8f), $"{p.type} at {p.at}");
            if (p.on != null) Assert.That(p.on.Nearest(p.at + p.front * (p.deep * 0.5f), out _) - p.on.half, Is.InRange(0f, 1.2f), $"{p.type} at {p.at}");
            for (int j = 0; j < i; j++) Assert.That(box.Meets(new SquareOblong(all[j].at, all[j].front, all[j].wide, all[j].deep), 0f), Is.False, $"{p.type} and {all[j].type} at {p.at}");
            foreach (var w in city.level.ways) Assert.That(w.Nearest(p.at, out _), Is.GreaterThan(w.half), $"{p.type} on {w.name}");
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void TheCoreIsFullerThanTheEdgeAndSideStreetsAreHalfAsBroadAsMainOnes(int seed)
    {
        var city = Of(seed);
        float Built(bool dense)
        {
            float built = 0f, all = 0f;
            foreach (var w in city.level.ways.Where(w => w.kind != CityStreetKind.Lane && w.name != "Down Road"))
                for (int k = 0; k < w.line.Count; k++)
                {
                    if (city.level.CourtAt(w.Flat(k)) != null || Levelled.Dense(city.districts.At(w.Flat(k))) != dense) continue;
                    all += 1f;
                    if (city.plots.all.Any(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(w.Flat(k)) < w.half + 1.5f)) built += 1f;
                }
            return built / Mathf.Max(1f, all);
        }
        Assert.That(Built(true), Is.GreaterThan(0.6f).And.GreaterThan(Built(false)));
        Assert.That(Chalk.streets.rowHalf * 2f, Is.LessThanOrEqualTo(Chalk.streets.mainHalf * 1.05f));
        Assert.That(city.plots.Houses, Is.InRange(105, 145));
    }

    [TestCaseSource(nameof(Seeds))]
    public void ASquareAtACornerIsLevelAndEveryWallHoldsSomething(int seed)
    {
        var l = Of(seed).level;
        foreach (var c in l.corners)
            for (int k = 0; k < 8; k++)
                Assert.That(l.ground[c.at + new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)) * (c.radius - 0.5f)], Is.EqualTo(c.y).Within(0.3f), c.name);
        foreach (var r in l.runs) Assert.That(Enumerable.Range(0, r.line.Count).Average(k => r.line[k].y - l.ground[new Vector2(r.line[k].x, r.line[k].z) + r.outward[k] * Levelled.FootAt]), Is.GreaterThan(Levelled.Shows * 0.7f), r.name);
    }

    [TestCaseSource(nameof(Seeds))]
    public void NoDugGroundIsLeftSteepWhereThereIsRoomForABank(int seed)
    {
        var city = Of(seed);
        var g = city.level.ground;
        int steep = 0, dug = 0;
        for (int o = g.wide; o < g.v.Length - g.wide; o++)
        {
            if (Mathf.Abs(g.v[o] - city.level.before.v[o]) < 0.3f) continue;
            dug++;
            if (Mathf.Abs(g.v[o] - g.v[o + 1]) < 0.7f && Mathf.Abs(g.v[o] - g.v[o + g.wide]) < 0.7f) continue;
            var p = g.At(o);
            if (city.level.runs.Any(r => r.line.Any(q => new Vector2(q.x - p.x, q.z - p.y).sqrMagnitude < 6f)) || city.level.ways.Any(w => w.Nearest(p, out _) < w.half + 1.5f) || city.level.courts.Concat(city.level.corners).Any(c => (c.at - p).magnitude < c.radius + 2f) || city.plots.all.Concat(city.plots.greens).Any(b => new SquareOblong(b.at, b.front, b.wide, b.deep).Off(p) < 1.7f)) continue;
            steep++;
        }
        Assert.That(steep, Is.LessThan(dug * 0.003f));
    }

    [TestCaseSource(nameof(Seeds))]
    public void EveryHouseIsInThePlanAndWaterIsAShortCarry(int seed)
    {
        var city = Of(seed);
        Assert.That(city.Plan.plots.Count, Is.EqualTo(city.plots.all.Count));
        Assert.That(city.Plan.people, Is.GreaterThan(city.plots.Houses));
        var wells = city.Plan.furniture.Where(f => f.kind == "well-head").Select(f => f.at).Concat(city.Plan.areas.Where(a => a.kind != CityOpen.Green).Select(a => a.at)).ToList();
        foreach (var p in city.plots.all.Where(p => p.Home)) Assert.That(wells.Min(w => (w - p.at).magnitude), Is.LessThan(100f), $"{p.at}");
    }

    [Test]
    public void TheSameIslandGivesTheSameCityToTheBit()
    {
        FreshCity a = Of(18), b = Made(18);
        Assert.That(b.level.ground.v, Is.EqualTo(a.level.ground.v));
        Assert.That(b.plots.all.ConvertAll(p => (p.type, p.at, p.front, p.y)), Is.EqualTo(a.plots.all.ConvertAll(p => (p.type, p.at, p.front, p.y))));
        Assert.That(b.Plan.furniture.ConvertAll(f => (f.kind, f.at)), Is.EqualTo(a.Plan.furniture.ConvertAll(f => (f.kind, f.at))));
    }
}
