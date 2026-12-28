using System;
using System.Collections.Generic;
using UnityEngine;

// The kinds of building on the crown of the peak that people work in, the other half of PeakKit: the loft on struts over nothing, the byre with turf and goats on it, and the watchers' house, a roof on posts.
public static partial class PeakKit
{
    static void Decked(KitRecipe r, float W, float D, int seed)
    {
        r.Begin(KitPart.Decking, CrownParts.Board);
        int planks = Mathf.RoundToInt(W / 0.27f);
        r.Within = true;
        for (int k = 0; k < planks; k++)
        {
            float x0 = 0.05f + (W - 0.1f) * k / planks, x1 = 0.05f + (W - 0.1f) * (k + 1f) / planks - 0.035f;
            r.Box(U(seed, k, 9331) < 0.25f ? CrownParts.OldBoard : CrownParts.Board, new Vector3(x0, FloorTop - 0.07f, 0f), new Vector3(x1, FloorTop, D));
        }
        r.Within = false;
    }

    static void Boarded(KitRecipe r, int seed, float rise, float D, bool alongX, float fixed_, float from, float to, float y0, float y1, Func<float, float, bool> hole)
    {
        int n = Mathf.RoundToInt((to - from) / 0.235f);
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(from, to, k / (float)n) + 0.006f, b = Mathf.Lerp(from, to, (k + 1f) / n) - 0.006f, c = (a + b) * 0.5f, t = U(seed + (alongX ? 0 : 50) + (int)(fixed_ * 7f), k, 9334), topY = y1 + (alongX ? 0f : rise * (1f - Mathf.Abs(c - D * 0.5f) / (D * 0.5f)));
            string look = t < 0.2f ? CrownParts.OldBoard : t > 0.96f ? CrownParts.Timber : CrownParts.Board;
            float start = float.NaN;
            for (float y = y0; y <= topY + 0.001f; y += 0.1f)
            {
                bool gap = y >= topY - 0.05f || hole != null && hole(c, y + 0.05f);
                if (!gap && float.IsNaN(start)) start = y;
                if (!gap || float.IsNaN(start)) continue;
                float end = Mathf.Min(topY, y);
                if (alongX) r.Box(look, new Vector3(a, start, fixed_ - 0.025f), new Vector3(b, end, fixed_ + 0.025f));
                else r.Box(look, new Vector3(fixed_ - 0.025f, start, a), new Vector3(fixed_ + 0.025f, end, b));
                start = float.NaN;
            }
        }
    }

    static void LoftOf(KitRecipe r, Grown g, SettlementBuilding h)
    {
        float W = h.wide, D = h.deep, high = h.eaves, middle = W * 0.5f, ridge = high + h.rise;
        int seed = h.seed;
        string use = h.household.use;
        bool openSide = use is "kites" or "rope";
        Decked(r, W, D, seed);
        r.Begin(KitPart.Beam, CrownParts.Timber);
        foreach (float z in new[] { 0.35f, D * 0.5f, D - 0.2f }) r.Box(CrownParts.Timber, new Vector3(-0.25f, -0.28f, z - 0.1f), new Vector3(W + 0.25f, -0.05f, z + 0.1f));
        int frames = 2 * Mathf.RoundToInt(W / 4.8f) + 2;
        for (int k = 0; k < frames; k++)
        {
            float x = Mathf.Lerp(0.12f, W - 0.12f, k / (float)(frames - 1));
            r.Box(CrownParts.Timber, new Vector3(x - 0.1f, -0.5f, -1.4f), new Vector3(x + 0.1f, -0.28f, D + 0.35f));
            CrownParts.Pole(g, new Vector3(x, -0.42f, D + 0.1f), new Vector3(x + 0.2f * (U(seed, k, 9332) - 0.5f), -4.4f - 0.7f * U(seed, k, 9333), -0.4f), 0.13f);
            CrownParts.Pole(g, new Vector3(x, -0.42f, D * 0.55f), new Vector3(x, -2.9f, -0.35f), 0.1f);
            CrownParts.Lashed(g, new Vector3(x, -0.46f, D + 0.05f), 0.17f);
            foreach (float z in new[] { 0.12f, D - 0.12f })
            {
                r.Box(CrownParts.Timber, new Vector3(x - 0.09f, -0.28f, z - 0.09f), new Vector3(x + 0.09f, high, z + 0.09f));
                CrownParts.Pole(g, new Vector3(x, high - 0.05f, z), new Vector3(x, ridge - 0.08f, D * 0.5f), 0.075f);
            }
            CrownParts.Pole(g, new Vector3(x, high - 0.08f, 0.1f), new Vector3(x, high - 0.08f, D - 0.1f), 0.08f);
        }
        var doorAt = middle;
        void Boards(bool alongX, float fixed_, float from, float to, float y0, float y1, Func<float, float, bool> hole) => Boarded(r, seed, alongX ? 0f : h.rise, D, alongX, fixed_, from, to, y0, y1, hole);
        r.Begin(KitPart.Plank, CrownParts.Board);
        Boards(true, 0f, 0f, W, -0.2f, high, (x, y) => y < DoorHigh + 0.1f && Mathf.Abs(x - doorAt) < 0.75f && y > -0.05f || y > 1f && y < 1.9f && Mathf.Abs(Mathf.Abs(x - doorAt) - W * 0.33f) < 0.5f);
        Boards(true, D, 0f, W, -0.2f, high, (x, y) => y > (openSide ? 0.95f : 0.85f) && y < high - 0.45f && Mathf.Abs(Mathf.Repeat(x - 0.12f, (W - 0.24f) / (frames - 1)) - (W - 0.24f) / (frames - 1) * 0.5f) < (W - 0.24f) / (frames - 1) * 0.5f - 0.2f);
        Boards(false, 0f, 0f, D, -0.2f, high, (z, y) => y > 1.05f && y < 2f && Mathf.Abs(z - D * 0.5f) < 0.6f);
        Boards(false, W, 0f, D, -0.2f, high, (z, y) => y > 1.05f && y < 2f && Mathf.Abs(z - D * 0.5f) < 0.6f);
        r.Box(CrownParts.Timber, new Vector3(-0.06f, 0.82f, D + 0.02f), new Vector3(W + 0.06f, 0.92f, D + 0.2f));
        foreach (float s in new[] { -1f, 1f }) r.Box(CrownParts.Timber, new Vector3(doorAt + s * 0.82f - 0.08f, -0.1f, -0.1f), new Vector3(doorAt + s * 0.82f + 0.08f, DoorHigh + 0.14f, 0.1f));
        r.Box(CrownParts.Timber, new Vector3(doorAt - 1.05f, DoorHigh + 0.1f, -0.13f), new Vector3(doorAt + 1.05f, DoorHigh + 0.26f, 0.12f));
        r.Box(CrownParts.OldBoard, new Vector3(doorAt - 1f, -0.1f, -0.75f), new Vector3(doorAt + 1f, FloorTop - 0.01f, 0.02f));
        for (int k = 0; k < frames - 1; k++)
        {
            float x = Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), span = (W - 0.24f) / (frames - 1) - 0.34f;
            var q = Quaternion.Euler(-58f - 12f * U(seed, k, 9335), 0f, 0f);
            CrownParts.Block(r, k % 3 == 1 ? CrownParts.Brown : CrownParts.Board, new Vector3(x, high - 0.42f, D + 0.04f) + q * new Vector3(0f, -0.62f, 0f), new Vector3(span, 1.24f, 0.04f), q);
            CrownParts.Line(g, new Vector3(x, 0.95f, D + 0.1f), new Vector3(x, high - 0.75f, D + 1f), 0f, 0.02f, 1, CrownParts.Cane);
        }
        Slates(r, g, W, D, high, h.rise, seed);
        foreach (float x in new[] { doorAt - 1.25f, doorAt + 1.25f })
        {
            CrownParts.Pole(g, new Vector3(x, DoorHigh + 0.12f, 0f), new Vector3(x, DoorHigh + 0.12f, -0.4f), 0.03f);
            CrownParts.Lamp(r, g, new Vector3(x, 1.76f, -0.34f), 0.26f, 0.2f);
        }
        var lit = new KitStorey { lo = new Vector3(0f, FloorTop, 0f), hi = new Vector3(W, ridge, D) };
        lit.doors.Add(new Vector3(doorAt, 1.1f, 0.1f));
        for (int k = 0; k < frames - 1; k++) lit.Open((new Vector3(Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), 1.7f, D - 0.1f), 1.25f));
        r.storeys.Add(lit);
        for (int k = 0; k < frames - 1; k++) r.Glow(SolidShape.Box, CityLooks.Glow, new Vector3(Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), 1.6f, D - 0.12f), new Vector3(1.4f, 1.1f, 0.03f), Quaternion.identity);
        r.Door(doorAt, 1.5f, DoorHigh, 0f, FloorTop);
        r.Threshold(new Vector3(doorAt - 0.65f, FloorTop, -0.05f), new Vector3(doorAt + 0.65f, FloorTop + 1.9f, 0.5f), 0f);
        r.Room(new Vector3(doorAt - 1.2f, FloorTop, 0.5f), new Vector3(doorAt + 1.2f, FloorTop + 1.9f, D * 0.45f));
        PeakHome.Work(r, g, W, D, high, ridge, use, seed, lit);
    }

    static void Slates(KitRecipe r, Grown g, float W, float D, float high, float rise, int seed)
    {
        const float over = 0.55f;
        int n = Mathf.RoundToInt((W + 2f * over) / 0.3f);
        foreach (float s in new[] { -1f, 1f })
            for (int row = 0; row < 4; row++)
                for (int k = 0; k < n; k++)
                {
                    float t = U(seed + row * 13 + (int)s, k, 9341), v0 = row / 4f - 0.03f - 0.03f * t, v1 = (row + 1.25f) / 4f, x = Mathf.Lerp(-over, W + over, (k + 0.5f) / n);
                    Vector3 P(float v, float lift)
                    {
                        float z = Mathf.Lerp(D * 0.5f + over, 0f, Mathf.Min(1f, v));
                        return new Vector3(x, high - rise * over / (D * 0.5f) + (rise + rise * over / (D * 0.5f)) * v + lift, D * 0.5f + s * z);
                    }
                    CrownParts.Between(r, t < 0.2f ? CrownParts.OldBoard : t > 0.97f ? CrownParts.Turf : CrownParts.Board, P(v0, 0.12f), P(Mathf.Min(1.02f, v1), 0.06f), 0.285f, 0.035f);
                }
        r.Box(CrownParts.Timber, new Vector3(-over, high + rise + 0.05f, D * 0.5f - 0.13f), new Vector3(W + over, high + rise + 0.16f, D * 0.5f + 0.13f));
        foreach (float s in new[] { -1f, 1f })
            foreach (float v in new[] { 0.22f, 0.7f })
            {
                float z = D * 0.5f + s * (D * 0.5f + over) * (1f - v), y = high - rise * over / (D * 0.5f) + (rise + rise * over / (D * 0.5f)) * v + 0.17f;
                CrownParts.Pole(g, new Vector3(-over + 0.1f, y, z), new Vector3(W + over - 0.1f, y, z), 0.045f);
                for (int k = 0; k < W / 1.3f; k++) CrownParts.Boulder(g, new Vector3(0.3f + 1.3f * k + 0.5f * U(seed, k + (int)(v * 50f), 9342), y + 0.08f, z + s * 0.12f), 0.13f + 0.07f * U(seed, k, 9343), seed + k);
            }
    }

    static void Walled(KitRecipe r, int seed, float thick, float high, Vector3 a, Vector3 b, float gap0, float gap1)
    {
        var way = (b - a).normalized;
        float l = Vector3.Distance(a, b);
        var q = Quaternion.LookRotation(way, Vector3.up);
        int row = 0;
        for (float y = -0.6f; y < high - 0.02f; row++)
        {
            float next = Mathf.Min(high, y + 0.24f + 0.12f * U(seed, row, 9351));
            for (float x = -0.1f * (row % 2); x < l;)
            {
                int n = Mathf.RoundToInt(x * 9f);
                float step = 0.34f + 0.4f * U(seed + row, n + (int)(a.x * 3f + a.z * 7f), 9352), mid = x + step * 0.5f;
                bool laid = y > DoorHigh - 0.1f || mid < gap0 || mid > gap1;
                if (laid && y < DoorHigh - 0.1f && x < gap0 && x + step > gap0) step = gap0 - x;
                if (laid)
                {
                    float t = U(seed + row * 3, n, 9353);
                    r.Add(SolidShape.Box, t < 0.3f ? CrownParts.Deep : t < 0.8f ? CrownParts.Stone : CrownParts.Pale, a + way * (x + step * 0.5f) + Vector3.up * ((y + next) * 0.5f), new Vector3(thick, next - y - 0.015f, Mathf.Max(0.05f, step - 0.015f)), q * Quaternion.Euler(3f * (t - 0.5f), 0f, 0f));
                }
                x += step;
            }
            y = next;
        }
    }

    static void ByreOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float W = h.wide, D = h.deep, high = h.eaves, middle = W * 0.5f;
        int seed = h.seed;
        const float thick = 0.5f;
        void Stones(Vector3 a, Vector3 b, float gap0, float gap1) => Walled(r, seed, thick, high, a, b, gap0, gap1);
        r.Begin(KitPart.Wall, CrownParts.Stone);
        Stones(new Vector3(0f, 0f, thick * 0.5f), new Vector3(W, 0f, thick * 0.5f), middle - 0.6f, middle + 0.6f);
        Stones(new Vector3(0f, 0f, D - thick * 0.5f), new Vector3(W, 0f, D - thick * 0.5f), 99f, 99f);
        Stones(new Vector3(thick * 0.5f, 0f, thick), new Vector3(thick * 0.5f, 0f, D - thick), 99f, 99f);
        Stones(new Vector3(W - thick * 0.5f, 0f, thick), new Vector3(W - thick * 0.5f, 0f, D - thick), 99f, 99f);
        r.Box(CrownParts.Timber, new Vector3(middle - 0.9f, DoorHigh - 0.02f, -0.06f), new Vector3(middle + 0.9f, DoorHigh + 0.2f, thick + 0.05f));
        int nx = 14, nz = 9;
        float Roof(float x, float z) => high + 0.1f + h.rise * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(2f * z / D - 1f), 2.2f)), 0.8f) + 0.07f * TestGround.Noise(x * 1.7f, z * 1.7f, seed);
        g.Sheet(nx, nz, (i, j) =>
        {
            float x = Mathf.Lerp(-0.4f, W + 0.4f, i / (float)nx), z = Mathf.Lerp(-0.4f, D + 0.4f, j / (float)nz);
            return new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - (z < 0f || z > D ? 0.12f : 0f), z);
        }, (i, j) => U(seed + i, j, 9354) < 0.2f ? CityLooks.OldThatch : CrownParts.Turf, false, false);
        g.Sheet(nx, nz, (i, j) =>
        {
            float x = Mathf.Lerp(-0.4f, W + 0.4f, i / (float)nx), z = Mathf.Lerp(-0.4f, D + 0.4f, j / (float)nz);
            return new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - 0.3f, z);
        }, (_, _) => CrownParts.OldBoard, false, true);
        foreach (float z in new[] { -0.42f, D + 0.42f }) CrownParts.Pole(g, new Vector3(-0.45f, high + 0.02f, z), new Vector3(W + 0.45f, high + 0.02f, z), 0.1f);
        foreach (float x in new[] { -0.4f, W + 0.4f })
            for (int j = 0; j < 8; j++)
            {
                float z = Mathf.Lerp(-0.4f, D + 0.4f, j / 8f), z1 = Mathf.Lerp(-0.4f, D + 0.4f, (j + 1f) / 8f);
                CrownParts.Between(r, CrownParts.OldBoard, new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - 0.16f, z), new Vector3(x, Roof(x, Mathf.Clamp(z1, 0f, D)) - 0.16f, z1), 0.07f, 0.3f);
            }
        PeakLife.Goat(g, new Vector3(W * 0.36f, Roof(W * 0.36f, D * 0.55f) - 0.03f, D * 0.55f), 40f + seed, seed, false);
        if (seed % 2 == 0) PeakLife.Goat(g, new Vector3(W * 0.74f, Roof(W * 0.74f, D * 0.4f) - 0.03f, D * 0.4f), 210f, seed + 1, true);
        r.Within = true;
        g.within = true;
        r.Box(CityLooks.DryLeaf, new Vector3(thick, -0.1f, thick), new Vector3(W - thick, FloorTop, D - thick));
        r.Box(CrownParts.Timber, new Vector3(W * 0.62f, 0f, D - 1.35f), new Vector3(W - thick, 0.5f, D - 1.25f));
        r.Box(CityLooks.DryLeaf, new Vector3(W * 0.62f, 0f, D - 1.25f), new Vector3(W - thick, 0.62f, D - thick));
        PeakLife.Goat(g, new Vector3(W * 0.3f, FloorTop, D * 0.6f), 120f, seed + 2, true);
        for (int k = 0; k < 3; k++) CrownParts.Jar(g, new Vector3(W - thick - 0.3f, FloorTop, thick + 0.4f + 0.36f * k), 0.42f, seed + k);
        r.Within = false;
        g.within = false;
        r.Box(CrownParts.Pale, new Vector3(middle - 0.6f, -0.2f, -0.5f), new Vector3(middle + 0.6f, FloorTop - 0.01f, thick));
        var lit = new KitStorey { lo = new Vector3(thick, FloorTop, thick), hi = new Vector3(W - thick, high + h.rise, D - thick) };
        lit.doors.Add(new Vector3(middle, 1.1f, thick * 0.6f));
        lit.lamp = new Vector3(middle, 1.7f, D * 0.6f);
        CrownParts.Lamp(r, g, new Vector3(middle, 1.7f, D * 0.6f), 0.22f, 0.4f);
        r.storeys.Add(lit);
        r.Door(middle, 1.2f, DoorHigh, 0f, FloorTop);
        r.Threshold(new Vector3(middle - 0.5f, FloorTop, -0.05f), new Vector3(middle + 0.5f, FloorTop + 1.85f, thick + 0.4f), 0f);
        r.Room(new Vector3(middle - 0.8f, FloorTop, thick + 0.4f), new Vector3(middle + 0.8f, FloorTop + 1.85f, D * 0.5f));
    }

    static void WatchOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float R = h.wide * 0.5f - 0.7f, eaves = h.eaves;
        var m = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        int seed = h.seed;
        const int posts = 9;
        r.Begin(KitPart.Floor, CrownParts.Pale);
        for (int ring = 0; ring < 3; ring++)
        {
            float r1 = R + 0.55f - ring * 0.42f, y = -0.02f + 0.16f * ring;
            const int n = 30;
            for (int k = 0; k < n; k++) CrownParts.Block(r, U(seed + ring, k, 9361) < 0.3f ? CrownParts.Stone : CrownParts.Pale, CrownParts.Round(m, 360f * (k + 0.5f * (ring % 2)) / n, r1 - 0.4f, y - 0.35f), new Vector3(2f * Mathf.PI * r1 / n - 0.02f, 0.7f, 0.84f), Quaternion.Euler(0f, 360f * (k + 0.5f * (ring % 2)) / n, 0f));
        }
        const float floor = 0.31f;
        float I = R - 0.85f;
        g.Sheet(36, 4, (i, j) => CrownParts.Round(m, 10f * i, I * (1f - j / 4f), floor), (i, j) => U(seed + i / 2, j, 9362) < 0.4f ? CrownParts.OldBoard : CrownParts.Board, true, true);
        r.Begin(KitPart.Post, CrownParts.Timber);
        for (int k = 0; k < posts; k++)
        {
            float a = Front + 360f * (k + 0.5f) / posts, a1 = a + 360f / posts;
            Vector3 p = CrownParts.Round(m, a, R - 0.35f, floor - 0.1f), top = CrownParts.Round(m, a, R - 0.5f, eaves + 0.35f), next = CrownParts.Round(m, a1, R - 0.5f, eaves + 0.35f);
            CrownParts.Pole(g, p, top, 0.17f, CrownParts.Timber, 9);
            CrownParts.Pole(g, top, next, 0.12f);
            CrownParts.Pole(g, Vector3.Lerp(p, top, 0.68f), Vector3.Lerp(top, next, 0.24f), 0.07f);
            CrownParts.Pole(g, Vector3.Lerp(p, top, 0.68f), Vector3.Lerp(top, CrownParts.Round(m, a - 360f / posts, R - 0.5f, eaves + 0.35f), 0.24f), 0.07f);
            CrownParts.Pole(g, top, m + Vector3.up * (eaves + h.rise - 0.15f), 0.09f);
            if (k != posts - 1 && k % 3 != 1)
            {
                Vector3 s0 = Vector3.Lerp(CrownParts.Round(m, a, R - 0.75f, floor + 0.42f), CrownParts.Round(m, a1, R - 0.75f, floor + 0.42f), 0.12f), s1 = Vector3.Lerp(CrownParts.Round(m, a, R - 0.75f, floor + 0.42f), CrownParts.Round(m, a1, R - 0.75f, floor + 0.42f), 0.88f);
                CrownParts.Between(r, CrownParts.Board, s0, s1, 0.42f, 0.07f);
                foreach (float t in new[] { 0.1f, 0.9f }) CrownParts.Between(r, CrownParts.Timber, Vector3.Lerp(s0, s1, t) - Vector3.up * 0.04f, Vector3.Lerp(s0, s1, t) - Vector3.up * 0.43f, 0.3f, 0.12f);
                r.Rest(Vector3.Lerp(s0, s1, 0.5f), a + 180f / posts + 180f, false, 2);
            }
            if (k % 2 == 0) CrownParts.Lamp(r, g, Vector3.Lerp(top, next, 0.5f) - Vector3.up * 0.55f, 0.3f, 0.25f);
        }
        CrownParts.Shingles(r, g, m, eaves + 0.18f, h.rise, R + 0.95f, seed, 0.3f, v => v < 0.55f ? v * 0.62f : 0.341f + (v - 0.55f) * 1.464f);
        g.Sheet(24, 3, (i, j) => CrownParts.Round(m, 15f * i, j == 0 ? 0.02f : j == 1 ? 1.35f : 1.35f, floor + (j == 2 ? 0.1f : 0.86f)), (i, j) => j == 0 ? CrownParts.Pale : CrownParts.Stone, true, false);
        g.Sheet(24, 1, (i, j) => CrownParts.Round(m, 15f * i, j == 0 ? 1.05f : 0.02f, floor + 0.875f), (_, _) => CrownParts.Brown, true, true);
        for (int k = 0; k < 26; k++)
        {
            float a = 360f * U(seed, k, 9363), d = Mathf.Sqrt(U(seed, k, 9364));
            CrownParts.Boulder(g, CrownParts.Round(m, a, d, floor + 0.9f), 0.025f + 0.05f * U(seed, k, 9365), k, k % 4 == 0 ? CrownParts.Pale : k % 4 == 1 ? CrownParts.Stone : CrownParts.Turf);
        }
        for (int k = 0; k < 9; k++) CrownParts.Boulder(g, CrownParts.Round(m, 200f + 13f * k, 0.72f + 0.07f * U(seed, k, 9366), floor + 0.92f), 0.075f, k, CrownParts.Wool);
        CrownParts.Line(g, m + Vector3.up * (eaves + h.rise - 0.3f), m + Vector3.up * (floor + 1.72f), 0f, 0.02f, 2);
        CrownParts.Boulder(g, m + Vector3.up * (floor + 1.62f), 0.1f, 4, CrownParts.Pale);
        for (int k = 0; k < 5; k++) CrownParts.Jar(g, CrownParts.Round(m, 60f + 14f * k, I - 0.15f, floor), 0.42f + 0.16f * U(seed, k, 9367), seed + k);
        r.Glow(SolidShape.Dome, CrownParts.Flame, m + Vector3.up * (floor + 2.2f), Vector3.one * 0.3f, Quaternion.identity);
        r.Door(m.x, 1.6f, 2.4f, 0.6f, floor);
        r.Threshold(new Vector3(m.x - 0.6f, 0f, 0f), new Vector3(m.x + 0.6f, 2f, 1.8f), 0.6f);
        r.Room(new Vector3(m.x - 1.4f, floor, 1.8f), new Vector3(m.x + 1.4f, floor + 1.9f, 2.9f), false);
    }
}
