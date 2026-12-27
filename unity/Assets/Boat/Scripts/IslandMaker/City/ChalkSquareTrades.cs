using System;
using UnityEngine;

// What is sold in the chalk city's squares (#1790): the three kiosks, the stalls open and shut under their dyed cloths, the wares on their boards and the goods stood by them.
public static partial class ChalkSquares
{
    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float x0 = 0.2f, z0 = 0.35f, sill = 0.98f, top = 2.25f;
        float x1 = w - 0.2f, z1 = d - 0.15f;
        string board = trade == "rope" ? CityLooks.Tarred : trade == "fish" ? CityLooks.BlueBoard : White, trim = trade == "fish" ? Grey : Dark;
        r.Box(Sarsen, new Vector3(x0 - 0.12f, -0.2f, z0 - 0.12f), new Vector3(x1 + 0.12f, 0.16f, z1 + 0.12f));
        foreach (float x in new[] { x0, x1 })
            foreach (float z in new[] { z0, z1 }) r.Box(Dark, new Vector3(x - 0.08f, 0.16f, z - 0.08f), new Vector3(x + 0.08f, top, z + 0.08f));
        void Side(Vector3 lo, Vector3 hi, bool alongX)
        {
            if (trade == "bread")
            {
                r.Box(White, lo, hi);
                return;
            }
            int n = Mathf.Max(3, Mathf.RoundToInt((alongX ? hi.x - lo.x : hi.z - lo.z) / 0.24f));
            for (int k = 0; k < n; k++)
            {
                float a = k / (float)n, b = (k + 1) / (float)n, proud = 0.012f * (k % 2);
                Vector3 p0 = alongX ? new Vector3(Mathf.Lerp(lo.x, hi.x, a) + 0.006f, lo.y, lo.z - proud) : new Vector3(lo.x - proud, lo.y, Mathf.Lerp(lo.z, hi.z, a) + 0.006f), p1 = alongX ? new Vector3(Mathf.Lerp(lo.x, hi.x, b) - 0.006f, hi.y, hi.z + proud) : new Vector3(hi.x + proud, hi.y, Mathf.Lerp(lo.z, hi.z, b) - 0.006f);
                r.Box(k % 4 == 2 && trade == "fish" ? CityLooks.WhiteBoard : board, p0, p1);
            }
        }
        Side(new Vector3(x0, 0.16f, z1 - 0.05f), new Vector3(x1 - WayIn, top, z1 + 0.03f), true);
        r.Box(trim, new Vector3(x1 - WayIn - 0.05f, 0.16f, z1 - 0.07f), new Vector3(x1 - WayIn + 0.05f, top, z1 + 0.05f));
        ChalkParts.Slat(r, trade == "bread" ? Oak : board, new Vector3(x1 + 0.02f, 0.24f, z1 + 0.42f), new Vector3(x1 + 0.02f, 2.02f, z1 + 0.42f), 0.05f, 0.78f, Vector3.forward);
        Side(new Vector3(x0 - 0.03f, 0.16f, z0), new Vector3(x0 + 0.05f, top, z1), false);
        Side(new Vector3(x1 - 0.05f, 0.16f, z0), new Vector3(x1 + 0.03f, top, z1), false);
        Side(new Vector3(x0, 0.16f, z0 - 0.03f), new Vector3(x1, sill, z0 + 0.05f), true);
        r.Box(trim, new Vector3(x0, top - 0.16f, z0 - 0.1f), new Vector3(x1, top + 0.02f, z0 + 0.1f));
        r.Box(Oak, new Vector3(x0 - 0.06f, sill, z0 - 0.38f), new Vector3(x1 + 0.06f, sill + 0.07f, z0 + 0.3f));
        foreach (float x in new[] { x0 + 0.3f, x1 - 0.3f }) ChalkParts.Slat(r, Dark, new Vector3(x, sill - 0.42f, z0 - 0.02f), new Vector3(x, sill - 0.02f, z0 - 0.32f), 0.07f, 0.07f, Vector3.right);
        r.Box(CityLooks.WornPlank, new Vector3(x0 + 0.06f, 0.14f, z0 + 0.06f), new Vector3(x1 - 0.06f, 0.18f, z1));
        r.Box(Oak, new Vector3(x0 + 0.1f, 1.62f, z1 - 0.32f), new Vector3(x1 - WayIn - 0.05f, 1.66f, z1 - 0.1f));
        ChalkParts.Slat(r, trim, new Vector3(w * 0.5f, top - 0.04f, z0 - 0.06f), new Vector3(w * 0.5f, top + 0.12f, z0 - 1.04f), x1 - x0 - 0.1f, 0.05f, Vector3.up);
        foreach (float x in new[] { x0 + 0.16f, x1 - 0.16f }) ChalkParts.Bar(r, Ash, new Vector3(x, sill + 0.1f, z0 - 0.16f), new Vector3(x, top + 0.08f, z0 - 0.92f), 0.045f);
        KioskRoof(r, trade, w, d, top, seed);
        KioskWares(r, trade, x0, x1, sill + 0.07f, z0, z1, seed);
        ChalkThings.Sign(r, new Vector3(x1 - 0.1f, top - 0.05f, z0 - 0.02f), trade == "bread" ? "baker" : trade == "fish" ? "fish" : "chandler", 0.62f);
        p.Solid(x0 - 0.1f, 0f, z0 - 0.35f, x1 + 0.1f, 1.05f, z0 + 0.3f).Solid(x0 - 0.05f, 0f, z0 + 0.3f, x0 + 0.06f, 2.2f, z1).Solid(x1 - 0.06f, 0f, z0 + 0.3f, x1 + 0.05f, 2.2f, z1).Solid(x0, 0f, z1 - 0.06f, x1 - WayIn, 2.2f, z1 + 0.04f);
    }

    static void KioskRoof(KitRecipe r, string trade, float w, float d, float top, int seed)
    {
        if (trade == "rope")
        {
            const float rise = 0.95f;
            float half = w * 0.5f + 0.15f;
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; k < 5; k++)
                {
                    float a = k / 5f, b = (k + 1.15f) / 5f;
                    ChalkParts.Slat(r, k % 2 == 0 ? Grey : CityLooks.WornPlank, new Vector3(w * 0.5f + side * half * (1f - a), top + rise * a + 0.03f, d * 0.5f), new Vector3(w * 0.5f + side * half * (1f - Mathf.Min(1f, b)), top + rise * Mathf.Min(1f, b) + 0.06f, d * 0.5f), d + 0.3f, 0.045f, new Vector3(side * rise, half, 0f).normalized);
                }
            foreach (float z in new[] { 0.32f, d - 0.12f }) r.Add(SolidShape.Prism, CityLooks.Tarred, new Vector3(w * 0.5f, top + rise * 0.5f, z), new Vector3(w - 0.3f, rise, 0.08f), Quaternion.identity);
            r.Box(Dark, new Vector3(w * 0.5f - 0.09f, top + rise, -0.12f), new Vector3(w * 0.5f + 0.09f, top + rise + 0.12f, d + 0.12f));
            return;
        }
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0.2f, a1 = d - 0.1f, l0 = 0.15f, l1 = w - 0.15f, y = top, rise = trade == "bread" ? 1.5f : 1.15f, over = 0.36f, before = 0.36f, after = 0.36f, hipBefore = 0.85f, hipAfter = 0.85f, hipRun = 1f, thick = 0.24f, sag = 0.03f, age = trade == "bread" ? 0.12f : 0.5f };
        t.Lay(r, seed, false, 0.45f);
        if (trade == "bread") ChalkParts.Stack(r, new Vector3(w - 0.85f, 0f, d - 0.12f), 0.55f, 0.5f, 3.75f, seed);
    }

    static void KioskWares(KitRecipe r, string trade, float x0, float x1, float y, float z0, float z1, int seed)
    {
        switch (trade)
        {
            case "bread":
                Wares(r, "bread", x0 + 0.1f, x1 - 0.1f, y, z0 - 0.06f, seed);
                Wares(r, "bread", x0 + 0.2f, x1 - WayIn - 0.1f, 1.66f, z1 - 0.21f, seed + 1);
                ChalkParts.Basket(r, new Vector3(0.1f, 0f, -0.05f), 0.5f, 0.42f, CityLooks.OchreBoard);
                break;
            case "fish":
                r.Box(White, new Vector3(x0 + 0.1f, y, z0 - 0.34f), new Vector3(x1 - 0.1f, y + 0.05f, z0 + 0.12f));
                Wares(r, "fish", x0 + 0.15f, x1 - 0.15f, y + 0.05f, z0 - 0.1f, seed);
                ChalkParts.Barrel(r, new Vector3(0.05f, 0f, 1f), 0.56f, 0.8f);
                for (int k = 0; k < 6; k++) Fish(r, new Vector3(x0 + 0.35f + 0.38f * k, 1.95f, z0 + 0.22f), 0.3f, 90f, true);
                break;
            default:
                for (int k = 0; k < 3; k++) SmallThings.Coil(new Grown(r) { shown = GrownShown.Whole }, new Vector3(x0 + 0.4f + 0.85f * k, y, z0 - 0.02f), 0.22f, 3, 0.055f, k == 1 ? CityLooks.OldRope : Rope);
                for (int k = 0; k < 3; k++) ChalkParts.Lamp(r, new Vector3(x0 + 0.5f + 0.75f * k, 2.2f, z0 - 0.7f), 0.36f, 0.8f);
                SmallThings.Coil(new Grown(r) { shown = GrownShown.Whole }, new Vector3(-0.1f, 0f, 1.2f), 0.4f, 5, 0.09f, Rope, CityLooks.OldRope);
                r.Add(SolidShape.Round, CityLooks.OldRope, new Vector3(x1 + 0.1f, 1.5f, 1.3f), new Vector3(0.6f, 0.1f, 0.6f), Quaternion.Euler(0f, 0f, 90f));
                break;
        }
    }

    static void Fish(KitRecipe r, Vector3 at, float length, float turn, bool hung = false)
    {
        var by = hung ? Quaternion.Euler(90f, turn, 0f) : Quaternion.Euler(0f, turn, 0f);
        var g = new Grown(r) { shown = GrownShown.Whole };
        g.Sheet(6, 5, (i, j) =>
        {
            float a = Mathf.PI * 2f * i / 6f, w = new[] { 0f, 0.13f, 0.17f, 0.11f, 0.035f, 0.14f }[j], x = new[] { 0.5f, 0.32f, 0.08f, -0.22f, -0.4f, -0.52f }[j];
            return at + by * (new Vector3(Mathf.Cos(a) * w * (j == 5 ? 0.25f : 0.6f), Mathf.Sin(a) * w + 0.13f, x) * length);
        }, (i, _) => i is 1 or 2 ? CityLooks.Slate : CityLooks.FishSkin, true);
    }

    public static void Wares(KitRecipe r, string trade, float x0, float x1, float y, float z, int seed)
    {
        switch (trade)
        {
            case "fish":
                for (float x = x0 + 0.1f; x < x1; x += 0.17f)
                {
                    int k = Mathf.RoundToInt(x * 40f);
                    if (U(seed, k) > 0.16f) Fish(r, new Vector3(x, y, z + 0.05f * (U(seed, k + 1) - 0.5f)), 0.34f + 0.12f * U(seed, k + 2), 14f * (U(seed, k + 3) - 0.5f) + (k % 5 == 0 ? 180f : 0f));
                }
                break;
            case "bread":
                for (float x = x0 + 0.14f; x < x1 - 0.1f; x += 0.3f)
                    for (int row = 0; row < 2; row++)
                    {
                        int k = Mathf.RoundToInt(x * 40f) + row * 500;
                        if (U(seed, k) < 0.15f) continue;
                        bool longOne = k % 3 == 0;
                        SmallThings.Loaf(new Grown(r) { shown = GrownShown.Whole }, new Vector3(x, y, z - 0.13f + 0.26f * row), longOne ? new Vector3(0.18f, 0.12f, 0.34f) : new Vector3(0.27f, 0.14f, 0.27f), k % 2 == 0 ? CityLooks.BreadCrust : CityLooks.OchreBoard, 40f * U(seed, k + 1), CityLooks.Linen);
                    }
                break;
            case "crocks":
                for (float x = x0 + 0.16f; x < x1 - 0.1f; x += 0.34f)
                {
                    int k = Mathf.RoundToInt(x * 40f);
                    float high = 0.2f + 0.24f * U(seed, k);
                    SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole }, new Vector3(x, y, z + 0.12f * (U(seed, k + 1) - 0.5f)), 0.2f + 0.1f * U(seed, k + 2), high, new[] { CityLooks.ThrownClay, White, CityLooks.Cob }[k % 3], k % 4 == 0 ? Oak : null, k % 3 == 0 ? CityLooks.Woad : null);
                }
                break;
            case "apples":
                for (float x = x0 + 0.24f; x < x1 - 0.1f; x += 0.5f)
                {
                    int k = Mathf.RoundToInt(x * 40f);
                    string colour = k % 3 == 0 ? CityLooks.LeafLight : k % 3 == 1 ? CityLooks.FlameDeep : ChalkParts.Gold;
                    ChalkParts.Basket(r, new Vector3(x, y, z), 0.42f, 0.16f, CityLooks.Smoked);
                    for (int a = 0; a < 11; a++)
                    {
                        float turn = a * 2.4f, out_ = 0.05f * Mathf.Sqrt(a) * 1.05f;
                        r.Add(SolidShape.Dome, colour, new Vector3(x + Mathf.Cos(turn) * out_, y + 0.27f - out_ * 0.3f, z + Mathf.Sin(turn) * out_), new Vector3(0.1f, 0.09f, 0.1f), Quaternion.identity);
                    }
                }
                break;
            case "wool":
                for (float x = x0 + 0.24f; x < x1 - 0.12f; x += 0.46f)
                {
                    int k = Mathf.RoundToInt(x * 40f);
                    float high = 0.16f + 0.14f * U(seed, k);
                    r.Add(SolidShape.Dome, k % 4 == 0 ? Grey : k % 4 == 1 ? ChalkParts.Linen : Wool, new Vector3(x, y + high * 0.5f, z), new Vector3(0.44f, high, 0.4f), Quaternion.Euler(0f, 50f * U(seed, k + 1), 0f));
                }
                break;
            case "cloth":
                for (float x = x0 + 0.2f; x < x1 - 0.1f; x += 0.4f)
                {
                    int k = Mathf.RoundToInt(x * 40f), folds = 1 + Of(seed, k, 3);
                    for (int f = 0; f < folds; f++) r.Add(SolidShape.Box, Dyes[(k + f * 2 + seed) % Dyes.Length], new Vector3(x, y + 0.045f + 0.085f * f, z), new Vector3(0.34f, 0.08f, 0.42f), Quaternion.Euler(0f, 8f * (U(seed, k + f) - 0.5f), 0f));
                }
                break;
            case "cheese": ChalkThings.Wares(r, "cheesemonger", x0, x1, y, z, seed); break;
            default: ChalkThings.Wares(r, "herb woman", x0, x1, y, z, seed); break;
        }
    }

    static void Stall(SquarePiece p, string trade, bool shut, int seed)
    {
        var r = p.recipe;
        float w = r.frontage;
        const float back = 1.75f, board = 0.84f;
        int form = Of(seed, 1, 3);
        string cloth = Dyes[Of(seed, 2, Dyes.Length)], other = Dyes[(Of(seed, 2, Dyes.Length) + 1 + Of(seed, 3, 4)) % Dyes.Length];
        bool striped = U(seed, 4) < 0.45f;
        float front = 2.05f + 0.18f * U(seed, 5), high = front + 0.42f + 0.16f * U(seed, 6);
        r.Begin(KitPart.Plank, Oak);
        for (int k = 0; k < 4; k++) r.Box(k % 3 == 1 ? CityLooks.WornPlank : Oak, new Vector3(0.12f + 0.012f * k, board - 0.05f, 0.1f + 0.22f * k), new Vector3(w - 0.14f + 0.02f * (k % 2), board, 0.31f + 0.22f * k));
        foreach (float x in new[] { 0.42f, w - 0.42f })
            foreach (float z in new[] { 0.2f, 0.86f }) ChalkParts.Bar(r, Ash, new Vector3(x + (z < 0.5f ? 0.1f : -0.1f), -0.05f, z), new Vector3(x, board - 0.05f, z < 0.5f ? 0.44f : 0.62f), 0.06f, SolidShape.Box);
        foreach (float x in new[] { 0.06f, w - 0.06f })
        {
            ChalkParts.Bar(r, Ash, new Vector3(x, -0.15f, 0.04f), new Vector3(x + 0.03f * (U(seed, 7) - 0.5f), front, 0.02f), 0.07f);
            ChalkParts.Bar(r, Ash, new Vector3(x, -0.15f, back), new Vector3(x, form == 1 ? front : high, back), 0.07f);
        }
        if (shut)
        {
            ChalkParts.Bar(r, Ash, new Vector3(0f, high - 0.05f, back), new Vector3(w, high - 0.05f, back), 0.05f);
            ChalkParts.Bar(r, cloth, new Vector3(0.1f, high - 0.18f, back - 0.05f), new Vector3(w - 0.1f, high - 0.2f, back - 0.05f), 0.22f);
            new Grown(r).Sheet(8, 5, (i, j) =>
            {
                float x = Mathf.Lerp(0.05f, w - 0.07f, i / 8f), lump = 0.1f + 0.14f * U(seed, 60 + i * 3 + j);
                var (z, y) = new[] { (0.02f, board - 0.42f), (0.05f, board + 0.03f), (0.35f, board + lump), (0.7f, board + lump * 0.9f), (1.02f, board + 0.03f), (1.05f, board - 0.36f) }[j];
                return new Vector3(x, y, z);
            }, (_, _) => CityLooks.SackCloth, false, true);
            foreach (float x in new[] { 0.7f, w - 0.7f }) ChalkParts.Bar(r, Rope, new Vector3(x, board + 0.27f, 0.35f), new Vector3(x + 0.05f, board + 0.25f, 0.75f), 0.03f);
            Counter(p, w);
            return;
        }
        Roof(r, form, w, front, high, back, cloth, striped ? other : cloth, seed);
        if (U(seed, 8) < 0.7f) ChalkParts.Cloth(r, striped ? cloth : Dyes[(Of(seed, 2, Dyes.Length) + 3) % Dyes.Length], new Vector3(0.13f, board - 0.02f, 0.085f), new Vector3(w - 0.13f, board - 0.02f, 0.085f), 0.62f, seed, 0.03f, 6, 0f);
        Wares(r, trade, 0.2f, w - 0.2f, board, 0.52f, seed);
        ChalkParts.Basket(r, new Vector3(w - 0.35f, 0f, 1.35f), 0.46f, 0.36f, trade == "apples" ? CityLooks.FlameDeep : trade == "wool" ? Wool : null);
        r.Box(Oak, new Vector3(0.3f, 0f, 1.2f), new Vector3(0.75f, 0.42f, 1.55f));
        Counter(p, w);
    }

    static void Roof(KitRecipe r, int form, float w, float front, float high, float back, string cloth, string other, int seed)
    {
        const int across = 8;
        (float z, float y)[] line = form switch
        {
            0 => new[] { (-0.42f, front - 0.3f), (-0.4f, front - 0.06f), (0.35f, front + (high - front) * 0.28f - 0.05f), (1.1f, front + (high - front) * 0.68f - 0.05f), (back + 0.06f, high + 0.02f), (back + 0.08f, high - 0.24f) },
            1 => new[] { (-0.3f, front - 0.28f), (-0.26f, front - 0.02f), (0.35f, front + 0.34f), (back * 0.5f, front + 0.66f), (back - 0.35f, front + 0.34f), (back + 0.24f, front - 0.02f) },
            _ => new[] { (-0.5f, front - 0.1f), (-0.1f, front + 0.05f), (0.4f, front + 0.02f), (1.05f, front + (high - front) * 0.6f), (back + 0.05f, high + 0.03f), (back + 0.1f, 0.9f) },
        };
        Hung(new Grown(r), across, line.Length - 1, (i, j) =>
        {
            float x = Mathf.Lerp(-0.12f, w + 0.12f, i / (float)across), sag = j is 0 ? 0.03f * (i % 2 == 0 ? 1f : -1f) : -0.09f * Mathf.Sin(Mathf.PI * i / across) * (j == line.Length - 1 ? 0f : 1f);
            return new Vector3(x, line[j].y + sag + 0.02f * (U(seed, 80 + i * 7 + j) - 0.5f), line[j].z);
        }, (i, _) => i % 2 == 0 ? cloth : other);
        if (form == 1) ChalkParts.Bar(r, Ash, new Vector3(-0.1f, front + 0.6f, back * 0.5f), new Vector3(w + 0.1f, front + 0.6f, back * 0.5f), 0.05f);
        if (form == 1)
            foreach (float x in new[] { 0.06f, w - 0.06f })
            {
                ChalkParts.Bar(r, Ash, new Vector3(x, front - 0.03f, 0.03f), new Vector3(x, front + 0.6f, back * 0.5f), 0.045f);
                ChalkParts.Bar(r, Ash, new Vector3(x, front - 0.03f, back), new Vector3(x, front + 0.6f, back * 0.5f), 0.045f);
            }
    }

    static void Hung(Grown g, int across, int along, Func<int, int, Vector3> point, Func<int, int, string> look)
    {
        g.Sheet(across, along, point, look);
        g.Sheet(across, along, (i, j) => point(i, j) + Vector3.down * 0.03f, look, false, true);
    }

    static void Goods(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        switch (trade)
        {
            case "wool":
            case "cloth":
                r.Place(ChalkThings.Bales(seed, 1, 2), 0.15f, 0.2f, 6f, 0f);
                break;
            case "fish":
                ChalkParts.Barrel(r, new Vector3(0.45f, 0f, 0.45f), 0.6f, 0.85f);
                ChalkParts.Barrel(r, new Vector3(1.05f, 0f, 0.8f), 0.54f, 0.75f);
                ChalkParts.Basket(r, new Vector3(1.1f, 0f, 0.25f), 0.42f, 0.28f, CityLooks.FishSkin);
                break;
            case "apples":
            case "herbs":
                SmallThings.Crate(new Grown(r) { shown = GrownShown.Whole }, new Vector3(0.5f, 0f, 0.5f), 8f, new Vector3(0.75f, 0.4f, 0.5f), k => k % 2 == 0 ? Oak : CityLooks.WornPlank, CityLooks.FlameDeep);
                SmallThings.Crate(new Grown(r) { shown = GrownShown.Whole }, new Vector3(0.52f, 0.4f, 0.48f), -12f, new Vector3(0.7f, 0.36f, 0.48f), k => k % 2 == 0 ? Oak : Grey, CityLooks.LeafLight);
                ChalkParts.Basket(r, new Vector3(1.15f, 0f, 0.7f), 0.5f, 0.36f, ChalkParts.Gold);
                break;
            case "crocks":
                for (int k = 0; k < 5; k++) SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole }, new Vector3(0.3f + 0.42f * (k % 3), 0f, 0.35f + 0.45f * (k / 3)), 0.38f, 0.42f + 0.22f * U(seed, k), k % 2 == 0 ? CityLooks.ThrownClay : CityLooks.Cob);
                r.Box(Straw, new Vector3(0f, 0f, 0.05f), new Vector3(1.4f, 0.03f, 1.1f));
                break;
            default:
                ChalkParts.Sack(r, new Vector3(0.4f, 0f, 0.5f), 0.5f, 0.66f, 0.42f, CityLooks.SackCloth, 14f, seed);
                ChalkParts.Sack(r, new Vector3(0.95f, 0f, 0.62f), 0.46f, 0.58f, 0.42f, ChalkParts.Linen, -20f, seed + 1);
                ChalkParts.Basket(r, new Vector3(1.2f, 0f, 0.2f), 0.42f, 0.3f);
                break;
        }
        p.Solid(0.15f, 0f, 0.15f, 1.3f, 0.7f, 1f);
    }

    const float WayIn = 1f;

    static void Counter(SquarePiece p, float w) => p.Solid(0.1f, 0f, 0.08f, w - 0.1f, 0.84f, 1f);
}
