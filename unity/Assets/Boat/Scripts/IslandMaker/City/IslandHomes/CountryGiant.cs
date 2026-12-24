using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the sleeping giant on islands that keep still (HomesHand). They grew up on a back that turns over, and they do not take the hill's word for it: everything is tied down. The house is the city's lashed girth house on its raft of poles (GiantLandingKit), its scales made up with the island's own shingle and two great ropes thrown over it to stones; the old one's hut hangs from three poles; the goats, the boats, the bucket and the cabbages are on cords. By each door a hollow cane goes down into the ground with a shell at its top, and the first one up lays an ear to it. Who lives there and what they do is GiantHousehold's, by trade.
public sealed class CountryGiant : CountryHand
{
    public const string House = "country girth house", Basket = "country hung basket", Tent = "country tied tent", Scale = "country turned scale";
    public static readonly string[] Kinds = { House, Basket, Tent, Scale };
    public const float Harness = 0.8f, Before = 1.4f, Legs = 0.55f;

    const string Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket, Great = CityLooks.GreatRope, Red = CityLooks.Dulse;

    public override string People => "giant";
    public override string Keeps => "Goat";
    public override bool TiesThem => true;
    public override string Country => "the people of the sleeping giant";
    public override (string name, string shown)[] Goods { get; } = new[] { ("lashing cord", "ropes"), ("goat's cheese", "loaves"), ("lidded baskets", "baskets"), ("woven mats", "cloth"), ("dried fish", "fish"), ("knotted nets", "ropes") };
    static readonly string[] makers = { "knot tier", "goat keeper", "basket maker", "mat weaver", "fish drier", "net knotter" };
    public override string[] Finds { get; } = new[] { "a pearl on a cord, hung where it can swing: it has worn no mark", "a scale with a child's height cut in it, nine winters, the last with no name", "a knot tied round nothing, and a flat stone to sit on beside it" };
    public override PersonDress Dress => PersonDress.Light;
    public override string[] Cloths { get; } = { CityLooks.Bleached, CityLooks.DriedWeed, CityLooks.DulseWeave, CityLooks.OldWeed, CityLooks.Bleached, CityLooks.Cloth };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.PearlLit, 0.42f, 1.5f), new(CityLooks.Ember, 0.15f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.Drift, CityLooks.OldPlank, CityLooks.OldLog };
    protected override string Beast => "a goat";
    protected override int Herd => 4;

    static readonly Dictionary<string, GiantHousehold> trades = new()
    {
        ["knot tier"] = H("the ropewalker's house", GiantWork.Lashing, GiantLay.Along, CityLooks.OldWeed, CityLooks.Linen),
        ["goat keeper"] = H("the goat herd's house", GiantWork.Goats, GiantLay.Long, CityLooks.Linen, CityLooks.DriedWeed),
        ["basket maker"] = H("the basket maker's house", GiantWork.Baskets, GiantLay.Round, CityLooks.Bleached, CityLooks.Madder),
        ["mat weaver"] = H("the weed weaver's house", GiantWork.Weave, GiantLay.Along, CityLooks.DulseWeave, CityLooks.Woad),
        ["fish drier"] = H("the fishmonger's house", GiantWork.Fish, GiantLay.Across, CityLooks.Linen, CityLooks.Woad),
        ["net knotter"] = H("the net mender's house", GiantWork.Nets, GiantLay.Across, CityLooks.Cloth, CityLooks.Woad),
        ["drum maker"] = H("the drum maker's house", GiantWork.Drums, GiantLay.Round, CityLooks.Madder, CityLooks.OldWeed),
        ["cord dyer"] = H("the cord dyer's house", GiantWork.Dyeing, GiantLay.Across, CityLooks.DulseWeave, CityLooks.Madder),
        ["boat lasher"] = H("the boat lasher's house", GiantWork.BoatLash, GiantLay.Along, CityLooks.Cloth, CityLooks.DulseWeave),
        ["shell picker"] = H("the pearl picker's house", GiantWork.Pearls, GiantLay.Along, CityLooks.Woad, CityLooks.Linen),
        ["twine spinner"] = H("the knot maker's house", GiantWork.Ropewalk, GiantLay.Long, CityLooks.Madder, CityLooks.Bleached),
        ["cheese presser"] = H("a hut", GiantWork.Goats, GiantLay.Along, CityLooks.DriedWeed, CityLooks.Linen),
        ["cord picker"] = H("a hut", GiantWork.Lashing, GiantLay.Along, CityLooks.DriedWeed, CityLooks.DulseWeave),
        ["shell breaker"] = H("a hut", GiantWork.Barnacles, GiantLay.Along, CityLooks.Cloth, CityLooks.Madder),
        ["mat plaiter"] = H("a hut", GiantWork.Weave, GiantLay.Along, CityLooks.OldWeed, CityLooks.Madder),
        ["old listener"] = H("a hut", GiantWork.Breath, GiantLay.Across, CityLooks.Linen, CityLooks.DulseWeave, 1, 0),
        ["goat house"] = H("a hut", GiantWork.Weave, GiantLay.Along, CityLooks.DriedWeed, CityLooks.Linen, 1, 1),
        ["cord store"] = H("a hut", GiantWork.Barnacles, GiantLay.Along, CityLooks.DriedWeed, CityLooks.DulseWeave, 1, 1),
        [HomesLot.BoatHouse] = H("a hut", GiantWork.Barnacles, GiantLay.Along, CityLooks.Woad, CityLooks.Cloth, 1, 0),
    };

    static GiantHousehold H(string own, GiantWork work, GiantLay lay, string cover, string second, int grown = 2, int children = 1) => new(own, children, grown > 1 ? "home|home" : "home", work, lay, "", cover, second);

    public static GiantHousehold HomeOf(string name)
    {
        foreach (var (trade, home) in trades)
            if (name.EndsWith($" {trade}'s") || name.Contains($" {trade}")) return home;
        return null;
    }

    static string Shingle(string biome) => biome switch
    {
        "thorn" or "salt" or "glass" or "dryreef" or "palms" or "mangrove" => CityLooks.PalmLeaf,
        "bamboo" or "jungle" or "pines" or "downs" or "moor" => CityLooks.ShipGrey,
        _ => CityLooks.Slate,
    };

    protected override void Restuffed(KitRecipe r, string biome)
    {
        if (biome != WorldSites.GiantBiome) Turned(r, biome);
    }

    static void Turned(KitRecipe r, string biome)
    {
        string shingle = Shingle(biome);
        bool dry = shingle == CityLooks.PalmLeaf;
        CountryLooks.Turned(r, look => look switch
        {
            GiantGrowth.Scale => shingle,
            CityLooks.ScaleEdge => dry ? CityLooks.DryLeaf : CityLooks.GreyLog,
            GiantGrowth.Barnacle => CityLooks.Rubble,
            CityLooks.DriedWeed => dry ? CityLooks.HomeGrey : look,
            CityLooks.OldWeed => dry ? CityLooks.HomeDark : look,
            GiantGrowth.Weed => dry ? CityLooks.HomeGrey : look,
            GiantGrowth.WornWeed => dry ? CityLooks.HomeGrey : look,
            GiantGrowth.Thicket => CityLooks.Drift,
            GiantGrowth.WornThicket => CityLooks.OldLog,
            _ => look,
        });
    }

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        bool whole = h.kit == House;
        float aside = whole ? Harness : 0.3f, wide = h.wide - 2f * aside, deep = h.deep - Before;
        int form = h.kit switch { House => h.seed % 3 == 0 ? 0 : h.seed % 3 == 1 ? 1 : 2, Basket => 2, Tent => 3, _ => 1 };
        Func<Vector2, float> under = below == null ? _ => -Legs : p => below(p + new Vector2(aside, Before));
        var own = new SettlementBuilding(h.at, h.front, wide, deep, h.floor, h.eaves, h.rise, h.wall, h.roof, (form & 1) == 1, (form & 2) == 2, h.seed, h.household, h.walling, whole ? GiantLandingKit.GirthHouse : GiantLandingKit.FlankHut, sideOn: true);
        var made = GiantLandingKit.Make(own, under);
        var r = made.Shifted(new Vector3(aside, 0f, Before), h.kit, h.wide, h.deep);
        var g = new Grown(r) { thrifty = true };
        if (whole) Tied(g, own, under, new Vector3(aside, 0f, Before));
        Ear(g, new Vector3(aside + 0.45f, 0f, Before + (whole ? 0.5f : 0.35f)), under(new Vector2(0.45f, 0.4f)), h.seed);
        var hole = r.storeys.Count > 0 ? r.storeys[0] : null;
        if (hole != null && h.household.lived) BoneSkin.Smoke(r, new Vector3(h.wide * 0.5f, hole.hi.y, Mathf.Lerp(hole.lo.z, hole.hi.z, 0.42f)), 0.8f);
        r.block.Clear();
        r.Block(SolidShape.Prism, whole ? GiantGrowth.Scale : GiantGrowth.WornWeed, new Vector3(aside, 0f, Before), new Vector3(h.wide - aside, whole ? h.eaves + h.rise : 3.4f, h.deep));
        if (!h.household.lived) r.grown.RemoveAll(s => s.within && s.look is CityLooks.Bleached or CityLooks.Woad or CityLooks.DriedWeed);
        string biome = h.wall.StartsWith("country ") ? h.wall.Substring(8) : "";
        if (biome == WorldSites.GiantBiome) return r;
        foreach (var skin in r.grown.Where(s => s.shown == GrownShown.Whole && !s.within && s.look.StartsWith(GiantGrowth.Barnacle))) Bared(skin);
        Turned(r, biome);
        return r;
    }

    const float BarnacleMost = 0.003f;

    static void Bared(GrownSkin skin)
    {
        for (int k = skin.triangles.Count - 3; k >= 0; k -= 3)
        {
            Vector3 a = skin.vertices[skin.triangles[k]], b = skin.vertices[skin.triangles[k + 1]], c = skin.vertices[skin.triangles[k + 2]];
            if (Vector3.Cross(b - a, c - a).magnitude * 0.5f < BarnacleMost) skin.triangles.RemoveRange(k, 3);
        }
    }

    static void Tied(Grown g, SettlementBuilding h, Func<Vector2, float> ground, Vector3 off)
    {
        float half = h.wide * 0.5f, cx = off.x + half;
        var f = new ShellForm { at = off + new Vector3(half, 0f, 0f), half = half - 0.12f, eaves = h.eaves + 0.15f * CapGrowth.U(h.seed, 1, 8811), rise = h.rise + 0.35f * CapGrowth.U(h.seed, 2, 8811), front = 0.75f, back = h.deep - 0.05f, droop = 0.42f + 0.16f * CapGrowth.U(h.seed, 4, 8811), close = 0.88f, number = Mathf.Abs(h.seed) % 1000, bands = h.lean ? 2 : 1 };
        foreach (float v in new[] { 0.3f, 0.64f })
        {
            float z = GiantGrowth.OnShell(f, 0f, v).z;
            var line = new List<Vector3>();
            float Low(float side) => ground(new Vector2(half + side * (half + 0.62f), z - off.z));
            line.Add(new Vector3(cx - half - 0.66f, Low(-1f) + 0.12f, z - 0.1f));
            for (int k = 0; k <= 12; k++)
            {
                var p = GiantGrowth.OnShell(f, k / 6f - 1f, v);
                line.Add(p + (p - f.at - new Vector3(0f, f.eaves * 0.6f, z - f.at.z)).normalized * 0.13f);
            }
            line.Add(new Vector3(cx + half + 0.66f, Low(1f) + 0.12f, z - 0.1f));
            var was = g.shown;
            g.shown = GrownShown.Whole;
            GiantGrowth.Laid(g, line, 0.085f, h.seed, true);
            g.shown = GrownShown.Plain;
            GiantGrowth.Laid(g, line, 0.085f, h.seed, false);
            g.shown = was;
            foreach (float side in new[] { -1f, 1f })
            {
                var at = new Vector3(cx + side * (half + 0.66f), Low(side) + 0.1f, z - 0.1f);
                CapGrowth.Boulder(g, at, new Vector3(0.34f, 0.3f, 0.36f), 70f * v, h.seed + (int)side, CityLooks.Rubble);
                GiantGrowth.Turns(g, at + Vector3.up * 0.1f, Vector3.right, 0.26f, 2, 0.045f, side * (v - 0.5f) > 0f ? Red : Great);
            }
        }
    }

    static void Ear(Grown g, Vector3 at, float low, int seed)
    {
        g.Tube(new[] { new Vector3(at.x, low - 0.2f, at.z), new Vector3(at.x + 0.02f, 0.5f, at.z), new Vector3(at.x, 1.16f, at.z) }, t => 0.045f - 0.008f * t, 8, (_, j) => j == 1 ? WornThicket : Thicket);
        g.Sheet(12, 3, (i, j) => new Vector3(at.x, 1.14f, at.z) + Quaternion.Euler(-35f, 0f, 20f) * new Vector3(Mathf.Cos(Round * i / 12f) * (0.03f + 0.045f * j), 0.06f * j, Mathf.Sin(Round * i / 12f) * (0.03f + 0.045f * j)), (_, _) => GiantGrowth.Pearl, true, true);
        g.Sheet(12, 3, (i, j) => new Vector3(at.x, 1.15f, at.z) + Quaternion.Euler(-35f, 0f, 20f) * new Vector3(Mathf.Cos(Round * i / 12f) * (0.03f + 0.045f * j), 0.06f * j, Mathf.Sin(Round * i / 12f) * (0.03f + 0.045f * j)), (_, _) => CityLooks.ScaleInner, true);
        GiantGrowth.Turns(g, new Vector3(at.x, 1.08f, at.z), Vector3.up, 0.045f, 4, 0.016f, Red);
    }

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House_(string trade, int k, bool large = false)
        {
            var l = new HomesLot { kit = House, form = "girth house", trade = trade, wide = 2f * Harness + (large ? 5.5f : 4.9f) + 0.3f * U(seed, k, 11111), deep = Before + (large ? 7.4f : 6.7f) + 0.3f * U(seed, k, 11113), high = 1.5f };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Hut(string kit, string trade, int k, HomesPart part = HomesPart.Home)
        {
            var l = new HomesLot { kit = kit, form = trade == HomesLot.BoatHouse ? HomesLot.BoatHouse : kit == Basket ? "hung basket" : kit == Tent ? "tied tent" : "turned scale", trade = trade, part = part, wide = 0.6f + (kit == Scale ? 4f : kit == Tent ? 4.4f : 4.2f), deep = Before + (kit == Tent ? 5f : 5.2f), high = 2.15f };
            if (part == HomesPart.Home) HomesHands.Household(l, seed, k);
            return l;
        }
        string first = makers[Good(seed, makers.Length)];
        var order = trades.Keys.Take(11).Where(t => t != first).OrderBy(t => U(seed, t.Length * 13 + t[1], 11117)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House_(first, 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Hut(Tent, "goat house", 1, HomesPart.Barn));
            if (homes > 3)
            {
                lots.Add(Hut(Basket, "old listener", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 11119) < 0.5f ? 2 : 1;
            }
            lots.Add(Hut(Scale, HomesLot.BoatHouse, 4, HomesPart.Work));
            return lots;
        }
        lots.Add(House_(first, 0, true));
        for (int k = 1; k < homes; k++) lots.Add(k == 1 ? Hut(Basket, "old listener", k) : k < 9 && U(seed, k, 11121) < 0.45f ? Hut(k % 2 == 0 ? Basket : Tent, k % 2 == 0 ? k % 4 == 0 ? "cheese presser" : "cord picker" : k % 4 == 1 ? "shell breaker" : "mat plaiter", k) : House_(order[k % order.Count], k));
        lots.Insert(Mathf.Min(3, lots.Count), Hut(kind == HomesKind.Hamlet ? Tent : Scale, kind == HomesKind.Hamlet ? "cord store" : HomesLot.BoatHouse, 20, HomesPart.Work));
        if (kind == HomesKind.Village) lots.Add(Hut(Tent, "goat house", 21, HomesPart.Barn));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor + Legs, h.lot.high, h.lot.kit == House ? 2.1f : 0.5f, $"country {biome}", GiantGrowth.Scale, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Plank, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.wide * 0.5f - (h.lot.kit == House ? Harness : 0.3f) - 0.75f;

    static float Flat(float x, float z) => 0f;

    static void Put(KitRecipe r, KitRecipe piece, float turn = 0f) => r.Place(piece, 0f, 0f, turn, 0f);

    protected override void Well(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 11; k++) CapGrowth.Boulder(g, V(Mathf.Cos(Round * k / 11f) * 0.95f, 0.16f + 0.05f * (k % 2), Mathf.Sin(Round * k / 11f) * 0.95f), V(0.33f, 0.3f, 0.28f), -360f * k / 11f, seed + k, CityLooks.Rubble);
        r.Add(SolidShape.Round, CityLooks.FreshWater, V(0f, 0.22f, 0f), V(1.6f, 0.05f, 1.6f), Quaternion.identity);
        GiantLandingYards.Tripod(g, Flat, 1.5f, 2.9f, seed % 5);
        CapGrowth.Rope(g, V(0f, 2.85f, 0f), V(0f, 1.18f, 0f), 0f, 0.035f, 1, Great);
        GiantLandingYards.Basket(g, V(0f, 0.72f, 0f), 0.24f, seed, CityLooks.FreshWater);
        CapGrowth.Rope(g, V(0f, 1.1f, 0f), V(1.9f, 0.12f, 0.9f), 0.35f, 0.028f, 7, Red);
        CapGrowth.Boulder(g, V(1.9f, 0.08f, 0.9f), V(0.22f, 0.18f, 0.2f), 20f, seed, CityLooks.Rubble);
        for (int k = 0; k < 3; k++) GiantGrowth.KnottedCord(g, V(0.12f * (k - 1f), 2.85f, 0.05f), 0.5f + 0.15f * k, 3, seed + k);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        var g = new Grown(r) { thrifty = true };
        g.Tube(new[] { V(0f, -0.1f, 0f), V(-0.14f, high * 0.45f, 0f), V(0.02f, high * 0.85f, 0f), V(0.4f, high, 0f), V(0.85f, high - 0.08f, 0f), V(1.02f, high - 0.32f, 0f) }, t => 0.11f - 0.05f * t, 8, (_, j) => j % 3 == 0 ? WornThicket : Thicket);
        GiantGrowth.Pad(g, Vector3.zero, 0.42f, seed);
        GiantGrowth.Turns(g, V(0.01f, high * 0.8f, 0f), Vector3.up, 0.09f, 5, 0.026f, Red);
        foreach (float s in new[] { -1f, 1f })
        {
            CapGrowth.Rope(g, V(0f, high * 0.8f, 0f), V(-0.5f, 0.05f, s * 1.5f), 0.05f, 0.03f, 3, Great);
            CapGrowth.Boulder(g, V(-0.5f, 0.05f, s * 1.5f), V(0.2f, 0.17f, 0.2f), 0f, seed, CityLooks.Rubble);
        }
        GiantGrowth.Lamp(r, g, V(1f, high - 0.3f, 0f), 0.4f, 0.27f);
    }

    protected override void Boat(KitRecipe r, int seed)
    {
        Put(r, GiantLandingWorks.Boat(2 * (seed % 40) + 1, true, false, _ => 0f, Vector2.zero));
        var g = new Grown(r) { thrifty = true };
        foreach (float z in new[] { -0.9f, 0.9f })
        {
            CapGrowth.Rope(g, V(-1.45f, 0.06f, z), V(-0.7f, 0.86f, z), 0f, 0.035f, 1, Great);
            CapGrowth.Rope(g, V(-0.7f, 0.86f, z), V(0.75f, 0.9f, z), 0.1f, 0.035f, 4, Great);
            CapGrowth.Rope(g, V(0.75f, 0.9f, z), V(1.45f, 0.06f, z), 0f, 0.035f, 1, Great);
            foreach (float s in new[] { -1.45f, 1.45f }) GiantGrowth.Pole(g, V(s * 1.04f, -0.3f, z), V(s, 0.34f, z), 0.06f, seed);
        }
    }

    protected override void Fire(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 9; k++) CapGrowth.Boulder(g, V(0.72f * Mathf.Cos(0.698f * k), 0.08f, 0.72f * Mathf.Sin(0.698f * k)), V(0.24f, 0.17f, 0.2f), -40f * k, seed + k, CityLooks.Rubble);
        BoneHomes.Flame(r, V(0f, 0.08f, 0f), 0.55f, seed);
        GiantLandingYards.Tripod(g, Flat, 1.05f, 2.3f, 1);
        CapGrowth.Rope(g, V(0f, 2.25f, 0f), V(0f, 1.25f, 0f), 0f, 0.028f, 1, CityLooks.Soot);
        r.Add(SolidShape.Round, CityLooks.Soot, V(0f, 1.05f, 0f), V(0.5f, 0.34f, 0.5f), Quaternion.identity);
        BoneSkin.Smoke(r, V(0f, 1.6f, 0f), 0.8f);
    }

    protected override void Bench(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (float x in new[] { -0.95f, 0.95f })
        {
            foreach (float z in new[] { -0.3f, 0.3f }) GiantGrowth.Pole(g, V(x + 0.1f * Mathf.Sign(x), -0.2f, z), V(x, 1.25f, -z * 0.15f), 0.055f, seed + (int)(z * 9f));
            GiantGrowth.Turns(g, V(x, 1.12f, 0f), Vector3.up, 0.08f, 4, 0.022f, Red);
            foreach (float z in new[] { -0.2f, 0.2f }) CapGrowth.Rope(g, V(x, 1.1f, 0f), V(x * 0.94f, 0.47f, z), 0f, 0.022f, 1);
        }
        for (int k = 0; k < 4; k++) GiantGrowth.Pole(g, V(-1.05f, 0.44f, -0.19f + 0.125f * k), V(1.05f, 0.45f, -0.19f + 0.125f * k), 0.06f, seed + k);
    }

    protected override void Stall(KitRecipe r, int seed, string goods) => Put(r, GiantLandingWorks.Stall(goods switch { "baskets" => 5, "fish" => 1, "ropes" => 3, "cloth" => 4, _ => 9 }, _ => 0f, Vector2.zero, 0f));

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        var made = seed % 2 == 0 ? GiantLandingYards.Drying(seed, length * 0.5f, Flat, true) : GiantLandingYards.Drying(seed, length * 0.5f, Flat, false);
        r.Place(made, 0f, length * 0.5f, 90f, 0f);
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        r.Box(CityLooks.EarthFloor, V(-wide * 0.5f, -0.05f, -0.24f), V(wide * 0.5f, 0.12f, 0.24f));
        for (float a = -wide * 0.5f + 0.35f; a < wide * 0.5f - 0.1f; a += crop == 1 ? 0.42f : 0.62f) r.Add(crop == 1 ? SolidShape.Pyramid : SolidShape.Dome, crop == 2 ? CityLooks.Leafage : CityLooks.LeafDeep, V(a, crop == 1 ? 0.38f : 0.2f, 0f), V(crop == 1 ? 0.24f : 0.46f, crop == 1 ? 0.6f : 0.34f, 0.42f), Quaternion.Euler(0f, 60f * a, 0f));
        var g = new Grown(r) { shown = GrownShown.Whole };
        if (crop != 1) GiantGrowth.Net(g, (u, v) => V((u - 0.5f) * wide, 0.05f + 0.4f * Mathf.Sin(Mathf.PI * v), -0.42f + 0.84f * v), Mathf.RoundToInt(wide * 1.2f), 2, 0.016f);
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        var g = new Grown(r) { thrifty = true };
        GiantGrowth.Pole(g, V(0f, -0.3f, 0f), V(0.05f, 0.98f, 0f), 0.06f, seed);
        CapGrowth.Rope(g, V(0f, 0.86f, 0f), to + V(0f, 0.86f, 0f), 0.14f, 0.035f, 5, Great);
        CapGrowth.Rope(g, V(0f, 0.45f, 0f), to + V(0f, 0.45f, 0f), 0.1f, 0.028f, 4);
        GiantGrowth.Turns(g, V(0.03f, 0.86f, 0f), Vector3.up, 0.065f, 3, 0.02f, seed % 3 == 0 ? Red : null);
    }

    protected override void Animal(KitRecipe r, int seed)
    {
        Put(r, GiantLandingYards.Goat(seed, Flat, U(seed, 1, 11131) < 0.3f));
        var g = new Grown(r) { shown = GrownShown.Whole };
        CapGrowth.Rope(g, V(0.52f, 0.78f, 0f), V(1.7f, 0.06f, 0.7f), 0.3f, 0.02f, 6, Red);
        GiantGrowth.Pole(g, V(1.7f, -0.25f, 0.7f), V(1.72f, 0.3f, 0.7f), 0.045f, seed);
    }

    protected override void Fuel(KitRecipe r, int seed) => Put(r, GiantLandingYards.Small(seed % 3 == 0 ? 4 : 7, seed, Flat));

    protected override void Line(KitRecipe r, int seed) => Put(r, GiantLandingYards.Washing(seed, 1.45f, Flat));

    protected override void Find(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        GiantGrowth.Pole(g, V(0f, -0.2f, 0f), V(0.1f, 1.3f, 0f), 0.04f, seed);
        GiantGrowth.Pole(g, V(0.09f, 1.22f, 0f), V(0.5f, 1.28f, 0f), 0.025f, seed + 1);
        GiantGrowth.KnottedCord(g, V(0.45f, 1.27f, 0f), 0.6f, 3, seed);
        CapGrowth.Puffball(g, V(0.45f, 0.58f, 0f), 0.09f, seed, GiantGrowth.Pearl);
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        int what = h.lot.trade switch { "net knotter" => 2, "basket maker" => 5, "goat keeper" or "goat house" => 6, _ => h.seed % 2 == 0 ? 0 : 5 };
        l.Loose(what == 2 ? "nets" : "a yard thing", h.Spot(-side * (w + 1f), d * 0.5f), turn, what == 6 ? 1.2f : 0.75f, own((r, s) => Put(r, GiantLandingYards.Small(what, s, Flat))), true, false, 12);
    }

    protected override (string name, float half, float high)? Gate => ("the tied gate", 1.7f, 7.4f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (float s in new[] { -1f, 1f })
        {
            GiantGrowth.Pole(g, V(s * (half + 0.45f), -0.4f, -0.35f), V(s * half * 0.62f, high, 0.55f), 0.15f, seed + (int)s);
            GiantGrowth.Pole(g, V(s * half * 0.98f, -0.4f, 0.45f), V(s * (half + 0.75f), high * 0.93f, -0.5f), 0.14f, seed + 3 + (int)s);
            GiantGrowth.Turns(g, V(s * half * 1.06f, high * 0.52f, 0.05f), Vector3.up, 0.24f, 7, 0.05f, Red);
            GiantGrowth.Pad(g, V(s * (half + 0.45f), 0f, -0.35f), 0.42f, seed);
        }
        var line = Enumerable.Range(0, 13).Select(k => k / 6f - 1f).Select(t => V(t * (half + 0.5f), high * 0.6f - 0.55f * (1f - t * t), 0.05f)).ToArray();
        GiantGrowth.Laid(g, line, 0.12f, seed, true);
        for (int k = 1; k < 12; k++) GiantGrowth.KnottedCord(g, line[k], 0.45f + 0.3f * U(seed, k, 11123), 2 + k % 3, seed + k, k % 3 == 1 ? Great : null);
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        if (laid.home.kind != HomesKind.Farmstead) l.Loose("a swing", laid.middle + IslandShape.Compass(HomesLaying.Heading(-laid.seaward) + 40f) * 11f, 30f, 1.7f, own((r, s) => Put(r, GiantLandingYards.Swing(s, Flat))), false, false, 60);
        l.Loose("a hammock", laid.houses[^1].Spot(laid.houses[^1].lot.wide * 0.5f + 2.6f, -1f), HomesLaying.Heading(laid.houses[^1].front) + 80f, 1.7f, own((r, s) => Put(r, GiantLandingYards.Hammock(s, Flat))), false, false, 40);
    }

    static void Plumb(KitRecipe r, int seed, float high, float reach)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 3; k++)
        {
            float a = Round * k / 3f + 0.4f;
            var foot = V(Mathf.Cos(a) * reach, -0.1f, Mathf.Sin(a) * reach);
            GiantGrowth.Pole(g, foot, V(-foot.x * 0.16f, high * 1.14f, -foot.z * 0.16f), 0.08f + 0.017f * high, seed + k);
            GiantGrowth.Pad(g, foot, 0.5f, k);
            GiantGrowth.KnottedCord(g, V(-foot.x * 0.13f, high + 0.75f, -foot.z * 0.13f), 1.2f, 4, seed + k);
        }
        GiantGrowth.Turns(g, Vector3.up * high, Vector3.up, 0.26f, 6, 0.06f, Red);
        CapGrowth.Rope(g, V(0f, high - 0.1f, 0f), V(0f, 1.75f, 0f), 0f, 0.05f, 2, Great);
        g.Sheet(12, 6, (i, j) =>
        {
            float v = j / 6f, wide = 0.5f * Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Lerp(0.04f, 1f, v), 0.6f));
            return V(Mathf.Cos(Round * i / 12f) * wide, 0.32f + 1.5f * v, Mathf.Sin(Round * i / 12f) * wide);
        }, (_, _) => CityLooks.Slate, true, true);
        GiantGrowth.Turns(g, V(0f, 1.45f, 0f), Vector3.up, 0.34f, 3, 0.04f, Great);
        for (int k = 0; k < 16; k++) CapGrowth.Puffball(g, V(Mathf.Cos(Round * k / 16f) * 0.85f, 0.07f, Mathf.Sin(Round * k / 16f) * 0.85f), 0.1f, k, k == 11 ? Red : GiantGrowth.Pearl);
    }

    static void TheEar(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        var line = Enumerable.Range(0, 15).Select(k => k / 14f).Select(t => V(0f, 0.15f + 2.6f * Mathf.Pow(t, 0.8f), -1.3f + 2.5f * t * t)).ToArray();
        g.Tube(line, t => 0.12f + 0.75f * Mathf.Pow(1f - t, 2.2f), 14, (_, j) => j % 4 == 1 ? CityLooks.OldLog : CityLooks.HidePale);
        CapGrowth.Boulder(g, V(0f, 0.02f, -1.3f), V(1f, 0.16f, 0.9f), 0f, seed, CityLooks.Rubble);
        foreach (float s in new[] { -1f, 1f }) GiantGrowth.Pole(g, V(s * 0.9f, -0.2f, 0.5f), V(-s * 0.25f, 3f, 0.75f), 0.07f, seed + (int)s);
        GiantGrowth.Turns(g, V(0f, 2.45f, 0.7f), Vector3.right, 0.17f, 5, 0.035f, Red);
        for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, V(0f, 0.2f + 0.4f * k, 1.55f), V(0.42f - 0.05f * k, 0.24f, 0.4f - 0.05f * k), 40f * k, seed + k, CityLooks.Rubble);
        CapGrowth.Boulder(g, V(0f, 1.36f, 1.55f), V(0.3f, 0.09f, 0.28f), 0f, 3, CityLooks.DulseWeave);
    }

    public override HomesOdd Brow { get; } = new() { name = "the plumb stone on the brow", told = "three poles on the brow and a stone on a cord between them: if the hill leans, it will say so first", high = 14f, reach = 3.6f, make = (r, seed) => Plumb(r, seed, 13f, 3.5f) };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the plumb stone", told = "a stone hung on a cord over a ring of white shells, one of them red: it has hung still for sixty years, and it is looked at every morning all the same", place = HomesPlace.Height, high = 6.2f, reach = 2f, make = (r, seed) => Plumb(r, seed, 5.4f, 1.8f) },
        new() { name = "the ear of the hill", told = "a horn as long as a boat with its mouth to the ground and a seat at its thin end: the oldest there listens at it at dawn, and says every day, still asleep", place = HomesPlace.Height, high = 3.2f, reach = 1.9f, make = TheEar },
        new() { name = "the last knot", told = "one knot as big as a cow, tied round the one rock that goes all the way down: if the island turns over, this is the one that will hold", place = HomesPlace.Heart, high = 2.6f, reach = 1.9f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            CapGrowth.Boulder(g, V(0f, 0.5f, 0f), V(1.15f, 1.5f, 1f), 20f, seed, CityLooks.Rubble);
            GiantGrowth.Knot(g, V(0f, 1.15f, -0.62f), 0.72f, seed);
            foreach (float y in new[] { 0.62f, 0.86f, 1.1f }) GiantGrowth.Laid(g, Enumerable.Range(0, 19).Select(k => V(Mathf.Cos(Round * k / 18f) * 1.18f, y + 0.05f * Mathf.Sin(3f * k), Mathf.Sin(Round * k / 18f) * 1.05f)).ToArray(), 0.1f, seed, true);
            for (int k = 0; k < 5; k++) GiantGrowth.KnottedCord(g, V(-0.5f + 0.25f * k, 0.75f, -1.25f), 0.5f + 0.1f * (k % 2), 3, seed + k);
        } },
        new() { name = "the scale that rings", told = "one pale scale as tall as a door, carried here on their grandparents' backs and hung by the water: it is rung for a boat, a birth, and a tremble", place = HomesPlace.Shore, high = 3.6f, reach = 1.7f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            foreach (float s in new[] { -1f, 1f }) foreach (float z in new[] { -0.6f, 0.6f }) GiantGrowth.Pole(g, V(s * 1.35f, -0.2f, z), V(s * 1.1f, 3.3f, -z * 0.25f), 0.09f, seed + (int)(s * 3f + z));
            GiantGrowth.Pole(g, V(-1.6f, 3.05f, 0f), V(1.6f, 3.1f, 0f), 0.1f, seed);
            foreach (float s in new[] { -1f, 1f }) { GiantGrowth.Turns(g, V(s * 1.13f, 3.05f, 0f), Vector3.up, 0.15f, 5, 0.03f, Red); CapGrowth.Rope(g, V(s * 0.45f, 3.05f, 0f), V(s * 0.4f, 2.45f, 0f), 0f, 0.03f, 1, Great); }
            foreach (bool back in new[] { false, true })
                g.Sheet(8, 8, (i, j) =>
                {
                    float a = i / 4f - 1f, b = j / 8f, narrow = Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow(Mathf.Abs(b - 0.42f) / 0.6f, 2.6f)));
                    return V(a * 0.78f * narrow, 2.55f - 2.05f * b, 0.12f * (1f - a * a));
                }, (i, j) => back ? CityLooks.ScaleInner : i is 0 or 7 || j == 7 ? CityLooks.ScalePearl : GiantGrowth.WornScale, false, !back);
            CapGrowth.Rope(g, V(1.1f, 2.9f, -0.1f), V(1.1f, 1.5f, -0.2f), 0f, 0.022f, 2, Red);
            CapGrowth.Puffball(g, V(1.1f, 1.4f, -0.2f), 0.13f, seed, CityLooks.OldLog);
        } },
        new() { name = "the turning drum", told = "the drum that wakes everybody when the ground goes: it has been beaten once here, for a wedding, and three people jumped into the sea", place = HomesPlace.Heart, high = 2.6f, reach = 1.6f, make = (r, seed) => Put(r, GiantLandingYards.Drummed(seed)) },
    };
}
