// Where a fallen stone comes to rest (#1660): it sinks until it touches, and tips about what it touches until its middle can go no lower. That is always on three places with its middle between them, found as the flat that lies on the three highest places round the middle. Where those three lie steeper than loose stone holds, it slides down and is asked again. A stone already lying is part of the bed for the next, so none lies inside another.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RestingStone
{
    public readonly Vector3[] corners, ways;
    public readonly float[] past;
    public readonly float round;
    public Vector3 at, right = Vector3.right, up = Vector3.up, ahead = Vector3.forward;
    readonly Vector3[] stood, turned;
    readonly float[] reach;

    public RestingStone(Vector3[] corners, Vector3[] ways, float[] past)
    {
        (this.corners, this.ways, this.past) = (corners, ways, past);
        foreach (var c in corners) round = Mathf.Max(round, c.magnitude);
        stood = new Vector3[corners.Length];
        turned = new Vector3[ways.Length];
        reach = new float[ways.Length];
    }

    public static RestingStone Of(ConvexRock rock, Vector3 middle, float size)
    {
        var corners = rock.Corners().ToArray();
        for (int k = 0; k < corners.Length; k++) corners[k] = (corners[k] - middle) * size;
        var ways = new Vector3[rock.cuts.Count];
        var past = new float[ways.Length];
        for (int f = 0; f < ways.Length; f++)
        {
            ways[f] = rock.cuts[f].n;
            past[f] = (rock.cuts[f].d - Vector3.Dot(ways[f], middle)) * size;
        }
        return new RestingStone(corners, ways, past);
    }

    public Vector3 Turned(Vector3 p) => right * p.x + up * p.y + ahead * p.z;

    public void Stand()
    {
        for (int k = 0; k < stood.Length; k++) stood[k] = at + Turned(corners[k]);
        for (int f = 0; f < turned.Length; f++)
        {
            turned[f] = Turned(ways[f]);
            reach[f] = past[f] + Vector3.Dot(turned[f], at);
        }
    }

    public IReadOnlyList<Vector3> Stood => stood;

    public bool Over(float x, float z, out float low, out float high)
    {
        low = float.MinValue;
        high = float.MaxValue;
        for (int f = 0; f < turned.Length; f++)
        {
            var n = turned[f];
            float left = reach[f] - n.x * x - n.z * z;
            if (n.y > 1e-4f) high = Mathf.Min(high, left / n.y);
            else if (n.y < -1e-4f) low = Mathf.Max(low, left / n.y);
            else if (left < 0f) return false;
        }
        return low <= high;
    }

    public float Deep(Vector3 p)
    {
        float least = float.MaxValue;
        for (int f = 0; f < turned.Length; f++) least = Mathf.Min(least, reach[f] - Vector3.Dot(turned[f], p));
        return least;
    }

    public void Tip(Vector3 round, float by)
    {
        float c = Mathf.Cos(by), s = Mathf.Sin(by);
        Vector3 Round(Vector3 v) => v * c + Vector3.Cross(round, v) * s + round * (Vector3.Dot(round, v) * (1f - c));
        ahead = Round(ahead).normalized;
        up = Round(up);
        right = Vector3.Cross(up, ahead).normalized;
        up = Vector3.Cross(ahead, right);
    }
}

public sealed class StoneRest
{
    public const float Holds = 0.95f, HoldsWedged = 1.6f, Pressed = 0.03f, PressedMore = 0.03f, PressedMost = 0.075f, MostTip = 0.3f, Inside = 0.17f, Hand = 0.075f;
    const int Turns = 14, Slides = 12, Across = 7;

    readonly Func<float, float, float, float> bed;
    readonly List<Vector3> gaps = new();
    readonly Vector3[] on = new Vector3[3];
    public readonly List<RestingStone> near = new();

    public StoneRest(Func<float, float, float, float> bed) => this.bed = bed;

    float Bed(float x, float z, float from)
    {
        float y = bed(x, z, from);
        foreach (var o in near)
            if ((o.at.x - x) * (o.at.x - x) + (o.at.z - z) * (o.at.z - z) < o.round * o.round && o.Over(x, z, out _, out float high)) y = Mathf.Max(y, high);
        return y;
    }

    void Gaps(RestingStone s, float from)
    {
        gaps.Clear();
        s.Stand();
        foreach (var c in s.Stood) Gap(s, c.x, c.z, c.y, from);
        float each = 2f * s.round / Across;
        for (int j = 0; j < Across; j++)
            for (int i = 0; i < Across; i++)
            {
                float x = s.at.x - s.round + (i + 0.5f) * each, z = s.at.z - s.round + (j + 0.5f) * each;
                if (s.Over(x, z, out float low, out _)) Gap(s, x, z, low, from);
            }
    }

    void Gap(RestingStone s, float x, float z, float low, float from) => gaps.Add(new Vector3(x - s.at.x, Bed(x, z, from) - low, z - s.at.z));

    static float Turn(in Vector3 a, in Vector3 b) => a.x * b.z - a.z * b.x;

    static bool Round(in Vector3 a, in Vector3 b, in Vector3 c)
    {
        float u = Turn(a, b), v = Turn(b, c), w = Turn(c, a);
        return u >= 0f && v >= 0f && w >= 0f || u <= 0f && v <= 0f && w <= 0f;
    }

    void Lies(float round, out float alongX, out float alongZ)
    {
        float most = Highest(), wide = 6f * round;
        float low = most - 1.5f * wide;
        on[0] = new Vector3(wide, low, 0f);
        on[1] = new Vector3(-0.5f * wide, low, 0.866f * wide);
        on[2] = new Vector3(-0.5f * wide, low, -0.866f * wide);
        alongX = alongZ = 0f;
        for (int turn = 0; turn < 60; turn++)
        {
            Vector3 u = on[1] - on[0], v = on[2] - on[0];
            float det = Turn(u, v);
            if (Mathf.Abs(det) < 1e-9f) break;
            alongX = (u.y * v.z - v.y * u.z) / det;
            alongZ = (u.x * v.y - v.x * u.y) / det;
            float rise = on[0].y - alongX * on[0].x - alongZ * on[0].z;
            float over = 1e-4f;
            int best = -1;
            for (int k = 0; k < gaps.Count; k++)
            {
                float by = gaps[k].y - rise - alongX * gaps[k].x - alongZ * gaps[k].z;
                if (by <= over) continue;
                over = by;
                best = k;
            }
            if (best < 0) break;
            var p = gaps[best];
            if (Round(p, on[1], on[2])) on[0] = p;
            else if (Round(on[0], p, on[2])) on[1] = p;
            else on[2] = p;
        }
    }

    float Highest()
    {
        float most = float.MinValue;
        foreach (var g in gaps) most = Mathf.Max(most, g.y);
        return most;
    }

    public bool Settles(RestingStone s, float from)
    {
        Gaps(s, from);
        s.at.y += Highest();
        return Stands(s.round) && Clear(s);
    }

    bool Clear(RestingStone s)
    {
        s.Stand();
        float most = Hand - PressedBy(s.round);
        foreach (var o in near)
        {
            if ((o.at - s.at).magnitude > o.round + s.round) continue;
            foreach (var c in s.Stood)
                if (o.Deep(c) > most) return false;
            foreach (var c in o.Stood)
                if (s.Deep(c) > most) return false;
        }
        return true;
    }

    static float PressedBy(float round) => Mathf.Min(PressedMost, Pressed + PressedMore * round);

    static readonly Vector2[] ways = Around();

    static Vector2[] Around()
    {
        var all = new Vector2[16];
        for (int k = 0; k < all.Length; k++) all[k] = new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f));
        return all;
    }

    bool Stands(float round)
    {
        float touches = Highest() - 0.85f * PressedBy(round);
        gaps.RemoveAll(g => g.y < touches);
        foreach (var way in ways)
        {
            float far = float.MinValue;
            foreach (var g in gaps) far = Mathf.Max(far, g.x * way.x + g.z * way.y);
            if (far < Inside * round) return false;
        }
        return true;
    }

    Vector2 Falls(RestingStone s, float from)
    {
        float xx = 1e-4f, xz = 0f, zz = 1e-4f, xy = 0f, zy = 0f, mx = 0f, my = 0f, mz = 0f;
        for (int k = 0; k < gaps.Count; k++)
        {
            var g = gaps[k];
            g.y = Bed(s.at.x + g.x, s.at.z + g.z, from);
            gaps[k] = g;
            mx += g.x;
            my += g.y;
            mz += g.z;
        }
        (mx, my, mz) = (mx / gaps.Count, my / gaps.Count, mz / gaps.Count);
        foreach (var g in gaps)
        {
            float x = g.x - mx, y = g.y - my, z = g.z - mz;
            xx += x * x;
            xz += x * z;
            zz += z * z;
            xy += x * y;
            zy += z * y;
        }
        float det = xx * zz - xz * xz;
        return det < 1e-9f ? Vector2.zero : new Vector2(-(xy * zz - zy * xz) / det, -(zy * xx - xy * xz) / det);
    }

    public bool Settle(RestingStone s, float mayRise)
    {
        float from = s.at.y;
        for (int slide = 0; slide <= Slides; slide++)
        {
            bool stands = false;
            for (int turn = 0; turn < Turns && !stands; turn++)
            {
                Gaps(s, from + mayRise);
                s.at.y += Highest();
                Lies(s.round, out float alongX, out float alongZ);
                stands = Stands(s.round);
                float steep = Mathf.Sqrt(alongX * alongX + alongZ * alongZ);
                if (!stands && steep > 0f) s.Tip(new Vector3(-alongZ / steep, 0f, alongX / steep), Mathf.Min(turn < 7 ? MostTip : 0.1f, Mathf.Atan(steep)));
            }
            bool risen = s.at.y > from + mayRise;
            var down = Vector2.zero;
            if (stands && !risen)
            {
                down = Falls(s, from + mayRise);
                float falls = down.magnitude, reach = 0.9f * s.round / Mathf.Max(falls, 1e-3f);
                if (falls <= Holds || falls <= HoldsWedged && Bed(s.at.x + down.x * reach, s.at.z + down.y * reach, from + mayRise) > s.at.y - 0.3f * s.round)
                    if (Clear(s)) return true;
            }
            else
            {
                down = Lowest(s, from + mayRise);
                s.Tip(s.ahead, 0.7f);
            }
            s.at += new Vector3(down.x, 0f, down.y).normalized * (0.35f * s.round);
            s.at.y = risen ? from : s.at.y + 0.4f * s.round;
        }
        return false;
    }

    Vector2 Lowest(RestingStone s, float from)
    {
        float least = float.MaxValue;
        var best = Vector2.zero;
        for (int k = 0; k < ways.Length; k += 2)
        {
            float bed = 0f;
            for (int far = 1; far <= 2; far++) bed += Bed(s.at.x + ways[k].x * far * 0.6f * s.round, s.at.z + ways[k].y * far * 0.6f * s.round, from);
            if (bed >= least) continue;
            least = bed;
            best = ways[k];
        }
        return best;
    }

    public static void Press(RestingStone s) => s.at.y -= PressedBy(s.round);
}
