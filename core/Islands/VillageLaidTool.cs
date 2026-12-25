// The small fjord villages laid by rules on one sheet beside the hand-made one (#1595, #1596): village-laid <folder> [quick] lays them on the fjord test ground and the second inlets of the fjord islands of seeds 1 to 3, writes above.png (the hand-made village, then the four laid) and eyes.png (each at eye height from the water, the landing and among the homes; not when quick), and prints each one's numbers and every kind it leaves out and why.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class VillageLaidTool
{
    const float View = 210f, Step = 0.35f;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "village-laid";
        bool quick = args.Contains("quick");
        Directory.CreateDirectory(folder);
        var hand = TestGroundVillages.Fjord;
        Console.WriteLine($"the hand-made fjord village: {Counts(hand)}");
        var above = new List<Picture> { Above(SettlementGrounds.Fjord, hand, FjordVillage.Settlement(hand), null, new Vector2(480f, 619f)) };
        var grounds = new (string name, Func<ISettlementGround> of)[] { ("the fjord test ground", () => SettlementGrounds.Fjord), ("fjord island 1", () => new FjordInletGround(FjordIsland.For(1))), ("fjord island 2", () => new FjordInletGround(FjordIsland.For(2))), ("fjord island 3", () => new FjordInletGround(FjordIsland.For(3))) };
        var laid = grounds.AsParallel().AsOrdered().Select(s =>
        {
            var g = s.of();
            g.Height(0f, 0f);
            var t = Stopwatch.StartNew();
            var v = VillageMaker.Lay(g);
            return (s.name, g, v, seconds: t.Elapsed.TotalSeconds);
        }).ToList();
        var eyes = new List<Picture[]>();
        foreach (var (name, g, v, seconds) in laid)
        {
            Say(name, g, v, seconds, hand);
            above.Add(Above(g, v.plan, v.Settlement(), v, Middle(v.plan)));
        }
        if (!quick) eyes.AddRange(laid.AsParallel().AsOrdered().Select(l => Eyes(l.g, l.v)));
        SettlementSheet.Rows(above.Take(3).ToArray(), above.Skip(3).ToArray()).Save(Path.Combine(folder, "above.png"));
        if (!quick) SettlementSheet.Rows(eyes.ToArray()).Save(Path.Combine(folder, "eyes.png"));
        return 0;
    }

    static string Counts(FjordVillagePlan plan) =>
        $"{plan.Pads.Count()} pads, cut {plan.Pads.Max(p => p.cut):0.00} m and filled {plan.Pads.Max(p => p.fill):0.00} m at most; "
        + string.Join(", ", plan.buildings.GroupBy(b => b.use).Select(k => $"{k.Count()} {k.Key}").Concat(plan.works.GroupBy(w => w.kind).Select(k => $"{k.Count()} {k.Key}")))
        + $", {plan.plots.Count(p => p.use == FjordUse.HayBarn)} meadows, {plan.clutter.Count} clutter";

    static void Say(string name, ISettlementGround g, LaidVillage v, double seconds, FjordVillagePlan hand)
    {
        Console.WriteLine($"{name}: laid in {seconds:0.0} s, {v.landingsTried} landings tried, laid again {v.remade} times");
        Console.WriteLine($"  landing ({v.landing.at.x:0}, {v.landing.at.y:0}), heart ({v.heart.x:0}, {v.heart.y:0}); {Counts(v.plan)}");
        if (name.Contains("test")) Console.WriteLine($"  the landing is {Vector2.Distance(v.landing.at, FjordSurvey.VillageSlipHead):0} m from the hand-made slipway's head");
        int doors = v.plan.buildings.Count(VillageMaker.Entered);
        var homes = v.Homes.ToList();
        float apart = homes.Max(a => homes.Where(b => b.name != a.name).Min(b => Vector2.Distance(a.pad.centre, b.pad.centre)));
        Console.WriteLine($"  doors reached {doors - v.net.unreached.Count} of {doors}; the steepest way 1 in {1f / v.net.stretches.Max(s => VillageMaker.Steepest(s, g.Height)):0.0}; no home farther than {apart:0.0} m from its nearest; {v.Settlement().gates.Count} gates");
        var worked = Worked(g, v);
        var plan = v.Settlement();
        int through = WaysThroughWalls.Crossings(name, plan.ways.Select(w => w.line).ToList(), WaysThroughWalls.Bounds(plan).Concat(WaysThroughWalls.Retaining(worked))).Count;
        Console.WriteLine($"  ways through a wall {through}; {worked.Works.walls.Count} retaining walls, {worked.Flights.Count} flights of steps");
        foreach (var f in v.faults) Console.WriteLine($"  FAULT {f}");
        foreach (var f in v.remadeFor) Console.WriteLine($"  laid again because {f}");
        foreach (var f in v.leftOut) Console.WriteLine($"  left out: {f}");
        foreach (var b in v.plan.buildings.Where(b => b.use == FjordUse.House)) Console.WriteLine($"  {b.name}: cut {b.pad.cut:0.00} m, filled {b.pad.fill:0.00} m, the ground 1 in {b.pad.size.y / Mathf.Max(0.01f, b.pad.high - b.pad.low):0.0}");
    }

    public static WorkedGround Worked(ISettlementGround g, LaidVillage v)
    {
        var plan = v.Settlement();
        return new WorkedGround(LaidVillage.Key, new DrawnSettlementGround(g, LaidVillage.Key, new FjordTestGround().Palette), _ => plan.Worked(), climbs: () => plan.ways);
    }

    static Vector2 Middle(FjordVillagePlan plan)
    {
        var points = plan.buildings.Select(b => b.pad.centre).Concat(plan.plots.SelectMany(p => p.edge)).ToList();
        return (points.Aggregate(Vector2.Min) + points.Aggregate(Vector2.Max)) * 0.5f;
    }

    static Color Of(FjordUse use) => use switch
    {
        FjordUse.Cottage => new Color(0.85f, 0.35f, 0.25f),
        FjordUse.House => new Color(0.95f, 0.85f, 0.3f),
        FjordUse.BoatShed => new Color(0.35f, 0.55f, 0.95f),
        FjordUse.FishStore => new Color(0.25f, 0.85f, 0.9f),
        FjordUse.Smokehouse => new Color(0.35f, 0.18f, 0.12f),
        FjordUse.Byre or FjordUse.HayBarn => new Color(0.6f, 0.45f, 0.75f),
        _ => new Color(0.9f, 0.6f, 0.2f),
    };

    static Color Of(FjordWorkKind kind) => kind switch
    {
        FjordWorkKind.Slipway or FjordWorkKind.Landing => new Color(0.4f, 0.27f, 0.16f),
        FjordWorkKind.FishRack => new Color(0.97f, 0.97f, 0.97f),
        FjordWorkKind.NetRack => new Color(0.12f, 0.12f, 0.12f),
        FjordWorkKind.HayRack => new Color(0.85f, 0.8f, 0.3f),
        FjordWorkKind.Midden => new Color(0.45f, 0.2f, 0.35f),
        _ => new Color(0.6f, 0.55f, 0.45f),
    };

    static Color Of(VillageBound kind) => kind switch
    {
        VillageBound.DryStone => new Color(0.85f, 0.85f, 0.82f),
        VillageBound.Wattle => new Color(0.5f, 0.35f, 0.18f),
        _ => new Color(0.95f, 0.9f, 0.75f),
    };

    static Color Of(VillageCover kind) => kind switch
    {
        VillageCover.Cliff => new Color(0.1f, 0.1f, 0.12f),
        VillageCover.Scree => new Color(0.85f, 0.85f, 0.82f),
        VillageCover.Bog => new Color(0.3f, 0.55f, 0.65f),
        _ => new Color(0.08f, 0.3f, 0.1f),
    };

    static Picture Above(ISettlementGround g, FjordVillagePlan plan, SettlementPlan settled, LaidVillage laid, Vector2 middle)
    {
        var half = Vector2.one * (View * 0.5f);
        var s = new SettlementSheet(middle - half, middle + half, Step, g.Height, (x, z) => Mathf.Max(g.Height(x, z) < g.Water ? g.Water : float.NegativeInfinity, g.WaterAt(x, z)), (x, z) => SettlementSheet.Tint(g.Look(x, z)));
        if (laid != null) foreach (var (at, kind) in laid.cover) s.Dot(at, 0.6f, Of(kind), 0.8f);
        foreach (var p in plan.plots) s.Fill(p.edge, p.use == FjordUse.HayBarn ? new Color(0.62f, 0.78f, 0.35f) : new Color(0.75f, 0.65f, 0.45f), 0.3f);
        foreach (var y in plan.yards) s.Fill(y.edge, y.surface == FjordSurface.Shingle ? new Color(0.7f, 0.7f, 0.68f) : new Color(0.55f, 0.42f, 0.3f), 0.5f);
        foreach (var (line, h) in settled.ways) s.Line(line, h * 2f, new Color(0.86f, 0.73f, 0.5f), 0.95f);
        foreach (var w in plan.works) s.Line(new[] { w.from, w.to }, Mathf.Max(w.width, 0.8f), Of(w.kind));
        foreach (var pad in plan.Pads)
        {
            var big = new FjordPad(pad.centre, pad.size + Vector2.one, pad.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
            s.Fill(big.Corners, pad.Scarred || pad.Walled ? new Color(1f, 0.2f, 0.6f) : new Color(0.9f, 0.9f, 0.9f), 0.9f);
        }
        foreach (var b in plan.buildings)
        {
            s.Fill(b.pad.Corners, Of(b.use), 1f);
            s.Dot(b.door, 0.6f, Color.white);
        }
        foreach (var (line, kind) in settled.bounds) s.Line(line, 0.6f, Of(kind));
        foreach (var c in plan.clutter) s.Dot(c.at, 0.5f, new Color(0.2f, 0.12f, 0.08f));
        foreach (var (at, _, _, _) in settled.gates) s.Ring(at, 1.3f, 0.5f, new Color(1f, 0.95f, 0.2f));
        if (laid != null) s.Ring(laid.landing.at, 4f, 0.8f, new Color(1f, 0.1f, 0.1f));
        return s.pic;
    }

    static Picture[] Eyes(ISettlementGround g, LaidVillage v)
    {
        var worked = Worked(g, v);
        var plan = v.Settlement();
        var worn = new WornLines(plan.ways);
        var works = worked.Works;
        var steps = WorkedGround.FlightStones(works, worked.Height, worked.Flights).Concat(WorkedGround.WallStones(works, worked.Height, worked.Flights)).ToList();
        var built = QuarterPieces.Village(plan, worked.Height, LaidVillage.Key);
        Color Tint(float x, float z) => Color.Lerp(SettlementSheet.Tint(g.Look(x, z)), new Color(0.52f, 0.4f, 0.27f), worn.Worn(x, z));
        float Water(float x, float z) => g.Height(x, z) < g.Water ? g.Water : g.WaterAt(x, z);
        Picture Eye(Vector2 from, float up, Vector2 at, float lift) =>
            SettlementSheet.Eye(new Vector3(from.x, Mathf.Max(worked.Height(from.x, from.y), g.Water) + up, from.y), new Vector3(at.x, worked.Height(at.x, at.y) + lift, at.y), 720, 400, worked.Height, Water, Tint, built, steps, 220f);
        var homes = v.Homes.Select(b => b.pad.centre).ToList();
        var middle = homes.Aggregate((a, b) => a + b) / homes.Count;
        var busy = v.net.stretches.Where(s => s.carried >= 3 && s.Length > 6f).OrderBy(s => Vector2.Distance(s.line[0], middle)).First();
        var better = v.plan.buildings.Where(b => b.use == FjordUse.House).OrderByDescending(b => b.pad.cut).Select(b => (FjordBuilding?)b).FirstOrDefault();
        var hill = better == null ? (from: v.heart, at: middle) : (from: better.Value.pad.centre + better.Value.pad.downhill * 24f, at: better.Value.pad.centre);
        return new[]
        {
            Eye(v.landing.at + v.landing.seaward * 45f, 2.2f, middle, 3f),
            Eye(busy.line[^1] + (busy.line[^1] - busy.line[0]).normalized * 2f, 1.7f, busy.line[0], 1.5f),
            Eye(hill.from, 1.7f, hill.at, 2f),
        };
    }
}
