// The thin falls of the Evening Door (#1660): water that seeps from its red soils and comes down the flows, from each step's lip through the free air to the next step, and from the lowest lip toward the sea, which it seldom reaches in a wind: the longer a drop has been in the air the farther the wind has carried it (Carried) and the less of it is left together (Left). Made from the rock itself, as a ribbon that turns to the eye and puffs of spray where it strikes and where it is blown apart; Shaders/BlownFalls.shader moves both by the same sums.
using System.Collections.Generic;
using UnityEngine;

public static class BlownFalls
{
    public struct Row
    {
        public Vector3 at;
        public float age, along;
        public bool strikes;
    }

    public sealed class Piece
    {
        public readonly List<Vector3> at = new(), outward = new();
        public readonly List<Vector4> corner = new(), more = new();
        public readonly List<int> tris = new();
    }

    public readonly struct Thread
    {
        public readonly Vector2 at, outward;
        public readonly float from, to;

        public Thread(float x, float z, float outX, float outZ, float from, float to) => (at, outward, this.from, this.to) = (new Vector2(x, z + RockColumns.North), new Vector2(outX, outZ), from, to);
    }

    public static readonly Thread[] Threads = { new(-335f, 131f, -1f, 0f, 20f, 152f), new(-330f, -141f, -1f, 0f, 1f, 140f), new(-112f, 226f, 0.3f, -0.954f, 1f, 145f) };

    public const float Leaves = 1.3f, Pulls = 9.81f, Fastest = 19f, Clear = 0.35f, Juts = 1.6f, RowEvery = 0.12f, WithinReach = 70f, Beside = 3f, Takes = 0.3f, HoldsFor = 22f, ShownWithin = 2600f, Narrow = 0.6f, Widens = 0.42f, Runs = 7f;
    const float Look = 0.5f;

    public static Vector3 Carried(Vector3 wind, Vector3 outward, float age)
    {
        wind.y = 0f;
        wind -= outward * (0.9f * Mathf.Min(0f, Vector3.Dot(wind, outward)));
        return wind * (age - (1f - Mathf.Exp(-Takes * age)) / Takes);
    }

    public static float Left(float wind, float age) => 1f - Mathf.Clamp01((wind * age - 0.3f * HoldsFor) / (0.7f * HoldsFor));

    static float[] Face(DoorRock rock, in Thread t)
    {
        var face = new float[Mathf.CeilToInt((t.to + 6f) / Look)];
        System.Array.Fill(face, float.MinValue);
        var aside = new Vector2(-t.outward.y, t.outward.x);
        foreach (var c in rock.cubes)
        {
            var s = c.levels[1];
            for (int k = 0; k < s.tris.Length; k += 3)
            {
                Vector3 a = Turned(s.at[s.tris[k]], t, aside), b = Turned(s.at[s.tris[k + 1]], t, aside), d = Turned(s.at[s.tris[k + 2]], t, aside);
                if (Mathf.Min(a.x, Mathf.Min(b.x, d.x)) <= 0f && Mathf.Max(a.x, Mathf.Max(b.x, d.x)) >= 0f) Crossed(face, a, b, d);
            }
        }
        return face;
    }

    static void Crossed(float[] face, Vector3 a, Vector3 b, Vector3 d)
    {
        float low = Mathf.Min(a.y, Mathf.Min(b.y, d.y)), high = Mathf.Max(a.y, Mathf.Max(b.y, d.y));
        float ux = b.x - a.x, uy = b.y - a.y, vx = d.x - a.x, vy = d.y - a.y, det = ux * vy - vx * uy;
        if (Mathf.Abs(det) < 1e-6f) return;
        for (int y = Mathf.Max(0, Mathf.CeilToInt(low / Look)); y < face.Length && y * Look <= high; y++)
        {
            float px = -a.x, py = y * Look - a.y, u = (px * vy - vx * py) / det, v = (ux * py - px * uy) / det;
            if (u < 0f || v < 0f || u + v > 1f) continue;
            float off = a.z + (b.z - a.z) * u + (d.z - a.z) * v;
            if (Mathf.Abs(off) < WithinReach) face[y] = Mathf.Max(face[y], off);
        }
    }

    static Vector3 Turned(Vector3 p, in Thread t, Vector2 aside)
    {
        var off = new Vector2(p.x, p.z) - t.at;
        return new Vector3(Vector2.Dot(off, aside), p.y, Vector2.Dot(off, t.outward));
    }

    public static List<Row> Fallen(DoorRock rock, Thread t)
    {
        var face = Face(rock, t);
        var rows = new List<Row>();
        int top = (int)(t.to / Look);
        while (top > 0 && face[top] <= float.MinValue) top--;
        float y = top * Look, off = face[top] + Clear, down = 0.6f, age = 0f, along = 0f, since = 0f;
        var was = new Vector2(off, y);
        Vector3 At(float up, float o) => new(t.at.x + t.outward.x * o, up, t.at.y + t.outward.y * o);
        rows.Add(new Row { at = At(y, off) });
        const float Step = 0.02f;
        while (y > 0f)
        {
            down = Mathf.Min(Fastest, down + Pulls * Step);
            off += Leaves * Step;
            y -= down * Step;
            age += Step;
            since += Step;
            int here = Mathf.Clamp((int)(y / Look), 0, face.Length - 1);
            float juts = face[here] + Clear - off;
            bool strikes = juts > Juts && age > 0.4f;
            off += Mathf.Max(0f, juts);
            if (since < RowEvery && !strikes && y > 0f) continue;
            along += (new Vector2(off, y) - was).magnitude;
            was = new Vector2(off, y);
            rows.Add(new Row { at = At(Mathf.Max(y, 0f), off), age = age, along = along, strikes = strikes || y <= 0f });
            since = 0f;
            if (!strikes) continue;
            (age, down) = (0f, 0.6f);
            rows.Add(new Row { at = At(Mathf.Max(y, 0f), off), along = along });
        }
        return rows;
    }

    static float U(int k, int what) => Seeded.Unit(16690, k, what);

    public static Piece Of(DoorRock rock)
    {
        var p = new Piece();
        int puff = 0;
        foreach (var t in Threads)
        {
            var rows = Fallen(rock, t);
            var outward = new Vector3(t.outward.x, 0f, t.outward.y);
            for (int k = 0; k < rows.Count; k++)
            {
                var r = rows[k];
                var next = rows[Mathf.Min(k + 1, rows.Count - 1)].at;
                int first = p.at.Count;
                for (int side = -1; side <= 1; side += 2)
                {
                    p.at.Add(r.at);
                    p.outward.Add(outward);
                    p.corner.Add(new Vector4(side, r.along, 0f, 0f));
                    p.more.Add(new Vector4(r.age, 0f, 0f, 0f));
                }
                if (k + 1 < rows.Count && (next - r.at).sqrMagnitude > 1e-4f) p.tris.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
                if (r.strikes)
                    for (int n = r.age > 2f ? 12 : 4; n > 0; n--, puff++) Puff(p, r.at + Vector3.up * 0.8f, outward, r.age, 0.8f + 0.55f * r.age, 0f, puff);
                else if (r.age > 1.6f)
                    for (int n = 0; n < 2; n++, puff++) Puff(p, r.at, outward, r.age, 1.2f + 1.1f * r.age, 1f, puff);
            }
        }
        return p;
    }

    static void Puff(Piece p, Vector3 at, Vector3 outward, float age, float size, float blown, int key)
    {
        int first = p.at.Count;
        for (int k = 0; k < 4; k++)
        {
            p.at.Add(at + new Vector3(U(key, 1) - 0.5f, 0.5f * U(key, 2), U(key, 3) - 0.5f) * size);
            p.outward.Add(outward);
            p.corner.Add(new Vector4(k % 2 * 2 - 1, k / 2 * 2 - 1, 1f + blown, size * (0.7f + 0.6f * U(key, 4))));
            p.more.Add(new Vector4(age, U(key, 5), 2.4f + 2.2f * U(key, 6), 0f));
        }
        p.tris.AddRange(new[] { first, first + 1, first + 2, first + 2, first + 1, first + 3 });
    }
}
