// A city of lashed hulks from its recipe (#1794): every recipe kept keeps its promises, the asking finds a fault put there, a mistake is told with its line, the swell behind an island is less than before it, and nobody stands in the water.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HulkCityTests
{
    static HulkCity City(int seed = 0, string kind = "hulks")
    {
        var recipe = HulkRecipe.Kept(kind);
        if (seed == 0) seed = recipe.seed;
        return new HulkCity(FreshIsland.Shape(recipe.land, seed), GroundLayers.WeatherFrom(seed), seed, recipe);
    }

    static readonly System.Lazy<HulkCity> kept = new(() => City());

    static HulkPromises.Promise Asked(HulkCity city, string name) => new HulkPromises(city).all.Single(p => p.name.StartsWith(name));

    [Test]
    public void EveryPromiseIsKept()
    {
        var said = new HulkPromises(kept.Value);
        Assert.IsEmpty(said.all.SelectMany(p => p.wrong.Select(w => $"{p.name}: {w}")));
        Assert.Greater(kept.Value.pack.Homes, 150);
    }

    [Test]
    public void TheSameTwice()
    {
        var again = City();
        Assert.AreEqual(kept.Value.place.at, again.place.at);
        CollectionAssert.AreEqual(kept.Value.Plan.buildings.Select(b => (b.household.name, b.at)), again.Plan.buildings.Select(b => (b.household.name, b.at)));
        CollectionAssert.AreEqual(kept.Value.Plan.ways.Select(w => (w.name, w.line[0])), again.Plan.ways.Select(w => (w.name, w.line[0])));
    }

    [Test]
    public void AWayTakenOutIsFound()
    {
        var city = City();
        city.Plan.ways.RemoveAll(w => w.name == city.pack.tiers[2].of.row);
        Assert.IsNotEmpty(Asked(city, "doors walked to").wrong);
    }

    [Test]
    public void AShipInAWayIsFound()
    {
        var city = City();
        int k = city.Plan.buildings.FindIndex(b => b.kit == HulkLandingKit.HighStern);
        var b = city.Plan.buildings[k];
        city.Plan.buildings.RemoveAt(k);
        HulkLanding.Add(city.Plan, b.kit, b.at + b.front * 4f, b.front, b.wide, b.deep, b.floor, b.rise, b.wall, b.lean, b.chimney, b.mirrored, b.household);
        Assert.IsNotEmpty(Asked(city, "no ship on another").wrong);
    }

    [Test]
    public void AHeavySwellTearsThem()
    {
        var city = City();
        city.place.swell = 4f;
        Assert.IsNotEmpty(Asked(city, "no gangway torn").wrong);
    }

    [Test]
    public void BehindTheIslandTheSwellIsLessThanBeforeIt()
    {
        var city = kept.Value;
        var before = city.water.SwellAt(city.land.weatherFrom * 1400f);
        Assert.Less(city.place.swell, 0.6f * before.high);
        Assert.Greater(Vector2.Dot(before.from, city.land.weatherFrom), 0.8f);
    }

    [Test]
    public void ASecondShipOfANameHasTheSamePeopleAndHerOwnLook()
    {
        var twice = kept.Value.Plan.buildings.Where(b => b.household.name.Contains(HulkHousehold.Another)).ToList();
        Assert.IsNotEmpty(twice);
        foreach (var b in twice) Assert.NotNull(HulkHousehold.Of(b.household.name), b.household.name);
        CollectionAssert.AllItemsAreUnique(kept.Value.Plan.buildings.Select(b => b.household.name));
    }

    [Test]
    public void NobodyStandsInTheWaterOrInAShip()
    {
        var city = kept.Value;
        var pieces = HulkWorks.Pieces(city.pack, HulkSwell.Calm);
        foreach (float hour in new[] { 11f, 18.4f })
        {
            var folk = HulkFolk.Out(city.pack, hour, 3);
            Assert.Greater(folk.Count, 120);
            Assert.IsEmpty(HulkFolk.Amiss(city.pack, folk, pieces));
        }
    }

    [Test]
    public void AShipIsMadeWithHerOwnPlansGangways()
    {
        var city = kept.Value;
        string ship = city.Plan.spans.Select(s => s.to.hull).First(h => h != HulkLanding.Flag);
        var b = city.Plan.Hull(ship);
        var form = HulkLandingKit.FormOf(b);
        Assert.IsNotEmpty(HulkLanding.GatesOf(b, form, city.Plan));
        Assert.AreEqual(2, HulkLanding.GatesOf(HulkLanding.Plan.Hull("the rope seller's hull"), HulkLandingKit.FormOf(HulkLanding.Plan.Hull("the rope seller's hull")), HulkLanding.Plan).Count - 1, "and the hand-laid quarter keeps hers");
    }

    [Test]
    public void TheShipOverTheStreetRidesWithTheStreetAndAHeavySwellPartsThem()
    {
        var ship = kept.Value.pack.through.Single();
        Assert.Less(HulkThrough.Apart(ship, HulkSwell.Calm), 0.001f);
        var city = City();
        city.place.swell = 4f;
        Assert.IsTrue(Asked(city, "no gangway torn").wrong.Any(w => w.StartsWith("the street and the ship")));
    }

    [Test]
    public void PeopleLiveInBoatsInTheBasin()
    {
        Assert.Greater(kept.Value.Plan.boats.Count(b => b.kind == HulkLeeSide.LivedIn), 8);
    }

    [Test]
    public void EveryYardOfTheRecipeIsLaidWithRoomAndMetByItsRow()
    {
        var city = kept.Value;
        CollectionAssert.AreEquivalent(city.recipe.tiers.SelectMany(t => t.yards).Select(y => y.name), city.pack.yards.Select(y => y.name));
        foreach (var y in city.pack.yards)
        {
            float side = y.kind == HulkYardKind.Green ? 3.6f : y.way.half;
            var way = (y.way.line[1] - y.way.line[0]).normalized;
            foreach (float s in new[] { 1f, 5f, 9f })
                foreach (float aside in new[] { -side, side })
                    Assert.Greater(city.Plan.OffHulls(y.way.line[1] - way * s + new Vector2(way.y, -way.x) * aside), 0f, y.name);
            Assert.IsTrue(city.Plan.ways.Any(w => w.kind == HulkWayKind.Row && w.Off(y.way.line[1]) < 0.4f), y.name);
        }
    }

    [Test]
    public void TheGreatShipStandsOverEveryOther()
    {
        var plan = kept.Value.Plan;
        float flag = plan.Hull(HulkLanding.Flag).rise;
        Assert.Less(plan.buildings.Where(b => b.household.name != HulkLanding.Flag).Max(b => b.rise), 0.65f * flag);
    }

    [Test]
    public void OneWalksAshoreFromTheLandingAndNoShipLiesOnTheWay()
    {
        var city = kept.Value;
        var w = city.Plan.Way(HulkShoreWalk.Name);
        Assert.Less(HulkLanding.LengthOf(w.line), HulkShoreWalk.Longest);
        Assert.Less(city.water.Under(city.place.World(w.line[^1])), 0f, "its end lies on the sand");
        Assert.Greater(Enumerable.Range(0, 40).Min(k => city.Plan.OffHulls(HulkLanding.Along(w.line, k * HulkLanding.LengthOf(w.line) / 40f, out _))), w.half);
        var net = new HulkNet(city.Plan);
        int from = net.Near(city.pack.landing, o => o.Afloat), to = net.Near(w.line[^1], o => o == w);
        Assert.Less(net.From(from).far[to], 600f);
    }

    [TestCase("{\n\"kind\": \"hulks\",\n\"pack\": { \"halve\": 60 }\n}", "line 3")]
    [TestCase("{\n\"pack\": { \"half\": 9000 }\n}", "line 2")]
    [TestCase("{\n\"tiers\": [ { \"name\": \"a\", \"row\": \"b\", \"ships\": \"golden\" } ]\n}", "fine, lived, halves, gutted")]
    [TestCase("{ \"name\": \"Nowhere\" }", "tiers")]
    public void AMistakeIsToldWithItsLine(string text, string told)
    {
        var wrong = Assert.Throws<RecipeMistake>(() => HulkRecipe.Of(text));
        StringAssert.Contains(told, wrong.Message);
    }
}
