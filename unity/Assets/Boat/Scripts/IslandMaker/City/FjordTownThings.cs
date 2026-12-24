using System;
using UnityEngine;

// The fjord town's things out of doors (#1028), each a building kit recipe about its own middle (x along it, z across, y = 0 the ground, the deck or the water it stands on): the clinker rowing boat and the square-sailed cargo boat, moored still things and not boats to sail; the A-framed rack of split fish drying and the poles hung with nets; the hay rack; barrels, bales of dried fish, chests, sacks, a handcart, a loaded sledge, stacked boards and logs, split firewood, a bench, a washing line, a chopping block, a cart wheel, and the market's stalls with their goods.
public static class FjordTownThings
{
    public const float RowboatLong = 5.4f, RowboatWide = 1.45f, CargoLong = 14.5f, CargoWide = 4.5f, CargoStern = 0.7f, RackHigh = 3.1f, RackHalf = 1.15f, StallWide = 2.6f, StallDeep = 1.5f;

    static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    static float H(int seed, int k, int salt) => KitNoise.Hash(seed, k, salt);

    static KitRecipe Recipe(string type, float wide, float deep, int seed) => new(FjordTownKit.Id, type, BuildingRole.Furniture, false, wide, deep, seed);

    static Quaternion Yaw(float degrees) => Quaternion.Euler(0f, degrees, 0f);

    static float Breadth(float t, float stern) => t < 0f && stern > 0f ? 1f - (1f - stern) * Mathf.Pow(-t, 2.6f) : 1f - Mathf.Pow(Mathf.Abs(t), t < 0f ? 2.3f : 2.2f);

    static void Hull(KitRecipe r, float length, float beam, float keel, float side, float rise, int strakes, int stations, string look, string top, float thick, float stern = 0f)
    {
        Vector3 On(float t, float u, int s)
        {
            float half = beam * 0.5f * Breadth(t, stern) * Mathf.Pow(u, (stern > 0f ? 0.32f : 0.5f) + 0.25f * Mathf.Abs(t));
            float low = keel + rise * 0.35f * Mathf.Pow(Mathf.Abs(t), 4f), high = side + rise * Mathf.Pow(Mathf.Abs(t), 2.4f) * (t < 0f ? 0.7f : 1f);
            return new Vector3(length * 0.5f * t * (0.88f + 0.12f * u), Mathf.Lerp(low, high, u), s * half);
        }
        foreach (int s in new[] { -1, 1 })
            for (int j = 0; j < strakes; j++)
            {
                string l = j == strakes - 1 ? top : look;
                r.Begin(KitPart.Plank, l);
                for (int i = 0; i < stations; i++)
                {
                    float t0 = 2f * i / stations - 1f, t1 = 2f * (i + 1) / stations - 1f, u0 = (float)j / strakes, u1 = (j + 1f) / strakes;
                    Vector3 a = On(t0, u0, s), b = On(t1, u0, s), c = On(t1, u1, s), d = On(t0, u1, s);
                    var along = (b + c - a - d) * 0.5f;
                    var up = (c + d - a - b) * 0.5f;
                    var outward = Vector3.Cross(along, up).normalized;
                    if (outward.z * s < 0f) outward = -outward;
                    r.Add(SolidShape.Box, l, (a + b + c + d) * 0.25f + outward * (0.35f * thick * (j % 2)), new Vector3(thick, up.magnitude * 1.12f, along.magnitude * 1.05f), Quaternion.LookRotation(along.normalized, up.normalized));
                }
            }
        r.Begin(KitPart.Beam, look);
        for (int i = 0; i < 4; i++) KitParts.Beam(r, look, On(0.5f * i - 1f, 0.02f, 1), On(0.5f * (i + 1) - 1f, 0.02f, 1), thick * 2.6f, false);
        KitParts.Beam(r, top, On(0.97f, 0f, 1), On(1f, 1f, 1) + new Vector3(0.1f, rise * 0.22f, 0f), thick * 2.4f, false);
        if (stern <= 0f) KitParts.Beam(r, top, On(-0.97f, 0f, 1), On(-1f, 1f, 1) + new Vector3(-0.08f, rise * 0.18f, 0f), thick * 2.4f, false);
        else
        {
            Vector3 low = On(-1f, 0f, 1), high = On(-1f, 1f, 1);
            r.Add(SolidShape.Box, look, (low + new Vector3(high.x, high.y, 0f)) * 0.5f, new Vector3(thick * 1.5f, high.y - low.y, high.z * 1.86f), Quaternion.identity);
            r.Box(top, new Vector3(high.x - 0.1f, high.y - 0.24f, -high.z - 0.04f), new Vector3(high.x + 0.06f, high.y + 0.06f, high.z + 0.04f));
        }
    }

    public static KitRecipe Rowboat(int seed, bool afloat, bool oars = true)
    {
        var r = Recipe("rowing boat", RowboatLong, RowboatWide, seed);
        r.Fine();
        float keel = afloat ? -0.2f : 0.06f, side = keel + 0.56f;
        string look = U(seed, 1, 3501) < 0.6f ? CityLooks.Tarred : CityLooks.WornPlank, top = U(seed, 2, 3501) < 0.35f ? CityLooks.WhiteBoard : U(seed, 2, 3501) < 0.6f ? CityLooks.RedBoard : CityLooks.WornPlank;
        Hull(r, RowboatLong, RowboatWide, keel, side, 0.42f, 3, 8, look, top, 0.035f);
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        r.Box(CityLooks.WornPlank, new Vector3(-1.35f, keel + 0.1f, -0.24f), new Vector3(1.35f, keel + 0.14f, 0.24f));
        foreach (float x in new[] { -1.15f, 0f, 1.15f })
        {
            float half = RowboatWide * 0.5f * Breadth(x * 2f / RowboatLong, 0f) * 0.9f;
            r.Box(CityLooks.WornPlank, new Vector3(x - 0.12f, side - 0.2f, -half + 0.05f), new Vector3(x + 0.12f, side - 0.16f, half - 0.05f));
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, look, new Vector3(x + 0.32f, keel + 0.32f, s * half * 0.82f), new Vector3(0.06f, 0.52f, 0.05f), Quaternion.Euler(-s * -28f, 0f, 0f));
        }
        if (oars)
            foreach (float s in new[] { -1f, 1f })
            {
                KitParts.Beam(r, CityLooks.Pole, new Vector3(-1.5f, side - 0.11f, s * 0.2f), new Vector3(1.35f, side - 0.08f, s * 0.3f), 0.055f);
                r.Add(SolidShape.Box, CityLooks.Pole, new Vector3(1.6f, side - 0.08f, s * 0.31f), new Vector3(0.6f, 0.03f, 0.13f), Yaw(-s * 2f));
            }
        if (!afloat)
            foreach (float x in new[] { -1.3f, 1.3f }) r.Box(CityLooks.OldLog, new Vector3(x - 0.09f, -0.12f, -0.6f), new Vector3(x + 0.09f, 0.07f, 0.6f));
        r.FineTo();
        r.PlainBox(look, new Vector3(-1.7f, keel, -0.52f), new Vector3(1.7f, side - 0.06f, 0.52f));
        r.PlainBox(top, new Vector3(-1.75f, side - 0.12f, -0.64f), new Vector3(1.75f, side + 0.05f, 0.64f));
        foreach (float s in new[] { -1f, 1f }) r.Plain(SolidShape.Box, top, new Vector3(s * 2.15f, side + 0.04f, 0f), new Vector3(1.1f, 0.36f, 0.42f), Quaternion.Euler(0f, 0f, s * 16f));
        r.PlainBox(CityLooks.Opening, new Vector3(-1.5f, side + 0.03f, -0.5f), new Vector3(1.5f, side + 0.07f, 0.5f));
        return r;
    }

    public static KitRecipe CargoBoat(int seed)
    {
        var r = Recipe("cargo boat", CargoLong, CargoWide, seed);
        r.Fine();
        const float keel = -1.05f, side = 1.35f, deck = 0.95f;
        string look = CityLooks.Tarred, plank = CityLooks.WornPlank, mast = CityLooks.Pole;
        Hull(r, CargoLong, CargoWide, keel, side, 1.35f, 6, 12, look, CityLooks.RedBoard, 0.07f, CargoStern);
        r.Begin(KitPart.Decking, plank);
        for (int k = 0; k < 9; k++)
        {
            float z = (k - 4f) * 0.42f, aft = -0.9f, fore = 0.9f;
            bool Fits(float t) => CargoWide * 0.5f * Breadth(t, CargoStern) * 0.76f > Mathf.Abs(z) + 0.2f;
            while (aft < 0f && !Fits(aft)) aft += 0.02f;
            while (fore > 0f && !Fits(fore)) fore -= 0.02f;
            r.Box(k % 2 == 0 ? plank : CityLooks.OldPlank, new Vector3(CargoLong * 0.5f * aft, deck - 0.05f, z - 0.2f), new Vector3(CargoLong * 0.5f * fore, deck, z + 0.2f));
        }
        float x0 = -CargoLong * 0.45f, x1 = x0 + 3.5f, half = 1.18f, high = deck + 1.3f;
        r.Begin(KitPart.Wall, CityLooks.RedBoard);
        foreach (var f in TimberFace.Round(x0, -half, x1, half)) TimberParts.Clad(r, f, CityLooks.RedBoard, TimberCladding.Lapped, deck, high, 0f, f.length < 3f ? new[] { new TimberHole(f.length * 0.5f, deck + 0.1f, 0.7f, 1.2f) } : new[] { new TimberHole(1f, deck + 0.6f, 0.5f, 0.4f), new TimberHole(2.6f, deck + 0.6f, 0.5f, 0.4f) }, seed);
        foreach (int k in new[] { 0, 2 })
            foreach (float x in new[] { 1f, 2.6f }) TimberParts.Window(r, TimberFace.Round(x0, -half, x1, half)[k], new TimberHole(x, deck + 0.6f, 0.5f, 0.4f), CityLooks.WhiteBoard, 2, 1);
        r.Box(CityLooks.Opening, new Vector3(x0 + 0.12f, deck, -half + 0.12f), new Vector3(x1 - 0.12f, high - 0.05f, half - 0.12f));
        TimberParts.Corners(r, TimberFace.Round(x0, -half, x1, half), CityLooks.WhiteBoard, deck, high);
        TimberParts.Roof(r, CityLooks.OldPlank, null, x0, -half, x1, half, high, 0.42f, false, seed, 0.12f, 0.15f, 0.12f);
        r.Begin(KitPart.Panel, plank);
        r.Box(plank, new Vector3(-0.9f, deck, -1.1f), new Vector3(1.6f, deck + 0.32f, 1.1f));
        for (int k = 0; k < 3; k++) Barrel(r, new Vector3(2.7f + 0.62f * k, deck, -0.85f + 0.1f * k), seed + k);
        Bale(r, new Vector3(2.8f, deck, 0.7f), 0f, 2, seed);
        float mx = 1.95f, top = 13.2f;
        r.Begin(KitPart.Post, mast);
        r.Add(SolidShape.Smooth, mast, new Vector3(mx, (top + deck) * 0.5f, 0f), new Vector3(0.27f, top - deck, 0.27f), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(mx, top + 0.1f, 0f), new Vector3(0.34f, 0.26f, 0.34f), Quaternion.identity);
        var yard = Yaw(9f);
        float yy = 5.1f, reachY = 4.1f;
        Vector3 Y(float t, float up, float outBy) => new Vector3(mx, yy + up, 0f) + yard * new Vector3(t * reachY, 0f, 0.3f + outBy);
        KitParts.Beam(r, mast, Y(-1f, 0f, 0f), Y(1f, 0.25f, 0f), 0.17f);
        r.Begin(KitPart.Panel, CityLooks.SailLook);
        for (int k = 0; k < 11; k++)
        {
            float a = -0.92f + 1.84f * k / 11f, b = -0.92f + 1.84f * (k + 1) / 11f, sag = 0.2f + 0.17f * Mathf.Sin(Mathf.PI * (k + 0.5f) / 11f) + 0.02f * H(seed, k, 3503);
            KitParts.Beam(r, CityLooks.SailLook, Y(a, 0.125f * a - sag, 0.05f), Y(b, 0.125f * b - sag, 0.05f), 0.3f + 0.04f * U(seed, k, 3505));
            KitParts.Beam(r, CityLooks.Rope, Y(b, 0.125f * b + 0.1f, 0f), Y(b, 0.125f * b - sag - 0.24f, 0.05f), 0.045f);
        }
        void Line(Vector3 a, Vector3 b, float thick = 0.035f) => KitParts.Beam(r, CityLooks.Rope, a, b, thick);
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float x in new[] { -0.7f, -0.1f, 0.5f }) Line(new Vector3(mx + x, side + 0.05f, s * CargoWide * 0.47f), new Vector3(mx, top - 1.1f, s * 0.12f));
            Line(Y(s, 0.12f + 0.12f * s, 0f), new Vector3(mx, top - 2.2f, 0f));
        }
        Line(new Vector3(CargoLong * 0.49f, side + 1.4f, 0f), new Vector3(mx, top - 0.7f, 0f));
        Line(new Vector3(x0 - 0.1f, high + 0.1f, 0f), new Vector3(mx, top - 0.7f, 0f));
        Line(new Vector3(mx, top - 0.9f, 0f), new Vector3(mx, yy + 0.2f, 0.24f), 0.05f);
        r.Add(SolidShape.Box, CityLooks.RedBoard, new Vector3(-CargoLong * 0.485f, 0.55f, 0f), new Vector3(0.75f, 3f, 0.09f), Quaternion.Euler(0f, 0f, -5f));
        KitParts.Beam(r, plank, new Vector3(-CargoLong * 0.49f, 2.1f, 0f), new Vector3(-CargoLong * 0.41f, 2.75f, 0f), 0.11f);
        r.FineTo();
        r.PlainBox(look, new Vector3(-CargoLong * 0.49f, -0.4f, -CargoWide * 0.4f), new Vector3(CargoLong * 0.22f, 1.2f, CargoWide * 0.4f));
        r.PlainBox(look, new Vector3(CargoLong * 0.2f, -0.4f, -CargoWide * 0.27f), new Vector3(CargoLong * 0.38f, 1.4f, CargoWide * 0.27f));
        r.Plain(SolidShape.Box, look, new Vector3(CargoLong * 0.42f, 1.2f, 0f), new Vector3(2.2f, 1.9f, 0.9f), Quaternion.Euler(0f, 0f, 22f));
        foreach (float s in new[] { -1f, 1f })
        {
            r.PlainBox(CityLooks.RedBoard, new Vector3(-CargoLong * 0.49f, 1.05f, s * CargoWide * 0.45f - 0.12f), new Vector3(CargoLong * 0.22f, 1.5f, s * CargoWide * 0.45f + 0.12f));
            r.Plain(SolidShape.Box, CityLooks.RedBoard, new Vector3(CargoLong * 0.35f, 1.75f, s * CargoWide * 0.24f), new Vector3(4.4f, 0.45f, 0.16f), Quaternion.Euler(0f, s * 23f, 11f));
        }
        r.PlainBox(plank, new Vector3(-CargoLong * 0.45f, deck, -CargoWide * 0.38f), new Vector3(CargoLong * 0.3f, deck + 0.28f, CargoWide * 0.38f));
        r.PlainBox(CityLooks.RedBoard, new Vector3(x0, deck, -half), new Vector3(x1, high, half));
        r.Plain(SolidShape.Prism, CityLooks.OldPlank, new Vector3((x0 + x1) * 0.5f, high + 0.24f, 0f), new Vector3(half * 2.3f, 0.5f, x1 - x0 + 0.3f), Yaw(90f));
        r.PlainBox(mast, new Vector3(mx - 0.14f, deck, -0.14f), new Vector3(mx + 0.14f, top, 0.14f));
        r.Plain(SolidShape.Box, CityLooks.SailLook, new Vector3(mx, yy - 0.2f, 0.3f), new Vector3(reachY * 1.9f, 0.42f, 0.36f), yard);
        return r;
    }

    public static void Barrel(KitRecipe r, Vector3 at, int seed, bool lying = false, float turn = 0f, float size = 1f)
    {
        float high = 0.84f * size, wide = 0.5f * size;
        var up = lying ? Yaw(turn) * Quaternion.Euler(90f, 0f, 0f) : Quaternion.identity;
        var mid = at + Vector3.up * (lying ? wide * 0.56f : high * 0.5f);
        string look = U(seed, 3, 3507) < 0.35f ? CityLooks.OldPlank : CityLooks.WornPlank;
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Smooth, look, mid, new Vector3(wide, high, wide), up);
        r.Add(SolidShape.Smooth, look, mid, new Vector3(wide * 1.13f, high * 0.56f, wide * 1.13f), up);
        foreach (float s in new[] { -0.4f, -0.24f, 0.24f, 0.4f }) r.Add(SolidShape.Round, CityLooks.Tarred, mid + up * new Vector3(0f, s * high, 0f), new Vector3(wide * (Mathf.Abs(s) > 0.3f ? 1.08f : 1.19f), 0.045f, wide * (Mathf.Abs(s) > 0.3f ? 1.08f : 1.19f)), up);
        if (!lying) r.Add(SolidShape.Round, CityLooks.OldPlank, mid + Vector3.up * (high * 0.5f - 0.01f), new Vector3(wide * 0.9f, 0.03f, wide * 0.9f), Quaternion.identity);
    }

    public static void Bale(KitRecipe r, Vector3 at, float turn, int high, int seed)
    {
        var y = Yaw(turn);
        for (int k = 0; k < high * 2; k++)
        {
            float x = (k % 2) * 0.62f - 0.31f + 0.04f * H(seed, k, 3509), up = (k / 2) * 0.36f + 0.18f;
            var mid = at + y * new Vector3(x, up, 0f);
            var t = y * Yaw(5f * H(seed, k, 3511));
            r.Begin(KitPart.Panel, CityLooks.Stockfish);
            for (int j = 0; j < 5; j++) r.Add(SolidShape.Box, CityLooks.Stockfish, mid + t * new Vector3(0.02f * H(seed, k * 7 + j, 3513), -0.14f + 0.07f * j, 0.03f * H(seed, k * 7 + j, 3515)), new Vector3(0.52f + 0.05f * H(seed, k * 7 + j, 3517), 0.062f, 0.84f + 0.1f * H(seed, k * 7 + j, 3519)), t * Yaw(4f * H(seed, k * 7 + j, 3521)));
            foreach (float z in new[] { -0.22f, 0.22f }) r.Add(SolidShape.Box, CityLooks.Rope, mid + t * new Vector3(0f, 0f, z), new Vector3(0.6f, 0.37f, 0.035f), t);
        }
    }

    public static void Chest(KitRecipe r, Vector3 at, float turn, float wide, float high, float deep, string look)
    {
        var y = Yaw(turn);
        r.Begin(KitPart.Plank, look);
        r.Add(SolidShape.Box, CityLooks.OldPlank, at + Vector3.up * (high * 0.5f), new Vector3(wide - 0.04f, high - 0.03f, deep - 0.04f), y);
        int rows = Mathf.Max(2, Mathf.RoundToInt(high / 0.16f));
        for (int k = 0; k < rows; k++) r.Add(SolidShape.Box, look, at + Vector3.up * (high * (k + 0.5f) / rows), new Vector3(wide, high / rows - 0.018f, deep), y);
        foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, look, at + y * new Vector3(s * (wide * 0.5f - 0.09f), 0f, 0f) + Vector3.up * (high * 0.5f), new Vector3(0.09f, high + 0.01f, deep + 0.045f), y);
    }

    public static void Sack(KitRecipe r, Vector3 at, float turn, int seed)
    {
        string look = U(seed, 1, 3523) < 0.5f ? CityLooks.Cloth : CityLooks.Mat;
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Dome, look, at + Vector3.up * 0.3f, new Vector3(0.52f, 0.6f, 0.42f), Yaw(turn) * Quaternion.Euler(6f * H(seed, 2, 3523), 0f, 7f * H(seed, 3, 3523)));
        r.Add(SolidShape.Round, CityLooks.Rope, at + Vector3.up * 0.6f, new Vector3(0.15f, 0.08f, 0.15f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, look, at + Vector3.up * 0.68f, new Vector3(0.26f, 0.16f, 0.24f), Yaw(turn) * Quaternion.Euler(180f, 0f, 0f));
    }

    public static KitRecipe Goods(int seed, int which)
    {
        var r = Recipe(new[] { "fish barrels", "bales of dried fish", "chests", "sacks and barrels" }[which], 1.7f, 1.05f, seed);
        r.Fine();
        switch (which)
        {
            case 0:
                foreach (var (x, z) in new[] { (-0.52f, 0.12f), (0.1f, 0.2f), (0.62f, 0.05f) }) Barrel(r, new Vector3(x, 0f, z), seed + (int)(x * 9f));
                if (U(seed, 1, 3525) < 0.6f) Barrel(r, new Vector3(-0.2f, 0.84f, 0.17f), seed + 7);
                break;
            case 1:
                r.Begin(KitPart.Plank, CityLooks.OldPlank);
                foreach (float z in new[] { -0.3f, 0.3f }) r.Box(CityLooks.OldPlank, new Vector3(-0.72f, 0f, z - 0.06f), new Vector3(0.72f, 0.09f, z + 0.06f));
                Bale(r, new Vector3(0f, 0.09f, 0f), 0f, U(seed, 2, 3525) < 0.5f ? 3 : 2, seed);
                break;
            case 2:
                Chest(r, new Vector3(-0.38f, 0f, 0.05f), 4f * H(seed, 1, 3527), 0.8f, 0.5f, 0.55f, CityLooks.WornPlank);
                Chest(r, new Vector3(0.48f, 0f, 0.1f), 9f * H(seed, 2, 3527), 0.66f, 0.62f, 0.6f, CityLooks.FreshPlank);
                Chest(r, new Vector3(-0.33f, 0.5f, 0.08f), 14f * H(seed, 3, 3527), 0.6f, 0.38f, 0.45f, CityLooks.WornPlank);
                break;
            default:
                Barrel(r, new Vector3(0.55f, 0f, 0.15f), seed);
                for (int k = 0; k < 3; k++) Sack(r, new Vector3(-0.6f + 0.42f * k, 0f, 0.1f * H(seed, k, 3529)), 40f * H(seed, k, 3531), seed + k);
                break;
        }
        r.FineTo();
        r.PlainBox(which == 1 ? CityLooks.Stockfish : which == 3 ? CityLooks.Cloth : CityLooks.WornPlank, new Vector3(-0.72f, 0f, -0.25f), new Vector3(0.72f, which == 1 ? 0.85f : 0.72f, 0.42f));
        return r;
    }

    static void WheelAt(KitRecipe r, Vector3 at, float across, Quaternion turn)
    {
        const int parts = 10;
        string look = CityLooks.WornPlank;
        r.Begin(KitPart.Beam, look);
        for (int i = 0; i < parts; i++)
        {
            var t = turn * Quaternion.Euler(0f, 0f, 360f * i / parts);
            r.Add(SolidShape.Box, look, at + t * new Vector3(0f, across * 0.5f - 0.045f, 0f), new Vector3(across * Mathf.Sin(Mathf.PI / parts) + 0.03f, 0.085f, 0.07f), t);
        }
        for (int i = 0; i < 4; i++) r.Add(SolidShape.Box, look, at, new Vector3(0.05f, across - 0.1f, 0.04f), turn * Quaternion.Euler(0f, 0f, 45f * i));
        r.Add(SolidShape.Round, CityLooks.OldLog, at, new Vector3(0.19f, 0.22f, 0.19f), turn * Quaternion.Euler(90f, 0f, 0f));
    }

    public static KitRecipe Handcart(int seed)
    {
        var r = Recipe("handcart", 2.5f, 1.15f, seed);
        r.Fine();
        string look = CityLooks.WornPlank;
        foreach (float s in new[] { -1f, 1f })
        {
            WheelAt(r, new Vector3(-0.2f, 0.46f, s * 0.55f), 0.92f, Quaternion.identity);
            KitParts.Beam(r, CityLooks.OldLog, new Vector3(-0.95f, 0.56f, s * 0.36f), new Vector3(1.25f, 0.5f, s * 0.3f), 0.07f, false);
            r.Add(SolidShape.Box, look, new Vector3(-0.25f, 0.8f, s * 0.43f), new Vector3(1.4f, 0.36f, 0.035f), Quaternion.Euler(s * 7f, 0f, 0f));
        }
        KitParts.Beam(r, CityLooks.OldLog, new Vector3(-0.2f, 0.46f, -0.56f), new Vector3(-0.2f, 0.46f, 0.56f), 0.07f);
        r.Box(look, new Vector3(-0.95f, 0.6f, -0.41f), new Vector3(0.45f, 0.64f, 0.41f));
        r.Box(look, new Vector3(-0.97f, 0.62f, -0.42f), new Vector3(-0.93f, 0.95f, 0.42f));
        KitParts.Beam(r, CityLooks.OldLog, new Vector3(0.75f, 0f, 0f), new Vector3(0.62f, 0.52f, 0f), 0.06f, false);
        if (U(seed, 1, 3533) < 0.6f) for (int k = 0; k < 2; k++) Sack(r, new Vector3(-0.6f + 0.5f * k, 0.62f, 0f), 30f * k, seed + k);
        else Chest(r, new Vector3(-0.3f, 0.64f, 0f), 6f, 0.8f, 0.4f, 0.6f, CityLooks.FreshPlank);
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.95f, 0.3f, -0.4f), new Vector3(0.7f, 0.75f, 0.4f));
        return r;
    }

    public static KitRecipe Sledge(int seed)
    {
        var r = Recipe("sledge", 2.4f, 0.9f, seed);
        r.Fine();
        string look = CityLooks.WornPlank;
        r.Begin(KitPart.Beam, look);
        foreach (float s in new[] { -1f, 1f })
        {
            r.Box(look, new Vector3(-1.1f, 0f, s * 0.36f - 0.035f), new Vector3(0.8f, 0.09f, s * 0.36f + 0.035f));
            r.Add(SolidShape.Box, look, new Vector3(0.93f, 0.12f, s * 0.36f), new Vector3(0.4f, 0.075f, 0.065f), Quaternion.Euler(0f, 0f, 32f));
            r.Add(SolidShape.Box, look, new Vector3(1.13f, 0.32f, s * 0.36f), new Vector3(0.28f, 0.07f, 0.06f), Quaternion.Euler(0f, 0f, 68f));
            foreach (float x in new[] { -0.85f, -0.1f, 0.6f }) r.Box(look, new Vector3(x - 0.04f, 0.08f, s * 0.36f - 0.03f), new Vector3(x + 0.04f, 0.32f, s * 0.36f + 0.03f));
        }
        foreach (float x in new[] { -0.85f, -0.1f, 0.6f }) r.Box(look, new Vector3(x - 0.05f, 0.3f, -0.42f), new Vector3(x + 0.05f, 0.37f, 0.42f));
        for (int k = 0; k < 4; k++) r.Box(CityLooks.OldPlank, new Vector3(-1.05f, 0.37f, -0.38f + 0.2f * k), new Vector3(0.75f, 0.4f, -0.22f + 0.2f * k));
        if (U(seed, 1, 3535) < 0.65f)
            for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, k % 2 == 0 ? CityLooks.Log : CityLooks.OldLog, new Vector3(-0.15f + 0.08f * H(seed, k, 3537), k < 4 ? 0.49f : 0.66f, k < 4 ? -0.28f + 0.185f * k : -0.1f + 0.19f * (k - 4)), new Vector3(0.18f, 1.7f, 0.18f), Quaternion.Euler(0f, 0f, 90f));
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.95f, 0.3f, -0.4f), new Vector3(0.7f, 0.75f, 0.4f));
        return r;
    }

    public static KitRecipe Boards(int seed)
    {
        var r = Recipe("stacked boards", 4.3f, 1.3f, seed);
        r.Fine();
        for (int row = 0; row < 7; row++)
        {
            r.Begin(KitPart.Plank, CityLooks.FreshPlank);
            float y = 0.14f + row * 0.12f;
            foreach (float x in new[] { -1.6f, 0f, 1.6f }) r.Box(CityLooks.OldPlank, new Vector3(x - 0.05f, row == 0 ? -0.05f : y - 0.07f, -0.6f), new Vector3(x + 0.05f, y, 0.6f));
            for (int k = 0; k < 4; k++)
            {
                float shift = 0.13f * H(seed, row * 5 + k, 3539);
                string look = U(seed, row * 5 + k, 3541) < 0.45f ? CityLooks.FreshPlank : CityLooks.WornPlank;
                r.Box(look, new Vector3(-2.05f + shift, y, -0.59f + 0.3f * k), new Vector3(2f + shift, y + 0.05f, -0.31f + 0.3f * k));
            }
        }
        r.FineTo();
        r.PlainBox(CityLooks.FreshPlank, new Vector3(-2.05f, 0f, -0.6f), new Vector3(2.05f, 0.92f, 0.6f));
        return r;
    }

    public static KitRecipe Logs(int seed)
    {
        var r = Recipe("stacked logs", 4.6f, 1.6f, seed);
        r.Fine();
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < 5 - row; k++)
            {
                float thick = 0.29f + 0.05f * U(seed, row * 6 + k, 3543);
                r.Begin(KitPart.Beam, CityLooks.Log);
                r.Add(SolidShape.Smooth, U(seed, row * 6 + k, 3545) < 0.5f ? CityLooks.Log : CityLooks.OldLog, new Vector3(0.2f * H(seed, row * 6 + k, 3547), 0.15f + row * 0.27f, (k - (4 - row) * 0.5f) * 0.32f), new Vector3(thick, 4.1f + 0.3f * H(seed, row * 6 + k, 3549), thick), Quaternion.Euler(0f, 0f, 90f));
            }
        r.Begin(KitPart.Post, CityLooks.Pole);
        foreach (float s in new[] { -1f, 1f }) foreach (float x in new[] { -1.5f, 1.5f }) KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.3f, s * 0.85f), 0.85f, 0.09f);
        r.FineTo();
        r.Plain(SolidShape.Prism, CityLooks.Log, new Vector3(0f, 0.56f, 0f), new Vector3(1.8f, 1.15f, 4.2f), Yaw(90f));
        return r;
    }

    public static KitRecipe Woodpile(int seed, float wide)
    {
        const float high = 1.08f, long1 = 0.42f;
        var r = Recipe("woodpile", wide, 0.5f, seed);
        r.Fine();
        r.Begin(KitPart.Beam, CityLooks.Log);
        foreach (float z in new[] { -0.13f, 0.13f }) r.Box(CityLooks.OldLog, new Vector3(-wide * 0.5f, -0.06f, z - 0.05f), new Vector3(wide * 0.5f, 0.06f, z + 0.05f));
        r.Box(CityLooks.LogEnds, new Vector3(-wide * 0.5f + 0.05f, 0.06f, -long1 * 0.5f), new Vector3(wide * 0.5f - 0.05f, high - 0.1f, long1 * 0.5f));
        int k = 0;
        for (float x = -wide * 0.5f + 0.16f; x < wide * 0.5f - 0.1f; x += 0.14f + 0.05f * U(seed, k, 3557), k++)
        {
            float u = U(seed, k, 3551);
            r.Add(SolidShape.Prism, u < 0.3f ? CityLooks.FreshPlank : u < 0.75f ? CityLooks.Log : CityLooks.OldLog, new Vector3(x, high - 0.075f + 0.02f * H(seed, k, 3559), 0.03f * H(seed, k, 3553)), new Vector3(0.21f, 0.165f, long1), Quaternion.Euler(0f, 0f, (k % 2) * 180f + 26f * H(seed, k, 3555)));
        }
        r.Begin(KitPart.Post, CityLooks.Pole);
        foreach (float s in new[] { -1f, 1f }) r.Box(CityLooks.Pole, new Vector3(s * wide * 0.5f - 0.05f, -0.3f, -0.06f), new Vector3(s * wide * 0.5f + 0.05f, high + 0.12f, 0.06f));
        r.FineTo();
        r.PlainBox(CityLooks.Log, new Vector3(-wide * 0.5f, 0f, -long1 * 0.5f), new Vector3(wide * 0.5f, high, long1 * 0.5f));
        return r;
    }

    public static KitRecipe Bench(int seed)
    {
        var r = Recipe("bench by the door", 1.4f, 0.42f, seed);
        r.Fine();
        string look = CityLooks.WornPlank;
        r.Begin(KitPart.Plank, look);
        foreach (float z in new[] { -0.09f, 0.1f }) r.Box(look, new Vector3(-0.68f, 0.42f, z - 0.085f), new Vector3(0.68f, 0.47f, z + 0.085f));
        foreach (float s in new[] { -1f, 1f })
        {
            r.Box(look, new Vector3(s * 0.5f - 0.03f, -0.08f, -0.15f), new Vector3(s * 0.5f + 0.03f, 0.42f, 0.17f));
            r.Add(SolidShape.Box, look, new Vector3(s * 0.38f, 0.32f, 0f), new Vector3(0.05f, 0.3f, 0.07f), Quaternion.Euler(0f, 0f, s * 45f));
        }
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.5f, 0f, -0.15f), new Vector3(0.5f, 0.45f, 0.15f));
        r.Rest(new Vector3(0f, 0.47f, -0.02f), 180f, RestPose.Seat, 2);
        return r;
    }

    public static KitRecipe Washing(int seed, float wide)
    {
        const float high = 2.05f;
        var r = Recipe("washing line", wide, 0.5f, seed);
        r.Fine();
        float Sag(float x) => high - 0.24f * (1f - 4f * x * x / (wide * wide));
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, CityLooks.Pole, new Vector3(s * wide * 0.5f, -0.35f, 0f), new Vector3(s * (wide * 0.5f + 0.07f), high + 0.12f, 0f), 0.09f);
            KitParts.Beam(r, CityLooks.Pole, new Vector3(s * (wide * 0.5f + 0.75f), -0.1f, 0f), new Vector3(s * (wide * 0.5f + 0.06f), high - 0.3f, 0f), 0.06f);
        }
        const int parts = 6;
        for (int k = 0; k < parts; k++)
        {
            float a = wide * ((float)k / parts - 0.5f), b = wide * ((k + 1f) / parts - 0.5f);
            KitParts.Beam(r, CityLooks.Rope, new Vector3(a, Sag(a), 0f), new Vector3(b, Sag(b), 0f), 0.028f);
        }
        int n = 0;
        for (float x = -wide * 0.5f + 0.35f; x < wide * 0.5f - 0.5f; n++)
        {
            float u = U(seed, n, 3557), w = u < 0.35f ? 1.05f : u < 0.7f ? 0.62f : 0.42f, drop = u < 0.35f ? 1.15f : u < 0.7f ? 0.8f : 0.6f;
            if (x + w > wide * 0.5f - 0.2f) break;
            string look = new[] { CityLooks.Linen, CityLooks.Linen, CityLooks.Cloth, CityLooks.Woad, CityLooks.Madder }[Mathf.Min(4, (int)(5f * U(seed, n, 3559)))];
            float mid = x + w * 0.5f, top = Sag(mid), swing = 7f * H(seed, n, 3561);
            var t = Quaternion.Euler(swing, 0f, 0f);
            r.Begin(KitPart.Panel, look);
            const int folds = 3;
            for (int f = 0; f < folds; f++) r.Add(SolidShape.Box, look, new Vector3(x + w * (f + 0.5f) / folds, top, 0f) + t * new Vector3(0f, -drop * 0.5f, 0.018f * (f % 2)), new Vector3(w / folds + 0.01f, drop * (0.96f + 0.05f * U(seed, n * 5 + f, 3563)), 0.018f), t * Yaw(9f * (f - 1)));
            if (u is >= 0.35f and < 0.7f)
                foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, look, new Vector3(mid + s * (w * 0.5f + 0.1f), top - 0.24f, 0f), new Vector3(0.18f, 0.5f, 0.018f), t * Quaternion.Euler(0f, 0f, s * 13f));
            x += w + 0.14f + (u is >= 0.35f and < 0.7f ? 0.3f : 0.05f);
        }
        r.FineTo();
        r.PlainBox(CityLooks.Linen, new Vector3(-wide * 0.36f, high - 1f, -0.02f), new Vector3(wide * 0.3f, high - 0.2f, 0.02f));
        return r;
    }

    public static KitRecipe ChoppingBlock(int seed)
    {
        var r = Recipe("chopping block", 1.4f, 1.1f, seed);
        r.Fine();
        r.Begin(KitPart.Tub, CityLooks.Log);
        r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(0f, 0.24f, 0f), new Vector3(0.5f, 0.52f, 0.5f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Pole, new Vector3(0.05f, 0.56f, 0.02f), new Vector3(0.52f, 0.98f, 0.1f), 0.045f);
        r.Add(SolidShape.Box, CityLooks.Dulled, new Vector3(0.05f, 0.56f, 0.02f), new Vector3(0.2f, 0.13f, 0.035f), Quaternion.Euler(0f, -10f, -46f));
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Prism, k % 3 == 0 ? CityLooks.FreshPlank : CityLooks.Log, new Vector3(0.62f * H(seed, k, 3565), 0.06f, 0.45f * H(seed, k, 3567)), new Vector3(0.18f, 0.13f, 0.42f), Yaw(180f * U(seed, k, 3569)));
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.5f, 0f, -0.15f), new Vector3(0.5f, 0.45f, 0.15f));
        return r;
    }

    public static KitRecipe LeaningWheel(int seed)
    {
        var r = Recipe("cart wheel", 1.2f, 0.45f, seed);
        r.Fine();
        WheelAt(r, new Vector3(0f, 0.55f, 0.08f), 1.12f, Quaternion.Euler(13f, 0f, 0f));
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.5f, 0f, -0.15f), new Vector3(0.5f, 0.45f, 0.15f));
        return r;
    }

    static void HungFish(KitRecipe r, Vector3 rail, float size, int seed)
    {
        r.Handled(HandWords.Caught, () =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                var t = Quaternion.Euler(s * -7f, 0f, 6f * H(seed, (int)s, 3571));
                float drop = 0.62f * size;
                r.Add(SolidShape.Pyramid, U(seed, 1 + (int)s, 3569) < 0.45f ? CityLooks.OldLimewash : CityLooks.Stockfish, rail + new Vector3(0f, 0.02f, s * 0.04f) + t * new Vector3(0f, -drop * 0.5f, 0f), new Vector3(0.2f * size, drop, 0.045f), t);
            }
            r.Add(SolidShape.Box, CityLooks.Stockfish, rail + Vector3.up * 0.03f, new Vector3(0.07f, 0.035f, 0.14f), Quaternion.identity);
        });
    }

    public static KitRecipe FishRack(int seed, float wide)
    {
        var r = Recipe("fish rack", wide, RackHalf * 2f, seed);
        r.Fine();
        string pole = CityLooks.Pole;
        int frames = Mathf.Max(2, Mathf.RoundToInt(wide / 2.6f)) + 1;
        for (int i = 0; i < frames; i++)
        {
            float x = wide * ((float)i / (frames - 1) - 0.5f);
            foreach (float s in new[] { -1f, 1f }) KitParts.Beam(r, i % 2 == 0 ? pole : CityLooks.OldLog, new Vector3(x, -0.35f, s * (RackHalf + 0.12f)), new Vector3(x, RackHigh + 0.28f, -s * 0.16f), 0.11f);
            KitParts.Beam(r, pole, new Vector3(x + 0.06f, 1.25f, -RackHalf * 0.72f), new Vector3(x + 0.06f, 1.25f, RackHalf * 0.72f), 0.08f);
        }
        void Rail(float y, float z, int salt, bool hung)
        {
            KitParts.Beam(r, pole, new Vector3(-wide * 0.5f - 0.25f, y + 0.03f * H(seed, salt, 3573), z), new Vector3(wide * 0.5f + 0.25f, y + 0.03f * H(seed, salt + 1, 3573), z), 0.075f);
            if (!hung) return;
            r.Begin(KitPart.Panel, CityLooks.Stockfish);
            int n = 0;
            for (float x = -wide * 0.5f + 0.2f; x < wide * 0.5f - 0.1f; x += 0.235f, n++)
                if (U(seed, salt * 71 + n, 3575) > 0.12f) HungFish(r, new Vector3(x + 0.03f * H(seed, salt * 71 + n, 3577), y + 0.03f, z), 0.85f + 0.3f * U(seed, salt * 71 + n, 3579), seed + salt * 71 + n);
        }
        Rail(RackHigh, 0f, 1, true);
        foreach (float s in new[] { -1f, 1f })
        {
            Rail(2.15f, s * 0.42f, s < 0f ? 3 : 5, true);
            Rail(1.32f, s * 0.77f, s < 0f ? 7 : 9, U(seed, s < 0f ? 7 : 9, 3581) < 0.75f);
        }
        r.FineTo();
        foreach (float s in new[] { -1f, 1f })
            foreach (float x in new[] { -0.5f, 0f, 0.5f }) r.Plain(SolidShape.Box, pole, new Vector3(wide * x, RackHigh * 0.5f, s * RackHalf * 0.5f), new Vector3(0.13f, RackHigh * 1.08f, 0.13f), Quaternion.Euler(-s * 20f, 0f, 0f));
        foreach (var (y, z) in new[] { (RackHigh, 0f), (2.15f, -0.42f), (2.15f, 0.42f), (1.32f, -0.77f), (1.32f, 0.77f) }) r.PlainBox(CityLooks.Stockfish, new Vector3(-wide * 0.5f, y - 0.58f, z - 0.07f), new Vector3(wide * 0.5f, y + 0.04f, z + 0.07f));
        return r;
    }

    public static KitRecipe NetPoles(int seed, float wide)
    {
        const float high = 2.25f;
        var r = Recipe("nets on poles", wide, 0.6f, seed);
        r.Fine();
        int posts = Mathf.Max(2, Mathf.RoundToInt(wide / 2.4f)) + 1;
        for (int i = 0; i < posts; i++)
        {
            float x = wide * ((float)i / (posts - 1) - 0.5f);
            KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.35f, 0f), high + 0.42f, 0.1f);
            if (i == 0) continue;
            float back = wide * ((i - 1f) / (posts - 1) - 0.5f), y = high - 0.05f + 0.05f * H(seed, i, 3583);
            KitParts.Beam(r, CityLooks.Pole, new Vector3(back - 0.1f, y, 0f), new Vector3(x + 0.1f, y, 0f), 0.07f);
            if (U(seed, i, 3585) < 0.14f) continue;
            float bay = x - back, drop = 1.2f + 0.5f * U(seed, i, 3587);
            r.Begin(KitPart.Panel, CityLooks.Net);
            int folds = Mathf.RoundToInt(bay / 0.15f);
            for (int k = 0; k < folds; k++)
            {
                float t = (k + 0.5f) / folds, hang = drop * (0.72f + 0.34f * Mathf.Sin(Mathf.PI * t)) * (0.94f + 0.08f * U(seed, i * 31 + k, 3589));
                r.Add(SolidShape.Box, CityLooks.Net, new Vector3(back + bay * t, y - hang * 0.5f, 0.05f * (k % 2 == 0 ? 1f : -1f)), new Vector3(bay / folds * 0.86f, hang, 0.02f), Yaw(18f * (k % 2 == 0 ? 1f : -1f)));
                if (k % 3 == 1) r.Add(SolidShape.Round, CityLooks.FreshPlank, new Vector3(back + bay * t, y - hang, 0f), new Vector3(0.09f, 0.13f, 0.09f), Quaternion.Euler(0f, 0f, 90f));
            }
            r.Add(SolidShape.Box, CityLooks.Net, new Vector3((back + x) * 0.5f, y + 0.02f, 0f), new Vector3(bay * 0.94f, 0.13f, 0.16f), Quaternion.identity);
        }
        r.FineTo();
        r.PlainBox(CityLooks.Net, new Vector3(-wide * 0.49f, high - 1.35f, -0.05f), new Vector3(wide * 0.49f, high + 0.04f, 0.05f));
        foreach (float s in new[] { -1f, 1f }) r.PlainBox(CityLooks.Pole, new Vector3(s * wide * 0.5f - 0.07f, -0.2f, -0.07f), new Vector3(s * wide * 0.5f + 0.07f, high + 0.1f, 0.07f));
        return r;
    }

    public static KitRecipe HayRack(int seed, float wide)
    {
        var r = Recipe("hay rack", wide, 0.9f, seed);
        r.Fine();
        int posts = Mathf.Max(2, Mathf.RoundToInt(wide / 2.2f)) + 1;
        for (int i = 0; i < posts; i++) KitParts.Post(r, CityLooks.Pole, new Vector3(wide * ((float)i / (posts - 1) - 0.5f), -0.35f, 0f), 2.35f, 0.09f);
        foreach (float s in new[] { -1f, 1f }) KitParts.Beam(r, CityLooks.Pole, new Vector3(s * (wide * 0.5f + 0.95f), -0.1f, 0f), new Vector3(s * wide * 0.5f, 1.6f, 0f), 0.08f);
        for (int row = 0; row < 4; row++)
        {
            float y = 0.55f + row * 0.4f;
            KitParts.Beam(r, CityLooks.Pole, new Vector3(-wide * 0.5f - 0.2f, y, 0f), new Vector3(wide * 0.5f + 0.2f, y, 0f), 0.045f);
            r.Begin(KitPart.Pitch, CityLooks.Thatch);
            for (int k = 0; k < posts - 1; k++)
            {
                if (row == 3 && U(seed, k, 3591) < 0.25f) continue;
                float bay = wide / (posts - 1), x = -wide * 0.5f + bay * (k + 0.5f);
                foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, U(seed, row * 9 + k, 3593) < 0.5f ? CityLooks.Thatch : CityLooks.OldThatch, new Vector3(x + 0.05f * H(seed, row * 9 + k, 3595), y - 0.14f, s * (0.13f + 0.03f * U(seed, row * 9 + k, 3597))), new Vector3(bay * 0.98f, 0.46f + 0.07f * H(seed, row * 9 + k, 3599), 0.17f), Quaternion.Euler(s * -15f, 0f, 2f * H(seed, row * 9 + k, 3601)));
            }
        }
        r.FineTo();
        r.Plain(SolidShape.Prism, CityLooks.Thatch, new Vector3(0f, 1.02f, 0f), new Vector3(1f, 1.75f, wide * 0.98f), Yaw(90f));
        return r;
    }

    public static readonly string[] StallGoods = { "fish", "bread and cheese", "cloth", "roots and cabbages", "tubs and baskets" };

    public static KitRecipe Stall(int seed, int sells)
    {
        var r = Recipe("market stall: " + StallGoods[sells], StallWide, StallDeep, seed);
        r.Fine();
        float hw = StallWide * 0.5f, hd = StallDeep * 0.5f, table = 0.86f, front = 2.05f, back = 2.45f;
        string pole = CityLooks.Pole, plank = CityLooks.WornPlank, awning = new[] { CityLooks.Woad, CityLooks.Linen, CityLooks.Madder, CityLooks.Linen, CityLooks.OchreBoard }[sells], other = sells == 1 ? CityLooks.Madder : sells == 3 ? CityLooks.Woad : CityLooks.Linen;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, pole, new Vector3(s * (hw - 0.05f), -0.25f, -hd + 0.05f), front + 0.25f, 0.08f);
            KitParts.Post(r, pole, new Vector3(s * (hw - 0.05f), -0.25f, hd - 0.05f), back + 0.25f, 0.08f);
            KitParts.Beam(r, pole, new Vector3(s * (hw - 0.05f), front, -hd - 0.1f), new Vector3(s * (hw - 0.05f), back, hd), 0.06f);
        }
        KitParts.Beam(r, pole, new Vector3(-hw - 0.1f, front, -hd + 0.05f), new Vector3(hw + 0.1f, front, -hd + 0.05f), 0.06f);
        KitParts.Beam(r, pole, new Vector3(-hw - 0.1f, back, hd - 0.05f), new Vector3(hw + 0.1f, back, hd - 0.05f), 0.06f);
        float run = StallDeep + 0.45f, tilt = Mathf.Atan2(back - front, StallDeep) * Mathf.Rad2Deg;
        r.Begin(KitPart.Pitch, awning);
        const int strips = 7;
        for (int k = 0; k < strips; k++)
        {
            float x = (StallWide + 0.3f) * ((k + 0.5f) / strips - 0.5f);
            string look = k % 2 == 0 ? awning : other;
            r.Add(SolidShape.Box, look, new Vector3(x, (front + back) * 0.5f + 0.05f, -0.06f), new Vector3((StallWide + 0.3f) / strips + 0.004f, 0.02f, run), Quaternion.Euler(-tilt, 0f, 0f));
            r.Add(SolidShape.Box, look, new Vector3(x, front - 0.12f, -hd - 0.27f), new Vector3((StallWide + 0.3f) / strips - 0.01f, 0.24f, 0.018f), Quaternion.Euler(5f, 0f, 0f));
        }
        r.Begin(KitPart.Plank, plank);
        for (int k = 0; k < 4; k++) r.Box(plank, new Vector3(-hw + 0.1f, table - 0.05f, -hd + 0.02f + 0.24f * k), new Vector3(hw - 0.1f, table, -hd + 0.24f + 0.24f * k));
        foreach (float s in new[] { -1f, 1f }) r.Box(plank, new Vector3(s * (hw - 0.4f) - 0.04f, -0.06f, -hd + 0.1f), new Vector3(s * (hw - 0.4f) + 0.04f, table - 0.05f, -hd + 0.9f));
        r.Box(plank, new Vector3(-hw + 0.2f, 0.25f, -hd + 0.42f), new Vector3(hw - 0.2f, 0.33f, -hd + 0.5f));
        Vector3 T(float x, float z) => new(x, table, -hd + 0.5f + z);
        switch (sells)
        {
            case 0:
                for (int k = 0; k < 9; k++) r.Handled(HandWords.Caught, () => r.Add(SolidShape.Pyramid, CityLooks.Stockfish, T(-1f + 0.25f * k, 0.02f * H(seed, k, 3603)) + Vector3.up * 0.04f, new Vector3(0.21f, 0.66f, 0.06f), Yaw(5f * H(seed, k, 3605)) * Quaternion.Euler(-90f, 0f, 0f)));
                KitParts.Beam(r, pole, new Vector3(-hw, 1.85f, hd - 0.15f), new Vector3(hw, 1.85f, hd - 0.15f), 0.05f);
                r.Begin(KitPart.Panel, CityLooks.Stockfish);
                for (int k = 0; k < 8; k++) HungFish(r, new Vector3(-1.05f + 0.3f * k, 1.86f, hd - 0.15f), 1f, seed + k);
                Barrel(r, new Vector3(hw - 0.5f, 0f, hd - 0.45f), seed);
                break;
            case 1:
                for (int k = 0; k < 6; k++) r.Handled(HandWords.Bread, () => r.Add(SolidShape.Dome, CityLooks.OchreBoard, T(-1f + 0.3f * k, -0.2f + 0.24f * (k % 2)) + Vector3.up * 0.06f, new Vector3(0.28f, 0.14f, 0.22f), Yaw(30f * k)));
                for (int k = 0; k < 4; k++) r.Handled(HandWords.Cheese, () => r.Add(SolidShape.Smooth, CityLooks.OldLimewash, T(0.85f - 0.33f * (k % 2), k < 2 ? -0.12f : 0.16f) + Vector3.up * (0.07f + (k == 3 ? 0.13f : 0f)), new Vector3(0.32f, 0.13f, 0.32f), Quaternion.identity));
                break;
            case 2:
                for (int k = 0; k < 7; k++) r.Add(SolidShape.Smooth, new[] { CityLooks.Madder, CityLooks.Woad, CityLooks.Linen, CityLooks.Cloth }[k % 4], T(-0.95f + 0.31f * k, 0f) + Vector3.up * 0.1f, new Vector3(0.2f, 0.72f, 0.2f), Quaternion.Euler(90f, 6f * H(seed, k, 3607), 0f));
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, new[] { CityLooks.Woad, CityLooks.Linen, CityLooks.Madder }[k], new Vector3(-0.75f + 0.75f * k, table - 0.32f, -hd - 0.01f), new Vector3(0.6f, 0.68f, 0.02f), Quaternion.identity);
                break;
            case 3:
                foreach (float x in new[] { -0.8f, -0.1f, 0.6f })
                {
                    r.Add(SolidShape.Round, CityLooks.Mat, T(x, -0.02f) + Vector3.up * 0.1f, new Vector3(0.54f, 0.2f, 0.54f), Quaternion.identity);
                    for (int k = 0; k < 6; k++) r.Add(SolidShape.Dome, x < -0.5f ? CityLooks.Turf : x < 0.2f ? CityLooks.OchreBoard : CityLooks.Madder, T(x, -0.02f) + new Vector3(0.14f * Mathf.Cos(k * 1.2f), 0.2f, 0.14f * Mathf.Sin(k * 1.2f)), new Vector3(0.19f, 0.17f, 0.19f), Quaternion.identity);
                }
                Sack(r, new Vector3(-hw + 0.45f, 0f, hd - 0.35f), 10f, seed);
                Sack(r, new Vector3(-hw + 1f, 0f, hd - 0.3f), 50f, seed + 1);
                break;
            default:
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? CityLooks.FreshPlank : CityLooks.WornPlank, T(-0.95f + 0.45f * k, 0f) + Vector3.up * 0.13f, new Vector3(0.36f - 0.03f * k, 0.26f, 0.36f - 0.03f * k), Quaternion.identity);
                for (int k = 0; k < 3; k++) r.Handled(HandWords.Basket, () => r.Add(SolidShape.Round, CityLooks.Mat, T(0.85f, 0f) + Vector3.up * (0.1f + 0.16f * k), new Vector3(0.46f - 0.05f * k, 0.17f, 0.46f - 0.05f * k), Quaternion.identity));
                foreach (float x in new[] { -0.7f, 0.1f }) r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(x, 0.2f, hd - 0.4f), new Vector3(0.55f, 0.4f, 0.55f), Quaternion.identity);
                break;
        }
        r.FineTo();
        r.Plain(SolidShape.Box, awning, new Vector3(0f, (front + back) * 0.5f + 0.05f, -0.06f), new Vector3(StallWide + 0.3f, 0.08f, run), Quaternion.Euler(-tilt, 0f, 0f));
        r.PlainBox(plank, new Vector3(-hw + 0.1f, 0.05f, -hd + 0.05f), new Vector3(hw - 0.1f, table + 0.1f, -hd + 0.95f));
        foreach (float s in new[] { -1f, 1f }) foreach (float z in new[] { -hd + 0.05f, hd - 0.05f }) r.PlainBox(pole, new Vector3(s * (hw - 0.05f) - 0.05f, 0f, z - 0.05f), new Vector3(s * (hw - 0.05f) + 0.05f, front + 0.1f, z + 0.05f));
        return r;
    }
}
