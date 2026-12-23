// The seed's own weather read for a boat (WeatherAhead, HurryWatch: the wind felt, the storm overhead and its size, whether one comes here within its signs' lead and what the hurried passage makes of it, how far one sees), on a grid of places and minutes shared by every crew of a seed, and the boats' pace in it: the core's measured speeds off the wind at each wind level (C70's table) with the way made good, or the oars' way straight into it (B354 to B357) where that is quicker, and none in a gale (B357).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public readonly struct SeaNow
{
    public readonly float level, size, see, sun;
    public readonly Vector2 toward;
    public readonly bool comes, overhead;
    public readonly Hurry.Why signs;

    public SeaNow(WeatherAhead.Moment m, bool overhead, float size, bool comes, Hurry.Why signs)
    {
        level = m.strength;
        see = Mathf.Min(m.see, Air.ReachIn(m.local.humidity) * Mathf.Log(5f));
        sun = m.sunHeight;
        toward = m.wind.sqrMagnitude > 1e-6f ? m.wind.normalized : Vector2.up;
        this.overhead = overhead;
        this.size = size;
        this.comes = comes;
        this.signs = signs;
    }
}

public sealed class EveningWeather
{
    public const float TowerSeen = 12000f;
    public static float Cell = 500f, WindCell = 1000f;
    public static double Every = 120.0, WindEvery = 240.0;

    public readonly int seed;
    readonly PaceSettings pace;
    readonly float cell, windCell;
    readonly double every, windEvery;
    readonly WeatherCells.Systems systems = new();
    readonly Dictionary<(int, int, int), SeaNow> read = new();
    readonly Dictionary<(int, int, int), WeatherAhead.Moment> winds = new();
    readonly Dictionary<(int, int, int), bool> storms = new();

    public EveningWeather(int seed, PaceSettings pace, float coarser = 1f)
    {
        cell = Cell * coarser;
        windCell = WindCell * coarser;
        every = Every * coarser;
        windEvery = WindEvery * coarser;
        this.seed = seed;
        this.pace = pace;
    }

    public SeaNow At(Vector2 place, double world)
    {
        int x = Mathf.RoundToInt(place.x / cell), y = Mathf.RoundToInt(place.y / cell), tick = (int)(world / every);
        if (read.TryGetValue((x, y, tick), out var now)) return now;
        var at = new Vector2(x * cell, y * cell);
        double t = tick * every;
        int lead = (int)(Mathf.Min(Storms.Weather.Lead(pace), HurryWatch.LooksFurthest) / every);
        bool overhead = StormAt(x, y, tick), comes = false;
        for (int k = 1; k <= lead && !comes; k++) comes = StormAt(x, y, tick + k) && !StormAt(x, y, tick + k - 1);
        now = new SeaNow(Wind(place, world), overhead, overhead ? WeatherAhead.SizeAt(seed, at, t, pace) : 0f, comes, !comes ? Hurry.Why.None : cell > Cell ? Hurry.Why.Storm : HurryWatch.Signs(seed, at, t, pace, 0f));
        return read[(x, y, tick)] = now;
    }

    WeatherAhead.Moment Wind(Vector2 place, double world)
    {
        var key = (Mathf.RoundToInt(place.x / windCell), Mathf.RoundToInt(place.y / windCell), (int)(world / windEvery));
        if (winds.TryGetValue(key, out var m)) return m;
        if (cell > Cell) return winds[key] = WithoutFog(new Vector2(key.Item1 * windCell, key.Item2 * windCell), key.Item3 * windEvery);
        return winds[key] = WeatherAhead.At(seed, new Vector2(key.Item1 * windCell, key.Item2 * windCell), key.Item3 * windEvery, pace, 0f, Sky.DefaultLatitude, systems);
    }

    const float OwnWindCell = 10000f;
    const double OwnWindEvery = 1800.0;
    readonly Dictionary<(int, int, int), (Vector2 own, float still)> ownWinds = new();

    (Vector2 own, float still) OwnWind(Vector2 place, double world)
    {
        var key = (Mathf.RoundToInt(place.x / OwnWindCell), Mathf.RoundToInt(place.y / OwnWindCell), (int)(world / OwnWindEvery));
        if (ownWinds.TryGetValue(key, out var had)) return had;
        var at = new Vector2(key.Item1 * OwnWindCell, key.Item2 * OwnWindCell);
        var own = WeatherCells.Wind(seed, at, Shared(at, (int)(key.Item3 * OwnWindEvery / every)), out float still, out _);
        return ownWinds[key] = (own, still);
    }

    WeatherAhead.Moment WithoutFog(Vector2 place, double world)
    {
        double t = pace.Weather(world);
        var s = Shared(place, (int)(world / every));
        var drifted = WeatherCells.Steering(seed) * 8f;
        var l = WeatherCells.At(seed, place, new Vector2((float)(drifted.x * t), (float)(drifted.y * t)), s);
        var (own, still) = OwnWind(place, world);
        float hour = pace.HourAt(world, 0f, place);
        var breeze = LandAndSeaBreeze.At(seed, place, hour, pace, l.overcast);
        var wind = LandAndSeaBreeze.Blow(own, RuiningStorm.Hushes(l.storm, place, s.ruin), breeze, still);
        return new WeatherAhead.Moment { world = world, weather = t, hour = hour, sunHeight = Sky.SunDirection(hour, Sky.DefaultLatitude).y, strength = WeatherHere.FeltStrength(wind, l, still), storm = l.storm, wind = wind, own = own, see = Fog.SeeFar(default, pace), local = l };
    }

    bool StormAt(int x, int y, int tick)
    {
        if (storms.TryGetValue((x, y, tick), out var over)) return over;
        var place = new Vector2(x * cell, y * cell);
        float storm = cell > Cell ? WeatherCells.At(seed, place, Vector2.zero, Shared(place, tick)).storm : Storms.Weather.Here(seed, place, tick * every, pace, 0f, systems);
        return storms[(x, y, tick)] = storm >= Storms.Weather.Over;
    }

    const float Block = 24000f;
    const int MostShared = 6000;
    readonly Dictionary<(int, int, int), WeatherCells.Systems> shared = new();

    WeatherCells.Systems Shared(Vector2 place, int tick)
    {
        var key = (Mathf.RoundToInt(place.x / Block), Mathf.RoundToInt(place.y / Block), tick);
        if (shared.TryGetValue(key, out var s)) return s;
        if (shared.Count > MostShared) shared.Clear();
        s = new WeatherCells.Systems();
        WeatherCells.Now(seed, pace.Weather(tick * every), pace, new Vector2(key.Item1 * Block, key.Item2 * Block), s, WeatherAhead.Near + Block);
        return shared[key] = s;
    }

    public int Unlike(int tries)
    {
        int unlike = 0;
        for (int k = 0; k < tries; k++)
        {
            int x = (k * 37) % 80 - 40, y = (k * 53) % 40 - 20, tick = k * 7 % 3000;
            var place = new Vector2(x * cell, y * cell);
            bool direct = Storms.Weather.Here(seed, place, tick * every, pace, 0f, systems) >= Storms.Weather.Over;
            if (direct != StormAt(x, y, tick)) unlike++;
        }
        return unlike;
    }

    public bool StormComes(Vector2 at, double world) => !double.IsNaN(WeatherKinds.Next(Storms.Weather, seed, at, world, 0f, pace, Mathf.Min(Storms.Weather.Lead(pace), HurryWatch.LooksFurthest), HurryWatch.LooksStep));

    public (bool comes, bool veil, bool tower) SignsAt(Vector2 place, double world)
    {
        var m = WeatherAhead.At(seed, place, world, pace, 0f, Sky.DefaultLatitude, systems);
        bool tower = false;
        for (int i = 0; i < Storms.Count(systems); i++) tower |= systems.sites[i].towers >= WeatherAhead.TowersAt && (systems.sites[i].at - place).magnitude < TowerSeen;
        return (StormComes(place, world), Mathf.Max(m.local.high, m.local.mid) >= WeatherAhead.SignAt, tower);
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
            return MadeGood(rows);
        }).ToArray();
    }

    public static Func<float, float, float> MadeGood(float[][] rows)
    {
        var offs = QuickRun.ReachOffs;
        return PassageStudy.MadeGoodTabled((level, off) =>
        {
            if (level < Levels[0]) return Passage.Between(offs, rows[0], off) * Mathf.Max(0f, level);
            for (int l = 1; l < Levels.Length; l++)
                if (level <= Levels[l]) return Mathf.Lerp(Passage.Between(offs, rows[l - 1], off), Passage.Between(offs, rows[l], off), level - Levels[l - 1]);
            return Passage.Between(offs, rows[^1], off);
        });
    }

    public static float MetresASecond(AskBoat boat, SeaNow sea, Vector2 heading)
    {
        if (sea.level >= Gale) return 0f;
        return Mathf.Max(Rowed(boat, sea), Sailed(boat, sea, heading));
    }

    public static float Rowed(AskBoat boat, SeaNow sea)
    {
        var oars = OarsKnots[(int)boat];
        int l = Mathf.Min((int)Mathf.Max(0f, sea.level), oars.Length - 2);
        return Mathf.Lerp(oars[l], oars[l + 1], sea.level - l) * Passage.MetresAKnot;
    }

    public static float Sailed(AskBoat boat, SeaNow sea, Vector2 heading) => sails.Value[(int)boat](sea.level, Vector2.Angle(heading, -sea.toward));
}
