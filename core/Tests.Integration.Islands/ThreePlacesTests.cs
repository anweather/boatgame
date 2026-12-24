// Where the peak, the hollow and the deep would stand (ThreePlaces, docs/design/studies/three-cities-in-the-voyage.md) on worlds 1 to 6, and the whole voyage played with the three in it: every world has one of each, the peak is drawn from home and never from the Evening Door, the hollow lies beside the way to the city that builds ships, the deep in open water outside the Door's quiet; and with them in it the story still comes to its end with nothing broken.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the island maker's islands to sea, with the made village and the islands' homes, for as long as it runs")]
public class ThreePlacesTests
{
    IslandWorld before;
    Action asWere;
    PeopleFiles files;

    [OneTimeSetUp]
    public void On()
    {
        var (works, ground, areas, fine, reach, stands) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn);
        var (made, homes) = (HomeVillageLaid.Made, HomesLand.On);
        asWere = () =>
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn) = (works, ground, areas, fine, reach, stands);
            (HomeVillageLaid.Made, HomesLand.On) = (made, homes);
        };
        before = IslandWorld.Use(new IslandWorld());
        files = VoyageTool.Files();
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        asWere();
    }

    static ThreePlaces Of(int world) => new(world, new KnownIsles(world, PaceSettings.Default), SongCities.Of(world).First(c => CityKinds.Yard(CityKinds.Find(c.kind)).Offers(YardWork.Order)));

    [Test]
    public void EveryWorldHasOneOfEachWhereTheVoyageComesBy([Values(1, 2, 3, 4, 5, 6)] int world)
    {
        var t = Of(world);
        var home = World.HomeCentre;
        Assert.IsNotNull(t.peak);
        Assert.That(World.Distance(home, t.peak.centre), Is.InRange(ThreePlaces.PeakFrom, Reach.TallSeenTo));
        Assert.Greater(EveningDoorPlace.Off(t.peak.centre), Reach.TallSeenTo, "never drawn from the Door");
        Assert.Greater(t.TopSeenFrom(home, 1.7f), 1f, "over the sea's edge from home's beach");
        Assert.Less(ThreePlaces.Turn(t.peakBy.centre, t.peak.centre, home), ThreeNumbers.PeakByTheWay, "by the way home from a far city");
        Assert.AreEqual(0, t.givesWay, "no island is moved for it");
        Assert.Less(ThreePlaces.Turn(t.yard.centre, t.hollow, home), 1.2f, "beside the way to the shipbuilders");
        Assert.That(t.isles.isles.Min(i => KnownIsles.FromShore(i, t.hollow)), Is.GreaterThanOrEqualTo(ThreePlaces.HollowReach + ThreePlaces.HollowClear));
        Assert.Greater(EveningDoorPlace.Off(t.deep) - ThreePlaces.DeepReach, EveningDoorPlace.Quiet, "outside the Door's quiet water");
        Assert.Less(Mathf.Abs(t.deep.y - home.y), 2000f, "under the way to the Door");
        Assert.That(t.isles.isles.Min(i => KnownIsles.FromShore(i, t.deep)), Is.GreaterThanOrEqualTo(ThreePlaces.DeepReach + ThreePlaces.DeepClear));
    }

    [Test, Category("Long")]
    public void TheStoryStillComesToItsEndWithTheThreeInIt([Values(CitiesAside.OnTheWay, CitiesAside.OnPurpose, CitiesAside.OneAfterTheOther)] CitiesAside aside)
    {
        var v = new TheVoyage(1, 2, false, files, aside);
        v.Play();
        TestContext.Out.WriteLine(v.Tally());
        Assert.IsEmpty(v.book.wrong, string.Join("\n", v.book.wrong));
        CollectionAssert.AreEqual(TheVoyage.All, v.book.chapters.Select(c => c.name));
        foreach (string met in new[] { "smoke out of a hill", "a harbour in rain", "two dark round holes" }) Assert.IsTrue(v.book.met.Exists(m => m.what.StartsWith(met)), met);
    }
}
