using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// The two woods the way up goes through (docs/design/studies/city-from-ground/quarters/the-way-up/): tall straight trees that drip, old bent ones under moss with beards of lichen in the cloud, and ferns, each made a few times over and stood by where the ground lies.
public static class WayUpTrees
{
    static void Conifer(KitRecipe r, Grown g, int kind)
    {
        float high = 23f + 3f * kind, round = 0.34f + 0.07f * kind;
        g.Tube(new[] { new Vector3(0f, -1.2f, 0f), new Vector3(0f, 0.5f, 0f), new Vector3(0.05f, 2.2f, 0f), new Vector3(0.12f, high * 0.45f, 0.08f), new Vector3(0.05f, high, 0f) }, t => round * (t < 0.1f ? 1.7f : t < 0.3f ? 1.28f : t < 0.6f ? 1f : t < 0.9f ? 0.72f : 0.12f), 9, (_, _) => Bark, (a, t) => 1f + (t < 0.3f ? 0.22f : 0.06f) * Mathf.Sin(a * 5f + kind));
        for (int k = 0; k < 4 + kind; k++)
        {
            float a = 2.4f * k + kind, y = 3.4f + 2.3f * k;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Tube(new[] { Vector3.up * y, way * 0.9f + Vector3.up * (y + 0.05f), way * (1.3f + 0.6f * U(k, kind, 521)) + Vector3.up * (y - 0.3f) }, t => 0.05f * (1.1f - t), 4, (_, _) => OldBark, null, false);
        }
        int rows = 8;
        for (int row = 0; row < rows; row++)
        {
            float t = row / (rows - 1f), y = Mathf.Lerp(high * 0.44f, high * 0.97f, t), reach = Mathf.Lerp(4.2f, 0.9f, Mathf.Pow(t, 0.8f));
            const int n = 5;
            for (int k = 0; k < n; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * (row % 2) + 0.24f * U(row, k, 522)) / n, far = reach * (0.78f + 0.4f * U(row, k, 523));
                Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x), root = Vector3.up * (y + 0.6f * U(row, k, 524));
                g.Leaf(2, 2, (i, j) =>
                {
                    float v = j / 2f, across = (i - 1) * (0.25f + 0.95f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 0.8f + 0.1f))) * far * 0.36f;
                    return root + way * (far * v) + side * across + Vector3.up * (-far * (0.12f + 0.42f * v) * v - 0.35f * Mathf.Abs(i - 1) * far * 0.22f);
                }, Needle);
            }
        }
    }

    static void Gnarled(KitRecipe r, Grown g, int kind)
    {
        float high = 6.4f + 1.3f * kind, lean = 0.9f + 0.5f * (kind % 3);
        Vector3 On(float t) => new(lean * t * t + 0.35f * Mathf.Sin(5f * t + kind), high * t, 0.45f * Mathf.Sin(4f * t + 2f * kind));
        g.Tube(new[] { new Vector3(0f, -1f, 0f), On(0.06f), On(0.2f), On(0.42f), On(0.66f), On(0.86f), On(1f) }, t => (0.42f + 0.05f * kind) * (t < 0.1f ? 1.5f : 1.12f - 0.85f * t), 9, (i, _) => i < 6 ? Moss : Bark, (a, t) => 1f + 0.17f * Mathf.Sin(a * 3f + 7f * t));
        for (int k = 0; k < 4; k++)
        {
            float a = 2f * Mathf.PI * k / 4f + kind;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Tube(new[] { On(0.05f) + way * 0.2f, way * 0.62f + Vector3.up * 0.02f, way * 1.05f - Vector3.up * 0.75f }, t => 0.2f * (1.1f - 0.8f * t), 6, (_, _) => Moss, null, false);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = 2.2f * k + 0.8f * kind, t0 = 0.47f + 0.09f * k, far = 1.9f + 1.5f * U(k, kind, 531);
            Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), from = On(Mathf.Min(0.97f, t0));
            Vector3 Limb(float t) => from + way * (far * t) + Vector3.up * (1.1f * Mathf.Sin(2f * t) + 0.22f * Mathf.Sin(9f * t + k));
            g.Tube(new[] { Limb(0f), Limb(0.3f), Limb(0.55f), Limb(0.8f), Limb(1f) }, t => 0.15f * (1.05f - 0.85f * t), 6, (i, j) => (i + j + k) % 3 < 2 ? Moss : Bark, null, false);
            for (int n = 0; n < 11; n++)
            {
                float on = 0.12f + 0.08f * n, drop = 0.35f + 0.95f * U(k * 13 + n, kind, 532) * U(k * 13 + n, kind, 536), wide = 0.035f + 0.045f * U(k * 13 + n, kind, 533), turn = 3f * U(n, k, 534), sways = 0.12f * (U(n, k + kind, 537) - 0.5f);
                Vector3 at = Limb(on) - Vector3.up * 0.07f, side = new(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                g.Leaf(1, 4, (i, j) => at + side * ((i - 0.5f) * 2f * wide * (1f - 0.22f * j) + sways * Mathf.Sin(0.9f * j)) - Vector3.up * (drop * j / 4f), n % 4 == 0 ? FernPale : Beard);
            }
            for (int n = 0; n < 5; n++)
            {
                float on = 0.45f + 0.13f * n, spin = 2.4f * n + k;
                Vector3 at = Limb(on) + Vector3.up * 0.1f, out_ = new(Mathf.Cos(spin), 0.25f, Mathf.Sin(spin)), side = Vector3.Cross(out_, Vector3.up).normalized * (0.2f + 0.14f * U(n, k, 535));
                g.Leaf(2, 2, (i, j) => at + out_ * (0.42f * j) + side * ((i - 1) * (j == 1 ? 1f : 0.35f)) - Vector3.up * (0.06f * j * j), n % 2 == 0 ? Fern : Needle);
            }
        }
    }

    static void Ferns(KitRecipe r, Grown g, int kind)
    {
        int clumps = 2 + kind % 2;
        for (int c = 0; c < clumps; c++)
        {
            var foot = new Vector3(0.75f * Mathf.Cos(2.1f * c + kind) * (c > 0 ? 1f : 0f), -0.12f, 0.75f * Mathf.Sin(2.1f * c + kind) * (c > 0 ? 1f : 0f));
            const int fronds = 6;
            for (int k = 0; k < fronds; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.4f * U(k, c + kind * 5, 541)) / fronds, far = 0.55f + 0.45f * U(k, c + kind * 5, 542), up = 0.5f + 0.32f * U(k, c + kind * 5, 543);
                Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x);
                g.Leaf(2, 3, (i, j) =>
                {
                    float v = j / 3f;
                    return foot + way * (far * v) + side * ((i - 1) * 0.2f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 0.86f + 0.1f))) + Vector3.up * (up * (2.4f * v - 2.1f * v * v) - 0.05f * Mathf.Abs(i - 1));
                }, (k + c) % 3 == 0 ? FernPale : Fern);
            }
        }
    }

    public static void Stood(WayUpAgain again)
    {
        var stood = new List<Vector2>();
        for (int j = 20; j < 115; j++)
            for (int i = 20; i < 178; i++) Planted(again, stood, i, j);
        Beside(again);
    }

    static void Planted(WayUpAgain again, List<Vector2> stood, int i, int j)
    {
        const float each = 4.6f;
        float x = (i + 0.5f + 0.42f * PeakRock.Noise(i, j, 0f, 551)) * each, z = (j + 0.5f + 0.42f * PeakRock.Noise(i, j, 1f, 552)) * each, luck = 0.5f + 0.5f * PeakRock.Noise(i, j, 2f, 553);
        float off = WayUpLine.Off(x, z, out float floor, out int near);
        var spot = WayUpLine.Spots[near];
        if (off > 34f || spot.stage is not (WayStage.Stream or WayStage.Wood or WayStage.Moss)) return;
        bool moss = spot.stage == WayStage.Moss, stream = spot.stage == WayStage.Stream;
        if (stream && (spot.at.y < 34f && luck > 0.2f || spot.at.y < 56f && luck > 0.45f)) return;
        if (spot.at.y > 209f && luck > 0.4f || spot.at.y > 215f) return;
        if (stream && WayUpRock.Stream.Any(s => (s.x - x) * (s.x - x) + (s.z - z) * (s.z - z) < 6f)) return;
        float y = WayUpRock.Floor(x, z, floor + 26f, 52f);
        if (float.IsNaN(y)) return;
        var at = new Vector3(x, y, z);
        float turn = 360f * U(i, j, 554);
        float clear = moss ? 1.75f : 2f;
        if (off > clear && luck < (moss ? 0.62f : 0.66f) && (off < 20f || luck < 0.4f) && stood.All(s => (s - new Vector2(x, z)).sqrMagnitude > (moss ? 8f : 11f)))
        {
            stood.Add(new Vector2(x, z));
            int kind = (i * 7 + j * 3) % (moss ? 5 : 4);
            if (moss) again($"an old mossy tree#{kind}", at, turn, (r, g) => Gnarled(r, g, kind));
            else again($"a tall tree#{kind}", at, turn, (r, g) => Conifer(r, g, kind));
        }
        else if (off > 1.5f && off < 13f)
        {
            int kind = (i + j * 5) % 5;
            again($"ferns#{kind}", at, turn, (r, g) => Ferns(r, g, kind));
        }
    }

    static void Beside(WayUpAgain again)
    {
        for (int i = 12; i < WayUpLine.Spots.Length; i += 2)
        {
            var s = WayUpLine.Spots[i];
            if (s.stage is not (WayStage.Stream or WayStage.Wood or WayStage.Moss) || s.at.y > 214f) continue;
            foreach (float hand in new[] { -1f, 1f })
            {
                if (U(i, hand > 0f ? 1 : 2, 556) < 0.36f) continue;
                float off = WayUpLine.HalfOf(s.stage) + 0.55f + 1.6f * U(i, hand > 0f ? 3 : 4, 557);
                var p = s.at + s.side * (hand * off);
                float y = WayUpRock.Floor(p.x, p.z, s.at.y + 2.6f, 5f);
                if (float.IsNaN(y)) continue;
                int kind = (i + (hand > 0f ? 2 : 0)) % 5;
                again($"ferns#{kind}", new Vector3(p.x, y, p.z), 360f * U(i, 5, 558), (r, g) => Ferns(r, g, kind));
            }
        }
    }

    public static void Tall(KitRecipe r, Grown g, int kind) => Conifer(r, g, kind);

    public static void Bent(KitRecipe r, Grown g, int kind) => Gnarled(r, g, kind);

    public static void Fronds(KitRecipe r, Grown g, int kind) => Ferns(r, g, kind);
}
