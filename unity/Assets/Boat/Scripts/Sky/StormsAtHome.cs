using System.Collections.Generic;
using UnityEngine;

// Ordinary storms over the home waters (#1706, -storms-at-home, off): every few evenings one of the fronts the weather already sends over home (WeatherCells.Pressures) brings a storm with it. Which fronts is worked out from the world's start on, never rolled: each front that crosses the village deep enough, the cold one of a low's two where both come, at least Apart after the last storm and none before FirstAfter. The storm breaks in the evening nearest the front's own hour (EveningFrom to EveningTo), so that the village readies by daylight and mends at first light. It is one disc (Storms.Disc, WeatherCells.Systems.home) that comes in downwind at Speed, of an ordinary size, over the village in six to eight minutes. Its signs, in order: wisps a day before (CirrusLead), the high veil, a swell, the birds in, the village's gong (HomeStorm), the grey veil, the wall of cloud. The great storm's are the other way about (RuiningStorm: a swell first, days before, under an open sky, and the birds gone out to sea), and once that one is begun no ordinary storm comes any more; one already on its way passes first, for Begin waits for it. A pure sum of the seed, the pace and the clock (D2).
public static class StormsAtHome
{
    public static readonly WeatherSetting On = new("stormsAtHome", 0f, 0f, 1f, "ordinary storms come over the home waters every few evenings, with the fronts (0 none; 1 when no number is given)", "at home {0:0}", 1f, bare: 1f);

    public const float Speed = 13f, LeastSize = 0.4f, MostSize = 0.6f, LeastDepth = 0.4f, FullDepth = 1f;
    public const float Apart = 19800f, FirstAfter = 4500f, SameLow = 4500f, EveningFrom = 17.5f, EveningTo = 21.5f;
    public const float CirrusLead = 1200f, HighLead = 1050f, SwellLead = 900f, BirdsLead = 720f, MidLead = 600f, TowersLead = 420f, Ramp = 120f, Track = 14000f, ComesFrom = 660f, SwellStays = 600f, BirdsStay = 60f, VeilStays = 150f;
    public const int KeysFrom = 0x38000000;
    const float LineFrom = -5000f, LineTo = 75000f, Steps = 240f, Chunk = 3600f, Near = 1000f;

    public struct Front
    {
        public double overheadAt, crosses;
        public float size, depth;
        public bool cold;
        public int key;

        public readonly float Over => 2f * Storms.Radius(size) / Speed;

        public readonly double Leaves => overheadAt + Over;
    }

    public struct Now
    {
        public bool on;
        public float since;
        public Front front;
        public Storms.Disc disc;
    }

    readonly struct Key : System.IEquatable<Key>
    {
        readonly int seed;
        readonly float day, hour, pace, sun, nights, fair;
        readonly double start;

        public Key(int seed, PaceSettings p) => (this.seed, day, hour, pace, sun, nights, fair, start) = (seed, p.dayMinutes, p.startHour, p.weatherPace, p[SunPace.Slow], p[SunPace.NightPace], p[FairStart.Minutes], p.weatherStart);

        public bool Equals(Key o) => seed == o.seed && day == o.day && hour == o.hour && pace == o.pace && sun == o.sun && nights == o.nights && fair == o.fair && start == o.start;

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => System.HashCode.Combine(seed, day, hour, pace, sun, System.HashCode.Combine(nights, fair), start);
    }

    sealed class Laid
    {
        public readonly List<(Front front, int low)> crossings = new();
        public readonly WeatherCells.Systems systems = new();
        public Dictionary<int, float> was = new(), next = new();
        public double readTo;
        public volatile Front[] fronts = System.Array.Empty<Front>();
        public double knownTo = double.NegativeInfinity;
    }

    const int MostKept = 64;
    static readonly Dictionary<Key, Laid> kept = new();

    public static bool Comes(PaceSettings pace) => pace[On] > 0f;

    public static Vector2 Village(int seed) => IslandsSeen.Home(seed).Village;

    static Laid Of(int seed, PaceSettings pace)
    {
        var key = new Key(seed, pace);
        lock (kept)
        {
            if (kept.TryGetValue(key, out var laid)) return laid;
            if (kept.Count >= MostKept) kept.Clear();
            return kept[key] = new Laid();
        }
    }

    public static Front[] Until(int seed, PaceSettings pace, double clock)
    {
        var laid = Of(seed, pace);
        lock (laid)
        {
            if (clock > laid.knownTo)
            {
                double to = (System.Math.Floor(clock / Chunk) + 1.0) * Chunk;
                Read(laid, seed, pace, to + SameLow + pace.DaySeconds);
                laid.fronts = Chosen(laid.crossings, to);
                laid.knownTo = to;
            }
            return laid.fronts;
        }
    }

    static void Read(Laid laid, int seed, PaceSettings pace, double to)
    {
        var village = Village(seed);
        var s = laid.systems;
        for (; laid.readTo <= to; laid.readTo += Steps)
        {
            WeatherCells.Pressures(seed, laid.readTo * pace.weatherPace, pace, village, s, Near);
            laid.next.Clear();
            for (int i = 0; i < s.lowCount; i++)
            {
                var low = s.lows[i];
                if (low.wobbleWarm == 0f && low.wobbleCold == 0f) continue;
                int id = (int)(low.wobbleWarm * 1000000f);
                WeatherCells.Lines(low, village - low.at, s.ahead, s.right, out float alongWarm, out float toWarm, out float alongCold, out float toCold);
                Line(laid, seed, pace, id * 2, low, alongWarm, toWarm, false);
                Line(laid, seed, pace, id * 2 + 1, low, alongCold, toCold, true);
            }
            (laid.was, laid.next) = (laid.next, laid.was);
        }
    }

    static void Line(Laid laid, int seed, PaceSettings pace, int id, in WeatherCells.Low low, float along, float off, bool cold)
    {
        laid.next[id] = off;
        if (off > 0f || !laid.was.TryGetValue(id, out float before) || before <= 0f || low.depth < LeastDepth || along < LineFrom || along > LineTo) return;
        double crosses = laid.readTo - Steps * (off / (off - before));
        var front = new Front { crosses = crosses, depth = low.depth, cold = cold, size = Mathf.Lerp(LeastSize, MostSize, Mathf.InverseLerp(LeastDepth, FullDepth, low.depth)), key = KeysFrom | (id & 0x07ffffff) };
        front.overheadAt = Evening(seed, pace, crosses);
        laid.crossings.Add((front, id >> 1));
    }

    static double Evening(int seed, PaceSettings pace, double clock)
    {
        double World(double at) => pace.WorldAt(at * pace.weatherPace);
        var village = Village(seed);
        double days = pace.DaysAt(World(clock), 0f, village), whole = System.Math.Floor(days), best = double.NaN;
        for (int k = -1; k <= 1; k++)
        {
            double near = System.Math.Max(whole + k + EveningFrom / 24.0, System.Math.Min(whole + k + EveningTo / 24.0, days));
            if (double.IsNaN(best) || System.Math.Abs(near - days) < System.Math.Abs(best - days)) best = near;
        }
        return Storms.Clock(pace.Weather(pace.WorldOf(best, 0f, village)), pace);
    }

    static Front[] Chosen(List<(Front front, int low)> crossings, double to)
    {
        var fronts = new List<(Front front, int low)>(crossings);
        fronts.Sort((a, b) => a.front.crosses != b.front.crosses ? a.front.crosses.CompareTo(b.front.crosses) : a.front.key.CompareTo(b.front.key));
        var chosen = new List<Front>();
        double last = FirstAfter - Apart;
        for (int i = 0; i < fronts.Count; i++)
        {
            var (f, low) = fronts[i];
            if (f.overheadAt < last + Apart || f.overheadAt < FirstAfter) continue;
            if (!f.cold && ColdSoon(fronts, f, low)) continue;
            if (f.overheadAt <= to) chosen.Add(f);
            last = f.overheadAt;
        }
        return chosen.ToArray();
    }

    static bool ColdSoon(List<(Front front, int low)> fronts, in Front f, int low)
    {
        foreach (var o in fronts)
            if (o.low == low && o.front.cold && o.front.crosses >= f.crosses && o.front.crosses < f.crosses + SameLow) return true;
        return false;
    }

    static bool Keeps(in Front f, PaceSettings pace) => !RuiningStorm.Begun(pace) || f.Leaves <= Storms.Clock(pace.Weather(RuiningStorm.BegunAt(pace)), pace);

    public static bool Nearest(int seed, PaceSettings pace, double clock, double before, double after, out Front found)
    {
        found = default;
        if (!Comes(pace)) return false;
        foreach (var f in Until(seed, pace, clock + before))
        {
            if (f.overheadAt > clock + before || f.Leaves < clock - after || !Keeps(f, pace)) continue;
            found = f;
            return true;
        }
        return false;
    }

    public static double WorldOf(double clock, PaceSettings pace) => pace.WorldAt(clock * pace.weatherPace);

    static float Level(float u, float lead, float over, float stays) => S(-lead - Ramp, -lead, u) * S(over + stays, over, u);

    public static Now At(int seed, double weather, PaceSettings pace, Vector2 around)
    {
        var now = new Now();
        double clock = Storms.Clock(weather, pace);
        if (!Nearest(seed, pace, clock, CirrusLead + Ramp, VeilStays + SwellStays, out var f)) return now;
        now.on = true;
        now.front = f;
        now.since = (float)(clock - f.overheadAt);
        float u = now.since, over = f.Over;
        var way = WeatherCells.Steering(seed);
        var village = World.Near(Village(seed), around);
        now.disc = new Storms.Disc
        {
            at = village + way * (Speed * (u - 0.5f * over)), from = village - way * Track, to = village + way * Track, size = f.size, key = f.key, nears = -u / CirrusLead,
            storm = S(-ComesFrom, -0.6f * ComesFrom, u) * S(over + ComesFrom, over + 0.6f * ComesFrom, u),
            cirrus = Level(u, CirrusLead, over, VeilStays), high = Level(u, HighLead, over, VeilStays), mid = Level(u, MidLead, over, VeilStays),
            towers = S(-ComesFrom - Ramp, -TowersLead, u) * S(over + ComesFrom, over + 0.6f * ComesFrom, u),
        };
        now.disc.flash = Storms.Flash(f.size, now.disc.storm, now.disc.towers);
        return now;
    }

    public static bool Raised(int seed, double weather, PaceSettings pace, Vector2 around, double before, double after, out Storms.Raised raised)
    {
        raised = default;
        double clock = Storms.Clock(weather, pace);
        if (!Nearest(seed, pace, clock, before, after, out var f)) return false;
        raised = new Storms.Raised
        {
            key = f.key, ground = World.Near(Village(seed), around), way = WeatherCells.Steering(seed), home = World.HomeCentre, overheadAt = f.overheadAt, size = f.size, over = f.Over, speed = Speed, homeShare = 1f,
            atHome = true, swellAt = f.overheadAt - SwellLead,
        };
        return true;
    }

    public static float SwellShare(in Storms.Raised r, double clock)
    {
        float u = (float)(clock - r.overheadAt);
        return S(-SwellLead, -SwellLead * 0.5f, u) * S(r.over + SwellStays, r.over, u);
    }

    public static float BirdsIn(int seed, Vector2 roost, double world, PaceSettings pace)
    {
        if (!Comes(pace) || World.Distance(roost, Village(seed)) > Storms.LeastRadius) return 0f;
        double clock = Storms.Clock(pace.Weather(world), pace);
        if (!Nearest(seed, pace, clock, BirdsLead, BirdsStay, out var f)) return 0f;
        float u = (float)(clock - f.overheadAt);
        return u > -BirdsLead && u < f.Over + BirdsStay ? 1f : 0f;
    }

    public static double BeginsAfter(int seed, PaceSettings pace, double world, double mended)
    {
        double clock = Storms.Clock(pace.Weather(world), pace);
        return Nearest(seed, pace, clock, CirrusLead + Ramp, mended, out var f) ? System.Math.Max(world, WorldOf(f.Leaves + mended, pace)) : world;
    }

    public sealed class Kind : WeatherKind
    {
        public override string Name => "storms-at-home";

        public override int Order => 96;

        public override WeatherSetting[] Settings => new[] { On };

        public override string Say(PaceSettings pace) => Comes(pace) ? "ordinary storms over the home waters with every few evenings' front" : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => 0f;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
