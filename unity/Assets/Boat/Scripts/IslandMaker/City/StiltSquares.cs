using UnityEngine;
using static SquareForms;

// The stilt city's squares' own things (#1790): rain, for the channels are brackish: a great cask on a deck with a roof of nipa turned up to catch it, running from four bungs into a dugout; a barrel under a gutter; a hut on short legs; young nipa and mangrove in boxes of mud.
public static class StiltSquares
{
    const string Mangrove = "stilt.mangrove", Black = "stilt.blackwood", Nipa = "stilt.nipa", Mud = "stilt.mud", Shell = "stilt.shell", Leaf = "stilt.leaf", Young = "stilt.youngleaf";

    public static readonly SquareStuff Stuff = new()
    {
        city = "stilt", stall = "plank table", bench = "root bench", lamp = "candle post", post = Mangrove, board = CityLooks.StiltBoards, stone = Black, pale = Shell, clay = CityLooks.ThrownClay, weave = CityLooks.StiltPlait, rim = Mangrove,
        dyes = new[] { "stilt.wax", "stilt.tannin", CityLooks.Linen, CityLooks.Indigo }, trades = new[] { "fish", "roots", "jars", "bundles" }, kiosks = new[] { "bread", "fish", "rope" },
        fountain = Fountain, wallFountain = Barrel, tree = (p, s) => { Box(p.recipe, Middle(p.recipe), 0.75f, 0.42f); Fronds(p.recipe, Middle(p.recipe) + Vector3.up * 0.4f, 1.7f, 0.5f, 9, s, Leaf, Young); Fronds(p.recipe, Middle(p.recipe) + Vector3.up * 0.9f, 1.3f, 0.2f, 6, s + 2, Young, Leaf); SquareStuff.Basin(p, 0.85f, 0.42f); },
        treeBench = Seats, kiosk = Kiosk, awning = Awning,
    };

    static void Awning(KitRecipe r, int seed)
    {
        float w = r.frontage, high = 2f + 0.25f * U(seed, 40);
        foreach (float x in new[] { 0.05f, w - 0.05f })
        {
            ChalkParts.Bar(r, Mangrove, new Vector3(x, -0.2f, 0.15f), new Vector3(x, high, 0.1f), 0.08f);
            ChalkParts.Bar(r, Mangrove, new Vector3(x, -0.2f, 1.75f), new Vector3(x, high + 0.5f, 1.75f), 0.08f);
        }
        new Grown(r).Leaf(6, 3, (i, j) => new Vector3(Mathf.Lerp(-0.2f, w + 0.2f, i / 6f), Mathf.Lerp(high - 0.14f, high + 0.58f, j / 3f) - (j == 0 && i % 2 == 0 ? 0.08f : 0f), Mathf.Lerp(-0.4f, 1.95f, j / 3f)), seed % 3 == 0 ? "stilt.greynipa" : seed % 3 == 1 ? "stilt.oldnipa" : Nipa);
    }

    static void Box(KitRecipe r, Vector3 m, float half, float high)
    {
        foreach (int s in new[] { -1, 1 })
            for (int k = 0; k < 2; k++)
            {
                float y = high * k * 0.5f;
                r.Box(k == 0 ? Black : CityLooks.StiltBoards, m + new Vector3(-half - 0.08f, y, s * half - 0.05f), m + new Vector3(half + 0.08f, y + high * 0.5f - 0.02f, s * half + 0.05f));
                r.Box(k == 1 ? Black : CityLooks.StiltBoardsPale, m + new Vector3(s * half - 0.05f, y, -half + 0.05f), m + new Vector3(s * half + 0.05f, y + high * 0.5f - 0.02f, half - 0.05f));
            }
        r.Box(Mud, m + new Vector3(-half + 0.04f, 0f, -half + 0.04f), m + new Vector3(half - 0.04f, high - 0.1f, half - 0.04f));
    }

    static void Deck(KitRecipe r, Vector3 m, float half, float high)
    {
        for (int k = 0; k < 14; k++)
        {
            float x = Mathf.Lerp(-half, half, k / 14f);
            r.Box(k % 3 == 0 ? CityLooks.StiltBoardsPale : CityLooks.StiltBoards, m + new Vector3(x + 0.01f, high - 0.07f, -half), m + new Vector3(x + half / 7f - 0.01f, high, half));
        }
        foreach (float z in new[] { -half + 0.1f, half - 0.1f }) ChalkParts.Bar(r, Mangrove, m + new Vector3(-half, high - 0.14f, z), m + new Vector3(half, high - 0.14f, z), 0.13f);
        foreach (int a in new[] { -1, 1 })
            foreach (int b in new[] { -1, 1 }) ChalkParts.Bar(r, Mangrove, m + new Vector3(a * (half - 0.12f), -0.4f, b * (half - 0.12f)), m + new Vector3(a * (half - 0.12f), high, b * (half - 0.12f)), 0.2f);
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Deck(r, m, 2.2f, 0.24f);
        Turned(r, m + Vector3.up * 0.24f, 14, (i, j) => j is 2 or 5 ? CityLooks.OldRope : i % 3 == 0 ? Black : Mangrove, (0f, 0.05f), (0f, 0.84f), (0.34f, 0.93f), (0.44f, 0.96f), (0.85f, 1f), (1.24f, 0.96f), (1.34f, 0.94f), (1.7f, 0.84f), (1.72f, 0.74f), (1.6f, 0.05f));
        p.Pool(m + Vector3.up * 1.9f, 1.4f, 1.4f, true);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            ChalkParts.Bar(r, Mangrove, m + way * 1.55f + Vector3.up * 0.2f, m + way * 1.7f + Vector3.up * 3.5f, 0.14f);
            var next = new Vector3(-way.z, 0f, way.x);
            Vector3 mid = (way + next).normalized;
            new Grown(r).Leaf(4, 4, (i, j) => m + Vector3.Lerp(Vector3.Lerp(way, next, i / 4f) * 0.32f, Vector3.Lerp(way, next, i / 4f) * 2.15f, j / 4f) + Vector3.up * (2.45f + 1.2f * j / 4f + (j == 4 ? 0.08f * (i % 2) : 0f)), (k + 1) % 2 == 0 ? Nipa : "stilt.oldnipa");
            ChalkParts.Bar(r, Black, m + mid * 0.92f + Vector3.up * 0.86f, m + mid * 1.14f + Vector3.up * 0.82f, 0.09f);
            p.Fall(m + mid * 1.13f + Vector3.up * 0.8f, m + mid * 1.42f + Vector3.up * 0.44f, 0.08f);
        }
        Ring(r, m, 1.72f, 0.08f, 0.24f, 0.56f, 8, k => k % 2 == 0 ? Black : Mangrove, 22.5f);
        Ring(r, m, 1.16f, 0.08f, 0.24f, 0.5f, 8, _ => Black, 22.5f);
        p.Pool(m + Vector3.up * 0.44f, 3.3f, 3.3f, true);
        SquareStuff.Basin(p, 2.2f, 0.56f);
        p.Solid(m.x - 0.8f, 0f, m.z - 0.8f, m.x + 0.8f, 2f, m.z + 0.8f);
    }

    static void Barrel(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, 0.8f);
        foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) ChalkParts.Bar(r, Mangrove, m + new Vector3(a * 0.42f, -0.2f, b * 0.36f), m + new Vector3(a * 0.42f, 0.62f, b * 0.36f), 0.1f);
        r.Box(CityLooks.StiltBoards, m + new Vector3(-0.58f, 0.6f, -0.5f), m + new Vector3(0.58f, 0.67f, 0.5f));
        SmallThings.Barrel(new Grown(r), m + Vector3.up * 0.67f, 0.86f, 0.98f, Mangrove, CityLooks.OldRope, CityLooks.FreshWater);
        ChalkParts.Bar(r, Mangrove, m + new Vector3(0.72f, -0.2f, 0.35f), m + new Vector3(0.72f, 2.5f, 0.35f), 0.11f);
        new Grown(r).Leaf(4, 3, (i, j) => m + new Vector3(Mathf.Lerp(0.95f, -0.35f, j / 3f), 2.42f - 0.42f * j / 3f + 0.12f * Mathf.Abs(i - 2f), (i - 2f) * 0.12f), Nipa);
        ChalkParts.Bar(r, Black, m + new Vector3(0f, 0.86f, -0.4f), m + new Vector3(0f, 0.82f, -0.58f), 0.08f);
        Bucket(r, m + new Vector3(0f, 0f, -0.68f), 0.42f, 20f, Mangrove, CityLooks.OldRope);
        p.Fall(m + new Vector3(0f, 0.8f, -0.57f), m + new Vector3(0f, 0.38f, -0.68f), 0.05f).Pool(m + new Vector3(0f, 0.4f, -0.68f), 0.32f, 0.32f, true).Solid(m.x - 0.58f, 0f, 0.05f, m.x + 0.75f, 1.6f, 1.3f);
    }

    static void Seats(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Box(r, m, 0.85f, 0.44f);
        foreach (int s in new[] { -1, 1 })
        {
            r.Box(CityLooks.StiltBoards, m + new Vector3(-1.4f, 0.41f, s * 1.18f - 0.24f), m + new Vector3(1.4f, 0.47f, s * 1.18f + 0.24f));
            r.Box(CityLooks.StiltBoardsPale, m + new Vector3(s * 1.18f - 0.24f, 0.405f, -0.92f), m + new Vector3(s * 1.18f + 0.24f, 0.466f, 0.92f));
            foreach (float x in new[] { -1.2f, 1.2f }) ChalkParts.Bar(r, Mangrove, m + new Vector3(x, -0.2f, s * 1.18f), m + new Vector3(x, 0.42f, s * 1.18f), 0.14f);
        }
        var head = m + new Vector3(0.1f, 2.1f, 0f);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 1.047f;
            new Grown(r).Tube(new[] { m + new Vector3(Mathf.Cos(a) * 0.62f, 0.3f, Mathf.Sin(a) * 0.62f), m + new Vector3(Mathf.Cos(a) * 0.4f, 0.95f, Mathf.Sin(a) * 0.4f), m + new Vector3(0.05f, 1.35f, 0f) }, _ => 0.05f, 5, (_, _) => Mangrove);
        }
        new Grown(r).Tube(new[] { m + new Vector3(0.05f, 1.2f, 0f), head, head + Vector3.up * 0.9f }, t => Mathf.Lerp(0.14f, 0.06f, t), 6, (_, _) => Mangrove);
        for (int k = 0; k < 5; k++) Leafy(r, head + new Vector3(Mathf.Cos(k * 1.257f) * 0.85f, 0.7f + 0.3f * (k % 2), Mathf.Sin(k * 1.257f) * 0.85f), 0.8f, seed + k * 5, CityLooks.LeafDeep, Leaf, CityLooks.Leaf, Young);
        SquareStuff.Shade(p, 1.45f, 0.47f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float top = 2.2f;
        Stuff.Booth(p, trade, seed, top, (lo, hi, along) =>
        {
            r.Box(CityLooks.StiltPlait, lo, hi);
            int n = Mathf.Max(2, Mathf.RoundToInt((along ? hi.x - lo.x : hi.z - lo.z) / 0.6f));
            for (int k = 0; k <= n; k++)
            {
                float a = k / (float)n;
                var at = along ? new Vector3(Mathf.Lerp(lo.x, hi.x, a), lo.y, lo.z - 0.02f) : new Vector3(lo.x - 0.02f, lo.y, Mathf.Lerp(lo.z, hi.z, a));
                ChalkParts.Bar(r, Mangrove, at, at + Vector3.up * (hi.y - lo.y), 0.05f);
            }
        }, true);
        for (int layer = 0; layer < 5; layer++)
        {
            float t = layer / 5f, reach = 1f - t * 0.92f, y = top - 0.12f + 1.7f * t;
            new Grown(r).Sheet(16, 1, (i, j) =>
            {
                float a = Mathf.PI * 2f * i / 16f, square = 1f / Mathf.Max(Mathf.Abs(Mathf.Cos(a)), Mathf.Abs(Mathf.Sin(a))), by = Mathf.Lerp(reach, reach - 0.3f, j) * Mathf.Lerp(1f, square, 0.6f);
                return new Vector3(w * 0.5f + Mathf.Cos(a) * by * (w * 0.5f + 0.3f), y + j * 0.6f - (j == 0 && i % 2 == 0 ? 0.07f : 0f), d * 0.5f + Mathf.Sin(a) * by * (d * 0.5f + 0.45f));
            }, (i, _) => (i + layer) % 3 == 0 ? "stilt.oldnipa" : Nipa, true);
        }
    }
}
