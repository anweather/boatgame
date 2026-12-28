using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands on the hanging side's ledges, as building kit recipe pieces (PeakHangingWorks): the market's stalls and its workers, the beans, the children's green, the ropes at the hip, the goats, what stands beside each house and the lamps.
public sealed partial class PeakPieces
{
    void TheMarket(Action<string, Vector3, Action<Vector3>> put)
    {
        const float Y = PeakRock.MarketHigh + 0.05f;
        var stalls = new (float x, float z, int kind)[] { (86.8f, 82.4f, 0), (92.2f, 83.6f, 1), (101.4f, 82.8f, 2), (104f, 87.4f, 3), (91.6f, 88f, 4), (97.4f, 87.2f, 5), (96.6f, 82f, 6), (102.6f, 79.8f, 1), (106.6f, 90f, 0) };
        foreach (var (x, z, kind) in stalls)
            put("a market cloth", new Vector3(x, Y, z), at => Stall(at, kind));
        put("the market's cloths", new Vector3(94f, Y, 84f), _ =>
        {
            Vector3 P(float x, float z, float up) => new(x, Y + up, z);
            foreach (var (x, z, high) in new[] { (84.6f, 80.2f, 3.4f), (90.4f, 80.4f, 3.7f), (84.8f, 85f, 3.2f), (90.2f, 85.6f, 3.4f), (99.6f, 80.4f, 3.7f), (105f, 80.2f, 3.3f), (99.4f, 85.4f, 3.4f), (105.4f, 85.2f, 3.2f) }) PeakParts.Pole(g, P(x, z, -0.3f), P(x, z, high + 0.2f), 0.075f, PeakParts.Cane, 7);
            PeakParts.Awning(g, P(84.6f, 80.2f, 3.4f), P(90.4f, 80.4f, 3.7f), P(90.2f, 85.6f, 3.4f), P(84.8f, 85f, 3.2f), 0.32f, PeakParts.Cloth);
            PeakParts.Awning(g, P(99.6f, 80.4f, 3.7f), P(105f, 80.2f, 3.3f), P(105.4f, 85.2f, 3.2f), P(99.4f, 85.4f, 3.4f), 0.32f, PeakParts.Grey);
            for (int k = 0; k < 7; k++) PeakParts.Hanging(g, P(100f + 0.7f * k, 85.3f, 3.25f), P(100.55f + 0.7f * k, 85.3f, 3.22f), 0.9f + 0.4f * U(k, 1, 9955), k == 2 ? PeakParts.Blue : k % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, k);
        });
        MarketWorkers(put);
    }

    void MarketWorkers(Action<string, Vector3, Action<Vector3>> put)
    {
        const float Y = PeakRock.MarketHigh + 0.05f;
        put("the dyer's cloths", new Vector3(108f, Y, 91.4f), _ =>
        {
            foreach (float x in new[] { 104.6f, 108.2f, 111.8f }) PeakParts.Pole(g, new Vector3(x, Y - 0.2f, 91.2f), new Vector3(x, Y + 4.3f, 91.2f), 0.07f, PeakParts.Cane, 7);
            PeakParts.Pole(g, new Vector3(104.3f, Y + 4.15f, 91.2f), new Vector3(112.1f, Y + 4.2f, 91.2f), 0.05f);
            for (int k = 0; k < 8; k++) PeakParts.Hanging(g, new Vector3(104.75f + 0.9f * k, Y + 4.1f, 91.2f), new Vector3(105.45f + 0.9f * k, Y + 4.1f, 91.2f), k % 3 == 1 ? 1.5f : 1.9f + 0.2f * U(k, 2, 9956), k % 3 == 1 ? PeakParts.Cloth : k == 6 ? PeakParts.Grey : PeakParts.Blue, k, 0.12f);
        });
        put("the rope maker's coils", new Vector3(102.9f, Y, 93.4f), at =>
        {
            for (int n = 1; n < 3; n++)
                for (int m = 0; m < 5; m++) g.Tube(Enumerable.Range(0, 13).Select(q => at + new Vector3(0.85f * (n - 1.5f) + 0.33f * Mathf.Cos(0.5236f * q), 0.06f + 0.1f * m, 1f + 0.33f * Mathf.Sin(0.5236f * q))).ToArray(), _ => 0.052f, 5, (_, _) => n == 2 ? PeakParts.Mat : PeakParts.Rope, null, false);
        });
        put("a rack of drying food", new Vector3(89f, Y, 79.6f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Pole(g, at + new Vector3(s * 1.5f, -0.1f, 0f), at + new Vector3(s * 1.5f, 1.8f, 0f), 0.05f);
            foreach (float y in new[] { 1.1f, 1.7f })
            {
                PeakParts.Pole(g, at + new Vector3(-1.6f, y, 0f), at + new Vector3(1.6f, y, 0f), 0.03f);
                for (int k = 0; k < 13; k++) g.Tube(new[] { at + new Vector3(-1.35f + 0.22f * k, y, 0.02f), at + new Vector3(-1.35f + 0.22f * k, y - 0.2f, 0.03f), at + new Vector3(-1.35f + 0.22f * k, y - 0.36f, 0.02f) }, t => 0.04f * (1.15f - t), 5, (_, _) => k % 4 == 0 ? PeakParts.Dark : k % 2 == 0 ? PeakParts.OldMat : PeakParts.Mat);
            }
        });
        put("the well of the market", new Vector3(98.25f, Y, 93.55f), at =>
        {
            Tub(at, 0.5f);
            for (int k = 0; k < 2; k++) PeakParts.Basket(g, at + new Vector3(-0.85f, 0f, 0.25f - 0.5f * k), 0.36f, k);
        });
    }

    void Stall(Vector3 at, int kind)
    {
        r.near.Add(new KitSolid(SolidShape.Box, kind % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, -1, at + Vector3.up * 0.012f, new Vector3(2.7f, 0.02f, 1.9f), Quaternion.Euler(0f, 14f * (U(kind, 1, 9951) - 0.5f), 0f), 0));
        foreach (float s in new[] { -1f, 1f })
            foreach (float t in new[] { -1f, 1f }) PeakParts.Rock(g, at + new Vector3(s * 1.25f, 0.08f, t * 0.85f), 0.12f, (int)(s * 3f + t + kind));
        for (int k = 0; k < 9; k++)
        {
            var p = at + new Vector3(-0.95f + 0.95f * (k % 3) + 0.42f * (U(kind, k, 9952) - 0.5f), 0.02f, -0.55f + 0.55f * (k / 3) + 0.3f * (U(kind, k, 9957) - 0.5f));
            if (U(kind, k, 9958) < 0.16f) continue;
            Ware(p, kind, k);
        }
    }

    void Ware(Vector3 p, int kind, int k)
    {
        if (kind == 0) PeakParts.Basket(g, p, 0.34f + 0.1f * U(kind, k, 9953), k, k % 2 == 0 ? PeakParts.Bare : PeakParts.Young);
        else if (kind == 1) for (int m = 0; m < 3; m++) r.near.Add(new KitSolid(SolidShape.Box, (k + m) % 5 == 0 ? PeakParts.Blue : m % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, -1, p + Vector3.up * (0.05f + 0.09f * m), new Vector3(0.5f, 0.085f, 0.36f), Quaternion.Euler(0f, 9f * m, 0f), 0));
        else if (kind == 2) g.Tube(new[] { 0f, 0.12f, 0.26f, 0.34f }.Select(y => p + Vector3.up * y).ToArray(), t => 0.09f + 0.06f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => k % 3 == 0 ? PeakParts.Soot : PeakParts.Bare);
        else if (kind == 3) for (int m = 0; m < 3; m++) g.Tube(Enumerable.Range(0, 11).Select(q => p + new Vector3(0.2f * Mathf.Cos(0.628f * q), 0.03f + 0.05f * m, 0.2f * Mathf.Sin(0.628f * q))).ToArray(), _ => 0.027f, 5, (_, _) => k % 2 == 0 ? PeakParts.Rope : PeakParts.Mat, null, false);
        else if (kind == 4) PeakParts.Rock(g, p + Vector3.up * 0.08f, 0.13f + 0.05f * U(kind, k, 9954), k, k % 2 == 0 ? PeakParts.Cloth : PeakParts.Mat);
        else PeakParts.Pole(g, p, p + new Vector3(0.05f, 0.02f, 0.6f), 0.035f, k % 2 == 0 ? PeakParts.Young : PeakParts.Cane);
    }

    void Goat(Vector3 at, float turn, int seed) => Goat(g, at, turn, seed);

    public static void Goat(Grown g, Vector3 at, float turn, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => at + by * new Vector3(x, y, z);
        string coat = U(seed, 1, 9961) switch { < 0.4f => PeakParts.Cloth, < 0.7f => PeakParts.Grey, _ => PeakParts.Dark };
        bool eats = U(seed, 2, 9961) < 0.5f;
        g.Tube(new[] { P(0f, 0.52f, -0.4f), P(0f, 0.57f, -0.3f), P(0f, 0.55f, 0f), P(0f, 0.6f, 0.28f), P(0f, 0.62f, 0.38f) }, t => 0.06f + 0.14f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + 0.8f * t)), 8, (_, _) => coat);
        var head = eats ? P(0f, 0.3f, 0.72f) : P(0f, 0.95f, 0.6f);
        g.Tube(new[] { P(0f, 0.62f, 0.3f), Vector3.Lerp(P(0f, 0.65f, 0.36f), head, 0.6f), head }, t => 0.1f - 0.03f * t, 7, (_, _) => coat);
        var nose = head + by * new Vector3(0f, eats ? -0.12f : -0.07f, 0.17f);
        g.Tube(new[] { head - (nose - head) * 0.35f, head, nose }, t => 0.075f - 0.03f * t, 7, (_, _) => coat);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { head + by * new Vector3(s * 0.04f, 0.05f, -0.02f), head + by * new Vector3(s * 0.08f, 0.17f, -0.1f), head + by * new Vector3(s * 0.14f, 0.2f, -0.23f) }, t => 0.022f * (1.1f - t), 5, (_, _) => PeakParts.Soot);
            g.Tube(new[] { head + by * new Vector3(s * 0.05f, 0.03f, -0.03f), head + by * new Vector3(s * 0.15f, -0.01f, -0.05f) }, t => 0.028f * (1.1f - 0.6f * t), 4, (_, _) => coat);
            foreach (float z in new[] { -0.28f, 0.25f }) g.Tube(new[] { P(s * 0.1f, 0.5f, z), P(s * 0.11f, 0.26f, z - 0.03f), P(s * 0.1f, 0f, z) }, t => 0.045f - 0.02f * t, 5, (_, j) => j > 1 ? PeakParts.Soot : coat);
        }
        g.Tube(new[] { P(0f, 0.6f, -0.4f), P(0f, 0.68f, -0.5f) }, t => 0.035f * (1.2f - t), 5, (_, _) => coat);
    }

    static Vector3 At(SettlementBuilding h, float x, float y, float z)
    {
        var (corner, turn) = MadePlace.Upright(h);
        return corner + turn * new Vector3(x, y, z);
    }

    void Beside(SettlementBuilding h, int i, Action<string, Vector3, Action<Vector3>> put)
    {
        bool ledge = !PeakHangingKit.Hangs(h) && !PeakHangingKit.Stands(h);
        put("by a door", At(h, h.wide * 0.8f, 0f, -0.4f), _ =>
        {
            float y = -0.08f;
            if (ledge && h.floor < 26f && h.floor > 5f && h.floor < 17f | h.floor > 20f)
                switch (i % 5)
                {
                    case 0: for (int k = 0; k < 3; k++) PeakParts.Basket(g, At(h, h.wide - 0.3f - 0.5f * k, y, -0.45f - 0.12f * (k % 2)), 0.42f - 0.05f * k, i + k, k == 1 ? PeakParts.Young : null); break;
                    case 1: for (int k = 0; k < 7; k++) PeakParts.Pole(g, At(h, h.wide - 0.95f, y + 0.09f + 0.13f * (k / 3), -0.32f - 0.14f * (k % 3)), At(h, h.wide + 0.25f, y + 0.09f + 0.13f * (k / 3), -0.32f - 0.14f * (k % 3)), 0.065f, k % 3 == 0 ? PeakParts.Cane : PeakParts.Timber); break;
                    case 2:
                        r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Stone, -1, At(h, h.wide - 0.75f, 0.16f, -0.4f), new Vector3(1.4f, 0.4f, 0.42f), Quaternion.Euler(0f, h.Turn, 0f), 0));
                        PeakParts.Rock(g, At(h, h.wide - 0.3f, 0.45f, -0.4f), 0.13f, i);
                        break;
                    case 3: for (int k = 0; k < 2; k++) g.Tube(new[] { 0f, 0.1f, 0.3f, 0.46f, 0.52f }.Select(u => At(h, h.wide - 0.35f - 0.5f * k, y + u * (1f - 0.25f * k), -0.42f)).ToArray(), t => t > 0.9f ? 0.1f : 0.12f + 0.09f * Mathf.Sin(Mathf.PI * t), 11, (_, j) => j > 3 ? PeakParts.Dark : PeakParts.Deep); break;
                    default: for (int k = 0; k < 2; k++) g.Tube(Enumerable.Range(0, 11).Select(q => At(h, h.wide - 0.5f + 0.27f * Mathf.Cos(0.628f * q), y + 0.05f + 0.07f * k, -0.5f + 0.27f * Mathf.Sin(0.628f * q))).ToArray(), _ => 0.035f, 5, (_, _) => PeakParts.Rope, null, false); break;
                }
            if (!ledge) for (int k = 0; k < 3; k++) PeakParts.Hanging(g, At(h, h.wide * 0.2f + 0.62f * k, h.eaves - 1.2f - 0.02f * k, h.deep + 0.42f), At(h, h.wide * 0.2f + 0.5f + 0.62f * k, h.eaves - 1.2f - 0.02f * k, h.deep + 0.42f), 0.75f + 0.3f * U(i, k, 9971), k == i % 4 ? PeakParts.Blue : k % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, i + k);
            if (!ledge) PeakParts.Line(g, At(h, 0.1f, h.eaves - 1.15f, h.deep + 0.42f), At(h, h.wide - 0.1f, h.eaves - 1.15f, h.deep + 0.42f), 0.04f, 0.014f);
        });
        if (h.kit == PeakHangingKit.LedgeHouse && h.floor > 20f && h.floor < 26f && i % 2 == 0 || h.kit == PeakHangingKit.LiftHouse)
            put("a goat on a roof", At(h, h.wide * 0.45f, h.eaves + 0.5f, 2f), _ =>
            {
                float Up(float z) => h.eaves + 0.02f + (z + 0.55f) / (h.deep + 0.7f) * 1.08f;
                for (int k = 0; k < 2; k++)
                {
                    float z = 1.3f + 1.5f * k, x = h.wide * (0.3f + 0.4f * U(i, k, 9972));
                    Goat(At(h, x, Up(z) + 0.02f, z), 360f * U(i, k, 9973), i * 3 + k);
                }
            });
    }

    void Ledges(Action<string, Vector3, Action<Vector3>> put)
    {
        const float High = PeakRock.HomesHigh;
        put("the reader's bench", PeakHanging.ReadersBench, at =>
        {
            var turn = Quaternion.Euler(0f, 67f, 0f);
            r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, at + Vector3.up * 0.43f, new Vector3(2.1f, 0.07f, 0.44f), turn, 0));
            foreach (float x in new[] { -0.75f, 0.75f }) {
                r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Stone, -1, at + turn * new Vector3(x, 0.08f, 0.01f), new Vector3(0.44f, 0.26f, 0.42f), turn * Quaternion.Euler(0f, 5f * x, 0f), 0));
                r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Rubble, -1, at + turn * new Vector3(x * 1.03f, 0.3f, -0.01f), new Vector3(0.36f, 0.19f, 0.37f), turn * Quaternion.Euler(0f, -9f * x, 0f), 0));
            }
        });
        put("bean baskets", new Vector3(86.4f, High, 90.9f), _ =>
        {
            for (int k = 0; k < 9; k++) Beans(k);
        });
        put("the children's green", new Vector3(110.6f, High, 96f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, at + new Vector3(s * 1.7f, -0.3f, 1.4f), at + new Vector3(s * 1.3f, 2.7f, 1.4f), 0.15f, 0.15f);
            PeakParts.Beam(r, at + new Vector3(-1.6f, 2.65f, 1.4f), at + new Vector3(1.6f, 2.65f, 1.4f), 0.14f, 0.14f);
            foreach (float s in new[] { -0.24f, 0.24f }) PeakParts.Line(g, at + new Vector3(s, 2.6f, 1.4f), at + new Vector3(s, 0.52f, 1.4f), 0f);
            r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, at + new Vector3(0f, 0.5f, 1.4f), new Vector3(0.62f, 0.05f, 0.26f), Quaternion.identity, 0));
            for (int k = 0; k < 5; k++) PeakParts.Rock(g, at + new Vector3(-2.2f + 0.75f * k, 0.1f, -0.6f + 0.3f * (k % 2)), 0.28f, k);
            PeakParts.Beam(r, at + new Vector3(2.7f, -0.3f, -1.4f), at + new Vector3(2.7f, 1.3f, -1.4f), 0.16f, 0.16f);
            PeakParts.Line(g, at + new Vector3(2.7f, 1f, -1.4f), at + new Vector3(0.9f, 0.55f, -1.2f), 0.18f, 0.02f, 6, PeakParts.Blue);
            Goat(at + new Vector3(2f, 0f, 1.6f), 210f, 91);
            Goat(at + new Vector3(-2.4f, 0f, 2.6f), 30f, 95);
        });
        AtWork(put);
        CameUp(put);
    }

    void Beans(int k)
    {
        const float High = PeakRock.HomesHigh;
        var p = new Vector3(74.6f + 2.3f * k + 0.9f * (U(k, 4, 9981) - 0.5f), High, 91.1f + 0.35f * U(k, 1, 9981));
        PeakParts.Basket(g, p, 0.48f + 0.24f * U(k, 3, 9981), k, PeakParts.Dark);
        for (int m = 0; m < 3; m++) Bean(p, k, m);
    }

    void Bean(Vector3 p, int k, int m)
    {
        var top = p + new Vector3(0.16f * (m - 1), 1.35f + 0.3f * U(k, m, 9982), 0.05f);
        PeakParts.Pole(g, p + new Vector3(0.14f * (m - 1), 0.4f, 0f), top, 0.014f, PeakParts.Cane, 4);
        for (int q = 0; q < 22; q++)
        {
            float a = 2.4f * q + k + m, s = 0.045f + 0.045f * U(k * 5 + m, q, 9983);
            Vector3 from = Vector3.Lerp(p + Vector3.up * 0.5f, top, q / 21.6f), out_ = new(Mathf.Cos(a), 0.25f, Mathf.Sin(a)), side = new(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            string look = q % 3 == 0 ? PeakParts.Young : CityLooks.Moss;
            g.Facet(from, from + out_ * s + side * s * 0.7f, from + out_ * s * 2.1f - Vector3.up * s * 0.5f, look);
            g.Facet(from, from + out_ * s * 2.1f - Vector3.up * s * 0.5f, from + out_ * s - side * s * 0.7f, look);
        }
    }

    void AtWork(Action<string, Vector3, Action<Vector3>> put)
    {
        put("the net mender's frame", new Vector3(62.8f, PeakRock.HollowHigh, 100.4f), at =>
        {
            foreach (float s in new[] { -1f, 1f }) PeakParts.Pole(g, at + new Vector3(s * 1.4f, 0f, 0f), at + new Vector3(s * 1.4f, 2f, 0.1f), 0.06f);
            PeakParts.Pole(g, at + new Vector3(-1.6f, 1.95f, 0.1f), at + new Vector3(1.6f, 1.95f, 0.1f), 0.05f);
            for (int k = 0; k <= 9; k++) PeakParts.Line(g, at + new Vector3(-1.35f + 0.3f * k, 1.95f, 0.1f), at + new Vector3(-1.35f + 0.3f * k, 0.3f, 0.05f), 0f, 0.007f, 1, PeakParts.Grey);
            for (int k = 0; k < 7; k++) PeakParts.Line(g, at + new Vector3(-1.4f, 0.4f + 0.24f * k, 0.07f), at + new Vector3(1.4f, 0.4f + 0.24f * k, 0.07f), 0f, 0.007f, 1, PeakParts.Grey);
            PeakParts.Basket(g, at + new Vector3(1.9f, 0f, -0.3f), 0.5f, 4, PeakParts.Grey);
        });
        put("a carried kite", new Vector3(97.4f, 17f, 62.6f), at =>
        {
            PeakParts.Pole(g, at + new Vector3(-0.9f, 0.05f, 0.5f), at + new Vector3(0.5f, 1.7f, -0.4f), 0.022f, PeakParts.Cane, 5);
            PeakParts.Pole(g, at + new Vector3(-1f, 1.2f, -0.2f), at + new Vector3(0.9f, 0.7f, 0.4f), 0.02f, PeakParts.Cane, 5);
            foreach (var (a, b, c) in new[] { (new Vector3(-0.9f, 0.05f, 0.5f), new Vector3(-1f, 1.2f, -0.2f), new Vector3(0.5f, 1.7f, -0.4f)), (new Vector3(-0.9f, 0.05f, 0.5f), new Vector3(0.5f, 1.7f, -0.4f), new Vector3(0.9f, 0.7f, 0.4f)) })
            {
                g.Facet(at + a, at + b, at + c, PeakParts.Blue);
                g.Facet(at + a, at + c, at + b, PeakParts.Blue);
            }
        });
    }

    void CameUp(Action<string, Vector3, Action<Vector3>> put)
    {
        foreach (var (x, y, z, n) in new[] { (152.4f, 4.05f, 89f, 0), (162.6f, 4.05f, 87f, 1), (166.4f, 4f, 94.4f, 2), (84.6f, 12.05f, 87.6f, 3), (105.4f, 12.05f, 90.2f, 4), (77.6f, 14f, 102.4f, 5), (131.6f, 24f, 96.2f, 6), (161.8f, 4.05f, 89.4f, 7) })
            put("what came up", new Vector3(x, y, z), at =>
            {
                for (int k = 0; k < 4; k++)
                {
                    var p = at + new Vector3(0.62f * (k % 2), 0f, 0.55f * (k / 2));
                    if ((k + n) % 3 == 0) r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, p + Vector3.up * 0.24f, new Vector3(0.56f, 0.48f, 0.46f), Quaternion.Euler(0f, 20f * U(n, k, 9991), 0f), 0));
                    else if ((k + n) % 3 == 1) SmallThings.Sack(g, p, 0.44f, 0.44f, 0.6f, PeakParts.Grey, PeakParts.Rope, 0f, n + k, Vector3.up);
                    else PeakParts.Basket(g, p, 0.5f, n + k);
                }
            });
    }

    void Rails(Action<string, Vector3, Action<Vector3>> put)
    {
        var lines = new[]
        {
            new[] { new Vector3(74.8f, 24f, 90.4f), new Vector3(80f, 24f, 90.2f), new Vector3(86f, 24f, 90.2f), new Vector3(94f, 24f, 90.4f) }, new[] { new Vector3(112.2f, 24f, 90.6f), new Vector3(114f, 24.04f, 91.8f), new Vector3(118f, 24.04f, 91.8f), new Vector3(122.6f, 24.04f, 91.8f) },
            new[] { new Vector3(56.8f, 7f, 90.95f), new Vector3(56.2f, 7f, 92.2f), new Vector3(56.8f, 7f, 93f) }, new[] { new Vector3(44f, 14f, 94.2f), new Vector3(43.7f, 14f, 95.2f), new Vector3(44f, 14f, 96.2f) },
            new[] { new Vector3(141.4f, 4.04f, 90.9f), new Vector3(136.4f, 7.4f, 90.9f) }, new[] { new Vector3(130.6f, 7.4f, 90.9f), new Vector3(123.4f, 12f, 91.1f), new Vector3(119.75f, 12f, 91.2f) }, new[] { new Vector3(116.25f, 12f, 91.2f), new Vector3(112.8f, 12f, 91.1f) },
            new[] { new Vector3(88.4f, 12f, 87.4f), new Vector3(80.4f, 18f, 87.6f), new Vector3(72.4f, 24f, 87.6f) }, new[] { new Vector3(132.4f, 24f, 92.2f), new Vector3(143.4f, 17f, 93f) }, new[] { new Vector3(170.6f, 17f, 93f), new Vector3(180.4f, 10.6f, 92.7f) }, new[] { new Vector3(180.4f, 10.6f, 90f), new Vector3(170.4f, 4f, 90f) },
            new[] { new Vector3(83.3f, 12f, 89.3f), new Vector3(76.2f, 7f, 90.6f) }, new[] { new Vector3(90f, 12f, 78.6f), new Vector3(96.4f, 12f, 78.6f) },
        };
        foreach (var line in lines)
            put("a rope at the hip", line[0], _ =>
            {
                foreach (var p in line) PeakParts.Pole(g, p - Vector3.up * 0.4f, p + Vector3.up * 1.05f, 0.05f, PeakParts.Timber);
                for (int i = 1; i < line.Length; i++) PeakParts.Line(g, line[i - 1] + Vector3.up * 0.98f, line[i] + Vector3.up * 0.98f, 0.09f, 0.028f);
            });
    }

    void Lamps(Action<string, Vector3, Action<Vector3>> put)
    {
        foreach (var (x, y, z) in new[] { (146.8f, 4f, 95.2f), (136.4f, 7.4f, 94.4f), (124f, 12f, 94.8f), (115.4f, 12f, 95.4f), (82.8f, 12f, 94.7f), (106f, 12f, 91f), (98.8f, 12f, 79f), (80.8f, 14f, 97.6f), (58.2f, 14f, 101f), (74f, 24f, 95.4f), (93.4f, 24f, 90.6f), (106.8f, 24f, 95.2f), (123.4f, 24f, 95.4f), (132.4f, 24f, 95f), (171f, 17f, 95.2f), (180.8f, 10.6f, 94.8f), (76.2f, 7f, 93f), (57f, 7f, 93.2f), (40.6f, 20f, 109f), (116.2f, 18f, 113.2f) })
            put("a lamp", new Vector3(x, y, z), at =>
            {
                PeakParts.Pole(g, at - Vector3.up * 0.3f, at + Vector3.up * 2.6f, 0.055f, PeakParts.Timber);
                PeakParts.Pole(g, at + Vector3.up * 2.5f, at + new Vector3(0f, 2.55f, -0.5f), 0.03f);
                PeakParts.Lamp(r, g, at + new Vector3(0f, 2.1f, -0.46f), 1.15f);
            });
        foreach (var (x, y, z) in new[] { (47.95f, 19.55f, 105.5f), (48.75f, 21.75f, 111.7f), (55.4f, 16.1f, 105.25f) }) put("a lamp in the rock", new Vector3(x, y, z), at => PeakParts.Lamp(r, g, at, 0.9f));
    }
}
