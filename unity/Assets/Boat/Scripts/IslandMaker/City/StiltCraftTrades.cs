using UnityEngine;
using static StiltThings;

// The benches of the stilt quarter's trades that make things of wax, cloth, bark and shell (StiltTrades.Work): candles, honey, the loom, bark, rope, dye, baskets, lime, the midwife's, letters, seedlings, strung shells.
public static class StiltCraftTrades
{
    internal static KitRecipe CandlesDipped(int seed)
    {
        var r = StiltThings.New("candles being dipped", 1.8f, 0.72f, seed);
        foreach (float x in new[] { 0.06f, 1.74f }) Bar(r, Mangrove, V(x, 0f, 0.5f), V(x, 1.7f, 0.5f), 0.065f);
        foreach (float y in new[] { 1.62f, 1.05f })
            foreach (float z in new[] { 0.42f, 0.58f })
            {
                Bar(r, Grey, V(0f, y, z), V(1.8f, y, z), 0.035f);
                for (int k = 0; k < 13; k++)
                {
                    float l = 0.17f + 0.13f * U(seed, k + (int)(y * 40f + z * 90f), 7231);
                    Bar(r, Rope, V(0.16f + 0.122f * k, y, z), V(0.16f + 0.122f * k, y - 0.09f, z), 0.01f);
                    r.Add(SolidShape.Round, U(seed, k, 7233) < 0.8f ? Wax : CityLooks.Linen, V(0.16f + 0.122f * k, y - 0.09f - l * 0.5f, z), V(0.045f, l, 0.045f), Quaternion.identity);
                }
            }
        StiltThings.Pot(r, V(0.42f, 0f, 0.28f), 0.46f, 0.44f, CityLooks.Soot, seed);
        StiltThings.Disc(r, Wax, V(0.42f, 0.43f, 0.28f), 0.22f, 0.015f);
        StiltParts.Basket(r, V(1.02f, 0f, 0.26f), 0.4f, 0.22f, Wax, seed + 1);
        for (int k = 0; k < 5; k++) Slab(r, Wax, V(1.42f + 0.1f * (k % 3), 0.05f + 0.09f * (k / 3), 0.25f), V(0.13f, 0.09f, 0.17f), 14f * k);
        return r;
    }

    internal static KitRecipe HiveOpened(int seed)
    {
        var r = StiltThings.New("a hive log opened", 1.6f, 0.68f, seed);
        foreach (float x in new[] { 0.3f, 1.25f })
        {
            Bar(r, Black, V(x, 0f, 0.14f), V(x, 0.44f, 0.48f), 0.065f);
            Bar(r, Black, V(x, 0f, 0.56f), V(x, 0.44f, 0.22f), 0.065f);
        }
        Bar(r, Mangrove, V(0.05f, 0.5f, 0.35f), V(1.5f, 0.5f, 0.35f), 0.34f);
        Slab(r, Black, V(0.82f, 0.665f, 0.35f), V(0.72f, 0.02f, 0.2f));
        for (int k = 0; k < 6; k++) Slab(r, Wax, V(0.54f + 0.11f * k, 0.665f, 0.35f), V(0.04f, 0.1f, 0.18f), 0f, 0f, 6f);
        StiltThings.Bowl(r, V(0.3f, 0f, 0.1f), 0.26f, Black, Wax);
        StiltThings.Pot(r, V(1.45f, 0f, 0.12f), 0.24f, 0.3f, Wax, seed);
        Bar(r, Mangrove, V(1.08f, 0.02f, 0.05f), V(1.14f, 0.5f, 0.1f), 0.03f);
        r.Add(SolidShape.Cone, CityLooks.Soot, V(1.15f, 0.58f, 0.11f), V(0.13f, 0.2f, 0.13f), Quaternion.Euler(180f, 0f, 0f));
        return r;
    }

    internal static KitRecipe ClothLoomed(int seed)
    {
        var r = StiltThings.New("cloth on the loom", 1.7f, 0.86f, seed);
        foreach (float x in new[] { 0.06f, 1.64f })
        {
            Bar(r, Mangrove, V(x, 0f, 0.78f), V(x, 1.75f, 0.78f), 0.085f);
            Bar(r, Mangrove, V(x, 0f, 0.16f), V(x, 0.55f, 0.16f), 0.075f);
            Bar(r, Mangrove, V(x, 0.5f, 0.12f), V(x, 0.62f, 0.8f), 0.065f);
        }
        Bar(r, Black, V(0f, 1.68f, 0.76f), V(1.7f, 1.68f, 0.76f), 0.1f);
        Bar(r, Black, V(0f, 0.55f, 0.18f), V(1.7f, 0.55f, 0.18f), 0.11f);
        Vector3 On(float x, float t) => V(x, Mathf.Lerp(0.58f, 1.64f, t), Mathf.Lerp(0.2f, 0.74f, t));
        for (int k = 0; k < 34; k++) Bar(r, k % 6 < 2 ? CityLooks.Madder : CityLooks.Linen, On(0.2f + 0.04f * k, 0.36f), On(0.2f + 0.04f * k, 1f), 0.009f);
        string[] bands = { Tannin, CityLooks.Madder, Tannin, Wax, Tannin, CityLooks.Linen, CityLooks.Madder };
        for (int k = 0; k < 7; k++) StiltParts.Slat(r, bands[k], On(0.86f, k * 0.054f), On(0.86f, (k + 1f) * 0.054f), 1.36f, 0.014f, Vector3.back);
        Bar(r, Pale, On(0.1f, 0.42f), On(1.62f, 0.42f), 0.035f);
        Bar(r, Pale, On(0.1f, 0.66f), On(1.62f, 0.66f), 0.03f);
        StiltParts.Basket(r, V(0.5f, 0f, 0.5f), 0.42f, 0.24f, null, seed);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Dome, bands[k], V(0.38f + 0.12f * (k % 3), 0.26f, 0.42f + 0.14f * (k / 3)), V(0.14f, 0.13f, 0.14f), Quaternion.identity);
        for (int k = 0; k < 3; k++) StiltThings.Roll(r, bands[k + 1], V(1.2f, 0.09f + 0.13f * (k / 2), 0.4f + 0.18f * (k % 2)), 0.16f, 0.6f, 0f, SolidShape.Smooth);
        return r;
    }

    internal static KitRecipe BarkStripped(string use, int seed)
    {
        bool bark = use == "bark cutter";
        var r = StiltThings.New(bark ? "bark being stripped" : "poles being trimmed", 1.8f, 0.6f, seed);
        foreach (float x in new[] { 0.4f, 1.4f })
        {
            Bar(r, Black, V(x, 0f, 0.1f), V(x, 0.5f, 0.4f), 0.06f);
            Bar(r, Black, V(x, 0f, 0.5f), V(x, 0.5f, 0.2f), 0.06f);
        }
        Bar(r, Mangrove, V(0.02f, 0.5f, 0.3f), V(0.95f, 0.5f, 0.3f), 0.13f);
        Bar(r, Fresh, V(0.95f, 0.5f, 0.3f), V(1.78f, 0.5f, 0.3f), 0.115f);
        for (int k = 0; k < 7; k++) StiltParts.Slat(r, k % 2 == 0 ? Tannin : Mangrove, V(0.85f + 0.12f * k, 0.03f + 0.02f * (k % 3), 0.12f + 0.05f * (k % 4)), V(1.15f + 0.1f * k, 0.03f, 0.3f - 0.04f * (k % 3)), 0.07f, 0.016f, Vector3.up);
        for (int k = 0; k < (bark ? 9 : 3); k++) StiltThings.Roll(r, Tannin, V(0.35f + 0.02f * (k % 3), 0.09f + 0.15f * (k / 3), 0.08f + 0.17f * (k % 3)), 0.17f, 0.6f, 0f);
        StiltTrades.Axe(r, V(1.6f, 0.02f, 0.44f), V(1.66f, 0.72f, 0.56f), -0.15f);
        return r;
    }

    internal static KitRecipe RopeLaid(int seed)
    {
        var r = StiltThings.New("a rope being laid", 2f, 0.56f, seed);
        foreach (float x in new[] { 0.07f, 1.93f })
        {
            Slab(r, Black, V(x, 0.04f, 0.28f), V(0.12f, 0.08f, 0.54f));
            Slab(r, Mangrove, V(x, 0.42f, 0.28f), V(0.06f, 0.72f, 0.4f));
        }
        for (int k = 0; k < 3; k++) Bar(r, Rope, V(0.1f, 0.62f, 0.15f + 0.13f * k), V(1.15f, 0.52f, 0.28f), 0.026f);
        Bar(r, Rope, V(1.15f, 0.52f, 0.28f), V(1.9f, 0.52f, 0.28f), 0.06f);
        for (int k = 0; k < 7; k++) Slab(r, Tannin, V(1.2f + 0.1f * k, 0.52f, 0.28f), V(0.02f, 0.066f, 0.066f), 0f, 0f, 35f);
        r.Add(SolidShape.Cone, Pale, V(1.12f, 0.53f, 0.28f), V(0.17f, 0.22f, 0.17f), Quaternion.Euler(0f, 0f, 90f));
        for (int k = 0; k < 8; k++) StiltParts.Slat(r, k % 2 == 0 ? GreyNipa : Rope, V(0.35f, 0.03f + 0.02f * k, 0.12f + 0.04f * (k % 3)), V(1f, 0.03f + 0.02f * k, 0.18f + 0.03f * (k % 4)), 0.05f, 0.03f, Vector3.up);
        foreach (float x in new[] { 0.5f, 0.95f, 1.45f })
            for (int j = 0; j < 7; j++) Bar(r, Rope, V(x + 0.14f * Mathf.Cos(0.9f * j), 1.35f + 0.19f * Mathf.Sin(0.9f * j), 0.52f), V(x + 0.14f * Mathf.Cos(0.9f * j + 0.95f), 1.35f + 0.19f * Mathf.Sin(0.9f * j + 0.95f), 0.52f), 0.05f);
        Bar(r, Grey, V(0.2f, 1.53f, 0.54f), V(1.75f, 1.53f, 0.54f), 0.04f);
        return r;
    }

    internal static KitRecipe DyeVats(int seed)
    {
        var r = StiltThings.New("the dye vats", 1.9f, 0.7f, seed);
        for (int k = 0; k < 2; k++)
        {
            var p = V(0.36f + 0.66f * k, 0f, 0.35f);
            r.Add(SolidShape.Smooth, Black, p + Vector3.up * 0.24f, V(0.6f, 0.48f, 0.6f), Quaternion.identity);
            foreach (float y in new[] { 0.1f, 0.38f }) r.Add(SolidShape.Smooth, Rope, p + Vector3.up * y, V(0.63f, 0.04f, 0.63f), Quaternion.identity);
            StiltThings.Disc(r, k == 0 ? Tannin : CityLooks.Madder, p + Vector3.up * 0.475f, 0.52f, 0.012f);
        }
        Bar(r, Mangrove, V(0.3f, 0.3f, 0.3f), V(0.55f, 1.05f, 0.55f), 0.035f);
        Bar(r, Grey, V(0f, 1.78f, 0.45f), V(1.9f, 1.78f, 0.45f), 0.05f);
        foreach (float x in new[] { 0.03f, 1.87f }) Bar(r, Grey, V(x, 0f, 0.6f), V(x, 1.85f, 0.46f), 0.06f);
        StiltThings.Draped(r, Tannin, V(0.75f, 1.78f, 0.45f), V(1.25f, 1.78f, 0.45f), 0.95f, seed, 0f);
        StiltThings.Draped(r, CityLooks.Madder, V(1.32f, 1.78f, 0.45f), V(1.82f, 1.78f, 0.45f), 1.15f, seed + 1, 0f);
        for (int k = 0; k < 4; k++) StiltThings.Roll(r, Tannin, V(1.58f, 0.09f + 0.14f * (k / 2), 0.2f + 0.18f * (k % 2)), 0.16f, 0.5f);
        return r;
    }

    internal static KitRecipe BasketRibbed(int seed)
    {
        var r = StiltThings.New("a basket on its ribs", 1.6f, 0.7f, seed);
        for (int k = 0; k < 18; k++)
        {
            float a = 6.283f * k / 18f;
            var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Bar(r, GreyNipa, V(0.36f, 0.02f, 0.32f) + way * 0.18f, V(0.36f, 0.62f + 0.09f * U(seed, k, 7261), 0.32f) + way * (0.29f + 0.05f * U(seed, k, 7263)), 0.015f);
        }
        for (int k = 0; k < 6; k++) StiltThings.Disc(r, k % 2 == 0 ? CityLooks.Plait : Mat, V(0.36f, 0.05f * k, 0.32f), 0.4f + 0.025f * k, 0.045f);
        for (int k = 0; k < 4; k++) StiltParts.Basket(r, V(0.95f, 0.17f * k, 0.42f), 0.44f - 0.03f * k, 0.24f, null, seed + k);
        StiltParts.Basket(r, V(1.38f, 0f, 0.4f), 0.36f, 0.5f, null, seed + 9);
        for (int k = 0; k < 9; k++) Bar(r, k % 2 == 0 ? GreyNipa : Mat, V(1.38f, 0.1f, 0.4f), V(1.38f + 0.16f * (U(seed, k, 7265) - 0.5f), 0.95f + 0.2f * U(seed, k, 7267), 0.4f + 0.16f * (U(seed, k, 7269) - 0.5f)), 0.018f);
        for (int k = 0; k < 8; k++) Bar(r, Mat, V(0.62f, 0.015f, 0.04f + 0.02f * k), V(1.3f, 0.015f + 0.01f * (k % 2), 0.02f + 0.025f * k), 0.018f);
        return r;
    }

    internal static KitRecipe LimeAndShell(int seed)
    {
        var r = StiltThings.New("shell to burn, and lime", 1.7f, 0.7f, seed);
        r.Add(SolidShape.Dome, Shell, V(0.42f, 0.14f, 0.38f), V(0.78f, 0.3f, 0.6f), Quaternion.identity);
        for (int k = 0; k < 18; k++) r.Add(SolidShape.Dome, k % 4 == 0 ? CityLooks.Damp : Shell, V(0.1f + 0.68f * U(seed, k, 7271), 0.06f + 0.2f * (1f - Mathf.Abs(U(seed, k, 7271) - 0.5f) * 2f), 0.1f + 0.4f * U(seed, k, 7273)), V(0.12f, 0.07f, 0.09f), Quaternion.Euler(40f * k, 70f * k, 0f));
        r.Add(SolidShape.Smooth, Black, V(1.08f, 0.2f, 0.4f), V(0.46f, 0.4f, 0.46f), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.Limewash, V(1.08f, 0.43f, 0.4f), V(0.42f, 0.12f, 0.42f), Quaternion.identity);
        Bar(r, Mangrove, V(1.12f, 0.4f, 0.36f), V(1.3f, 1.0f, 0.6f), 0.034f);
        r.Add(SolidShape.Smooth, Mat, V(1.46f, 0.07f, 0.2f), V(0.42f, 0.09f, 0.36f), Quaternion.identity);
        StiltThings.Disc(r, CityLooks.Limewash, V(1.46f, 0.1f, 0.2f), 0.3f, 0.02f);
        foreach (float x in new[] { 1.38f, 1.56f }) StiltThings.Pot(r, V(x, 0f, 0.56f), 0.2f, 0.26f, CityLooks.OldLimewash, seed);
        return r;
    }

    internal static KitRecipe BirthingStool(int seed)
    {
        var r = StiltThings.New("the birthing stool and clean cloth", 1.6f, 0.62f, seed);
        Slab(r, Pale, V(0.42f, 0.34f, 0.34f), V(0.62f, 0.05f, 0.4f));
        foreach (float x in new[] { 0.14f, 0.7f }) Slab(r, Mangrove, V(x, 0.34f, 0.36f), V(0.06f, 0.68f, 0.44f));
        Slab(r, Mangrove, V(0.42f, 0.62f, 0.58f), V(0.6f, 0.5f, 0.05f), 0f, -8f);
        Slab(r, CityLooks.Linen, V(0.42f, 0.375f, 0.33f), V(0.48f, 0.03f, 0.4f), 2f);
        for (int k = 0; k < 6; k++) Slab(r, k % 3 == 2 ? CityLooks.OldLimewash : CityLooks.Linen, V(1.15f, 0.06f + 0.06f * k, 0.38f), V(0.42f, 0.055f, 0.34f), 5f * (k % 3 - 1));
        StiltThings.Bowl(r, V(1.12f, 0.42f, 0.36f), 0.3f, Shell, CityLooks.Slate);
        Bar(r, Grey, V(0.1f, 1.7f, 0.56f), V(1.55f, 1.7f, 0.56f), 0.035f);
        for (int k = 0; k < 9; k++)
            for (int j = 0; j < 4; j++) StiltParts.Slat(r, j % 2 == 0 ? CityLooks.Turf : k % 3 == 0 ? Wax : GreyNipa, V(0.2f + 0.155f * k, 1.68f, 0.52f), V(0.2f + 0.155f * k + 0.03f * (j - 1.5f), 1.38f - 0.05f * (j % 2), 0.52f - 0.02f * j), 0.035f, 0.014f, Vector3.back);
        return r;
    }

    internal static KitRecipe BoardLettered(int seed)
    {
        var r = StiltTrades.Bench("a name board being cut", 1.5f, 0.56f, 0.5f, seed);
        Slab(r, Fresh, V(0.72f, 0.53f, 0.26f), V(1.2f, 0.05f, 0.28f), 2f);
        for (int k = 0; k < 9; k++) Slab(r, k < 6 ? CityLooks.Madder : Mangrove, V(0.22f + 0.12f * k, 0.56f, 0.26f), V(0.026f, 0.012f, 0.15f), 0f, 0f, 0f);
        for (int k = 0; k < 9; k += 2) Slab(r, k < 6 ? CityLooks.Madder : Mangrove, V(0.26f + 0.12f * k, 0.56f, 0.2f + 0.03f * (k % 4)), V(0.07f, 0.012f, 0.026f));
        StiltTrades.Shavings(r, V(0.8f, 0f, 0.26f), 1.1f, 0.4f, 22, seed);
        StiltThings.Pot(r, V(1.36f, 0.5f, 0.16f), 0.13f, 0.12f, CityLooks.Madder, seed);
        StiltTrades.Tools(r, 0.25f, 1.25f, 1.45f, 0.54f, 6, seed);
        return r;
    }

    internal static KitRecipe Seedlings(int seed)
    {
        var r = StiltTrades.Bench("seedlings in their shells", 1.5f, 0.56f, 0.48f, seed);
        for (int k = 0; k < 10; k++)
        {
            var p = V(0.16f + 0.28f * (k % 5), 0.48f, 0.15f + 0.24f * (k / 5));
            StiltThings.Bowl(r, p, 0.18f, Shell, CityLooks.Damp);
            for (int j = 0; j < 3; j++) StiltParts.Slat(r, CityLooks.Turf, p + V(0f, 0.08f, 0f), p + V(0.07f * Mathf.Cos(2.1f * j + k), 0.17f + 0.05f * U(seed, k, 7295), 0.07f * Mathf.Sin(2.1f * j + k)), 0.035f, 0.012f, Vector3.up);
        }
        StiltParts.Basket(r, V(0.42f, 0f, 0.28f), 0.42f, 0.28f, CityLooks.Turf, seed);
        StiltTrades.Tools(r, 0.3f, 1.2f, 1.4f, 0.54f, 4, seed);
        return r;
    }

    internal static KitRecipe ShellsStrung(int seed)
    {
        var r = StiltTrades.Bench("shells being strung", 1.2f, 0.5f, 0.34f, seed);
        for (int k = 0; k < 4; k++) StiltThings.Bowl(r, V(0.18f + 0.26f * k, 0.34f, 0.34f), 0.19f, Black, new[] { Shell, Wax, Tannin, CityLooks.Slate }[k]);
        for (int k = 0; k < 16; k++) r.Add(SolidShape.Dome, k % 4 == 0 ? Tannin : Shell, V(0.15f + 0.055f * k, 0.355f, 0.14f + 0.03f * Mathf.Sin(k * 0.8f)), V(0.04f, 0.03f, 0.04f), Quaternion.identity);
        for (int k = 0; k < 5; k++)
            for (int j = 0; j < 7; j++) r.Add(SolidShape.Dome, (j + k) % 3 == 0 ? Wax : Shell, V(0.2f + 0.2f * k, 1.6f - 0.075f * j, 0.47f), V(0.05f, 0.045f, 0.05f), Quaternion.identity);
        Bar(r, Grey, V(0.08f, 1.63f, 0.48f), V(1.12f, 1.63f, 0.48f), 0.035f);
        return r;
    }
}
