// Where the near isle can stand (#1571, D55's way): near-isle-place [seeds] [reach] searches bearings and distances from the home island's middle for the place clearest of every island of seeds 1 to the count (the plan's own squares, the hand-made ones with home grown, the island maker's islands with the great cities' grown land, laid before the isle asks for room), and says for each bearing the first twelve hours' wind across the way out, the swell's nearest to dead ahead or astern, and how near the home lane passes.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class NearIslePlaceTool
{
    sealed class Seen
    {
        public int seed;
        public List<(Vector2 at, float reach, string what)> islands = new();
        public Vector2 city;
        public bool lane;
    }

    static float Off(float a, float b)
    {
        float d = Mathf.Abs(Mathf.DeltaAngle(a, b));
        return Mathf.Min(d, 180f - d);
    }

    static Seen Look(int seed)
    {
        var s = new Seen { seed = seed };
        var world = new IslandWorld(new IslandOptions(homeGrown: true));
        s.islands.Add((world.Home(seed).centre, world.Home(seed).half, "home"));
        s.islands.Add((world.Wreck(seed).centre, world.Wreck(seed).half, "the wreck cay"));
        s.islands.Add((world.Forest(seed).centre, world.Forest(seed).half, "the forest island"));
        s.islands.Add((IslandPlan.ValleyCentre, IslandPlan.ValleyReach, "the valley isle"));
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
            {
                var p = i == 0 && j == 0 ? null : IslandPlan.OfSquare(seed, i, j);
                if (p != null && !IslandPlan.Crowds(world.ForestCentre(seed), p) && !IslandPlan.CrowdsValley(p)) s.islands.Add((p.centre, p.half, $"the plan's square {i},{j}"));
            }
        var avoid = world.HandMade(seed);
        avoid.RemoveAll(a => new Vector2(a.x, a.y) == IslandPlan.NearIsleCentre);
        var placed = IslandLayout.All(seed, avoid);
        var sites = WorldSites.Make(seed, placed);
        foreach (var p in placed)
            if (World.Distance(p.centre, World.HomeCentre) < 30000f) s.islands.Add((p.centre, p.recipe.LandReach, $"the maker's island {p.key}"));
        float best = float.MaxValue;
        foreach (var key in sites.cityKeys)
        {
            var at = sites.CentreOf(key);
            float d = World.Distance(at, World.HomeCentre);
            if (d >= best) continue;
            best = d;
            s.city = at;
            s.lane = true;
        }
        return s;
    }

    public static int Run(string[] args)
    {
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 60;
        float reach = args.Length > 2 ? float.Parse(args[2]) : IslandPlan.NearIsleReach;
        var all = new Seen[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, k => all[k] = Look(k + 1));
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        var dock = IslandPlan.Home(1).DockHead;
        var winds = new List<(float from, float level, float swell)>();
        for (int m = 0; m <= 12 * 60; m += 5)
        {
            var moment = WeatherAhead.At(1, dock, m * 60.0, pace, 0f, Sky.DefaultLatitude, systems);
            winds.Add((IslandPlan.BearingOf(-moment.own), WeatherCells.Strength(moment.own.magnitude), IslandPlan.BearingOf(-SeaWaves.FarSwell(1, m * 60.0).toward)));
        }
        Console.WriteLine($"reach {reach:0} m, seeds 1 to {seeds}; clear is the least over the seeds, short the seeds under 250 m");
        var rows = new List<(float bearing, float away, float clear, int shortOf, float twenty, string by, float lane, int laneNear)>();
        for (float bearing = 0f; bearing < 360f; bearing += 5f)
            for (float away = 5000f; away <= 8000f; away += 100f)
            {
                var at = World.HomeCentre + IslandPlan.Compass(bearing) * away;
                float clear = float.MaxValue, twenty = float.MaxValue, lane = float.MaxValue;
                int shorts = 0, near = 0;
                string by = "", shortSeeds = "";
                foreach (var s in all)
                {
                    float c = float.MaxValue;
                    string what = "";
                    foreach (var o in s.islands)
                    {
                        float d = World.Distance(o.at, at) - o.reach - reach;
                        if (d < c) { c = d; what = o.what; }
                    }
                    if (c < clear) { clear = c; by = $"seed {s.seed}: {what}"; }
                    if (s.seed <= 20) twenty = Mathf.Min(twenty, c);
                    if (c < 250f)
                    {
                        shorts++;
                        shortSeeds += $" {s.seed}";
                    }
                    if (!s.lane) continue;
                    float off = new HomeLaneEnds(World.HomeCentre, s.city, true).Off(at);
                    lane = Mathf.Min(lane, off);
                    if (off < reach + 250f) near++;
                }
                rows.Add((bearing, away, clear, shorts, twenty, shorts > 0 && shorts <= 5 ? $"{by} (short:{shortSeeds})" : by, lane, near));
            }
        foreach (var g in rows.GroupBy(r => r.bearing))
        {
            float allWind = 0f, across = 0f, swell = 90f;
            foreach (var (from, level, s) in winds)
            {
                swell = Mathf.Min(swell, Off(g.Key, s));
                if (level < 0.5f) continue;
                allWind += level;
                if (Off(g.Key, from) >= 45f) across += level;
            }
            var b = g.OrderBy(r => r.shortOf).ThenByDescending(r => r.clear).First();
            var seven = g.First(r => Mathf.Abs(r.away - 7000f) < 1f);
            Console.WriteLine($"{g.Key,4:0} deg | wind across {across / Mathf.Max(allWind, 1e-3f):0.00} swell off {swell,3:0} | best {b.away:0} m: clear {b.clear:0} (1-20 {b.twenty:0}), {b.shortOf} short, {b.by}; lanes within {b.laneNear} | at 7000: {seven.clear:0} (1-20 {seven.twenty:0}), {seven.shortOf} short, {seven.by}, lanes within {seven.laneNear}");
        }
        foreach (var r in rows.Where(r => Mathf.Abs(Mathf.DeltaAngle(r.bearing, 340f)) <= 5f && r.away >= 6800f && r.away <= 7600f).OrderBy(r => r.shortOf).ThenByDescending(r => r.twenty))
            Console.WriteLine($"  near 340: {r.away:0} m at {r.bearing:0}: {r.shortOf} short, clear {r.clear:0} (1-20 {r.twenty:0}), {r.by}; home lanes within {r.laneNear}");
        return 0;
    }
}
