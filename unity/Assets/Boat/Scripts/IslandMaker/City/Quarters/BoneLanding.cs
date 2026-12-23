using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone city's landing quarter (the study docs/design/studies/city-from-ground/quarters/bone/): the first of the bone city a sailor meets, laid by hand on its own ground (BoneLandingGround) as one settlement plan, key bone-landing. Its streets are lined and not dotted: each row (BoneRow) names who lives along one side of a way and where the row begins, and its houses are set one against the next, their fronts on the way, each moved on only as far as it must to clear a crossing way, a square or a house already there; the works, the market's shops, the skull, the rib hall and the brow's few houses are set down each at its own place. A building's floor is the height of the way its door opens on; its yard is a pad cut and filled by the shared earthwork.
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
    public Vector2 Across => new(-Front.y, Front.x);
    public bool Homely => kit == BoneLandingKit.RibHouse;
    public Vector2 Door => at + Front * (deep * 0.5f) + (Homely ? Across * BoneHouses.DoorOff(wide, Seed) : Vector2.zero);
    public int Seed => Mathf.RoundToInt(at.x * 7f) * 1009 + Mathf.RoundToInt(at.y * 7f);
}

public static class BoneLanding
{
    public const string Key = "bone-landing";
    public const float FillMost = 2.7f, CutMost = 2.4f, YardFront = 0.6f, YardSide = 0.1f, YardBack = 0.5f, Lift = 0.06f, StepRise = 0.17f, StepTread = 0.32f;

    const Standing Mid = Standing.Middle, High = Standing.High, Poor = Standing.Low;
    const string H = BoneLandingKit.RibHouse, K = BoneLandingKit.KelpHut, V = BoneLandingKit.Vault, Lean = "leaning", Low = "burrow", Shop = "shop";
    const float Party = 0.12f;

    readonly struct Lot
    {
        public readonly string name, form, trade;
        public readonly float wide, deep, high;
        public readonly Standing standing;

        public Lot(string name, string form, float wide, float deep, float high, string trade, Standing standing = Mid)
        {
            this.name = name;
            this.form = form;
            this.wide = wide;
            this.deep = deep;
            this.high = high;
            this.trade = trade;
            this.standing = standing;
        }
    }

    static readonly (string way, int side, float from, BoneQuarterPart part, Lot[] lots)[] rows =
    {
        (BoneLandingWays.Spine, -1, 25f, BoneQuarterPart.Landing, new[] { new Lot("Peva's inn", "inn", 7.6f, 12.4f, 8.3f, "innkeeper", High) }),
        (BoneLandingWays.Spine, 1, 26f, BoneQuarterPart.Ribs, new[]
        {
            new Lot("Lorrin the pilot's", Lean, 5f, 7.8f, 6.3f, "pilot"), new Lot("the sail-mender's", Lean, 5.4f, 8f, 6.9f, "sail mender"), new Lot("Kesh the rib-setter's", Lean, 4.8f, 7.6f, 6.1f, "rib-setter"), new Lot("the two Halis'", Lean, 5.2f, 7.8f, 6.6f, "lamp trimmers"),
            new Lot("the chandler's", Shop, 5.6f, 8.2f, 7.1f, "chandler"), new Lot("Borun's", Lean, 5f, 8f, 6.2f, "whaler"), new Lot("Sidra the comb cutter's", Low, 4.8f, 7f, 3.7f, "comb cutter"),
        }),
        (BoneLandingWays.Well, 1, 6f, BoneQuarterPart.Ribs, new[] { new Lot("the tally-scratcher's", Lean, 4.7f, 7.4f, 6.7f, "tally-scratcher") }),
        (BoneLandingWays.Spine, -1, 34f, BoneQuarterPart.Ribs, new[]
        {
            new Lot("Ilse the kelp dyer's", Shop, 5.4f, 8f, 6.4f, "kelp dyer"), new Lot("Maru's", Lean, 4.9f, 7.7f, 6.9f, "whaler"), new Lot("Arrin's", Low, 4.7f, 7.2f, 3.6f, "fisher"), new Lot("Orrec the drum maker's", Shop, 5.3f, 8f, 6.5f, "drum maker"), new Lot("Tamsa's", Lean, 5f, 7.8f, 6.2f, "fisher"),
        }),
        (BoneLandingWays.Comb, 1, 5f, BoneQuarterPart.Ribs, new[]
        {
            new Lot("Neva the weaver's", Lean, 4.9f, 7.6f, 6.4f, "weaver"), new Lot("old Ferro's", Low, 4.6f, 6.8f, 3.6f, "whaler"), new Lot("Goran the net mender's", Lean, 5f, 7.7f, 6.1f, "net mender"), new Lot("the healer's", Lean, 5.2f, 7.8f, 6.8f, "healer"),
            new Lot("Wenna the salter's", Low, 4.7f, 7f, 3.8f, "fish salter"), new Lot("Dara the rope twister's", Lean, 5.1f, 7.9f, 6.3f, "rope twister"), new Lot("Pell's", Lean, 4.8f, 7.6f, 6f, "crab catcher"),
        }),
        (BoneLandingWays.Comb, -1, 7f, BoneQuarterPart.Ribs, new[]
        {
            new Lot("the scratch-carver's", Lean, 4.8f, 7.6f, 6.6f, "scratch-carver"), new Lot("the midwife's", Lean, 5f, 7.7f, 6.2f, "midwife"), new Lot("Osk's", Low, 4.8f, 7.1f, 3.7f, "whaler"), new Lot("the lantern maker's", Shop, 5.3f, 7.9f, 6.7f, "lantern maker"), new Lot("the story-keeper's", Lean, 5.1f, 7.8f, 6.9f, "story-keeper"),
        }),
        (BoneLandingWays.Needle, 1, 9f, BoneQuarterPart.Ribs, new[] { new Lot("the two Wrens'", Low, 4.6f, 6.4f, 3.7f, "goose keepers") }),
        (BoneLandingWays.Needle, -1, 9f, BoneQuarterPart.Ribs, new[] { new Lot("Hald the eel catcher's", Lean, 4.9f, 7.4f, 6.2f, "eel catcher"), new Lot("Berrin the tooth-puller's", Lean, 4.8f, 7.4f, 6.5f, "tooth-puller") }),
        (BoneLandingWays.Pos, 1, 10f, BoneQuarterPart.Ribs, new[] { new Lot("Tilde's", Low, 4.7f, 7f, 3.6f, "weaver"), new Lot("the two Jorans'", Lean, 5f, 7.7f, 6.1f, "boat menders"), new Lot("the kelp raker's", Low, 4.8f, 7f, 3.7f, "kelp raker") }),
        (BoneLandingWays.Pos, -1, 11f, BoneQuarterPart.Ribs, new[] { new Lot("the hide-scraper's", Lean, 5.1f, 7.8f, 6.4f, "hide-scraper"), new Lot("Joss the diver's", Lean, 4.9f, 7.6f, 6f, "diver"), new Lot("Hanno's", Lean, 5f, 7.6f, 6.3f, "fisher") }),
        (BoneLandingWays.Road, -1, 14f, BoneQuarterPart.Brow, new[] { new Lot("the lamp-master's", Lean, 5.2f, 8.2f, 6.9f, "lamp-master", High), new Lot("the count-keeper's", Lean, 5.4f, 8.2f, 6.4f, "count-keeper", High) }),
        (BoneLandingWays.Road, 1, 18f, BoneQuarterPart.Brow, new[] { new Lot("Teyo the ship's master's", Lean, 5.6f, 8.4f, 7.1f, "ship's master", High), new Lot("the ambergris widow's", Low, 5f, 7.4f, 3.9f, "ambergris seller", High) }),
        (BoneLandingWays.Newa, 1, 16f, BoneQuarterPart.Newa, new[] { new Lot("Ulo's hut", "hut", 4.8f, 5.8f, 4.1f, "kelp-cutter", Poor), new Lot("the kelp-layers' hut", "hut", 5.2f, 6.1f, 4.4f, "kelp-layers", Poor), new Lot("Tov's hut", "hut", 4.7f, 5.7f, 3.9f, "try-boiler", Poor), new Lot("Rusk's hut", "hut", 5.2f, 6.1f, 4.3f, "rib carrier", Poor) }),
        (BoneLandingWays.Newa, -1, 19f, BoneQuarterPart.Newa, new[] { new Lot("Hami's hut", "hut", 4.9f, 5.9f, 4.2f, "try-boiler", Poor), new Lot("the widow Ikva's hut", "hut", 4.6f, 5.6f, 3.9f, "net mender", Poor), new Lot("Oma's hut", "hut", 5.3f, 6.2f, 4.5f, "kelp-cutter", Poor), new Lot("Yarel's hut", "hut", 5f, 5.9f, 4f, "crab catcher", Poor) }),
    };

    static readonly BoneHouse[] placed =
    {
        new(BoneQuarterPart.Landing, "the quay-keeper's", H, Low, 208f, 260.8f, 0f, 5f, 7.2f, 3.8f, Mid, "quay-keeper"),
        new(BoneQuarterPart.Works, "the try-works", BoneLandingKit.TryWorks, "try-works", 151f, 281.5f, 180f, 11f, 12f, 8.6f, Mid, "try-boilers", false),
        new(BoneQuarterPart.Works, "the bone store", V, "store", 179.5f, 260f, 2f, 9f, 11f, 8f, Mid, "rib-setters", false),
        new(BoneQuarterPart.Works, "the oil store", V, "oil store", 194f, 261.4f, 358f, 8f, 9.5f, 4f, Mid, "oil-keepers", false),
        new(BoneQuarterPart.Works, "Sorek's splitting house", H, Lean, 140f, 264.5f, 350f, 5.4f, 8f, 6.2f, Mid, "baleen splitter"),
        new(BoneQuarterPart.Market, "Vir's fish shop", H, Shop, 273.5f, 208.2f, 180f, 5.5f, 8f, 6.4f, Mid, "fishmonger"),
        new(BoneQuarterPart.Market, "Zehovak's bone shop", H, Shop, 258.6f, 178.2f, 2f, 5.4f, 8f, 6.6f, Mid, "bone carver"),
        new(BoneQuarterPart.Market, "Ravath's oil shop", H, Shop, 264.3f, 178.4f, 0f, 5.5f, 8.2f, 7f, High, "oil seller"),
        new(BoneQuarterPart.Market, "Mago's baleen shop", H, Shop, 270f, 178.4f, 0f, 5.4f, 8.2f, 6.5f, High, "baleen maker"),
        new(BoneQuarterPart.Market, "the rye-baker's", H, Shop, 275.7f, 178.2f, 359f, 5.5f, 8f, 6.1f, Mid, "rye baker"),
        new(BoneQuarterPart.Market, "the bell woman's", H, Lean, 281.3f, 178.6f, 356f, 5f, 7.7f, 6.7f, Mid, "bell ringer"),
        new(BoneQuarterPart.Brow, "the rib hall", BoneLandingKit.RibHall, "hall", 250f, 88f, BoneLandingWays.HallTurn, 32f, 74f, 30f, High, "the listeners", false),
        new(BoneQuarterPart.Brow, "the Old One's skull", BoneLandingKit.Skull, "skull", 197.65f, 130.39f, BoneLandingWays.SkullTurn, 20f, 14.6f, 15f, High, "the look-outs", false),
        new(BoneQuarterPart.Brow, "the listeners' house", H, Lean, 193.4f, 104f, 68f, 5.2f, 7.9f, 6.5f, High, "listener"),
    };

    public static readonly BoneHouse[] Houses = Laid();

    static BoneHouse[] Laid()
    {
        var laid = new List<BoneHouse>(placed);
        var homeless = new List<string>();
        foreach (var (name, side, from, part, lots) in rows)
        {
            var way = BoneLandingWays.Of(name);
            float s = from;
            foreach (var lot in lots)
            {
                BoneHouse? set = null;
                for (; s < way.Length - lot.wide * 0.5f; s += 0.1f)
                {
                    var h = On(way, side, s + lot.wide * 0.5f, lot, part);
                    if (!Clear(h, way, laid)) continue;
                    set = h;
                    break;
                }
                if (set == null)
                {
                    homeless.Add($"{lot.name} on {name}");
                    continue;
                }
                laid.Add(set.Value);
                s += lot.wide * 0.9f;
            }
        }
        if (homeless.Count > 0) throw new InvalidOperationException($"no room is left for {string.Join(", ", homeless)}");
        return laid.ToArray();
    }

    static BoneHouse On(BoneWay way, int side, float s, Lot lot, BoneQuarterPart part)
    {
        var p = way.At(s, out _, out _);
        var along = (way.At(s + lot.wide * 0.45f, out _, out _) - way.At(s - lot.wide * 0.45f, out _, out _)).normalized;
        var out_ = new Vector2(along.y, -along.x) * side;
        float back = way.half + 0.04f;
        for (int k = 0; k < 20; k++)
        {
            bool in_ = false;
            for (float u = -0.5f; u <= 0.51f; u += 0.1f) in_ |= way.Off(p + out_ * back + along * (u * lot.wide), out _, out _) < way.half - 0.02f;
            if (!in_) break;
            back += 0.08f;
        }
        var at = p + out_ * (back + lot.deep * 0.5f);
        return new BoneHouse(part, lot.name, lot.form == "hut" ? K : H, lot.form, at.x, at.y, Mathf.Repeat(FishingQuarter.Bearing(-out_), 360f), lot.wide, lot.deep, lot.high, lot.standing, lot.trade);
    }

    static bool Clear(BoneHouse h, BoneWay own, List<BoneHouse> laid)
    {
        foreach (var o in laid)
            if (Meet(h, o, Party)) return false;
        var across = new Vector2(-h.Front.y, h.Front.x);
        for (float a = -0.5f; a <= 0.51f; a += 0.125f)
            for (float b = -0.5f; b <= 0.51f; b += 0.125f)
            {
                var p = h.at + across * (a * h.wide) + h.Front * (b * h.deep);
                foreach (var w in BoneLandingWays.All)
                    if (w != own && w.Off(p, out _, out _) < w.half + 0.3f) return false;
                foreach (var l in BoneLandingWays.Levels)
                    if (l.Outside(p) < (l.name == BoneLandingWays.Quay.name ? 0f : 0.4f)) return false;
            }
        return true;
    }

    public static bool Meet(BoneHouse a, BoneHouse b, float apart)
    {
        var d = b.at - a.at;
        foreach (var axis in new[] { a.Front, new Vector2(-a.Front.y, a.Front.x), b.Front, new Vector2(-b.Front.y, b.Front.x) })
        {
            float Reach(BoneHouse h) => Mathf.Abs(Vector2.Dot(h.Front, axis)) * h.deep * 0.5f + Mathf.Abs(Vector2.Dot(new Vector2(-h.Front.y, h.Front.x), axis)) * h.wide * 0.5f;
            if (Mathf.Abs(Vector2.Dot(d, axis)) > Reach(a) + Reach(b) + apart) return false;
        }
        return true;
    }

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
        if (h.kit == BoneLandingKit.Skull) return BoneLandingWays.SkullFloorAt;
        if (h.kit == BoneLandingKit.RibHall) return BoneLandingWays.HallFloor.height + 0.02f;
        var under = Over(h, 0.6f).Select(p => Ground.Height(p.x, p.y)).ToList();
        var before = h.Door + h.Front * 1.2f;
        return Mathf.Clamp(Ground.Height(before.x, before.y) + Lift, Mathf.Max(Ground.Water + 1.3f, under.Max() - CutMost), Mathf.Max(Ground.Water + 1.5f, under.Min() + FillMost));
    }

    public static SettlementBuilding Building(BoneHouse h) => new(h.at, h.Front, h.wide, h.deep, FloorOf(h), h.high, 0f, "bone.baleen", CityLooks.BoneTurf, false, false, h.Seed,
        new SettlementHousehold(h.form, h.name, h.lived, CottageTrade.Fisher, h.standing), VillageWalling.Plank, h.kit);

    public static EarthPad Yard(BoneHouse h)
    {
        bool hall = h.kit == BoneLandingKit.RibHall;
        float ahead = YardFront;
        for (float s = 0f; s < YardFront; s += 0.05f)
            foreach (var w in BoneLandingWays.All)
                foreach (float x in new[] { -0.5f, 0f, 0.5f })
                    if (w.Off(h.Door + h.Front * s + new Vector2(-h.Front.y, h.Front.x) * (x * h.wide), out _, out _) < w.half + 0.35f) ahead = Mathf.Min(ahead, Mathf.Max(0.1f, s - 0.05f));
        float front = hall ? 0.2f : h.Homely ? Mathf.Min(ahead, -0.4f) : ahead, side = hall ? 0.2f : YardSide, back = hall ? 0.2f : YardBack;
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
            if (h.kit is BoneLandingKit.Skull or BoneLandingKit.RibHall) continue;
            plan.pads.Add(Yard(h));
            plan.ways.Add((DoorPath(h).line, 0.45f));
        }
        foreach (var g in Gardens)
        {
            float turn = g.turn * Mathf.Deg2Rad;
            plan.pads.Add(new EarthPad(new Vector2(g.x, g.z), g.wide, g.deep, g.turn, GroundWorks.Balanced(Ground.Height, new Vector2(g.x, g.z), new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)), g.wide, g.deep), 0.9f));
        }
        foreach (var w in BoneLandingWays.All) plan.ways.Add((w.line, w.half));
        plan.pieces.AddRange(BoneTownWorks.Of(new GroundWorks((x, z) => Ground.Height(x, z), (x, z) => GroundWorks.EarthStands, plan.Worked())));
        return plan;
    }
}
