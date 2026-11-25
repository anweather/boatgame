using UnityEngine;

// Breaking crests out at sea (B286): where the drawn surface folds, the number the foam is laid from (SeaFoam: a crest breaks where the surface's Jacobian J is under FoldAt for the wind's strength; how hard, (fold - J) / fold, 1 where the surface folds right over), as plain C# so the water that comes aboard is the water the foam shows (D2). How much pours in is gentler in a crossing's wind (B323): CrossingInflow of a gale's at CrossingStrength and under, rising to all of it at a gale; a gale and a great storm as before. A sea that knows its breaking crests (IBreakingSea: OpenSea in the core) says how hard the sea breaks at a place and how fast its crests run; a hull's water there surges with the crest, and a gunwale or an open port near it takes it in.
public static class Breakers
{
    public static readonly float[] BreaksUnder = { 0.15f, 0.5f, 0.6f, 0.55f, 0.555f, 0.65f, 0.625f };
    public const float FoldWidth = 0.3f, Reach = 0.4f, Inflow = 0.3f, Surge = 0.6f, SurgeDepth = 0.4f;
    public const float StormBreaks = 6.4f, GaleStrength = 4f, StormStrength = 5.5f, CrossingStrength = 2.5f, CrossingInflow = 0.15f;

    public static float Bigger(float strength) => Mathf.Lerp(1f, StormBreaks, (strength - GaleStrength) / (StormStrength - GaleStrength));
    public static float ReachAt(float strength) => Reach * Bigger(strength);
    public static float Gentler(float strength) => Mathf.Lerp(CrossingInflow, 1f, (strength - CrossingStrength) / (GaleStrength - CrossingStrength));
    public static float InflowAt(float strength) => Inflow * Bigger(strength) * Gentler(strength);

    public static float FoldAt(float[] under, float strength)
    {
        float at = Mathf.Clamp(strength, 0f, under.Length - 1.001f);
        return Mathf.Lerp(under[(int)at], under[(int)at + 1], at - (int)at);
    }

    public static float FoldAt(float strength) => FoldAt(BreaksUnder, strength);

    public static float Jacobian(SeaWaves sea, Vector2 x0)
    {
        float jxx = 1f, jxz = 0f, jzz = 1f;
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            float s = Mathf.Sin(w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - sea.phase[i]);
            float fold = w.q * w.a * w.k * s;
            jxx -= fold * w.dir.x * w.dir.x;
            jxz -= fold * w.dir.x * w.dir.y;
            jzz -= fold * w.dir.y * w.dir.y;
        }
        return jxx * jzz - jxz * jxz;
    }

    public static Vector2 Rest(SeaWaves sea, Vector2 xz, int iterations = 3)
    {
        var x0 = xz;
        for (int n = 0; n < iterations; n++)
        {
            Vector2 d = Vector2.zero;
            for (int i = 0; i < sea.drawn; i++)
            {
                var w = sea.waves[i];
                float c = Mathf.Cos(w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - sea.phase[i]);
                d += w.dir * (w.q * w.a * c);
            }
            x0 = xz - d;
        }
        return x0;
    }

    public static float FoldsAt(SeaWaves sea, Vector2 x0, float strength)
    {
        float fold = FoldAt(strength);
        return fold > 0f ? Mathf.Clamp01((fold - Jacobian(sea, x0)) / fold) : 0f;
    }

    public static float BreakingAt(SeaWaves sea, Vector2 xz, float strength) => FoldsAt(sea, Rest(sea, xz), strength);

    public static Vector3 CrestVelocity(SeaWaves sea)
    {
        var sum = Vector2.zero;
        float weight = 0f;
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            if (w.k <= 0f) continue;
            float steep = w.a * w.k * w.a * w.k;
            sum += w.dir * (steep * w.omega / w.k);
            weight += steep;
        }
        if (weight < 1e-12f) return Vector3.zero;
        sum /= weight;
        return new Vector3(sum.x, 0f, sum.y);
    }

    public static float SurgeShare(float breaking, float depth) => Surge * breaking * Mathf.Exp(-Mathf.Max(depth, 0f) / SurgeDepth);
}

public interface IBreakingSea
{
    bool Breaks { get; }
    float Reach { get; }
    float Inflow { get; }
    float BreakingAt(Vector3 at);
    void BreakingMany(Vector3[] at, int n, float[] into);
    Vector3 CrestVelocity { get; }
}
