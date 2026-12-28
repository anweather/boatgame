using UnityEngine;
using static SquareForms;

// The white grid's squares' own things (#1790): sweet water, dearer than salt, in a long glazed tank between palms, brought by a little blue channel and let in at two lips; a tap in a wall of salt block; a white booth with a pink cloth stretched before it; date palms in square beds.
public static class SaltSquares
{
    const string Block = "salt.saltblock", Old = "salt.oldblock", Pillar = "salt.pillar", Palm = "salt.datepalm", Bush = "salt.saltbush", Pink = "salt.pink", Deep = "salt.deeppink", Blue = "salt.blueglaze", Rose = "salt.roseblock";

    public static readonly SquareStuff Stuff = new()
    {
        city = "salt", piped = true, stall = "pink stall", bench = "salt ledge", trough = "brine trough", lamp = "gypsum post", post = Palm, board = Palm, stone = Old, rock = Old, pale = Block, clay = Rose, weave = Bush, rim = Palm,
        dyes = new[] { Pink, Deep, Blue, CityLooks.Linen }, trades = new[] { "heaps", "cloth", "jars", "dates" }, kiosks = new[] { "bread", "heaps", "jars" },
        fountain = Fountain, wallFountain = Tap, tree = (p, s) => { Bed(p.recipe, Middle(p.recipe), 0.85f, 0.3f); DatePalm(p.recipe, Middle(p.recipe) + Vector3.up * 0.2f, 4.2f + 1.2f * U(s, 1), 1.9f, s); SquareStuff.Shade(p, 0.9f, 0.3f); },
        treeBench = (p, s) => { Bed(p.recipe, Middle(p.recipe), 1.35f, 0.46f); DatePalm(p.recipe, Middle(p.recipe) + new Vector3(-0.3f, 0.3f, 0f), 5.4f, 2.3f, s); DatePalm(p.recipe, Middle(p.recipe) + new Vector3(0.4f, 0.3f, 0.25f), 4f, 1.9f, s + 3); SquareStuff.Shade(p, 1.45f, 0.46f); }, kiosk = Kiosk,
    };

    static void Bed(KitRecipe r, Vector3 m, float half, float high)
    {
        foreach (int s in new[] { -1, 1 })
        {
            r.Box(Block, m + new Vector3(-half, -0.1f, s * half - 0.17f), m + new Vector3(half, high, s * half + 0.17f));
            r.Box(Old, m + new Vector3(s * half - 0.17f, -0.1f, -half + 0.17f), m + new Vector3(s * half + 0.17f, high - 0.004f, half - 0.17f));
            r.Box(Blue, m + new Vector3(-half - 0.012f, high - 0.16f, s * half - 0.182f), m + new Vector3(half + 0.012f, high - 0.07f, s * half + 0.182f));
        }
        r.Box("salt.saltsand", m + new Vector3(-half + 0.1f, 0f, -half + 0.1f), m + new Vector3(half - 0.1f, high - 0.1f, half - 0.1f));
    }

    static void DatePalm(KitRecipe r, Vector3 foot, float tall, float reach, int seed)
    {
        float lean = 0.7f * (U(seed, 2) - 0.5f);
        var head = foot + new Vector3(lean, tall, 0.2f * lean);
        new Grown(r).Tube(new[] { foot + Vector3.down * 0.1f, foot + new Vector3(lean * 0.15f, tall * 0.35f, 0f), foot + new Vector3(lean * 0.55f, tall * 0.7f, 0f), head }, t => 0.17f - 0.05f * t, 8, (i, j) => (i + j) % 2 == 0 ? Palm : "salt.greypalm");
        Fronds(r, head, reach, 1.5f, 14, seed, CityLooks.Leaf, CityLooks.Leafage);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, CityLooks.Saffron, head + new Vector3(0.3f * Mathf.Cos(k * 2.1f), -0.35f, 0.3f * Mathf.Sin(k * 2.1f)), new Vector3(0.24f, 0.46f, 0.24f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        const float w = 2.5f, d = 1.35f;
        r.Box(Old, m + new Vector3(-w - 0.2f, -0.2f, -d - 0.2f), m + new Vector3(w + 0.2f, 0.16f, d + 0.2f));
        foreach (int s in new[] { -1, 1 })
        {
            r.Box(Block, m + new Vector3(-w, 0.16f, s * (d - 0.15f) - 0.15f), m + new Vector3(w, 0.62f, s * (d - 0.15f) + 0.15f));
            r.Box(Block, m + new Vector3(s * (w - 0.15f) - 0.15f, 0.16f, -d + 0.3f), m + new Vector3(s * (w - 0.15f) + 0.15f, 0.62f, d - 0.3f));
            r.Box(Blue, m + new Vector3(-w - 0.015f, 0.32f, s * (d - 0.15f) - 0.165f), m + new Vector3(w + 0.015f, 0.46f, s * (d - 0.15f) + 0.165f));
            r.Box(Blue, m + new Vector3(s * (w - 0.15f) - 0.165f, 0.324f, -d + 0.3f), m + new Vector3(s * (w - 0.15f) + 0.165f, 0.456f, d - 0.3f));
            var pier = m + new Vector3(s * (w - 0.42f), 0f, 0f);
            r.Box(Block, pier + new Vector3(-0.32f, 0.16f, -0.32f), pier + new Vector3(0.32f, 1.5f, 0.32f));
            r.Box(Rose, pier + new Vector3(-0.36f, 1.28f, -0.36f), pier + new Vector3(0.36f, 1.38f, 0.36f));
            r.Add(SolidShape.Pyramid, Pillar, pier + Vector3.up * 1.68f, new Vector3(0.7f, 0.36f, 0.7f), Quaternion.identity);
            ChalkParts.Slat(r, Blue, pier + new Vector3(-s * 0.3f, 1.02f, 0f), pier + new Vector3(-s * 0.62f, 0.96f, 0f), 0.24f, 0.05f, Vector3.up);
            p.Fall(pier + new Vector3(-s * 0.6f, 0.99f, 0f), pier + new Vector3(-s * 0.85f, 0.5f, 0f), 0.2f);
            p.Solid(pier.x - 0.32f, 0f, pier.z - 0.32f, pier.x + 0.32f, 1.6f, pier.z + 0.32f);
        }
        r.Box(Blue, m + new Vector3(-w + 0.3f, 0.16f, -d + 0.3f), m + new Vector3(w - 0.3f, 0.2f, d - 0.3f));
        p.Pool(m + Vector3.up * 0.5f, w * 2f - 0.6f, d * 2f - 0.6f).Solid(m.x - w, 0f, m.z - d, m.x + w, 0.62f, m.z + d);
        foreach (int s in new[] { -1, 1 })
        {
            Bed(r, m + new Vector3(s * 1.6f, 0f, 2.05f), 0.5f, 0.3f);
            DatePalm(r, m + new Vector3(s * 1.6f, 0.2f, 2.05f), 4.6f + 0.7f * U(seed, s + 5), 1.9f, seed + s);
            p.Solid(m.x + s * 1.6f - 0.6f, 0f, m.z + 1.5f, m.x + s * 1.6f + 0.6f, 0.4f, m.z + 2.6f);
        }
    }

    static void Tap(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, x = w * 0.5f;
        r.Box(Block, new Vector3(0.05f, -0.2f, 0.85f), new Vector3(w - 0.05f, 1.9f, 1.35f));
        r.Box(Rose, new Vector3(0f, 1.7f, 0.8f), new Vector3(w, 1.84f, 1.4f));
        r.Box(Blue, new Vector3(x - 0.42f, 0.6f, 0.83f), new Vector3(x + 0.42f, 1.48f, 0.87f));
        r.Box(Block, new Vector3(x - 0.3f, 0.72f, 0.815f), new Vector3(x + 0.3f, 1.36f, 0.84f));
        ChalkParts.Bar(r, Palm, new Vector3(x, 1.12f, 0.86f), new Vector3(x, 1.06f, 0.5f), 0.09f);
        r.Box(Old, new Vector3(x - 0.65f, -0.1f, 0.06f), new Vector3(x + 0.65f, 0.22f, 0.86f));
        foreach (float a in new[] { x - 0.65f, x + 0.51f }) r.Box(Block, new Vector3(a, 0.22f, 0.06f), new Vector3(a + 0.14f, 0.55f, 0.86f));
        r.Box(Block, new Vector3(x - 0.51f, 0.22f, 0.06f), new Vector3(x + 0.51f, 0.55f, 0.2f));
        p.Pool(new Vector3(x, 0.46f, 0.52f), 1.02f, 0.64f).Fall(new Vector3(x, 1.03f, 0.49f), new Vector3(x, 0.46f, 0.44f), 0.07f).Solid(x - 0.65f, 0f, 0.06f, x + 0.65f, 0.55f, 0.86f).Solid(0f, 0f, 0.86f, w, 1.9f, 1.35f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float top = 2.3f;
        Stuff.Booth(p, trade, seed, top, (lo, hi, along) => r.Box(Block, lo - (along ? new Vector3(0f, 0f, 0.06f) : new Vector3(0.06f, 0f, 0f)), hi + (along ? new Vector3(0f, 0f, 0.06f) : new Vector3(0.06f, 0f, 0f))));
        r.Box(Old, new Vector3(0.08f, top, 0.2f), new Vector3(w - 0.08f, top + 0.14f, d));
        foreach (float x in new[] { 0.08f, w - 0.24f }) r.Box(Block, new Vector3(x, top + 0.14f, 0.2f), new Vector3(x + 0.16f, top + 0.42f, d));
        r.Box(Block, new Vector3(0.24f, top + 0.14f, d - 0.16f), new Vector3(w - 0.24f, top + 0.42f, d));
        r.Box(Rose, new Vector3(0.05f, top - 0.1f, 0.17f), new Vector3(w - 0.05f, top - 0.02f, d + 0.03f));
        foreach (float x in new[] { 0f, w }) ChalkParts.Bar(r, Palm, new Vector3(x, -0.2f, -1.15f), new Vector3(x, 2.1f, -1.2f), 0.08f);
        new Grown(r).Leaf(6, 3, (i, j) => new Vector3(Mathf.Lerp(-0.08f, w + 0.08f, i / 6f), Mathf.Lerp(top + 0.12f, 2.02f, j / 3f) - 0.14f * Mathf.Sin(Mathf.PI * i / 6f), Mathf.Lerp(0.25f, -1.25f, j / 3f)), seed % 2 == 0 ? Pink : Deep);
        foreach (float x in new[] { 0.55f, w - 0.55f }) r.Box(CityLooks.Opening, new Vector3(x - 0.12f, 1.6f, d - 0.24f), new Vector3(x + 0.12f, 1.9f, d - 0.22f));
    }
}
