using System.Collections.Generic;
using UnityEngine;

// The island of pools (brief 419), a kind of the island maker's own, made from a seed: a wooded limestone hill, a cleft in it out of which warm water comes, and below the cleft the stone the water has laid down, a fan that hangs over the slope like a cloth, in hundreds of basins (PoolBasin), each a half moon with a thin rim, no two at one height, great ones where the slope lies easier and small ones under their lips, pale where the water runs, ochre where it runs slowly, grey and dry where it has gone elsewhere. Land is the hill, Cloth the stone's own slope between the basins, Crag the rock round the cleft as a solid, Top what one stands on, climb the way up from the landing (PoolWay; the basins are laid again when there is none, and Climbed takes the next seed until there is one), Height the ground a height map can hold, under the stone everywhere. Metres from the island's middle, x east, z north, heights from the sea. A pure function of the seed; any thread.
public sealed class PoolIsle
{
    public const float Deep = 34f, SeaFalls = 0.17f, EdgeOver = 90f, Edge = 12f, Under = 2.6f, Cell = 16f, HeadRound = 26f, CleftWide = 2.6f, CleftDeep = 34f, NoRock = -30f, Gentle = 0.42f, HighestStep = 4.8f, Hangs = 0.62f, LandingClear = 40f, LandingOff = 34f;
    const float StoneAlone = 14f, EndsFrom = 13f, EndsTo = -6f;
    static readonly float[] BeachRounds = { 6.5f, 4.6f, 7.5f, 5.2f }, BeachOff = { 9f, 17f, 25f, 20f }, BeachIn = { -9f, -4f, -9f, 5f }, BeachHigh = { 0.22f, 0.7f, 1.15f, 1.9f };
    const int Mouth = 7, MostLaid = 3, NextSeed = 1000003;
    static readonly float[] Rounds = { 8.6f, 6.2f, 4.5f, 3.2f }, Shares = { 0.35f, 0.75f, 1f, 0.8f };
    static readonly float[] GreatRounds = { 19f, 16f, 14f }, GreatDown = { 0.5f, 0.27f, 0.74f };

    public readonly int seed;
    public readonly float reach, head, peak, facing, spread, landingBearing, half, dry, rust, slim, lies;
    public readonly Vector2 way, across, source, middle, landing;
    public readonly List<PoolBasin> basins = new();
    public readonly PoolBasin last;
    public readonly List<Vector2> climb;
    public readonly int laidAgain;
    public readonly PoolDrip drip;

    readonly (float bearing, float high, float length, float falls, float steep, float saddle)[] ridges;
    readonly Vector2 noiseAt;
    readonly Dictionary<(int, int), List<PoolBasin>> near = new();

    float U(int k) => Seeded.Plan(seed, 41900 + k);

    public PoolIsle(int seed)
    {
        this.seed = seed;
        reach = Mathf.Lerp(600f, 780f, U(1));
        head = Mathf.Lerp(105f, 205f, U(2));
        peak = head + Mathf.Lerp(150f, 380f, U(3));
        facing = 360f * U(4);
        spread = Mathf.Lerp(24f, 46f, U(5));
        dry = Mathf.Lerp(0.12f, 0.42f, U(6));
        rust = U(7);
        bool broad = U(15) < 0.5f;
        slim = Mathf.Lerp(broad ? 0.86f : 0.66f, 0.98f, U(14));
        lies = facing + (broad ? 90f : 0f) + 50f * (U(16) - 0.5f);
        noiseAt = new Vector2(U(8) * 900f, U(9) * 900f);
        way = IslandShape.Compass(facing);
        across = new Vector2(way.y, -way.x);
        source = way * (reach * Mathf.Lerp(0.02f, 0.2f, U(10)));
        middle = source - way * Mathf.Lerp(95f, 150f, U(11)) + across * (90f * (U(12) - 0.5f));
        half = Mathf.Ceil((reach * 1.08f + EdgeOver) / 8f) * 8f;
        float side = U(13) < 0.5f ? -1f : 1f;
        landingBearing = LandingFrom(side);
        landing = IslandShape.Compass(landingBearing) * (ShoreAt(landingBearing) - 14f);
        ridges = RidgesOf(side);
        last = new PoolBasin(this, source + way * 15f, head, 17f, facing * Mathf.Deg2Rad, 1f, 0.02f, 1);
        do
        {
            basins.Clear();
            near.Clear();
            Lay();
            climb = PoolWay.Find(this);
        }
        while (climb == null && ++laidAgain < MostLaid);
        if (climb != null) drip = PoolDrip.On(this);
    }

    public static PoolIsle Climbed(int seed)
    {
        var isle = new PoolIsle(seed);
        while (isle.climb == null) isle = new PoolIsle(isle.seed + NextSeed);
        return isle;
    }

    float LandingFrom(float side)
    {
        float aside = 0f;
        while (aside < 120f && Spread(IslandShape.Compass(facing + side * aside) * (Shore(facing + side * aside) - 14f)) > -LandingOff) aside += 0.5f;
        return facing + side * aside;
    }

    (float, float, float, float, float, float)[] RidgesOf(float side)
    {
        float back = facing + 180f;
        int form = Mathf.FloorToInt(3f * U(20));
        if (form == 0) return new[] { (back + 60f * (U(21) - 0.5f), peak, reach * 0.8f, 0.85f, 1.35f, 0.3f), (facing + side * 105f, peak * 0.86f, reach * 0.9f, 1.3f, 1.1f, 0.4f) };
        if (form == 1) return new[] { (facing + 97f, peak, reach * 1.05f, 0.6f, 1.25f, 0.34f), (facing - 97f, peak * 0.97f, reach * 0.95f, 0.75f, 1.25f, 0.45f) };
        return new[] { (back + 48f, peak, reach * 0.9f, 0.9f, 1.5f, 0.2f), (back - 62f, peak * 0.93f, reach * 1.0f, 1.1f, 1.2f, 0.3f), (facing - side * 95f, peak * 0.7f, reach * 0.8f, 1f, 1f, 0.5f) };
    }

    public float Noise(float x, float y, float z, int salt) => PeakRock.Noise(x + noiseAt.x, y, z + noiseAt.y, salt);

    static float Smooth(float from, float to, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, v));

    static float Bump(float x) => Mathf.Exp(-x * x);

    static float Off(float bearing, float from) => Mathf.Abs(Mathf.DeltaAngle(bearing, from));

    public float ShoreAt(float bearing) => Shore(bearing) - 0.12f * reach * Bump(Off(bearing, landingBearing) / 7f);

    float Shore(float bearing)
    {
        var to = IslandShape.Compass(bearing);
        float bends = 0.83f + 0.13f * Noise(to.x * 1.6f, 1f, to.y * 1.6f, 501) + 0.06f * Noise(to.x * 4.6f, 2f, to.y * 4.6f, 502) + 0.022f * Noise(to.x * 13f, 3f, to.y * 13f, 503);
        bends += 0.05f * Bump(Off(bearing, facing) / 24f);
        float along = Mathf.Cos((bearing - lies) * Mathf.Deg2Rad);
        return reach * Mathf.Min(bends * Mathf.Lerp(slim, 1.12f, along * along), 1f);
    }

    public float Inland(Vector2 p) => ShoreAt(IslandShape.Bearing(p)) - p.magnitude;

    float Ridge(Vector2 q, float bearing, float high, float length, float falls, float steep, float saddle)
    {
        var to = IslandShape.Compass(bearing);
        float down = Vector2.Dot(q, to), aside = Mathf.Abs(q.x * to.y - q.y * to.x);
        if (down < 0f) aside = q.magnitude;
        float t = Mathf.Clamp01(1f - Mathf.Max(0f, down) / length);
        aside = Mathf.Abs(aside + 0.05f * reach * Noise(down / (0.2f * reach), 4f, bearing, 504) * Mathf.Clamp01(3f * (1f - t)));
        return high * Mathf.Pow(t, falls) * (1f - 0.2f * Bump((1f - t - saddle) / 0.085f)) - aside * steep;
    }

    static float Joined(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }

    static float Cut(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Min(a, b) - t * t * over * 0.25f;
    }

    float Hill(Vector2 p, float inland)
    {
        var q = p - middle;
        float t = Mathf.Clamp01(inland / Mathf.Max(inland + q.magnitude, 1f));
        float high = 0.62f * peak * (0.5f * t + 0.5f * Mathf.Pow(t, 1.7f));
        foreach (var r in ridges) high = Joined(high, Ridge(q, r.bearing, r.high, r.length, r.falls, r.steep, r.saddle), 0.1f * peak);
        float near1 = Mathf.Clamp01(inland / (0.2f * reach)), wx = p.x + 46f * Noise(p.x / 130f, 5f, p.y / 130f, 505), wz = p.y + 46f * Noise(p.x / 130f, 9f, p.y / 130f, 506);
        float Ribbed(float wide, int salt) => 1f - 2f * Mathf.Abs(Noise(wx / wide, 0f, wz / wide, salt)) - 0.35f;
        high += near1 * peak * (0.115f * Ribbed(190f, 507) + 0.062f * Ribbed(83f, 541) + 0.026f * Ribbed(31f, 542));
        return Mathf.Max(high, 1.2f + 0.045f * inland);
    }

    public float Fan(Vector2 p) => Mathf.Max(HeadRound - (p - source).magnitude, Mathf.Min(Spread(p), (p - IslandShape.Compass(landingBearing) * ShoreAt(landingBearing)).magnitude - LandingClear));

    float Spread(Vector2 p)
    {
        var q = p - source;
        float d = q.magnitude;
        if (d < 1f) return -d;
        float turned = Mathf.DeltaAngle(facing, IslandShape.Bearing(q)), side = turned < 0f ? -1f : 1f;
        float wide = spread * (1f + 0.3f * Noise(d / 130f, side * 3f, 0f, 508) + 0.16f * Noise(d / 41f, side * 5f, 0f, 509));
        return Mathf.Abs(turned) < 100f ? (wide - Mathf.Abs(turned)) * Mathf.Deg2Rad * d + 24f * Mathf.Exp(-d / 70f) : -d;
    }

    public float Down(Vector2 p, out float t)
    {
        float inland = Mathf.Max(Inland(p) + 4f, 0f), d = (p - source).magnitude;
        t = d / Mathf.Max(d + inland, 1f);
        return d;
    }

    float Slope(Vector2 p)
    {
        float d = Down(p, out float t), held = Mathf.Clamp01(t * 6f) * Mathf.Clamp01((1f - t) * 7f);
        var q = p - source;
        float by = Mathf.Atan2(Vector2.Dot(q, across), Vector2.Dot(q, way));
        float ribs = Noise(by * 5.5f, d / 400f, 0f, 510) + 0.5f * Noise(by * 13f, d / 260f, 1f, 511);
        float bent = t + held * (0.075f * Noise(p.x / 120f, 1f, p.y / 120f, 512) + 0.026f * Noise(p.x / 48f, 2f, p.y / 48f, 513) + 0.02f * ribs);
        return (head + 1.2f) * Mathf.Pow(Mathf.Clamp01(1f - bent), 1.12f);
    }

    public float Cloth(Vector2 p) => Cloth(p, Fan(p));

    float Cloth(Vector2 p, float edge)
    {
        float thick = 7f * Smooth(-3f, 34f, edge) - 5f * Smooth(6f, -6f, edge);
        float laid = Slope(p) - 7f + thick + 0.6f * Mathf.Min(Inland(p) - 1f, 0f) + 0.16f * Noise(p.x / 2.3f, 3f, p.y / 2.3f, 514) + 0.3f * Noise(p.x / 7f, 4f, p.y / 7f, 515), ends = Smooth(EndsFrom, EndsTo, edge);
        return ends > 0f ? Mathf.Lerp(laid, Mathf.Min(laid, Land(p) - 0.7f), ends) : laid;
    }

    public float Land(Vector2 p)
    {
        float inland = Inland(p);
        if (inland <= 0f) return Mathf.Max(-Deep, inland * SeaFalls);
        float high = Hill(p, inland), d = (p - source).magnitude, edge = Fan(p), side = Mathf.Min(120f, 48f + 0.36f * d);
        high = Mathf.Lerp(high, Mathf.Min(high, Slope(p) - 5.5f), Smooth(-side, 4f, edge));
        high = Mathf.Max(high, 0.8f);
        return Landed(p, inland, high);
    }

    float Landed(Vector2 p, float inland, float high)
    {
        var to = IslandShape.Compass(landingBearing);
        float aside = Mathf.Abs(p.x * to.y - p.y * to.x);
        if (Vector2.Dot(p, to) < 0f || inland > 90f || aside > 80f) return high;
        float flat = 0.35f + 0.075f * inland, held = (1f - Smooth(32f, 90f, inland)) * (1f - Smooth(30f, 80f, aside));
        return Mathf.Lerp(high, Mathf.Min(high, flat), held);
    }

    public float Wet(Vector2 p)
    {
        var q = p - source;
        float d = q.magnitude, by = Mathf.Atan2(Vector2.Dot(q, across), Vector2.Dot(q, way)), edge = Fan(p);
        float runs = 0.5f + 0.75f * Noise(by * 6.5f, d / 210f, 5f, 516) + 0.3f * Noise(p.x / 34f, 6f, p.y / 34f, 517);
        runs = Mathf.Lerp(runs, 1f, Smooth(90f, 20f, d));
        float lands = Smooth(230f, 60f, (p - landing).magnitude);
        return Mathf.Clamp01(runs + 0.55f - 1.15f * dry + 0.7f * lands - 0.9f * (1f - 0.8f * lands) * Smooth(30f, 2f, edge));
    }

    void Lay()
    {
        Keep(last);
        for (int k = 0; k < Mouth; k++)
        {
            float back = -4f + 5.5f * k;
            basins.Add(new PoolBasin(this, source - way * back + across * CleftBends(back), head + 0.22f * (k + 1), k == 0 ? 9f : k == 1 ? 6f : 4.4f, facing * Mathf.Deg2Rad, 1f, 0.05f + 0.05f * k, 3 + k));
            Keep(basins[^1]);
        }
        OnTheBeach();
        for (int k = 0; k < GreatRounds.Length; k++) Great(k);
        for (int size = 0; size < Rounds.Length; size++)
        {
            float apart = Rounds[size] * 1.02f;
            int m = Mathf.CeilToInt(reach / apart), wide = 2 * m + 1;
            for (int k = 0; k < wide * wide; k++) Try(size, k % wide - m, k / wide - m, apart);
        }
        basins.Add(last);
        HangSmallOnes();
    }

    void OnTheBeach()
    {
        var foot = source + IslandShape.Compass(facing + Mathf.DeltaAngle(facing, IslandShape.Bearing(landing - source)) * 0.55f) * (landing - source).magnitude;
        var along = (foot - landing).normalized;
        for (int k = 0; k < BeachRounds.Length; k++)
        {
            var p = landing + along * BeachOff[k] - landing.normalized * BeachIn[k];
            basins.Add(new PoolBasin(this, p, BeachHigh[k], BeachRounds[k], IslandShape.Bearing(landing) * Mathf.Deg2Rad, 0.95f, 0.06f + 0.05f * k, 11 + k));
            Keep(basins[^1]);
        }
    }

    void Try(int size, int i, int j, float apart)
    {
        float V(int k) => Seeded.Unit(seed, i + 1000, j + 1000, 41900 + size * 31 + k + 977 * laidAgain);
        var p = new Vector2(i + 0.9f * (V(1) - 0.5f), j + 0.9f * (V(2) - 0.5f)) * apart;
        if (Fan(p) < 1.5f + 0.35f * Rounds[size] || Inland(p) < -2f) return;
        float zone = 0.5f + 0.9f * Noise(p.x / 85f, 7f, p.y / 85f, 518), share = Shares[size] * (size == 0 ? Mathf.Clamp01(1.5f * zone) : size == Rounds.Length - 1 ? Mathf.Clamp01(1.6f - 1.4f * zone) : 1f);
        if (V(3) <= share) Stand(p, Rounds[size] * Mathf.Lerp(0.82f, 1.2f, V(4)), V(5));
    }

    void Great(int k)
    {
        float V(int c) => Seeded.Unit(seed, k + 1, c + 1, 41960 + laidAgain);
        float shore = 1f;
        while (Inland(source + way * shore) > 0f) shore += 4f;
        for (int c = 0; c < 24; c += 3)
            if (Stand(source + way * (shore * (GreatDown[k] + 0.12f * (V(c) - 0.5f))) + across * (0.4f * shore * (V(c + 1) - 0.5f)), GreatRounds[k] * Mathf.Lerp(0.9f, 1.1f, V(c + 2)), 0.2f)) return;
    }

    bool Stand(Vector2 p, float own, float aged)
    {
        float high = Slope(p) + 0.25f;
        var down = new Vector2(Slope(p - Vector2.right * 4f) - Slope(p + Vector2.right * 4f), Slope(p - Vector2.up * 4f) - Slope(p + Vector2.up * 4f)) / 8f;
        float steep = down.magnitude;
        if (steep < 0.02f || steep * own > HighestStep || high < 0.7f || (p - source).magnitude < HeadRound + 10f && own > 7f) return false;
        if (high > head - 0.8f || !Free(p, own, high)) return false;
        float wet = Wet(p);
        basins.Add(new PoolBasin(this, p, high, own, Mathf.Atan2(down.x, down.y), wet, OldOf(p, wet, aged), 7 + basins.Count * 13));
        Keep(basins[^1]);
        return true;
    }

    void HangSmallOnes()
    {
        int laid = basins.Count;
        for (int k = 0; k < laid; k++)
        {
            var b = basins[k];
            if (b.round < 7f) continue;
            float V(int c) => Seeded.Unit(seed, k + 1, c + 1, 41990 + laidAgain);
            int n = 0;
            for (float turned = -1.35f + 0.3f * V(0); turned < 1.35f; n += 5)
            {
                float own = Mathf.Lerp(1.3f, 3.6f, V(n + 1) * V(n + 1)), edge = b.Edge(turned);
                var to = b.Way(turned);
                var p = b.at + to * (edge + 0.12f * own);
                float drop = b.level - Top(p + to * 0.8f, b);
                float at = turned;
                turned += own * Mathf.Lerp(1.5f, 3.2f, V(n + 2)) / edge;
                if (drop < 1.5f || V(n + 3) > Hangs || b.OnAnApron(at, own + 1.6f)) continue;
                float high = b.level - Mathf.Lerp(0.55f, drop - 0.5f, V(n + 4));
                basins.Add(new PoolBasin(this, p, high, own, b.facing + at, b.wet, Mathf.Clamp01(b.old + 0.12f * (V(n + 5) - 0.3f)), 9 + basins.Count * 13, true));
                Keep(basins[^1]);
            }
        }
    }

    float OldOf(Vector2 p, float wet, float own)
    {
        if (wet < PoolBasin.DryUnder) return Mathf.Lerp(0.75f, 1f, own);
        float slow = 1f - Smooth(0.2f, 0.85f, wet), warm = 0.5f + 0.5f * Noise(p.x / 60f, 8f, p.y / 60f, 519);
        return Mathf.Clamp01(0.5f * slow * slow + (0.06f + 0.3f * rust) * warm * warm + 0.12f * (own - 0.5f));
    }

    bool Free(Vector2 p, float round, float high)
    {
        foreach (var b in NearTo(p))
        {
            var off = p - b.at;
            if (off.magnitude < 0.62f * (b.round + round) * (b.round > 1.6f * round ? 0.5f : 1f) && Mathf.Abs(b.level - high) < 0.9f) return false;
            if (b.Inside(p) > 0.12f * round && b.level > high) return false;
            if (off.magnitude < 0.8f * round) return false;
        }
        return true;
    }

    static int Square(float v) => Mathf.FloorToInt(v / Cell);

    static readonly List<PoolBasin> Nothing = new();

    public List<PoolBasin> NearTo(Vector2 p) => near.TryGetValue((Square(p.x), Square(p.y)), out var some) ? some : Nothing;

    void Keep(PoolBasin b)
    {
        float off = b.reaches;
        for (int j = Square(b.at.y - off); j <= Square(b.at.y + off); j++)
            for (int i = Square(b.at.x - off); i <= Square(b.at.x + off); i++)
            {
                if (!near.TryGetValue((i, j), out var some)) near[(i, j)] = some = new List<PoolBasin>();
                some.Add(b);
            }
    }

    public bool OnStone(Vector2 p) => Fan(p) > -8f || NearTo(p).Count > 0;

    public float Top(Vector2 p, PoolBasin but = null)
    {
        float edge = Fan(p), top = edge > StoneAlone ? Cloth(p, edge) : edge > -8f ? Mathf.Max(Cloth(p, edge), Land(p)) : Land(p);
        foreach (var b in NearTo(p))
            if (b != but && b.AtMost(p) > top) top = Mathf.Max(top, b.High(p));
        return top;
    }

    public bool Water(Vector2 p, out float level)
    {
        level = 0f;
        PoolBasin most = null;
        foreach (var b in NearTo(p))
            if (b.Wet && b.Inside(p) > 0f && (most == null || b.level > most.level)) most = b;
        if (most == null || Top(p) > most.level) return false;
        level = most.level;
        return true;
    }

    bool InTheCleft(Vector2 p)
    {
        var q = p - source;
        float back = -Vector2.Dot(q, way);
        return back > -4f && back < CleftDeep && Mathf.Abs(Vector2.Dot(q, across) - CleftBends(back)) < CleftWide * 1.6f;
    }

    float CleftBends(float back) => 2.4f * Noise(back / 15f, 9f, 0f, 520);

    public const float CragWide = 74f, CragDeep = 46f, CragOver = 62f, CragFrom = 11f;

    public bool AnyCrag(Vector2 p)
    {
        var q = p - source;
        return Mathf.Abs(Vector2.Dot(q, across)) < CragWide + 22f && Vector2.Dot(q, way) < 8f && Vector2.Dot(q, way) > -CragFrom - 2f * CragDeep - 24f;
    }

    public float CragTop => head + CragOver + 14f;

    public float Crag(Vector3 p)
    {
        var flat = new Vector2(p.x, p.z);
        if (!AnyCrag(flat)) return NoRock;
        var q = flat - source;
        float x = Vector2.Dot(q, across), back = -Vector2.Dot(q, way), up = p.y - head;
        float wide = 1f - Mathf.Clamp01(Mathf.Abs(x) / CragWide), over = CragOver * (0.45f + 0.55f * Mathf.Sqrt(wide)) + 9f * Noise(p.x / 23f, 1f, p.z / 23f, 521) + 5f * Noise(p.x / 8f, 1f, p.z / 8f, 522);
        float bed = p.y / 9f + 0.7f * Noise(p.x / 50f, 0f, p.z / 50f, 523), whole = Mathf.Floor(bed), f = bed - whole;
        float ledge = Mathf.Lerp(Noise(p.x / 19f, whole * 7.3f, p.z / 19f, 524), Noise(p.x / 19f, whole * 7.3f + 7.3f, p.z / 19f, 524), Smooth(0.7f, 1f, f));
        float joint = Mathf.Clamp01(1f - Mathf.Abs(Noise(p.x / 11f, p.y / 120f, p.z / 11f, 525)) * 6f);
        float front = back - CragFrom + 0.16f * x * x / CragWide - 0.16f * up + 5f * Noise(p.x / 27f, p.y / 60f, p.z / 27f, 526) + 2.6f * ledge - 2.4f * joint + 0.5f * Noise(p.x / 3f, p.y / 2f, p.z / 3f, 527);
        float body = Cut(Cut(front, CragFrom + 2f * CragDeep - back, 8f), Cut(over - up, (CragWide - Mathf.Abs(x)) * 0.9f, 10f), 5f);
        float slot = Mathf.Abs(x - CleftBends(back) - 0.05f * up) - CleftWide * (0.72f + 0.5f * Noise(back / 9f, up / 11f, 2f, 528)) * (1f - Mathf.Clamp01((up - 9f) / 34f)) - 0.9f * Smooth(5f, 0f, up);
        if (back < CleftDeep) body = Cut(body, Mathf.Max(slot, up - 43f + 0.4f * back), 1.2f);
        return Mathf.Clamp(body * Gentle, NoRock, -NoRock);
    }

    public float Height(Vector2 p)
    {
        float land = Land(p), edge = Fan(p);
        if (edge > -8f && Cloth(p, edge) is var laid && laid > land) land = Mathf.Min(land, Mathf.Lerp(land, laid - Under, Smooth(-2f, 5f, edge) * Smooth(0f, 1f, laid - land)));
        return InTheCleft(p) ? Mathf.Min(land, head - 1f) : land;
    }
}
