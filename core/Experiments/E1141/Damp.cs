using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// A cloud base that follows the damp (600 m in damp air, 1200 m in dry) in the seed's own weather: what heights it takes, how fast it changes from place to place (a heap's base would tilt by it) and with time, and whether a low base says anything of the rain to come that a crew could act on.
public static class Damp
{
    public const float Low = 600f, High = 1200f, DampAt = 0.75f, DryAt = 0.3f;

    public static float BaseOf(float humidity) => Mathf.Lerp(High, Low, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DryAt, DampAt, humidity)));

    public static IEnumerable<string> Table()
    {
        var pace = PaceSettings.Default;
        var cases = (from seed in new[] { 1, 2 } from km in new[] { 25f, 50f } from k in Enumerable.Range(0, 8) select (seed, km, k)).ToArray();
        const int every = 60, minutes = 600;
        var humid = new float[cases.Length][];
        var storm = new float[cases.Length][];
        var across = new float[cases.Length][];
        Parallel.For(0, cases.Length, c =>
        {
            var (seed, km, k) = cases[c];
            var s = new WeatherCells.Systems();
            float a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad;
            var at = World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f;
            humid[c] = new float[minutes];
            storm[c] = new float[minutes];
            across[c] = new float[minutes];
            var way = WeatherCells.Steering(seed) * 8f;
            for (int i = 0; i < minutes; i++)
            {
                double now = pace.Weather(1200.0 + i * every);
                WeatherCells.Now(seed, now, pace, at, s, WeatherAhead.Near);
                var drift = new Vector2((float)(way.x * now % Sky.MapSize), (float)(way.y * now % Sky.MapSize));
                var l = WeatherCells.At(seed, at, drift, s).Seen;
                humid[c][i] = l.humidity;
                storm[c][i] = l.storm;
                across[c][i] = Mathf.Abs(BaseOf(WeatherCells.At(seed, at + new Vector2(3000f, 0f), drift, s).Seen.humidity) - BaseOf(l.humidity));
            }
        });
        var all = humid.SelectMany(x => x).OrderBy(x => x).ToArray();
        float Q(float[] v, float q) => v[Mathf.RoundToInt(q * (v.Length - 1))];
        yield return $"The damp (the weather map's humidity) at 16 places over the open sea, seeds 1 and 2, 10 hours of play each, once a minute: a tenth of the time under {Q(all, 0.1f):0.00}, half under {Q(all, 0.5f):0.00}, nine tenths under {Q(all, 0.9f):0.00}. The base it would give: {BaseOf(Q(all, 0.9f)):0} m, {BaseOf(Q(all, 0.5f)):0} m and {BaseOf(Q(all, 0.1f)):0} m.";
        var tilt = across.SelectMany(x => x).OrderBy(x => x).ToArray();
        yield return "";
        yield return $"The base's difference between two places 3 km apart (a heap's spacing): median {Q(tilt, 0.5f):0} m, nine tenths under {Q(tilt, 0.9f):0} m, at most {tilt[^1]:0} m.";
        yield return "";
        yield return "Is it a sign? Taking only the minutes with no storm there now, by the base's height, how often a storm (0.5 or more) comes in the next minutes:";
        yield return "";
        yield return "| the base | minutes | rain within 5 min | within 15 min | within 30 min |";
        yield return "|---|---|---|---|---|";
        foreach (var (from, to, name) in new[] { (0f, 700f, "under 700 m"), (700f, 1000f, "700 to 1000 m"), (1000f, 1300f, "1000 m or more"), (0f, 1300f, "any") })
        {
            int n = 0;
            var wet = new int[3];
            for (int c = 0; c < cases.Length; c++)
                for (int i = 0; i < minutes - 30; i++)
                {
                    float b = BaseOf(humid[c][i]);
                    if (storm[c][i] >= 0.1f || b < from || b >= to) continue;
                    n++;
                    int first = Enumerable.Range(1, 30).FirstOrDefault(m => storm[c][i + m] >= 0.5f, 99);
                    if (first <= 5) wet[0]++;
                    if (first <= 15) wet[1]++;
                    if (first <= 30) wet[2]++;
                }
            yield return $"| {name} | {n} | " + string.Join(" | ", wet.Select(w => $"{100f * w / Mathf.Max(n, 1):0}%")) + " |";
        }
    }
}
