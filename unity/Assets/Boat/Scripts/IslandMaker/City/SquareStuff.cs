using System;
using UnityEngine;
using static SquareForms;

// What a city says of itself for its squares' things (#1790): the stuffs it builds in, the names of its own stall, seat, trough and lamp, what it sells, and how it makes its fountain, its spout, its kiosk and its shade. Make hands each thing to the right one: a city's own street piece where it has one, with goods laid on its board, else the city's own drawing.
public sealed class SquareStuff
{
    public string city, stall, bench, trough, lamp, post, board, stone, pale, clay, weave, rim, rock;
    public string[] dyes, trades, kiosks;
    public Action<SquarePiece, int> fountain, wallFountain, tree, treeBench;
    public Action<SquarePiece, string, int> kiosk;
    public Action<KitRecipe, int> awning;

    public bool piped;

    public SquareKit Kit => new(Make) { rows = false, without = piped ? new[] { SquareKind.Hall, SquareKind.Pen, SquareKind.HandCart } : new[] { SquareKind.Hall, SquareKind.Pen, SquareKind.HandCart, SquareKind.Pipe } };

    string Sold(string word, string[] of)
    {
        int k = Mathf.Max(Array.IndexOf(SquareLaying.Trades, word), Array.IndexOf(SquareLaying.KioskTrades, word));
        return of[Mathf.Max(0, k) % of.Length];
    }

    SquarePiece Make(in SquareThing t)
    {
        var r = new KitRecipe(city, t.kind, BuildingRole.Furniture, true, t.on.wide, t.on.deep, t.seed, new KitVariant(t.seed));
        r.Begin(KitPart.Footing, stone);
        var p = new SquarePiece(r);
        switch (t.kind)
        {
            case SquareKind.Fountain: fountain(p, t.seed); break;
            case SquareKind.WallFountain: wallFountain(p, t.seed); break;
            case SquareKind.Kiosk:
                kiosk(p, Sold(t.word, kiosks), t.seed);
                if (t.late) Lantern(p);
                break;
            case SquareKind.Tree: tree(p, t.seed); break;
            case SquareKind.TreeBench: treeBench(p, t.seed); break;
            case SquareKind.ClothStall: ClothStall(p, Sold(t.word, trades), t.shut, t.seed); break;
            case SquareKind.WallBench: Own(p, bench, 0.5f); break;
            case SquareKind.Trough when trough != null: Own(p, trough, 0.6f); break;
            case SquareKind.Lamp when lamp != null:
                Own(p, lamp, 1.8f);
                p.Lamp(new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f) + (KitBuildings.FlameOf(KitBuildings.City(city), lamp) ?? Vector3.up));
                break;
            case SquareKind.Table: Table(p, new[] { board, post }, post, stone, clay, pale, t.seed); break;
            case SquareKind.Notices: Notices(p, t.seed); break;
            case SquareKind.GoodsBeside: GoodsBeside(p, t.seed); break;
            case SquareKind.Pipe: Pipe(p); break;
            default: return null;
        }
        return p;
    }

    static void Lantern(SquarePiece p)
    {
        var r = p.recipe;
        var at = new Vector3(r.frontage * 0.5f, 1.72f, 0.75f);
        ChalkParts.Bar(r, CityLooks.Rope, at + Vector3.up * 0.4f, at + Vector3.up * 0.12f, 0.02f);
        r.Add(SolidShape.Round, CityLooks.OiledLamp, at, new Vector3(0.2f, 0.22f, 0.2f), Quaternion.identity);
        p.Lamp(at);
    }

    KitRecipe Own(SquarePiece p, string piece, float solid)
    {
        var r = p.recipe;
        var own = KitBuildings.Furniture(city, piece, r.seed);
        if (own == null) return null;
        r.Place(own, r.frontage * 0.5f, r.depth * 0.5f, 0f, 0f);
        float x = (r.frontage - own.frontage) * 0.5f, z = (r.depth - own.depth) * 0.5f;
        if (solid > 0f) p.Solid(x + 0.1f, 0f, z + 0.05f, x + own.frontage - 0.1f, solid, z + own.depth - 0.05f);
        return own;
    }

    void ClothStall(SquarePiece p, string trade, bool shut, int seed)
    {
        var own = KitBuildings.Furniture(city, stall, p.recipe.seed);
        if (own == null) return;
        var r = p.recipe;
        int many = Mathf.Max(1, Mathf.FloorToInt((r.frontage + 0.1f) / own.frontage));
        float high = Counter(own, out float x0, out float x1, out float z), dz = (r.depth - own.depth) * 0.5f, each = r.frontage / many;
        for (int k = 0; k < many; k++)
        {
            float dx = each * (k + 0.5f) - own.frontage * 0.5f;
            r.Place(own, each * (k + 0.5f), r.depth * 0.5f, 0f, 0f);
            p.Solid(dx + 0.1f, 0f, dz + 0.05f, dx + own.frontage - 0.1f, Mathf.Max(0.5f, high), dz + Mathf.Min(own.depth, 1.1f));
            if (shut) Covered(r, dx + x0, dx + x1, high, dz + z, seed + k);
            else Wares(p, trade, dx + x0, dx + x1, high, dz + z, seed + k * 7);
        }
        awning?.Invoke(r, seed);
    }

    void Covered(KitRecipe r, float x0, float x1, float y, float z, int seed) => new Grown(r).Sheet(7, 4, (i, j) =>
    {
        float lump = 0.12f + 0.13f * U(seed, 60 + i * 3 + j);
        return new Vector3(Mathf.Lerp(x0 - 0.05f, x1 + 0.05f, i / 7f), j is 0 or 4 ? y - 0.22f : y + (j == 2 ? lump : 0.04f), z + new[] { -0.4f, -0.36f, 0f, 0.36f, 0.4f }[j]);
    }, (_, _) => CityLooks.SackCloth, false, true);

    public void Wares(SquarePiece p, string trade, float x0, float x1, float y, float z, int seed) => p.Goods(y, () => Laid(p.recipe, trade, x0, x1, y, z, seed));

    void Laid(KitRecipe r, string trade, float x0, float x1, float y, float z, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole };
        float step = trade switch { "fish" => 0.18f, "eggs" => 0.44f, "cloth" => 0.38f, "blades" => 0.2f, _ => 0.33f };
        int k = 0;
        for (float x = x0 + step * 0.5f; x < x1 - step * 0.3f; x += step, k++)
        {
            if (U(seed, 900 + k) < 0.12f) continue;
            float u = U(seed, 930 + k);
            var at = new Vector3(x, y, z + 0.08f * (u - 0.5f));
            switch (trade)
            {
                case "fish": Fish(r, at, 0.34f + 0.12f * u, 16f * (u - 0.5f)); break;
                case "eggs":
                    SmallThings.Basket(g, at, 0.38f, 0.14f, weave, rim, weave);
                    for (int e = 0; e < 5; e++) r.Add(SolidShape.Dome, e % 2 == 0 ? pale : CityLooks.Limewash, at + new Vector3(0.09f * Mathf.Cos(e * 1.257f), 0.23f, 0.09f * Mathf.Sin(e * 1.257f)), new Vector3(0.08f, 0.1f, 0.08f), Quaternion.identity);
                    break;
                case "cloth":
                    for (int f = 0; f < 1 + k % 3; f++) r.Add(SolidShape.Box, dyes[(k + f + seed) % dyes.Length], at + Vector3.up * (0.045f + 0.085f * f), new Vector3(0.32f, 0.08f, 0.4f), Quaternion.Euler(0f, 9f * (u - 0.5f), 0f));
                    break;
                case "jars": SmallThings.Jar(g, at, 0.2f + 0.08f * u, 0.22f + 0.2f * u, k % 2 == 0 ? clay : pale, k % 3 == 0 ? board : null, k % 3 == 1 ? dyes[0] : null); break;
                case "blades":
                    r.Add(SolidShape.Pyramid, stone, at + Vector3.up * 0.015f, new Vector3(0.09f, 0.3f + 0.1f * u, 0.03f), Quaternion.Euler(90f, 20f * (u - 0.5f), 0f));
                    break;
                case "heaps": r.Add(SolidShape.Cone, k % 3 == 1 ? dyes[0] : pale, at + Vector3.up * (0.11f + 0.03f * u), new Vector3(0.34f, 0.22f + 0.06f * u, 0.34f), Quaternion.identity); break;
                case "bundles":
                    r.Add(SolidShape.Round, weave, at + Vector3.up * 0.09f, new Vector3(0.18f, 0.46f, 0.18f), Quaternion.Euler(90f, 12f * (u - 0.5f), 0f));
                    r.Add(SolidShape.Round, CityLooks.Rope, at + Vector3.up * 0.09f, new Vector3(0.2f, 0.05f, 0.2f), Quaternion.Euler(90f, 12f * (u - 0.5f), 0f));
                    break;
                case "bread": SmallThings.Loaf(g, at, new Vector3(0.26f, 0.13f, 0.28f), k % 2 == 0 ? CityLooks.BreadCrust : CityLooks.OchreBoard, 40f * u, CityLooks.Linen); break;
                case "rope": SmallThings.Coil(g, at, 0.15f, 3, 0.045f, k % 2 == 0 ? CityLooks.Rope : CityLooks.OldRope); break;
                default:
                    SmallThings.Basket(g, at, 0.3f, 0.14f, weave, rim, dyes[k % dyes.Length]);
                    break;
            }
        }
    }

    void GoodsBeside(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var g = new Grown(r) { shown = GrownShown.Whole };
        if (seed % 2 == 0) for (int k = 0; k < 4; k++) SmallThings.Jar(g, new Vector3(0.35f + 0.5f * (k % 2), 0f, 0.3f + 0.45f * (k / 2)), 0.36f, 0.4f + 0.2f * U(seed, k), k % 2 == 0 ? clay : pale, k == 1 ? board : null);
        else
        {
            SmallThings.Basket(g, new Vector3(0.4f, 0f, 0.4f), 0.52f, 0.4f, weave, rim, dyes[0]);
            SmallThings.Basket(g, new Vector3(1f, 0f, 0.55f), 0.46f, 0.34f, weave, rim);
            SmallThings.Sack(g, new Vector3(0.6f, 0f, 0.95f), 0.5f, 0.42f, 0.6f, CityLooks.SackCloth, CityLooks.Rope, 20f, seed);
        }
        p.Solid(0.15f, 0f, 0.15f, 1.3f, 0.6f, 1f);
    }

    void Notices(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage;
        foreach (float x in new[] { 0.12f, w - 0.12f }) ChalkParts.Bar(r, post, new Vector3(x, -0.2f, 0.26f), new Vector3(x + 0.04f * (U(seed, 1) - 0.5f), 1.95f, 0.26f), 0.12f);
        r.Box(board, new Vector3(0.1f, 0.95f, 0.22f), new Vector3(w - 0.1f, 1.75f, 0.28f));
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, k % 2 == 0 ? CityLooks.Linen : dyes[k % dyes.Length], new Vector3(0.28f + 0.18f * k, 1.15f + 0.42f * U(seed, 10 + k), 0.212f - 0.002f * k), new Vector3(0.19f, 0.25f, 0.008f), Quaternion.Euler(0f, 0f, 16f * (U(seed, 20 + k) - 0.5f)));
        p.Solid(0.02f, 0f, 0.15f, w - 0.02f, 1.9f, 0.36f);
    }

    void Pipe(SquarePiece p)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        foreach (float x in new[] { 0f, w - 0.13f }) r.Box((r.seed + (x > 0f ? 1 : 0)) % 2 == 0 ? stone : pale, new Vector3(x, -0.1f, 0.006f), new Vector3(x + 0.13f, 0.05f, d - 0.006f));
        r.Box(stone, new Vector3(0.13f, -0.1f, 0f), new Vector3(w - 0.13f, 0.022f, d));
        p.Pool(new Vector3(w * 0.5f, 0.036f, d * 0.5f), w - 0.26f, d);
    }

    public void Booth(SquarePiece p, string trade, int seed, float top, Action<Vector3, Vector3, bool> wall, bool raised = false)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth, x0 = 0.2f, x1 = w - 0.2f, z0 = 0.35f, z1 = d - 0.15f, y = raised ? 0.3f : 0f;
        const float sill = 0.98f, way = 1f;
        if (raised) r.Box(board, new Vector3(x0 - 0.2f, y - 0.1f, z0 - 0.1f), new Vector3(x1 + 0.2f, y, z1 + 0.2f));
        foreach (float x in new[] { x0, x1 })
            foreach (float z in new[] { z0, z1 }) ChalkParts.Bar(r, post, new Vector3(x, -0.3f, z), new Vector3(x, top, z), 0.15f);
        wall(new Vector3(x0, y, z1 - 0.05f), new Vector3(x1 - way, top, z1 + 0.04f), true);
        wall(new Vector3(x0 - 0.04f, y, z0), new Vector3(x0 + 0.05f, top, z1), false);
        wall(new Vector3(x1 - 0.05f, y, z0), new Vector3(x1 + 0.04f, top, z1), false);
        wall(new Vector3(x0, y, z0 - 0.04f), new Vector3(x1, sill, z0 + 0.05f), true);
        r.Box(board, new Vector3(x0 - 0.06f, sill, z0 - 0.38f), new Vector3(x1 + 0.06f, sill + 0.07f, z0 + 0.3f));
        ChalkParts.Bar(r, post, new Vector3(x0, top - 0.08f, z0), new Vector3(x1, top - 0.08f, z0), 0.12f);
        Wares(p, trade, x0 + 0.08f, x1 - 0.08f, sill + 0.07f, z0 - 0.05f, seed);
        if (trade == "fish") for (int k = 0; k < 6; k++) Fish(r, new Vector3(x0 + 0.35f + 0.38f * k, top - 0.3f, z0 + 0.2f), 0.3f, 90f, true);
        p.Solid(x0 - 0.1f, 0f, z0 - 0.35f, x1 + 0.1f, 1.05f, z0 + 0.3f).Solid(x0 - 0.05f, 0f, z0 + 0.3f, x0 + 0.06f, 2.1f, z1).Solid(x1 - 0.06f, 0f, z0 + 0.3f, x1 + 0.05f, 2.1f, z1).Solid(x0, 0f, z1 - 0.06f, x1 - way, 2.1f, z1 + 0.04f);
    }

    public static void Basin(SquarePiece p, float round, float high)
    {
        var m = Middle(p.recipe);
        float s = round * 0.72f;
        p.Solid(m.x - round, 0f, m.z - round * 0.42f, m.x + round, high, m.z + round * 0.42f).Solid(m.x - round * 0.42f, 0f, m.z - round, m.x + round * 0.42f, high, m.z + round).Solid(m.x - s, 0f, m.z - s, m.x + s, high, m.z + s);
    }

    public static void Shade(SquarePiece p, float round, float high)
    {
        Basin(p, round, high);
        var m = Middle(p.recipe);
        p.Solid(m.x - 0.2f, 0f, m.z - 0.2f, m.x + 0.2f, 2.6f, m.z + 0.2f);
    }
}
