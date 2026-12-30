// A storm on the jungle island where the dirt stays (#1819): along each of its greatest streams, what it digs of each size and where that goes, and how far the island's own boulders beside it move; with a picture of the stream before, after, and what changed. dirt-storm <folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class DirtStorm
{
    const int Steps = 40;

    public static void Run(string folder)
    {
        var i = Dirt.Of("dome");
        var from = Asked.At(i.asked, 0);
        var left = WaterLeft.Of(i.dirt, i.beds, from);
        var stones = left.stones.Select(s => (x: Mathf.RoundToInt((s.x - from.x) * 256f), y: Mathf.RoundToInt((s.y - from.y) * 256f), wide: Mathf.RoundToInt(s.z * 256f))).ToList();
        int drawn = 0;
        foreach (int which in Enumerable.Range(0, i.beds.all.Count).Where(k => i.beds.all[k].into < 0).OrderByDescending(k => i.beds.all[k].water[i.beds.all[k].many - 1]).Take(8))
        {
            var storm = new StormGround(i.beds, i.dirt.ground, which, 170, null, i.dirt);
            var beside = new StormStones(storm, stones);
            var was = beside.all.ToList();
            double before = Program.Spent();
            for (int k = 0; k < Steps; k++)
            {
                storm.Step(StormGround.Flood(k, Steps));
                beside.Step(StormGround.Flood(k, Steps));
            }
            double spent = (Program.Spent() - before) / Steps;
            double M3(double v) => v / WaterCuts.One / 4.0;
            Console.WriteLine($"stream {which}: " + string.Join("; ", Enumerable.Range(0, 3).Select(s => $"{Dirt.Names[s]} dug {M3(storm.dug[s]):0} m3, in the bed {M3(storm.again[s]):0}, on the bar {M3(storm.onTheBar[s]):0}, gone {M3(storm.gone[s]):0}")) + $"; {spent:0.0} ms a step");
            var moved = Enumerable.Range(0, was.Count).Where(n => beside.all[n].moved).ToList();
            foreach (int n in moved.Take(6)) Console.WriteLine($"  a stone {was[n].wide / 256f:0.0} m broad: from {was[n].stood / 65536f:0.0} to {beside.Height(beside.all[n]) / 65536f:0.0} m up, {Mathf.Sqrt(Mathf.Pow(was[n].x - beside.all[n].x, 2f) + Mathf.Pow(was[n].y - beside.all[n].y, 2f)) / 256f:0} m off");
            Console.WriteLine($"  {moved.Count} of {was.Count} stones beside it moved");
            if (moved.Count == 0 || drawn++ > 0) continue;
            Relief.Row(new List<Picture> { Of(storm, storm.start, was, null), Of(storm, storm.ground, beside.all, null), Of(storm, storm.ground, beside.all, storm.start) }).Save(Path.Combine(folder, "storm.png"));
        }
    }

    static Picture Of(StormGround s, int[] g, List<StormStones.Stone> stones, int[] beside)
    {
        const int Big = 3;
        var p = new Picture(s.wide * Big, s.tall * Big);
        for (int py = 0; py < p.height; py++)
            for (int px = 0; px < p.width; px++)
            {
                int x = px / Big, y = s.tall - 1 - py / Big, i = s.At(x, y), e = s.At(x + 1, y), n = s.At(x, y + 1);
                if (i < 0 || e < 0 || n < 0) continue;
                float h = g[i] / 65536f, dx = (g[e] - g[i]) / 32768f, dy = (g[n] - g[i]) / 32768f, light = Mathf.Clamp01((0.75f + dx * 0.6f - dy * 0.4f) / Mathf.Sqrt(1f + dx * dx + dy * dy)) * 1.2f;
                bool wet = g[i] < s.Level(i) && Math.Abs(s.off[i]) < s.half[s.station[i]] + 300 || h < 0f;
                float all = s.leaves[0][i] + s.leaves[1][i] + s.leaves[2][i];
                var bare = Math.Abs(s.off[i]) < s.half[s.station[i]] + 700;
                var c = wet ? new Color(0.35f, 0.5f, 0.6f) : bare && all > 3000f ? Color.Lerp(new Color(0.42f, 0.36f, 0.27f), new Color(0.72f, 0.66f, 0.55f), (s.leaves[1][i] + s.leaves[0][i]) / all) : h < 1.2f ? new Color(0.88f, 0.8f, 0.6f) : new Color(0.5f, 0.62f, 0.35f);
                if (beside != null)
                {
                    float by = (g[i] - beside[i]) / 65536f;
                    c = Color.Lerp(new Color(0.7f, 0.7f, 0.68f), by < 0f ? new Color(0.75f, 0.2f, 0.12f) : new Color(0.15f, 0.4f, 0.7f), Mathf.Clamp01(Mathf.Abs(by) * 2f));
                }
                p.Set(px, py, c.r * light, c.g * light, c.b * light);
            }
        foreach (var stone in stones)
        {
            float cx = (stone.x - s.left) / (float)StormGround.Cell * Big, cy = (s.tall - 1 - (stone.y - s.low) / (float)StormGround.Cell) * Big, r = Mathf.Max(2f, stone.wide / (float)StormGround.Cell * Big * 0.5f);
            for (int y = (int)(cy - r); y <= cy + r; y++)
                for (int x = (int)(cx - r); x <= cx + r; x++)
                    if (x >= 0 && y >= 0 && x < p.width && y < p.height && (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) p.Set(x, y, stone.moved ? 0.9f : 0.3f, stone.moved ? 0.5f : 0.3f, stone.moved ? 0.1f : 0.32f);
        }
        return p;
    }
}
