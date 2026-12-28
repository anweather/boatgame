// The sun through one hole in a dark place's roof: which places its beam lights at the sun's true height and bearing, where its spot lies, how long a line of sight runs through it, and which of the few moments whose thrown-back light was laid beforehand (LaidLight) count now, and how much. The shader's own sums are the same (Dark/Shaders/DarkBeam.hlsl).
using UnityEngine;

public struct SunThrown
{
    public Vector3 toSun, mouth;
    public float open, radius;

    public const float FillsFrom = 14f, FillsTo = 5f, FillsShare = 0.6f, EyeOver = 1.6f;

    public readonly float Fills(Vector3 eye, float floor)
    {
        if (open <= 0f || toSun.y < SunBeam.LeastUp) return 0f;
        var spot = mouth - toSun * ((mouth.y - floor) / toSun.y);
        float off = new Vector2(eye.x - spot.x, eye.z - spot.z).magnitude;
        return FillsShare * open * Mathf.Clamp01((FillsFrom - off) / (FillsFrom - FillsTo)) * Mathf.Clamp01(radius * radius / 9f);
    }
}

public sealed class SunBeam
{
    public const int Moments = 4;
    public const float SunHalfWide = 0.00465f, LeastSoft = 0.05f, LeastUp = 0.05f, FadesPast = 0.06f;

    public readonly Vector3 mouth;
    public readonly float radius;
    public readonly Vector3[] ways;

    public SunBeam(Vector3 mouth, float radius, Vector3[] ways)
    {
        this.mouth = mouth;
        this.radius = radius;
        this.ways = ways;
    }

    public float Lit(Vector3 at, Vector3 toSun)
    {
        if (toSun.y < LeastUp) return 0f;
        float along = (mouth.y - at.y) / toSun.y;
        if (along < 0f) return 1f;
        var q = at + toSun * along;
        float off = new Vector2(q.x - mouth.x, q.z - mouth.z).magnitude, soft = Mathf.Max(LeastSoft, along * SunHalfWide);
        return Mathf.Clamp01((radius + soft - off) / (2f * soft));
    }

    public Vector3 Spot(Vector3 toSun, float up) => mouth - toSun * ((mouth.y - up) / Mathf.Max(toSun.y, LeastUp));

    public SunThrown Now(Vector3 toSun) => new() { toSun = toSun, mouth = mouth, open = Open(toSun), radius = radius };

    public float Open(Vector3 toSun)
    {
        Weights(toSun, out float past);
        return toSun.y < LeastUp ? 0f : Mathf.Clamp01(1f - past / FadesPast);
    }

    public Vector4 Weights(Vector3 toSun) => Weights(toSun, out float past) * (toSun.y < LeastUp ? 0f : Mathf.Clamp01(1f - past / FadesPast));

    Vector4 Weights(Vector3 toSun, out float past)
    {
        var best = Vector4.zero;
        past = float.MaxValue;
        for (int k = 0; k + 1 < ways.Length; k++)
        {
            Vector3 a = ways[k], b = ways[k + 1] - a;
            float t = Mathf.Clamp01(Vector3.Dot(toSun - a, b) / Mathf.Max(b.sqrMagnitude, 1e-9f)), off = (a + b * t - toSun).magnitude;
            if (off >= past) continue;
            past = off;
            best = One(k) * (1f - t) + One(k + 1) * t;
        }
        return best;
    }

    static Vector4 One(int k) => new(k == 0 ? 1f : 0f, k == 1 ? 1f : 0f, k == 2 ? 1f : 0f, k == 3 ? 1f : 0f);

    public float Through(Vector3 eye, Vector3 look, float till, Vector3 toSun)
    {
        if (toSun.y < LeastUp) return 0f;
        float k = look.y / toSun.y, c0 = (mouth.y - eye.y) / toSun.y;
        float px = eye.x + toSun.x * c0 - mouth.x, pz = eye.z + toSun.z * c0 - mouth.z, dx = look.x - toSun.x * k, dz = look.z - toSun.z * k;
        float a = dx * dx + dz * dz, b = px * dx + pz * dz, c = px * px + pz * pz - radius * radius, whole = b * b - a * c;
        if (whole <= 0f || a < 1e-9f) return a < 1e-9f && c < 0f ? till : 0f;
        float root = Mathf.Sqrt(whole), from = Mathf.Max((-b - root) / a, 0f), to = Mathf.Min((-b + root) / a, till);
        if (look.y > 1e-4f) to = Mathf.Min(to, (mouth.y - eye.y) / look.y);
        return Mathf.Max(0f, to - from);
    }
}
