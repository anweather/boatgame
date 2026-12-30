// The three cities' signs as the game lays them (HeardPlaced, HeardStar, HeardShapes): in a world of the game each city stands more than 100 km from home and has all its signs, on islands somebody lives on; the star stands over the sea's edge and is brighter in dry air than in damp; a thing is laid on dry and nearly flat ground or nowhere; and every shape is a thing of a size a person meets, the mark looked through along z from its seat, and standing on the shore that looks to the city; the star's path on still water alone; and the three things that go by themselves head the way they go.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HeardPlacedTests
{
    static readonly Lazy<(KnownIsles isles, HeardPlaced placed)> world = new(() =>
    {
        var isles = new KnownIsles(1, PaceSettings.Default);
        foreach (var i in isles.isles) i.lived ??= i.key % 4 == 0;
        return (isles, new HeardPlaced(isles, PaceSettings.Default));
    });

    static string Script(string path, [System.Runtime.CompilerServices.CallerFilePath] string here = "") => System.IO.File.ReadAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", path));

    [Test]
    public void ASignThatStandsIsNotShapedAgainEverySecond()
    {
        string text = Script("Crossing/HeardShown.cs");
        var laid = System.Text.RegularExpressions.Regex.Matches(text, @"Put\([^;\n]*?HeardShapes\.");
        Assert.AreEqual(4, laid.Count);
        foreach (System.Text.RegularExpressions.Match put in laid) StringAssert.EndsWith("() => HeardShapes.", put.Value);
    }

    [Test]
    public void EachOfTheThreeHasAllItsSigns()
    {
        var (isles, placed) = world.Value;
        Assert.AreEqual(3, placed.cities.Length);
        foreach (var c in placed.cities)
        {
            Assert.GreaterOrEqual(World.Distance(c.at, World.HomeCentre), FarPlaces.Hidden);
            Assert.IsNotNull(c.inSight);
            Assert.Greater(c.onTheWay.Length, 0);
            foreach (var s in c.onTheWay) Assert.IsTrue(isles.Of(s.isle).lived);
        }
    }

    [Test]
    public void TheStarIsDrawnOverTheSeasEdgeInItsOwnDirection()
    {
        var eye = new Vector3(0f, 2.5f, 0f);
        var (at, _, colour) = HeardStar.Card(eye, new Vector2(0.6f, 0.8f), 0.3f, 1f, 0.001f);
        Assert.AreEqual(HeardStar.Drawn * 0.6f, at.x, 1f);
        float seen = (at.y - WorldShapes.Now.Drop(HeardStar.Drawn, 0f) - eye.y) / HeardStar.Drawn;
        Assert.Greater(seen, -WorldShapes.Now.HorizonDip(eye.y), "over the edge");
        Assert.Less(seen, 0.01f, "and low");
        Assert.Greater(colour.w, 1f);
    }

    [Test]
    public void DampAirPutsItOut()
    {
        Assert.Greater(HeardStar.Share(105000f, 0.2f), 0.3f);
        Assert.Greater(HeardStar.Share(105000f, 0.2f), HeardStar.Share(105000f, 0.5f));
        Assert.AreEqual(0f, HeardStar.Share(105000f, 0.9f));
    }

    [Test]
    public void AThingStandsOnDryAndNearlyFlatGroundOrNowhere()
    {
        Assert.IsNull(HeardPlaced.Level(_ => -1f, Vector2.zero));
        Assert.IsNull(HeardPlaced.Level(p => 5f + p.x, Vector2.zero));
        var found = HeardPlaced.Level(p => p.x > 10f ? 2f : -1f, Vector2.zero);
        Assert.Greater(found.Value.x, 10f);
    }

    [TestCase(HeardAs.EyelessFish, 1.5f, 2f)]
    [TestCase(HeardAs.StrangeKnot, 1.6f, 2.2f)]
    [TestCase(HeardAs.KiteTail, 0.03f, 0.3f)]
    [TestCase(HeardAs.TiedHouse, 2.4f, 4f)]
    [TestCase(HeardAs.LampWithALid, 1.6f, 2.1f)]
    [TestCase(HeardAs.SilkenNet, 1.9f, 2.7f)]
    [TestCase(HeardAs.StillSquare, 4.5f, 6.5f)]
    [TestCase(HeardAs.StrayKite, 0.5f, 1.2f)]
    [TestCase(HeardAs.FallenKite, 5f, 7.5f)]
    [TestCase(HeardAs.WarmRaft, 3.5f, 5f)]
    [TestCase(HeardAs.SwimmingLine, 0.15f, 0.6f)]
    public void EachIsAsHighAsAPersonWouldMeetIt(HeardAs thing, float least, float most)
    {
        var points = KitMesh.Of(HeardShapes.Of(thing, 7)).skins.SelectMany(s => s.vertices).ToArray();
        Assert.That(points.Max(p => p.y), Is.InRange(least, most));
        Assert.IsFalse(points.Any(p => float.IsNaN(p.x + p.y + p.z)));
    }

    [Test]
    public void AMarkIsLookedThroughFromItsSeat([Values] HeardCity city)
    {
        var skins = KitMesh.Of(HeardShapes.Mark(city, 7)).skins;
        var points = skins.SelectMany(s => s.vertices).ToArray();
        Assert.IsFalse(points.Any(p => float.IsNaN(p.x + p.y + p.z)));
        Assert.IsFalse(points.Any(p => Mathf.Abs(p.x) < 0.1f && Mathf.Abs(p.y - HeardShapes.HoleUp) < 0.1f), "nothing stands in the hole, before it or behind it");
        Assert.Greater(points.Where(p => Mathf.Abs(p.z) < 0.3f).Max(p => p.y), HeardShapes.HoleUp + HeardShapes.HoleRound, "the stone goes round it");
        float seat = points.Where(p => Mathf.Abs(p.z - HeardShapes.SeatAt) < 0.2f && Mathf.Abs(p.x) < 0.4f).Max(p => p.y);
        Assert.That(HeardShapes.HoleUp - seat, Is.InRange(0.65f, 0.9f), "at the eye of somebody who sits there");
    }

    [Test]
    public void AMarkStandsOnTheShoreThatLooksToTheCityAndAwayFromTheLanding()
    {
        float Height(Vector2 p) => 8f * (1f - p.magnitude / 100f);
        var spot = HeardPlaced.Shore(Height, Vector2.zero, 120f, 90f, null);
        Assert.Greater(spot.Value.x, 60f);
        Assert.Less(Mathf.Abs(spot.Value.y), 15f);
        var aside = HeardPlaced.Shore(Height, Vector2.zero, 120f, 90f, spot);
        Assert.GreaterOrEqual((aside.Value - spot.Value).magnitude, HeardPlaced.FromTheLanding);
        Assert.IsNull(HeardPlaced.Shore(_ => -1f, Vector2.zero, 120f, 90f, null));
    }

    [Test]
    public void AStarSoLowHasAPathOnStillWaterAndNoneInAWind()
    {
        Assert.AreEqual(1f, HeardStar.PathSeen(HeardStar.Still));
        Assert.AreEqual(0f, HeardStar.PathSeen(HeardStar.Ruffled));
        var (at, kind, along, _) = HeardStar.Path(new Vector3(3f, 2.5f, 4f), 0f, new Vector2(0.6f, 0.8f), 1f, 0.001f);
        Assert.AreEqual(new Vector3(3f, 0f, 4f), (Vector3)at);
        Assert.AreEqual(HeardStar.PathKind, kind.x);
        Assert.AreEqual(0.6f, along.x, 1e-5f);
    }

    [Test]
    public void TheFishSwimOneBehindTheOtherAheadAndOneInThreeHasALight()
    {
        for (double world = 0.0; world < 20.0; world += 1.7)
            for (int k = 1; k < GoesByItself.Swimmers; k++)
            {
                var (before, _) = GoesByItself.Swimmer(3, k - 1, world);
                var (at, turn) = GoesByItself.Swimmer(3, k, world);
                Assert.Greater(before.z - at.z, 1.5f);
                Assert.Less(Mathf.Abs(at.x), 1f);
                Assert.Greater((turn * Vector3.forward).z, 0.9f, "it heads the way they all go");
            }
        Assert.AreEqual(GoesByItself.Lights, Enumerable.Range(0, GoesByItself.Swimmers).Count(GoesByItself.Lit));
        var fish = KitMesh.Of(BetweenShapes.Swimmer(3, false)).skins.SelectMany(s => s.vertices).ToArray();
        Assert.Greater(fish.Max(p => p.z) - fish.Min(p => p.z), 2f * (fish.Max(p => p.x) - fish.Min(p => p.x)), "it lies along the way it swims");
    }

    [Test]
    public void TheKiteFliesAheadOfItsFloat()
    {
        var points = KitMesh.Of(BetweenShapes.Aloft(3)).skins.SelectMany(s => s.vertices).ToArray();
        var top = points.OrderByDescending(p => p.y).First();
        Assert.Greater(top.y, 80f);
        Assert.Greater(top.z, 80f, "the way it goes");
        Assert.Greater(points.Max(p => p.z), top.z + 30f, "and its tail points on");
    }
}
