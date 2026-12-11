// The fjord village's plan (C145): every building on a pad chosen from the ground, the earthwork only on the slope and never deep, the ways as steep as their kind allows, the poor crowded by the works and the better houses apart and above, doors on ways, fields on the flat, a zig-zag that turns back, the boat sheds and slip at the water, clutter clear and varied, the same every time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FjordVillageTests
{
    static readonly FjordVillagePlan plan = TestGroundVillages.Fjord;

    [Test]
    public void EveryBuildingStandsOnItsPadOnDryGroundAndNoneOverlaps()
    {
        foreach (var b in plan.buildings)
        {
            Assert.Greater(b.pad.floor, FjordGround.Water + 1f, $"{b.name}'s floor stands over the water");
            Assert.Greater(b.pad.low, FjordGround.Water, $"{b.name} stands on dry ground");
            Assert.That(b.pad.floor, Is.InRange(b.pad.low - 0.01f, b.pad.high + 0.6f), $"{b.name}'s floor is chosen from its ground");
        }
        for (int i = 0; i < plan.buildings.Count; i++)
            for (int k = i + 1; k < plan.buildings.Count; k++)
                Assert.IsFalse(FjordVillage.Overlap(plan.buildings[i].pad, plan.buildings[k].pad), $"{plan.buildings[i].name} and {plan.buildings[k].name} overlap");
        foreach (var t in plan.terraces)
            foreach (var b in plan.buildings)
                Assert.IsFalse(FjordVillage.Overlap(t, b.pad, -0.3f), $"the terrace at {t.centre} runs under {b.name}");
    }

    [Test]
    public void EarthworkIsAskedOnlyOnTheSlopeAndNoPadCutsOrFillsMoreThanTwoAndAHalfMetres()
    {
        var asked = plan.Pads.Where(p => p.Scarred || p.Walled).ToList();
        TestContext.Out?.WriteLine($"{asked.Count} pads ask for earthwork; the deepest cut {plan.Pads.Max(p => p.cut):0.00} m, the highest fill {plan.Pads.Max(p => p.fill):0.00} m");
        foreach (var p in plan.Pads)
        {
            Assert.LessOrEqual(p.cut, 2.5f, $"the pad at {p.centre} cuts too deep");
            Assert.LessOrEqual(p.fill, 2.5f, $"the pad at {p.centre} fills too high");
        }
        foreach (var p in asked)
            Assert.Greater(p.high - p.low, 0.9f, $"the pad at {p.centre} asks for earthwork though its ground is near flat");
        foreach (var b in plan.buildings.Where(b => b.use == FjordUse.House))
            Assert.Greater(b.pad.floor, plan.buildings.Where(c => c.Poor).Max(c => c.pad.floor) - 0.05f, $"{b.name} stands no lower than the cottages");
        Assert.GreaterOrEqual(plan.buildings.Count(b => b.use == FjordUse.House && b.pad.Scarred && b.pad.Walled), 2, "the better houses step up the slope on terraces, cut behind and walled below");
    }

    [Test]
    public void EachWayIsNoSteeperThanItsKindAllows()
    {
        foreach (var l in plan.lanes)
        {
            float most = l.way == FjordWay.Lane ? FjordVillage.LaneSteepest : l.way == FjordWay.Path ? FjordVillage.PathSteepest : FjordVillage.AlleySteepest;
            float worst = Steepest(l);
            Assert.LessOrEqual(worst, most, $"{l.name} climbs 1 in {1f / worst:0.0}");
            foreach (var p in l.line) Assert.Greater(FjordGround.Height(p.x, p.y), FjordGround.Water + 0.3f, $"{l.name} runs into the water at {p}");
        }
        Assert.AreEqual(1, plan.lanes.Count(l => l.way == FjordWay.Lane), "one lane along the shore");
    }

    [Test]
    public void TheZigZagPathTurnsBackOnItselfUpTheSlope()
    {
        var zig = plan.lanes.Single(l => l.name == "the zig-zag path");
        int hairpins = 0;
        for (int i = 1; i < zig.line.Length - 1; i++)
        {
            var a = (zig.line[i] - zig.line[i - 1]).normalized;
            var b = (zig.line[i + 1] - zig.line[i]).normalized;
            if (Vector2.Angle(a, b) > 100f) hairpins++;
        }
        var first = zig.line[0];
        var last = zig.line[zig.line.Length - 1];
        Assert.GreaterOrEqual(hairpins, 3, "a zig-zag of three hairpins or more");
        Assert.Greater(FjordGround.Height(last.x, last.y) - FjordGround.Height(first.x, first.y), 4f, "it climbs the slope");
    }

    [Test]
    public void ThePoorCrowdByTheWorksAndTheBetterHousesStandApartAndAbove()
    {
        var works = plan.buildings.Where(b => b.use == FjordUse.BoatShed || b.use == FjordUse.FishStore).Select(b => b.pad.centre).ToList();
        works.Add(plan.works.Single(w => w.kind == FjordWorkKind.Slipway).from);
        var cottages = plan.buildings.Where(b => b.Poor).ToList();
        var houses = plan.buildings.Where(b => b.use == FjordUse.House).ToList();
        float Near(Vector2 p) => works.Min(w => Vector2.Distance(w, p));
        float Apart(FjordBuilding b, List<FjordBuilding> kind) => kind.Where(o => o.name != b.name).Min(o => Vector2.Distance(o.pad.centre, b.pad.centre));
        float cottagesToWorks = cottages.Average(c => Near(c.pad.centre)), housesToWorks = houses.Average(h => Near(h.pad.centre));
        float cottagesApart = cottages.Average(c => Apart(c, cottages)), housesApart = houses.Average(h => Apart(h, houses));
        TestContext.Out?.WriteLine($"{cottages.Count} cottages {cottagesToWorks:0} m from the works and {cottagesApart:0.0} m apart; {houses.Count} better houses {housesToWorks:0} m and {housesApart:0.0} m");
        Assert.GreaterOrEqual(cottages.Count, 12);
        Assert.That(houses.Count, Is.InRange(2, 5), "a few better houses");
        Assert.Less(cottagesToWorks, 60f, "the poor live by the boats and the racks");
        Assert.Greater(housesToWorks, 2f * cottagesToWorks, "the better houses stand away from the works");
        Assert.Greater(housesApart, 1.8f * cottagesApart, "the cottages are crowded and the better houses apart");
        Assert.Less(cottages.Average(c => c.pad.size.x * c.pad.size.y), 0.6f * houses.Average(h => h.pad.size.x * h.pad.size.y), "a cottage is small beside a better house");
    }

    [Test]
    public void EveryDoorReachesAWayOrYardAndNoWayCrossesABuilding()
    {
        foreach (var b in plan.buildings)
        {
            if (b.use == FjordUse.BoatShed)
            {
                Assert.IsTrue(ToWater(b.door, (b.door - b.pad.centre).normalized, 16f), $"{b.name}'s doors open to the water or the flat a boat is hauled over");
                continue;
            }
            float reach = FjordVillage.DoorReach(plan, b.door);
            bool inPlot = plan.plots.Any(p => p.Holds(b.door));
            Assert.IsTrue(reach <= 1.5f || (b.use == FjordUse.Store || b.use == FjordUse.Privy) && (reach <= 12f || inPlot), $"{b.name}'s door is {reach:0.0} m from a way");
        }
        foreach (var l in plan.lanes)
            foreach (var b in plan.buildings)
                Assert.IsFalse(FjordVillage.Crosses(l, b.pad, 0.8f), $"{l.name} crosses {b.name}");
    }

    [Test]
    public void TheSlipwayAndTheBoatShedsMeetTheWater()
    {
        var slip = plan.works.Single(w => w.kind == FjordWorkKind.Slipway);
        Assert.Greater(FjordGround.Height(slip.from.x, slip.from.y), 1f, "the slip's head is on the bank");
        Assert.Less(FjordGround.Height(slip.to.x, slip.to.y), FjordGround.Water - 1f, "the slip's foot is in water a boat floats in");
        Assert.Less((FjordGround.Height(slip.from.x, slip.from.y) - FjordGround.Height(slip.to.x, slip.to.y)) / slip.Length, 1f / 6f, "a slip no steeper than 1 in 6");
        Assert.GreaterOrEqual(plan.buildings.Count(b => b.use == FjordUse.BoatShed), 3);
        Assert.IsTrue(plan.works.Any(w => w.kind == FjordWorkKind.NetRack) && plan.works.Any(w => w.kind == FjordWorkKind.FishRack), "racks for nets and fish");
        foreach (var w in plan.works.Where(w => w.kind == FjordWorkKind.FishRack))
            Assert.LessOrEqual(w.Length, 12f, "fish racks in short rows");
    }

    [Test]
    public void TheHayMeadowsAreSmallWalledAndOnTheDelta()
    {
        var meadows = plan.plots.Where(p => p.use == FjordUse.HayBarn).ToList();
        Assert.GreaterOrEqual(meadows.Count, 5);
        Assert.Greater(meadows.Max(m => m.Area), 1.6f * meadows.Min(m => m.Area), "the fields differ in size");
        foreach (var m in meadows)
        {
            Assert.Less(m.Area, 2500f, $"{m.name} is a small meadow");
            Assert.IsTrue(m.bounds.All(b => b == FjordBound.DryStoneWall), $"{m.name} is walled");
            foreach (var c in m.edge)
            {
                Assert.Less(FjordGround.Slope(c.x, c.y), 0.2f, $"{m.name}'s corner at {c} is on the flat");
                Assert.Greater(FjordGround.Height(c.x, c.y), FjordGround.Water + 0.5f, $"{m.name}'s corner at {c} is dry");
            }
        }
        foreach (var p in plan.plots) Assert.AreEqual(p.edge.Length, p.bounds.Length, $"{p.name} has a bound on every side");
    }

    [Test]
    public void ClutterStandsClearAndEachHouseholdHasItsOwn()
    {
        foreach (var c in plan.clutter)
            foreach (var b in plan.buildings)
                Assert.IsFalse(b.pad.Holds(c.at, 0.2f), $"a {c.kind} stands in {b.name}");
        var homes = plan.buildings.Where(b => b.use == FjordUse.Cottage || b.use == FjordUse.House).ToList();
        var sets = new HashSet<string>();
        foreach (var h in homes)
        {
            var mine = plan.clutter.Where(c => c.by == h.name).Select(c => c.kind.ToString()).OrderBy(k => k).ToList();
            Assert.GreaterOrEqual(mine.Count, 2, $"{h.name} leaves things out");
            sets.Add(string.Join(",", mine));
        }
        Assert.Greater(sets.Count, homes.Count * 2 / 3, "homes leave out different things");
        Assert.GreaterOrEqual(plan.clutter.Select(c => c.kind).Distinct().Count(), 12);
    }

    [Test]
    public void ThePlanIsTheSameEveryTime()
    {
        var a = FjordVillage.Make(SettlementGrounds.Fjord);
        var b = FjordVillage.Make(SettlementGrounds.Fjord);
        Assert.AreEqual(a.buildings.Count, b.buildings.Count);
        for (int i = 0; i < a.buildings.Count; i++)
        {
            Assert.AreEqual(a.buildings[i].pad.centre, b.buildings[i].pad.centre);
            Assert.AreEqual(a.buildings[i].pad.floor, b.buildings[i].pad.floor);
            Assert.AreEqual(a.buildings[i].pad.turn, b.buildings[i].pad.turn);
        }
        Assert.AreEqual(a.clutter.Select(c => (c.kind, c.at)), b.clutter.Select(c => (c.kind, c.at)));
    }

    static float Steepest(FjordLane lane)
    {
        float worst = 0f;
        for (int i = 1; i < lane.line.Length; i++)
        {
            var a = lane.line[i - 1];
            var b = lane.line[i];
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 2f));
            for (int k = 0; k < n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                var q = Vector2.Lerp(a, b, (k + 1) / (float)n);
                worst = Mathf.Max(worst, Mathf.Abs(FjordGround.Height(q.x, q.y) - FjordGround.Height(p.x, p.y)) / Mathf.Max(0.01f, Vector2.Distance(p, q)));
            }
        }
        return worst;
    }

    static bool ToWater(Vector2 from, Vector2 toward, float reach)
    {
        for (float d = 0f; d <= reach; d += 0.5f)
        {
            var p = from + toward * d;
            var cover = FjordGround.Cover(p.x, p.y);
            if (FjordGround.Height(p.x, p.y) < FjordGround.Water || cover == FjordCover.Sand || cover == FjordCover.Mud) return true;
        }
        return false;
    }
}
