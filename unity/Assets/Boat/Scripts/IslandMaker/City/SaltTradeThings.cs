using System;
using UnityEngine;
using static SaltThings;

// What a trade of the white salt city works with in its room, a method a trade.
public static class SaltTradeThings
{
    static void Upright(KitRecipe k, float x, float z, float high, float thick = 0.07f) => SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, high, z), thick);

    public static Action<KitRecipe> Trade(string trade, int seed) => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        switch (trade)
        {
            case "scales":
                ScalesWork(k);
                break;
            case "weights":
                WeightsWork(k);
                break;
            case "loom":
                LoomWork(k);
                break;
            case "ropes":
                RopesWork(k);
                break;
            case "panes":
                for (int i = 0; i < 7; i++) k.Add(SolidShape.Box, i % 3 == 0 ? Glass : SaltParts.Gypsum, new Vector3(-0.75f + 0.12f * i, 0.42f, 0.16f + 0.03f * i), new Vector3(0.025f, 0.8f, 0.52f), Quaternion.Euler(0f, 0f, -8f));
                for (int i = 0; i < 3; i++) SaltParts.Lantern(k, new Vector3(0.3f + 0.3f * i, 0.2f, 0.4f - 0.1f * i), 0.32f, false);
                break;
            case "feathers":
                FeathersWork(seed, k);
                break;
            case "crystals":
                CrystalsWork(k);
                break;
            case "yokes":
                for (int i = 0; i < 4; i++) SaltParts.Jar(k, new Vector3(-0.75f + 0.5f * i, 0f, 0.3f), 0.44f, 0.6f, i % 2 == 0 ? Rose : Old, 10, SaltParts.Blue);
                foreach (float x in new[] { -0.5f, 0.4f }) SaltParts.Bar(k, Palm, new Vector3(x, 0.05f, 0.62f), new Vector3(x + 0.2f, 1.6f, 0.06f), 0.06f);
                break;
            case "carvings":
                CarvingsWork(k);
                break;
            case "pan map":
                PanMapWork(k);
                break;
            case "brine clock":
                BrineClockWork(k);
                break;
            case "dates":
                DatesWork(seed, k);
                break;
            case "barge":
                BargeWork(k);
                break;
            case "drums":
                DrumsWork(k);
                break;
            case "loaves":
                LoavesWork(k);
                break;
            case "tiles":
                TilesWork(k);
                break;
            case "rakes":
                RakesWork(k);
                break;
            case "shrimp":
                ShrimpWork(k);
                break;
            case "nets":
                NetsWork(seed, k);
                break;
            case "stilts":
                StiltsWork(k);
                break;
            case "vats":
                VatsWork(k);
                break;
            default: throw new ArgumentException($"no such trade: {trade}");
        }
    };

    static void ScalesWork(KitRecipe k)
    {
        Upright(k, 0f, 0.42f, 1.85f, 0.1f);
        Box(k, Block, -0.24f, 0f, 0.2f, 0.24f, 0.18f, 0.64f);
        SaltParts.Bar(k, Palm, new Vector3(-0.78f, 1.72f, 0.42f), new Vector3(0.78f, 1.84f, 0.42f), 0.06f);
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s * 0.72f, y = 1.78f + s * 0.055f;
            foreach (float o in new[] { -0.15f, 0.15f }) SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, y, 0.42f), new Vector3(x + o, y - 0.85f, 0.42f), 0.015f);
            k.Add(SolidShape.Smooth, CityLooks.OchreBoard, new Vector3(x, y - 0.88f, 0.42f), new Vector3(0.44f, 0.05f, 0.44f), Id);
            if (s < 0f) SaltParts.Cone(k, new Vector3(x, y - 0.86f, 0.42f), 0.36f, 0.22f);
            else for (int i = 0; i < 3; i++) Box(k, i == 1 ? Old : Pillar, x - 0.16f + 0.1f * i, y - 0.86f, 0.34f, x - 0.08f + 0.1f * i, y - 0.72f + 0.03f * i, 0.5f);
        }
    }

    static void WeightsWork(KitRecipe k)
    {
        for (int i = 0; i < 7; i++)
        {
            float s = 0.12f + 0.055f * i, x = -0.95f + i * (0.13f + 0.026f * i);
            Box(k, i % 2 == 0 ? Pillar : Old, x, 0f, 0.1f, x + s, s, 0.1f + s);
            Box(k, Deep, x + s * 0.3f, s * 0.35f, 0.1f + s, x + s * 0.7f, s * 0.65f, 0.105f + s);
        }
    }

    static void LoomWork(KitRecipe k)
    {
        foreach (float x in new[] { -0.75f, 0.75f })
        {
            Upright(k, x, 0.1f, 1.75f, 0.09f);
            Upright(k, x, 0.8f, 0.7f, 0.08f);
            SaltParts.Bar(k, Palm, new Vector3(x, 0.62f, 0.05f), new Vector3(x, 0.62f, 0.85f), 0.07f);
        }
        foreach (var (y, z) in new[] { (1.65f, 0.12f), (0.64f, 0.8f) }) SaltParts.Bar(k, Grey, new Vector3(-0.82f, y, z), new Vector3(0.82f, y, z), 0.09f);
        for (int i = 0; i < 12; i++) SaltParts.Slat(k, i % 4 == 0 ? Rose : Linen, new Vector3(-0.6f + 0.109f * i, 1.62f, 0.13f), new Vector3(-0.6f + 0.109f * i, 0.67f, 0.78f), 0.05f, 0.012f, Vector3.back);
        SaltParts.Slat(k, Deep, new Vector3(0f, 1.0f, 0.565f), new Vector3(0f, 0.67f, 0.79f), 1.28f, 0.02f, Vector3.back);
        SaltParts.Slat(k, Pink, new Vector3(0f, 1.05f, 0.53f), new Vector3(0f, 0.96f, 0.6f), 1.28f, 0.03f, Vector3.back);
        SaltParts.Bar(k, Palm, new Vector3(-0.7f, 1.22f, 0.42f), new Vector3(0.7f, 1.22f, 0.42f), 0.045f);
    }

    static void RopesWork(KitRecipe k)
    {
        for (int i = 0; i < 5; i++)
            for (int c = 0; c < 2 + i % 2; c++) k.Add(SolidShape.Smooth, c % 2 == 0 ? CityLooks.Rope : Frond, new Vector3(-0.8f + 0.4f * i, 0.07f + 0.13f * c, 0.34f), new Vector3(0.42f - 0.05f * c, 0.12f, 0.42f - 0.05f * c), Id);
        Upright(k, -0.95f, 0.1f, 1.5f);
        Upright(k, 0.95f, 0.1f, 1.5f);
        for (int i = 0; i < 3; i++) SaltParts.Bar(k, CityLooks.Rope, new Vector3(-0.95f, 0.8f + 0.3f * i, 0.12f), new Vector3(0.95f, 0.86f + 0.27f * i, 0.12f), 0.035f);
    }

    static void FeathersWork(int seed, KitRecipe k)
    {
        Upright(k, -0.7f, 0.1f, 1.3f);
        Upright(k, 0.7f, 0.1f, 1.3f);
        SaltParts.Bar(k, Grey, new Vector3(-0.75f, 1.25f, 0.1f), new Vector3(0.75f, 1.25f, 0.1f), 0.05f);
        for (int i = 0; i < 11; i++) SaltParts.Slat(k, i % 3 == 0 ? Deep : Pink, new Vector3(-0.62f + 0.124f * i, 1.22f, 0.12f), new Vector3(-0.62f + 0.124f * i + 0.03f, 0.62f + 0.12f * U(seed, i, 8327), 0.16f), 0.07f, 0.01f, Vector3.back);
        SaltParts.Basket(k, new Vector3(0f, 0f, 0.42f), 0.6f, 0.36f, Pink, seed);
    }

    static void CrystalsWork(KitRecipe k)
    {
        for (int i = 0; i < 5; i++)
        {
            float x = -0.8f + 0.4f * i, high = 0.4f + 0.12f * (i % 3);
            k.Add(SolidShape.Smooth, Glass, new Vector3(x, high * 0.5f, 0.3f), new Vector3(0.32f, high, 0.32f), Id);
            SaltParts.Bar(k, Palm, new Vector3(x - 0.2f, high + 0.02f, 0.3f), new Vector3(x + 0.2f, high + 0.02f, 0.3f), 0.03f);
            SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, high + 0.45f, 0.3f), new Vector3(x, high, 0.3f), 0.012f);
            for (int c = 0; c < 4; c++) k.Add(SolidShape.Box, c % 2 == 0 ? Pillar : Pink, new Vector3(x + 0.03f * (c - 1.5f), high + 0.14f + 0.08f * c, 0.3f + 0.02f * c), Vector3.one * (0.13f - 0.02f * c), Quaternion.Euler(35f * c, 45f + 30f * c, 20f));
        }
    }

    static void CarvingsWork(KitRecipe k)
    {
        Box(k, Palm, -0.85f, 0.62f, 0.05f, 0.85f, 0.67f, 0.6f);
        foreach (float x in new[] { -0.7f, 0.7f }) Box(k, Block, x - 0.12f, 0f, 0.12f, x + 0.12f, 0.62f, 0.5f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.62f + 0.4f * i;
            k.Add(SolidShape.Dome, Pillar, new Vector3(x, 0.77f, 0.32f), new Vector3(0.26f, 0.2f, 0.17f), Id);
            SaltParts.Bar(k, Pillar, new Vector3(x + 0.09f, 0.8f, 0.32f), new Vector3(x + 0.16f, 0.98f, 0.32f), 0.05f);
            k.Add(SolidShape.Round, i == 2 ? Pink : Pillar, new Vector3(x + 0.18f, 0.99f, 0.32f), new Vector3(0.09f, 0.08f, 0.08f), Id);
        }
        Box(k, Old, -0.3f, 0f, 0.1f, 0.25f, 0.5f, 0.5f);
        for (int i = 0; i < 9; i++) Box(k, Pillar, -0.8f + 0.19f * i, 0f, 0.65f + 0.06f * (i % 3), -0.74f + 0.19f * i, 0.04f, 0.7f + 0.06f * (i % 3));
    }

    static void PanMapWork(KitRecipe k)
    {
        Box(k, Palm, -0.8f, 0.5f, 0.02f, 0.8f, 0.56f, 0.98f);
        foreach (float x in new[] { -0.65f, 0.65f }) Box(k, Block, x - 0.12f, 0f, 0.2f, x + 0.12f, 0.5f, 0.8f);
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 3; j++)
            {
                float x = -0.74f + 0.3f * i, z = 0.07f + 0.3f * j;
                Box(k, SaltParts.Pans[(i * 2 + j) % 4], x, 0.56f, z, x + 0.26f, 0.575f, z + 0.26f);
                Box(k, Pillar, x + 0.26f, 0.56f, z - 0.02f, x + 0.3f, 0.6f, z + 0.28f);
            }
        Box(k, Pillar, -0.1f, 0.57f, 0.4f, 0.02f, 0.72f, 0.52f);
    }

    static void BrineClockWork(KitRecipe k)
    {
        foreach (float x in new[] { -0.4f, 0.4f }) Upright(k, x, 0.2f, 1.35f);
        for (int i = 0; i < 3; i++)
        {
            float y = 1.2f - 0.42f * i, z = 0.2f + 0.16f * i;
            Box(k, Pillar, -0.34f, y, z - 0.17f, 0.34f, y + 0.1f, z + 0.17f);
            Box(k, SaltParts.Pans[1 + i], -0.29f, y + 0.09f, z - 0.12f, 0.29f, y + 0.103f, z + 0.12f);
            SaltParts.Bar(k, Palm, new Vector3(-0.44f, y - 0.03f, z), new Vector3(0.44f, y - 0.03f, z), 0.05f);
        }
        k.Add(SolidShape.Box, SaltParts.Gypsum, new Vector3(0.56f, 0.8f, 0.2f), new Vector3(0.2f, 0.95f, 0.03f), Id);
        for (int i = 0; i < 7; i++) Box(k, Deep, 0.5f, 0.42f + 0.12f * i, 0.18f, 0.62f, 0.435f + 0.12f * i, 0.222f);
    }

    static void DatesWork(int seed, KitRecipe k)
    {
        for (int i = 0; i < 3; i++) SaltParts.Basket(k, new Vector3(-0.65f + 0.65f * i, 0f, 0.36f), 0.58f, 0.34f + 0.06f * i, CityLooks.DarkWood, seed + i);
        Upright(k, -0.95f, 0.08f, 1.9f);
        Upright(k, 0.95f, 0.08f, 1.9f);
        SaltParts.Bar(k, Grey, new Vector3(-1f, 1.85f, 0.1f), new Vector3(1f, 1.85f, 0.1f), 0.06f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.7f + 0.46f * i;
            SaltParts.Bar(k, CityLooks.OchreBoard, new Vector3(x, 1.84f, 0.14f), new Vector3(x + 0.04f, 1.45f, 0.18f), 0.03f);
            k.Add(SolidShape.Cone, CityLooks.DarkWood, new Vector3(x + 0.04f, 1.34f, 0.18f), new Vector3(0.24f, 0.5f, 0.2f), Quaternion.Euler(180f, 0f, 0f));
        }
    }

    static void BargeWork(KitRecipe k)
    {
        Box(k, Palm, -0.7f, 0.66f, 0.05f, 0.7f, 0.72f, 0.5f);
        foreach (float x in new[] { -0.55f, 0.55f }) Box(k, Block, x - 0.1f, 0f, 0.12f, x + 0.1f, 0.66f, 0.45f);
        for (int i = 0; i < 5; i++) Box(k, i == 2 ? Pink : Palm, -0.42f + 0.02f * i, 0.76f + 0.035f * i, 0.27f - 0.05f - 0.016f * i, 0.42f + 0.02f * i, 0.795f + 0.035f * i, 0.27f + 0.05f + 0.016f * i);
        SaltParts.Bar(k, Palm, new Vector3(0f, 0.8f, 0.27f), new Vector3(0.05f, 1.55f, 0.27f), 0.025f);
        k.Add(SolidShape.Prism, Linen, new Vector3(-0.12f, 1.24f, 0.27f), new Vector3(0.6f, 0.62f, 0.015f), Quaternion.Euler(0f, 0f, -14f));
    }

    static void DrumsWork(KitRecipe k)
    {
        foreach (var (x, w, h) in new[] { (-0.62f, 0.5f, 0.62f), (0.02f, 0.4f, 0.44f), (0.55f, 0.34f, 0.8f) })
        {
            k.Add(SolidShape.Smooth, Palm, new Vector3(x, h * 0.5f, 0.32f), new Vector3(w, h, w), Id);
            k.Add(SolidShape.Smooth, Linen, new Vector3(x, h + 0.01f, 0.32f), new Vector3(w * 0.96f, 0.03f, w * 0.96f), Id);
            k.Add(SolidShape.Smooth, Deep, new Vector3(x, h * 0.72f, 0.32f), new Vector3(w * 1.03f, 0.07f, w * 1.03f), Id);
        }
    }

    static void LoavesWork(KitRecipe k)
    {
        Box(k, Palm, -0.9f, 0.7f, 0.05f, 0.9f, 0.76f, 0.65f);
        foreach (float x in new[] { -0.7f, 0.7f }) Box(k, Block, x - 0.12f, 0f, 0.12f, x + 0.12f, 0.7f, 0.55f);
        for (int i = 0; i < 9; i++) SmallThings.Loaf(new Grown(k) { shown = GrownShown.Whole, within = k.Within }, new Vector3(-0.72f + 0.29f * (i % 5) + (i > 4 ? 0.14f : 0f), 0.76f + (i > 4 ? 0.09f : 0f), 0.2f + 0.26f * (i % 2)), new Vector3(0.27f, 0.12f, 0.24f), CityLooks.OchreBoard, 25f * i);
        SaltParts.Jar(k, new Vector3(-0.25f, 0f, 0.35f), 0.5f, 0.6f, Pillar);
    }

    static void TilesWork(KitRecipe k)
    {
        for (int i = 0; i < 6; i++)
            for (int j = 0; j < 3; j++) Box(k, (i + j) % 3 == 0 ? Pillar : Rose, -0.78f + 0.27f * i, 0.01f, 0.1f + 0.27f * j, -0.55f + 0.27f * i, 0.04f, 0.33f + 0.27f * j);
        for (int i = 0; i < 5; i++) Box(k, Rose, 0.5f, 0.04f + 0.05f * i, 0.62f, 0.74f, 0.08f + 0.05f * i, 0.86f);
    }

    static void RakesWork(KitRecipe k)
    {
        for (int i = 0; i < 4; i++)
        {
            float x = -0.6f + 0.4f * i;
            SaltParts.Bar(k, Grey, new Vector3(x, 0.05f, 0.42f), new Vector3(x + 0.08f, 2f, 0.05f), 0.045f);
            Box(k, i % 2 == 0 ? Palm : Pillar, x - 0.2f, 0f, 0.38f, x + 0.2f, 0.13f, 0.44f);
        }
    }

    static void ShrimpWork(KitRecipe k)
    {
        Upright(k, -0.8f, 0.1f, 1.25f);
        Upright(k, 0.8f, 0.1f, 1.25f);
        for (int row = 0; row < 3; row++)
        {
            float y = 0.4f + 0.38f * row;
            Box(k, CityLooks.Plait, -0.84f, y, 0.02f, 0.84f, y + 0.025f, 0.52f);
            Box(k, row == 1 ? Deep : Pink, -0.7f, y + 0.024f, 0.08f, 0.68f, y + 0.05f, 0.46f);
        }
    }

    static void NetsWork(int seed, KitRecipe k)
    {
        Upright(k, -0.85f, 0.1f, 1.7f);
        Upright(k, 0.85f, 0.1f, 1.7f);
        SaltParts.Bar(k, Grey, new Vector3(-0.9f, 1.65f, 0.1f), new Vector3(0.9f, 1.65f, 0.1f), 0.06f);
        for (int i = 0; i < 9; i++) SaltParts.Bar(k, CityLooks.Net, new Vector3(-0.8f + 0.2f * i, 1.63f, 0.12f), new Vector3(-0.72f + 0.18f * i, 0.5f + 0.2f * (i % 2), 0.2f), 0.02f);
        for (int i = 0; i < 4; i++) SaltParts.Bar(k, CityLooks.Net, new Vector3(-0.8f, 0.7f + 0.25f * i, 0.16f), new Vector3(0.8f, 0.78f + 0.23f * i, 0.16f), 0.018f);
        SaltParts.Basket(k, new Vector3(0.3f, 0f, 0.42f), 0.55f, 0.35f, CityLooks.Net, seed);
    }

    static void StiltsWork(KitRecipe k)
    {
        foreach (float x in new[] { -0.4f, -0.16f, 0.2f, 0.4f })
        {
            SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.4f), new Vector3(x, 1.7f, 0.06f), 0.05f);
            Box(k, Deep, x - 0.05f, 0.42f, 0.28f, x + 0.05f, 0.5f, 0.5f);
        }
    }

    static void VatsWork(KitRecipe k)
    {
        foreach (var (x, full) in new[] { (-0.62f, Deep), (0.02f, Pink), (0.64f, Rose) })
        {
            k.Add(SolidShape.Smooth, Old, new Vector3(x, 0.3f, 0.36f), new Vector3(0.58f, 0.6f, 0.58f), Id);
            k.Add(SolidShape.Smooth, full, new Vector3(x, 0.602f, 0.36f), new Vector3(0.48f, 0.02f, 0.48f), Id);
        }
        SaltParts.Bar(k, Palm, new Vector3(-0.5f, 0.5f, 0.3f), new Vector3(-0.2f, 1.4f, 0.12f), 0.05f);
    }
}
