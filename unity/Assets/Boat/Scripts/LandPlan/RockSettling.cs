// What fell, coming to rest (#1661): each piece is a convex body let go from where it broke off, one after another, against the worn face and the pieces already lying there. Its corners are pushed out of what they meet along that face's own plane, with friction and a little bounce; it slides, tips and rolls until it is still, and then it is part of the ground for the next. Seeded and in a fixed order, so the same heap every time. In water it falls slower.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class RockPiece
{
    public Vector3[] corners;
    public int[][] rings;
    public Vector3[] normals;
    public Vector3 at;
    public Quaternion turn = Quaternion.identity;
    public float round, volume;
    public int leaf, winter, fall;
    public bool still, held;
    public Vector3[] stood, ways;
    public float[] past;

    public static RockPiece Of(ConvexRock body, int leaf, int winter)
    {
        var p = new RockPiece { volume = body.Volume(out var middle), leaf = leaf, winter = winter };
        var corners = body.Corners();
        p.at = middle;
        p.corners = new Vector3[corners.Count];
        for (int i = 0; i < corners.Count; i++)
        {
            p.corners[i] = corners[i] - middle;
            p.round = Mathf.Max(p.round, p.corners[i].magnitude);
        }
        p.rings = new int[body.rings.Count][];
        p.normals = new Vector3[body.rings.Count];
        for (int f = 0; f < p.rings.Length; f++)
        {
            var r = body.rings[f];
            p.rings[f] = new int[r.Length];
            p.normals[f] = body.cuts[f].n;
            for (int i = 0; i < r.Length; i++)
            {
                float least = float.MaxValue;
                for (int c = 0; c < corners.Count; c++)
                {
                    float d = (corners[c] - r[i]).sqrMagnitude;
                    if (d >= least) continue;
                    least = d;
                    p.rings[f][i] = c;
                }
            }
        }
        return p;
    }

    public void Stand()
    {
        stood ??= new Vector3[corners.Length];
        ways ??= new Vector3[normals.Length];
        past ??= new float[normals.Length];
        for (int i = 0; i < corners.Length; i++) stood[i] = at + turn * corners[i];
        for (int f = 0; f < normals.Length; f++)
        {
            ways[f] = turn * normals[f];
            past[f] = Vector3.Dot(ways[f], stood[rings[f][0]]);
        }
    }

    public float Deep(Vector3 p, out Vector3 n)
    {
        float most = float.MinValue;
        n = Vector3.up;
        for (int f = 0; f < ways.Length; f++)
        {
            float d = Vector3.Dot(ways[f], p) - past[f];
            if (d > 0f) return -d;
            if (d <= most) continue;
            most = d;
            n = ways[f];
        }
        return -most;
    }
}

public sealed class RockSettling
{
    const float Step = 1f / 60f, Fall = 9.81f, Cell = 4f, Bounce = 0.12f, Slack = 0.012f;
    const int Longest = 2400;

    readonly RockSkin ground;
    readonly RockClearance clear;
    readonly float rubs, sea;
    readonly Dictionary<(int, int, int), List<RockPiece>> near = new(), before;
    readonly List<RockPiece> close = new();
    readonly List<(Vector3 at, Vector3 n, float deep)> touch = new();
    public readonly List<RockPiece> lying = new();
    public int restless;
    public float lost;
    public long steps;

    public RockSettling(RockSkin ground, RockClearance clear, float rubs, float sea, RockSettling first = null)
    {
        before = first?.near;
        this.ground = ground;
        this.clear = clear;
        this.rubs = rubs;
        this.sea = sea;
    }

    public static IEnumerable<RockPiece> OutsideFirst(IEnumerable<RockPiece> pieces, Vector3 outward) =>
        pieces.OrderBy(p => p.winter).ThenBy(p => p.fall).ThenByDescending(p => Vector3.Dot(p.at, outward) - 0.35f * p.at.y).ThenBy(p => p.at.x).ThenBy(p => p.volume);

    static Quaternion One(Quaternion q)
    {
        float r = 1f / Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w);
        return new Quaternion(q.x * r, q.y * r, q.z * r, q.w * r);
    }

    static int At(float v) => Mathf.FloorToInt(v / Cell);

    void Keep(RockPiece p)
    {
        Vector3 lo = p.stood[0], hi = lo;
        foreach (var c in p.stood)
        {
            lo = Vector3.Min(lo, c);
            hi = Vector3.Max(hi, c);
        }
        for (int i = At(lo.x); i <= At(hi.x); i++)
            for (int j = At(lo.y); j <= At(hi.y); j++)
                for (int k = At(lo.z); k <= At(hi.z); k++)
                {
                    if (!near.TryGetValue((i, j, k), out var some)) near[(i, j, k)] = some = new List<RockPiece>();
                    some.Add(p);
                }
        lying.Add(p);
    }

    void Close(Vector3 at, float reach)
    {
        close.Clear();
        for (int i = At(at.x - reach); i <= At(at.x + reach); i++)
            for (int j = At(at.y - reach); j <= At(at.y + reach); j++)
                for (int k = At(at.z - reach); k <= At(at.z + reach); k++)
                {
                    if (near.TryGetValue((i, j, k), out var some)) Close(some, at, reach);
                    if (before != null && before.TryGetValue((i, j, k), out some)) Close(some, at, reach);
                }
    }

    void Close(List<RockPiece> some, Vector3 at, float reach)
    {
        foreach (var o in some)
            if ((o.at - at).sqrMagnitude < (o.round + reach) * (o.round + reach) && !close.Contains(o)) close.Add(o);
    }

    public RockSettling Joined(IEnumerable<RockSettling> others)
    {
        foreach (var o in others)
        {
            foreach (var p in o.lying) Keep(p);
            restless += o.restless;
            lost += o.lost;
            steps += o.steps;
        }
        return this;
    }

    void Meets(RockPiece p, Vector3[] before)
    {
        touch.Clear();
        bool wall = clear.At(p.at) < p.round;
        for (int i = 0; i < p.stood.Length; i++)
        {
            var c = p.stood[i];
            if (wall && clear.At(c) <= 0f && ground.Solid(c))
            {
                if (ground.Solid(before[i])) before[i] = p.at;
                if (!ground.Solid(before[i]))
                {
                    ground.Cross(c, before[i], out var on, out var n, 5);
                    float deep = Vector3.Dot(n, on - c);
                    if (deep > 0f) touch.Add((c, n, Mathf.Min(deep, 0.6f)));
                }
                else touch.Add((c, ground.Slope(c), 0.25f));
            }
            foreach (var o in close)
            {
                if ((c - o.at).sqrMagnitude > o.round * o.round) continue;
                float deep = o.Deep(c, out var n);
                if (deep > 0f) touch.Add((c, n, Mathf.Min(deep, 0.5f)));
            }
        }
        foreach (var o in close)
            foreach (var c in o.stood)
            {
                if ((c - p.at).sqrMagnitude > p.round * p.round) continue;
                float deep = p.Deep(c, out var n);
                if (deep > 0f) touch.Add((c, -n, Mathf.Min(deep, 0.5f)));
            }
        if (touch.Count > 0) return;
        foreach (var o in close)
        {
            float deep = o.Deep(p.at, out var n);
            if (deep > 0f) touch.Add((p.at, n, Mathf.Min(deep, 0.5f)));
        }
    }

    public void Drop(RockPiece p, Vector3 speed, Vector3 spin, Vector3 outward, float mayLie)
    {
        p.Stand();
        var before = new Vector3[p.stood.Length];
        float mass = p.volume, turnMass = 0.33f * mass * p.round * p.round;
        int calm = 0, kicks = 0;
        var pushes = new float[64];
        for (int t = 0; t < Longest; t++)
        {
            steps++;
            bool wet = p.at.y < sea;
            speed.y -= Fall * (wet ? 0.62f : 1f) * Step;
            float drag = wet ? 0.955f : 0.9995f;
            speed *= drag;
            spin *= wet ? 0.96f : 0.998f;
            p.stood.CopyTo(before, 0);
            Close(p.at, p.round + speed.magnitude * Step + 0.05f);
            bool free = close.Count == 0 && clear.At(p.at) > p.round + speed.magnitude * Step;
            p.at += speed * Step;
            float a = spin.magnitude;
            if (a > 1e-5f) p.turn = One(Quaternion.AngleAxis(a * Step * Mathf.Rad2Deg, spin / a) * p.turn);
            p.Stand();
            if (free) continue;
            Meets(p, before);
            if (touch.Count == 0)
            {
                calm = 0;
                continue;
            }
            int m = Math.Min(touch.Count, pushes.Length);
            Array.Clear(pushes, 0, m);
            for (int turn = 0; turn < 6; turn++)
                for (int i = 0; i < m; i++)
                {
                    var (c, n, _) = touch[i];
                    var arm = c - p.at;
                    var v = speed + Vector3.Cross(spin, arm);
                    float into = Vector3.Dot(v, n);
                    var lever = Vector3.Cross(arm, n);
                    float each = 1f / (1f / mass + lever.sqrMagnitude / turnMass);
                    float push = Mathf.Max(0f, pushes[i] - (into + (turn == 0 && into < -1.5f ? into * Bounce : 0f)) * each) - pushes[i];
                    pushes[i] += push;
                    speed += n * (push / mass);
                    spin += lever * (push / turnMass);
                    v = speed + Vector3.Cross(spin, arm);
                    var slide = v - n * Vector3.Dot(v, n);
                    float fast = slide.magnitude;
                    if (fast < 1e-5f) continue;
                    var way = slide / fast;
                    var twist = Vector3.Cross(arm, way);
                    float rub = Mathf.Min(rubs * pushes[i], fast / (1f / mass + twist.sqrMagnitude / turnMass));
                    speed -= way * (rub / mass);
                    spin -= twist * (rub / turnMass);
                }
            var move = Vector3.zero;
            float sunk = 0f;
            for (int i = 0; i < m; i++)
            {
                float more = touch[i].deep - Slack - Vector3.Dot(move, touch[i].n);
                sunk = Mathf.Max(sunk, touch[i].deep);
                if (more > 0f) move += touch[i].n * (more * 0.7f);
            }
            p.at += move;
            spin *= 0.985f;
            p.Stand();
            float still = speed.magnitude + spin.magnitude * p.round;
            calm = still < 0.3f + 0.15f * Mathf.Min(1f, t / 900f) && (sunk < 0.09f || t > Longest - 400 && sunk < 0.2f) ? calm + 1 : 0;
            if (calm < 10) continue;
            if (p.at.y > mayLie && kicks++ < 14)
            {
                speed += outward * (2.5f + 0.4f * kicks) + Vector3.up * 1.5f;
                calm = 0;
                continue;
            }
            p.still = true;
            break;
        }
        if (p.still) Keep(p);
        else
        {
            restless++;
            lost += p.volume;
        }
    }
}
