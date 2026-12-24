using System;
using System.Collections.Generic;
using UnityEngine;

// Who lives on a plot and what its ground holds, as the yard plan reads them (C148, furniture-brief.md): a household's trade and how many it is (adults, old folk, children), fixed by its house's number in the plan through Seeded, never rolled; a home (its house's footprint, door and household); and a site (its homes, the other buildings, the ways, the bounds, the things already laid, the ground's height and water).
public enum YardTrade { Fisher, Farmer, Smith, Miller, Woodman, Quarryman, Baker, Cottager, Gentry }

public readonly struct YardHousehold
{
    public readonly YardTrade trade;
    public readonly int adults, elders, children;

    public YardHousehold(YardTrade trade, int adults, int elders, int children)
    {
        this.trade = trade;
        this.adults = adults;
        this.elders = elders;
        this.children = children;
    }

    public int People => adults + elders + children;

    public bool Lone => People == 1;

    public const int Salt = 14800;

    public static YardHousehold Of(YardTrade trade, int seed)
    {
        float who = Seeded.Unit(seed, Salt);
        float old = Seeded.Unit(seed, Salt + 1);
        float many = Seeded.Unit(seed, Salt + 2);
        bool alone = trade is YardTrade.Fisher or YardTrade.Cottager or YardTrade.Woodman or YardTrade.Quarryman;
        if (!alone) who = 0.14f + 0.86f * who;
        if (who < 0.14f) return new YardHousehold(trade, old < 0.6f ? 0 : 1, old < 0.6f ? 1 : 0, 0);
        if (who < 0.32f) return new YardHousehold(trade, 2, old < 0.3f ? 1 : 0, 0);
        int children = 1 + Mathf.Min(4, (int)(many * many * 5f));
        return new YardHousehold(trade, 2, old < 0.25f ? 1 : 0, children);
    }

    public override string ToString() => Lone ? $"{trade}, alone" : $"{trade}, {adults + elders} grown{(elders > 0 ? $" ({elders} old)" : "")}, {children} children";
}

public readonly struct YardHome
{
    public readonly Vector2 at, front, door;
    public readonly float wide, deep, floor;
    public readonly int seed;
    public readonly string name;
    public readonly YardHousehold household;

    public YardHome(Vector2 at, Vector2 front, Vector2 door, float wide, float deep, float floor, int seed, string name, YardHousehold household)
    {
        this.at = at;
        this.front = front.normalized;
        this.door = door;
        this.wide = wide;
        this.deep = deep;
        this.floor = floor;
        this.seed = seed;
        this.name = name;
        this.household = household;
    }

    public Vector2 Across => new(-front.y, front.x);

    public Vector2 Wall(int side) => side switch
    {
        0 => front,
        1 => -front,
        2 => -Across,
        _ => Across,
    };

    public float HalfOf(int side) => side < 2 ? deep * 0.5f : wide * 0.5f;

    public float LengthOf(int side) => side < 2 ? wide : deep;

    public float FrontTurn => YardSite.Bearing(front);

    public Vector2 FrontAt(float along, float outward) => door + Across * along + front * outward;

    public Vector2 WallAt(int side, float along, float outward) => at + Wall(side) * (HalfOf(side) + outward) + WallAlong(side) * along;

    public float WallTurn(int side) => YardSite.Bearing(Wall(side));

    public Vector2 WallAlong(int side) => new(-Wall(side).y, Wall(side).x);

    public Vector2 Corner(int k) => at + Across * ((k == 1 || k == 2 ? 0.5f : -0.5f) * wide) + front * ((k < 2 ? 0.5f : -0.5f) * deep);
}

public readonly struct YardBuilding
{
    public readonly Vector2 at, front;
    public readonly float wide, deep;

    public YardBuilding(Vector2 at, Vector2 front, float wide, float deep)
    {
        this.at = at;
        this.front = front.normalized;
        this.wide = wide;
        this.deep = deep;
    }

    public float Outside(Vector2 p)
    {
        var d = p - at;
        var across = new Vector2(-front.y, front.x);
        float x = Mathf.Abs(Vector2.Dot(d, across)) - wide * 0.5f;
        float z = Mathf.Abs(Vector2.Dot(d, front)) - deep * 0.5f;
        if (x <= 0f && z <= 0f) return Mathf.Max(x, z);
        return new Vector2(Mathf.Max(x, 0f), Mathf.Max(z, 0f)).magnitude;
    }
}

public sealed class YardSite
{
    public readonly string key;
    public readonly List<YardHome> homes = new();
    public readonly List<YardBuilding> buildings = new();
    public readonly List<(Vector2[] line, float half)> ways = new();
    public readonly List<Vector2[]> bounds = new();
    public readonly List<(Vector2 at, float reach, ThingKind? kind)> laid = new();
    public readonly Func<float, float, float> height;
    public readonly Func<float, float, float> water;

    public YardSite(string key, Func<float, float, float> height, Func<float, float, float> water)
    {
        this.key = key;
        this.height = height;
        this.water = water;
    }

    public static readonly Vector2 Sun = new Vector2(-0.38f, -0.92f).normalized;
    public static readonly Vector2 WindFrom = new Vector2(-0.92f, -0.38f).normalized;

    public Vector2 WayNear(Vector2 p, out float half)
    {
        var best = p;
        float d = float.MaxValue;
        half = 0f;
        foreach (var (line, h) in ways)
            for (int i = 1; i < line.Length; i++)
            {
                var a = line[i - 1];
                var ab = line[i] - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                var q = a + ab * t;
                float e = Vector2.Distance(p, q) - h;
                if (e < d && e > 0.5f) { d = e; best = q; half = h; }
            }
        return best;
    }

    public static float Bearing(Vector2 dir) => Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;

    public static float ToLine(Vector2[] line, Vector2 p)
    {
        if (line.Length == 1) return Vector2.Distance(line[0], p);
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, ToSegment(p, line[i - 1], line[i]));
        return best;
    }

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return Vector2.Distance(p, a + ab * t);
    }

    public static bool Crosses(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float Side(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
        float d1 = Side(c, d, a), d2 = Side(c, d, b), d3 = Side(a, b, c), d4 = Side(a, b, d);
        return d1 * d2 < 0f && d3 * d4 < 0f;
    }

    public static float SegmentToSegment(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        if (Crosses(a, b, c, d)) return 0f;
        return Mathf.Min(Mathf.Min(ToSegment(a, c, d), ToSegment(b, c, d)), Mathf.Min(ToSegment(c, a, b), ToSegment(d, a, b)));
    }
}
