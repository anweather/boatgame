using System;
using UnityEngine;
using static SaltHill;
using static SaltOutdoors;

// The white salt city's pans: their kerbs, brine and cones of salt, the yards where it is worked, and the flamingos that stand in them.
public static class SaltPanYards
{
    public static void FlamingoOf(KitRecipe r, int seed) => Flamingo(new SaltYard(r, 0.05f), 0f, 0f, 0f, seed);

    public static void PanOf(Func<string, float, float, SaltYard> New, (string name, float x0, float z0, float x1, float z1, int pink) pan)
    {
        var (name, x0, z0, x1, z1, pink) = pan;
        int seed = (int)(x0 * 3f + z0);
        float south = z0 == 208f ? 206.5f : z0 - 0.1f, north = z1 == 203.4f ? 204.9f : z1 + 0.1f;
        var b = New("brine", (x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
        new SaltParts.Shape(b.r).Face(SaltParts.Pans[pink], Vector3.up, b.W(x0 - 0.1f, 0.03f, south), b.W(x1 + 0.1f, 0.03f, south), b.W(x1 + 0.1f, 0.03f, north), b.W(x0 - 0.1f, 0.03f, north));
        void Edge(float ax, float az, float bx, float bz, Vector3 outward)
        {
            float length = Mathf.Abs(bx - ax) + Mathf.Abs(bz - az);
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / 13f));
            for (int k = 0; k < parts; k++)
            {
                float t0 = k / (float)parts, t1 = (k + 1f) / parts, pxa = Mathf.Lerp(ax, bx, t0), pza = Mathf.Lerp(az, bz, t0), pxb = Mathf.Lerp(ax, bx, t1), pzb = Mathf.Lerp(az, bz, t1);
                var y = New("pan kerb", (pxa + pxb) * 0.5f, (pza + pzb) * 0.5f);
                var f = new SaltWalling { seed = seed + k * 3 + (int)(outward.x * 2f + outward.z), thick = 0.95f, batter = 0.05f, stain = 0.75f, crust = 0.26f, proud = 0.03f, ends = false, cap = k % 2 == 0 ? Pillar : Block };
                SaltWalls.Wall(y.r, y.W(pxa, 0f, pza), y.W(pxb, 0f, pzb), Datum - 0.25f, Datum + Land + 0.02f, outward, f);
                var s = new SaltParts.Shape(y.r);
                int teeth = Mathf.Max(3, Mathf.RoundToInt(length / parts / 0.8f));
                float Reach(int i) => 0.12f + 0.5f * Mathf.Max(0f, TestGround.Noise((pxa + pza + i * 0.8f) / 2.2f, seed * 0.1f, 8811)) + 0.14f * U(seed + k, i, 8813);
                for (int i = 0; i < teeth; i++)
                {
                    Vector3 p = y.W(Mathf.Lerp(pxa, pxb, i / (float)teeth), 0.045f, Mathf.Lerp(pza, pzb, i / (float)teeth)), q = y.W(Mathf.Lerp(pxa, pxb, (i + 1f) / teeth), 0.045f, Mathf.Lerp(pza, pzb, (i + 1f) / teeth));
                    s.Quad(i % 4 == 0 ? Rose : Pillar, p, q, q + outward * Reach(i + 1) + Vector3.down * 0.012f, p + outward * Reach(i) + Vector3.down * 0.012f, Vector3.up);
                }
            }
        }
        bool Threaded(float v) => v is 203.4f or 208f or 224.6f or 227.4f or 173f or 175.4f;
        if (!Threaded(z0)) Edge(x0, z0, x1, z0, Vector3.forward);
        else if (x1 > 206f && z0 < 210f) Edge(205.6f, z0, x1, z0, Vector3.forward);
        if (!Threaded(z1)) Edge(x0, z1, x1, z1, Vector3.back);
        if (!Threaded(x0)) Edge(x0, z0, x0, z1, Vector3.right);
        if (!Threaded(x1)) Edge(x1, z0, x1, z1, Vector3.left);
        if (name == "the cone pan")
            for (int i = 0; i < 9; i++)
            {
                float x = x0 + 4f + 5.4f * i;
                var y = New("raked cones", x, (z0 + z1) * 0.5f);
                for (int j = 0; j < 7; j++)
                {
                    if (U(seed, i * 9 + j, 8815) < 0.13f) continue;
                    float z = z0 + 3.4f + 4.8f * j + 0.5f * TestGround.Hash(i, j, 8817), high = 0.75f + 0.5f * U(seed, i * 9 + j, 8819);
                    SaltParts.Heap(y.r, y.W(x + 0.5f * TestGround.Hash(j, i, 8821), -0.05f, z), high * 1.15f, high, Pillar, i * 9 + j, false, 9);
                }
            }
        else if (name is "the back pan" or "the first pan" or "the wide pan" or "the rakers' pan" or "the west pan")
        {
            RakedRidges(New, x0, z0, x1, z1, seed);
        }
    }

    static void RakedRidges(Func<string, float, float, SaltYard> New, float x0, float z0, float x1, float z1, int seed)
    {
        int lines = Mathf.RoundToInt((x1 - x0) / 5f);
        for (int i = 1; i < lines; i++)
        {
            if (U(seed, i, 8823) < 0.35f) continue;
            float x = Mathf.Lerp(x0, x1, i / (float)lines), from = Mathf.Lerp(z0 + 2f, z1 - 8f, U(seed, i, 8825) * 0.5f), to = Mathf.Lerp(from + 5f, z1 - 1.5f, U(seed, i, 8827));
            var y = New("raked ridge", x, (from + to) * 0.5f);
            var g = new Grown(y.r);
            int n = Mathf.Max(3, Mathf.RoundToInt((to - from) / 1.4f));
            g.Sheet(4, n, (a, j) =>
            {
                float u = a / 4f * 2f - 1f, end = Mathf.Sin(Mathf.PI * Mathf.Clamp01((j + 0.15f) / (n + 0.3f)));
                return y.W(x + u * 0.55f * (0.5f + 0.5f * end) + 0.2f * TestGround.Noise(j * 0.7f, i, 8829), -0.02f + 0.3f * end * (1f - u * u), Mathf.Lerp(from, to, j / (float)n));
            }, (_, j) => j % 3 == 1 ? Block : Pillar, false, false);
        }
    }

    static void Flamingo(SaltYard y, float x, float z, float turn, int k)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float s = 0.9f + 0.25f * U(k, 1, 8881);
        bool feeds = U(k, 2, 8881) < 0.4f;
        Vector3 L(float a, float up, float b) => y.W(x, -0.05f, z) + by * (new Vector3(a, up, b) * s);
        foreach (float e in new[] { -0.06f, 0.06f })
            if (e < 0f || U(k, 3, 8881) < 0.6f) SaltParts.Bar(y.r, Rose, L(e, 0f, 0f), L(e, 0.82f, 0f), 0.028f);
        var g = new Grown(y.r);
        string body = k % 3 == 0 ? Deep : Pink;
        g.Tube(new[] { L(0f, 0.88f, -0.36f), L(0f, 0.9f, -0.12f), L(0f, 0.94f, 0.12f), L(0f, 1.02f, 0.24f) }, t => s * (0.02f + 0.17f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + 0.8f * t))), 7, (_, _) => body);
        var neck = feeds ? new[] { L(0f, 1.0f, 0.2f), L(0f, 1.12f, 0.36f), L(0f, 0.8f, 0.48f), L(0f, 0.3f, 0.44f), L(0f, 0.12f, 0.5f) } : new[] { L(0f, 1.0f, 0.2f), L(0f, 1.1f, 0.4f), L(0f, 1.32f, 0.36f), L(0f, 1.55f, 0.24f), L(0f, 1.66f, 0.34f) };
        g.Tube(neck, _ => 0.034f * s, 5, (_, _) => Pink);
        SaltParts.Bar(y.r, CityLooks.Tarred, neck[^1], neck[^1] + by * (feeds ? new Vector3(0f, -0.06f, -0.12f) : new Vector3(0f, -0.1f, 0.13f)) * s, 0.045f);
    }

    public static void Flocks(Func<string, float, float, SaltYard> New)
    {
        int k = 0;
        foreach (var (cx, cz, reach, n) in new[] { (360f, 180f, 11f, 18), (342f, 190f, 4f, 4), (330f, 356f, 16f, 14), (160f, 226f, 7f, 8), (292f, 217f, 3.6f, 5), (176f, 360f, 9f, 9), (305f, 240f, 4f, 4), (192f, 182f, 4f, 3) })
        {
            var y = New("flamingos", cx, cz);
            for (int i = 0; i < n; i++, k++)
            {
                float a = 6.283f * U(k, 5, 8883), d = reach * Mathf.Sqrt(U(k, 7, 8883));
                Flamingo(y, cx + Mathf.Cos(a) * d, cz + Mathf.Sin(a) * d * 0.8f, 40f + 100f * U(k, 9, 8883) + (i % 4 == 0 ? 180f : 0f), k);
            }
        }
    }

    public static void WorksYards(Func<string, float, float, SaltYard> New)
    {
        for (int k = 0; k < 3; k++)
        {
            float x = 153.4f + 4.4f * k, z = 311f + 2f * (k % 2);
            var y = New("palm fuel", x, z);
            y.r.Begin(KitPart.Beam, Grey);
            for (int i = 0; i < 18; i++) SaltParts.Bar(y.r, i % 4 == 0 ? Palm : i % 3 == 0 ? Frond : Grey, y.W(x + 0.24f * (i % 6) + 0.12f * (i / 6 % 2), Land + 0.12f + 0.21f * (i / 6), z), y.W(x + 0.24f * (i % 6) + 0.12f * (i / 6 % 2), Land + 0.12f + 0.21f * (i / 6), z + 3f), 0.22f);
        }
        for (int k = 0; k < 4; k++)
        {
            float x = 178.6f + 2.4f * k, z = 324.6f + 1.2f * (k % 2);
            var y = New(k % 2 == 0 ? "glasswort to burn" : "white sand", x, z);
            SaltParts.Heap(y.r, y.W(x, Land, z), 1.3f, 0.9f, k % 2 == 0 ? Bush : Sand, k, false, 12);
        }
        ConeRacks(New);
        ByTheWorksRoad(New);
        for (int k = 0; k < 6; k++)
        {
            float x = 179.6f + (k > 3 ? -21f + 3.6f * (k - 4) : 0f), z = k > 3 ? 306.8f : 308.6f + 2.4f * k;
            var y = New("salt drying on mats", x, z);
            y.Box(k % 2 == 0 ? Frond : Bush, x - 1.5f, Land, z - 0.95f, x + 1.5f, Land + 0.05f, z + 0.95f);
            for (int i = 0; i < 3; i++) SaltParts.Heap(y.r, y.W(x - 0.9f + 0.9f * i, Land + 0.03f, z + 0.12f * (i - 1)), 0.52f, 0.2f, k == 2 ? Rose : Pillar, k * 7 + i, false, 9);
        }
        foreach (var (x, z, turn) in new[] { (357f, 250.6f, 85f), (366f, 253f, -95f), (289f, 254.6f, 90f), (175.4f, 307f, 70f) }) Sled(New, x, z, turn);
        BarrelsAndSigns(New);
    }

    static void ByTheWorksRoad(Func<string, float, float, SaltYard> New)
    {
        for (int k = 0; k < 9; k++)
        {
            float x = 153f + 6.1f * k, z = k % 2 == 0 ? 301.2f : 308.2f;
            if (k is 2 or 3 or 5 or 6 && z > 305f) continue;
            var y = New("by the works' road", x, z);
            switch (k % 4)
            {
                case 0:
                    for (int i = 0; i < 4; i++) SaltParts.Heap(y.r, y.W(x + 1.5f * i, Land, z + 0.3f * (i % 2)), 0.85f + 0.2f * U(k, i, 8891), 0.8f + 0.3f * U(k, i, 8893), i == 2 ? Rose : Pillar, k * 5 + i, false, 10);
                    break;
                case 1:
                    for (int i = 0; i < 7; i++) SaltParts.Barrel(y.r, y.W(x + 0.7f * (i % 4), Land + (i > 5 ? 0.86f : 0f), z + 0.7f * (i / 4 % 2)), 0.64f, 0.86f, i % 3 == 0);
                    break;
                case 2:
                    y.Box(Old, x - 1.6f, Land, z - 0.45f, x + 1.6f, Land + 0.62f, z + 0.45f);
                    new SaltParts.Shape(y.r).Face(SaltParts.Pans[2], Vector3.up, y.W(x - 1.42f, Land + 0.64f, z - 0.3f), y.W(x + 1.42f, Land + 0.64f, z - 0.3f), y.W(x + 1.42f, Land + 0.64f, z + 0.3f), y.W(x - 1.42f, Land + 0.64f, z + 0.3f));
                    for (int i = 0; i < 2; i++) y.r.Add(SolidShape.Smooth, Palm, y.W(x + 2.1f + 0.6f * i, Land + 0.2f, z), new Vector3(0.44f, 0.4f, 0.44f), Quaternion.identity);
                    break;
                default:
                    y.r.Begin(KitPart.Beam, Grey);
                    for (int i = 0; i < 15; i++) SaltParts.Bar(y.r, i % 3 == 0 ? Frond : Grey, y.W(x + 0.25f * (i % 5) + 0.12f * (i / 5 % 2), Land + 0.12f + 0.21f * (i / 5), z - 0.9f), y.W(x + 0.25f * (i % 5) + 0.12f * (i / 5 % 2), Land + 0.12f + 0.21f * (i / 5), z + 0.9f), 0.22f);
                    break;
            }
        }
    }

    static void ConeRacks(Func<string, float, float, SaltYard> New)
    {
        foreach (var (x, z, turn) in new[] { (176.6f, 311.6f, 90f), (176.6f, 315.2f, 90f), (355f, 262f, 180f), (360f, 262f, 180f), (365f, 262f, 180f), (369.6f, 262f, 180f), (208.8f, 300.8f, 0f), (199.4f, 309.6f, -25f), (164f, 301.2f, 0f), (196.4f, 321f, -90f) })
        {
            var y = New("salt-cone rack", x, z);
            SaltThings.Put(y.r, "salt-cone rack", 0f, Datum + Land, 0f, turn, k =>
            {
                k.Begin(KitPart.Plank, Palm);
                for (int row = 0; row < 3; row++)
                {
                    k.Box(Grey, new Vector3(-1.4f, 0.3f + 0.55f * row, 0f), new Vector3(1.4f, 0.35f + 0.55f * row, 0.6f));
                    for (int i = 0; i < 7; i++) SaltParts.Cone(k, new Vector3(-1.2f + 0.4f * i, 0.35f + 0.55f * row, 0.3f), 0.3f, 0.4f);
                }
                foreach (float a in new[] { -1.42f, 0f, 1.42f }) SaltParts.Bar(k, Palm, new Vector3(a, 0f, 0.3f), new Vector3(a, 1.75f, 0.3f), 0.09f);
            });
            y.r.near.AddRange(y.r.within);
            y.r.within.Clear();
        }
    }

    static void BarrelsAndSigns(Func<string, float, float, SaltYard> New)
    {
        for (int k = 0; k < 5; k++)
        {
            float x = 336.6f + 1.2f * k + (k > 2 ? 24f : 0f), z = k > 2 ? 259.6f : 251.4f;
            var y = New("barrels", x, z);
            for (int i = 0; i < 3; i++) SaltParts.Barrel(y.r, y.W(x + 0.36f * (i % 2), Land + 0.88f * (i / 2), z + 0.66f * (i % 2)), 0.64f, 0.88f, false);
        }
        foreach (var (x, z, turn, letters) in new[] { (246.2f, 176.9f, 90f, 6), (264.6f, 203.4f, 0f, 5), (235.9f, 269.4f, 90f, 5), (245.3f, 253.2f, 0f, 7), (227.2f, 204.2f, 90f, 6), (223.6f, 158.6f, 0f, 5) })
        {
            var y = New("street sign", x, z);
            SaltParts.Bar(y.r, Palm, y.W(x, Land, z), y.W(x, Land + 2.5f, z), 0.1f);
            var by = Quaternion.Euler(0f, turn, 0f);
            y.r.Add(SolidShape.Box, CityLooks.WhiteBoard, y.W(x, Land + 2.2f, z) + by * new Vector3(0.62f, 0f, 0f), new Vector3(1.2f, 0.32f, 0.05f), by);
            for (int i = 0; i < letters; i++)
                foreach (float e in new[] { -1f, 1f }) y.r.Add(SolidShape.Box, Deep, y.W(x, Land + 2.2f, z) + by * new Vector3(0.18f + 0.88f * i / letters, 0.03f * (i % 2), 0.03f * e), new Vector3(0.09f, 0.13f + 0.05f * (i % 3), 0.02f), by);
        }
    }
}
