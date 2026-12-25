// One good rock used a thousand times (#1759): `e1759 rock <folder> [which]` makes the rock and draws it grey from eight sides, and its four forms.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1759Program
{
    public static int Main(string[] args)
    {
        if (args[0] == "rock") Turned(args[1], args.Length > 2 ? int.Parse(args[2]) : 0);
        if (args[0] == "times")
        {
            var isle = new Isle(Directory.GetCurrentDirectory(), 1);
            Console.WriteLine("the island");
            var one = OneRock.Family();
            Console.WriteLine("the four rocks, their forms and distance grids");
            for (int k = 0; k < 3; k++) Console.WriteLine($"laid over the whole island: {Five.Lay(isle, one, 1).rocks.Count} rocks");
            for (int k = 0; k < 3; k++) Console.WriteLine($"today's laid over it: {isle.Today().rocks.Count} rocks");
        }
        if (args[0] == "near") Near(new Isle(Directory.GetCurrentDirectory(), 1), float.Parse(args[1]), float.Parse(args[2]), float.Parse(args[3]));
        if (args[0] == "cliffs") Small(new Isle(Directory.GetCurrentDirectory(), 1));
        if (args[0] == "tell") Tell(args[1], args.Length > 2 ? int.Parse(args[2]) : OneRock.Many);
        return 0;
    }

    static void Turned(string folder, int which)
    {
        var rock = new OneRock(which);
        Console.WriteLine($"{rock.blocks} blocks, {rock.broken} steps broken out of it, {rock.volume:0.00} m3, round {rock.round:0.00}; forms {string.Join(", ", rock.forms.Select(f => $"{f.Triangles} triangles {f.at.Length} corners"))}");
        Directory.CreateDirectory(folder);
        void Draw(RockForm f, float a, float up, string name, int wide)
        {
            var rays = new Rays(f.at.ToList(), f.tris.ToList(), new List<int>(new int[f.Triangles]));
            new Picture { eye = new Vector3(7f * Mathf.Sin(a) * Mathf.Cos(up), 7f * Mathf.Sin(up), 7f * Mathf.Cos(a) * Mathf.Cos(up)), look = Vector3.zero, lens = 32f, wide = wide, high = wide * 3 / 4, each = 1, skies = 2, sunHigh = 42f, sunFrom = a * Mathf.Rad2Deg + 60f, paint = (_, _, _, _) => new Glow(0.3f, 0.3f, 0.3f) }.Draw(rays, Path.Combine(folder, name));
        }
        for (int k = 0; k < 6; k++) Draw(rock.forms[0], k * Mathf.PI / 3f, k % 2 == 0 ? 0.35f : -0.1f, $"side-{k}.png", 560);
        Draw(rock.forms[0], 0.3f, 1.4f, "side-6.png", 560);
        Draw(rock.forms[0], 0.3f, -1.3f, "side-7.png", 560);
        for (int k = 0; k < 4; k++) Draw(rock.forms[k], 0.6f, 0.35f, $"form-{k}.png", 560);
    }

    static void Near(Isle isle, float x, float z, float step)
    {
        for (int j = 12; j >= -12; j--) Console.WriteLine($"{z + j * step,6:0} " + string.Join("", Enumerable.Range(-12, 25).Select(i => new Vector2(x + i * step, z + j * step)).Select(p => $"{isle.Height(p),5:0}{(isle.cliffs.InHole(p.x, p.y) ? "#" : " ")}")));
        Console.WriteLine("       " + string.Join("", Enumerable.Range(-12, 25).Select(i => $"{x + i * step,5:0} ")));
    }

    static void Tell(string folder, int many)
    {
        Directory.CreateDirectory(folder);
        var isle = new Isle(Directory.GetCurrentDirectory(), 1);
        var of = OneRock.Family().Take(many).ToArray();
        var laid = Five.Lay(isle, of, 1);
        Told.Write(folder, new { ground = Told.Ground(folder, isle), cliffs = Told.Cliffs(folder, isle, Five.Places, Five.OwnCliff), today = Told.Today(folder, isle, Five.Places), rocks = Told.Rocks(folder, of, laid.rocks), look = new[] { isle.look.old, isle.look.dark, isle.look.fresh, isle.look.soft, isle.look.turf }.Select(v => new[] { v.x, v.y, v.z }), own = new[] { Five.CliffLo.x, Five.CliffLo.y, Five.CliffHi.x, Five.CliffHi.y } });
        foreach (var p in Five.Places) Console.WriteLine($"  {p.key}: " + string.Join("  ", laid.rocks.Where(r => !r.cliff && (new Vector2(r.at.x, r.at.z) - p.at).magnitude < 110f).OrderByDescending(r => r.size).Take(9).Select(r => $"{r.at.x:0},{r.at.z:0} {r.size:0.0} at {r.at.y:0}")));
        Console.WriteLine($"{laid.rocks.Count} rocks laid, {laid.rocks.Count(r => r.cliff)} in the cliff, {laid.refused} refused, hidden {laid.rocks.Average(r => r.hidden):0.00}, of each kind {string.Join(" ", Enumerable.Range(0, many).Select(w => laid.rocks.Count(r => r.which == w)))}; near a stream {laid.rocks.Count(r => isle.Stream(new Vector2(r.at.x, r.at.z)) < 9f)}, joined {laid.rocks.Count(r => r.besideOne >= 0)}");
        foreach (var p in Five.Places) Console.WriteLine($"{p.key}: {string.Join(" ", Enumerable.Range(0, many).Select(w => laid.rocks.Count(r => r.which == w && (new Vector2(r.at.x, r.at.z) - p.at).magnitude < 60f)))} of each kind; within 60 m {isle.rocks.rocks.Count(r => (new Vector2(r.at.x, r.at.z) - p.at).magnitude < 60f)} today, {laid.rocks.Count(r => (new Vector2(r.at.x, r.at.z) - p.at).magnitude < 60f)} laid");
    }

    static void Small(Isle isle)
    {
        var found = new Dictionary<(int, int), List<(Vector2 p, float drop, float way)>>();
        for (float z = -560f; z < 580f; z += 3f)
            for (float x = -820f; x < 880f; x += 3f)
            {
                var p = new Vector2(x, z);
                if (!isle.cliffs.InHole(x, z)) continue;
                var up = new Vector2(isle.Height(p + new Vector2(3f, 0f)) - isle.Height(p - new Vector2(3f, 0f)), isle.Height(p + new Vector2(0f, 3f)) - isle.Height(p - new Vector2(0f, 3f))) / 6f;
                if (up.magnitude < 0.9f) continue;
                var d = up.normalized;
                float H(float t) => isle.Height(p + d * t);
                float drop = H(11f) - H(-11f);
                if (drop < 14f || drop > 26f || Mathf.Abs(H(32f) - H(12f)) > 9f || Mathf.Abs(H(-12f) - H(-34f)) > 9f || H(-12f) < 2f) continue;
                var key = (Mathf.FloorToInt(x / 60f), Mathf.FloorToInt(z / 60f));
                if (!found.TryGetValue(key, out var list)) found[key] = list = new();
                list.Add((p, drop, Mathf.Atan2(-d.x, -d.y) * Mathf.Rad2Deg));
            }
        foreach (var f in found.OrderByDescending(f => f.Value.Count).Take(14)) Console.WriteLine($"{f.Value.Average(v => v.p.x):0},{f.Value.Average(v => v.p.y):0}: {f.Value.Count} spots, drop {f.Value.Average(v => v.drop):0}, faces {f.Value.Average(v => v.way):0}, foot at {f.Value.Min(v => isle.Height(v.p)):0}");
    }
}
