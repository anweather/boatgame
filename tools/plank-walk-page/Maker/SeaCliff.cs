// The sheer sea cliff the plank walk's page stands on (brief 700), shaped by hand: a wall of old pale stone in great leaning slabs, split again and again, running along a cove, in and out, and round a corner to the open sea; at its near end a steep green shoulder with the landing at its foot. Told, as any cliff is to the walk, by how far the rock stands out from the walk's line.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SeaCliff : IPlankRock
{
    public const float From = -120f, To = 190f, High = 27.4f, ShoulderEnds = -2.5f, ShoulderFades = -6.5f, ShoulderHigh = 28.6f;
    const int Seed = 700;

    public static PlankLine Line()
    {
        var all = new List<Vector2>();
        float turned = 0f;
        var at = Vector2.zero;
        var before = new List<Vector2>();
        for (float s = 0f; s > From - 1f; s -= 0.25f) before.Add(new Vector2(s, 0f));
        before.Reverse();
        all.AddRange(before);
        for (float s = 0f; s < To + 1f; s += 0.25f)
        {
            float bend = Bend(s, 5f, 6f, -20f) + Bend(s, 13f, 11f, 37f) + Bend(s, 30f, 8f, -34f) + Bend(s, 40f, 6f, 14f) + Bend(s, 51f, 9.5f, -84f) + Bend(s, 66f, 9f, 16f) + Bend(s, 96f, 30f, -30f);
            turned = bend * Mathf.Deg2Rad;
            at += new Vector2(Mathf.Cos(turned), Mathf.Sin(turned)) * 0.25f;
            all.Add(at);
        }
        return new PlankLine(all[0].x, all);
    }

    static float Bend(float s, float from, float over, float degrees)
    {
        float t = Mathf.Clamp01((s - from) / over);
        return degrees * t * t * (3f - 2f * t);
    }

    static float Hash(int a, int b, int what) => Seeded.Unit(Seed + what, a, b);

    public static float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        return Mathf.Lerp(Mathf.Lerp(Hash(i, j, salt), Hash(i + 1, j, salt), u), Mathf.Lerp(Hash(i, j + 1, salt), Hash(i + 1, j + 1, salt), u), v) * 2f - 1f;
    }

    static float Slabs(float s, float y, float wide, float tall, float deep, float tips, int salt, out float crack)
    {
        float u = (s + 0.22f * y) / wide, v = (y - 0.16f * s) / tall;
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        float first = 99f, second = 99f, stands = 0f, next = 0f;
        for (int b = -1; b <= 1; b++)
            for (int a = -1; a <= 1; a++)
            {
                float cu = i + a + 0.15f + 0.7f * Hash(i + a, j + b, salt), cv = j + b + 0.15f + 0.7f * Hash(i + a, j + b, salt + 1), du = u - cu, dv = v - cv;
                float d = Mathf.Max(Mathf.Abs(du + 0.25f * dv), Mathf.Abs(dv) * 0.9f) + 0.25f * (Mathf.Abs(du) + Mathf.Abs(dv));
                if (d >= second) continue;
                float own = deep * (Hash(i + a, j + b, salt + 2) - 0.5f) + tips * wide * du * (Hash(i + a, j + b, salt + 3) - 0.5f) + tips * tall * dv * (Hash(i + a, j + b, salt + 4) - 0.6f);
                if (d < first) (second, next, first, stands) = (first, stands, d, own);
                else (second, next) = (d, own);
            }
        crack = (second - first) * Mathf.Min(wide, tall);
        return Mathf.Lerp(next, stands, 0.5f + 0.5f * Mathf.Clamp01(crack / Mathf.Min(0.75f, 0.3f * wide)));
    }

    public float Face(float s, float y) => Face(s, y, out _);

    public float Face(float s, float y, out float crack)
    {
        float calm = Mathf.Clamp01((Mathf.Abs(y - High - 1.4f) - 2.2f) / 4f);
        float bent = s + 0.7f * Noise(s / 6f, y / 6f, 31), up = y + 0.5f * Noise(s / 5f, y / 5f, 32);
        float o = 0.9f * Noise(s / 19f, y / 27f, 1) * (0.4f + 0.6f * calm);
        o += Slabs(bent, up, 9f, 26f, 2.3f * (0.35f + 0.65f * calm), 0.22f, 40, out float c1);
        o += Slabs(bent, up, 3.4f, 9f, 0.8f * (0.5f + 0.5f * calm), 0.16f, 50, out float c2);
        o += Slabs(bent, up, 1.2f, 2.6f, 0.2f, 0.2f, 60, out float c3) * 0.7f;
        o += 0.06f * Noise(s / 0.7f, y / 0.5f, 2) + 0.025f * Noise(s / 0.23f, y / 0.19f, 3);
        float broken = Mathf.Clamp01(0.5f + 1.6f * Noise(s / 13f, y / 11f, 33)) * Mathf.Clamp01((s + 60f) / 25f);
        crack = Mathf.Min(c1, Mathf.Min(c2 * Mathf.Lerp(5f, 1.4f, broken), c3 * Mathf.Lerp(9f, 2.6f, broken * calm)));
        o -= 0.1f * Mathf.Clamp01(1f - crack / 0.12f);
        o += 0.035f * Mathf.Max(0f, y - High - 5f) - 0.05f * Mathf.Max(0f, High - 4f - y);
        o -= 1.5f * Mathf.Exp(-(y - 1.2f) * (y - 1.2f) / 5f) * (0.6f + 0.4f * Noise(s / 7f, 0f, 4));
        o -= 0.12f * Mathf.Max(0f, -y);
        float shoulder = Shoulder(s, y);
        if (shoulder > o) crack = 1f;
        return Mathf.Max(o, shoulder);
    }

    public static float Shoulder(float s, float y)
    {
        float t = Mathf.Clamp01((ShoulderEnds - s) / (ShoulderEnds - ShoulderFades)), whole = t * t * (3f - 2f * t), high = ShoulderHigh + 0.8f * Noise(s / 9f, 3f, 5) - 24f * Bend(-s, 36f, 60f, 1f);
        float slope = (high - y) * 0.62f + 0.9f * Noise(s / 6f, y / 6f, 6) + 0.3f * Noise(s / 1.9f, y / 1.9f, 7) + 0.5f * Mathf.Clamp01((high - y) / 2f);
        return y > high + 1.2f ? -9f : Mathf.Lerp(-3f, slope, whole);
    }

    public static float Top(float s) => 58f + 5f * Noise(s / 31f, 0f, 8) + 2.2f * Noise(s / 9f, 0f, 9) + 0.8f * Noise(s / 2.7f, 0f, 10) - 12f * Bend(-s, 14f, 40f, 1f) - 40f * Bend(-s, 50f, 68f, 1f) - 22f * Bend(s, 88f, 50f, 1f) - 34f * Bend(s, 130f, 58f, 1f);
}
