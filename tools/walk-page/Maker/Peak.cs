using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The rock of the city above the clouds told for the walk page (page/gorge.js draws it, page/peak.js the rest): PeakRock's solid skinned by the worn gorge's own skin (GorgeSkin) a chunk at a time, coarse for the whole mountain down into the cloud and fine by the ways one walks, each corner with how wet, how open and how sooty it lies; and, as plain lines, what runs, hangs, flies or is lifted there.
public static class Peak
{
    const float Finest = 0.42f;
    static readonly float[] Reach = { float.MaxValue, 150f, 34f, 4.6f };

    static float CellOf(int level) => Finest * (1 << 3 - level);

    static float[] P(Vector3 v) => new[] { Mathf.Round(v.x * 1000f) / 1000f, Mathf.Round(v.y * 1000f) / 1000f, Mathf.Round(v.z * 1000f) / 1000f };

    static float Off(Vector3 lo, float size, List<Vector3> walked)
    {
        float best = float.MaxValue;
        var hi = lo + Vector3.one * size;
        foreach (var p in walked) best = Mathf.Min(best, (Vector3.Max(lo, Vector3.Min(hi, p)) - p).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    static List<Vector3> Walked()
    {
        var all = new List<Vector3>();
        foreach (var w in PeakWays.All)
            for (int i = 1; i < w.line.Length; i++)
            {
                int n = Mathf.CeilToInt((w.line[i] - w.line[i - 1]).magnitude / 1.5f);
                for (int k = 0; k <= n; k++) all.Add(Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)n) + Vector3.up);
            }
        return all;
    }

    public static object Told(string folder, int basket, int barrel)
    {
        var walked = Walked();
        var packs = Enumerable.Range(0, 4).Select(_ => new RockPacked()).ToArray();
        float coarse = CellOf(0) * GorgeSkin.Cells;
        var keys = new List<int[]>();
        for (int x = Mathf.FloorToInt(-60f / coarse); x <= Mathf.FloorToInt(270f / coarse); x++)
            for (int y = Mathf.FloorToInt(-820f / coarse); y <= Mathf.FloorToInt(360f / coarse); y++)
                for (int z = Mathf.FloorToInt(30f / coarse); z <= Mathf.FloorToInt(190f / coarse); z++) keys.Add(new[] { x, y, z });
        for (int level = 0; level < 4; level++)
        {
            float cell = CellOf(level), size = cell * GorgeSkin.Cells;
            var meets = new bool[keys.Count];
            LowWork.For(0, keys.Count, k => meets[k] = GorgeSkin.Meets(PeakRock.Rock, new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, size));
            keys = keys.Where((_, k) => meets[k]).ToList();
            var done = new (List<RockCorner> corners, List<int> tris)[keys.Count];
            LowWork.For(0, keys.Count, k => done[k] = Skinned(new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, cell));
            for (int k = 0; k < keys.Count; k++) packs[level].Add(new Vector3(keys[k][0], keys[k][1], keys[k][2]) * size, cell, level, keys[k], done[k].corners, done[k].tris, Vector3.zero);
            File.WriteAllBytes(Path.Combine(folder, $"gorge-rock-{level}.{(level < 3 ? "bin" : "later")}"), packs[level].Joined());
            Console.WriteLine($"peak: level {level}: {packs[level].chunks.Count} chunks, {packs[level].corners:N0} corners, {packs[level].faces:N0} faces");
            if (level == 3) break;
            var finer = new List<int[]>();
            foreach (var key in keys)
            {
                if (Off(new Vector3(key[0], key[1], key[2]) * size, size, walked) > Reach[level + 1]) continue;
                for (int c = 0; c < 8; c++) finer.Add(new[] { 2 * key[0] + (c & 1), 2 * key[1] + (c >> 1 & 1), 2 * key[2] + (c >> 2) });
            }
            keys = finer;
        }
        File.WriteAllText(Path.Combine(folder, "rock.json"), JsonSerializer.Serialize(new { packs = packs.Select(p => new { p.chunks, p.corners, p.faces }).ToArray() }));
        return new
        {
            basket, barrel, basketAt = P(PeakHanging.BasketAt), again = P(PeakHanging.Again), faces = P(PeakHanging.AgainFaces), axle = P(PeakHanging.Axle), wheel = PeakHanging.WheelRound, half = PeakHangingWorks.BasketHalf,
            ways = PeakWays.All.Select(w => new { w.name, w.half, line = w.line.Select(P).ToArray() }).ToArray(),
            runnels = PeakHanging.Runnels.Select(c => new { c.round, line = c.line.Select(P).ToArray() }).ToArray(),
            nets = PeakHanging.Nets.Select(n => new { a = P(n.a), b = P(n.b), n.drop }).ToArray(),
            rope = new { tubs = PeakHanging.RopeTubs.Select(P).ToArray(), edge = P(PeakHanging.RopeEdge), post = P(PeakHanging.RopePost), hook = P(PeakHanging.RopeHook), swings = P(PeakHanging.RopeSwings), head = P(PeakHanging.RopeHead), spout = P(PeakHanging.RopeSpout), top = PeakHanging.RopeBeamTop, tip = PeakHanging.RopeBeamEnds, street = PeakHanging.StreetRunnel },
            kites = PeakHanging.Kites.Select(k => new { from = P(k.from), way = P(k.toward.normalized), k.length, k.size, k.blue }).ToArray(),
        };
    }

    static (List<RockCorner>, List<int>) Skinned(Vector3 lo, float cell)
    {
        var skin = GorgeSkin.Made(PeakRock.Rock, lo, cell);
        var corners = new List<RockCorner>(skin.at.Count);
        foreach (var p in skin.at)
        {
            var way = PeakRock.Out(p, Mathf.Min(0.3f, cell * 0.3f));
            var look = PeakRock.Look(p, way);
            corners.Add(new RockCorner { at = p, way = way, r = look.r, g = look.g, b = look.b, a = look.a, kind = 0 });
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
