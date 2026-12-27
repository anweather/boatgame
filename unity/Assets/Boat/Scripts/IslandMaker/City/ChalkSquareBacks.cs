using UnityEngine;
using static SquareForms;

// The backs of the chalk city's squares (#1790): a kiosk's from behind, with a board of hung goods and a shutter let down, the yards behind the row houses each used for something, the garden wall of flint and chalk along an open edge, and the handcart left standing.
public static partial class ChalkSquares
{
    static void KioskBack(KitRecipe r, string trade, string trim, float x0, float x1, float z0, float z1, int seed)
    {
        float back = z1 + 0.05f, mid = (x0 + x1) * 0.5f;
        r.Box(trim, new Vector3(x0, 0.16f, back - 0.02f), new Vector3(x1, 0.3f, back + 0.04f));
        r.Box(trim, new Vector3(x0, 2.02f, back - 0.02f), new Vector3(x1, 2.14f, back + 0.04f));
        r.Box(Oak, new Vector3(x0 + 0.12f, 1.1f, back), new Vector3(x1 - 0.12f, 1.9f, back + 0.05f));
        r.Box(Grey, new Vector3(x0 + 0.06f, 1.78f, back + 0.03f), new Vector3(x1 - 0.06f, 1.88f, back + 0.1f));
        for (int k = 0; k < 4; k++)
        {
            float x = Mathf.Lerp(x0 + 0.27f, x1 - 0.27f, k / 3f);
            ChalkParts.Bar(r, Iron, new Vector3(x, 1.84f, back + 0.06f), new Vector3(x, 1.8f, back + 0.18f), 0.02f);
            Hanging(r, trade, new Vector3(x, 1.76f, back + 0.16f), k, seed);
        }
        ChalkParts.Barrel(r, new Vector3(x0 + 0.32f, 0f, back + 0.4f), 0.56f, 0.8f);
        SmallThings.Crate(new Grown(r) { shown = GrownShown.Whole }, new Vector3(mid + 0.42f, 0f, back + 0.34f), 9f, new Vector3(0.62f, 0.36f, 0.42f), k => k % 2 == 0 ? Oak : CityLooks.WornPlank, CityLooks.SackCloth);
        foreach (int side in new[] { -1, 1 }) KioskSide(r, trim, side < 0 ? x0 - 0.05f : x1 + WayIn + 0.05f, side, z0, z1);
    }

    static void KioskSide(KitRecipe r, string trim, float x, int side, float z0, float z1)
    {
        float mid = (z0 + z1) * 0.5f;
        void On(string look, float a, float b, float low, float high, float out_) => r.Box(look, new Vector3(Mathf.Min(x, x + side * out_), low, a), new Vector3(Mathf.Max(x, x + side * out_), high, b));
        On(trim, z0, z1, 0.16f, 0.3f, 0.04f);
        On(trim, z0, z1, 0.98f, 1.08f, 0.04f);
        On(Dark, mid - 0.48f, mid + 0.48f, 1.2f, 1.96f, 0.03f);
        On(CityLooks.RustBoard, mid - 0.42f, mid - 0.015f, 1.26f, 1.9f, 0.06f);
        On(CityLooks.RustBoard, mid + 0.015f, mid + 0.42f, 1.26f, 1.9f, 0.06f);
        foreach (float y in new[] { 1.38f, 1.74f }) On(Iron, mid - 0.4f, mid + 0.4f, y, y + 0.05f, 0.075f);
    }

    static void Hanging(KitRecipe r, string trade, Vector3 at, int k, int seed)
    {
        switch (trade)
        {
            case "fish": SquareForms.Fish(r, at + Vector3.down * 0.22f, 0.36f + 0.06f * U(seed, 70 + k), 90f, true); break;
            case "rope" when k % 2 == 0:
                for (int ring = 0; ring < 3; ring++) ChalkParts.Bar(r, ring == 1 ? CityLooks.OldRope : Rope, at + new Vector3(-0.09f + 0.09f * ring, 0f, 0f), at + new Vector3(-0.09f + 0.09f * ring, -0.5f - 0.04f * ring, 0f), 0.06f);
                break;
            case "rope": r.Add(SolidShape.Round, Oak, at + Vector3.down * 0.2f, new Vector3(0.2f, 0.12f, 0.26f), Quaternion.Euler(90f, 0f, 0f)); break;
            default:
                if (k % 2 == 0) ChalkParts.Sack(r, at + Vector3.down * 0.5f, 0.24f, 0.46f, 0.2f, ChalkParts.Linen, 10f * k, seed + k);
                else
                    for (int o = 0; o < 4; o++) r.Add(SolidShape.Dome, CityLooks.OchreBoard, at + new Vector3(0.03f * (o % 2), -0.1f - 0.11f * o, 0f), new Vector3(0.12f, 0.12f, 0.12f), Quaternion.identity);
                break;
        }
    }

    static void GardenWall(SquarePiece p, bool high, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth, top = high ? 1.95f : 0.82f + 0.05f * U(seed, 1);
        r.Box(Sarsen, new Vector3(0f, -0.7f, -0.03f), new Vector3(w, 0.16f, d + 0.03f));
        r.Box(Flint, new Vector3(0f, 0.16f, 0.02f), new Vector3(w, top, d - 0.02f));
        for (float y = 0.42f; y < top - 0.15f; y += 0.5f) r.Box(White, new Vector3(0f, y, 0f), new Vector3(w, y + 0.1f, d));
        const int stones = 5;
        for (int k = 0; k < stones; k++)
        {
            float a = w * k / stones, b = w * (k + 1) / stones;
            r.Box(k % 2 == 0 ? Sarsen : OldChalk, new Vector3(a + 0.01f, top, -0.05f), new Vector3(b - 0.01f, top + 0.11f + 0.04f * U(seed, 10 + k), d + 0.05f));
        }
        if (high) r.Add(SolidShape.Prism, Straw, new Vector3(w * 0.5f, top + 0.3f, d * 0.5f), new Vector3(d + 0.5f, 0.36f, w), Quaternion.Euler(0f, 90f, 0f));
        if (seed % 3 == 0) ChalkParts.Bush(r, new Vector3(w * (0.25f + 0.5f * U(seed, 2)), 0f, d + 0.35f), new Vector3(1.5f, top + 0.5f, 0.9f), seed, seed % 2 == 0);
        p.Solid(0f, 0f, 0f, w, top, d);
    }

    static void BackYard(SquarePiece p, string use, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float high = 1.25f;
        r.Box(Sarsen, new Vector3(0f, -0.7f, d - 0.36f), new Vector3(w, 0.12f, d));
        r.Box(Flint, new Vector3(0f, 0.12f, d - 0.34f), new Vector3(w, high, d - 0.02f));
        r.Box(White, new Vector3(0f, 0.6f, d - 0.36f), new Vector3(w, 0.7f, d));
        r.Box(Sarsen, new Vector3(-0.02f, high, d - 0.4f), new Vector3(w + 0.02f, high + 0.11f, d + 0.04f));
        r.Box(Sarsen, new Vector3(w * 0.42f, -0.12f, 0f), new Vector3(w * 0.58f + 0.2f, 0.03f, d - 0.36f));
        foreach (float z in new[] { 0.2f, (d - 0.4f) * 0.5f, d - 0.5f }) ChalkParts.Bar(r, Ash, new Vector3(0.05f, -0.3f, z), new Vector3(0.05f, 1.15f, z), 0.09f);
        for (int k = 0; k < 4; k++) ChalkParts.Slat(r, k % 2 == 0 ? Ash : Grey, new Vector3(0.05f, 0.22f + 0.26f * k, 0.1f), new Vector3(0.05f, 0.22f + 0.26f * k, d - 0.4f), 0.04f, 0.16f, Vector3.right);
        p.Solid(0f, 0f, d - 0.36f, w, high, d).Solid(0f, 0f, 0f, 0.12f, 1.1f, d - 0.36f);
        switch (use)
        {
            case "beds": Beds(r, w, d, seed); break;
            case "wood": Wood(p, w, d, seed); break;
            case "washing": Washing(r, w, d, seed); break;
            default: Shed(p, w, d, seed); break;
        }
    }

    static void Beds(KitRecipe r, float w, float d, int seed)
    {
        foreach (var (a, b) in new[] { (0.35f, w * 0.4f), (w * 0.64f, w - 0.2f) })
        {
            r.Box(CityLooks.EarthFloor, new Vector3(a, -0.1f, 0.6f), new Vector3(b, 0.1f, d - 0.6f));
            for (float z = 0.85f; z < d - 0.75f; z += 0.52f)
                for (float x = a + 0.25f; x < b - 0.1f; x += 0.46f)
                {
                    float big = 0.24f + 0.14f * U(seed, Mathf.RoundToInt(x * 10f + z * 100f));
                    r.Add(SolidShape.Dome, Mathf.RoundToInt(z / 0.52f) % 2 == 0 ? CityLooks.LeafLight : CityLooks.Leafage, new Vector3(x, 0.1f + big * 0.3f, z), new Vector3(big, big * 0.8f, big), Quaternion.identity);
                }
        }
    }

    static void Wood(SquarePiece p, float w, float d, int seed)
    {
        var r = p.recipe;
        for (int row = 0; row < 4; row++)
            for (float x = w * 0.5f + 0.1f * (row % 2); x < w - 0.3f; x += 0.21f)
                r.Add(SolidShape.Round, U(seed, row * 40 + Mathf.RoundToInt(x * 10f)) < 0.5f ? CityLooks.TreeBark : Grey, new Vector3(x, 0.1f + 0.18f * row, d - 0.78f), new Vector3(0.19f, 0.74f, 0.19f), Quaternion.Euler(90f, 0f, 0f));
        r.Add(SolidShape.Round, CityLooks.TreeBark, new Vector3(w * 0.28f, 0.22f, d * 0.5f), new Vector3(0.55f, 0.44f, 0.55f), Quaternion.identity);
        ChalkParts.Bar(r, Ash, new Vector3(w * 0.28f, 0.42f, d * 0.5f), new Vector3(w * 0.28f + 0.45f, 0.95f, d * 0.5f + 0.1f), 0.05f);
        ChalkParts.Barrel(r, new Vector3(0.55f, 0f, 0.5f), 0.6f, 0.9f);
        p.Solid(w * 0.48f, 0f, d - 1.2f, w - 0.15f, 0.8f, d - 0.36f);
    }

    static void Washing(KitRecipe r, float w, float d, int seed)
    {
        float z = d * 0.55f;
        foreach (float x in new[] { 0.35f, w - 0.25f }) ChalkParts.Bar(r, Ash, new Vector3(x, -0.3f, z), new Vector3(x, 2.05f, z), 0.09f);
        ChalkParts.Bar(r, Rope, new Vector3(0.35f, 1.98f, z), new Vector3(w - 0.25f, 1.98f, z), 0.025f);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.Lerp(0.55f, w - 1.1f, k / 3f);
            ChalkParts.Cloth(r, Dyes[(seed + k * 2) % Dyes.Length], new Vector3(a, 1.97f, z), new Vector3(a + 0.68f, 1.97f, z), 0.6f + 0.5f * U(seed, 30 + k), seed + k, 0.1f, 4, 0.02f);
        }
        ChalkParts.Basket(r, new Vector3(w * 0.3f, 0f, z - 0.6f), 0.55f, 0.36f, ChalkParts.Linen);
    }

    static void Shed(SquarePiece p, float w, float d, int seed)
    {
        var r = p.recipe;
        float x0 = w * 0.42f, x1 = w - 0.15f, z0 = Mathf.Max(0.9f, d - 2.6f), z1 = d - 0.4f;
        foreach (float z in new[] { z0, z1 - 0.08f }) for (int k = 0; k < 9; k++) if (z > z0 || k < 3 || k > 6) r.Box(k % 2 == 0 ? Grey : CityLooks.WornPlank, new Vector3(Mathf.Lerp(x0, x1, k / 9f), -0.2f, z), new Vector3(Mathf.Lerp(x0, x1, (k + 1) / 9f) - 0.01f, 1.9f, z + 0.08f));
        foreach (float x in new[] { x0, x1 - 0.08f }) r.Box(Grey, new Vector3(x, -0.2f, z0), new Vector3(x + 0.08f, 1.9f, z1));
        r.Box(CityLooks.Opening, new Vector3(x0 + 0.1f, 0f, z0 + 0.1f), new Vector3(x1 - 0.1f, 1.85f, z0 + 0.14f));
        r.Add(SolidShape.Prism, Straw, new Vector3((x0 + x1) * 0.5f, 2.35f, (z0 + z1) * 0.5f), new Vector3(z1 - z0 + 0.7f, 0.95f, x1 - x0 + 0.5f), Quaternion.Euler(0f, 90f, 0f));
        ChalkParts.Barrel(r, new Vector3(x0 - 0.45f, 0f, z1 - 0.4f), 0.6f, 0.9f);
        ChalkParts.Basket(r, new Vector3(0.6f, 0f, 0.7f + 0.4f * U(seed, 1)), 0.55f, 0.4f, CityLooks.LeafLight);
        p.Solid(x0, 0f, z0, x1, 1.9f, z1);
    }

    static void HandCart(SquarePiece p, string load, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, x0 = 0.28f, x1 = w - 0.28f, z0 = 0.95f, z1 = 2.6f, wheel = 1.85f;
        r.Box(Oak, new Vector3(x0, 0.62f, z0), new Vector3(x1, 0.7f, z1));
        foreach (float x in new[] { x0, x1 - 0.05f }) r.Box(Grey, new Vector3(x, 0.7f, z0), new Vector3(x + 0.05f, 0.98f, z1));
        r.Box(Grey, new Vector3(x0, 0.7f, z1 - 0.05f), new Vector3(x1, 0.98f, z1));
        ChalkParts.Bar(r, Dark, new Vector3(0.1f, 0.45f, wheel), new Vector3(w - 0.1f, 0.45f, wheel), 0.09f);
        foreach (float x in new[] { 0.16f, w - 0.16f }) Wheel(r, new Vector3(x, 0.45f, wheel));
        foreach (float x in new[] { x0 + 0.05f, x1 - 0.05f })
        {
            ChalkParts.Bar(r, Ash, new Vector3(x, 0.66f, z0 + 0.3f), new Vector3(x, 0.74f, 0.05f), 0.06f);
            ChalkParts.Bar(r, Ash, new Vector3(x, 0.62f, z0 + 0.1f), new Vector3(x, -0.02f, z0), 0.06f);
        }
        ChalkParts.Bar(r, Ash, new Vector3(x0, 0.74f, 0.1f), new Vector3(x1, 0.74f, 0.1f), 0.05f);
        if (load == "crocks") for (int k = 0; k < 5; k++) SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole }, new Vector3(x0 + 0.24f + 0.42f * (k % 2), 0.7f, z0 + 0.3f + 0.5f * (k / 2)), 0.34f, 0.34f + 0.2f * U(seed, k), k % 2 == 0 ? CityLooks.ThrownClay : CityLooks.Cob);
        else
        {
            for (int k = 0; k < 3; k++) ChalkParts.Sack(r, new Vector3(x0 + 0.3f + 0.34f * (k % 2), 0.7f, z0 + 0.32f + 0.45f * k), 0.5f, 0.55f, 0.42f, k == 1 ? ChalkParts.Linen : CityLooks.SackCloth, 25f * k, seed + k);
            ChalkParts.Basket(r, new Vector3(w * 0.5f, 0.7f, z1 - 0.25f), 0.42f, 0.3f, CityLooks.LeafLight);
        }
        p.Solid(0.1f, 0f, z0, w - 0.1f, 1f, z1).Solid(x0, 0.4f, 0.05f, x1, 0.8f, z0);
    }

    static void Wheel(KitRecipe r, Vector3 hub)
    {
        const int parts = 10;
        for (int k = 0; k < parts; k++)
        {
            var by = Quaternion.Euler(k * 360f / parts, 0f, 0f);
            r.Add(SolidShape.Box, Dark, hub + by * new Vector3(0f, 0.41f, 0f), new Vector3(0.07f, 0.08f, 0.29f), by);
            if (k % 2 == 0) ChalkParts.Bar(r, Oak, hub, hub + by * new Vector3(0f, 0.38f, 0f), 0.05f, SolidShape.Box);
        }
        r.Add(SolidShape.Round, Oak, hub, new Vector3(0.18f, 0.16f, 0.18f), Quaternion.Euler(0f, 0f, 90f));
    }
}
