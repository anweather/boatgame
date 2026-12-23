using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// #1601's measure: #1142's 171 storms (seeds 1 and 2, sixteen places of the open sea, ten hours each) in the game's own weather, as a crew at the place feels them (WeatherAhead.At, WeatherHere.Felt): how long before its rain a storm's wind comes, how far it turns and how fast it rises, for storms that came across the water and those that grew overhead; how much of the time a storm's wind blows there and at the village; and the raft and the ship sailed into it. Run: dotnet run -c Release --project core/Experiments/E1601 -- [passes] [raft] [ship].
public static class Program
{
    const double Coarse = 20.0, Fine = 4.0, Before = 700.0, After = 200.0, From = 1200.0, Span = 36000.0;
    const float RainFrom = 0.35f, Half = 0.5f;

    sealed class Pass
    {
        public string kind;
        public bool across;
        public double ahead, rise;
        public float turn;
    }

    static float Median(IEnumerable<double> v, double share = 0.5)
    {
        var a = v.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToArray();
        return a.Length == 0 ? float.NaN : (float)a[(int)Math.Round(share * (a.Length - 1))];
    }

    static Vector2[] Places() => (from km in new[] { 25f, 50f }
        from k in Enumerable.Range(0, 8)
        let a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad
        select World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f).ToArray();

    static float StormWind(WeatherCells.Local l) => Mathf.Max(l.blow, Mathf.SmoothStep(0f, 1f, l.storm / 0.75f));

    static WeatherCells.Local Local(int seed, Vector2 at, double t, PaceSettings pace, WeatherCells.Systems s)
    {
        WeatherCells.Now(seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
        return WeatherCells.At(seed, at, Vector2.zero, s);
    }

    static Pass Time(int seed, Vector2 at, double wetAt, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        int n = (int)((Before + After) / Fine) + 1;
        var l = new WeatherCells.Local[n];
        for (int i = 0; i < n; i++) l[i] = Local(seed, at, wetAt - Before + i * Fine, pace, s);
        int wet = (int)(Before / Fine);
        while (wet > 0 && l[wet - 1].storm >= RainFrom) wet--;
        if (wet == 0) return null;
        double T(int i) => wetAt - Before + i * Fine;
        Local(seed, at, T(wet), pace, s);
        float best = 0f, size = 0f, strong = 0f;
        for (int k = 0; k < Storms.Count(s); k++)
            foreach (var d in new[] { s.sites[k].Own, s.sites[k].other })
            {
                float w = Storms.Rain((d.at - at).magnitude, d.size) * d.storm;
                if (w <= best) continue;
                best = w;
                size = d.size;
                strong = d.storm;
            }
        int on = wet;
        while (on < n - 1 && StormWind(l[on]) < Half) on++;
        while (on > 0 && StormWind(l[on - 1]) >= Half) on--;
        int low = on, high = on;
        while (low > 0 && StormWind(l[low]) > 0.1f) low--;
        while (high < n - 1 && StormWind(l[high]) < 0.85f) high++;
        var before = WeatherAhead.At(seed, at, T(low), pace, 0f, Sky.DefaultLatitude, s);
        var after = WeatherAhead.At(seed, at, T(Mathf.Min(high + 2, n - 1)), pace, 0f, Sky.DefaultLatitude, s);
        var was = WeatherHere.Felt(SeaWeather.Default, before.wind, before.local, before.still, seed, before.weather, pace).windToward;
        var now = WeatherHere.Felt(SeaWeather.Default, after.wind, after.local, after.still, seed, after.weather, pace).windToward;
        return new Pass { kind = Storms.Kind(size), across = strong >= 0.9f, ahead = T(wet) - T(on), rise = T(high) - T(low), turn = Vector2.Angle(was, now) };
    }

    static void Passes(float lead)
    {
        var pace = PaceSettings.Default;
        pace[GustFront.Lead] = lead;
        var places = Places();
        var found = new List<Pass>[places.Length * 2];
        var village = new[] { World.HomeCentre, World.HomeCentre + new Vector2(pace[Storms.HomeKm] * 1000f, 0f), World.HomeCentre - new Vector2(pace[Storms.HomeKm] * 1000f, 0f), World.HomeCentre + new Vector2(0f, pace[Storms.HomeKm] * 1000f) };
        long samples = 0, wetN = 0, blown = 0, homeN = 0, homeBlown = 0;
        float homeMost = 0f;
        var gate = new object();
        Parallel.For(0, found.Length, q =>
        {
            int seed = q % 2 + 1;
            var at = places[q / 2];
            var s = new WeatherCells.Systems();
            var list = new List<Pass>();
            long mine = 0, wet = 0, blew = 0, home = 0, homeBlew = 0;
            float most = 0f;
            bool was = true;
            for (double t = From; t < From + Span; t += Coarse)
            {
                var l = Local(seed, at, t, pace, s);
                mine++;
                bool rains = l.storm >= Half;
                if (rains) wet++;
                if (StormWind(l) >= Half) blew++;
                if (rains && !was) list.Add(Time(seed, at, t, pace));
                was = rains;
                if (q / 2 >= village.Length) continue;
                float there = StormWind(Local(seed, village[q / 2], t, pace, s));
                home++;
                most = Mathf.Max(most, there);
                if (there > 0f) homeBlew++;
            }
            found[q] = list.Where(p => p != null).ToList();
            lock (gate)
            {
                samples += mine;
                wetN += wet;
                blown += blew;
                homeN += home;
                homeBlown += homeBlew;
                homeMost = Mathf.Max(homeMost, most);
            }
        });
        var all = found.SelectMany(x => x).ToList();
        Console.WriteLine($"the gust front {lead} m ahead: {all.Count} storms; rain {100.0 * wetN / samples:0.0}% of the time, a storm's wind {100.0 * blown / samples:0.0}%; in the village's waters {100.0 * homeBlown / homeN:0.00}% (at most {homeMost:0.00})");
        foreach (bool across in new[] { true, false })
            foreach (string k in new[] { "light", "middling", "great" })
            {
                var g = all.Where(p => p.across == across && p.kind == k).ToList();
                if (g.Count == 0) continue;
                Console.WriteLine($"  {k}, {(across ? "came across" : "grew overhead")} ({g.Count}): wind before the rain {Median(g.Select(p => p.ahead)):0} s ({Median(g.Select(p => p.ahead), 0.1):0} to {Median(g.Select(p => p.ahead), 0.9):0}), up in {Median(g.Select(p => p.rise)):0} s, turned {Median(g.Select(p => (double)p.turn)):0} degrees; a minute or more ahead {g.Count(p => p.ahead >= 60.0)} of {g.Count}");
            }
    }

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length == 0 || args.Contains("passes"))
        {
            Passes(0f);
            Passes(GustFront.Lead.byDefault);
        }
        foreach (string boat in new[] { "raft", "ship" })
            if (args.Contains(boat))
                foreach (var line in BoatsTrial.Table(boat == "ship")) Console.WriteLine(line);
    }
}
