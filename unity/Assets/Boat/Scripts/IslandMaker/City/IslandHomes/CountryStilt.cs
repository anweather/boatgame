using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the stilt city on dry land (HomesHand). They were told the sea goes out and comes back, and they have not seen anything to make them doubt it. So their houses stand on legs in the grass, a flight of steps up, the canoe tied to a leg of every one of them whether the water is ten metres off or a hundred; the grandmother lives on a raft with its mooring post beside it, on a lawn; the beds of the garden are old canoes; the line a tide would reach is painted on every leg and pole at one height; and on the brow of a hill far from the sea the great canoe stands up on its trestles with its water jars full. Nobody is afraid: they are only ready. What is raised is wrapped from the stilt quarter's kit (StiltQuarterKit's house and raft hut, StiltParts, StiltThings), lifted off the ground (Shifted).
public sealed class CountryStilt : CountryHand
{
    public const string Legs = "country leg house", Raft = "country raft hut", Shed = "country boat roof";
    public static readonly string[] Kinds = { Legs, Raft, Shed };
    const float Steep = 1.32f, Ladder = 0.55f, RaftUp = 0.5f, StepUp = 0.75f, TideAt = 1.15f, ShedDoor = 1.25f;
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Grey = StiltParts.GreyPole, Mat = StiltParts.Mat, Pale = StiltParts.Pale, Rope = CityLooks.Rope;

    public override string People => "stilt";
    public override string Keeps => "Duck";
    public override string Country => "the people of the stilt city";
    public override (string name, string shown)[] Goods { get; } = new[] { ("wax candles", "0"), ("crab pots", "1"), ("nets", "2"), ("carved paddles", "3") };
    static readonly string[] makers = { "candle maker", "pot hauler", "net maker", "paddle carver" };
    public override string[] Finds { get; } = new[] { "a crab shell nailed to a tree, high up, with a year on it", "a canoe no longer than a hand, tied to a root", "a glass float in the grass, where no sea ever was" };
    public override PersonDress Dress => PersonDress.Light;
    public override string[] Cloths { get; } = { StiltParts.Tannin, CityLooks.Linen, CityLooks.Madder, CityLooks.OldLimewash, StiltParts.Tannin, CityLooks.Woad };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.LampFlame, 0.6f, 1.5f), new(CityLooks.Glow, 0.16f, 0.4f, ball: 0f), new(CityLooks.OilPane, 0.16f, 0.3f, ball: 0f, body: 0.4f), new(CityLooks.Ember, 0.15f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.OldPlank, CityLooks.WornPlank, StiltParts.Mangrove };
    protected override string Beast => "a duck";
    protected override string Edging => "a withy fence";
    protected override int Herd => 8;

    static readonly string[] trades = { "candle maker", "pot hauler", "net maker", "paddle carver", "canoe mender", "ferry keeper", "hive climber", "weaver", "ropemaker", "basket maker", "midwife", "stilt driver" };

    static string TradeOf(string name) => trades.FirstOrDefault(t => name.Contains($" {t}")) ?? "widow";

    protected override void Restuffed(KitRecipe r, string biome) { }

    static float DoorOf(int seed, float wide) => wide * (U_(seed) < 0.34f ? 0.32f : U_(seed) < 0.67f ? 0.5f : 0.67f);

    static float U_(int seed) => StiltParts.U(seed, 1, 6111);

    static float Lift(SettlementBuilding h) => h.rise;

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        var r = h.kit switch { Legs => OnLegs(h), Raft => OnARaft(h), _ => BoatRoof(h) };
        return r;
    }

    static void Flight(KitRecipe r, float x0, float x1, float z0, float z1, float up)
    {
        r.Begin(KitPart.Stair, Black);
        int n = Mathf.Max(2, Mathf.CeilToInt(up / 0.19f));
        for (int k = 1; k < n; k++)
        {
            float y = up * k / n, a = Mathf.Lerp(z0, z1, (k - 1f) / (n - 1f)), b = Mathf.Lerp(z0, z1, k / (n - 1f));
            r.Box(StiltParts.BoardLook(r.seed, k, 0.5f), V(x0, y - 0.07f, a - 0.05f), V(x1, y, b));
        }
        foreach (float x in new[] { x0 - 0.05f, x1 + 0.05f })
        {
            StiltParts.Slat(r, Mangrove, V(x, -0.1f, z0), V(x, up - 0.08f, z1), 0.08f, 0.26f, Vector3.right);
            float o = x + (x < x0 ? -0.2f : 0.2f);
            StiltParts.Bar(r, Grey, V(o, -0.2f, z0 + 0.1f), V(o, 1f, z0 + 0.1f), 0.09f);
            StiltParts.Bar(r, Grey, V(o, 0.95f, z0 + 0.1f), V(o, up + 0.85f, z1 - 0.1f), 0.06f);
        }
        r.Begin(KitPart.Beam, Mangrove);
    }

    static void TideMark(KitRecipe r, Vector3 foot, float thick)
    {
        r.Add(SolidShape.Round, Shell, foot + Vector3.up * TideAt, V(thick, 0.1f, thick), Quaternion.identity);
        r.Add(SolidShape.Round, Black, foot + Vector3.up * (TideAt - 0.1f), V(thick * 0.98f, 0.06f, thick * 0.98f), Quaternion.identity);
    }

    static KitRecipe OnLegs(SettlementBuilding h)
    {
        bool side = h.household.use.StartsWith("long"), high = Lift(h) > 2.3f;
        float lift = Lift(h), run = lift * Steep, wide = h.wide, deep = h.deep - run - Ladder;
        string trade = TradeOf(h.household.name);
        float eaves = high ? 2.6f : 2.4f, rise = side ? 2.9f + 0.25f * (wide - 6f) : wide * 0.66f + (high ? 0.7f : 0.2f);
        var home = new SettlementHousehold(trade, $"the {trade}'s", true, CottageTrade.Fisher, high ? Standing.High : Standing.Middle, h.household.people);
        var own = new SettlementBuilding(h.at, h.front, wide, deep, lift, 2.4f, rise, high ? CityLooks.Limewash : CityLooks.OldLimewash, Nipa, false, false, h.seed, home, h.walling, StiltQuarterKit.House, false, side);
        var r = StiltQuarterKit.Make(own, _ => -lift).Shifted(V(0f, lift, run), h.kit, h.wide, h.deep);
        float door = DoorOf(h.seed, wide);
        Flight(r, door - 0.48f, door + 0.48f, 0.05f, run + 0.02f, lift);
        int seed = Mathf.Abs(h.seed) % 9973;
        float cx = door < wide * 0.5f ? wide - 0.95f : 0.95f, z0 = run + 0.1f;
        foreach (float x in new[] { 0.17f, wide - 0.17f })
            foreach (float z in new[] { z0 + 0.12f, z0 + deep - 0.32f }) TideMark(r, V(x, 0f, z), 0.36f);
        StiltParts.Canoe(r, V(cx, 0.08f, run + deep * 0.42f), 0f, Mathf.Min(5.2f, deep + 0.4f), seed, true, seed % 3 == 0 ? Mangrove : Black);
        StiltParts.Line(r, V(cx, 0.75f, run + 0.3f), V(cx < wide * 0.5f ? 0.2f : wide - 0.2f, TideAt + 0.1f, z0 + 0.12f), 0.12f, 0.035f, 3);
        float ox = wide - cx, oz = run + deep * 0.6f;
        for (int k = 0; k < 4; k++) StiltParts.CrabPot(r, V(ox + 0.35f * (k % 2 == 0 ? -1f : 1f), k == 3 ? 0.42f : 0.02f, oz + 0.7f * (k / 2) + (k == 3 ? -0.35f : 0f)), 0.62f, 40f * k, seed + k);
        StiltParts.Netted(r, V(ox - 0.7f, lift - 0.35f, run + deep - 0.7f), V(ox + 0.9f, lift - 0.35f, run + deep - 0.7f), 1f, 0.12f, seed);
        for (int k = 0; k < 3; k++) StiltParts.Fish(r, V(door + (door < wide * 0.5f ? 1.35f : -1.35f) + 0.24f * k, lift + 2.05f, run + 0.32f), 0.42f, 20f * k, k == 1 ? Shell : CityLooks.Stockfish);
        if (h.household.lived) BoneSkin.Smoke(r, V(wide * 0.5f, lift + eaves + rise, run + deep * 0.62f), 0.7f);
        r.block.Clear();
        r.Block(SolidShape.Box, h.wall == null ? Nipa : CityLooks.OldLimewash, V(0.3f, lift - 0.2f, run + 1.6f), V(wide - 0.3f, lift + 2.4f, run + deep - 1f));
        r.Block(SolidShape.Prism, Nipa, V(-0.3f, lift + 2.1f, run), V(wide + 0.3f, lift + 2.4f + rise, run + deep), side ? 90f : 0f);
        return r;
    }

    static KitRecipe OnARaft(SettlementBuilding h)
    {
        var home = new SettlementHousehold("shell picker", "the old man's raft", h.household.lived, CottageTrade.Fisher, Standing.Low, h.household.people);
        float deep = h.deep - StepUp;
        var own = new SettlementBuilding(h.at, h.front, h.wide, deep, RaftUp, 1.62f, 2.15f, Mat, Nipa, false, false, h.seed, home, h.walling, StiltQuarterKit.Raft);
        var r = StiltQuarterKit.Make(own, _ => -RaftUp).Shifted(V(0f, RaftUp, StepUp), h.kit, h.wide, h.deep);
        float mid = h.wide * 0.5f + 0.075f;
        r.Begin(KitPart.Stair, Black);
        for (int k = 0; k < 2; k++) r.Box(StiltParts.BoardLook(h.seed, k, 0.5f), V(mid - 0.6f, -0.3f, 0.02f + 0.34f * k), V(mid + 0.6f, 0.17f * (k + 1), 0.38f + 0.34f * k));
        r.Begin(KitPart.Beam, Black);
        foreach (float z in new[] { 1.4f, deep - 0.4f }) StiltParts.Bar(r, Black, V(-0.15f, -0.1f, z), V(h.wide + 0.15f, -0.1f, z), 0.3f);
        BoneSkin.Smoke(r, V(mid, RaftUp + 3.6f, deep * 0.6f), 0.5f);
        r.block.Clear();
        r.Block(SolidShape.Prism, Nipa, V(-0.2f, 0f, 1.4f), V(h.wide + 0.2f, RaftUp + 3.77f, h.deep));
        return r;
    }

    static KitRecipe BoatRoof(SettlementBuilding h)
    {
        int seed = Mathf.Abs(h.seed) % 9973;
        float w = h.wide, d = h.deep, top = 2.5f;
        bool pots = h.household.name.Contains("store");
        var r = new KitRecipe(StiltParts_Id, h.kit, BuildingRole.Works, true, w, d, h.seed) { floor = 0f };
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float x in new[] { 0.5f, w - 0.5f })
        {
            for (int k = 0; k < 3; k++)
            {
                float z = Mathf.Lerp(0.6f, d - 0.6f, k * 0.5f);
                StiltParts.Stilt(r, V(x + (x < 1f ? -0.15f : 0.15f), -0.4f, z), V(x, top, z), 0.2f, -9f, seed + k);
                TideMark(r, V(x + (x < 1f ? -0.08f : 0.08f), 0f, z), 0.3f);
            }
            StiltParts.Bar(r, Mangrove, V(x, top, 0.2f), V(x, top, d - 0.2f), 0.17f);
        }
        foreach (float z in new[] { 0.6f, d - 0.6f }) StiltParts.Bar(r, Mangrove, V(0.1f, top + 0.05f, z), V(w - 0.1f, top + 0.05f, z), 0.15f);
        var f = new StiltParts.Roof(true, 0.5f, w - 0.5f, 0.6f, d - 0.6f, top, w * 0.62f, 0.62f, 0.35f, 0.35f, 0.3f, 0.8f, 0.8f);
        StiltParts.Gabled(r, f, seed, 0.6f);
        if (pots)
            for (int k = 0; k < 9; k++) StiltParts.CrabPot(r, V(w - 0.95f - 0.68f * (k % 2), 0.42f * (k / 6), 1.2f + 0.72f * (k / 2 % 3)), 0.66f, 37f * k, seed + k);
        else
        {
            foreach (float z in new[] { d * 0.28f, d * 0.72f })
                foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Black, V(w * 0.66f + s * 0.6f, -0.1f, z), V(w * 0.66f - s * 0.4f, 0.85f, z), 0.09f);
            StiltParts.Canoe(r, V(w * 0.66f, 0.62f, d * 0.5f), 0f, d - 0.9f, seed, true, Mangrove, false, 0f, 1.5f);
        }
        StiltParts.Netted(r, V(0.55f, top - 0.2f, d - 0.7f), V(w - 0.55f, top - 0.2f, d - 0.7f), 1.2f, 0.18f, seed);
        r.Door(ShedDoor, 0.9f, 2.1f, 0.3f, 0f);
        r.Threshold(V(ShedDoor - 0.3f, 0f, 0.3f), V(ShedDoor + 0.3f, 2f, 1.2f), 0.3f);
        r.Room(V(ShedDoor - 0.3f, 0f, 1.2f), V(ShedDoor + 0.3f, 2f, d - 1.2f));
        r.Block(SolidShape.Prism, Nipa, V(0f, top - 0.2f, 0.2f), V(w, top + w * 0.62f, d - 0.2f));
        return r;
    }

    const string StiltParts_Id = StiltQuarterKit.Id;

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k, bool first = false)
        {
            bool wide = !first && U(seed, k, 11501) < 0.4f;
            float lift = first ? 2.5f : 1.7f + 0.3f * U(seed, k, 11503);
            var l = new HomesLot { kit = Legs, form = wide ? "long leg house" : "leg house", trade = trade, wide = wide ? 6.6f + 0.3f * U(seed, k, 11505) : first ? 5.7f : 5.2f, deep = (wide ? 6.9f : first ? 7.7f : 7f) + lift * Steep + Ladder, high = lift };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Old(int k)
        {
            var l = new HomesLot { kit = Raft, form = "raft hut", trade = "raft keeper", wide = 4f, deep = 5.1f + StepUp, high = 1f };
            l.old = U(seed, k, 11507) < 0.5f ? 2 : 1;
            return l;
        }
        HomesLot Roof(string trade, HomesPart part) => new() { kit = Shed, form = trade == HomesLot.BoatHouse ? HomesLot.BoatHouse : "boat roof", trade = trade, part = part, wide = 4.2f, deep = trade == HomesLot.BoatHouse ? 7f : 4.6f, high = 2.5f };
        string best = makers[Good(seed, makers.Length)];
        var order = trades.Where(t => t != best).OrderBy(t => U(seed, t.Length * 13 + t[1], 11509)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(best, 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Roof("pot store", HomesPart.Barn));
            if (homes > 3) lots.Add(Old(2));
            lots.Add(Roof(HomesLot.BoatHouse, HomesPart.Work));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(k == 2 || k > 7 ? Old(k) : House(k == 0 ? best : order[k % order.Count], k, k == 0));
        lots.Insert(Mathf.Min(3, lots.Count), Roof("pot store", HomesPart.Barn));
        lots.Add(Roof(HomesLot.BoatHouse, HomesPart.Work));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, 2.4f, h.lot.high, $"country {biome}", Nipa, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Limewash, h.lot.kit);

    public override float DoorOff(HomesHouse h) => h.lot.kit == Legs ? DoorOf(h.seed, h.lot.wide) - h.lot.wide * 0.5f : h.lot.kit == Raft ? 0.075f : ShedDoor - h.lot.wide * 0.5f;

    protected override void Well(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, Black);
        StiltParts.Deck(r, -1.35f, -1.35f, 1.35f, 1.35f, 0.42f, true, seed, 0.3f);
        foreach (float x in new[] { -1.15f, 1.15f })
            foreach (float z in new[] { -1.15f, 1.15f })
            {
                StiltParts.Bar(r, Mangrove, V(x, -0.5f, z), V(x * 0.94f, 2.7f, z * 0.94f), 0.15f);
                TideMark(r, V(x * 0.98f, 0f, z * 0.98f), 0.22f);
            }
        StiltParts.Jar(r, V(0f, 0.42f, 0f), 1.15f, 1.15f, CityLooks.OldPlank, Black, seed);
        r.Add(SolidShape.Smooth, CityLooks.FreshWater, V(0f, 1.53f, 0f), V(0.52f, 0.04f, 0.52f), Quaternion.identity);
        StiltParts.Hat(r, V(0f, 2.6f, 0f), v => (Mathf.Lerp(1.9f, 0.1f, v), 1.5f * v * v + 0.35f * v), 8, 0.3f, seed, 0.5f);
        StiltParts.Slat(r, Grey, V(0.9f, 2.55f, 0f), V(0.2f, 1.7f, 0f), 0.14f, 0.06f, Vector3.up);
        StiltParts.Basket(r, V(1.0f, 0.42f, -0.9f), 0.4f, 0.28f, null, seed);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        r.Begin(KitPart.Post, Mangrove);
        StiltParts.Bar(r, Mangrove, V(0f, -0.6f, 0f), V(0.1f, high, 0f), 0.24f);
        TideMark(r, V(0.03f, 0f, 0f), 0.36f);
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, V(s * 0.9f, -0.4f, 0.5f), V(0.05f, 1.6f, 0f), 0.13f);
        var at = V(0.1f, high + 0.1f, 0f);
        r.Add(SolidShape.Dome, Shell, at + Vector3.up * 0.02f, V(0.86f, 0.36f, 0.86f), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Round, Wax, at + Vector3.up * 0.22f, V(0.34f, 0.32f, 0.34f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.LampFlame, at + Vector3.up * 0.52f, V(0.32f, 0.44f, 0.32f), Quaternion.identity);
        foreach (float a in new[] { 0f, 120f, 240f }) StiltParts.Bar(r, Grey, at + Quaternion.Euler(0f, a, 0f) * V(0.38f, 0.05f, 0f), at + Quaternion.Euler(0f, a, 0f) * V(0.3f, 1f, 0f), 0.045f);
        r.Add(SolidShape.Cone, StiltParts.OldNipa, at + Vector3.up * 1.15f, V(1.15f, 0.5f, 1.15f), Quaternion.identity);
    }

    protected override void Boat(KitRecipe r, int seed)
    {
        StiltParts.Canoe(r, V(0f, 0.02f, 0f), 0f, 5.4f + 1.1f * U(seed, 1, 11511), seed, true, seed % 3 == 0 ? Mangrove : Black, true, 5f * KitNoise.Hash(seed, 2, 11511), 1.15f);
        StiltParts.CrabPot(r, V(0f, 0.32f, -0.7f), 0.5f, 20f, seed);
        StiltParts.Bar(r, Mangrove, V(1f, -0.5f, 2f), V(1.05f, 1.7f, 2f), 0.13f);
        StiltParts.Line(r, V(1.03f, 1.2f, 2f), V(0f, 0.8f, 2.4f), 0.1f, 0.035f, 3);
    }

    protected override void Fire(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, Mangrove);
        foreach (float x in new[] { -0.7f, 0.7f })
            foreach (float z in new[] { -0.7f, 0.7f }) StiltParts.Bar(r, Mangrove, V(x * 1.1f, -0.4f, z * 1.1f), V(x, 0.5f, z), 0.13f);
        r.Box(Black, V(-0.85f, 0.36f, -0.85f), V(0.85f, 0.48f, 0.85f));
        r.Box(StiltParts.Mud, V(-0.75f, 0.48f, -0.75f), V(0.75f, 0.6f, 0.75f));
        BoneHomes.Flame(r, V(0f, 0.6f, 0f), 0.52f, seed);
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Grey, V(s * 1f, -0.4f, 0f), V(s * 0.85f, 1.95f, 0f), 0.08f);
        StiltParts.Bar(r, Grey, V(-0.95f, 1.85f, 0f), V(0.95f, 1.87f, 0f), 0.06f);
        r.Add(SolidShape.Round, CityLooks.Soot, V(0f, 1.42f, 0f), V(0.46f, 0.34f, 0.46f), Quaternion.identity);
        StiltParts.Bar(r, Rope, V(0f, 1.85f, 0f), V(0f, 1.55f, 0f), 0.03f);
        foreach (float x in new[] { -0.55f, 0.52f }) StiltParts.Fish(r, V(x, 1.8f, 0f), 0.4f, 90f, CityLooks.Stockfish);
        BoneSkin.Smoke(r, V(0f, 1.9f, 0f), 0.8f);
    }

    protected override void Bench(KitRecipe r, int seed)
    {
        StiltParts.Slat(r, Pale, V(-0.9f, 0.44f, 0f), V(0.9f, 0.44f, 0f), 0.42f, 0.07f, Vector3.up);
        foreach (float x in new[] { -0.7f, 0.7f })
            foreach (float z in new[] { -0.16f, 0.16f }) StiltParts.Bar(r, Mangrove, V(x * 1.08f, -0.3f, z * 1.4f), V(x, 0.42f, z), 0.08f);
    }

    protected override void Stall(KitRecipe r, int seed, string goods)
    {
        StiltParts.Canoe(r, V(0f, 0.38f, 0f), 90f, 3.6f, seed, true, Black, false, 0f, 1.4f);
        foreach (float x in new[] { -0.85f, 0.85f })
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, V(x, -0.2f, s * 0.5f), V(x, 0.72f, -s * 0.3f), 0.09f);
        StiltParts.Slat(r, Pale, V(-1.2f, 0.94f, 0f), V(1.2f, 0.94f, 0f), 0.95f, 0.05f, Vector3.up);
        for (int k = 0; k < 7; k++)
        {
            var p = V(-1f + 0.33f * k, 0.97f, 0.2f * (k % 2 * 2 - 1));
            switch (goods)
            {
                case "0":
                    for (int i = 0; i < 3; i++) r.Add(SolidShape.Round, i == 1 ? Shell : Wax, p + V(0.09f * (i - 1), 0.14f + 0.03f * i, 0f), V(0.065f, 0.28f + 0.06f * i, 0.065f), Quaternion.identity);
                    break;
                case "1": StiltParts.CrabPot(r, p, 0.36f, 50f * k, seed + k); break;
                case "2": r.Add(SolidShape.Smooth, k % 2 == 0 ? Tannin : Rope, p + Vector3.up * 0.09f, V(0.34f, 0.18f, 0.34f), Quaternion.identity); break;
                default:
                    StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Pale, p + V(0f, 0.03f, -0.55f), p + V(0f, 0.06f, 0.35f), 0.04f);
                    StiltParts.Slat(r, k % 2 == 0 ? Mangrove : Pale, p + V(0f, 0.06f, 0.3f), p + V(0f, 0.07f, 0.72f), 0.17f, 0.03f, Vector3.up);
                    break;
            }
        }
        foreach (float x in new[] { -1.3f, 1.3f })
            foreach (float z in new[] { -0.75f, 0.75f }) StiltParts.Bar(r, Mangrove, V(x * 1.04f, -0.4f, z * 1.06f), V(x, 2.15f, z), 0.1f);
        StiltParts.Gabled(r, new StiltParts.Roof(false, -0.75f, 0.75f, -1.3f, 1.3f, 2.15f, 0.95f, 0.4f, 0.25f, 0.25f, 0.2f, 0.35f, 0.35f), seed, 0.5f);
    }

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        int n = Mathf.Max(2, Mathf.RoundToInt(length / 1.7f));
        for (int k = 0; k <= n; k++)
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Grey, V(s * 0.65f, -0.3f, length * k / n), V(-s * 0.12f, 2.15f, length * k / n), 0.08f);
        StiltParts.Bar(r, Mangrove, V(0f, 2f, -0.2f), V(0f, 2f, length + 0.2f), 0.09f);
        for (float z = 0.3f; z < length - 0.15f; z += 0.29f)
        {
            int k = Mathf.RoundToInt(z / 0.29f);
            StiltParts.Fish(r, V(0f, 1.96f, z), 0.5f + 0.2f * U(seed, k, 11513), 90f + 14f * KitNoise.Hash(seed, k, 11515), k % 4 == 0 ? Shell : CityLooks.Stockfish);
        }
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        StiltParts.Canoe(r, V(0f, 0.06f, 0f), 90f, wide, seed, false, seed % 2 == 0 ? Grey : Black, false, 0f, 0.8f);
        r.Box(CityLooks.EarthFloor, V(-wide * 0.4f, 0.12f, -0.18f), V(wide * 0.4f, 0.36f, 0.18f));
        for (float a = -wide * 0.4f + 0.2f; a < wide * 0.4f - 0.1f; a += 0.5f) r.Add(crop == 1 ? SolidShape.Pyramid : SolidShape.Dome, crop == 2 ? CityLooks.Leafage : crop == 0 ? StiltParts.Young : CityLooks.LeafLight, V(a, 0.5f, 0f), V(0.44f, 0.42f + 0.16f * U(seed, (int)(a * 9f), 11517), 0.4f), Quaternion.identity);
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        for (int k = 0; k < 4; k++) StiltParts.Bar(r, k % 2 == 0 ? Grey : Mangrove, to * (k / 4f) + V(0f, -0.25f, 0f), to * (k / 4f) + V(0.02f, 0.72f + 0.2f * U(seed, k, 11519), 0f), 0.055f);
        foreach (float y in new[] { 0.28f, 0.58f }) StiltParts.Slat(r, Mat, V(0f, y, 0f), to + V(0f, y, 0f), 0.05f, 0.14f, Vector3.up);
    }

    protected override void Animal(KitRecipe r, int seed)
    {
        string body = seed % 3 == 0 ? Pale : CityLooks.Linen;
        r.Begin(KitPart.Panel, body);
        r.Add(SolidShape.Smooth, body, V(0f, 0.2f, 0f), V(0.24f, 0.22f, 0.4f), Quaternion.Euler(-8f, 0f, 0f));
        r.Add(SolidShape.Cone, body, V(0f, 0.27f, -0.22f), V(0.14f, 0.16f, 0.1f), Quaternion.Euler(-60f, 0f, 0f));
        StiltParts.Bar(r, body, V(0f, 0.24f, 0.15f), V(0f, 0.42f, 0.2f), 0.09f);
        r.Add(SolidShape.Smooth, seed % 3 == 0 ? CityLooks.Turf : body, V(0f, 0.45f, 0.22f), V(0.13f, 0.13f, 0.16f), Quaternion.identity);
        r.Box(Wax, V(-0.035f, 0.41f, 0.28f), V(0.035f, 0.44f, 0.39f));
        foreach (float x in new[] { -0.06f, 0.06f }) r.Box(Wax, V(x - 0.015f, -0.02f, -0.02f), V(x + 0.015f, 0.12f, 0.02f));
    }

    protected override void Fuel(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -0.5f, 0.5f })
            foreach (float z in new[] { -0.28f, 0.28f }) StiltParts.Bar(r, Mangrove, V(x * 1.1f, -0.3f, z * 1.1f), V(x, 0.95f, z), 0.07f);
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < 4; k++) StiltParts.Bar(r, (row + k) % 3 == 0 ? Black : Mangrove, V(-0.6f, 0.4f + 0.14f * row, -0.21f + 0.14f * k), V(0.6f, 0.4f + 0.14f * row, -0.21f + 0.14f * k), 0.13f);
        StiltParts.Slat(r, StiltParts.OldNipa, V(-0.75f, 1.05f, 0f), V(0.75f, 1.05f, 0f), 0.85f, 0.06f, Vector3.up);
    }

    protected override void Line(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -1.45f, 1.45f }) StiltParts.Bar(r, Grey, V(x, -0.3f, 0f), V(x, 2.4f, 0f), 0.08f);
        StiltParts.Line(r, V(-1.45f, 2.3f, 0f), V(1.45f, 2.3f, 0f), 0.08f);
        StiltParts.Hung(r, V(-1.25f, 2.24f, 0f), V(-0.2f, 2.22f, 0f), 1.1f, seed % 2 == 0 ? CityLooks.Madder : Tannin, seed);
        StiltParts.Hung(r, V(0f, 2.22f, 0f), V(0.55f, 2.22f, 0f), 0.8f, CityLooks.Linen, seed + 1, 0.05f, 3);
        StiltParts.Hung(r, V(0.72f, 2.23f, 0f), V(1.25f, 2.25f, 0f), 0.62f, CityLooks.OldLimewash, seed + 2, 0.05f, 3);
    }

    protected override void Find(KitRecipe r, int seed)
    {
        r.Add(SolidShape.Round, CityLooks.Woad, V(0f, 0.16f, 0f), V(0.36f, 0.36f, 0.36f), Quaternion.identity);
        StiltParts.Netted(r, V(-0.35f, 0.3f, 0.1f), V(0.35f, 0.2f, 0.1f), 0.3f, 0.08f, seed, 0.14f);
        StiltParts.Canoe(r, V(0.45f, 0.02f, 0.1f), 30f, 0.8f, seed, false, Black, false, 0f, 0.25f);
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        l.Loose("a yard thing", h.Spot(-side * (w + 0.9f), d * 0.1f), turn + 90f * side, 0.8f, own((r, s) =>
        {
            if (s % 2 == 0) for (int k = 0; k < 4; k++) StiltParts.CrabPot(r, V(-0.35f + 0.7f * (k % 2), k > 1 ? 0.4f : 0f, k > 1 ? 0.15f : 0f), 0.62f, 33f * k, s + k);
            else
            {
                StiltParts.Jar(r, V(-0.3f, 0f, 0f), 0.6f, 0.85f, CityLooks.OldPlank, Black, s);
                StiltParts.Basket(r, V(0.38f, 0f, 0.1f), 0.52f, 0.34f, Shell, s);
            }
        }), true, false, 12);
    }

    protected override (string name, float half, float high)? Gate => ("the tide gate", 1.7f, 5.4f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            StiltParts.Bar(r, Mangrove, V(s * (half + 0.45f), -0.6f, 0f), V(s * (half + 0.1f), high, 0f), 0.24f);
            StiltParts.Bar(r, Mangrove, V(s * (half + 0.95f), -0.5f, 0.6f), V(s * (half + 0.25f), high * 0.55f, 0f), 0.14f);
            TideMark(r, V(s * (half + 0.38f), 0f, 0f), 0.36f);
        }
        StiltParts.Bar(r, Mangrove, V(-half - 0.9f, high * 0.78f, 0f), V(half + 0.9f, high * 0.82f, 0f), 0.17f);
        StiltParts.Canoe(r, V(0f, high * 0.82f, 0f), 90f, 2f * half + 1.6f, seed, true, Black, false, 0f, 0.9f);
        for (int k = 0; k < 7; k++) StiltParts.Slat(r, k % 2 == 0 ? Tannin : CityLooks.Madder, V(-half + 0.3f + k * (2f * half - 0.6f) / 6f, high * 0.79f, 0f), V(-half + 0.35f + k * (2f * half - 0.6f) / 6f, high * 0.79f - 0.55f - 0.2f * (k % 2), 0.08f), 0.24f, 0.02f, Vector3.forward);
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        bool farm = laid.home.kind == HomesKind.Farmstead;
        Vector2 sea = laid.seaward, along = new(-sea.y, sea.x);
        l.Loose("nets on their poles", laid.landing - sea * 9f - along * 9f, HomesLaying.Heading(along), 2.1f, own((r, s) =>
        {
            foreach (float x in new[] { -2f, 0f, 2f }) StiltParts.Bar(r, Grey, V(x, -0.3f, 0f), V(x, 2.6f, 0f), 0.09f);
            StiltParts.Netted(r, V(-2f, 2.5f, 0f), V(0f, 2.5f, 0f), 1.9f, 0.2f, s);
            StiltParts.Netted(r, V(0f, 2.5f, 0f), V(2f, 2.5f, 0f), 1.6f, 0.25f, s + 1);
        }), false, false, 60);
        if (!farm) l.Loose("a flag", laid.middle + laid.Lee * 7f, 0f, 0.5f, own((r, s) => StiltParts.Pennant(r, V(0f, -0.4f, 0f), 9.5f, laid.Lee, CityLooks.Madder, s)), false, false, 60);
    }

    static void GreatCanoe(KitRecipe r, int seed, float up, float length)
    {
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float z in new[] { -length * 0.3f, 0f, length * 0.3f })
        {
            foreach (float s in new[] { -1f, 1f })
            {
                StiltParts.Bar(r, Mangrove, V(s * 1.7f, -0.7f, z), V(-s * 0.75f, up + 1.2f, z), 0.24f);
                TideMark(r, V(s * 1.15f, 0f, z), 0.36f);
            }
            StiltParts.Bar(r, Mangrove, V(-1.05f, up - 0.1f, z), V(1.05f, up - 0.1f, z), 0.18f);
        }
        StiltParts.Canoe(r, V(0f, up, 0f), 0f, length, seed, true, Black, false, 0f, 2.6f);
        foreach (float z in new[] { -1.6f, 1.2f })
            foreach (float x in new[] { -0.85f, 0.85f }) StiltParts.Bar(r, Mangrove, V(x, up + 0.7f, z), V(x, up + 2.4f, z), 0.08f);
        StiltParts.Gabled(r, new StiltParts.Roof(true, -0.85f, 0.85f, -1.6f, 1.2f, up + 2.4f, 1.15f, 0.35f, 0.3f, 0.3f, 0.25f, 0.5f, 0.5f), seed, 0.4f);
        for (int k = 0; k < 4; k++) StiltParts.Jar(r, V(0.3f * (k % 2 * 2 - 1), up + 0.55f, 1.9f + 0.55f * k), 0.52f, 0.75f, k % 2 == 0 ? Wax : CityLooks.OldPlank, Black, seed + k);
        StiltParts.Bar(r, Rope, V(1.12f, up + 1f, -length * 0.14f), V(1.4f, 0.3f, -length * 0.14f), 0.05f);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, Rope, Vector3.Lerp(V(1.4f, 0.3f, -length * 0.14f), V(1.12f, up + 1f, -length * 0.14f), k / 6f), Vector3.one * 0.13f, Quaternion.identity);
        StiltParts.Pennant(r, V(0f, up + 0.5f, -length * 0.36f), 4.4f, new Vector2(0.6f, -1f), CityLooks.Madder, seed);
    }

    public override bool InPlay => false;

    public override HomesOdd Brow { get; } = new() { name = "the great canoe", told = "a canoe for forty on trestles on the brow of a hill, its jars filled every new moon, tied with one knot a child can undo", high = 7f, reach = 3.4f, make = (r, seed) => GreatCanoe(r, seed, 2.6f, 11f) };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the canoe for everybody", told = "a canoe with a seat for each person in the place, up on trestles, its water jars full: every full moon they all get in and are counted", place = HomesPlace.Height, high = 6f, reach = 3f, make = (r, seed) => GreatCanoe(r, seed, 2.1f, 9f) },
        new() { name = "the tide pole", told = "a pole as high as a ship's mast, marked from the ground up: the water has reached the third mark, once, and somebody has cut the rest anyway", place = HomesPlace.Shore, high = 10f, reach = 1.4f, make = (r, seed) =>
        {
            StiltParts.Pennant(r, V(0f, -0.5f, 0f), 10f, new Vector2(1f, 0.3f), CityLooks.Madder, seed);
            for (int k = 0; k < 9; k++)
            {
                float y = 0.9f * (k + 1);
                r.Add(SolidShape.Round, k == 2 ? CityLooks.Madder : k % 2 == 0 ? Shell : Black, V(0f, y, 0f), V(k == 2 ? 0.5f : 0.34f, 0.14f, k == 2 ? 0.5f : 0.34f), Quaternion.identity);
                StiltParts.Slat(r, Shell, V(0.1f, y, -0.12f), V(0.62f, y, -0.12f), 0.05f, 0.16f, Vector3.up);
            }
            foreach (float a in new[] { 20f, 140f, 260f }) StiltParts.Bar(r, Mangrove, Quaternion.Euler(0f, a, 0f) * V(1.2f, -0.4f, 0f), V(0f, 2.4f, 0f), 0.13f);
        } },
        new() { name = "the bridge over the grass", told = "a boardwalk on legs from nowhere to nowhere, across a hollow no water was ever in; it is mended every spring, and lovers walk on it", place = HomesPlace.Heart, high = 2.4f, reach = 2.6f, make = (r, seed) =>
        {
            StiltParts.Deck(r, -0.75f, -2.5f, 0.75f, 2.5f, 1.05f, true, seed, 0.3f);
            foreach (float z in new[] { -2.2f, 0f, 2.2f })
                foreach (float x in new[] { -0.65f, 0.65f })
                {
                    StiltParts.Bar(r, Mangrove, V(x * 1.3f, -0.6f, z), V(x, 2.1f, z), 0.15f);
                    TideMark(r, V(x * 1.14f, 0f, z), 0.26f);
                }
            foreach (float x in new[] { -0.68f, 0.68f }) StiltParts.Bar(r, Grey, V(x, 1.95f, -2.4f), V(x, 1.95f, 2.4f), 0.07f);
            StiltParts.Heron(r, V(0.2f, 1.06f, 1.4f), 1.1f, 150f);
            StiltParts.Canoe(r, V(1.5f, 0.02f, 0.2f), 8f, 3.6f, seed, true, Black);
        } },
    };
}
