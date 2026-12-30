// What stands round the castle town and what it asks of the card (602): its island raised by the game's own steps, and from a place of CastleCounted's every plant in the picture at the level its square's distance shows, its ground at the fineness it is drawn in: triangles handed over, how many are smaller than two pixels, dots paid for and dots shown. `castle-around bay,market [the game's switches]`.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public static class CastleAround
{
    static RaisedIsland Raised(int seed, out CastlePlan plan)
    {
        IslandPlantsSwitch.On = CutLeaves.On = true;
        PlanFacesFilled.Fill();
        BrokenCliffsStep.Folder = System.IO.Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        var world = IslandWorld.Current;
        var town = new CastleHanded(world, () => new CastlePlan(CastleRecipe.Kept("castle")));
        town.HandIn();
        var isle = town.Of(seed);
        plan = isle.Plan;
        var into = new List<IslandPlan>();
        MadeIslands.Use(true);
        (world.FocusSeed, world.Focus) = (seed, isle.centre);
        do
        {
            Thread.Sleep(50);
            into.Clear();
            IslandPlan.Near(seed, isle.centre, 1500f, into);
        } while (!into.Any(p => isle.Grounded(p.made) && !p.outline && !p.coarse));
        var island = new RaisedIsland(into.First(p => isle.Grounded(p.made)), seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    public static int Said(string asked)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var island = Raised(1, out var plan);
        Stands.Sheet = IslandLeaves.Of(CastleIsleLand.BiomeId);
        var stands = Stands.Today(island);
        Console.WriteLine($"raised in {clock.Elapsed.TotalSeconds:0} s: {stands.Sum(s => s.places.Count)} plants");
        foreach (var stand in stands.OrderByDescending(s => s.places.Count).Take(12)) Console.WriteLine($"  {stand.name}: {stand.places.Count}, {stand.by}, triangles {string.Join(", ", stand.levels.Select(l => $"{l.shape.Tris} to {l.to:0} m"))}");
        foreach (string place in asked.Split(','))
        {
            var (name, eye, yaw, pitch) = CastleCounted.Place(place, plan);
            At(name, eye, eye + Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward * 100f, island, stands);
        }
        return 0;
    }

    static void At(string name, Vector3 eye, Vector3 at, RaisedIsland island, List<Stand> stands)
    {
        var view = new Counted(eye, at, 60f, Sky.SunDirection(12f, 15f));
        var all = new List<Batch>();
        foreach (var of in island.Of<GroundStep.Made>().squares ?? new())
        {
            int level = of.At(of.Away(eye), 0);
            if (of.levels[level].tris.Length > 0) all.Add(Batch.Of("ground, level " + level, CornerPiece.Taken(island.verts, of.levels[level].corners), of.levels[level].tris, false, true));
        }
        foreach (var stand in stands)
        {
            float tall = stand.levels[0].shape.verts.Max(v => v.y);
            for (int l = 0; l < stand.levels.Count; l++)
            {
                float from = l == 0 ? 0f : l == 2 ? TreeLevels.OwnFar(tall) : stand.levels[l - 1].to, to = l == 1 && stand.levels.Count > 2 ? TreeLevels.OwnFar(tall) : stand.levels[l].to;
                var places = stand.places.Where(m =>
                {
                    float away = (new Vector3(m.m03, m.m13, m.m23) - eye).magnitude;
                    var foot = new Vector3(m.m03, m.m13, m.m23);
                    return away >= from && away < to && view.InView(foot - Vector3.one * tall, foot + Vector3.one * (2f * tall));
                }).ToList();
                if (places.Count == 0) continue;
                all.Add(new Batch { part = $"{stand.name.Split(' ')[0]} {(l == 0 ? "whole" : l == 1 ? "low" : "far")}", corners = stand.levels[l].shape.verts, tris = stand.levels[l].shape.tris, places = places, lo = eye - Vector3.one, hi = eye + Vector3.one * 2000f, clips = true });
            }
        }
        Console.WriteLine($"\n## {name}\n| part | things | triangles k | under two pixels k | behind a hill k | dots paid k | dots shown k |\n|---|---|---|---|---|---|---|");
        var parts = view.Of(all);
        foreach (var (part, t) in parts.OrderByDescending(p => p.Value.camera).Take(16)) Console.WriteLine($"| {part} | {all.Where(b => b.part == part).Sum(b => b.Copies)} | {t.camera / 1000} | {t.small / 1000} | {t.behind / 1000} | {t.paid / 1000} | {t.shown / 1000} |");
        Console.WriteLine($"| all | | {parts.Sum(p => p.Value.camera) / 1000} | {parts.Sum(p => p.Value.small) / 1000} | {parts.Sum(p => p.Value.behind) / 1000} | {parts.Sum(p => p.Value.paid) / 1000} | {parts.Sum(p => p.Value.shown) / 1000} |");
    }
}
