// The three cities' signs as the game lays them (HeardPlaced, HeardStar, HeardShapes): in a world of the game each city stands more than 100 km from home and has all its signs, on islands somebody lives on; the star stands over the sea's edge and is brighter in dry air than in damp; a thing is laid on dry and nearly flat ground or nowhere; and every shape is a thing of a size a person meets, the mark pointing along z.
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
    public void EachIsAsHighAsAPersonWouldMeetIt(HeardAs thing, float least, float most)
    {
        var points = KitMesh.Of(HeardShapes.Of(thing, 7)).skins.SelectMany(s => s.vertices).ToArray();
        Assert.That(points.Max(p => p.y), Is.InRange(least, most));
        Assert.IsFalse(points.Any(p => float.IsNaN(p.x + p.y + p.z)));
    }

    [Test]
    public void AMarkPointsAlongZ([Values] HeardCity city)
    {
        var points = KitMesh.Of(HeardShapes.Mark(city, 7)).skins.SelectMany(s => s.vertices).ToArray();
        float High(Func<Vector3, bool> of) => points.Where(of).Max(p => p.y);
        if (city == HeardCity.UnderTheSea) Assert.Greater(points.OrderByDescending(p => p.y).First().z, 0.5f, "the rib leans the way it points");
        else Assert.Greater(High(p => p.z > -1f), High(p => p.z < -2f) + 0.6f, "over the low stone at the high one");
        Assert.Less(points.Average(p => Mathf.Abs(p.x)), 0.6f);
    }
}
