using System;
using UnityEngine;

// The cone's working buildings as building kit recipes: the furnace vault (a great vault of clinker backed in the rock, its whole end one open mouth, the furnace glowing in the middle with its chimney up through the roof: the glasshouse, and small, the forge), the kiln house (two bottle kilns and an open shed with the wheels between them), the drying loft (a lava storey in three arches under an open ohia loft with a fern roof), and the spring domes (three pumice domes in a row over the hot pool, pierced with coloured glass).
public static class ConeWorkKit
{
    static readonly string[] Baked = { ConePen.Rust, ConePen.Rust, CityLooks.BreadCrust, ConePen.Rust, ConePen.Clinker, ConePen.Rust };

    static float Smooth(float v) => Mathf.Clamp01(v) * Mathf.Clamp01(v) * (3f - 2f * Mathf.Clamp01(v));

    static Vector2 Arc(float half, float high, float t)
    {
        float a = Mathf.PI * (1f - t);
        return new Vector2(Mathf.Cos(a) * half, Mathf.Pow(Mathf.Max(0f, Mathf.Sin(a)), 0.78f) * high);
    }

    const int VaultParts = 18;

    static Vector3 VaultAt(float x, float half, float up, int k, float z, float spread = 0f)
    {
        var q = Arc(half + spread, up, (float)k / VaultParts);
        return new Vector3(x + q.x, q.y, z);
    }

    public static void Vault(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        bool glass = h.trade == ConeTrade.GlassBlower;
        float w = h.wide, d = h.deep, x = w * 0.5f, high = glass ? 7.6f : 5.4f, mouth = glass ? 4.1f : 2.4f, open = glass ? 5.2f : 3.5f, wall = 0.75f;
        int rows = glass ? 10 : 8;
        VaultShell(p, d, x, high, mouth, open, wall, rows, seed);
        VaultLining(p, w, d, x, high, mouth, open, wall, rows, seed);
        float fx = glass ? x : x + 1.2f, fz = glass ? d * 0.62f : d * 0.7f, fat = glass ? 1.9f : 1.15f, top = glass ? 14.5f : 10f;
        p.In(() => Furnace(p, new Vector3(fx, 0f, fz), fat, glass ? 3.4f : 2.3f, glass ? 3 : 1, seed));
        p.In(() => p.Lathe(new Vector3(fx, 0f, fz), new[] { new Vector2(fat * 0.42f, glass ? 3.2f : 2.1f), new Vector2(fat * 0.4f, high) }, 10, (i, j) => ConePen.Pick(ConePen.Clinkers, seed, i, 8613)));
        p.Lathe(new Vector3(fx, 0f, fz), new[] { new Vector2(fat * 0.62f, high - 0.9f), new Vector2(fat * 0.52f, high + 1.1f), new Vector2(fat * 0.44f, top * 0.8f), new Vector2(fat * 0.38f, top - 0.5f), new Vector2(fat * 0.5f, top - 0.45f), new Vector2(fat * 0.46f, top), new Vector2(fat * 0.3f, top), new Vector2(fat * 0.28f, top - 1f) }, 10, (i, j) => j > 5 ? CityLooks.Soot : ConePen.Pick(ConePen.Rusts, seed, i * 3 + j, 8615));
        r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, new Vector3(fx, 1.6f, fz - fat - 0.6f), Vector3.one * (glass ? 3f : 2.2f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, new Vector3(x, 2.4f, 1.2f), Vector3.one * (glass ? 2.6f : 1.6f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, new Vector3(x + s * w * 0.27f, 3f, d * 0.4f), Vector3.one * (glass ? 2.4f : 1.3f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.Linen, new Vector3(x, 2.6f, 1.6f), Vector3.one * 2.4f, Quaternion.identity);
        r.Door(x, mouth * 1.7f, 2.4f, 0f, 0f);
        r.Threshold(new Vector3(x - mouth * 0.8f, 0f, 0f), new Vector3(x + mouth * 0.8f, 2.4f, wall + 0.3f), 0f);
        r.Room(new Vector3(1.4f, 0f, wall + 0.3f), new Vector3(w - 1.4f, 2.4f, d - 0.5f));
        r.Block(SolidShape.Dome, ConePen.Clinker, Vector3.zero, new Vector3(w, high, d));
        if (glass) ConeWorkrooms.Glasshouse(p, h, seed, x, fx, fz, fat);
        else ConeWorkrooms.Forge(p, h, seed, x, fx, fz, fat);
    }

    static void VaultShell(ConePen p, float d, float x, float high, float mouth, float open, float wall, int rows, int seed)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            bool whole = pass == 0;
            p.As(whole ? GrownShown.Whole : GrownShown.Plain, () =>
            {
                int along = whole ? rows : 1, step = whole ? 1 : 3;
                for (int k = 0; k < VaultParts; k += step)
                    for (int j = 0; j < along; j++)
                    {
                        float z0 = Mathf.Lerp(0.35f, d, (float)j / along), z1 = Mathf.Lerp(0.35f, d, (j + 1f) / along);
                        Vector3 a = VaultAt(x, x, high, k, z0), b = VaultAt(x, x, high, k + step, z0), c = VaultAt(x, x, high, k + step, z1), e = VaultAt(x, x, high, k, z1);
                        p.Poly(whole ? ConePen.Pick(k is > 5 and < 12 ? ConePen.Rusts : ConePen.Clinkers, seed, k * 13 + j, 8601) : ConePen.Clinker, (a + c) * 0.5f - new Vector3(x, 0f, (z0 + z1) * 0.5f), a, b, c, e);
                    }
                for (int k = 0; k < VaultParts; k += step)
                {
                    Vector3 a = VaultAt(x, mouth, open, k, -0.35f), b = VaultAt(x, mouth, open, k + step, -0.35f), c = VaultAt(x, mouth + 0.55f, open + 0.55f, k + step, -0.35f), e = VaultAt(x, mouth + 0.55f, open + 0.55f, k, -0.35f);
                    p.Poly(k % 2 == 0 ? ConePen.Warm : ConePen.Rust, Vector3.back, a, b, c, e);
                    p.Poly(ConePen.Rust, new Vector3(x, 1f, 0f) - new Vector3(a.x, a.y, 0f), a, b, VaultAt(x, mouth, open, k + step, wall), VaultAt(x, mouth, open, k, wall));
                    p.Poly(ConePen.Clinker, new Vector3(a.x - x, a.y, 0f), e, c, VaultAt(x, mouth + 0.55f, open + 0.55f, k + step, 0.35f), VaultAt(x, mouth + 0.55f, open + 0.55f, k, 0.35f));
                    for (int j = 0; j < (whole ? 3 : 1); j++)
                    {
                        float t0 = whole ? j / 3f : 0f, t1 = whole ? (j + 1f) / 3f : 1f;
                        Vector3 L(int i, float t) => Vector3.Lerp(VaultAt(x, mouth + 0.5f, open + 0.5f, i, 0.35f), VaultAt(x, x, high, i, 0.35f), t);
                        p.Poly(whole ? ConePen.Pick(ConePen.Lavas, seed, k * 5 + j, 8603) : ConePen.Lava, Vector3.back, L(k, t0), L(k + step, t0), L(k + step, t1), L(k, t1));
                    }
                }
            });
        }
    }

    static void VaultLining(ConePen p, float w, float d, float x, float high, float mouth, float open, float wall, int rows, int seed)
    {
        p.In(() =>
        {
            for (int k = 0; k < VaultParts; k++)
            {
                for (int j = 0; j < rows; j++)
                {
                    float z0 = Mathf.Lerp(wall, d - 0.12f, (float)j / rows), z1 = Mathf.Lerp(wall, d - 0.12f, (j + 1f) / rows);
                    Vector3 a = VaultAt(x, x - 0.5f, high - 0.5f, k, z0), b = VaultAt(x, x - 0.5f, high - 0.5f, k + 1, z0), c = VaultAt(x, x - 0.5f, high - 0.5f, k + 1, z1), e = VaultAt(x, x - 0.5f, high - 0.5f, k, z1);
                    p.Poly(ConePen.Pick(Baked, seed, k * 13 + j, 8607), new Vector3(x, 1f, (z0 + z1) * 0.5f) - (a + c) * 0.5f, a, b, c, e);
                }
                p.Poly(ConePen.Pick(Baked, seed, k, 8609), Vector3.back, new Vector3(x, 0f, d - 0.13f), VaultAt(x, x - 0.5f, high - 0.5f, k, d - 0.13f), VaultAt(x, x - 0.5f, high - 0.5f, k + 1, d - 0.13f));
                p.Poly(ConePen.Rust, Vector3.forward, VaultAt(x, mouth, open, k, wall), VaultAt(x, mouth, open, k + 1, wall), VaultAt(x, x - 0.5f, high - 0.5f, k + 1, wall), VaultAt(x, x - 0.5f, high - 0.5f, k, wall));
            }
            int nx = Mathf.RoundToInt(w / 1.1f), nz = Mathf.RoundToInt(d / 1.1f);
            for (int i = 0; i < nx; i++)
                for (int k = 0; k < nz; k++) p.Poly(ConePen.Pick(ConePen.Slabs, seed, i * 31 + k, 8611), Vector3.up, new Vector3(w * i / nx, 0.02f, d * k / nz), new Vector3(w * (i + 1) / nx, 0.02f, d * k / nz), new Vector3(w * (i + 1) / nx, 0.02f, d * (k + 1) / nz), new Vector3(w * i / nx, 0.02f, d * (k + 1) / nz));
        });
    }

    public static void Furnace(ConePen p, Vector3 foot, float fat, float high, int mouths, int seed)
    {
        const int sides = 18;
        bool Hole(int i, int j)
        {
            if (j != 1) return false;
            float a = 360f * (i + 0.5f) / sides;
            for (int m = 0; m < mouths; m++)
                if (Mathf.Abs(Mathf.DeltaAngle(a, 180f + (m == 0 ? 0f : m == 1 ? 80f : -80f))) < 14f) return true;
            return false;
        }
        p.Lathe(foot, new[] { new Vector2(fat, 0f), new Vector2(fat, high * 0.26f), new Vector2(fat * 0.96f, high * 0.52f), new Vector2(fat * 0.78f, high * 0.78f), new Vector2(fat * 0.44f, high) }, sides, (i, j) => ConePen.Pick(ConePen.Rusts, seed, i * 7 + j, 8621), 0f, 360f, false, Hole);
        p.far = true;
        p.Lathe(foot, new[] { new Vector2(fat * 0.86f, high * 0.2f), new Vector2(fat * 0.84f, high * 0.55f), new Vector2(0.02f, high * 0.7f) }, sides, (i, j) => i % 3 == 0 ? ConePen.Fire : ConePen.White, 0f, 360f, false);
        p.far = false;
        for (int m = 0; m < mouths; m++)
        {
            float a = 180f + (m == 0 ? 0f : m == 1 ? 80f : -80f);
            var at = foot + ConePen.Way(a) * (fat + 0.02f);
            p.Moved(at, a - 180f, () =>
            {
                p.Block(ConePen.Warm, new Vector3(-0.62f, high * 0.2f, -0.42f), new Vector3(0.62f, high * 0.26f, 0.1f));
                foreach (float s in new[] { -1f, 1f }) p.Block(ConePen.Warm, new Vector3(s < 0f ? -0.6f : 0.42f, high * 0.26f, -0.16f), new Vector3(s < 0f ? -0.42f : 0.6f, high * 0.54f, 0.12f));
                p.Block(ConePen.Warm, new Vector3(-0.66f, high * 0.52f, -0.2f), new Vector3(0.66f, high * 0.6f, 0.14f));
            });
        }
    }

    public static void BottleKiln(ConePen p, Vector3 foot, float fat, float high, int seed, bool lit)
    {
        const int sides = 16;
        bool Hole(int i, int j) => j is 0 or 1 && Mathf.Abs(Mathf.DeltaAngle(360f * (i + 0.5f) / sides, 180f)) < 24f;
        var line = new[] { new Vector2(fat, 0f), new Vector2(fat * 1.02f, high * 0.14f), new Vector2(fat, high * 0.27f), new Vector2(fat * 0.9f, high * 0.4f), new Vector2(fat * 0.66f, high * 0.55f), new Vector2(fat * 0.42f, high * 0.7f), new Vector2(fat * 0.33f, high * 0.94f), new Vector2(fat * 0.4f, high), new Vector2(fat * 0.26f, high), new Vector2(fat * 0.22f, high * 0.8f) };
        p.As(GrownShown.Whole, () => p.Lathe(foot, line, sides, (i, j) => j > 7 ? CityLooks.Soot : ConePen.Pick(j is 2 or 5 ? ConePen.Pumices : ConePen.Rusts, seed, i * 7 + j, 8631), 0f, 360f, false, Hole));
        p.As(GrownShown.Plain, () => p.Lathe(foot, new[] { line[0], line[3], line[5], line[7] }, 8, (_, _) => ConePen.Rust));
        p.Lathe(foot, new[] { new Vector2(fat * 0.8f, 0f), new Vector2(fat * 0.8f, high * 0.3f), new Vector2(0.05f, high * 0.5f) }, sides, (i, j) => lit ? (i % 3 == 0 ? ConePen.White : ConePen.Fire) : CityLooks.Soot, 0f, 360f, true);
        for (int k = 0; k < 9; k++) p.Jar(foot + ConePen.Way(40f * k) * (fat * 0.45f) + Vector3.up * (k % 2 * 0.02f), 0.4f, 0.55f + 0.2f * ConePen.U(seed, k, 8633), lit ? ConePen.Fire : ConePen.Pick(new[] { ConePen.Rust, ConePen.Ash }, seed, k), 7);
        foreach (float y in new[] { 0.27f, 0.55f }) p.Lathe(foot, new[] { new Vector2(fat * (y < 0.4f ? 1.03f : 0.7f), high * y), new Vector2(fat * (y < 0.4f ? 1.07f : 0.74f), high * y + 0.05f), new Vector2(fat * (y < 0.4f ? 1.03f : 0.7f), high * y + 0.12f) }, sides, (_, _) => ConePen.Lava);
        if (lit) p.Lit(foot + new Vector3(0f, 1f, -fat - 0.6f), 1.9f, CityLooks.HomeFlameHigh);
    }

    public static void Kilns(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        float w = h.wide, d = h.deep, a = 4.3f, b = w - 4.1f;
        BottleKiln(p, new Vector3(2.1f, 0f, d * 0.5f), 1.95f, 8.2f, seed, true);
        BottleKiln(p, new Vector3(w - 2f, 0f, d * 0.55f), 1.8f, 6.9f, seed + 1, false);
        var f = new ConeWallForm { from = new Vector3(a, 0f, 0.6f), length = b - a, high = 3.1f, seed = seed, tones = ConePen.Clinkers, lineHigh = 2.9f };
        f.holes.Add(new ConeHole { at = (b - a) * 0.5f, wide = 3.6f, high = 2.6f, trim = ConePen.Warm, border = 0.22f });
        p.Wall(f);
        foreach (int side in new[] { 0, 1 }) p.Wall(new ConeWallForm { from = side == 0 ? new Vector3(a, 0f, d) : new Vector3(b, 0f, 0.6f), along = side == 0 ? Vector3.back : Vector3.forward, face = side == 0 ? Vector3.left : Vector3.right, length = d - 0.6f, high = 3.1f, seed = seed + side, tones = ConePen.Clinkers, stone = 1.4f, lineHigh = 2.9f });
        p.Cloth(ConePen.Fern, new Vector3(a - 0.4f, 3.2f, -0.6f), new Vector3(b + 0.4f, 3.2f, -0.6f), new Vector3(b + 0.4f, 4.6f, d), new Vector3(a - 0.4f, 4.6f, d), 0.12f, 8, 6, ConePen.TreeFern);
        for (float z = 1.2f; z < d; z += 1.6f) p.Bar(ConePen.Ohia, new Vector3(a, 3.1f + (z + 0.6f) / (d + 0.6f) * 1.3f, z), new Vector3(b, 3.1f + (z + 0.6f) / (d + 0.6f) * 1.3f, z), 0.13f, SolidShape.Round);
        p.In(() =>
        {
            p.Poly(ConePen.Clinker, Vector3.back, new Vector3(a, 0f, d - 0.12f), new Vector3(b, 0f, d - 0.12f), new Vector3(b, 4.6f, d - 0.12f), new Vector3(a, 4.6f, d - 0.12f));
            for (int k = 0; k < 8; k++) for (int i = 0; i < 5; i++) p.Poly(ConePen.Pick(ConePen.Ashes, seed, k * 5 + i, 8641), Vector3.up, new Vector3(Mathf.Lerp(a, b, i / 5f), 0.02f, 0.3f + (d - 0.3f) * k / 8f), new Vector3(Mathf.Lerp(a, b, (i + 1) / 5f), 0.02f, 0.3f + (d - 0.3f) * k / 8f), new Vector3(Mathf.Lerp(a, b, (i + 1) / 5f), 0.02f, 0.3f + (d - 0.3f) * (k + 1) / 8f), new Vector3(Mathf.Lerp(a, b, i / 5f), 0.02f, 0.3f + (d - 0.3f) * (k + 1) / 8f));
        });
        float x = (a + b) * 0.5f;
        r.Door(x, 3.6f, 2.6f, 0.6f, 0f);
        r.Threshold(new Vector3(x - 1.6f, 0f, 0.4f), new Vector3(x + 1.6f, 2.4f, 1.3f), 0.6f);
        r.Room(new Vector3(a + 0.75f, 0f, 1.3f), new Vector3(b - 0.75f, 2.4f, d - 0.5f));
        r.Block(SolidShape.Box, ConePen.Clinker, new Vector3(a, 0f, 0.6f), new Vector3(b, 3.6f, d));
        ConeWorkrooms.Pottery(p, h, seed, a, b);
    }

    public const float LoftStairWide = 1.1f, LoftStairRun = 3.6f;

    public static void Store(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        const float low = 3.1f, eaves = 5.3f;
        const int treads = 16;
        float w = h.wide, d = h.deep, t = 0.42f, x0 = t, x1 = w - t, foot = 2.4f, well = x0 + LoftStairWide + 0.08f, end = foot + LoftStairRun, wellFrom = 3.15f;
        var f = new ConeWallForm { length = w, high = low, seed = seed, tones = ConePen.Lavas, lineHigh = low - 0.2f };
        foreach (float s in new[] { 0.19f, 0.5f, 0.81f }) f.holes.Add(new ConeHole { at = w * s, wide = 2.6f, high = 2.55f, trim = s == 0.5f ? ConePen.Warm : ConePen.Rust, border = 0.2f });
        p.Wall(f);
        foreach (int side in new[] { 0, 1 }) p.Wall(new ConeWallForm { from = side == 0 ? new Vector3(0f, 0f, d) : new Vector3(w, 0f, 0f), along = side == 0 ? Vector3.back : Vector3.forward, face = side == 0 ? Vector3.left : Vector3.right, length = d, high = low, seed = seed + 3 + side, tones = ConePen.Lavas, stone = 1.4f, lineHigh = low - 0.2f });
        p.In(() =>
        {
            for (int i = 0; i < 9; i++) for (int k = 0; k < 7; k++) p.Poly(ConePen.Pick(ConePen.Lavas, seed, i * 9 + k, 8651), Vector3.up, new Vector3(Mathf.Lerp(x0, x1, i / 9f), 0.02f, 0.3f + (d - 0.4f) * k / 7f), new Vector3(Mathf.Lerp(x0, x1, (i + 1) / 9f), 0.02f, 0.3f + (d - 0.4f) * k / 7f), new Vector3(Mathf.Lerp(x0, x1, (i + 1) / 9f), 0.02f, 0.3f + (d - 0.4f) * (k + 1) / 7f), new Vector3(Mathf.Lerp(x0, x1, i / 9f), 0.02f, 0.3f + (d - 0.4f) * (k + 1) / 7f));
            p.Poly(ConePen.Clinker, Vector3.back, new Vector3(x0, 0f, d - 0.12f), new Vector3(x1, 0f, d - 0.12f), new Vector3(x1, low - 0.2f, d - 0.12f), new Vector3(x0, low - 0.2f, d - 0.12f));
            p.Steps(new Vector3(x0 + LoftStairWide * 0.5f + 0.01f, 0.02f, foot), Vector3.forward, low - 0.02f, treads, LoftStairRun, LoftStairWide, k => k % 4 == 1 ? CityLooks.TreeBark : ConePen.Ohia, 0.34f);
        });
        foreach (var (a, b, c, e) in new[] { (0f, 0f, w, wellFrom), (0f, end, w, d), (well, wellFrom, w, end) })
        {
            p.Poly(ConePen.Ohia, Vector3.down, new Vector3(a, low - 0.2f, b), new Vector3(c, low - 0.2f, b), new Vector3(c, low - 0.2f, e), new Vector3(a, low - 0.2f, e));
            int n = Mathf.Max(1, Mathf.RoundToInt((e - b) / 0.42f));
            for (int k = 0; k < n; k++) p.Poly(ConePen.Pick(new[] { CityLooks.Drift, CityLooks.WornPlank, CityLooks.Drift, ConePen.TreeFern }, seed, k, 8653), Vector3.up, new Vector3(a, low, Mathf.Lerp(b, e, (float)k / n)), new Vector3(c, low, Mathf.Lerp(b, e, (float)k / n)), new Vector3(c, low, Mathf.Lerp(b, e, (k + 1f) / n)), new Vector3(a, low, Mathf.Lerp(b, e, (k + 1f) / n)));
        }
        foreach (float x in new[] { 0.15f, w * 0.25f, w * 0.5f, w * 0.75f, w - 0.15f })
            foreach (float z in new[] { 0.15f, d - 0.3f })
            {
                p.Bar(ConePen.TreeFern, new Vector3(x, low, z), new Vector3(x, eaves + (z > 1f ? -0.2f : 0.2f), z), 0.2f, SolidShape.Round);
                p.Bar(ConePen.Ohia, new Vector3(x, eaves - 0.6f, z), new Vector3(x, eaves, z + (z > 1f ? -0.6f : 0.6f)), 0.1f);
            }
        foreach (float z in new[] { 0.15f, d - 0.3f }) p.Bar(ConePen.Ohia, new Vector3(-0.4f, eaves, z), new Vector3(w + 0.4f, eaves, z), 0.18f, SolidShape.Round);
        const int bays = 14;
        for (int side = 0; side < 2; side++)
            for (int k = 0; k < bays; k++)
                for (int c = 0; c < 4; c++)
                {
                    float xa = Mathf.Lerp(-0.7f, w + 0.7f, (float)k / bays), xb = Mathf.Lerp(-0.7f, w + 0.7f, (k + 1f) / bays), t0 = c / 4f, t1 = (c + 1.25f) / 4f, lift = 0.07f * (4 - c) * 0.3f + 0.05f * ConePen.U(seed, k * 9 + c, 8655);
                    Vector3 E(float x, float t) => Vector3.Lerp(new Vector3(x, eaves - 0.35f + 0.25f * Mathf.Pow(Mathf.Abs(x / w - 0.5f) * 2f, 3f), side == 0 ? -0.95f : d + 0.35f), new Vector3(x, eaves + 2.1f + 0.35f * Mathf.Pow(Mathf.Abs(x / w - 0.5f) * 2f, 3f), d * 0.45f), Mathf.Min(1f, t));
                    p.Both(ConePen.Pick(new[] { ConePen.Fern, ConePen.Fern, CityLooks.HomeGrey, CityLooks.HomeDark, ConePen.Fern }, seed, k * 9 + c, 8657), E(xa, t0) + Vector3.up * lift, E(xb, t0) + Vector3.up * lift, E(xb, t1), E(xa, t1));
                }
        p.Bar(ConePen.Ohia, new Vector3(-0.9f, eaves + 2.45f, d * 0.45f), new Vector3(w + 0.9f, eaves + 2.45f, d * 0.45f), 0.2f, SolidShape.Round);
        foreach (var (a, b) in new[] { (new Vector3(0.1f, low + 0.9f, 0.1f), new Vector3(w - 0.1f, low + 0.9f, 0.1f)), (new Vector3(0.1f, low + 0.9f, 0.1f), new Vector3(0.1f, low + 0.9f, d - 0.3f)), (new Vector3(w - 0.1f, low + 0.9f, 0.1f), new Vector3(w - 0.1f, low + 0.9f, d - 0.3f)), (new Vector3(well + 0.05f, low + 0.9f, wellFrom), new Vector3(well + 0.05f, low + 0.9f, end)), (new Vector3(0.1f, low + 0.9f, wellFrom), new Vector3(well + 0.05f, low + 0.9f, wellFrom)) }) p.Bar(ConePen.Ohia, a, b, 0.08f);
        p.Bar(ConePen.Ohia, new Vector3(well + 0.05f, low, wellFrom), new Vector3(well + 0.05f, low + 0.9f, wellFrom), 0.08f);
        p.Bar(ConePen.Ohia, new Vector3(well + 0.05f, low, end), new Vector3(well + 0.05f, low + 0.9f, end), 0.08f);
        for (int k = 0; k < 2; k++) p.Lantern(new Vector3(w * (0.345f + 0.31f * k), 2.2f, -0.55f), 0.3f, ConePen.Amber);
        for (int k = 0; k < 2; k++) p.Bar(ConePen.Ohia, new Vector3(w * (0.345f + 0.31f * k), 2.68f, 0f), new Vector3(w * (0.345f + 0.31f * k), 2.68f, -0.6f), 0.07f);
        r.Door(w * 0.5f, 2.6f, 2.5f, 0f, 0f);
        r.Threshold(new Vector3(w * 0.5f - 1.2f, 0f, 0f), new Vector3(w * 0.5f + 1.2f, 2.4f, 0.75f), 0f);
        r.Room(new Vector3(x0 + 0.3f, 0f, 0.75f), new Vector3(x1 - 0.3f, 2.4f, d - 0.4f));
        r.Block(SolidShape.Box, ConePen.Lava, Vector3.zero, new Vector3(w, low, d));
        r.Block(SolidShape.Prism, ConePen.Fern, new Vector3(-0.6f, eaves - 0.3f, -0.8f), new Vector3(w + 0.6f, eaves + 2.2f, d));
        ConeWorkrooms.Store(p, h, seed, low, well, end);
    }

    public static void Dome(ConePen p, Vector3 foot, float reach, float high, int seed, int sides, string crown)
    {
        const int rows = 8;
        Vector2 L(int j, float thick) { float u = 1.5708f * j / rows; return new Vector2(Mathf.Cos(u) * (reach - thick), Mathf.Sin(u) * (high - thick)); }
        Vector2[] Line(float thick) { var l = new Vector2[rows + 1]; for (int j = 0; j <= rows; j++) l[j] = L(j, thick); return l; }
        string Star(int i, int j) => j is > 1 and < 7 && (i + j * 2) % 5 == 0 && i % 2 == j % 2 ? ConePen.Pick(ConePen.Glasses, seed, i * 9 + j, 8661) : null;
        p.As(GrownShown.Whole, () => p.Lathe(foot, Line(0f), sides, (i, j) => Star(i, j) ?? (j == 7 ? crown : ConePen.Pick(ConePen.Pumices, seed, i * 9 + j, 8663))));
        p.As(GrownShown.Plain, () => p.Lathe(foot, new[] { L(0, 0f), L(3, 0f), L(5, 0f), L(8, 0f) }, 8, (i, j) => j == 2 ? crown : ConePen.Pumice));
        p.In(() => p.Lathe(foot, Line(0.35f), sides, (i, j) => Star(i, j) ?? ConePen.Pick(new[] { ConePen.Warm, ConePen.Warm, CityLooks.Travertine }, seed, i * 9 + j, 8665), 0f, 360f, true));
        p.Turned(foot + Vector3.up * (high - 0.05f), new[] { new Vector2(0.45f, 0f), new Vector2(0.4f, 0.25f), new Vector2(0.16f, 0.4f), new Vector2(0.26f, 0.62f), new Vector2(0f, 0.95f) }, 10, crown);
    }

    public static readonly Vector3 PoolLow = new(8.1f, 0f, 2.2f), PoolHigh = new(17.1f, 0f, 7f);
    public const float PoolDeep = 0.95f;

    public static void Bath(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        float w = h.wide, d = h.deep;
        const float high = 3.7f;
        var f = new ConeWallForm { length = w, high = high, seed = seed, tones = ConePen.Pumices, batter = 0.35f, bandLook = CityLooks.Indigo, band = high - 0.5f, stone = 1f, lineHigh = high };
        foreach (float x in new[] { 3.6f, 8.2f, 12.5f, 16.8f, 21.4f })
            f.holes.Add(x is 8.2f or 16.8f ? new ConeHole { at = x, sill = 1f, wide = 1.5f, high = 1.9f, glass = x < 10f ? ConePen.Blue : ConePen.Green, trim = CityLooks.Travertine } : new ConeHole { at = x, wide = x == 12.5f ? 2.6f : 1.5f, high = x == 12.5f ? 2.75f : 2.2f, trim = CityLooks.Travertine, border = 0.24f });
        p.Wall(f);
        foreach (int side in new[] { 0, 1 }) p.Wall(new ConeWallForm { from = side == 0 ? new Vector3(0f, 0f, d) : new Vector3(w, 0f, 0f), along = side == 0 ? Vector3.back : Vector3.forward, face = side == 0 ? Vector3.left : Vector3.right, length = d, high = high, seed = seed + 1 + side, tones = ConePen.Pumices, stone = 1.4f });
        var domes = new[] { (3.7f, 3.5f, 2.9f), (12.5f, 4.15f, 4.3f), (21.3f, 3.5f, 2.9f) };
        foreach (var (x, reach, up) in domes) Dome(p, new Vector3(x, high - 0.15f, 4.25f), reach, up, seed + (int)x, 24, x is > 10f and < 15f ? ConePen.Rust : ConePen.Clinker);
        for (int i = 0; i < 25; i++)
            for (int k = 0; k < 9; k++)
            {
                float xa = w * i / 25f, xb = w * (i + 1) / 25f, za = d * k / 9f, zb = d * (k + 1) / 9f, mx = (xa + xb) * 0.5f, mz = (za + zb) * 0.5f;
                bool under = Array.Exists(domes, q => new Vector2(mx - q.Item1, mz - 4.25f).magnitude < q.Item2 - 0.55f);
                if (under) continue;
                p.Poly(ConePen.Pick(ConePen.Pumices, seed, i * 9 + k, 8671), Vector3.up, new Vector3(xa, high, za), new Vector3(xb, high, za), new Vector3(xb, high, zb), new Vector3(xa, high, zb));
                p.In(() => p.Poly(ConePen.Warm, Vector3.down, new Vector3(xa, high - 0.02f, za), new Vector3(xb, high - 0.02f, za), new Vector3(xb, high - 0.02f, zb), new Vector3(xa, high - 0.02f, zb)));
            }
        p.In(() =>
        {
            p.Poly(ConePen.Clinker, Vector3.back, new Vector3(0.4f, 0f, d - 0.12f), new Vector3(w - 0.4f, 0f, d - 0.12f), new Vector3(w - 0.4f, high, d - 0.12f), new Vector3(0.4f, high, d - 0.12f));
            for (int i = 0; i < 28; i++)
                for (int k = 0; k < 10; k++)
                {
                    float xa = Mathf.Lerp(0.3f, w - 0.3f, i / 28f), xb = Mathf.Lerp(0.3f, w - 0.3f, (i + 1) / 28f), za = Mathf.Lerp(0.2f, d - 0.1f, k / 10f), zb = Mathf.Lerp(0.2f, d - 0.1f, (k + 1) / 10f), mx = (xa + xb) * 0.5f, mz = (za + zb) * 0.5f;
                    if (mx > PoolLow.x && mx < PoolHigh.x && mz > PoolLow.z && mz < PoolHigh.z) continue;
                    p.Poly(ConePen.Pick(new[] { CityLooks.Travertine, ConePen.Warm, ConePen.Pumice, CityLooks.Travertine }, seed, i * 11 + k, 8673), Vector3.up, new Vector3(xa, 0.02f, za), new Vector3(xb, 0.02f, za), new Vector3(xb, 0.02f, zb), new Vector3(xa, 0.02f, zb));
                }
        });
        ConeWorkrooms.Baths(p, seed);
        r.Door(12.5f, 2.6f, 2.6f, 0f, 0f);
        r.Threshold(new Vector3(11.3f, 0f, 0f), new Vector3(13.7f, 2.4f, 0.75f), 0f);
        r.Room(new Vector3(0.8f, 0f, 0.75f), new Vector3(w - 0.8f, 2.4f, d - 0.4f));
        r.Block(SolidShape.Box, ConePen.Pumice, Vector3.zero, new Vector3(w, high, d));
        foreach (var (x, reach, up) in domes) r.Block(SolidShape.Dome, ConePen.Pumice, new Vector3(x - reach, high, 4.25f - reach), new Vector3(x + reach, high + up, 4.25f + reach));
        _ = Smooth(0f);
    }
}
