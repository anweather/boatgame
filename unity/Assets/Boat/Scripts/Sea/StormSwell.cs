using System.Collections.Generic;
using UnityEngine;

// A storm's swell comes before it (B115): each storm raises a swell from RaisedBefore ahead of its time overhead,
// far upwind and out of sight, until DiesAfter its time overhead; the swell runs out from it at the group speed of
// its waves, faster than the storm drifts, the longest first. Two bands a storm (16 s and 12 s), each one wave of
// fixed period: at a place the 16 s band comes in first, the 12 s band later, each from where the storm was when it
// raised the waves now arriving (the retarded place), growing as the storm nears, fuller ahead of its drift than
// beside or behind it. Each band's crests are rings about where the storm was Lag before now (its centre), so as
// the storm moves the way at the view turns toward it and the phase there runs on without a step, only a little
// fast or slow (the centre moves at the storm's own speed). Plain sums of the seed, the weather's clock and the place: Find
// picks the few biggest at a place, Follow works them out again at a moment and a view, for the sea to add as swell
// waves, each with its islands' lee.
public sealed class StormSwell
{
    public const int MostSwells = 3, Bands = 2, FirstTag = 8, NumbersPerSwell = SwellBend.MostIslands * SwellBend.NumbersPerIsland * 4;
    public const float Gravity = 9.81f, RaisedBefore = 7200f, RisesOver = 600f, DiesAfter = 300f, Builds = 300f;
    public const float LightHeight = 0.7f, GreatHeight = 1.5f, NearAt = Storms.CloudRadius, FadesFrom = 55000f, GoneAt = 70000f, Behind = 0.15f, Under = 0.3f, Lag = 900f;
    public const float Felt = 0.15f, MostDrift = Storms.LightSpeed, Refresh = 300f, Moves = 5000f, TurnsAside = 10000f, Margin = 0.5f;
    public static readonly float[] BandPeriod = { 16f, 12f };
    public static readonly float[] BandShare = { 0.7f, 0.7f };

    public struct Swell
    {
        public int key;
        public Vector2 toward, storm;
        public float height, drawn, keep, period, distance, size;
        public double overheadAt;
    }

    public struct BandAt
    {
        public Vector2 toward, from;
        public float height, distance;
    }

    public readonly Swell[] swells = new Swell[MostSwells];
    public readonly BandAt[] bands = new BandAt[MostSwells * Bands];
    public readonly SwellBend[] lees = new SwellBend[MostSwells];
    readonly Storms.Raised[] keptStorms = new Storms.Raised[MostSwells];
    public int count, raised, weighed;
    public float strength = 1f;
    readonly float[] one = new float[NumbersPerSwell];
    bool cached;
    PaceSettings cachedPace;
    int cachedSeed;
    double cachedClock;
    Vector2 cachedPlace;
    readonly List<Storms.Raised> found = new List<Storms.Raised>();
    readonly List<(float most, Storms.Raised r)> ranked = new List<(float, Storms.Raised)>();
    readonly List<(float h, Storms.Raised r)> felt = new List<(float, Storms.Raised)>();

    public StormSwell()
    {
        for (int i = 0; i < MostSwells; i++) lees[i] = new SwellBend();
    }

    public static float GroupSpeed(float period) => Gravity * period / (4f * Mathf.PI);

    public static float Length(float period) => Gravity * period * period / (2f * Mathf.PI);

    public static double After => DiesAfter + 600f + GoneAt / GroupSpeed(BandPeriod[Bands - 1]);

    public static float Upwind => MostDrift * (RaisedBefore + 600f);

    public static float SearchRadius => GoneAt + Upwind * Mathf.Sin(Storms.Veer) + TurnsAside;

    public static float Band(in Storms.Raised r, Vector2 place, double clock, int band, out Vector2 toward, out Vector2 from)
    {
        toward = r.way;
        from = place - r.way * NearAt;
        if (r.ruin)
        {
            from = r.ground - r.way * RuiningStorm.SwellSource;
            toward = (place - from).normalized;
            float off = (place - Storms.Along(r, clock, out _)).magnitude;
            return Mathf.Lerp(LightHeight, GreatHeight, r.size) * BandShare[band] * RuiningStorm.SwellShare(r, place, clock) * S(GoneAt, FadesFrom, (place - r.ground).magnitude) * S(Under * NearAt, NearAt, off);
        }
        if (r.atHome)
        {
            from = r.ground - r.way * RuiningStorm.SwellSource;
            toward = (place - from).normalized;
            float off = (place - Storms.Along(r, clock, out _)).magnitude;
            return Mathf.Lerp(LightHeight, GreatHeight, r.size) * BandShare[band] * StormsAtHome.SwellShare(r, clock) * S(GoneAt, FadesFrom, (place - r.ground).magnitude) * S(Under * NearAt, NearAt, off);
        }
        double born = r.overheadAt - RaisedBefore, age = clock - born;
        if (age <= 0.0) return 0f;
        float cg = GroupSpeed(BandPeriod[band]);
        float first = (place - Storms.Along(r, born, out _)).magnitude / cg;
        float arrived = S(first, first + Builds, (float)age);
        if (arrived <= 0f) return 0f;
        double tau = clock - (place - Storms.Along(r, clock, out _)).magnitude / cg;
        for (int k = 0; k < 6; k++)
        {
            if (tau < born) tau = born;
            tau = clock - (place - Storms.Along(r, tau, out _)).magnitude / cg;
        }
        if (tau < born) tau = born;
        var source = Storms.Along(r, tau, out float fade);
        var d = place - source;
        float distance = d.magnitude;
        var came = distance > 1f ? d / distance : r.way;
        var centre = Storms.Along(r, System.Math.Max(clock - Lag, born), out _);
        float fromCentre = (place - centre).magnitude;
        if (fromCentre > 1f)
        {
            toward = (place - centre) / fromCentre;
            from = centre;
        }
        float u = (float)(tau - r.overheadAt);
        float raising = fade * S(-RaisedBefore, -RaisedBefore + RisesOver, u) * S(r.over + DiesAfter, r.over, u);
        float spread = Mathf.Sqrt(NearAt / Mathf.Max(distance, NearAt)) * S(GoneAt, FadesFrom, distance);
        float facing = 0.5f * (1f + Vector2.Dot(r.way, came));
        float ahead = Mathf.Lerp(Behind, 1f, facing * facing);
        float clear = S(Under * NearAt, NearAt, distance) * S(Under * NearAt, NearAt, fromCentre);
        return Mathf.Lerp(LightHeight, GreatHeight, r.size) * BandShare[band] * arrived * raising * spread * ahead * clear;
    }

    public static float Most(float size) => Mathf.Lerp(LightHeight, GreatHeight, size) * Mathf.Sqrt(BandShare[0] * BandShare[0] + BandShare[1] * BandShare[1]);

    public static float Strength(PaceSettings pace) => pace[Storms.SwellStrength];

    public static float Height(in Storms.Raised r, Vector2 place, double clock) =>
        Mathf.Sqrt(Sq(Band(r, place, clock, 0, out _, out _)) + Sq(Band(r, place, clock, 1, out _, out _)));

    public void Find(int seed, double weather, PaceSettings pace, Vector2 place, bool withLees = true)
    {
        strength = Strength(pace);
        count = 0;
        raised = 0;
        weighed = 0;
        felt.Clear();
        if (strength <= 0f) return;
        double clock = Storms.Clock(weather, pace);
        if (!cached || !pace.Equals(cachedPace) || cachedSeed != seed || System.Math.Abs(clock - cachedClock) > Refresh || (place - cachedPlace).sqrMagnitude > Moves * Moves)
        {
            if (!Adopt(seed, pace, place, clock)) Gather(seed, weather, pace, place, clock);
            ahead = null;
        }
        raised = ranked.Count;
        float least = 0f;
        foreach (var (most, r) in ranked)
        {
            if (most * strength <= least) break;
            if (r.overheadAt > clock + RaisedBefore || r.overheadAt < clock - After) continue;
            float h = Height(r, place, clock) * strength;
            weighed++;
            if (h < 1e-3f) continue;
            int at = felt.Count;
            while (at > 0 && felt[at - 1].h < h) at--;
            if (at > MostSwells) continue;
            felt.Insert(at, (h, r));
            if (felt.Count > MostSwells + 1) felt.RemoveAt(felt.Count - 1);
            if (felt.Count > MostSwells) least = felt[MostSwells].h;
        }
        count = Mathf.Min(felt.Count, MostSwells);
        float left = felt.Count > MostSwells ? felt[MostSwells].h : 0f;
        for (int i = 0; i < count; i++)
        {
            var (h, r) = felt[i];
            keptStorms[i] = r;
            swells[i].keep = S(0f, Margin, (h - left) / h);
        }
        Follow(weather, pace, place);
        for (int i = 0; i < count; i++)
        {
            if (withLees) lees[i].Find(seed, World.InScene(place), swells[i].toward);
            else lees[i].count = 0;
        }
    }

    void Gather(int seed, double weather, PaceSettings pace, Vector2 place, double clock)
    {
        Storms.Raising(seed, weather, pace, place, WeatherCells.Steering(seed) * Upwind, SearchRadius + Moves, RaisedBefore + Refresh, After + Refresh, found);
        cached = true;
        cachedPace = pace;
        cachedSeed = seed;
        cachedClock = clock;
        cachedPlace = place;
        ranked.Clear();
        foreach (var r in found)
        {
            float nearest = Nearest(r, place, r.overheadAt + r.over + DiesAfter) - Moves;
            if (nearest > GoneAt) continue;
            ranked.Add((Most(r.size) * Mathf.Sqrt(NearAt / Mathf.Max(nearest, NearAt)), r));
        }
        ranked.Sort((x, y) => y.most.CompareTo(x.most));
    }

    public const double AheadBy = 60.0;
    public const float AheadMoves = 1000f;

    public sealed class Gathered
    {
        public int seed;
        public PaceSettings pace;
        public double clock;
        public Vector2 place;
        public readonly List<(float most, Storms.Raised r)> ranked = new List<(float, Storms.Raised)>();
    }

    Gathered ahead;

    public bool HasAhead => ahead != null;

    public int Adopted { get; private set; }

    public bool Due(int seed, double weather, PaceSettings pace, Vector2 place)
    {
        if (!cached || cachedSeed != seed || !pace.Equals(cachedPace) || Strength(pace) <= 0f) return false;
        double clock = Storms.Clock(weather, pace);
        return clock - cachedClock > Refresh - 0.5 * AheadBy || (place - cachedPlace).sqrMagnitude > (Moves - 0.5f * AheadMoves) * (Moves - 0.5f * AheadMoves);
    }

    public void Offer(Gathered g) => ahead = g;

    public void Forget()
    {
        cached = false;
        ahead = null;
    }

    public static Gathered GatherAhead(int seed, double weather, PaceSettings pace, Vector2 place)
    {
        var g = new Gathered { seed = seed, pace = pace, clock = Storms.Clock(weather, pace), place = place };
        var raising = new List<Storms.Raised>();
        Storms.Raising(seed, weather, pace, place, WeatherCells.Steering(seed) * Upwind, SearchRadius + Moves + AheadMoves, RaisedBefore + Refresh + AheadBy, After + Refresh, raising);
        foreach (var r in raising)
        {
            float nearest = Nearest(r, place, r.overheadAt + r.over + DiesAfter) - Moves - AheadMoves;
            if (nearest > GoneAt) continue;
            g.ranked.Add((Most(r.size) * Mathf.Sqrt(NearAt / Mathf.Max(nearest, NearAt)), r));
        }
        g.ranked.Sort((x, y) => y.most.CompareTo(x.most));
        return g;
    }

    bool Adopt(int seed, PaceSettings pace, Vector2 place, double clock)
    {
        var g = ahead;
        if (g == null || g.seed != seed || !g.pace.Equals(pace) || clock < g.clock || clock - g.clock > AheadBy || (place - g.place).sqrMagnitude > AheadMoves * AheadMoves) return false;
        cached = true;
        cachedPace = pace;
        cachedSeed = seed;
        cachedClock = clock;
        cachedPlace = place;
        ranked.Clear();
        ranked.AddRange(g.ranked);
        Adopted++;
        return true;
    }

    public void Follow(double weather, PaceSettings pace, Vector2 view)
    {
        double clock = Storms.Clock(weather, pace);
        for (int i = 0; i < count; i++)
        {
            ref var s = ref swells[i];
            var r = keptStorms[i];
            float h0 = Band(r, view, clock, 0, out var t0, out var f0), h1 = Band(r, view, clock, 1, out var t1, out var f1);
            float e = h0 * h0 + h1 * h1, scale = strength * s.keep;
            var mean = t0 * (h0 * h0) + t1 * (h1 * h1);
            float d0 = (view - f0).magnitude, d1 = (view - f1).magnitude;
            s.key = r.key;
            s.size = r.size;
            s.overheadAt = r.overheadAt;
            s.storm = Storms.Along(r, clock, out _);
            s.height = Mathf.Sqrt(e) * strength;
            s.drawn = s.height * s.keep;
            s.toward = mean.sqrMagnitude > 1e-9f ? mean.normalized : t0;
            s.period = e > 0f ? (BandPeriod[0] * h0 * h0 + BandPeriod[1] * h1 * h1) / e : BandPeriod[0];
            s.distance = e > 0f ? (d0 * h0 * h0 + d1 * h1 * h1) / e : d0;
            bands[i * Bands] = new BandAt { toward = t0, from = f0, height = h0 * scale, distance = d0 };
            bands[i * Bands + 1] = new BandAt { toward = t1, from = f1, height = h1 * scale, distance = d1 };
        }
    }

    static float Nearest(in Storms.Raised r, Vector2 place, double until)
    {
        var a = Storms.Along(r, r.overheadAt - RaisedBefore, out _);
        var b = Storms.Along(r, until, out _);
        var ab = b - a;
        float t = ab.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(place - a, ab) / ab.sqrMagnitude) : 0f;
        return (place - (a + ab * t)).magnitude;
    }

    public float Height()
    {
        float sum = 0f;
        for (int i = 0; i < count; i++) sum += swells[i].drawn * swells[i].drawn;
        return Mathf.Sqrt(sum);
    }

    public static float Tag(int swell, int band) => FirstTag + swell * Bands + band;

    public static bool IsStormWave(float tag) => tag > FirstTag - 0.5f;

    public float Share(float tag, Vector2 world)
    {
        int n = (int)(tag + 0.5f) - FirstTag, swell = n / Bands;
        return n >= 0 && swell < count ? lees[swell].Lee(world) : 0f;
    }

    public (Vector2 toward, float length, float a, float phase) Wave(int swell, int band)
    {
        var b = bands[swell * Bands + band];
        float length = Length(BandPeriod[band]);
        double k = 2.0 * System.Math.PI / length, p = Phase(swells[swell].key, band) + k * ((double)b.toward.x * b.from.x + (double)b.toward.y * b.from.y);
        p -= System.Math.Floor(p / (2.0 * System.Math.PI)) * (2.0 * System.Math.PI);
        return (b.toward, length, 0.5f * b.height, (float)p);
    }

    public static float Phase(int key, int band) => Seeded.Short(key, band) * 6.2831853f;

    public void Pack(float[] into)
    {
        for (int i = 0; i < MostSwells; i++)
        {
            if (i < count) lees[i].Pack(one);
            else System.Array.Clear(one, 0, one.Length);
            System.Array.Copy(one, 0, into, i * NumbersPerSwell, NumbersPerSwell);
        }
    }

    static float Sq(float x) => x * x;

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
