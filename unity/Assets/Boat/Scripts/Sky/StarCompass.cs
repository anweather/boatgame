using System.Collections.Generic;
using UnityEngine;

// The star compass (#1598, D15, GLOSSARY), with no engine: sixteen star groups a world, each told from the others by its shape (a lone star, a pair, three in a row, a tight cluster) and its colour (white, amber, red, or white with one star coloured), laid by the hour for home's latitude so each always rises or sets at its own place on the horizon: eight rise in the east through the dark, one of them setting again in the west before dawn, six more set in the west, and two skim the south one after the other; the north is the pole star's (NightStars). The seed says which group has which place, nudges its hour and its height, and keeps it clear of the scatter's bright stars (the clearest of its tries); the hours are the dark ones, the stars at half strength or more (Sky.NightSky). NightStars.All does not hold them: the sky draws them apart (#1599).
public static class StarCompass
{
    public enum Shape { Lone, Pair, Row, Cluster }

    public enum Hue { White, Amber, Red }

    public enum Way { East, West, EastAndWest, South }

    public struct GroupStar
    {
        public NightStars.Star star;
        public Hue hue;
    }

    public struct Kind
    {
        public Shape shape;
        public Hue rest, chief;
    }

    public struct Group
    {
        public Kind kind;
        public Way way;
        public Vector3 place;
        public GroupStar[] stars;

        public string Name => Said(kind);
    }

    public const int Count = 16, Rising = 7, Setting = 6, Skimming = 2;
    public const float DarkSun = -0.12f, LowFrom = 3f, LowTo = 20f, LowMiddle = 11.5f;
    public const float BothWaysBearing = 125.5f, NorthmostBearing = 43f, NorthNext = 56f, SouthLast = 112f, SkimBearing = 159.3f;
    public const float LastFromDawn = 0.67f, SkimFromMidnight = 2.77f;
    public const float HourNudge = 0.1f, HourNudgeMost = 0.25f, HeldHourNudgeMost = 0.15f, BearingNudge = 2.5f, BearingNudgeMost = 4.5f, EdgeNudge = 0.8f, HeldNudgeMost = 1.5f, BothNudgeMost = 2f, NorthNudgeMost = 1.2f;
    public const float PairApart = 1.1f, RowStep = 1.3f, ClusterFrom = 0.6f, ClusterTo = 0.95f;
    public const float LonePeak = 3.3f, PairPeak = 2.8f, RowPeak = 2.6f, ClusterPeak = 1.8f, ChiefPeak = 2.8f;
    public const float ClearOfBright = 4f, BrightShine = 2f, GroupsApart = 6f;
    public const int Tries = 40;
    const int Salt = 100, Draws = 8;

    public static readonly Kind[] Kinds = AllKinds();

    static Kind[] AllKinds()
    {
        var kinds = new List<Kind> { new Kind { shape = Shape.Lone, rest = Hue.Red, chief = Hue.Red } };
        foreach (var shape in new[] { Shape.Pair, Shape.Row, Shape.Cluster })
        {
            foreach (var hue in new[] { Hue.White, Hue.Amber, Hue.Red }) kinds.Add(new Kind { shape = shape, rest = hue, chief = hue });
            foreach (var hue in new[] { Hue.Amber, Hue.Red }) kinds.Add(new Kind { shape = shape, rest = Hue.White, chief = hue });
        }
        return kinds.ToArray();
    }

    public static Vector3 Tint(Hue hue) => hue switch
    {
        Hue.Amber => new Vector3(1f, 0.66f, 0.28f),
        Hue.Red => new Vector3(1f, 0.34f, 0.2f),
        _ => new Vector3(0.9f, 0.95f, 1f),
    };

    public static string Said(Kind kind)
    {
        string rest = kind.rest.ToString().ToLowerInvariant(), chief = kind.chief.ToString().ToLowerInvariant();
        bool one = kind.rest == kind.chief;
        return kind.shape switch
        {
            Shape.Lone => $"{Article(kind.chief)} {chief} star alone",
            Shape.Pair => one ? $"{Article(kind.rest)} {rest} pair" : $"a pair, one {rest} and one {chief}",
            Shape.Row => one ? $"three {rest} stars in a row" : $"three {rest} stars in a row, the middle one {chief}",
            _ => one ? $"{Article(kind.rest)} {rest} cluster" : $"{Article(kind.rest)} {rest} cluster round {Article(kind.chief)} {chief} star",
        };
    }

    static string Article(Hue hue) => hue == Hue.Amber ? "an" : "a";

    public static float HalfNight => 12f - Mathf.Acos(DarkSun / Mathf.Cos(NightStars.HomeLatitude * Mathf.Deg2Rad)) * Mathf.Rad2Deg / NightStars.DegreesAnHour;

    struct Berth
    {
        public Way way;
        public float bearing, hour, nudge, nudgeMost, hourNudgeMost;
    }

    static float DeclinationAt(float bearing) => Mathf.Asin(Mathf.Cos(bearing * Mathf.Deg2Rad) * Mathf.Cos(NightStars.HomeLatitude * Mathf.Deg2Rad)) * Mathf.Rad2Deg;

    static float HoursFromHighest(float bearing, float altitude)
    {
        float lat = NightStars.HomeLatitude * Mathf.Deg2Rad, dec = DeclinationAt(bearing) * Mathf.Deg2Rad;
        float c = (Mathf.Sin(altitude * Mathf.Deg2Rad) - Mathf.Sin(lat) * Mathf.Sin(dec)) / (Mathf.Cos(lat) * Mathf.Cos(dec));
        return Mathf.Acos(Mathf.Clamp(c, -1f, 1f)) * Mathf.Rad2Deg / NightStars.DegreesAnHour;
    }

    static Vector3 Placed(float declination, float highestHour)
    {
        var pole = NightStars.Pole(NightStars.HomeLatitude);
        var south = new Vector3(0f, pole.z, -pole.y);
        float dec = declination * Mathf.Deg2Rad;
        return NightStars.Turn((pole * Mathf.Sin(dec) + south * Mathf.Cos(dec)).normalized, pole, -NightStars.Turned(highestHour));
    }

    static float Draw(int seed, int group, int what) => Seeded.Stars(seed, Salt + group * Draws + what);

    static float Nudged(int seed, int group, int attempt, int what) => Seeded.Stars(seed, Salt + Count * Draws + (group * Tries + attempt) * 2 + what) * 2f - 1f;

    static int[] Order(int seed, int count, int what)
    {
        var order = new int[count];
        var keys = new float[count];
        for (int i = 0; i < count; i++)
        {
            order[i] = i;
            keys[i] = Draw(seed, i, what);
        }
        System.Array.Sort(keys, order);
        return order;
    }

    static List<Berth> Berths(int seed)
    {
        float both = HoursFromHighest(BothWaysBearing, LowMiddle), last = HalfNight - LastFromDawn;
        var berths = new List<Berth> { new Berth { way = Way.EastAndWest, bearing = BothWaysBearing, hour = 0f, nudge = EdgeNudge, nudgeMost = BothNudgeMost, hourNudgeMost = HeldHourNudgeMost } };
        var east = Order(seed, Rising, 0);
        for (int i = 0; i < Rising; i++)
            berths.Add(Side(Way.East, east[i], Rising, Mathf.Lerp(-both, last, (i + 1f) / Rising)));
        var west = Order(seed, Setting, 1);
        for (int i = 0; i < Setting; i++)
            berths.Add(Side(Way.West, west[i], Setting, Mathf.Lerp(both, -last, (i + 1f) / Setting)));
        for (int i = 0; i < Skimming; i++)
            berths.Add(new Berth { way = Way.South, bearing = SkimBearing, hour = i == 0 ? -SkimFromMidnight : SkimFromMidnight, nudge = EdgeNudge, nudgeMost = HeldNudgeMost, hourNudgeMost = HeldHourNudgeMost });
        return berths;
    }

    static Berth Side(Way way, int along, int count, float lowHour)
    {
        bool northmost = along == 0;
        float bearing = northmost ? NorthmostBearing : Mathf.Lerp(NorthNext, SouthLast, (along - 1f) / (count - 2f));
        float toHighest = HoursFromHighest(bearing, LowMiddle);
        return new Berth { way = way, bearing = bearing, hour = way == Way.East ? lowHour + toHighest : lowHour - toHighest, nudge = northmost ? EdgeNudge : BearingNudge, nudgeMost = northmost ? NorthNudgeMost : BearingNudgeMost, hourNudgeMost = HourNudgeMost };
    }

    public static Group[] Groups(int seed)
    {
        var bright = new List<Vector3>();
        foreach (var s in NightStars.Scatter(seed))
            if (s.Shine >= BrightShine) bright.Add(s.place);
        var berths = Berths(seed);
        var kinds = Order(seed, Count, 2);
        var groups = new Group[Count];
        for (int i = 0; i < Count; i++)
        {
            var b = berths[i];
            var place = Vector3.zero;
            float clearest = -1f;
            for (int t = 0; t < Tries && clearest < 1f; t++)
            {
                float wider = t / (Tries - 1f);
                var at = Placed(DeclinationAt(b.bearing + Mathf.Lerp(b.nudge, b.nudgeMost, wider) * Nudged(seed, i, t, 0)), b.hour + Mathf.Lerp(HourNudge, b.hourNudgeMost, wider) * Nudged(seed, i, t, 1));
                float clear = Clear(at, bright, groups, i);
                if (clear <= clearest) continue;
                clearest = clear;
                place = at;
            }
            var kind = Kinds[kinds[i]];
            groups[i] = new Group { kind = kind, way = b.way, place = place, stars = Stars(seed, i, kind, place) };
        }
        return groups;
    }

    static float Clear(Vector3 place, List<Vector3> bright, Group[] groups, int laid)
    {
        float clear = 1f;
        foreach (var s in bright) clear = Mathf.Min(clear, NightStars.Apart(place, s) / ClearOfBright);
        for (int i = 0; i < laid; i++) clear = Mathf.Min(clear, NightStars.Apart(place, groups[i].place) / GroupsApart);
        return clear;
    }

    static GroupStar[] Stars(int seed, int group, Kind kind, Vector3 place)
    {
        float round = Draw(seed, group, 3) * 360f;
        GroupStar At(float bearing, float away, float peak, Hue hue) => new GroupStar
        {
            star = new NightStars.Star { place = away == 0f ? place : NightStars.Away(place, bearing, away), peak = peak, width = NightStars.FigureWidth },
            hue = hue,
        };
        switch (kind.shape)
        {
            case Shape.Lone:
                return new[] { At(0f, 0f, LonePeak, kind.chief) };
            case Shape.Pair:
                return new[] { At(round, PairApart * 0.5f, PairPeak, kind.chief), At(round + 180f, PairApart * 0.5f, PairPeak, kind.rest) };
            case Shape.Row:
                return new[] { At(0f, 0f, RowPeak, kind.chief), At(round, RowStep, RowPeak, kind.rest), At(round + 180f, RowStep, RowPeak, kind.rest) };
        }
        int ring = Draw(seed, group, 4) < 0.5f ? 4 : 5;
        var stars = new GroupStar[ring + 1];
        stars[0] = At(0f, 0f, ChiefPeak, kind.chief);
        for (int k = 0; k < ring; k++)
            stars[k + 1] = At(round + k * 360f / ring, Mathf.Lerp(ClusterFrom, ClusterTo, Seeded.Stars(seed, Salt * 100 + group * Draws + k)), ClusterPeak, kind.rest);
        return stars;
    }
}
