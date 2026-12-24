// A new world's first minutes said one by one (the brief of 2026-12-23, a better mix of weather): at the starting island until a crew of two has built its raft, on the way over, then at the village, with nothing hurried and the first trip's own wind blowing until the landing, what the sky is, the wind felt and the way it blows, and the storm in sight. `opening <from> <to> <minutes> [setting=value ...]`: a line a minute for each seed, then a table of how many of the seeds have each sky in each five minutes.
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public static class OpeningSaid
{
    const float Foggy = 0.3f, Wet = 0.3f, Whole = 0.5f, Torn = 0.235f, Veil = 0.5f, Blue = 0.3f, Low = 8f;
    static readonly string[] Winds = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
    static readonly string[] Skies = { "fog", "rain", "all grey", "broken overcast", "a high milky veil", "blue overhead", "blue with heaped clouds" };

    public static string Of(int from, int to, int minutes, string[] asked)
    {
        var sb = new StringBuilder();
        var counts = new int[(minutes + 4) / 5, Skies.Length];
        for (int seed = from; seed <= to; seed++)
        {
            var pace = EveningSkies.Paced(seed, asked);
            var home = IslandPlan.Home(seed);
            var wreck = IslandPlan.Wreck(seed);
            double puts = Ashore.RaftBuiltByTwo * 60.0, lands = puts + Ashore.FirstCrossing * 60.0;
            var systems = new WeatherCells.Systems();
            sb.Append($"\nseed {seed}\n");
            for (int minute = 0; minute < minutes; minute++)
            {
                double world = (minute + 0.5) * 60.0;
                var at = Vector2.Lerp(wreck.dockFrom, home.DockHead, Mathf.Clamp01((float)((world - puts) / (lands - puts))));
                float hour = pace.HourAt(world, 0f, at);
                var first = new WeatherHere.FirstBreeze { toward = home.DockHead - wreck.dockFrom, strength = IslandPlan.BreezeStrength, until = lands, gustStrikes = double.NaN };
                var n = WeatherHereNow.Of(new WeatherHereNow.Asked { seed = seed, at = at, world = world, weather = pace.Weather(world), hour = hour, latitude = Warmth.Latitude(at.y), drift = 1f, pace = pace, systems = systems, drivesSea = true, firstBreeze = first });
                int sky = SkyOf(n);
                counts[minute / 5, sky]++;
                float sun = Mathf.Asin(n.light.sunWay.y) * Mathf.Rad2Deg;
                string light = sun > Low ? "day" : sun < -Low ? "night" : "low sun";
                string storm = n.nearestStorm.any ? $"a storm {n.nearestStorm.km:0} km {Winds[Mathf.RoundToInt(n.nearestStorm.bearing / 45f) % 8]}" : "no storm in sight";
                float blows = Mathf.Repeat(Mathf.Atan2(-n.sea.windToward.x, -n.sea.windToward.y) * Mathf.Rad2Deg, 360f);
                string said = $"{light}, {Skies[sky]}; wind {n.sea.windStrength.ToString("0.0", CultureInfo.InvariantCulture)} from {Winds[Mathf.RoundToInt(blows / 45f) % 8]}; {storm}";
                sb.Append($"{minute,3} {(world < puts ? "beach  " : world < lands ? "sailing" : "village")} {said}\n");
            }
        }
        sb.Append($"\nof {to - from + 1} seeds' minutes, by five minutes: {string.Join(", ", Skies)}\n");
        for (int five = 0; five < counts.GetLength(0); five++)
        {
            int all = Enumerable.Range(0, Skies.Length).Sum(k => counts[five, k]);
            sb.Append($"{five * 5,3} to {five * 5 + 5,3}: {string.Join("  ", Enumerable.Range(0, Skies.Length).Select(k => $"{100.0 * counts[five, k] / all,3:0}%"))}\n");
        }
        return sb.ToString();
    }

    static int SkyOf(WeatherHereNow n)
    {
        var seen = n.sky.Seen;
        if (n.fog.look >= Foggy) return 0;
        if (n.rain >= Wet) return 1;
        if (seen.overcast >= Whole || seen.mid >= Veil) return 2;
        if (seen.overcast >= Torn) return 3;
        if (seen.high >= Veil) return 4;
        return EveningSkies.Cover(seen) < Blue ? 5 : 6;
    }
}
