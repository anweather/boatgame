// The plain sums a hand-shaped island is made with (#1625): smooth joins, a smooth noise fixed by its place, ridges, a coast drawn as a closed curve through points with the way in from it, and a line through points.
using System.Collections.Generic;
using UnityEngine;

public static class Shaping
{
    public static float Ease(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }

    public static float Between(float from, float to, float v) => Ease((v - from) / (to - from));

    public static float Most(float a, float b, float soft)
    {
        float u = Mathf.Clamp01(0.5f + 0.5f * (a - b) / soft);
        return b + (a - b) * u + soft * u * (1f - u);
    }

    public static float Least(float a, float b, float soft) => -Most(-a, -b, soft);

    static float Hashed(int x, int y, int salt)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            h = (h ^ (h >> 15)) * 2246822519u;
            h ^= h >> 13;
            return (h & 0xffffff) / 16777215f;
        }
    }

    public static float Unit(int x, int y, int salt) => Hashed(x, y, salt);

    public static float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        float Slope(int a, int b)
        {
            float turn = Hashed(i + a, j + b, salt) * 6.2831853f;
            return Mathf.Cos(turn) * (u - a) + Mathf.Sin(turn) * (v - b);
        }
        float su = u * u * u * (u * (u * 6f - 15f) + 10f), sv = v * v * v * (v * (v * 6f - 15f) + 10f);
        float low = Mathf.Lerp(Slope(0, 0), Slope(1, 0), su), high = Mathf.Lerp(Slope(0, 1), Slope(1, 1), su);
        return Mathf.Lerp(low, high, sv) * 1.45f;
    }

    public static float Rough(Vector2 p, float across, int turns, int salt)
    {
        float sum = 0f, share = 1f, whole = 0f;
        for (int k = 0; k < turns; k++)
        {
            sum += share * Noise(p.x / across + 13.7f * k, p.y / across - 7.1f * k, salt + k);
            whole += share;
            share *= 0.5f;
            across *= 0.5f;
        }
        return sum / whole;
    }

    public static float Ridged(Vector2 p, float across, int turns, int salt)
    {
        float sum = 0f, share = 1f, whole = 0f, over = 1f;
        for (int k = 0; k < turns; k++)
        {
            float r = 1f - Mathf.Abs(Noise(p.x / across + 5.3f * k, p.y / across + 9.9f * k, salt + k));
            r *= r;
            sum += share * r * over;
            over = Mathf.Clamp01(r * 1.6f);
            whole += share;
            share *= 0.5f;
            across *= 0.5f;
        }
        return sum / whole;
    }

    public static Vector2 Coast(Vector2 p) => new Vector2(Rough(p, 92f, 3, 111), Rough(p, 92f, 3, 117)) * 30f;

    public static float Stack(Vector2 p, Vector2 at, float high, float round)
    {
        var off = p - at;
        float r = off.magnitude * (1f + 0.22f * Noise(p.x / 11f, p.y / 11f, 121) + 0.1f * Noise(p.x / 4.5f, p.y / 4.5f, 122));
        return r > 5f * round ? -99f : r < round ? high * (1f - 0.22f * r / round) + 3f * Noise(p.x / 7f, p.y / 7f, 123) : Mathf.Max(high * 0.78f - (r - round) * 5.5f, -(r - round) * 0.55f + 1f);
    }

    public static float Along(Vector2[] knots, float at)
    {
        if (at <= knots[0].x) return knots[0].y;
        for (int k = 1; k < knots.Length; k++)
        {
            if (at > knots[k].x) continue;
            var a = knots[k - 1];
            var b = knots[k];
            float before = k > 1 ? (b.y - knots[k - 2].y) / (b.x - knots[k - 2].x) : (b.y - a.y) / (b.x - a.x);
            float after = k < knots.Length - 1 ? (knots[k + 1].y - a.y) / (knots[k + 1].x - a.x) : (b.y - a.y) / (b.x - a.x);
            float wide = b.x - a.x, u = (at - a.x) / wide, u2 = u * u, u3 = u2 * u;
            return (2f * u3 - 3f * u2 + 1f) * a.y + (u3 - 2f * u2 + u) * wide * before + (3f * u2 - 2f * u3) * b.y + (u3 - u2) * wide * after;
        }
        return knots[^1].y;
    }

    public static List<Vector2> Curve(IReadOnlyList<Vector2> through, bool closed, float step)
    {
        var line = new List<Vector2>();
        int n = through.Count, parts = closed ? n : n - 1;
        Vector2 At(int k) => closed ? through[(k % n + n) % n] : through[Mathf.Clamp(k, 0, n - 1)];
        for (int k = 0; k < parts; k++)
        {
            Vector2 a = At(k - 1), b = At(k), c = At(k + 1), d = At(k + 2);
            int cuts = Mathf.Max(1, Mathf.CeilToInt((c - b).magnitude / step));
            for (int i = 0; i < cuts; i++)
            {
                float u = i / (float)cuts, u2 = u * u, u3 = u2 * u;
                line.Add(0.5f * (2f * b + (c - a) * u + (2f * a - 5f * b + 4f * c - d) * u2 + (3f * b - a - 3f * c + d) * u3));
            }
        }
        if (!closed) line.Add(through[n - 1]);
        return line;
    }

    public static float Off(List<Vector2> line, Vector2 p, bool closed, out int nearest)
    {
        float best = float.MaxValue;
        nearest = 0;
        int n = line.Count, parts = closed ? n : n - 1;
        for (int k = 0; k < parts; k++)
        {
            Vector2 a = line[k], ab = line[(k + 1) % n] - a, ap = p - a;
            float t = Mathf.Clamp01((ap.x * ab.x + ap.y * ab.y) / Mathf.Max(ab.x * ab.x + ab.y * ab.y, 1e-6f));
            float dx = ap.x - ab.x * t, dy = ap.y - ab.y * t, d = dx * dx + dy * dy;
            if (d >= best) continue;
            best = d;
            nearest = k;
        }
        return Mathf.Sqrt(best);
    }

    public static float Inside(List<Vector2> coast, Vector2 p)
    {
        bool within = false;
        for (int k = 0, j = coast.Count - 1; k < coast.Count; j = k++)
        {
            Vector2 a = coast[k], b = coast[j];
            if (a.y > p.y != b.y > p.y && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) within = !within;
        }
        float off = Off(coast, p, true, out _);
        return within ? off : -off;
    }
}
