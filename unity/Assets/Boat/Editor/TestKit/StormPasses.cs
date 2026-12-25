using System.Collections.Generic;
using UnityEngine;

// The storms that pass near a place (W20): over so many days of a seed's weather, how many storms' middles come within each of some distances of the village and of three other islands at its latitude, while the storm is overhead (from its first minute to its last, and not faded out turning round home), and how many are overhead at the place itself; with the home waters and the stormy seas each as set or switched off. For tools/measure/weather/weather.mjs passes and StormPassTests. Pure arithmetic from the seed and the pace.
public static class StormPasses
{
    public static readonly float[] Within = { 1000f, 3000f, 10000f };

    public struct Place
    {
        public string name;
        public Vector2 at;
    }

    public struct Row
    {
        public int seed;
        public string switches, place;
        public Vector2 at;
        public int[] passes;
        public int overhead;
    }

    public const float FromHomeAtLeast = 20000f;
    static readonly float[] Along = { 30000f, -30000f, 60000f, -60000f, 90000f, -90000f, 45000f, -45000f };
    const float LookFor = 8000f, Step = 10f, FadedBelow = 0.5f;

    public static List<Place> Places(int seed, PaceSettings pace)
    {
        var home = IslandPlan.Home(seed);
        var places = new List<Place> { new() { name = "village", at = home.DockHead } };
        var seas = Storms.SeasMiddle(seed, pace);
        var near = new List<IslandPlan>();
        foreach (float x in Along)
        {
            if (places.Count == 4) break;
            var target = home.centre + new Vector2(x, 0f);
            IslandPlan.Near(seed, target, LookFor, near);
            IslandPlan best = null;
            foreach (var p in near)
            {
                if (World.Distance(p.centre, home.centre) < FromHomeAtLeast || Storms.Seas(p.centre, seas, pace) > 0f) continue;
                if (best == null || (p.centre - target).sqrMagnitude < (best.centre - target).sqrMagnitude) best = p;
            }
            if (best == null || places.Exists(q => (q.at - best.centre).sqrMagnitude < 1f)) continue;
            places.Add(new Place { name = string.Format(System.Globalization.CultureInfo.InvariantCulture, "isle{0:+0;-0}km", x / 1000f), at = best.centre });
        }
        return places;
    }

    public static PaceSettings Switched(PaceSettings pace, bool homeWatersOff, bool stormySeasOff)
    {
        var p = pace;
        if (homeWatersOff)
        {
            p[Storms.HomeShare] = 1f;
            p[Storms.LaneShare] = 1f;
        }
        if (stormySeasOff) p[Storms.SeasShare] = 0f;
        return p;
    }

    public static string SwitchesSaid(bool homeWatersOff, bool stormySeasOff) =>
        homeWatersOff && stormySeasOff ? "both off" : homeWatersOff ? "home waters off" : stormySeasOff ? "stormy seas off" : "as set";

    public static int[] Passes(int seed, Vector2 place, double fromWorld, double seconds, PaceSettings pace)
    {
        var raised = new List<Storms.Raised>();
        float most = Within[Within.Length - 1];
        double clockFrom = Storms.Clock(pace.Weather(fromWorld), pace), clockTo = Storms.Clock(pace.Weather(fromWorld + seconds), pace);
        Storms.Raising(seed, pace.Weather(fromWorld), pace, place, most + 2f * Storms.Spacing, clockTo - clockFrom, 0.0, raised);
        var counts = new int[Within.Length];
        foreach (var r in raised)
        {
            float nearest = Nearest(r, place);
            for (int k = 0; k < Within.Length; k++)
                if (nearest <= Within[k]) counts[k]++;
        }
        return counts;
    }

    public static float Nearest(in Storms.Raised r, Vector2 place)
    {
        float nearest = float.MaxValue;
        for (float u = 0f; u <= r.over; u += Step)
        {
            var at = Storms.Along(r, r.overheadAt + u, out float fade);
            if (fade < FadedBelow) continue;
            nearest = Mathf.Min(nearest, World.Distance(at, place));
        }
        return nearest;
    }

    public static List<Row> Table(IEnumerable<int> seeds, double days, PaceSettings pace, bool overhead)
    {
        var rows = new List<Row>();
        foreach (int seed in seeds)
        {
            var places = Places(seed, pace);
            foreach (bool homeOff in new[] { false, true })
                foreach (bool seasOff in new[] { false, true })
                {
                    var p = Switched(pace, homeOff, seasOff);
                    double span = days * p.DaySeconds;
                    foreach (var place in places)
                        rows.Add(new Row
                        {
                            seed = seed,
                            switches = SwitchesSaid(homeOff, seasOff),
                            place = place.name,
                            at = place.at,
                            passes = Passes(seed, place.at, 0.0, span, p),
                            overhead = overhead ? WeatherAhead.Storms(seed, place.at, 0.0, span, p).Count : -1,
                        });
                }
        }
        return rows;
    }
}
