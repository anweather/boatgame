using UnityEngine;

// What stands in the stilt quarter's shops and stores (StiltThings): the counter, bolts of cloth, live crabs, piles, stores, pots and coils.
public static partial class StiltThings
{
    public static KitRecipe Counter(int seed, float wide, string[] wares, bool pots)
    {
        const float deep = 0.6f, high = 0.78f;
        var r = New("counter", wide, deep, seed);
        r.Begin(KitPart.Plank, Black);
        r.Box(Black, V(0f, high - 0.06f, 0f), V(wide, high, deep));
        foreach (float x in new[] { 0.1f, wide - 0.1f }) r.Box(Mangrove, V(x - 0.05f, 0f, 0.05f), V(x + 0.05f, high - 0.06f, deep - 0.05f));
        r.Box(Pale, V(0.1f, 0.24f, 0.08f), V(wide - 0.1f, 0.28f, deep - 0.06f));
        r.Box(Tannin, V(wide * 0.3f, high, -0.006f), V(wide * 0.7f, high + 0.008f, deep));
        r.Box(Tannin, V(wide * 0.3f, high - 0.22f, -0.012f), V(wide * 0.7f, high + 0.008f, -0.002f));
        int n = Mathf.RoundToInt(wide / 0.27f);
        for (int k = 0; k < n; k++)
            foreach (var (y, row) in new[] { (high, 0), (0.28f, 1) })
            {
                var p = V((k + 0.5f) * wide / n, y, deep * (0.3f + 0.4f * U(seed, k + row * 9, 7131)));
                string w = wares[(k + row) % wares.Length];
                if (pots && (k + row) % 3 != 2) Pot(r, p, 0.17f + 0.06f * U(seed, k, 7133), 0.22f + 0.08f * U(seed, k, 7135), w, seed + k);
                else StiltParts.Basket(r, p, 0.24f, 0.12f, w, seed + k);
            }
        return r;
    }

    public static KitRecipe Bolts(int seed, float wide)
    {
        var r = New("bolts of red cloth", wide, 0.42f, seed);
        r.Begin(KitPart.Plank, Black);
        foreach (float x in new[] { 0.04f, wide - 0.04f }) r.Box(Mangrove, V(x - 0.035f, 0f, 0.02f), V(x + 0.035f, 1.72f, 0.4f));
        int n = Mathf.FloorToInt((wide - 0.16f) / 0.17f);
        for (int t = 0; t < 4; t++)
        {
            float y = 0.12f + 0.42f * t;
            r.Box(Black, V(0f, y - 0.04f, 0.02f), V(wide, y, 0.4f));
            for (int k = 0; k < n; k++)
            {
                if (U(seed, k + t * 11, 7141) < 0.12f) continue;
                float thick = 0.13f + 0.035f * U(seed, k + t * 11, 7143);
                r.Add(SolidShape.Smooth, Cloth(seed, k + t * 11), V(0.16f + 0.17f * k, y + thick * 0.5f, 0.2f), V(thick, 0.38f, thick), Quaternion.Euler(90f, 0f, 0f));
                if ((k + t) % 2 == 0) r.Add(SolidShape.Smooth, Cloth(seed, k + t * 11 + 5), V(0.2f + 0.17f * k, y + thick * 1.42f, 0.2f), V(thick * 0.9f, 0.36f, thick * 0.9f), Quaternion.Euler(90f, 0f, 0f));
            }
        }
        return r;
    }

    public static KitRecipe LiveCrabs(int seed)
    {
        var r = New("tub of live crabs", 0.8f, 0.8f, seed);
        r.Add(SolidShape.Smooth, Black, V(0.4f, 0.2f, 0.4f), V(0.76f, 0.4f, 0.76f), Quaternion.identity);
        foreach (float y in new[] { 0.09f, 0.33f }) r.Add(SolidShape.Smooth, Rope, V(0.4f, y, 0.4f), V(0.79f, 0.04f, 0.79f), Quaternion.identity);
        Disc(r, Mud, V(0.4f, 0.39f, 0.4f), 0.68f, 0.02f);
        for (int k = 0; k < 6; k++) Crab(r, V(0.4f + 0.2f * Mathf.Cos(1.05f * k), 0.41f, 0.4f + 0.2f * Mathf.Sin(1.05f * k)), 0.2f, 70f * k, k % 3 == 0 ? Tannin : Black);
        return r;
    }

    public static KitRecipe Pile(int seed, float wide, float deep, int kind)
    {
        var r = New(new[] { "jars", "bales of cloth", "poles", "baskets of smoked crab" }[kind % 4], wide, deep, seed);
        switch (kind % 4)
        {
            case 0:
                for (float x = 0.25f; x < wide - 0.15f; x += 0.47f)
                    for (float z = 0.25f; z < deep - 0.15f; z += 0.47f)
                    {
                        int k = Mathf.RoundToInt(x * 10f + z * 100f);
                        if (U(seed, k, 7151) < 0.1f) continue;
                        StiltParts.Jar(r, V(x + 0.04f * (U(seed, k, 7153) - 0.5f), 0f, z), 0.4f + 0.06f * U(seed, k, 7155), 0.62f + 0.18f * U(seed, k, 7157), U(seed, k, 7159) < 0.5f ? Wax : CityLooks.Cob, Black, seed + k);
                    }
                break;
            case 1:
                for (int row = 0; row < 4; row++)
                    for (float x = 0.3f; x < wide - 0.2f; x += 0.6f)
                    {
                        int k = Mathf.RoundToInt(x * 10f) + row * 31;
                        if (row > 1 && U(seed, k, 7161) < 0.3f) continue;
                        string look = row % 2 == 0 ? Tannin : Cloth(seed, k);
                        Slab(r, look, V(x, 0.17f + 0.31f * row, deep * 0.5f), V(0.56f, 0.29f, deep * 0.9f), 3f * (U(seed, k, 7163) - 0.5f));
                        foreach (float s in new[] { -0.15f, 0.15f }) Slab(r, Rope, V(x + s, 0.17f + 0.31f * row, deep * 0.5f), V(0.03f, 0.3f, deep * 0.92f));
                    }
                break;
            case 2:
                for (int row = 0; row < 5; row++)
                    for (float z = 0.1f + 0.08f * (row % 2); z < deep - 0.05f; z += 0.17f) Bar(r, row % 3 == 1 ? Grey : Mangrove, V(0.12f * U(seed, row, 7165), 0.1f + 0.14f * row, z), V(wide - 0.2f * U(seed, row + 7, 7165), 0.1f + 0.14f * row, z), 0.15f);
                break;
            default:
                for (int row = 0; row < 3; row++)
                    for (float x = 0.3f + 0.1f * row; x < wide - 0.2f - 0.1f * row; x += 0.56f)
                        for (float z = 0.28f; z < deep - 0.15f; z += 0.54f)
                        {
                            int k = Mathf.RoundToInt(x * 10f + z * 77f) + row * 13;
                            StiltParts.Basket(r, V(x, 0.36f * row, z), 0.5f, 0.34f, row == 2 || U(seed, k, 7167) < 0.3f ? (k % 2 == 0 ? CityLooks.Smoked : Tannin) : null, seed + k);
                        }
                break;
        }
        return r;
    }

    public static KitRecipe Stores(int seed, float wide, bool honey = false)
    {
        var r = New("stores", wide, 0.5f, seed);
        float x = 0.02f;
        for (int k = 0; k < 9; k++)
        {
            float pick = U(seed, k, 7081), size = 0.27f + 0.17f * U(seed, k, 7083);
            if (x + size > wide) break;
            var p = V(x + size * 0.5f, 0f, 0.48f - size * 0.5f);
            if (pick < 0.42f) Pot(r, p, size, size * (1.1f + 0.5f * U(seed, k, 7085)), honey || pick < 0.12f ? Wax : pick < 0.28f ? CityLooks.Cob : Black, seed + k);
            else if (pick < 0.78f) StiltParts.Basket(r, p, size, size * 0.75f, pick < 0.52f ? CityLooks.Stockfish : pick < 0.64f ? Shell : CityLooks.Madder, seed + k);
            else
            {
                r.Add(SolidShape.Smooth, CityLooks.Linen, p + Vector3.up * 0.15f, V(size, 0.3f, size * 0.85f), Quaternion.Euler(0f, 30f * k, 0f));
                r.Add(SolidShape.Dome, CityLooks.Linen, p + Vector3.up * 0.36f, V(size, 0.13f, size * 0.85f), Quaternion.Euler(0f, 30f * k, 0f));
                Disc(r, CityLooks.Linen, p + Vector3.up * 0.41f, size * 0.34f, 0.09f);
            }
            if (size < 0.33f && pick >= 0.42f && pick < 0.78f) StiltParts.Basket(r, p + V(0.02f, size * 0.85f, 0f), size * 0.8f, size * 0.55f, null, seed + k + 40);
            x += size + 0.03f;
        }
        return r;
    }

    public static KitRecipe Wood(int seed)
    {
        var r = New("firewood", 0.5f, 0.42f, seed);
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < 5 - row; k++) Bar(r, (k + row) % 3 == 0 ? Grey : Mangrove, V(0.02f, 0.045f + 0.077f * row, 0.05f + 0.085f * k + 0.042f * row), V(0.48f - 0.05f * U(seed, k + row * 5, 7091), 0.045f + 0.077f * row, 0.05f + 0.085f * k + 0.042f * row), 0.08f);
        return r;
    }

    public static KitRecipe Leaned(int seed, int count, string look, float length, bool blades)
    {
        float wide = 0.17f * count + 0.12f;
        var r = New(blades ? "paddles" : "poles", wide, 0.42f, seed);
        for (int k = 0; k < count; k++)
        {
            float x = 0.13f + 0.17f * k, l = length * (0.9f + 0.12f * U(seed, k, 7093)), lean = 0.3f + 0.06f * U(seed, k, 7095);
            Vector3 foot = V(x, 0f, 0.42f - lean), top = V(x + 0.09f * (U(seed, k, 7097) - 0.5f), Mathf.Sqrt(l * l - lean * lean), 0.4f);
            Bar(r, look, foot, top, blades ? 0.036f : 0.05f);
            if (!blades) continue;
            var way = (top - foot).normalized;
            StiltParts.Slat(r, k % 3 == 1 ? Tannin : look, foot, foot + way * 0.52f, 0.17f, 0.028f, Vector3.back);
            StiltParts.Slat(r, k % 2 == 0 ? Shell : Wax, foot + way * 0.4f, foot + way * 0.46f, 0.175f, 0.032f, Vector3.back);
            StiltParts.Slat(r, look, top - way * 0.03f + V(-0.06f, 0f, 0f), top - way * 0.03f + V(0.06f, 0f, 0f), 0.04f, 0.04f, Vector3.up);
        }
        return r;
    }

    public static KitRecipe WallNet(int seed, float wide)
    {
        var r = New("net on the wall", wide, 0.16f, seed);
        StiltParts.Netted(r, V(0f, 2.02f, 0.09f), V(wide, 1.98f, 0.09f), 1.1f, 0.14f, seed, 0.15f);
        for (int k = 0; k < 3; k++) Bar(r, Mangrove, V(wide * k * 0.5f, 2f, 0.15f), V(wide * k * 0.5f, 2.03f, 0.03f), 0.03f);
        return r;
    }

    public static KitRecipe Pots(int seed, int count)
    {
        var r = New("crab pots", 0.95f, 0.62f, seed);
        for (int k = 0; k < count; k++) StiltParts.CrabPot(r, V(k % 2 == 0 ? 0.3f : 0.67f, 0.34f * (k / 2), 0.33f), 0.54f, 40f * k, seed + k);
        return r;
    }

    public static KitRecipe Coils(int seed, int count)
    {
        var r = New("coiled rope", 0.5f, 0.5f, seed);
        for (int k = 0; k < count; k++)
            for (int j = 0; j < 8; j++)
            {
                float a = 0.785f * j, b = a + 0.82f, reach = 0.19f - 0.012f * k;
                Bar(r, k % 3 == 2 ? Tannin : Rope, V(0.25f + Mathf.Cos(a) * reach, 0.03f + 0.05f * k, 0.25f + Mathf.Sin(a) * reach), V(0.25f + Mathf.Cos(b) * reach, 0.03f + 0.05f * k, 0.25f + Mathf.Sin(b) * reach), 0.05f);
            }
        return r;
    }
}
