using System.Collections.Generic;
using UnityEngine;

// What a whale does to the sea (#1502), worked out alike here, where the hulls float on it (WhaleWave), and in SeaWhale.hlsl, where it is drawn: the water heaps over her back while she is a little under, stands in a wave before her nose, dips beside her shoulders; and where her tail has beaten near the top or her back gone under, the water wells up smooth and lies like oil, wider and fainter for a minute and a half. What is handed over is in the scene (origin: where the scene stands in the world). She is handed over as the joints of her backbone: where, how deep the top of her back lies there (less than nothing: out of the water), and how wide she is at the water's skin.
public sealed class WhaleWater
{
    public const int MostWhales = 3, MostPrints = 16;
    public const float Heaps = 0.3f, HeapFades = 2.1f, HeapWide = 2.3f, BowHeaps = 0.24f, BowWide = 1.9f, BowAhead = 1f, BowFades = 1.3f, Dips = 0.09f, DipWide = 1.5f, DipOut = 2.1f, Around = 16f;
    public const float PrintLasts = 85f, PrintFrom = 2.2f, PrintTo = 7.5f;

    public readonly Vector4[] bones = new Vector4[MostWhales * WhalePose.Joints], rounds = new Vector4[MostWhales], bows = new Vector4[MostWhales], prints = new Vector4[MostPrints];
    public int whales, printed;
    public Vector2 origin;

    public void Begin(Vector2 origin)
    {
        this.origin = origin;
        whales = 0;
        printed = 0;
    }

    public void Add(WhalePose p, float round = 0f)
    {
        if (whales >= MostWhales) return;
        int w = whales++, j = w * WhalePose.Joints;
        this.round = round;
        var middle = Near(p.at[5]);
        for (int i = 0; i < WhalePose.Joints; i++)
        {
            float s = WhalePose.JointAt(i);
            var (_, top, _) = WhaleShape.Ring(s);
            var at = Near(p.at[i]);
            float under = -(p.at[i].y + top * p.scale * Mathf.Max(p.up[i].y, 0.35f));
            bones[j + i] = new Vector4(at.x, at.y, under, under < 0f ? HalfAtSkin(p, i, s) : 0f);
        }
        rounds[w] = new Vector4(middle.x, middle.y, (Around + 4f) * p.scale, p.scale);
        var ahead = new Vector2(p.along[0].x, p.along[0].z);
        var nose = Near(p.at[0]) + ahead * (BowAhead * p.scale);
        bows[w] = new Vector4(nose.x, nose.y, BowHeaps * p.scale * Mathf.Exp(-Mathf.Max(-p.at[0].y - 0.1f, 0f) / BowFades) * Mathf.Clamp01(ahead.magnitude), BowWide * p.scale);
    }

    static float HalfAtSkin(WhalePose p, int i, float s) => WhaleShape.HalfAt(s, -p.at[i].y / (p.scale * Mathf.Max(p.up[i].y, 0.35f))) * p.scale;

    float round;

    Vector2 Near(Vector3 at) => new Vector2(at.x - origin.x + round, at.z - origin.y);

    public void Print(Vector2 at, float age, float strength)
    {
        if (printed >= MostPrints || age < 0f || age > PrintLasts) return;
        float t = age / PrintLasts;
        var p = at - origin;
        prints[printed++] = new Vector4(p.x, p.y, Mathf.Lerp(PrintFrom, PrintTo, Mathf.Sqrt(t)) * Mathf.Lerp(0.6f, 1.3f, strength), strength * Mathf.Clamp01(age / 1.5f) * (1f - Mathf.SmoothStep(0f, 1f, (t - 0.45f) / 0.55f)));
    }

    static readonly float[] leaves = { 9.5f, 14.5f, 36.5f, 41.5f, 63.5f, 68.5f, 90.5f, 101.5f };

    public void Prints(WhaleGroup g, int member, WhaleVisit visit, double world, double struck, float eyeX = float.NaN)
    {
        double now = world - g.LateBy(member), round = g.RoundOf(now, out _);
        for (int back = 0; back < 2; back++)
            for (int i = leaves.Length - 1; i >= 0; i--)
            {
                double at = g.Begins(round - back) + leaves[i];
                if (now < at || now - at > PrintLasts || at + g.LateBy(member) > struck) continue;
                double placed = at - WhaleRound.Behind(leaves[i]) / WhaleRoads.Pace - 3.2;
                var lead = WhalePose.Leader(g, visit, placed);
                var way = World.Offset(lead, WhalePose.Leader(g, visit, placed + 1.0)).normalized;
                var off = g.OffLeader(member);
                if (!float.IsNaN(eyeX)) lead.x = World.Near(lead.x - origin.x, eyeX) + origin.x;
                Print(lead + new Vector2(way.y, -way.x) * off.x + way * off.y, (float)(now - at), i == leaves.Length - 1 ? 1f : 0.45f);
            }
    }

    static float Bell(float d, float wide) => Mathf.Exp(-d * d / (wide * wide));

    public float HeightAt(Vector2 xz)
    {
        var at = xz;
        float high = 0f;
        for (int w = 0; w < whales; w++)
        {
            var round = rounds[w];
            float far = new Vector2(at.x - round.x, at.y - round.y).magnitude;
            if (far > round.z) continue;
            float nearest = float.PositiveInfinity, under = 0f, scale = round.w;
            for (int i = 0; i + 1 < WhalePose.Joints; i++)
            {
                Vector4 a = bones[w * WhalePose.Joints + i], b = bones[w * WhalePose.Joints + i + 1];
                float dx = b.x - a.x, dz = b.y - a.y, t = Mathf.Clamp01(((at.x - a.x) * dx + (at.y - a.y) * dz) / Mathf.Max(dx * dx + dz * dz, 1e-4f));
                float ox = at.x - a.x - dx * t, oz = at.y - a.y - dz * t, d = Mathf.Sqrt(ox * ox + oz * oz) + 0.6f * Mathf.Max(Mathf.Lerp(a.z, b.z, t), 0f);
                if (d >= nearest) continue;
                nearest = d;
                under = Mathf.Lerp(a.z, b.z, t);
            }
            float sunk = Mathf.Max(under, 0f), off = nearest - 0.6f * sunk, fades = Mathf.Exp(-sunk / HeapFades) * (1f - Mathf.SmoothStep(0f, 1f, (far - round.z * 0.7f) / (round.z * 0.3f)));
            high += fades * scale * (Heaps * Bell(off, HeapWide * scale) - Dips * Bell(off - DipOut * scale, DipWide * scale));
            var bow = bows[w];
            high += bow.z * Bell(new Vector2(at.x - bow.x, at.y - bow.y).magnitude, bow.w);
        }
        for (int i = 0; i < printed; i++)
        {
            var p = prints[i];
            high += 0.05f * p.w * Bell(new Vector2(at.x - p.x, at.y - p.y).magnitude, p.z * 0.6f);
        }
        return high;
    }
}
