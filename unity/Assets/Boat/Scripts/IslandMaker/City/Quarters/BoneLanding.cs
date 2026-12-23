using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone city's landing quarter (the study docs/design/studies/city-from-ground/quarters/bone/): the first of the bone city a sailor meets, laid by hand on its own ground (BoneLandingGround) as one settlement plan, key bone-landing. The landing under its jaw gate; the works and the poor's huts to the west, downwind; the market on the bench above; the houses of the ribs between; and the way up through the Old One, a whale's skeleton still lying in the hill, to the rib hall on the brow. Each building is a place, a way it faces, a kind, a form and a household; its floor is the height of the ground its door opens on, kept within what a wall can hold and a bank can stand; its yard is a pad cut and filled by the shared earthwork; a path runs from its door to its street, with steps where the floor is higher.
public enum BoneQuarterPart { Landing, Works, Newa, Market, Ribs, Brow }

public readonly struct BoneHouse
{
    public readonly string name, kit, form, trade;
    public readonly BoneQuarterPart part;
    public readonly Vector2 at;
    public readonly float bearing, wide, deep, high;
    public readonly Standing standing;
    public readonly bool lived;

    public BoneHouse(BoneQuarterPart part, string name, string kit, string form, float x, float z, float bearing, float wide, float deep, float high, Standing standing, string trade, bool lived = true)
    {
        this.part = part;
        this.name = name;
        this.kit = kit;
        this.form = form;
        this.trade = trade;
        this.lived = lived;
        at = new Vector2(x, z);
        this.bearing = bearing;
        this.wide = wide;
        this.deep = deep;
        this.high = high;
        this.standing = standing;
    }

    public Vector2 Front => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
    public Vector2 Door => at + Front * (deep * 0.5f);
    public int Seed => Mathf.RoundToInt(at.x * 7f) * 1009 + Mathf.RoundToInt(at.y * 7f);
}

public static class BoneLanding
{
    public const string Key = "bone-landing";
    public const float FillMost = 2f, CutMost = 2.4f, YardFront = 1.1f, YardSide = 0.55f, YardBack = 0.7f, Lift = 0.12f, StepRise = 0.17f, StepTread = 0.32f;

    const Standing Mid = Standing.Middle, High = Standing.High, Poor = Standing.Low;
    const string H = BoneLandingKit.RibHouse, K = BoneLandingKit.KelpHut, V = BoneLandingKit.Vault;

    public static readonly BoneHouse[] Houses =
    {
        new(BoneQuarterPart.Landing, "Peva's inn", H, "inn", 251f, 258f, 262f, 8f, 14f, 6.2f, High, "innkeeper"),
        new(BoneQuarterPart.Landing, "the quay-keeper's", H, "side-on", 209.2f, 257f, 4f, 8.6f, 5f, 3.7f, Mid, "quay-keeper"),

        new(BoneQuarterPart.Works, "the try-works", BoneLandingKit.TryWorks, "try-works", 151f, 281.5f, 180f, 11f, 12f, 8.6f, Mid, "try-boilers", false),
        new(BoneQuarterPart.Works, "the bone store", V, "store", 179.5f, 257f, 5f, 9f, 11f, 8f, Mid, "rib-setters", false),
        new(BoneQuarterPart.Works, "the oil store", V, "oil store", 196f, 258f, 355f, 8f, 9.5f, 4f, Mid, "oil-keepers", false),
        new(BoneQuarterPart.Works, "Sorek's splitting house", H, "workshop", 134f, 262f, 340f, 5f, 8f, 3.8f, Mid, "baleen splitter", false),

        new(BoneQuarterPart.Newa, "Ulo's hut", K, "single", 160.6f, 254f, 90f, 4.6f, 5.6f, 4.2f, Poor, "kelp-cutter"),
        new(BoneQuarterPart.Newa, "the kelp-layers' huts", K, "pair", 153.5f, 241f, 72f, 8.4f, 5.4f, 4.2f, Poor, "kelp-layers"),
        new(BoneQuarterPart.Newa, "Hami's hut", K, "single", 170.5f, 239f, 280f, 4.5f, 5.4f, 4f, Poor, "try-boiler"),
        new(BoneQuarterPart.Newa, "Tov's hut", K, "single", 152.4f, 227f, 86f, 4.7f, 5.7f, 4.4f, Poor, "try-boiler"),
        new(BoneQuarterPart.Newa, "the widow Ikva's hut", K, "single", 169.5f, 225.5f, 255f, 4.4f, 5.4f, 4f, Poor, "net mender"),
        new(BoneQuarterPart.Newa, "Rusk's hut", K, "single", 155.6f, 212f, 70f, 4.7f, 5.6f, 4.3f, Poor, "rib carrier"),
        new(BoneQuarterPart.Newa, "Oma's huts", K, "pair", 164.5f, 199.5f, 35f, 8.2f, 5.4f, 4.1f, Poor, "kelp-cutters"),
        new(BoneQuarterPart.Newa, "Yarel's hut", K, "single", 181.5f, 208.5f, 212f, 4.5f, 5.4f, 4f, Poor, "crab catcher"),
        new(BoneQuarterPart.Newa, "Dov's hut", K, "single", 180f, 192f, 38f, 4.6f, 5.4f, 4.2f, Poor, "rib carrier"),

        new(BoneQuarterPart.Market, "the rib bay", BoneLandingKit.RibBay, "market", 271f, 192.5f, 270f, 14f, 16f, 4.4f, Mid, "stallholders", false),
        new(BoneQuarterPart.Market, "Vir's fish shop", H, "fishmonger", 275.5f, 209f, 178f, 5.6f, 9.6f, 3.6f, Mid, "fishmonger"),
        new(BoneQuarterPart.Market, "Zehovak's bone shop", H, "carver", 259f, 177.8f, 3f, 5.4f, 10f, 3.6f, Mid, "bone carver"),
        new(BoneQuarterPart.Market, "Ravath's oil shop", V, "oil seller", 268f, 178.2f, 0f, 6f, 8f, 4.2f, High, "oil seller"),
        new(BoneQuarterPart.Market, "Mago's baleen shop", H, "baleen maker", 277.5f, 178f, 358f, 5.6f, 9f, 5.6f, High, "baleen maker"),
        new(BoneQuarterPart.Market, "the chandler's loft", H, "loft", 249.8f, 204f, 62f, 4.8f, 8.6f, 6.1f, Mid, "chandler"),

        new(BoneQuarterPart.Ribs, "Lorrin the pilot's", H, "low", 220.6f, 252.6f, 66f, 4.4f, 7.6f, 3.6f, Mid, "pilot"),
        new(BoneQuarterPart.Ribs, "the sail-mender's", H, "loft", 247.4f, 245.4f, 244f, 4.6f, 8.4f, 5.4f, Mid, "sail mender"),
        new(BoneQuarterPart.Ribs, "Kesh the rib-setter's", H, "loft", 243.4f, 221.6f, 57f, 4.6f, 8f, 5.7f, Mid, "rib-setter"),
        new(BoneQuarterPart.Ribs, "the two Halis'", H, "double", 216.6f, 226.4f, 95f, 7.8f, 7.6f, 3.7f, Mid, "lamp trimmers"),
        new(BoneQuarterPart.Ribs, "Borun's", H, "loft", 216.3f, 215.6f, 90f, 4.5f, 8.4f, 5.3f, Mid, "whaler"),
        new(BoneQuarterPart.Ribs, "Neva's", H, "low", 216.7f, 206.4f, 90f, 4.3f, 7.4f, 3.4f, Mid, "weaver"),
        new(BoneQuarterPart.Ribs, "Tamsa's", H, "low", 227.4f, 214.2f, 270f, 4.3f, 7.6f, 3.5f, Mid, "fisher"),
        new(BoneQuarterPart.Ribs, "old Ferro's", H, "loft", 227.7f, 204.8f, 270f, 4.5f, 8.2f, 5.2f, Mid, "whaler"),
        new(BoneQuarterPart.Ribs, "Sidra's", H, "side-on", 236.4f, 189.5f, 145f, 8.4f, 4.9f, 3.6f, Mid, "comb cutter"),
        new(BoneQuarterPart.Ribs, "Arrin's", H, "low", 262.4f, 239f, 186f, 4.4f, 7.4f, 3.4f, Mid, "fisher"),
        new(BoneQuarterPart.Ribs, "the two Jorans'", H, "double", 272.4f, 238.6f, 174f, 7.6f, 7.4f, 3.6f, Mid, "boat menders"),
        new(BoneQuarterPart.Ribs, "Maru's", H, "loft", 272.4f, 222.2f, 355f, 4.5f, 8.4f, 5.4f, Mid, "whaler"),
        new(BoneQuarterPart.Ribs, "Ilse's", H, "side-on", 292f, 246.5f, 155f, 8.6f, 4.9f, 3.6f, Mid, "kelp dyer"),
        new(BoneQuarterPart.Ribs, "Pell's", H, "low", 298.4f, 231.2f, 330f, 4.4f, 7.6f, 3.5f, Mid, "fisher"),
        new(BoneQuarterPart.Ribs, "Wenna's", H, "low", 292.6f, 223.4f, 264f, 4.3f, 7.2f, 3.4f, Mid, "fish salter"),
        new(BoneQuarterPart.Ribs, "Osk's", H, "double", 308f, 235f, 318f, 7.6f, 7.2f, 3.6f, Mid, "whalers"),
        new(BoneQuarterPart.Ribs, "Goran's", H, "low", 309f, 258.5f, 130f, 4.3f, 7.2f, 3.4f, Mid, "net mender"),

        new(BoneQuarterPart.Brow, "the lamp-master's", H, "loft", 305f, 200f, 187f, 4.8f, 9f, 5.8f, High, "lamp-master"),
        new(BoneQuarterPart.Brow, "the count-keeper's", H, "double", 319f, 193.6f, 205f, 8f, 8f, 3.9f, High, "count-keeper"),
        new(BoneQuarterPart.Brow, "the ship-chandler's widow's", H, "loft", 311f, 178.5f, 28f, 4.7f, 8.6f, 5.6f, High, "money lender"),
        new(BoneQuarterPart.Brow, "Teyo's", H, "side-on", 327.5f, 161f, 96f, 9f, 5.2f, 3.9f, High, "ship's master"),
        new(BoneQuarterPart.Brow, "the ambergris widow's", H, "low", 325.8f, 172.6f, 40f, 4.8f, 8f, 3.7f, High, "ambergris seller"),

        new(BoneQuarterPart.Brow, "the rib hall", BoneLandingKit.RibHall, "hall", 248f, 95f, 312f, 20f, 60f, 20f, High, "the listeners", false),
        new(BoneQuarterPart.Brow, "the listeners' house", H, "low", 199f, 99f, 55f, 4.8f, 8f, 3.7f, High, "listener"),
    };

    public static readonly (float x, float z, float wide, float deep, float turn)[] Gardens = { (249f, 163.8f, 17f, 4.6f, 3f), (268.5f, 162.6f, 16f, 4.8f, -2f), (251.5f, 149.8f, 18f, 5f, 2f), (271.5f, 147.6f, 17f, 5f, -4f), (255f, 141.6f, 16f, 4.6f, 2f), (274f, 139.4f, 15f, 4.6f, -4f), (236f, 145.4f, 10f, 4.8f, 12f) };

    static readonly Lazy<Dictionary<string, float>> floors = new(() => Houses.ToDictionary(h => h.name, Floored));

    public static ISettlementGround Ground => SettlementGrounds.BoneBay;

    public static float FloorOf(BoneHouse h) => floors.Value[h.name];

    static IEnumerable<Vector2> Over(BoneHouse h, float past)
    {
        var across = new Vector2(-h.Front.y, h.Front.x);
        for (float a = -0.5f; a <= 0.51f; a += 0.25f)
            for (float b = -0.5f; b <= 0.51f; b += 0.25f) yield return h.at + across * (a * (h.wide + past)) + h.Front * (b * (h.deep + past));
    }

    static float Floored(BoneHouse h)
    {
        var under = Over(h, 0.6f).Select(p => Ground.Height(p.x, p.y)).ToList();
        var before = h.Door + h.Front * 1.2f;
        return Mathf.Clamp(Ground.Height(before.x, before.y) + Lift, Mathf.Max(Ground.Water + 1.3f, under.Max() - CutMost), Mathf.Max(Ground.Water + 1.5f, under.Min() + FillMost));
    }

    public static SettlementBuilding Building(BoneHouse h) => new(h.at, h.Front, h.wide, h.deep, FloorOf(h), h.high, 0f, "bone.baleen", "bone.kelp", false, false, h.Seed,
        new SettlementHousehold(h.form, h.name, h.lived, CottageTrade.Fisher, h.standing), VillageWalling.Plank, h.kit, h.Seed % 2 == 0 && h.form is not ("inn" or "hall" or "try-works"));

    public static EarthPad Yard(BoneHouse h)
    {
        bool hall = h.kit == BoneLandingKit.RibHall;
        float ahead = YardFront;
        for (float s = 0f; s < YardFront; s += 0.05f)
            foreach (var w in BoneLandingWays.All)
                foreach (float x in new[] { -0.5f, 0f, 0.5f })
                    if (w.Off(h.Door + h.Front * s + new Vector2(-h.Front.y, h.Front.x) * (x * h.wide), out _, out _) < w.half + 0.35f) ahead = Mathf.Min(ahead, Mathf.Max(0.1f, s - 0.05f));
        float front = hall ? 0.2f : ahead, side = hall ? 0.2f : YardSide, back = hall ? 0.2f : YardBack;
        return new EarthPad(h.at + h.Front * ((front - back) * 0.5f), h.wide + side * 2f, h.deep + front + back, FishingQuarter.Bearing(h.Front), FloorOf(h) - 0.06f, hall ? 0.3f : 0.85f);
    }

    public static (Vector2[] line, float from, float to) DoorPath(BoneHouse h)
    {
        var at = h.Door + h.Front * 0.2f;
        float best = float.MaxValue;
        var to = at;
        float height = 0f;
        foreach (var l in BoneLandingWays.Levels)
        {
            var out_ = h.Door + h.Front * 1.4f;
            if (l.Outside(out_) < 0f && l.name != BoneLandingWays.HallFloor.name) return (new[] { at, out_ }, FloorOf(h), l.height);
        }
        foreach (var w in BoneLandingWays.All)
            for (float s = 0f; s <= w.Length; s += 0.25f)
            {
                var p = w.At(s, out _, out float level);
                var d = p - h.Door;
                float off = d.magnitude - w.half, ahead = Vector2.Dot(d.normalized, h.Front), cost = off + 6f * (1f - ahead);
                if (ahead < 0.3f || cost >= best) continue;
                best = cost;
                to = p;
                height = level;
            }
        return (new[] { at, h.Door + h.Front * 1.1f, to }, FloorOf(h), height);
    }

    public static SettlementPlan Settlement()
    {
        var plan = new SettlementPlan(Key);
        foreach (var h in Houses)
        {
            plan.buildings.Add(Building(h));
            plan.pads.Add(Yard(h));
            plan.ways.Add((DoorPath(h).line, 0.45f));
        }
        foreach (var g in Gardens)
        {
            float turn = g.turn * Mathf.Deg2Rad;
            plan.pads.Add(new EarthPad(new Vector2(g.x, g.z), g.wide, g.deep, g.turn, GroundWorks.Balanced(Ground.Height, new Vector2(g.x, g.z), new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)), g.wide, g.deep), 0.9f));
        }
        foreach (var w in BoneLandingWays.All) plan.ways.Add((w.line, w.half));
        plan.pieces.AddRange(BoneLandingWorks.Of(new GroundWorks((x, z) => Ground.Height(x, z), (x, z) => GroundWorks.EarthStands, plan.Worked())));
        return plan;
    }
}
