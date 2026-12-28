// One way of measuring made and real islands alike (#1543): an island's heights averaged onto a grid of a 64th of the radius of a disc of its own land, its relief at three sizes, the spread round its half-way ring, its streams from 0.2% of its land and how many join, how a stream flattens as it gathers ground, and the steepness of its land.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Reading
{
    public const int Fine = 64;
    public float radius, land;
    public float[] relief = new float[3];
    public float spread, joinedShare, gathers, foot, steep;
    public int spurs, streams, joined, orders;
    public Relief grid;
    public Streams network;

    public static Reading Of(Relief source)
    {
        int cells = source.h.Count(v => v > 2f);
        var r = new Reading { land = cells * source.metres * source.metres };
        r.radius = Mathf.Sqrt(r.land / Mathf.PI);
        float metres = r.radius / Fine;
        int w = Mathf.CeilToInt(source.width * source.metres / metres), hh = Mathf.CeilToInt(source.height * source.metres / metres);
        var g = new Relief(w, hh, metres) { origin = source.origin };
        int each = Mathf.Max(1, Mathf.CeilToInt(metres / source.metres));
        for (int y = 0; y < hh; y++)
            for (int x = 0; x < w; x++)
            {
                float sum = 0f;
                for (int b = 0; b < each; b++)
                    for (int a = 0; a < each; a++) sum += At(source, (x + (a + 0.5f) / each) * metres / source.metres, (y + (b + 0.5f) / each) * metres / source.metres);
                g[x, y] = sum / (each * each);
            }
        g.Peaked();
        r.grid = g;
        r.Bands();
        r.Ring();
        r.Waters();
        return r;
    }

    static float At(Relief s, float fx, float fy)
    {
        int x = Mathf.FloorToInt(fx), y = Mathf.FloorToInt(fy);
        return Mathf.Lerp(Mathf.Lerp(s[x, y], s[x + 1, y], fx - x), Mathf.Lerp(s[x, y + 1], s[x + 1, y + 1], fx - x), fy - y);
    }

    static float[] Inland(Relief g)
    {
        var d = new float[g.h.Length];
        for (int k = 0; k < d.Length; k++) d[k] = g.h[k] > 2f ? 1e9f : 0f;
        for (int pass = 0; pass < 2; pass++)
            for (int n = 0; n < d.Length; n++)
            {
                int k = pass == 0 ? n : d.Length - 1 - n, x = k % g.width, y = k / g.width, s = pass == 0 ? -1 : 1;
                if (d[k] == 0f) continue;
                bool sideways = x + s >= 0 && x + s < g.width, up = y + s >= 0 && y + s < g.height, other = x - s >= 0 && x - s < g.width;
                if (sideways) d[k] = Mathf.Min(d[k], d[k + s] + 1f);
                if (up) d[k] = Mathf.Min(d[k], d[k + s * g.width] + 1f);
                if (up && sideways) d[k] = Mathf.Min(d[k], d[k + s * g.width + s] + 1.414f);
                if (up && other) d[k] = Mathf.Min(d[k], d[k + s * g.width - s] + 1.414f);
            }
        return d;
    }

    void Bands()
    {
        var inland = Inland(grid);
        var blurs = new[] { 2, 4, 8, 16 }.Select(b => grid.Blurred(b * 0.5f * grid.metres).Blurred(b * 0.5f * grid.metres)).ToArray();
        for (int s = 0; s < 3; s++)
        {
            double sum = 0;
            int n = 0;
            for (int k = 0; k < grid.h.Length; k++)
                if (inland[k] > Fine * 0.15f && inland[k] < 1e8f)
                {
                    double d = blurs[2 - s].h[k] - blurs[3 - s].h[k];
                    sum += d * d;
                    n++;
                }
            relief[s] = (float)Math.Sqrt(sum / Math.Max(1, n)) / grid.peak;
        }
        int steepCells = 0, all = 0;
        for (int y = 1; y < grid.height - 1; y++)
            for (int x = 1; x < grid.width - 1; x++)
                if (grid[x, y] > 2f)
                {
                    all++;
                    if (grid.Gradient(x, y).magnitude > 0.7f) steepCells++;
                }
        steep = steepCells / (float)Mathf.Max(1, all);
    }

    void Ring()
    {
        var inland = Inland(grid);
        float most = 0f;
        foreach (float v in inland) if (v < 1e8f) most = Mathf.Max(most, v);
        var heights = new List<float>();
        for (int k = 0; k < inland.Length; k++) if (inland[k] > most * 0.45f && inland[k] < most * 0.55f) heights.Add(grid.h[k]);
        heights.Sort();
        spread = (heights[heights.Count * 9 / 10] - heights[heights.Count / 10]) / Mathf.Max(heights[heights.Count / 2], 1f);
    }

    void Waters()
    {
        var flood = new Flood(grid.h.Select(v => v > 2f ? v : 0f).ToArray(), grid.width, grid.height, grid.metres);
        network = new Streams(flood, land * 0.002f);
        streams = network.all.Count;
        joined = network.all.Count(s => s.joins);
        joinedShare = joined / (float)Mathf.Max(1, streams);
        orders = network.all.Count == 0 ? 0 : network.all.Max(s => s.order);
        double sx = 0, sy = 0, sxx = 0, sxy = 0;
        int n = 0;
        for (int c = 0; c < flood.flow.Length; c++)
        {
            if (flood.ground[c] <= 0f || flood.flow[c] < 0 || flood.area[c] < land * 0.0005f) continue;
            int to = c;
            float way = 0f;
            for (int s = 0; s < 4 && flood.flow[to] >= 0 && flood.ground[flood.flow[to]] > 0f; s++)
            {
                int o = flood.flow[to];
                way += grid.metres * (o % flood.w != to % flood.w && o / flood.w != to / flood.w ? 1.414f : 1f);
                to = o;
            }
            if (way < 3f * grid.metres) continue;
            double x = Math.Log(flood.area[c] / land), y = Math.Log(Math.Max(0.002, (flood.filled[c] - flood.filled[to]) / way));
            sx += x;
            sy += y;
            sxx += x * x;
            sxy += x * y;
            n++;
        }
        gathers = n < 20 ? float.NaN : -(float)((n * sxy - sx * sy) / (n * sxx - sx * sx));
        var feet = new List<float>();
        foreach (var s in network.all)
        {
            if (s.cells.Count < 9 || s.joins) continue;
            int third = s.cells.Count / 3;
            float Fall(int a, int b) => (flood.filled[s.cells[a]] - flood.filled[s.cells[b]]) / (b - a);
            float head = Fall(0, third);
            if (head > 0.001f) feet.Add(Fall(s.cells.Count - 2 - third, s.cells.Count - 2) / head);
        }
        feet.Sort();
        foot = feet.Count == 0 ? float.NaN : feet[feet.Count / 2];
    }

    public string Row(string name) => $"| {name} | {relief[0] * 100:0.0} / {relief[1] * 100:0.0} / {relief[2] * 100:0.0} | {spread:0.00} | {streams} ({joined}, {joinedShare * 100:0}%) | {orders} | {gathers:0.00} | {foot:0.00} | {steep * 100:0}% |";
    public const string Head = "| ground | relief at an 8th, a 16th, a 32nd of the radius (% of the peak) | half-way ring's spread | streams from 0.2% of the land (joined) | orders | flattens as it gathers | foot's fall over head's | land over 0.7 steep |\n|---|---|---|---|---|---|---|---|";
}
