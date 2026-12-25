using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A list of views for the game to take pictures of (T52, tools/views/views.mjs; the golden views' syntax, tools/check/golden-views.txt): a line a view, name hour place yaw pitch fov weather with near, the weather a list of key=value read here into what the view holds (the sky's fields, a storm in sight, a flash, fog, the wind, the world's radius, the detail, a rocking camera, a layer, the player flown there or the camera set, a view over 500 m marked high, a film of so many seconds, flown level along its yaw at so many metres a second, its day run by the world's clock so many times as fast, the hour where the eye is as the sky works it out in play (dayruns, W21), risen so many metres and down again over the film, turned at so many degrees a second, slid sideways at so many metres a second, its frames lossless, the game's clock held at so many hours (clock, X49: the effects at a late clock), a survey's drift over its island and its arrival before it) the sea's drawn waves written beside its picture, and the pictures it makes.
public sealed class ViewSpec
{
    public string name, place, yaw, with, near;
    public float hour, pitch, fov;
    public readonly Dictionary<string, float> sky = new();
    public bool storm;
    public float stormKm, stormBearing, stormSize;
    public bool line, lineGap, lineBare;
    public float lineKm, lineBearing, lineStrength = 0.9f;
    public bool flash, bolt, flashOff;
    public float flashKm, flashBearing;
    public float? fog, wind, windTo, worldKm, rock, aboard, film, fly, turn, slide, rise, arrive, dayRuns, clock;
    public int? detail;
    public float loose = 1f;
    public string layer = "all";
    public bool flown, swimmer, apart, high, noSea, again, drift, lossless, waves;
    public float? rogue;
    public float rogueAhead;
    public string cells;
    public Vector2 cellsAt;
    public float cellsSeconds;
    public float front;
    public string way;
    public int every = 1;

    public static readonly string[] CellDeeds = { "none", "fire", "wet" };

    public const float RockPeriod = 6f;
    public const int RockMoments = 3;

    public bool Rocks => rock is > 0f;

    public bool HasNear => with != "-" && with != "";

    public IEnumerable<string> Pictures()
    {
        int moments = Rocks ? RockMoments : 1;
        for (int m = 0; m < moments; m++)
        {
            string at = Rocks ? $"{name}-{m + 1}" : name;
            yield return at;
            if (apart && HasNear)
            {
                yield return at + "-without";
                yield return at + "-outline";
            }
        }
    }

    public float RockClock(int moment) => moment * RockPeriod / RockMoments;

    public const float FilmRate = 60f;

    public bool Films => film is > 0f || way != null;

    public int FilmFrames => Films ? (int)System.Math.Round(film.Value * FilmRate) : 0;

    public int ArriveFrames => Films && drift && arrive is > 0f ? (int)System.Math.Round(arrive.Value * FilmRate) : 0;

    public string FilmFolder => name + "-film";

    public string FilmFrame(int frame) => $"f{frame:0000}." + (lossless ? "png" : "jpg");

    public float TurnedBy(int frame) => turn is { } rate ? rate * frame / FilmRate : 0f;

    public bool Moves => fly != null || turn != null || slide != null || rise != null;

    public Vector3 FlownIn(int frame, float yaw)
    {
        if (fly == null && slide == null && rise == null) return Vector3.zero;
        float b = yaw * Mathf.Deg2Rad, d = (fly ?? 0f) * frame / FilmRate, s = (slide ?? 0f) * frame / FilmRate;
        return new Vector3(Mathf.Sin(b) * d + Mathf.Cos(b) * s, RisenBy(frame), Mathf.Cos(b) * d - Mathf.Sin(b) * s);
    }

    public float RisenBy(int frame)
    {
        if (rise is not { } up || FilmFrames < 2) return 0f;
        float t = frame / (FilmFrames - 1f);
        return up * 0.5f * (1f - Mathf.Cos(2f * Mathf.PI * t));
    }
}

public static class ViewList
{
    public static readonly string[] Columns = { "name", "hour", "place", "yaw", "pitch", "fov", "weather", "with", "near" };

    public static readonly string[] Withs = { "-", "figure", "beside", "palm", "sail", "mast", "torch", "poles", "poles-far" };

    public static readonly string[] Layers = { "all", "far", "near", "sea", "nosea" };

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static float Number(string s, string what)
    {
        if (!float.TryParse(s, NumberStyles.Float, Inv, out float f)) throw new System.FormatException($"{what}: not a number: {s}");
        return f;
    }

    static float WindLevel(string s, string what)
    {
        float level = Number(s, what);
        if (level < 0f || level > SeaWeather.MaxStrength) throw new System.FormatException(string.Format(Inv, "{0}: wind={1} is no level: 0 to {2}, where 2 is {3} m/s and 4 a gale of {4} m/s", what, s, SeaWeather.MaxStrength, SeaWeather.Speeds[2], SeaWeather.Speeds[4]));
        return level;
    }

    public static List<ViewSpec> Parse(string text)
    {
        var views = new List<ViewSpec>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            var f = line.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
            if (f.Length < 7) throw new System.FormatException($"a view needs at least 7 fields: {line}");
            var v = new ViewSpec
            {
                name = f[0],
                hour = Number(f[1], f[0] + "'s hour"),
                place = f[2],
                yaw = f[3],
                pitch = Number(f[4], f[0] + "'s pitch"),
                fov = Number(f[5], f[0] + "'s field of view"),
                with = f.Length > 7 ? f[7] : "-",
                near = f.Length > 8 ? f[8] : "-",
            };
            if (System.Array.IndexOf(Withs, v.with) < 0) throw new System.FormatException($"{v.name}: no such near thing: {v.with}");
            Weather(v, f[6]);
            views.Add(v);
        }
        return views;
    }

    static void Weather(ViewSpec v, string weather)
    {
        if (weather == "-") return;
        foreach (var part in weather.Split(','))
        {
            if (part.Length == 0) continue;
            int eq = part.IndexOf('=');
            if (eq < 0) throw new System.FormatException($"{v.name}: not key=value: {part}");
            string key = part.Substring(0, eq), value = part.Substring(eq + 1);
            switch (key)
            {
                case "storm": Storm(v, value); break;
                case "line": Line(v, value); break;
                case "linegap": v.lineGap = value != "0"; break;
                case "linebare": v.lineBare = value != "0"; break;
                case "flash" or "bolt": Flash(v, key, value); break;
                case "fog": v.fog = Number(value, v.name); break;
                case "wind": v.wind = WindLevel(value, v.name); break;
                case "windto": v.windTo = Number(value, v.name); break;
                case "world": v.worldKm = value == "flat" ? 0f : Number(value, v.name); break;
                case "loose": v.loose = Number(value, v.name); break;
                case "detail": v.detail = (int)Number(value, v.name); break;
                case "rock": v.rock = Number(value, v.name); break;
                case "film": v.film = Number(value, v.name); break;
                case "fly": v.fly = Number(value, v.name); break;
                case "dayruns": v.dayRuns = Number(value, v.name); break;
                case "clock": v.clock = Number(value, v.name); break;
                case "turn": v.turn = Number(value, v.name); break;
                case "slide": v.slide = Number(value, v.name); break;
                case "rise": v.rise = Number(value, v.name); break;
                case "waves": v.waves = value != "0"; break;
                case "png": v.lossless = value != "0"; break;
                case "drift": v.drift = value != "0"; break;
                case "arrive": v.arrive = Number(value, v.name); break;
                case "layer":
                    if (System.Array.IndexOf(Layers, value) < 0) throw new System.FormatException($"{v.name}: no such layer: {value}");
                    v.layer = value;
                    break;
                case "as":
                    if (value != "flown" && value != "camera" && value != "swimmer") throw new System.FormatException($"{v.name}: as=flown|swimmer|camera: {value}");
                    v.flown = value == "flown";
                    v.swimmer = value == "swimmer";
                    break;
                case "apart": v.apart = value != "0"; break;
                case "nosea": v.noSea = value != "0"; break;
                case "rogue": v.rogue = Number(value, v.name); break;
                case "rogueahead": v.rogueAhead = Number(value, v.name); break;
                case "again": v.again = value != "0"; break;
                case "aboard": v.aboard = Number(value, v.name); break;
                case "high": v.high = value != "0"; break;
                case "front": v.front = Number(value, v.name); break;
                case "cells": Cells(v, value); break;
                case "way" or "every": Way(v, key, value); break;
                default:
                    if (typeof(WeatherCells.Local).GetField(key) == null) throw new System.FormatException($"{v.name}: no such weather: {key}");
                    v.sky[key] = Number(value, v.name);
                    break;
            }
        }
    }

    static void Way(ViewSpec v, string key, string value)
    {
        if (key == "way") v.way = value;
        else v.every = Mathf.Max(1, (int)Number(value, v.name));
    }

    public static FilmWay Way(string text)
    {
        var points = new List<FilmWay.Point>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Split('#')[0].Replace('\t', ' ').Trim();
            if (line.Length > 0) points.Add(PointOf(line));
        }
        return new FilmWay(points);
    }

    static FilmWay.Point PointOf(string line)
    {
        var f = new List<string>(line.Split(' '));
        f.RemoveAll(word => word.Length == 0);
        if (f.Count < 5) throw new System.FormatException("a point is x y z speed hour: " + line);
        var p = new FilmWay.Point { at = new Vector3(Number(f[0], line), Number(f[1], line), Number(f[2], line)), speed = Number(f[3], line), hour = Number(f[4], line) };
        if (p.speed <= 0f) throw new System.FormatException("a point with no speed: " + line);
        for (int i = 5; i < f.Count; i++)
        {
            var kv = f[i].Split('=');
            string value = kv.Length == 2 ? kv[1] : "";
            switch (kv[0])
            {
                case "fov": p.fov = Number(value, line); break;
                case "lead": p.lead = Number(value, line); break;
                case "bank": p.bank = Number(value, line); break;
                case "look":
                    var n = value.Split(':');
                    if (n.Length != 3) throw new System.FormatException("look=x:y:z: " + line);
                    p.look = new Vector3(Number(n[0], line), Number(n[1], line), Number(n[2], line));
                    break;
                default: throw new System.FormatException($"no such word: {f[i]} in {line}");
            }
        }
        return p;
    }

    static void Storm(ViewSpec v, string value)
    {
        int at = value.IndexOf('@'), colon = value.IndexOf(':');
        if (at < 0 || colon < at) throw new System.FormatException($"{v.name}: storm=<km>@<bearing>:<size>: {value}");
        v.storm = true;
        v.stormKm = Number(value.Substring(0, at), v.name);
        v.stormBearing = Number(value.Substring(at + 1, colon - at - 1), v.name);
        v.stormSize = Number(value.Substring(colon + 1), v.name);
    }

    static void Line(ViewSpec v, string value)
    {
        int at = value.IndexOf('@'), colon = value.IndexOf(':');
        if (at < 0 || (colon >= 0 && colon < at)) throw new System.FormatException($"{v.name}: line=<km>@<bearing>[:<strength>]: {value}");
        v.line = true;
        v.lineKm = Number(value.Substring(0, at), v.name);
        v.lineBearing = Number(colon < 0 ? value.Substring(at + 1) : value.Substring(at + 1, colon - at - 1), v.name);
        if (colon >= 0) v.lineStrength = Number(value.Substring(colon + 1), v.name);
    }

    static void Flash(ViewSpec v, string key, string value)
    {
        v.flash = true;
        v.bolt = key == "bolt";
        if (value == "off")
        {
            v.flashOff = true;
            return;
        }
        int at = value.IndexOf('@');
        if (at < 0) throw new System.FormatException($"{v.name}: {key}=<km>@<bearing>|off: {value}");
        v.flashKm = Number(value.Substring(0, at), v.name);
        v.flashBearing = Number(value.Substring(at + 1), v.name);
    }

    static void Cells(ViewSpec v, string value)
    {
        var p = value.Split('@');
        var q = p.Length == 2 ? p[1].Split(':') : null;
        if (q == null || q.Length != 3 || System.Array.IndexOf(ViewSpec.CellDeeds, p[0]) < 0) throw new System.FormatException($"{v.name}: cells=none|fire|wet@<east>:<north>:<seconds>: {value}");
        v.cells = p[0];
        v.cellsAt = new Vector2(Number(q[0], v.name), Number(q[1], v.name));
        v.cellsSeconds = Number(q[2], v.name);
    }

    public static WeatherCells.Local Sky(ViewSpec v, float humidityIfNone)
    {
        object sky = new WeatherCells.Local();
        if (v.sky.Count == 0) typeof(WeatherCells.Local).GetField("humidity").SetValue(sky, humidityIfNone);
        foreach (var kv in v.sky) typeof(WeatherCells.Local).GetField(kv.Key).SetValue(sky, kv.Value);
        return (WeatherCells.Local)sky;
    }
}

public readonly struct ViewIsland
{
    public readonly Vector2 middle, away;

    ViewIsland(Vector2 middle, Vector2 away)
    {
        this.middle = middle;
        this.away = away;
    }

    public Vector2 Off(float metres) => middle + away * metres;

    public static bool Of(string kind, int seed, IslandPlan home, out ViewIsland island)
    {
        ViewIsland Toward(Vector2 middle) => new(middle, (home.village - middle).normalized);
        ViewIsland Forest(float side) => new(IslandPlan.Forest(seed).centre, IslandPlan.Forest(seed).tall.weather * side);
        island = kind switch
        {
            "home" => new ViewIsland(home.Anchor, home.villageWay),
            "forest" => Toward(IslandPlan.Forest(seed).centre),
            "wreck" => Toward(IslandPlan.Wreck(seed).centre),
            "forest-weather" => Forest(1f),
            "forest-lee" => Forest(-1f),
            _ => default,
        };
        return island.away != Vector2.zero;
    }
}
