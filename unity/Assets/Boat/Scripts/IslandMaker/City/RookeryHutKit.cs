using System;
using UnityEngine;
using static RookeryParts;

// The rookery landing's nest hut under its woven dome (RookeryLandingKit).
public static class RookeryHutKit
{
    static Vector3 Ringed(SettlementBuilding h, float a, float y, float proud)
    {
        float wide = h.wide * 0.5f - 0.25f - 0.09f * y + proud, deep = h.deep * 0.5f - 0.25f - 0.09f * y + proud;
        float c = Mathf.Cos(a), s = Mathf.Sin(a), reach = Mathf.Pow(Mathf.Pow(Mathf.Abs(c) / wide, 2.7f) + Mathf.Pow(Mathf.Abs(s) / deep, 2.7f), -1f / 2.7f);
        return new Vector3(h.wide * 0.5f + c * reach, y, h.deep * 0.5f + s * reach);
    }

    const float DoorHalf = 0.52f, HutWall = 0.45f, HutRound = Mathf.PI * 2f, HutFront = -Mathf.PI * 0.5f;

    static bool Holed(SettlementBuilding h, float a, float y)
    {
        var p = Ringed(h, a, y, 0f);
        return p.z < h.deep * 0.5f && Mathf.Abs(p.x - h.wide * 0.5f) < DoorHalf && y < RookeryLandingKit.DoorHigh - 0.05f;
    }

    internal static void Hut(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float eaves = h.eaves, low = -0.3f, face = Ringed(h, HutFront, 1f, 0f).z;
        for (int k = 0; k < 16; k++) low = Mathf.Min(low, ground(new Vector2(Ringed(h, HutRound * k / 16f, 0f, 0f).x, Ringed(h, HutRound * k / 16f, 0f, 0f).z)) - 0.2f);
        float window = HutFront + 0.95f;
        HutStones(r, h, low);
        Sheet(g, h, low, -0.1f, GrownShown.Whole, RookeryParts.Deep, false);
        Sheet(g, h, low, 0f, GrownShown.Plain, Black, false);
        g.within = true;
        Sheet(g, h, low, -HutWall, GrownShown.Always, RookeryParts.Deep, true);
        g.within = false;
        Dome(g, h, eaves, h.seed);
        r.Begin(KitPart.Post, Black);
        foreach (float s in new[] { -1f, 1f }) r.Box(Black, new Vector3(h.wide * 0.5f + s * 0.66f - 0.15f, -0.2f, face - 0.12f), new Vector3(h.wide * 0.5f + s * 0.66f + 0.15f, RookeryLandingKit.DoorHigh, face + HutWall));
        r.Box(Black, new Vector3(h.wide * 0.5f - 1f, RookeryLandingKit.DoorHigh, face - 0.3f), new Vector3(h.wide * 0.5f + 1f, RookeryLandingKit.DoorHigh + 0.24f, face + HutWall));
        r.Box(Black, new Vector3(h.wide * 0.5f - 0.65f, -0.35f, face - 0.4f), new Vector3(h.wide * 0.5f + 0.65f, RookeryLandingKit.FloorTop - 0.005f, face + HutWall));
        HutPanes(r, h, window);
        HutLedges(r, g, h);
        r.Within = true;
        r.Begin(KitPart.Floor, RookeryParts.Burrow);
        r.Box(RookeryParts.Burrow, new Vector3(0.8f, -0.2f, face + HutWall), new Vector3(h.wide - 0.8f, RookeryLandingKit.FloorTop, h.deep - 0.75f));
        r.Within = false;
        float plane = face + HutWall + 0.17f + TimberParts.LeafThick, start = plane + KitRecipe.Body + 0.62f, back = h.deep - 1.85f;
        r.Door(h.wide * 0.5f, 1f, RookeryLandingKit.DoorHigh, face, RookeryLandingKit.FloorTop);
        r.Threshold(new Vector3(h.wide * 0.5f - 0.44f, RookeryLandingKit.FloorTop, face), new Vector3(h.wide * 0.5f + 0.44f, RookeryLandingKit.FloorTop + 1.96f, start), face);
        r.Room(new Vector3(1.25f, RookeryLandingKit.FloorTop, start), new Vector3(h.wide - 1.25f, RookeryLandingKit.FloorTop + 1.96f, back));
        TimberParts.Hang(r, RookeryLandingKit.LeafOf(h), h.wide * 0.5f, plane, 0.98f, RookeryLandingKit.LeafHigh, RookeryLandingKit.FloorTop, face, 1, false);
        HutInside(r, g, h);
        var steps = new FrontForm { from = 0f, to = h.wide, rock = face, bow = 0f, seed = h.seed, high = 3f };
        RookeryLandingKit.DoorSteps(r, steps, new FrontHole(h.wide * 0.5f, 0f, 1f, 2f, true), ground);
    }

    static void HutStones(KitRecipe r, SettlementBuilding h, float low)
    {
        float eaves = h.eaves;
        r.Begin(KitPart.Wall, Black);
        int row = 0;
        for (float y = low; y < eaves - 0.05f; row++)
        {
            float next = Mathf.Min(eaves, y + 0.24f + 0.14f * U(h.seed, row, 8941)), mid = (y + next) * 0.5f;
            if (next > RookeryLandingKit.DoorHigh - 0.2f && y < RookeryLandingKit.DoorHigh - 0.15f) next = RookeryLandingKit.DoorHigh;
            int n = 0;
            for (float a = 0f; a < HutRound - 0.02f; n++)
            {
                float step = (0.32f + 0.42f * U(h.seed * 3 + row, n, 8942)) / (h.wide * 0.5f), to = Mathf.Min(HutRound, a + step);
                if (HutRound - to < 0.12f) to = HutRound;
                Vector3 p = Ringed(h, a, mid, 0f), q = Ringed(h, to, mid, 0f);
                if (!Holed(h, a, mid) && !Holed(h, to, mid) && !Holed(h, (a + to) * 0.5f, mid))
                {
                    var way = q - p;
                    var turn = Quaternion.LookRotation(new Vector3(-way.z, 0f, way.x).normalized, Vector3.up);
                    float roll = U(h.seed * 5 + row, n, 8943), outBy = 0.09f * (U(h.seed * 7 + row, n, 8944) - 0.45f);
                    r.Add(SolidShape.Box, roll < 0.16f ? RookeryParts.Streak : roll < 0.5f ? RookeryParts.Deep : Black, (p + q) * 0.5f + turn * new Vector3(0f, 0f, HutWall * 0.5f - outBy), new Vector3(way.magnitude + 0.02f, next - y - 0.02f, HutWall), turn * Quaternion.Euler(0f, 0f, 5f * (U(h.seed * 9 + row, n, 8945) - 0.5f)));
                }
                a = to;
            }
            y = next;
        }
    }

    static void HutPanes(KitRecipe r, SettlementBuilding h, float window)
    {
        foreach (float a in new[] { window, HutFront - 1.15f, 2.2f })
        {
            var p = Ringed(h, a, 1.25f, 0.02f);
            var q = Quaternion.LookRotation(new Vector3(h.wide * 0.5f - p.x, 0f, h.deep * 0.5f - p.z).normalized, Vector3.up);
            r.Add(SolidShape.Box, RookeryParts.Pane, p, new Vector3(0.4f, 0.36f, 0.06f), q);
            r.Add(SolidShape.Box, Black, p + Vector3.up * 0.27f, new Vector3(0.74f, 0.16f, 0.26f), q);
            r.Glow(SolidShape.Dome, RookeryParts.Pane, p - q * Vector3.forward * 0.35f, Vector3.one * 0.3f, Quaternion.identity);
        }
    }

    static void HutLedges(KitRecipe r, Grown g, SettlementBuilding h)
    {
        for (int k = 0; k < 3; k++)
        {
            float a = HutFront + (k == 0 ? 0.72f : k == 1 ? -0.66f : -1.9f), y = 1.62f + 0.12f * k;
            var p = Ringed(h, a, y, 0.1f);
            var out_ = new Vector3(p.x - h.wide * 0.5f, 0f, p.z - h.deep * 0.5f).normalized;
            r.Add(SolidShape.Box, Black, p, new Vector3(0.75f, 0.1f, 0.42f), Quaternion.LookRotation(out_, Vector3.up));
            RookeryBirds.Standing(g, p + Vector3.up * 0.05f + out_ * 0.04f, Mathf.Atan2(out_.x, out_.z) * Mathf.Rad2Deg + 40f, 0.72f, h.seed + k, true);
        }
    }

    static void HutInside(KitRecipe r, Grown g, SettlementBuilding h)
    {
        r.Within = true;
        g.within = true;
        r.Box(Black, new Vector3(1.05f, 0.36f, h.deep - 1.5f), new Vector3(2.5f, 0.48f, h.deep - 0.75f));
        r.Box(RookeryParts.Feather, new Vector3(1.1f, 0.48f, h.deep - 1.46f), new Vector3(2.4f, 0.62f, h.deep - 0.78f));
        RookeryParts.OilBowl(r, g, new Vector3(h.wide - 1.5f, 0f, h.deep - 1.3f), 0.9f);
        r.Within = false;
        g.within = false;
    }

    static void Sheet(Grown g, SettlementBuilding h, float low, float proud, GrownShown shown, string look, bool turned)
    {
        var was = g.shown;
        g.shown = shown;
        const int sides = 40;
        for (int k = 0; k < sides; k++)
            foreach (var (y0, y1) in new[] { (low, RookeryLandingKit.DoorHigh), (RookeryLandingKit.DoorHigh, h.eaves) })
            {
                float a = HutRound * k / sides, b = HutRound * (k + 1) / sides;
                if (Holed(h, (a + b) * 0.5f, y0 + 0.1f) || Holed(h, a, y0 + 0.1f) || Holed(h, b, y0 + 0.1f)) continue;
                Vector3 p = Ringed(h, a, y0, proud), q = Ringed(h, b, y0, proud), c = Ringed(h, b, y1, proud), d = Ringed(h, a, y1, proud);
                if (turned) (q, d) = (d, q);
                g.Facet(p, c, q, look);
                g.Facet(p, d, c, look);
            }
        g.shown = was;
    }

    public static void Dome(Grown g, SettlementBuilding h, float eaves, int seed)
    {
        const int sides = 26, rows = 6;
        float rise = h.rise;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * (i % sides) / sides, v = j / (float)rows, bump = 1f + 0.1f * (U(seed + i % sides, j, 8951) - 0.5f);
            var rim = Ringed(h, a, eaves, 0.42f);
            var c = new Vector3(h.wide * 0.5f, eaves, h.deep * 0.5f);
            return Vector3.Lerp(rim, c, Mathf.Pow(v, 1.5f)) * 1f + Vector3.up * ((rise * Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(v, 0.75f)) + 0.06f) * bump);
        }
        for (int i = 0; i < sides; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                string look = U(seed + i / 2, j, 8952) < 0.45f ? Straw : Turf;
                g.Facet(P(i, j), P(i, j + 1), P(i + 1, j + 1), look);
                g.Facet(P(i, j), P(i + 1, j + 1), P(i + 1, j), look);
            }
            var c = new Vector3(h.wide * 0.5f, eaves + 0.35f, h.deep * 0.5f);
            g.Facet(P(i, 0), P(i + 1, 0), c, CityLooks.OldThatch);
        }
        var was = g.shown;
        g.shown = GrownShown.Whole;
        for (int i = 0; i < sides * 4; i++)
        {
            var p = Vector3.Lerp(P(i / 4, 0), P(i / 4 + 1, 0), (i % 4) / 4f);
            RookeryParts.Tuft(g, p, new Vector3(0.1f * (U(seed, i, 8953) - 0.5f), -0.22f - 0.3f * U(seed, i, 8954), 0f), 0.08f, i % 3 == 0 ? Turf : Straw);
        }
        for (int i = 0; i < 46; i++) RookeryParts.Tuft(g, P((int)(sides * U(seed, i, 8955)), 1 + i % 4), new Vector3(0.12f * (U(seed, i, 8956) - 0.5f), 0.26f, 0.05f), 0.08f, i % 2 == 0 ? Turf : Straw);
        for (int k = 0; k < 5; k++)
        {
            Vector3 a = P(k * 5 + 1, 0), b = P(k * 5 + 14, 0), top = new(h.wide * 0.5f, eaves + rise + 0.14f, h.deep * 0.5f);
            g.Tube(new[] { a, P(k * 5 + 1, 2) + Vector3.up * 0.05f, P(k * 5 + 1, 4) + Vector3.up * 0.05f, top, P(k * 5 + 14, 4) + Vector3.up * 0.05f, P(k * 5 + 14, 2) + Vector3.up * 0.05f, b }, _ => 0.025f, 4, (_, _) => CityLooks.Rope, null, false);
            foreach (var p in new[] { a, b })
            {
                RookeryParts.Line(g, p, p - Vector3.up * 0.55f, 0f, 0.022f, 1);
                RookeryParts.Boulder(g, p - Vector3.up * 0.68f, new Vector3(0.3f, 0.26f, 0.3f), seed + k, RookeryParts.Deep);
            }
        }
        g.shown = was;
    }
}
