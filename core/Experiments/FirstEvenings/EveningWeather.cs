// The seed's own weather read for a boat (WeatherAhead, HurryWatch: the wind felt, the storm overhead and its size, what a hurried passage stops for, how far one sees), on a grid of places and minutes shared by every crew of a seed, and the boats' pace in it: the core's measured speeds off the wind at each wind level (C70's table) with the way made good, or the oars' way straight into it (B354 to B357) where that is quicker, and none in a gale (B357).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public readonly struct SeaNow
{
    public readonly float level, storm, size, see, sun, hour, veil;
    public readonly Vector2 toward;
    public readonly Hurry.Why signs;

    public SeaNow(WeatherAhead.Moment m, float size, Hurry.Why signs)
    {
        level = m.strength;
        storm = m.storm;
        this.size = size;
        see = Mathf.Min(m.see, Air.ReachIn(m.local.humidity) * Mathf.Log(5f));
        sun = m.sunHeight;
        hour = m.hour;
        veil = Mathf.Max(m.local.high, m.local.mid);
        toward = m.wind.sqrMagnitude > 1e-6f ? m.wind.normalized : Vector2.up;
        this.signs = signs;
    }

    public bool Overhead => storm >= WeatherAhead.StormOverhead;
}

public sealed class EveningWeather
{
    public const float Cell = 500f;
    public const double Every = 120.0;

    public readonly int seed;
    readonly PaceSettings pace;
    readonly WeatherCells.Systems systems = new();
    readonly Dictionary<(int, int, int), SeaNow> read = new();

    public EveningWeather(int seed, PaceSettings pace)
    {
        this.seed = seed;
        this.pace = pace;
    }

    public SeaNow At(Vector2 place, double world)
    {
        var key = ((int)Mathf.Round(place.x / Cell), (int)Mathf.Round(place.y / Cell), (int)(world / Every));
        if (read.TryGetValue(key, out var now)) return now;
        var at = new Vector2(key.Item1 * Cell, key.Item2 * Cell);
        double t = key.Item3 * Every;
        var m = WeatherAhead.At(seed, at, t, pace, 0f, Sky.DefaultLatitude, systems);
        float size = m.storm >= WeatherAhead.StormOverhead ? WeatherAhead.SizeAt(seed, at, t, pace) : 0f;
        read[key] = now = new SeaNow(m, size, HurryWatch.Signs(seed, at, t, pace, 0f));
        return now;
    }
}

public static class BoatWay
{
    public const float Gale = 4f;
    static readonly float[] Levels = { 1f, 2f, 3f };
    static readonly float[][] OarsKnots = { new[] { 2.86f, 2.51f, 1.71f, 1.45f, 0f }, new[] { 4.07f, 3.74f, 3.18f, 2.52f, 0f }, new[] { 4.71f, 4.08f, 2.30f, 2.15f, 0f } };
    static readonly Lazy<Func<float, float, float>[]> sails = new(Read);

    static Func<float, float, float>[] Read()
    {
        var lines = File.ReadAllLines(Path.Combine(IslandsKeptInTheCore.Root(), "docs", "design", "studies", "C70", "speeds-seed1.txt"));
        var offs = QuickRun.ReachOffs;
        var all = lines.Select(l => float.Parse(l, CultureInfo.InvariantCulture) * Passage.MetresAKnot).ToArray();
        return Enumerable.Range(0, 3).Select(b =>
        {
            float[] Row(int l) => all.Skip((b * Levels.Length + l) * offs.Length).Take(offs.Length).ToArray();
            var rows = Enumerable.Range(0, Levels.Length).Select(Row).ToArray();
            return PassageStudy.MadeGoodTabled((level, off) =>
            {
                if (level < Levels[0]) return Passage.Between(offs, rows[0], off) * Mathf.Max(0f, level);
                for (int l = 1; l < Levels.Length; l++)
                    if (level <= Levels[l]) return Mathf.Lerp(Passage.Between(offs, rows[l - 1], off), Passage.Between(offs, rows[l], off), level - Levels[l - 1]);
                return Passage.Between(offs, rows[^1], off);
            });
        }).ToArray();
    }

    public static float MetresASecond(AskBoat boat, SeaNow sea, Vector2 heading)
    {
        if (sea.level >= Gale) return 0f;
        float off = Vector2.Angle(heading, -sea.toward);
        var oars = OarsKnots[(int)boat];
        int l = Mathf.Min((int)Mathf.Max(0f, sea.level), oars.Length - 2);
        float rowed = Mathf.Lerp(oars[l], oars[l + 1], sea.level - l) * Passage.MetresAKnot;
        return Mathf.Max(rowed, sails.Value[(int)boat](sea.level, off));
    }
}
