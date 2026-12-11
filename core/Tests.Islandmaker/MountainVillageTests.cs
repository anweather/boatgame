// The mountain hamlet's plan (C145): every building on a pad inside its plot, no two built things on each other, every pad cut and filled within what a scar and a dry-stone wall can hold, the terraces stacking up the hill, the lanes within their grades and clear of the buildings and the stream, every plot reached by a lane and bounded, the poor by the quarry and the better apart on good ground, the mill at the stream's fall, and the clutter in the open.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MountainVillageTests
{
    [Test]
    public void EveryBuildingStandsOnItsPadInsideItsPlot()
    {
        foreach (var b in MountainVillage.Buildings)
        {
            var pad = MountainVillage.Pad(TestGroundVillages.MountainPads, b.pad);
            var plot = MountainVillage.Plot(b.plot);
            Assert.IsNotNull(pad, $"{b.name}: its pad {b.pad}");
            Assert.IsNotNull(plot, $"{b.name}: its plot {b.plot}");
            Assert.AreEqual(MountainPadKind.Building, pad.kind, b.name);
            foreach (var c in b.footprint.Corners)
            {
                Assert.IsTrue(pad.rect.Holds(c, 0.05f), $"{b.name}: its corner {c} on its pad");
                Assert.IsTrue(plot.Holds(c), $"{b.name}: its corner {c} inside its plot {plot.name}");
            }
        }
    }

    [Test]
    public void NoTwoPadsOrBuildingsStandOnEachOther()
    {
        var pads = TestGroundVillages.MountainPads;
        for (int i = 0; i < pads.Length; i++)
            for (int j = i + 1; j < pads.Length; j++)
            {
                if (pads[i].kind == MountainPadKind.Terrace && pads[j].kind == MountainPadKind.Terrace)
                {
                    Assert.IsFalse(pads[i].rect.Holds(pads[j].rect.centre) || pads[j].rect.Holds(pads[i].rect.centre), $"{pads[i].name} and {pads[j].name} share their wall, no more");
                    continue;
                }
                Assert.IsFalse(MountainVillage.Overlap(pads[i].rect, pads[j].rect), $"{pads[i].name} and {pads[j].name} overlap");
            }
        var bs = MountainVillage.Buildings;
        for (int i = 0; i < bs.Length; i++)
            for (int j = i + 1; j < bs.Length; j++)
            {
                float gap = bs[i].roof == MountainRoof.LeanTo || bs[j].roof == MountainRoof.LeanTo ? 0f : 1f;
                Assert.IsFalse(MountainVillage.Overlap(bs[i].footprint, bs[j].footprint, gap), $"{bs[i].name} and {bs[j].name} stand closer than {gap} m");
            }
    }

    [Test]
    public void EveryPadIsCutAndFilledWithinWhatAScarAndAWallHold()
    {
        foreach (var pad in TestGroundVillages.MountainPads)
        {
            TestContext.Out?.WriteLine($"{pad.name}: floor {pad.Floor:0.00}, cut {pad.Cut:0.0}, fill {pad.Fill:0.0}");
            switch (pad.kind)
            {
                case MountainPadKind.Terrace:
                    Assert.LessOrEqual(pad.Cut, 2.6f, $"{pad.name}: a hay terrace's scar");
                    Assert.LessOrEqual(pad.Fill, 2.6f, $"{pad.name}: a hay terrace's wall");
                    break;
                case MountainPadKind.QuarryFloor:
                    Assert.GreaterOrEqual(pad.Cut, 5f, $"{pad.name}: a quarry leaves a face");
                    Assert.LessOrEqual(pad.Fill, 4f, $"{pad.name}: its lip is tipped spoil");
                    break;
                default:
                    Assert.LessOrEqual(pad.Cut, 5f, $"{pad.name}: dug into the slope, its back wall holding the cut");
                    Assert.LessOrEqual(pad.Fill, 2.6f, $"{pad.name}: walled in front");
                    break;
            }
            Assert.IsFalse(MountainGround.Wet(pad.rect.centre.x, pad.rect.centre.y), $"{pad.name} is dry");
            foreach (var c in pad.rect.Corners) Assert.IsFalse(MountainGround.Wet(c.x, c.y), $"{pad.name}: its corner {c} is dry");
        }
    }

    [Test]
    public void DugInBuildingsAreCutBehindAndWalledInFront()
    {
        int dug = 0;
        foreach (var b in MountainVillage.Buildings)
        {
            var pad = MountainVillage.Pad(TestGroundVillages.MountainPads, b.pad);
            if (pad.Cut < 1.5f) continue;
            dug++;
            var down = pad.Downhill;
            float scar = float.MaxValue, wall = float.MinValue;
            foreach (var (a, c, _) in pad.Scars(1f)) scar = Mathf.Min(scar, Vector2.Dot((a + c) * 0.5f - pad.rect.centre, down));
            foreach (var (a, c, _) in pad.Retaining(0.3f)) wall = Mathf.Max(wall, Vector2.Dot((a + c) * 0.5f - pad.rect.centre, down));
            Assert.Less(scar, 0f, $"{b.name}: its scar stands uphill");
            if (wall > float.MinValue) Assert.Greater(wall, 0f, $"{b.name}: its retaining wall stands downhill");
        }
        Assert.GreaterOrEqual(dug, 6, "the hamlet's buildings are dug into the slope");
    }

    [Test]
    public void TheTerracesStackUpTheHill()
    {
        int stacked = 0;
        var terraces = new List<MountainPad>();
        foreach (var p in TestGroundVillages.MountainPads)
            if (p.kind == MountainPadKind.Terrace) terraces.Add(p);
        Assert.GreaterOrEqual(terraces.Count, 8, "hay terraces");
        foreach (var a in terraces)
            foreach (var b in terraces)
            {
                if (a == b) continue;
                var d = b.rect.centre - a.rect.centre;
                if (Mathf.Abs(Vector2.Dot(d, a.rect.Along)) > a.rect.length * 0.5f) continue;
                float up = -Vector2.Dot(d, a.Downhill);
                if (up < 2f || up > 7f) continue;
                stacked++;
                Assert.Greater(b.Floor, a.Floor + 1f, $"{b.name} stands over {a.name}");
            }
        Assert.GreaterOrEqual(stacked, 6, "terraces stack one over the next");
    }

    [Test]
    public void TheLanesKeepTheirGradesAndKeepOffTheBuildingsAndTheStream()
    {
        foreach (var lane in MountainVillage.Lanes)
        {
            float grade = MountainVillage.Grade(SettlementGrounds.Mountain, lane);
            float most = lane.way switch { MountainWay.Track => 0.3f, MountainWay.MuleTrack => 0.4f, MountainWay.Path => 0.35f, MountainWay.Steps => 1f, _ => 0.5f };
            TestContext.Out?.WriteLine($"{lane.name}: {lane.Length:0} m, steepest {grade:0.00}");
            Assert.LessOrEqual(grade, most, $"{lane.name}'s steepest 8 m");
            foreach (var p in lane.Along(1f))
            {
                foreach (var b in MountainVillage.Buildings)
                    Assert.IsFalse(b.footprint.Holds(p, lane.width * 0.5f), $"{lane.name} at {p} runs into {b.name}");
                if (lane.way != MountainWay.Footbridge) Assert.IsFalse(MountainGround.Wet(p.x, p.y), $"{lane.name} at {p} is in the stream");
            }
        }
    }

    [Test]
    public void TheMuleTrackZigZagsUpFromTheLaneToTheQuarry()
    {
        MountainLane mule = null;
        foreach (var l in MountainVillage.Lanes)
            if (l.way == MountainWay.MuleTrack) mule = l;
        Assert.IsNotNull(mule);
        float from = float.MaxValue;
        foreach (var l in MountainVillage.Lanes)
            if (l != mule && l.way != MountainWay.Footbridge) from = Mathf.Min(from, l.Distance(mule.points[0]));
        Assert.Less(from, 3f, "it starts from the lane");
        Assert.IsTrue(MountainVillage.Pad(TestGroundVillages.MountainPads, "quarry floor").rect.Holds(mule.points[^1], 2f), "it ends at the quarry");
        int bends = 0;
        for (int i = 2; i < mule.points.Length; i++)
        {
            var a = (mule.points[i - 1] - mule.points[i - 2]).normalized;
            var b = (mule.points[i] - mule.points[i - 1]).normalized;
            if (Vector2.Dot(a, b) < -0.5f) bends++;
            float rise = MountainVillage.Smoothed(SettlementGrounds.Mountain, mule.points[i]) - MountainVillage.Smoothed(SettlementGrounds.Mountain, mule.points[i - 1]);
            Assert.LessOrEqual(rise / Vector2.Distance(mule.points[i], mule.points[i - 1]), 0.25f, $"leg {i} climbs at a mule's pace");
        }
        Assert.GreaterOrEqual(bends, 6, "hairpins");
        Assert.Greater(MountainVillage.Smoothed(SettlementGrounds.Mountain, mule.points[^1]) - MountainVillage.Smoothed(SettlementGrounds.Mountain, mule.points[0]), 25f, "it climbs the slope");
    }

    [Test]
    public void EveryPlotIsReachedByALaneAndNoTwoOverlap()
    {
        foreach (var plot in MountainVillage.Plots)
        {
            Assert.AreEqual(plot.boundary.Length, plot.edges.Length, plot.name);
            float near = float.MaxValue;
            foreach (var lane in MountainVillage.Lanes)
                for (int i = 0; i < plot.boundary.Length; i++)
                {
                    var a = plot.boundary[i];
                    var b = plot.boundary[(i + 1) % plot.boundary.Length];
                    for (int s = 0; s <= 10; s++) near = Mathf.Min(near, lane.Distance(Vector2.Lerp(a, b, s / 10f)));
                }
            Assert.Less(near, 3f, $"{plot.name} is reached by a lane");
            bool bounded = false;
            foreach (var e in plot.edges) bounded |= e != MountainEdge.Open;
            Assert.IsTrue(bounded || plot.standing == MountainStanding.Shared, $"{plot.name}: a wall, fence or hedge says where it starts");
        }
        for (float x = MountainVillage.West; x <= MountainVillage.East; x += 1f)
            for (float z = MountainVillage.South; z <= MountainVillage.North; z += 1f)
            {
                int n = 0;
                foreach (var plot in MountainVillage.Plots)
                    if (plot.Holds(new Vector2(x, z))) n++;
                Assert.LessOrEqual(n, 1, $"{x}, {z} lies in two plots");
            }
    }

    [Test]
    public void ThePoorLiveByTheQuarryAndTheBetterApartOnGoodGround()
    {
        Vector2 face = Vector2.zero;
        foreach (var w in MountainVillage.Works)
            if (w.kind == MountainWorkKind.QuarryFace) face = w.points[w.points.Length / 2];
        var poor = new List<MountainBuilding>();
        var better = new List<MountainBuilding>();
        foreach (var b in MountainVillage.Buildings)
        {
            var standing = MountainVillage.Plot(b.plot).standing;
            if (standing == MountainStanding.Poor) poor.Add(b);
            if (standing == MountainStanding.Better && b.use != MountainUse.BankBarn) better.Add(b);
        }
        Assert.IsNotEmpty(poor);
        Assert.GreaterOrEqual(better.Count, 2);
        foreach (var p in poor) Assert.Less(Vector2.Distance(p.footprint.centre, face), 45f, $"{p.name} by the quarry");
        foreach (var b in better)
        {
            var c = b.footprint.centre;
            Assert.Less(MountainGround.Slope(c.x, c.y), 0.3f, $"{b.name} on good ground");
            foreach (var other in MountainVillage.Buildings)
            {
                if (other.plot == b.plot) continue;
                Assert.Greater(Vector2.Distance(other.footprint.centre, c), 15f, $"{b.name} apart from {other.name}");
            }
            Assert.Greater(Vector2.Distance(c, face), 80f, $"{b.name} away from the quarry");
        }
    }

    [Test]
    public void TheMillStandsWhereTheStreamFallsAndItsLeatFeedsItsWheel()
    {
        MountainWork wheel = null, leat = null, weir = null;
        foreach (var w in MountainVillage.Works)
        {
            if (w.kind == MountainWorkKind.Wheel) wheel = w;
            if (w.kind == MountainWorkKind.Leat) leat = w;
            if (w.kind == MountainWorkKind.Weir) weir = w;
        }
        Assert.IsNotNull(wheel);
        Assert.IsNotNull(leat);
        Assert.IsNotNull(weir);
        var head = wheel.points[0];
        var tail = wheel.points[^1];
        float drop = MountainGround.WaterAt(305f, head.y) - MountainGround.WaterAt(305f, tail.y);
        Assert.Greater(drop, 2f, "the stream falls past the wheel");
        Assert.Less(MountainGround.StreamLine.Nearest(head, out float d, out _, out _) ? d : 99f, 10f, "the wheel by the stream");
        Assert.Less(Vector2.Distance(leat.points[0], weir.points[^1]), 1f, "the leat leaves the weir");
        Assert.Less(Vector2.Distance(leat.points[^1], head), 3f, "and reaches the wheel's head");
        var mill = MountainVillage.Buildings[0];
        Assert.AreEqual(MountainUse.Mill, mill.use);
        Assert.Less(Vector2.Distance(mill.footprint.centre, head), 6f, "the wheel beside the mill");
    }

    [Test]
    public void TheClutterLiesInTheOpenOffTheLanesAndTheWater()
    {
        Assert.GreaterOrEqual(MountainVillage.Clutter.Length, 30, "lived in");
        foreach (var c in MountainVillage.Clutter)
        {
            foreach (var b in MountainVillage.Buildings) Assert.IsFalse(b.footprint.Holds(c.at, 0.3f), $"{c.kind} at {c.at} inside {b.name}");
            if (c.kind == MountainClutterKind.Gate || c.kind == MountainClutterKind.Stile) Assert.Less(Bound(c.at), 1f, $"{c.kind} at {c.at} in a plot's wall");
            else
                foreach (var l in MountainVillage.Lanes) Assert.Greater(l.Distance(c.at), l.width * 0.5f + 0.2f, $"{c.kind} at {c.at} on {l.name}");
            Assert.IsFalse(MountainGround.Wet(c.at.x, c.at.y), $"{c.kind} at {c.at} in the water");
            Assert.IsTrue(c.at.x > MountainVillage.West && c.at.x < MountainVillage.East && c.at.y > MountainVillage.South && c.at.y < MountainVillage.North, $"{c.kind} on the plan");
        }
    }

    static float Bound(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var plot in MountainVillage.Plots)
            for (int i = 0; i < plot.boundary.Length; i++)
                if (plot.edges[i] != MountainEdge.Open) best = Mathf.Min(best, MountainVillage.ToSegment(p, plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length]));
        return best;
    }
}
