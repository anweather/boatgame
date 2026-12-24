using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the smoking cone on islands with no fire under them (HomesHand). They left with a pot of live coals, and it has not been let out since: every house is built round its fire. A low house of two colours, dark below and pale above, stands in the open with nothing to back into, and out of its flat roof comes the stove's own chimney, as fat as a kiln; the best bed lies against it, for nobody slept warm in the first winter without the rock under them. A stair goes up outside to the roof, where the fruit dries and everyone sits of an evening. In the yard bread is baked in a pit of warm sand, and one kiln is kept alight. The stone is the island's, the fired clay and the glass are their own (ConePen, ConeRooms).
public sealed class CountryCone : CountryHand
{
    public const string House = "country fire house", Hut = "country bubble hut";
    public static readonly string[] Kinds = { House, Hut };

    const float Stair = 1.25f, High = 2.95f, Thick = ConeHouseKit.Thick, DoorWide = 1.1f, DoorHigh = 2.12f;
    const string Lava = ConePen.Lava, Rust = ConePen.Rust, Ohia = ConePen.Ohia;

    public override string People => "cone";
    public override string Keeps => "Goat";
    public override bool KeepsDark => true;
    public override string Country => "the people of the smoking cone";
    public override (string name, string shown)[] Goods { get; } = new[] { ("blown bottles", "0"), ("fired pots", "1"), ("sand-baked bread", "2"), ("smoked tuna", "3"), ("black glass blades", "4"), ("net floats of blue glass", "5") };
    static readonly string[] makers = { "bottle blower", "potter", "sand baker", "tuna smoker", "knapper", "float blower" };
    public override string[] Finds { get; } = new[] { "a row of glass stoppers in a wall, that shows seven colours on the ground at noon", "the clay pot the fire came in, cracked, with a flower in it", "a warm place in the turf where nothing should be warm" };
    public override PersonDress Dress => PersonDress.Light;
    public override string[] Cloths { get; } = { CityLooks.FlameDeep, CityLooks.Linen, CityLooks.Saffron, CityLooks.Madder, CityLooks.Linen, CityLooks.Indigo };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.GlassAmber, 0.5f, 1.2f), new(CityLooks.HomeFlameHigh, 0.94f, 0.7f, burns: true), new(CityLooks.HomeFlameLow, 0.94f, 0.7f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.OldPlank, CityLooks.WornPlank, CityLooks.OldLog };
    protected override string Beast => "a goat";
    protected override string Edging => "a low wall";
    protected override int Herd => 3;

    static readonly Dictionary<string, (ConeTrade trade, string own)> trades = new()
    {
        ["bottle blower"] = (ConeTrade.BottleSeller, "bottles"),
        ["potter"] = (ConeTrade.Potter, "a bowl"),
        ["sand baker"] = (ConeTrade.Baker, "a chair"),
        ["tuna smoker"] = (ConeTrade.Fisher, "a boat"),
        ["knapper"] = (ConeTrade.Knapper, "a mirror"),
        ["float blower"] = (ConeTrade.GlassBlower, "sponges"),
        ["red dyer"] = (ConeTrade.Dyer, "a hanging, red"),
        ["mat weaver"] = (ConeTrade.Weaver, "a hanging"),
        ["fern cutter"] = (ConeTrade.FernCutter, "a kite"),
        ["drum maker"] = (ConeTrade.Drummer, "a drum"),
        ["herb wife"] = (ConeTrade.Healer, "stones"),
        ["seed keeper"] = (ConeTrade.SeedKeeper, "beads"),
        ["old fire carrier"] = (ConeTrade.FireKeeper, "a bell"),
        ["goat hut"] = (ConeTrade.GoatLeader, "boots"),
        ["ash hut"] = (ConeTrade.SulphurSeller, "ferns"),
        [HomesLot.BoatHouse] = (ConeTrade.Fisher, "a net"),
    };

    static (ConeTrade trade, string own) TradeOf(string name)
    {
        foreach (var (trade, t) in trades)
            if (name.Contains($" {trade}")) return t;
        return (ConeTrade.Baker, "ferns");
    }

    static bool Fiery(string biome) => biome is "cone" or "ashgarden" or "geode" or "rust" or "organ";

    protected override void Restuffed(KitRecipe r, string biome) => Turned(r, biome);

    static void Turned(KitRecipe r, string biome)
    {
        if (!Fiery(biome)) CountryLooks.Turned(r, look => look switch
        {
            ConePen.Lava => CityLooks.Slate,
            ConePen.Sheen => CityLooks.Damp,
            ConePen.Clinker => CityLooks.Rubble,
            ConePen.Pumice => CityLooks.Limewash,
            ConePen.Warm => CityLooks.OldLimewash,
            ConePen.Ash => CityLooks.Dulled,
            _ => look,
        });
    }

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        var r = new KitRecipe("plain", h.kit, h.kit == Hut ? BuildingRole.PoorHouse : BuildingRole.House, false, h.wide, h.deep, h.seed) { floor = 0f };
        var (trade, own) = TradeOf(h.household.name);
        int seed = Mathf.Abs(h.seed) % 9973;
        var home = new ConeHome(h.kit, 0, 0f, h.kit == Hut ? h.wide : h.wide - Stair, h.deep, h.household.name, trade, Mathf.Clamp(h.household.people, 1, h.kit == Hut ? 2 : 4), ConeFront.Full, false, own);
        if (h.kit == Hut)
        {
            ConeHouseKit.Hut(r, home, seed);
            if (h.household.lived) BoneSkin.Smoke(r, V(h.wide * 0.5f + 1.1f, 4.3f, h.deep * 0.62f), 0.7f);
        }
        else Fired(r, home, seed);
        KitRoomed.Light(r, CityLooks.Linen);
        if (h.kit == House && r.storeys.Count > 0)
        {
            var room = r.storeys[0];
            float back = h.deep - 1f;
            room.fire = V(h.wide - Thick - 0.78f, 0.9f, back - 0.75f);
            room.small.Add((V(Stair + 1.4f, 1.5f, back - 1.2f), 0.13f, CityLooks.Linen));
            room.small.Add((V(h.wide * 0.55f, 1.7f, back - 0.6f), 0.12f, ConePen.Amber));
        }
        Turned(r, h.wall.Substring(8));
        return r;
    }

    static void Fired(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        float w = h.wide, d = h.deep, door = w * 0.34f, half = DoorWide * 0.5f, cx = w - Thick - 0.78f, cz = d - 1f;
        string glass = ConePen.Glasses[seed % 5], trim = seed % 3 == 0 ? Rust : seed % 3 == 1 ? ConePen.Warm : ConePen.Ash;
        p.Moved(V(Stair, 0f, 0f), 0f, () =>
        {
            ConeWallForm Form(Vector3 from, Vector3 along, Vector3 face, float length, int k) => new() { from = from, along = along, face = face, length = length, high = High, above = ConePen.Pumices, aboveFrom = 1.35f, tones = ConePen.Lavas, batter = 0.14f, stone = 0.95f, seed = seed * 7 + k, lineHigh = High - 0.25f, innerLow = Rust };
            var front = Form(Vector3.zero, Vector3.right, Vector3.back, w, 1);
            front.holes.Add(new ConeHole { at = door, wide = DoorWide, high = DoorHigh, trim = trim, border = 0.2f });
            front.holes.Add(new ConeHole { at = w * 0.74f, sill = 0.9f, wide = 1.15f, high = 1.2f, glass = glass, trim = trim });
            p.Wall(front);
            p.Wall(Form(V(0f, 0f, d), Vector3.back, Vector3.left, d, 2));
            var right = Form(V(w, 0f, 0f), Vector3.forward, Vector3.right, d, 3);
            right.holes.Add(new ConeHole { at = d * 0.36f, sill = 1f, wide = 0.7f, high = 0.95f, glass = ConePen.Glasses[(seed + 2) % 5], trim = trim });
            p.Wall(right);
            p.Wall(Form(V(w, 0f, d), Vector3.left, Vector3.forward, w, 4));
            p.Block(Lava, V(-0.12f, -0.7f, -0.12f), V(w + 0.12f, 0f, d + 0.12f));
            Topped(p, h, seed, cx, cz);
            p.In(() => Within(p, h, seed, door, cx, cz));
            Chimney(p, V(cx, High - 0.1f, cz), seed);
        });
        p.Block(Lava, V(0.05f, -0.7f, 0.55f), V(Stair, 0f, d), 0f, 0f);
        const int treads = 15;
        float run = d - 2.1f, from = 0.7f;
        p.Steps(V(0.62f, 0f, from), Vector3.forward, High, treads, run, 1.05f, k => k % 4 == 2 ? ConePen.Sheen : Lava, 0.5f, true);
        p.Block(Lava, V(0.095f, -0.6f, from + run), V(Stair + 0.1f, High, d), 0f, 0.02f, ConePen.Sheen);
        r.climbs.Add(new KitClimb("the stair to the roof", Enumerable.Range(0, treads).Select(k => V(0.62f, High * (k + 1) / treads, from + run * (k + 0.5f) / treads))));
        r.Door(Stair + door, DoorWide, DoorHigh, 0f, 0f);
        r.Threshold(V(Stair + door - half + 0.1f, 0f, 0f), V(Stair + door + half - 0.1f, DoorHigh, Thick + KitRecipe.Body), 0f);
        r.Room(V(Stair + Thick + KitRecipe.Body, 0f, Thick + KitRecipe.Body), V(Stair + w - Thick - KitRecipe.Body, 2.4f, d - Thick - KitRecipe.Body));
        r.Block(SolidShape.Box, ConePen.Pumice, V(Stair, 0f, 0f), V(Stair + w, High + 0.4f, d));
        r.Block(SolidShape.Cone, Rust, V(Stair + cx - 0.9f, High, cz - 0.9f), V(Stair + cx + 0.9f, High + 3.2f, cz + 0.9f));
        BoneSkin.Smoke(r, V(Stair + cx, High + 2.9f, cz), 0.95f);
    }

    static void Chimney(ConePen p, Vector3 foot, int seed)
    {
        var line = new[] { new Vector2(0.98f, 0f), new Vector2(1f, 0.35f), new Vector2(0.86f, 0.9f), new Vector2(0.6f, 1.55f), new Vector2(0.42f, 2.2f), new Vector2(0.38f, 2.75f), new Vector2(0.46f, 2.95f), new Vector2(0.24f, 2.9f), new Vector2(0.2f, 2.4f) };
        p.As(GrownShown.Whole, () => p.Lathe(foot, line, 14, (i, j) => j > 5 ? CityLooks.Soot : ConePen.Pick(j == 2 ? ConePen.Pumices : new[] { Rust, Rust, CityLooks.BreadCrust, Rust }, seed, i * 5 + j, 11201)));
        p.As(GrownShown.Plain, () => p.Lathe(foot, new[] { line[0], line[2], line[4], line[6] }, 7, (_, _) => Rust));
        p.Lathe(foot, new[] { new Vector2(0.9f, 0.86f), new Vector2(0.95f, 0.92f), new Vector2(0.86f, 1f) }, 14, (_, _) => Lava);
    }

    static void Topped(ConePen p, ConeHome h, int seed, float cx, float cz)
    {
        float w = h.wide, d = h.deep, gap = d - 1.4f;
        int nx = Mathf.RoundToInt(w / 1.1f), nz = Mathf.RoundToInt(d / 1.1f);
        p.As(GrownShown.Whole, () =>
        {
            for (int i = 0; i < nx; i++)
                for (int k = 0; k < nz; k++) p.Poly(ConePen.Pick(ConePen.Slabs, seed, i * 29 + k, 11203), Vector3.up, V(w * i / nx, High, d * k / nz), V(w * (i + 1) / nx, High, d * k / nz), V(w * (i + 1) / nx, High, d * (k + 1) / nz), V(w * i / nx, High, d * (k + 1) / nz));
        });
        p.As(GrownShown.Plain, () => p.Poly(ConePen.Ash, Vector3.up, V(0f, High, 0f), V(w, High, 0f), V(w, High, d), V(0f, High, d)));
        ConeHouseKit.Low(p, V(-0.04f, High - 0.05f, -0.04f), V(w + 0.04f, High + 0.42f, 0.26f), ConePen.Pumices, seed + 1);
        ConeHouseKit.Low(p, V(w - 0.26f, High - 0.05f, 0.26f), V(w + 0.04f, High + 0.4f, d - 0.26f), ConePen.Pumices, seed + 2);
        ConeHouseKit.Low(p, V(-0.04f, High - 0.05f, d - 0.26f), V(w + 0.04f, High + 0.4f, d + 0.04f), ConePen.Pumices, seed + 3);
        ConeHouseKit.Low(p, V(-0.04f, High - 0.05f, 0.26f), V(0.24f, High + 0.38f, gap), ConePen.Pumices, seed + 4);
        for (int k = 0; k < 4; k++) p.Bar(Ohia, V(w * (0.16f + 0.23f * k), High - 0.32f, 0.1f), V(w * (0.16f + 0.23f * k), High - 0.32f, -0.42f), 0.15f, SolidShape.Round);
        string dye = new[] { CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Madder }[seed % 3];
        float ax = w * 0.45f, az = 2.9f;
        foreach (float x in new[] { ax, w - 0.4f }) foreach (float z in new[] { 0.45f, az }) p.Bar(Ohia, V(x, High, z), V(x, High + (z < 1f ? 1.95f : 2.25f), z), 0.09f, SolidShape.Round);
        p.Cloth(dye, V(ax - 0.25f, High + 1.95f, 0.15f), V(w - 0.1f, High + 1.95f, 0.15f), V(w - 0.1f, High + 2.28f, az + 0.2f), V(ax - 0.25f, High + 2.28f, az + 0.2f), 0.18f, 5, 4, CityLooks.Linen);
        p.As(GrownShown.Whole, () =>
        {
            ConeRooms.Mat(p, V((ax + w) * 0.5f, High + 0.01f, 1.6f), 1.7f, 1.3f, seed);
            p.Turned(V((ax + w) * 0.5f, High, 1.6f), new[] { new Vector2(0.3f, 0f), new Vector2(0.32f, 0.22f), new Vector2(0f, 0.24f) }, 10, ConePen.Pumice);
            p.Bottle(V((ax + w) * 0.5f, High + 0.24f, 1.6f), 0.13f, 0.3f, ConePen.Glasses[(seed + 1) % 5]);
            for (int k = 0; k < 14; k++) p.Solid(SolidShape.Dome, k % 3 == 0 ? CityLooks.FlameDeep : CityLooks.Saffron, V(0.75f + 0.28f * (k % 5), High + 0.05f, 1.1f + 0.3f * (k / 5)), V(0.2f, 0.1f, 0.18f));
            for (int k = 0; k < 3; k++) p.Jar(V(0.62f + 0.4f * k, High, 0.55f), 0.32f, 0.42f, k == 1 ? ConePen.Ash : Rust, 8);
        });
    }

    static void Within(ConePen p, ConeHome h, int seed, float door, float cx, float cz)
    {
        float w = h.wide, d = h.deep, x0 = Thick, x1 = w - Thick, z1 = d - Thick;
        for (int i = 0; i < 6; i++)
            for (int k = 0; k < 6; k++) p.Poly(ConePen.Pick(ConePen.Slabs, seed, k * 7 + i, 11205), Vector3.up, V(Mathf.Lerp(0f, w, i / 6f), 0.015f, Mathf.Lerp(0.05f, d, k / 6f)), V(Mathf.Lerp(0f, w, (i + 1) / 6f), 0.015f, Mathf.Lerp(0.05f, d, k / 6f)), V(Mathf.Lerp(0f, w, (i + 1) / 6f), 0.015f, Mathf.Lerp(0.05f, d, (k + 1) / 6f)), V(Mathf.Lerp(0f, w, i / 6f), 0.015f, Mathf.Lerp(0.05f, d, (k + 1) / 6f)));
        p.Poly(ConePen.Warm, Vector3.down, V(0.1f, High - 0.22f, 0.1f), V(w - 0.1f, High - 0.22f, 0.1f), V(w - 0.1f, High - 0.22f, d - 0.1f), V(0.1f, High - 0.22f, d - 0.1f));
        for (int k = 0; k < 5; k++) p.Bar(Ohia, V(x0, High - 0.32f, 0.9f + (d - 1.8f) * k / 4f), V(x1, High - 0.32f, 0.9f + (d - 1.8f) * k / 4f), 0.17f);
        ConeRooms.Stove(p, V(cx, 0f, cz), seed, false);
        p.Lathe(V(cx, 1.9f, cz), new[] { new Vector2(0.24f, 0f), new Vector2(0.36f, 0.45f), new Vector2(0.62f, 0.85f) }, 12, (i, j) => ConePen.Pick(new[] { Rust, Rust, CityLooks.BreadCrust }, seed, i + j, 11207));
        p.Moved(V(cx - 1.75f, 0f, z1 - 0.5f), 90f, () => ConeRooms.Bed(p, seed, false));
        if (h.people > 1) p.Moved(V(x0 + 0.5f, 0f, z1 - 1.05f), 0f, () => ConeRooms.Bed(p, seed + 1, false));
        if (h.people > 2) p.Moved(V(x0 + 0.42f, 0f, z1 - 2.95f), 0f, () => ConeRooms.Bed(p, seed + 2, true));
        float tx = w * 0.58f, tz = d * 0.44f;
        ConeRooms.Mat(p, V(tx, 0.02f, tz), 2.1f, 1.6f, seed);
        ConeRooms.Table(p, V(tx, 0f, tz), h.people, seed);
        HalfDone(p, V(tx + 0.36f, 0.95f, tz + 0.1f), h.trade, seed);
        p.Moved(V(x1 - 0.36f, 0f, d * 0.36f), 90f, () => ConeRooms.Work(p, h.trade, seed));
        p.Moved(V(x0 + 0.34f, 0f, 1.35f), -90f, () => ConeRooms.Own(p, h, seed));
        p.Moved(V(x1 - 0.55f, 0f, Thick + 0.42f), 0f, () => ConeRooms.JarBlock(p, seed));
        p.Lantern(V(tx, 2.02f, tz), 0.24f, seed % 3 == 0 ? ConePen.Ruby : ConePen.Amber);
        p.Bar(CityLooks.Rope, V(tx, 2.32f, tz), V(tx, High - 0.4f, tz), 0.03f);
        for (int k = 0; k < 6; k++) p.Solid(SolidShape.Round, ConePen.Pick(new[] { Ohia, Rust, CityLooks.GourdSkin }, seed, k), V(door - 0.9f + 0.34f * k, 2.3f - 0.05f * (k % 2), Thick + 0.1f), V(0.13f, 0.17f, 0.13f));
    }

    static void HalfDone(ConePen p, Vector3 at, ConeTrade trade, int seed)
    {
        switch (trade)
        {
            case ConeTrade.Potter:
                p.Turned(at, new[] { new Vector2(0.1f, 0f), new Vector2(0.15f, 0.08f), new Vector2(0.13f, 0.17f), new Vector2(0.11f, 0.15f), new Vector2(0f, 0.03f) }, 10, ConePen.Ash);
                p.Solid(SolidShape.Dome, ConePen.Ash, at + V(-0.24f, 0.05f, 0.08f), V(0.16f, 0.12f, 0.16f));
                break;
            case ConeTrade.Baker:
                for (int k = 0; k < 3; k++) p.Solid(SolidShape.Dome, CityLooks.Linen, at + V(-0.16f * k, 0.05f, 0.06f * (k % 2)), V(0.15f, 0.09f, 0.14f));
                break;
            case ConeTrade.Knapper:
                for (int k = 0; k < 6; k++) p.Solid(SolidShape.Pyramid, ConePen.Obsidian, at + V(-0.09f * k, 0.02f, 0.07f * (k % 3)), V(0.05f, 0.1f + 0.03f * (k % 2), 0.03f), 40f * k, 80f);
                break;
            case ConeTrade.Dyer or ConeTrade.Weaver:
                p.Block(CityLooks.FlameDeep, at + V(-0.3f, 0f, -0.1f), at + V(0.02f, 0.06f, 0.18f));
                p.Bar(ConePen.Pumice, at + V(-0.3f, 0.09f, 0f), at + V(0.05f, 0.08f, 0.1f), 0.015f);
                break;
            default:
                for (int k = 0; k < 5; k++) p.Ball(at + V(-0.1f * k, 0.05f, 0.08f * (k % 2)), 0.09f, ConePen.Glasses[(seed + k) % 5], 7);
                break;
        }
    }

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot Fires(string trade, int k, bool large = false)
        {
            var l = new HomesLot { kit = House, form = "fire house", trade = trade, wide = Stair + (large ? 6.6f : 5.9f) + 0.4f * U(seed, k, 11211), deep = (large ? 6.6f : 6.1f) + 0.3f * U(seed, k, 11213), high = High };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Bubble(string trade, int k, HomesPart part = HomesPart.Home)
        {
            var l = new HomesLot { kit = Hut, form = "bubble hut", trade = trade, part = part, wide = 4.8f + 0.4f * U(seed, k, 11215), deep = 5.6f + 0.3f * U(seed, k, 11217), high = 3.4f };
            if (part == HomesPart.Home) HomesHands.Household(l, seed, k);
            return l;
        }
        string first = makers[Good(seed, makers.Length)];
        var order = trades.Keys.Take(12).Where(t => t != first).OrderBy(t => U(seed, t.Length * 13 + t[1], 11219)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = Fires(first, 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Bubble("goat hut", 1, HomesPart.Barn));
            if (homes > 3)
            {
                lots.Add(Bubble("old fire carrier", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 11221) < 0.5f ? 2 : 1;
            }
            lots.Add(Bubble(HomesLot.BoatHouse, 4, HomesPart.Work));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(k == 0 ? Fires(first, 0, true) : k == 2 ? Bubble("old fire carrier", k) : Fires(order[k % order.Count], k));
        lots.Insert(Mathf.Min(3, lots.Count), Bubble(kind == HomesKind.Hamlet ? "ash hut" : HomesLot.BoatHouse, 20, HomesPart.Work));
        if (kind == HomesKind.Village) lots.Add(Bubble("goat hut", 21, HomesPart.Barn));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, 0.4f, $"country {biome}", ConePen.Lava, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Rubble, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.kit == Hut ? 0f : Stair + (h.lot.wide - Stair) * 0.34f - h.lot.wide * 0.5f;

    protected override void Well(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        for (int k = 0; k < 9; k++) p.Moved(ConePen.Way(40f * k) * 0.98f, 40f * k, () => p.Block(ConePen.Pick(ConePen.Lavas, seed, k), V(-0.37f, -0.3f, -0.2f), V(0.37f, 0.62f + 0.05f * (k % 2), 0.2f), 0.02f, 0.04f, ConePen.Ash));
        r.Add(SolidShape.Round, CityLooks.SpringWater, V(0f, 0.44f, 0f), V(1.7f, 0.05f, 1.7f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) p.Block(Lava, V(s * 1.05f - 0.2f, -0.3f, -0.2f), V(s * 1.05f + 0.2f, 2.1f, 0.2f), 0.05f, 0.05f);
        p.Block(ConePen.Pumice, V(-1.4f, 2.1f, -0.26f), V(1.4f, 2.36f, 0.26f), 0.05f, 0.04f);
        p.Bar(CityLooks.Rope, V(0f, 2.1f, 0f), V(0f, 1.15f, 0f), 0.04f);
        p.Jar(V(0f, 0.72f, 0f), 0.36f, 0.42f, Rust, 9);
        foreach (float s in new[] { -1f, 1f }) p.Ball(V(s * 1.05f, 2.5f, 0f), 0.3f, s < 0f ? ConePen.Blue : ConePen.Green, 9);
        for (int k = 0; k < 2; k++) p.Jar(V(-0.4f + 0.75f * k, 0f, -1.55f), 0.4f, 0.55f, k == 0 ? Rust : ConePen.Ash, 9);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        var p = new ConePen(r);
        p.Block(Lava, V(-0.42f, -0.4f, -0.42f), V(0.42f, 0.7f, 0.42f), 0.08f, 0.08f);
        p.Block(ConePen.Clinker, V(-0.3f, 0.7f, -0.3f), V(0.3f, high - 0.75f, 0.3f), 0.1f, 0.1f);
        p.Block(ConePen.Pumice, V(-0.42f, high - 0.78f, -0.42f), V(0.42f, high - 0.6f, 0.42f), 0f, 0f);
        p.Turned(V(0f, high - 0.6f, 0f), new[] { new Vector2(0.16f, 0f), new Vector2(0.34f, 0.2f), new Vector2(0.36f, 0.42f), new Vector2(0.2f, 0.72f), new Vector2(0.11f, 0.92f), new Vector2(0.13f, 1f) }, 12, ConePen.Amber);
        r.Glow(SolidShape.Round, ConePen.Amber, V(0f, high - 0.2f, 0f), Vector3.one * 0.52f, Quaternion.identity);
    }

    protected override void Boat(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        ConeLandingWorks.Hull(p, 4.6f + 1.1f * U(seed, 1, 11223), seed % 97, false, true);
        foreach (float s in new[] { -1f, 1f }) p.Bar(Ohia, V(s * 1.15f, -0.25f, 0.3f), V(s * 0.62f, 0.55f, 0.25f), 0.1f);
        foreach (float z in new[] { -1.1f, 1.1f }) p.Bar(CityLooks.OldLog, V(-0.9f, 0.02f, z), V(0.9f, 0.02f, z), 0.18f, SolidShape.Round);
    }

    protected override void Fire(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        for (int k = 0; k < 9; k++) p.Moved(ConePen.Way(40f * k) * 0.74f, 40f * k, () => p.Block(ConePen.Pick(ConePen.Lavas, seed, k), V(-0.26f, -0.1f, -0.16f), V(0.26f, 0.32f, 0.16f), 0.03f, 0.04f));
        p.Poly(CityLooks.Soot, Vector3.up, V(-0.55f, 0.08f, -0.55f), V(0.55f, 0.08f, -0.55f), V(0.55f, 0.08f, 0.55f), V(-0.55f, 0.08f, 0.55f));
        BoneHomes.Flame(r, V(0f, 0.1f, 0f), 0.6f, seed);
        BoneSkin.Smoke(r, V(0f, 1.5f, 0f), 0.8f);
        p.Jar(V(0.62f, 0.32f, 0.38f), 0.34f, 0.4f, Rust, 9);
    }

    protected override void Bench(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        p.Block(ConePen.Sheen, V(-1.05f, -0.2f, -0.26f), V(1.05f, 0.42f, 0.26f), 0.03f, 0.03f, ConePen.Ash);
        p.Block(CityLooks.FlameDeep, V(-0.8f, 0.42f, -0.2f), V(-0.1f, 0.48f, 0.2f));
        if (seed % 2 == 0) p.Bottle(V(0.7f, 0.44f, 0f), 0.13f, 0.3f, ConePen.Glasses[seed % 5]);
    }

    protected override void Stall(KitRecipe r, int seed, string goods) => new ConePen(r).Moved(Vector3.zero, 180f, () => ConeLandingWorks.Stall(new ConePen(r), 6 * (seed % 30) + int.Parse(goods), 2.3f));

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        var p = new ConePen(r);
        foreach (float z in new[] { 0f, length }) foreach (float s in new[] { -1f, 1f }) p.Bar(Ohia, V(s * 0.55f, -0.25f, z), V(-s * 0.08f, 2.25f, z), 0.09f, SolidShape.Round);
        p.Bar(Ohia, V(0f, 2.1f, -0.25f), V(0f, 2.1f, length + 0.25f), 0.08f, SolidShape.Round);
        bool fish = seed % 2 == 0;
        for (int k = 1; k < length / 0.4f; k++)
        {
            float z = 0.4f * k;
            if (fish) p.Moved(V(0f, 1.72f, z), 0f, () => ConeRooms.Tuna(p, Vector3.zero, 0.62f, 0f, 80f));
            else p.Both(new[] { CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Linen, CityLooks.Indigo }[(k + seed) % 4], V(-0.02f, 2.08f, z), V(-0.02f, 2.08f, z + 0.34f), V(0.06f, 1.1f - 0.2f * U(seed, k, 11225), z + 0.33f), V(0.06f, 1.1f, z));
        }
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        r.Box(CityLooks.Soot, V(-wide * 0.5f, -0.05f, -0.24f), V(wide * 0.5f, 0.12f, 0.24f));
        for (float a = -wide * 0.5f + 0.35f; a < wide * 0.5f - 0.1f; a += crop == 1 ? 0.45f : 0.6f)
        {
            r.Add(SolidShape.Dome, crop == 2 ? CityLooks.Leafage : CityLooks.LeafDeep, V(a, 0.22f, 0f), V(0.46f, 0.36f + 0.1f * U(seed, (int)(a * 9f), 11227), 0.42f), Quaternion.Euler(0f, 60f * a, 0f));
            if (crop != 2) r.Add(SolidShape.Dome, crop == 1 ? CityLooks.FlameDeep : CityLooks.Saffron, V(a + 0.08f, 0.4f, -0.08f), V(0.13f, 0.12f, 0.13f), Quaternion.identity);
        }
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        var p = new ConePen(r);
        float turn = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, long_ = new Vector2(to.x, to.z).magnitude;
        p.Moved(Vector3.zero, turn, () =>
        {
            for (int k = 0; k < 2; k++) p.Block(ConePen.Pick(ConePen.Lavas, seed, k), V(-0.17f, -0.3f + to.y * k * 0.5f, long_ * k * 0.5f), V(0.17f, 0.5f + to.y * (k + 0.5f) * 0.5f + 0.06f * U(seed, k, 11229), long_ * (k + 1) * 0.5f + 0.02f), 0.03f, 0f);
            if (seed % 3 == 0) p.Bottle(V(0f, 0.5f, long_ * 0.3f), 0.15f, 0.26f, ConePen.Glasses[seed % 5]);
        });
    }

    protected override void Animal(KitRecipe r, int seed) => ConeLandingWorks.Goat(new ConePen(r), Vector3.zero, 0f, seed % 89, false);

    protected override void Fuel(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        for (int layer = 0; layer < 4; layer++)
            for (int k = 0; k < 5 - layer; k++) p.Bar(k % 3 == 0 ? CityLooks.OldLog : Ohia, V((k - (4 - layer) * 0.5f) * 0.24f, 0.11f + 0.2f * layer, -0.5f), V((k - (4 - layer) * 0.5f) * 0.24f, 0.11f + 0.2f * layer, 0.5f), 0.21f, SolidShape.Round);
    }

    protected override void Line(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        foreach (float x in new[] { -1.5f, 1.5f }) p.Bar(Ohia, V(x, -0.3f, 0f), V(x, 2.15f, 0f), 0.09f, SolidShape.Round);
        p.Washing(V(-1.5f, 2.05f, 0f), V(1.5f, 2.05f, 0f), 0.12f, 4, seed % 91);
    }

    protected override void Find(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        p.Block(ConePen.Clinker, V(-0.5f, -0.2f, -0.16f), V(0.5f, 0.5f, 0.16f), 0.05f, 0.04f);
        for (int k = 0; k < 7; k++) p.Bottle(V(-0.42f + 0.14f * k, 0.5f, 0f), 0.09f, 0.16f, ConePen.Glasses[k % 5], 6);
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        if (h.lot.part != HomesPart.Home) return;
        l.Loose("pots", h.Spot(w * 0.55f, d + 0.75f), turn, 0.5f, own((r, s) =>
        {
            var p = new ConePen(r);
            p.Block(Lava, V(-0.42f, -0.1f, -0.36f), V(0.42f, 0.42f, 0.36f), 0.05f, 0.05f, CityLooks.Soot);
            p.OhiaTree(V(0f, 0.36f, 0f), 2f + 0.5f * U(s, 1, 11231), s % 97, 0.7f);
        }), true, false, 10);
        l.Loose("a jar row", h.Spot(-side * (w + 0.8f), d * 0.4f), turn, 0.6f, own((r, s) =>
        {
            var p = new ConePen(r);
            for (int k = 0; k < 4; k++) p.Jar(V(-0.32f + 0.36f * (k % 2), 0f, -0.3f + 0.4f * (k / 2)), 0.33f, 0.4f + 0.1f * k, k % 2 == 0 ? Rust : ConePen.Ash, 8);
        }), true, false, 10);
    }

    static void Kiln(KitRecipe r, int seed, float fat, float high)
    {
        var p = new ConePen(r);
        ConeWorkKit.BottleKiln(p, Vector3.zero, fat, high, seed % 83, true);
        BoneSkin.Smoke(r, V(0f, high, 0f), 1.1f);
    }

    static void WarmSand(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        for (int k = 0; k < 14; k++) p.Moved(ConePen.Way(360f * k / 14f) * 1.45f, 360f * k / 14f, () => p.Block(ConePen.Pick(ConePen.Lavas, seed, k), V(-0.31f, -0.2f, -0.15f), V(0.31f, 0.2f + 0.07f * (k % 3), 0.15f), 0.03f, 0.04f));
        r.Add(SolidShape.Smooth, CityLooks.Soot, V(0f, 0.06f, 0f), V(2.7f, 0.16f, 2.7f), Quaternion.identity, 20);
        for (int k = 0; k < 7; k++)
        {
            var at = ConePen.Way(51f * k + seed % 50) * (k == 0 ? 0f : 0.55f + 0.35f * (k % 2));
            p.Solid(SolidShape.Dome, CityLooks.Soot, at + V(0f, 0.1f, 0f), V(0.62f, 0.12f, 0.62f));
            if (k % 3 == 0) p.Jar(at + V(0f, 0.04f, 0f), 0.36f, 0.26f, Rust, 8);
            else p.Solid(SolidShape.Dome, CityLooks.BreadCrust, at + V(0f, 0.18f, 0f), V(0.4f, 0.18f, 0.36f), 40f * k);
        }
        p.Bar(Ohia, V(1.1f, 0.2f, -1.3f), V(0.1f, 0.34f, 0.2f), 0.05f);
        p.Solid(SolidShape.Box, CityLooks.WornPlank, V(0.02f, 0.32f, 0.36f), V(0.32f, 0.04f, 0.4f), 38f);
        BoneSkin.Smoke(r, V(0f, 0.4f, 0f), 0.3f);
    }

    protected override (string name, float half, float high)? Gate => ("the standing stones", 1.7f, 4.6f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        var p = new ConePen(r);
        foreach (float s in new[] { -1f, 1f })
        {
            ConeLandingWorks.Standing(p, V(s * (half + 0.55f), 0f, 0f), high * (s < 0f ? 1f : 0.86f), seed % 71 + (int)s);
            p.Jar(V(s * (half + 0.5f), 0f, -1f), 0.42f, 0.5f, Rust, 9);
        }
        p.Floats(V(-half - 0.5f, high * 0.8f, 0f), V(half + 0.5f, high * 0.72f, 0f), 0.55f, 7, seed % 71, 0.24f, 0f);
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        bool farm = laid.home.kind == HomesKind.Farmstead;
        var lee = laid.middle + laid.Lee * (farm ? 9f : 13f);
        l.Loose("the kiln that never goes out", lee, HomesLaying.Heading(lee - laid.middle), farm ? 1.3f : 1.7f, own((r, s) => Kiln(r, s, farm ? 0.95f : 1.3f, farm ? 3.6f : 5f)), false, false, 90);
        l.Loose("the warm sand", laid.middle + IslandShape.Compass(HomesLaying.Heading(laid.Lee) + 70f) * 6f, 20f, 1.75f, own(WarmSand), false, false, 90);
    }

    static void FirePot(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        for (int k = 0; k < 3; k++) p.Block(ConePen.Pick(ConePen.Lavas, seed, k), V(-1.2f + 0.32f * k, 0.3f * k - 0.1f, -1.2f + 0.32f * k), V(1.2f - 0.32f * k, 0.3f * (k + 1), 1.2f - 0.32f * k), 0.03f, 0.03f, ConePen.Ash);
        foreach (float x in new[] { -0.48f, 0.48f }) foreach (float z in new[] { -0.48f, 0.48f }) p.Bar(Ohia, V(x, 0.9f, z), V(x, 2.5f, z), 0.1f);
        for (int k = 0; k < 4; k++) p.Moved(V(0f, 2.5f, 0f), 90f * k, () => p.Poly(Rust, V(0f, 1f, -1f), V(-0.85f, 0f, -0.85f), V(0.85f, 0f, -0.85f), V(0f, 0.8f, 0f)));
        p.Jar(V(0f, 0.9f, 0f), 0.62f, 0.7f, Rust, 12);
        p.Bar(CityLooks.Rope, V(-0.33f, 1.45f, 0f), V(0f, 2.2f, 0f), 0.03f);
        p.Bar(CityLooks.Rope, V(0.33f, 1.45f, 0f), V(0f, 2.2f, 0f), 0.03f);
        BoneHomes.Flame(r, V(0f, 1.45f, 0f), 0.25f, seed);
    }

    static void BrowKiln(KitRecipe r, int seed)
    {
        var p = new ConePen(r);
        ConeWorkKit.BottleKiln(p, Vector3.zero, 2.1f, 10f, seed % 83, false);
        p.Block(Lava, V(-2.6f, -0.8f, -2.6f), V(2.6f, 0.06f, 2.6f), 0.2f, 0.2f);
        BoneSkin.Smoke(r, V(0f, 10f, 0f), 1.6f);
    }

    public override HomesOdd Brow { get; } = new() { name = "the kiln on the brow", told = "a lime kiln as tall as a mast on the brow of the hill, with always a thread of smoke: it is how a boat knows somebody is in", high = 10f, reach = 2.9f, make = BrowKiln };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the pot the fire came in", told = "the clay pot their grandmother carried the fire here in, eleven days by boat, fed with her own chair at the end; it still has fire in it", place = HomesPlace.Heart, high = 3.3f, reach = 1.7f, make = FirePot },
        new() { name = "the glass tree", told = "a dead tree hung with every float that ever cracked in the blowing: at noon the ground under it is five colours, and the children lie in the blue", place = HomesPlace.Height, high = 5.5f, reach = 2f, make = (r, seed) =>
        {
            var p = new ConePen(r);
            var top = V(0.1f, 2.4f, 0f);
            p.Bar(CityLooks.GreyLog, V(0f, -0.3f, 0f), top, 0.42f, SolidShape.Round);
            for (int k = 0; k < 8; k++)
            {
                Vector3 way = ConePen.Way(45f * k + 20f * U(seed, k, 11241)), elbow = top + way * (0.7f + 0.3f * U(seed, k, 11243)) + Vector3.up * (0.8f + 0.7f * U(seed, k, 11245)), tip = elbow + way * 0.9f + Vector3.up * (0.4f + 1.1f * U(seed, k, 11247));
                p.Bar(CityLooks.GreyLog, top + Vector3.down * 0.2f, elbow, 0.17f, SolidShape.Round);
                p.Bar(CityLooks.GreyLog, elbow, tip, 0.09f, SolidShape.Round);
                for (int j = 0; j < 3; j++) p.Float(Vector3.Lerp(elbow, tip, 0.2f + 0.4f * j), 0.4f + 0.7f * U(seed, k * 3 + j, 11249), 0.24f + 0.12f * U(seed, k + j, 11251), ConePen.Glasses[(k + j * 2) % 5]);
            }
        } },
        new() { name = "the warm stone", told = "a slab laid over the kiln's flue, wide enough for five: there is always somebody asleep on it, and it is always somebody else's turn", place = HomesPlace.Heart, high = 1f, reach = 2f, make = (r, seed) =>
        {
            var p = new ConePen(r);
            p.Block(Rust, V(-1.7f, -0.3f, -1.1f), V(1.7f, 0.36f, 1.1f), 0.08f, 0.08f);
            p.Block(ConePen.Pumice, V(-1.85f, 0.36f, -1.25f), V(1.85f, 0.55f, 1.25f), 0.03f, 0.03f);
            for (int k = 0; k < 4; k++) p.Block(new[] { CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Linen, CityLooks.Indigo }[k], V(-1.55f + 0.8f * k, 0.55f, -1f), V(-0.95f + 0.8f * k, 0.6f, 0.85f));
            p.Turned(V(2.1f, 0f, 0f), new[] { new Vector2(0.34f, 0f), new Vector2(0.24f, 0.9f), new Vector2(0.2f, 1.9f), new Vector2(0.26f, 2.05f), new Vector2(0.12f, 2f) }, 10, Rust);
            BoneSkin.Smoke(r, V(2.1f, 2.1f, 0f), 0.4f);
        } },
        new() { name = "the stone that looks home", told = "a black stone with a round hole through it, set so that on three clear days in the year one sees the plume of the mountain in it", place = HomesPlace.Height, high = 4.4f, reach = 1.6f, make = (r, seed) =>
        {
            var p = new ConePen(r);
            foreach (float s in new[] { -1f, 1f }) p.Block(Lava, V(s * 0.72f - 0.36f, -0.4f, -0.3f), V(s * 0.72f + 0.36f, 3.3f, 0.3f), 0.05f, 0.05f);
            p.Block(ConePen.Clinker, V(-1.1f, -0.4f, -0.34f), V(1.1f, 1.5f, 0.34f), 0.05f, 0.05f);
            p.Block(ConePen.Clinker, V(-1.05f, 2.45f, -0.3f), V(1.05f, 4.1f, 0.3f), 0.4f, 0.06f);
            p.Lathe(V(0f, 1.98f, -0.32f), new[] { new Vector2(0.4f, 0f), new Vector2(0.5f, 0.01f) }, 14, (_, _) => ConePen.Pumice);
            p.Block(ConePen.Sheen, V(-0.7f, -0.2f, -1.5f), V(0.7f, 0.42f, -1f), 0.03f, 0.03f, ConePen.Ash);
        } },
        new() { name = "the glass bell", told = "a bell blown of green glass, that nobody dares to ring: the wind does, about once a winter, and the whole island holds its breath", place = HomesPlace.Shore, high = 3.4f, reach = 1.5f, make = (r, seed) =>
        {
            var p = new ConePen(r);
            foreach (float s in new[] { -1f, 1f }) p.Block(Lava, V(s * 1.05f - 0.24f, -0.4f, -0.24f), V(s * 1.05f + 0.24f, 2.9f, 0.24f), 0.07f, 0.07f);
            p.Block(ConePen.Pumice, V(-1.45f, 2.9f, -0.3f), V(1.45f, 3.2f, 0.3f), 0.05f, 0.04f);
            p.Bar(CityLooks.Rope, V(0f, 2.9f, 0f), V(0f, 2.45f, 0f), 0.06f);
            p.Turned(V(0f, 1.45f, 0f), new[] { new Vector2(0.56f, 0f), new Vector2(0.44f, 0.22f), new Vector2(0.36f, 0.62f), new Vector2(0.2f, 0.92f), new Vector2(0f, 1.02f) }, 14, ConePen.Green);
            p.Ball(V(0f, 1.38f, 0f), 0.2f, ConePen.Ruby, 8);
        } },
    };
}
