using UnityEngine;

// The tundra ground's pingo, the hill its ice has lifted, and the ring an old one left.
public static class TundraPingos
{
    public static float PingoAt(float x, float z)
    {
        float r = PingoR(x, z);
        return r >= 1f ? 0f : 1f - TundraGround.Ease(Mathf.Clamp01((r - 0.75f) / 0.25f));
    }

    internal static float PingoR(float x, float z)
    {
        var d = new Vector2(x, z) - TundraGround.Pingo.at;
        float lean = 0.06f * Vector2.Dot(d.normalized, TundraGround.WindTo);
        float angle = Mathf.Atan2(d.y, d.x);
        float lobes = 0.05f * Mathf.Sin(3f * angle + 1.3f) + 0.03f * Mathf.Sin(5f * angle + 0.4f);
        return d.magnitude / TundraGround.Pingo.reach * (1f + lean + lobes + 0.04f * TestGround.Noise(x / 16f, z / 16f, 661) + 0.02f * TestGround.Noise(x / 5f, z / 5f, 662));
    }

    static readonly float[] PingoT = { 0f, 0.1f, 0.19f, 0.27f, 0.5f, 0.72f, 0.88f, 1f };
    static readonly float[] PingoH = { 0.77f, 0.79f, 1f, 0.94f, 0.6f, 0.27f, 0.065f, 0f };
    static readonly float[] PingoSlopes = Monotone(PingoT, PingoH);

    public const float PingoBreach = -70f;

    public static float PingoRise(float x, float z)
    {
        float r = PingoR(x, z);
        if (r >= 1f) return 0f;
        var d = new Vector2(x, z) - TundraGround.Pingo.at;
        float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        float h = TundraGround.Pingo.rise * Hermite(PingoT, PingoH, PingoSlopes, r);
        float rim = Mathf.Exp(-TundraGround.Sq((r - 0.19f) / 0.07f));
        float breach = Mathf.Exp(-TundraGround.Sq(Mathf.DeltaAngle(angle, PingoBreach) / 24f));
        h -= TundraGround.Pingo.rise * 0.13f * breach * rim + 0.5f * rim * TestGround.Noise(angle / 25f, 1f, 663);
        float gullyOff = Mathf.Abs(Mathf.DeltaAngle(angle, PingoBreach + 8f * TestGround.Noise(r * 6f, 2f, 664))) * Mathf.Deg2Rad * d.magnitude;
        float gullyHalf = 2.5f + 6f * r;
        h -= 1.4f * Mathf.Clamp01((r - 0.18f) / 0.15f) * (1f - TundraGround.Ease(Mathf.Clamp01((r - 0.75f) / 0.25f))) * Mathf.Exp(-TundraGround.Sq(gullyOff / gullyHalf));
        float cracks = 0f;
        for (int k = 0; k < 5; k++)
        {
            float toward = 360f * (0.5f + 0.5f * TestGround.Hash(k, 1, 671));
            float from = 0.1f + 0.1f * (0.5f + 0.5f * TestGround.Hash(k, 4, 671));
            float reach = from + 0.1f + 0.15f * (0.5f + 0.5f * TestGround.Hash(k, 2, 671));
            if (r > reach || r < from - 0.03f) continue;
            float wobble = 14f * TestGround.Noise(r * 7f, k, 672) + 40f * (r - from) * TestGround.Hash(k, 5, 671);
            float off = Mathf.Abs(Mathf.DeltaAngle(angle, toward + wobble)) * Mathf.Deg2Rad * d.magnitude;
            float along = (r - from) / (reach - from);
            float half = (0.35f + 0.6f * (0.5f + 0.5f * TestGround.Hash(k, 6, 671))) * (1f - 0.7f * along);
            float deep = (0.4f + 0.7f * (0.5f + 0.5f * TestGround.Hash(k, 3, 671))) * TundraGround.Ease(Mathf.Clamp01((r - from + 0.03f) / 0.05f)) * (1f - TundraGround.Ease(Mathf.Clamp01((along - 0.55f) / 0.45f)));
            cracks = Mathf.Max(cracks, deep * (1f - TundraGround.Ease(Mathf.Clamp01(off / half))));
        }
        return h - cracks;
    }

    public static float OldPingoRing(float x, float z)
    {
        var here = new Vector2(x, z);
        float ring = TundraGround.Elliptic(x, z, TundraGround.OldPingo.at, TundraGround.OldPingo.reach, TundraGround.OldPingo.reach) * (1f + 0.04f * TestGround.Noise(x / 7f, z / 7f, 771));
        if (ring > 1.4f) return ring;
        for (int k = 0; k < 9; k++)
        {
            float turn = 2f * Mathf.PI * (k + 0.45f * TestGround.Hash(k, 1, 773)) / 9f;
            float radius = TundraGround.OldPingo.reach * (0.13f + 0.1f * (0.5f + 0.5f * TestGround.Hash(k, 2, 773)));
            var middle = TundraGround.OldPingo.at + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (TundraGround.OldPingo.reach * 0.56f);
            ring = Mathf.Min(ring, 0.66f + (Vector2.Distance(here, middle) - radius) / TundraGround.OldPingo.reach);
        }
        return ring;
    }

    public static float OldPingoRise(float x, float z)
    {
        var d = new Vector2(x, z) - TundraGround.OldPingo.at;
        float r = d.magnitude / TundraGround.OldPingo.reach * (1f + 0.07f * TestGround.Noise(x / 7f, z / 7f, 771));
        if (r > 1.6f) return 0f;
        float breach = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        float gap = 1f - 0.8f * Mathf.Exp(-TundraGround.Sq(Mathf.DeltaAngle(breach, 105f) / 22f));
        return TundraGround.OldPingo.rise * Mathf.Exp(-TundraGround.Sq((r - 0.86f) / 0.27f)) * gap * (0.8f + 0.2f * TestGround.Noise(x / 5f, z / 5f, 772));
    }

    static float[] Monotone(float[] t, float[] h)
    {
        int n = t.Length;
        var m = new float[n];
        var d = new float[n - 1];
        for (int i = 0; i < n - 1; i++) d[i] = (h[i + 1] - h[i]) / (t[i + 1] - t[i]);
        for (int i = 1; i < n - 1; i++) m[i] = d[i - 1] * d[i] <= 0f ? 0f : 2f / (1f / d[i - 1] + 1f / d[i]);
        m[0] = 0f;
        m[n - 1] = 0f;
        return m;
    }

    static float Hermite(float[] t, float[] h, float[] m, float x)
    {
        int i = 0;
        while (i < t.Length - 2 && x > t[i + 1]) i++;
        float w = t[i + 1] - t[i], u = Mathf.Clamp01((x - t[i]) / w), u2 = u * u, u3 = u2 * u;
        return (2f * u3 - 3f * u2 + 1f) * h[i] + (u3 - 2f * u2 + u) * w * m[i] + (-2f * u3 + 3f * u2) * h[i + 1] + (u3 - u2) * w * m[i + 1];
    }
}
