using System;
using UnityEngine;
using Hole = SaltParts.Hole;
using static SaltOutdoors;

// The white salt city's water side: the quay head and its causeway on arches, the dike one walks between the pans and the sea, and the barges and boats that lie there.
public static class SaltQuay
{
    public static void BargeOf(KitRecipe r, float length, bool sail, int seed) => Barge((_, _, _) => new SaltYard(r, 0f), "a boat", 0f, 0f, 0f, length, sail, seed);

    const float HeadWest = 196f, HeadEast = 284f, HeadSouth = 61f, HeadNorth = 82f;

    public static void QuayHead(Func<string, float, float, SaltYard> New)
    {
        var y = New("quay head", 240f, 70f);
        void Side(float ax, float az, float bx, float bz, Vector3 o)
        {
            var f = new SaltWalling { seed = (int)(ax + bz), thick = 0.9f, batter = 0.09f, stain = 1.9f, crust = 0f, outside = Old, proud = 0.12f };
            SaltWalls.Wall(y.r, y.W(ax, 0f, az), y.W(bx, 0f, bz), Datum - 3.9f, Datum + Quayside, o, f);
        }
        Side(HeadWest - 0.5f, HeadSouth - 0.5f, HeadEast + 0.5f, HeadSouth - 0.5f, Vector3.back);
        Side(HeadWest - 0.5f, HeadNorth + 0.5f, HeadEast + 0.5f, HeadNorth + 0.5f, Vector3.forward);
        Side(HeadWest - 0.5f, HeadSouth - 0.5f, HeadWest - 0.5f, HeadNorth + 0.5f, Vector3.left);
        Side(HeadEast + 0.5f, HeadSouth - 0.5f, HeadEast + 0.5f, HeadNorth + 0.5f, Vector3.right);
        y.Box(Sand, HeadWest, Quayside - 0.6f, HeadSouth, HeadEast, Quayside, HeadNorth);
        QuayPavedAndSet(New);
    }

    static void QuayPavedAndSet(Func<string, float, float, SaltYard> New)
    {
        foreach (var (a, b) in new[] { (HeadWest, 218f), (218f, 240f), (240f, 262f), (262f, HeadEast) })
        {
            var t = New("quay paving", (a + b) * 0.5f, 75f);
            Paving(t, a, a < 232f ? 74.6f : HeadSouth + 0.4f, b, HeadNorth - 0.3f, Quayside, 1.5f, (int)a, false, Old, Sand, 0.02f);
        }
        for (int k = 0; k < 9; k++)
        {
            float x = 235f + 6f * k;
            if (k > 7) continue;
            var b = New("mooring post", x, HeadSouth + 0.8f);
            b.r.Begin(KitPart.Post, Pillar);
            b.r.Add(SolidShape.Smooth, k % 3 == 1 ? Old : Pillar, b.W(x, Quayside + 0.34f, HeadSouth + 0.8f), new Vector3(0.42f, 0.68f, 0.42f), Quaternion.identity);
            b.r.Add(SolidShape.Dome, Pillar, b.W(x, Quayside + 0.74f, HeadSouth + 0.8f), new Vector3(0.56f, 0.18f, 0.56f), Quaternion.identity);
            b.r.Add(SolidShape.Smooth, Rope, b.W(x, Quayside + 0.3f, HeadSouth + 0.8f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
        }
        var c = New("quay crane", 262f, 66f);
        c.r.Begin(KitPart.Beam, Palm);
        c.Box(Old, 260.8f, Quayside, 64.8f, 263.2f, Quayside + 0.5f, 67.2f);
        SaltParts.Bar(c.r, Palm, c.W(261.2f, Quayside, 67f), c.W(262f, 8.4f, 64.6f), 0.3f);
        SaltParts.Bar(c.r, Palm, c.W(262.8f, Quayside, 67f), c.W(262f, 8.4f, 64.6f), 0.3f);
        SaltParts.Bar(c.r, Palm, c.W(262f, 3.2f, 67.6f), c.W(262f, 9.4f, 58.8f), 0.28f);
        SaltParts.Bar(c.r, Rope, c.W(262f, 9.3f, 58.9f), c.W(262f, 3.4f, 58.9f), 0.06f);
        SaltParts.Bar(c.r, Rope, c.W(262f, 9.3f, 58.9f), c.W(262f, 2f, 68.4f), 0.05f);
        c.r.Add(SolidShape.Smooth, Palm, c.W(262f, 2f, 68.2f), new Vector3(0.8f, 1.6f, 0.8f), Quaternion.Euler(0f, 0f, 90f));
        SaltParts.Basket(c.r, c.W(262f, 2.6f, 58.9f), 1.3f, 0.9f, Pillar, 3);
        for (int k = 0; k < 4; k++)
        {
            float x = 250f + 7.6f * k, z = 77.6f - 0.4f * (k % 2);
            var g = New("goods on the quay", x, z);
            for (int i = 0; i < 6; i++) SaltParts.Barrel(g.r, g.W(x + 0.72f * (i == 5 ? 0 : i % 3) + (i > 4 ? 0.36f : 0f), Quayside + (i == 5 ? 0.9f : 0f), z + 0.74f * (i / 3 % 2) - (i == 5 ? 0.4f : 0f)), 0.66f, 0.9f, (i + k) % 4 == 0);
            for (int i = 0; i < 5; i++) g.r.Add(SolidShape.Smooth, i % 2 == 0 ? CityLooks.OldPlait : CityLooks.Plait, g.W(x - 0.9f - 0.62f * (i % 2), Quayside + 0.3f + 0.5f * (i / 4), z + 0.62f * (i / 2 % 2)), new Vector3(0.6f, 0.62f, 0.6f), Quaternion.Euler(4f * i, 0f, 3f * i));
            if (k % 2 == 1) SaltParts.Heap(g.r, g.W(x + 3.4f, Quayside, z + 0.4f), 1.05f, 0.95f, Pillar, k, false, 14);
        }
        var m = New("the city's mark", 233.2f, 80.6f);
        m.r.Begin(KitPart.Post, Pillar);
        m.Box(Old, 232.4f, Quayside, 79.8f, 234f, Quayside + 0.4f, 81.4f);
        SaltWalls.WindTower(m.r, m.W(233.2f, 0f, 80.6f).x, m.W(233.2f, 0f, 80.6f).z, 1.1f, Datum + Quayside + 0.4f, Datum + Quayside + 4.6f, 77, false);
        var s = new SaltParts.Shape(m.r);
        for (int k = 0; k < 7; k++) s.Brick(Deep, m.W(233.2f, 3.9f - 0.27f * k, 80.03f), Vector3.right, Vector3.up, Vector3.back, k % 3 == 1 ? 0.3f : 0.55f, 0.13f, 0.03f);
        SaltParts.Lantern(m.r, m.W(233.2f, 6.6f, 80.6f), 0.6f, false);
        for (int k = 0; k < 2; k++)
        {
            float x = k == 0 ? 246f : 274f;
            var t = New("quay steps", x, HeadSouth);
            for (int i = 0; i < 8; i++) t.Box(i % 3 == 1 ? Rose : Old, x + 0.36f * i, -1.2f, HeadSouth - 1.9f, x + 0.36f * (i + 1f), Quayside - 0.2f * (i + 1f), HeadSouth - 0.4f);
        }
    }

    public static void Causeway(Func<string, float, float, SaltYard> New)
    {
        const float x0 = 235.4f, x1 = 244.6f, z0 = 81.6f, z1 = 149.7f;
        const int parts = 4;
        for (int k = 0; k < parts; k++)
        {
            float a = Mathf.Lerp(z0, z1, k / (float)parts), b = Mathf.Lerp(z0, z1, (k + 1f) / parts);
            var y = New("causeway", 240f, (a + b) * 0.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s < 0f ? x0 : x1;
                var f = new SaltWalling { seed = 31 + k + (int)s, thick = 0.7f, batter = 0.06f, stain = 1.75f, crust = 0f, outside = Old, proud = 0.1f, ends = false };
                for (int i = 0; i < 3; i++) f.With(new Hole((b - a) * (i + 0.5f) / 3f, Datum - 2.4f, 3f, 3.25f, 1.9f));
                SaltWalls.Wall(y.r, y.W(x, 0f, a), y.W(x, 0f, b), Datum - 2.4f, Datum + 1.5f, s < 0f ? Vector3.left : Vector3.right, f);
                var kerb = new SaltWalling { seed = 41 + k, thick = 0.4f, batter = 0f, crust = 0f, outside = Pillar, proud = 0.1f };
                SaltWalls.Wall(y.r, y.W(x + (s < 0f ? 0.05f : -0.05f), 0f, a), y.W(x + (s < 0f ? 0.05f : -0.05f), 0f, b), Datum + 1.5f, Datum + 2.05f, s < 0f ? Vector3.left : Vector3.right, kerb);
            }
            y.Box(Sand, x0 + 0.2f, 1.12f, a, x1 - 0.2f, k == parts - 1 ? 1.5f : 1.55f, b);
            Paving(y, x0 + 0.5f, a, x1 - 0.5f, b, k == parts - 1 ? 1.5f : 1.55f, 1.4f, 60 + k, true, Old, Sand, 0.02f);
        }
    }

    public static void Dike(Func<string, float, float, SaltYard> New)
    {
        const float o = SaltGround.DikeHalf + 0.1f;
        void Run(float ax, float az, float bx, float bz, Vector3 outward)
        {
            float length = Mathf.Abs(bx - ax) + Mathf.Abs(bz - az);
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / 20f));
            for (int k = 0; k < parts; k++)
            {
                float t0 = k / (float)parts, t1 = (k + 1f) / parts, x0 = Mathf.Lerp(ax, bx, t0), x1 = Mathf.Lerp(ax, bx, t1), z0 = Mathf.Lerp(az, bz, t0), z1 = Mathf.Lerp(az, bz, t1);
                var y = New("outer dike", (x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
                var f = new SaltWalling { seed = 700 + k + (int)(ax + bz), thick = 1.1f, batter = 0.28f, stain = 1f, crust = 0.45f, outside = Old, proud = 0.16f, ends = false };
                SaltWalls.Wall(y.r, y.W(x0, 0f, z0), y.W(x1, 0f, z1), Datum + 0.05f, Datum + SaltGround.DikeTop + 0.42f, outward, f);
            }
        }
        const float w = SaltGround.West - o, e = SaltGround.East + o, s = SaltGround.South - o, n = SaltGround.North + o;
        Run(w, s, 231.6f, s, Vector3.back);
        Run(248.4f, s, e, s, Vector3.back);
        Run(w, s, w, n, Vector3.left);
        Run(e, s, e, n, Vector3.right);
        Run(w, n, 274.6f, n, Vector3.forward);
        Run(283.4f, n, e, n, Vector3.forward);
        foreach (var (x, z, alongX) in new[] { (160f, 157.4f, true), (190f, 157.4f, true), (145.4f, 230f, false), (145.4f, 276f, false), (145.4f, 360f, false), (358f, 157.4f, true), (384.8f, 180f, false), (384.8f, 306f, false), (384.8f, 356f, false), (330f, 378.6f, true) })
        {
            var y = New("tide gate", x, z);
            Vector3 L(float a, float up, float b) => alongX ? y.W(x + a, up, z + b) : y.W(x + b, up, z + a);
            Vector3 S(float a, float up, float b) => alongX ? new Vector3(a, up, b) : new Vector3(b, up, a);
            y.r.Begin(KitPart.Beam, Palm);
            foreach (float a in new[] { -0.95f, 0.95f }) y.r.Add(SolidShape.Box, Grey, L(a, 1.9f, 0f), S(0.24f, 4.2f, 0.26f), Quaternion.identity);
            y.r.Add(SolidShape.Box, Palm, L(0f, 3.95f, 0f), S(2.7f, 0.24f, 0.3f), Quaternion.identity);
            y.r.Add(SolidShape.Box, CityLooks.OldPlank, L(0f, 1.25f, 0f), S(1.65f, 1.9f, 0.1f), Quaternion.identity);
            SaltParts.Bar(y.r, Grey, L(0f, 2.1f, 0f), L(0f, 4.7f, 0f), 0.13f);
            SaltParts.Bar(y.r, Palm, L(-0.7f, 3.1f, 0.2f), L(0.7f, 3.1f, 0.2f), 0.09f);
            y.r.Add(SolidShape.Box, Deep, L(0f, 4.3f, 0f), S(0.42f, 0.3f, 0.05f), Quaternion.identity);
        }
    }

    static void Barge(Func<string, float, float, SaltYard> New, string name, float x, float z, float turn, float length, bool sail, int seed)
    {
        var y = New(name, x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, 0f, z) + by * new Vector3(a, up, b);
        float half = length * 0.5f, beam = length * 0.155f, side = length * 0.075f;
        Vector3 Skin(float u, float v, float grow)
        {
            float t = Mathf.Abs(u), wide = beam * Mathf.Pow(1f - Mathf.Pow(t, 2.6f), 0.7f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(Mathf.Abs(v)) * 1.5708f)), 0.62f), sheer = side * (1f + 0.9f * u * u * (u > 0f ? 1.5f : 0.9f));
            return L(Mathf.Sign(v) * (wide + grow * 0.3f), Mathf.Lerp(-0.62f, sheer, Mathf.Pow(Mathf.Abs(v), 1.7f)) - grow, u * half * (1f + 0.06f * Mathf.Abs(v)));
        }
        var g = new Grown(y.r);
        g.Sheet(12, 16, (i, j) => Skin(-1f + 2f * j / 16f, -1f + i / 6f, 0f), (i, _) => i is 0 or 11 ? Pink : i is 1 or 10 ? Palm : i is 2 or 9 ? Grey : CityLooks.Tarred, false, false);
        g.Sheet(12, 16, (i, j) => Skin((-1f + 2f * j / 16f) * 0.97f, (-1f + i / 6f) * 0.97f, -0.04f), (_, _) => CityLooks.OldPlank, false, true);
        y.r.Begin(KitPart.Decking, Palm);
        float deck = side * 0.55f;
        for (int k = 0; k < 9; k++)
        {
            float u = -0.72f + 0.17f * k;
            if (!sail && k is 3 or 4 or 5) continue;
            float w = beam * Mathf.Pow(1f - Mathf.Pow(Mathf.Abs(u), 2.6f), 0.7f) * 1.7f;
            y.r.Add(SolidShape.Box, k % 2 == 0 ? Palm : Grey, L(0f, deck, u * half), new Vector3(w, 0.07f, length * 0.08f), by);
        }
        if (length > 8f)
        {
            float high = length * 0.95f;
            SaltParts.Bar(y.r, Palm, L(0f, -0.4f, half * 0.12f), L(0f, high, half * 0.32f), 0.24f);
            Vector3 low = L(0f, high * 0.24f, half * 1.02f), top = L(0f, high * 1.32f, -half * 0.5f), mid = L(0f, high * 0.95f, half * 0.31f);
            SaltParts.Bar(y.r, Grey, low, top, 0.16f);
            SaltParts.Bar(y.r, Rope, mid, L(0f, side * 1.2f, -half * 0.92f), 0.05f);
            foreach (float e in new[] { -1f, 1f }) SaltParts.Bar(y.r, Rope, mid, L(e * beam * 0.92f, side, -half * 0.05f), 0.045f);
            if (sail) SaltParts.Awning(y.r, low, Vector3.Lerp(low, top, 0.5f), top, L(beam * 0.7f, side * 1.6f, -half * 0.62f), Linen, 0.1f, seed, seed % 2 == 0 ? Pink : null);
            else for (int k = 0; k < 9; k++) y.r.Add(SolidShape.Smooth, k % 3 == 0 ? Pink : Linen, Vector3.Lerp(low, top, 0.08f + 0.1f * k) + Vector3.down * 0.2f, new Vector3(0.34f + 0.12f * Mathf.Sin(k * 0.4f), length * 0.13f, 0.34f), Quaternion.FromToRotation(Vector3.up, (top - low).normalized));
            for (int k = 0; k < 7; k++) SaltParts.Barrel(y.r, L(-0.7f + 0.72f * (k % 3), deck + 0.04f, -half * 0.28f + 0.74f * (k / 3)), 0.62f, 0.82f, k % 4 == 1);
            SaltParts.Heap(y.r, L(0f, deck, half * 0.42f), beam * 0.7f, 0.9f, Pillar, seed, false, 12);
        }
        else SaltParts.Bar(y.r, Palm, L(-0.3f, side * 0.7f, -half * 0.6f), L(0.4f, side * 0.9f, half * 0.7f), 0.06f);
    }

    public static void Boats(Func<string, float, float, SaltYard> New)
    {
        Barge(New, "salt barge", 251f, 57.4f, 90f, 17f, false, 2);
        Barge(New, "salt barge", 275f, 57f, 88f, 13f, false, 3);
        Barge(New, "salt barge under sail", 166f, -6f, 78f, 16f, true, 4);
        Barge(New, "salt barge under sail", 330f, 30f, -98f, 14f, true, 5);
        Barge(New, "skiff", 229.4f, 92f, 8f, 5.4f, false, 6);
        Barge(New, "skiff", 230f, 100.4f, -14f, 4.8f, false, 7);
        Barge(New, "skiff", 251f, 96f, 170f, 5f, false, 8);
        Barge(New, "skiff", 289.4f, 74f, 0f, 5.2f, false, 9);
        Barge(New, "skiff", 189.6f, 66f, 12f, 5f, false, 10);
    }
}
