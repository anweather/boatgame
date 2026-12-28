using UnityEngine;
using static SquareForms;

// The town in the caps' squares' own things (#1790): dew caught on three broad caps, one under another, and let fall from their rims into a bowl of tuff; one cap that drips over a basin; a booth in a stalk with its cap for a roof; young caps in a ring of tuff for shade, a broad one with shelves grown round it to sit on.
public static class CapSquares
{
    const string Flesh = "cap.capflesh", Skin = "cap.capskin", Young = "cap.youngskin", Old = "cap.oldskin", Shelf = "cap.shelf", Moss = "cap.glowmoss", Tuff = "cap.tuff", Lilac = "cap.lilac";

    public static readonly SquareStuff Stuff = new()
    {
        city = "cap", stall = "parasol stall", bench = "shelf bench", lamp = "glow post", post = Flesh, board = Shelf, stone = Tuff, rock = Tuff, pale = Flesh, clay = CityLooks.CapBrown, weave = CityLooks.Mat, rim = Shelf,
        dyes = new[] { Lilac, "cap.dye", CityLooks.Linen, CityLooks.Saffron }, trades = new[] { "cloth", "jars", "heaps", "bread" }, kiosks = new[] { "bread", "jars", "cloth" },
        fountain = Fountain, wallFountain = Drip, tree = (p, s) => { Ring(p.recipe, Middle(p.recipe), 0.78f, 0.24f, -0.1f, 0.26f, 9, k => k % 3 == 0 ? Moss : Tuff); Cap(p.recipe, Middle(p.recipe), 2.7f + 0.6f * U(s, 1), 1.35f, 0.17f, s); Cap(p.recipe, Middle(p.recipe) + new Vector3(0.42f, 0f, 0.3f), 1.3f, 0.6f, 0.09f, s + 1); SquareStuff.Shade(p, 0.9f, 0.26f); },
        treeBench = Seats, kiosk = Kiosk,
    };

    static void Cap(KitRecipe r, Vector3 foot, float tall, float reach, float stalk, int seed, string skin = null)
    {
        skin ??= seed % 3 == 0 ? Young : seed % 3 == 1 ? Skin : Old;
        Turned(r, foot, 9, (_, _) => Flesh, (-0.1f, stalk * 1.6f), (tall * 0.12f, stalk * 1.15f), (tall * 0.6f, stalk * 0.85f), (tall * 0.86f, stalk * 1.1f));
        float high = reach * 0.55f;
        Turned(r, foot, 14, (i, j) => j switch { 0 => CityLooks.CapGill, 1 => CityLooks.CapRim, _ => skin }, (tall * 0.84f, stalk), (tall * 0.8f, reach * 0.96f), (tall * 0.84f, reach), (tall * 0.84f + high * 0.45f, reach * 0.86f), (tall * 0.84f + high * 0.8f, reach * 0.55f), (tall * 0.84f + high, 0.02f));
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Turned(r, m, 18, (_, _) => Tuff, (-0.1f, 2.45f), (0.3f, 2.5f), (0.56f, 2.3f), (0.56f, 2.02f), (0.2f, 1.7f), (0.18f, 0.05f));
        (Vector3 at, float tall, float reach)[] caps = { (new Vector3(0.1f, 0.1f, 0.25f), 2.9f, 1.35f), (new Vector3(-1f, 0.1f, -0.45f), 1.75f, 0.85f), (new Vector3(0.85f, 0.1f, -0.75f), 1.25f, 0.62f) };
        for (int k = 0; k < 3; k++)
        {
            var (at, tall, reach) = caps[k];
            Cap(r, m + at, tall, reach, 0.16f - 0.03f * k, seed + k);
            for (int q = 0; q < 5 - k; q++)
            {
                float a = q * 6.2832f / (5 - k) + k;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * reach * 0.97f;
                if (new Vector2(at.x + way.x, at.z + way.z).magnitude > 1.85f) continue;
                p.Fall(m + at + way + Vector3.up * tall * 0.81f, m + at + way * 1.03f + Vector3.up * (0.46f - at.y), 0.06f);
            }
        }
        p.Pool(m + Vector3.up * 0.46f, 3.9f, 3.9f, true);
        for (int k = 0; k < 9; k++)
        {
            float a = k * 0.698f + U(seed, 60 + k), high = 0.1f + 0.34f * U(seed, 70 + k);
            r.Add(SolidShape.Dome, Moss, m + new Vector3(Mathf.Cos(a) * 2.46f, high, Mathf.Sin(a) * 2.46f), new Vector3(0.24f, 0.12f, 0.24f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, -70f));
        }
        SquareStuff.Basin(p, 2.45f, 0.56f);
    }

    static void Drip(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, 0.55f);
        Turned(r, m, 12, (_, _) => Tuff, (-0.1f, 0.3f), (0.3f, 0.26f), (0.5f, 0.6f), (0.68f, 0.66f), (0.68f, 0.54f), (0.5f, 0.3f), (0.48f, 0.02f));
        Cap(r, m + new Vector3(0.1f, 0f, 0.75f), 2.3f, 0.95f, 0.15f, seed);
        p.Pool(m + Vector3.up * 0.6f, 1f, 1f, true);
        foreach (float x in new[] { -0.22f, 0.2f }) p.Fall(m + new Vector3(x + 0.1f, 1.88f, -0.16f), m + new Vector3(x + 0.1f, 0.6f, -0.16f), 0.05f);
        p.Solid(m.x - 0.6f, 0f, 0f, m.x + 0.6f, 0.68f, 1.1f).Solid(m.x - 0.1f, 0f, 1.1f, m.x + 0.3f, 1.8f, 1.5f);
    }

    static void Seats(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Cap(r, m, 3.3f + 0.4f * U(seed, 1), 2.2f, 0.36f, seed);
        Turned(r, m, 12, (_, _) => Tuff, (-0.1f, 0.95f), (0.2f, 0.9f), (0.32f, 0.5f));
        for (int k = 0; k < 6; k++)
        {
            var by = Quaternion.Euler(0f, k * 60f, 0f);
            r.Add(SolidShape.Dome, k % 2 == 0 ? Shelf : CityLooks.CapBrown, m + by * new Vector3(0f, 0.4f, 1.12f), new Vector3(1.12f, 0.16f, 0.72f), by);
            r.Add(SolidShape.Round, Tuff, m + by * new Vector3(0f, 0.14f, 1.05f), new Vector3(0.4f, 0.4f, 0.4f), by);
        }
        SquareStuff.Shade(p, 1.45f, 0.47f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, round = 1.2f;
        var m = new Vector3(w * 0.5f, 0f, r.depth * 0.5f + 0.1f);
        const int sides = 16;
        Vector3 At(int i, float y, float by) => m + new Vector3(Mathf.Sin(Mathf.PI * 2f * i / sides) * by, y, -Mathf.Cos(Mathf.PI * 2f * i / sides) * by);
        bool Window(int i) => i is 14 or 15 or 0 or 1;
        bool Door(int i) => i is 7 or 8;
        foreach (bool inner in new[] { false, true })
            new Grown(r).Sheet(sides, 4, (i, j) => At(i, new[] { -0.1f, 0.98f, 1.95f, 2.2f, 2.5f }[j], round * new[] { 1.12f, 1f, 0.95f, 0.98f, 1.06f }[j] - (inner ? 0.1f : 0f)), (i, j) => (i * 3 + j) % 7 == 0 ? CityLooks.CapFoot : Flesh, true, inner, (i, j) => j == 1 && Window(i) || j < 2 && Door(i));
        r.Box(Shelf, new Vector3(m.x - 0.95f, 0.96f, 0.02f), new Vector3(m.x + 0.95f, 1.05f, 0.62f));
        Stuff.Wares(p, trade, m.x - 0.88f, m.x + 0.88f, 1.05f, 0.3f, seed);
        Turned(r, m, 18, (i, j) => j == 0 ? CityLooks.CapGill : j == 1 ? CityLooks.CapRim : seed % 2 == 0 ? Skin : Old, (2.45f, 0.9f), (2.28f, 1.85f), (2.36f, 1.92f), (2.8f, 1.66f), (3.2f, 1f), (3.38f, 0.02f));
        p.Solid(m.x - 1f, 0f, 0f, m.x + 1f, 1.05f, 0.62f).Solid(m.x - 1.25f, 0f, 0.6f, m.x - 1.05f, 2.2f, 2.1f).Solid(m.x + 1.05f, 0f, 0.6f, m.x + 1.25f, 2.2f, 2.1f);
    }
}
