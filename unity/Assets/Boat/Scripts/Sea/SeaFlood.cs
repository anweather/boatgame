using System;
using UnityEngine;

// The water a great wave sends up a beach (the user, 24 December: "the canoes on the beach are not really affected by the waves"): a wave group dies out to nothing where the water is shallow (RingInSea), so past the line nothing of it was left. Where it first meets land its height there and its moment make one flood: it rises quickly at the line, runs in over the sand a little later the farther in, loses height as it goes, and drains slowly back. Before a wave that somebody called the sea first draws back from the line, the sign that it is coming. Plain sums of the world's clock, the same on every machine; the sea's shader has the same (SeaFlood.hlsl).
public readonly struct SeaFlood
{
    public const float RunUp = 1.5f, Highest = 3.5f, Least = 0.35f, Rise = 2.2f, Falls = 11f, Runs = 4.5f, Along = 14f, Loses = 0.035f, Offshore = 26f, Inner = 0.55f, Beyond = 45f;
    public const float DrawsShare = 0.28f, DrawsMost = 0.9f, DrawsOver = 5f, Returns = 1.5f;
    public const float SweepsIn = 4f, SweepsOut = 1.7f, TurnsFrom = 0.5f, TurnsTo = 3.5f, Shallowest = 0.05f, FullFlow = 0.6f;

    public readonly Vector2 at;
    public readonly float radius, high;
    public readonly double peaks, drawsFrom;
    readonly bool draws;

    public SeaFlood(Vector2 at, float radius, float high, double peaks, double? drawsFrom = null)
    {
        this.at = at;
        this.radius = radius;
        this.high = high;
        this.peaks = peaks;
        draws = drawsFrom.HasValue;
        this.drawsFrom = drawsFrom ?? peaks - Rise;
    }

    public bool Any => high > 0f;

    public double Begins => draws ? Math.Min(drawsFrom, Rises) : Rises;

    public double Rises => peaks - Rise;

    public float DrawnBack(double world)
    {
        if (!draws || world <= drawsFrom || world >= peaks) return 0f;
        float goes = Mathf.SmoothStep(0f, 1f, (float)(world - drawsFrom) / DrawsOver), comes = Mathf.SmoothStep(0f, 1f, (float)(world - Rises + Returns) / (Rise + Returns));
        return Mathf.Min(high * DrawsShare, DrawsMost) * goes * (1f - comes);
    }

    public double Ends => peaks + Falls + Beyond / Runs + radius / Along;

    public bool Over(double world) => world > Ends;

    public static float Pulse(float since)
    {
        if (since <= -Rise || since >= Falls) return 0f;
        if (since < 0f)
        {
            float u = 1f + since / Rise;
            return u * u * (3f - 2f * u);
        }
        float left = 1f - since / Falls;
        return left * left * (3f - 2f * left);
    }

    float Since(Vector2 p, float offshore, double world) => (float)(world - peaks) - Mathf.Max(-offshore, 0f) / Runs - (p - at).magnitude / Along;

    float Share(Vector2 p, float offshore)
    {
        float along = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(radius * Inner, radius, (p - at).magnitude));
        return along * (offshore > 0f ? 1f - Mathf.SmoothStep(0f, 1f, offshore / Offshore) : 1f);
    }

    public float HeightAt(Vector2 p, float offshore, double world)
    {
        if (world < Begins || world > Ends) return 0f;
        float share = Share(p, offshore);
        return share <= 0f ? 0f : Mathf.Max(0f, high * share * Pulse(Since(p, offshore, world)) - Loses * Mathf.Max(-offshore, 0f)) - share * DrawnBack(world);
    }

    public Vector2 FlowAt(Vector2 p, float offshore, Vector2 shoreward, double world)
    {
        float height = HeightAt(p, offshore, world);
        if (height <= Shallowest) return Vector2.zero;
        float strong = Mathf.Clamp01(height / FullFlow) * Mathf.Clamp01(high / 1.5f);
        return shoreward * (Mathf.Lerp(SweepsIn, -SweepsOut, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TurnsFrom, TurnsTo, Since(p, offshore, world)))) * strong);
    }

    public static float Under(float offshore) => -0.2f * Mathf.Max(-offshore - 15f, 0f);

    public static float HighOf(float crest) => crest * RunUp < Least ? 0f : Mathf.Min(crest * RunUp, Highest);
}

public static class SeaLandfall
{
    public const float Step = 2f, Probes = 0.25f;

    public static Vector2? Nearest(Func<Vector2, float> ground, Vector2 from, float reach, int bearings = 48)
    {
        Vector2? best = null;
        float least = reach;
        for (int b = 0; b < bearings; b++)
        {
            float a = b * 2f * Mathf.PI / bearings;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            if (First(ground, from, way, least) is not { } far) continue;
            least = far;
            best = from + way * far;
        }
        return best;
    }

    public static Vector2? Ahead(Func<Vector2, float> ground, Vector2 from, Vector2 way, float half, float reach)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        var side = new Vector2(way.y, -way.x);
        for (int k = 0; k < 7; k++)
        {
            float off = half * (k == 0 ? 0f : (k + 1) / 2 / 3f * (k % 2 == 0 ? -1f : 1f));
            if (First(ground, from + side * off, way, reach) is not { } far || far + Mathf.Abs(off) * 0.5f >= least) continue;
            least = far + Mathf.Abs(off) * 0.5f;
            best = from + side * off + way * far;
        }
        return best;
    }

    static float? First(Func<Vector2, float> ground, Vector2 from, Vector2 way, float reach)
    {
        for (float d = 0f; d < reach; d += Step)
            if (ground(from + way * d) >= 0f) return d;
        return null;
    }

    public static SeaFlood Of(Func<Vector2, float> ground, Vector2 shore, Vector2 from, float deep, float radius, Func<Vector2, double, float> height, double begins, double ends, bool draws = false)
    {
        var back = (from - shore).normalized;
        float far = (from - shore).magnitude, off = 0f;
        while (off + Step < far && ground(shore + back * off) > -deep) off += Step;
        var probe = shore + back * off;
        float most = 0f;
        double when = begins;
        for (double t = begins; t < ends; t += Probes)
        {
            float h = height(probe, t);
            if (h <= most) continue;
            (most, when) = (h, t);
        }
        return new SeaFlood(shore, radius, SeaFlood.HighOf(most), when + off / SeaFlood.Runs, draws ? begins : null);
    }
}
