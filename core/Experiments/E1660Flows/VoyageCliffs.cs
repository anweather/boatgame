// The first voyage of a world and the cliffs it passes (#1660): from the wreck to the village and on to the nearest island not yet landed on, ten times, in straight lines as the chart's tool sails (core/Islands/ChartTool); then each island within sight of that line with a cliff over 25 m: its rock, how tall, how steep, and how near the line passes its cliffs.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class VoyageCliffs
{
    const float Step = 25f, Look = 5000f, Farthest = 20000f, Tall = 25f, Steep = 1.43f;
    const int Hops = 10;

    static float Ground(int seed, Vector2 p, List<IslandPlan> found)
    {
        IslandPlan.Near(seed, p, 1f, found);
        return found.Count == 0 ? -99f : found.Max(i => i.Height(p));
    }

    public static int Main(int seed)
    {
        var source = MadeIslands.Use();
        var home = IslandPlan.MakeGrownHome(seed);
        var at = IslandPlan.Wreck(seed).centre;
        var track = new List<(Vector2 at, int hop)>();
        var landed = new HashSet<Vector2>();
        var found = new List<IslandPlan>();
        var under = new List<IslandPlan>();
        void Sail(Vector2 to, int hop, bool stop)
        {
            var off = World.Offset(at, to);
            bool left = false;
            var way = off.normalized;
            var from = at;
            for (float d = Step; d <= off.magnitude; d += Step)
            {
                at = from + way * d;
                float up = Ground(seed, at, under);
                left |= up < -0.5f;
                if (stop && left && up > 0f) return;
                if (up < 0f) track.Add((at, hop));
            }
        }
        var land = new HashSet<Vector2>();
        Sail(home.DockHead, 0, false);
        landed.Add(home.centre);
        landed.Add(IslandPlan.Wreck(seed).centre);
        for (int hop = 1; hop <= Hops; hop++)
        {
            IslandPlan.Near(seed, at, Farthest, found);
            var next = found.Where(p => !landed.Contains(p.centre) && (p.radius > 0f || p.reefAt > 0f)).OrderBy(p => World.Distance(p.centre, at)).FirstOrDefault();
            if (next == null) break;
            landed.Add(next.centre);
            Sail(next.centre, hop, true);
        }
        var seen = new Dictionary<Vector2, IslandPlan> { [home.centre] = home };
        for (int k = 0; k < track.Count; k += 40)
        {
            IslandPlan.Near(seed, track[k].at, Look, found);
            foreach (var p in found) seen.TryAdd(p.centre, p);
        }
        var placed = IslandLayout.All(seed, source.InWorld.HandMade(seed)).ToDictionary(p => p.centre);
        foreach (var plan in seen.Values)
        {
            bool isHome = (plan.centre - home.centre).magnitude < 1f;
            var drawn = isHome ? home : plan;
            int n = drawn.GridPoints(out float step);
            var h = new float[n * n];
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) h[j * n + i] = drawn.Shape(drawn.centre + new Vector2(i * step - drawn.half, j * step - drawn.half), out _, out _, out _);
            });
            var (tall, wall, faces) = Cliffs(h, n, step, drawn.half);
            if (tall < Tall) continue;
            float near = float.MaxValue, sheer = faces.OrderBy(f => f.slope).ElementAt(faces.Count / 2).slope;
            int hop = 0;
            for (int t = 0; t < track.Count; t += 2)
                foreach (var f in faces)
                {
                    float d = World.Distance(track[t].at, drawn.centre + f.at);
                    if (d < near) (near, hop) = (d, track[t].hop);
                }
            placed.TryGetValue(plan.centre, out var p);
            var biome = isHome ? "home" : drawn.made is MadeGround ground ? ground.shape.recipe.biome.id : drawn.tall != null ? "forest island" : "other";
            string rock = biome == "home" ? "chalk" : biome.Contains(' ') || biome == "other" ? "its own" : CliffsKept.RockOf(biome);
            Console.WriteLine($"{seed}|{(isHome ? "home" : p?.key.ToString() ?? "-")}|{biome}|{rock}|{tall:0}|{wall:0}|{Mathf.Atan(sheer) * Mathf.Rad2Deg:0}|{near:0}|{hop}|{step:0.0}");
        }
        return 0;
    }

    static (float tall, float wall, List<(Vector2 at, float slope)> faces) Cliffs(float[] h, int n, float step, float half)
    {
        float most = 0f, wall = 0f;
        var faces = new List<(Vector2, float)>();
        float H(float x, float z)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((x + half) / step), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt((z + half) / step), 0, n - 1);
            return h[j * n + i];
        }
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int k = j * n + i;
                if (h[k] < -2f) continue;
                float u = (h[k + 1] - h[k - 1]) / (2f * step), v = (h[k + n] - h[k - n]) / (2f * step), s = Mathf.Sqrt(u * u + v * v);
                if (s < Steep) continue;
                wall += s * step * step;
                float x = i * step - half, z = j * step - half, ox = -u / s * step, oz = -v / s * step, lx = x, lz = z, tx = x, tz = z;
                for (int c = 0; c < 80 && H(lx, lz) > 0f && H(lx + ox, lz + oz) < H(lx, lz) - 0.9f * step; c++) (lx, lz) = (lx + ox, lz + oz);
                for (int c = 0; c < 80 && H(tx - ox, tz - oz) > H(tx, tz) + 0.9f * step; c++) (tx, tz) = (tx - ox, tz - oz);
                float tall = H(tx, tz) - Mathf.Max(0f, H(lx, lz));
                most = Mathf.Max(most, tall);
                if (tall >= Tall) faces.Add((new Vector2(x, z), s));
            }
        if (faces.Count > 400) faces = faces.Where((_, k) => k % (faces.Count / 400) == 0).ToList();
        return (faces.Count == 0 ? 0f : most, wall, faces);
    }
}
