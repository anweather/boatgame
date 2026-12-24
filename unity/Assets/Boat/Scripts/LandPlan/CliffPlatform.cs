using System;
using System.Collections.Generic;
using UnityEngine;

// What the sea leaves at a cliff's foot (C184): the shelf cut back under it and the wave-cut platform left before it, out to where the cliff once stood; the fallen talus heaped on it in cones, broad here and thin there along the shore; and the rubble strewn over the cones.
public sealed class CliffPlatform
{
    public const float ShelfFrom = -0.75f, ConeShare = 0.6f;
    public const float ConeLeast = 0.1f, ConeMost = 1.8f, ConeSpreadLong = 70f, ConeSpreadShort = 23f;
    public const float RubbleFrom = 0.6f, RubblePerMetre = 0.9f, RubbleLeast = 0.3f, RubbleMost = 2.2f;
    const float Dg = CliffFace.Dg, Ds = CliffFace.Ds, Repose = CliffFace.Repose;

    readonly CliffFace face;
    readonly int seed, salt, ns, nz, gs, gn;
    readonly float inland, outer;
    readonly float[] front, floor, weight, weak, oldReach;
    readonly short[] bedOf;
    readonly List<CliffFace.FallenBlock> blocks;

    public CliffPlatform(CliffFace face)
    {
        this.face = face;
        (seed, salt, ns, nz, gs, gn, inland, outer) = (face.seed, face.salt, face.ns, face.nz, face.gs, face.gn, face.inland, face.outer);
        (front, floor, weight, weak, oldReach, bedOf, blocks) = (face.front, face.floor, face.weight, face.weak, face.oldReach, face.bedOf, face.blocks);
    }

    public void Lay(Func<float, float, float> noise)
    {
        int shelf = face.RowOf(ShelfFrom);
        for (int i = 0; i < ns; i++)
            for (int k = 0; k < shelf; k++) front[i * nz + k] = Mathf.Min(front[i * nz + k], front[i * nz + shelf]);
        int water = face.RowOf(0.25f);
        var cone = new float[ns];
        float tallest = 0f;
        for (int i = 0; i < ns; i++)
        {
            cone[i] = face.TalusHeight(i) * weight[i] * ConeShare * Spread(i * Ds);
            tallest = Mathf.Max(tallest, cone[i]);
        }
        int reach = Mathf.CeilToInt(tallest / Repose / Ds);
        for (int a = 0; a < gs; a++)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(a * Dg / Ds), 0, ns - 1);
            float toe = front[i * nz + water], old = Mathf.Max(oldReach[i], toe + 2f);
            float geo = Mathf.Max(0f, weak[i] - 1.5f) * 0.8f;
            float foot = -0.9f;
            float h = face.TalusHeight(i);
            for (int b = 0; b < gn; b++)
            {
                float n = -inland + b * Dg, s = a * Dg;
                int c = a * gn + b;
                float seabed = floor[c];
                float rough = noise(s, n);
                float made;
                if (n < toe) made = -0.6f + 0.4f * rough;
                else if (n <= old) made = Mathf.Max(foot - 0.045f * (n - toe) - geo + 0.35f * rough, -3.4f);
                else
                {
                    float edge = Mathf.Max(foot - 0.045f * (old - toe) - geo, -3.4f);
                    made = Mathf.Lerp(edge, seabed, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - old) / Mathf.Max(outer - 8f - old, 4f))));
                }
                float pile = TalusAt(cone, front, water, i, reach, n);
                if (pile > -10f) made = Mathf.Max(made, foot + pile);
                floor[c] = Mathf.Lerp(seabed, made, weight[i]);
            }
        }
        Rubble(cone, water);
    }

    public float Spread(float s)
    {
        float broad = Along(s, ConeSpreadLong, 72), short_ = Along(s, ConeSpreadShort, 73);
        return Mathf.Lerp(ConeLeast, ConeMost, Mathf.Clamp01(broad * 0.7f + short_ * 0.5f - 0.1f));
    }

    float Along(float s, float length, int k)
    {
        float x = s / length;
        int a = Mathf.FloorToInt(x);
        float t = x - a;
        t = t * t * (3f - 2f * t);
        return Mathf.Lerp(Seeded.Unit(seed, salt + k, a), Seeded.Unit(seed, salt + k, a + 1), t);
    }

    void Rubble(float[] cone, int water)
    {
        int made = 0;
        for (int i = 0; i < ns; i += 2)
        {
            float h = cone[i];
            if (h < RubbleFrom) continue;
            float toe = front[i * nz + water], spread = h / Repose;
            int count = Mathf.FloorToInt(h * RubblePerMetre * 2f * Ds + Seeded.Unit(seed, salt + 74, i));
            for (int q = 0; q < count; q++)
            {
                float u = Seeded.Unit(seed, salt + 75, i, q), v = Seeded.Unit(seed, salt + 76, i, q), size = Seeded.Unit(seed, salt + 77, i, q);
                float big = Mathf.Lerp(RubbleLeast, RubbleMost, size * size);
                float r = spread * Mathf.Sqrt(u) * 0.9f, a = v * Mathf.PI;
                blocks.Add(new CliffFace.FallenBlock
                {
                    s = i * Ds + Mathf.Cos(a) * r, n = toe + Mathf.Sin(a) * r, along = big * Mathf.Lerp(0.8f, 1.6f, v), outward = big,
                    high = big * Mathf.Lerp(0.5f, 0.9f, u), turn = Seeded.Unit(seed, salt + 78, i, q) * 180f, bed = bedOf[i * nz + water]
                });
                made++;
            }
        }
        face.rubble = made;
    }

    float TalusAt(float[] cone, float[] fronts, int water, int i, int reach, float n)
    {
        float best = -100f;
        for (int j = Mathf.Max(0, i - reach); j <= Mathf.Min(ns - 1, i + reach); j++)
        {
            if (cone[j] <= 0.05f) continue;
            float toe = fronts[j * nz + water];
            if (n < toe - 2f) continue;
            float ds = (j - i) * Ds, dn = Mathf.Max(0f, n - toe);
            float r = Mathf.Sqrt(ds * ds + dn * dn);
            float rounded = r < 1.5f ? 0.75f + r * r / 6f : r;
            best = Mathf.Max(best, cone[j] - rounded * Repose);
        }
        return best;
    }
}
