using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ConePen;

// The terraces of the cone's landing quarter (ConeLandingWorks): the walls of great stones that hold each, the low walls along their edges, the paving.
public static class ConeLandingTerraces
{
    static bool Built(int terrace, float s) => terrace is >= 0 and <= 6 && (ConeLanding.Roofed(terrace, s, 0.05f) || ConeLanding.Climbed(terrace, s, 0.4f));

    static bool Behind(int terrace, float s) => ConeLandingData.All.Any(h => h.terrace == terrace && Mathf.Abs(s - h.s * ConeLandingGround.Backs[terrace] / (ConeLandingGround.Backs[terrace] + h.deep)) < h.wide * 0.5f + 0.1f);

    static IEnumerable<(float from, float to)> Clear(float from, float to, float step, Func<float, bool> shut)
    {
        const float fine = 0.2f;
        float open = float.NaN;
        for (float s = from; s <= to + 0.01f; s += fine)
        {
            if (!shut(s) && s < to)
            {
                if (float.IsNaN(open)) open = s;
                if (s - open < step) continue;
                yield return (open, s);
                open = s;
            }
            else if (!float.IsNaN(open))
            {
                if (s - open > 0.35f) yield return (open, s);
                open = float.NaN;
            }
        }
    }

    internal static void Faces(SettlementPlan plan, int k)
    {
        float r = ConeLandingGround.Backs[k];
        foreach (var (a, b) in Clear(-88f, 88f, 4.6f, s => Built(k, s) || Behind(k, s) || k == 6 && Mathf.Abs(s) < ConeLandingGround.FlightHalf))
        {
            float mid = (a + b) * 0.5f;
            int seed = k * 97 + Mathf.RoundToInt(mid * 3f);
            ConeSpot.Put(plan, "terrace wall", r, mid, ConeLandingGround.Level(k), q =>
            {
                Vector3 c = q.On(r, a), d = q.On(r, b);
                float foot = Mathf.Min(0f, Mathf.Min(q.Ground(q.On(r + 1f, a)), q.Ground(q.On(r + 1f, b)))), top = k == 6 ? Mathf.Clamp(Mathf.Min(q.Ground(q.On(r - 1.2f, a)), q.Ground(q.On(r - 1.2f, b))) + 0.25f, 0.6f, 6f) : Mathf.Max(q.Ground(q.On(r - 1f, a)), q.Ground(q.On(r - 1f, b)));
                if (top - foot < 0.5f) return;
                foot -= 0.4f;
                q.p.Wall(new ConeWallForm { from = V(c.x, foot, Mathf.Min(c.z, d.z)), length = d.x - c.x, high = top - foot, thick = 0.5f, batter = 0.62f, course = 0.78f, stone = 1.35f, tones = k % 2 == 0 ? ConePen.Lavas : ConePen.Clinkers, seed = 1000 + seed, lined = false });
                for (int i = 0; i < 3; i++)
                    if (U(seed, i, 9031) < 0.42f) q.p.FernPlant(V(Mathf.Lerp(c.x, d.x, 0.2f + 0.6f * U(seed, i, 9033)), Mathf.Lerp(foot + 0.5f, top, U(seed, i, 9035)), -0.45f), 0.5f + 0.4f * U(seed, i, 9037), seed + i);
                if (U(seed, 9, 9031) < 0.25f) q.p.Clump(V((c.x + d.x) * 0.5f, top - 0.2f, -0.4f), V(0.9f, 0.55f, 0.4f), seed, 0.7f);
            });
        }
    }

    internal static void Edges(SettlementPlan plan, int k)
    {
        float r = ConeLandingGround.Front(k);
        bool Shut(float s) => ConeLanding.Walked(k - 1, s) || ConeLanding.Climbed(k - 1, s, 0.75f) || RampMeets(k, s);
        int n = 0;
        foreach (var (a, b) in Clear(-66f, 66f, 4.2f, Shut))
        {
            float mid = (a + b) * 0.5f;
            int seed = k * 31 + n++;
            ConeSpot.Put(plan, "low wall", r, mid, ConeLandingGround.Level(k), q =>
            {
                Vector3 c = q.On(r - 0.42f, a), d = q.On(r - 0.42f, b);
                ConeHouseKit.Low(q.p, V(c.x, -0.05f, Mathf.Min(c.z, d.z) - 0.4f), V(d.x, 0.62f, Mathf.Max(c.z, d.z) + 0.02f), ConePen.Lavas, seed);
                if (seed % 2 == 0) q.p.Lamp(V((c.x + d.x) * 0.5f, 0.6f, -0.05f), 0.5f, seed);
                if (seed % 3 == 1) q.p.Jar(V(c.x + 0.8f, 0.62f, 0f), 0.4f, 0.42f, Rust, 8);
                if (seed % 3 == 1) q.p.Clump(V(c.x + 0.8f, 1.2f, 0f), V(0.4f, 0.3f, 0.35f), seed, 0.6f);
            });
        }
    }

    static bool RampMeets(int k, float s)
    {
        foreach (var (_, _, _, to, low) in ConeLandingGround.Ramps)
            if (low == k - 1 && Mathf.Abs(s - (to + Mathf.Sign(to) * 2.2f)) < 2.3f) return true;
        return false;
    }

    static bool Pooled(int k, float r, float s) => k == 3 && s is > -42f and < -32f && r < 204f;

    internal static void Paved(SettlementPlan plan, int k)
    {
        float inner = ConeLandingGround.Backs[k] + 0.3f, outer = k == 0 ? 299f : ConeLandingGround.Front(k) - 0.05f, most = k == 0 ? 27f : 62f;
        const float chunk = 7f;
        for (float a = -most; a < most - 0.1f; a += chunk)
        {
            float from = a, to = Mathf.Min(most, a + chunk), mid = (from + to) * 0.5f;
            ConeSpot.Put(plan, "paving", (inner + outer) * 0.5f, mid, ConeLandingGround.Level(k), q =>
            {
                float each = k == 2 ? 1.25f : 1.05f;
                int rows = Mathf.RoundToInt((outer - inner) / each), cols = Mathf.RoundToInt((to - from) / (each * 1.15f)), seed = k * 100 + Mathf.RoundToInt(from);
                Vector3 P(int i, int j)
                {
                    float jr = i <= 0 || i >= cols || j <= 0 || j >= rows ? 0f : 0.55f;
                    return q.On(inner + (outer - inner) * (j + jr * (U(seed, i * 41 + j, 9041) - 0.5f)) / rows, from + (to - from) * (i + jr * (U(seed, i * 41 + j, 9043) - 0.5f)) / cols, 0.02f);
                }
                q.p.As(GrownShown.Whole, () =>
                {
                    for (int i = 0; i < cols; i++)
                        for (int j = 0; j < rows; j++)
                        {
                            Vector3 c = P(i, j), d = P(i + 1, j), e = P(i + 1, j + 1), f = P(i, j + 1), m = (c + d + e + f) * 0.25f;
                            float r = inner + (outer - inner) * (j + 0.5f) / rows, s = from + (to - from) * (i + 0.5f) / cols;
                            if (Under(k, r, s) || Built(k, s) && r < ConeLandingGround.Backs[k] + 8.4f || Pooled(k, r, s) || !float.IsNaN(ConeLandingGround.RampAt(r, s)) || OnGreen(k, r, s)) continue;
                            float grow = 0.955f;
                            bool main = Mathf.Abs(s) < 3.4f, middle = Mathf.Abs(r - ConeLanding.StreetMiddle(k)) < 1.3f;
                            string look = main && (i + j) % 2 == 0 ? Rust : middle && U(seed, i * 41 + j, 9045) < 0.45f ? Ash : ConePen.Pick(k == 6 ? ConeLandingWorks.HighStreet : k == 2 ? ConeLandingWorks.MarketFloor : ConePen.Lavas, seed, i * 41 + j, 9047);
                            q.p.Poly(look, Vector3.up, Vector3.Lerp(m, c, grow), Vector3.Lerp(m, d, grow), Vector3.Lerp(m, e, grow), Vector3.Lerp(m, f, grow));
                        }
                });
            });
        }
    }

    static bool Under(int k, float r, float s)
    {
        foreach (var h in ConeLandingData.All)
            if (h.terrace == k && Mathf.Abs(s - h.s) < h.wide * 0.5f - 0.1f && r < ConeLandingGround.Backs[k] + h.deep - 0.2f) return true;
        return false;
    }

    static bool OnGreen(int k, float r, float s)
    {
        foreach (var g in ConeLanding.Greens)
            if (g.terrace == k && Mathf.Abs(s - g.s) < g.along * 0.5f && Mathf.Abs(r - g.r) < g.deep * 0.5f - 0.4f) return true;
        return false;
    }
}
