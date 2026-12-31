// The corners and triangles a plank walk is drawn from (brief 700), with the few shapes it is made of: a rough log, a board worn at its edges, a rope or a rod, a link, a block. A corner says what stuff it is, where on the piece it lies, and how it sinks when somebody stands there.
using System.Collections.Generic;
using UnityEngine;

public static class PlankStuff
{
    public const float Wood = 0f, Iron = 1f, Stone = 2f, Rope = 3f, Cloth = 4f, Hole = 5f, Bronze = 6f, Step = 7f;
}

public struct PlankSinks
{
    public float board, within, beam, share;

    public PlankSinks(float board, float within, float beam, float share) => (this.board, this.within, this.beam, this.share) = (board, within, beam, share);

    public static PlankSinks Still => new(0f, 0f, 0f, 0f);
}

public sealed class PlankPieces
{
    public readonly List<Vector3> at = new(), normal = new();
    public readonly List<Color> tint = new();
    public readonly List<Vector4> more = new(), sinks = new();
    public readonly List<int> tris = new();

    public Color paint = Color.white;
    public float stuff, own;

    public int Corner(Vector3 p, Vector3 n, float u, float v, PlankSinks s)
    {
        at.Add(p);
        normal.Add(n);
        tint.Add(new Color(paint.r, paint.g, paint.b, own));
        more.Add(new Vector4(stuff, u, v, own));
        sinks.Add(new Vector4(s.board, s.within, s.beam, s.share));
        return at.Count - 1;
    }

    public int Take(PlankPieces from, int k)
    {
        at.Add(from.at[k]);
        normal.Add(from.normal[k]);
        tint.Add(from.tint[k]);
        more.Add(from.more[k]);
        sinks.Add(from.sinks[k]);
        return at.Count - 1;
    }

    public void Quad(int a, int b, int c, int d)
    {
        Three(a, b, c);
        Three(a, c, d);
    }

    void Three(int a, int b, int c)
    {
        Vector3 n = Vector3.Cross(at[b] - at[a], at[c] - at[a]);
        bool right = Vector3.Dot(n, normal[a] + normal[b] + normal[c]) >= 0f;
        tris.Add(a);
        tris.Add(right ? b : c);
        tris.Add(right ? c : b);
    }

    public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, float wide, float tall, PlankSinks sa, PlankSinks sb)
    {
        Vector3 n = Vector3.Cross(b - a, d - a).normalized;
        if (Vector3.Dot(n, outward) < 0f) n = -n;
        Quad(Corner(a, n, 0f, 0f, sa), Corner(b, n, wide, 0f, sb), Corner(c, n, wide, tall, sb), Corner(d, n, 0f, tall, sa));
    }

    public void Log(Vector3 from, Vector3 to, float thickFrom, float thickTo, int sides, int rings, float rough, int salt, PlankSinks sa, PlankSinks sb, bool capA = false, bool capB = true)
    {
        Vector3 way = (to - from).normalized, across = Vector3.Cross(way, Mathf.Abs(way.y) > 0.8f ? Vector3.right : Vector3.up).normalized, over = Vector3.Cross(across, way);
        float far = (to - from).magnitude;
        int first = at.Count;
        for (int r = 0; r <= rings; r++)
        {
            float t = (float)r / rings, half = Mathf.Lerp(thickFrom, thickTo, t) * 0.5f;
            var sunk = new PlankSinks(sa.board, Mathf.Lerp(sa.within, sb.within, t), Mathf.Lerp(sa.beam, sb.beam, t), Mathf.Lerp(sa.share, sb.share, t));
            Vector3 bent = over * (rough * 0.4f * (Seeded.Unit(salt, r, 3) - 0.5f)) + across * (rough * 0.4f * (Seeded.Unit(salt, r, 5) - 0.5f));
            for (int k = 0; k <= sides; k++)
            {
                float turn = 6.2831853f * k / sides + 0.5f, wide = half * (1f + rough * (Seeded.Unit(salt, r, k % sides + 20) - 0.5f) * 2.4f);
                Vector3 n = across * Mathf.Cos(turn) + over * Mathf.Sin(turn);
                Corner(from + way * (far * t) + bent * half * 2f + n * wide, n, far * t, turn * half, sunk);
            }
        }
        for (int r = 0; r < rings; r++)
            for (int k = 0; k < sides; k++) Quad(first + r * (sides + 1) + k, first + r * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k);
        if (capA) Cap(first, sides, -way, sa);
        if (capB) Cap(first + rings * (sides + 1), sides, way, sb);
    }

    void Cap(int from, int sides, Vector3 n, PlankSinks s)
    {
        var middle = Vector3.zero;
        for (int k = 0; k < sides; k++) middle += at[from + k];
        middle /= sides;
        int m = Corner(middle, n, 0f, 40f, s);
        for (int k = 0; k <= sides; k++) Corner(at[from + k], n, (at[from + k] - middle).magnitude, 40f, s);
        for (int k = 0; k < sides; k++) Three(m, m + 1 + k, m + 2 + k);
    }

    public void Rod(IReadOnlyList<Vector3> along, float thick, int sides, float turnsAMetre)
    {
        int first = at.Count;
        float gone = 0f;
        for (int r = 0; r < along.Count; r++)
        {
            Vector3 way = (along[Mathf.Min(r + 1, along.Count - 1)] - along[Mathf.Max(r - 1, 0)]).normalized, across = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized, over = Vector3.Cross(across, way);
            if (r > 0) gone += (along[r] - along[r - 1]).magnitude;
            for (int k = 0; k <= sides; k++)
            {
                float turn = 6.2831853f * k / sides;
                Vector3 n = across * Mathf.Cos(turn) + over * Mathf.Sin(turn);
                Corner(along[r] + n * (thick * 0.5f), n, gone, (float)k / sides + gone * turnsAMetre, PlankSinks.Still);
            }
        }
        for (int r = 0; r < along.Count - 1; r++)
            for (int k = 0; k < sides; k++) Quad(first + r * (sides + 1) + k, first + r * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k);
    }

    public void Link(Vector3 middle, Vector3 way, Vector3 over, float tall, float wide, float thick, int round = 10, int sides = 5)
    {
        Vector3 n = Vector3.Cross(way, over).normalized;
        int first = at.Count;
        for (int r = 0; r <= round; r++)
        {
            float turn = 6.2831853f * r / round, c = Mathf.Cos(turn), s = Mathf.Sin(turn);
            Vector3 ring = way * (c * (wide - thick) * 0.5f + (c >= 0f ? 1f : -1f) * (tall - wide) * 0.5f) + over * (s * (wide - thick) * 0.5f), out_ = (way * c + over * s).normalized;
            for (int k = 0; k <= sides; k++)
            {
                float t = 6.2831853f * k / sides;
                Vector3 m = out_ * Mathf.Cos(t) + n * Mathf.Sin(t);
                Corner(middle + ring + m * (thick * 0.5f), m, turn * wide * 0.5f, t * thick, PlankSinks.Still);
            }
        }
        for (int r = 0; r < round; r++)
            for (int k = 0; k < sides; k++) Quad(first + r * (sides + 1) + k, first + r * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k);
    }

    public void Block(Vector3[] low, Vector3[] top)
    {
        Vector3 middle = Vector3.zero;
        for (int k = 0; k < 4; k++) middle += (low[k] + top[k]) * 0.125f;
        void Side(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => Face(a, b, c, d, (a + b + c + d) * 0.25f - middle, (b - a).magnitude, (d - a).magnitude, PlankSinks.Still, PlankSinks.Still);
        Side(top[0], top[1], top[2], top[3]);
        Side(low[0], low[1], low[2], low[3]);
        for (int k = 0; k < 4; k++) Side(low[k], low[(k + 1) % 4], top[(k + 1) % 4], top[k]);
    }

    public void Turned(Vector3 foot, float[] wide, float[] up, int sides)
    {
        int first = at.Count;
        for (int r = 0; r < wide.Length; r++)
        {
            int a = Mathf.Max(0, r - 1), b = Mathf.Min(wide.Length - 1, r + 1);
            var slope = new Vector2(up[b] - up[a], wide[a] - wide[b]).normalized;
            for (int k = 0; k <= sides; k++)
            {
                float turn = 6.2831853f * k / sides, c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                Corner(foot + new Vector3(c * wide[r], up[r], s * wide[r]), new Vector3(c * slope.x, slope.y, s * slope.x), turn * wide[r], up[r], PlankSinks.Still);
            }
        }
        for (int r = 0; r < wide.Length - 1; r++)
            for (int k = 0; k < sides; k++) Quad(first + r * (sides + 1) + k, first + r * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k + 1, first + (r + 1) * (sides + 1) + k);
    }

    public void Board(Vector3 a, Vector3 b, Vector3 side, Vector2 wideA, Vector2 wideB, float thick, int steps, float worn, int salt, PlankSinks sa, PlankSinks sb)
    {
        Vector3 way = (b - a).normalized, over = Vector3.Cross(way, side).normalized;
        if (over.y < 0f) over = -over;
        float far = (b - a).magnitude, h = thick * 0.5f, bevel = Mathf.Min(0.009f, h * 0.5f);
        var ring = new Vector3[steps + 1][];
        var sunk = new PlankSinks[steps + 1];
        for (int r = 0; r <= steps; r++)
        {
            float t = (float)r / steps, x0 = Mathf.Lerp(wideA.x, wideB.x, t) + worn * 0.011f * Seeded.Unit(salt, r, 1), x1 = Mathf.Lerp(wideA.y, wideB.y, t) - worn * 0.011f * Seeded.Unit(salt, r, 2);
            float bow = worn * 0.012f * (Seeded.Unit(salt, r, 4) - 0.5f) * (r == 0 || r == steps ? 0.4f : 1f), cup = worn * 0.006f * Seeded.Unit(salt, 0, 6), tips = worn * 0.012f * (Seeded.Unit(salt, 0, 7) - 0.5f) * (2f * t - 1f);
            float ragged = r == 0 || r == steps ? worn * 0.03f : 0f, r0 = ragged * Seeded.Unit(salt, r, 8), r1 = ragged * Seeded.Unit(salt, r, 9), sign = r == 0 ? 1f : -1f;
            Vector3 P(float x, float y, float back) => a + way * (far * t + sign * back) + side * x + over * (y + bow + tips * (x / Mathf.Max(0.05f, x1)));
            ring[r] = new[] { P(x0, -h + cup, r0), P(x0, h - bevel + cup, r0), P(x0 + bevel, h + cup, r0), P((x0 + x1) * 0.5f, h, (r0 + r1) * 0.5f), P(x1 - bevel, h + cup, r1), P(x1, h - bevel + cup, r1), P(x1, -h + cup, r1) };
            sunk[r] = new PlankSinks(sa.board, Mathf.Lerp(sa.within, sb.within, t), Mathf.Lerp(sa.beam, sb.beam, t), Mathf.Lerp(sa.share, sb.share, t));
        }
        var outs = new[] { -side, over - side, over, over, over + side, side, -over };
        for (int r = 0; r < steps; r++)
            for (int k = 0; k < 7; k++)
            {
                int m = (k + 1) % 7;
                Vector3 n = Vector3.Cross(ring[r + 1][k] - ring[r][k], ring[r][m] - ring[r][k]).normalized;
                if (Vector3.Dot(n, outs[k]) < 0f) n = -n;
                float u0 = far * r / steps, u1 = far * (r + 1) / steps, v0 = Vector3.Dot(ring[r][k] - a, side), v1 = Vector3.Dot(ring[r][m] - a, side);
                if (k is 0 or 5) (v0, v1) = (v0 + 3f, v1 + 3f + thick);
                Quad(Corner(ring[r][k], n, u0, v0, sunk[r]), Corner(ring[r][m], n, u0, v1, sunk[r]), Corner(ring[r + 1][m], n, u1, v1, sunk[r + 1]), Corner(ring[r + 1][k], n, u1, v0, sunk[r + 1]));
            }
        foreach (int r in new[] { 0, steps })
        {
            Vector3 n = r == 0 ? -way : way;
            int first = at.Count;
            for (int k = 0; k < 7; k++) Corner(ring[r][k], n, Vector3.Dot(ring[r][k] - a, side), 40f + Vector3.Dot(ring[r][k] - a, over), sunk[r]);
            for (int k = 1; k < 6; k++) Three(first, first + k, first + k + 1);
        }
    }
}
