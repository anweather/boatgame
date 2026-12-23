// The rain over many seeds' high islands (#1543), none of them the three it was tuned on: which stay fit and keep a landing, how far the shore ring moves, how far a hair's difference in the ground it starts from grows, and with the readings asked for, how each way's relief and streams stand to today's.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Many
{
    static readonly Landform[] Wears = { Landform.Dome, Landform.Ridge, Landform.Caldera, Landform.Twins, Landform.Crescent };
    static readonly float[] Real = { 4.3f, 3.3f, 2.2f };

    sealed class One
    {
        public string line;
        public bool wasFit, fit;
        public int before, after;
        public double ring, twice, nudged;
        public float[][] relief = new float[3][];
        public float[] joined = new float[3];
        public int[] join20 = new int[3], all20 = new int[3];
    }

    public static void Run(int from, int to, bool readings)
    {
        var work = new List<IslandRecipe>();
        for (int seed = from; seed <= to; seed++)
            foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)))
                if (p.recipe.peak >= 40f && !p.recipe.Grown && Wears.Contains(p.recipe.form)) work.Add(p.recipe);
        var all = new One[work.Count];
        Parallel.For(0, work.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => all[k] = Look(work[k], readings));
        Console.WriteLine($"seeds {from} to {to}: {all.Length} high islands of {string.Join(", ", Wears)}");
        Console.WriteLine($"fit today {all.Count(o => o.wasFit)}, fit rained on {all.Count(o => o.fit)}; fit today and not after {all.Count(o => o.wasFit && !o.fit)}; landings {all.Sum(o => o.before)} before, {all.Sum(o => o.after)} after, fewer on {all.Count(o => o.after < o.before)}, more on {all.Count(o => o.after > o.before)}");
        Console.WriteLine($"the ring within 6 m of the shore moved by {all.Max(o => o.ring):0.######} m at most");
        Console.WriteLine($"made twice, apart by {all.Max(o => o.twice)} m; made from ground nudged by under 0.01 mm, apart by {all.Max(o => o.nudged):0.000} m at most, the median island's most {all.Select(o => o.nudged).OrderBy(x => x).ElementAt(all.Length / 2):0.000} m");
        foreach (var o in all.Where(o => o.wasFit && !o.fit)) Console.WriteLine("  unfit after: " + o.line);
        if (!readings) return;
        string[] ways = { "today", "ridges", "rain" };
        for (int w = 0; w < 3; w++)
        {
            float Mid(Func<One, float> f) => all.Select(f).OrderBy(x => x).ElementAt(all.Length / 2);
            int nearer = all.Count(o => Enumerable.Range(0, 3).Count(b => Mathf.Abs(o.relief[w][b] * 100f - Real[b]) < Mathf.Abs(o.relief[0][b] * 100f - Real[b])) >= 2);
            Console.WriteLine($"{ways[w]}: relief (median) {Mid(o => o.relief[w][0]) * 100:0.0} / {Mid(o => o.relief[w][1]) * 100:0.0} / {Mid(o => o.relief[w][2]) * 100:0.0}; nearer the real islands than today at two sizes or more on {nearer} of {all.Length}; streams from 0.2% of the land joining (median) {Mid(o => o.joined[w]) * 100:0}%, a larger share than today on {all.Count(o => o.joined[w] > o.joined[0])}; from 0.02 km2 {all.Sum(o => o.join20[w])} of {all.Sum(o => o.all20[w])} join");
        }
    }

    static One Look(IslandRecipe r, bool readings)
    {
        var shape = IslandMaker.Fitted(r, out _);
        r = shape.recipe;
        var rain = new RainTrial(shape, shape.Natural);
        var o = new One { line = r.Line() + " seed " + r.seed };
        IslandGround Ground(Vector2 p) => Program.GroundOf(shape, rain.Natural, p);
        o.wasFit = IslandCheck.Fit(shape);
        o.before = IslandCheck.Landings(shape).Count;
        o.after = IslandCheck.Landings(rain.Natural, Ground, r.Reach).Count;
        o.fit = o.after > 0;
        var again = new RainTrial(shape, shape.Natural);
        var nudged = new RainTrial(shape, shape.Natural, null, 1e-5);
        for (int k = 0; k < rain.change.Length; k++)
        {
            o.twice = Math.Max(o.twice, Math.Abs(rain.change[k] - again.change[k]));
            o.nudged = Math.Max(o.nudged, Math.Abs(rain.change[k] - nudged.change[k]));
        }
        float reach = r.OwnLandReach + 20f;
        for (float y = -reach; y < reach; y += 7f)
            for (float x = -reach; x < reach; x += 7f)
            {
                var p = new Vector2(x, y);
                if (shape.Inland(p, out _) < 6f) o.ring = Math.Max(o.ring, Mathf.Abs(rain.Natural(p) - shape.Natural(p)));
            }
        if (!readings) return o;
        for (int w = 0; w < 3; w++)
        {
            var ground = w == 2 ? rain.Natural : Program.Way(w, shape, Vector2.up);
            var read = Reading.Of(Relief.Of(ground, reach, Mathf.Max(3f, reach / 200f)));
            o.relief[w] = read.relief;
            o.joined[w] = read.joinedShare;
            var eight = Relief.Of(ground, reach, 8f);
            var s = new Streams(new Flood(eight.h, eight.width, eight.height, 8f), 20000f);
            o.join20[w] = s.all.Count(x => x.joins);
            o.all20[w] = s.all.Count;
        }
        return o;
    }
}
