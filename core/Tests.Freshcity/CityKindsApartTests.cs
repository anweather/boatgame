// The kinds made from recipes are cities of their own and not one city in other clothes (#1794): the cone climbs by stairs between level terraces with houses on their uphill side alone, the stilt city stands in the tide on boards with channels between its rows and its mud unmoved, the chalk city does neither; each told from its plan alone.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityKindsApartTests
{
    static readonly Dictionary<string, FreshCity> made = new();

    const float OnTheFoot = 0.3f;

    static FreshCity Of(string kind)
    {
        lock (made)
        {
            if (made.TryGetValue(kind, out var known)) return known;
            var r = CityRecipes.Kept(kind);
            return made[kind] = new FreshCity(FreshIsland.Shape(r.land, r.seed), GroundLayers.WeatherFrom(r.seed), r.seed, r);
        }
    }

    static float Steps(FreshCity city)
    {
        float steps = 0f, all = 0f;
        foreach (var w in city.level.ways)
            for (int k = 1; k < w.line.Count; k++)
            {
                float run = (w.Flat(k) - w.Flat(k - 1)).magnitude;
                all += run;
                if (Mathf.Abs(w.line[k].y - w.line[k - 1].y) > run * StreetGrades.StepsFrom) steps += run;
            }
        return steps / all;
    }

    static float OverWater(FreshCity city) => city.plots.all.Count(p => p.Home && city.land.bed[p.at] < 0f) / (float)city.plots.Houses;

    static float Climbs(FreshCity city) => city.level.ways.SelectMany(w => w.line.Points).Max(p => p.y) - city.level.ways.SelectMany(w => w.line.Points).Min(p => p.y);

    [Test]
    public void OnlyTheStiltCityStandsInTheTide()
    {
        Assert.That(OverWater(Of("stilt")), Is.GreaterThan(0.8f));
        Assert.That(OverWater(Of("cone")), Is.Zero);
        Assert.That(OverWater(Of("chalk")), Is.Zero);
    }

    [Test]
    public void OnlyTheConeClimbsAMountainByStairs()
    {
        Assert.That(Steps(Of("cone")), Is.GreaterThan(0.05f));
        Assert.That(Steps(Of("chalk")), Is.LessThan(Steps(Of("cone"))));
        Assert.That(Steps(Of("stilt")), Is.Zero);
        Assert.That(Climbs(Of("cone")), Is.GreaterThan(2f * Climbs(Of("chalk"))));
    }

    [Test]
    public void NineInTenOfTheConesHousesBackOntoTheHill()
    {
        var city = Of("cone");
        var rows = city.plots.all.Where(p => p.Home && p.on is { terrace: true }).ToList();
        float falls = rows.Count(p => city.read.smooth[p.at] < city.read.smooth[p.at + p.front * (p.deep * 0.5f + p.on.half)] - 1f) / (float)rows.Count;
        Assert.That(rows.Count, Is.GreaterThan(80));
        Assert.That(falls, Is.LessThan(0.1f));
    }

    [Test]
    public void TheMudUnderTheBoardsIsNeverMovedAndItsCreeksReachTheDeep()
    {
        var city = Of("stilt");
        foreach (var p in city.plots.all) Assert.That(city.life.Ground(p.at), Is.EqualTo(city.land.bed[p.at]));
        Assert.That(city.level.runs, Is.Empty);
        Assert.That(city.land.flats.creeks.Count, Is.GreaterThan(8));
        Assert.That(city.land.flats.creeks.Count(c => city.land.bed[c.line[0]] < -city.read.ShipDeep * 0.4f), Is.GreaterThan(4));
    }

    [Test]
    public void RaftsComeToTheStiltCitysMarket()
    {
        var city = Of("stilt");
        Assert.That(city.read.toStream[city.districts.market], Is.LessThan(city.level.MarketRadius + 12f));
        Assert.That(city.Plan.furniture.Count(f => f.kind == city.land.recipe.things.afloat && (f.at - city.districts.market).magnitude < 45f), Is.GreaterThan(2));
        Assert.That(city.Plan.boarded, Is.True);
    }

    [TestCase("cone")]
    [TestCase("stilt")]
    public void TheSameRecipeAndSeedGiveTheSameCityToTheBit(string kind)
    {
        FreshCity a = Of(kind);
        var r = CityRecipes.Kept(kind);
        var b = new FreshCity(FreshIsland.Shape(r.land, r.seed), GroundLayers.WeatherFrom(r.seed), r.seed, r);
        Assert.That(b.land.bed.v, Is.EqualTo(a.land.bed.v));
        Assert.That(b.level.ground.v, Is.EqualTo(a.level.ground.v));
        Assert.That(b.plots.all.ConvertAll(p => (p.type, p.at, p.front, p.y)), Is.EqualTo(a.plots.all.ConvertAll(p => (p.type, p.at, p.front, p.y))));
    }

    [Test]
    public void TheSaltCitysDikesRunSquareAndShutInItsPans()
    {
        var city = Of("salt");
        var along = city.districts.seaward;
        foreach (var w in city.level.ways)
            for (int k = 1; k < w.line.Count; k++)
                Assert.That(Mathf.Abs(Vector2.Dot((w.Flat(k) - w.Flat(k - 1)).normalized, along)), Is.LessThan(0.02f).Or.GreaterThan(0.999f), w.name);
        Assert.That(city.plots.pans.Count, Is.GreaterThan(8));
        foreach (var pan in city.plots.pans)
        {
            Assert.That(city.level.ground[pan.mid], Is.EqualTo(DikesAndPans.Floor).Within(0.01f));
            Assert.That(city.plots.all.Any(p => pan.Meets(new SquareOblong(p.at, p.front, p.wide, p.deep), 0f)), Is.False);
        }
        Assert.That(Of("chalk").plots.pans, Is.Empty);
    }

    [Test]
    public void TheBoneCitysMainStreetRunsBetweenRibsNobodyBuildsOn()
    {
        var city = Of("bone");
        var whale = city.districts.whale;
        Assert.That(whale, Is.Not.Null);
        var spine = city.level.ways.First(w => w.name == "The Spine");
        foreach (var rib in whale.ribs)
        {
            Assert.That(spine.Nearest(rib.at, out _), Is.LessThan(2f));
            foreach (int hand in new[] { 1, -1 })
            {
                var foot = rib.Foot(hand);
                Assert.That(city.level.ways.Min(w => w.Nearest(foot, out _) - w.half), Is.GreaterThan(0f));
                Assert.That(city.plots.all.Min(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(foot)), Is.GreaterThan(GreatWhale.FootRound * 0.9f));
            }
        }
        Assert.That(city.level.ways.Count(w => w.terrace), Is.GreaterThan(5));
        foreach (var other in new[] { "chalk", "cone", "stilt", "salt" }) Assert.That(Of(other).districts.whale, Is.Null, other);
    }

    [Test]
    public void ASaltDikeNobodyLivesOnHasThePansWorkOnIt()
    {
        var city = Of("salt");
        string[] things = city.land.recipe.things.pans;
        Assert.That(city.plots.panWork.Count, Is.GreaterThan(5));
        foreach (var w in city.plots.panWork)
        {
            Assert.That(city.Plan.furniture.Exists(f => things.Take(2).Contains(f.kind) && (f.at - w.stand.at).magnitude < 1.5f), $"a hut or a pump on the stand at {w.stand.at}");
            Assert.That(city.Plan.furniture.Count(f => things.Contains(f.kind) && (f.at - w.at).magnitude < w.length), Is.GreaterThan(1), $"what the pans need along the dike at {w.at}");
        }
    }

    [Test]
    public void ACliffHouseStandsOnTheRocksSideOfItsGalleryAndTheDropHasARail()
    {
        var city = Of("cliff");
        var smooth = city.read.smooth;
        int under = 0, homes = 0;
        foreach (var p in city.plots.all.Where(p => p.Home && p.on != null && p.on.terrace))
        {
            homes++;
            var across = p.at + p.front * (p.deep * 0.5f + p.on.half * 2f + 2f);
            float rises = (smooth[across] - smooth[p.at]) / (across - p.at).magnitude;
            if (rises > OnTheFoot) under++;
        }
        Assert.That(homes, Is.GreaterThan(100));
        Assert.That(under, Is.LessThan(homes / 40), "homes on the drop's side");
        Assert.That(city.Plan.furniture.Count(f => f.kind == city.land.recipe.things.edge), Is.GreaterThan(150));
        Assert.That(city.plots.all.Max(p => p.y) - city.plots.all.Min(p => p.y), Is.GreaterThan(30f));
        Assert.That(city.level.walls, Is.Null);
    }

    [Test]
    public void TheCliffCityHangsInItsFaceGalleryOverGallery()
    {
        var hung = new HungInTheFace(Of("cliff"));
        Assert.That(hung.high, Is.GreaterThan(0.8f), "most homes hang high over the foot");
        Assert.That(hung.galleries, Is.GreaterThanOrEqualTo(5));
        Assert.That(hung.bare, Is.InRange(0.4f, 0.85f), "rock is left between the galleries, and not only rock");
        Assert.That(hung.highest - hung.lowest, Is.GreaterThan(40f));
    }

    [Test]
    public void TheFaceIsSteeperThanAnythingGrowsOnAndBareFromItsFootToItsBrow()
    {
        var shape = Of("cliff").land.shape;
        int bare = 0, steep = 0;
        for (float x = -shape.recipe.Reach; x < shape.recipe.Reach; x += 6f)
            for (float y = -shape.recipe.Reach; y < shape.recipe.Reach; y += 6f)
            {
                var p = new Vector2(x, y);
                float h = shape.Natural(p, out float inland, out _);
                if (h is < 14f or > 60f || !SeaFace.Bare(shape.recipe, p, inland, h)) continue;
                bare++;
                var up = new Vector2(shape.Natural(p + Vector2.right) - shape.Natural(p - Vector2.right), shape.Natural(p + Vector2.up) - shape.Natural(p - Vector2.up)) * 0.5f;
                if (up.magnitude > IslandShape.CliffSlope) steep++;
            }
        Assert.That(bare, Is.GreaterThan(500));
        Assert.That(steep / (float)bare, Is.GreaterThan(0.95f));
    }

    [TestCase("chalk")]
    [TestCase("cliff")]
    [TestCase("cone")]
    public void NoSharpWedgeStandsBesideThePier(string kind)
    {
        var level = Of(kind).level;
        var landing = level.courts[0];
        int walls = 0, bare = 0, wedges = 0;
        foreach (var (on, way, _, _) in landing.form.AlongTheRim(1f, -1f))
        {
            if (Vector2.Dot(way, level.main.districts.seaward) < 0.7f || level.ways.Exists(w => w.Nearest(on + way, out _) < w.half + 3f)) continue;
            float falls = level.ground[on - way] - level.ground[on + way * 2f];
            if (falls < Levelled.Drop) continue;
            if (level.InAWall(on + way * 0.6f, 1.6f)) walls++;
            else bare++;
            float least = landing.y;
            bool again = false;
            for (float off = 0f; off < 3.5f; off += 0.25f)
            {
                float high = level.ground[on + way * off];
                again |= high > least + 1f;
                least = Mathf.Min(least, high);
            }
            if (again) wedges++;
        }
        Assert.That(walls, Is.GreaterThan(5));
        Assert.That(bare, Is.LessThanOrEqualTo(1), "ground falls away from the landing with no wall under it");
        Assert.That(wedges, Is.LessThanOrEqualTo(1), "ground stands up again before the landing's wall");
    }
}
