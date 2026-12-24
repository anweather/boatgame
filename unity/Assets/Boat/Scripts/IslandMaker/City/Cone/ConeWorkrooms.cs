using UnityEngine;
using static ConePen;

// Where the cone works and bathes (ConeRooms): the glass house, the forge, the pottery, the drying loft, the baths.
public static class ConeWorkrooms
{
    public static void Glasshouse(ConePen p, ConeHome h, int seed, float x, float fx, float fz, float fat) => p.In(() =>
    {
        float w = h.wide, d = h.deep;
        foreach (float s in new[] { -1f, 1f })
            p.Moved(V(x + s * 4.35f, 0f, fz - 2.1f), s * 14f, () =>
            {
                foreach (float e in new[] { -0.55f, 0.55f }) p.Bar(Ohia, V(e, 0.62f, -0.5f), V(e, 0.62f, 0.75f), 0.09f);
                p.Block(Ohia, V(-0.5f, 0.42f, -0.35f), V(0.5f, 0.5f, 0.25f));
                foreach (float e in new[] { -0.5f, 0.5f }) foreach (float z in new[] { -0.4f, 0.65f }) ConeRooms.Box(p, Ohia, e, 0f, z, 0.1f, 0.6f, 0.1f);
                p.Bar(ConePen.Obsidian, V(-1.1f, 0.68f, 0.45f), V(0.7f, 0.68f, 0.45f), 0.04f);
                p.Turned(V(-1.15f, 0.55f, 0.45f), new[] { new Vector2(0f, -0.08f), new Vector2(0.17f, 0.03f), new Vector2(0.2f, 0.15f), new Vector2(0.1f, 0.28f), new Vector2(0f, 0.3f) }, 10, s > 0f ? ConePen.Fire : ConePen.Amber);
            });
        for (int k = 0; k < 9; k++) p.Bar(ConePen.Obsidian, V(1.05f + 0.02f * k, 0f, 4.6f + 0.22f * k), V(0.92f, 1.55f, 4.6f + 0.22f * k), 0.035f);
        p.Bar(Ohia, V(1f, 1.45f, 4.4f), V(1f, 1.45f, 6.6f), 0.07f);
        for (int k = 0; k < 5; k++)
        {
            var at = V(w - 1.75f, 0f, 2.2f + 1.05f * k);
            string g = ConePen.Glasses[k];
            p.Block(Lava, at + V(-0.5f, 0f, -0.48f), at + V(0.6f, 0.5f, 0.48f), 0.02f, 0.02f);
            for (int i = 0; i < 12; i++) p.Solid(SolidShape.Pyramid, g, at + V(-0.32f + 0.7f * U(seed, k * 20 + i, 8881), 0.5f + 0.24f * U(seed, k * 20 + i, 8883), -0.32f + 0.64f * U(seed, k * 20 + i, 8885)), V(0.2f, 0.2f, 0.14f), 70f * i, 50f * i);
        }
        p.Solid(SolidShape.Cone, CityLooks.Linen, V(2.3f, 0.45f, 2.3f), V(2f, 0.95f, 1.7f));
        p.Bar(Ohia, V(2.9f, 0.4f, 1.9f), V(3.4f, 1.3f, 1.5f), 0.05f);
        p.Moved(V(1.95f, 0f, d - 2.6f), 60f, () =>
        {
            p.Block(Rust, V(-1f, 0f, -0.6f), V(1f, 1.25f, 0.6f), 0.05f, 0.05f);
            p.Block(CityLooks.Soot, V(-0.6f, 0.4f, -0.64f), V(0.6f, 0.95f, -0.5f));
            for (int k = 0; k < 4; k++) p.Bottle(V(-0.42f + 0.28f * k, 0.42f, -0.66f), 0.16f, 0.34f, ConePen.Glasses[k]);
        });
        p.Moved(V(w - 2.6f, 0f, d - 2f), -50f, () => { ConeRooms.Shelf(p, 2.4f, seed + 6); });
        for (int k = 0; k < 11; k++)
        {
            float t = k / 10f, a = Mathf.PI * (0.16f + 0.68f * t);
            p.Float(V(x - Mathf.Cos(a) * 5.6f, 2.1f + Mathf.Sin(a) * 4.4f, 2.1f), 0.25f, 0.36f + 0.22f * U(seed, k, 8887), ConePen.Glasses[(k * 2 + seed) % 5], k % 3 == 0);
        }
        p.Ball(V(x - 4.6f, 0.62f, 1.75f), 1.2f, ConePen.Green, 16);
        p.Block(Ohia, V(x - 5f, 0f, 1.35f), V(x - 4.2f, 0.16f, 2.15f));
        _ = (fx, fat);
    });

    public static void Forge(ConePen p, ConeHome h, int seed, float x, float fx, float fz, float fat) => p.In(() =>
    {
        float w = h.wide, d = h.deep;
        p.Solid(SolidShape.Round, ConePen.TreeFern, V(x - 0.9f, 0.3f, d * 0.42f), V(0.7f, 0.6f, 0.7f));
        p.Block(ConePen.Obsidian, V(x - 1.35f, 0.6f, d * 0.42f - 0.2f), V(x - 0.45f, 0.88f, d * 0.42f + 0.2f), 0.08f, 0.03f);
        p.Solid(SolidShape.Cone, ConePen.Obsidian, V(x - 1.5f, 0.76f, d * 0.42f), V(0.2f, 0.42f, 0.2f), 0f, 0f, 90f);
        p.Bar(ConePen.Fire, V(x - 0.75f, 0.91f, d * 0.42f), V(x - 0.35f, 0.91f, d * 0.42f + 0.05f), 0.05f);
        p.Turned(V(x - 2.6f, 0f, d * 0.36f), new[] { new Vector2(0.42f, 0f), new Vector2(0.46f, 0.62f), new Vector2(0.4f, 0.62f), new Vector2(0.4f, 0.5f) }, 12, Ohia);
        p.Turned(V(x - 2.6f, 0.5f, d * 0.36f), new[] { new Vector2(0.4f, 0f), new Vector2(0f, 0.01f) }, 12, CityLooks.SpringWater);
        for (int k = 0; k < 9; k++) p.Bar(k % 3 == 0 ? Ohia : ConePen.Obsidian, V(1.25f, 1.9f, 4.4f + 0.42f * k), V(1.25f, 1.1f + 0.3f * U(seed, k, 8891), 4.4f + 0.42f * k), 0.05f);
        p.Bar(Ohia, V(1.2f, 1.95f, 4.2f), V(1.2f, 1.95f, 8f), 0.07f);
        for (int k = 0; k < 7; k++) p.Bar(ConePen.Obsidian, V(w - 1.2f, 0.08f + 0.09f * (k / 3), 2f + 0.14f * (k % 3)), V(w - 1.9f, 0.08f + 0.09f * (k / 3), 4.4f + 0.14f * (k % 3)), 0.08f);
        p.Solid(SolidShape.Dome, CityLooks.Soot, V(1.7f, 0.35f, d - 2.2f), V(1.5f, 0.9f, 1.5f));
        p.Moved(V(fx - fat - 0.55f, 0.55f, fz), 0f, () => { p.Block(CityLooks.Tarred, V(-0.45f, 0f, -0.3f), V(0.45f, 0.4f, 0.3f), 0f, 0f); p.Block(Ohia, V(-0.55f, 0.4f, -0.36f), V(0.5f, 0.47f, 0.36f)); });
        for (int k = 0; k < 5; k++) p.Bar(ConePen.Obsidian, V(w - 1.45f, 1.7f, 5f + 0.45f * k), V(w - 1.45f, 1.35f, 5f + 0.45f * k), 0.09f);
    });

    public static void Pottery(ConePen p, ConeHome h, int seed, float a, float b) => p.In(() =>
    {
        float mid = (a + b) * 0.5f, d = h.deep;
        foreach (float s in new[] { -1f, 1f })
            p.Moved(V(mid + s * 1.25f, 0f, 4.6f), 0f, () =>
            {
                p.Turned(V(0f, 0f, 0f), new[] { new Vector2(0.48f, 0.12f), new Vector2(0.48f, 0.22f), new Vector2(0.08f, 0.24f), new Vector2(0.08f, 0.68f), new Vector2(0.27f, 0.7f), new Vector2(0.27f, 0.75f), new Vector2(0f, 0.76f) }, 14, Pumice);
                p.Jar(V(0f, 0.76f, 0f), 0.34f, 0.36f + 0.14f * s, CityLooks.LavaRust, 12);
                p.Block(ConePen.Sheen, V(-0.3f, 0f, 0.62f), V(0.3f, 0.48f, 0.98f), 0.03f, 0.03f);
            });
        for (int side = 0; side < 2; side++)
            for (int j = 0; j < 3; j++)
            {
                float x = side == 0 ? a + 0.72f : b - 0.72f, y = 0.5f + 0.6f * j;
                ConeRooms.Box(p, Ohia, x, y, d - 2.6f, 0.5f, 0.05f, 3.6f);
                for (int k = 0; k < 9; k++) p.Jar(V(x, y + 0.05f, d - 4.2f + 0.4f * k), 0.24f + 0.08f * U(seed, k + j * 9, 8901), 0.26f + 0.14f * U(seed, k + j * 9, 8903), side == 0 ? Rust : ConeRooms.Pots[(k + j) % 4], 8);
            }
        for (int k = 0; k < 6; k++) p.Solid(SolidShape.Dome, k < 3 ? Rust : Clinker, V(mid - 0.7f + 0.28f * k, 0.16f + 0.2f * (k / 4), d - 0.8f), V(0.5f, 0.4f, 0.42f), 30f * k);
        p.Jar(V(mid + 1.45f, 0f, d - 0.95f), 1.05f, 1.75f, Ash, 16);
        p.Lantern(V(mid, 2.4f, 2.4f), 0.28f, ConePen.Amber);
        p.Bar(CityLooks.Rope, V(mid, 2.78f, 2.4f), V(mid, 3.6f, 2.4f), 0.03f);
    });

    public static void Store(ConePen p, ConeHome h, int seed, float low, float well, float end)
    {
        float w = h.wide, d = h.deep;
        bool fish = h.trade == ConeTrade.Fisher;
        p.In(() =>
        {
            if (fish)
            {
                p.Block(Lava, V(w * 0.62f, 0f, 3.4f), V(w - 1f, 0.86f, 4.4f), 0.04f, 0.04f, ConePen.Obsidian);
                for (int k = 0; k < 4; k++) Tuna(p, V(w * 0.66f + 0.75f * k, 0.98f, 3.9f), 0.85f, 80f + 8f * k, 0f);
                for (int k = 0; k < 5; k++) Tuna(p, V(w * 0.42f + 1.15f * k, 1.62f, d - 1.8f), 1.1f + (k == 2 ? 0.75f : 0f), 0f, 90f);
                p.Bar(Ohia, V(w * 0.38f, 2.6f, d - 1.8f), V(w - 0.6f, 2.6f, d - 1.8f), 0.12f, SolidShape.Round);
                for (int k = 0; k < 3; k++) p.Turned(V(w * 0.4f + 0.95f * k, 0f, 6f), new[] { new Vector2(0.4f, 0f), new Vector2(0.44f, 0.6f), new Vector2(0.38f, 0.6f), new Vector2(0.38f, 0.5f), new Vector2(0f, 0.51f) }, 12, Ohia);
            }
            else
            {
                for (int k = 0; k < 12; k++)
                {
                    var at = V(w * 0.38f + 1.15f * (k % 6), 0.78f * (k / 6) * (k % 6 % 2 == 0 ? 1f : 1f), d - 1.2f);
                    Crate(p, at, seed + k);
                }
                for (int k = 0; k < 7; k++) Block(p, V(w - 1.4f - 0.05f * k, 0.36f * (k / 3), 2.6f + 0.85f * (k % 3)), seed + k);
                for (int k = 0; k < 4; k++) Crate(p, V(w * 0.62f, 0f, 3.1f + 0.95f * k), seed + 20 + k);
            }
            p.Lantern(V(w * 0.5f, 2.15f, d * 0.45f), 0.3f, ConePen.Amber);
        });
        p.As(GrownShown.Whole, () =>
        {
            if (fish)
                for (int row = 0; row < 3; row++)
                {
                    float z = 1.3f + 2.4f * row;
                    p.Bar(Ohia, V(well + 0.6f, low + 1.95f, z), V(w - 0.4f, low + 1.95f, z), 0.08f, SolidShape.Round);
                    for (int k = 0; k < 17; k++)
                    {
                        float x = well + 0.8f + (w - well - 1.5f) * k / 16f;
                        p.Both(k % 4 == 0 ? CityLooks.Madder : CityLooks.Stockfish, V(x - 0.13f, low + 1.92f, z), V(x + 0.13f, low + 1.92f, z), V(x + 0.09f, low + 1.15f, z + 0.03f), V(x - 0.07f, low + 1.05f, z + 0.03f));
                    }
                }
            else
                for (int k = 0; k < 26; k++) Block(p, V(well + 0.9f + 0.95f * (k % 9) + 0.1f * U(seed, k, 8911), low + 0.37f * (k / 18), 1.3f + 1.75f * (k / 9 % 2) + (k > 17 ? 0.6f : 0f)), seed + k);
        });
        _ = end;
    }

    static void Block(ConePen p, Vector3 at, int seed) => p.Block(ConePen.Pick(ConePen.Pumices, seed, 1), at + V(-0.38f, 0f, -0.33f), at + V(0.38f, 0.36f, 0.33f), 0.04f * U(seed, 2, 8913), 0.05f * U(seed, 3, 8913));

    public static void Crate(ConePen p, Vector3 at, int seed)
    {
        p.Block(CityLooks.WornPlank, at + V(-0.45f, 0f, -0.36f), at + V(0.45f, 0.5f, 0.36f));
        ConeRooms.Box(p, Fern, at.x, at.y + 0.5f, at.z, 0.82f, 0.06f, 0.64f);
        for (int k = 0; k < 6; k++) p.Bottle(at + V(-0.3f + 0.3f * (k % 3), 0.42f, -0.15f + 0.3f * (k / 3)), 0.17f, 0.36f, ConePen.Pick(ConePen.Glasses, seed, k), 6);
    }

    public static void Tuna(ConePen p, Vector3 middle, float long_, float turn, float tip)
    {
        var by = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(tip, 0f, 0f);
        Vector3 P(float y, float z) => middle + by * new Vector3(0f, y * long_, z * long_);
        new Grown(p.r) { within = p.within, at = p.at, turn = p.turn, shown = p.shown }.Tube(new[] { P(0f, -0.5f), P(0.01f, -0.3f), P(0.02f, 0f), P(0f, 0.3f), P(0f, 0.44f) }, t => long_ * (0.02f + 0.14f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.06f + 0.92f * Mathf.Pow(t, 0.8f)))), 8, (i, _) => i is 1 or 2 or 3 ? CityLooks.Indigo : i is 0 or 4 ? ConePen.Sheen : CityLooks.Coral);
        p.Both(CityLooks.Indigo, P(0f, 0.42f), P(0.17f, 0.56f), P(0f, 0.49f), P(-0.17f, 0.56f));
        p.Both(CityLooks.Saffron, P(0.11f, 0.05f), P(0.25f, 0.16f), P(0.1f, 0.14f));
    }

    public static void Baths(ConePen p, int seed)
    {
        Vector3 a = ConeWorkKit.PoolLow, b = ConeWorkKit.PoolHigh;
        const float deep = ConeWorkKit.PoolDeep;
        p.In(() =>
        {
            p.Poly(CityLooks.Travertine, Vector3.up, V(a.x, -deep, a.z), V(b.x, -deep, a.z), V(b.x, -deep, b.z), V(a.x, -deep, b.z));
            foreach (var (c, e, n) in new[] { (V(a.x, 0f, a.z), V(b.x, 0f, a.z), Vector3.forward), (V(a.x, 0f, b.z), V(b.x, 0f, b.z), Vector3.back), (V(a.x, 0f, a.z), V(a.x, 0f, b.z), Vector3.right), (V(b.x, 0f, a.z), V(b.x, 0f, b.z), Vector3.left) })
                p.Poly(CityLooks.Travertine, n, c + V(0f, -deep, 0f), e + V(0f, -deep, 0f), e + V(0f, 0.06f, 0f), c + V(0f, 0.06f, 0f));
            p.Poly(CityLooks.SpringWater, Vector3.up, V(a.x, -0.16f, a.z), V(b.x, -0.16f, a.z), V(b.x, -0.16f, b.z), V(a.x, -0.16f, b.z));
            for (int k = 0; k < 3; k++) p.Block(ConePen.Warm, V(a.x + 3.2f, -deep, a.z + 0.36f * k), V(b.x - 3.2f, -0.22f - 0.24f * k, a.z + 0.36f * (k + 1)));
            foreach (float x in new[] { 4.6f, 20.6f })
            {
                p.Moved(V(x, 0f, 6.9f), 0f, () => ConeRooms.WallBench(p, 3f, seed + (int)x));
                p.Turned(V(x, 0f, 4.2f), new[] { new Vector2(1.1f, 0f), new Vector2(1.15f, 0.55f), new Vector2(0.95f, 0.55f), new Vector2(0.9f, 0.4f) }, 18, Rust);
                p.Turned(V(x, 0.42f, 4.2f), new[] { new Vector2(0.92f, 0f), new Vector2(0f, 0.01f) }, 18, CityLooks.SpringWater);
                p.Lantern(V(x, 2.7f, 4.2f), 0.4f, x < 10f ? ConePen.Blue : ConePen.Green);
                p.Bar(CityLooks.Rope, V(x, 3.2f, 4.2f), V(x, 5.8f, 4.2f), 0.03f);
            }
            for (int k = 0; k < 8; k++) p.Jar(V(1.3f + 0.42f * k, 0f, 7.9f), 0.34f, 0.5f, ConeRooms.Pots[k % 4], 8);
            for (int k = 0; k < 6; k++) ConeRooms.Box(p, ConeRooms.Cloths[k % 5], 18.6f + 0.55f * k, 0f, 7.85f, 0.42f, 0.12f + 0.09f * (k % 3), 0.34f);
            for (int k = 0; k < 5; k++) p.Lantern(V(8.6f + 2f * k, 0.06f, 7.45f), 0.26f, ConePen.Glasses[k]);
            p.Lantern(V(12.5f, 3.6f, 4.4f), 0.6f, ConePen.Amber);
            p.Bar(CityLooks.Rope, V(12.5f, 4.4f, 4.4f), V(12.5f, 7.6f, 4.4f), 0.04f);
            p.Lit(V(12.5f, 1.4f, 4.4f), 1.4f, ConePen.Clear);
        });
    }
}
