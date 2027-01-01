// What stands round the castle town and what it asks of the card (602): its island raised by the game's own steps, and from a place of CastleCounted's every plant in the picture at the level its square's distance shows and the nearest squares first as the game lays them, its ground at the fineness it is drawn in: triangles handed over, how many are smaller than two pixels, dots paid for and dots shown. `castle-around bay,market [the game's switches]`.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public static class CastleAround
{
    const float Square = 32f, PicturedFrom = 900f, CardMargin = 1.04f;

    public static RaisedIsland Raised(int seed, out CastlePlan plan)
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

    static void Kept(string place, Stand stand, List<Matrix4x4> places, Vector3 eye, Vector3 at)
    {
        if (Environment.GetEnvironmentVariable("TREE_CARDS_TO") is not { } folder) return;
        System.IO.Directory.CreateDirectory(folder);
        string sheet = System.IO.Path.Combine(folder, "leaves.f32");
        if (!System.IO.File.Exists(sheet))
        {
            using var into = System.IO.File.Create(sheet);
            foreach (var mip in IslandSprayPaint.Sheet(Stands.Sheet.Value)) into.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes<Color>(mip));
        }
        var shape = stand.levels[1].shape;
        string name = $"{place}-{stand.name.Replace(' ', '-')}";
        var corners = new List<float>();
        for (int k = 0; k < shape.verts.Count; k++)
        {
            Vector3 v = shape.verts[k], n = shape.normals[k];
            var c = shape.colors[k];
            var cut = k < shape.cut.Count ? shape.cut[k] : Vector2.zero;
            corners.AddRange(new[] { v.x, v.y, v.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, cut.x, cut.y, 0f, 0f });
        }
        float low = shape.verts.Min(v => v.y), high = shape.verts.Max(v => v.y), wide = shape.verts.Max(v => new Vector2(v.x, v.z).magnitude) * CardMargin, half = (high - low) * 0.5f * CardMargin;
        Bytes.Write(System.IO.Path.Combine(folder, name + ".bin"), corners);
        Bytes.Write(System.IO.Path.Combine(folder, name + "-tris.bin"), shape.tris);
        Bytes.Write(System.IO.Path.Combine(folder, name + ".places"), places);
        string Said(IEnumerable<float> all) => string.Join(",", all.Select(v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
        var outline = TreeOutline.Of(shape.verts, (low + high) * 0.5f, wide, half).SelectMany(l => new[] { l.x, l.y });
        System.IO.File.WriteAllText(System.IO.Path.Combine(folder, name + ".json"), $"{{\"name\":\"{name}\",\"trees\":{places.Count},\"tris\":{shape.tris.Count},\"cutFrom\":{shape.CutFrom},\"sheet\":{shape.cutSheet},\"middle\":{Said(new[] { (low + high) * 0.5f })},\"size\":[{Said(new[] { wide, half })}],\"tall\":{Said(new[] { high - low })},\"eye\":[{Said(new[] { eye.x, eye.y, eye.z })}],\"at\":[{Said(new[] { at.x, at.y, at.z })}],\"outline\":[{Said(outline)}]}}");
    }

    static Batch Cards(Stand stand, List<Matrix4x4> places, Vector3 eye)
    {
        var verts = stand.levels[1].shape.verts;
        float low = verts.Min(v => v.y), high = verts.Max(v => v.y), wide = verts.Max(v => new Vector2(v.x, v.z).magnitude) * CardMargin, half = (high - low) * 0.5f * CardMargin;
        var turned = places.Select(m =>
        {
            var middle = m.MultiplyPoint3x4(new Vector3(0f, (low + high) * 0.5f, 0f));
            var away = eye - middle;
            float size = ((Vector3)m.GetColumn(1)).magnitude;
            return Matrix4x4.TRS(middle, Quaternion.Euler(0f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg, 0f), new Vector3(wide * size, half * size, 1f));
        }).ToList();
        return new Batch { part = stand.name.Split(' ')[0] + " far, its card", corners = new[] { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f) }, tris = new[] { 0, 1, 2, 0, 2, 3 }, places = turned, lo = eye - Vector3.one, hi = eye + Vector3.one * 2000f, clips = true };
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
                }).OrderBy(m => (new Vector2(Mathf.Floor(m.m03 / Square) + 0.5f, Mathf.Floor(m.m23 / Square) + 0.5f) * Square - new Vector2(eye.x, eye.z)).magnitude).ToList();
                if (places.Count == 0) continue;
                if (l == 2 && stand.levels[2].to >= PicturedFrom)
                {
                    all.Add(Cards(stand, places, eye));
                    Kept(name, stand, places, eye, at);
                    continue;
                }
                all.Add(new Batch { part = $"{stand.name.Split(' ')[0]} {(l == 0 ? "whole" : l == 1 ? "low" : "far")}", corners = stand.levels[l].shape.verts, tris = stand.levels[l].shape.tris, places = places, lo = eye - Vector3.one, hi = eye + Vector3.one * 2000f, clips = true });
            }
        }
        Console.WriteLine($"\n## {name}\n| part | things | triangles k | under two pixels k | behind a hill k | dots paid k | dots shown k |\n|---|---|---|---|---|---|---|");
        var parts = view.Of(all);
        foreach (var (part, t) in parts.OrderByDescending(p => p.Value.camera).Take(16)) Console.WriteLine($"| {part} | {all.Where(b => b.part == part).Sum(b => b.Copies)} | {t.camera / 1000} | {t.small / 1000} | {t.behind / 1000} | {t.paid / 1000} | {t.shown / 1000} |");
        Console.WriteLine($"| all | | {parts.Sum(p => p.Value.camera) / 1000} | {parts.Sum(p => p.Value.small) / 1000} | {parts.Sum(p => p.Value.behind) / 1000} | {parts.Sum(p => p.Value.paid) / 1000} | {parts.Sum(p => p.Value.shown) / 1000} |");
    }
}
