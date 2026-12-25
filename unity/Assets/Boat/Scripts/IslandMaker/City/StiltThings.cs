using UnityEngine;

// What stands, hangs and lies in the stilt quarter's rooms (docs/design/studies/city-from-ground/quarters/stilt/inside/; the guide, docs/design/cities/stilt/furniture.md), each a small building kit recipe of the city's own stuff in its own frame: x along its front from the left, z from its front (0, where a person stands) to its back (its depth, the wall), y up from the floor it stands on. The beds (a mat on split poles with its net gathered up, two one over the other, a mat on the loft's boards, a hammock, a hung cradle), the mud hearth with its hearthstone, its smoke rack and its spark board, the low table laid, the water jar, the hung shelf, the pegs with the household's clothes, the chest, and the stores. The trades' work is in StiltTrades, where each thing stands in StiltInside.
public static partial class StiltThings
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
