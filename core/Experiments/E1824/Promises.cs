using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The castle town's table for its sheet (#1824): what it holds and what of it is reached on foot from the quay, asked as its tests ask.
static class Promises
{
    public static void Write(CastleTown town, CastleWalk walk, string folder)
    {
        var plan = town.plan;
        var rows = new List<string[]>();
        void Row(string name, string found) => rows.Add(new[] { name, found });
        void Count(string name, IEnumerable<bool> of)
        {
            var all = of.ToList();
            Row(name, $"{all.Count(b => b)} of {all.Count}");
        }
        float first = plan.recipe.castle.ground + CastleHouse.Base;
        Row("buildings; homes in them", $"{plan.plots.Count}; {plan.Homes}");
        Row("houses with an alley through them", $"{plan.plots.Count(p => p.passage != null)}");
        Row("streets and tracks; alleys", $"{plan.ways.Count(w => !w.alley)}, {plan.ways.Where(w => !w.alley).Sum(w => w.line.Length):F0} m; {plan.ways.Count(w => w.alley)}, {plan.ways.Where(w => w.alley).Sum(w => w.line.Length):F0} m");
        Row("the town's wall; the castle's wall", $"{plan.townWall.Length:F0} m; {plan.holdWall.Length:F0} m");
        Count("gates passed on foot from the quay", plan.gates.Select(g => walk.Reached(g.at - g.outward * 6f, plan.ground.High(g.at - g.outward * 6f)) && walk.Reached(g.at + g.outward * (g.spans + 6f), plan.ground.High(g.at + g.outward * (g.spans + 6f)))));
        Count("wall towers reached by the wall's own stairs", Enumerable.Range(0, plan.townWall.points.Length).Select(k => walk.Reached(plan.townWall.points[k], CastleWalls.WalkHigh(plan, false, k), 1.6f)).Concat(Enumerable.Range(0, plan.holdWall.points.Length).Where(k => k != plan.recipe.castle.gate).Select(k => walk.Reached(plan.holdWall.points[k], CastleWalls.WalkHigh(plan, true, k), 1.6f))));
        Count("the castle's halls, rooms and towers reached, four floors", from storey in Enumerable.Range(0, CastleHouse.Storeys) from q in Enumerable.Range(0, 4) from p in new[] { new Vector2(26f, 2f), new Vector2(12f, 16.5f), new Vector2(29f, 11.5f), new Vector2(11f, 27f), new Vector2(41f, 41f) } where p.y < 3f || CastleHouse.UseOf(storey, q) != CastleUse.Shut select walk.Reached(plan.middle + (q switch { 0 => p, 1 => new Vector2(p.y, -p.x), 2 => -p, _ => new Vector2(-p.y, p.x) }), first + storey * CastleHouse.Storey, 1.3f));
        Count("stables, archers' line, butts and gardens reached", new[] { CastleWard.StableYard, CastleWard.RangeLine, CastleWard.GardenNorth, CastleWard.GardenSouth }.Concat(CastleWard.Butts.Select((b, k) => CastleWard.RangeLine + new Vector2(1.6f - b, 13f - k * 13f))).Select(p => walk.Reached(p, plan.recipe.castle.ground, 2f)));
        var weight = new CastleWeight(town.Faces, town.plan.rooms);
        int most = plan.ways.Max(w => Enumerable.Range(0, (int)(w.line.Length / 6f)).Max(k => weight.From(new Vector3(w.line.At(k * 6f).x, plan.ground.High(w.line.At(k * 6f)) + 1.65f, w.line.At(k * 6f).y))));
        Row("thousand triangles at the dearest place, all the way round", $"{most / 1000}, ground and pines left out");
        Row("thousand triangles from 5 km", $"{weight.From(new Vector3(-5400f, 4f, 0f)) / 1000}");
        File.WriteAllText(Path.Combine(folder, "table.json"), JsonSerializer.Serialize(rows));
        PlanTold.Write(plan, folder);
        foreach (var r in rows) Console.WriteLine($"{r[0]}: {r[1]}");
    }
}
