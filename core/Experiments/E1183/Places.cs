using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// #1183's questions of places: whether the start's own wind puts a dock, the first crossing, a landfall or a great city's quay in a hill's lee; how long a raft takes to get out of the deepest lee of each hill; and what becomes of a crew that lay behind a hill as a real storm of the seed's weather went over, its wind turning.
public static class Places
{
    public const float HeldSpeed = 15.4f;

    static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);

    static WindShadow Blown(SeaRound sea, Vector2 at, Vector2 toward, float level)
    {
        var s = sea.Near(at);
        s.Blow(toward, level, 1f, 1000.0);
        return s;
    }

    public static void Starts(int[] seeds)
    {
        var lines = new string[seeds.Length];
        Parallel.For(0, seeds.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            int seed = seeds[k];
            var sea = new SeaRound(seed);
            var way = sea.wreck.villageWay.normalized;
            float Share(Vector2 at) => Blown(sea, at, way, IslandPlan.BreezeStrength).At(at).share;
            var crossing = Enumerable.Range(0, 41).Select(i => Vector2.Lerp(sea.wreck.dockFrom, sea.home.DockHead, i / 40f)).Select(Share).ToList();
            string line = $"seed {seed}: the wind the game begins with blows toward {Bearing(way):0}; share of it at home's dock {Share(sea.home.DockHead):0.00}, the village {Share(sea.home.village):0.00}, the wreck's cay {Share(sea.wreck.centre):0.00}, the first crossing at least {crossing.Min():0.00}, the forest island's cove {Share(sea.forest.tall.landingWater):0.00}, the near isle {Share(IslandPlan.NearIsleCentre):0.00}";
            var ends = (float[])new[] { 45f, 90f, 135f, 180f, 225f, 270f, 315f, 360f }.Clone();
            line += "; home's dock by the way the wind blows: " + string.Join(" ", ends.Select(b => $"{b:0}:{Blown(sea, sea.home.DockHead, IslandPlan.Compass(b), 2f).At(sea.home.DockHead).share:0.00}"));
            var near = sea.cities.Where(c => c.plan.kind == IslandKind.High).OrderBy(c => World.Distance(c.plan.centre, World.HomeCentre)).First();
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var (_, plan) = IslandsKeptInTheCore.Settled(seed, placed.First(p => p.key == near.key), sites);
            var quay = near.plan.centre + plan.city.quayEnd;
            line += $"; the nearest hilly city ({near.theme}, {World.Distance(near.plan.centre, World.HomeCentre) / 1000f:0} km, {near.plan.peak:0} m): its quay lies toward {Bearing(plan.city.quayEnd):0} of it, {Share(quay):0.00}";
            lines[k] = line;
        });
        foreach (var l in lines) Console.WriteLine(l);
    }

    public static void Out(int[] seeds)
    {
        var all = new List<(float seconds, string line)>();
        Parallel.ForEach(seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, seed =>
        {
            var sea = new SeaRound(seed);
            var isles = sea.All.Where(p => WindShadow.Of(new IslandSeen(p), out _) && (World.Distance(p.centre, World.HomeCentre) < 25000f || sea.cities.Any(c => c.plan == p)));
            foreach (var isle in isles)
                foreach (float to in new[] { 0f, 45f, 90f, 135f })
                {
                    var way = IslandPlan.Compass(to);
                    WindShadow.Of(new IslandSeen(isle), out var hill);
                    var shadow = new WindShadow();
                    shadow.Lay(hill);
                    var w = RaftTrial.Blowing(2f, way);
                    shadow.Blow(way, 2f, 1f, 1000.0);
                    var h = shadow.hills[0];
                    var aside = new Vector2(-way.y, way.x);
                    foreach (float heights in new[] { Mathf.Max(5f, h.foot / h.reach), 8f, 10f })
                    {
                        var at = h.top + way * heights * h.reach;
                        float t = 0f, off = 0f;
                        while (t < 3600f)
                        {
                            shadow.Blow(way, 2f, 1f, 1000.0 + t);
                            var here = at + aside * off;
                            if (shadow.At(here).share >= 0.5f) break;
                            var wind = shadow.Wind(w.Wind, 1f, here);
                            float v = RaftWay.Speed(new Vector2(wind.x, wind.z), aside, true);
                            off += v * 2f;
                            t += 2f;
                        }
                        lock (all) all.Add((t, $"seed {seed}, a hill of {h.high:0} m {World.Distance(isle.centre, World.HomeCentre) / 1000f:0} km off{(isle == sea.home ? " (home)" : sea.cities.Any(c => c.plan == isle) ? " (a city)" : "")}, wind toward {to:0}, {heights:0.0} heights: {t:0} s, {off:0} m, half as wide {h.wide:0}"));
                    }
                }
        });
        all.Sort((a, b) => b.seconds.CompareTo(a.seconds));
        Console.WriteLine($"{all.Count} lees: out to half the wind, straight across it, in {all[all.Count / 2].seconds:0} s in the middle case, {all[all.Count / 20].seconds:0} s in the worst twentieth; {all.Count(a => a.seconds > 240f)} over four minutes");
        foreach (var (_, line) in all.Take(12)) Console.WriteLine("  " + line);
        foreach (var (_, line) in all.Where(a => a.line.Contains("(home)")).Take(4)) Console.WriteLine("  " + line);
    }

    sealed class Storm
    {
        public float high, calmed, size, over, turned, openMost, stayed, read, moved;
        public bool heldRead, heldStayed, heldMoved;
    }

    public static void ThroughStorms(int[] seeds, float hours)
    {
        var pace = PaceSettings.Default;
        var found = new List<Storm>();
        foreach (int seed in seeds)
        {
            var sea = new SeaRound(seed);
            var hills = sea.All.Where(p => WindShadow.Height(new IslandSeen(p)) >= 60f && World.Distance(p.centre, World.HomeCentre) > 12000f && World.Distance(p.centre, World.HomeCentre) < 70000f).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(24).ToList();
            Parallel.ForEach(hills, new ParallelOptions { MaxDegreeOfParallelism = 4 }, isle =>
            {
                var s = new WeatherCells.Systems();
                var near = sea.Near(isle.centre);
                bool was = true;
                for (double t = 1200.0; t < 1200.0 + hours * 3600.0; t += 30.0)
                {
                    WeatherCells.Now(seed, pace.Weather(t), pace, isle.centre, s, WeatherAhead.Near);
                    bool rains = WeatherCells.At(seed, isle.centre, Vector2.zero, s).storm >= 0.5f;
                    if (rains && !was)
                    {
                        var one = Through(seed, isle, near, t, pace, s);
                        lock (found) found.Add(one);
                    }
                    was = rains;
                }
            });
        }
        foreach (float least in new[] { 60f, 120f })
        foreach (string name in new[] { "light", "middling", "great" })
        {
            var g = found.Where(f => Storms.Kind(f.size) == name && f.high >= least).ToList();
            if (g.Count == 0) continue;
            float Middle(Func<Storm, float> of) => g.Select(of).OrderBy(x => x).ElementAt(g.Count / 2);
            Console.WriteLine($"{name}: {g.Count} storms over hills of {least:0} m and more; over {Middle(f => f.over):0} s, the wind turned {Middle(f => f.turned):0} degrees in the middle one, {g.Count(f => f.turned > 45f)} turned over 45; the open wind at most {Middle(f => f.openMost):0} m/s");
            Console.WriteLine($"   the most wind met lying in the old wind's lee, not moving {Middle(f => f.stayed):0} m/s, a sail left up stands in {g.Count(f => f.heldStayed)}; in the lee read for the storm's first wind, not moving {Middle(f => f.read):0} m/s, stands in {g.Count(f => f.heldRead)}; rowing after the lee as it turns {Middle(f => f.moved):0} m/s, stands in {g.Count(f => f.heldMoved)}; the wind met rowing after it is {Middle(f => f.calmed):0.00} of the open wind over the whole storm; in the open it stands in {g.Count(f => f.openMost <= HeldSpeed)}");
        }
    }

    static Storm Through(int seed, IslandPlan isle, WindShadow near, double begins, PaceSettings pace, WeatherCells.Systems s)
    {
        SeaWeather At(double t, out float size)
        {
            WeatherCells.Now(seed, pace.Weather(t), pace, isle.centre, s, WeatherAhead.Near);
            var l = WeatherCells.At(seed, isle.centre, Vector2.zero, s);
            var wind = WeatherCells.Wind(seed, isle.centre, s, out float still, out _);
            size = Mathf.Max(l.size, l.blowSize);
            return WeatherHere.Felt(SeaWeather.Default, wind, l, still, seed, pace.Weather(t), pace);
        }
        var shadow = new WindShadow();
        shadow.Lay(near.hills.Take(near.count).ToArray());
        Vector2 Spot(Vector2 way)
        {
            shadow.Blow(way, 3f, 1f, begins);
            int own = Array.FindIndex(shadow.hills, h => h.seed == isle.seed);
            var h = shadow.hills[own];
            return h.top + way.normalized * Mathf.Max(h.foot + 40f, 4.5f * h.reach);
        }
        var before = At(begins - 400.0, out _);
        double from = begins - 200.0;
        while (from < begins + 60.0 && At(from, out _).windStrength < before.windStrength + 0.5f) from += 5.0;
        var first = At(from + 10.0, out _);
        Vector2 stays = Spot(before.windToward), reads = Spot(first.windToward), rows = reads;
        var r = new Storm { high = WindShadow.Height(new IslandSeen(isle)) };
        float winds = 0f, shares = 0f;
        for (double t = from; t < from + 900.0; t += 5.0)
        {
            var w = At(t, out float size);
            if (t > begins + 60.0 && w.windStrength < 2.8f) break;
            r.size = Mathf.Max(r.size, size);
            r.over = (float)(t - from);
            r.turned = Mathf.Max(r.turned, Vector2.Angle(first.windToward, w.windToward));
            float speed = w.Wind.magnitude;
            r.openMost = Mathf.Max(r.openMost, speed);
            rows = rows + Vector2.ClampMagnitude(Spot(w.windToward) - rows, 5f * RaftWay.OarsAtThree);
            shadow.Blow(w.windToward, w.windStrength, 1f, t);
            r.stayed = Mathf.Max(r.stayed, speed * shadow.At(stays).share);
            r.read = Mathf.Max(r.read, speed * shadow.At(reads).share);
            r.moved = Mathf.Max(r.moved, speed * shadow.At(rows).share);
            winds += speed;
            shares += speed * shadow.At(rows).share;
        }
        r.calmed = shares / Mathf.Max(winds, 1f);
        r.heldStayed = r.stayed <= HeldSpeed;
        r.heldRead = r.read <= HeldSpeed;
        r.heldMoved = r.moved <= HeldSpeed;
        return r;
    }
}
