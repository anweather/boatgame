using System;
using UnityEngine;

// What stands in the chalk city's squares (#1790), made of its own flint, chalk, sarsen, oak and straw: the fountain and the spout in a wall, three kiosks, stalls under dyed wool with goods on them, seats, trees in a ring of stone, the trough, the notice post, and the houses over a covered walk that close the market. No two in a row alike: each reads its own seed.
public static partial class ChalkSquares
{
    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron, Wool = ChalkParts.Wool, Straw = ChalkParts.Straw, Rope = ChalkParts.Rope, OldChalk = CityLooks.OldChalk, Wet = CityLooks.GreyChalk;
    static readonly string[] Dyes = { ChalkParts.Blue, ChalkParts.Gold, ChalkParts.Rose, ChalkParts.Linen, ChalkParts.PaleBlue, Wool };

    static float U(int seed, int k) => Seeded.Unit(seed, k, 1790);

    static int Of(int seed, int k, int many) => Mathf.Min(many - 1, Mathf.FloorToInt(U(seed, k) * many));

    public static SquarePiece Make(in SquareThing t)
    {
        float w = t.on.wide, d = t.on.deep;
        var r = new KitRecipe(ChalkKit.Id, t.kind, BuildingRole.Furniture, true, w, d, t.seed);
        r.Begin(KitPart.Footing, Sarsen);
        var p = new SquarePiece(r);
        switch (t.kind)
        {
            case SquareKind.Fountain: Fountain(p, t.seed); break;
            case SquareKind.WallFountain: WallFountain(p, t.seed); break;
            case SquareKind.Kiosk: Kiosk(p, t.word, t.seed); break;
            case SquareKind.Stall: Stall(p, t.word, t.shut, t.seed); break;
            case SquareKind.TreeBench: TreeBench(p, t.seed); break;
            case SquareKind.WallBench: WallBench(p, t.seed); break;
            case SquareKind.Tree: Tree(p, t.seed); break;
            case SquareKind.Trough: Trough(p, t.seed); break;
            case SquareKind.Notices: Notices(p, t.seed); break;
            case SquareKind.Lamp: Lamp(p); break;
            case SquareKind.Goods: Goods(p, t.word, t.seed); break;
            case SquareKind.Row: Row(p, t.word != null, t.seed); break;
            case SquareKind.Arch: Arch(p, t.seed); break;
            case SquareKind.Hall: Hall(p, t.seed); break;
            case SquareKind.Pipe: Pipe(p); break;
            case SquareKind.Pen: Pen(p, t.seed); break;
            default: return null;
        }
        return p.Restyled(look => look == Straw || look == CityLooks.HomeStraw ? ChalkCityParts.RoofStraw : look == CityLooks.OldThatch ? CityLooks.HomeThatch : look);
    }

    static void Ring(KitRecipe r, Vector3 middle, float round, float thick, float low, float high, int sides, Func<int, string> look, float turn = 0f)
    {
        float each = 2f * (round + thick * 0.5f) * Mathf.Tan(Mathf.PI / sides);
        for (int k = 0; k < sides; k++)
        {
            float a = turn + k * 360f / sides;
            var by = Quaternion.Euler(0f, a, 0f);
            r.Add(SolidShape.Box, look(k), middle + by * new Vector3(0f, (low + high) * 0.5f + 0.004f * (k % 2), round), new Vector3(each, high - low, thick), by);
        }
    }

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        const int sides = 8;
        r.Add(SolidShape.Smooth, Sarsen, m + Vector3.up * 0.04f, new Vector3(5.5f, 0.2f, 5.5f), Quaternion.identity);
        Ring(r, m, 2.02f, 0.34f, 0.1f, 0.62f, sides, k => k % 2 == 0 ? White : OldChalk);
        Ring(r, m, 2.04f, 0.4f, 0.28f, 0.4f, sides, _ => Flint);
        Ring(r, m, 2.02f, 0.5f, 0.6f, 0.72f, sides, _ => Sarsen);
        r.Add(SolidShape.Smooth, Wet, m + Vector3.up * 0.2f, new Vector3(3.9f, 0.12f, 3.9f), Quaternion.identity);
        r.Add(SolidShape.Box, Sarsen, m + Vector3.up * 0.45f, new Vector3(0.92f, 0.7f, 0.92f), Quaternion.Euler(0f, 22.5f, 0f));
        r.Add(SolidShape.Smooth, White, m + Vector3.up * 1.2f, new Vector3(0.52f, 0.9f, 0.52f), Quaternion.identity);
        r.Add(SolidShape.Smooth, Flint, m + Vector3.up * 1.14f, new Vector3(0.58f, 0.16f, 0.58f), Quaternion.identity);
        new Grown(r).Sheet(12, 5, (i, j) =>
        {
            float a = Mathf.PI * 2f * i / 12f;
            var (y, w) = new[] { (1.52f, 0.2f), (1.6f, 0.62f), (1.76f, 0.86f), (1.78f, 0.76f), (1.7f, 0.6f), (1.68f, 0.2f) }[j];
            return m + new Vector3(Mathf.Cos(a) * w, y, Mathf.Sin(a) * w);
        }, (_, j) => j == 2 ? Sarsen : White, true);
        r.Add(SolidShape.Smooth, White, m + Vector3.up * 2f, new Vector3(0.3f, 0.7f, 0.3f), Quaternion.identity);
        r.Add(SolidShape.Dome, Sarsen, m + Vector3.up * 2.44f, new Vector3(0.46f, 0.24f, 0.46f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            var by = Quaternion.Euler(0f, 45f + 90f * k, 0f);
            ChalkParts.Slat(r, Sarsen, m + by * new Vector3(0f, 1.74f, 0.62f), m + by * new Vector3(0f, 1.7f, 1f), 0.2f, 0.07f, Vector3.up);
            p.Fall(m + by * new Vector3(0f, 1.73f, 0.98f), m + by * new Vector3(0f, 0.5f, 1.34f), 0.15f);
        }
        p.Pool(m + Vector3.up * 0.5f, 3.72f, 3.72f, true);
        p.Pool(m + Vector3.up * 1.74f, 1.5f, 1.5f, true);
        Bucket(r, m + new Vector3(2.5f, 0.12f, 0.7f), 0.36f, 12f);
        Bucket(r, m + Quaternion.Euler(0f, 214f + 20f * U(seed, 1), 0f) * new Vector3(0f, 0.72f, 2.02f), 0.32f, -20f);
        p.Solid(m.x - 2.25f, 0f, m.z - 0.95f, m.x + 2.25f, 0.72f, m.z + 0.95f).Solid(m.x - 0.95f, 0f, m.z - 2.25f, m.x + 0.95f, 0.72f, m.z + 2.25f).Solid(m.x - 1.65f, 0f, m.z - 1.65f, m.x + 1.65f, 0.72f, m.z + 1.65f).Solid(m.x - 0.45f, 0f, m.z - 0.45f, m.x + 0.45f, 2.4f, m.z + 0.45f);
    }

    static void Bucket(KitRecipe r, Vector3 at, float wide, float turn)
    {
        SmallThings.Barrel(new Grown(r) { shown = GrownShown.Whole }, at, wide, wide * 1.02f, Oak, Iron, CityLooks.Opening);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 On(float x, float y) => at + by * new Vector3(x * wide * 0.44f, y * wide, 0f);
        new Grown(r) { shown = GrownShown.Whole }.Tube(new[] { On(-1f, 0.95f), On(-0.75f, 1.35f), On(0f, 1.52f), On(0.75f, 1.35f), On(1f, 0.95f) }, _ => 0.014f, 4, (_, _) => Rope);
    }

    static void WallFountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, x = w * 0.5f;
        r.Box(Sarsen, new Vector3(0f, -0.2f, 0.66f), new Vector3(w, 0.4f, 1.46f));
        r.Box(White, new Vector3(0.12f, 0.4f, 0.78f), new Vector3(w - 0.12f, 1.75f, 1.34f));
        for (int k = 0; k < 3; k++) r.Box(Flint, new Vector3(0.1f, 0.62f + 0.42f * k, 0.76f), new Vector3(w - 0.1f, 0.74f + 0.42f * k, 1.36f));
        r.Add(SolidShape.Prism, Sarsen, new Vector3(x, 1.97f, 1.06f), new Vector3(w + 0.16f, 0.46f, 0.84f), Quaternion.identity);
        r.Box(OldChalk, new Vector3(x - 0.34f, 0.8f, 0.7f), new Vector3(x + 0.34f, 1.46f, 0.8f));
        r.Add(SolidShape.Dome, White, new Vector3(x, 1.16f, 0.68f), new Vector3(0.34f, 0.3f, 0.34f), Quaternion.Euler(-90f, 0f, 0f));
        ChalkParts.Bar(r, Iron, new Vector3(x, 1.1f, 0.66f), new Vector3(x, 1.06f, 0.42f), 0.07f);
        r.Box(Sarsen, new Vector3(0.1f, -0.2f, -0.02f), new Vector3(w - 0.1f, 0.6f, 0.13f));
        foreach (float a in new[] { 0.1f, w - 0.25f }) r.Box(Sarsen, new Vector3(a, -0.2f, 0.13f), new Vector3(a + 0.15f, 0.6f, 0.66f));
        r.Box(Wet, new Vector3(0.25f, 0f, 0.13f), new Vector3(w - 0.25f, 0.16f, 0.66f));
        p.Pool(new Vector3(x, 0.5f, 0.4f), w - 0.5f, 0.54f).Fall(new Vector3(x, 1.05f, 0.41f), new Vector3(x, 0.5f, 0.34f), 0.07f);
        Bucket(r, new Vector3(U(seed, 1) < 0.5f ? 0.3f : w - 0.3f, 0f, -0.3f), 0.34f, 30f * U(seed, 2));
        p.Solid(0f, 0f, 0f, w, 0.6f, 0.66f).Solid(0f, 0f, 0.66f, w, 2f, 1.46f);
    }

    static void Crown(KitRecipe r, Vector3 foot, float tall, float reach, int seed)
    {
        var g = new Grown(r);
        float lean = 0.3f * (U(seed, 1) - 0.5f);
        var head = foot + new Vector3(lean, tall * 0.62f, 0.2f * (U(seed, 2) - 0.5f));
        g.Tube(new[] { foot + Vector3.down * 0.1f, foot + new Vector3(lean * 0.2f, tall * 0.2f, 0f), foot + new Vector3(lean * 0.75f, tall * 0.42f, 0.04f), head }, t => Mathf.Lerp(0.2f, 0.09f, t), 7, (_, _) => CityLooks.TreeBark, (a, t) => 1f + (t < 0.1f ? 0.35f : 0.06f) * Mathf.Sin(a * 3f + seed));
        for (int k = 0; k < 7; k++)
        {
            float a = k * 1.047f + U(seed, 10 + k), out_ = k == 6 ? 0.05f : reach * (0.3f + 0.1f * U(seed, 20 + k));
            var at = foot + new Vector3(lean + Mathf.Cos(a) * out_, tall * (k == 6 ? 0.8f : 0.58f + 0.12f * U(seed, 30 + k)), Mathf.Sin(a) * out_);
            float big = reach * (k == 6 ? 0.4f : 0.3f + 0.08f * U(seed, 40 + k));
            if (k < 6) g.Tube(new[] { Vector3.Lerp(foot, head, 0.6f), Vector3.Lerp(head, at, 0.6f), at }, t => Mathf.Lerp(0.08f, 0.03f, t), 5, (_, _) => CityLooks.TreeBark);
            Leafy(r, at, big, seed + k * 11);
        }
    }

    static void Leafy(KitRecipe r, Vector3 at, float big, int seed)
    {
        const int around = 7, up = 5;
        new Grown(r).Sheet(around, up, (i, j) =>
        {
            float a = Mathf.PI * 2f * (i % around + 0.5f * (j % 2)) / around, t = Mathf.PI * j / up, ring = Mathf.Sin(t), lump = 0.8f + 0.3f * U(seed, 50 + i % around * 7 + j);
            return at + new Vector3(Mathf.Cos(a) * ring * lump, -Mathf.Cos(t) * 0.78f * (j == 0 || j == up ? 0.9f : lump), Mathf.Sin(a) * ring * lump) * big;
        }, (i, j) => j == 0 ? CityLooks.LeafDeep : j >= 3 && (i + j) % 3 == 0 ? CityLooks.Leaf : CityLooks.Leafage, true);
        int leaves = Mathf.RoundToInt(52f * big + 26f);
        for (int k = 0; k < leaves; k++)
        {
            float a = Mathf.PI * 2f * U(seed, 100 + k), y = 2f * U(seed, 200 + k) - 1f, ring = Mathf.Sqrt(1f - y * y), size = 0.1f + 0.09f * U(seed, 300 + k);
            var way = new Vector3(Mathf.Cos(a) * ring, y * 0.8f, Mathf.Sin(a) * ring);
            Vector3 p = at + way * (big * (0.94f + 0.16f * U(seed, 400 + k))), n = (way + new Vector3(U(seed, 500 + k) - 0.5f, 0.4f, U(seed, 600 + k) - 0.5f)).normalized;
            var side = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var along = Vector3.Cross(n, side);
            ChalkParts.Quad(r, y > 0.25f && k % 2 == 0 ? CityLooks.LeafLight : k % 3 == 0 ? CityLooks.Leafage : CityLooks.Leaf, p - side * size, p + along * (size * 0.6f), p + side * size, p - along * (size * 0.6f), n, GrownShown.Whole);
        }
    }

    static void TreeBench(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        Ring(r, m, 1.18f, 0.5f, -0.1f, 0.4f, 8, k => k % 3 == 0 ? Sarsen : k % 3 == 1 ? White : OldChalk);
        Ring(r, m, 1.18f, 0.6f, 0.4f, 0.47f, 8, _ => Sarsen);
        r.Add(SolidShape.Smooth, CityLooks.EarthFloor, m + Vector3.up * 0.2f, new Vector3(1.95f, 0.36f, 1.95f), Quaternion.identity);
        Crown(r, m + Vector3.up * 0.3f, 5f + 0.8f * U(seed, 3), 3.1f, seed);
        for (int k = 0; k < 8; k += 2)
        {
            float a = k * 45f;
            var by = Quaternion.Euler(0f, a, 0f);
            r.Rest(m + by * new Vector3(0f, 0.47f, 1.2f), a, RestPose.Seat, 1);
        }
        p.Solid(m.x - 1.4f, 0f, m.z - 0.6f, m.x + 1.4f, 0.47f, m.z + 0.6f).Solid(m.x - 0.6f, 0f, m.z - 1.4f, m.x + 0.6f, 0.47f, m.z + 1.4f).Solid(m.x - 1f, 0f, m.z - 1f, m.x + 1f, 0.47f, m.z + 1f).Solid(m.x - 0.2f, 0f, m.z - 0.2f, m.x + 0.2f, 3f, m.z + 0.2f);
    }

    static void Tree(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        Ring(r, m, 0.78f, 0.24f, -0.1f, 0.22f + 0.05f * U(seed, 5), 7, k => k % 2 == 0 ? Sarsen : Flint, 20f * U(seed, 6));
        r.Add(SolidShape.Smooth, CityLooks.EarthFloor, m + Vector3.up * 0.06f, new Vector3(1.4f, 0.2f, 1.4f), Quaternion.identity);
        Crown(r, m + Vector3.up * 0.12f, 3.9f + 1f * U(seed, 3), 2.3f, seed);
        p.Solid(m.x - 0.85f, 0f, m.z - 0.85f, m.x + 0.85f, 0.25f, m.z + 0.85f).Solid(m.x - 0.18f, 0f, m.z - 0.18f, m.x + 0.18f, 3f, m.z + 0.18f);
    }

    static void WallBench(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        if (U(seed, 1) < 0.5f)
        {
            SmallThings.Bench(r, new Vector3(w * 0.5f, 0f, d * 0.4f), 0f, w, Oak, Dark, U(seed, 2) < 0.5f ? Oak : Grey, 0.46f);
        }
        else
        {
            foreach (float x in new[] { 0.12f, w - 0.52f }) r.Box(Sarsen, new Vector3(x, -0.12f, 0.06f), new Vector3(x + 0.4f, 0.39f, d - 0.04f));
            r.Box(U(seed, 3) < 0.5f ? Sarsen : Oak, new Vector3(0f, 0.39f, 0.02f), new Vector3(w, 0.48f, d));
        }
        r.Rest(new Vector3(w * 0.5f, 0.47f, d * 0.4f), 180f, RestPose.Seat, 2);
        p.Solid(0f, 0f, 0f, w, 0.47f, d);
    }

    static void Trough(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        foreach (float x in new[] { 0.25f, w - 0.6f }) r.Box(Sarsen, new Vector3(x, -0.15f, 0.08f), new Vector3(x + 0.35f, 0.2f, d - 0.08f));
        foreach (float z in new[] { 0f, d - 0.14f }) r.Box(Sarsen, new Vector3(0f, 0.18f, z), new Vector3(w, 0.66f, z + 0.14f));
        foreach (float x in new[] { 0f, w - 0.17f }) r.Box(Sarsen, new Vector3(x, 0.18f, 0.14f), new Vector3(x + 0.17f, 0.66f, d - 0.14f));
        r.Box(Wet, new Vector3(0.17f, 0.18f, 0.14f), new Vector3(w - 0.17f, 0.28f, d - 0.14f));
        ChalkParts.Bar(r, Oak, new Vector3(w + 0.12f, -0.2f, d * 0.5f), new Vector3(w + 0.12f, 1.05f, d * 0.5f), 0.12f);
        r.Add(SolidShape.Round, Iron, new Vector3(w + 0.12f, 0.9f, d * 0.5f - 0.08f), new Vector3(0.14f, 0.02f, 0.14f), Quaternion.Euler(90f, 0f, 0f));
        p.Pool(new Vector3(w * 0.5f, 0.56f, d * 0.5f), w - 0.34f, d - 0.28f).Solid(0f, 0f, 0f, w, 0.66f, d);
    }

    static void Notices(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage;
        foreach (float x in new[] { 0.1f, w - 0.1f }) ChalkParts.Bar(r, Oak, new Vector3(x, -0.2f, 0.25f), new Vector3(x, 2.1f, 0.25f), 0.11f, SolidShape.Box);
        for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? Oak : CityLooks.WornPlank, new Vector3(0.12f, 0.95f + 0.235f * k, 0.22f), new Vector3(w - 0.12f, 1.175f + 0.235f * k, 0.28f));
        foreach (int s in new[] { -1, 1 }) ChalkParts.Slat(r, Grey, new Vector3(w * 0.5f, 2.32f, 0.25f), new Vector3(w * 0.5f, 2.08f, 0.25f + s * 0.34f), w + 0.24f, 0.05f, Vector3.up);
        for (int k = 0; k < 5; k++)
        {
            float x = 0.3f + 0.17f * k, y = 1.08f + 0.6f * U(seed, 10 + k);
            r.Add(SolidShape.Box, k % 3 == 1 ? CityLooks.OchreBoard : ChalkParts.Linen, new Vector3(x, y, 0.212f - 0.003f * k), new Vector3(0.2f, 0.26f, 0.008f), Quaternion.Euler(0f, 0f, 14f * (U(seed, 20 + k) - 0.5f)));
        }
        p.Solid(0.02f, 0f, 0.15f, w - 0.02f, 2.1f, 0.35f);
    }

    static void Lamp(SquarePiece p)
    {
        ChalkCityPieces.CressetPost(p.recipe);
        p.Solid(0.15f, 0f, 0.1f, 0.65f, 2f, 0.5f);
    }

    static void Pen(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        ChalkThings.Hurdles(r, w, d, 1.05f);
        r.Box(Straw, new Vector3(0.1f, 0f, 0.1f), new Vector3(w - 0.1f, 0.05f, d - 0.1f));
        for (int k = 0; k < 6; k++) ChalkGreens.Sheep(r, new Vector3(0.65f + 1.05f * (k % 3) + 0.2f * U(seed, k), 0f, 0.8f + 1.15f * (k / 3) + 0.15f * U(seed, 10 + k)), 360f * U(seed, 20 + k), k);
        p.Solid(-0.05f, 0f, -0.05f, w + 0.05f, 1.05f, d + 0.05f);
    }

    static void Pipe(SquarePiece p)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        foreach (float x in new[] { 0f, w - 0.13f })
            for (int k = 0; k < 2; k++) r.Box((r.seed + k + (x > 0f ? 1 : 0)) % 3 == 0 ? OldChalk : Sarsen, new Vector3(x, -0.1f, d * 0.5f * k + 0.006f), new Vector3(x + 0.13f, 0.05f, d * 0.5f * (k + 1) - 0.006f));
        r.Box(Wet, new Vector3(0.13f, -0.1f, 0f), new Vector3(w - 0.13f, 0.022f, d));
        p.Pool(new Vector3(w * 0.5f, 0.036f, d * 0.5f), w - 0.26f, d);
    }

}
