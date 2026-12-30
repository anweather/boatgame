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
            var walk = RiverWalk.Of(land, made.things, Standing(land, course, course.steps.Length - 1, -2), Standing(land, course, 6, 2), 16f);
            to.Add(FormattableString.Invariant($"{head}\tmade\t{course.Length:0}\t{Goes(course, walk)}\t{walk.seconds / 60f:0.0}\t{walk.waded:0}\t{course.steps[0].level:0.0}\t{course.falls.Count}\t{(course.falls.Count > 0 ? course.falls.Max(f => f.High) : 0f):0.0}\t{Leaks(land, course):0.000}\t{Moved(land, course, out float up):0.0}\t{up:0.0}\t{(c == 0 ? laid : 0.0):0.00}\t{(c == 0 ? drawn : 0.0):0.00}\t{mouth.at.x:0}:{mouth.at.y:0}\t{course.steps[^1].level:0.00}\t{Where(land, course, walk)}"));
        }
        return to;
    }

    public static void Mouth(int seed, int key, int which, float share)
    {
        var source = MadeIslands.Use();
        var p = source.PlacedIn(seed).First(q => q.key == key);
        var (shape, sites) = source.SettledOf(seed, p);
        float half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        new IslandPlan { half = half, radius = shape.recipe.radius }.GridPoints(out float step);
        var land = IslandRivers.Of(shape, sites, new MadeGround(shape, half, step)).land;
        var course = land.courses[which];
        foreach (var t in new RiverThings(land, Color.black).life.trout.Take(400))
            if (land.Beside(new Vector2(t.home.x, t.home.z), which, out var by) && by.along > course.Length * share && by.along < course.Length * share + 60f) Console.WriteLine(FormattableString.Invariant($"{t.body} r{which}:{by.along:0.0}:{by.aside:0.0}"));
        for (float along = course.Length * share - 14f; along < Math.Min(course.Length, course.Length * share + 24f); along += 2f)
        {
            var s = course.At(along);
            Console.Write(FormattableString.Invariant($"{along,6:0} lvl {s.level,5:0.00} half {s.half:0.0} sand {s.sand:0.0} |"));
            for (float off = -12f; off <= 12f; off += 1.5f)
            {
                var h = land.At(s.at + new Vector2(-s.way.y, s.way.x) * off);
                Console.Write(FormattableString.Invariant($"{h.ground,6:0.0}{(h.Deep > 0f && h.level > -100f ? "~" : " ")}"));
            }
            Console.WriteLine();
        }
    }

    static Vector2 Standing(RiverLand land, RiverCourse course, int from, int by)
    {
        for (int k = from; k >= 0 && k < course.steps.Length && Math.Abs(k - from) < 900; k += by)
        {
            var s = course.steps[k];
            if (s.level < 0.12f) continue;
            var side = new Vector2(-s.way.y, s.way.x);
            foreach (float off in new[] { 0.6f, -0.6f, 1.2f, -1.2f, 2.2f, -2.2f, 3.5f, -3.5f })
            {
                var p = s.at + side * (off + Mathf.Sign(off) * s.half);
                var here = land.At(p);
                if (here.ground > 0.05f && here.Deep < 0.4f) return p;
            }
        }
        return course.steps[from].at;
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

    static string Goes(RiverCourse course, RiverWalk walk)
    {
        if (walk.Found) return "walk";
        int near = Enumerable.Range(0, course.steps.Length).OrderBy(k => (course.steps[k].at - walk.reached).sqrMagnitude).First();
        if (near < 24) return "walk";
        if (course.falls.Exists(f => near > f.lip - 8 && near < f.lip + 40)) return "fall";
        return course.steps[Math.Max(near - 8, 0)].steep > 0.15f ? "steps" : "stuck";
    }

    static string Where(RiverLand land, RiverCourse course, RiverWalk walk)
    {
        float middle = 0f, middleAt = 0f, side = 0f, sideAt = 0f, up = 0f, upAt = 0f, stuckAt = -1f;
        for (int k = 0; k < course.steps.Length; k += 10)
            for (int n = -4; n <= 4; n++)
            {
                var s = course.steps[k];
                var p = s.at + new Vector2(-s.way.y, s.way.x) * (n * 4f);
                float by = land.At(p).ground - land.before(p), at = k * RiverCourse.Every / course.Length;
                if (by > up) (up, upAt) = (by, at);
                if (n == 0 && -by > middle) (middle, middleAt) = (-by, at);
                if (n != 0 && -by > side) (side, sideAt) = (-by, at);
            }
        string stuck = "";
        if (!walk.Found && land.Reached(walk.reached))
        {
            int near = Enumerable.Range(0, course.steps.Length).OrderBy(k => (course.steps[k].at - walk.reached).sqrMagnitude).First();
            var s = course.steps[Math.Max(near - 8, 0)];
            var here = land.At(s.at);
            stuckAt = near * RiverCourse.Every / course.Length;
            float walls = 0f;
            foreach (float off in new[] { -6f, 6f }) walls = Mathf.Max(walls, Mathf.Abs(land.At(s.at + new Vector2(-s.way.y, s.way.x) * off).ground - s.level));
            stuck = FormattableString.Invariant($" steep {s.steep:0.00} fall {course.falls.Where(f => Math.Abs(f.lip - near) < 40).Select(f => f.High).DefaultIfEmpty(0f).Max():0.0} deep {here.Deep:0.0} level {s.level:0.0} walls {walls:0.0} off {(course.steps[near].at - walk.reached).magnitude:0.0}");
        }
        return FormattableString.Invariant($"middle {middle:0.0}@{middleAt:0.00} side {side:0.0}@{sideAt:0.00} up {up:0.0}@{upAt:0.00} stuck@{stuckAt:0.00}{stuck}");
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
