// The coastal hamlet's plan (C145) on the coastal test ground: the same every time; every building on its pad, dry and on nothing else; dwellings with their backs to the wind and their doors on a way; ways within their grades and out of the water; plots apart from each other, the ways and the buildings they do not hold; the poor by the works and the larger house apart on the headland; the boats on the shingle and the slipway into the sea; every pad's earthwork said.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CoastalVillageTests
{
    static readonly CoastalVillagePlan plan = TestGroundVillages.Coastal;

    static bool Dwelling(CoastalBuilding b) => b.use == CoastalUse.Cottage || b.use == CoastalUse.Alehouse || b.use == CoastalUse.House;

    [Test]
    public void ThePlanIsTheSameEveryTime()
    {
        var again = CoastalVillage.Make(SettlementGrounds.Coastal);
        Assert.AreEqual(plan.buildings.Count, again.buildings.Count);
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            Assert.AreEqual(plan.buildings[i].name, again.buildings[i].name);
            Assert.AreEqual(plan.buildings[i].at, again.buildings[i].at, plan.buildings[i].name);
            Assert.AreEqual(plan.buildings[i].pad.level, again.buildings[i].pad.level, plan.buildings[i].name);
        }
        Assert.AreEqual(plan.clutter.Count, again.clutter.Count);
        for (int i = 0; i < plan.clutter.Count; i++) Assert.AreEqual(plan.clutter[i].at, again.clutter[i].at);
    }

    [Test]
    public void ItIsAHamletOfCottagesWithItsWorksAndOneLargerHouse()
    {
        Assert.That(plan.buildings.Count(b => b.use == CoastalUse.Cottage), Is.InRange(12, 24), "cottages");
        Assert.AreEqual(1, plan.buildings.Count(b => b.use == CoastalUse.House), "one larger house");
        Assert.GreaterOrEqual(plan.buildings.Count(b => b.use == CoastalUse.FishCellar), 2, "fish cellars");
        Assert.AreEqual(1, plan.works.Count(w => w.kind == CoastalWorkKind.Slipway), "a slipway");
        Assert.AreEqual(1, plan.works.Count(w => w.kind == CoastalWorkKind.Capstan), "a winch");
        Assert.GreaterOrEqual(plan.works.Count(w => w.kind == CoastalWorkKind.Boat), 3, "boats drawn up");
        Assert.GreaterOrEqual(plan.clutter.Count(c => c.kind == CoastalClutterKind.LobsterPots), 4, "lobster pots");
        Assert.GreaterOrEqual(plan.clutter.Count(c => c.kind == CoastalClutterKind.Nets), 3, "nets");
        Assert.GreaterOrEqual(plan.plots.Count(p => p.use == CoastalPlotUse.Garden && p.bounds.Any(k => k == CoastalBound.DryStoneWall || k == CoastalBound.MortaredWall)), 3, "walled gardens");
    }

    [Test]
    public void EveryBuildingStandsOnItsPadDryAndAboveTheStorm()
    {
        foreach (var b in plan.buildings)
        {
            Assert.IsNotNull(b.pad, b.name);
            foreach (var c in b.Footprint) Assert.IsTrue(CoastalVillage.Inside(b.pad.corners, c + (b.at - c) * 0.01f), $"{b.name}: its footprint lies on its pad");
            Assert.GreaterOrEqual(b.pad.level, CoastalVillage.StormReach, $"{b.name}: above the storm's reach");
            Assert.LessOrEqual(b.pad.cut, 3f, $"{b.name}: cut");
            Assert.LessOrEqual(b.pad.fill, 1.5f, $"{b.name}: fill");
            CoastalVillage.Over(b.Footprint, 0f, p =>
            {
                var g = CoastalGround.At(p.x, p.y);
                Assert.Less(g.water, b.Floor, $"{b.name}: its floor over any water at {p}");
            });
        }
    }

    [Test]
    public void NoBuildingStandsOnAnotherAWayOrTheStream()
    {
        var bs = plan.buildings;
        for (int i = 0; i < bs.Count; i++)
        {
            float streamOff = float.MaxValue;
            foreach (var c in bs[i].Footprint.Append(bs[i].at))
            {
                CoastalVillage.StreamBeside(SettlementGrounds.Coastal, c, out float off);
                streamOff = Mathf.Min(streamOff, off);
            }
            Assert.Greater(streamOff, 3f, $"{bs[i].name}: off the stream");
            foreach (var w in plan.ways)
                CoastalVillage.Over(bs[i].Footprint, 0f, p => Assert.Greater(w.From(p), w.half - 0.05f, $"{bs[i].name} stands on {w.name} at {p}"));
            for (int j = i + 1; j < bs.Count; j++)
            {
                if (Vector2.Distance(bs[i].at, bs[j].at) > 30f) continue;
                var other = bs[j].Footprint;
                CoastalVillage.Over(bs[i].Footprint, 0f, p =>
                {
                    var inner = bs[j].at + (p - bs[j].at);
                    bool deep = CoastalVillage.Inside(other, inner) && Distance(other, inner) > 0.3f;
                    Assert.IsFalse(deep, $"{bs[i].name} and {bs[j].name} overlap at {p}");
                });
            }
        }
    }

    [Test]
    public void DwellingsTurnTheirBacksToTheWindAndOpenOntoAWay()
    {
        foreach (var b in plan.buildings.Where(Dwelling))
        {
            float angle = Vector2.Angle(b.Back, CoastalGround.WindFrom);
            Assert.LessOrEqual(angle, CoastalVillage.WindBackMost, $"{b.name}: its back {angle:0} degrees off the wind");
            float nearest = plan.ways.Min(w => w.From(b.Door) - w.half);
            Assert.LessOrEqual(nearest, 7f, $"{b.name}: its door {nearest:0.0} m from a way");
        }
    }

    [Test]
    public void EveryWayKeepsItsGradeAndStaysOutOfTheWater()
    {
        foreach (var w in plan.ways)
        {
            Assert.LessOrEqual(w.steepest, CoastalVillage.Steepest(w.kind) + 1e-3f, $"{w.name}: steepest {w.steepest:0.00}");
            for (int i = 0; i < w.points.Length; i++)
            {
                var g = CoastalGround.At(w.points[i].x, w.points[i].y);
                Assert.LessOrEqual(g.water, g.height + 0.05f, $"{w.name}: point {i} in the water");
            }
        }
        var cove = plan.Way(CoastalVillage.Cove);
        Assert.Less(cove.heights[0], 3f, "Cove Lane comes down to the shingle");
        Assert.Greater(cove.heights[^1], 15f, "and goes on up the valley");
    }

    [Test]
    public void PlotsLieApartFromEachOtherTheWaysAndOtherFolksBuildings()
    {
        for (int i = 0; i < plan.plots.Count; i++)
        {
            var a = plan.plots[i];
            CoastalVillage.Over(a.corners, -0.2f, p =>
            {
                if (Distance(a.corners, p) < 0.3f) return;
                foreach (var w in plan.ways)
                    if (a.use == CoastalPlotUse.Garden && w.name != a.owner + CoastalVillage.DoorPath)
                        Assert.Greater(w.From(p), w.half - 0.3f, $"{a.name} lies on {w.name} at {p}");
                for (int j = i + 1; j < plan.plots.Count; j++)
                    if (CoastalVillage.Inside(plan.plots[j].corners, p) && Distance(plan.plots[j].corners, p) > 0.3f)
                        Assert.Fail($"{a.name} and {plan.plots[j].name} overlap at {p}");
                foreach (var b in plan.buildings)
                    if (b.name != a.owner && !b.name.StartsWith(a.owner + " ") && CoastalVillage.Inside(b.Footprint, p) && Distance(b.Footprint, p) > 0.3f)
                        Assert.Fail($"{b.name} stands in {a.name} at {p}");
            });
        }
    }

    [Test]
    public void ThePoorCrowdByTheWorksAndTheLargerHouseStandsApartOnTheHeadland()
    {
        var court = plan.Building("South Cellar").at;
        var poor = plan.buildings.Where(b => b.use == CoastalUse.Cottage && b.standing == CoastalStanding.Poor).ToList();
        var better = plan.buildings.Where(b => b.use == CoastalUse.Cottage && b.standing == CoastalStanding.Better).ToList();
        Assert.Less(poor.Average(b => Vector2.Distance(b.at, court)), better.Average(b => Vector2.Distance(b.at, court)), "the poor nearer the works");
        float apart = poor.Average(b => poor.Where(o => o != b).Min(o => Vector2.Distance(o.at, b.at)));
        Assert.Less(apart, 9f, "the poor crowd together");
        var house = plan.buildings.Single(b => b.use == CoastalUse.House);
        float nearest = plan.buildings.Where(b => b.use == CoastalUse.Cottage).Min(b => Vector2.Distance(b.at, house.at));
        Assert.Greater(nearest, 60f, "the larger house stands apart");
        Assert.Greater(house.Floor, plan.buildings.Where(b => b.use == CoastalUse.Cottage).Max(b => b.Floor) + 10f, "high on the headland");
        Assert.Greater(house.width * house.depth, 1.8f * poor.Max(b => b.width * b.depth), "and larger");
    }

    [Test]
    public void TheBoatsLieOnTheShingleAboveTheWaterAndTheSlipwayRunsIntoTheSea()
    {
        foreach (var boat in plan.works.Where(w => w.kind == CoastalWorkKind.Boat))
            foreach (var p in boat.points)
            {
                var g = CoastalGround.At(p.x, p.y);
                Assert.Greater(g.height, g.water + 0.3f, $"{boat.name}: dry");
                var s = CoastalGround.Surface(p.x, p.y);
                Assert.IsTrue(s == CoastalSurface.Shingle || s == CoastalSurface.Sand, $"{boat.name}: on {s}");
            }
        var slip = plan.works.Single(w => w.kind == CoastalWorkKind.Slipway);
        Assert.Greater(slip.heights[0], 2f, "the slipway's head above the storm's wash");
        var foot = CoastalGround.At(slip.points[1].x, slip.points[1].y);
        Assert.Less(foot.height, foot.water, "its foot in the sea");
        var boats = plan.works.Where(w => w.kind == CoastalWorkKind.Boat).ToList();
        for (int i = 0; i < boats.Count; i++)
        {
            Assert.Greater(Apart(boats[i], slip), (boats[i].width + slip.width) * 0.5f + 0.3f, $"{boats[i].name}: off the slipway");
            for (int j = i + 1; j < boats.Count; j++)
                Assert.Greater(Apart(boats[i], boats[j]), (boats[i].width + boats[j].width) * 0.5f + 0.3f, $"{boats[i].name} and {boats[j].name} apart");
        }
        var capstan = plan.works.Single(w => w.kind == CoastalWorkKind.Capstan);
        Assert.Less(Vector2.Distance(capstan.points[0], slip.points[0]), 6f, "the winch at the slipway's head");
    }

    [Test]
    public void ClutterLiesAboutOutsideTheBuildingsAndOutOfTheWater()
    {
        foreach (var c in plan.clutter)
        {
            var g = CoastalGround.At(c.at.x, c.at.y);
            Assert.LessOrEqual(g.water, g.height, $"{c.kind} at {c.at}: dry");
            foreach (var b in plan.buildings)
                Assert.IsFalse(CoastalVillage.Inside(b.Footprint, c.at), $"{c.kind} at {c.at} inside {b.name}");
        }
        Assert.GreaterOrEqual(plan.clutter.Count(c => c.kind == CoastalClutterKind.Barrels || c.kind == CoastalClutterKind.Nets || c.kind == CoastalClutterKind.Copper), 6, "the works' yards are cluttered");
    }

    [Test]
    public void EveryDoorSetBackFromItsWayHasAWornPathToIt()
    {
        foreach (var b in plan.buildings.Where(Dwelling))
        {
            var step = b.Door + b.front * CoastalVillage.DoorStep;
            float off = plan.ways.Min(w => w.From(step) - w.half);
            Assert.Less(off, CoastalVillage.DoorPathFrom + 0.01f, $"{b.name}: {off:0.0} m from its step to a way");
        }
    }

    [Test]
    public void EveryPadThatNeedsEarthworkSaysWhere()
    {
        foreach (var pad in plan.Pads())
        {
            if (pad.cut >= CoastalVillage.ScarFrom + 0.1f) Assert.IsTrue(pad.edges.Any(e => e.kind == CoastalEarthKind.Scar), $"{pad.name}: its cut of {pad.cut:0.0} has a scar");
            if (pad.fill >= CoastalVillage.WallFrom + 0.1f) Assert.IsTrue(pad.edges.Any(e => e.kind != CoastalEarthKind.Scar), $"{pad.name}: its fill of {pad.fill:0.0} is held");
        }
        Assert.GreaterOrEqual(plan.Pads().Count(p => p.edges.Any(e => e.kind == CoastalEarthKind.RetainingWall)), 3, "the hillside asks for retaining walls");
        Assert.GreaterOrEqual(plan.plots.Count(p => p.pad != null), 4, "and terraced gardens");
    }

    static float Apart(CoastalWork a, CoastalWork b)
    {
        float best = float.MaxValue;
        for (int k = 0; k <= 20; k++)
        {
            var p = Vector2.Lerp(a.points[0], a.points[^1], k / 20f);
            best = Mathf.Min(best, CoastalVillage.FromLine(b.points, p));
        }
        return best;
    }

    static float Distance(Vector2[] poly, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 0; i < poly.Length; i++)
        {
            var a = poly[i];
            var ab = poly[(i + 1) % poly.Length] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
        }
        return best;
    }
}
