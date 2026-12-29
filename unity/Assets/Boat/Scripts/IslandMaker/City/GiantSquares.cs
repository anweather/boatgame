using UnityEngine;
using static SquareForms;

// The city on the sleeping giant's squares' own things (#1790), all lashed, slung or stood on pads, for nothing is dug into its back and everything must hang level when it turns: the blowhole's water in three great skins, let down from one to the next into a dish of scale; a skin and a shell by a wall; a tent of scale over a slung board; thicket grown in a ring of barnacles.
public static class GiantSquares
{
    const string Scale = "giant.scale", Pearl = "giant.pearl", Weed = "giant.weed", Thicket = "giant.thicket", Barnacle = "giant.barnacle", Rope = CityLooks.Rope;

    public static readonly SquareStuff Stuff = new()
    {
        city = "giant", stall = "hung stall", bench = "slung board", lamp = "pearl lamp", post = Thicket, board = Thicket, stone = Barnacle, pale = Pearl, clay = Scale, weave = Weed, rim = Thicket,
        dyes = new[] { Weed, CityLooks.Dulse, CityLooks.Linen, Pearl }, trades = new[] { "fish", "bundles", "jars", "heaps" }, kiosks = new[] { "bread", "fish", "rope" },
        fountain = Fountain, wallFountain = Skin, tree = (p, s) => { Boulders(p.recipe, Middle(p.recipe), 0.72f, 0.42f, 10, s, k => k % 4 == 0 ? Pearl : Barnacle); Bramble(p.recipe, Middle(p.recipe), 1.9f + 0.5f * U(s, 1), 1f, s); SquareStuff.Shade(p, 0.9f, 0.3f); },
        treeBench = Seats, kiosk = Kiosk,
    };

    static void Tripod(KitRecipe r, Vector3 m, float reach, float high, float turn)
    {
        for (int k = 0; k < 3; k++)
        {
            float a = turn + k * 2.0944f;
            var foot = m + new Vector3(Mathf.Cos(a) * reach, 0.06f, Mathf.Sin(a) * reach);
            ChalkParts.Bar(r, Thicket, foot, m + new Vector3(-Mathf.Cos(a) * 0.16f, high, -Mathf.Sin(a) * 0.16f), 0.11f);
            r.Add(SolidShape.Round, Weed, foot, new Vector3(0.46f, 0.1f, 0.46f), Quaternion.identity);
        }
        r.Add(SolidShape.Round, Rope, m + Vector3.up * (high - 0.2f), new Vector3(0.3f, 0.2f, 0.3f), Quaternion.identity);
    }

    static void Hung(KitRecipe r, Vector3 top, float drop, float wide, float deep)
    {
        for (int k = 0; k < 3; k++)
        {
            float a = k * 2.0944f + 0.5f;
            ChalkParts.Bar(r, Rope, top, top + new Vector3(Mathf.Cos(a) * wide, -drop, Mathf.Sin(a) * wide), 0.025f);
        }
        Turned(r, top + Vector3.down * drop, 11, (i, j) => j == 1 ? Rope : (i + j) % 4 == 0 ? CityLooks.WovenGreen : Weed, (0f, wide * 0.9f), (0.03f, wide), (-deep * 0.45f, wide * 0.95f), (-deep * 0.85f, wide * 0.55f), (-deep, 0.03f));
    }

    static void Dish(KitRecipe r, Vector3 m, float round, float high)
    {
        Turned(r, m, 16, (i, j) => j is 2 or 3 ? CityLooks.ScaleEdge : j > 3 ? CityLooks.ScaleInner : i % 2 == 0 ? Scale : CityLooks.OldScale, (0.08f, round * 0.5f), (high * 0.6f, round * 0.86f), (high, round), (high + 0.02f, round * 0.93f), (high * 0.55f, round * 0.7f), (0.16f, 0.03f));
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Boulders(r, m, 1.55f, 0.6f, 9, seed, k => k % 3 == 0 ? Pearl : Barnacle);
        Dish(r, m, 2.4f, 0.62f);
        Vector3 a = m + new Vector3(0.2f, 0f, 0.3f), b = m + new Vector3(-0.75f, 0f, -0.5f);
        Tripod(r, a, 1.35f, 3.7f, 0.4f);
        Hung(r, a + Vector3.up * 3.5f, 0.95f, 0.72f, 0.85f);
        Tripod(r, b, 0.8f, 2.2f, 1.5f);
        Hung(r, b + Vector3.up * 2.05f, 0.55f, 0.5f, 0.5f);
        p.Pool(m + Vector3.up * 0.52f, 4.1f, 4.1f, true).Pool(a + Vector3.up * 2.5f, 1.2f, 1.2f, true).Pool(b + Vector3.up * 1.46f, 0.82f, 0.82f, true);
        p.Fall(a + new Vector3(-0.68f, 2.56f, -0.3f), b + new Vector3(0.1f, 1.48f, 0.12f), 0.12f);
        p.Fall(a + new Vector3(0.6f, 2.56f, -0.38f), m + new Vector3(1.05f, 0.53f, -0.3f), 0.1f);
        foreach (float x in new[] { -0.3f, 0.3f }) p.Fall(b + new Vector3(x, 1.5f, -0.42f), m + new Vector3(-0.75f + x * 1.4f, 0.53f, -1.3f), 0.1f);
        SquareStuff.Basin(p, 2.35f, 0.62f);
    }

    static void Skin(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, 0.75f);
        Tripod(r, m, 0.68f, 2.3f, 0.52f);
        Hung(r, m + Vector3.up * 2.1f, 0.5f, 0.42f, 0.72f);
        var d = m + new Vector3(0f, 0f, -0.4f);
        Boulders(r, d, 0.32f, 0.3f, 5, seed, _ => Barnacle);
        Dish(r, d, 0.72f, 0.52f);
        p.Pool(d + Vector3.up * 0.44f, 1.2f, 1.2f, true).Fall(m + new Vector3(0f, 1.0f, -0.24f), d + Vector3.up * 0.44f, 0.07f);
        p.Solid(d.x - 0.65f, 0f, 0f, d.x + 0.65f, 0.55f, 1.05f);
    }

    static void Bramble(KitRecipe r, Vector3 foot, float tall, float reach, int seed)
    {
        for (int k = 0; k < 6; k++)
        {
            float a = k * 1.047f + U(seed, 5), far = reach * (0.6f + 0.4f * U(seed, 10 + k));
            var tip = foot + new Vector3(Mathf.Cos(a) * far, tall * (0.7f + 0.3f * U(seed, 20 + k)), Mathf.Sin(a) * far);
            new Grown(r).Tube(new[] { foot, foot + new Vector3(Mathf.Cos(a + 0.6f) * far * 0.35f, tall * 0.45f, Mathf.Sin(a + 0.6f) * far * 0.35f), tip }, t => Mathf.Lerp(0.09f, 0.03f, t), 5, (_, _) => Thicket);
            Leafy(r, tip, reach * 0.34f, seed + k * 7, core: 0.55f, lush: 1.7f);
            Leafy(r, Vector3.Lerp(foot, tip, 0.74f) + new Vector3(U(seed, 30 + k) - 0.5f, 0.3f, U(seed, 40 + k) - 0.5f) * reach * 0.4f, reach * 0.27f, seed + k * 7 + 3, core: 0.55f, lush: 1.7f);
        }
    }

    static void Seats(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Bramble(r, m, 3.3f, 1.8f, seed);
        for (int k = 0; k < 6; k++)
        {
            var by = Quaternion.Euler(0f, k * 60f, 0f);
            foreach (float x in new[] { -0.5f, 0.5f }) ChalkParts.Bar(r, Thicket, m + by * new Vector3(x, 0.04f, 1.2f), m + by * new Vector3(x, 0.46f, 1.2f), 0.09f);
            r.Add(SolidShape.Box, Weed, m + by * new Vector3(0f, 0.43f, 1.2f), new Vector3(1.14f, 0.08f, 0.44f), by);
        }
        SquareStuff.Shade(p, 1.45f, 0.47f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        Stuff.Booth(p, trade, seed, 2f, (lo, hi, along) =>
        {
            r.Box(Weed, lo + (along ? new Vector3(0f, 0.08f, 0.02f) : new Vector3(0.02f, 0.08f, 0f)), hi - (along ? new Vector3(0f, 0f, 0.02f) : new Vector3(0.02f, 0f, 0f)));
            for (int k = 1; k < 4; k++)
            {
                float y = Mathf.Lerp(lo.y, hi.y, k / 4f);
                ChalkParts.Bar(r, Thicket, along ? new Vector3(lo.x, y, lo.z) : new Vector3(lo.x, y, lo.z), along ? new Vector3(hi.x, y, lo.z) : new Vector3(lo.x, y, hi.z), 0.05f);
            }
        });
        var top = new Vector3(w * 0.5f, 3.2f, d * 0.5f + 0.1f);
        foreach (float x in new[] { -0.1f, w + 0.1f })
            foreach (float z in new[] { -0.05f, d + 0.1f }) ChalkParts.Bar(r, Thicket, new Vector3(x, 0.05f, z), Vector3.LerpUnclamped(new Vector3(x, 0.05f, z), top, 1.1f), 0.1f);
        for (int row = 0; row < 5; row++)
            for (int k = 0; k < 16 - row * 2; k++)
            {
                float a = Mathf.PI * 2f * (k + 0.5f * (row % 2)) / (16 - row * 2), t = row / 5f, reach = Mathf.Lerp(1.05f, 0.12f, t);
                var at = new Vector3(top.x + Mathf.Cos(a) * reach * (w * 0.5f + 0.35f), Mathf.Lerp(1.98f, 3.1f, t), top.z + Mathf.Sin(a) * reach * (d * 0.5f + 0.4f));
                var way = (top - at).normalized;
                r.Add(SolidShape.Box, (k + row) % 3 == 0 ? CityLooks.OldScale : (k + row) % 3 == 1 ? CityLooks.ScaleEdge : Scale, at + way * 0.2f, new Vector3(0.6f, 0.05f, 0.62f), Quaternion.LookRotation(way, Vector3.Cross(way, Vector3.Cross(Vector3.up, way)).normalized));
            }
    }
}
