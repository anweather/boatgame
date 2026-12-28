using System;
using System.Collections.Generic;
using UnityEngine;

// How a crew first hears of a great city nobody at home has seen (-hear-of-the-cities): for each of the three (above the clouds, in the cave, under the sea) three signs, one in home's waters, one on the lived-in islands nearest the middle of the way (Tellers of them at most), one within sight of it, each a thing one sees, hears or holds and none a message. All are worked out from where the city stands and from the sea between (HeardSea: the islands, how far one sees over the round world, the wind that blows most, the currents), and none from a number of its own, so a city that is moved takes its signs with it. The star is the fire on the mountain's top, and only where it stands over the sea's edge from home's hill; farther off a kite's tail comes ashore instead. What the sea brings comes where the water runs most nearly from the city. The mark on each of those islands points straight at it. How far off a city gives itself away goes by the hour (SeenKm): the reef by day by the ribs that stand in the sea, at dusk by every bird that flies to them, at night by its lamps on the water; the flat mountain by its shape, and nearer by its smoke. On the way out to it from any shore one thing goes the same way by itself (Between: the game's own rule for what lies half way, HalfWay.Where): a kite with nobody at its string, a raft with its oar lashed and its lamp still warm, a line of fish; it lies half way to where the city is first seen, for that is the empty stretch, or half way to the city for a shore already within sight, and heads for the city and does nothing else. The mountain alone is seen so far off that a second stretch lies between its first sight and its foot: there a kite is down on the water and is hauled in by its string. The best way in has the wind that blows most behind it and no land across it. No dice (D2): a sum of the world, the same on every machine.
public enum HeardCity { AboveTheClouds, InTheCave, UnderTheSea }

public enum HeardAs { LowStar, KiteTail, EyelessFish, StrangeKnot, TiedHouse, LampWithALid, SilkenNet, FirstLight, StandingSmoke, StillSquare, StrayKite, WarmRaft, SwimmingLine, FallenKite }

public sealed class HeardIsle
{
    public long key;
    public Vector2 at;
    public float reach;
    public bool lived, great, stormy;
}

public sealed class HeardSea
{
    public int seed;
    public Vector2 home;
    public float homeHill;
    public readonly List<HeardIsle> isles = new();
    public Func<float, float> horizon;
    public Func<Vector2, Vector2> wind, current;
    public Func<HeardIsle, bool> lived = i => i.lived;
}

public sealed class HeardSign
{
    public HeardAs thing;
    public Vector2 at;
    public float toward, from, to, km, runsFrom;
    public long isle;

    public bool Shows(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return from <= to ? hour >= from && hour < to : hour >= from || hour < to;
    }
}

public sealed class CityHeard
{
    public HeardCity city;
    public Vector2 at, begins, stands;
    public HeardSign atHome, inSight;
    public HeardSign[] onTheWay;
}

public static class CitiesHeard
{
    public const float FireHigh = 3230f, DeckEye = 2.5f, StandingEye = 1.7f;
    public const float StarFrom = 19.5f, StarTo = 0f, HangsFrom = 6f, HangsTo = 18.5f;
    public const float MountainDrawnKm = 60f, SmokeKm = 9f, RibsKm = 5f, RoostKm = 12f, RoostFrom = 16f, RoostTo = 19.2f, GlowKm = 8f, FlatTopKm = 25f, DayFrom = 6f, LineClear = 900f, RibsFromMiddle = 1200f;
    public const float NearestKm = 3f, FarthestKm = 21f, StepKm = 3f, OpenWater = 500f;
    public const float FullRun = 0.5f, FarCounts = 0.3f, FacingCounts = 0.35f, AsideMost = 45f, CountsFarKm = 15f;
    public const float HalfWayFrom = 0.25f, HalfWayTo = 0.8f, MostAside = 0.4f;
    public const int Ways = 24, EveryDays = 4, Tellers = 6;
    public const long CityKey = -425;
    public const float GoesBy = 0.45f, KiteKm = 3.5f, EmptyLeastKm = 12f, Along = 0.5f, RaftKm = 2.5f, LampKm = 5f, FinsKm = 1.5f, LightsKm = 3f, LightsFrom = 17f, LightsTo = 6f;
    static readonly float[] swings = { 0f, 15f, -15f, 30f, -30f, 45f, -45f, 60f, -60f };

    public static CityHeard Of(HeardCity city, Vector2 at, HeardSea sea)
    {
        var way = Unwound(sea, at);
        var heard = new CityHeard { city = city, at = at, atHome = AtHome(city, at, sea), onTheWay = OnTheWay(city, at, sea) };
        var run = RunsIn(way, at, sea, StandsOff(city));
        heard.begins = World.Wrap(at - run * StandsOff(city));
        heard.stands = World.Wrap(at - run * RibsFromMiddle);
        heard.inSight = InSight(city, at, run, heard);
        return heard;
    }

    static Vector2 Unwound(HeardSea sea, Vector2 at) => World.Offset(sea.home, at);

    public static float Bearing(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    public static float StarReach(HeardSea sea, float eye) => sea.horizon(eye) + sea.horizon(FireHigh);

    public static bool StarOver(HeardSea sea, Vector2 eyeAt, float eye, Vector2 city) => World.Distance(eyeAt, city) <= StarReach(sea, eye);

    public static float StarUp(HeardSea sea, float eye, float away) => StarUp(sea.horizon, eye, away);

    public static float StarUp(Func<float, float> horizon, float eye, float away)
    {
        float one = horizon(1f), past = Mathf.Max(0f, away - horizon(eye));
        return Mathf.Atan((FireHigh - past * past / (one * one)) / away) * Mathf.Rad2Deg;
    }

    static HeardSign AtHome(HeardCity city, Vector2 at, HeardSea sea)
    {
        if (city == HeardCity.AboveTheClouds && StarOver(sea, sea.home, sea.homeHill + StandingEye, at))
            return new HeardSign { thing = HeardAs.LowStar, at = sea.home, toward = Bearing(Unwound(sea, at)), from = StarFrom, to = StarTo, km = StarReach(sea, sea.homeHill + StandingEye) / 1000f };
        var spot = WhereItComes(at, sea);
        var thing = city == HeardCity.AboveTheClouds ? HeardAs.KiteTail : city == HeardCity.InTheCave ? HeardAs.EyelessFish : HeardAs.StrangeKnot;
        return new HeardSign { thing = thing, at = spot, toward = Bearing(World.Offset(spot, at)), from = HangsFrom, to = HangsTo, km = World.Distance(sea.home, spot) / 1000f, runsFrom = Bearing(-sea.current(spot)) };
    }

    public static Vector2 WhereItComes(Vector2 city, HeardSea sea)
    {
        Vector2 best = sea.home, away = Unwound(sea, city).normalized;
        float most = float.NegativeInfinity;
        bool sure = false;
        for (int k = 0; k < Ways; k++)
            for (float km = NearestKm; km <= FarthestKm; km += StepKm)
            {
                float a = 2f * Mathf.PI * k / Ways;
                var out_ = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                var p = World.Wrap(sea.home + out_ * (km * 1000f));
                if (Open(p, sea) < OpenWater) continue;
                var runs = sea.current(p);
                bool fromTheCity = runs.sqrMagnitude > 1e-4f && Vector2.Angle(-runs, away) <= AsideMost;
                float worth = Vector2.Dot(runs, -away) / FullRun + FacingCounts * Vector2.Dot(out_, away) - FarCounts * km / CountsFarKm;
                if (fromTheCity == sure ? worth > most : fromTheCity) (most, best, sure) = (worth, p, fromTheCity);
            }
        return best;
    }

    static float Open(Vector2 p, HeardSea sea)
    {
        float open = float.PositiveInfinity;
        foreach (var i in sea.isles) open = Mathf.Min(open, World.Distance(i.at, p) - i.reach);
        return open;
    }

    public static bool HangsOn(HeardCity city, int seed, int day) => day > 0 && (day + seed + 2 * (int)city) % EveryDays == 0;

    static HeardSign[] OnTheWay(HeardCity city, Vector2 at, HeardSea sea)
    {
        var thing = city == HeardCity.AboveTheClouds ? HeardAs.TiedHouse : city == HeardCity.InTheCave ? HeardAs.LampWithALid : HeardAs.SilkenNet;
        return HalfWayIsles(at, sea).ConvertAll(i => new HeardSign { thing = thing, at = i.at, isle = i.key, toward = Bearing(World.Offset(i.at, at)), from = 0f, to = 24f, km = 0.1f }).ToArray();
    }

    public static float OffTheMiddle(Vector2 home, Vector2 city, Vector2 isle)
    {
        Vector2 way = World.Offset(home, city), off = World.Offset(home, isle);
        float whole = way.sqrMagnitude, share = Vector2.Dot(off, way) / whole;
        return share < HalfWayFrom || share > HalfWayTo ? float.PositiveInfinity : Mathf.Abs(share - 0.5f) + Mathf.Abs(off.x * way.y - off.y * way.x) / whole;
    }

    public static List<HeardIsle> HalfWayIsles(Vector2 at, HeardSea sea)
    {
        var fit = new List<(float off, HeardIsle isle)>();
        foreach (var i in sea.isles)
            if (!i.great && !i.stormy && OffTheMiddle(sea.home, at, i.at) is var off && !float.IsInfinity(off)) fit.Add((off, i));
        fit.Sort((a, b) => a.off != b.off ? a.off.CompareTo(b.off) : a.isle.key.CompareTo(b.isle.key));
        var told = new List<HeardIsle>();
        foreach (var (off, isle) in fit)
        {
            if (told.Count == Tellers || told.Count > 0 && off > MostAside) break;
            if (sea.lived(isle)) told.Add(isle);
        }
        return told;
    }

    public static HeardAs GoesThere(HeardCity city) => city == HeardCity.AboveTheClouds ? HeardAs.StrayKite : city == HeardCity.InTheCave ? HeardAs.WarmRaft : HeardAs.SwimmingLine;

    static float FirstSeenKm(HeardCity city) => city == HeardCity.AboveTheClouds ? MountainDrawnKm : city == HeardCity.InTheCave ? FlatTopKm : RoostKm;

    public static HeardSign[] Between(CityHeard heard, long from, Vector2 shore, HeardSea sea, float along = Along)
    {
        var way = World.Offset(shore, heard.at);
        float km = way.magnitude / 1000f, empty = km - FirstSeenKm(heard.city);
        var met = new List<HeardSign>();
        void HalfWayAlong(HeardAs thing, long key, Vector2 a, Vector2 b)
        {
            if (!HalfWay.Where(sea.seed, key, CityKey - (int)heard.city, a, b, p => Open(World.Wrap(p), sea), out var spot)) return;
            spot = World.Wrap(spot);
            bool flies = thing == HeardAs.StrayKite;
            met.Add(new HeardSign { thing = thing, at = spot, isle = from, toward = Bearing(World.Offset(spot, heard.at)), from = flies ? DayFrom : 0f, to = flies ? RoostTo : 24f, km = flies ? KiteKm : FinsKm });
        }
        if (km < EmptyLeastKm) return met.ToArray();
        bool unseen = empty >= EmptyLeastKm;
        var seen = shore + way * (unseen ? empty / km : 1f);
        HalfWayAlong(GoesThere(heard.city), from, shore, shore + World.Offset(shore, seen) * (2f * along));
        if (unseen && heard.city == HeardCity.AboveTheClouds) HalfWayAlong(HeardAs.FallenKite, from + 1, seen, shore + way);
        return met.ToArray();
    }

    public static float LampsLit(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return hour < 12f ? Mathf.Clamp01((LightsTo + 0.5f - hour) / 0.8f) : Mathf.Clamp01((hour - LightsFrom + 0.3f) / 0.8f);
    }

    public static float MetKm(HeardAs thing, float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        bool lights = hour >= LightsFrom || hour < LightsTo;
        return thing switch
        {
            HeardAs.StrayKite => hour >= DayFrom && hour < RoostTo ? KiteKm : 0f,
            HeardAs.WarmRaft => lights ? LampKm : RaftKm,
            HeardAs.SwimmingLine => lights ? LightsKm : FinsKm,
            HeardAs.FallenKite => hour >= DayFrom && hour < RoostTo ? FinsKm : 0.3f,
            _ => 0f,
        };
    }

    public static Vector2 GoesTo(HeardSign sign, double world)
    {
        double day = world / GameDay.Seconds;
        float gone = GoesBy * (float)((day - Math.Floor(day) - 0.5) * GameDay.Seconds), a = sign.toward * Mathf.Deg2Rad;
        return World.Wrap(sign.at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * gone);
    }

    static float StandsOff(HeardCity city) => 1000f * (city == HeardCity.AboveTheClouds ? MountainDrawnKm : city == HeardCity.InTheCave ? SmokeKm : RibsKm);

    static Vector2 RunsIn(Vector2 fromHome, Vector2 at, HeardSea sea, float length)
    {
        var wind = sea.wind(at);
        var run = wind.sqrMagnitude > 1e-4f ? wind.normalized : fromHome.normalized;
        foreach (float swing in swings)
            if (Turned(run, swing) is var tried && LineOpen(at, tried, length, sea)) return tried;
        return run;
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c + v.y * s, v.y * c - v.x * s);
    }

    static bool LineOpen(Vector2 at, Vector2 run, float length, HeardSea sea)
    {
        length = Mathf.Min(length, 20000f);
        foreach (var i in sea.isles)
        {
            var off = World.Offset(at, i.at);
            float back = Mathf.Clamp(-Vector2.Dot(off, run), 0f, length);
            if ((off + run * back).magnitude - i.reach < LineClear) return false;
        }
        return true;
    }

    public static bool SunBehindAtDawn(Vector2 run) => run.x < 0f;

    public static float SeenKm(HeardCity city, float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        bool day = hour >= DayFrom && hour < RoostTo;
        return city switch
        {
            HeardCity.AboveTheClouds => MountainDrawnKm,
            HeardCity.InTheCave => day ? FlatTopKm : 0f,
            _ => day ? hour >= RoostFrom ? RoostKm : RibsKm : GlowKm,
        };
    }

    static HeardSign InSight(HeardCity city, Vector2 at, Vector2 run, CityHeard heard)
    {
        float toward = Bearing(run);
        if (city == HeardCity.InTheCave) return new HeardSign { thing = HeardAs.StandingSmoke, at = heard.begins, toward = toward, from = 6f, to = 11f, km = SmokeKm };
        if (city == HeardCity.UnderTheSea) return new HeardSign { thing = HeardAs.StillSquare, at = heard.begins, toward = toward, from = 9.5f, to = 15f, km = RibsKm };
        bool dawn = SunBehindAtDawn(run);
        return new HeardSign { thing = HeardAs.FirstLight, at = heard.begins, toward = toward, from = dawn ? 5.6f : 16.6f, to = dawn ? 8f : 18.6f, km = MountainDrawnKm };
    }
}
