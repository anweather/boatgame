// Life before the city and gravel by its streams on one ground (#1807, #1819): every town has two places that lie where they do because of what grew there; the bird cliff's fields lie over its brow and its road follows the puffins' lane; fields are whole plots with a balk round each; every ground's streams have its own stones, and nothing takes root in a bed.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class LifeAndGravelTests
{
    static readonly Dictionary<(string, bool), (FreshCity city, List<FreshTown> towns)> made = new();

    static (FreshCity city, List<FreshTown> towns) Laid(string kind, bool life)
    {
        if (made.TryGetValue((kind, life), out var known)) return known;
        var recipe = CityRecipes.Kept(kind);
        var city = new FreshCity(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe.seed, recipe, life);
        var towns = CityRecipes.TownsKept().Where(t => t.file.StartsWith(kind + "-", System.StringComparison.Ordinal)).Select(t => CityRecipes.KeptTown(kind, t.file.Substring(kind.Length + 1).Replace(".json", "")));
        return made[(kind, life)] = (city, CityTowns.Lay(city, towns, recipe.seed));
    }

    [TestCase("chalk", "Whitepit")]
    [TestCase("chalk", "Withyford")]
    [TestCase("stilt", "Crabwater")]
    [TestCase("stilt", "Rootend")]
    [TestCase("cone", "Glassface")]
    [TestCase("cone", "Blacksand")]
    public void EveryTownHasTwoPlacesThatLieWhereTheyDoBecauseOfWhatGrewThere(string kind, string town)
    {
        FreshTown was = Laid(kind, false).towns.Find(t => t.recipe.name == town), now = Laid(kind, true).towns.Find(t => t.recipe.name == town);
        var answers = LivingAnswers.Of(now.laid, was.laid).Where(a => a.Moved).ToList();
        foreach (var a in answers) TestContext.Out?.WriteLine(a.Said);
        Assert.That(answers.Select(a => a.place).Distinct().Count(), Is.GreaterThanOrEqualTo(2));
        Assert.That(new CityPromises(now.laid).Wrong, Is.LessThanOrEqualTo(new CityPromises(was.laid).Wrong));
        Assert.That(now.laid.plots.Houses, Is.GreaterThanOrEqualTo(was.laid.plots.Houses * 0.93f));
    }

    [Test]
    public void TheWayToTheWedgesIsLaidOnlyWhereAWoodGrewFirst()
    {
        static bool Has(bool life) => Laid("chalk", life).towns.Find(t => t.recipe.name == "Whitepit").laid.ways.all.Exists(w => w.name == "Wedge Lane");
        Assert.That(Has(true));
        Assert.That(Has(false), Is.False);
    }

    [Test]
    public void TheBirdCliffsFieldsLieOverTheBrowAndItsRoadGoesByThePuffinsLane()
    {
        FreshCity was = Laid("cliff", false).city, now = Laid("cliff", true).city;
        Assert.That(was.read.Height(was.districts.fields), Is.LessThan(40f));
        Assert.That(now.read.Height(now.districts.fields), Is.GreaterThan(60f));
        Assert.That(now.ways.all.Find(w => w.name == "Fowlers' Way").beaten);
        Assert.That(now.ways.under, Is.Not.Null);
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void TheRoadOverTheBrowLiesOnTheLandAndNotInACuttingAndEveryDoorIsReached(int seed)
    {
        var recipe = CityRecipes.Kept("cliff");
        var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), WorldSites.WeatherFrom(WorldSites.GameSeed), seed, recipe, true);
        foreach (var w in city.level.ways.Where(w => w.name is "Fowlers' Way" or "Thorn Way"))
            for (int k = 0; k < w.line.Count; k++) Assert.That(city.land.worn[w.Flat(k)] - w.line[k].y, Is.LessThan(10f), $"{w.name} at {w.Flat(k)}");
        foreach (var p in new CityPromises(city).all.Where(p => p.name.StartsWith("streets no steeper") || p.name.StartsWith("doors walked"))) Assert.That(p.wrong, Is.Empty, p.name);
        var thorn = city.Plan.areas.Find(a => a.name == "the bent thorn");
        Assert.That(thorn, Is.Not.Null);
        Assert.That(float.IsNegativeInfinity(thorn.top) || Mathf.Abs(thorn.top - city.land.worn[thorn.at]) < 1f, "a square off the planner's fine ground lies as the land does");
    }

    [TestCase("cone")]
    [TestCase("bone")]
    [TestCase("cliff")]
    [TestCase("caps")]
    [TestCase("chalk")]
    public void TheFieldsAreWholePlotsOnGroundAPloughCanWork(string kind)
    {
        var city = Laid(kind, true).city;
        var fields = city.districts.FieldsRound(city.Plan, city.land.shape.recipe.seed).ToList();
        Assert.That(fields.Sum(f => f.whole.Count), Is.GreaterThanOrEqualTo(3));
        foreach (var f in fields)
            foreach (var balk in f.Balks(1.2f))
            {
                Assert.That((balk[0] - balk[^1]).magnitude, Is.LessThan(0.01f));
                foreach (var p in balk) Assert.That(f.Plot(p, out _, out _) && city.read.slope[p] < FieldPatch.SteepestField * 1.5f, $"{p}");
            }
        foreach (var f in Laid(kind, false).city.districts.FieldsRound(Laid(kind, false).city.Plan, 1)) Assert.That(f.whole, Is.Null);
    }

    static MadeGround Ground(FreshCity city)
    {
        city.land.shape.runs = city.land.Runs;
        city.land.shape.given = p => city.land.worn[p];
        return new MadeGround(city.land.shape, 720f, 4f) { gravel = true };
    }

    static float Bright(string kind)
    {
        Ground(Laid(kind, true).city).Looks(out var gravel, out _);
        return gravel.r * 0.21f + gravel.g * 0.72f + gravel.b * 0.07f;
    }

    [Test]
    public void EveryGroundsStreamsHaveItsOwnStones()
    {
        Assert.That(Bright("cone"), Is.LessThan(0.06f), "black sand and lava");
        Assert.That(Bright("bone"), Is.GreaterThan(0.6f), "white bone shore");
        Assert.That(Bright("cliff"), Is.InRange(0.3f, 0.6f));
        Assert.That(Bright("caps"), Is.InRange(0.12f, 0.35f));
    }

    [TestCase("cone")]
    [TestCase("caps")]
    public void NothingTakesRootInAStreamsBed(string kind)
    {
        var city = Laid(kind, true).city;
        var ground = Ground(city);
        var land = new LivingByStreams(LivingChanged.Of(city), ground.InABed);
        int beds = 0;
        foreach (var s in ground.Stations)
        {
            if (s.inland < 1f || s.first) continue;
            beds++;
            Assert.That(land.At(s.at).grows, Is.EqualTo(Grows.Bed));
        }
        Assert.That(beds, Is.GreaterThan(60));
        Assert.That(land.Stood.Count(s => ground.InABed(s.at)), Is.Zero);
    }
}
