using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The island of spires (brief 406), a kind of the island maker's own, made from a seed: a broad mountain, ridged, one ridge long and one steep, with a saddle in each, a bay with one landing, and out of it spires in rows along the joints of the rock, on the crests, in the wood at the foot and in the sea before the shore, each five to ten times as high as it is thick. Land is the mountain without them, Rock the spires as a solid (and the city's own rock on the great one, its square's middle at the island's middle, to the metre; its land and the places and heights of its spires are the city's mountain's, PeakMountain, whatever the seed), Height the ground a height map can hold: the land, and in each spire a core that nowhere shows. Metres from the island's middle, x east, z north, heights from the sea. A pure function of seed and size; any thread.
public sealed class SpireIsle
{
    public const float Deep = 34f, SeaFalls = 0.17f, Foot = 0.42f, Steepens = 1.6f, BackLong = 0.17f, BackWide = 0.02f, Bed = 0.155f, Beds = 0.85f, TownHalf = 110f, TownHigh = 2225f, GreatHalf = 2990f, BayEast = 640f, StandsIn = 14f, LeastSpire = 41f, Cell = 128f;
    public const float LeastRatio = 5.2f, MostRatio = 9.6f, EdgeOver = 90f, Edge = 12f;
    const int Rows = 9;

    public sealed class Spire
    {
        public SpireStand stand;
        public Vector2 at;
        public float foot, top, round;
        public SpireBlade[] blades;

        public float High => top - foot;
        public float Ratio => blades[0].High / blades[0].Thick;
    }

    public readonly int seed;
    public readonly SpireSize size;
    public readonly SpireNumbers numbers;
    public readonly float peak, reach, massif, joint, landingBearing, longBearing, steepBearing, half;
    public readonly Vector2 middle, landing;
    public readonly List<Spire> spires = new();

    readonly Vector2 along, across, noiseAt;
    readonly Dictionary<(int, int), List<SpireBlade>> near = new();

    public bool Great => size == SpireSize.Great;

    float U(int k) => Seeded.Plan(seed, k);

    public SpireIsle(int seed, SpireSize size)
    {
        this.seed = seed;
        this.size = size;
        numbers = SpireNumbers.Of(size);
        peak = Great ? PeakMountain.Spires.Max(o => o.top) : numbers.Peak(U(1));
        reach = numbers.Reach(peak);
        massif = numbers.massif * peak;
        joint = Great ? -PeakMountain.JointTurn : U(2) * Mathf.PI;
        along = new Vector2(Mathf.Cos(joint), Mathf.Sin(joint));
        across = new Vector2(-along.y, along.x);
        noiseAt = new Vector2(U(3) * 900f, U(4) * 900f);
        landingBearing = Great ? 180f : U(5) * 360f;
        float side = U(6) < 0.5f ? -1f : 1f;
        longBearing = landingBearing + side * Mathf.Lerp(118f, 150f, U(7));
        steepBearing = landingBearing - side * Mathf.Lerp(72f, 104f, U(8));
        middle = Great ? PeakMountain.Axis : IslandShape.Compass(landingBearing + 180f) * (reach * 0.12f);
        half = Great ? GreatHalf : Mathf.Ceil((reach * 1.08f + EdgeOver) / 8f) * 8f;
        landing = LandingAt();
        if (Great) StandAsTheCitysMountain();
        else Stand();
        foreach (var s in spires)
            foreach (var b in s.blades) Keep(b);
    }

    float Noise(float x, float y, float z, int salt) => PeakRock.Noise(x + noiseAt.x, y, z + noiseAt.y, salt);

    static float Off(float bearing, float from) => Mathf.Abs(Mathf.DeltaAngle(bearing, from));

    static float Bump(float x) => Mathf.Exp(-x * x);

    public float ShoreAt(float bearing)
    {
        var way = IslandShape.Compass(bearing);
        float bends = 0.8f + 0.12f * Noise(way.x * 1.5f, 1f, way.y * 1.5f, 201) + 0.06f * Noise(way.x * 4.6f, 2f, way.y * 4.6f, 202) + 0.022f * Noise(way.x * 13f, 3f, way.y * 13f, 203);
        bends += 0.17f * Bump(Off(bearing, longBearing) / 24f) - 0.05f * Bump(Off(bearing, steepBearing) / 26f) - 0.2f * Bump(Off(bearing, landingBearing) / 17f);
        return reach * Mathf.Min(bends, 1f);
    }

    public float Inland(Vector2 p)
    {
        if (!Great) return ShoreAt(IslandShape.Bearing(p)) - p.magnitude;
        float land = Land(p);
        return land < 0f ? land * 3f : Mathf.Min(land * 1.5f, 400f);
    }

    static float Mountain(Vector2 p) => PeakMountain.Slopes(p.x + TownHalf, p.y + TownHalf) - PeakMountain.Sea;

    Vector2 LandingAt()
    {
        if (!Great) return IslandShape.Compass(landingBearing) * (ShoreAt(landingBearing) - Mathf.Min(numbers.landing * 0.4f, 22f));
        var at = new Vector2(BayEast, -half);
        while (at.y < 0f && Mountain(at) < 1f) at.y += 4f;
        return at + Vector2.up * 22f;
    }

    float Ridge(Vector2 q, float bearing, float high, float length, float falls, float steep, float saddle)
    {
        var way = IslandShape.Compass(bearing);
        float down = Vector2.Dot(q, way), aside = Mathf.Abs(q.x * way.y - q.y * way.x);
        if (down < 0f) aside = q.magnitude;
        float t = Mathf.Clamp01(1f - Mathf.Max(0f, down) / length);
        aside = Mathf.Abs(aside + 0.05f * reach * Noise(down / (0.2f * reach), 4f, bearing, 204) * Mathf.Clamp01(3f * (1f - t)));
        float crest = high * Mathf.Pow(t, falls) * (1f - 0.3f * Bump((1f - t - saddle) / 0.085f));
        return crest - aside * steep;
    }

    static float Joined(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }

    public float Land(Vector2 p)
    {
        if (Great) return AtTheBay(p, Mathf.Max(Mountain(p), -Deep));
        float bearing = IslandShape.Bearing(p), inland = ShoreAt(bearing) - p.magnitude;
        if (inland <= 0f) return Mathf.Max(-Deep, inland * SeaFalls);
        var q = p - middle;
        float back = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(q, along)) - BackLong * reach), wide = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(q, across)) - BackWide * reach);
        float whole = inland + Mathf.Sqrt(back * back + wide * wide), t = Mathf.Clamp01(inland / Mathf.Max(whole, 1f));
        float high = massif * (Foot * t + (1f - Foot) * Mathf.Pow(t, Steepens));
        high = Joined(high, Ridge(q, longBearing, massif * 1.02f, reach * 1.02f, 1.15f, 1.05f, 0.42f), 0.08f * massif);
        high = Joined(high, Ridge(q, steepBearing, massif * 1.08f, reach * 0.74f, 0.8f, 1.7f, 0.34f), 0.08f * massif);
        float near = Mathf.Clamp01(inland / (0.16f * reach));
        float by = bearing * Mathf.Deg2Rad, out1 = p.magnitude / reach;
        float ribs = 1f - Mathf.Abs(Noise(Mathf.Cos(by) * 3.1f, out1 * 1.2f, Mathf.Sin(by) * 3.1f, 205)), gullies = 1f - Mathf.Abs(Noise(Mathf.Cos(by) * 8.3f, out1 * 2.6f, Mathf.Sin(by) * 8.3f, 206));
        float stony = 1f - Mathf.Abs(Noise(p.x / (0.055f * reach), 0f, p.y / (0.055f * reach), 207));
        high += near * massif * Mathf.Clamp01(3.2f * (1f - t)) * Mathf.Clamp01(4f * out1) * (0.24f * (ribs - 0.62f) + 0.11f * (gullies - 0.62f) + 0.03f * (stony - 0.6f));
        high = Mathf.Max(Bedded(p, high), 1.2f + 0.045f * inland);
        return Landed(p, inland, high);
    }

    float Bedded(Vector2 p, float high)
    {
        float bed = high / (Bed * massif) + 0.5f * Noise(p.x / (0.3f * reach), 6f, p.y / (0.3f * reach), 210), level = Mathf.Floor(bed), up = bed - level;
        float risen = level + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.42f, 0.86f, up)), share = Beds * Mathf.Clamp01((high / massif - 0.1f) / 0.12f) * Mathf.Clamp01(0.75f + 0.9f * Noise(p.x / (0.11f * reach), 7f, p.y / (0.11f * reach), 211));
        return high + (risen - bed) * Bed * massif * share;
    }

    float AtTheBay(Vector2 p, float high)
    {
        float deep = numbers.landing, aside = Mathf.Abs(p.x - landing.x), inland = p.y - landing.y + 22f;
        if (aside > deep * 2.6f || inland < -deep * 3f || inland > deep * 3.4f) return high;
        float flat = inland > 0f ? 0.35f + 0.085f * inland : Mathf.Max(-Deep, inland * SeaFalls), over = Mathf.InverseLerp(deep * 1.4f, deep * 3.4f, inland) + Mathf.InverseLerp(-deep * 1.6f, -deep * 3f, inland);
        float held = (1f - Mathf.SmoothStep(0f, 1f, over)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(deep, deep * 2.6f, aside)));
        return Mathf.Lerp(high, Mathf.Min(high, flat), held);
    }

    float Landed(Vector2 p, float inland, float high)
    {
        var way = IslandShape.Compass(landingBearing);
        float aside = Mathf.Abs(p.x * way.y - p.y * way.x), deep = numbers.landing * 1.7f;
        if (Vector2.Dot(p, way) < 0f || inland > deep * 2.6f || aside > deep * 2f) return high;
        float flat = 0.35f + 0.085f * inland, held = (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(deep, deep * 2.6f, inland))) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(deep * 0.7f, deep * 1.9f, aside)));
        return Mathf.Lerp(high, Mathf.Min(high, flat), held);
    }

    bool KeptOpen(Vector2 p, float round)
    {
        var way = IslandShape.Compass(landingBearing);
        float down = Vector2.Dot(p, way), aside = Mathf.Abs(p.x * way.y - p.y * way.x) - round * SpireBlade.FinAlong;
        if (down > landing.magnitude - numbers.landing * 4f && aside < numbers.landing * (down > landing.magnitude ? 1.5f : 0.9f)) return true;
        return false;
    }

    void StandAsTheCitysMountain()
    {
        for (int k = 0; k < PeakMountain.Spires.Length; k++)
        {
            var o = PeakMountain.Spires[k];
            var at = o.at - Vector2.one * TownHalf;
            float land = Land(at), high = o.top - Mathf.Max(land, -StandsIn), round = 1.3f * o.round * Mathf.Pow(high / PeakMountain.SpireDown, 0.66f);
            Raise(land < 0f ? SpireStand.Sea : land > 0.42f * massif ? SpireStand.Crest : SpireStand.Wood, at, o.top, high, Mathf.Clamp(high / (2f * round * SpireBlade.ThickAtHalf), LeastRatio, MostRatio), 3000 + k, true, o.fin);
        }
    }

    void Stand()
    {
        var first = middle;
        Raise(SpireStand.Crest, first, peak, peak - Land(first), Mathf.Lerp(LeastRatio, 6.6f, U(20)), 21, true);
        var second = first + along * (spires[0].round * (U(9) < 0.5f ? -3.4f : 3.4f)) + across * (spires[0].round * 0.3f);
        Raise(SpireStand.Crest, second, 0f, (peak - Land(second)) * Mathf.Lerp(0.42f, 0.62f, U(10)), Mathf.Lerp(5.6f, 7.4f, U(22)), 23, true);
        var tried = new List<(float key, Vector2 at, SpireStand stand, int k)>();
        float gap = reach * 2.1f / Rows;
        float heavier = U(11) < 0.5f ? -1f : 1f;
        int n = 0;
        for (int row = 0; row < Rows; row++)
            for (float s = -reach; s < reach; s += reach * 0.052f)
            {
                int k = 1000 + 8 * n++;
                var p = middle * 0.5f + across * ((row - Rows / 2 + 0.24f * (U(k) - 0.5f)) * gap) + along * (s + 0.045f * reach * (U(k + 1) - 0.5f));
                p += across * (0.03f * reach * Noise(s / (0.4f * reach), row, 0f, 208));
                float land = Land(p), inland = Inland(p);
                if (inland < 0f && (land < -StandsIn || inland < -0.1f * reach) || inland >= 0f && inland < 0.03f * reach) continue;
                var stand = inland < 0f ? SpireStand.Sea : land > 0.42f * massif ? SpireStand.Crest : SpireStand.Wood;
                float around = 0.25f * (Land(p + across * (0.06f * reach)) + Land(p - across * (0.06f * reach)) + Land(p + along * (0.06f * reach)) + Land(p - along * (0.06f * reach)));
                float crested = stand == SpireStand.Crest ? Mathf.Clamp((land - around) / (0.05f * massif), -1f, 1f) : 0f;
                tried.Add((U(k + 2) + 0.35f * crested + 0.3f * Noise(s / (0.3f * reach), row * 3f, 5f, 209) + 0.55f * heavier * s / reach, p, stand, k));
            }
        tried.Sort((a, b) => b.key.CompareTo(a.key));
        int crest = numbers.crest, wood = numbers.wood, sea = numbers.sea;
        foreach (var t in tried)
        {
            ref int left = ref t.stand == SpireStand.Crest ? ref crest : ref t.stand == SpireStand.Wood ? ref wood : ref sea;
            if (left <= 0) continue;
            float land = Mathf.Max(Land(t.at), 0f), tall = U(t.k + 3);
            float high = peak * (t.stand == SpireStand.Crest ? Mathf.Lerp(numbers.least, 0.5f, Mathf.Pow(tall, 1.4f)) : t.stand == SpireStand.Wood ? Mathf.Lerp(0.07f, 0.24f, Mathf.Pow(tall, 2f)) : Mathf.Lerp(0.05f, 0.17f, tall));
            high = Mathf.Min(Mathf.Max(high, LeastSpire * (1f + 0.5f * U(t.k + 6))), 0.9f * peak - land);
            if (high < LeastSpire || !Raise(t.stand, t.at, 0f, high, Mathf.Lerp(LeastRatio, numbers.slimmest, U(t.k + 4)), t.k + 5)) continue;
            left--;
        }
    }

    bool Raise(SpireStand stand, Vector2 at, float top, float high, float ratio, int k, bool must = false, float fin = 0f)
    {
        float foot = Land(at), round = high / ratio / (2f * SpireBlade.ThickAtHalf);
        if (top <= 0f) top = foot + high;
        if (!must && KeptOpen(at, round)) return false;
        foreach (var o in spires)
            if (!must && (o.at - at).magnitude < 0.95f * (o.round + round)) return false;
        float lowest = foot;
        for (int c = 0; c < 8; c++) lowest = Mathf.Min(lowest, Land(at + IslandShape.Compass(c * 45f) * round));
        lowest = Mathf.Max(lowest, foot - 0.3f * high);
        round = Mathf.Max((top - lowest) / ratio / (2f * SpireBlade.ThickAtHalf), SpireBlade.Slimmest * (1f + 0.12f * U(k + 2)));
        int salt = 300 + Mathf.FloorToInt(U(k) * 5000f), many = 1 + (int)(float)(Seeded.Plan(seed, salt + 1) * 2.99f);
        float V(int c) => Seeded.Plan(seed, salt + c);
        var blades = new List<SpireBlade>();
        SpireBlade Of(Vector2 where, float to, float wide, int c) => new(where, lowest, to, wide, joint + 0.3f * (V(c) - 0.5f), (along * (V(c + 1) - 0.5f) + across * (V(c + 2) - 0.5f)) * (1.5f * wide), (V(c + 3) - 0.5f) * 2.6f, salt + 40 + c, fin > 0f ? fin : SpireBlade.FinAlong * (1f + 0.7f * V(c + 5)), fin > 0f ? 1f : SpireBlade.FinAcross);
        blades.Add(Of(at, top, round, 2));
        for (int b = 1; b <= many; b++)
        {
            float side = (b % 2 == 0 ? -1f : 1f) * (V(6) < 0.5f ? -1f : 1f), wide = round * Mathf.Lerp(0.4f, 0.68f, V(b * 8));
            if (wide >= SpireBlade.Slimmest) blades.Add(Of(at + along * (side * round * Mathf.Lerp(0.62f, 0.95f, V(b * 8 + 1))) + across * (round * (V(b * 8 + 2) - 0.5f) * 0.6f), lowest + (top - lowest) * Mathf.Lerp(0.34f, 0.82f, V(b * 8 + 3)), wide, b * 8 + 4));
        }
        spires.Add(new Spire { stand = stand, at = at, foot = foot, top = top, round = round, blades = blades.ToArray() });
        return true;
    }

    static int Square(float v) => Mathf.FloorToInt(v / Cell);

    void Keep(SpireBlade b)
    {
        float off = b.Reaches + 30f;
        for (int j = Square(b.at.y - off); j <= Square(b.at.y + off); j++)
            for (int i = Square(b.at.x - off); i <= Square(b.at.x + off); i++)
            {
                if (!near.TryGetValue((i, j), out var some)) near[(i, j)] = some = new List<SpireBlade>();
                some.Add(b);
            }
    }

    public const float NoRock = -30f, TreeLine = 0.86f, GreatTreeLine = 0.62f, LineBends = 0.1f;

    public bool BarePast(Vector2 p, float high)
    {
        float line = (Great ? GreatTreeLine : TreeLine) + LineBends * Noise(p.x / (0.09f * reach), 8f, p.y / (0.09f * reach), 212) + 0.5f * LineBends * Noise(p.x / 23f, 9f, p.y / 23f, 213);
        return high > line * massif || Great && TownRockNear(p);
    }

    public bool AnyNear(Vector2 p) => near.ContainsKey((Square(p.x), Square(p.y))) || Great && TownRockNear(p);

    static bool TownRockNear(Vector2 p) => p.x > TownFrom.x && p.x < TownTo.x && p.y > TownFrom.y && p.y < TownTo.y;

    static readonly Vector2 TownFrom = new(-220f, -110f), TownTo = new(PeakMountain.RockEnds - TownHalf, 260f);

    public float Spires(Vector3 p, bool plain = false)
    {
        if (!near.TryGetValue((Square(p.x), Square(p.z)), out var some)) return NoRock;
        float most = NoRock;
        foreach (var b in some) most = Mathf.Max(most, b.Inside(p, plain));
        return most;
    }

    public static float TownRock(Vector3 p) => TownRockNear(new Vector2(p.x, p.z)) ? PeakRock.Rock(new Vector3(p.x + TownHalf, p.y - TownHigh, p.z + TownHalf)) : NoRock;

    public float Rock(Vector3 p)
    {
        float rock = Spires(p);
        return Great ? Mathf.Max(rock, TownRock(p)) : rock;
    }

    public float Height(Vector2 p, float inside)
    {
        float land = Land(p);
        if (!near.TryGetValue((Square(p.x), Square(p.y)), out var some)) return land;
        foreach (var b in some)
        {
            if (b.top <= land || (p - b.at).magnitude > b.Reaches) continue;
            float low = land, high = b.top;
            if (Deepness(some, p, low + 1f) < inside) continue;
            for (int k = 0; k < 11; k++)
            {
                float y = 0.5f * (low + high);
                if (b.Inside(new Vector3(p.x, y, p.y)) > inside) low = y;
                else high = y;
            }
            land = low;
        }
        return land;
    }

    public float Highest(Vector2 p)
    {
        float high = Land(p);
        if (Great && TownRockNear(p))
            for (float y = peak; y > high; y -= 20f)
                if (TownRock(new Vector3(p.x, y, p.y)) > 0f) high = y;
        if (!near.TryGetValue((Square(p.x), Square(p.y)), out var some)) return high;
        foreach (var b in some)
            for (int k = 24; k > 0 && b.top > high; k--)
            {
                float y = Mathf.Lerp(high, b.top, k / 24f);
                if (b.Inside(new Vector3(p.x, y, p.y), true) <= 0f) continue;
                high = y;
                break;
            }
        return high;
    }

    static float Deepness(List<SpireBlade> some, Vector2 p, float y)
    {
        float most = NoRock;
        foreach (var b in some) most = Mathf.Max(most, b.Inside(new Vector3(p.x, y, p.y)));
        return most;
    }
}

public enum SpireStand
{
    Crest,
    Wood,
    Sea,
}
