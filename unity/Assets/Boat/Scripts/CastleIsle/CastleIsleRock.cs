using System.Collections.Generic;
using UnityEngine;

// The castle island's granite before any water ran over it (#1823): four ridges from one summit, the bay between two of them open to the south, a spur over the sea on the bay's east side, a small cove in the east, and the shelf the sea stands on. Metres, x east, y north in a Vector2; the sea at 0. CastleIsleRaised wears it.
public static class CastleIsleRock
{
    public const int Seed = 1823;
    public const float Half = 448f;

    static readonly Vector3[][] ridges =
    {
        new[] { R(70, 165, 150), R(-10, 178, 132), R(-85, 168, 120), R(-165, 122, 100), R(-218, 45, 84), R(-242, -60, 66), R(-262, -165, 38) },
        new[] { R(70, 165, 150), R(104, 88, 88), R(92, 28, 66), R(68, -40, 57), R(80, -118, 40), R(92, -205, 24) },
        new[] { R(70, 165, 150), R(170, 215, 102), R(262, 235, 38) },
        new[] { R(70, 165, 150), R(180, 105, 88), R(275, 40, 36) },
        new[] { R(-10, 178, 132), R(-20, 260, 74), R(-52, 330, 20) },
    };

    public static readonly Vector3[] Valley =
    {
        V(-22, 138, 88), V(-30, 98, 60), V(-38, 60, 41), V(-46, 18, 31), V(-58, -30, 25.5f), V(-72, -85, 17.5f), V(-86, -140, 10), V(-97, -190, 5), V(-104, -232, 1.5f), V(-108, -275, -3), V(-112, -345, -7), V(-116, -448, -16),
    };

    static readonly Vector3[] inner = { new(-20f, 90f), new(-84f, -118f) };

    static Vector3 R(float x, float y, float high) => new(x, y, high);

    static Vector3 V(float x, float y, float high) => new(x, y, high);

    public static float Noise(Vector2 p, float size, int salt)
    {
        p /= size;
        int i = Mathf.FloorToInt(p.x), j = Mathf.FloorToInt(p.y);
        float u = p.x - i, v = p.y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        float G(int a, int b) => Seeded.Grain(Seed + salt, a + 4000, b + 4000);
        return Mathf.Lerp(Mathf.Lerp(G(i, j), G(i + 1, j), u), Mathf.Lerp(G(i, j + 1), G(i + 1, j + 1), u), v) * 2f - 1f;
    }

    public static float Rough(Vector2 p, float size, int salt) => Noise(p, size, salt) * 0.6f + Noise(p + new Vector2(17f, 5f), size * 0.47f, salt + 1) * 0.28f + Noise(p + new Vector2(3f, 41f), size * 0.21f, salt + 2) * 0.12f;

    public static float Smooth(float from, float to, float v)
    {
        float t = Mathf.Clamp01((v - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Inland(Vector2 p)
    {
        float d = 122f - OffLine(p, inner, out _, out _);
        foreach (var ridge in ridges)
            for (int k = 1; k < ridge.Length; k++)
            {
                Vector2 a = ridge[k - 1], b = ridge[k], e = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, e) / e.sqrMagnitude);
                d = Join(d, 46f + Mathf.Max(34f, Mathf.Lerp(ridge[k - 1].z, ridge[k].z, t)) * 0.52f - (p - a - e * t).magnitude, 26f);
            }
        d += 15f * Rough(p, 84f, 11) + 5f * Noise(p, 19f, 14);
        d = Bitten(d, p, new Vector2(-116f, -318f), 92f, 30f);
        return Bitten(d, p, new Vector2(232f, -118f), 58f, 34f);
    }

    static float Bitten(float d, Vector2 p, Vector2 at, float r, float soft)
    {
        float out_ = (p - at).magnitude - r, k = Mathf.Clamp01(0.5f + 0.5f * (d - out_) / soft);
        return Mathf.Lerp(d, out_, k) - soft * k * (1f - k);
    }

    public static float OffLine(Vector2 p, Vector3[] line, out float high, out float along)
    {
        float best = 1e9f;
        high = along = 0f;
        float run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = line[k - 1], b = line[k], d = b - a;
            float l = d.magnitude, t = Mathf.Clamp01(Vector2.Dot(p - a, d) / (l * l)), off = (p - a - d * t).magnitude;
            if (off < best)
            {
                best = off;
                high = Mathf.Lerp(line[k - 1].z, line[k].z, t);
                along = run + l * t;
            }
            run += l;
        }
        return best;
    }

    public static float Side(Vector2 p, Vector3[] line)
    {
        float best = 1e9f, side = 1f;
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = line[k - 1], b = line[k], d = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude), off = (p - a - d * t).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            side = Mathf.Sign(d.x * (p.y - a.y) - d.y * (p.x - a.x));
        }
        return side;
    }

    public static float Height(Vector2 p)
    {
        float d = Inland(p), rough = Rough(p, 90f, 21);
        if (d < -4f) return Mathf.Max(-30f, d * 0.17f - 0.6f + rough * Mathf.Clamp01(-d / 40f) * 2.2f);
        float up = 0f;
        foreach (var ridge in ridges)
            for (int k = 1; k < ridge.Length; k++)
            {
                Vector2 a = ridge[k - 1], b = ridge[k], e = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, e) / e.sqrMagnitude), off = (p - a - e * t).magnitude, top = Mathf.Lerp(ridge[k - 1].z, ridge[k].z, t);
                float falls = top * Mathf.Exp(-Mathf.Pow(off / (34f + top * 0.62f), 1.45f));
                up = Join(up, falls, 7f);
            }
        up += rough * (5f + up * 0.17f) + 0.05f * up * Noise(p, 31f, 41);
        float tor = Mathf.Max(0f, Noise(p, 23f, 31) - 0.35f) * 11f * Smooth(40f, 80f, up) * Smooth(70f, 120f, (p - new Vector2(68f, -50f)).magnitude);
        float from = OffLine(p, Valley, out float floor, out _);
        floor += from * 0.035f + Mathf.Pow(from / 74f, 3f) * 13f - 2.2f * Mathf.Exp(-from * from / 30f);
        float land = Mathf.Lerp(floor, up + tor, Smooth(26f, 92f, from + Mathf.Max(0f, p.y - 40f) * 0.55f));
        land = Mathf.Max(land, Mathf.Lerp(floor, 0f, Smooth(70f, 118f, from)));
        float shore = d * 0.075f + 0.25f;
        return Mathf.Lerp(shore, Mathf.Max(land, shore), Smooth(4f, Mathf.Lerp(56f, 21f, Smooth(105f, 165f, (p - new Vector2(-95f, -200f)).magnitude)), d + rough * 9f));
    }

    static float Join(float a, float b, float soft)
    {
        float k = Mathf.Clamp01(0.5f + 0.5f * (a - b) / soft);
        return Mathf.Lerp(b, a, k) + soft * k * (1f - k);
    }
}
