using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

// The rule as built (#1619): the game's own FishingGrounds and Shoal.Near counted over seed 1's 20 by 20 km sea and along the experiment's runs, beside today's of before (every open square alike), with what a look for schools costs and the schools' two charts.
public static class Built
{
    const float Reach = 100f, Step = 50f;

    public sealed class Even : IFishingWater
    {
        readonly IFishingWater water;

        public Even(IFishingWater water) => this.water = water;

        public float Bed(Vector2 xz) => water.Bed(xz);

        public IReadOnlyList<string> Fish(Vector2 xz) => water.Fish(xz);

        public float Gathering(Vector2 xz) => 1f;
    }

    public static void Before(int worldSeed, Vector2 xz, float within, List<Shoal> into, List<IslandPlan> islands)
    {
        into.Clear();
        IslandPlan.Near(worldSeed, xz, within + 400f, islands);
        foreach (var plan in islands)
            foreach (var s in Shoal.Of(plan)) Add(into, xz, within, s);
        const float square = Shoal.Square;
        int i0 = Mathf.FloorToInt((xz.x - within) / square), i1 = Mathf.FloorToInt((xz.x + within) / square);
        int j0 = Mathf.FloorToInt((xz.y - within) / square), j1 = Mathf.FloorToInt((xz.y + within) / square);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int cell = worldSeed * 7919 + i * 92821 + j * 68917;
                if (Seeded.Shoal(cell, 1) > 0.34f) continue;
                var at = new Vector2((i + 0.15f + 0.7f * Seeded.Shoal(cell, 2)) * square, (j + 0.15f + 0.7f * Seeded.Shoal(cell, 3)) * square);
                bool overLand = false;
                foreach (var plan in islands) overLand |= (plan.centre - at).magnitude < plan.half + 60f;
                if (overLand) continue;
                float deep = 2.5f + 5f * Seeded.Shoal(cell, 4);
                Add(into, xz, within, new Shoal { seed = cell, kind = FishKind.Bait, home = new Vector3(at.x, -deep, at.y), range = 30f, bed = -200f });
                if (Seeded.Shoal(cell, 5) < 0.33f)
                    Add(into, xz, within, new Shoal { seed = cell + 1, kind = FishKind.Jack, home = new Vector3(at.x + 25f, -deep - 2f, at.y), range = 50f, bed = -200f, every = 50f + 40f * Seeded.Shoal(cell, 6), strikeFor = 20f });
            }
    }

    static void Add(List<Shoal> into, Vector2 xz, float within, Shoal s)
    {
        if ((new Vector2(s.home.x, s.home.z) - xz).magnitude - s.range <= within) into.Add(s);
    }

    public delegate void Look(int worldSeed, Vector2 xz, float within, List<Shoal> into, List<IslandPlan> islands);

    public static List<Shoal> Along(Look look, int seed, Vector2 a, Vector2 b)
    {
        var near = new List<Shoal>();
        var islands = new List<IslandPlan>();
        var met = new Dictionary<int, Shoal>();
        float length = (b - a).magnitude;
        for (float s = 0f; s <= length; s += Step)
        {
            var at = Vector2.Lerp(a, b, s / length);
            look(seed, at, Reach, near, islands);
            foreach (var q in near)
                if (!q.kind.hunter && q.bed <= -200f && (new Vector2(q.home.x, q.home.z) - at).magnitude <= Reach) met[q.seed] = q;
        }
        return met.Values.ToList();
    }

    public static List<Shoal> Sea(Look look, int seed, Vector2 lo, Vector2 hi)
    {
        const float tile = 500f;
        var near = new List<Shoal>();
        var islands = new List<IslandPlan>();
        var all = new Dictionary<int, Shoal>();
        for (float y = lo.y + tile * 0.5f; y < hi.y; y += tile)
            for (float x = lo.x + tile * 0.5f; x < hi.x; x += tile)
            {
                look(seed, new Vector2(x, y), tile * 0.71f, near, islands);
                foreach (var q in near)
                    if (!q.kind.hunter && q.bed <= -200f && q.home.x >= lo.x && q.home.x < hi.x && q.home.z >= lo.y && q.home.z < hi.y) all[q.seed] = q;
            }
        return all.Values.ToList();
    }

    public static double Cost(Look look, int seed, Vector2 a, Vector2 b)
    {
        var near = new List<Shoal>();
        var islands = new List<IslandPlan>();
        const int looks = 40000;
        for (int k = 0; k < looks; k++) look(seed, Vector2.Lerp(a, b, k / (looks - 1f)), 70f, near, islands);
        double best = double.MaxValue;
        using var self = Process.GetCurrentProcess();
        for (int run = 0; run < 5; run++)
        {
            self.Refresh();
            var from = self.TotalProcessorTime;
            for (int k = 0; k < looks; k++) look(seed, Vector2.Lerp(a, b, k / (looks - 1f)), 70f, near, islands);
            self.Refresh();
            best = Math.Min(best, (self.TotalProcessorTime - from).TotalMilliseconds / looks);
        }
        return best;
    }
}
