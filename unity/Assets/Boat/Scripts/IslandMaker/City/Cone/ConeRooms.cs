using System;
using UnityEngine;

// What stands inside the cone's buildings: in every home the stove dome in the back corner, a jar sunk in its block of lava, a standing table laid for as many as live there, a warm-rock bed for each, a bench in the wall, a mat, the trade's work and its tools on the wall, and one thing that is only theirs; in the shops their wares; in the great glasshouse its benches, pipes, sand, broken glass in heaps by colour and finished floats, so one sees how a float is made; in the forge the anvil and the quench tub; in the pottery the wheels and drying boards; in the lofts their goods; round the hot pool its steps, benches and sponges; and what lies on the roofs.
public static class ConeRooms
{
    const string Lava = ConePen.Lava, Ohia = ConePen.Ohia, Pumice = ConePen.Pumice, Clinker = ConePen.Clinker, Rust = ConePen.Rust, Ash = ConePen.Ash, Fern = ConePen.Fern;
    static readonly string[] Cloths = { CityLooks.Saffron, CityLooks.FlameDeep, CityLooks.Indigo, CityLooks.Madder, CityLooks.Linen };
    static readonly string[] Pots = { Rust, Ash, Clinker, ConePen.Warm };

    static float U(int seed, int k, int salt) => ConePen.U(seed, k, salt);

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static void Box(ConePen p, string look, float x, float y, float z, float wide, float high, float deep, float turn = 0f, float tip = 0f) => p.Solid(SolidShape.Box, look, V(x, y + high * 0.5f, z), V(wide, high, deep), turn, tip);

    public static void House(ConePen p, ConeHome h, int seed) => p.In(() =>
    {
        float w = h.wide, d = h.deep, wall = ConeHouseKit.Thick, x1 = w - wall;
        bool shop = ConeHouseKit.Shop(h), inn = h.trade == ConeTrade.Innkeeper;
        Stove(p, V(x1 - 0.72f, 0f, d - 0.98f), seed, h.own.Contains("stove shaped"));
        p.Block(Clinker, V(x1 - 1.02f, 1.9f, d - 0.72f), V(x1 - 0.42f, ConeHouseKit.Top - 0.3f, d - 0.2f), 0.03f, 0.03f);
        p.Moved(V(w * 0.5f - 0.35f, 0f, d - 0.52f), 0f, () => JarBlock(p, seed));
        float tx = w > 9f ? w * 0.6f : w * 0.63f, tz = inn ? d * 0.55f : d * 0.47f;
        if (inn) Inn(p, h, seed);
        else if (shop) ShopIn(p, h, seed);
        else
        {
            Mat(p, V(tx, 0.02f, tz + 0.1f), 2.3f, 1.7f, seed);
            Table(p, V(tx, 0f, tz), h.people, seed);
            p.Moved(V(x1 - 0.3f, 0f, 2.05f), 90f, () => WallBench(p, 1.9f, seed));
            p.Moved(V(x1 - 0.02f, 0f, 4.35f), 90f, () => Hung(p, h, seed));
            p.Moved(V(wall + StoreMid, 0f, 4.95f), 90f, () => Under(p, seed));
        }
        if (!inn) p.Moved(V(w > 9f ? w * 0.36f : wall + 1.95f, 0f, d - 0.55f), 0f, () => Work(p, h.trade, seed));
        p.Lantern(V(tx, 2.02f, tz), 0.24f, seed % 3 == 0 ? ConePen.Ruby : ConePen.Amber);
        p.Bar(CityLooks.Rope, V(tx, 2.32f, tz), V(tx, 2.5f, tz), 0.03f);
        p.Moved(V(wall + 0.34f, 0f, 1.32f), -90f, () => { if (!shop && !inn) Own(p, h, seed); });
        float up = ConeHouseKit.Storey, back = ConeHouseKit.SetBack(h);
        int beds = Mathf.Max(1, h.people) + (inn ? 2 : 0), across = Mathf.Max(1, Mathf.FloorToInt((x1 - wall - 1.75f) / 1.28f));
        for (int k = 0; k < beds; k++)
        {
            int row = k / across, col = k % across;
            float bx = x1 - 0.55f - 1.28f * col, bz = d - 1.35f - 2.35f * row;
            if (row == 0 && col == 0) bz -= 0.65f;
            if (bz - 1f < back + wall + 0.7f) continue;
            int number = k;
            p.Moved(V(bx, up, bz), 0f, () => Bed(p, seed + number, number >= 2 && !inn));
        }
        Mat(p, V(w * 0.55f, up + 0.012f, back + 2f), 1.7f, 1.2f, seed + 5);
        p.Moved(V(x1 - 0.3f, up, back + wall + 0.65f), 90f, () => Chest(p, seed));
        p.Moved(V(wall + 0.5f, up, d - 0.75f), 0f, () => Shelf(p, 0.9f, seed + 9));
        p.Lantern(V(w * 0.52f, up + 1.75f, d * 0.5f + 0.4f), 0.22f, ConePen.Pick(ConePen.Glasses, seed, 77));
        p.Bar(CityLooks.Rope, V(w * 0.52f, up + 2.05f, d * 0.5f + 0.4f), V(w * 0.52f, up + 2.3f, d * 0.5f + 0.4f), 0.03f);
    });

    const float StoreMid = 0.42f;

    public static void Stove(ConePen p, Vector3 foot, int seed, bool cone)
    {
        p.Block(Lava, foot + V(-0.68f, 0f, -0.6f), foot + V(0.68f, 0.42f, 0.7f), 0.03f, 0.03f, ConePen.Sheen);
        bool Mouth(int i, int j) => j == 0 && Mathf.Abs(Mathf.DeltaAngle(30f * i + 15f, 180f)) < 32f;
        var line = cone ? new[] { new Vector2(0.62f, 0.42f), new Vector2(0.42f, 0.95f), new Vector2(0.2f, 1.7f), new Vector2(0.14f, 1.66f), new Vector2(0.05f, 1.5f) } : new[] { new Vector2(0.6f, 0.42f), new Vector2(0.58f, 0.85f), new Vector2(0.42f, 1.2f), new Vector2(0.22f, 1.42f), new Vector2(0.2f, 2f) };
        p.Lathe(foot, line, 12, (i, j) => cone && j > 2 ? ConePen.Fire : ConePen.Pick(cone ? ConePen.Clinkers : ConePen.Rusts, seed, i * 5 + j, 8801), 0f, 360f, false, Mouth);
        p.Lathe(foot, new[] { new Vector2(0.45f, 0.44f), new Vector2(0.4f, 0.95f), new Vector2(0.02f, 1.1f) }, 12, (_, _) => CityLooks.Soot, 0f, 360f, true);
        ConeTempleKit.Flames(p, foot + V(0f, 0.46f, -0.12f), 0.3f, 0.42f, seed, 7);
        p.Lit(foot + V(0f, 0.85f, -0.85f), 0.8f, CityLooks.HomeFlameHigh);
        p.Jar(foot + V(-0.45f, 0.42f, -0.42f), 0.26f, 0.3f, Rust, 8);
    }

    public static void JarBlock(ConePen p, int seed)
    {
        p.Block(ConePen.Sheen, V(-0.42f, 0f, -0.36f), V(0.42f, 0.62f, 0.36f), 0.03f, 0.03f, Ash);
        p.Jar(V(0f, 0.5f, 0f), 0.44f, 0.34f, Pumice, 10);
        p.Turned(V(0f, 0.82f, 0f), new[] { new Vector2(0.2f, 0f), new Vector2(0.17f, 0.05f), new Vector2(0f, 0.08f) }, 9, Lava);
        p.Bottle(V(0.3f, 0.62f, 0.14f), 0.13f, 0.3f, ConePen.Pick(ConePen.Glasses, seed, 11));
        p.Solid(SolidShape.Dome, CityLooks.GourdSkin, V(-0.3f, 0.68f, 0.14f), V(0.2f, 0.1f, 0.2f), 0f, 180f);
    }

    public static void Table(ConePen p, Vector3 foot, int people, int seed)
    {
        p.Moved(foot, 0f, () =>
        {
            float half = people > 3 ? 0.85f : 0.65f;
            p.Block(Lava, V(-half * 0.55f, 0f, -0.2f), V(half * 0.55f, 0.88f, 0.2f), 0.05f, 0.02f);
            Box(p, Ohia, 0f, 0.88f, 0f, half * 2f, 0.07f, 0.72f);
            for (int k = 0; k < Mathf.Min(people, 5); k++)
            {
                float x = (k - (Mathf.Min(people, 5) - 1) * 0.5f) * (half * 1.6f / Mathf.Max(1, Mathf.Min(people, 5) - 1 + 1)), z = k % 2 == 0 ? -0.2f : 0.2f;
                p.r.Handled(HandWords.Cup, () => p.Solid(SolidShape.Dome, ConePen.Pick(Pots, seed, k), V(x, 0.985f, z), V(0.21f, 0.09f, 0.21f), 0f, 180f));
                p.Bottle(V(x + 0.16f, 0.95f, z), 0.07f, 0.13f, ConePen.Glasses[(seed + k) % 5], 6);
            }
            p.r.Handled(HandWords.Bread, () => p.Solid(SolidShape.Dome, CityLooks.BreadCrust, V(0f, 0.99f, 0f), V(0.34f, 0.17f, 0.26f), 30f));
            p.Bottle(V(half - 0.2f, 0.95f, 0.02f), 0.13f, 0.34f, ConePen.Pick(ConePen.Glasses, seed, 21));
        });
    }

    public static void Mat(ConePen p, Vector3 at, float wide, float deep, int seed)
    {
        string a = Cloths[seed % 5], b = Cloths[(seed + 2) % 5];
        for (int k = 0; k < 7; k++) p.Poly(k % 3 == 0 ? a : k % 3 == 1 ? CityLooks.Pandanus : b, Vector3.up, at + V(-wide * 0.5f + wide * k / 7f, 0.006f, -deep * 0.5f), at + V(-wide * 0.5f + wide * (k + 1) / 7f, 0.006f, -deep * 0.5f), at + V(-wide * 0.5f + wide * (k + 1) / 7f, 0.006f, deep * 0.5f), at + V(-wide * 0.5f + wide * k / 7f, 0.006f, deep * 0.5f));
    }

    public static void WallBench(ConePen p, float wide, int seed)
    {
        p.Block(ConePen.Sheen, V(-wide * 0.5f, 0f, -0.24f), V(wide * 0.5f, 0.43f, 0.28f), 0.02f, 0.02f, Ash);
        Box(p, Cloths[(seed + 1) % 5], -wide * 0.2f, 0.43f, 0f, wide * 0.45f, 0.06f, 0.42f);
        p.r.Rest(p.at + p.turn * V(-wide * 0.2f, 0.49f, -0.05f), KitRest.Bearing(p.turn, 180f), RestPose.Seat);
        Box(p, Cloths[(seed + 3) % 5], wide * 0.28f, 0.45f, 0.14f, 0.36f, 0.3f, 0.12f, 0f, 14f);
    }

    public static void Under(ConePen p, int seed)
    {
        for (int k = 0; k < 3; k++) p.Jar(V(-0.42f + 0.36f * k, 0f, 0f), 0.32f, 0.5f - 0.02f * k, ConePen.Pick(Pots, seed, k, 8811), 8);
        Box(p, CityLooks.WornPlank, 0.62f, 0f, 0f, 0.4f, 0.36f, 0.4f);
    }

    public static void Bed(ConePen p, int seed, bool small)
    {
        float l = small ? 1.45f : 1.95f, half = small ? 0.38f : 0.46f;
        p.Block(Lava, V(-half, 0f, -l * 0.5f), V(half, 0.36f, l * 0.5f), 0.02f, 0.02f, ConePen.Sheen);
        Box(p, Fern, 0f, 0.36f, 0f, half * 1.9f, 0.13f, l * 0.96f);
        Box(p, Cloths[seed % 5], 0f, 0.47f, -l * 0.14f, half * 1.96f, 0.05f, l * 0.62f);
        Box(p, Cloths[(seed + 3) % 5], 0f, 0.475f, l * 0.06f, half * 1.98f, 0.055f, 0.12f);
        p.Block(Pumice, V(-half * 0.6f, 0.49f, l * 0.5f - 0.3f), V(half * 0.6f, 0.6f, l * 0.5f - 0.08f), 0.02f, 0.03f);
        p.r.Rest(p.at + p.turn * V(0f, 0.5f, 0f), 0f, true);
    }

    public static void Chest(ConePen p, int seed)
    {
        Box(p, CityLooks.DarkWood, 0f, 0f, 0f, 0.95f, 0.44f, 0.46f);
        Box(p, Ohia, 0f, 0.44f, 0f, 1.02f, 0.07f, 0.52f);
        foreach (float s in new[] { -0.3f, 0.3f }) Box(p, ConePen.Obsidian, s, 0f, -0.22f, 0.06f, 0.52f, 0.06f);
        Box(p, Cloths[(seed + 2) % 5], 0.1f, 0.51f, 0f, 0.5f, 0.1f, 0.34f);
    }

    public static void Shelf(ConePen p, float wide, int seed)
    {
        foreach (float y in new[] { 0.5f, 1.05f, 1.6f })
        {
            Box(p, Ohia, 0f, y, 0f, wide, 0.045f, 0.32f);
            for (int k = 0; k < 4; k++)
            {
                float x = -wide * 0.38f + wide * 0.25f * k;
                if (U(seed, k + (int)(y * 40f), 8821) < 0.5f) p.Bottle(V(x, y + 0.045f, 0f), 0.13f, 0.2f + 0.18f * U(seed, k + (int)(y * 40f), 8823), ConePen.Pick(ConePen.Glasses, seed, k + (int)(y * 9f)), 6);
                else p.Jar(V(x, y + 0.045f, 0f), 0.18f, 0.2f, ConePen.Pick(Pots, seed, k + (int)(y * 9f)), 7);
            }
        }
        foreach (float x in new[] { -wide * 0.5f, wide * 0.5f }) Box(p, Ohia, x, 0f, 0.1f, 0.06f, 1.9f, 0.08f);
    }

    static void Rail(ConePen p, float wide, float high)
    {
        p.Bar(Ohia, V(-wide * 0.5f, high, -0.05f), V(wide * 0.5f, high, -0.05f), 0.06f);
    }

    public static void Hung(ConePen p, ConeHome h, int seed)
    {
        const float wide = 1.7f, high = 2f;
        Rail(p, wide, high);
        for (int k = 0; k < 6; k++)
        {
            float x = -0.7f + 0.28f * k, long_ = 0.5f + 0.35f * U(seed, k, 8831);
            var top = V(x, high - 0.05f, -0.08f);
            switch (h.trade)
            {
                case ConeTrade.Fisher or ConeTrade.Diver or ConeTrade.NetMaker:
                    p.Bar(k % 2 == 0 ? Ohia : CityLooks.Drift, top, top + V(0f, -0.95f, 0f), 0.035f);
                    p.Solid(SolidShape.Cone, ConePen.Obsidian, top + V(0f, -1.02f, 0f), V(0.07f, 0.2f, 0.07f), 0f, 180f);
                    break;
                case ConeTrade.Weaver or ConeTrade.Dyer:
                    p.Both(h.trade == ConeTrade.Dyer ? new[] { CityLooks.FlameDeep, CityLooks.Flame, CityLooks.Madder, CityLooks.FlameGold, CityLooks.FlameDeep, CityLooks.Saffron }[k] : Cloths[(seed + k) % 5], top + V(-0.12f, 0f, 0f), top + V(0.12f, 0f, 0f), top + V(0.11f, -0.5f - long_, 0f), top + V(-0.11f, -0.4f - long_, 0f));
                    break;
                case ConeTrade.Drummer:
                    p.Turned(top + V(0f, -0.45f, -0.06f), new[] { new Vector2(0.13f, 0f), new Vector2(0.15f, 0.12f), new Vector2(0.12f, 0.24f), new Vector2(0f, 0.24f) }, 9, k % 2 == 0 ? Rust : CityLooks.Linen);
                    break;
                case ConeTrade.Healer or ConeTrade.FernCutter or ConeTrade.SeedKeeper:
                    p.Solid(SolidShape.Cone, k % 2 == 0 ? CityLooks.Leaf : Fern, top + V(0f, -0.3f, 0f), V(0.2f, 0.5f, 0.2f));
                    break;
                case ConeTrade.FireKeeper or ConeTrade.MapDrawer or ConeTrade.Caller or ConeTrade.LampLighter:
                    p.Block(ConePen.Obsidian, top + V(-0.12f, -0.62f, -0.01f), top + V(0.12f, -0.08f, 0.04f));
                    p.Bar(Pumice, top + V(-0.06f, -0.55f, -0.02f), top + V(0.02f + 0.08f * U(seed, k, 8833), -0.2f, -0.02f), 0.03f);
                    break;
                case ConeTrade.GlassBlower or ConeTrade.BeadMaker or ConeTrade.VaneMaker or ConeTrade.ShipOwner or ConeTrade.Merchant or ConeTrade.BathKeeper:
                    p.Float(top, 0.1f + long_ * 0.6f, 0.16f + 0.08f * U(seed, k, 8835), ConePen.Glasses[(seed + k) % 5]);
                    break;
                default:
                    p.Bar(Ohia, top, top + V(0f, -0.55f, 0f), 0.04f);
                    p.Block(k % 2 == 0 ? Clinker : ConePen.Obsidian, top + V(-0.09f, -0.72f, -0.03f), top + V(0.09f, -0.55f, 0.03f));
                    break;
            }
        }
    }

    public static void Bench(ConePen p, float wide = 1.4f, float deep = 0.62f, float high = 0.78f)
    {
        Box(p, Ohia, 0f, high - 0.08f, 0f, wide, 0.08f, deep);
        foreach (float s in new[] { -1f, 1f }) Box(p, Lava, s * (wide * 0.5f - 0.14f), 0f, 0f, 0.2f, high - 0.08f, deep * 0.8f);
    }

    public static void Work(ConePen p, ConeTrade trade, int seed)
    {
        switch (trade)
        {
            case ConeTrade.Weaver or ConeTrade.Dyer or ConeTrade.NetMaker:
                foreach (float s in new[] { -0.62f, 0.62f }) Box(p, Ohia, s, 0f, 0.1f, 0.09f, 1.85f, 0.09f);
                foreach (float y in new[] { 0.4f, 1.8f }) Box(p, Ohia, 0f, y, 0.1f, 1.4f, 0.08f, 0.08f);
                for (int k = 0; k < 8; k++) p.Both(Cloths[(seed + k) % 5], V(-0.52f, 0.5f + 0.1f * k, 0.05f), V(0.52f, 0.5f + 0.1f * k, 0.05f), V(0.52f, 0.6f + 0.1f * k, 0.05f), V(-0.52f, 0.6f + 0.1f * k, 0.05f));
                for (int k = 0; k < 14; k++) Box(p, CityLooks.Linen, -0.5f + 0.077f * k, 1.3f, 0.05f, 0.012f, 0.52f, 0.012f);
                for (int k = 0; k < 4; k++) p.Ball(V(-0.5f + 0.32f * k, 0.12f, -0.18f), 0.22f, Cloths[(seed + k * 2) % 5]);
                break;
            case ConeTrade.Potter:
                Bench(p);
                for (int k = 0; k < 6; k++) p.Jar(V(-0.55f + 0.22f * k, 0.78f, 0.05f * (k % 2)), 0.18f, 0.18f + 0.03f * k, Pots[k % 4], 8);
                p.Turned(V(0f, 0f, -0.05f), new[] { new Vector2(0.3f, 0.1f), new Vector2(0.3f, 0.18f), new Vector2(0.05f, 0.2f), new Vector2(0.05f, 0.55f), new Vector2(0.2f, 0.56f), new Vector2(0f, 0.6f) }, 12, Pumice);
                break;
            case ConeTrade.Knapper:
                Bench(p, 1.3f);
                for (int k = 0; k < 7; k++) p.Solid(SolidShape.Pyramid, ConePen.Obsidian, V(-0.5f + 0.17f * k, 0.86f, 0f), V(0.09f, 0.02f + 0.16f * U(seed, k, 8841), 0.2f), 50f * k, 70f);
                p.Block(ConePen.Obsidian, V(-0.35f, 0f, -0.2f), V(0.25f, 0.45f, 0.2f), 0.1f, 0.08f);
                break;
            case ConeTrade.Drummer:
                p.Turned(V(0f, 0f, 0f), new[] { new Vector2(0.3f, 0f), new Vector2(0.52f, 0.3f), new Vector2(0.55f, 0.65f), new Vector2(0.46f, 0.85f) }, 14, Clinker);
                p.Turned(V(0f, 0.84f, 0f), new[] { new Vector2(0.49f, 0f), new Vector2(0.47f, 0.04f), new Vector2(0f, 0.045f) }, 14, CityLooks.Linen);
                break;
            case ConeTrade.FireKeeper or ConeTrade.MapDrawer or ConeTrade.Caller:
                Bench(p, 1.5f);
                for (int k = 0; k < 5; k++) Box(p, k % 2 == 0 ? CityLooks.Linen : CityLooks.Pandanus, -0.3f + 0.13f * k, 0.78f + 0.012f * k, 0f, 0.5f, 0.012f, 0.36f, 14f * k - 20f);
                p.Bottle(V(0.58f, 0.78f, 0.1f), 0.12f, 0.2f, ConePen.Blue);
                for (int k = 0; k < 4; k++) p.Bar(CityLooks.Pandanus, V(-0.6f, 0.06f + 0.11f * k, 0.12f), V(0.5f, 0.06f + 0.11f * k, 0.12f), 0.1f, SolidShape.Round);
                break;
            case ConeTrade.Merchant or ConeTrade.ShipOwner:
                Bench(p, 1.6f, 0.7f);
                Box(p, Ohia, 0f, 0.78f, 0f, 0.06f, 0.6f, 0.06f);
                Box(p, Ohia, 0f, 1.36f, 0f, 0.9f, 0.04f, 0.05f);
                foreach (float s in new[] { -0.42f, 0.42f })
                {
                    p.Bar(CityLooks.Rope, V(s, 1.36f, 0f), V(s, 0.98f, 0f), 0.015f);
                    p.Solid(SolidShape.Dome, ConePen.Amber, V(s, 0.95f, 0f), V(0.26f, 0.08f, 0.26f), 0f, 180f);
                }
                break;
            case ConeTrade.Healer or ConeTrade.SeedKeeper or ConeTrade.BathKeeper or ConeTrade.BottleSeller:
                Shelf(p, 1.5f, seed);
                break;
            default:
                Bench(p);
                for (int k = 0; k < 5; k++) p.Solid(k % 2 == 0 ? SolidShape.Box : SolidShape.Round, k % 2 == 0 ? Clinker : Ohia, V(-0.5f + 0.24f * k, 0.86f, 0.05f), V(0.09f, 0.16f, 0.28f), 40f * k);
                p.Jar(V(0.5f, 0.78f, 0f), 0.22f, 0.28f, Rust, 8);
                Box(p, CityLooks.WornPlank, 0.1f, 0f, 0f, 0.55f, 0.42f, 0.45f);
                break;
        }
    }

    static void Stand(ConePen p, float high = 0.7f) => p.Block(ConePen.Sheen, V(-0.28f, 0f, -0.24f), V(0.28f, high, 0.24f), 0.04f, 0.04f, Ash);

    public static void Own(ConePen p, ConeHome h, int seed)
    {
        string o = h.own;
        if (o.Contains("whale") || o.Contains("mirror") || o.Contains("bowl") || o.Contains("boat") || o.Contains("ship") || o.Contains("crystal") || o.Contains("lamp that") || o.Contains("feather") || o.Contains("drum") || o.Contains("seed from")) Stand(p);
        if (o.Contains("whale"))
        {
            p.Moved(V(0f, 0.95f, 0f), 60f, () =>
            {
                new Grown(p.r) { within = true, at = p.at, turn = p.turn }.Tube(new[] { V(0f, 0f, 0.42f), V(0f, 0.04f, 0.15f), V(0f, 0.02f, -0.15f), V(0f, 0.12f, -0.42f) }, t => 0.21f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.14f + 0.82f * (1f - t))) + 0.02f, 10, (_, _) => ConePen.Blue);
                p.Both(ConePen.Blue, V(-0.2f, 0.2f, -0.52f), V(0f, 0.1f, -0.38f), V(0.2f, 0.2f, -0.52f), V(0f, 0.17f, -0.46f));
            });
        }
        else if (o.Contains("mirror")) p.Lathe(V(0f, 1.15f, 0f), new[] { new Vector2(0.4f, -0.02f), new Vector2(0.42f, 0f), new Vector2(0.02f, 0.03f) }, 14, (_, _) => ConePen.Obsidian);
        else if (o.Contains("chair"))
        {
            foreach (float s in o.StartsWith("two") ? new[] { -0.45f, 0.45f } : new[] { 0f })
            {
                p.Block(Lava, V(s - 0.32f, 0f, -0.3f), V(s + 0.32f, 0.42f, 0.28f), 0.04f, 0.02f, Ash);
                p.Block(Lava, V(s - 0.32f, 0.42f, 0.12f), V(s + 0.32f, s < 0f ? 1.15f : 1f, 0.28f), 0.08f, 0.03f);
                Box(p, Cloths[(seed + (s > 0f ? 1 : 0)) % 5], s, 0.42f, -0.06f, 0.5f, 0.07f, 0.34f);
            }
        }
        else if (o.Contains("boat") || o.Contains("ship"))
        {
            p.Moved(V(0f, 0.76f, 0f), 75f, () =>
            {
                p.Block(o.Contains("iron") ? ConePen.Obsidian : Ohia, V(-0.12f, 0f, -0.36f), V(0.12f, 0.15f, 0.36f), -0.03f, -0.06f);
                p.Bar(CityLooks.DarkWood, V(0f, 0.1f, 0f), V(0f, 0.75f, 0f), 0.03f);
                p.Both(CityLooks.Linen, V(-0.24f, 0.28f, 0.02f), V(0.24f, 0.28f, 0.02f), V(0.2f, 0.66f, 0.05f), V(-0.2f, 0.66f, 0.05f));
            });
        }
        else if (o.Contains("bead"))
            for (int k = 0; k < 12; k++)
                for (int j = 0; j < 8; j++) p.Solid(SolidShape.Box, ConePen.Glasses[(k + j * 2 + seed) % 5], V(-0.55f + 0.1f * k, 2.25f - 0.15f * j - 0.03f * (k % 2), 0.35f), V(0.045f, 0.09f, 0.045f), 45f);
        else if (o.Contains("kid"))
        {
            p.Solid(SolidShape.Dome, CityLooks.Linen, V(0f, 0.16f, 0f), V(0.62f, 0.3f, 0.4f), 20f);
            p.Ball(V(0.32f, 0.16f, -0.12f), 0.22f, CityLooks.Linen);
            foreach (float s in new[] { -0.05f, 0.07f }) p.Solid(SolidShape.Cone, Lava, V(0.36f, 0.3f, -0.12f + s), V(0.05f, 0.13f, 0.05f));
        }
        else if (o.Contains("horn"))
        {
            Rail(p, 1.7f, 1.95f);
            for (int k = 0; k < 7; k++) p.r.Handled(HandWords.Horn, () => p.Solid(SolidShape.Cone, k % 2 == 0 ? CityLooks.Coral : CityLooks.OldCoral, V(-0.7f + 0.23f * k, 1.7f - 0.04f * k, 0f), V(0.09f + 0.03f * k, 0.25f + 0.07f * k, 0.09f + 0.03f * k), 0f, 180f));
        }
        else if (o.Contains("vane"))
        {
            Box(p, Ohia, 0f, 0f, 0f, 0.07f, 1.7f, 0.07f);
            for (int k = 0; k < 6; k++) p.Moved(V(0f, 1.55f, 0f), 60f * k, () => p.Both(ConePen.Glasses[k % 5], V(0.05f, 0f, 0f), V(0.5f, 0.12f, 0.1f), V(0.5f, -0.12f, 0.1f), V(0.05f, -0.05f, 0f)));
        }
        else if (o.Contains("stones") || o.Contains("wall that"))
            for (int k = 0; k < 24; k++) p.Block(ConePen.Pick(new[] { Lava, Rust, Pumice, ConePen.Sulphur, ConePen.Obsidian, CityLooks.Travertine, Clinker, Ash }, seed, k), V(-0.75f + 0.25f * (k % 6), 0.35f * (k / 6), 0.1f), V(-0.52f + 0.25f * (k % 6), 0.33f + 0.35f * (k / 6), 0.36f), 0.01f, 0.02f);
        else if (o.Contains("lamp") && !o.Contains("hanging"))
            for (int k = 0; k < 12; k++) p.Lantern(V(-0.6f + 0.24f * (k % 6), 0.5f + 0.62f * (k / 6), 0.1f), 0.19f, ConePen.Glasses[k % 5]);
        else if (o.Contains("mountain"))
            for (int k = 0; k < 10; k++)
            {
                float x = -0.66f + 0.32f * (k % 5), y = 1f + 0.55f * (k / 5);
                p.Both(CityLooks.Linen, V(x, y, 0.3f), V(x + 0.27f, y, 0.3f), V(x + 0.27f, y + 0.42f, 0.3f), V(x, y + 0.42f, 0.3f));
                p.Poly(Lava, Vector3.back, V(x + 0.03f, y + 0.06f, 0.285f), V(x + 0.24f, y + 0.06f, 0.285f), V(x + 0.15f, y + 0.24f, 0.285f), V(x + 0.11f, y + 0.24f, 0.285f));
            }
        else if (o.Contains("plumes"))
            for (int k = 0; k < 40; k++) p.Bar(k % 7 == 0 ? CityLooks.FlameDeep : Pumice, V(-0.78f + 0.17f * (k % 10), 0.9f + 0.36f * (k / 10), 0.3f), V(-0.72f + 0.17f * (k % 10) + 0.08f * U(seed, k, 8851), 1.18f + 0.36f * (k / 10), 0.3f), 0.025f);
        else if (o.Contains("hanging") || o.Contains("cloth in"))
        {
            for (int k = 0; k < 9; k++) p.Both(o.Contains("red") ? new[] { CityLooks.FlameDeep, CityLooks.Madder, CityLooks.Flame }[k % 3] : Mathf.Abs(k - 4) < 1 ? Lava : k % 2 == 0 ? CityLooks.Indigo : CityLooks.DarkWood, V(-0.72f + 0.16f * k, 0.6f, 0.3f), V(-0.56f + 0.16f * k, 0.6f, 0.3f), V(-0.56f + 0.16f * k, 2.1f, 0.3f), V(-0.72f + 0.16f * k, 2.1f, 0.3f));
            if (!o.Contains("red")) for (int k = 0; k < 14; k++) p.Solid(SolidShape.Box, CityLooks.Saffron, V(k % 2 == 0 ? -0.1f : 0.1f, 0.7f + 0.1f * k, 0.28f), V(0.04f, 0.05f, 0.02f));
        }
        else if (o.Contains("kite") || o.Contains("sail"))
        {
            p.Both(o.Contains("sail") ? CityLooks.Linen : CityLooks.Indigo, V(-0.75f, 1.6f, 0.2f), V(0f, 0.8f, 0.3f), V(0.75f, 1.7f, 0.2f), V(0f, 2.1f, 0.3f));
            p.Bar(Ohia, V(-0.75f, 1.6f, 0.18f), V(0.75f, 1.7f, 0.18f), 0.03f);
            p.Bar(Ohia, V(0f, 0.8f, 0.26f), V(0f, 2.1f, 0.26f), 0.03f);
        }
        else if (o.Contains("sponge")) for (int k = 0; k < 16; k++) p.Ball(V(-0.7f + 0.09f * k, 2f - 0.25f * Mathf.Sin(k * 0.4f), 0.2f), 0.14f + 0.05f * U(seed, k, 8853), CityLooks.Saffron, 6);
        else if (o.Contains("bottles")) Shelf(p, 1.6f, seed + 50);
        else if (o.Contains("window made"))
            for (int k = 0; k < 20; k++) p.Both(ConePen.Pick(ConePen.Glasses, seed, k), V(-0.6f + 0.24f * (k % 5), 0.9f + 0.28f * (k / 5), 0.32f), V(-0.38f + 0.24f * (k % 5), 0.92f + 0.28f * (k / 5), 0.32f), V(-0.4f + 0.24f * (k % 5), 1.16f + 0.28f * (k / 5), 0.32f), V(-0.61f + 0.24f * (k % 5), 1.13f + 0.28f * (k / 5), 0.32f));
        else if (o.Contains("drum")) p.r.Handled(HandWords.Drum, () => p.Turned(V(0f, 0.7f, 0f), new[] { new Vector2(0.2f, 0f), new Vector2(0.3f, 0.2f), new Vector2(0.24f, 0.4f), new Vector2(0f, 0.41f) }, 12, Clinker));
        else if (o.Contains("lamp that")) p.Lantern(V(0f, 0.7f, 0f), 0.42f, ConePen.Blue);
        else for (int k = 0; k < 4; k++) p.Jar(V(-0.2f + 0.14f * k, 0.7f, 0.05f * (k % 2)), 0.15f, 0.14f + 0.05f * k, Pots[k % 4], 8);
    }

    public static void OnRoof(ConePen p, ConeHome h, int seed, float front)
    {
        float w = h.wide, y = ConeHouseKit.Top;
        int kind = seed % 5;
        if (kind is 0 or 3)
        {
            foreach (float x in new[] { 0.45f, w - 0.45f }) foreach (float z in new[] { front + 0.5f, front + 3.4f }) p.Bar(Ohia, V(x, y, z), V(x, y + (z > front + 2f ? 2.45f : 2.2f), z), 0.1f, SolidShape.Round);
            p.Cloth(kind == 0 ? Fern : Cloths[seed % 5], V(0.2f, y + 2.2f, front + 0.3f), V(w - 0.2f, y + 2.2f, front + 0.3f), V(w - 0.2f, y + 2.5f, front + 3.7f), V(0.2f, y + 2.5f, front + 3.7f), 0.16f, 6, 4, kind == 0 ? ConePen.TreeFern : CityLooks.Linen);
            p.Moved(V(w * 0.4f, y, front + 1.2f), 0f, () => WallBench(p, 1.8f, seed));
            Table(p, V(w * 0.66f, y, front + 2.1f), 2, seed);
        }
        if (kind is 1 or 4)
        {
            p.Washing(V(0.5f, y + 1.9f, front + 1f), V(w - 0.5f, y + 1.9f, front + 1.6f), 0.18f, 6, seed);
            foreach (var at in new[] { V(0.5f, y, front + 1f), V(w - 0.5f, y, front + 1.6f) }) p.Bar(Ohia, at, at + V(0f, 1.95f, 0f), 0.08f, SolidShape.Round);
            for (int k = 0; k < 3; k++) p.Jar(V(0.6f + 0.5f * k, y, front + 2.6f), 0.4f, 0.55f, ConePen.Pick(Pots, seed, k), 8);
        }
        if (kind == 2)
        {
            for (int k = 0; k < 10; k++) p.Solid(SolidShape.Box, k % 3 == 0 ? CityLooks.OldThatch : Fern, V(1f + (k % 5) * (w - 2f) / 4f, y + 0.09f, front + 1f + 1.3f * (k / 5)), V(0.9f, 0.16f, 1f), 12f * (k % 3) - 10f);
            p.Bar(Ohia, V(0.55f, y + 0.1f, front + 3.2f), V(1.1f, y + 1.7f, front + 0.32f), 0.05f);
        }
        if (seed % 2 == 0) p.Clump(V(w * 0.8f, y + 0.72f, front + 0.55f), V(0.45f, 0.32f, 0.35f), seed, 0.6f);
        p.Jar(V(w * 0.8f, y, front + 0.55f), 0.5f, 0.55f, Rust, 8);
        for (int k = 0; k < 3; k++) p.Ball(V(0.55f + 0.32f * k, y + 0.62f + 0.05f * (k % 2), front + 0.14f), 0.2f, ConePen.Glasses[(seed + k) % 5], 6);
    }

    static void ShopIn(ConePen p, ConeHome h, int seed)
    {
        float w = h.wide, d = h.deep;
        p.Moved(V(w * 0.62f, 0f, d * 0.5f), 0f, () =>
        {
            p.Block(Lava, V(-1.25f, 0f, -0.32f), V(1.25f, 0.9f, 0.32f), 0.04f, 0.04f, Ohia);
            Wares(p, h.trade, seed, -1f, 1f, 0.9f, 0f);
        });
        p.Moved(V(w - ConeHouseKit.Thick - 0.2f, 0f, d * 0.36f), 90f, () => Shelf(p, 1.9f, seed + 3));
        p.Moved(V(w * 0.55f, 0f, d - 0.42f), 0f, () => { if (w > 9f) Shelf(p, 3f, seed + 4); });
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
                    Box(p, Ohia, 0f, 0.66f, 0f, 1.9f, 0.07f, 0.62f);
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

    static void Inn(ConePen p, ConeHome h, int seed)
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
                Box(p, Ohia, 0f, y, 0f, 6f, 0.05f, 0.3f);
                for (int k = 0; k < 20; k++) if (k % 3 == 2) p.Jar(V(-2.8f + 0.29f * k, y + 0.05f, 0f), 0.16f, 0.17f, Pots[(k + seed) % 4], 6); else p.Bottle(V(-2.8f + 0.29f * k, y + 0.05f, 0f), 0.12f, 0.26f, ConePen.Pick(ConePen.Glasses, seed, k + (int)(y * 20f)), 6);
            }
        });
        foreach (float x in new[] { w * 0.27f, w * 0.77f })
            p.Moved(V(x, 0f, 3.5f), 0f, () =>
            {
                p.Block(Lava, V(-0.7f, 0f, -0.25f), V(0.7f, 0.66f, 0.25f), 0.06f, 0.03f);
                Box(p, Ohia, 0f, 0.66f, 0f, 2.1f, 0.08f, 0.85f);
                foreach (float z in new[] { -0.82f, 0.82f }) p.Block(ConePen.Sheen, V(-0.95f, 0f, z - 0.18f), V(0.95f, 0.42f, z + 0.18f), 0.03f, 0.02f, Ash);
                for (int k = 0; k < 8; k++) if (k % 2 == 0) p.Solid(SolidShape.Dome, Pots[k % 4], V(-0.8f + 0.23f * k, 0.79f, 0.22f * (k % 4 == 0 ? 1f : -1f)), V(0.22f, 0.09f, 0.22f), 0f, 180f); else p.Bottle(V(-0.8f + 0.23f * k, 0.74f, 0.1f), 0.09f, 0.16f, ConePen.Glasses[(k + seed) % 5], 6);
                p.Lantern(V(0f, 1.9f, 0f), 0.3f, x < w * 0.5f ? ConePen.Amber : ConePen.Ruby);
                p.Bar(CityLooks.Rope, V(0f, 2.3f, 0f), V(0f, 2.5f, 0f), 0.03f);
            });
        for (int k = 0; k < 4; k++) { p.Lantern(V(w * 0.52f - 2.7f + 1.8f * k, 1.95f, d - 2.1f), 0.24f, ConePen.Glasses[(k + 2) % 5]); p.Bar(CityLooks.Rope, V(w * 0.52f - 2.7f + 1.8f * k, 2.25f, d - 2.1f), V(w * 0.52f - 2.7f + 1.8f * k, 2.5f, d - 2.1f), 0.03f); }
        for (int k = 0; k < 10; k++) p.Solid(SolidShape.Round, ConePen.Pick(new[] { Ohia, Rust, CityLooks.GourdSkin }, seed, k), V(w - ConeHouseKit.Thick - 0.12f, 1.2f + 0.3f * (k % 3), 1.6f + 0.35f * k), V(0.13f, 0.17f, 0.13f));
    }

    public static void Hut(ConePen p, ConeHome h, int seed, float x, float middle, float rx, float rz) => p.In(() =>
    {
        float back = middle + rz;
        p.Moved(V(x + rx * 0.52f, 0f, middle + rz * 0.42f), 0f, () => Stove(p, V(0f, 0f, 0f), seed, false));
        for (int k = 0; k < h.people; k++)
        {
            int number = k;
            if (k == 0) p.Moved(V(x - rx + 0.75f, 0f, middle + 0.12f), 8f, () => Bed(p, seed, false));
            else if (k == 1) p.Moved(V(x - 0.25f, 0f, back - 0.62f), 90f, () => Bed(p, seed + number, true));
            else p.Moved(V(x + rx - 0.6f, 0f, middle - 0.7f), 0f, () => Bed(p, seed + number, true));
        }
        if (h.people < 3)
        {
            p.Moved(V(x + rx - 0.55f, 0f, middle - rz * 0.3f), 90f, () =>
            {
                Bench(p, 0.95f, 0.5f, 0.75f);
                for (int k = 0; k < 3; k++) p.Bottle(V(-0.3f + 0.28f * k, 0.75f, 0f), 0.12f, 0.24f, ConePen.Glasses[(seed + k) % 5]);
            });
        }
        Mat(p, V(x, 0.02f, middle - 0.15f), 1.35f, 1.1f, seed);
        p.Lantern(V(x, 2.15f, middle + 0.3f), 0.22f, ConePen.Amber);
        p.Bar(CityLooks.Rope, V(x, 2.4f, middle + 0.3f), V(x, 3f, middle + 0.3f), 0.03f);
        p.Moved(V(x - rx * 0.2f, 1.1f, back - 0.35f), 0f, () =>
        {
            string o = h.own;
            if (o.Contains("jaw"))
            {
                foreach (float s in new[] { -1f, 1f }) p.Bar(CityLooks.Coral, V(0f, 1f, 0f), V(0.42f * s, 0.5f, -0.05f), 0.08f);
                for (int k = 0; k < 8; k++) p.Solid(SolidShape.Cone, CityLooks.Coral, V(-0.36f + 0.1f * k, 0.52f + 0.4f * (1f - Mathf.Abs(k - 3.5f) / 3.5f), -0.08f), V(0.05f, 0.12f, 0.05f), 0f, 180f);
            }
            else if (o.Contains("bell")) p.r.Handled(HandWords.Bell, () => p.Turned(V(0f, 0.3f, -0.1f), new[] { new Vector2(0.27f, 0f), new Vector2(0.2f, 0.15f), new Vector2(0.15f, 0.4f), new Vector2(0f, 0.46f) }, 12, CityLooks.SpringWater)); if (o.Contains("bell")) p.Bar(CityLooks.Rope, V(0f, 0.7f, -0.1f), V(0f, 1.6f, -0.3f), 0.04f);
            else if (o.Contains("net")) for (int k = 0; k < 9; k++) p.Ball(V(-0.6f + 0.15f * k, 0.8f - 0.22f * Mathf.Sin(k * 0.39f), -0.05f), 0.13f, ConePen.Blue, 6);
            else if (o.Contains("boat")) p.Block(Pumice, V(-0.3f, 0.1f, -0.12f), V(0.3f, 0.26f, 0.12f), -0.08f, -0.02f);
            else if (o.Contains("boots")) foreach (float s in new[] { -0.3f, -0.12f, 0.12f, 0.3f }) p.Block(CityLooks.Soot, V(s - 0.05f, -1.08f, -0.5f), V(s + 0.05f, -0.8f, -0.3f), 0f, 0.05f);
            else for (int k = 0; k < 6; k++) p.Solid(SolidShape.Cone, k % 2 == 0 ? CityLooks.Leaf : Fern, V(-0.45f + 0.18f * k, 0.7f, -0.05f), V(0.18f, 0.5f, 0.18f));
        });
    });

    public static void Glasshouse(ConePen p, ConeHome h, int seed, float x, float fx, float fz, float fat) => p.In(() =>
    {
        float w = h.wide, d = h.deep;
        foreach (float s in new[] { -1f, 1f })
            p.Moved(V(x + s * 4.35f, 0f, fz - 2.1f), s * 14f, () =>
            {
                foreach (float e in new[] { -0.55f, 0.55f }) p.Bar(Ohia, V(e, 0.62f, -0.5f), V(e, 0.62f, 0.75f), 0.09f);
                p.Block(Ohia, V(-0.5f, 0.42f, -0.35f), V(0.5f, 0.5f, 0.25f));
                foreach (float e in new[] { -0.5f, 0.5f }) foreach (float z in new[] { -0.4f, 0.65f }) Box(p, Ohia, e, 0f, z, 0.1f, 0.6f, 0.1f);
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
        p.Moved(V(w - 2.6f, 0f, d - 2f), -50f, () => { Shelf(p, 2.4f, seed + 6); });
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
                Box(p, Ohia, x, y, d - 2.6f, 0.5f, 0.05f, 3.6f);
                for (int k = 0; k < 9; k++) p.Jar(V(x, y + 0.05f, d - 4.2f + 0.4f * k), 0.24f + 0.08f * U(seed, k + j * 9, 8901), 0.26f + 0.14f * U(seed, k + j * 9, 8903), side == 0 ? Rust : Pots[(k + j) % 4], 8);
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
        Box(p, Fern, at.x, at.y + 0.5f, at.z, 0.82f, 0.06f, 0.64f);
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
                p.Moved(V(x, 0f, 6.9f), 0f, () => WallBench(p, 3f, seed + (int)x));
                p.Turned(V(x, 0f, 4.2f), new[] { new Vector2(1.1f, 0f), new Vector2(1.15f, 0.55f), new Vector2(0.95f, 0.55f), new Vector2(0.9f, 0.4f) }, 18, Rust);
                p.Turned(V(x, 0.42f, 4.2f), new[] { new Vector2(0.92f, 0f), new Vector2(0f, 0.01f) }, 18, CityLooks.SpringWater);
                p.Lantern(V(x, 2.7f, 4.2f), 0.4f, x < 10f ? ConePen.Blue : ConePen.Green);
                p.Bar(CityLooks.Rope, V(x, 3.2f, 4.2f), V(x, 5.8f, 4.2f), 0.03f);
            }
            for (int k = 0; k < 8; k++) p.Jar(V(1.3f + 0.42f * k, 0f, 7.9f), 0.34f, 0.5f, Pots[k % 4], 8);
            for (int k = 0; k < 6; k++) Box(p, Cloths[k % 5], 18.6f + 0.55f * k, 0f, 7.85f, 0.42f, 0.12f + 0.09f * (k % 3), 0.34f);
            for (int k = 0; k < 5; k++) p.Lantern(V(8.6f + 2f * k, 0.06f, 7.45f), 0.26f, ConePen.Glasses[k]);
            p.Lantern(V(12.5f, 3.6f, 4.4f), 0.6f, ConePen.Amber);
            p.Bar(CityLooks.Rope, V(12.5f, 4.4f, 4.4f), V(12.5f, 7.6f, 4.4f), 0.04f);
            p.Lit(V(12.5f, 1.4f, 4.4f), 1.4f, ConePen.Clear);
        });
    }
}
