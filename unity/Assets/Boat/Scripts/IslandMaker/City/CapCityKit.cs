using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The shapes of the cap landing (CapLandingKit, CapLandingWorks, CapGrowth) made for a view that holds a whole city of them (#1794): the same soft walls, gilled caps, stems, decks and rope bridges by the same sums, with as few faces as still look so. A house and a root hut for the city's plots (KitCity.grown), a great stem with its cap, its deck and its stair, a bridge, and a room hung on a deck with its door, its bed and its light.
public static class CapCityKit
{
    const string Id = "cap", Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Lantern = CapGrowth.Lantern;
    const float Front = -Mathf.PI * 0.5f, Round = 2f * Mathf.PI, Footing = 0.32f;

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static (string skin, string crown) SkinOf(int seed) => CapLandingKit.Skins[Mathf.Abs(seed) % CapLandingKit.Skins.Length];

    static Vector3 Way(float a) => new(Mathf.Cos(a), 0f, Mathf.Sin(a));

    public static KitRecipe Of(string type, float wide, float deep, int seed) => type switch { "cap house" => House(wide, deep, seed), "root hut" => Hut(wide, deep, seed), "cap tower" => OfTheMarket(wide, deep, seed), _ => null };

    static void Both(Grown g, Action whole, Action plain)
    {
        g.shown = GrownShown.Whole;
        whole();
        g.shown = GrownShown.Plain;
        plain();
        g.shown = GrownShown.Always;
    }

    static void Capped(Grown g, CapForm c, int sides, int rings, int gills, int flakes, float flake)
    {
        Both(g, () =>
        {
            (c.sides, c.rings, c.gills) = (sides, rings, gills);
            CapGrowth.Cap(g, c);
            if (flakes > 0) CapGrowth.Flakes(g, c, flakes, CityLooks.CapRim, flake);
        }, () =>
        {
            (c.sides, c.rings, c.gills) = (Mathf.Max(9, sides / 3), Mathf.Max(3, rings / 2), 0);
            CapGrowth.Cap(g, c);
        });
    }

    internal static void Walled(Grown g, WallForm w, IReadOnlyList<WallHole> holes)
    {
        Both(g, () => CapGrowth.Wall(g, w, holes), () =>
        {
            var plain = w;
            (plain.sides, plain.rows, plain.thick) = (9, 2, 0f);
            CapGrowth.Wall(g, plain, Array.Empty<WallHole>());
        });
    }

    static void DoorLeaf(Grown g, WallForm w, float half, float high)
    {
        float wide = half / (CapGrowth.OnWall(w, Front, high * 0.5f) - w.at - Vector3.up * high * 0.5f).magnitude;
        g.Leaf(3, 1, (i, j) => CapGrowth.OnWall(w, Front + wide * (2f * i / 3f - 1f), j == 0 ? w.low : high, -0.07f), CityLooks.ShelfBoards);
        g.shown = GrownShown.Whole;
        CapGrowth.Puffball(g, CapGrowth.OnWall(w, Front + wide * 0.62f, high * 0.45f, 0.02f), 0.05f, 3, Tuff);
        g.shown = GrownShown.Always;
    }

    internal static void Eye(KitRecipe r, Grown g, WallForm w, float a, float y, float round, bool lit)
    {
        float wide = round / (CapGrowth.OnWall(w, a, y) - w.at - Vector3.up * y).magnitude;
        g.shown = GrownShown.Whole;
        g.Tube(Enumerable.Range(0, 11).Select(k => CapGrowth.OnWall(w, a + wide * Mathf.Sin(Round * k / 10f), y - round * Mathf.Cos(Round * k / 10f), 0.02f)).ToArray(), _ => 0.055f, 4, (_, _) => Shelf);
        g.shown = GrownShown.Always;
        r.Begin(KitPart.Panel, Puff);
        r.Add(SolidShape.Dome, lit ? Lantern : Puff, CapGrowth.OnWall(w, a, y, -0.06f), Vector3.one * round * 1.7f, Quaternion.FromToRotation(Vector3.up, Way(a)));
        if (lit) r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, a, y, -0.05f), Vector3.one * round * 1.76f, Quaternion.FromToRotation(Vector3.up, Way(a)));
    }

    static KitRecipe House(float wide, float deep, int seed)
    {
        var r = new KitRecipe(Id, "cap house", BuildingRole.House, false, wide, deep, seed, new KitVariant(seed % KitVariant.Count)) { dressed = true };
        var g = new Grown(r);
        bool tall = r.variant.tall == 1, balcony = tall && r.variant.extra == 1;
        float across = (wide - 1.5f) * 0.5f, back = (deep - 1.6f) * 0.5f, high = Footing + (tall ? 4.2f : 2.6f) + 0.3f * U(seed, 1, 8601);
        var w = new WallForm { at = new Vector3(wide * 0.5f, 0f, deep * 0.5f + 0.1f), across = across, deep = back, square = 2.5f, low = Footing, high = high, belly = 0.06f, flare = 0.1f, lean = new Vector2(0.4f * (U(seed, 2, 8601) - 0.5f), 0.24f * (U(seed, 3, 8601) - 0.4f)), number = seed, sides = 18, rows = tall ? 5 : 3, look = Flesh };
        r.Begin(KitPart.Footing, Tuff);
        r.Add(SolidShape.Round, Tuff, new Vector3(w.at.x, Footing * 0.5f, w.at.z), new Vector3(across * 2f + 0.5f, Footing, back * 2f + 0.5f), Quaternion.identity);
        r.Box(Tuff, new Vector3(w.at.x - 0.75f, 0f, w.at.z - back - 0.75f), new Vector3(w.at.x + 0.75f, Footing * 0.62f, w.at.z - back + 0.1f));
        const float door = 0.52f;
        Walled(g, w, new[] { new WallHole { angle = Front, half = door, low = Footing, high = Footing + 2.1f, frame = Shelf } });
        DoorLeaf(g, w, door, Footing + 2.1f);
        r.Door(w.at.x, door * 2f, 2f, w.at.z - back - 0.1f, Footing);
        Eye(r, g, w, Front + 0.95f, Footing + 1.4f, 0.28f, U(seed, 4, 8601) < 0.6f);
        Eye(r, g, w, Front - 0.95f, Footing + 1.45f, 0.26f, U(seed, 5, 8601) < 0.6f);
        if (tall) Eye(r, g, w, Front + (balcony ? 0.6f : 0f), Footing + 3.35f, 0.3f, true);
        if (tall) Eye(r, g, w, Mathf.PI * 0.45f, Footing + 3.3f, 0.26f, U(seed, 6, 8601) < 0.5f);
        Roofed(r, g, w, Mathf.Max(across, back), 0.78f + 0.2f * U(seed, 7, 8601), 1.5f + 0.7f * U(seed, 8, 8601), seed);
        if (balcony)
        {
            var on = CapGrowth.OnWall(w, Front, Footing + 2.35f, -0.1f);
            g.shown = GrownShown.Whole;
            CapGrowth.Bracket(g, on, 180f, 2f, 0.8f, 0.24f, seed, 0f, false, Shelf, 6, 2);
            g.shown = GrownShown.Always;
        }
        Both(g, () => CapGrowth.MossUp(g, w, Front - 0.42f, 0.05f, Footing + 0.2f, Footing + 1.9f, seed), () => { });
        r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, Front - 0.42f, Footing + 1.1f, 0.05f), new Vector3(0.18f, 1.4f, 0.1f), Quaternion.identity);
        CapLandingKit.Lamp(r, g, CapGrowth.OnWall(w, Front + 0.5f, Mathf.Min(high, 2.9f), 0.42f), 0.35f);
        Little(g, seed, w, 2);
        r.Block(SolidShape.Round, Flesh, new Vector3(w.at.x - across, 0f, w.at.z - back), new Vector3(w.at.x + across, high, w.at.z + back));
        return r;
    }

    static KitRecipe OfTheMarket(float wide, float deep, int seed)
    {
        var r = new KitRecipe(Id, "cap tower", BuildingRole.Works, true, wide, deep, seed, new KitVariant(seed % KitVariant.Count)) { dressed = true };
        var g = new Grown(r) { at = new Vector3(wide * 0.5f, 0f, deep * 0.5f) };
        const float high = 8.2f, reach = 8.6f;
        g.Tube(new[] { new Vector3(0f, -0.8f, 0f), new Vector3(0f, 0.5f, 0f), new Vector3(0.15f, high * 0.5f, 0.1f), new Vector3(0.3f, high + 0.6f, 0f) }, t => 1.25f - 0.6f * Mathf.Sqrt(t), 16, (_, k) => k < 1 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.07f * CapGrowth.Wave(a, seed, 3, 7));
        Capped(g, new CapForm { at = new Vector3(0.3f, high, 0f), reach = reach, high = 3.4f, droop = 0.9f, inner = 0.6f, tilt = new Vector2(0.12f, 0.08f), number = seed, skin = CityLooks.CapSkin }, 30, 9, 44, 7, 0.4f);
        CapGrowth.Crowd(g, Vector3.zero, 1.9f, 0.8f, 9, seed, (_, _) => 0f, 0.4f);
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2f * Mathf.PI / 9f;
            var at = g.Placed(new Vector3(0.3f, high + 0.1f, 0f) + Way(a) * (k % 2 == 0 ? 4.4f : 6.6f));
            CapLandingKit.Lamp(r, new Grown(r), at, 2.6f + 0.7f * (k % 3), 0.32f);
        }
        r.Block(SolidShape.Round, Flesh, g.Placed(new Vector3(-0.9f, 0f, -0.9f)), g.Placed(new Vector3(0.9f, high, 0.9f)));
        return r;
    }

    internal static void Roofed(KitRecipe r, Grown g, WallForm w, float side, float over, float rise, int seed)
    {
        var (skin, crown) = SkinOf(seed);
        var c = new CapForm { reach = side + over, high = rise, droop = 0.14f * (side + over), inner = 0.1f, tilt = new Vector2(0.2f * (U(seed, 9, 8601) - 0.5f), 0.12f * (U(seed, 10, 8601) - 0.7f)), number = seed + 11, skin = skin, crown = crown, bare = side / (side + over) * 1.1f };
        c.at = new Vector3(w.at.x + w.lean.x, w.high - CapGrowth.UnderAt(c, side / c.reach) + 0.1f, w.at.z + w.lean.y);
        Capped(g, c, 22, 6, 26, 5, 0.26f);
        r.Block(SolidShape.Dome, skin, new Vector3(w.at.x - c.reach, w.high - 0.3f, w.at.z - c.reach), new Vector3(w.at.x + c.reach, w.high + rise, w.at.z + c.reach));
    }

    static void Little(Grown g, int seed, WallForm w, int most)
    {
        g.shown = GrownShown.Whole;
        for (int k = 0; k < most; k++) CapGrowth.Little(g, CapGrowth.OnWall(w, Front + 1.2f + 3.6f * U(seed, k, 8602), w.low, 0.3f) - Vector3.up * w.low, 0.4f + 0.5f * U(seed, k, 8603), 0.26f, seed + k, null, false);
        g.shown = GrownShown.Always;
    }

    static KitRecipe Hut(float wide, float deep, int seed)
    {
        var r = new KitRecipe(Id, "root hut", BuildingRole.PoorHouse, false, wide, deep, seed, new KitVariant(seed % KitVariant.Count)) { dressed = true };
        var g = new Grown(r);
        float across = (wide - 0.9f) * 0.5f, back = (deep - 1.3f) * 0.5f, high = 2.05f + 0.25f * U(seed, 1, 8611);
        var w = new WallForm { at = new Vector3(wide * 0.5f, 0f, deep * 0.5f + 0.1f), across = across, deep = back, square = 3.4f, low = 0f, high = high, flare = 0.06f, number = seed, sides = 14, rows = 2, look = Tuff, footLook = Tuff };
        r.Begin(KitPart.Footing, Tuff);
        r.Box(Tuff, new Vector3(w.at.x - across * 0.92f, -0.05f, w.at.z - back * 0.92f), new Vector3(w.at.x + across * 0.92f, 0.1f, w.at.z + back * 0.92f));
        r.Box(Tuff, new Vector3(w.at.x - 0.6f, 0f, w.at.z - back - 0.45f), new Vector3(w.at.x + 0.6f, 0.12f, w.at.z - back + 0.1f));
        Both(g, () => CapGrowth.Stones(r, w, 0f, high, 0f, seed, a => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, -90f)) < 15f), () => { });
        g.shown = GrownShown.Plain;
        CapGrowth.Wall(g, w, Array.Empty<WallHole>());
        g.shown = GrownShown.Always;
        DoorLeaf(g, w, 0.5f, 1.85f);
        r.Door(w.at.x, 1f, 1.8f, w.at.z - back - 0.05f, 0.1f);
        Eye(r, g, w, Front + 0.8f, 1.3f, 0.2f, U(seed, 2, 8611) < 0.6f);
        float lean = 9f + 5f * U(seed, 3, 8611);
        var roof = new Vector3(w.at.x, high + 0.22f, w.at.z);
        var tip = Quaternion.Euler(-lean, 12f * (U(seed, 4, 8611) - 0.5f), 0f);
        Both(g, () => CapGrowth.Plate(g, roof, across + 0.55f, back + 0.6f, 0.2f, 2.6f, tip, seed), () => { });
        r.Plain(SolidShape.Box, Shelf, roof, new Vector3(wide - 0.2f, 0.16f, deep - 0.4f), tip);
        float hand = U(seed, 5, 8611) < 0.5f ? -1f : 1f;
        g.thrifty = true;
        g.Tube(Enumerable.Range(0, 8).Select(k => k / 7f).Select(t => new Vector3(w.at.x + hand * across * (0.95f - 0.5f * t), (high + 1.1f) * Mathf.Sin(Mathf.PI * (0.02f + 0.9f * t)), w.at.z + back * 1.25f - t * (deep - 0.7f))).ToArray(), t => Mathf.Lerp(0.34f, 0.13f, t), 8, (_, k) => k < 2 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.12f * CapGrowth.Wave(a + 5f * t, seed, 2, 5));
        g.thrifty = false;
        r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, Front + 0.42f, 1.1f, 0.04f), new Vector3(0.2f, 0.7f, 0.08f), Quaternion.identity);
        Little(g, seed, w, 2);
        r.Block(SolidShape.Box, Tuff, new Vector3(w.at.x - across, 0f, w.at.z - back), new Vector3(w.at.x + across, high, w.at.z + back));
        r.Block(SolidShape.Box, Shelf, new Vector3(w.at.x - across - 0.5f, high, w.at.z - back - 0.5f), new Vector3(w.at.x + across + 0.5f, high + 0.4f, w.at.z + back + 0.5f));
        return r;
    }

    public const string StemType = "great cap", BridgeType = "bridge between caps", RoomType = "room under a cap";

    public static KitRecipe Stem(CityAbove c, int cap, Func<Vector2, float> ground)
    {
        var stem = c.caps[cap];
        bool near = stem.landing > 0f;
        var tree = stem.Tree;
        var r = new KitRecipe(Id, StemType, BuildingRole.Street, true, 1f, 1f, tree.Number) { dressed = true };
        var g = new Grown(r);
        var s = CapLanding.StemOf(tree);
        Both(g, () =>
        {
            (s.sides, s.rings) = near ? (22, 11) : (14, 7);
            CapGrowth.Stem(g, s);
            CapGrowth.MossOn(g, s, 3.6f, near ? 7 : 4, 0f, true);
            CapGrowth.Skirt(g, s, near ? Mathf.Max(0.74f, (stem.landing + 3.6f + stem.round) / stem.high) : 0.62f, 1.1f * stem.round, 0.95f * stem.round, near ? 24 : 14);
            for (int k = 0; k < (near ? 5 : 3); k++)
            {
                var at = CapGrowth.OnStem(s, 0.02f, Round * (k + 0.6f * U(tree.Number, k, 8621)) / 5f, 0.4f);
                CapGrowth.Little(g, new Vector3(at.x, ground(new Vector2(at.x, at.z)) - 0.05f, at.z), 0.5f + 1.5f * U(tree.Number, k, 8622), 0.3f + 0.4f * U(tree.Number, k, 8623), tree.Number + k, null, false);
            }
        }, () =>
        {
            (s.sides, s.rings) = (9, 4);
            CapGrowth.Stem(g, s);
        });
        for (int k = 0; k < 3; k++) r.Glow(SolidShape.Dome, Moss, CapGrowth.OnStem(s, (0.8f + 1.3f * U(tree.Number, k, 8302)) / stem.high, Round * (k + 0.6f * U(tree.Number, k, 8301)) / 3f, 0.05f), new Vector3(1f, 1.5f, 1f), Quaternion.identity);
        var (skin, crown) = SkinOf(tree.Number);
        var dome = new CapForm { at = new Vector3(stem.lean.x, stem.high, stem.lean.y), reach = stem.reach, high = stem.dome, droop = 0.13f * stem.reach, inner = stem.round * 0.5f, tilt = stem.lean * 0.028f, number = tree.Number + 9, skin = skin, crown = crown };
        if (near) Capped(g, dome, 42, 9, 64, 11, 0.95f);
        else Capped(g, dome, 28, 6, 30, 5, 1.1f);
        r.canopies.Add(new KitCanopy(dome.at, stem.reach));
        r.Block(SolidShape.Round, Flesh, new Vector3(-stem.round, 0f, -stem.round), new Vector3(stem.round, stem.high, stem.round));
        r.Block(SolidShape.Dome, skin, dome.at + new Vector3(-stem.reach, -0.1f * stem.reach, -stem.reach), dome.at + new Vector3(stem.reach, stem.dome, stem.reach));
        if (near) Decked(r, g, c, cap, tree, ground);
        return r;
    }

    static void Decked(KitRecipe r, Grown g, CityAbove c, int cap, CapTree tree, Func<Vector2, float> ground)
    {
        var (mid, round) = CapLanding.StemAt(tree, tree.landing);
        float head = CityAboveSolids.HeadOf(c, cap);
        g.thrifty = true;
        CapLandingKit.Landing(g, r, mid, round, c.wide, tree.Number, c.Ways(cap).Concat(c.RoomsOf(cap).Select(o => o.angle)).ToArray(), CityAboveSolids.Well(c, cap), 32);
        if (tree.stair)
        {
            CapStemStair.Lay(g, r, tree, head, CapStemStair.Treads(tree, head, (x, z) => ground(new Vector2(x, z))));
            Across(g, mid, head - CapStemStair.WellLong, round);
        }
        g.thrifty = false;
    }

    static void Across(Grown g, Vector3 mid, float a, float round)
    {
        Vector3 from = mid + Way(a) * (round + 0.05f), to = mid + Way(a) * (round + CapLandingKit.StepOut + 0.13f);
        foreach (float y in new[] { 0.5f, 0.95f }) CapGrowth.Rope(g, from + Vector3.up * y, to + Vector3.up * y, 0.02f, 0.035f, 2);
    }

    public static KitRecipe Bridge(AboveSpan s)
    {
        var r = new KitRecipe(Id, BridgeType, BuildingRole.Street, true, 1f, 1f, Mathf.RoundToInt(s.a.x * 7f + s.b.z)) { dressed = true };
        var g = new Grown(r) { thrifty = true };
        float length = (s.b - s.a).magnitude;
        var side = Vector3.Cross(Vector3.up, new Vector3(s.b.x - s.a.x, 0f, s.b.z - s.a.z).normalized);
        Vector3 At(float t, float out_, float up) => s.At(t) - s.a + side * out_ + Vector3.up * up;
        int boards = Mathf.RoundToInt(length / 0.62f), far = Mathf.Max(4, Mathf.RoundToInt(length / 5f)), parts = Mathf.Max(6, Mathf.RoundToInt(length / 3f));
        r.Begin(KitPart.Bridge, Shelf);
        for (int k = 0; k < boards; k++)
        {
            float t = (k + 0.5f) / boards;
            r.Add(SolidShape.Box, U(r.seed, k, 8313) < 0.4f ? CapGrowth.WornShelf : Shelf, At(t, 0.04f * (U(r.seed, k, 8314) - 0.5f), -0.035f), new Vector3(1.42f + 0.12f * U(r.seed, k, 8315), 0.07f, length / boards - 0.03f), Quaternion.LookRotation(At(t + 0.01f, 0f, 0f) - At(t - 0.01f, 0f, 0f), Vector3.up));
        }
        for (int k = 0; k < far; k++)
        {
            Vector3 p = At(k / (float)far, 0f, 0f), q = At((k + 1f) / far, 0f, 0f);
            r.Plain(SolidShape.Box, Shelf, (p + q) * 0.5f, new Vector3(1.45f, 0.1f, (q - p).magnitude), Quaternion.LookRotation(q - p, Vector3.up));
        }
        foreach (float hand in new[] { -1f, 1f })
        {
            foreach (float up in new[] { 0f, 0.55f, 1.02f }) g.Tube(Enumerable.Range(0, parts + 1).Select(i => At(i / (float)parts, hand * (CityAbove.BridgeHalf + 0.06f * up), up)).ToArray(), _ => up > 0.9f ? 0.045f : 0.028f, 4, (_, _) => CityLooks.Rope, null, false);
            g.shown = GrownShown.Whole;
            int ties = Mathf.RoundToInt(length / 1.3f);
            for (int k = 1; k < ties; k++) g.Tube(new[] { At(k / (float)ties, hand * CityAbove.BridgeHalf, 0f), At(k / (float)ties, hand * (CityAbove.BridgeHalf + 0.06f), 1.02f) }, _ => 0.016f, 3, (_, _) => CityLooks.Rope, null, false);
            g.shown = GrownShown.Always;
            foreach (float t in new[] { 0.012f, 0.988f })
            {
                var post = At(t, hand * (CityAbove.BridgeHalf + 0.08f), 0f);
                g.Tube(new[] { post - Vector3.up * 0.15f, post + Vector3.up * 1.75f }, _ => 0.07f, 5, (_, _) => Shelf);
                CapLandingKit.Lamp(r, g, post + Vector3.up * 1.72f + side * (0.16f * hand), 0.28f, 0.19f);
            }
        }
        for (int k = 0; k < 3; k++) CapGrowth.Rope(g, At(0.2f + 0.3f * k, k % 2 == 0 ? 0.78f : -0.78f, 1.02f), At(0.28f + 0.3f * k, k % 2 == 0 ? 0.78f : -0.78f, 1.02f), 0.4f, 0.07f, 5, Moss);
        r.block.AddRange(r.plain);
        return r;
    }

    public static KitRecipe Room(AboveRoom o)
    {
        var r = new KitRecipe(Id, RoomType, BuildingRole.Street, true, 1f, 1f, o.seed) { dressed = true };
        var g = new Grown(r);
        float door = o.angle + Mathf.PI;
        var w = new WallForm { at = Vector3.zero, across = CityAbove.RoomRound, deep = CityAbove.RoomRound, square = 2f, low = 0f, high = CityAbove.RoomHigh, thick = 0.13f, belly = 0.07f, number = o.seed, sides = 16, rows = 3, look = Flesh, inside = Flesh, insideFoot = CapGrowth.WornFlesh };
        Walled(g, w, new[] { new WallHole { angle = door, half = CityAbove.DoorHalf, low = 0f, high = 2.05f, frame = Shelf } });
        g.thrifty = true;
        g.Tube(new[] { Vector3.up * -0.55f, Vector3.up * -0.14f, Vector3.up * -0.01f }, t => CityAbove.RoomRound * (t < 0.1f ? 0.45f : 1.08f), 16, (_, k) => k == 0 ? CityLooks.CapGill : Shelf);
        r.Box(Shelf, new Vector3(-0.01f, -0.12f, -0.01f), new Vector3(0.01f, -0.1f, 0.01f));
        r.Add(SolidShape.Box, Shelf, Way(door) * (CityAbove.RoomRound + 0.05f) - Vector3.up * 0.05f, new Vector3(0.7f, 0.1f, 1.1f), Quaternion.Euler(0f, -door * Mathf.Rad2Deg, 0f));
        foreach (float a in new[] { door - 0.55f, door + 0.55f }) g.Tube(new[] { Way(a + Mathf.PI) * 0.8f - Vector3.up * 0.4f, Way(door) * (CityAbove.RoomRound + 1.6f) + Way(a) * 0.5f - Vector3.up * 2.6f }, t => 0.13f, 6, (_, _) => Flesh);
        g.thrifty = false;
        foreach (float side in new[] { 1.5f, -1.5f, Mathf.PI }) Eye(r, g, w, door + side, 1.35f, 0.24f, U(o.seed, (int)(side * 3f), 8631) < 0.75f);
        var (skin, crown) = SkinOf(o.seed);
        float reach = CityAbove.RoomRound + 0.7f;
        var c = new CapForm { reach = reach, high = 1.15f + 0.4f * U(o.seed, 1, 8632), droop = 0.12f * reach, inner = 0.05f, number = o.seed + 5, skin = skin, crown = crown };
        c.at = Vector3.up * (CityAbove.RoomHigh - CapGrowth.UnderAt(c, CityAbove.RoomRound / reach) + 0.1f);
        Capped(g, c, 18, 5, 18, 3, 0.2f);
        g.shown = GrownShown.Whole;
        Vector3 bed = Way(o.angle + 0.75f) * 0.95f, seat = Way(o.angle - 0.9f) * 1.05f;
        CapGrowth.Boulder(g, bed + Vector3.up * 0.16f, new Vector3(0.85f, 0.24f, 0.45f), 90f - (o.angle + 0.75f) * Mathf.Rad2Deg, o.seed, Puff, 9, 4);
        CapGrowth.Boulder(g, bed + Vector3.up * 0.3f, new Vector3(0.6f, 0.16f, 0.42f), 90f - (o.angle + 0.75f) * Mathf.Rad2Deg, o.seed + 1, CapGrowth.Dye, 9, 4);
        CapGrowth.Little(g, seat, 0.62f, 0.4f, o.seed, null, false);
        g.shown = GrownShown.Always;
        r.Glow(SolidShape.Dome, Lantern, seat + Vector3.up * 0.75f, Vector3.one * 0.24f, Quaternion.identity);
        CapLandingKit.Lamp(r, g, CapGrowth.OnWall(w, door + 0.5f, 2.2f, 0.3f), 0.25f, 0.16f);
        r.Block(SolidShape.Round, Flesh, new Vector3(-CityAbove.RoomRound, -0.3f, -CityAbove.RoomRound), new Vector3(CityAbove.RoomRound, CityAbove.RoomHigh, CityAbove.RoomRound));
        r.Block(SolidShape.Dome, skin, new Vector3(-reach, CityAbove.RoomHigh - 0.2f, -reach), new Vector3(reach, CityAbove.RoomHigh + c.high, reach));
        return r;
    }

    public static KitRecipe Queen(CityAbove c, Func<Vector2, float> ground)
    {
        float head = CityAboveSolids.HeadOf(c, CityAbove.Queen);
        var r = CapLandingKit.CityQueen(c.QueensDoor, c.queenDeck, CityAbove.Gallery, c.wide, CityAbove.GalleryWide, head, c.Ways(CityAbove.Queen), 17, ground);
        r.dressed = true;
        float sill = CapLandingKit.QueenRoundAt(1f).round * CityAboveSolids.QueensSill;
        r.Begin(KitPart.Stair, Tuff);
        for (int k = 0; k < c.queenSteps; k++) r.Add(SolidShape.Box, k % 2 == 0 ? Tuff : CapGrowth.WornTuff, Way(c.QueensDoor) * (sill + (k + 0.5f) * CityAboveSolids.StepDeep) - Vector3.up * ((k + 1) * CityAboveSolids.StepDown + 0.3f), new Vector3(CityAboveSolids.StepDeep + 0.05f, 0.6f, CapLandingKit.QueensDoor * 2f + 0.5f), Quaternion.Euler(0f, -c.QueensDoor * Mathf.Rad2Deg, 0f));
        if (c.queenSteps == 0) return r;
        foreach (int hand in new[] { -1, 1 })
        {
            Vector3 top = CityAboveSolids.OnHerRail(c, 0f, hand), low = CityAboveSolids.OnHerRail(c, c.queenSteps, hand), rail = Vector3.up * CityAbove.RailHigh;
            KitParts.Beam(r, Shelf, top + rail, low + rail, 0.08f);
            KitParts.Beam(r, Shelf, top + rail * 0.5f, low + rail * 0.5f, 0.05f);
            for (int k = 0; k <= c.queenSteps; k += 3) KitParts.Post(r, Shelf, CityAboveSolids.OnHerRail(c, k, hand) - Vector3.up * 0.4f, CityAbove.RailHigh + 0.45f, 0.09f);
        }
        return r;
    }
}
