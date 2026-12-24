using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands on the crown of the peak to be looked at from afar, a part of PeakWorks: the bowl that holds the water, the signal mast, the kite deck with its reels and what flies from it, and the ferry chair with its gallows.
public static partial class PeakWorks
{
    static void Bowl(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var (r, g) = New("the bowl's rim", 870);
        var o = p.basin;
        const int n = 132;
        for (int k = 0; k < n; k++)
        {
            float a = 360f * (k + 0.5f) / n, t = U(870, k, 9631);
            CrownParts.Block(r, t < 0.3f ? CrownParts.Stone : CrownParts.Pale, CrownParts.Round(Vector3.zero, a, p.basinRound + 0.42f, -0.17f), new Vector3(2f * Mathf.PI * (p.basinRound + 0.8f) / n - 0.015f, 0.42f, 0.95f + 0.12f * t), Quaternion.Euler(0f, a, 0f));
        }
        var (w, h) = New("the bowl's water", 871);
        h.Sheet(96, 1, (i, j) => CrownParts.Round(Vector3.zero, 3.75f * i, (p.basinRound - 0.02f) * (1f - j), 0f), (_, _) => CrownParts.Water, true, true);
        foreach (float a in new[] { 42f, 96f, 140f })
        {
            var q = Quaternion.Euler(0f, a, 0f);
            CrownParts.Block(r, CrownParts.Board, CrownParts.Round(Vector3.zero, a, p.basinRound - 0.6f, 0.1f), new Vector3(1.3f, 0.07f, 2.6f), q);
            foreach (float s in new[] { -0.5f, 0.5f }) CrownParts.Pole(g, CrownParts.Round(Vector3.zero, a, p.basinRound - 1.7f, 0.08f) + q * new Vector3(s, 0f, 0f), CrownParts.Round(Vector3.zero, a, p.basinRound - 1.7f, -1.2f) + q * new Vector3(s, 0f, 0f), 0.06f);
            for (int k = 0; k < 2; k++) CrownParts.Jar(g, CrownParts.Round(Vector3.zero, a + 2.4f, p.basinRound + 0.2f + 0.45f * k, 0.03f), 0.5f - 0.1f * k, 870 + k + (int)a);
        }
        var spout = CrownParts.Round(Vector3.zero, 122f, p.basinRound - 0.1f, -0.02f);
        CrownParts.Gutter(g, spout, CrownParts.Round(Vector3.zero, 122f, p.basinRound + 4.4f, -0.12f), 0.13f);
        all.Add((r, o));
        w.soft = true;
        all.Add((w, o));
    }

    static void Mast(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var at = new Vector2(243.6f, 401.6f);
        var o = new Vector3(at.x, PeakCrown.TopAt(p, at), at.y);
        var (r, g) = New("the signal mast", 880);
        const float high = 15f;
        CrownParts.Pole(g, Vector3.down * 0.6f, Vector3.up * high, 0.2f, CrownParts.Timber, 10);
        for (int k = 0; k < 8; k++) CrownParts.Boulder(g, CrownParts.Round(Vector3.zero, 45f * k, 0.55f, 0.1f), 0.32f, 880 + k);
        foreach (float a in new[] { 40f, 130f, 175f, 290f })
        {
            var foot = CrownParts.Round(Vector3.zero, a, a > 200f ? 4f : 5.5f, 0f);
            foot.y = Mathf.Max(-4f, PeakCrown.TopAt(p, new Vector2(o.x + foot.x, o.z + foot.z)) - o.y);
            CrownParts.Line(g, Vector3.up * high * 0.9f, foot, 0.1f, 0.022f, 4);
        }
        float[] ups = { 13.6f, 10.2f, 6.9f };
        for (int k = 0; k < ups.Length; k++)
        {
            var q = Quaternion.Euler(0f, 72f, 0f);
            float half = 1.5f + 0.35f * k;
            CrownParts.Pole(g, Vector3.up * ups[k] - q * Vector3.right * half, Vector3.up * ups[k] + q * Vector3.right * half, 0.055f);
            CrownParts.Lashed(g, Vector3.up * ups[k], 0.24f);
            string name = $"{Stirs}signal {k}";
            var (c, h) = New(name, 881 + k);
            Vector3 a = Vector3.up * (ups[k] - 0.06f) - q * Vector3.right * (half - 0.1f) + q * Vector3.forward * 0.12f, b = Vector3.up * (ups[k] - 0.06f) + q * Vector3.right * (half - 0.1f) + q * Vector3.forward * 0.12f;
            CrownParts.Hung(h, a, b, 2.5f, k == 1 ? CrownParts.Blue : CrownParts.Cloth, k, 0.05f, CrownParts.Rope);
            c.soft = true;
            all.Add((c, o));
            Moves(name, "cloth", o + a, o + b, 0.55f, 2.5f);
        }
        CrownParts.Line(g, Vector3.up * 13.6f + Vector3.right * 0.24f, new Vector3(0.5f, 1.1f, 0.2f), 0f, 0.016f, 2);
        CrownParts.Line(g, Vector3.up * 10.2f + Vector3.right * 0.26f, new Vector3(0.4f, 1f, 0.35f), 0f, 0.016f, 2);
        all.Add((r, o));
    }

    static void Reel(Grown g, Vector3 side, Vector3 out_, Vector3 at, float big)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            CrownParts.Pole(g, at + side * (s * big) - out_ * big * 0.8f, at + side * (s * big) + Vector3.up * big * 1.5f, 0.055f);
            CrownParts.Pole(g, at + side * (s * big) + out_ * big * 0.8f, at + side * (s * big) + Vector3.up * big * 1.5f, 0.055f);
            CrownParts.Pole(g, at + side * (s * (big + 0.12f)) + Vector3.up * big * 1.4f, at + side * (s * (big + 0.12f)) + Vector3.up * big * 1.4f + out_ * big * 0.6f, 0.035f);
        }
        g.Tube(new[] { at + side * (-big * 0.92f) + Vector3.up * big * 1.4f, at + side * (big * 0.92f) + Vector3.up * big * 1.4f }, _ => big * 0.42f, 12, (_, _) => CrownParts.Rope);
        foreach (float s in new[] { -0.94f, 0.94f }) g.Tube(new[] { at + side * (s * big - 0.03f) + Vector3.up * big * 1.4f, at + side * (s * big + 0.03f) + Vector3.up * big * 1.4f }, _ => big * 0.66f, 14, (i, _) => i % 4 == 0 ? CrownParts.OldBoard : CrownParts.Board);
    }

    static void Flown(List<(KitRecipe, Vector3)> all, string name, Vector3 from, Vector3 way, float line, float size, int seed, string cloth, float much)
    {
        var to = from + way.normalized * line;
        var turn = Quaternion.LookRotation(way.normalized, Vector3.up) * Quaternion.Euler(-22f, 0f, 0f);
        string full = Stirs + name;
        var (k, h) = New(full, seed);
        var c = to;
        if (size > 4f) Great(h, Vector3.zero, turn, size);
        else PeakHome.Kite(h, Vector3.zero, turn, size, seed, cloth);
        k.soft = true;
        all.Add((k, c));
        Moves(full, "kite", from, to, much, line);
        int parts = Mathf.CeilToInt(line / 40f);
        for (int s = 0; s < parts; s++)
        {
            string piece = $"{full}'s line {s}";
            var (l, m) = New(piece, seed);
            Vector3 On(float u) => Vector3.Lerp(from, to, u) - Vector3.up * (line * 0.05f * 4f * u * (1f - u));
            var f = On(s / (float)parts);
            m.Tube(Enumerable.Range(0, 9).Select(j => On((s + j / 8f) / parts) - f).ToArray(), _ => size > 4f ? 0.022f : 0.011f, 4, (_, _) => CrownParts.Rope, null, false);
            l.soft = true;
            all.Add((l, f));
            Moves(piece, "kite", from, to, much, line);
        }
    }

    static void KiteDeck(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var (r, g) = New("the kite deck", 900);
        Vector3 o = new(p.deckAt.x, p.deckLevel, p.deckAt.y), out_ = new(p.deckWay.x, 0f, p.deckWay.y), side = new(out_.z, 0f, -out_.x);
        float W = p.deckWide, D = p.deckOut;
        var q = Quaternion.LookRotation(out_, Vector3.up);
        int planks = Mathf.RoundToInt(W / 0.29f);
        for (int k = 0; k < planks; k++)
        {
            float x = (-0.5f + (k + 0.5f) / planks) * W, t = U(900, k, 9641), end = D + 0.35f * (t - 0.5f);
            CrownParts.Block(r, t < 0.24f ? CrownParts.OldBoard : t > 0.96f ? CrownParts.Pale : CrownParts.Board, side * x + out_ * (end * 0.5f - 0.6f) - Vector3.up * 0.03f, new Vector3(0.24f, 0.06f, end + 1.2f), q);
        }
        foreach (float z in new[] { 0.4f, D * 0.4f, D * 0.72f, D - 0.5f }) CrownParts.Pole(g, side * (-W * 0.53f) + out_ * z - Vector3.up * 0.2f, side * (W * 0.53f) + out_ * z - Vector3.up * 0.2f, 0.14f);
        for (int k = 0; k < 5; k++)
        {
            float x = (-0.5f + k / 4f) * W * 0.94f;
            var root = side * (x * 0.62f);
            CrownParts.Pole(g, side * x + out_ * (D - 0.6f) - Vector3.up * 0.3f, root - out_ * 1.6f - Vector3.up * (9.5f + 1.3f * (k % 2)), 0.17f, CrownParts.Timber, 9);
            CrownParts.Pole(g, side * x + out_ * (D * 0.5f) - Vector3.up * 0.3f, root - out_ * 1.2f - Vector3.up * 5.6f, 0.13f);
            CrownParts.Pole(g, side * x - out_ * 1.8f - Vector3.up * 0.38f, side * x + out_ * D - Vector3.up * 0.36f, 0.12f);
            CrownParts.Lashed(g, side * x + out_ * (D - 0.62f) - Vector3.up * 0.35f, 0.24f, out_);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 5; k++)
            {
                var post = side * (s * W * 0.5f) + out_ * (0.3f + 1.9f * k);
                CrownParts.Pole(g, post - Vector3.up * 0.3f, post + Vector3.up * 1.05f, 0.05f);
                if (k > 0) foreach (float y in new[] { 0.55f, 1f }) CrownParts.Line(g, post + Vector3.up * y, post + Vector3.up * y - out_ * 1.9f, 0.05f, 0.022f, 3);
            }
            r.Rail(side * (s * W * 0.5f), side * (s * W * 0.5f) + out_ * 7.9f);
        }
        Reel(g, side, out_, out_ * 6.6f, 0.62f);
        Reel(g, side, out_, out_ * 4.4f + side * 3.4f, 0.42f);
        Reel(g, side, out_, out_ * 4.2f - side * 3.5f, 0.42f);
        PeakHome.Kite(g, out_ * 2f - side * 3.9f + Vector3.up * 0.8f, q * Quaternion.Euler(-14f, 80f, 0f), 1.7f, 5);
        CrownParts.Basket(g, out_ * 1.4f + side * 4.4f, 0.32f, 0.4f, 2, CrownParts.Cloth);
        CrownParts.Basket(g, out_ * 2.2f + side * 4.5f, 0.26f, 0.34f, 3, CrownParts.Brown);
        CrownParts.Lamp(r, g, side * (W * 0.5f) + out_ * 0.3f + Vector3.up * 1.4f, 0.26f, 0f);
        CrownParts.Lamp(r, g, side * (-W * 0.5f) + out_ * 0.3f + Vector3.up * 1.4f, 0.26f, 0f);
        all.Add((r, o));

        var wind = new Vector3(0.93f, 0f, -0.36f);
        Flown(all, "the great kite", o + out_ * 6.6f + Vector3.up * 0.9f, wind + Vector3.up * 0.72f, 62f, 9f, 931, null, 3.4f);
        Flown(all, "the blue kite", o + out_ * 4.4f + side * 3.4f + Vector3.up * 0.7f, wind + Vector3.up * 1.05f + side * 0.35f, 46f, 2.6f, 933, CrownParts.Blue, 3f);
        Flown(all, "the white kite", o + out_ * 4.2f - side * 3.5f + Vector3.up * 0.7f, wind + Vector3.up * 0.85f - side * 0.4f, 54f, 2.4f, 934, CrownParts.Cloth, 3.2f);
        var saddle = p.Of(PeakCrown.Saddle).at;
        Flown(all, "the children's kite", new Vector3(saddle.x + 4f, 58.2f, saddle.y + 3f), wind + Vector3.up * 0.9f, 17f, 1.1f, 936, CrownParts.Cloth, 1.4f);
        FarLine(all, p);
    }

    static void FarLine(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        Vector3 a0 = p.kiteFrom, a1 = p.kiteTo;
        for (int s = 0; s < 3; s++)
        {
            string piece = $"{Stirs}the far line {s}";
            var (l, m) = New(piece, 940 + s);
            Vector3 On(float u) => Vector3.Lerp(a0, a1, u) - Vector3.up * (3.2f * 4f * u * (1f - u));
            var f = On(s / 3f);
            m.Tube(Enumerable.Range(0, 9).Select(j => On((s + j / 8f) / 3f) - f).ToArray(), _ => 0.02f, 4, (_, _) => CrownParts.Rope, null, false);
            for (int k = 0; k < 6; k++)
            {
                var at = On((s + (k + 0.5f) / 6f) / 3f) - f;
                CrownParts.Hung(m, at, at + (a1 - a0).normalized * 0.5f, 0.9f, k % 3 == 0 ? CrownParts.Blue : CrownParts.Cloth, k + s, 0.1f);
            }
            l.soft = true;
            all.Add((l, f));
            Moves(piece, "span", a0, a1, 0.5f, 3.2f);
        }
    }

    static void Great(Grown g, Vector3 at, Quaternion turn, float size)
    {
        Vector3 P(float x, float y, float z = 0f) => at + turn * new Vector3(x, y, z) * size;
        foreach (bool under in new[] { false, true })
            g.Sheet(18, 10, (i, j) =>
            {
                float u = i / 18f * 2f - 1f, v = j / 10f, half = 0.52f - 0.12f * v * v, scoop = 0.1f * u * u + 0.02f * Mathf.Sin(u * 9f) * v;
                return P(u * half, 0.36f - 0.72f * v + 0.07f * (1f - u * u) * (v < 0.5f ? 1f : -1f) * Mathf.Abs(v - 0.5f) * 2f, -scoop);
            }, (i, j) => i is > 7 and < 10 ? CrownParts.Blue : j is 0 or 9 ? CrownParts.Wool : (i / 3 + j / 3) % 4 == 0 ? CrownParts.Wool : CrownParts.Cloth, false, under);
        foreach (float x in new[] { -0.4f, -0.2f, 0f, 0.2f, 0.4f }) CrownParts.Pole(g, P(x, 0.39f, -0.6f * x * x - 0.005f), P(x * 0.94f, -0.39f, -0.6f * x * x - 0.005f), 0.0045f * size, CrownParts.Cane, 5);
        foreach (float y in new[] { 0.3f, 0f, -0.32f })
        {
            CrownParts.Pole(g, P(-0.5f, y, -0.1f), P(0f, y, -0.004f), 0.005f * size, CrownParts.Cane, 5);
            CrownParts.Pole(g, P(0f, y, -0.004f), P(0.5f, y, -0.1f), 0.005f * size, CrownParts.Cane, 5);
        }
        foreach (float x in new[] { -0.36f, 0f, 0.36f })
            foreach (float y in new[] { 0.28f, -0.2f }) CrownParts.Line(g, P(x, y), P(0f, -0.04f, -0.42f), 0f, 0.0018f * size, 1);
        foreach (float x in new[] { -0.3f, 0.3f }) CrownParts.Hung(g, P(x - 0.03f, -0.37f), P(x + 0.03f, -0.37f), size * 0.55f, CrownParts.Blue, 4, 0.2f);
    }

    static void Chair(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        foreach (bool end in new[] { false, true })
        {
            var (r, g) = New("the ferry chair's gallows", 950);
            Vector3 at = end ? p.chairTo : p.chairFrom, other = end ? p.chairFrom : p.chairTo, out_ = new Vector3(other.x - at.x, 0f, other.z - at.z).normalized, side = new(out_.z, 0f, -out_.x);
            for (int k = 0; k < 11; k++) CrownParts.Block(r, k % 4 == 1 ? CrownParts.OldBoard : CrownParts.Board, side * (-1.5f + 0.3f * k) - out_ * 0.8f - Vector3.up * 0.04f, new Vector3(0.27f, 0.07f, 3.4f), Quaternion.LookRotation(out_, Vector3.up));
            foreach (float s in new[] { -1f, 1f })
            {
                CrownParts.Pole(g, side * (s * 1.75f) - out_ * 0.4f - Vector3.up * 0.5f, side * (s * 0.5f) + out_ * 0.2f + Vector3.up * 3.9f, 0.15f, CrownParts.Timber, 9);
                CrownParts.Pole(g, side * (s * 1.7f) - out_ * 3.2f - Vector3.up * 0.3f, side * (s * 0.45f) + out_ * 0.1f + Vector3.up * 3.7f, 0.11f);
                CrownParts.Pole(g, side * (s * 1.3f) + out_ * 0.8f - Vector3.up * 0.1f, side * (s * 0.9f) - out_ * 0.4f - Vector3.up * 3.4f, 0.12f);
            }
            CrownParts.Pole(g, -side * 1.1f + out_ * 0.18f + Vector3.up * 3.75f, side * 1.1f + out_ * 0.18f + Vector3.up * 3.75f, 0.13f);
            g.Tube(new[] { -side * 0.09f + out_ * 0.2f + Vector3.up * 3.5f, side * 0.09f + out_ * 0.2f + Vector3.up * 3.5f }, _ => 0.26f, 12, (i, _) => i % 3 == 0 ? CrownParts.Timber : CrownParts.Board);
            CrownParts.Boulder(g, -out_ * 2.6f + side * 2.3f - Vector3.up * 0.2f, 0.7f, 951);
            CrownParts.Line(g, out_ * 0.1f + side * 0.6f + Vector3.up * 3.7f, -out_ * 2.6f + side * 2.3f + Vector3.up * 0.3f, 0f, 0.035f, 2);
            CrownParts.Lamp(r, g, side * 1.05f + out_ * 0.18f + Vector3.up * 3.3f, 0.28f, 0.25f);
            all.Add((r, at));
        }
        string name = FerryChair;
        var (c, h) = New(name, 960);
        const float wide = ChairWide, deep = ChairDeep;
        for (int k = 0; k < 5; k++) c.Box(k == 2 ? CrownParts.OldBoard : CrownParts.Board, new Vector3(-wide * 0.5f + wide * k / 5f, -0.05f, -deep * 0.5f), new Vector3(-wide * 0.5f + wide * (k + 1f) / 5f - 0.02f, 0f, deep * 0.5f));
        c.Box(CrownParts.Board, new Vector3(-wide * 0.5f, 0.4f, deep * 0.12f), new Vector3(wide * 0.5f, 0.46f, deep * 0.5f));
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
            {
                CrownParts.Pole(h, new Vector3(x * wide * 0.5f, -0.05f, z * deep * 0.5f), new Vector3(x * wide * 0.5f, 0.95f, z * deep * 0.5f), 0.035f);
                CrownParts.Line(h, new Vector3(x * wide * 0.5f, 0.95f, z * deep * 0.5f), new Vector3(0f, 3.05f, 0f), 0f, 0.022f, 1);
                if (z > 0f) for (int k = 0; k < 3; k++) CrownParts.Pole(h, new Vector3(x * wide * 0.5f, 0.35f + 0.28f * k, -deep * 0.5f), new Vector3(x * wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), 0.024f, CrownParts.Cane);
            }
        for (int k = 0; k < 3; k++) CrownParts.Pole(h, new Vector3(-wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), new Vector3(wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), 0.024f, CrownParts.Cane);
        h.Tube(new[] { new Vector3(-0.05f, 3.2f, 0f), new Vector3(0.05f, 3.2f, 0f) }, _ => 0.2f, 12, (_, _) => CrownParts.OldBoard);
        CrownParts.Hung(h, new Vector3(-wide * 0.45f, 0.5f, deep * 0.5f - 0.03f), new Vector3(wide * 0.45f, 0.5f, deep * 0.5f - 0.03f), 0.42f, CrownParts.Blue, 3);
        c.soft = true;
        all.Add((c, p.chairFrom));
        Moves(name, "chair", p.chairFrom, p.chairTo, 1f, ChairSags);
    }
}
