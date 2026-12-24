using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// A solid said as sums (PeakRock, WayUpRock) skinned by the worn gorge's own skin a chunk at a time for the walk page (page/gorge.js draws it): coarse for the whole of it, fine by the ways one walks.
public static class RockCut
{
    public sealed class Solid
    {
        public Func<Vector3, float> rock;
        public Func<Vector3, float, Vector3> out_;
        public Func<Vector3, Vector3, (Color32 look, byte kind)> look;
        public Vector3 lo, hi;
        public float finest;
        public float[] reach;
    }

    static float CellOf(Solid of, int level) => of.finest * (1 << 3 - level);

    static float Off(Vector3 lo, float size, List<Vector3> walked, float enough)
    {
        float best = float.MaxValue;
        var hi = lo + Vector3.one * size;
        foreach (var p in walked)
        {
            best = Mathf.Min(best, (Vector3.Max(lo, Vector3.Min(hi, p)) - p).sqrMagnitude);
            if (best <= enough * enough) break;
        }
        return Mathf.Sqrt(best);
    }

    public static void Into(string folder, Solid of, List<Vector3> walked)
    {
        var packs = Enumerable.Range(0, 4).Select(_ => new RockPacked()).ToArray();
        float coarse = CellOf(of, 0) * GorgeSkin.Cells;
        var keys = new List<int[]>();
        for (int x = Mathf.FloorToInt(of.lo.x / coarse); x <= Mathf.FloorToInt(of.hi.x / coarse); x++)
            for (int y = Mathf.FloorToInt(of.lo.y / coarse); y <= Mathf.FloorToInt(of.hi.y / coarse); y++)
                for (int z = Mathf.FloorToInt(of.lo.z / coarse); z <= Mathf.FloorToInt(of.hi.z / coarse); z++) keys.Add(new[] { x, y, z });
        for (int level = 0; level < 4; level++)
        {
            float cell = CellOf(of, level), size = cell * GorgeSkin.Cells;
            var meets = new bool[keys.Count];
            LowWork.For(0, keys.Count, k => meets[k] = GorgeSkin.Meets(of.rock, new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, size));
            keys = keys.Where((_, k) => meets[k]).ToList();
            var done = new (List<RockCorner> corners, List<int> tris)[keys.Count];
            LowWork.For(0, keys.Count, k => done[k] = Skinned(of, new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, cell));
            for (int k = 0; k < keys.Count; k++) packs[level].Add(new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, cell, level, keys[k], done[k].corners, done[k].tris, Vector3.zero);
            File.WriteAllBytes(Path.Combine(folder, $"gorge-rock-{level}.{(level < 3 ? "bin" : "later")}"), packs[level].Joined());
            Console.WriteLine($"rock: level {level}: {packs[level].chunks.Count} chunks, {packs[level].corners:N0} corners, {packs[level].faces:N0} faces");
            if (level == 3) break;
            var finer = new List<int[]>();
            foreach (var key in keys)
            {
                if (Off(new Vector3(key[0], key[1], key[2]) * size, size, walked, of.reach[level + 1]) > of.reach[level + 1]) continue;
                for (int c = 0; c < 8; c++) finer.Add(new[] { 2 * key[0] + (c & 1), 2 * key[1] + (c >> 1 & 1), 2 * key[2] + (c >> 2) });
            }
            keys = finer;
        }
        File.WriteAllText(Path.Combine(folder, "rock.json"), JsonSerializer.Serialize(new { packs = packs.Select(p => new { p.chunks, p.corners, p.faces }).ToArray() }));
    }

    static (List<RockCorner>, List<int>) Skinned(Solid of, Vector3 lo, float cell)
    {
        var skin = GorgeSkin.Made(of.rock, lo, cell);
        var corners = new List<RockCorner>(skin.at.Count);
        foreach (var p in skin.at)
        {
            var way = of.out_(p, Mathf.Min(0.3f, cell * 0.3f));
            var (look, kind) = of.look(p, way);
            corners.Add(new RockCorner { at = p, way = way, r = look.r, g = look.g, b = look.b, a = look.a, kind = kind });
        }
        return (corners, Hung(skin.tris, corners, cell));
    }

    static List<int> Hung(List<int> tris, List<RockCorner> corners, float cell)
    {
        var open = new HashSet<(int, int)>();
        for (int t = 0; t < tris.Count; t++)
        {
            int a = tris[t], b = tris[t - t % 3 + (t + 1) % 3];
            if (!open.Remove((b, a))) open.Add((a, b));
        }
        var past = new Dictionary<int, Vector3>();
        for (int t = 0; t < tris.Count; t++)
        {
            int a = tris[t], b = tris[t - t % 3 + (t + 1) % 3], c = tris[t - t % 3 + (t + 2) % 3];
            if (!open.Contains((a, b))) continue;
            Vector3 edge = (corners[b].at - corners[a].at).normalized, off = corners[a].at - corners[c].at, away = (off - edge * Vector3.Dot(off, edge)).normalized;
            foreach (int k in new[] { a, b }) past[k] = (past.TryGetValue(k, out var was) ? was : Vector3.zero) + away;
        }
        var under = new Dictionary<int, int>();
        int Under(int k)
        {
            if (under.TryGetValue(k, out int known)) return known;
            var c = corners[k];
            c.at += past[k].normalized * (cell * 0.55f) - c.way * (cell * 0.3f);
            corners.Add(c);
            return under[k] = corners.Count - 1;
        }
        var all = new List<int>(tris);
        foreach (var (a, b) in open)
        {
            int c = Under(a), d = Under(b);
            all.AddRange(new[] { b, a, c, b, c, d });
        }
        return all;
    }
}
