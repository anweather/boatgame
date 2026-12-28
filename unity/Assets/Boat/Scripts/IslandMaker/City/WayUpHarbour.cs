using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// The harbour at the foot of the way up (docs/design/studies/city-from-ground/quarters/the-way-up/): its quay with flags and steps, its boats, what is stacked and hung there, its lamps and ferns; and the basket with its brake, its stage at the foot and its gallows at the head.
public static class WayUpHarbour
{
    public static void Laid(WayUpPut put, WayUpAgain again)
    {
        Edge(put);
        Flags(put);
        Landing(put, again);
        Stacks(put, again);
        Washing(put);
        Lamps(put);
        Growing(again);
    }

    static void Edge(WayUpPut put)
    {
        for (float x = 58f; x < 125f; x += 6.7f)
        {
            float from = x;
            put("the quay's edge", new Vector3(x + 3.35f, 1.6f, 41f), (r, g, _) =>
            {
                for (int k = 0; k < 24; k++) EdgeStone(r, from, k / 4, k % 4);
            });
        }
    }

    static void EdgeStone(KitRecipe r, float from, int k, int row) => Block(r, U(k, row + (int)from, 601) switch { < 0.4f => Step, < 0.8f => StepDark, _ => PeakParts.Rubble }, new Vector3(from + 1.117f * (k + 0.5f + 0.3f * (row % 2)), 1.62f - 0.5f * row, 40.9f - 0.06f * row + 0.05f * U(k, row, 602)), new Vector3(1.1f, 0.48f, 0.95f), Quaternion.Euler(0f, 2f * (U(k, row, 603) - 0.5f), 0f));

    static void Flags(WayUpPut put)
    {
        for (float x = 58f; x < 124f; x += 11f)
        {
            float from = x;
            put("the quay's flags", new Vector3(x + 5.5f, 1.8f, 49f), (r, g, _) =>
            {
                for (int row = 0; row < 15; row++) Flagged(r, from, row);
            });
        }
    }

    static void Flagged(KitRecipe r, float from, int row)
    {
        for (float at = from - 0.4f * (row % 2); at < from + 10.9f;)
        {
            int k = Mathf.RoundToInt(at * 23f) + row * 701;
            float wide = 0.8f + 0.8f * U(k, 1, 671), z = 41.7f + 0.98f * row;
            if (!(z > 54.6f && at > 80.6f && at < 95f)) Block(r, U(k, 3, 673) switch { < 0.55f => Step, < 0.85f => PeakParts.Rubble, _ => StepPale }, new Vector3(at + wide * 0.5f, 1.8f - 0.1f + 0.022f * U(k, 4, 674), z), new Vector3(wide - 0.035f, 0.24f, 0.95f), Quaternion.Euler(0.9f * (U(k, 5, 675) - 0.5f), 1.6f * (U(k, 6, 676) - 0.5f), 0.9f * (U(k, 7, 677) - 0.5f)));
            at += wide;
        }
    }

    static void Landing(WayUpPut put, WayUpAgain again)
    {
        foreach (float x in new[] { 66f, 79f, 91f, 104f }) again("a mooring post", new Vector3(x, 1.7f, 41.6f), 0f, (r, g) =>
        {
            PeakParts.Pole(g, new Vector3(0f, -0.5f, 0f), new Vector3(0f, 0.75f, 0f), 0.15f, PeakParts.Timber, 8);
            PeakParts.Lashed(g, new Vector3(0f, 0.42f, 0f), 0.2f, 0.3f);
        });
        put("the quay's steps", new Vector3(96f, 0.6f, 39.6f), (r, g, _) =>
        {
            for (int k = 0; k < 13; k++) Block(r, k % 3 == 0 ? StepDark : Step, new Vector3(94f + 0.38f * k, 1.7f - 0.2f * k - 0.5f, 39.7f), new Vector3(0.42f, 1f, 1.7f), Quaternion.identity);
        });
    }

    static void Stacks(WayUpPut put, WayUpAgain again)
    {
        foreach (var (x, z, turn, n) in new[] { (73f, 38.2f, 84f, 0), (85.5f, 37.6f, 96f, 1), (110f, 38f, 92f, 2) }) again($"a slate boat#{n}", new Vector3(x, 0f, z), turn, (r, g) => Boat(r, g, n));
        foreach (var (x, z, n) in new[] { (69.5f, 52.8f, 0), (92.6f, 52.4f, 1), (101f, 45f, 2), (108f, 52.6f, 0), (64f, 45.4f, 1) }) again($"stacked slates#{n}", new Vector3(x, 1.8f, z), 17f * n, (r, g) =>
        {
            for (int row = 0; row < 2 + n; row++)
                for (int k = 0; k < 11; k++) Block(r, U(k, row, 611) < 0.6f ? PeakParts.Slate : PeakParts.Slated, new Vector3(0.1f * k, 0.22f + 0.02f * row, 0.55f * row), new Vector3(0.05f, 0.46f, 0.5f), Quaternion.Euler(0f, 0f, 14f));
        });
        foreach (var (x, z, n) in new[] { (88.6f, 50.4f, 0), (114.6f, 52.6f, 1), (79.8f, 45.2f, 2), (68f, 65.4f, 3) }) put("what waits for the basket", new Vector3(x, 1.8f, z), (r, g, at) =>
        {
            float y = z > 60f ? 5.4f : 1.8f;
            for (int k = 0; k < 4 + n % 2; k++) PeakParts.Basket(g, new Vector3(at.x + 0.75f * (k % 3) - 0.6f, y, at.z + 0.7f * (k / 3)), 0.55f + 0.2f * U(k, n, 621), 7 * n + k, k % 2 == 0 ? PeakParts.Grey : null);
        });
    }

    static void Washing(WayUpPut put)
    {
        foreach (var (a, b, drop) in new[] { (new Vector3(86.8f, 4.5f, 56f), new Vector3(98.6f, 4.3f, 56.6f), 0f), (new Vector3(74f, 8.2f, 65.8f), new Vector3(86f, 8f, 66.4f), 0f) })
            put("cloth that never dries", (a + b) * 0.5f, (r, g, _) =>
            {
                PeakParts.Line(g, a, b, 0.24f);
                foreach (var end in new[] { a, b }) PeakParts.Pole(g, new Vector3(end.x, end.y - 3f, end.z), end + Vector3.up * 0.1f, 0.06f);
                for (int k = 0; k < 5; k++)
                {
                    float t = 0.14f + 0.17f * k, u = t + 0.11f;
                    Vector3 On(float v) => Vector3.Lerp(a, b, v) - Vector3.up * (0.96f * v * (1f - v));
                    PeakParts.Hanging(g, On(t), On(u), 0.7f + 0.4f * U(k, 3, 631), k % 3 == 0 ? PeakParts.Cloth : PeakParts.Grey, k, 0.05f);
                }
            });
    }

    static void Lamps(WayUpPut put)
    {
        foreach (var (x, y, z) in new[] { (86.9f, 1.8f, 57.6f), (92.6f, 5.4f, 63.4f), (117.2f, 1.8f, 53.4f), (86f, 9.7f, 74.9f), (70.6f, 1.8f, 55.6f) }) put("a lamp", new Vector3(x, y, z), (r, g, at) =>
        {
            PeakParts.Pole(g, at - Vector3.up * 0.3f, at + Vector3.up * 2.7f, 0.06f, PeakParts.Timber);
            PeakParts.Beam(r, at + Vector3.up * 2.6f, at + new Vector3(0f, 2.6f, -0.6f), 0.06f, 0.06f, PeakParts.Dark);
            PeakParts.Lamp(r, g, at + new Vector3(0f, 2.05f, -0.55f), 1.15f);
        });
    }

    static void Growing(WayUpAgain again)
    {
        for (int k = 0; k < 46; k++)
        {
            float x = 59f + 62f * U(k, 1, 641), z = 57f + 36f * U(k, 2, 642), y = WayUpRock.Floor(x, z, 30f, 34f);
            if (float.IsNaN(y) || WayUpLine.Off(x, z, out _, out _) < 2.4f || WayUp.Buildings.Any(h => Mathf.Abs(h.at.x - x) < h.wide * 0.5f + 0.7f && Mathf.Abs(h.at.y - z) < h.deep * 0.5f + 0.7f) || WayUp.Lanes.Any(l => Mathf.Abs(l.line[0].z - z) < l.half + 0.5f && Mathf.Abs(l.line[0].y - y) < 1f)) continue;
            int kind = k % 5;
            again($"ferns#{kind}", new Vector3(x, y, z), 360f * U(k, 3, 643), (r, g) => WayUpTrees.Fronds(r, g, kind));
        }
    }

    static void Boat(KitRecipe r, Grown g, int n)
    {
        const float half = 3.1f;
        Vector3 Rib(float a, float t)
        {
            float u = 2f * t - 1f, wide = 1.05f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(u), 2.6f))), s = a * Mathf.PI, up = 0.62f + 0.42f * u * u;
            return new Vector3(half * u, up - (up + 0.24f) * Mathf.Sin(s), wide * Mathf.Cos(s));
        }
        g.Sheet(8, 12, (i, j) => Rib(i / 8f, j / 12f), (i, _) => i is 0 or 7 ? PeakParts.Pale : PeakParts.Dark);
        g.Sheet(8, 12, (i, j) => Rib(i / 8f, j / 12f) + Vector3.up * 0.03f, (_, _) => PeakParts.Board, false, true);
        foreach (float x in new[] { -1.3f, 0.2f, 1.6f }) Block(r, PeakParts.Board, new Vector3(x, 0.4f, 0f), new Vector3(0.26f, 0.04f, 1.75f), Quaternion.identity);
        if (n != 1) for (int k = 0; k < 9; k++) Block(r, PeakParts.Slate, new Vector3(-0.8f + 0.09f * k, 0.26f, 0f), new Vector3(0.05f, 0.42f, 0.8f), Quaternion.Euler(0f, 0f, 16f));
        PeakParts.Pole(g, new Vector3(-2f, 0.62f, 0.5f), new Vector3(2.2f, 0.7f, 0.2f), 0.03f, PeakParts.Pale);
    }

    static void Basket(KitRecipe r, Grown g, Vector3 at)
    {
        const float half = PeakHangingWorks.BasketHalf;
        PeakParts.Floor(r, at.x - half, at.x + half, at.z - half, at.z + half, at.y + 0.04f, 7, false);
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
            {
                PeakParts.Pole(g, at + new Vector3(x * half, -0.12f, z * half), at + new Vector3(x * half, 1.08f, z * half), 0.05f, PeakParts.Timber);
                PeakParts.Line(g, at + new Vector3(x * half, 1.05f, z * half), at + Vector3.up * 3.6f, 0f, 0.03f);
            }
        foreach (float y in new[] { 0.36f, 0.7f, 1.04f })
        {
            PeakParts.Line(g, at + new Vector3(-half, y, half), at + new Vector3(half, y, half), 0.02f, 0.035f);
            PeakParts.Line(g, at + new Vector3(-half, y, -half), at + new Vector3(half, y, -half), 0.02f, 0.035f);
            PeakParts.Line(g, at + new Vector3(half, y, -half), at + new Vector3(half, y, half), 0.02f, 0.035f);
        }
        foreach (float z in new[] { -1f, 1f }) PeakParts.Hanging(g, at + new Vector3(-half, 0.98f, z * half), at + new Vector3(half, 0.98f, z * half), 0.8f, PeakParts.OldMat, 3, 0.02f);
        PeakParts.Lashed(g, at + Vector3.up * 3.62f, 0.13f, 0.34f);
        PeakParts.Beam(r, at + new Vector3(-0.3f, 3.66f, 0f), at + new Vector3(Beside + 0.12f, 3.66f, 0f), 0.12f, 0.14f, PeakParts.Dark);
        foreach (float y in new[] { 1.2f, 3.66f }) PeakParts.Lashed(g, at + new Vector3(Beside, y, 0f), 0.11f, 0.26f);
        var brake = at + new Vector3(half * 0.72f, 0.04f, 0f);
        PeakParts.Beam(r, brake, brake + Vector3.up * 1.5f, 0.1f, 0.1f, PeakParts.Dark);
        PeakParts.Pole(g, brake + new Vector3(-0.08f, 1.05f, -0.1f), brake + new Vector3(-0.3f, 1.34f, 0.42f), 0.035f, PeakParts.Pale);
        PeakParts.Line(g, brake + Vector3.up * 1.48f, at + Vector3.up * 3.55f, 0f, 0.022f);
    }

    public static void Lift(WayUpPut put)
    {
        put("the basket", WayUpRock.LiftFoot, (r, g, at) => Basket(r, g, at));
        Gallows(put);
        Stage(put);
        Ropes(put, WayUpRock.LiftFoot + Vector3.right * Beside, 0f, 215f);
        Ropes(put, new Vector3(WayUpRock.LiftHead.x + Beside, 215f, WayUpRock.LiftHead.z), 0f, 195f);
    }

    const float Beside = PeakHangingWorks.BasketHalf + 0.16f;

    static void Ropes(WayUpPut put, Vector3 foot, float from, float to)
    {
        const float each = 40f;
        for (float y = from; y < to; y += each)
        {
            Vector3 a = foot + Vector3.up * y, b = foot + Vector3.up * Mathf.Min(to, y + each);
            put("the rope that goes up", (a + b) * 0.5f, (_, g, _) => PeakParts.Line(g, a, b, 0f, 0.05f, 1));
        }
    }

    static void Gallows(WayUpPut put)
    {
        Vector3 head = WayUpRock.LiftHead, back = new(-0.7071f, 0f, 0.7071f), side = new(0.7071f, 0f, 0.7071f);
        put("the lift's gallows", head + back * 3f, (r, g, _) =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 foot = head + back * 4.4f + side * (s * 2.2f), top = head + Vector3.up * 5f + side * (s * 0.8f);
                PeakParts.Beam(r, foot - Vector3.up * 0.6f, top, 0.24f, 0.24f);
                PeakParts.Beam(r, head + back * 7f + side * (s * 2.2f) - Vector3.up * 0.4f, top, 0.18f, 0.18f);
            }
            PeakParts.Beam(r, head + Vector3.up * 4.95f - side * 1.5f, head + Vector3.up * 4.95f + side * 1.5f, 0.26f, 0.26f, PeakParts.Dark);
            var axle = head + Vector3.up * 4.4f;
            for (int k = 0; k < 14; k++)
            {
                float a = 2f * Mathf.PI * k / 14f, b = 2f * Mathf.PI * (k + 1) / 14f;
                Vector3 P(float t) => axle + (back * Mathf.Cos(t) + Vector3.up * Mathf.Sin(t)) * 0.55f;
                PeakParts.Beam(r, P(a), P(b), 0.16f, 0.09f, PeakParts.Pale);
                if (k % 2 == 0) PeakParts.Beam(r, axle, P(a), 0.05f, 0.05f, PeakParts.Dark);
            }
            for (int k = 0; k < 11; k++)
            {
                var at = head + back * (1.55f + 0.3f * k) - Vector3.up * 0.0f;
                Block(r, k % 3 == 0 ? PeakParts.Pale : PeakParts.Board, at, new Vector3(2.7f, 0.07f, 0.27f), Quaternion.LookRotation(back, Vector3.up));
            }
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, head + back * 1.45f + side * (s * 1.1f) - Vector3.up * 0.14f, head + back * 5f + side * (s * 1.1f) - Vector3.up * 0.14f, 0.15f, 0.2f, PeakParts.Dark);
        });
    }

    static void Stage(WayUpPut put)
    {
        var foot_ = WayUpRock.LiftFoot;
        put("the basket's stage", foot_, (r, g, _) =>
        {
            foreach (var (x, z) in new[] { (-2.2f, -1.9f), (2.2f, -1.9f), (-2.2f, 1.9f), (2.2f, 1.9f) }) PeakParts.Pole(g, foot_ + new Vector3(x, -0.6f, z), foot_ + new Vector3(x, 0.95f, z), 0.09f, PeakParts.Timber);
            for (int k = 0; k < 4; k++) PeakParts.Basket(g, foot_ + new Vector3(-3.4f - 0.2f * (k % 2), -0.2f, -0.6f + 0.95f * k), 0.62f + 0.12f * U(k, 1, 591), k);
        });
    }
}
