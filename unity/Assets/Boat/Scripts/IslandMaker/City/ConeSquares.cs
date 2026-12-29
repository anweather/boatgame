using UnityEngine;
using static SquareForms;

// The terraced cone's squares' own things (#1790): a hot spring brought out over three steps of ropy lava, each with its rim of lime the water has left; a spout in a block of lava; a booth of pumice under tree fern; tree ferns in a ring of clinker.
public static class ConeSquares
{
    const string Lava = "cone.lava", Clinker = "cone.clinker", Pumice = "cone.pumice", Ohia = "cone.ohia", Fern = "cone.fern", Obsidian = "cone.obsidian", Lime = CityLooks.Travertine;

    public static readonly SquareStuff Stuff = new()
    {
        city = "cone", stall = "knapper's stall", bench = "lava bench", trough = "goats' trough", lamp = "pumice lamp", post = Ohia, board = Ohia, stone = Obsidian, rock = Obsidian, pale = Pumice, clay = CityLooks.LavaRust, weave = CityLooks.Pandanus, rim = Ohia,
        dyes = new[] { CityLooks.Flame, "cone.sulphur", CityLooks.Linen, CityLooks.LavaRust }, trades = new[] { "blades", "roots", "cloth", "jars" }, kiosks = new[] { "bread", "blades", "jars" },
        fountain = Fountain, wallFountain = Spout, tree = (p, s) => { Boulders(p.recipe, Middle(p.recipe), 0.72f, 0.44f, 9, s, k => k % 3 == 0 ? Lava : Clinker); TreeFern(p.recipe, Middle(p.recipe), 2.5f + 0.8f * U(s, 1), 1.7f, s); SquareStuff.Shade(p, 0.9f, 0.3f); },
        treeBench = Seats, kiosk = Kiosk,
    };

    static void TreeFern(KitRecipe r, Vector3 foot, float tall, float reach, int seed)
    {
        float lean = 0.35f * (U(seed, 2) - 0.5f);
        var head = foot + new Vector3(lean, tall, 0f);
        new Grown(r).Tube(new[] { foot + Vector3.down * 0.1f, foot + new Vector3(lean * 0.3f, tall * 0.5f, 0f), head }, t => Mathf.Lerp(0.19f, 0.11f, t), 8, (i, j) => (i + j) % 3 == 0 ? CityLooks.DarkWood : "cone.treefern");
        Fronds(r, head, reach, 1.15f, 13, seed, CityLooks.Leaf, CityLooks.LeafLight);
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        (float round, float low, float high, Vector3 at)[] steps = { (2.45f, -0.1f, 0.5f, Vector3.zero), (1.5f, 0.3f, 0.95f, new Vector3(0f, 0f, 0.55f)), (0.75f, 0.8f, 1.5f, new Vector3(0f, 0f, 0.95f)) };
        for (int k = 0; k < 3; k++)
        {
            var (round, low, high, at) = steps[k];
            int salt = seed + k * 40;
            new Grown(r).Sheet(16, 5, (i, j) =>
            {
                float a = Mathf.PI * 2f * i / 16f, lump = 1f + 0.09f * Mathf.Sin(a * 3f + salt) + 0.05f * Mathf.Sin(a * 7f);
                var (y, w) = new[] { (low, 1.02f), (Mathf.Lerp(low, high, 0.6f), 1f), (high, 0.95f), (high + 0.03f, 0.88f), (high - 0.12f, 0.8f), (high - 0.16f, 0.02f) }[j];
                return m + at + new Vector3(Mathf.Cos(a) * w * round * lump, y, Mathf.Sin(a) * w * round * lump);
            }, (i, j) => j is 2 or 3 ? Lime : j > 3 ? CityLooks.PumiceWarm : (i + j) % 4 == 0 ? CityLooks.LavaSheen : Lava, true);
            p.Pool(m + at + Vector3.up * (high - 0.05f), round * 1.66f, round * 1.66f, true);
        }
        Boulders(r, m + new Vector3(0f, 1.3f, 1.35f), 0.26f, 0.5f, 5, seed, k => k % 2 == 0 ? Clinker : Lava);
        p.Fall(m + new Vector3(0f, 1.95f, 1.2f), m + new Vector3(0f, 1.45f, 0.95f), 0.16f);
        foreach (float x in new[] { -0.3f, 0.12f }) p.Fall(m + new Vector3(x, 1.5f, 0.24f), m + new Vector3(x, 0.9f, 0.05f), 0.24f);
        foreach (float x in new[] { -0.75f, -0.1f, 0.6f }) p.Fall(m + new Vector3(x, 0.96f, -0.82f + 0.2f * Mathf.Abs(x)), m + new Vector3(x, 0.45f, -1.05f + 0.2f * Mathf.Abs(x)), 0.3f);
        r.Box(Lava, m + new Vector3(-0.25f, 0.9f, 1.05f), m + new Vector3(0.25f, 1.93f, 1.5f));
        SquareStuff.Basin(p, 2.45f, 0.5f);
        p.Solid(m.x - 1.3f, 0f, m.z - 0.7f, m.x + 1.3f, 1f, m.z + 1.8f);
    }

    static void Spout(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, x = w * 0.5f;
        Boulders(r, new Vector3(x, 0f, 1.02f), 0.55f, 0.9f, 7, seed, k => k % 3 == 0 ? CityLooks.LavaSheen : k % 3 == 1 ? Clinker : Lava);
        r.Box(Lava, new Vector3(x - 0.42f, 0f, 0.72f), new Vector3(x + 0.42f, 1.5f, 1.3f));
        r.Box(Lime, new Vector3(x - 0.13f, 0.4f, 0.69f), new Vector3(x + 0.13f, 1.12f, 0.73f));
        ChalkParts.Slat(r, Obsidian, new Vector3(x, 1.16f, 0.75f), new Vector3(x, 1.1f, 0.42f), 0.2f, 0.06f, Vector3.up);
        foreach (float z in new[] { -0.02f, 0.6f }) r.Box(Lava, new Vector3(0.1f, -0.15f, z), new Vector3(w - 0.1f, 0.5f, z + 0.14f));
        foreach (float a in new[] { 0.1f, w - 0.26f }) r.Box(Lava, new Vector3(a, -0.15f, 0.12f), new Vector3(a + 0.16f, 0.5f, 0.6f));
        r.Box(CityLooks.PumiceWarm, new Vector3(0.26f, 0f, 0.12f), new Vector3(w - 0.26f, 0.1f, 0.6f));
        p.Pool(new Vector3(x, 0.4f, 0.36f), w - 0.5f, 0.48f).Fall(new Vector3(x, 1.12f, 0.42f), new Vector3(x, 0.4f, 0.34f), 0.1f).Solid(0f, 0f, 0f, w, 0.5f, 0.74f).Solid(0.3f, 0f, 0.74f, w - 0.3f, 1.5f, 1.4f);
    }

    static void Seats(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Ring(r, m, 1.18f, 0.5f, -0.1f, 0.42f, 9, k => k % 3 == 0 ? CityLooks.LavaSheen : Lava);
        Ring(r, m, 1.18f, 0.54f, 0.42f, 0.47f, 9, _ => Pumice);
        r.Add(SolidShape.Smooth, CityLooks.AshStone, m + Vector3.up * 0.2f, new Vector3(1.95f, 0.36f, 1.95f), Quaternion.identity);
        TreeFern(r, m + new Vector3(-0.2f, 0.3f, 0f), 3.2f, 2.2f, seed);
        TreeFern(r, m + new Vector3(0.35f, 0.3f, 0.2f), 2.1f, 1.5f, seed + 5);
        SquareStuff.Shade(p, 1.45f, 0.47f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float top = 2.15f;
        Stuff.Booth(p, trade, seed, top, (lo, hi, along) =>
        {
            int rows = Mathf.Max(1, Mathf.RoundToInt((hi.y - lo.y) / 0.42f));
            for (int k = 0; k < rows; k++)
            {
                float a = Mathf.Lerp(lo.y, hi.y, k / (float)rows), b = Mathf.Lerp(lo.y, hi.y, (k + 1f) / rows) - 0.012f, by = 0.025f * (k % 2);
                r.Box(k == 0 ? Lava : k % 3 == 1 ? CityLooks.PumiceWarm : Pumice, new Vector3(lo.x - (along ? 0f : by), a, lo.z - (along ? by : 0f)), new Vector3(hi.x + (along ? 0f : by), b, hi.z + (along ? by : 0f)));
            }
        });
        for (int k = 0; k < 7; k++) ChalkParts.Bar(r, Ohia, new Vector3(0.05f + (w - 0.1f) * k / 6f, top + 0.62f, d + 0.25f), new Vector3(0.05f + (w - 0.1f) * k / 6f, top, -0.65f), 0.07f);
        const int rows = 5;
        float eave = -0.8f, back = d + 0.32f, each = (back - eave) / rows, side = 0.16f;
        for (int row = 0; row < rows; row++)
        {
            float z0 = eave + each * row, z1 = Mathf.Min(back, z0 + each * 1.25f), lift = 0.1f + 0.03f * (row % 2);
            float Up(float z) => top + 0.62f * (z + 0.65f) / (d + 0.9f) + lift;
            new Grown(r).Leaf(12, 2, (i, j) => new Vector3(Mathf.Lerp(-side, w + side, i / 12f), Up(Mathf.Lerp(z0, z1, j / 2f)) + 0.05f * (1f - j / 2f) - (i % 2 == 0 ? 0f : 0.025f), Mathf.Lerp(z0, z1, j / 2f) - (j == 0 && i % 2 == 0 ? 0.07f : 0f)), row % 3 == 1 ? CityLooks.CombedOld : Fern);
        }
    }
}
