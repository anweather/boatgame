using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the town in the caps on islands where no cap ever grew (HomesHand). One grandmother carried one spore out of the town, in a jar, under her coat. What stands in the middle of each place is that spore: one great cap, its height the place's age (a farmstead's as tall as a mast, a village's as tall as a ship), and round it its children, some of which are houses: the city's own cap house and root hut (CapLandingKit), carved from what grew. It all has to be kept damp: there are jars at every foot, a snail or two, and one lantern cap at the landing. The rubble under the walls is the island's.
public sealed class CountryCaps : CountryHand
{
    public const string House = "country cap house", Hut = "country root hut";
    public static readonly string[] Kinds = { House, Hut };
    const string Flesh = CapGrowth.Flesh, Lantern = CapGrowth.Lantern, Tuff = CapGrowth.Tuff, WornTuff = CapGrowth.WornTuff, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Dye = CapGrowth.Dye;

    public override string People => "caps";
    public override string Keeps => "Snail";
    public override string Country => "the people of the town in the caps";
    public override (string name, string shown)[] Goods { get; } = new[] { ("lantern caps", "0"), ("purple cloth", "1"), ("spore flour", "2"), ("dried caps", "3") };
    static readonly string[] makers = { "lantern grower", "purple dyer", "spore miller", "cap drier" };
    public override string[] Finds { get; } = new[] { "a ring of small caps where nobody planted any", "a jar with a lid of wax, and inside it one spore, for the next one who leaves", "a snail's shell with a tally scratched round its spiral" };
    public override PersonDress Dress => PersonDress.Robe;
    public override string[] Cloths { get; } = { CapGrowth.Dye, CityLooks.Linen, CityLooks.Madder, CityLooks.Cloth, CityLooks.Linen, CityLooks.Woad };
    public override PlaceGlow[] Glows { get; } = { new(CapGrowth.Lantern, 0.55f, 1.4f), new(CapGrowth.Moss, 0.25f, 0.4f, ball: 0f), new(CityLooks.Ember, 0.15f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.OldPlank, CityLooks.WornPlank, CityLooks.OldLog };
    protected override string Beast => "a snail";
    protected override string Edging => "a cap edge";
    protected override int Herd => 3;

    static readonly Dictionary<string, CapHousehold> trades = new()
    {
        ["lantern grower"] = H(CapWork.Lanterns, "a street of little lanterns", CapGrowth.Dye, CityLooks.Madder),
        ["purple dyer"] = H(CapWork.Dyeing, "a wall of samples", CapGrowth.Dye, CityLooks.Linen),
        ["spore miller"] = H(CapWork.Quern, "a pair of scales", CityLooks.Linen, CapGrowth.Dye),
        ["cap drier"] = H(CapWork.Baskets, "a giant's puffball", CityLooks.Madder, CityLooks.Plait),
        ["snail herd"] = H(CapWork.Snails, "a snail in a box", CityLooks.Plait, CapGrowth.Dye),
        ["moss scraper"] = H(CapWork.MossJars, "a moss garden", CityLooks.Woad, CityLooks.Linen),
        ["eel catcher"] = H(CapWork.EelTraps, "a stuffed eel", CapGrowth.Dye, CityLooks.Plait),
        ["weaver"] = H(CapWork.Loom, "a small loom for a child", CityLooks.Woad, CityLooks.Madder),
        ["baker"] = H(CapWork.Oven, "a loaf like a queen cap", CityLooks.Linen, CityLooks.Madder),
        ["ink maker"] = H(CapWork.Ink, "a blotted screen", CityLooks.Cloth, CityLooks.Woad),
        ["spore sower"] = H(CapWork.MossJars, "a print of every cap", CityLooks.Cloth, CapGrowth.Dye),
        ["old gatherer"] = H(CapWork.Spinning, "a second cup", CapGrowth.Dye, CityLooks.Linen, 1, 0),
        ["snail shed"] = H(CapWork.Digging, "a carved stool", CityLooks.Madder, CityLooks.Cloth, 1, 0),
        ["damp store"] = H(CapWork.Digging, "a root like a man", CityLooks.Plait, CityLooks.Madder, 1, 0),
        [HomesLot.BoatHouse] = H(CapWork.Oars, "a string of shells", CityLooks.Woad, CityLooks.Plait, 1, 0),
    };

    static CapHousehold H(CapWork work, string own, string cover, string second, int grown = 2, int children = 1) => new("a country home", grown, children, work, own, cover, second);

    public static CapHousehold HomeOf(string name)
    {
        foreach (var (trade, home) in trades)
            if (name.Contains($" {trade}")) return home;
        return null;
    }

    protected override void Restuffed(KitRecipe r, string biome) => Turned(r, biome);

    static void Turned(KitRecipe r, string biome) => CountryLooks.Turned(r, look => look switch
    {
        CapGrowth.Tuff => CityLooks.Rubble,
        CapGrowth.WornTuff => CityLooks.Dulled,
        CapGrowth.Lilac => CityLooks.EarthFloor,
        _ => look,
    });

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        bool hut = h.kit == Hut;
        var own = new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, h.wall, h.roof, h.eaves > 3.4f, !hut && U(h.seed, 1, 11401) < 0.7f, h.seed, h.household, h.walling, hut ? CapLandingKit.RootHut : CapLandingKit.CapHouse);
        var r = CapLandingKit.Make(own, _ => -0.06f).Shifted(Vector3.zero, h.kit, h.wide, h.deep);
        if (h.household.lived) BoneSkin.Smoke(r, V(h.wide * 0.6f, h.eaves + h.rise + 0.3f, h.deep * 0.65f), 0.6f);
        r.block.Clear();
        r.Block(SolidShape.Dome, hut ? Shelf : CityLooks.CapSkin, V(-0.2f, h.eaves - 0.3f, -0.1f), V(h.wide + 0.2f, h.eaves + h.rise, h.deep + 0.2f));
        r.Block(SolidShape.Round, hut ? Tuff : Flesh, V(0.6f, 0f, 0.6f), V(h.wide - 0.6f, h.eaves, h.deep - 0.5f));
        Turned(r, h.wall.Substring(8));
        return r;
    }

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot Cap(string trade, int k, bool tall = false)
        {
            var l = new HomesLot { kit = House, form = tall ? "tall cap house" : "cap house", trade = trade, wide = 6.3f + 0.3f * U(seed, k, 11411), deep = 6.4f + 0.3f * U(seed, k, 11413), high = tall ? 4.65f : 2.7f + 0.15f * U(seed, k, 11415), standing = tall ? Standing.High : Standing.Middle };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Root(string trade, int k, HomesPart part = HomesPart.Home)
        {
            var l = new HomesLot { kit = Hut, form = "root hut", trade = trade, part = part, wide = 4.4f + 0.4f * U(seed, k, 11417), deep = 5.1f + 0.4f * U(seed, k, 11419), high = 2.25f };
            if (part == HomesPart.Home) HomesHands.Household(l, seed, k);
            return l;
        }
        string first = makers[Good(seed, makers.Length)];
        var order = trades.Keys.Take(11).Where(t => t != first).OrderBy(t => U(seed, t.Length * 13 + t[1], 11421)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = Cap(first, 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Root("snail shed", 1, HomesPart.Barn));
            if (homes > 3)
            {
                lots.Add(Root("old gatherer", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 11423) < 0.5f ? 2 : 1;
            }
            lots.Add(Root(HomesLot.BoatHouse, 4, HomesPart.Work));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(k == 2 ? Root("old gatherer", k) : Cap(k == 0 ? first : order[k % order.Count], k, k % 3 == 0));
        lots.Insert(Mathf.Min(3, lots.Count), Root(kind == HomesKind.Hamlet ? "damp store" : HomesLot.BoatHouse, 20, HomesPart.Work));
        if (kind == HomesKind.Village) lots.Add(Root("snail shed", 21, HomesPart.Barn));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, h.lot.kit == Hut ? 1f : h.lot.high > 3.4f ? 2.2f : 1.9f, $"country {biome}", CityLooks.CapSkin, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Forester, h.lot.standing, h.lot.People), VillageWalling.Rubble, h.lot.kit);

    protected override void Well(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 11; k++) CapGrowth.Boulder(g, V(Mathf.Cos(Round * k / 11f) * 0.98f, 0.22f + 0.05f * (k % 2), Mathf.Sin(Round * k / 11f) * 0.98f), V(0.34f, 0.36f, 0.26f), -360f * k / 11f, seed + k, k % 3 == 0 ? WornTuff : Tuff);
        r.Add(SolidShape.Round, CityLooks.FreshWater, V(0f, 0.34f, 0f), V(1.7f, 0.05f, 1.7f), Quaternion.identity);
        g.Tube(new[] { V(-1.3f, -0.3f, 0.2f), V(-1.25f, 1.3f, 0.15f), V(-0.35f, 2.7f, 0f) }, t => 0.17f - 0.05f * t, 10, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
        CapGrowth.Cap(g, new CapForm { at = V(-0.25f, 2.55f, 0f), reach = 1.6f, high = 0.85f, droop = 0.2f, inner = 0.14f, tilt = new Vector2(0.12f, 0f), number = seed, sides = 24, rings = 8, gills = 22 });
        CapGrowth.Rope(g, V(0.1f, 2.6f, 0f), V(0.15f, 1.2f, 0f), 0f, 0.025f, 1);
        CapLandingWorks.Jar(r, g, V(0.15f, 0.72f, 0f), 0.24f, true);
        for (int k = 0; k < 3; k++) CapLandingWorks.Jar(r, g, V(1.45f, 0f, -0.5f + 0.5f * k), 0.24f + 0.04f * k, k != 1);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        var g = new Grown(r) { thrifty = true };
        CapLandingTown.Crook(r, g, Vector3.zero, high, V(1f, 0f, 0f), 1.1f, 0.34f);
        CapGrowth.Crowd(g, V(-0.2f, 0f, 0f), 0.7f, 0.55f, 6, seed % 97, (_, _) => 0f);
    }

    protected override void Boat(KitRecipe r, int seed) => r.Place(CapLandingWorks.Boat(seed % 60, U(seed, 1, 11431) < 0.3f, U(seed, 2, 11431) < 0.5f), 0.5f, 0.5f, 0f, 0f);

    protected override void Fire(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 9; k++) CapGrowth.Boulder(g, V(0.74f * Mathf.Cos(0.698f * k), 0.1f, 0.74f * Mathf.Sin(0.698f * k)), V(0.25f, 0.2f, 0.2f), -40f * k, seed + k, k % 3 == 0 ? WornTuff : Tuff);
        BoneHomes.Flame(r, V(0f, 0.08f, 0f), 0.55f, seed);
        BoneSkin.Smoke(r, V(0f, 1.4f, 0f), 0.8f);
        CapLandingWorks.Jar(r, g, V(1.2f, 0f, 0.4f), 0.26f, true);
    }

    protected override void Bench(KitRecipe r, int seed) => r.Place(CapLandingWorks.Thing(8, seed % 97, Standing.Middle), 0.5f, 0.5f, 0f, 0f);

    protected override void Stall(KitRecipe r, int seed, string goods) => r.Place(CapLandingWorks.Stall(4 * (seed % 20) + int.Parse(goods)), 0f, 0f, 0f, 0f);

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        for (int k = 0; k < Mathf.RoundToInt(length / 1.7f); k++) r.Place(CapLandingWorks.Thing(0, seed % 97 + k, Standing.Middle), 0f, 0.9f + 1.7f * k, 90f, 0f);
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        r.Box(CityLooks.OldLog, V(-wide * 0.5f, -0.05f, -0.22f), V(wide * 0.5f, 0.16f, 0.22f));
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (float a = -wide * 0.5f + 0.35f; a < wide * 0.5f - 0.1f; a += crop == 1 ? 0.62f : 0.48f)
        {
            int n = seed % 97 + (int)(a * 10f) + 90;
            if (crop == 1) CapGrowth.Puffball(g, V(a, 0.28f, 0f), 0.2f + 0.08f * U(n, 1, 11433), n);
            else CapGrowth.Little(g, V(a, 0.14f, 0.05f * (n % 3 - 1)), 0.32f + 0.22f * U(n, 2, 11433), 0.17f, n, crop == 2 ? CityLooks.CapBrown : null, false);
        }
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 4; k++)
        {
            var at = to * ((k + 0.5f) / 4f);
            if (k % 2 == 0) CapGrowth.Boulder(g, at + Vector3.up * 0.12f, V(0.3f, 0.24f, 0.24f), 50f * k, seed % 97 + k, k == 0 ? Tuff : WornTuff);
            else CapGrowth.Little(g, at, 0.42f + 0.25f * U(seed, k, 11435), 0.22f, seed % 97 + k, null, false);
        }
    }

    protected override void Animal(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        g.Tube(new[] { V(0f, 0.03f, -0.85f), V(0f, 0.1f, -0.4f), V(0f, 0.14f, 0.2f), V(0f, 0.2f, 0.62f), V(0f, 0.42f, 0.86f), V(0f, 0.5f, 0.98f) }, t => 0.17f * Mathf.Sin(Mathf.PI * (0.08f + 0.8f * t)) + 0.03f, 10, (_, _) => CityLooks.CapFoot);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { V(0.06f * s, 0.52f, 0.95f), V(0.13f * s, 0.78f, 1.08f) }, t => 0.022f - 0.006f * t, 5, (_, _) => CityLooks.CapFoot);
            CapGrowth.Puffball(g, V(0.13f * s, 0.79f, 1.08f), 0.035f, 2, CityLooks.Soot);
        }
        CapLandingTown.Shell(g, V(0f, 0.12f, -0.1f), 0.62f, seed % 97);
    }

    protected override void Fuel(KitRecipe r, int seed) => r.Place(CapLandingWorks.Thing(seed % 3 == 0 ? 7 : 4, seed % 97, Standing.Middle), 0.5f, 0.5f, 0f, 0f);

    protected override void Line(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (float x in new[] { -1.45f, 1.45f }) g.Tube(new[] { V(x, -0.3f, 0f), V(x * 1.03f, 1.1f, 0f), V(x * 0.98f, 2.15f, 0f) }, t => 0.07f - 0.02f * t, 7, (_, _) => Shelf);
        CapGrowth.Rope(g, V(-1.45f, 2.1f, 0f), V(1.45f, 2.1f, 0f), 0.1f, 0.025f, 6);
        string[] dyes = { Dye, CityLooks.Linen, CityLooks.Madder };
        for (int k = 0; k < 3; k++) CapLandingKit.Cloth(g, V(-1.3f + 0.92f * k, 2.02f, 0f), V(-0.55f + 0.92f * k, 2.02f, 0f), 0.8f + 0.5f * U(seed, k, 11437), dyes[(seed + k) % 3], seed + k);
    }

    protected override void Find(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 8; k++) CapGrowth.Little(g, V(0.75f * Mathf.Cos(0.785f * k), 0f, 0.75f * Mathf.Sin(0.785f * k)), 0.22f + 0.08f * (k % 2), 0.13f, k + 5, k == 3 ? CityLooks.CapBrown : null, false);
        CapLandingWorks.Jar(r, g, Vector3.zero, 0.14f, false);
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        int what = h.lot.trade switch { "eel catcher" or HomesLot.BoatHouse => 6, "spore miller" => 1, "purple dyer" => 9, _ => 2 + h.seed % 4 };
        l.Loose(what == 6 ? "nets" : "a yard thing", h.Spot(-side * (w + 0.9f), d * 0.5f), turn, 0.8f, own((r, s) => r.Place(CapLandingWorks.Thing(what, s % 97, Standing.Middle), 0.5f, 0.5f, 0f, 0f)), true, false, 12);
        l.Loose("small caps", h.Spot(side * (w + 0.6f), -d * 0.6f), 0f, 0.7f, own((r, s) => CapGrowth.Crowd(new Grown(r) { thrifty = true }, Vector3.zero, 0.7f, 1.1f, 5, s % 97, (_, _) => 0f)), true, false, 10);
    }

    static void Great(KitRecipe r, int seed, float high, float reach)
    {
        float round = 0.08f * high + 0.12f;
        var tree = new CapTree($"the grandmother's cap {seed % 17}", 0f, 0f, round, high, reach, reach * 0.52f, 0f, 0.5f * (U(seed, 1, 11441) - 0.5f), 0.5f * (U(seed, 2, 11441) - 0.5f), false, false);
        r.Place(CapLandingWorks.WildCap(tree, _ => 0f), 0f, 0f, 0f, 0f);
        r.canopies.Add(new KitCanopy(V(tree.lean.x, high, tree.lean.y), reach));
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 5; k++) CapLandingWorks.Jar(r, g, V(Mathf.Cos(1.3f * k + 0.5f) * (round * 1.6f + 0.55f), 0f, Mathf.Sin(1.3f * k + 0.5f) * (round * 1.6f + 0.55f)), 0.26f + 0.03f * k, k % 2 == 0);
    }

    protected override (string name, float half, float high)? Gate => ("the leaning caps", 1.7f, 5.2f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (int s in new[] { -1, 1 })
        {
            float tall = high * (s < 0 ? 1f : 0.82f);
            g.Tube(new[] { V(s * (half + 0.45f), -0.4f, 0f), V(s * (half + 0.62f), tall * 0.45f, 0.05f), V(s * half * 0.75f, tall * 0.96f, 0f) }, t => 0.32f - 0.14f * t, 11, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
            CapGrowth.Cap(g, new CapForm { at = V(s * half * 0.72f, tall * 0.88f, 0f), reach = 1.75f - 0.25f * s, high = 1.05f, droop = 0.25f, inner = 0.2f, tilt = new Vector2(-0.3f * s, 0f), number = seed % 97 + s, sides = 26, rings = 9, gills = 26 });
            CapGrowth.Crowd(g, V(s * (half + 0.75f), 0f, 0f), 0.6f, 0.7f, 5, seed % 89 + s, (_, _) => 0f);
        }
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        bool farm = laid.home.kind == HomesKind.Farmstead, village = laid.home.kind == HomesKind.Village;
        var (high, reach) = farm ? (9.5f, 6.2f) : village ? (17f, 10.5f) : (13f, 8.2f);
        l.Loose("the grandmother's cap", laid.middle + laid.Lee * 5f, 0f, farm ? 1.9f : 2.5f, own((r, s) => Great(r, s, high, reach)), false, false, 160);
        for (int k = 0; k < (farm ? 4 : village ? 9 : 6); k++)
        {
            var at = laid.middle + IslandShape.Compass(137.5f * k + laid.home.Seed % 360) * (11f + 2.6f * k);
            l.Loose("one of its children", at, 0f, 0.8f, own((r, s) =>
            {
                var g = new Grown(r) { thrifty = true };
                float tall = 2.6f + 3.4f * U(s, 1, 11443);
                CapGrowth.Little(g, Vector3.zero, tall, tall * 0.42f, s % 97, U(s, 2, 11443) < 0.3f ? CityLooks.CapBrown : null);
                CapGrowth.Crowd(g, V(0.6f, 0f, 0.3f), 0.8f, 0.9f, 4, s % 89, (_, _) => 0f);
            }), false, false, 24);
        }
        if (!farm) l.Loose("a play thing", laid.middle + laid.Lee * 13f, 20f, 2.8f, own((r, s) => r.Place(CapLandingTown.PlayThing("swing", s % 97, _ => 0f), 0.5f, 0.5f, 0f, 0f)), false, false, 60);
    }

    public override HomesOdd Brow { get; } = new() { name = "the cap on the brow", told = "one red cap on a bare hill, where nothing like it ever grew: it was sown there so that whoever followed would know where to stop", high = 12f, reach = 2.4f, make = (r, seed) => { Great(r, seed, 11.5f, 7.5f); Turned(r, ""); } };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the jar she carried it in", told = "the jar the grandmother carried the spore in, set on a stone with its lid off: anyone who leaves here for good is given a spore and has to find a jar of their own", place = HomesPlace.Heart, high = 2f, reach = 1.4f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, V(0f, 0.16f + 0.3f * k, 0f), V(0.75f - 0.13f * k, 0.26f, 0.7f - 0.13f * k), 40f * k, seed % 97 + k, k == 1 ? WornTuff : Tuff);
            CapLandingWorks.Jar(r, g, V(0f, 0.98f, 0f), 0.36f, false);
            CapGrowth.Crowd(g, Vector3.zero, 1.2f, 0.5f, 9, seed % 89, (_, _) => 0f, 0f, p => new Vector2(p.x, p.z).magnitude > 0.85f);
        } },
        new() { name = "the snail that will not move", told = "a snail as tall as a child, asleep in the one place since before the oldest there was born; they built the path round it", place = HomesPlace.Heart, high = 2.2f, reach = 1.9f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            CapLandingTown.Shell(g, V(0f, 0f, 0f), 1.9f, seed % 97);
            for (int k = 0; k < 6; k++) CapGrowth.MossTuft(g, V(0.5f * Mathf.Cos(1.05f * k), 1.1f + 0.5f * U(seed, k, 11445), 0.5f * Mathf.Sin(1.05f * k)), 0.14f);
            CapGrowth.Crowd(g, V(1f, 0f, 0.7f), 0.7f, 0.6f, 6, seed % 83, (_, _) => 0f);
        } },
        new() { name = "the shelf stair", told = "a dead stem as high as a house with a stair of shelf caps round it, and a seat on top: from there one sees whether it will rain, and it had better", place = HomesPlace.Height, high = 6.4f, reach = 1.8f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            CapGrowth.Stem(g, new StemForm { foot = V(0f, -0.3f, 0f), top = V(0.15f, 5.6f, 0f), round = 0.62f, waist = 0.48f, spread = 0.4f, toes = 0.4f, number = seed % 97, sides = 16, rings = 9 });
            for (int k = 0; k < 13; k++)
            {
                float a = 34f * k;
                var out_ = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                CapGrowth.Bracket(g, V(0.03f * k * 0.3f, 0.3f + 0.4f * k, 0f) + out_ * 0.44f, a, 0.95f, 0.75f, 0.13f, seed % 97 + k);
            }
            CapGrowth.Cap(g, new CapForm { at = V(0.15f, 5.45f, 0f), reach = 1.5f, high = 0.5f, droop = 0.1f, inner = 0.4f, number = seed % 97, sides = 24, rings = 7, gills = 22, skin = CityLooks.CapBrown });
        } },
        new() { name = "the puffball field", told = "eleven puffballs nobody is allowed to kick until midsummer's night, when everybody is", place = HomesPlace.Shore, high = 1.4f, reach = 2.2f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            for (int k = 0; k < 11; k++) CapGrowth.Puffball(g, V(0.55f * Mathf.Sqrt(k) * Mathf.Cos(2.4f * k), 0.25f + 0.12f * U(seed, k, 11447), 0.55f * Mathf.Sqrt(k) * Mathf.Sin(2.4f * k)), 0.3f + 0.28f * U(seed, k, 11447), seed % 97 + k);
        } },
    };
}
