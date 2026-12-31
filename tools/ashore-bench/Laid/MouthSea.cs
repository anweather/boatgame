// The valley river's mouth written as a land for the sea bench (brief 628): `ashorelaid.dll mouth-sea <folder> x:y:z>x:y:z ...`, a folder an eye (<folder>/0, /1 ...), then `sea-bench/bench.mjs draw --land <folder>/0`, so that the game's own sea and its surf are seen in the river's mouth. The ground is the river's land every 0.4 m; the sea is told of it as in play, by the isle's own grid. The river's sheet is not drawn as water: where RiverWater's sheet shows, the ground is painted dark by as much.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class MouthSea
{
    const float Side = 160f, Fine = 0.4f, Middle = SeaLand.Middle;
    static readonly Vector2 At = new(240f, -205f);

    public static int Write(string folder, string[] eyes)
    {
        const int cells = 512;
        var land = SheetEdgesSaid.Valley();
        int n = (int)(Side / Fine) + 1;
        var from = At - Vector2.one * (Side * 0.5f);
        new IslandPlan { half = IslandPlan.ValleyHalf, radius = IslandPlan.ValleyHalf }.GridPoints(out float grid);
        var high = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = land.At(from + new Vector2(i, j) * Fine).ground;
        });
        var vertices = new float[n * n * 8];
        var triangles = new List<int>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                var p = from + new Vector2(i, j) * Fine;
                float H(int a, int b) => high[Math.Clamp(b, 0, n - 1) * n + Math.Clamp(a, 0, n - 1)];
                var up = new Vector3(H(i - 1, j) - H(i + 1, j), 2f * Fine, H(i, j - 1) - H(i, j + 1)).normalized;
                new[] { p.x + Middle, high[k], p.y + Middle, up.x, up.y, up.z, 0f, 0f }.CopyTo(vertices, k * 8);
                if (i < n - 1 && j < n - 1) triangles.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        var wet = Wet(land, from, cells);
        float[] soft = new float[cells * cells * 4], cover = new float[cells * cells * 4], bed = new float[cells * cells];
        var known = new Dictionary<(int, int), float>();
        float Told(int i, int j) => known.TryGetValue((i, j), out float h) ? h : known[(i, j)] = land.At(new Vector2(i, j) * grid - Vector2.one * IslandPlan.ValleyHalf).ground;
        for (int k = 0; k < cells * cells; k++)
        {
            float dark = 1f - 0.45f * wet[k];
            new[] { 0.62f * dark, 0.50f * dark, 0.33f * dark, 0.95f }.CopyTo(soft, k * 4);
            new[] { 0f, 1f, 0f, 0f }.CopyTo(cover, k * 4);
            var g = (from + new Vector2(k % cells + 0.5f, k / cells + 0.5f) * (Side / cells) + Vector2.one * IslandPlan.ValleyHalf) / grid;
            int x = Mathf.FloorToInt(g.x), y = Mathf.FloorToInt(g.y);
            bed[k] = Mathf.Lerp(Mathf.Lerp(Told(x, y), Told(x + 1, y), g.x - x), Mathf.Lerp(Told(x, y + 1), Told(x + 1, y + 1), g.x - x), g.y - y);
        }
        var (shore, ways) = ShoreField.Make(bed, cells, Side / cells, true);
        for (int e = 0; e < eyes.Length; e++)
        {
            var ends = eyes[e].Split('>').Select(o => o.Split(':').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            Vector3 eye = new(ends[0][0], ends[0][1], ends[0][2]), to = new Vector3(ends[1][0], ends[1][1], ends[1][2]) - eye;
            string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
            SeaLand.Files(Path.Combine(folder, e.ToString()), vertices, triangles, soft, cover, shore, ways, cells, $"\"corner\": [{N(Middle + from.x)}, {N(Middle + from.y)}], \"side\": {N(Side)}, \"x\": {N(Middle + eye.x)}, \"z\": {N(Middle + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)}, \"pitch\": {N(Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg)}");
        }
        Console.WriteLine($"{eyes.Length} eyes, the sea told of the ground every {grid:0.0} m");
        return 0;
    }

    static float[] Wet(RiverLand land, Vector2 from, int cells)
    {
        var wet = new float[cells * cells];
        foreach (var p in RiverWater.Whole(land, new List<RiverLies>()))
            for (int t = 0; t < p.tris.Count; t += 3)
                for (int k = 0; k < 28; k++)
                {
                    float u = (k % 7 + 0.5f) / 7f, v = (k / 7 + 0.5f) / 4f;
                    if (u + v > 1f) continue;
                    int a = p.tris[t], b = p.tris[t + 1], c = p.tris[t + 2];
                    Vector3 at = p.at[a] * (1f - u - v) + p.at[b] * u + p.at[c] * v;
                    int i = (int)((at.x - from.x) / Side * cells), j = (int)((at.z - from.y) / Side * cells);
                    if (i < 0 || j < 0 || i >= cells || j >= cells) continue;
                    wet[j * cells + i] = Mathf.Max(wet[j * cells + i], SheetEdges.Shown(p.more[a] * (1f - u - v) + p.more[b] * u + p.more[c] * v, p.way[a] * (1f - u - v) + p.way[b] * u + p.way[c] * v, at.y));
                }
        return wet;
    }
}
