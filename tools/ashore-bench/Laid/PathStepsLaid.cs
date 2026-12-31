// The steps in an island's paths (704, -steps-of-what-lies) for the ashore bench: written for bench.mjs as they are made for the game, near an eye in their near form and else in the one for afar; and `ashorelaid.dll path-steps <seed> home|<key> ... [--plants]`: every flight there, of what, how long and high, its triangles in both forms, what it adds to the ground's fine skin and to the making, and an eye before each to draw it from, with the steps or without.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PathStepsLaid
{
    public static int Written(string folder, RaisedIsland island, List<Vector3> eyes, List<float> corners, List<int> tris)
    {
        var pieces = island.Of<PathStepsStep.Made>().pieces;
        if (pieces == null) return 0;
        int Level(PathStepsStep.Piece p) => eyes.Min(e => p.square.At(p.square.Away(e), 0));
        foreach (var p in pieces)
        {
            var form = p.earth[Level(p)];
            int from = corners.Count / 22;
            for (int k = 0; k < form.verts.Length; k++) Scene.Corner(corners, form.verts[k], form.normals[k], form.colors[k], form.looks != null ? form.looks[k] : Vector4.zero, form.overs != null ? form.overs[k] : Vector4.zero, Vector4.zero);
            foreach (int t in form.tris) tris.Add(from + t);
        }
        var (v, own) = (new List<float>(), new List<int>());
        foreach (var form in pieces.Select(p => p.things[Level(p)]))
        {
            int from = v.Count / 16;
            for (int k = 0; k < form.verts.Length; k++)
            {
                Vector3 a = form.verts[k], n = form.normals[k];
                Vector4 c = form.tints[k], d = form.tells[k];
                v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.x, c.y, c.z, c.w, d.x, d.y, d.z, d.w, form.grains[k].x, form.grains[k].y });
            }
            own.AddRange(form.tris.Select(t => t + from));
        }
        Bytes.Write(Path.Combine(folder, "path-steps.bin"), v);
        Bytes.Write(Path.Combine(folder, "path-steps-tris.bin"), own);
        Console.WriteLine($"path steps: {pieces.Count} flights, {own.Count / 3} triangles of stone and wood");
        return own.Count;
    }

    static RaisedIsland Raised(int seed, string place, bool plants, out double seconds)
    {
        IslandPlan plan;
        IslandPlantsSwitch.On = plants;
        if (place == "home") plan = HomeScene.PlanOf(seed, plants);
        else if (place == "forest") plan = IslandPlan.Forest(seed);
        else
        {
            MadeIslands.Stop();
            var source = MadeIslands.Use();
            source.Only = int.Parse(place);
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == source.Only);
            var into = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, into);
            plan = into[0];
        }
        plan.WornPaths();
        var island = new RaisedIsland(plan, seed);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        foreach (var step in RaisingStep.ByMake.Where(s => s is GroundStep or PathStepsStep)) step.Make(island);
        seconds = clock.Elapsed.TotalSeconds;
        return island;
    }

    public static int Said(int seed, string[] places)
    {
        bool plants = Environment.GetCommandLineArgs().Contains("--plants");
        foreach (string place in places)
        {
            StepsLook.Shown = false;
            Raised(seed, place, plants, out _);
            int before = Raised(seed, place, plants, out double without).Of<GroundStep.Made>().skin?.tris.Length / 3 ?? 0;
            StepsLook.Shown = true;
            var island = Raised(seed, place, plants, out double with);
            var g = island.Of<PathStepsStep.Made>();
            var paths = island.plan.WornPaths().Where(p => !p.Area).ToList();
            float whole = paths.Sum(p => Enumerable.Range(1, p.line.Count - 1).Sum(i => (p.line[i] - p.line[i - 1]).magnitude));
            int Tris(Func<PathStepsStep.Piece, PathStepsStep.Form> of) => g.pieces?.Sum(p => of(p).tris.Length / 3) ?? 0;
            Console.WriteLine($"{seed} {place} {StepsPaint.BiomeOf(island.plan)}: {paths.Count} paths, {whole:0} m; {g.flights.Count} flights, {g.flights.Sum(f => f.laid.steps.Count)} steps, {g.flights.Sum(f => f.of.to - f.of.from):0} m, {string.Join(", ", g.flights.GroupBy(f => f.stuff).Select(k => $"{k.Count()} {k.Key}"))}");
            Console.WriteLine($"  triangles: near earth {Tris(p => p.earth[0])}, things {Tris(p => p.things[0])}; afar {Tris(p => p.earth[1])}, {Tris(p => p.things[1])}; fine skin {before} to {island.Of<GroundStep.Made>().skin?.tris.Length / 3 ?? 0}; ground made in {without:0.00} s, with steps {with:0.00} s");
            foreach (var f in g.flights.OrderByDescending(f => f.of.climbs).Take(12))
            {
                var laid = f.laid;
                float foot = f.of.up > 0 ? 0f : laid.length, way = f.of.up > 0 ? 1f : -1f;
                Vector2 low = laid.Point(foot) - laid.Ahead(foot) * way * 2.2f, high = laid.Point(laid.length * 0.5f + way * laid.length * 0.1f);
                Console.WriteLine($"  {f.stuff} {laid.steps.Count} steps, {f.of.to - f.of.from:0.0} m long, {f.of.climbs:0.0} m up, {f.place.fromBeach:0} m from the beach, rock {f.place.bareRock:0.00} ledges {f.place.ledges:0.00}: @{low.x:0.0}:{laid.ground(low) + 1.65f:0.0}:{low.y:0.0}>{high.x:0.0}:{laid.ground(high) + 0.2f:0.0}:{high.y:0.0}");
            }
        }
        return 0;
    }
}
