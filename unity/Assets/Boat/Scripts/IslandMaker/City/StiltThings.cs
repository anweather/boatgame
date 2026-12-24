using System;
using UnityEngine;

// What stands, hangs and lies in the stilt quarter's rooms (docs/design/studies/city-from-ground/quarters/stilt/inside/; the guide, docs/design/cities/stilt/furniture.md), each a small building kit recipe of the city's own stuff in its own frame: x along its front from the left, z from its front (0, where a person stands) to its back (its depth, the wall), y up from the floor it stands on. The beds (a mat on split poles with its net gathered up, two one over the other, a mat on the loft's boards, a hammock, a hung cradle), the mud hearth with its hearthstone, its smoke rack and its spark board, the low table laid, the water jar, the hung shelf, the pegs with the household's clothes, the chest, and the stores. The trades' work is in StiltTrades, where each thing stands in StiltInside.
public static class StiltThings
{
    public const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale, OldNipa = StiltParts.OldNipa, GreyNipa = StiltParts.GreyNipa, Rope = CityLooks.Rope, Fresh = CityLooks.FreshPlank;
    public const string Sleeping = "sleeping platform", Bunks = "two beds, one over the other", LoftMat = "sleeping mat", Slung = "hammock", Crib = "hung cradle", Fire = "mud hearth", Board = "low table";

    public const float Hook = 2f;

    static readonly string[] Cloths = { Tannin, CityLooks.Madder, CityLooks.Linen, CityLooks.OldLimewash, CityLooks.Madder };

    public static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    public static string Cloth(int seed, int k) => Cloths[(int)(4.99f * U(seed, k, 7001))];

    public static KitRecipe New(string name, float wide, float deep, int seed) => new(StiltQuarterKit.Id, name, BuildingRole.House, false, wide, deep, seed);

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick) => StiltParts.Bar(r, look, a, b, thick);

    public static void Slab(KitRecipe r, string look, Vector3 middle, Vector3 size, float turn = 0f, float tip = 0f, float roll = 0f) => r.Add(SolidShape.Box, look, middle, size, Quaternion.Euler(tip, turn, roll));

    public static void Disc(KitRecipe r, string look, Vector3 foot, float wide, float high, SolidShape shape = SolidShape.Smooth) => r.Add(shape, look, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);

    public static void Roll(KitRecipe r, string look, Vector3 middle, float thick, float length, float turn = 0f, SolidShape shape = SolidShape.Round) => r.Add(shape, look, middle, V(thick, length, thick), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, 90f));

    public static void Bowl(KitRecipe r, Vector3 foot, float wide, string look, string with = null)
    {
        r.Handled(wide < HandWords.CupMost * 2f ? HandWords.Cup : null, () =>
        {
            r.Begin(KitPart.Tub, look);
            r.Add(SolidShape.Dome, look, foot + Vector3.up * (wide * 0.19f), V(wide, wide * 0.38f, wide), Quaternion.Euler(180f, 0f, 0f));
            if (with != null) r.Add(SolidShape.Smooth, with, foot + Vector3.up * (wide * 0.37f), V(wide * 0.84f, wide * 0.03f, wide * 0.84f), Quaternion.identity);
        });
    }

    public static void Pot(KitRecipe r, Vector3 foot, float wide, float high, string look, int seed)
    {
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Dome, look, foot + Vector3.up * (high * 0.22f), V(wide, high * 0.44f, wide), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Dome, look, foot + Vector3.up * (high * 0.6f), V(wide, high * 0.36f, wide), Quaternion.identity);
        r.Add(SolidShape.Smooth, look, foot + Vector3.up * (high * 0.84f), V(wide * 0.55f, high * 0.22f, wide * 0.55f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Soot, foot + Vector3.up * (high * 0.955f), V(wide * 0.42f, high * 0.012f, wide * 0.42f), Quaternion.identity);
    }

    public static void Folded(KitRecipe r, Vector3 foot, float wide, float deep, int layers, int seed)
    {
        for (int k = 0; k < layers; k++) Slab(r, Cloth(seed, k), foot + V(0.02f * (U(seed, k, 7003) - 0.5f), 0.025f + 0.052f * k, 0f), V(wide * (0.9f + 0.1f * U(seed, k, 7005)), 0.05f, deep), 5f * (U(seed, k, 7007) - 0.5f));
    }

    public static void Draped(KitRecipe r, string look, Vector3 a, Vector3 b, float drop, int seed, float sag = 0.05f) => StiltParts.Hung(r, a, b, drop, look, seed, sag, Mathf.Max(3, Mathf.RoundToInt(Vector3.Distance(a, b) / 0.24f)));

    static void Bedding(KitRecipe r, float x0, float x1, float z0, float z1, float y, int sleepers, int seed, bool heads = false)
    {
        r.Begin(KitPart.Panel, Mat);
        r.Box(Mat, V(x0, y, z0), V(x1, y + 0.035f, z1));
        r.Box(GreyNipa, V(x0 - 0.01f, y, z0 - 0.01f), V(x1 + 0.01f, y + 0.02f, z0 + 0.05f));
        bool along = !heads && x1 - x0 > z1 - z0;
        float across = along ? z1 - z0 : x1 - x0, each = across / sleepers, length = along ? x1 - x0 : z1 - z0;
        for (int k = 0; k < sleepers; k++)
        {
            float mid = each * (k + 0.5f), spread = 0.42f + 0.2f * U(seed, k, 7011);
            Vector3 P(float l, float a, float up) => along ? V(x0 + l, y + up, z0 + a) : V(x0 + a, y + up, z1 - l);
            Roll(r, Cloth(seed, k + 3), P(0.17f, mid, 0.1f), 0.14f, each * 0.74f, along ? 90f : 0f, SolidShape.Smooth);
            string wool = Cloth(seed, k + 11);
            float from = length * (1f - spread);
            const int folds = 9;
            for (int j = 0; j < folds; j++)
            {
                float a = Mathf.Lerp(from, length - 0.06f, (j + 0.5f) / folds), wave = 0.025f + 0.05f * U(seed, k * 11 + j, 7013), tip = 14f * (U(seed, k * 11 + j, 7017) - 0.5f), side = 0.05f * (U(seed, k * 11 + j, 7015) - 0.5f), run = (length - from) / folds * 1.25f;
                string look = j % 4 == 2 ? wool == CityLooks.Linen || wool == CityLooks.OldLimewash ? Tannin : CityLooks.Linen : wool;
                Slab(r, look, P(a, mid + side, 0.035f + wave * 0.5f), along ? V(run, wave + 0.015f, each * 0.93f) : V(each * 0.93f, wave + 0.015f, run), 3f * (U(seed, k * 11 + j, 7019) - 0.5f), along ? 0f : tip, along ? tip : 0f);
            }
            Slab(r, wool, P(from - 0.05f, mid, 0.07f), along ? V(0.16f, 0.055f, each * 0.9f) : V(each * 0.9f, 0.055f, 0.16f), 4f);
        }
    }

    public static void Net(KitRecipe r, Vector3 hook, Vector3 middle, float wide, float deep, bool down, int seed)
    {
        r.Begin(KitPart.Lashing, Tannin);
        Disc(r, Mangrove, hook + Vector3.down * 0.06f, 0.22f, 0.03f);
        if (!down)
        {
            var side = V(0.05f, 0f, 0.03f);
            Vector3 p = hook, q = hook + Vector3.down * 0.45f + side, s = hook + Vector3.down * 0.95f - side;
            StiltParts.Slat(r, Tannin, p, q, 0.13f, 0.12f, Vector3.right, SolidShape.Smooth);
            StiltParts.Slat(r, Tannin, q, s, 0.19f, 0.16f, Vector3.right, SolidShape.Smooth);
            StiltParts.Slat(r, Tannin, s, s + Vector3.down * 0.22f, 0.11f, 0.1f, Vector3.right, SolidShape.Smooth);
            Disc(r, Rope, q + Vector3.down * 0.02f, 0.21f, 0.05f, SolidShape.Round);
            Disc(r, Rope, s + Vector3.down * 0.02f, 0.21f, 0.05f, SolidShape.Round);
            return;
        }
        const int ribs = 20, rows = 6;
        Vector3 Rim(int k, float t)
        {
            float a = 2f * Mathf.PI * k / ribs, c = Mathf.Cos(a), s = Mathf.Sin(a), box = 1f / Mathf.Max(Mathf.Abs(c), Mathf.Abs(s));
            float out_ = Mathf.Lerp(0.08f, 1f, Mathf.Pow(t, 0.8f));
            return Vector3.Lerp(hook, middle, t) + V(c * box * wide * 0.5f, 0f, s * box * deep * 0.5f) * out_;
        }
        for (int k = 0; k < ribs; k++)
            for (int j = 0; j < rows; j++)
            {
                float t0 = (float)j / rows, t1 = (j + 1f) / rows;
                Bar(r, Tannin, Rim(k, t0), Rim(k, t1), 0.012f);
                if (j > 0) Bar(r, Tannin, Rim(k, t0), Rim(k + 1, t0), 0.01f);
            }
    }

    public static KitRecipe Bed(int sleepers, int seed, float length = 1.9f, bool underneath = true)
    {
        float wide = length, deep = sleepers > 1 ? 1.22f : 0.74f, high = 0.32f;
        var r = New(Sleeping, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float x in new[] { 0.07f, wide * 0.5f, wide - 0.07f })
            foreach (float z in new[] { 0.08f, deep - 0.08f }) Bar(r, Mangrove, V(x, 0f, z), V(x, high - 0.04f, z), 0.09f);
        foreach (float z in new[] { 0.08f, deep - 0.08f }) Bar(r, Mangrove, V(0f, high - 0.09f, z), V(wide, high - 0.09f, z), 0.08f);
        int n = Mathf.RoundToInt(wide / 0.12f);
        r.Begin(KitPart.Plank, Grey);
        for (int k = 0; k < n; k++) Bar(r, k % 3 == 0 ? Pale : Grey, V((k + 0.5f) * wide / n, high - 0.03f, -0.02f), V((k + 0.5f) * wide / n, high - 0.03f, deep), 0.075f);
        Bedding(r, 0.03f, wide - 0.03f, 0.03f, deep - 0.03f, high + 0.01f, sleepers, seed);
        r.Rest(V(wide * 0.5f, high, deep * 0.5f), 90f, true, sleepers);
        if (!underneath) return r;
        Slab(r, Pale, V(wide * 0.3f, 0.12f, deep * 0.45f), V(0.5f, 0.2f, 0.34f), 4f);
        StiltParts.Basket(r, V(wide * 0.72f, 0f, deep * 0.4f), 0.34f, 0.17f, Cloth(seed, 21), seed);
        return r;
    }

    public static KitRecipe Shared(int sleepers, float wide, int seed)
    {
        const float deep = 1.86f, high = 0.34f;
        var r = New(Sleeping, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        int legs = Mathf.Max(2, Mathf.RoundToInt(wide / 1.1f) + 1);
        for (int k = 0; k < legs; k++)
            foreach (float z in new[] { 0.06f, deep - 0.08f }) Bar(r, Mangrove, V(Mathf.Lerp(0.07f, wide - 0.07f, k / (legs - 1f)), 0f, z), V(Mathf.Lerp(0.07f, wide - 0.07f, k / (legs - 1f)), high - 0.04f, z), 0.09f);
        foreach (float z in new[] { 0.06f, deep * 0.5f, deep - 0.08f }) Bar(r, Mangrove, V(0f, high - 0.09f, z), V(wide, high - 0.09f, z), 0.08f);
        int n = Mathf.RoundToInt(wide / 0.13f);
        r.Begin(KitPart.Plank, Grey);
        for (int k = 0; k < n; k++) Bar(r, k % 3 == 0 ? Pale : Grey, V((k + 0.5f) * wide / n, high - 0.03f, -0.02f), V((k + 0.5f) * wide / n, high - 0.03f, deep), 0.08f);
        Bedding(r, 0.03f, wide - 0.03f, 0.05f, deep - 0.03f, high + 0.01f, sleepers, seed, true);
        r.Rest(V(wide * 0.5f, high, deep * 0.5f), 0f, true, sleepers);
        for (int k = 0; k < Mathf.FloorToInt(wide / 0.62f); k++)
        {
            if (k % 3 == 2) StiltParts.Basket(r, V(0.36f + 0.62f * k, 0f, 0.3f), 0.38f, 0.18f, Cloth(seed, k + 50), seed + k);
            else Slab(r, k % 3 == 0 ? Pale : Mangrove, V(0.36f + 0.62f * k, 0.12f, 0.3f), V(0.5f, 0.2f, 0.36f));
        }
        Slab(r, Mangrove, V(wide * 0.5f, 0.05f, 0.05f), V(wide, 0.07f, 0.04f));
        return r;
    }

    public static KitRecipe Stowed(int seed, float wide)
    {
        var r = New("jars in their rack", wide, 0.42f, seed);
        r.Begin(KitPart.Plank, Black);
        foreach (float x in new[] { 0.03f, wide - 0.03f }) r.Box(Mangrove, V(x - 0.03f, 0f, 0.02f), V(x + 0.03f, 1.02f, 0.4f));
        int n = Mathf.Max(2, Mathf.FloorToInt(wide / 0.3f));
        for (int t = 0; t < 3; t++)
        {
            float y = 0.06f + 0.37f * t;
            r.Box(Black, V(0f, y - 0.04f, 0.02f), V(wide, y, 0.4f));
            r.Box(Pale, V(0f, y + 0.1f, 0f), V(wide, y + 0.15f, 0.03f));
            for (int k = 0; k < n; k++)
            {
                float pick = U(seed, k + t * 7, 7121);
                var p = V(wide * (k + 0.5f) / n, y, 0.21f);
                if (t == 0 && k == 0) Pot(r, p, 0.27f, 0.32f, CityLooks.Cob, seed);
                else if (pick < 0.5f) Pot(r, p, 0.2f + 0.05f * pick, 0.24f + 0.08f * pick, pick < 0.2f ? Wax : pick < 0.35f ? Black : CityLooks.Cob, seed + k);
                else if (pick < 0.75f) StiltParts.Basket(r, p, 0.24f, 0.17f, U(seed, k, 7123) < 0.5f ? Shell : CityLooks.Stockfish, seed + k);
                else for (int j = 0; j < 3; j++) Bowl(r, p + Vector3.up * (0.03f * j), 0.2f, j % 2 == 0 ? Shell : Mangrove);
            }
        }
        Bar(r, Rope, V(0f, 0.95f, -0.005f), V(wide, 0.93f, -0.005f), 0.018f);
        return r;
    }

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

    public static KitRecipe Bunk(int below, int above, int seed, float length = 1.88f)
    {
        float wide = length, deep = Mathf.Max(below, above) > 1 ? 1.12f : 0.76f;
        var r = New(Bunks, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float x in new[] { 0.06f, wide - 0.06f })
            foreach (float z in new[] { 0.06f, deep - 0.06f }) Bar(r, Mangrove, V(x, 0f, z), V(x, 1.72f, z), 0.1f);
        foreach (var (y, n) in new[] { (0.3f, below), (1.28f, above) })
        {
            foreach (float z in new[] { 0.06f, deep - 0.06f }) Bar(r, Mangrove, V(0f, y - 0.05f, z), V(wide, y - 0.05f, z), 0.08f);
            int slats = Mathf.RoundToInt(wide / 0.15f);
            for (int k = 0; k < slats; k++) Slab(r, k % 3 == 1 ? Pale : Grey, V((k + 0.5f) * wide / slats, y, deep * 0.5f), V(0.11f, 0.035f, deep));
            Bedding(r, 0.08f, wide - 0.08f, 0.08f, deep - 0.08f, y + 0.02f, n, seed + (int)(y * 10f));
            r.Rest(V(wide * 0.5f, y, deep * 0.5f), 90f, true, n);
        }
        Bar(r, Mangrove, V(0.1f, 1.5f, 0.05f), V(wide - 0.45f, 1.5f, 0.05f), 0.05f);
        foreach (float y in new[] { 0.62f, 0.95f }) Bar(r, Grey, V(wide - 0.42f, y, 0.03f), V(wide - 0.04f, y, 0.03f), 0.05f);
        Bar(r, Grey, V(wide - 0.42f, 0f, 0.03f), V(wide - 0.42f, 1.5f, 0.03f), 0.06f);
        return r;
    }

    public static KitRecipe MatOnBoards(int sleepers, int seed, float length = 1.8f)
    {
        float deep = sleepers * 0.66f;
        var r = New(LoftMat, length, deep, seed);
        Bedding(r, 0f, length, 0f, deep, 0.005f, sleepers, seed);
        r.Rest(V(length * 0.5f, 0f, deep * 0.5f), 90f, true, sleepers);
        return r;
    }

    public static KitRecipe Hammock(int seed, float length, float low = 0.62f, float hooks = 1.55f)
    {
        const float deep = 0.72f;
        var r = New(Slung, length, deep, seed);
        string look = U(seed, 1, 7021) < 0.6f ? Tannin : CityLooks.Linen;
        r.Begin(KitPart.Panel, look);
        const int parts = 9;
        float z = deep * 0.5f;
        Vector3 P(float t, float s)
        {
            float x = Mathf.Lerp(0.42f, length - 0.42f, t), e = 2f * t - 1f, edge = Mathf.Abs(s), open = 0.34f * (1f - 0.55f * Mathf.Pow(Mathf.Abs(e), 2.4f));
            return V(x, Mathf.Lerp(low, hooks - 0.28f, Mathf.Pow(Mathf.Abs(e), 2f)) + edge * edge * 0.2f * (1f - 0.5f * e * e), z + s * open);
        }
        for (int i = 0; i < parts; i++)
            for (int j = 0; j < 4; j++)
            {
                float s0 = -1f + 0.5f * j, s1 = s0 + 0.5f, t0 = (float)i / parts, t1 = (i + 1f) / parts;
                Vector3 a = (P(t0, s0) + P(t0, s1)) * 0.5f, b = (P(t1, s0) + P(t1, s1)) * 0.5f, across = P((t0 + t1) * 0.5f, s1) - P((t0 + t1) * 0.5f, s0);
                StiltParts.Slat(r, look, a, b + (b - a) * 0.03f, across.magnitude * 1.05f, 0.022f, Vector3.Cross(b - a, across));
            }
        foreach (float end in new[] { 0f, 1f })
        {
            var hook = V(end * length, hooks, z);
            for (int j = 0; j < 5; j++) Bar(r, Rope, hook, P(end, -1f + 0.5f * j), 0.014f);
            Disc(r, Rope, hook - Vector3.up * 0.03f, 0.07f, 0.06f, SolidShape.Round);
        }
        Roll(r, Cloth(seed, 5), P(0.16f, 0f) + Vector3.up * 0.08f, 0.13f, 0.4f, 90f, SolidShape.Smooth);
        r.Rest(V(length * 0.5f, low, z), 90f, true);
        return r;
    }

    public static KitRecipe Cradle(int seed, float rope)
    {
        var r = New(Crib, 0.86f, 0.5f, seed);
        r.Begin(KitPart.Tub, CityLooks.Plait);
        var c = V(0.43f, 0.72f, 0.25f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? CityLooks.Plait : Mat, c + Vector3.up * (0.06f * k - 0.06f), V(0.68f + 0.045f * k, 0.065f, 0.36f + 0.04f * k), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.Linen, c + Vector3.up * 0.15f, V(0.7f, 0.1f, 0.38f), Quaternion.identity);
        r.Add(SolidShape.Dome, Cloth(seed, 1), c + V(-0.12f, 0.17f, 0f), V(0.42f, 0.13f, 0.34f), Quaternion.identity);
        foreach (float x in new[] { -0.36f, 0.36f })
            foreach (float z in new[] { -0.16f, 0.16f }) Bar(r, Rope, c + V(x, 0.14f, z), V(0.43f, rope, 0.25f), 0.018f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, Shell, c + V(0.11f * (k - 1.5f), 0.62f - 0.05f * (k % 2), 0f), V(0.05f, 0.04f, 0.05f), Quaternion.identity);
        Bar(r, Rope, c + V(-0.2f, 0.66f, 0f), c + V(0.2f, 0.66f, 0f), 0.012f);
        r.Rest(c, 90f, true);
        return r;
    }

    public static KitRecipe Hearth(int seed, bool rack = true, string drying = null, bool small = false)
    {
        float wide = small ? 0.72f : 0.98f, deep = small ? 0.62f : 0.8f, foot = small ? 0.1f : 0.2f;
        var r = New(Fire, wide, deep, seed);
        float x = wide * 0.5f, z = deep * 0.5f, bed = foot + 0.22f;
        r.Begin(KitPart.Tub, Black);
        foreach (float a in new[] { 0.08f, wide - 0.08f })
            foreach (float b in new[] { 0.08f, deep - 0.08f }) r.Box(Mangrove, V(a - 0.05f, 0f, b - 0.05f), V(a + 0.05f, foot + 0.04f, b + 0.05f));
        r.Box(Black, V(0.02f, foot, 0.02f), V(wide - 0.02f, foot + 0.05f, deep - 0.02f));
        foreach (var (a, b) in new[] { (V(0f, foot + 0.03f, 0f), V(wide, bed + 0.03f, 0.05f)), (V(0f, foot + 0.03f, deep - 0.05f), V(wide, bed + 0.03f, deep)), (V(0f, foot + 0.03f, 0f), V(0.05f, bed + 0.03f, deep)), (V(wide - 0.05f, foot + 0.03f, 0f), V(wide, bed + 0.03f, deep)) }) r.Box(Black, a, b);
        r.Box(Mud, V(0.04f, foot + 0.05f, 0.04f), V(wide - 0.04f, bed, deep - 0.04f));
        Slab(r, CityLooks.Dulled, V(x, bed + 0.02f, z), V(wide * 0.62f, 0.06f, deep * 0.62f), 4f);
        r.Add(SolidShape.Dome, CityLooks.Smoked, V(x, bed + 0.06f, z), V(wide * 0.46f, 0.07f, deep * 0.5f), Quaternion.identity);
        for (int k = 0; k < 7; k++)
        {
            float a = 6.283f * k / 7f, o = 0.05f + 0.09f * U(seed, k, 7031);
            Slab(r, k % 3 == 0 ? CityLooks.Soot : CityLooks.Ember, V(x + Mathf.Cos(a) * o, bed + 0.1f, z + Mathf.Sin(a) * o), V(0.075f, 0.05f, 0.06f), 50f * k, 12f * k);
        }
        for (int k = 0; k < 4; k++)
        {
            float a = 6.283f * (k + 0.3f * U(seed, k, 7033)) / 4f + 0.5f;
            var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Bar(r, CityLooks.Soot, V(x, bed + 0.12f, z) + way * 0.05f, V(x, bed + 0.12f, z) + way * 0.15f, 0.045f);
            Bar(r, Mangrove, V(x, bed + 0.12f, z) + way * 0.15f, V(x, bed + 0.09f, z) + way * Mathf.Min(0.36f, deep * 0.46f), 0.045f);
        }
        foreach (float s in new[] { -1f, 0f, 1f }) r.Add(SolidShape.Dome, CityLooks.Damp, V(x + s * wide * 0.27f, bed + 0.1f, z + (s == 0f ? deep * 0.28f : -deep * 0.1f)), V(0.16f, 0.17f, 0.14f), Quaternion.Euler(0f, 40f * s, 0f));
        float over = small ? 1.05f : 1.62f;
        Pot(r, V(x, bed + 0.27f, z), small ? 0.26f : 0.32f, small ? 0.24f : 0.29f, CityLooks.Soot, seed);
        foreach (float s in new[] { -1f, 1f }) Bar(r, Rope, V(x + s * 0.12f, bed + 0.48f, z), V(x, bed + 0.66f, z), 0.014f);
        Bar(r, Grey, V(x, bed + 0.64f, z), V(x, over, z), 0.03f);
        r.fire = V(x, bed + 0.17f, z);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float a in new[] { 0.03f, wide - 0.03f })
        {
            Bar(r, Mangrove, V(a, 0f, deep - 0.03f), V(a, small ? 1.2f : 1.95f, deep - 0.03f), 0.065f);
            if (!small) Bar(r, Mangrove, V(a, 0f, 0.05f), V(a, 1.95f, 0.05f), 0.055f);
        }
        if (small)
        {
            Bar(r, Mangrove, V(0f, 1.18f, deep - 0.03f), V(wide, 1.18f, deep - 0.03f), 0.05f);
            Bar(r, Mangrove, V(x, 1.18f, deep), V(x, over, z - 0.05f), 0.045f);
            r.Box(Mud, V(0.02f, 1.24f, 0.02f), V(wide - 0.02f, 1.28f, deep));
            return r;
        }
        foreach (float b in new[] { 0.05f, deep - 0.03f }) Bar(r, Mangrove, V(-0.04f, over, b), V(wide + 0.04f, over, b), 0.05f);
        if (rack)
        {
            for (int k = 0; k < 8; k++) Bar(r, Grey, V((k + 0.5f) * wide / 8f, over + 0.035f, 0f), V((k + 0.5f) * wide / 8f, over + 0.035f, deep), 0.028f);
            for (int k = 0; k < 6; k++)
            {
                var p = V(wide * (0.14f + 0.145f * k), over + 0.07f, deep * (0.3f + 0.4f * (k % 2)));
                if (drying == CityLooks.Stockfish || drying == null && k % 3 == 2) Slab(r, CityLooks.Smoked, p, V(0.09f, 0.03f, 0.3f), 15f * U(seed, k, 7035));
                else Crab(r, p - Vector3.up * 0.02f, 0.2f, 60f * k, Tannin);
            }
        }
        r.Box(Mud, V(-0.03f, 1.9f, -0.03f), V(wide + 0.03f, 1.95f, deep + 0.02f));
        r.Box(CityLooks.Soot, V(0.05f, 1.892f, 0.05f), V(wide - 0.05f, 1.9f, deep - 0.05f));
        return r;
    }

    public static void Crab(KitRecipe r, Vector3 foot, float wide, float turn, string look)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        r.Add(SolidShape.Dome, look, foot + Vector3.up * (wide * 0.16f), V(wide, wide * 0.32f, wide * 0.7f), by);
        foreach (float s in new[] { -1f, 1f })
        {
            Slab(r, look, foot + by * V(s * wide * 0.52f, wide * 0.12f, -wide * 0.42f), V(wide * 0.26f, wide * 0.14f, wide * 0.18f), turn + 20f * s);
            for (int k = 0; k < 3; k++) StiltParts.Slat(r, look, foot + by * V(s * wide * 0.4f, wide * 0.14f, wide * (0.05f + 0.14f * k)), foot + by * V(s * wide * 0.78f, 0.005f, wide * (0.05f + 0.22f * k)), wide * 0.05f, wide * 0.05f, Vector3.up);
        }
    }

    public static KitRecipe Table(int seed, int places, bool rich, float wide = 1.05f, float deep = 0.7f)
    {
        const float high = 0.31f;
        var r = New(Board, wide, deep, seed);
        r.Begin(KitPart.Plank, Black);
        foreach (float x in new[] { 0.17f, wide - 0.17f }) Slab(r, Mangrove, V(x, high * 0.5f - 0.02f, deep * 0.5f), V(0.07f, high - 0.03f, deep * 0.72f));
        for (int k = 0; k < 3; k++) Slab(r, k == 1 ? Pale : Black, V(wide * 0.5f, high - 0.02f, (k + 0.5f) * deep / 3f), V(wide - 0.03f * U(seed, k, 7041), 0.045f, deep / 3f - 0.012f));
        r.Box(Tannin, V(wide * 0.3f, high, 0.03f), V(wide * 0.7f, high + 0.006f, deep - 0.03f));
        Bowl(r, V(wide * 0.5f, high, deep * 0.52f), 0.3f, rich ? Shell : Black, U(seed, 1, 7043) < 0.5f ? Wax : CityLooks.Stockfish);
        for (int k = 0; k < Mathf.Min(places, 5); k++)
        {
            float a = 6.283f * (k + 0.35f) / Mathf.Min(places, 5);
            var p = V(wide * 0.5f + Mathf.Cos(a) * wide * 0.38f, high, deep * 0.5f + Mathf.Sin(a) * deep * 0.33f);
            Bowl(r, p, 0.13f, k % 2 == 0 ? Shell : Mangrove);
            Slab(r, Grey, p + V(0.1f, 0.008f, 0.02f), V(0.018f, 0.012f, 0.16f), 40f * k);
        }
        Pot(r, V(wide * 0.2f, high, deep * 0.74f), 0.14f, 0.24f, rich ? Wax : CityLooks.Cob, seed);
        r.Add(SolidShape.Round, Wax, V(wide * 0.77f, high + 0.07f, deep * 0.72f), V(0.06f, 0.12f, 0.06f), Quaternion.identity);
        Disc(r, Shell, V(wide * 0.77f, high, deep * 0.72f), 0.15f, 0.025f);
        return r;
    }

    public static KitRecipe SeatMat(int seed)
    {
        var r = New("seat mat", 0.5f, 0.5f, seed);
        string look = U(seed, 1, 7045) < 0.45f ? CityLooks.Madder : U(seed, 1, 7045) < 0.75f ? Mat : Tannin;
        Slab(r, look, V(0.25f, 0.018f, 0.25f), V(0.46f, 0.036f, 0.44f));
        Slab(r, look == Mat ? GreyNipa : CityLooks.Linen, V(0.25f, 0.02f, 0.25f), V(0.4f, 0.038f, 0.05f));
        r.Rest(V(0.25f, 0f, 0.25f), 0f, RestPose.Floor);
        return r;
    }

    public static KitRecipe Stool(int seed)
    {
        var r = New("root stool", 0.42f, 0.42f, seed);
        var c = V(0.21f, 0f, 0.21f);
        r.Begin(KitPart.Post, Mangrove);
        Disc(r, Black, c + Vector3.up * 0.34f, 0.36f, 0.055f);
        for (int k = 0; k < 4; k++)
        {
            float a = 1.571f * k + 0.7f + 0.3f * U(seed, k, 7047);
            var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Bar(r, Mangrove, c + Vector3.up * 0.35f + way * 0.05f, c + Vector3.up * 0.25f + way * 0.16f, 0.055f);
            Bar(r, Mangrove, c + Vector3.up * 0.26f + way * 0.155f, c + way * 0.18f, 0.045f);
        }
        r.Rest(c + Vector3.up * 0.39f, 0f, false);
        return r;
    }

    public static KitRecipe Water(int seed)
    {
        var r = New("water jar", 0.62f, 0.56f, seed);
        r.Begin(KitPart.Tub, Black);
        r.Box(Black, V(0.02f, 0.1f, 0.03f), V(0.6f, 0.15f, 0.53f));
        foreach (float x in new[] { 0.1f, 0.52f }) r.Box(Mangrove, V(x - 0.04f, 0f, 0.06f), V(x + 0.04f, 0.1f, 0.5f));
        Pot(r, V(0.31f, 0.15f, 0.28f), 0.48f, 0.62f, CityLooks.Cob, seed);
        Disc(r, Pale, V(0.31f, 0.765f, 0.28f), 0.3f, 0.03f);
        r.Add(SolidShape.Dome, Mangrove, V(0.27f, 0.83f, 0.24f), V(0.13f, 0.08f, 0.13f), Quaternion.Euler(180f, 0f, 0f));
        Bar(r, Mangrove, V(0.32f, 0.84f, 0.24f), V(0.56f, 0.87f, 0.18f), 0.022f);
        Disc(r, Rope, V(0.31f, 0.52f, 0.28f), 0.46f, 0.025f);
        return r;
    }

    public static KitRecipe Shelf(int seed, float wide = 1.15f, string what = null, float ropes = 0.75f)
    {
        const float deep = 0.3f, up = 1.32f;
        var r = New("hung shelf", wide, deep, seed);
        r.Begin(KitPart.Plank, Black);
        for (int t = 0; t < 2; t++)
        {
            float y = up + 0.4f * t;
            r.Box(t == 0 ? Black : Pale, V(0f, y - 0.03f, 0.02f), V(wide, y, deep));
            Slab(r, Mangrove, V(wide * 0.5f, y + 0.02f, 0.03f), V(wide, 0.035f, 0.018f));
            float x = 0.1f;
            for (int k = 0; x < wide - 0.06f; k++)
            {
                float pick = U(seed, k + t * 13, 7051), size = 0.12f + 0.09f * U(seed, k + t * 13, 7053);
                if (x + size * 0.5f > wide) break;
                var p = V(x, y, deep * 0.55f + 0.05f * (U(seed, k, 7055) - 0.5f));
                if (pick < 0.3f) Pot(r, p, size, size * 1.35f, what ?? (pick < 0.12f ? Wax : pick < 0.22f ? CityLooks.Cob : Black), seed + k);
                else if (pick < 0.5f)
                {
                    Bowl(r, p, size * 1.05f, pick < 0.4f ? Shell : Mangrove);
                    Bowl(r, p + Vector3.up * 0.03f, size, pick < 0.4f ? Shell : Mangrove);
                }
                else if (pick < 0.68f) Folded(r, p, size * 1.25f, 0.2f, 2 + k % 3, seed + k);
                else if (pick < 0.84f) StiltParts.Basket(r, p, size * 1.15f, size * 0.8f, U(seed, k, 7057) < 0.5f ? Shell : null, seed + k);
                else r.Add(SolidShape.Smooth, Wax, p + Vector3.up * 0.075f, V(size * 0.5f, 0.15f, size * 0.5f), Quaternion.identity);
                x += size * 1.15f + 0.05f + 0.05f * U(seed, k, 7059);
            }
        }
        foreach (float x in new[] { 0.05f, wide - 0.05f })
            foreach (float z in new[] { 0.04f, deep - 0.02f }) Bar(r, Rope, V(x, up - 0.05f, z), V(x, up + ropes, deep * 0.5f), 0.018f);
        return r;
    }

    public static KitRecipe Pegs(int seed, float wide, int clothes, string only = null)
    {
        var r = New("pegs", wide, 0.24f, seed);
        const float up = 1.62f, wall = 0.24f;
        r.Begin(KitPart.Beam, Grey);
        r.Box(Grey, V(0f, up - 0.04f, wall - 0.04f), V(wide, up + 0.05f, wall));
        for (int k = 0; k < clothes; k++)
        {
            float x = wide * (k + 0.5f) / clothes, pick = U(seed, k, 7061);
            Bar(r, Mangrove, V(x, up, wall - 0.02f), V(x, up + 0.05f, wall - 0.13f), 0.03f);
            if (only != null || pick < 0.62f) Garment(r, V(x, up + 0.02f, wall - 0.1f), 0.78f + 0.22f * U(seed, k, 7063), only ?? Cloth(seed, k + 31), pick < 0.3f, seed + k);
            else if (pick < 0.84f)
            {
                r.Add(SolidShape.Cone, GreyNipa, V(x, up - 0.13f, wall - 0.1f), V(0.42f, 0.16f, 0.42f), Quaternion.Euler(-78f, 0f, 0f));
                r.Add(SolidShape.Smooth, Tannin, V(x, up - 0.14f, wall - 0.075f), V(0.43f, 0.02f, 0.43f), Quaternion.Euler(-78f, 0f, 0f));
            }
            else
            {
                r.Add(SolidShape.Dome, CityLooks.Net, V(x, up - 0.36f, wall - 0.11f), V(0.26f, 0.32f, 0.18f), Quaternion.Euler(180f, 0f, 0f));
                Bar(r, Rope, V(x - 0.1f, up - 0.22f, wall - 0.1f), V(x, up + 0.02f, wall - 0.1f), 0.015f);
                Bar(r, Rope, V(x + 0.1f, up - 0.22f, wall - 0.1f), V(x, up + 0.02f, wall - 0.1f), 0.015f);
            }
        }
        return r;
    }

    static void Garment(KitRecipe r, Vector3 hook, float high, string look, bool sash, int seed)
    {
        r.Begin(KitPart.Panel, look);
        float wide = 0.4f;
        for (int k = 0; k < 4; k++)
        {
            float x = (k - 1.5f) * wide * 0.25f, z = -0.02f * (k % 2), low = high * (0.95f + 0.07f * U(seed, k, 7065));
            StiltParts.Slat(r, look, hook + V(x * 0.55f, -0.03f, z), hook + V(x * 1.12f, -low, z - 0.01f), wide * 0.27f, 0.03f, Vector3.back);
        }
        foreach (float s in new[] { -1f, 1f }) StiltParts.Slat(r, look, hook + V(s * 0.1f, -0.05f, 0f), hook + V(s * 0.23f, -0.42f, -0.02f), 0.13f, 0.035f, Vector3.back);
        Slab(r, CityLooks.Linen, hook + V(0f, -0.05f, -0.025f), V(0.17f, 0.035f, 0.05f));
        if (sash) Slab(r, look == Tannin ? Wax : Tannin, hook + V(0f, -high * 0.5f, -0.02f), V(wide * 0.94f, 0.05f, 0.065f));
    }

    public static KitRecipe Chest(int seed, bool fine)
    {
        const float wide = 0.92f, deep = 0.46f;
        var r = New("chest", wide, deep, seed);
        r.Begin(KitPart.Plank, Pale);
        string body = fine ? Mangrove : Pale;
        foreach (float x in new[] { 0.1f, wide - 0.1f }) r.Box(Black, V(x - 0.05f, 0f, 0.03f), V(x + 0.05f, 0.07f, deep - 0.03f));
        r.Box(body, V(0f, 0.07f, 0f), V(wide, 0.38f, deep));
        r.Box(Black, V(-0.02f, 0.39f, -0.02f), V(wide + 0.02f, 0.44f, deep));
        foreach (float x in new[] { 0.16f, wide - 0.16f }) r.Box(Rope, V(x - 0.02f, 0.06f, -0.012f), V(x + 0.02f, 0.452f, deep));
        if (fine)
            for (int k = 0; k < 5; k++) Slab(r, Shell, V(wide * 0.5f + 0.09f * (k - 2), 0.22f + 0.035f * (k % 2), -0.004f), V(0.06f, 0.06f, 0.012f), 0f, 0f, 45f);
        Folded(r, V(wide * 0.68f, 0.44f, deep * 0.55f), 0.36f, 0.3f, 3 + (int)(2f * U(seed, 1, 7071)), seed);
        if (U(seed, 2, 7071) < 0.6f) StiltParts.Basket(r, V(wide * 0.22f, 0.44f, deep * 0.5f), 0.24f, 0.13f, Shell, seed);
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

    public static KitRecipe Rug(int seed, float wide, float deep, string look = null)
    {
        var r = New("floor mat", wide, deep, seed);
        look ??= U(seed, 1, 7099) < 0.5f ? Mat : CityLooks.Plait;
        r.Box(look, V(0f, 0f, 0f), V(wide, 0.012f, deep));
        foreach (float x in new[] { 0.1f, wide - 0.1f }) r.Box(look == Tannin ? CityLooks.Linen : Tannin, V(x - 0.03f, 0f, 0f), V(x + 0.03f, 0.014f, deep));
        return r;
    }

    public static KitRecipe Lamp(int seed, float drop)
    {
        var r = New("hung lamp", 0.4f, 0.4f, seed);
        var at = V(0.2f, Hook - drop, 0.2f);
        Bar(r, Rope, V(0.2f, Hook, 0.2f), at + Vector3.up * 0.3f, 0.016f);
        for (int k = 0; k < 3; k++)
        {
            float a = 2.094f * k + 0.4f;
            Bar(r, Rope, at + Vector3.up * 0.3f, at + V(0.11f * Mathf.Cos(a), 0.02f, 0.11f * Mathf.Sin(a)), 0.01f);
        }
        r.Add(SolidShape.Dome, Shell, at + Vector3.up * 0.01f, V(0.26f, 0.09f, 0.26f), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Smooth, Wax, at + Vector3.up * 0.09f, V(0.08f, 0.13f, 0.08f), Quaternion.identity);
        r.fire = V(0.2f, Hook - drop + 0.12f, 0.2f);
        return r;
    }

    public static KitRecipe Overhead(int seed, float wide, int kind)
    {
        var r = New("hung from the beams", wide, 0.4f, seed);
        int n = Mathf.Max(2, Mathf.RoundToInt(wide / 0.24f));
        for (int k = 0; k < n; k++)
        {
            float x = wide * (k + 0.5f) / n, drop = 0.1f + 0.16f * U(seed, k, 7101);
            var p = V(x, Hook - drop, 0.2f + 0.12f * (U(seed, k, 7103) - 0.5f));
            Bar(r, Rope, V(x, Hook, 0.2f), p, 0.012f);
            switch ((kind + (k % 4 == 3 ? 1 : 0)) % 4)
            {
                case 0: StiltParts.Fish(r, p, 0.3f + 0.12f * U(seed, k, 7105), 90f * U(seed, k, 7107), k % 2 == 0 ? CityLooks.Smoked : CityLooks.Stockfish); break;
                case 1:
                    for (int j = 0; j < 5; j++) StiltParts.Slat(r, j % 2 == 0 ? GreyNipa : OldNipa, p, p + V(0.035f * (j - 2), -0.26f - 0.04f * (j % 3), 0.02f * (j % 3 - 1)), 0.045f, 0.015f, Vector3.forward);
                    Disc(r, Rope, p + Vector3.down * 0.07f, 0.06f, 0.03f, SolidShape.Round);
                    break;
                case 2: StiltParts.Basket(r, p + Vector3.down * 0.24f, 0.22f, 0.17f, U(seed, k, 7109) < 0.5f ? Shell : CityLooks.Madder, seed + k); break;
                default:
                    for (int j = 0; j < 4; j++) r.Add(SolidShape.Dome, j % 2 == 0 ? Tannin : CityLooks.Madder, p + V(0f, -0.06f - 0.08f * j, 0f), V(0.09f, 0.08f, 0.09f), Quaternion.Euler(0f, 0f, 180f * (j % 2)));
                    break;
            }
        }
        return r;
    }

    public static KitRecipe Hanging(int seed, float wide, float high)
    {
        var r = New("wall cloth", wide, 0.08f, seed);
        string ground = U(seed, 1, 7111) < 0.55f ? Tannin : CityLooks.Madder;
        r.Box(ground, V(0f, 0.3f, 0.05f), V(wide, 0.3f + high, 0.075f));
        for (int k = 0; k < 3; k++) r.Box(k == 1 ? Wax : CityLooks.Linen, V(0f, 0.38f + (high - 0.16f) * k * 0.5f - 0.02f, 0.045f), V(wide, 0.4f + (high - 0.16f) * k * 0.5f, 0.05f));
        int n = Mathf.Max(2, Mathf.RoundToInt(wide / 0.34f));
        for (int k = 0; k < n; k++)
            for (int j = 0; j < 2; j++) Slab(r, (k + j) % 2 == 0 ? CityLooks.Linen : Shell, V(wide * (k + 0.5f) / n, 0.3f + high * (0.3f + 0.4f * j), 0.045f), V(0.1f, 0.1f, 0.012f), 0f, 0f, 45f);
        Bar(r, Grey, V(-0.05f, 0.31f + high, 0.05f), V(wide + 0.05f, 0.31f + high, 0.05f), 0.04f);
        return r;
    }

    public static KitRecipe Partition(int seed, float wide, float top)
    {
        var r = New("curtain", wide, 0.1f, seed);
        Bar(r, Grey, V(-0.02f, top, 0.05f), V(wide + 0.02f, top, 0.05f), 0.04f);
        Draped(r, U(seed, 1, 7113) < 0.6f ? Tannin : CityLooks.Madder, V(0f, top, 0.05f), V(wide, top, 0.05f), top - 0.12f, seed, 0f);
        return r;
    }
}
