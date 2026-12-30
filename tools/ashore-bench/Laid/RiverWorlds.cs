// What becomes of the ordinary islands' streams when the river rules are given them (#1756): `ashorelaid.dll river-streams <seed> ...` lists each world's islands that have running water, how many lines and how long; the longest said first. `river-worlds <folder> <seed> ...` gives them the rules and writes a line a river to <folder>/<seed>.tsv: whether it may be made and why not, whether one can walk it from the sea to its head, what breaks, and the seconds it takes.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class RiverWorlds
{
    static float Long(GorgePlan plan)
    {
        float sum = 0f;
        for (int k = 1; k < plan.river.Count; k++) sum += (plan.river[k].at - plan.river[k - 1].at).magnitude;
        return sum;
    }

    public static void Streams(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var clock = Stopwatch.StartNew();
            var source = MadeIslands.Use();
            var all = source.PlacedIn(seed);
            var lines = new List<(float most, string said)>();
            int cities = 0, small = 0;
            Parallel.ForEach(all, p =>
            {
                if (source.GrantOf(seed, p) == SiteGrant.City)
                {
                    lock (lines) cities++;
                    return;
                }
                if (p.recipe.radius < 90f)
                {
                    lock (lines) small++;
                    return;
                }
                var (shape, _) = source.SettledOf(seed, p);
                if (shape.rivers.Count == 0) return;
                var lengths = shape.rivers.Select(r => Long(r.plan)).OrderByDescending(x => x).ToList();
                lock (lines) lines.Add((lengths[0], FormattableString.Invariant($"  {p.key} {p.recipe.biome.id} {p.recipe.form} r {p.recipe.radius:0} peak {p.recipe.peak:0} {(shape.gorge != null ? "gorge " : "")}lakes {shape.Water?.lakes.Count ?? 0}: {string.Join(" ", lengths.Take(8).Select(x => $"{x:0}"))}{(lengths.Count > 8 ? $" and {lengths.Count - 8} more" : "")}")));
            });
            Console.WriteLine($"world {seed}: {all.Count} islands, {cities} of cities, {small} too small, {lines.Count} with running water; {clock.Elapsed.TotalSeconds:0} s");
            foreach (var (_, said) in lines.OrderByDescending(l => l.most)) Console.WriteLine(said);
        }
    }

    public static void Rules(string folder, IEnumerable<int> seeds)
    {
        Directory.CreateDirectory(folder);
        foreach (int seed in seeds)
        {
            var clock = Stopwatch.StartNew();
            var source = MadeIslands.Use();
            var lines = new List<string>();
            var all = source.PlacedIn(seed).Where(p => p.recipe.radius >= 90f && source.GrantOf(seed, p) != SiteGrant.City).OrderByDescending(p => p.recipe.radius).ToList();
            Parallel.ForEach(Partitioner.Create(all, EnumerablePartitionerOptions.NoBuffering), p =>
            {
                List<string> said;
                try { said = One(source, seed, p); }
                catch (Exception e) { said = new List<string> { $"{seed}\t{p.key}\t{p.recipe.biome.id}\tfailed\t{e.GetType().Name} {e.StackTrace.Split('\n')[0].Trim()}" }; }
                lock (lines) lines.AddRange(said);
            });
            File.WriteAllLines(Path.Combine(folder, $"{seed}.tsv"), lines);
            Console.WriteLine($"world {seed}: {all.Count} islands looked at, {lines.Count} lines of water, {lines.Count(l => l.Contains("\tmade\t"))} made; {clock.Elapsed.TotalSeconds:0} s");
        }
    }

    static List<string> One(MadeIslands source, int seed, PlacedIsland p)
    {
        var (shape, sites) = source.SettledOf(seed, p);
        var to = new List<string>();
        if (shape.rivers.Count == 0) return to;
        float half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        new IslandPlan { half = half, radius = shape.recipe.radius }.GridPoints(out float step);
        var ground = new MadeGround(shape, half, step);
        var said = new List<(GorgePlan line, IslandRivers.Left why)>();
        var clock = Stopwatch.StartNew();
        var rivered = IslandRivers.Of(shape, sites, ground, said);
        double laid = clock.Elapsed.TotalSeconds;
        string head = $"{seed}\t{p.key}\t{p.recipe.biome.id}";
        foreach (var (line, why) in said)
            if (why != IslandRivers.Left.No) to.Add(FormattableString.Invariant($"{head}\tleft\t{why}\t{IslandRivers.Long(line):0}"));
        if (rivered == null) return to;
        clock.Restart();
        var made = new RiverMade(rivered.land, Color.black);
        double drawn = clock.Elapsed.TotalSeconds;
        for (int c = 0; c < rivered.land.courses.Count; c++)
        {
            var land = rivered.land;
            var course = land.courses[c];
            var mouth = course.steps.Last(s => s.level > 0.05f || s.Equals(course.steps[0]));
            var walk = RiverWalk.Of(land, made.things, Beside(land, mouth), Beside(land, course.steps[6]), 16f);
            to.Add(FormattableString.Invariant($"{head}\tmade\t{course.Length:0}\t{(walk.Found ? "walk" : "stuck")}\t{walk.seconds / 60f:0.0}\t{walk.waded:0}\t{course.steps[0].level:0.0}\t{course.falls.Count}\t{(course.falls.Count > 0 ? course.falls.Max(f => f.High) : 0f):0.0}\t{Leaks(land, course):0.000}\t{Moved(land, course, out float up):0.0}\t{up:0.0}\t{(c == 0 ? laid : 0.0):0.00}\t{(c == 0 ? drawn : 0.0):0.00}\t{mouth.at.x:0}:{mouth.at.y:0}\t{course.steps[^1].level:0.00}"));
        }
        return to;
    }

    static Vector2 Beside(RiverLand land, in RiverStep s)
    {
        var side = new Vector2(-s.way.y, s.way.x);
        foreach (float off in new[] { 1.2f, -1.2f, 2.2f, -2.2f, 3.5f, -3.5f })
        {
            var p = s.at + side * (off + Mathf.Sign(off) * s.half);
            var here = land.At(p);
            if (here.ground > 0.02f && here.Deep < 0.3f) return p;
        }
        return s.at;
    }

    static float Leaks(RiverLand land, RiverCourse course)
    {
        int asked = 0, leaks = 0;
        for (int k = 8; k < course.steps.Length - 8; k += 6)
        {
            var s = course.steps[k];
            if (s.sand > 0.2f || s.level < 0.4f || course.falls.Exists(f => Mathf.Abs(k - f.lip) < 14)) continue;
            for (int side = -1; side <= 1; side += 2)
            {
                float most = float.MinValue;
                for (float off = 0.4f; off < 7f; off += 0.6f) most = Mathf.Max(most, land.At(s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off))).ground - s.level);
                asked++;
                if (most <= 0f) leaks++;
            }
        }
        return asked == 0 ? 0f : leaks / (float)asked;
    }

    static float Moved(RiverLand land, RiverCourse course, out float up)
    {
        float down = up = 0f;
        for (int k = 0; k < course.steps.Length; k += 10)
            for (int n = -4; n <= 4; n++)
            {
                var p = course.steps[k].at + new Vector2(-course.steps[k].way.y, course.steps[k].way.x) * (n * 4f);
                float by = land.At(p).ground - land.before(p);
                (down, up) = (Mathf.Max(down, -by), Mathf.Max(up, by));
            }
        return down;
    }
}
