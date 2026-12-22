// The village maker experiment's entry (#1120): e1120 <folder> lays the hand-placed fjord village and the rule-made one on the fjord test ground and the rule-made one on three made fjord islands' second inlets, prints each plan's numbers and draws compare.png and islands.png into the folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1120Program
{
    public const float View = 210f, Step = 0.5f;

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1120";
        Directory.CreateDirectory(folder);
        var hand = FjordVillage.Make(SettlementGrounds.Fjord);
        float handCut = hand.Pads.Max(p => p.cut), handFill = hand.Pads.Max(p => p.fill);
        var test = MakerGround.TestFjord();
        Console.WriteLine($"the hand-placed fjord village: {Describe(test, hand, handCut, handFill)}");
        Doors(hand, null);
        var (handDoors, handReached, missed) = VillageMaker.Reached(hand, FjordIsland.VillageSlipHead);
        Console.WriteLine($"  doors (not sheds, stores or privies) a walker reaches from the slipway's head by the maker's own walk rule: {handReached} of {handDoors} (not {missed})");
        foreach (var h in hand.buildings) Console.WriteLine($"    {h.name,-20} {h.use,-9} at {h.pad.centre.x:0},{h.pad.centre.y:0} {h.pad.size.x:0.0}x{h.pad.size.y:0.0} floor {h.pad.floor:0.0} cut {h.pad.cut:0.00} fill {h.pad.fill:0.00}");
        var made = VillageMaker.Make(test.ground);
        Report(test, made, handCut, handFill);
        var handMiddle = new Vector2(480f, 619f);
        var a = Panel(test, hand, null, handMiddle, null);
        var b = Panel(test, made.plan, made, handMiddle, made.landing);
        PlanPicture.Beside(a, b).Save(Path.Combine(folder, "compare.png"));
        var panels = new List<E1120Picture>();
        var wides = new List<E1120Picture>();
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var ground = MakerGround.Island(seed);
            var m = VillageMaker.Make(ground.ground);
                Report(ground, m, handCut, handFill);
            panels.Add(Panel(ground, m.plan, m, Middle(m), m.landing));
            var wide = new PlanPicture(ground, ground.ground.Bounds.min, ground.ground.Bounds.max, 2f);
            wide.Plan(m.plan);
            wide.Mark(m.landing, new Color(1f, 0.1f, 0.1f));
            wides.Add(wide.pic);
        }
        PlanPicture.Beside(panels.ToArray()).Save(Path.Combine(folder, "islands.png"));
        PlanPicture.Beside(wides.ToArray()).Save(Path.Combine(folder, "islands-wide.png"));
        return 0;
    }

    static Vector2 Middle(MadeVillage m)
    {
        var points = m.plan.buildings.Select(b => b.pad.centre).Concat(m.plan.plots.SelectMany(p => p.edge)).ToList();
        var lo = new Vector2(points.Min(p => p.x), points.Min(p => p.y));
        var hi = new Vector2(points.Max(p => p.x), points.Max(p => p.y));
        return (lo + hi) * 0.5f;
    }

    static E1120Picture Panel(MakerGround ground, FjordVillagePlan plan, MadeVillage made, Vector2 middle, Vector2? landing)
    {
        var half = new Vector2(View, View) * 0.5f;
        var p = new PlanPicture(ground, middle - half, middle + half, Step);
        if (made != null) p.Cover(made.cover);
        p.Plan(plan);
        p.Gates(FjordVillage.Settlement(plan));
        if (landing.HasValue) p.Mark(landing.Value, new Color(1f, 0.1f, 0.1f));
        return p.pic;
    }

    static string Describe(MakerGround ground, FjordVillagePlan plan, float handCut, float handFill)
    {
        var settlement = FjordVillage.Settlement(plan);
        var works = new GroundWorks((x, z) => ground.ground.Height(x, z), (x, z) => GroundWorks.EarthStands, settlement.Worked());
        float wall = works.walls.Count == 0 ? 0f : works.walls.Max(w => w.Highest);
        int lived = plan.buildings.Count(b => b.use is FjordUse.Cottage or FjordUse.House);
        float cut = plan.Pads.Max(p => p.cut), fill = plan.Pads.Max(p => p.fill);
        int deeper = plan.Pads.Count(p => p.cut > handCut + 0.005f || p.fill > handFill + 0.005f);
        int scarred = plan.Pads.Count(p => p.Scarred || p.Walled);
        float steepest = plan.lanes.Count == 0 ? 0f : plan.lanes.Max(l => VillageMaker.Steepest(ground.ground, l, VillageMaker.StepOut));
        return $"{plan.buildings.Count} buildings ({lived} lived in), {plan.Pads.Count()} pads ({scarred} cut or filled past {FjordVillage.EarthworkFrom} m), deepest cut {cut:0.00} m, deepest fill {fill:0.00} m, pads deeper than the hand village's deepest {deeper}, retaining walls {works.walls.Count} (highest {wall:0.00} m), {plan.lanes.Count} ways (steepest 1 in {1f / Mathf.Max(steepest, 1e-4f):0.0}), {plan.plots.Count} plots ({plan.plots.Count(p => p.use == FjordUse.HayBarn)} meadows), {settlement.gates.Count} gates";
    }

    static void Doors(FjordVillagePlan plan, MadeVillage made)
    {
        int doors = 0, onAWay = 0;
        foreach (var b in plan.buildings)
        {
            if (b.use == FjordUse.BoatShed) continue;
            doors++;
            if (FjordVillage.DoorReach(plan, b.door) <= FjordVillage.WornFrom) onAWay++;
        }
        Console.WriteLine($"  doors on a way or yard: {onAWay} of {doors}");
    }

    static void Report(MakerGround ground, MadeVillage m, float handCut, float handFill)
    {
        Console.WriteLine($"{ground.name}: landing at ({m.landing.x:0}, {m.landing.y:0}) facing ({m.seaward.x:0.00}, {m.seaward.y:0.00}), landing {m.landingsTried} tried, plans remade before one passed {m.remade}");
        Console.WriteLine($"  {Describe(ground, m.plan, handCut, handFill)}");
        Console.WriteLine($"  doors reached from the landing: {m.doorsReached} of {m.doors}");
        Doors(m.plan, m);
        var kinds = m.cover.GroupBy(c => c.kind).Select(g => $"{g.Key} {g.Count() * WalkField.Cell * WalkField.Cell:0} m2");
        Console.WriteLine($"  unreachable ground near the village given cover: {string.Join(", ", kinds)}");
        foreach (var f in m.faults) Console.WriteLine($"  fault left: {f}");
        foreach (var t in m.tries) Console.WriteLine($"  tried {t}");
        foreach (var w in m.why) Console.WriteLine($"  remade because {w}");
        foreach (var b in m.plan.buildings) Console.WriteLine($"    {b.name,-20} {b.use,-9} at {b.pad.centre.x:0},{b.pad.centre.y:0} {b.pad.size.x:0.0}x{b.pad.size.y:0.0} floor {b.pad.floor:0.0} cut {b.pad.cut:0.00} fill {b.pad.fill:0.00} walk {m.walk.ReachAt(VillageMaker.DoorStep(b.door, b.pad.centre)):0}");
    }
}
