using System;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// What makes a landing of the lift a place where people wait, as building kit recipe pieces beside those of PeakStopWorks: the net that catches the cloud and the cane that leads its water to the cistern, the roof over the kettle, the queue of baskets before the next lift, and somebody asleep on the sacks under a felt. Their places are in metres from the landing's middle.
public static class PeakLandingWorks
{
    public const int Queues = 8;

    public static void Catches(Grown g, Vector3 at)
    {
        Vector3 high = at + new Vector3(2.6f, 2.3f, 2.2f), low = at + new Vector3(0.35f, 1.2f, 0.3f), way = (low - high).normalized, side = Vector3.Cross(way, Vector3.up).normalized;
        PeakParts.Pole(g, high - way * 0.3f, low, 0.06f, PeakParts.Cane);
        foreach (float t in new[] { 0.08f, 0.55f })
        {
            var on = Vector3.Lerp(high, low, t);
            foreach (float s in new[] { -0.45f, 0.45f }) PeakParts.Pole(g, new Vector3(on.x, at.y - 0.3f, on.z) + side * s, on - side * s * 0.25f + Vector3.up * 0.22f, 0.04f, PeakParts.Timber);
            PeakParts.Lashed(g, on + Vector3.up * 0.02f, 0.1f);
        }
        Vector3 a = high + side * 1.7f - way * 0.25f, b = high - side * 1.7f - way * 0.25f;
        foreach (var p in new[] { a, b }) PeakParts.Pole(g, new Vector3(p.x, at.y - 0.4f, p.z), p + Vector3.up * 2.3f, 0.06f, PeakParts.Timber);
        for (int k = 0; k <= 7; k++) PeakParts.Line(g, a + Vector3.up * (0.2f + 0.28f * k), b + Vector3.up * (0.2f + 0.28f * k), 0.05f, 0.01f, 3);
        for (int k = 1; k < 13; k++) PeakParts.Line(g, Vector3.Lerp(a, b, k / 13f) + Vector3.up * 2.16f, Vector3.Lerp(a, b, k / 13f) + Vector3.up * 0.16f, 0f, 0.008f, 1);
        PeakParts.Pole(g, a + Vector3.up * 0.18f, high - way * 0.25f + Vector3.up * 0.06f, 0.045f, PeakParts.Cane);
        PeakParts.Pole(g, b + Vector3.up * 0.18f, high - way * 0.25f + Vector3.up * 0.06f, 0.045f, PeakParts.Cane);
    }

    public static void Waits(WayUpPut put, Func<float, float, Vector3> on, Vector3 foot, int seed)
    {
        put("the roof over the fire", on(7.5f, -0.6f), (r, g, at) => Roof(r, g, at));
        put("the queue of baskets", on(foot.x + 5f, foot.z + 3.4f), (r, g, _) =>
        {
            for (int k = 0; k < Queues; k++) Queued(r, g, on(foot.x + 2.3f + 0.86f * k, foot.z + 2.7f + 0.22f * k + 0.24f * (U(k, seed, 871) - 0.5f)), k + 10 * seed);
        });
        put("who sleeps on the sacks", on(-3.4f, 6.6f), (r, g, at) => Sleeps(r, g, at, seed));
    }

    static void Roof(KitRecipe r, Grown g, Vector3 at)
    {
        Vector3 On(float x, float z) => at + new Vector3(x, 2.55f - 0.22f * x, z);
        foreach (var (x, z) in new[] { (-1.15f, -1.6f), (-1.15f, 1.5f), (1.35f, -1.6f), (1.35f, 1.5f) }) PeakParts.Pole(g, new Vector3(at.x + x, at.y - 0.4f, at.z + z), On(x, z) + Vector3.up * 0.05f, 0.07f, PeakParts.Timber);
        foreach (float x in new[] { -1.15f, 1.35f }) PeakParts.Beam(r, On(x, -1.95f), On(x, 1.85f), 0.1f, 0.12f, PeakParts.Dark);
        for (int k = 0; k <= 6; k++) PeakParts.Pole(g, On(-1.65f, -1.85f + 0.6f * k) + Vector3.up * 0.09f, On(1.85f, -1.85f + 0.6f * k) + Vector3.up * 0.09f, 0.035f, PeakParts.Cane);
        g.Leaf(6, 6, (i, j) => On(-1.8f + 3.75f * i / 6f, -2.1f + 4.1f * j / 6f) + Vector3.up * (0.15f + 0.05f * U(i, j, 872)), PeakParts.OldMat, PeakParts.Soot);
        for (int k = 0; k < 7; k++) PeakParts.Rock(g, On(-1.5f + 0.5f * k, k % 2 == 0 ? -1.9f : 1.75f) + Vector3.up * 0.26f, 0.12f, k);
        for (int k = 0; k < 5; k++) PeakParts.Pole(g, at + new Vector3(0.95f, 0.08f + 0.11f * (k % 3), -1.3f + 0.1f * k), at + new Vector3(1.05f, 0.08f + 0.11f * (k % 3), -0.3f + 0.1f * k), 0.05f, OldBark);
        Block(r, StepDark, at + new Vector3(-0.6f, 0.16f, -1.25f), new Vector3(0.9f, 0.34f, 0.4f), Quaternion.Euler(0f, 12f, 0f));
    }

    static void Queued(KitRecipe r, Grown g, Vector3 at, int k)
    {
        if (k % 4 == 2)
        {
            Sack(g, at, 0.34f, 40f * k, k);
            Sack(g, at + new Vector3(0.05f, 0.36f, 0.04f), 0.29f, 40f * k + 80f, k + 50);
            return;
        }
        PeakParts.Basket(g, at, 0.72f + 0.22f * U(k, 1, 873), k, (k % 4) switch { 0 => PeakParts.Cloth, 1 => PeakParts.Young, _ => null });
        foreach (float s in new[] { -0.13f, 0.13f }) PeakParts.Line(g, at + new Vector3(s, 0.6f, -0.36f), at + new Vector3(s, 0.12f, -0.34f), -0.02f, 0.02f, 3);
        if (k % 3 == 0) Block(r, PeakParts.Blue, at + new Vector3(0f, 0.72f, 0f), new Vector3(0.5f, 0.05f, 0.44f), Quaternion.Euler(4f, 30f * k, 3f));
    }

    static void Sack(Grown g, Vector3 at, float round, float turn, int seed)
    {
        var along = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
        g.Tube(new[] { -1.15f, -0.95f, -0.45f, 0.2f, 0.8f, 1.05f, 1.25f }.Select(t => at + along * (t * round) + Vector3.up * round * (0.52f + 0.05f * Mathf.Sin(3f * t))).ToArray(), t => round * (t < 0.1f || t > 0.92f ? 0.22f : 0.6f + 0.12f * Mathf.Sin(Mathf.PI * t)), 9, (_, _) => PeakParts.Cloth, (a, t) => (Mathf.Abs(Mathf.Sin(a)) > 0.7f ? 0.84f : 1.12f) + 0.05f * U((int)(a * 2f), seed, 874));
    }

    static void Sleeps(KitRecipe r, Grown g, Vector3 at, int seed)
    {
        for (int k = 0; k < 5; k++) Sack(g, at + new Vector3(-0.95f + 0.48f * k, 0f, 0.08f * (k % 2)), 0.42f, 6f * k - 8f, seed * 9 + k);
        Sack(g, at + new Vector3(-1.05f, 0.34f, 0.05f), 0.3f, 4f, seed + 70);
        Vector3 On(float along, float up, float beside) => at + new Vector3(along, 0.47f + up, beside);
        PeakParts.Rock(g, On(-0.78f, 0.2f, 0f), 0.13f, 3 + seed, CityLooks.ThrownClay);
        g.Tube(new[] { On(-0.8f, 0.24f, 0f), On(-0.9f, 0.28f, 0f), On(-0.97f, 0.28f, 0.01f) }, t => 0.15f * (1f - 0.75f * t * t), 9, (_, _) => PeakParts.Grey);
        float[] tall = { 0.1f, 0.2f, 0.23f, 0.21f, 0.24f, 0.2f, 0.3f, 0.24f, 0.13f, 0.1f }, wide = { 0.2f, 0.29f, 0.3f, 0.27f, 0.28f, 0.27f, 0.25f, 0.2f, 0.17f, 0.12f };
        g.Leaf(9, 8, (i, j) =>
        {
            float a = Mathf.PI * (j / 8f), out_ = Mathf.Cos(a) * (wide[i] + (j is 0 or 8 ? 0.12f : 0f));
            return On(-0.64f + 0.175f * i, tall[i] * Mathf.Sin(a) + 0.015f * U(i, j, 875), out_);
        }, seed % 2 == 0 ? PeakParts.Blue : PeakParts.Grey);
        PeakParts.Pole(g, On(-0.1f, 0.24f, -0.12f), On(0.25f, 0.27f, 0.16f), 0.05f, PeakParts.Cloth);
        Block(r, PeakParts.Dark, at + new Vector3(1.15f, 0.06f, -0.45f), new Vector3(0.28f, 0.12f, 0.12f), Quaternion.Euler(0f, 20f, 0f));
        Block(r, PeakParts.Dark, at + new Vector3(1.2f, 0.06f, -0.65f), new Vector3(0.28f, 0.12f, 0.12f), Quaternion.Euler(0f, 4f, 0f));
    }
}
