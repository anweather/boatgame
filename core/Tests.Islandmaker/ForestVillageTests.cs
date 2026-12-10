// The forest hamlet's plan (C145): every building on a pad chosen from the ground and out of the brook, none on another or on a lane, each holder's buildings in its plot, the plots apart and bounded; the track out through the trees and the lanes walkable; the poor by the works and the woodward apart; the clamp clear of thatch; the stump field full of stumps; the clutter by what it serves; the same every time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ForestVillageTests
{
    static ForestGround Ground => ((ForestGround)TestGrounds.Of(ForestGround.Key));

    static IEnumerable<Vector2> Inside(ForestVillage.PadPrint f, float step = 0.5f)
    {
        for (float u = -f.wide * 0.5f; u <= f.wide * 0.5f + 0.01f; u += step)
            for (float v = -f.deep * 0.5f; v <= f.deep * 0.5f + 0.01f; v += step) yield return f.Local(u, v);
    }

    [Test]
    public void EveryBuildingSitsOnAPadWhoseFloorIsChosenFromItsGround()
    {
        foreach (var b in ForestVillage.Buildings)
        {
            var pad = ForestVillage.PadOf(TestGroundVillages.ForestPads, b.name);
            Assert.IsNotNull(pad, b.name);
            Assert.GreaterOrEqual(pad.level, pad.lowest - 0.03f, $"{b.name} buried");
            Assert.LessOrEqual(pad.level, pad.highest + 0.03f, $"{b.name} floats");
            foreach (var p in Inside(b.print)) Assert.LessOrEqual(Mathf.Abs(Ground.Height(p.x, p.y) - pad.level), pad.Cut + pad.Fill + 0.01f, $"{b.name} at {p}");
            if (pad.Fill >= ForestVillage.WallFrom) Assert.AreEqual(ForestVillage.Earth.Wall, pad.Below, b.name);
            if (pad.Cut >= ForestVillage.ScarFrom) Assert.AreEqual(ForestVillage.Earth.Scar, pad.Above, b.name);
        }
    }

    [Test]
    public void AFlatPadAsksForNoEarthAndASlopingOneForAScarAndAWall()
    {
        Assert.AreEqual(ForestVillage.Earth.None, ForestVillage.PadOf(TestGroundVillages.ForestPads, "the sawpit shed").Above);
        Assert.AreEqual(ForestVillage.Earth.None, ForestVillage.PadOf(TestGroundVillages.ForestPads, "the sawpit shed").Below);
        var lodge = ForestVillage.PadOf(TestGroundVillages.ForestPads, "the woodward's house");
        Assert.AreEqual(ForestVillage.Earth.Scar, lodge.Above);
        Assert.AreEqual(ForestVillage.Earth.Wall, lodge.Below);
        Assert.AreEqual("back", lodge.uphill, "the woodward's house is cut into the hill behind it");
        var hut = ForestVillage.PadOf(TestGroundVillages.ForestPads, "the burners' hut");
        Assert.AreEqual(ForestVillage.Earth.None, hut.Below, "a hut cut in has no fill");
        Assert.Greater(hut.Cut, 0.5f);
        Assert.Greater(ForestVillage.PadOf(TestGroundVillages.ForestPads, "the hewer's garden").Floor, ForestVillage.PadOf(TestGroundVillages.ForestPads, "the hewer's cottage").Floor + 1.5f, "the terraces stack up the slope");
    }

    [Test]
    public void NoBuildingStandsInTheBrookOrOnItsBanks()
    {
        foreach (var b in ForestVillage.Buildings)
        {
            foreach (var c in b.print.Corners()) Assert.Greater(Ground.FromBrook(c.x, c.y), ForestGround.BrookHalf + ForestGround.BankRun + 2f, b.name);
            Assert.Greater(ForestVillage.PadOf(TestGroundVillages.ForestPads, b.name).Floor, ForestGround.WaterLevel + 0.7f, b.name);
        }
    }

    static bool Overlap(ForestVillage.PadPrint a, ForestVillage.PadPrint b)
    {
        var axes = new[] { a.Front, a.Side, b.Front, b.Side };
        var ca = a.Corners();
        var cb = b.Corners();
        foreach (var axis in axes)
        {
            float a0 = ca.Min(p => Vector2.Dot(p, axis)), a1 = ca.Max(p => Vector2.Dot(p, axis));
            float b0 = cb.Min(p => Vector2.Dot(p, axis)), b1 = cb.Max(p => Vector2.Dot(p, axis));
            if (a1 <= b0 || b1 <= a0) return false;
        }
        return true;
    }

    [Test]
    public void NoBuildingStandsOnAnotherOrOnALane()
    {
        var all = ForestVillage.Buildings;
        for (int i = 0; i < all.Length; i++)
        {
            for (int j = i + 1; j < all.Length; j++) Assert.IsFalse(Overlap(all[i].print, all[j].print), $"{all[i].name} on {all[j].name}");
            foreach (var p in Inside(all[i].print))
                foreach (var l in ForestVillage.Lanes)
                    if (l.kind != ForestVillage.LaneKind.Trodden) Assert.Greater(l.From(p), l.width * 0.5f, $"{all[i].name} on {l.name}");
        }
        foreach (var w in ForestVillage.Works)
            if (w.kind is ForestVillage.WorkKind.LogStack or ForestVillage.WorkKind.Cordwood or ForestVillage.WorkKind.Clamp)
                foreach (var b in all) Assert.IsFalse(Overlap(w.print, b.print), $"{w.name} on {b.name}");
    }

    [Test]
    public void EveryHoldersBuildingsStandInItsPlotAndThePlotsLieApartEachEdgeBounded()
    {
        foreach (var b in ForestVillage.Buildings)
        {
            if (b.plot == null) continue;
            var plot = ForestVillage.PlotNamed(b.plot);
            Assert.IsNotNull(plot, b.plot);
            foreach (var c in b.print.Corners()) Assert.IsTrue(plot.Holds(c), $"{b.name} out of {b.plot} at {c}");
        }
        foreach (var p in ForestVillage.Plots)
        {
            Assert.AreEqual(p.edge.Length, p.bounds.Length, p.name);
            Assert.Greater(ForestVillage.Area(p.edge), 120f, p.name);
            Assert.IsTrue(p.bounds.Any(b => b != ForestVillage.Bound.Open), p.name);
            foreach (var q in ForestVillage.Plots)
                if (q != p)
                    foreach (var c in p.edge) Assert.IsFalse(q.Holds(c), $"{p.name} into {q.name}");
        }
        var fronts = ForestVillage.Plots.Where(p => p.holder != "the hamlet" && p.holder != "the woodward").Select(p => p.bounds[0]).Distinct().Count();
        Assert.GreaterOrEqual(fronts, 3, "the tofts' fronts are not all of one kind");
    }

    [Test]
    public void TheTrackLeavesThroughTheTreesAndEveryLaneIsWalkable()
    {
        var track = ForestVillage.Lanes.First(l => l.kind == ForestVillage.LaneKind.Track);
        float wooded = 0f;
        for (int k = 1; k < track.line.Length; k++)
        {
            var a = track.line[k - 1];
            var b = track.line[k];
            float len = Vector2.Distance(a, b);
            var side = new Vector2(-(b - a).y, (b - a).x).normalized;
            for (float s = 0f; s < len; s += 1f)
            {
                var p = Vector2.Lerp(a, b, s / len);
                var south = p - side * 7f;
                if (Ground.Wooded(south.x, south.y) > 0.6f || Ground.Wooded((p + side * 7f).x, (p + side * 7f).y) > 0.6f) wooded += 1f;
            }
        }
        Assert.Greater(wooded, 25f, "metres of the track with wood beside it");
        foreach (var l in ForestVillage.Lanes)
        {
            float most = l.kind switch { ForestVillage.LaneKind.Track => 0.08f, ForestVillage.LaneKind.Ride => 0.25f, _ => 0.12f };
            for (int k = 1; k < l.line.Length; k++)
            {
                var a = l.line[k - 1];
                var b = l.line[k];
                float len = Vector2.Distance(a, b);
                for (float s = 0f; s + 2f <= len; s += 1f)
                {
                    var p = Vector2.Lerp(a, b, s / len);
                    var q = Vector2.Lerp(a, b, (s + 2f) / len);
                    if (Mathf.Min(Ground.FromBrook(p.x, p.y), Ground.FromBrook(q.x, q.y)) < ForestGround.BrookHalf + ForestGround.BankRun + 2f) continue;
                    Assert.LessOrEqual(Mathf.Abs(Ground.Height(q.x, q.y) - Ground.Height(p.x, p.y)) / 2f, most, $"{l.name} at {p}");
                }
            }
        }
    }

    [Test]
    public void TheBrookIsCrossedOnlyByTheFootbridgeOrTheFord()
    {
        var crossings = ForestVillage.Works.Where(w => w.kind is ForestVillage.WorkKind.Bridge or ForestVillage.WorkKind.Ford).ToArray();
        foreach (var l in ForestVillage.Lanes)
            for (int k = 1; k < l.line.Length; k++)
                for (float t = 0f; t <= 1f; t += 0.02f)
                {
                    var p = Vector2.Lerp(l.line[k - 1], l.line[k], t);
                    if (Ground.Height(p.x, p.y) < ForestGround.WaterLevel) Assert.IsTrue(crossings.Any(c => c.print.Holds(p, 1f)), $"{l.name} wades at {p}");
                }
    }

    [Test]
    public void ThePoorLiveByTheWorksAndTheWoodwardApart()
    {
        float Nearest(Vector2 p, params ForestVillage.WorkKind[] kinds) => ForestVillage.Works.Where(w => kinds.Contains(w.kind)).Min(w => Vector2.Distance(w.print.at, p));
        var lodge = ForestVillage.Buildings.First(b => b.use == ForestVillage.Use.Lodge);
        float lodgeToWorks = Nearest(lodge.print.at, ForestVillage.WorkKind.Sawpit, ForestVillage.WorkKind.LogStack, ForestVillage.WorkKind.Clamp);
        foreach (var b in ForestVillage.Buildings.Where(b => b.use is ForestVillage.Use.Hovel or ForestVillage.Use.BurnersHut))
            Assert.Less(Nearest(b.print.at, ForestVillage.WorkKind.Sawpit, ForestVillage.WorkKind.LogStack, ForestVillage.WorkKind.Clamp), lodgeToWorks * 0.5f, b.name);
        foreach (var b in ForestVillage.Buildings.Where(b => b.use is ForestVillage.Use.Cottage or ForestVillage.Use.Hovel or ForestVillage.Use.BurnersHut))
            Assert.Greater(Vector2.Distance(b.print.at, lodge.print.at), 35f, b.name);
        Assert.Greater(lodge.print.wide * lodge.print.deep, ForestVillage.Buildings.Where(b => b.use == ForestVillage.Use.Cottage).Max(b => b.print.wide * b.print.deep), "the woodward's house is the largest");
    }

    [Test]
    public void TheClampBurnsClearOfEveryThatchAndHasWater()
    {
        var clamp = ForestVillage.Works.First(w => w.kind == ForestVillage.WorkKind.Clamp);
        foreach (var b in ForestVillage.Buildings.Where(b => b.cover == ForestVillage.Cover.Thatch))
            Assert.Greater(Vector2.Distance(b.print.at, clamp.print.at), 20f, b.name);
        Assert.IsTrue(ForestVillage.Lanes.Any(l => l.From(clamp.print.at) < 8f && l.line.Any(p => Ground.FromBrook(p.x, p.y) < ForestGround.BrookHalf + ForestGround.BankRun + 1f)), "a path from the clamp to the brook");
    }

    [Test]
    public void TheStumpFieldIsFullOfStumpsAndNoneStandsOnALaneOrAPad()
    {
        int inField = ForestVillage.Stumps.Count(s => ForestVillage.Inside(ForestVillage.FieldEdge, s.at));
        Assert.GreaterOrEqual(inField, 50, "stumps in the field");
        Assert.Greater(inField / ForestVillage.Area(ForestVillage.FieldEdge), 0.1f, "a stump every ten square metres or so");
        foreach (var s in ForestVillage.Stumps)
        {
            Assert.IsFalse(ForestVillage.OnLane(s.at, 0.5f), $"stump on a lane at {s.at}");
            Assert.IsFalse(ForestVillage.OnPad(s.at, 0.3f), $"stump on a pad at {s.at}");
        }
    }

    [Test]
    public void EveryThingLeftOutLiesByWhatItServesAndInNoBuilding()
    {
        Assert.GreaterOrEqual(ForestVillage.Things.Length, 40);
        foreach (var t in ForestVillage.Things)
        {
            float near = Mathf.Min(ForestVillage.Buildings.Min(b => Vector2.Distance(b.print.at, t.at)), ForestVillage.Works.Min(w => Vector2.Distance(w.print.at, t.at)));
            Assert.Less(near, 16f, $"{t.kind} at {t.at}");
            foreach (var b in ForestVillage.Buildings)
                if (b.walls != ForestVillage.Walls.Open) Assert.IsFalse(b.print.Holds(t.at), $"{t.kind} in {b.name}");
        }
    }

    [Test]
    public void TheGroundsTreesGiveWayToThePlanAndStandInTheWood()
    {
        foreach (var b in ForestVillage.Buildings)
            foreach (var c in b.print.Corners(1f)) Assert.IsTrue(ForestVillage.Clears(c.x, c.y), b.name);
        foreach (var l in ForestVillage.Lanes)
            foreach (var p in l.line) Assert.IsTrue(ForestVillage.Clears(p.x, p.y), l.name);
        Assert.IsFalse(ForestVillage.Clears(300f, 120f), "the wood beyond the hamlet stands");
    }

    [Test]
    public void ThePlanIsTheSameEveryTime()
    {
        foreach (var pad in TestGroundVillages.ForestPads)
        {
            var again = ForestVillage.Seated(SettlementGrounds.Forest, pad.name, pad.print);
            Assert.AreEqual(pad.level, again.level, pad.name);
            Assert.AreEqual(pad.lowest, again.lowest, pad.name);
        }
        var names = ForestVillage.Buildings.Select(b => b.name).Concat(ForestVillage.Works.Select(w => w.name)).ToList();
        Assert.AreEqual(names.Count, names.Distinct().Count(), "every name once");
    }
}
