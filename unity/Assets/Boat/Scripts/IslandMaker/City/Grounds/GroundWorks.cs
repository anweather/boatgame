using System;
using System.Collections.Generic;
using UnityEngine;

// Earthwork on a test ground (C144, the user 2026-12-08: "levelling cuts into the hill and leaves a scar on the uphill side; filling the downhill side needs a retaining wall holding the earth; terraces stack"): pads, each a footprint (a turned rectangle) and a wanted floor height, worked into the ground in order of their floors, the lowest first, so a higher pad's wall stands on a lower one and never the other way. Inside a pad the ground is its floor. Uphill of it the ground is cut down to the floor and rises from its edge as a scar face as steep as the ground stands bare (earth or rock). Downhill the floor is filled out over the ground: a fill deeper than WallFrom at the pad's edge is held by a retaining wall WallThick across, its face battered, the ground stepping down to the ground before at its middle line; a shallower fill is banked as loose earth stands. A pad held by what stands on it (a house whose own walls go down to the ground) is cut into the hill but never filled or walled: the ground falls away from its edge as it was. Every height is the ground before and the pads near it, so the same pads give the same ground in any order asked.
public readonly struct EarthPad
{
    public readonly Vector2 centre;
    public readonly float wide, deep, turn, floor, bare;
    public readonly bool held;

    public EarthPad(Vector2 centre, float wide, float deep, float turn, float floor, float bare = 1f, bool held = false)
    {
        this.held = held;
        this.centre = centre;
        this.wide = wide;
        this.deep = deep;
        this.turn = turn;
        this.floor = floor;
        this.bare = bare;
    }

    public Vector2 Across => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 Along => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public Vector2 Local(Vector2 p)
    {
        var d = p - centre;
        return new Vector2(Vector2.Dot(d, Across), Vector2.Dot(d, Along));
    }

    public Vector2 World(Vector2 local) => centre + Across * local.x + Along * local.y;

    public float Outside(Vector2 p)
    {
        var l = Local(p);
        float qx = Mathf.Abs(l.x) - wide * 0.5f, qz = Mathf.Abs(l.y) - deep * 0.5f;
        float outer = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude;
        return outer + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }

    public bool Holds(Vector2 p, float slack = 0f) => Outside(p) <= slack;

    public Vector2 Corner(int k) => World(new Vector2((k == 1 || k == 2 ? 0.5f : -0.5f) * wide, (k >= 2 ? 0.5f : -0.5f) * deep));
}

public readonly struct RetainingWall
{
    public readonly int pad;
    public readonly Vector2 from, to, outward;
    public readonly float top;
    public readonly float[] before;

    public RetainingWall(int pad, Vector2 from, Vector2 to, Vector2 outward, float top, float[] before)
    {
        this.pad = pad;
        this.from = from;
        this.to = to;
        this.outward = outward;
        this.top = top;
        this.before = before;
    }

    public float Length => Vector2.Distance(from, to);

    public float Highest
    {
        get
        {
            float most = 0f;
            foreach (float b in before) most = Mathf.Max(most, top - b);
            return most;
        }
    }
}

public readonly struct GroundWorked
{
    public readonly float height, natural, outside;
    public readonly int pad;
    public readonly bool wall;

    public GroundWorked(float height, float natural, int pad, float outside, bool wall)
    {
        this.height = height;
        this.natural = natural;
        this.pad = pad;
        this.outside = outside;
        this.wall = wall;
    }

    public bool OnAPad => pad >= 0 && outside <= 0f;
    public float Cut => Mathf.Max(0f, natural - height);
    public float Fill => Mathf.Max(0f, height - natural);
}

public sealed class GroundWorks
{
    public const float EarthStands = 1.2f, RockStands = 3f, BankStands = 0.6f, WallFrom = 0.35f, WallThick = 1.3f, WallBack = 0.6f, WallBatter = 0.15f, EdgeStep = 0.5f, Influence = 16f, CellSize = 8f, ReachStep = 1f;

    readonly Func<float, float, float> natural;
    readonly Func<float, float, float> stands;
    readonly EarthPad[] pads;
    readonly float[][][] edges;
    readonly float[] reach;
    readonly Dictionary<long, List<int>> cells = new();

    public IReadOnlyList<EarthPad> Pads => pads;
    public readonly List<RetainingWall> walls = new();

    public GroundWorks(Func<float, float, float> natural, Func<float, float, float> stands, IEnumerable<EarthPad> pads)
    {
        this.natural = natural;
        this.stands = stands;
        var list = new List<EarthPad>(pads);
        list.Sort((a, b) => a.floor.CompareTo(b.floor));
        this.pads = list.ToArray();
        edges = new float[this.pads.Length][][];
        reach = new float[this.pads.Length];
        for (int k = 0; k < this.pads.Length; k++)
        {
            edges[k] = Edges(k);
            reach[k] = Reach(k);
            Index(k);
            Walls(k);
        }
    }

    public static float Stands(bool rock) => rock ? RockStands : EarthStands;

    public float Height(float x, float z) => At(x, z).height;

    public float Height(float x, float z, float natural) => cells.TryGetValue(Key(x, z), out var near) ? Worked(new Vector2(x, z), natural, near, int.MaxValue).height : natural;

    public GroundWorked At(float x, float z, float natural) => cells.TryGetValue(Key(x, z), out var near) ? Worked(new Vector2(x, z), natural, near, int.MaxValue) : new GroundWorked(natural, natural, -1, float.MaxValue, false);

    public GroundWorked At(float x, float z)
    {
        float h0 = natural(x, z);
        if (!cells.TryGetValue(Key(x, z), out var near)) return new GroundWorked(h0, h0, -1, float.MaxValue, false);
        return Worked(new Vector2(x, z), h0, near, int.MaxValue);
    }

    GroundWorked Worked(Vector2 p, float h0, List<int> near, int before)
    {
        float h = h0, nearest = float.MaxValue;
        int which = -1;
        bool wall = false;
        foreach (int k in near)
        {
            if (k >= before) break;
            h = Apply(k, p, h, out float d, out bool walled);
            if (d < nearest || d <= 0f)
            {
                nearest = d;
                which = k;
                wall = walled;
            }
        }
        return new GroundWorked(h, h0, which, nearest, wall);
    }

    float Apply(int k, Vector2 p, float before, out float d, out bool walled)
    {
        var pad = pads[k];
        d = pad.Outside(p);
        walled = false;
        if (d <= 0f) return pad.floor;
        if (d > reach[k]) return before;
        if (before >= pad.floor) return Mathf.Min(before, pad.floor + d * stands(p.x, p.y));
        if (pad.held) return before;
        if (pad.floor - Edge(k, p) > WallFrom)
        {
            walled = d <= WallThick;
            return d <= WallBack ? pad.floor : before;
        }
        return Mathf.Max(before, pad.floor - d * BankStands);
    }

    public float Before(int k, float x, float z)
    {
        float h0 = natural(x, z);
        return cells.TryGetValue(Key(x, z), out var near) ? Worked(new Vector2(x, z), h0, near, k).height : h0;
    }

    float Edge(int k, Vector2 p)
    {
        var pad = pads[k];
        var l = pad.Local(p);
        float hx = pad.wide * 0.5f, hz = pad.deep * 0.5f;
        float cx = Mathf.Clamp(l.x, -hx, hx), cz = Mathf.Clamp(l.y, -hz, hz);
        float ox = Mathf.Abs(l.x) - hx, oz = Mathf.Abs(l.y) - hz;
        int side;
        float t;
        if (ox >= oz)
        {
            side = l.x > 0f ? 1 : 3;
            t = (cz + hz) / pad.deep;
        }
        else
        {
            side = l.y > 0f ? 2 : 0;
            t = (cx + hx) / pad.wide;
        }
        var e = edges[k][side];
        float f = t * (e.Length - 1);
        int i = Mathf.Clamp(Mathf.FloorToInt(f), 0, e.Length - 2);
        return Mathf.Lerp(e[i], e[i + 1], f - i);
    }

    float[][] Edges(int k)
    {
        var pad = pads[k];
        var sides = new float[4][];
        for (int s = 0; s < 4; s++)
        {
            float length = s % 2 == 0 ? pad.wide : pad.deep;
            int n = Mathf.Max(2, Mathf.CeilToInt(length / EdgeStep) + 1);
            sides[s] = new float[n];
            for (int i = 0; i < n; i++)
            {
                var q = SidePoint(pad, s, i / (n - 1f));
                sides[s][i] = Before(k, q.x, q.y);
            }
        }
        return sides;
    }

    static Vector2 SidePoint(EarthPad pad, int side, float t)
    {
        float hx = pad.wide * 0.5f, hz = pad.deep * 0.5f;
        return side switch
        {
            0 => pad.World(new Vector2(-hx + t * pad.wide, -hz)),
            1 => pad.World(new Vector2(hx, -hz + t * pad.deep)),
            2 => pad.World(new Vector2(-hx + t * pad.wide, hz)),
            _ => pad.World(new Vector2(-hx, -hz + t * pad.deep)),
        };
    }

    static Vector2 Outward(EarthPad pad, int side) => side switch
    {
        0 => -pad.Along,
        1 => pad.Across,
        2 => pad.Along,
        _ => -pad.Across,
    };

    void Walls(int k)
    {
        var pad = pads[k];
        if (pad.held) return;
        for (int s = 0; s < 4; s++)
        {
            var e = edges[k][s];
            int n = e.Length, start = -1;
            for (int i = 0; i <= n; i++)
            {
                bool holds = i < n && pad.floor - e[i] > WallFrom;
                if (holds && start < 0) start = i;
                if (holds || start < 0) continue;
                int end = i - 1;
                float t0 = start / (n - 1f), t1 = end / (n - 1f);
                var from = SidePoint(pad, s, t0);
                var to = SidePoint(pad, s, t1);
                var dir = (to - from).sqrMagnitude > 1e-6f ? (to - from).normalized : (SidePoint(pad, s, 1f) - SidePoint(pad, s, 0f)).normalized;
                if (start == 0 && s % 2 == 0 && Walled(k, 3, s == 0 ? 0 : 1)) from -= dir * WallThick;
                if (end == n - 1 && s % 2 == 0 && Walled(k, 1, s == 0 ? 0 : 1)) to += dir * WallThick;
                var run = new float[end - start + 1];
                Array.Copy(e, start, run, 0, run.Length);
                walls.Add(new RetainingWall(k, from, to, Outward(pad, s), pad.floor, run));
                start = -1;
            }
        }
    }

    bool Walled(int k, int side, int end)
    {
        var e = edges[k][side];
        return pads[k].floor - e[end == 0 ? 0 : e.Length - 1] > WallFrom;
    }

    float Reach(int k)
    {
        var pad = pads[k];
        reach[k] = Influence;
        float most = WallThick;
        for (int side = 0; side < 4; side++)
        {
            var a = pad.Corner(side);
            var b = pad.Corner((side + 1) % 4);
            var along = (b - a).normalized;
            var outward = new Vector2(along.y, -along.x);
            if (Vector2.Dot(outward, (a + b) * 0.5f - pad.centre) < 0f) outward = -outward;
            float length = Vector2.Distance(a, b);
            int n = Mathf.Max(1, Mathf.CeilToInt(length / ReachStep));
            for (int i = 0; i <= n; i++)
            {
                var foot = Vector2.Lerp(a, b, i / (float)n);
                var away = i == 0 ? (outward - along).normalized : i == n ? (outward + along).normalized : outward;
                for (float d = ReachStep; d <= Influence; d += ReachStep)
                {
                    var p = foot + away * d;
                    float before = Before(k, p.x, p.y);
                    if (Mathf.Abs(Apply(k, p, before, out _, out _) - before) > 0.005f) most = Mathf.Max(most, d);
                }
            }
        }
        return Mathf.Min(Influence, most + ReachStep);
    }

    void Index(int k)
    {
        var pad = pads[k];
        float r = Mathf.Sqrt(pad.wide * pad.wide + pad.deep * pad.deep) * 0.5f + reach[k];
        int i0 = Mathf.FloorToInt((pad.centre.x - r) / CellSize), i1 = Mathf.FloorToInt((pad.centre.x + r) / CellSize);
        int j0 = Mathf.FloorToInt((pad.centre.y - r) / CellSize), j1 = Mathf.FloorToInt((pad.centre.y + r) / CellSize);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var at = new Vector2(Mathf.Clamp(pad.centre.x, i * CellSize, (i + 1) * CellSize), Mathf.Clamp(pad.centre.y, j * CellSize, (j + 1) * CellSize));
                if (pad.Outside(at) > reach[k]) continue;
                long key = ((long)i << 32) ^ (uint)j;
                if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<int>();
                list.Add(k);
            }
    }

    static long Key(float x, float z) => ((long)Mathf.FloorToInt(x / CellSize) << 32) ^ (uint)Mathf.FloorToInt(z / CellSize);

    public static List<EarthPad> Terraces(Func<float, float, float> natural, Vector2 foot, float uphill, float wide, float deep, int count, float gap, float bare = 1f)
    {
        var up = new Vector2(Mathf.Sin(uphill * Mathf.Deg2Rad), Mathf.Cos(uphill * Mathf.Deg2Rad));
        var list = new List<EarthPad>();
        float last = float.NegativeInfinity;
        for (int i = 0; i < count; i++)
        {
            var centre = foot + up * (deep * 0.5f + i * (deep + gap));
            float floor = Mathf.Max(Balanced(natural, centre, up, wide, deep), last + 0.5f);
            list.Add(new EarthPad(centre, wide, deep, uphill, floor, bare));
            last = floor;
        }
        return list;
    }

    public static float Balanced(Func<float, float, float> natural, Vector2 centre, Vector2 up, float wide, float deep)
    {
        var across = new Vector2(up.y, -up.x);
        float sum = 0f;
        int n = 0;
        for (float a = -0.5f; a <= 0.501f; a += 0.25f)
            for (float b = -0.5f; b <= 0.501f; b += 0.25f)
            {
                var p = centre + across * (a * wide) + up * (b * deep);
                sum += natural(p.x, p.y);
                n++;
            }
        return sum / n;
    }
}
