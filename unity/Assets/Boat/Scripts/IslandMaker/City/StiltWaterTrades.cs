using UnityEngine;
using static StiltThings;

// The benches of the stilt quarter's trades that live by the water (StiltTrades.Work): stilts, nets, canoes, pots, lamps for the lanes, the harbour's tally, shells and fish.
public static class StiltWaterTrades
{
    internal static KitRecipe StiltPointed(int seed)
    {
        var r = StiltThings.New("a stilt being pointed", 1.9f, 0.6f, seed);
        foreach (float x in new[] { 0.35f, 1.5f })
        {
            Bar(r, Black, V(x, 0f, 0.1f), V(x, 0.42f, 0.42f), 0.07f);
            Bar(r, Black, V(x, 0f, 0.5f), V(x, 0.42f, 0.18f), 0.07f);
        }
        Bar(r, Mangrove, V(0.05f, 0.42f, 0.3f), V(1.45f, 0.42f, 0.3f), 0.2f);
        r.Add(SolidShape.Cone, Fresh, V(1.63f, 0.42f, 0.3f), V(0.19f, 0.4f, 0.19f), Quaternion.Euler(0f, 0f, -90f));
        Bar(r, Shell, V(0.2f, 0.42f, 0.3f), V(0.26f, 0.42f, 0.3f), 0.24f);
        StiltTrades.Shavings(r, V(1.6f, 0f, 0.3f), 0.55f, 0.5f, 26, seed);
        r.Add(SolidShape.Round, Black, V(0.75f, 0.68f, 0.32f), V(0.26f, 0.36f, 0.26f), Quaternion.Euler(0f, 20f, 90f));
        Bar(r, Mangrove, V(0.74f, 0.7f, 0.3f), V(1.2f, 0.56f, 0.05f), 0.045f);
        StiltTrades.Axe(r, V(1.72f, 0.02f, 0.5f), V(1.78f, 0.7f, 0.57f), -0.14f);
        return r;
    }

    internal static KitRecipe NetFramed(string use, int seed)
    {
        var r = StiltThings.New("a net on its frame", 1.7f, 0.56f, seed);
        foreach (float x in new[] { 0.06f, 1.64f }) Bar(r, Mangrove, V(x, 0f, 0.42f), V(x, 1.85f, 0.46f), 0.07f);
        Bar(r, Mangrove, V(0f, 1.78f, 0.45f), V(1.7f, 1.78f, 0.45f), 0.06f);
        StiltParts.Netted(r, V(0.1f, 1.74f, 0.43f), V(1.6f, 1.74f, 0.43f), use == "netter" ? 1.35f : 0.95f, 0.02f, seed, 0.115f);
        for (int k = 0; k < 9; k++) Bar(r, Tannin, V(0.18f + 0.16f * k, 0.82f, 0.42f), V(0.2f + 0.16f * k, 0.62f - 0.05f * (k % 3), 0.41f), 0.011f);
        Slab(r, Shell, V(0.95f, 0.8f, 0.4f), V(0.16f, 0.035f, 0.015f), 0f, 0f, 30f);
        StiltParts.Basket(r, V(0.42f, 0f, 0.2f), 0.36f, 0.24f, null, seed);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, k % 2 == 0 ? Tannin : Rope, V(0.35f + 0.12f * (k % 2), 0.27f + 0.03f * k, 0.14f + 0.1f * (k / 2)), V(0.15f, 0.14f, 0.15f), Quaternion.identity);
        for (int k = 0; k < 5; k++) StiltThings.Disc(r, k % 2 == 0 ? Pale : Shell, V(1.05f + 0.11f * k, 0f, 0.16f + 0.05f * (k % 3)), 0.1f, 0.07f, SolidShape.Round);
        return r;
    }

    internal static KitRecipe Reckoning(int seed)
    {
        var r = StiltTrades.Bench("the water's reckoning", 1.5f, 0.56f, 0.4f, seed);
        Slab(r, Pale, V(0.75f, 1.35f, 0.53f), V(1.4f, 0.95f, 0.05f));
        Slab(r, Black, V(0.75f, 1.84f, 0.52f), V(1.5f, 0.06f, 0.09f));
        for (int row = 0; row < 6; row++)
            for (int k = 0; k < 16; k++)
                if (U(seed, row * 16 + k, 7221) < 0.86f) Slab(r, k == 7 || (row * 16 + k) % 13 == 0 ? Shell : Black, V(0.15f + 0.08f * k, 0.98f + 0.145f * row, 0.5f), V(0.02f, 0.05f + 0.06f * U(seed, row * 16 + k, 7223), 0.012f));
        Bar(r, Black, V(1.3f, 0.4f, 0.3f), V(1.3f, 0.92f, 0.3f), 0.07f);
        for (int k = 0; k < 5; k++) StiltThings.Disc(r, k == 3 ? Tannin : Shell, V(1.3f, 0.45f + 0.09f * k, 0.3f), 0.1f, 0.025f);
        StiltThings.Bowl(r, V(0.32f, 0.4f, 0.26f), 0.17f, Black, Shell);
        Slab(r, Fresh, V(0.72f, 0.415f, 0.24f), V(0.42f, 0.025f, 0.15f), 8f);
        for (int k = 0; k < 7; k++) Slab(r, Black, V(0.56f + 0.05f * k, 0.43f, 0.23f), V(0.01f, 0.008f, 0.08f), 8f);
        Bar(r, CityLooks.Slate, V(0.95f, 0.42f, 0.2f), V(1.08f, 0.42f, 0.32f), 0.016f);
        return r;
    }

    internal static KitRecipe CanoeHollowed(int seed)
    {
        var r = StiltThings.New("a canoe half hollowed", 3.1f, 0.9f, seed);
        foreach (float x in new[] { 0.65f, 2.4f })
        {
            Slab(r, Black, V(x, 0.14f, 0.45f), V(0.16f, 0.28f, 0.8f));
            foreach (float z in new[] { 0.12f, 0.78f }) Slab(r, Mangrove, V(x, 0.34f, z), V(0.13f, 0.16f, 0.1f));
        }
        StiltParts.Canoe(r, V(1.55f, 0.28f, 0.45f), 90f, 3f, seed, false, Fresh, false, 0f, 0.86f);
        for (int k = 0; k < 6; k++) Slab(r, Fresh, V(1.9f + 0.16f * k, 0.62f - 0.012f * k, 0.45f), V(0.15f, 0.12f, 0.52f - 0.035f * k), 4f * (k % 2), 0f, 5f * (k % 3 - 1));
        StiltTrades.Shavings(r, V(1.5f, 0f, 0.45f), 2.7f, 0.86f, 70, seed);
        StiltTrades.Axe(r, V(1.35f, 0.56f, 0.2f), V(1.8f, 0.78f, 0.38f), -0.13f);
        return r;
    }

    internal static KitRecipe PaddleShaved(int seed)
    {
        var r = StiltTrades.Bench("a paddle on the shaving bench", 1.7f, 0.6f, 0.46f, seed);
        Bar(r, Fresh, V(0.08f, 0.5f, 0.28f), V(1.1f, 0.5f, 0.3f), 0.045f);
        StiltParts.Slat(r, Fresh, V(1.05f, 0.5f, 0.3f), V(1.64f, 0.5f, 0.31f), 0.19f, 0.035f, Vector3.up);
        Slab(r, Black, V(0.72f, 0.56f, 0.29f), V(0.12f, 0.08f, 0.26f));
        Slab(r, CityLooks.Slate, V(1.2f, 0.53f, 0.24f), V(0.24f, 0.012f, 0.035f), 15f);
        foreach (float s in new[] { -1f, 1f }) Bar(r, Mangrove, V(1.2f + 0.13f * s, 0.53f, 0.24f - 0.03f * s), V(1.2f + 0.2f * s, 0.55f, 0.16f - 0.05f * s), 0.028f);
        for (int k = 0; k < 6; k++) Slab(r, k % 2 == 0 ? Fresh : Pale, V(0.75f, 0.04f + 0.045f * k, 0.44f), V(1.25f, 0.04f, 0.17f), 2f * (k % 3 - 1));
        StiltTrades.Shavings(r, V(1.0f, 0f, 0.2f), 1.3f, 0.5f, 46, seed);
        StiltTrades.Tools(r, 0.2f, 1.5f, 1.35f, 0.6f, 7, seed);
        return r;
    }

    internal static KitRecipe StemMended(int seed)
    {
        var r = StiltThings.New("a stem being mended", 1.6f, 0.76f, seed);
        foreach (float x in new[] { 0.45f, 1.2f }) Slab(r, Black, V(x, 0.12f, 0.38f), V(0.12f, 0.24f, 0.66f));
        StiltParts.Canoe(r, V(0.8f, 0.24f, 0.4f), 90f, 1.55f, seed, true, Black, false, 0f, 0.8f);
        Slab(r, Fresh, V(0.95f, 0.46f, 0.02f), V(0.42f, 0.17f, 0.03f), 3f);
        for (int k = 0; k < 6; k++) Slab(r, Rope, V(0.76f + 0.075f * k, 0.46f, 0f), V(0.02f, 0.2f, 0.02f), 0f, 0f, 24f);
        StiltThings.Pot(r, V(1.42f, 0f, 0.14f), 0.24f, 0.2f, CityLooks.Soot, seed);
        Bar(r, Mangrove, V(1.42f, 0.18f, 0.14f), V(1.53f, 0.42f, 0.2f), 0.025f);
        StiltThings.Disc(r, Rope, V(0.15f, 0f, 0.15f), 0.26f, 0.12f, SolidShape.Round);
        StiltTrades.Tools(r, 0.3f, 1.3f, 1.4f, 0.76f, 5, seed);
        return r;
    }

    internal static KitRecipe LampsAndFares(int seed)
    {
        var r = StiltTrades.Bench("the ferry's lamps and fares", 1.4f, 0.5f, 0.52f, seed);
        for (int k = 0; k < 4; k++)
        {
            var p = V(0.2f + 0.3f * k, 0.52f, 0.32f);
            StiltThings.Disc(r, Shell, p, 0.2f, 0.03f);
            r.Add(SolidShape.Round, Wax, p + Vector3.up * 0.12f, V(0.1f, 0.18f, 0.1f), Quaternion.identity);
            if (k % 2 == 0) r.Add(SolidShape.Cone, GreyNipa, p + Vector3.up * 0.29f, V(0.28f, 0.13f, 0.28f), Quaternion.identity);
        }
        StiltThings.Bowl(r, V(1.22f, 0.52f, 0.14f), 0.18f, Black, Wax);
        Slab(r, Black, V(0.7f, 1.45f, 0.48f), V(1.25f, 0.08f, 0.05f));
        for (int k = 0; k < 7; k++)
        {
            float x = 0.15f + 0.183f * k, l = 0.16f + 0.05f * (k % 3);
            Bar(r, Rope, V(x, 1.42f, 0.45f), V(x, 1.42f - l, 0.45f), 0.012f);
            r.Add(SolidShape.Dome, Shell, V(x, 1.4f - l, 0.45f), V(0.11f, 0.09f, 0.08f), Quaternion.identity);
        }
        return r;
    }

    internal static KitRecipe PotWoven(int seed)
    {
        var r = StiltThings.New("a crab pot half woven", 1.55f, 0.66f, seed);
        StiltParts.CrabPot(r, V(1.18f, 0f, 0.35f), 0.56f, 20f, seed);
        StiltParts.CrabPot(r, V(1.2f, 0.36f, 0.36f), 0.5f, 50f, seed + 1);
        for (int k = 0; k < 14; k++)
        {
            float a = 6.283f * k / 14f;
            Bar(r, GreyNipa, V(0.45f + 0.24f * Mathf.Cos(a), 0.05f, 0.32f + 0.24f * Mathf.Sin(a)), V(0.45f + 0.27f * Mathf.Cos(a), 0.36f + 0.1f * U(seed, k, 7241), 0.32f + 0.27f * Mathf.Sin(a)), 0.016f);
        }
        for (int k = 0; k < 3; k++) StiltThings.Disc(r, Mat, V(0.45f, 0.02f + 0.07f * k, 0.32f), 0.5f + 0.012f * k, 0.05f, SolidShape.Round);
        for (int k = 0; k < 9; k++) Bar(r, k % 2 == 0 ? GreyNipa : Mat, V(0.02f, 0.02f + 0.016f * (k / 3), 0.62f - 0.03f * (k % 3)), V(0.95f, 0.02f + 0.016f * (k / 3), 0.6f - 0.03f * (k % 3)), 0.018f);
        return r;
    }

    internal static KitRecipe CrabsSmoked(int seed)
    {
        var r = StiltThings.New("crabs for the smoke", 1.7f, 0.6f, seed);
        foreach (float x in new[] { 0.05f, 1.65f })
            foreach (float z in new[] { 0.06f, 0.54f }) Bar(r, Grey, V(x, 0f, z), V(x, 1.5f, z), 0.06f);
        foreach (float y in new[] { 0.45f, 0.85f, 1.25f })
        {
            foreach (float z in new[] { 0.1f, 0.3f, 0.5f }) Bar(r, Grey, V(0f, y, z), V(1.7f, y, z), 0.032f);
            for (int k = 0; k < 6; k++)
            {
                if (U(seed, k + (int)(y * 20f), 7251) < 0.15f) continue;
                if (y > 1.2f) StiltParts.Fish(r, V(0.2f + 0.26f * k, y, 0.3f), 0.34f, 90f, CityLooks.Smoked);
                else StiltThings.Crab(r, V(0.2f + 0.26f * k, y + 0.015f, 0.22f + 0.14f * (k % 2)), 0.2f, 70f * k, y < 0.6f ? Black : Tannin);
            }
        }
        StiltTrades.Shavings(r, V(0.8f, 0f, 0.3f), 1.3f, 0.4f, 24, seed, Tannin);
        return r;
    }

    internal static KitRecipe LampsFilled(int seed)
    {
        var r = StiltTrades.Bench("the ring's lamps being filled", 1.7f, 0.56f, 0.5f, seed);
        for (int k = 0; k < 6; k++)
        {
            var p = V(0.17f + 0.27f * k, 0.5f, 0.34f + 0.05f * (k % 2));
            StiltThings.Disc(r, Shell, p, 0.2f, 0.035f);
            if (k != 3) r.Add(SolidShape.Round, Wax, p + Vector3.up * 0.13f, V(0.12f, 0.2f, 0.12f), Quaternion.identity);
            for (int j = 0; j < 4; j++) Bar(r, Mangrove, p + V(0.085f * (j % 2 * 2 - 1), 0.02f, 0.085f * (j / 2 * 2 - 1)), p + V(0.085f * (j % 2 * 2 - 1), 0.28f, 0.085f * (j / 2 * 2 - 1)), 0.018f);
            if (k % 2 == 0) r.Add(SolidShape.Cone, GreyNipa, p + Vector3.up * 0.35f, V(0.34f, 0.15f, 0.34f), Quaternion.identity);
        }
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Cone, GreyNipa, V(1.38f, 0.07f + 0.05f * k, 0.28f), V(0.36f, 0.14f, 0.36f), Quaternion.identity);
        StiltThings.Pot(r, V(0.4f, 0f, 0.28f), 0.34f, 0.36f, Wax, seed);
        Bar(r, Grey, V(0.05f, 1.5f, 0.52f), V(1.68f, 1.62f, 0.52f), 0.035f);
        r.Add(SolidShape.Cone, CityLooks.Soot, V(1.66f, 1.66f, 0.52f), V(0.09f, 0.16f, 0.09f), Quaternion.identity);
        foreach (float x in new[] { 0.35f, 1.3f }) Bar(r, Mangrove, V(x, 1.5f + 0.07f * x, 0.56f), V(x, 1.53f + 0.07f * x, 0.46f), 0.03f);
        return r;
    }

    internal static KitRecipe HarbourTally(int seed)
    {
        var r = StiltTrades.Bench("the harbour's tally", 1.5f, 0.56f, 0.52f, seed);
        Slab(r, CityLooks.Linen, V(0.7f, 0.525f, 0.3f), V(0.9f, 0.012f, 0.4f), 3f);
        for (int k = 0; k < 9; k++) Slab(r, k % 3 == 0 ? Tannin : Black, V(0.42f + 0.07f * k, 0.535f, 0.26f + 0.06f * Mathf.Sin(k * 1.7f)), V(0.09f, 0.004f, 0.014f), 40f * k);
        for (int k = 0; k < 4; k++) Slab(r, new[] { Tannin, Black, Shell, Wax }[k], V(0.45f + 0.16f * k, 0.55f, 0.34f - 0.05f * (k % 2)), V(0.09f, 0.03f, 0.03f), 30f * k);
        StiltThings.Bowl(r, V(1.32f, 0.52f, 0.36f), 0.18f, Black, Shell);
        Bar(r, Grey, V(0.05f, 1.72f, 0.54f), V(1.45f, 1.72f, 0.54f), 0.04f);
        for (int k = 0; k < 12; k++)
        {
            float x = 0.12f + 0.115f * k, l = 0.35f + 0.38f * U(seed, k, 7281);
            Bar(r, k % 4 == 0 ? Tannin : Rope, V(x, 1.7f, 0.52f), V(x, 1.7f - l, 0.52f), 0.014f);
            for (int j = 0; j < 4; j++) r.Add(SolidShape.Dome, j % 2 == 0 ? Shell : Rope, V(x, 1.62f - l * 0.24f * j, 0.52f), V(0.035f, 0.035f, 0.035f), Quaternion.identity);
        }
        return r;
    }

    internal static KitRecipe ShellSorted(int seed)
    {
        var r = StiltThings.New("shell sorted in trays", 1.15f, 0.5f, seed);
        for (int k = 0; k < 2; k++)
        {
            r.Box(Pale, V(0.02f + 0.58f * k, 0f, 0.02f), V(0.54f + 0.58f * k, 0.05f, 0.48f));
            foreach (float z in new[] { 0.03f, 0.47f }) Slab(r, Grey, V(0.28f + 0.58f * k, 0.07f, z), V(0.54f, 0.12f, 0.025f));
            foreach (float x in new[] { 0.03f, 0.53f }) Slab(r, Grey, V(x + 0.58f * k, 0.07f, 0.25f), V(0.025f, 0.12f, 0.46f));
            for (int j = 0; j < 12; j++) r.Add(SolidShape.Dome, k == 0 ? Shell : j % 2 == 0 ? CityLooks.Damp : Tannin, V(0.1f + 0.12f * (j % 4) + 0.58f * k, 0.08f, 0.12f + 0.13f * (j / 4)), V(0.12f, 0.07f, 0.1f), Quaternion.Euler(15f * (j % 3), 50f * j, 0f));
        }
        return r;
    }

    internal static KitRecipe FishSplit(int seed)
    {
        var r = StiltTrades.Bench("fish being split", 1.4f, 0.54f, 0.44f, seed);
        for (int k = 0; k < 4; k++) Slab(r, k % 2 == 0 ? CityLooks.Stockfish : Shell, V(0.3f + 0.17f * k, 0.46f, 0.28f), V(0.12f, 0.04f, 0.36f), 8f * (k - 1));
        Slab(r, CityLooks.Slate, V(1.02f, 0.455f, 0.24f), V(0.05f, 0.012f, 0.26f), 24f);
        Bar(r, Mangrove, V(1.08f, 0.46f, 0.1f), V(1.13f, 0.46f, 0f), 0.03f);
        StiltParts.Basket(r, V(1.18f, 0f, 0.3f), 0.38f, 0.26f, CityLooks.Stockfish, seed);
        StiltThings.Bowl(r, V(1.24f, 0.44f, 0.38f), 0.2f, Shell, CityLooks.OldLimewash);
        Bar(r, Grey, V(0.05f, 1.66f, 0.5f), V(1.35f, 1.66f, 0.5f), 0.035f);
        for (int k = 0; k < 6; k++) StiltParts.Fish(r, V(0.18f + 0.21f * k, 1.65f, 0.5f), 0.36f + 0.1f * U(seed, k, 7291), 0f, k % 3 == 1 ? CityLooks.Smoked : CityLooks.Stockfish);
        return r;
    }
}
