using UnityEngine;
using static SquareForms;

// The cliff city's squares' own things (#1790): rain off the rock led down a flight of broken basalt columns into a cistern of slabs; a slot in the rock that runs into a trough; a hut of stacked basalt under turf, as low as the wind asks; scrub bent one way by it, in the lee of stones.
public static class RookerySquares
{
    const string Basalt = "rookery.basalt", Guano = "rookery.guano", Tussock = "rookery.tussock", Scrub = "rookery.scrub", Feather = "rookery.feather";

    public static readonly SquareStuff Stuff = new()
    {
        city = "rookery", stall = "egg stall", bench = "basalt form", trough = "basalt trough", lamp = "oil bowl", post = Scrub, board = CityLooks.DriftBoards, stone = Basalt, rock = Basalt, pale = "rookery.egg", clay = CityLooks.ThrownClay, weave = Tussock, rim = Scrub,
        dyes = new[] { Feather, CityLooks.Yolk, CityLooks.Smoked, CityLooks.Linen }, trades = new[] { "eggs", "fish", "bundles", "jars" }, kiosks = new[] { "eggs", "fish", "rope" },
        fountain = Fountain, wallFountain = Slot, tree = (p, s) => { Boulders(p.recipe, Middle(p.recipe), 0.72f, 0.5f, 8, s, k => k % 3 == 0 ? Guano : Basalt); Bent(p.recipe, Middle(p.recipe), 1.5f + 0.4f * U(s, 1), s); SquareStuff.Shade(p, 0.9f, 0.35f); },
        treeBench = Seats, kiosk = Kiosk,
    };

    static void Column(KitRecipe r, Vector3 foot, float high, float wide, int seed)
    {
        r.Add(SolidShape.Round, seed % 4 == 0 ? CityLooks.CliffDeep : Basalt, foot + Vector3.up * (high * 0.5f - 0.1f), new Vector3(wide, high + 0.2f, wide), Quaternion.Euler(0f, 30f * (seed % 3), 0f));
        r.Add(SolidShape.Round, seed % 3 == 0 ? Guano : CityLooks.CliffBare, foot + Vector3.up * (high + 0.012f), new Vector3(wide * 0.97f, 0.03f, wide * 0.97f), Quaternion.Euler(0f, 30f * (seed % 3), 0f));
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        for (int k = 0; k < 13; k++)
        {
            float a = Mathf.PI * 2f * k / 13f;
            Column(r, m + new Vector3(Mathf.Cos(a) * 2.12f, 0f, Mathf.Sin(a) * 2.12f), 0.52f + 0.2f * U(seed, k), 1.08f, seed + k);
        }
        r.Add(SolidShape.Smooth, CityLooks.WetRock, m + Vector3.up * 0.1f, new Vector3(3.6f, 0.2f, 3.6f), Quaternion.identity);
        (float x, float z, float high)[] stair = { (0f, 1.25f, 2.35f), (0.55f, 1.05f, 2.0f), (-0.5f, 1.05f, 2.7f), (0.1f, 0.62f, 1.7f), (-0.48f, 0.45f, 1.45f), (0.6f, 0.4f, 1.25f), (0.1f, 0f, 1.08f), (-0.4f, -0.12f, 0.85f), (0.55f, -0.2f, 0.7f) };
        for (int k = 0; k < stair.Length; k++) Column(r, m + new Vector3(stair[k].x, 0f, stair[k].z), stair[k].high, 0.62f, seed + k * 3);
        p.Fall(m + new Vector3(0f, 2.36f, 0.96f), m + new Vector3(0.05f, 1.72f, 0.78f), 0.26f).Fall(m + new Vector3(0.05f, 1.72f, 0.33f), m + new Vector3(0.08f, 1.1f, 0.2f), 0.3f).Fall(m + new Vector3(0.05f, 1.1f, -0.3f), m + new Vector3(0.02f, 0.46f, -0.62f), 0.34f).Fall(m + new Vector3(-0.4f, 0.87f, -0.42f), m + new Vector3(-0.45f, 0.46f, -0.66f), 0.2f);
        p.Pool(m + Vector3.up * 0.45f, 3.5f, 3.5f, true);
        SquareStuff.Basin(p, 2.55f, 0.6f);
        p.Solid(m.x - 0.85f, 0f, m.z - 0.4f, m.x + 0.9f, 2f, m.z + 1.6f);
    }

    static void Slot(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, x = w * 0.5f;
        for (int k = 0; k < 6; k++) Column(r, new Vector3(0.22f + (w - 0.44f) * k / 5f, 0f, 1.05f + 0.1f * (k % 2)), 1.35f + 0.65f * U(seed, k) - (k is 2 or 3 ? 0.35f : 0f), 0.52f, seed + k);
        ChalkParts.Slat(r, Guano, new Vector3(x, 1.12f, 0.95f), new Vector3(x, 1.02f, 0.5f), 0.3f, 0.09f, Vector3.up);
        foreach (float z in new[] { 0f, 0.62f }) r.Box(Basalt, new Vector3(0.08f, -0.15f, z), new Vector3(w - 0.08f, 0.52f, z + 0.12f));
        foreach (float a in new[] { 0.08f, w - 0.2f }) r.Box(Basalt, new Vector3(a, -0.15f, 0.12f), new Vector3(a + 0.12f, 0.52f, 0.62f));
        r.Box(CityLooks.WetRock, new Vector3(0.2f, 0f, 0.12f), new Vector3(w - 0.2f, 0.12f, 0.62f));
        p.Pool(new Vector3(x, 0.42f, 0.37f), w - 0.4f, 0.5f).Fall(new Vector3(x, 1.06f, 0.49f), new Vector3(x, 0.42f, 0.38f), 0.16f).Solid(0f, 0f, 0f, w, 0.52f, 0.75f).Solid(0f, 0f, 0.75f, w, 1.6f, 1.4f);
    }

    static void Bent(KitRecipe r, Vector3 foot, float tall, int seed)
    {
        for (int k = 0; k < 4; k++)
        {
            float side = 0.3f * (U(seed, 10 + k) - 0.5f) * 2f, far = 0.55f + 0.5f * U(seed, 20 + k);
            var tip = foot + new Vector3(far, tall * (0.7f + 0.12f * k), side * 1.6f);
            new Grown(r).Tube(new[] { foot, foot + new Vector3(0.12f, tall * 0.42f, side * 0.5f), Vector3.Lerp(foot, tip, 0.65f) + Vector3.up * tall * 0.18f, tip }, t => Mathf.Lerp(0.11f, 0.03f, t), 6, (_, _) => CityLooks.TreeBark);
            Leafy(r, tip + new Vector3(0.1f, 0.02f, 0f), 0.42f + 0.1f * U(seed, 30 + k), seed + k * 9, CityLooks.LeafDeep, Scrub);
        }
    }

    static void Seats(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        for (int k = 0; k < 9; k++)
        {
            float a = Mathf.PI * 2f * k / 9f;
            Column(r, m + new Vector3(Mathf.Cos(a) * 1.18f, 0f, Mathf.Sin(a) * 1.18f), 0.44f, 0.86f, seed + k);
            if (k % 2 == 0) r.Add(SolidShape.Dome, Tussock, m + new Vector3(Mathf.Cos(a) * 1.2f, 0.49f, Mathf.Sin(a) * 1.2f), new Vector3(0.52f, 0.12f, 0.52f), Quaternion.identity);
        }
        r.Add(SolidShape.Smooth, CityLooks.CliffTurf, m + Vector3.up * 0.2f, new Vector3(1.8f, 0.36f, 1.8f), Quaternion.identity);
        Bent(r, m + new Vector3(-0.3f, 0.3f, 0f), 2.5f, seed);
        SquareStuff.Shade(p, 1.55f, 0.47f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float top = 1.98f;
        Stuff.Booth(p, trade, seed, top, (lo, hi, along) =>
        {
            float length = along ? hi.x - lo.x : hi.z - lo.z;
            int rows = Mathf.Max(1, Mathf.RoundToInt((hi.y - lo.y) / 0.24f)), many = Mathf.Max(2, Mathf.RoundToInt(length / 0.55f));
            for (int j = 0; j < rows; j++)
                for (int k = 0; k < many; k++)
                {
                    float a = length * k / many, b = length * (k + 1f) / many - 0.01f, y = Mathf.Lerp(lo.y, hi.y, j / (float)rows), out_ = 0.05f * U(seed, 500 + j * 17 + k);
                    var p0 = along ? new Vector3(lo.x + a, y, lo.z - out_ - 0.04f) : new Vector3(lo.x - out_ - 0.04f, y, lo.z + a);
                    r.Box((j * 5 + k * 3) % 7 == 0 ? Guano : (j + k) % 3 == 0 ? CityLooks.CliffDeep : Basalt, p0, along ? new Vector3(lo.x + b, y + (hi.y - lo.y) / rows - 0.01f, hi.z + 0.04f) : new Vector3(hi.x + 0.04f, y + (hi.y - lo.y) / rows - 0.01f, lo.z + b));
                }
        });
        new Grown(r).Sheet(8, 7, (i, j) =>
        {
            float x = Mathf.Lerp(-0.25f, w + 0.25f, i / 8f), z = Mathf.Lerp(-0.45f, d + 0.25f, j / 7f), e = Mathf.Min(1f, Mathf.Min(i, 8 - i) * 0.6f) * Mathf.Min(1f, Mathf.Min(j, 7 - j) * 0.6f);
            return new Vector3(x, top - 0.06f + 0.55f * e + 0.08f * U(seed, 600 + i * 9 + j) * e, z);
        }, (i, j) => (i * 3 + j) % 5 == 0 ? Tussock : CityLooks.CliffTurf, false, true);
        r.Box(CityLooks.DriftBoards, new Vector3(-0.22f, top - 0.12f, -0.42f), new Vector3(w + 0.22f, top - 0.05f, d + 0.22f));
        foreach (float z in new[] { 0.3f, d - 0.4f }) foreach (float x in new[] { -0.18f, w + 0.18f }) r.Add(SolidShape.Dome, Basalt, new Vector3(x, top - 0.25f, z), new Vector3(0.24f, 0.32f, 0.24f), Quaternion.identity);
    }
}
