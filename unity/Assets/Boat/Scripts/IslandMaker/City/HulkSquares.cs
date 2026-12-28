using UnityEngine;
using static SquareForms;
using static HulkCityHulls;

// The hulk city's squares' own things (#1790, brief 503), for decks and not for ground: a rain sail spread on four spars that runs down into a great cask with taps; a bilge pump's barrel turned to fresh water; a booth made of a boat's stern; a herb bed in a sawn cask; a round of thwarts at a mast's foot under an old sail.
public static class HulkSquares
{
    public static readonly SquareStuff Stuff = new()
    {
        city = HulkKit.Id, stall = "hatch stall", bench = "thwart bench", lamp = "lantern yard", trough = "half cask", post = CityLooks.OldPlank, board = Worn, stone = Tar, pale = CityLooks.Linen, clay = CityLooks.ThrownClay, weave = Rope, rim = CityLooks.OldRope,
        dyes = new[] { "kit.rustboard", CityLooks.Indigo, CityLooks.Linen, CityLooks.OchreBoard }, trades = new[] { "fish", "bundles", "jars", "blades" }, kiosks = new[] { "bread", "fish", "rope" },
        fountain = RainSail, wallFountain = Pump, tree = (p, s) => { Tub(p.recipe, Middle(p.recipe), 0.72f, 0.5f); Leafy(p.recipe, Middle(p.recipe) + Vector3.up * 0.95f, 0.62f, s); SquareStuff.Basin(p, 0.78f, 0.5f); },
        treeBench = Mast, kiosk = Stern, awning = Sail,
    };

    static void Tub(KitRecipe r, Vector3 m, float round, float high)
    {
        Turned(r, m, 12, (i, j) => j is 1 or 3 ? CityLooks.OldRope : i % 3 == 0 ? Tar : Worn, (0f, round * 0.92f), (high * 0.3f, round * 0.98f), (high * 0.42f, round), (high * 0.72f, round), (high * 0.84f, round * 0.98f), (high, round * 0.95f), (high, round * 0.86f), (high - 0.1f, round * 0.84f), (high - 0.09f, 0.02f));
    }

    static void Canvased(KitRecipe r, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, string look, int seed) =>
        new Grown(r).Leaf(6, 6, (i, j) =>
        {
            float u = i / 6f, v = j / 6f;
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (sag * 16f * u * (1f - u) * v * (1f - v) + 0.03f * U(seed, 30 + i * 7 + j));
        }, look);

    static void RainSail(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        const float half = 2.35f;
        var heads = new Vector3[4];
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k), high = k is 0 or 3 ? 3.5f : 3.1f;
            var foot = m + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (half * 1.12f);
            heads[k] = foot + new Vector3(Mathf.Cos(a) * 0.18f, high, Mathf.Sin(a) * 0.18f);
            ChalkParts.Bar(r, k % 2 == 0 ? Worn : CityLooks.OldPlank, foot, heads[k] + Vector3.up * 0.25f, 0.15f);
            ChalkParts.Bar(r, Rope, heads[k], foot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.3f + Vector3.up * 0.03f, 0.03f);
        }
        Canvased(r, heads[0], heads[1], heads[2], heads[3], 1.05f, HulkCityHulls.Canvas, seed);
        Turned(r, m, 14, (i, j) => j is 2 or 5 ? CityLooks.OldRope : i % 3 == 0 ? Tar : Worn, (0f, 0.05f), (0f, 0.84f), (0.34f, 0.93f), (0.44f, 0.96f), (0.85f, 1f), (1.24f, 0.96f), (1.34f, 0.94f), (1.62f, 0.86f), (1.64f, 0.76f), (1.5f, 0.05f));
        p.Pool(m + Vector3.up * 1.56f, 1.4f, 1.4f, true);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * 0.5f * k;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            ChalkParts.Bar(r, Fresh, m + way * 0.92f + Vector3.up * 0.8f, m + way * 1.14f + Vector3.up * 0.76f, 0.09f);
            Bucket(r, m + way * 1.4f, 0.44f, 40f * k, Worn, CityLooks.OldRope);
            p.Fall(m + way * 1.13f + Vector3.up * 0.74f, m + way * 1.38f + Vector3.up * 0.4f, 0.07f).Pool(m + way * 1.4f + Vector3.up * 0.4f, 0.34f, 0.34f, true);
        }
        SquareStuff.Basin(p, 1.6f, 0.5f);
        p.Solid(m.x - 0.8f, 0f, m.z - 0.8f, m.x + 0.8f, 1.7f, m.z + 0.8f);
    }

    static void Pump(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, 0.95f);
        ChalkParts.Bar(r, Tar, m - Vector3.up * 0.1f, m + Vector3.up * 1.35f, 0.34f);
        foreach (float y in new[] { 0.35f, 0.75f, 1.2f }) ChalkParts.Bar(r, CityLooks.OldRope, m + Vector3.up * (y - 0.03f), m + Vector3.up * (y + 0.03f), 0.37f);
        ChalkParts.Bar(r, Worn, m + new Vector3(0.22f, 0.9f, 0f), m + new Vector3(0.22f, 1.75f, 0f), 0.09f);
        ChalkParts.Bar(r, Worn, m + new Vector3(-0.15f, 1.55f, 0f), m + new Vector3(1.05f, 1.86f, 0f), 0.08f);
        ChalkParts.Bar(r, Tar, m + new Vector3(-0.02f, 1.3f, 0f), m + new Vector3(-0.02f, 1.6f, 0f), 0.04f);
        ChalkParts.Bar(r, Fresh, m + new Vector3(0f, 0.98f, -0.14f), m + new Vector3(0f, 0.92f, -0.42f), 0.1f);
        Bucket(r, m + new Vector3(0f, 0f, -0.58f), 0.46f, 15f, Worn, CityLooks.OldRope);
        p.Fall(m + new Vector3(0f, 0.9f, -0.42f), m + new Vector3(0f, 0.42f, -0.57f), 0.06f).Pool(m + new Vector3(0f, 0.43f, -0.58f), 0.36f, 0.36f, true).Solid(m.x - 0.25f, 0f, 0.7f, m.x + 0.3f, 1.6f, 1.2f);
    }

    static void Mast(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        ChalkParts.Bar(r, Worn, m - Vector3.up * 0.1f, m + new Vector3(0.05f, 3.6f, 0f), 0.24f);
        for (int k = 0; k < 8; k++)
        {
            var by = Quaternion.Euler(0f, 45f * k, 0f);
            r.Add(SolidShape.Box, k % 3 == 0 ? CityLooks.OldPlank : Worn, m + by * new Vector3(0f, 0.44f + 0.004f * (k % 2), 1.12f), new Vector3(1.02f, 0.06f, 0.44f), by);
            if (k % 2 == 0) r.Add(SolidShape.Round, Tar, m + by * new Vector3(0f, 0.2f, 1.12f), new Vector3(0.36f, 0.42f, 0.36f), Quaternion.identity);
        }
        var heads = new Vector3[4];
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            heads[k] = m + new Vector3(Mathf.Cos(a) * 1.9f, 2.45f, Mathf.Sin(a) * 1.9f);
            ChalkParts.Bar(r, Worn, m + new Vector3(Mathf.Cos(a) * 1.72f, 0f, Mathf.Sin(a) * 1.72f), heads[k], 0.08f);
        }
        Canvased(r, heads[0], heads[1], heads[2], heads[3], -0.8f, seed % 2 == 0 ? HulkCityHulls.Canvas : "kit.rustboard", seed);
        SquareStuff.Shade(p, 1.35f, 0.47f);
    }

    static void Stern(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float top = 2.15f;
        Stuff.Booth(p, trade, seed, top, (lo, hi, along) =>
        {
            int n = Mathf.Max(2, Mathf.RoundToInt((hi.y - lo.y) / 0.26f));
            for (int k = 0; k < n; k++)
            {
                float y0 = Mathf.Lerp(lo.y, hi.y, k / (float)n), y1 = Mathf.Lerp(lo.y, hi.y, (k + 1f) / n);
                r.Box(k % 4 == 1 ? "kit.rustboard" : k % 2 == 0 ? Worn : Tar, new Vector3(lo.x, y0, lo.z), new Vector3(hi.x, y1 - 0.012f, hi.z));
            }
        }, true);
        for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < 5; k++)
            {
                float t = k / 5f, x0 = w * 0.5f + s * (w * 0.5f + 0.22f) * Mathf.Cos(t * 1.45f), x1 = w * 0.5f + s * (w * 0.5f + 0.22f) * Mathf.Cos((t + 0.2f) * 1.45f), y0 = top - 0.05f + 0.75f * Mathf.Sin(t * 1.5f), y1 = top - 0.05f + 0.75f * Mathf.Sin((t + 0.2f) * 1.5f);
                var a = new Vector3(x0, y0, d * 0.5f);
                var b = new Vector3(x1, y1, d * 0.5f);
                r.Add(SolidShape.Box, k % 2 == 0 ? Tar : Worn, (a + b) * 0.5f, new Vector3((b - a).magnitude + 0.05f, 0.05f, d + 0.35f), Quaternion.Euler(0f, 0f, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg));
            }
        r.Box(Tar, new Vector3(w * 0.5f - 0.07f, top + 0.62f, -0.3f), new Vector3(w * 0.5f + 0.07f, top + 0.78f, d + 0.25f));
    }

    static void Sail(KitRecipe r, int seed)
    {
        float w = r.frontage, high = 2.05f + 0.25f * U(seed, 40);
        foreach (float x in new[] { 0.05f, w - 0.05f })
        {
            ChalkParts.Bar(r, Worn, new Vector3(x, 0f, 0.1f), new Vector3(x, high, 0.05f), 0.08f);
            ChalkParts.Bar(r, Worn, new Vector3(x, 0f, 1.75f), new Vector3(x, high + 0.45f, 1.75f), 0.08f);
        }
        Canvased(r, new Vector3(-0.2f, high, -0.3f), new Vector3(w + 0.2f, high, -0.3f), new Vector3(w + 0.2f, high + 0.5f, 1.9f), new Vector3(-0.2f, high + 0.5f, 1.9f), 0.2f, seed % 3 == 0 ? "kit.rustboard" : seed % 3 == 1 ? HulkCityHulls.Canvas : CityLooks.Linen, seed);
    }
}
