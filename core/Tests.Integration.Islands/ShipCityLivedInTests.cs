// The city of ships lived in (#1794, -land-first), as the game reads it: her doors swing and are somebody's, behind them are rooms, whoever is out stands on boards, the yard is the breakers', and from far off she stands above the sea.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class ShipCityLivedInTests
{
    CityPlan plan;
    IslandShape shape;
    CityUnderfoot underfoot;
    readonly CityBlocks blocks = new();
    TalkTown town;
    ShipsLaid ships;

    [OneTimeSetUp]
    public void Settled()
    {
        LandFirst.By = ShipCityFirstTests.Cities(true);
        var one = ShipCityFirstTests.Settled(1);
        plan = one.sites.city;
        shape = one.shape;
        underfoot = new CityUnderfoot(p => shape.Height(p));
        ships = new ShipsLaid(LandFirst.By.Ships(plan), true);
        ships.As(blocks, underfoot);
        town = TalkTowns.From(1, one.placed.key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
    }

    [OneTimeTearDown]
    public void TakenBack() => LandFirst.By = null;

    [Test]
    public void HerDoorsAreSomebodysAndOpenOnRooms()
    {
        var indoors = new CityIndoors(blocks.kits.Select(k => new CityIndoors.Kit(k.recipe, k.corner, k.turn, k.mirrored, k.plot)).ToList(), new Folk(town));
        TestContext.Out?.WriteLine($"{indoors.doorways.Count} doorways, {indoors.matched} somebody's");
        Assert.AreEqual(plan.plots.Count, blocks.kits.Count);
        Assert.GreaterOrEqual(indoors.doorways.Count, plan.plots.Count - 1);
        Assert.Greater(indoors.matched, indoors.doorways.Count * 0.9f);
        foreach (var d in indoors.doorways.Where(d => indoors.kits[d.kit].plot != plan.great)) Assert.Less(Vector2.Distance(d.at, indoors.kits[d.kit].plot.Door), 3.5f, indoors.kits[d.kit].plot.name);
        var shut = ships.bodies.Where(b => b.body.plot != null && b.body.plot != plan.great && b.body.kind == ShipBodyKind.Ship && b.rooms.Triangles < 200).Select(b => b.body.plot.name).ToList();
        TestContext.Out?.WriteLine($"{ships.bodies.Sum(b => b.rooms.Triangles)} triangles indoors");
        Assert.IsEmpty(shut);
    }

    [Test]
    public void FromFarOffSheStandsAboveTheSea()
    {
        var sky = CitySkyline.Of(plan, p => shape.Height(p), 0f);
        TestContext.Out?.WriteLine($"{sky.buildings} buildings, {sky.Triangles} triangles, highest {sky.highest:0.0} m, {sky.windows} windows, {sky.lights.Count} lights");
        Assert.AreEqual(plan.plots.Count, sky.buildings);
        Assert.Greater(sky.highest, 12f);
        Assert.Less(sky.Triangles, CitySkyline.MostTriangles);
        Assert.Greater(sky.lights.Count, 20);
        Assert.IsTrue(sky.lights.All(l => l.y > 0f));
    }

    float Off(Vector2 at)
    {
        for (float away = 0.05f; away < 9f; away += 0.05f)
            for (int k = 0; k < 24; k++)
                if (underfoot.OnBoards(at + new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f)) * away) != null) return away;
        return 9f;
    }

    [Test]
    public void WhoeverIsOutKeepsToTheBoards()
    {
        var crowd = new CityCrowd(new Folk(town));
        int seen = 0, stuck = 0;
        var off = new List<string>();
        foreach (int day in new[] { 0, 1, 3 })
        {
            stuck = Mathf.Max(stuck, crowd.Day(day).stuck);
            foreach (float hour in new[] { 7f, 10f, 13f, 17f, 20f })
                foreach (var f in crowd.Everyone(day, hour).Where(f => f.Shown))
                {
                    seen++;
                    if (underfoot.OnBoards(f.at) == null && shape.Height(f.at) < -0.3f && Off(f.at) is var away && away > 0.3f) off.Add($"day {day} at {hour}: {f.pose} at {f.at}, {away:0.0} m off");
                }
        }
        TestContext.Out?.WriteLine($"{seen} seen, {off.Count} off the boards, {stuck} ways with no way round");
        Assert.Greater(seen, 2000);
        Assert.IsEmpty(string.Join("\n", off));
        Assert.Less(stuck, 40);
    }

    [Test]
    public void HerYardIsTheBreakers()
    {
        var yard = CityKinds.Yard(CityKinds.Find("hulks"));
        Assert.IsTrue(yard.Offers(YardWork.Mend) && yard.Offers(YardWork.Buy) && yard.Offers(YardWork.Salvage));
        Assert.IsFalse(yard.Offers(YardWork.Order));
        foreach (var kind in new[] { TalkSpotKind.Market, TalkSpotKind.Quay, TalkSpotKind.Yard, TalkSpotKind.Shop, TalkSpotKind.Inn, TalkSpotKind.Works, TalkSpotKind.Well }) Assert.IsNotNull(town.Spot(kind), $"{kind}");
    }
}
