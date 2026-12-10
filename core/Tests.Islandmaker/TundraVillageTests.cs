// The tundra village's plan (C145): every building on a dry pad inside its plot, no two built things on each other, every pad cut within what a turf back wall holds, the dwellings dug into the south-facing scarp out of the wind, the lanes within their grades and out of the water and the buildings, paths worn to the water and the spring, every plot reached and bounded, the sealers crowded by the shore and the headman apart, the corral walled in stone with its gate to the houses, the fish shed and the boats by the water, the midden downwind, the clutter in the open, and every household given its things indoors and out by the interior and yard plans.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TundraVillageTests
{
    static IEnumerable<TundraBuilding> Dwellings()
    {
        foreach (var b in TundraVillage.Buildings)
            if (b.use is TundraUse.House or TundraUse.Cottage) yield return b;
    }

    static float ToWater(Vector2 p, float reach = 12f)
    {
        float best = float.MaxValue;
        for (float dx = -reach; dx <= reach; dx += 0.5f)
            for (float dz = -reach; dz <= reach; dz += 0.5f)
            {
                var q = p + new Vector2(dx, dz);
                if (TundraVillage.Wet(SettlementGrounds.Tundra, q)) best = Mathf.Min(best, Vector2.Distance(p, q));
            }
        return best;
    }

    [Test]
    public void EveryBuildingStandsOnItsDryPadInsideItsPlot()
    {
        foreach (var b in TundraVillage.Buildings)
        {
            var pad = TundraVillage.Pad(TestGroundVillages.TundraPads, b.pad);
            var plot = TundraVillage.Plot(b.plot);
            Assert.IsNotNull(pad, $"{b.name}: its pad {b.pad}");
            Assert.IsNotNull(plot, $"{b.name}: its plot {b.plot}");
            foreach (var c in b.footprint.Corners)
            {
                Assert.IsTrue(pad.rect.Holds(c, 0.05f), $"{b.name}: its corner {c} on its pad");
                Assert.IsTrue(plot.Holds(c), $"{b.name}: its corner {c} inside its plot {plot.name}");
            }
            foreach (var c in pad.rect.Corners) Assert.IsFalse(TundraVillage.Wet(SettlementGrounds.Tundra, c), $"{pad.name}: its corner {c} is dry");
        }
    }

    [Test]
    public void NoTwoPadsOrBuildingsStandOnEachOther()
    {
        var pads = TestGroundVillages.TundraPads;
        for (int i = 0; i < pads.Length; i++)
            for (int j = i + 1; j < pads.Length; j++) Assert.IsFalse(TundraVillage.Overlap(pads[i].rect, pads[j].rect), $"{pads[i].name} and {pads[j].name} overlap");
        var bs = TundraVillage.Buildings;
        for (int i = 0; i < bs.Length; i++)
            for (int j = i + 1; j < bs.Length; j++) Assert.IsFalse(TundraVillage.Overlap(bs[i].footprint, bs[j].footprint, 1f), $"{bs[i].name} and {bs[j].name} stand closer than a metre");
    }

    [Test]
    public void EveryPadIsCutWithinWhatATurfBackWallHolds()
    {
        foreach (var pad in TestGroundVillages.TundraPads)
        {
            if (pad.kind == TundraPadKind.Posts) continue;
            Assert.LessOrEqual(pad.Cut, 2f, $"{pad.name}: the scarp's height and the floor sunk half a metre, no more");
            Assert.LessOrEqual(pad.sunk, 0.6f, $"{pad.name}: a floor sunk a step down from the door");
            Assert.LessOrEqual(pad.Fill, 0.8f, $"{pad.name}: a little fill, held by stones");
        }
    }

    [Test]
    public void TheDwellingsAreDugIntoTheSouthFacingScarpOutOfTheWind()
    {
        int dug = 0;
        foreach (var b in Dwellings())
        {
            var pad = TundraVillage.Pad(TestGroundVillages.TundraPads, b.pad);
            if (pad.Cut < 0.4f) continue;
            dug++;
            Assert.Less(pad.Downhill.y, -0.3f, $"{b.name}: its slope faces south");
            float scar = 0f;
            foreach (var (a, c, high) in pad.Scars()) scar += high * Vector2.Distance(a, c) * Vector2.Dot((a + c) * 0.5f - pad.rect.centre, TundraGround.WindTo);
            Assert.Less(scar, 0f, $"{b.name}: its cut stands on the windward side, behind it");
        }
        Assert.GreaterOrEqual(dug, 5, "the village's dwellings are dug half into the scarp");
    }

    [Test]
    public void TheLanesKeepTheirGradesAndKeepOutOfTheWaterAndTheBuildings()
    {
        foreach (var lane in TundraVillage.Lanes)
        {
            float most = lane.way switch { TundraWay.Track => 0.1f, TundraWay.Shore => 0.2f, _ => 0.3f };
            Assert.LessOrEqual(TundraVillage.Grade(SettlementGrounds.Tundra, lane), most, $"{lane.name}'s steepest 8 m");
            var pts = new List<Vector2>(lane.Along(0.5f));
            for (int i = 0; i < pts.Count; i++)
            {
                var p = pts[i];
                foreach (var b in TundraVillage.Buildings) Assert.IsFalse(b.footprint.Holds(p, lane.width * 0.5f), $"{lane.name} at {p} runs into {b.name}");
                if (i < pts.Count - 2) Assert.IsFalse(TundraVillage.Wet(SettlementGrounds.Tundra, p), $"{lane.name} at {p} is in the water");
            }
        }
    }

    [Test]
    public void PathsAreWornToTheWaterAndTheSpring()
    {
        var spring = TundraVillage.Work("the spring").points[0];
        int toWater = 0;
        bool toSpring = false;
        foreach (var lane in TundraVillage.Lanes)
        {
            if (ToWater(lane.points[^1], 3f) < 2.5f) toWater++;
            if (Vector2.Distance(lane.points[^1], spring) < 1.5f) toSpring = true;
        }
        Assert.GreaterOrEqual(toWater, 2, "the landing and a water path reach the stream");
        Assert.IsTrue(toSpring, "a path ends at the spring");
        Assert.IsFalse(TundraVillage.Wet(SettlementGrounds.Tundra, spring));
    }

    [Test]
    public void EveryPlotIsReachedByALaneBoundedAndNoTwoOverlap()
    {
        foreach (var plot in TundraVillage.Plots)
        {
            Assert.AreEqual(plot.boundary.Length, plot.edges.Length, plot.name);
            float near = float.MaxValue;
            foreach (var lane in TundraVillage.Lanes)
                foreach (var p in lane.Along(1f))
                    for (int i = 0; i < plot.boundary.Length; i++) near = Mathf.Min(near, plot.Holds(p) ? 0f : TundraVillage.ToSegment(p, plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length]));
            Assert.Less(near, 3f, $"{plot.name} is reached by a lane");
            bool bounded = false;
            foreach (var e in plot.edges) bounded |= e is TundraEdge.TurfDyke or TundraEdge.StoneWall or TundraEdge.Driftwood;
            Assert.IsTrue(bounded || plot.standing == TundraStanding.Shared, $"{plot.name}: a dyke, wall or fence says where it starts");
        }
        for (float x = TundraVillage.West; x < TundraVillage.East; x += 1f)
            for (float z = TundraVillage.South; z < TundraVillage.North; z += 1f)
            {
                int n = 0;
                foreach (var plot in TundraVillage.Plots)
                    if (plot.Holds(new Vector2(x, z))) n++;
                Assert.LessOrEqual(n, 1, $"{x}, {z} lies in two plots");
            }
    }

    [Test]
    public void TheSealersAreCrowdedByTheShoreAndTheHeadmanApart()
    {
        var landing = TundraVillage.Work("the landing").points[0];
        var poor = new List<TundraBuilding>();
        TundraBuilding headman = null;
        foreach (var b in Dwellings())
        {
            var standing = TundraVillage.Plot(b.plot).standing;
            if (standing == TundraStanding.Poor) poor.Add(b);
            if (standing == TundraStanding.Better) headman = b;
        }
        Assert.GreaterOrEqual(poor.Count, 3);
        Assert.IsNotNull(headman);
        foreach (var p in poor)
        {
            Assert.Less(Vector2.Distance(p.footprint.centre, landing), 22f, $"{p.name} by the landing");
        }
        foreach (var b in Dwellings())
        {
            if (b == headman) continue;
            Assert.Greater(Vector2.Distance(b.footprint.centre, headman.footprint.centre), 12f, $"the headman's house apart from {b.name}");
            Assert.Greater(Vector2.Distance(headman.footprint.centre, landing), Vector2.Distance(b.footprint.centre, landing) - 1f, $"the headman further from the shore's work than {b.name}");
        }
        for (int i = 0; i < poor.Count; i++)
            for (int j = i + 1; j < poor.Count; j++) Assert.Less(Vector2.Distance(poor[i].footprint.centre, poor[j].footprint.centre), 18f, "the sealers' huts crowd together");
    }

    [Test]
    public void TheCorralIsWalledInStoneWithAGateTowardTheHousesAndWingsToTheTundra()
    {
        var corral = TundraVillage.Plot(TundraVillage.CorralPlot);
        Assert.IsNotNull(corral);
        int walled = 0;
        bool gate = false;
        for (int i = 0; i < corral.edges.Length; i++)
        {
            if (corral.edges[i] == TundraEdge.StoneWall) walled++;
            if (corral.edges[i] != TundraEdge.Open) continue;
            var mid = (corral.boundary[i] + corral.boundary[(i + 1) % corral.boundary.Length]) * 0.5f;
            foreach (var lane in TundraVillage.Lanes) gate |= lane.Distance(mid) < 3f;
        }
        Assert.GreaterOrEqual(walled, corral.edges.Length - 2);
        Assert.IsTrue(gate, "a gate the lanes reach");
        int wings = 0;
        foreach (var w in TundraVillage.Works)
            if (w.kind == TundraWorkKind.Corral && w.name.Contains("wing")) wings++;
        Assert.AreEqual(2, wings, "two wing walls funnel the herd in");
    }

    [Test]
    public void TheFishShedAndTheBoatsAreByTheWaterOnDryShingle()
    {
        foreach (var b in TundraVillage.Buildings)
            if (b.use == TundraUse.FishShed) Assert.Less(ToWater(b.footprint.centre), 8f, $"{b.name} by the shore");
        int boats = 0;
        foreach (var c in TundraVillage.Clutter)
        {
            if (c.kind is not (TundraClutterKind.Boat or TundraClutterKind.UpturnedBoat or TundraClutterKind.Kayak)) continue;
            boats++;
            Assert.IsFalse(TundraVillage.Wet(SettlementGrounds.Tundra, c.at), $"the {c.kind} at {c.at} is hauled out");
            Assert.Less(ToWater(c.at), 8f, $"the {c.kind} at {c.at} by the water");
        }
        Assert.GreaterOrEqual(boats, 2);
    }

    [Test]
    public void TheMiddenLiesDownwindOfTheHouses()
    {
        var midden = TundraVillage.Work("the midden").points[0];
        var middle = Vector2.zero;
        int n = 0;
        foreach (var b in Dwellings())
            if (TundraVillage.Plot(b.plot).standing == TundraStanding.Poor)
            {
                middle += b.footprint.centre;
                n++;
            }
        middle /= n;
        Assert.Greater(Vector2.Dot(midden - middle, TundraGround.WindTo), 3f);
    }

    [Test]
    public void TheClutterLiesInTheOpenOffTheLanesAndOutOfTheWater()
    {
        foreach (var c in TundraVillage.Clutter)
        {
            foreach (var b in TundraVillage.Buildings) Assert.IsFalse(b.footprint.Holds(c.at, 0.3f), $"the {c.kind} at {c.at} inside {b.name}");
            Assert.IsFalse(TundraVillage.Wet(SettlementGrounds.Tundra, c.at), $"the {c.kind} at {c.at} in the water");
            foreach (var lane in TundraVillage.Lanes)
                if (lane.way != TundraWay.Shore) Assert.Greater(lane.Distance(c.at), lane.width * 0.5f, $"the {c.kind} at {c.at} on {lane.name}");
        }
    }

    [Test]
    public void EveryHouseholdIsGivenItsThingsIndoorsAndInItsYard()
    {
        int dwellings = 0;
        foreach (var _ in Dwellings()) dwellings++;
        var inside = CottageInteriors.Of(TundraVillageDrawn.Key);
        Assert.AreEqual(dwellings, inside.Count, "every dwelling laid out inside");
        foreach (var l in inside) Assert.IsNotEmpty(l.things, $"{l.cottage.name} holds things");
        var site = YardSites.Of(YardSites.Tundra);
        Assert.AreEqual(dwellings, site.homes.Count, "every dwelling a home with a yard");
        var yards = YardPlan.Lay(site);
        int herders = 0, sealers = 0;
        foreach (var h in site.homes)
        {
            if (h.household.trade == YardTrade.Farmer) herders++;
            if (h.household.trade == YardTrade.Fisher) sealers++;
        }
        Assert.AreEqual(3, herders, "the herders keep the herd's things");
        Assert.AreEqual(3, sealers, "the sealers keep the boats' things");
        for (int i = 0; i < site.homes.Count; i++) Assert.IsTrue(yards.Exists(t => t.home == i), $"{site.homes[i].name}'s yard holds things");
    }
}
