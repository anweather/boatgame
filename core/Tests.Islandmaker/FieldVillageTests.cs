// The field ground's village plan (C145): every building in its plot on its own pad off the lanes and paths, no two buildings or plots on each other, the pads modest earthwork from the ground, the farmsteads wide and the cottages crowded by the smithy and the mill, the better house apart behind its trees, picket fences along the lane and a gate onto it for every plot and out to the fields for every farm, the green's pond and the mill's water, clutter out of the way, the same every time.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FieldVillageTests
{
    static readonly FieldVillage.Plan plan = TestGroundVillages.Field;
    static readonly FieldGround ground = (FieldGround)TestGrounds.Of(FieldGround.Key);

    static Vector2[] Shrunk(Vector2[] poly, float by)
    {
        var mid = Vector2.zero;
        foreach (var p in poly) mid += p;
        mid /= poly.Length;
        return poly.Select(p => p + (mid - p).normalized * by).ToArray();
    }

    static float FromLine(Vector2[] line, Vector2 p) => ForestGround.Nearest(line, p, out _);

    [Test]
    public void EveryBuildingStandsInItsPlotOnItsOwnPadOffEveryLane()
    {
        foreach (var b in plan.buildings)
        {
            foreach (var c in Shrunk(b.Footprint(), 0.3f)) Assert.IsTrue(FieldVillage.Inside(b.plot.corners, c), $"{b.name} inside {b.plot.name}");
            foreach (var c in b.Footprint()) Assert.IsTrue(FieldVillage.Inside(b.pad.footprint, Vector2.Lerp(c, b.at, 0.01f)), $"{b.name} on its pad");
            foreach (var l in plan.lanes.Where(l => l.kind != FieldVillage.LaneKind.Path))
                foreach (var c in b.Footprint().Append(b.at))
                    Assert.Greater(FromLine(l.line, c), l.width * 0.5f + 0.5f, $"{b.name} off {l.name}");
        }
    }

    [Test]
    public void NoLaneTrackOrPathRunsThroughABuilding()
    {
        foreach (var l in plan.lanes)
            for (int i = 1; i < l.line.Length; i++)
                for (float t = 0f; t <= 1f; t += 0.05f)
                {
                    var p = Vector2.Lerp(l.line[i - 1], l.line[i], t);
                    foreach (var b in plan.buildings) Assert.IsFalse(FieldVillage.Inside(b.Footprint(), p), $"{l.name} through {b.name}");
                }
    }

    [Test]
    public void NoTwoBuildingsOrPlotsLieOnEachOther()
    {
        foreach (var a in plan.buildings)
            foreach (var b in plan.buildings)
                if (a != b)
                    foreach (var c in Shrunk(a.Footprint(), 0.3f)) Assert.IsFalse(FieldVillage.Inside(b.Footprint(), c), $"{a.name} on {b.name}");
        for (int i = 0; i < plan.plots.Count; i++)
            for (int j = i + 1; j < plan.plots.Count; j++)
            {
                var a = plan.plots[i];
                var b = plan.plots[j];
                int both = 0;
                for (float x = 100f; x < 400f; x += 1f)
                    for (float z = 20f; z < 330f; z += 1f)
                        if (FieldVillage.Inside(a.corners, new Vector2(x + 0.5f, z + 0.5f)) && FieldVillage.Inside(b.corners, new Vector2(x + 0.5f, z + 0.5f))) both++;
                Assert.LessOrEqual(both, 3, $"{a.name} and {b.name} share {both} m2");
            }
    }

    [Test]
    public void EachPadIsChosenFromItsGroundAndAsksOnlyModestEarthwork()
    {
        foreach (var pad in plan.Pads)
        {
            Assert.LessOrEqual(pad.Cut, 1.2f, "a cut over 1.2 m");
            Assert.LessOrEqual(pad.Fill, 1.2f, "a fill over 1.2 m");
            Assert.GreaterOrEqual(pad.floor, FieldGround.WaterLevel + 1f, "dry");
        }
        foreach (var b in plan.buildings.Where(b => b.use != FieldVillage.Use.Mill))
            Assert.That(b.pad.floor, Is.InRange(b.pad.lowest, b.pad.highest), $"{b.name}'s floor between its ground's lowest and highest");
        var mill = plan.buildings.Single(b => b.use == FieldVillage.Use.Mill);
        Assert.GreaterOrEqual(mill.pad.floor, FieldGround.WaterLevel + 1.4f, "the mill's floor over the brook's floods");
        Assert.Less(ground.FromBrook(mill.at.x, mill.at.y), 16f, "the mill on the brook");
    }

    [Test]
    public void TheFarmsteadsHaveWidePlotsAndTheCottagesCrowdByTheSmithyAndTheMill()
    {
        var farms = plan.plots.Where(p => p.holder == FieldVillage.Holder.Farm).ToList();
        var cottages = plan.plots.Where(p => p.holder == FieldVillage.Holder.Cottage).ToList();
        Assert.GreaterOrEqual(farms.Count, 3);
        Assert.Greater(farms.Min(p => FieldVillage.Area(p.corners)), 6f * cottages.Max(p => FieldVillage.Area(p.corners)), "a farm's plot many times a cottage's");
        foreach (var f in farms)
        {
            var uses = plan.buildings.Where(b => b.plot == f).Select(b => b.use).ToList();
            Assert.Contains(FieldVillage.Use.Farmhouse, uses, f.name);
            Assert.Contains(FieldVillage.Use.Barn, uses, f.name);
            Assert.GreaterOrEqual(uses.Count, 4, $"{f.name}'s outbuildings");
            Assert.IsTrue(plan.yards.Any(y => y.plot == f && y.kind == FieldVillage.YardKind.Farmyard), $"{f.name}'s yard");
        }
        var smithy = plan.buildings.Single(b => b.use == FieldVillage.Use.Smithy);
        var mill = plan.buildings.Single(b => b.use == FieldVillage.Use.Mill);
        var homes = plan.buildings.Where(b => b.use == FieldVillage.Use.Cottage).ToList();
        Assert.GreaterOrEqual(homes.Count, 8);
        foreach (var c in homes) Assert.Less(Mathf.Min(Vector2.Distance(c.at, smithy.at), Vector2.Distance(c.at, mill.at)), 40f, $"{c.name} by the smithy or the mill");
        Assert.GreaterOrEqual(homes.Count(c => Vector2.Distance(c.at, mill.at) < 40f), 4, "a crowd by the mill");
        Assert.GreaterOrEqual(homes.Count(c => Vector2.Distance(c.at, smithy.at) < 40f), 4, "a crowd by the smithy");
    }

    [Test]
    public void TheBetterHouseStandsApartBehindItsTrees()
    {
        var hall = plan.buildings.Single(b => b.use == FieldVillage.Use.Manor);
        foreach (var b in plan.buildings.Where(b => b.plot != hall.plot)) Assert.Greater(Vector2.Distance(b.at, hall.at), 60f, $"{b.name} far from the hall");
        Assert.GreaterOrEqual(plan.trees.Count(t => FieldVillage.Inside(hall.plot.corners, t.at) && t.wood != FieldVillage.Wood.Apple), 20, "its trees in its park");
        var lane = plan.LaneNamed(FieldVillage.TheLane);
        var onLane = lane.At(lane.From(hall.at));
        bool screened = plan.trees.Any(t => Vector2.Distance(t.at, hall.at) > 12f && ForestGround.Nearest(new[] { hall.at, onLane }, t.at, out _) < 5f);
        Assert.IsTrue(screened, "trees between the hall and the lane");
        Assert.Greater(hall.pad.floor, plan.buildings.Where(b => b.use == FieldVillage.Use.Cottage).Max(b => b.pad.floor), "on higher ground than the cottages");
    }

    [Test]
    public void PicketFencesRunAlongTheLaneAndEveryPlotHasAGateOntoItsLaneAndEveryFarmOneToItsFields()
    {
        var lane = plan.LaneNamed(FieldVillage.TheLane);
        foreach (var p in plan.plots.Where(p => p.lane == lane && p.holder is FieldVillage.Holder.Farm or FieldVillage.Holder.Cottage))
        {
            Assert.AreEqual(FieldVillage.Bound.Picket, p.sides[0].kind, $"{p.name}'s front");
            Assert.IsTrue(plan.frontages.Any(f => f.lane == lane && f.s0 <= p.s0 + 0.01f && f.s1 >= p.s1 - 0.01f && f.side == p.sideOf), $"{p.name}'s frontage cleared of the bank's hedge");
        }
        foreach (var p in plan.plots.Where(p => p.holder is FieldVillage.Holder.Farm or FieldVillage.Holder.Cottage or FieldVillage.Holder.Manor))
        {
            Assert.IsTrue(p.gates.Any(g => FromLine(p.sides[0].line, g.at) < 0.05f), $"{p.name}'s gate onto its lane");
            foreach (var g in p.gates) Assert.Less(p.sides.Min(d => FromLine(d.line, g.at)), 0.05f, $"{p.name}'s gate in its bounds");
            if (p.holder == FieldVillage.Holder.Farm) Assert.IsTrue(p.gates.Any(g => FromLine(p.sides[0].line, g.at) > 5f), $"{p.name}'s field gate");
        }
        foreach (var b in plan.buildings.Where(b => b.use is FieldVillage.Use.Farmhouse or FieldVillage.Use.Cottage or FieldVillage.Use.Manor or FieldVillage.Use.MillHouse))
            Assert.IsTrue(plan.lanes.Any(l => l.kind == FieldVillage.LaneKind.Path && Vector2.Distance(l.line[0], b.Door) < 1f && b.plot.gates.Any(g => Vector2.Distance(g.at, l.line[^1]) < 0.01f)), $"{b.name}'s path to its gate");
    }

    [Test]
    public void TheGreenHasItsPondAndTheMillItsWater()
    {
        var green = plan.plots.Single(p => p.holder == FieldVillage.Holder.Green);
        var pond = plan.works.Single(w => w.kind == FieldVillage.WorkKind.Pond);
        foreach (var c in pond.shape) Assert.IsTrue(FieldVillage.Inside(green.corners, c), "the pond on the green");
        Assert.Less(pond.level, pond.shape.Min(c => ground.Height(c.x, c.y)), "its water under its banks");
        foreach (var kind in new[] { FieldVillage.WorkKind.Leat, FieldVillage.WorkKind.MillPond, FieldVillage.WorkKind.Sluice, FieldVillage.WorkKind.WheelPit, FieldVillage.WorkKind.Tailrace })
            Assert.IsTrue(plan.works.Any(w => w.kind == kind), kind.ToString());
        var mill = plan.buildings.Single(b => b.use == FieldVillage.Use.Mill);
        var pit = plan.works.Single(w => w.kind == FieldVillage.WorkKind.WheelPit);
        Assert.Less(pit.shape.Min(c => Vector2.Distance(c, mill.at)), mill.across, "the wheel beside the mill");
        Assert.Less(ground.FromBrook(plan.works.Single(w => w.kind == FieldVillage.WorkKind.Tailrace).shape[^1].x, plan.works.Single(w => w.kind == FieldVillage.WorkKind.Tailrace).shape[^1].y), 2f, "the tail race back to the brook");
    }

    [Test]
    public void ClutterLiesOutOfTheWayAndOffTheLanes()
    {
        var lane = plan.LaneNamed(FieldVillage.TheLane);
        foreach (var c in plan.clutter)
        {
            foreach (var b in plan.buildings.Where(b => !b.open)) Assert.IsFalse(FieldVillage.Inside(b.Footprint(), c.at), $"{c.kind} in {b.name}");
            Assert.Greater(FromLine(lane.line, c.at), lane.width * 0.5f + 1f, $"{c.kind} off the lane");
        }
        Assert.Greater(plan.clutter.Count, plan.buildings.Count * 2, "lived in");
    }

    [Test]
    public void NoTwoRoofsOfAUseAreTheSame()
    {
        foreach (var group in plan.buildings.GroupBy(b => b.use).Where(g => g.Count() > 1))
        {
            var shapes = group.Select(b => (Mathf.Round(b.eaves * 20f), Mathf.Round(b.pitch), Mathf.Round(b.along * 2f), Mathf.Round(b.sag * 10f))).ToList();
            Assert.AreEqual(shapes.Count, shapes.Distinct().Count(), $"{group.Key}s alike");
        }
        foreach (var b in plan.buildings.Where(b => b.state == FieldVillage.State.Sagging)) Assert.Greater(b.sag, 0.15f, $"{b.name}'s ridge dips");
    }

    [Test]
    public void ItIsTheSameEveryTime()
    {
        var again = FieldVillage.Laid(SettlementGrounds.Field);
        Assert.AreEqual(plan.buildings.Count, again.buildings.Count);
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            Assert.AreEqual(plan.buildings[i].at, again.buildings[i].at);
            Assert.AreEqual(plan.buildings[i].pad.floor, again.buildings[i].pad.floor);
        }
        Assert.AreEqual(plan.clutter.Count, again.clutter.Count);
        for (int i = 0; i < plan.clutter.Count; i++) Assert.AreEqual(plan.clutter[i].at, again.clutter[i].at);
    }
}
