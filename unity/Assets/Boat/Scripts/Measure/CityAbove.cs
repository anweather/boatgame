using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// A great city pictured from above (-city-above <folder>): its middle, its market, its main gate and the places -city-above-at names, each slanting and straight down, at noon or the hour -city-stand-hour asks for, each picture taken on it, in fair weather held (C109: before, a fresh world's weather, half overcast at Tonos, dimmed it).
public static class CityAbove
{
    public const string Flag = "-city-above", OwnFolder = "city-above";
    const string AtFlag = "-city-above-at";
    const float High = 30f, Back = 25f, StraightDownBack = 0.5f, Settles = 6f, ReadyWithin = 120f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static readonly ViewWeather Weather = ViewWeather.Fair(2f, 0f);

    public static void HoldFair(Sky sky)
    {
        if (sky == null) return;
        int seed = sky.seed;
        sky.force = Weather.sky;
        sky.held = (at, into) => Weather.Hold(seed, at, into);
    }

    public static IEnumerator Pictures(CityScene c, string folder)
    {
        Directory.CreateDirectory(folder);
        CityStandMeasured.ToTheHour();
        HoldFair(SkyInScene.Handed.InScene);
        float until = GameClock.Time + ReadyWithin;
        while (GameClock.Time < until && (CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        foreach (var (name, at) in Places(c.Plan))
            foreach (var (view, back) in new[] { ("", Back), ("-down", StraightDownBack) })
            {
                if (Sailor.Mine == null) yield break;
                Hang(c, at, back);
                CityStandMeasured.ToTheHour(Settles);
                for (var settle = MeasurerWait.Game(Settles); settle.MoveNext();) yield return settle.Current;
                string file = Path.Combine(folder, name + view + ".png");
                ScreenCapture.CaptureScreenshot(file);
                for (int k = 0; k < 5; k++) yield return null;
                Debug.Log(string.Format(Inv, "CITY ABOVE {0}{1}: {2}, the eye {3:0.0} m over the ground at {4:0},{5:0}", name, view, file, High, at.x, at.y));
            }
        Debug.Log("CITY ABOVE done");
    }

    static void Hang(CityScene c, Vector2 at, float back)
    {
        var inland = at - c.Plan.quay;
        if (inland.sqrMagnitude < 1f) inland = -c.Plan.seaward;
        inland.Normalize();
        var over = at - inland * back;
        CityStandMeasured.FlyTo(c.World(new Vector3(over.x, c.GroundLocal(at) + High, over.y)), c.World(new Vector3(at.x, c.GroundLocal(at), at.y)));
    }

    static List<(string name, Vector2 at)> Places(CityPlan p)
    {
        var places = new List<(string, Vector2)> { ("middle", p.centre), ("market", p.market) };
        if (p.wall != null && p.wall.gates.Count > 0)
        {
            var gate = p.wall.gates[0];
            foreach (var g in p.wall.gates) if (g.street != null && g.street.rank == RoadRank.Major) { gate = g; break; }
            places.Add(("gate", gate.at));
        }
        if (!(SwitchValue.After(AtFlag) is { } asked)) return places;
        foreach (var one in asked.Split(';'))
        {
            var parts = one.Split('@');
            if (parts.Length != 2) continue;
            var xz = parts[1].Split(',');
            places.Add((parts[0], p.market + new Vector2(float.Parse(xz[0], Inv), float.Parse(xz[1], Inv))));
        }
        return places;
    }
}
