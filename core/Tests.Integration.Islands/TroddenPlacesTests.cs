using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What is done on the ground of the ordinary islands' places and the starting village, read from their plans: each well, fire and landing marked where it stands, a step at every door, the near bits within their triangles.
public class TroddenPlacesTests
{
    const int TrianglesMost = 16000, DrawsMost = 24;
    const float LandingWithin = 10f;

    static readonly string[] Keys = IslandHomePlaces.Shown.Select(s => s.key).ToArray();

    [OneTimeSetUp]
    public void Handed()
    {
        IslandHomesHanded.Fill();
        HomeIslandGround.Fill();
    }

    static TroddenSite Site(string key) => PlaceList.Find(key) is var p && p.trodden != null ? p.trodden() : TroddenPlaces.Of(p.Plan, Vector2.up, 5);

    [Test]
    public void EveryPlaceSaysWhatIsDoneThere([ValueSource(nameof(Keys))] string key)
    {
        var plan = PlaceList.Find(key).Plan;
        var site = Site(key);
        Assert.That(site.marks.Count(m => m.work == TroddenWork.Well), Is.EqualTo(1));
        Assert.That(site.marks.Count(m => m.work == TroddenWork.Door), Is.EqualTo(plan.buildings.Count));
        Assert.That(site.marks.Any(m => m.work == TroddenWork.Landing), Is.True);
        Assert.That(site.marks.Count(m => m.work == TroddenWork.Fire), Is.EqualTo(plan.pieces.Count(p => p.recipe.type == "the common fire")));
        var well = plan.pieces.First(p => p.recipe.type == "the well");
        Assert.That(Vector2.Distance(site.marks.First(m => m.work == TroddenWork.Well).at, new Vector2(well.corner.x, well.corner.z)), Is.LessThan(2.5f));
    }

    [Test]
    public void TheGroundIsWornWhereACrewComesAshore([ValueSource(nameof(Keys))] string key)
    {
        var laid = IslandHomePlaces.Laid(key);
        var landings = Site(key).marks.Where(m => m.work == TroddenWork.Landing).ToList();
        Assert.That(landings.Min(m => Vector2.Distance(m.at, laid.landing)), Is.LessThan(LandingWithin), $"worn at {string.Join(", ", landings.Select(m => m.at))}, ashore at {laid.landing}");
    }

    [Test]
    public void TheWorstSightStaysCheap([Values("bone-farmstead", "bone-village", "hulks-village", "chalk-village", "home-village")] string key)
    {
        var place = PlaceList.Find(key);
        var site = Site(key);
        var map = TroddenMap.Of(site);
        float Ground(Vector2 p) => place.Ground.Height(p.x, p.y);
        var bits = TroddenBits.Of(site, map, new TroddenColours(), TroddenPlaces.Closed(place.Plan, Ground, place.Ground.Water));
        Assert.That(bits.all.Count, Is.LessThan(TroddenBits.Most), "none left out for want of room");
        var tiles = TroddenShapes.Tiles(bits, Ground);
        (int triangles, int draws) worst = (0, 0);
        foreach (var eye in tiles.Select(t => t.middle))
        {
            var near = tiles.Where(t => Vector2.Distance(t.middle, eye) < TroddenShapes.SeenTo).ToList();
            worst = (Mathf.Max(worst.triangles, near.Sum(t => t.tris.Count / 3)), Mathf.Max(worst.draws, near.Count));
        }
        TestContext.Out?.WriteLine($"{key}: map {map.wide} x {map.deep}, {map.rgba.Length / 1024} KB; {bits.all.Count} bits; the worst sight, all round: {worst.triangles} triangles in {worst.draws} draws");
        Assert.That(worst.triangles, Is.LessThan(TrianglesMost));
        Assert.That(worst.draws, Is.LessThan(DrawsMost));
    }

    [Test]
    public void TheStartingVillageHasItsFireItsPetalsAndItsSwing()
    {
        var works = new HashSet<TroddenWork>(Site("home-village").marks.Select(m => m.work));
        Assert.That(works, Is.SupersetOf(new[] { TroddenWork.Fire, TroddenWork.Petals, TroddenWork.Swing, TroddenWork.Boat, TroddenWork.Net, TroddenWork.Spill, TroddenWork.Drips }));
    }

    [Test]
    public void EveryNameIsReadAsOneWork()
    {
        Assert.That(TroddenPlaces.Of("a boat being made"), Is.EqualTo(TroddenWork.Chop));
        Assert.That(TroddenPlaces.Of("a boat"), Is.EqualTo(TroddenWork.Boat));
        Assert.That(TroddenPlaces.Of("the boat that is a roof"), Is.Null);
        Assert.That(TroddenPlaces.Of("the common fire"), Is.EqualTo(TroddenWork.Fire));
        Assert.That(TroddenPlaces.Of("a street stone"), Is.Null);
    }
}
