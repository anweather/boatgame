// Which columns of basalt stand in a wall by a river (#1770, RiverWall.columned): one lattice of columns over the whole land, so that two walls that meet share theirs. Those within reach of the wall's line stand; the front ones are broken off lower or step out. They stand in sets of a few: some sets lean, some have lost their upper half together. Before a great fall two or three lie fallen, one end on the rock and the other in the pool. Land/RiverColumns makes their shape and ValleyLife puts ferns where one broke off beside a taller.
using System.Collections.Generic;
using UnityEngine;

public struct RiverColumn
{
    public Vector2 at, leans;
    public float top, foot, along;
    public int set;
    public bool stands;

    public bool Shuts(in RiverColumn beside) => beside.stands && beside.set == set;

    public Vector2 At(Vector2 p, float up) => p + leans * (up - foot);
}

public struct RiverColumnLies
{
    public Vector3 from, to;
    public float round;
    public int salt;
}

public sealed class RiverColumnsLaid
{
    public const float Apart = 1.02f, Row = 0.866f, Strays = 0.75f, Behind = 2.7f, StandsOut = 0.9f, Front = 1.15f, Broken = 0.7f, LipWithin = 3.4f, LipBack = 0.8f, GateRoom = 0.4f, GateLong = 4f, GateBack = -0.2f;
    public const float SetWide = 3.3f, LeanShare = 0.42f, LeanLeast = 0.09f, LeanMost = 0.24f, LostShare = 0.3f, StumpShare = 0.2f, FernStep = 0.5f, FernShare = 0.3f, FernSpray = 0.75f;
    const int Salt = 540;

    int i0, j0, wide, deep;
    RiverColumn[] all;

    public RiverColumn At(int i, int j) => i < i0 || j < j0 || i >= i0 + wide || j >= j0 + deep ? new RiverColumn { at = Middle(i, j) } : all[(j - j0) * wide + i - i0];

    public IEnumerable<(int i, int j)> Standing()
    {
        for (int k = 0; k < all.Length; k++)
            if (all[k].stands) yield return (i0 + k % wide, j0 + k / wide);
    }

    public static float U(int i, int j, int what) => RiverNoise.Hash(Salt + what, i, j);

    public static Vector2 Middle(int i, int j) => new((i + 0.5f * (j & 1) + Strays * (U(i, j, 0) - 0.5f)) * Apart, (j + Strays * (U(i, j, 1) - 0.5f)) * Row * Apart);

    public static RiverColumnsLaid Of(RiverWallLine t)
    {
        Vector2 lo = Vector2.one * 1e9f, hi = -lo;
        foreach (var p in t.line) (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        lo -= Vector2.one * (Behind + 1f);
        hi += Vector2.one * (Behind + 1f);
        var on = new RiverColumnsLaid { i0 = Mathf.FloorToInt(lo.x / Apart) - 1, j0 = Mathf.FloorToInt(lo.y / (Row * Apart)) - 1 };
        (on.wide, on.deep) = (Mathf.CeilToInt(hi.x / Apart) + 1 - on.i0, Mathf.CeilToInt(hi.y / (Row * Apart)) + 1 - on.j0);
        on.all = new RiverColumn[on.wide * on.deep];
        GridRows.Each(on.deep, row =>
        {
            for (int k = 0; k < on.wide; k++) on.all[row * on.wide + k] = One(t, on.i0 + k, on.j0 + row);
        });
        return on;
    }

    public static bool By(List<RiverWall> walls, Vector2 p, float room) => walls.Exists(w => w.columned && !w.crag && w.line.Exists(q => (q - p).sqrMagnitude < room * room));

    static (int i, int j, Vector2 at) SetOf(Vector2 p)
    {
        int bi = Mathf.FloorToInt(p.x / SetWide), bj = Mathf.FloorToInt(p.y / SetWide);
        float best = float.MaxValue;
        (int, int, Vector2) found = default;
        for (int k = 0; k < 9; k++)
        {
            int i = bi + k % 3 - 1, j = bj + k / 3 - 1;
            var at = new Vector2(i + 0.15f + 0.7f * U(i, j, 20), j + 0.15f + 0.7f * U(i, j, 21)) * SetWide;
            float d = (at - p).sqrMagnitude;
            if (d < best) (best, found) = (d, (i, j, at));
        }
        return found;
    }

    static RiverColumn One(RiverWallLine t, int i, int j)
    {
        var c = new RiverColumn { at = Middle(i, j) };
        float best = float.MaxValue;
        int near = 0;
        for (int k = 0; k < t.line.Length; k++)
        {
            float d = (t.line[k] - c.at).sqrMagnitude;
            if (d < best) (best, near) = (d, k);
        }
        var off = c.at - t.line[near];
        float outside = Vector2.Dot(off, t.outs[near]), aside = Mathf.Abs(off.x * t.outs[near].y - off.y * t.outs[near].x);
        c.along = near * t.every;
        float front = StandsOut * RiverNoise.Along(t.wall.seed + 31, c.along / 3.1f) + 0.55f * (U(i, j, 2) - 0.5f);
        if (t.tops[near] > t.lip + 0.8f && t.wall.sprayTo > 0f) front = Mathf.Max(front, BesideTheLip(t, near));
        if (outside > front || outside < -Behind || aside > 0.75f * Apart) return c;
        (c.top, c.foot) = (t.tops[near], t.feet[near]);
        if (InTheGate(t.wall, c.at))
        {
            if (outside > GateBack) return c;
            c.top = Mathf.Min(c.top, t.lip - 0.05f);
        }
        float ground = t.wall.under(c.at), tall = c.top - Mathf.Max(ground, c.foot), forward = 1f - (front - outside) / Front;
        var (si, sj, middle) = SetOf(c.at);
        bool byTheLip = t.wall.sprayTo > 0f && (middle - t.wall.sprayFrom).magnitude < LipWithin + 0.5f * SetWide;
        if (forward > 0f && U(i, j, 3) < Broken) c.top -= tall * (U(i, j, 15) < StumpShare ? 0.5f + 0.35f * U(i, j, 4) : 0.12f + 0.62f * U(i, j, 4) * U(i, j, 5)) * Mathf.Clamp01(0.4f + forward);
        if (outside > -1.4f && U(si, sj, 22) < LostShare) c.top -= tall * (0.1f + 0.3f * U(si, sj, 23));
        c.top += 0.4f * (U(i, j, 6) - 0.75f);
        if (outside < -1.4f) c.top = Mathf.Min(c.top, ground + 0.25f * U(i, j, 7));
        c.stands = c.top > ground + 0.02f && c.top > c.foot + 0.1f;
        c.foot = Mathf.Min(c.foot, ground) - 0.4f;
        if (U(si, sj, 24) >= LeanShare || byTheLip) return c;
        c.set = 1 + ((si & 1023) << 10 | sj & 1023);
        float turn = 2f * U(si, sj, 25) - 1f;
        var along = new Vector2(-t.outs[near].y, t.outs[near].x);
        c.leans = (along * turn + t.outs[near] * (0.7f * (1f - Mathf.Abs(turn)))).normalized * Mathf.Lerp(LeanLeast, LeanMost, U(si, sj, 26));
        return c;
    }

    static bool InTheGate(RiverWall wall, Vector2 p)
    {
        var off = p - wall.sprayFrom;
        return wall.gateHalf > 0f && Mathf.Abs(off.x * wall.gateWay.y - off.y * wall.gateWay.x) < wall.gateHalf + GateRoom && Mathf.Abs(Vector2.Dot(off, wall.gateWay)) < GateLong;
    }

    static float BesideTheLip(RiverWallLine t, int near)
    {
        Vector2 to = t.wall.sprayFrom - t.line[near], out_ = t.outs[near];
        return (Vector2.Dot(to, out_) - LipBack) * RiverNoise.Ease(LipWithin, LipWithin * 0.5f, Mathf.Abs(to.x * out_.y - to.y * out_.x));
    }

    public List<(Vector3 at, Vector2 faces)> Ferns(RiverWall wall)
    {
        var all = new List<(Vector3, Vector2)>();
        foreach (var (i, j) in Standing())
        {
            var c = At(i, j);
            float ground = wall.under(c.at), most = 0f;
            var taller = Vector2.zero;
            for (int k = 0; k < 9; k++)
            {
                var o = At(i + k % 3 - 1, j + k / 3 - 1);
                if (!o.stands || (o.at - c.at).magnitude > 1.5f * Apart || o.top - c.top <= most) continue;
                (most, taller) = (o.top - c.top, o.at - c.at);
            }
            float spray = wall.sprayTo > 0f ? RiverNoise.Ease(wall.sprayTo * 1.5f, wall.sprayTo * 0.5f, (c.at - wall.sprayFrom).magnitude) : 0f;
            if (most < FernStep || c.top < ground + 0.3f || U(i, j, 30) > Mathf.Lerp(FernShare, FernSpray, spray)) continue;
            var at = c.At(c.at, c.top) + taller * 0.32f;
            if (wall.under(at) > c.top - 0.05f) continue;
            all.Add((new Vector3(at.x, c.top - 0.04f, at.y), -taller.normalized));
        }
        return all;
    }

    public const float FromSpray = 10f;
    static readonly (float aside, float before, float up, float asideTo, float beforeTo, float upTo, float round)[] Told =
    {
        (3.5f, 0.1f, 2.1f, 2.7f, 3.3f, 0.62f, 0.52f), (-3.9f, 0.5f, 1.45f, -3.1f, 3.9f, 0.5f, 0.46f), (-2.7f, 1.5f, 0.72f, -5.0f, 3.0f, 0.86f, 0.4f),
    };

    public static IEnumerable<RiverColumnLies> Fallen(RiverWallLine on)
    {
        if (on.wall.sprayTo < FromSpray || on.wall.hollowDeep > 0f) yield break;
        int near = 0;
        for (int k = 1; k < on.line.Length; k++)
            if ((on.line[k] - on.wall.sprayFrom).sqrMagnitude < (on.line[near] - on.wall.sprayFrom).sqrMagnitude) near = k;
        Vector2 out_ = on.outs[near], along = new(-out_.y, out_.x);
        Vector3 Place(float aside, float before, float up)
        {
            var p = on.wall.sprayFrom + along * aside + out_ * before;
            return new Vector3(p.x, on.wall.foot + up, p.y);
        }
        int salt = 0;
        foreach (var l in Told) yield return new RiverColumnLies { from = Place(l.aside, l.before, l.up), to = Place(l.asideTo, l.beforeTo, l.upTo), round = l.round, salt = on.wall.seed + 97 * salt++ };
    }
}
