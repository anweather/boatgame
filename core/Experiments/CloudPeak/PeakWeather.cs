// The weather at the mountain by the game's own sums (brief 312): how often there is a sea of cloud under the town, how the nets and the lift fare day by day, and how long before a storm reaches an island a watcher on the top could honestly tell it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PeakWeather
{
    static float Cloud(WeatherCells.Local l) => Mathf.Clamp01(Mathf.Max(l.overcast, Mathf.Max(l.storm, 0.85f * CloudPeakGround.Eased(0.4f, 0.75f, l.humidity))));

    public static void Days(int seed, int days = 60)
    {
        var (at, _, _) = PeakSights.Of(seed);
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var nets = new CloudPeakNets();
        var lift = new CloudPeakLift();
        float barrel = lift.WaterFor(2);
        int hours = 0, sea = 0, broken = 0, open = 0, storm = 0, rests = 0, longest = 0, running = 0, rode = 0, asked = 0;
        List<float> level = new(), thick = new(), damp = new();
        var blows = Vector2.zero;
        double hour = pace.DaySeconds / 24.0;
        for (int d = 0; d < days; d++)
            for (int h = 0; h < 24; h++)
            {
                var m = WeatherAhead.At(seed, at, WeatherAhead.DayBegins(d + 1, pace) + h * hour, pace, 0f, Sky.DefaultLatitude, s);
                hours++;
                thick.Add(m.local.overcast);
                damp.Add(m.local.humidity);
                blows += m.wind;
                if (m.storm > 0.5f) storm++;
                else if (m.local.overcast > 0.7f) sea++;
                else if (m.local.overcast > 0.25f) broken++;
                else open++;
                nets.Hour(Cloud(m.local), m.wind.magnitude, h);
                if (h is >= 7 and < 19 && h % 2 == 1)
                {
                    asked++;
                    if (nets.Ride(barrel)) rode++;
                }
                if (nets.Rests(barrel)) { rests++; running++; longest = Mathf.Max(longest, running); }
                else running = 0;
                level.Add(nets.cistern);
            }
        thick.Sort();
        damp.Sort();
        Console.WriteLine($"overcast there, from least to most by tenths: {string.Join(" ", Enumerable.Range(0, 11).Select(k => $"{thick[Mathf.Min(thick.Count - 1, k * thick.Count / 10)]:0.00}"))}; damp {string.Join(" ", Enumerable.Range(0, 11).Select(k => $"{damp[Mathf.Min(damp.Count - 1, k * damp.Count / 10)]:0.00}"))}; wind toward {PeakSights.Way(blows)}");
        string P(int n) => $"{100f * n / hours:0}%";
        Console.WriteLine($"world {seed}, {days} days of {pace.DaySeconds / 60:0} min at the mountain: a closed sea of cloud {P(sea)}, a broken one {P(broken)}, open sky with heaps {P(open)}, a storm over it {P(storm)}");
        Console.WriteLine($"lift: a barrel for two is {barrel:0} l; asked every other hour of the day it went {rode} times of {asked}, rested {P(rests)} of the time, at longest {longest / 24f:0.0} days; the cistern held {level.Average():0} l in the middle");
        Console.WriteLine($"  with no cloud at all and {asked / days} rides asked a day it rests after {CloudPeakNets.DryHoursTillRest(barrel, asked / (float)days) / 24f:0.0} days; the nets give {CloudPeakNets.Gives(1f, 8f):0} l an hour in thick cloud and wind, {CloudPeakNets.Gives(0.5f, 4f):0} in thin and slack");
    }

    static readonly string[] Wearings = { "a belt", "a closed sea of cloud", "a cap", "a banner", "nothing", "a storm" };

    static int Wears(in WeatherCells.Local l, Vector2 wind)
    {
        var w = MountainCloud.Wears(l.humidity, l.storm, l.rainSheet, wind);
        return l.storm > 0.5f ? 5 : l.overcast > 0.7f ? 1 : w.cap > 0.4f ? 2 : w.banner > 0.4f ? 3 : w.belt > 0.25f ? 0 : 4;
    }

    public static void Worn(int seeds = 6, int days = 60)
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        double hour = pace.DaySeconds / 24.0;
        for (int seed = 1; seed <= seeds; seed++)
        {
            var (at, _, _) = PeakSights.Of(seed);
            var counted = new int[Wearings.Length];
            for (int d = 0; d < days; d++)
                for (int h = 6; h <= 18; h++)
                {
                    var m = WeatherAhead.At(seed, at, WeatherAhead.DayBegins(d + 1, pace) + h * hour, pace, 0f, Sky.DefaultLatitude, s);
                    counted[Wears(m.local, m.wind)]++;
                }
            Console.WriteLine($"world {seed}, {days} days, the hours from 6 to 18: {string.Join(", ", Wearings.Select((w, k) => $"{w} {100f * counted[k] / counted.Sum():0}%"))}");
        }
    }

    public static void Ahead(int seed, int days = 40)
    {
        var (at, placed, _) = PeakSights.Of(seed);
        var pace = PaceSettings.Default;
        double hour = pace.DaySeconds / 24.0, from = WeatherAhead.DayBegins(2, pace);
        var near = placed.Where(p => World.Distance(at, p.centre) < 90000f && p.recipe.EstimatedLand > 100000f).OrderBy(p => World.Distance(at, p.centre)).Take(14).ToList();
        List<float> ahead = new(), rains = new(), raining = new();
        int storms = 0, unborn = 0;
        var s = new WeatherCells.Systems();
        foreach (var isle in near)
            foreach (var storm in WeatherAhead.Storms(seed, isle.centre, from, days * pace.DaySeconds, pace, 60.0))
            {
                storms++;
                double comes = storm.arrives + 20.0;
                WeatherCells.Now(seed, pace.Weather(comes), pace, isle.centre, s, 40000f);
                int key = Overhead(s, isle.centre);
                if (key == 0) { storms--; continue; }
                float seen = 0f;
                for (float back = 0f; back <= 30f; back += 0.25f)
                {
                    WeatherCells.Now(seed, pace.Weather(comes - back * hour), pace, isle.centre, s, 40000f);
                    if (!Found(s, key, out var disc) || disc.towers < 0.3f || World.Distance(at, disc.at) > 96000f) break;
                    seen = back;
                    if (disc.storm > 0.3f) rains.Add(back);
                }
                float rained = rains.Count > 0 ? rains.Max() : 0f;
                rains.Clear();
                raining.Add(rained);
                ahead.Add(seen);
                if (seen < 1f) unborn++;
            }
        ahead.Sort();
        raining.Sort();
        if (ahead.Count == 0) { Console.WriteLine("no storms"); return; }
        Console.WriteLine($"ahead: {storms} storms on {near.Count} islands in {days} days; a day is {pace.DaySeconds / 60:0} min; before it reached the island its tower could be watched from the top for {ahead[ahead.Count / 2]:0.0} hours in the middle case, {ahead[ahead.Count / 10]:0.0} at the tenth, {ahead[ahead.Count * 9 / 10]:0.0} at the ninth tenth; {unborn} told less than an hour ahead; already raining somewhere {(raining.Count > 0 ? raining[raining.Count / 2] : 0f):0.0} hours before in the middle case");
        var truth = new List<(float hours, float right)>();
        foreach (float h in new[] { 1f, 3f, 6f, 12f, 24f })
        {
            int right = 0, all = 0;
            foreach (var isle in near.Take(6))
                for (double t = from; t < from + days * pace.DaySeconds; t += 5 * hour)
                {
                    var now = WeatherAhead.At(seed, isle.centre, t, pace, 0f, Sky.DefaultLatitude, s);
                    var then = WeatherAhead.At(seed, isle.centre, t + h * hour, pace, 0f, Sky.DefaultLatitude, s);
                    all++;
                    if (now.local.overcast > 0.5f == then.local.overcast > 0.5f) right++;
                }
            truth.Add((h, right / (float)all));
        }
        Console.WriteLine("  saying only 'as it is now' of an island's cloud is right " + string.Join(", ", truth.Select(t => $"{100f * t.right:0}% at {t.hours:0} h")));
        var drift = WeatherCells.Steering(seed) * 8f;
        float track = drift.magnitude * (float)(pace.Weather(from + pace.DaySeconds) - pace.Weather(from));
        Console.WriteLine($"  the weather drifts {track / 1000f:0} km a day toward {PeakSights.Way(drift)}; what comes to an island is so far upwind of it a day before; the top sees cloud to {(WorldShapes.Now.Horizon(2400f) + WorldShapes.Now.Horizon(4000f)) / 1000f:0} km by the curve, {Mathf.Log(1f / Horizon.Noticed) * Air.ClearReach / 1000f:0} km by the clearest air");
    }

    static bool Found(WeatherCells.Systems s, int key, out Storms.Disc disc)
    {
        foreach (var site in s.sites)
        {
            disc = site.Own;
            if (disc.key == key && disc.towers > 0f) return true;
            disc = site.other;
            if (disc.key == key && disc.towers > 0f) return true;
        }
        disc = default;
        return false;
    }

    static int Overhead(WeatherCells.Systems s, Vector2 isle)
    {
        int key = 0;
        float best = 20000f;
        foreach (var site in s.sites)
            foreach (var disc in new[] { site.Own, site.other })
            {
                float off = World.Distance(disc.at, isle);
                if (disc.storm < 0.3f || off >= best) continue;
                best = off;
                key = disc.key;
            }
        return key;
    }
}
