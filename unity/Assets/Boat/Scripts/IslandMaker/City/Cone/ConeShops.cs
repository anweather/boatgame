using UnityEngine;
using static ConePen;

// The cone's shops and its inn, inside and at the front (ConeRooms).
public static class ConeShops
{
    internal static void ShopIn(ConePen p, ConeHome h, int seed)
    {
        float w = h.wide, d = h.deep;
        p.Moved(V(w * 0.62f, 0f, d * 0.5f), 0f, () =>
        {
            p.Block(Lava, V(-1.25f, 0f, -0.32f), V(1.25f, 0.9f, 0.32f), 0.04f, 0.04f, Ohia);
            Wares(p, h.trade, seed, -1f, 1f, 0.9f, 0f);
        });
        p.Moved(V(w - ConeHouseKit.Thick - 0.2f, 0f, d * 0.36f), 90f, () => ConeRooms.Shelf(p, 1.9f, seed + 3));
        p.Moved(V(w * 0.55f, 0f, d - 0.42f), 0f, () => { if (w > 9f) ConeRooms.Shelf(p, 3f, seed + 4); });
        if (h.trade == ConeTrade.Baker)
        {
            p.Turned(V(ConeHouseKit.Thick + 2.4f, 0f, d - 1.1f), new[] { new Vector2(0.95f, 0f), new Vector2(0.98f, 0.8f), new Vector2(0.75f, 1.5f), new Vector2(0.3f, 1.85f), new Vector2(0.25f, 2.5f) }, 16, Rust);
            p.Block(CityLooks.Soot, V(ConeHouseKit.Thick + 2.05f, 0.75f, d - 2.12f), V(ConeHouseKit.Thick + 2.75f, 1.2f, d - 1.9f));
            ConeTempleKit.Flames(p, V(ConeHouseKit.Thick + 2.4f, 0.78f, d - 2.16f), 0.2f, 0.3f, seed, 5);
            p.Lit(V(ConeHouseKit.Thick + 2.4f, 1f, d - 2.5f), 0.9f, CityLooks.HomeFlameHigh);
        }
    }

    static void Wares(ConePen p, ConeTrade trade, int seed, float from, float to, float y, float z)
    {
        int n = Mathf.RoundToInt((to - from) / 0.24f);
        for (int k = 0; k < n; k++)
        {
            var at = V(Mathf.Lerp(from, to, (k + 0.5f) / n), y, z + 0.09f * (k % 2 == 0 ? 1f : -1f));
            switch (trade)
            {
                case ConeTrade.Baker: p.r.Handled(HandWords.Bread, () => p.Solid(SolidShape.Dome, CityLooks.BreadCrust, at + V(0f, 0.08f, 0f), V(0.24f, 0.16f, 0.2f), 40f * k)); break;
                case ConeTrade.Knapper: p.Solid(SolidShape.Prism, ConePen.Obsidian, at + V(0f, 0.03f, 0f), V(0.07f, 0.32f, 0.03f), 20f * k, 82f); break;
                case ConeTrade.SulphurSeller: p.Solid(SolidShape.Cone, ConePen.Sulphur, at + V(0f, 0.12f, 0f), V(0.22f, 0.24f + 0.1f * U(seed, k, 8861), 0.22f), 40f * k); break;
                default: p.Bottle(at, 0.13f + 0.05f * U(seed, k, 8863), 0.24f + 0.26f * U(seed, k, 8865), ConePen.Glasses[(k + seed) % 5]); break;
            }
        }
    }

    public static void ShopFront(ConePen p, ConeHome h, int seed, float lo, float hi)
    {
        if (h.trade == ConeTrade.Innkeeper)
        {
            foreach (float x in new[] { h.wide * 0.19f, h.wide * 0.81f })
                p.Moved(V(x, 0f, -1.15f), 0f, () =>
                {
                    foreach (float z in new[] { -0.75f, 0.75f }) p.Block(ConePen.Sheen, V(-1f, 0f, z - 0.17f), V(1f, 0.42f, z + 0.17f), 0.03f, 0.02f, Ash);
                    p.Block(Lava, V(-0.7f, 0f, -0.2f), V(0.7f, 0.66f, 0.2f), 0.06f, 0.03f);
                    ConeRooms.Box(p, Ohia, 0f, 0.66f, 0f, 1.9f, 0.07f, 0.62f);
                    for (int k = 0; k < 6; k++) p.Bottle(V(-0.75f + 0.3f * k, 0.73f, 0.12f * (k % 2 == 0 ? 1f : -1f)), 0.1f, 0.14f + 0.12f * (k % 3 == 0 ? 1f : 0f), ConePen.Glasses[(k + seed) % 5], 6);
                });
            for (int k = 0; k < 6; k++) p.Lantern(V(Mathf.Lerp(lo + 0.6f, hi - 0.6f, k / 5f), 2f, -1.7f), 0.24f, k % 2 == 0 ? ConePen.Amber : ConePen.Ruby);
            return;
        }
        float mid = (lo + hi) * 0.5f, side = hi - 0.75f;
        p.Moved(V(side, 0f, -1.25f), 0f, () =>
        {
            for (int k = 0; k < 3; k++) p.Block(Lava, V(-0.6f, 0f, -0.45f + 0.3f * k), V(0.6f, 0.3f + 0.26f * k, -0.15f + 0.3f * k), 0.02f, 0.01f);
            for (int k = 0; k < 3; k++) Wares(p, h.trade, seed + k, -0.55f, 0.55f, 0.3f + 0.26f * k, -0.3f + 0.3f * k);
        });
        p.Lantern(V(mid, 1.98f, -1.5f), 0.26f, ConePen.Amber);
        string sign = h.trade switch { ConeTrade.Baker => CityLooks.BreadCrust, ConeTrade.Knapper => ConePen.Obsidian, ConeTrade.SulphurSeller => ConePen.Sulphur, _ => ConePen.Blue };
        p.Bar(Ohia, V(lo - 0.25f, 2.75f, 0.1f), V(lo - 0.25f, 2.75f, -1f), 0.08f);
        p.Block(Ohia, V(lo - 0.29f, 2.05f, -1f), V(lo - 0.21f, 2.65f, -0.35f));
        foreach (float s in new[] { -0.33f, -0.17f }) p.Block(sign, V(lo + s - 0.012f, 2.18f, -0.84f), V(lo + s + 0.012f, 2.52f, -0.51f), 0f, 0.1f);
    }

    internal static void Inn(ConePen p, ConeHome h, int seed)
    {
        float w = h.wide, d = h.deep;
        p.Moved(V(w * 0.52f, 0f, d - 1.55f), 0f, () =>
        {
            p.Block(Lava, V(-3f, 0f, -0.35f), V(3f, 1f, 0.35f), 0.04f, 0.05f, Ohia);
            for (int k = 0; k < 14; k++) p.Bottle(V(-2.8f + 0.42f * k, 1f, 0.05f), 0.12f, 0.2f + 0.16f * U(seed, k, 8871), ConePen.Glasses[k % 5], 6);
        });
        p.Moved(V(w * 0.52f, 0f, d - 0.35f), 0f, () =>
        {
            foreach (float y in new[] { 1.15f, 1.65f, 2.1f })
            {
                ConeRooms.Box(p, Ohia, 0f, y, 0f, 6f, 0.05f, 0.3f);
                for (int k = 0; k < 20; k++) if (k % 3 == 2) p.Jar(V(-2.8f + 0.29f * k, y + 0.05f, 0f), 0.16f, 0.17f, ConeRooms.Pots[(k + seed) % 4], 6); else p.Bottle(V(-2.8f + 0.29f * k, y + 0.05f, 0f), 0.12f, 0.26f, ConePen.Pick(ConePen.Glasses, seed, k + (int)(y * 20f)), 6);
            }
        });
        foreach (float x in new[] { w * 0.27f, w * 0.77f })
            p.Moved(V(x, 0f, 3.5f), 0f, () =>
            {
                p.Block(Lava, V(-0.7f, 0f, -0.25f), V(0.7f, 0.66f, 0.25f), 0.06f, 0.03f);
                ConeRooms.Box(p, Ohia, 0f, 0.66f, 0f, 2.1f, 0.08f, 0.85f);
                foreach (float z in new[] { -0.82f, 0.82f }) p.Block(ConePen.Sheen, V(-0.95f, 0f, z - 0.18f), V(0.95f, 0.42f, z + 0.18f), 0.03f, 0.02f, Ash);
                for (int k = 0; k < 8; k++) if (k % 2 == 0) p.Solid(SolidShape.Dome, ConeRooms.Pots[k % 4], V(-0.8f + 0.23f * k, 0.79f, 0.22f * (k % 4 == 0 ? 1f : -1f)), V(0.22f, 0.09f, 0.22f), 0f, 180f); else p.Bottle(V(-0.8f + 0.23f * k, 0.74f, 0.1f), 0.09f, 0.16f, ConePen.Glasses[(k + seed) % 5], 6);
                p.Lantern(V(0f, 1.9f, 0f), 0.3f, x < w * 0.5f ? ConePen.Amber : ConePen.Ruby);
                p.Bar(CityLooks.Rope, V(0f, 2.3f, 0f), V(0f, 2.5f, 0f), 0.03f);
            });
        for (int k = 0; k < 4; k++) { p.Lantern(V(w * 0.52f - 2.7f + 1.8f * k, 1.95f, d - 2.1f), 0.24f, ConePen.Glasses[(k + 2) % 5]); p.Bar(CityLooks.Rope, V(w * 0.52f - 2.7f + 1.8f * k, 2.25f, d - 2.1f), V(w * 0.52f - 2.7f + 1.8f * k, 2.5f, d - 2.1f), 0.03f); }
        for (int k = 0; k < 10; k++) p.Solid(SolidShape.Round, ConePen.Pick(new[] { Ohia, Rust, CityLooks.GourdSkin }, seed, k), V(w - ConeHouseKit.Thick - 0.12f, 1.2f + 0.3f * (k % 3), 1.6f + 0.35f * k), V(0.13f, 0.17f, 0.13f));
    }
}
