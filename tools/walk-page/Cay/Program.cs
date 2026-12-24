using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The starting cay told in plain files for the walk page's maker, from a clone that holds it (feature/the-cay until it is merged): `caytold <folder> [seed] [woken, or bare: without the raft's parts]` writes cay.json (its palms, where the sea breaks, the smoke over home, what one sees on waking), ground.bin (heights half a metre apart), things.bin (the wreck, the camp, the shores, the terns, the raft's frame as one wakes to it) and home.bin (home on the horizon), every place in the cay's own metres: x to the right of the way to the smoke, z along it.
public static class Program
{
    const int Side = 641;
    const float Step = 0.5f;

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;

    public static int Main(string[] args)
    {
        string folder = args[0], stage = args.Length > 2 ? args[2] : "woken";
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        Directory.CreateDirectory(folder);
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = seed;
        var plan = new IslandWorld(new IslandOptions(homeGrown: true, cayMade: true)).Wreck(seed);
        var cay = plan.cay;
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep) step.Make(island);
        float High(Vector2 local) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, local);
        Vector3 Own(Vector3 v)
        {
            var p = cay.Own(new Vector2(v.x, v.z));
            return new Vector3(p.x, v.y, p.y);
        }
        float middle = (Side - 1) * Step * 0.5f;
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin"))))
            for (int j = 0; j < Side; j++)
                for (int i = 0; i < Side; i++)
                {
                    var own = new Vector2(i * Step - middle, j * Step - middle);
                    var local = cay.Local(own);
                    w.Write(Mathf.Max(Mathf.Abs(local.x), Mathf.Abs(local.y)) < plan.half - 2f ? High(local) : cay.Shape(cay.centre + local, out _, out _, out _));
                }
        using (var things = new BinaryWriter(File.Create(Path.Combine(folder, "things.bin"))))
        using (var home = new BinaryWriter(File.Create(Path.Combine(folder, "home.bin"))))
        {
            int near = 0, far = 0;
            var nests = CayTerns.Of(cay, High, seed).Select(b => b.at).ToList();
            CayLand.Stand(plan, High, seed, stage, CayPlan.Wakes.At, (verts, normals, colour, tris, at, kind) =>
            {
                if (nests.Any(b => (b - at).sqrMagnitude < 1e-6f)) return;
                var t = tris.ToArray();
                bool away = kind < 2.5f;
                var to = away ? home : things;
                for (int k = 0; k + 2 < t.Length; k += 3)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        var p = Own(verts[t[k + c]] + at);
                        to.Write(p.x);
                        to.Write(p.y);
                        to.Write(p.z);
                    }
                    var n = Own(normals[t[k]]);
                    var tint = colour(t[k]).gamma;
                    to.Write(n.x);
                    to.Write(n.y);
                    to.Write(n.z);
                    to.Write(tint.r);
                    to.Write(tint.g);
                    to.Write(tint.b);
                    if (away) far++;
                    else near++;
                }
            });
            Console.WriteLine($"cay: {near} faces of things, {far} of home");
        }
        var breaks = new List<float[]>();
        for (int a = 100; a <= 262; a += 3)
        {
            var way = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
            float r = 20f;
            while (r < 80f && High(cay.Local(way * r)) > -0.75f) r += 0.5f;
            breaks.Add(new[] { R(way.x * r), R(way.y * r) });
        }
        var smoke = CayLand.SmokeFoot(seed);
        var foot = Own(new Vector3(smoke.x - plan.centre.x, smoke.y, smoke.z - plan.centre.y));
        File.WriteAllText(Path.Combine(folder, "cay.json"), JsonSerializer.Serialize(new
        {
            middle, side = Side, step = Step, smoke = new[] { R(foot.x), R(foot.y), R(foot.z) }, breaks,
            terns = new
            {
                birds = CayTerns.Of(cay, High, seed).Select(b =>
                {
                    var own = Own(b.at);
                    var way = cay.Own(new Vector2(Mathf.Sin(b.turn * Mathf.Deg2Rad), Mathf.Cos(b.turn * Mathf.Deg2Rad)));
                    return new { at = new[] { R(own.x), R(own.y), R(own.z) }, turn = R(Mathf.Atan2(way.x, way.y)), phase = R(b.phase), high = R(b.high), wide = R(b.wide) };
                }).ToArray(),
                shape = CayTerns.Sitting().recipe.grown.SelectMany(s => s.triangles.SelectMany(k =>
                {
                    var c = KitMesh.ColourOf(s.look).linear;
                    return new[] { s.vertices[k].x, s.vertices[k].y, s.vertices[k].z, s.normals[k].x, s.normals[k].y, s.normals[k].z, c.r, c.g, c.b };
                })).Select(R).ToArray(),
            },
            palms = PalmGroves.Place(plan, seed).Select(p =>
            {
                var at = Own(p.at);
                var lean = cay.Own(p.LeanWay);
                return new { at = new[] { R(at.x), R(at.y), R(at.z) }, high = R(p.height), lean = R(p.lean), turn = R(Mathf.Atan2(lean.x, lean.y)) };
            }).ToArray(),
        }));
        Console.WriteLine($"cay: the smoke stands {foot.magnitude:0} m off");
        return 0;
    }
}
