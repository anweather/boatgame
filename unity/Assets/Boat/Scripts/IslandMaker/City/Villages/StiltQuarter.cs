using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stilt city's landing quarter laid fresh on its own ground (docs/design/studies/city-from-ground/quarters/stilt/plan.md): the heron quay on the dredged harbour, the long walk in between two stores, the kettle ring and the lamp ring of boardwalk 37 m apart round it, the water market low in its pool between them with the honey, bark, crab and fish shops about it, the needle lane between house backs, the net lane, the raft lane of the poor downwind, and the tide walk out to the tide temple alone in its own pool; every way at its own level over the mud, its width by its rank, and every building beside the way its door opens on. Laid twice, by two keys, at high and at low water: the boardwalks and the houses are the same, and what floats (canoes, rafts) lies on the water or on the mud. Every choice is written here or a fixed hash of the place, never a seed.
public enum StiltWayKind { Quay, Walk, Ring, Lane, Low, Jetty }

public sealed class StiltWay
{
    public readonly string name;
    public readonly StiltWayKind kind;
    public readonly float half;
    public readonly Vector2[] line;
    public readonly float[] level;
    readonly float[] walked;

    public StiltWay(string name, StiltWayKind kind, float half, params (float x, float z, float level)[] points)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        line = points.Select(p => new Vector2(p.x, p.z)).ToArray();
        level = points.Select(p => p.level).ToArray();
        walked = new float[line.Length];
        for (int i = 1; i < line.Length; i++) walked[i] = walked[i - 1] + Vector2.Distance(line[i - 1], line[i]);
    }

    public float Length => walked[^1];

    public (Vector2 at, Vector2 along, float level) At(float s)
    {
        s = Mathf.Clamp(s, 0f, Length);
        int i = 1;
        while (i < line.Length - 1 && walked[i] < s) i++;
        float t = (s - walked[i - 1]) / Mathf.Max(1e-4f, walked[i] - walked[i - 1]);
        return (Vector2.Lerp(line[i - 1], line[i], t), (line[i] - line[i - 1]).normalized, Mathf.Lerp(level[i - 1], level[i], t));
    }

    public float Nearest(Vector2 p, out float s)
    {
        float best = float.MaxValue;
        s = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            var ab = line[i] - line[i - 1];
            float t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(1e-5f, ab.sqrMagnitude)), d = Vector2.Distance(p, line[i - 1] + ab * t);
            if (d >= best) continue;
            best = d;
            s = walked[i - 1] + t * ab.magnitude;
        }
        return best;
    }
}

public sealed class StiltQuarterPlan
{
    public readonly ISettlementGround ground;
    public readonly List<StiltWay> ways = new();
    public readonly List<(SettlementBuilding building, string way, int people)> buildings = new();
    public readonly List<StiltPlace> places = new();

    public StiltQuarterPlan(ISettlementGround ground) => this.ground = ground;

    public float Water => ground.Water;

    public float Mud(float x, float z) => ground.Height(x, z);

    public StiltWay Way(string name) => ways.Find(w => w.name == name) ?? throw new KeyNotFoundException($"the stilt quarter has no way {name}");

    public IEnumerable<(string name, Vector3 top)> Landmarks =>
        buildings.Where(b => StiltQuarter.Tallest.Contains(b.building.household.name)).Select(b => (b.building.household.name, new Vector3(b.building.at.x, b.building.floor + b.building.eaves + b.building.rise - 0.4f, b.building.at.y)));

    public int People => buildings.Sum(b => b.people);

    public float Afloat(Vector2 p, float draught, float over = 0.02f) => Mathf.Max(Water - draught, Mud(p.x, p.y) + over);
}

public static class StiltQuarter
{
    public const string Key = "stilt-quarter", LowKey = "stilt-quarter-low";
    public const float QuayLevel = 1.6f, WalkLevel = 1.75f, MarketLevel = 0.9f, RaftLevel = 0.55f, TempleLift = 1.6f, RaftOff = 0.75f, Inner = 35f, Outer = 72f;
    public const string Quay = "Heron Quay", LongWalk = "the Long Walk", Kettle = "Kettle Ring", LampRing = "Lamp Ring", Needle = "Needle Lane", HoneyLane = "Honey Lane", CrabLane = "Crab Lane", NetLane = "Net Lane", RaftLane = "Raft Lane", TideWalk = "the Tide Walk", MarketDeck = "the market deck", MarketSteps = "the market steps", Jetty = "the fish landing", Stage = "the canoe stage";

    public static readonly string[] Tallest = { "the tide temple", "the west store", "the east store", "the honey seller's" };

    public const string Hub = "hub", TemplePool = "temple pool";

    public static Vector2 At(Vector2 hub, float degrees, float out_) => hub + new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad)) * out_;

    static (float, float, float)[] Arc(Vector2 hub, float from, float to, float out_, float level)
    {
        int n = Mathf.CeilToInt(Mathf.Abs(to - from) * Mathf.Deg2Rad * out_ / 2.2f);
        return Enumerable.Range(0, n + 1).Select(i =>
        {
            float a = Mathf.Lerp(from, to, (float)i / n);
            var p = At(hub, a, out_ + Mathf.Sin(a * 0.11f + out_) * 0.9f * Mathf.Clamp01(4f * Mathf.Min(i, n - i) / n));
            return (p.x, p.y, level);
        }).ToArray();
    }

    static (float, float, float) On(Vector2 p, float level) => (p.x, p.y, level);

    public static StiltQuarterPlan Make(ISettlementGround ground)
    {
        var p = new StiltQuarterPlan(ground);
        Vector2 hub = ground.Marks.PointOf(Hub), pool = ground.Marks.PointOf(TemplePool);
        float q = QuayLevel, w = WalkLevel, m = MarketLevel, low = RaftLevel;
        p.ways.Add(new StiltWay(Quay, StiltWayKind.Quay, 4.2f, (201f, 153.4f, q), (212f, 151.2f, q), (226f, 149.8f, q), (242f, 149.4f, q), (258f, 150f, q), (270f, 151.4f, q), (279f, 153.6f, q)));
        p.ways.Add(new StiltWay(LongWalk, StiltWayKind.Walk, 3f, (238.6f, 152f, q), (238.2f, 160f, q), (237f, 172f, q), (235.6f, 184.5f, q)));
        p.ways.Add(new StiltWay(Kettle, StiltWayKind.Ring, 1.7f, Arc(hub, -78f, 78f, Inner, q)));
        p.ways.Add(new StiltWay(LampRing, StiltWayKind.Ring, 2f, Arc(hub, -65f, 59f, Outer, w)));
        p.ways.Add(new StiltWay(MarketSteps, StiltWayKind.Walk, 2.2f, (235.4f, 185.4f, q), (235.2f, 187.4f, q), (235f, 189.4f, m), (234.7f, 198.4f, m)));
        p.ways.Add(new StiltWay(MarketDeck, StiltWayKind.Walk, 2.2f, (234.6f, 198f, m), (233.6f, 207.6f, m), (232f, 214.6f, m), (231.2f, 218.4f, w), (230.8f, 221f, w)));
        p.ways.Add(new StiltWay(TideWalk, StiltWayKind.Walk, 2.3f, (224f, 220.4f, w), (219.6f, 230f, w), (213f, 240.4f, w), (207.6f, 251.9f, w)));
        p.ways.Add(new StiltWay(HoneyLane, StiltWayKind.Lane, 1.35f, On(At(hub, -39f, Inner), q), (216.2f, 190f, q), (213.6f, 203f, w), On(At(hub, -23f, Outer), w)));
        p.ways.Add(new StiltWay(CrabLane, StiltWayKind.Lane, 1.35f, On(At(hub, 31f, Inner), q), (257.4f, 192f, q), (256.6f, 206f, w), On(At(hub, 12f, Outer), w)));
        p.ways.Add(new StiltWay(Needle, StiltWayKind.Lane, 0.8f, On(At(hub, -59f, Inner), q), (203f, 174f, q), (195f, 176.4f, q), (186.5f, 180.6f, w), On(At(hub, -62f, Outer), w)));
        p.ways.Add(new StiltWay(NetLane, StiltWayKind.Lane, 1.1f, On(At(hub, 62f, Inner), q), (280f, 172f, q), (287.5f, 182f, w), On(At(hub, 51f, Outer), w)));
        p.ways.Add(new StiltWay(RaftLane, StiltWayKind.Low, 0.75f, On(At(hub, 58.6f, Outer), w), (304f, 191.4f, w), (306.2f, 193.8f, low), (311.5f, 201.5f, low), (315.4f, 212f, low), (315f, 223f, low), (311f, 231f, low)));
        p.ways.Add(new StiltWay(Jetty, StiltWayKind.Jetty, 1.5f, (264.6f, 148f, q), (266f, 139f, q), (267.4f, 131f, q)));
        p.ways.Add(new StiltWay(Stage, StiltWayKind.Jetty, 1.3f, (222f, 147f, q), (221.4f, 143.4f, q), (221f, 138.4f, 0.55f), (220.4f, 133f, 0.55f)));

        void Put(StiltWay way, Vector2 near, int side, string kit, string use, string name, float wide, float deep, float eaves, float rise, string wall, Standing standing, int people, bool sideOn = false, bool mirrored = false, float back = 0.06f)
        {
            way.Nearest(near, out float s);
            var (at, along, level) = way.At(s);
            var n = new Vector2(-along.y, along.x) * side;
            var centre = at + n * (way.half + back + deep * 0.5f);
            bool tall = kit == StiltQuarterKit.House && eaves > 2.5f;
            float floor = kit switch
            {
                StiltQuarterKit.Raft => p.Afloat(centre, -0.36f, 0.46f),
                StiltQuarterKit.Store => level + StiltQuarterKit.TallStep,
                StiltQuarterKit.Shop => level + 0.02f,
                _ => level + (tall ? StiltQuarterKit.TallStep : StiltQuarterKit.LowStep),
            };
            int seed = 7001 + Mathf.RoundToInt(centre.x * 13f) * 31 + Mathf.RoundToInt(centre.y * 7f);
            var household = new SettlementHousehold(use, name, people > 0, use == "farmer" ? CottageTrade.Farmer : use == "pole cutter" ? CottageTrade.Woodman : CottageTrade.Fisher, standing);
            p.buildings.Add((new SettlementBuilding(centre, -n, wide, deep, floor, eaves, rise, wall, StiltParts.Nipa, false, false, seed, household, VillageWalling.Limewash, kit, mirrored, sideOn), way.name, people));
        }
        void House(string way, Vector2 near, int side, string use, string name, float wide, float deep, bool tall, bool sideOn, Standing standing, int people, bool mirrored = false)
        {
            string wall = standing switch { Standing.High => CityLooks.Limewash, Standing.Low => StiltParts.Mud, _ => CityLooks.OldLimewash };
            float rise = sideOn ? 2.9f + 0.25f * (wide - 6f) : wide * 0.66f + (tall ? 0.35f : 0f);
            Put(p.Way(way), near, side, StiltQuarterKit.House, use, name, wide, deep, tall ? 2.6f : 2.4f, rise, wall, standing, people, sideOn, mirrored);
        }
        Vector2 R(float a, float out_ = Outer) => At(hub, a, out_);
        var quay = p.Way(Quay);
        Put(quay, new(227.6f, 153f), 1, StiltQuarterKit.Store, "store", "the west store", 10f, 15.5f, 5.05f, 6.3f, CityLooks.OldLimewash, Standing.High, 0);
        Put(quay, new(249.2f, 153f), 1, StiltQuarterKit.Store, "store", "the east store", 8.6f, 12.5f, 4.85f, 5.2f, CityLooks.OldLimewash, Standing.High, 0, false, true);
        Put(quay, new(215f, 153f), 1, StiltQuarterKit.House, StiltQuarterKit.Inn, "the inn", 10.4f, 9.4f, 2.7f, 3.7f, CityLooks.Limewash, Standing.High, 5, true);
        Put(quay, new(262.4f, 153f), 1, StiltQuarterKit.Shop, StiltQuarterKit.Fishmonger, "the fishmonger's", 7.4f, 6.4f, 2.9f, 1f, CityLooks.OldLimewash, Standing.Middle, 4);
        Put(p.Way(HoneyLane), new(215.8f, 192f), 1, StiltQuarterKit.Shop, StiltQuarterKit.Honey, "the honey seller's", 5.2f, 6.4f, 3f, 5.4f, CityLooks.Limewash, Standing.High, 4);
        Put(p.Way(HoneyLane), new(213.4f, 204f), 1, StiltQuarterKit.Shop, StiltQuarterKit.Tanner, "the tanner's", 5.6f, 7.6f, 2.75f, 3.3f, StiltParts.Mud, Standing.Middle, 5);
        Put(p.Way(CrabLane), new(257.4f, 192.6f), -1, StiltQuarterKit.Shop, StiltQuarterKit.Crab, "the crab seller's", 7.2f, 5.4f, 2.35f, 2.1f, StiltParts.Mat, Standing.Middle, 4);

        House(LampRing, R(-57f), 1, "stilt driver", "the stilt driver's", 5.2f, 8.2f, false, false, Standing.Middle, 5);
        House(LampRing, R(-51.4f), 1, "net maker", "the net maker's", 6.8f, 7.4f, false, true, Standing.Middle, 6);
        House(LampRing, R(-43f), 1, "mark keeper", "the old mark keeper's", 5.6f, 8.8f, true, false, Standing.High, 4, true);
        House(LampRing, R(-37.2f), 1, "candle maker", "the candle maker's", 5f, 7.4f, false, false, Standing.High, 5);
        House(LampRing, R(-29.6f), 1, "canoe builder", "the canoe builder's", 7.4f, 8f, false, true, Standing.High, 7);
        House(LampRing, R(1.5f), 1, "ferry keeper", "the ferry keeper's", 5.8f, 8.8f, true, false, Standing.Middle, 6);
        House(LampRing, R(7f), 1, "pot hauler", "the pot hauler's", 4.8f, 7.4f, false, false, Standing.Middle, 5, true);
        House(LampRing, R(16f), 1, "hive climber", "the hive climber's", 7f, 7.6f, false, true, Standing.Middle, 6);
        House(LampRing, R(22.4f), 1, "weaver", "the weaver's", 5.2f, 8.6f, true, false, Standing.Middle, 5);
        House(LampRing, R(31.5f), 1, "pole cutter", "the pole cutter's", 5.4f, 7.6f, false, false, Standing.Middle, 5, true);
        House(LampRing, R(37.4f), 1, "smoker", "the crab smoker's", 6.6f, 7.2f, false, true, Standing.Low, 6);
        House(LampRing, R(45.2f), 1, "lamp keeper", "the lamp keeper's", 5f, 8.2f, true, false, Standing.Middle, 4);
        House(LampRing, R(42.6f), -1, "ropemaker", "the ropemaker's", 5.2f, 7.2f, false, false, Standing.Low, 6, true);
        House(LampRing, R(-41f), -1, "dyer", "the dyer's", 6.8f, 6.8f, false, true, Standing.Middle, 5, true);
        House(LampRing, R(-50f), -1, "basket maker", "the basket maker's", 4.9f, 7f, false, false, Standing.Middle, 4);
        House(LampRing, R(24f), -1, "shell burner", "the shell burner's", 5f, 7.4f, true, false, Standing.Middle, 5);
        House(LampRing, R(33f), -1, "paddle carver", "the paddle carver's", 7f, 6.8f, false, true, Standing.Middle, 6);
        House(Kettle, R(-49f, Inner), 1, "harbour keeper", "the harbour keeper's", 5.6f, 7.8f, true, false, Standing.High, 4);
        House(Kettle, R(46f, Inner), 1, "midwife", "the midwife's", 5.2f, 7.6f, false, false, Standing.Middle, 4, true);

        var lane = p.Way(Needle);
        void Lane(StiltWay way, float s, int side, string use, string name, float wide, float deep, bool tall, bool sideOn, Standing standing, int people, bool mirrored = false) => House(way.name, way.At(s).at, side, use, name, wide, deep, tall, sideOn, standing, people, mirrored);
        Lane(lane, 12.8f, -1, "fisher", "the eldest sister's", 5f, 7f, false, false, Standing.Middle, 6);
        Lane(lane, 21f, -1, "fisher", "the second sister's", 5.2f, 7.4f, true, false, Standing.Middle, 7, true);
        Lane(lane, 5.2f, 1, "canoe mender", "the canoe mender's", 4.8f, 6.4f, false, false, Standing.Middle, 5);
        Lane(lane, 14.9f, 1, "fisher", "the youngest sister's", 6.8f, 6.6f, false, true, Standing.Middle, 5);
        Lane(lane, 21.9f, 1, "widow", "the widow's", 4.6f, 7.2f, true, false, Standing.Low, 3);
        Lane(lane, 29f, 1, "bark cutter", "the bark cutter's", 5.4f, 6.8f, false, false, Standing.Middle, 6, true);
        Lane(p.Way(NetLane), 14f, -1, "netter", "the netter's", 5f, 7f, false, false, Standing.Middle, 6);
        var raft = p.Way(RaftLane);
        void Hut(float s, int side, string name, int people, bool mirrored, float wide = 3.9f, float deep = 5f, float rise = 2.05f) => Put(raft, raft.At(s).at, side, StiltQuarterKit.Raft, "shell picker", name, wide, deep, 1.62f, rise, StiltParts.Mat, Standing.Low, people, false, mirrored, RaftOff);
        Hut(14.2f, 1, "the first raft", 5, false, 4.1f, 5.4f, 2.2f);
        Hut(12.6f, -1, "the crab picker's raft", 4, true);
        Hut(20.6f, 1, "the old man's raft", 2, true, 3.4f, 4.3f, 1.8f);
        Hut(22.4f, -1, "the wide raft", 6, false, 4.8f, 5.2f, 2.3f);
        Hut(28f, 1, "the twins' raft", 4, false);
        Hut(33f, -1, "the last raft", 5, true, 4.3f, 4.8f, 2.4f);

        var market = new Vector2(234.4f, 202.8f);
        p.buildings.Add((new SettlementBuilding(market, new Vector2(0.05f, -1f), 24f, 9.2f, MarketLevel, 2.6f, 1.6f, Mat0, StiltParts.Nipa, false, false, 7321, new SettlementHousehold("market", "the water market", false, CottageTrade.Fisher, Standing.Middle), VillageWalling.Limewash, StiltQuarterKit.WaterMarket), MarketSteps, 0));
        var front = (new Vector2(207.6f, 251.9f) - pool).normalized;
        p.buildings.Add((new SettlementBuilding(pool, front, StiltQuarterKit.TempleDeep, StiltQuarterKit.TempleDeep, w + TempleLift, 3.05f, 15.6f, StiltParts.Shell, StiltParts.Nipa, false, false, 7411, new SettlementHousehold("temple", "the tide temple", false, CottageTrade.Fisher, Standing.High), VillageWalling.Limewash, StiltQuarterKit.Temple), TideWalk, 0));
        p.places.Add(new StiltPlace(Quay, StiltPlaceKind.Landing, Quay, new(238.6f, 149.6f), new(39f, 4.2f)));
        p.places.Add(new StiltPlace(Jetty, StiltPlaceKind.Work, Jetty, new(267f, 133f), new(3f, 3.4f)));
        p.places.Add(new StiltPlace("the water market", StiltPlaceKind.Market, MarketSteps, market, new(12f, 4.6f), 3f));
        p.places.Add(new StiltPlace("the tide temple", StiltPlaceKind.Temple, TideWalk, pool, new(10.5f, 10.5f)));
        p.places.Add(new StiltPlace("the inn", StiltPlaceKind.Inn, Quay, new(215.7f, 155f)));
        p.places.Add(new StiltPlace("the west store", StiltPlaceKind.Work, Quay, new(227.8f, 154f)));
        p.places.Add(new StiltPlace("the east store", StiltPlaceKind.Work, Quay, new(248.9f, 154f)));
        foreach (var (b, way, people) in p.buildings.Where(b => b.building.kit == StiltQuarterKit.Shop).ToList()) p.places.Add(new StiltPlace(b.household.name, StiltPlaceKind.Shop, way, b.at + b.front * (b.deep * 0.5f)));
        p.places.Add(new StiltPlace("the ferry post", StiltPlaceKind.Work, LampRing, R(-65f)));
        p.places.Add(new StiltPlace("the picking flats", StiltPlaceKind.Work, RaftLane, new(311f, 231f)));
        return p;
    }

    const string Mat0 = StiltParts.Mat;

    public static SettlementPlan Settlement(ISettlementGround ground, string key) => Settlement(Make(ground), key);

    public static SettlementPlan Settlement(StiltQuarterPlan plan, string key)
    {
        var v = new SettlementPlan(key);
        foreach (var b in plan.buildings) v.buildings.Add(b.building);
        foreach (var w in plan.ways)
        {
            v.ways.Add((w.line, w.half));
            v.decks.Add((w.line, w.half, w.level));
        }
        v.pieces.AddRange(StiltQuarterWorks.Of(plan));
        return v;
    }

    public static List<string> Clashes(StiltQuarterPlan plan)
    {
        var found = new List<string>();
        static Vector2[] Corners(SettlementBuilding b, float grow)
        {
            Vector2 a = b.Across * (b.wide * 0.5f + grow), f = b.front * (b.deep * 0.5f + grow);
            return new[] { b.at - a - f, b.at + a - f, b.at + a + f, b.at - a + f };
        }
        static bool Apart(Vector2[] a, Vector2[] b)
        {
            foreach (var s in new[] { a, b })
                for (int i = 0; i < 4; i++)
                {
                    var e = s[(i + 1) % 4] - s[i];
                    var n = new Vector2(-e.y, e.x);
                    if (a.Max(p => Vector2.Dot(p, n)) <= b.Min(p => Vector2.Dot(p, n)) || b.Max(p => Vector2.Dot(p, n)) <= a.Min(p => Vector2.Dot(p, n))) return true;
                }
            return false;
        }
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            var (b, way, _) = plan.buildings[i];
            var plot = Corners(b, 0f);
            for (int j = i + 1; j < plan.buildings.Count; j++)
                if (!Apart(Corners(b, 0.35f), Corners(plan.buildings[j].building, 0f))) found.Add($"{b.household.name} and {plan.buildings[j].building.household.name}");
            foreach (var w in plan.ways)
            {
                if (b.kit is StiltQuarterKit.WaterMarket or StiltQuarterKit.Temple) continue;
                float into = 0f;
                for (float u = 0f; u <= 1f; u += 0.05f)
                    for (float t = 0f; t <= 1f; t += 0.05f)
                    {
                        var p = Vector2.Lerp(Vector2.Lerp(plot[0], plot[1], u), Vector2.Lerp(plot[3], plot[2], u), t);
                        into = Mathf.Max(into, w.half - w.Nearest(p, out _));
                    }
                if (into > 0.12f) found.Add($"{b.household.name} stands {into:0.00} m into {w.name}");
            }
        }
        return found;
    }
}
