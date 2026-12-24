// The signs of the three cities follow the place (CitiesHeard): moved to any other place in the world, each city's three signs move with it by direction, distance, wind and current; the star only where the round world lets home's hill see it; what the sea brings, from where the water runs from the city; the half-way island near the middle and its mark at the city; the way in with the wind behind and no land across; and the places the three have while each stands alone (FarPlaces), more than 100 km from home in twenty worlds; and what goes there by itself lies on the empty stretch from any shore, in open water, and comes nearer to the city.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CitiesHeardTests
{
    static readonly HeardCity[] cities = { HeardCity.AboveTheClouds, HeardCity.InTheCave, HeardCity.UnderTheSea };

    static float Off(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a, b));

    static HeardSea Sea(int seed = 1)
    {
        var belts = new WindBelts(seed);
        var sea = new HeardSea { seed = seed, home = World.HomeCentre, homeHill = 300f, horizon = WorldShapes.Of(WorldShapes.NewGameKm).Horizon, wind = p => belts.Wind(p) };
        sea.current = p => new Vector2(belts.Trade(p) ? -0.9f : 0.9f, 0f);
        long key = 10;
        foreach (var p in IslandLayout.All(seed, new List<Vector3>())) sea.isles.Add(new HeardIsle { key = key++, at = p.centre, reach = p.recipe.LandReach, lived = key % 5 == 0 });
        return sea;
    }

    static readonly Vector2[] moves = { new(100000f, 12000f), new(-104000f, -20000f), new(60000f, 30000f), new(-45000f, 25000f), new(20000f, -40000f), new(115000f, -30000f) };

    [Test]
    public void AMovedCityTakesItsNineSignsWithIt([Values(1, 2, 3)] int seed)
    {
        var sea = Sea(seed);
        foreach (var city in cities)
        {
            var seen = moves.Select(m => CitiesHeard.Of(city, World.Wrap(sea.home + m), sea)).ToArray();
            foreach (var h in seen)
            {
                Assert.Less(Off(h.atHome.toward, CitiesHeard.Bearing(World.Offset(h.atHome.at, h.at))), 0.01f);
                Assert.That(h.onTheWay.Length, Is.InRange(1, CitiesHeard.Tellers));
                foreach (var mark in h.onTheWay) Assert.Less(Off(mark.toward, CitiesHeard.Bearing(World.Offset(mark.at, h.at))), 0.01f);
                Assert.Less(Off(h.inSight.toward, CitiesHeard.Bearing(World.Offset(h.inSight.at, h.at))), 0.1f);
                Assert.AreEqual(h.inSight.km * 1000f, World.Distance(h.inSight.at, h.at), 5f);
            }
            Assert.AreEqual(moves.Length, seen.Select(h => Mathf.RoundToInt(h.atHome.toward)).Distinct().Count(), $"{city}: the sign at home points another way after each move");
            Assert.AreEqual(moves.Length, seen.Select(h => h.inSight.at).Distinct().Count());
foreach (var h in seen)
                foreach (var other in seen) Assert.LessOrEqual(CitiesHeard.OffTheMiddle(sea.home, h.at, h.onTheWay[0].at), CitiesHeard.OffTheMiddle(sea.home, h.at, other.onTheWay[0].at) + 1e-4f, $"{city}: no island chosen for another place lies better for this one");
            Assert.Greater(seen.Select(h => h.onTheWay[0].isle).Distinct().Count(), 3);
        }
    }

    [Test]
    public void TheStarStandsOnlyWhereTheRoundWorldLetsTheHillSeeIt()
    {
        var sea = Sea();
        float reach = CitiesHeard.StarReach(sea, sea.homeHill + CitiesHeard.StandingEye);
        Assert.That(reach, Is.InRange(145000f, 151000f));
        Assert.That(CitiesHeard.StarReach(sea, CitiesHeard.DeckEye), Is.InRange(115000f, 119000f));
        Assert.AreEqual(HeardAs.LowStar, CitiesHeard.Of(HeardCity.AboveTheClouds, World.Wrap(sea.home + new Vector2(110000f, 0f)), sea).atHome.thing);
        sea.homeHill = 0f;
        Assert.AreEqual(HeardAs.KiteTail, CitiesHeard.Of(HeardCity.AboveTheClouds, World.Wrap(sea.home + new Vector2(119000f, 0f)), sea).atHome.thing);
    }

    [Test]
    public void TheStarIsLowAndSinksAsOneSailsAway()
    {
        var sea = Sea();
        float near = CitiesHeard.StarUp(sea, 302f, 100000f), far = CitiesHeard.StarUp(sea, 302f, 115000f);
        Assert.Greater(near, far);
        Assert.That(far, Is.InRange(0.3f, 1.5f));
        Assert.Less(Mathf.Abs(CitiesHeard.StarUp(sea, 302f, CitiesHeard.StarReach(sea, 302f))), 0.01f);
    }

    [Test]
    public void ItGoesOutAtMidnight()
    {
        var sign = CitiesHeard.Of(HeardCity.AboveTheClouds, World.Wrap(new Vector2(105000f, 0f)), Sea()).atHome;
        foreach (float h in new[] { 20f, 23.9f }) Assert.IsTrue(sign.Shows(h));
        foreach (float h in new[] { 0.1f, 3f, 12f, 18f }) Assert.IsFalse(sign.Shows(h));
    }

    [Test]
    public void WhatTheSeaBringsComesWhereTheWaterRunsFromTheCity([ValueSource(nameof(cities))] HeardCity city)
    {
        if (city == HeardCity.AboveTheClouds) return;
        var sea = Sea();
        int with = 0;
        foreach (var m in moves)
        {
            var h = CitiesHeard.Of(city, World.Wrap(sea.home + m), sea);
            Assert.That(h.atHome.km, Is.InRange(CitiesHeard.NearestKm - 0.1f, CitiesHeard.FarthestKm + 0.1f));
            if (Vector2.Dot(sea.current(h.atHome.at), World.Offset(sea.home, h.at)) < 0f) with++;
        }
        Assert.GreaterOrEqual(with, moves.Length - 1);
    }

    [Test]
    public void TheHalfWayIslandsAreLivedOnAndNearTheMiddle([ValueSource(nameof(moves))] Vector2 move)
    {
        var sea = Sea();
        var at = World.Wrap(sea.home + move);
        var isles = CitiesHeard.HalfWayIsles(at, sea);
        Assert.IsTrue(isles.All(i => i.lived));
        CollectionAssert.AllItemsAreUnique(isles);
        foreach (var isle in isles) Assert.That(World.Distance(sea.home, isle.at) / World.Distance(sea.home, at), Is.InRange(0.25f, 1.1f));
    }

    [Test]
    public void OneComesInWithTheWindBehindAndNoLandAcross([Values(1, 2, 3, 4)] int seed)
    {
        var sea = Sea(seed);
        var places = FarPlaces.Of(sea);
        foreach (var city in cities)
        {
            var h = CitiesHeard.Of(city, places[(int)city], sea);
            var run = World.Offset(h.begins, h.at);
            Assert.Greater(Vector2.Dot(run.normalized, sea.wind(h.at).normalized), 0.49f, $"world {seed}, {city}");
            if (city == HeardCity.AboveTheClouds) Assert.AreEqual(run.x < 0f, h.inSight.Shows(6.5f), "the light is behind the crew");
        }
    }

    [Test]
    public void EachStandsAloneFarFromHomeInTwentyWorlds()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var sea = Sea(seed);
            var places = FarPlaces.Of(sea);
            Assert.IsNotNull(places, $"world {seed}");
            foreach (var p in places) Assert.GreaterOrEqual(World.Distance(p, World.HomeCentre), FarPlaces.Hidden);
            for (int a = 0; a < 3; a++)
                for (int b = 0; b < a; b++) Assert.Greater(World.Distance(places[a], places[b]), 10000f, $"world {seed}");
            CollectionAssert.AreEqual(places, FarPlaces.Of(Sea(seed)));
        }
    }

    [Test]
    public void AThingHangsOneDayInFourAndNotAllOnTheSameDay()
    {
        foreach (var city in cities)
        {
            var days = Enumerable.Range(1, 40).Where(d => CitiesHeard.HangsOn(city, 1, d)).ToArray();
            Assert.AreEqual(10, days.Length);
        }
        Assert.IsFalse(Enumerable.Range(1, 40).Any(d => CitiesHeard.HangsOn(HeardCity.InTheCave, 1, d) && CitiesHeard.HangsOn(HeardCity.UnderTheSea, 1, d)));
    }

    [Test]
    public void OneThingLiesOnTheEmptyWayFromAnyShoreAndHeadsForTheCity([ValueSource(nameof(cities))] HeardCity city)
    {
        var sea = Sea();
        foreach (var move in moves)
        {
            var heard = CitiesHeard.Of(city, World.Wrap(sea.home + move), sea);
            foreach (var isle in sea.isles.Where((_, k) => k % 23 == 0))
            {
                float whole = World.Distance(isle.at, heard.at);
                var met = CitiesHeard.Between(heard, isle.key, isle.at, sea);
                Assert.LessOrEqual(met.Length, city == HeardCity.AboveTheClouds ? 2 : 1);
                CollectionAssert.AllItemsAreUnique(met.Select(m => m.thing));
                foreach (var m in met)
                {
                    Assert.Less(World.Distance(isle.at, m.at), whole + 200f, "on the way and not past the city");
                    Assert.Less(World.Distance(m.at, heard.at), whole + 200f);
                    Assert.Less(Off(m.toward, CitiesHeard.Bearing(World.Offset(m.at, heard.at))), 0.01f, "it heads for the city");
                    Assert.IsTrue(sea.isles.All(i => World.Distance(i.at, m.at) - i.reach >= HalfWay.Clear - 1f), "in open water");
                    Vector2 early = CitiesHeard.GoesTo(m, 100.0), late = CitiesHeard.GoesTo(m, 400.0);
                    Assert.Less(World.Distance(late, heard.at), World.Distance(early, heard.at), "and comes nearer to it");
                }
            }
        }
    }

    [Test]
    public void ItIsMetWhereNothingElseIsInSight()
    {
        var sea = Sea();
        var heard = CitiesHeard.Of(HeardCity.AboveTheClouds, World.Wrap(sea.home + moves[0]), sea);
        var met = CitiesHeard.Between(heard, 1, sea.home, sea);
        CollectionAssert.AreEqual(new[] { HeardAs.StrayKite, HeardAs.FallenKite }, met.Select(m => m.thing));
        Assert.Greater(World.Distance(met[0].at, heard.at), CitiesHeard.MountainDrawnKm * 1000f);
        Assert.Less(World.Distance(met[1].at, heard.at), CitiesHeard.MountainDrawnKm * 1000f);
    }

    [Test]
    public void TheKiteIsSeenByDayAndTheLampsFartherByNight()
    {
        Assert.AreEqual(CitiesHeard.KiteKm, CitiesHeard.MetKm(HeardAs.StrayKite, 12f));
        Assert.AreEqual(0f, CitiesHeard.MetKm(HeardAs.StrayKite, 23f));
        foreach (var thing in new[] { HeardAs.WarmRaft, HeardAs.SwimmingLine }) Assert.Greater(CitiesHeard.MetKm(thing, 21f), CitiesHeard.MetKm(thing, 12f));
        Assert.AreEqual(1f, CitiesHeard.LampsLit(22f));
        Assert.AreEqual(0f, CitiesHeard.LampsLit(12f));
    }
}
