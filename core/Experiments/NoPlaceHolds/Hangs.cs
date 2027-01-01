// Every island of a world that has brooks, raised as far as its ground and its rock, and asked where a brook's bank hangs over cut rock and where its water runs on nothing (brief 694): a line an island, its print, and its seconds.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Hangs
{
    public static void Ask(int world, int part, int parts, string[] only)
    {
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world)).Select(p => p.key).OrderBy(k => k).ToList();
        for (int k = part; k < all.Count; k += parts)
        {
            if (only.Length > 0 && !only.Contains(all[k].ToString())) continue;
            try { One(world, all[k]); }
            catch (Exception e) { Console.WriteLine($"{world}/{all[k]} FAILED {e}"); }
        }
    }

    public static void ByRivers(int world, int part, int parts, string[] only)
    {
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world)).Select(p => p.key).OrderBy(k => k).ToList();
        for (int k = part; k < all.Count; k += parts)
        {
            if (only.Length > 0 && !only.Contains(all[k].ToString())) continue;
            var plan = HeldAsked.Plan(world, all[k].ToString());
            if (RiverGround.In(plan.made) is not { } river) continue;
            double began = Program.Spent();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var island = new RaisedIsland(plan, world);
            RaisingStep.ByMake.First(s => s is GroundStep).Make(island);
            var (took, spent) = (watch.Elapsed.TotalSeconds, Program.Spent() - began);
            var sheets = new HangingBanks(island).sheets.Where(s => river.land.Reached(new Vector2(s.at.x, s.at.z))).ToList();
            var dry = sheets.Where(s => !river.land.WaterNear(new Vector2(s.at.x, s.at.z), 0f, RiversKeep)).ToList();
            ulong print = Print(Print(14695981039346656037UL, island.heights), island.fine == null ? new float[0] : island.fine.verts.SelectMany(v => new[] { v.x, v.y, v.z }));
            Console.WriteLine($"{world}/{all[k]} rock {(island.Of<BrokenCliffsStep.Made>().rock == null ? 0 : 1)} sheets {sheets.Count} squares {sheets.Sum(s => s.squares)} most {sheets.Select(s => s.most).DefaultIfEmpty(0f).Max():0.0} off the water {dry.Count} most {dry.Select(s => s.most).DefaultIfEmpty(0f).Max():0.0} print {print:x16} took {took:0.00} spent {spent:0.0}");
            foreach (var s in sheets.Take(4)) Console.WriteLine($"    sheet {s.squares} squares {s.most:0.0} m over at ({s.at.x:0.0}, {s.at.y:0.0}, {s.at.z:0.0}){(dry.Contains(s) ? "" : ", by the water")}{((river.before as IWorkedLand)?.StreetWithin(new Vector2(s.at.x, s.at.z), 5f) == true ? ", by a floor or a street" : "")}");
            Console.Out.Flush();
        }
    }

    const float RiversKeep = 3.5f;

    public static ulong Print(ulong so, IEnumerable<float> of)
    {
        foreach (float v in of) so = (so ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211UL;
        return so;
    }

    static string Lies(BrookLand land, IBrokenRock rock)
    {
        int over = 0, changed = 0;
        var buried = new int[5];
        var hangs = new int[5];
        var edges = new float[] { 0.05f, 0.15f, 0.4f, 1f, 3f };
        foreach (var s in land.brooks.SelectMany(b => b.steps))
        {
            if (!rock.InHole(s.at.x, s.at.y)) continue;
            over++;
            if (rock.Changed(s.at.x, s.at.y)) changed++;
            var side = new Vector2(-s.way.y, s.way.x) * (s.half * 0.6f);
            float a = rock.TopAt(s.at.x, s.at.y), b = rock.TopAt(s.at.x + side.x, s.at.y + side.y), c = rock.TopAt(s.at.x - side.x, s.at.y - side.y);
            float high = Mathf.Max(a, Mathf.Max(b, c)) - s.level, low = s.level - s.deep - Mathf.Min(a, Mathf.Min(b, c));
            for (int e = 0; e < 5; e++) (buried[e], hangs[e]) = (buried[e] + (high > edges[e] ? 1 : 0), hangs[e] + (low > edges[e] ? 1 : 0));
        }
        return $"stations over holes {over}, on changed rock {changed}, rock over the water by .05 .15 .4 1 3: {string.Join(" ", buried)}; bed over the rock: {string.Join(" ", hangs)}";
    }

    static void One(int world, int key)
    {
        var plan = HeldAsked.Plan(world, key.ToString());
        if (plan.made is not BrookGround { land: { brooks: { Count: > 0 } } }) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var island = new RaisedIsland(plan, world);
        RaisingStep.ByMake.First(s => s is GroundStep).Make(island);
        double took = watch.Elapsed.TotalSeconds;
        var land = island.Of<BrookRaisingStep.Made>().land ?? ((BrookGround)plan.made).land;
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var found = new HangingBanks(island);
        var air = HangingBanks.WaterInTheAir(land, rock, 0.3f);
        ulong print = Print(Print(14695981039346656037UL, island.heights), land.brooks.SelectMany(b => b.steps).SelectMany(s => new[] { s.at.x, s.at.y, s.level, s.half, s.deep, s.drop }));
        if (island.fine != null) print = Print(print, island.fine.verts.SelectMany(v => new[] { v.x, v.y, v.z }));
        var by = found.sheets.Where(s => s.byABrook).ToList();
        Console.WriteLine($"{world}/{key} {HomesLand.Under(plan.made).shape.recipe.biome.id} brooks {land.brooks.Count} {land.brooks.Sum(b => b.Length):0} m rock {(rock == null ? 0 : 1)} sheets {by.Count} most {by.Select(s => s.most).DefaultIfEmpty(0f).Max():0.0} squares {by.Sum(s => s.squares)} others {found.sheets.Count - by.Count} air {air.Count} {air.Sum(a => (a.to - a.from) * Brook.Every):0.0} m most {air.Select(a => a.most).DefaultIfEmpty(0f).Max():0.0} print {print:x16} took {took:0.00}");
        if (rock != null) Console.WriteLine("    " + Lies(land, rock));
        foreach (var s in found.sheets.Where(s => !s.byABrook).Take(6)) Console.WriteLine($"    other sheet {s.squares} squares {s.most:0.0} m over at ({s.at.x:0.0}, {s.at.y:0.0}, {s.at.z:0.0})");
        for (int b = 0; b < land.brooks.Count; b++)
        {
            var (first, last) = (land.brooks[b].steps[0], land.brooks[b].steps[^1]);
            var falls = land.brooks[b].steps.Where(s => s.drop > 1f).Select(s => $"{s.drop:0.0}@{s.at.x:0.0},{s.at.y:0.0}");
            Console.WriteLine($"    brook {b}: {land.brooks[b].Length:0} m from ({first.at.x:0.0}, {first.level:0.0}, {first.at.y:0.0}) to ({last.at.x:0.0}, {last.level:0.0}, {last.at.y:0.0}), {land.brooks[b].steps.Count(s => land.OnRock(s.at)) * Brook.Every:0.0} m on rock, falls {string.Join(" ", falls)}");
        }
        foreach (var s in by.Take(6)) Console.WriteLine($"    sheet {s.squares} squares {s.most:0.0} m over at ({s.at.x:0.0}, {s.at.y:0.0}, {s.at.z:0.0}){(((BrookGround)plan.made).StreetWithin(new Vector2(s.at.x, s.at.z), 5f) ? ", by a floor or a street" : "")}");
        foreach (var (b, from, to, most) in air.OrderByDescending(a => a.most).Take(6)) Console.WriteLine($"    water {b}:{from * Brook.Every:0.0}-{to * Brook.Every:0.0} m {most:0.0} m over nothing at ({land.brooks[b].steps[from].at.x:0.0}, {land.brooks[b].steps[from].at.y:0.0})");
        Console.Out.Flush();
    }
}
