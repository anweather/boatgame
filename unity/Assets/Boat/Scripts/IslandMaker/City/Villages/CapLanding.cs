using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing's plan (docs/design/studies/city-from-ground/quarters/cap/plan.md): the landing quarter of the town in the caps on its own hand-shaped ground: the quay and its square, Stem Street climbing from it under the gate caps to the market and on to the Ring round the queen cap, a lane round each stem with its houses, the Crawl down through the root huts, the bridges from cap to cap and the stairs up to them. Nothing is levelled (the guide); no seed: every choice is written here or is a fixed hash of a place.
public enum CapWay { Quay, Street, Ring, Lane, Stem, Crawl, Door }

public sealed class CapTree
{
    public readonly string name;
    public readonly Vector2 at;
    public readonly float round, high, reach, dome, landing;
    public readonly Vector2 lean;
    public readonly bool stair, lane;

    public CapTree(string name, float x, float z, float round, float high, float reach, float dome, float landing, float leanX, float leanZ, bool stair, bool lane)
    {
        this.name = name;
        at = new Vector2(x, z);
        this.round = round;
        this.high = high;
        this.reach = reach;
        this.dome = dome;
        this.landing = landing;
        lean = new Vector2(leanX, leanZ);
        this.stair = stair;
        this.lane = lane;
    }

    public float LaneOff => round + CapLanding.LaneRound;

    public int Number => Mathf.RoundToInt(at.x * 7f + at.y * 13f);
}

public sealed class CapStreet
{
    public readonly string name;
    public readonly CapWay kind;
    public readonly float half;
    public readonly Vector2[] line;

    public CapStreet(string name, CapWay kind, float half, params Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        this.line = line;
    }
}

public sealed class CapSpan
{
    public readonly string from, to;
    public readonly Vector3 a, b;

    public CapSpan(string from, string to, Vector3 a, Vector3 b)
    {
        this.from = from;
        this.to = to;
        this.a = a;
        this.b = b;
    }
}

public enum CapUse { Water, Washing, Green, Work, Garden, Watch, Gate, Seats }

public sealed class CapPlace
{
    public readonly CapUse use;
    public readonly string name;
    public readonly Vector2 at;
    public readonly float reach, turn;
    public readonly int figure;

    public CapPlace(CapUse use, string name, float x, float z, float reach = 1f, float turn = 0f, int figure = 0)
    {
        this.use = use;
        this.name = name;
        at = new Vector2(x, z);
        this.reach = reach;
        this.turn = turn;
        this.figure = figure;
    }
}

public sealed class CapQuarter
{
    public readonly string name;
    public readonly Vector2[] middles;

    public CapQuarter(string name, params Vector2[] middles)
    {
        this.name = name;
        this.middles = middles;
    }
}

public sealed class CapLandingPlan
{
    public readonly List<CapTree> caps = new(), wild = new();
    public readonly List<CapStreet> ways = new();
    public readonly List<CapSpan> spans = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<(Vector2 at, float turn)> stalls = new();
    public readonly List<(Vector2 at, float turn, bool turnedOver, bool long_)> boats = new();
    public readonly List<CapPlace> places = new();
    public readonly List<CapQuarter> quarters = new();
    public readonly List<(Vector2 at, float reach)> kept = new();

    public float OffPlaces(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var o in places) best = Mathf.Min(best, Vector2.Distance(o.at, p) - o.reach);
        foreach (var (at, reach) in kept) best = Mathf.Min(best, Vector2.Distance(at, p) - reach);
        return best;
    }

    public CapPlace The(string name) => places.Find(o => o.name == name);

    public IEnumerable<CapPlace> All(CapUse use) => places.Where(o => o.use == use);

    public string QuarterOf(Vector2 p) => quarters.OrderBy(q => q.middles.Min(m => Vector2.Distance(m, p))).First().name;

    public CapTree Cap(string name) => caps.Find(c => c.name == name);

    public float Off(Vector2 p, Func<CapStreet, bool> of = null)
    {
        float best = float.MaxValue;
        foreach (var w in ways)
            if (of == null || of(w)) best = Mathf.Min(best, SettlementSums.Nearest(w.line, p, out _) - w.half);
        return best;
    }

    public float OffWalls(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var b in buildings) best = Mathf.Min(best, CapLanding.OffPlot(b, p));
        return best;
    }
}

public static class CapLanding
{
    public const string Key = "cap-landing", Queen = "the queen cap", QuayName = "the quay", StreetName = "Stem Street", RingName = "the Ring", CrawlName = "the Crawl", MarketName = "the market", HillPathName = "the hill path", LandingJetty = "the eel landing jetty";
    public const float LaneRound = 4.4f, LaneHalf = 1.1f, DeckHigh = 1.45f, RingReach = 35f, MarketReach = 10.5f;
    public static readonly Vector2 QueenAt = CapLandingGround.Knoll, MarketAt = new(294f, 191f), Square = new(300f, 136f), QuayHead = new(300f, 97f), Family = new(262f, 268f), SlipHead = new(228f, 127f), DyeYard = new(238.6f, 146f);

    static readonly Lazy<CapLandingPlan> plan = new(Make);

    public static CapLandingPlan Plan => plan.Value;

    static Vector2 V(float x, float z) => new(x, z);

    static float H(Vector2 p) => CapLandingGround.HeightAt(p.x, p.y);

    public static float HeightAt(float x, float z) => H(new Vector2(x, z));

    static float U(int k, int salt) => CapGrowth.U(k, 3, salt);

    static Vector2 Way(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static Vector2[] Loop(Vector2 at, float reach, int parts = 28)
    {
        var line = new Vector2[parts + 1];
        for (int i = 0; i <= parts; i++) line[i] = at + Way(360f * i / parts) * (reach * (1f + 0.03f * CapGrowth.Wave(2f * Mathf.PI * i / parts, (int)at.x, 2, 4)));
        return line;
    }

    static readonly CapTree[] Caps =
    {
        new("the west gate cap", 280f, 160f, 1.9f, 18f, 21f, 8.5f, 10f, 2.6f, -1.2f, false, true),
        new("the east gate cap", 324f, 153f, 1.8f, 21.5f, 19f, 8f, 10f, -2.4f, -0.8f, false, true),
        new("the market cap", 263f, 198f, 2.6f, 25f, 26f, 11f, 11f, 1.8f, 1f, true, true),
        new("the dyers' cap", 327f, 196f, 2.3f, 20f, 22f, 8f, 10.5f, -1.6f, 1.6f, false, true),
        new("the long cap", 290f, 236f, 2.4f, 27f, 22f, 10f, 11f, -1.4f, -2f, false, true),
        new("the upper cap", 358f, 234f, 2.4f, 25f, 22f, 10f, 11f, 2f, -1f, true, true),
        new("the family cap", 256f, 274f, 2.4f, 21f, 19f, 9.5f, 9f, -2f, -1.6f, false, true),
        new("the lookout cap", 372f, 286f, 2.2f, 22f, 18f, 8f, 10f, 1.5f, 1.8f, false, true),
        new("the low cap", 228f, 176f, 1.8f, 12.5f, 18f, 7f, 0f, -1.5f, -1f, false, false),
        new("the root cap", 201f, 215f, 1.9f, 13f, 17f, 7f, 0f, 1.6f, 1.2f, false, false),
        new("the lantern cap", 362f, 176f, 1.7f, 15.5f, 14.5f, 6.5f, 0f, 1.8f, -1.4f, false, true),
        new("the back cap", 268f, 338f, 2.3f, 21f, 19f, 8.5f, 0f, -1f, 1.6f, false, true),
        new("the slip cap", 216f, 152f, 2.2f, 19f, 19f, 8.5f, 0f, 1.6f, -2f, false, true),
        new("the hill cap", 366f, 342f, 2.2f, 19f, 17f, 7.5f, 0f, 1.4f, 1.4f, false, false),
        new("the far cap", 318f, 372f, 2.3f, 20f, 18f, 8f, 0f, 0.8f, 2f, false, false),
    };

    static readonly (string cap, float angle, float off, float faces, float wide, float eaves, bool balcony, bool flue, bool paler, string name, CottageTrade trade, Standing standing)[] Houses =
    {
        ("the west gate cap", 30f, 11.4f, 0f, 6.4f, 4.4f, true, false, false, "the harbour keeper's house", CottageTrade.Labourer, Standing.High),
        ("the west gate cap", 112f, 11f, -999f, 7.6f, 2.7f, false, true, false, "the rope mender's house", CottageTrade.Woodman, Standing.Middle),
        ("the west gate cap", 196f, 11f, -999f, 6.2f, 2.6f, false, false, false, "the eel catcher's house", CottageTrade.Fisher, Standing.Middle),
        ("the east gate cap", 170f, 11.6f, 180f, 7.8f, 2.8f, false, true, false, "the net maker's house", CottageTrade.Fisher, Standing.Middle),
        ("the east gate cap", 62f, 11f, -999f, 6.4f, 4.3f, false, false, false, "the pilot's house", CottageTrade.Fisher, Standing.High),
        ("the east gate cap", 318f, 11f, -999f, 6.2f, 2.6f, false, true, false, "the crab woman's house", CottageTrade.Fisher, Standing.Middle),
        ("the market cap", 24f, 12.6f, 0f, 6.6f, 4.5f, true, false, false, "the flour seller's house", CottageTrade.Miller, Standing.High),
        ("the market cap", 102f, 11.6f, -999f, 7.6f, 2.8f, false, true, false, "the miller's house", CottageTrade.Miller, Standing.Middle),
        ("the market cap", 186f, 11.6f, -999f, 6.4f, 4.3f, false, false, false, "the bridge walker's house", CottageTrade.Labourer, Standing.Middle),
        ("the market cap", 262f, 11.6f, -999f, 6.2f, 2.6f, false, true, false, "the sieve maker's house", CottageTrade.Woodman, Standing.Middle),
        ("the dyers' cap", 188f, 13f, 180f, 7.6f, 2.9f, false, true, false, "the dyer's house", CottageTrade.Labourer, Standing.High),
        ("the dyers' cap", 78f, 11.4f, -999f, 6.4f, 4.3f, true, false, false, "the cloth seller's house", CottageTrade.Labourer, Standing.Middle),
        ("the dyers' cap", 296f, 11.4f, -999f, 6.2f, 2.6f, false, true, false, "the old dyer's house", CottageTrade.Labourer, Standing.Middle),
        ("the long cap", 314f, 12.6f, 318f, 6.4f, 4.5f, true, false, false, "the ring keeper's house", CottageTrade.Forester, Standing.High),
        ("the long cap", 214f, 11.4f, -999f, 7.6f, 2.7f, false, true, false, "the snail herd's house", CottageTrade.Farmer, Standing.Middle),
        ("the long cap", 118f, 11.4f, -999f, 6.3f, 4.2f, false, false, false, "the moss scraper's house", CottageTrade.Labourer, Standing.Middle),
        ("the upper cap", 166f, 12.6f, 176f, 7.8f, 4.5f, true, true, false, "the store keeper's house", CottageTrade.Farmer, Standing.High),
        ("the upper cap", 60f, 11.6f, -999f, 6.6f, 4.4f, true, false, false, "the counter's house", CottageTrade.Forester, Standing.High),
        ("the upper cap", 318f, 11.6f, -999f, 6.4f, 2.8f, false, true, false, "the weaver's house", CottageTrade.Labourer, Standing.Middle),
        ("the family cap", 192f, 11.8f, -999f, 7.8f, 2.8f, false, true, false, "the gatherer's house", CottageTrade.Forester, Standing.Middle),
        ("the family cap", 268f, 11.6f, -999f, 6.4f, 4.4f, true, false, false, "the grandmother's house", CottageTrade.Forester, Standing.Middle),
        ("the family cap", 112f, 11.6f, -999f, 6.4f, 2.7f, false, true, false, "the young couple's house", CottageTrade.Labourer, Standing.Middle),
        ("the lookout cap", 20f, 11.4f, -999f, 7.6f, 4.4f, true, true, false, "the harbour master's house", CottageTrade.Fisher, Standing.High),
        ("the lookout cap", 104f, 11.4f, -999f, 6.2f, 2.7f, false, false, false, "the night listener's house", CottageTrade.Labourer, Standing.Middle),
        ("the lookout cap", 292f, 11.4f, -999f, 6.4f, 4.3f, false, true, false, "the lamp feeder's house", CottageTrade.Labourer, Standing.Middle),
        ("the slip cap", 34f, 11.6f, -999f, 6.4f, 2.7f, false, true, false, "the boat carver's house", CottageTrade.Woodman, Standing.Middle),
        ("the slip cap", 128f, 11.6f, -999f, 7.6f, 2.7f, false, true, false, "the hull scraper's house", CottageTrade.Woodman, Standing.Middle),
        ("the slip cap", 196f, 11.4f, -999f, 6.2f, 4.2f, false, false, false, "the rope walker's house", CottageTrade.Woodman, Standing.Middle),
        ("the slip cap", 244f, 11.6f, -999f, 6.6f, 2.6f, false, true, false, "the vat keeper's house", CottageTrade.Labourer, Standing.Middle),
        ("the back cap", 98f, 11.4f, -999f, 6.4f, 4.3f, true, false, false, "the stone keeper's house", CottageTrade.Forester, Standing.Middle),
        ("the back cap", 186f, 11.4f, -999f, 7.6f, 2.7f, false, true, false, "the spore sower's house", CottageTrade.Farmer, Standing.Middle),
        ("the back cap", 288f, 11.6f, -999f, 6.2f, 2.7f, false, true, false, "the puffball farmer's house", CottageTrade.Farmer, Standing.Middle),
        ("the lantern cap", 345f, 11.2f, -999f, 6.3f, 2.7f, false, true, false, "the lantern maker's house", CottageTrade.Labourer, Standing.Middle),
        ("the lantern cap", 62f, 11.2f, -999f, 6.2f, 4.2f, true, false, false, "the lantern trimmer's house", CottageTrade.Labourer, Standing.Middle),
    };

    static readonly (float x, float z, float faces, float wide, float eaves, bool balcony, bool flue, string name, CottageTrade trade, Standing standing)[] StreetHouses =
    {
        (311.6f, 139.6f, 183f, 7.6f, 2.7f, false, true, "the eel house", CottageTrade.Fisher, Standing.Middle),
        (284.2f, 175.6f, 4f, 6.4f, 4.4f, true, false, "the lantern seller's house", CottageTrade.Labourer, Standing.High),
        (331.6f, 219.4f, 150f, 6.4f, 4.3f, false, true, "the baker's house", CottageTrade.Miller, Standing.Middle),
        (313.6f, 243.6f, -6f, 6.3f, 2.8f, false, true, "the ink maker's house", CottageTrade.Labourer, Standing.Middle),
        (332.6f, 254.4f, 186f, 6.5f, 4.5f, true, false, "the queen's gatekeeper's house", CottageTrade.Forester, Standing.High),
        (353.4f, 140.4f, 137f, 6.4f, 2.7f, false, true, "the net dryer's house", CottageTrade.Fisher, Standing.Middle),
        (362.8f, 149.4f, 165f, 7.6f, 2.7f, false, true, "the trap maker's house", CottageTrade.Fisher, Standing.Middle),
        (346.4f, 133.4f, 118f, 6.2f, 4.2f, true, false, "the tide watcher's house", CottageTrade.Fisher, Standing.Middle),
    };

    static readonly (float along, float side, string name)[] Huts =
    {
        (6.9f, 1f, "the ferryman's hut"), (9f, -1f, "the digger's hut"), (11.3f, 1f, "the widow's hut"), (19.5f, 1f, "the rag picker's hut"), (20f, -1f, "the eel smoker's hut"),
        (25.4f, -1f, "the brothers' hut"), (27.2f, 1f, "the puffball picker's hut"), (34.4f, 1f, "the root cutter's hut"), (33f, -1f, "the ferry girl's hut"), (39.5f, 1f, "the old digger's hut"),
    };

    static readonly (string from, string to)[] Spans =
    {
        ("the west gate cap", "the east gate cap"), ("the west gate cap", "the market cap"), ("the east gate cap", "the dyers' cap"), ("the market cap", "the dyers' cap"), ("the market cap", "the long cap"),
        ("the dyers' cap", "the upper cap"), ("the long cap", "the family cap"), ("the family cap", Queen), ("the upper cap", "the lookout cap"), ("the lookout cap", Queen),
    };

    public static readonly Vector2[] CrawlLine = SettlementSums.Curve(new[] { V(246f, 186f), V(239f, 189.5f), V(231f, 189.5f), V(224f, 194f), V(219.5f, 201f), V(219f, 209f), V(214.5f, 215.5f), V(210f, 219f) }, 4);

    public static float OffPlot(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        if (b.kit == CapLandingKit.QueenHall) return d.magnitude - b.wide * 0.5f;
        const float inset = 0.35f, corner = 1.6f;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f + inset + corner, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f + inset + corner;
        return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z)) - corner;
    }

    public static Vector2 DoorOf(SettlementBuilding b) => b.at + b.front * (b.deep * 0.5f);

    static float FloorFor(Vector2 at, Vector2 front, float wide, float deep)
    {
        var across = new Vector2(-front.y, front.x);
        float high = float.MinValue;
        for (int i = -2; i <= 2; i++)
            for (int j = -2; j <= 2; j++)
                if (Mathf.Abs(i) + Mathf.Abs(j) < 4) high = Mathf.Max(high, H(at + across * (wide * 0.2f * i) + front * (deep * 0.2f * j)));
        return high + 0.1f;
    }

    static void Build(CapLandingPlan p, string kit, Vector2 at, Vector2 front, float wide, float deep, float eaves, float rise, bool balcony, bool flue, string roof, string name, string use, bool lived, CottageTrade trade, Standing standing)
    {
        int seed = Mathf.RoundToInt(at.x * 11f) * 31 + Mathf.RoundToInt(at.y * 11f);
        p.buildings.Add(new SettlementBuilding(at, front, wide, deep, FloorFor(at, front, wide, deep), eaves, rise, CapGrowth.Flesh, roof, balcony, flue, seed, new SettlementHousehold(use, name, lived, trade, standing), VillageWalling.Rubble, kit, CapGrowth.U(seed, 1, 8201) < 0.5f));
    }

    static Vector2 Nearest(Vector2[] line, Vector2 p)
    {
        var best = line[0];
        for (int i = 1; i < line.Length; i++)
        {
            var d = line[i] - line[i - 1];
            var q = line[i - 1] + d * Mathf.Clamp01(Vector2.Dot(p - line[i - 1], d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            if (Vector2.Distance(p, q) < Vector2.Distance(p, best)) best = q;
        }
        return best;
    }

    public static Vector2 At(Vector2[] line, float along, out Vector2 way)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            way = (line[i] - line[i - 1]).normalized;
            if (along <= l || i == line.Length - 1) return line[i - 1] + way * along;
            along -= l;
        }
        way = Vector2.up;
        return line[0];
    }

    public static float LengthOf(Vector2[] line)
    {
        float l = 0f;
        for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
        return l;
    }

    static CapLandingPlan Make()
    {
        var p = new CapLandingPlan();
        p.caps.AddRange(Caps);
        Ways(p);
        Lay(p);
        Doors(p);
        Bridges(p);
        Stalls(p);
        Boats(p);
        Places(p);
        Wild(p);
        return p;
    }

    static void Places(CapLandingPlan p)
    {
        void Put(CapUse use, string name, float x, float z, float reach, float turn = 0f, int figure = 0) => p.places.Add(new CapPlace(use, name, x, z, reach, turn, figure));
        const float well = 1.75f;
        Put(CapUse.Water, "the spring", 280.6f, 343.4f, 2f, 0f, 2);
        Put(CapUse.Water, "the family well", 266.4f, 257.6f, well, 0f, 1);
        Put(CapUse.Water, "the market well", 284.8f, 198.8f, well, 0f, 1);
        Put(CapUse.Water, "the high well", 357.4f, 252.6f, well);
        Put(CapUse.Water, "the gate well", 295.6f, 153.4f, well);
        Put(CapUse.Water, "the dyers' well", 319.6f, 183.4f, well);
        Put(CapUse.Water, "the shore well", 353.2f, 166.4f, well);
        Put(CapUse.Water, "the root well", 227.6f, 168.4f, well);
        Put(CapUse.Washing, "the washing stones", 249.7f, 174.6f, 1.2f);
        Put(CapUse.Green, "the family green", 279f, 262f, 8.6f, 0f, 0);
        Put(CapUse.Green, "the high green", 347.4f, 260.6f, 7.8f, 0f, 1);
        Put(CapUse.Green, "the shore green", 342.6f, 160.4f, 7.4f, 0f, 2);
        Put(CapUse.Green, "the root green", 209.8f, 177.4f, 8f, 0f, 3);
        Put(CapUse.Green, "the cloth green", 349.6f, 201.6f, 7f, 0f, 4);
        Put(CapUse.Garden, "the mill beds", 262.4f, 228.4f, 5.6f, 20f);
        Put(CapUse.Garden, "the wood beds", 246.4f, 305f, 6f, 70f);
        Put(CapUse.Garden, "the gate beds", 303.4f, 346f, 5.6f, 10f);
        Put(CapUse.Garden, "the high beds", 379f, 249f, 5.8f, 40f);
        Put(CapUse.Garden, "the slip beds", 241.4f, 162.6f, 5f, 0f);
        Put(CapUse.Work, "the boat slip", SlipHead.x, SlipHead.y - 11f, 8.5f);
        Put(CapUse.Work, "the eel landing", 252f, 107f, 2.4f);
        Put(CapUse.Watch, "the lookout", 324f, 153f, 2.6f);
        var gate = At(p.ways.Find(w => w.name == HillPathName).line, 38f, out var way);
        Put(CapUse.Gate, "the hill gate", gate.x, gate.y, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        p.kept.Add((gate, 3.4f));
        p.kept.Add((SlipHead, 8f));
        p.kept.Add((SlipHead - new Vector2(0f, 20f), 7f));
        p.kept.Add((SlipHead + new Vector2(-9.5f, -4f), 4.5f));
        p.kept.Add((DyeYard, 6.6f));
        p.quarters.Add(new CapQuarter("the landing", V(300f, 136f), V(285f, 142f), V(280f, 160f), V(284f, 168f), V(276f, 166f), V(324f, 153f), V(345f, 145f), V(362f, 150f)));
        p.quarters.Add(new CapQuarter("the market yards", V(294f, 191f), V(263f, 198f), V(327f, 196f), V(355f, 185f), V(368f, 180f), V(243f, 219f)));
        p.quarters.Add(new CapQuarter("the family yards", V(290f, 236f), V(256f, 274f), V(313f, 244f), V(268f, 338f)));
        p.quarters.Add(new CapQuarter("the high caps", V(358f, 234f), V(372f, 286f), V(332f, 254f), V(334f, 222f)));
        p.quarters.Add(new CapQuarter("the Low Roots", V(240f, 190f), V(224f, 195f), V(219f, 206f), V(216f, 152f), V(246f, 140f), V(245f, 126f)));
        p.quarters.Add(new CapQuarter("the queen's ground", QueenAt));
    }

    static void Ways(CapLandingPlan p)
    {
        p.ways.Add(new CapStreet(QuayName, CapWay.Quay, 2.6f, QuayHead, V(300f, 131f)));
        var street = SettlementSums.Curve(new[] { V(300f, 129f), V(301f, 140f), V(304f, 152f), V(300f, 166f), V(294f, 180f), V(294.5f, 197f), V(303f, 211f), V(316f, 224f), V(323f, 240f), V(320f, 256f), V(318f, 266f) }, 6);
        p.ways.Add(new CapStreet(StreetName, CapWay.Street, 3f, street));
        p.ways.Add(new CapStreet("the queen's path", CapWay.Street, 2f, V(318f, 266f), V(318f, 286.8f)));
        p.ways.Add(new CapStreet(RingName, CapWay.Ring, 2.3f, Loop(QueenAt, RingReach, 60)));
        foreach (var c in Caps)
            if (c.lane) p.ways.Add(new CapStreet(c.name + "'s lane", CapWay.Stem, c.name == "the market cap" ? 1.3f : LaneHalf, Loop(c.at, c.LaneOff)));
        void Join(string name, CapWay kind, float half, params Vector2[] line) => p.ways.Add(new CapStreet(name, kind, half, line));
        Vector2 On(string cap, float angle) => p.Cap(cap).at + Way(angle) * p.Cap(cap).LaneOff;
        Vector2 Street(Vector2 near) => Nearest(street, near);
        void Meet(string cap, float angle, float half = 1.3f)
        {
            var from = On(cap, angle);
            Join($"the way to {cap}", CapWay.Lane, half, from, Street(from + Way(angle) * 6f));
        }
        Meet("the west gate cap", -14f);
        Meet("the east gate cap", 206f);
        Meet("the market cap", -26f, 1.9f);
        Meet("the dyers' cap", 238f);
        Meet("the long cap", 356f);
        Meet("the upper cap", 212f);
        var ring = p.ways.Find(w => w.name == RingName).line;
        Join("the family lane", CapWay.Lane, 1.3f, On("the family cap", 20f), Nearest(ring, On("the family cap", 20f)));
        Join("the lookout lane", CapWay.Lane, 1.3f, On("the lookout cap", 176f), Nearest(ring, On("the lookout cap", 176f)));
        Join("the lantern lane", CapWay.Lane, 1.5f, SettlementSums.Curve(new[] { On("the lantern cap", 168f), V(343f, 175f), V(330f, 173f), V(316f, 174f), Street(V(299f, 172f)) }, 4));
        Join("the long cap's back lane", CapWay.Lane, 1.2f, SettlementSums.Curve(new[] { On("the long cap", 166f), V(272f, 240f), V(264f, 250f), On("the family cap", 312f) }, 4));
        Join(CrawlName, CapWay.Crawl, 0.85f, CrawlLine);
        Join("the root steps", CapWay.Lane, 1.6f, SettlementSums.Curve(new[] { On("the market cap", 222f), V(252f, 187f), CrawlLine[0] }, 4));
        Join("the shore path", CapWay.Lane, 1.4f, SettlementSums.Curve(new[] { CrawlLine[0], V(251f, 180f), V(254f, 168f), V(257.5f, 150f), V(264f, 139f), V(280f, 131.5f), V(298f, 134f) }, 4));
        Join("the pool path", CapWay.Lane, 1f, SettlementSums.Curve(new[] { CrawlLine[^1], V(206f, 236f), V(201f, 247f), V(198f, 253f) }, 4));
        Join(HillPathName, CapWay.Lane, 1.1f, SettlementSums.Curve(new[] { Nearest(ring, V(290f, 324f)), V(284f, 334f), V(292f, 352f), V(288f, 372f), V(272f, 392f) }, 5));
        var shorePath = p.ways.Find(w => w.name == "the shore path").line;
        Join("the works way", CapWay.Lane, 1.6f, SettlementSums.Curve(new[] { Nearest(shorePath, V(276f, 133f)), V(262f, 133.6f), V(251f, 134f), V(239f, 133.4f), V(228f, 133f), V(219.5f, 137f), On("the slip cap", 282f) }, 4));
        p.ways.Add(new CapStreet(LandingJetty, CapWay.Quay, 1.2f, V(252f, 94f), V(252f, 121f)));
        Join("the eel way", CapWay.Lane, 1.3f, V(252f, 119.5f), V(251f, 134f));
        Join("the carvers' path", CapWay.Lane, 1.1f, SettlementSums.Curve(new[] { On("the slip cap", 88f), V(220f, 164.6f), V(227f, 164.4f), V(233.4f, 171f), V(232.4f, 182f), At(CrawlLine, 15.5f, out _) }, 5));
        Join("the root path", CapWay.Lane, 0.9f, SettlementSums.Curve(new[] { V(220f, 164.6f), V(212f, 168f), V(202f, 173f), V(200f, 186f), V(205f, 199f), V(207.6f, 210f), CrawlLine[^1] }, 5));
        Join("the west lane", CapWay.Lane, 1f, SettlementSums.Curve(new[] { On("the west gate cap", 232f), V(268f, 148.6f), Nearest(shorePath, V(257f, 146f)) }, 4));
        Join("the shore lane", CapWay.Lane, 1.4f, SettlementSums.Curve(new[] { V(301f, 133f), V(318f, 133f), V(334f, 135.4f), V(345f, 142f), V(353f, 152f), V(358f, 162f), On("the lantern cap", 254f) }, 5));
        Join("the green lane", CapWay.Lane, 0.9f, SettlementSums.Curve(new[] { V(353f, 152f), V(348.6f, 158f), V(341f, 164f), V(338f, 169f), Nearest(p.ways.Find(w => w.name == "the lantern lane").line, V(337f, 174f)) }, 4));
        Join("the cloth lane", CapWay.Lane, 1.2f, SettlementSums.Curve(new[] { On("the dyers' cap", 348f), V(340f, 199f), V(343f, 209f), V(350f, 217f), On("the upper cap", 246f) }, 5));
        Join("the high lane", CapWay.Lane, 1.2f, SettlementSums.Curve(new[] { On("the upper cap", 112f), V(353.4f, 249f), V(354.6f, 262f), V(358.6f, 273f), On("the lookout cap", 218f) }, 5));
        Join("the ring steps", CapWay.Lane, 0.9f, V(350f, 268f), Nearest(ring, V(346f, 272f)));
        Join("the way by the green", CapWay.Lane, 0.9f, V(353.4f, 264f), V(350f, 268f));
        Join("the children's way", CapWay.Lane, 1.1f, SettlementSums.Curve(new[] { V(264f, 250f), V(271f, 254f), V(279f, 262f), V(287f, 270.5f), Nearest(ring, V(289f, 273f)) }, 5));
        Join("the wood path", CapWay.Lane, 1f, SettlementSums.Curve(new[] { On("the back cap", 236f), V(258f, 318f), V(256.4f, 302f), V(258.6f, 290f), On("the family cap", 76f) }, 5));
        Join("the way to the back cap", CapWay.Lane, 1.1f, On("the back cap", 344f), Nearest(p.ways.Find(w => w.name == HillPathName).line, V(284f, 336f)));
        Join("the mill lane", CapWay.Lane, 1.4f, SettlementSums.Curve(new[] { On("the market cap", 136f), V(252.4f, 209f), V(250.6f, 220f), V(253f, 233f), V(259f, 244f), V(264f, 250f) }, 5));
    }

    static float Raised(float eaves) => eaves > 3.4f ? eaves + 0.25f : eaves;

    static void Lay(CapLandingPlan p)
    {
        foreach (var h in Houses)
        {
            var c = p.Cap(h.cap);
            var at = c.at + Way(h.angle) * h.off;
            var front = h.faces < -900f ? Way(h.angle + 180f) : Way(h.faces);
            float number = CapGrowth.U((int)(at.x * 9f), (int)(at.y * 9f), 8202);
            Build(p, CapLandingKit.CapHouse, at, front, h.wide, 6.3f + 0.5f * number, Raised(h.eaves), (h.eaves > 3.4f ? 2f : 1.75f) + 0.5f * number, h.balcony, h.flue, CityLooks.CapSkin, h.name, "home", true, h.trade, h.standing);
        }
        foreach (var h in StreetHouses) Build(p, CapLandingKit.CapHouse, V(h.x, h.z), Way(h.faces), h.wide, 6.5f, Raised(h.eaves), h.eaves > 3.4f ? 2.2f : 1.9f, h.balcony, h.flue, CityLooks.CapSkin, h.name, "home", true, h.trade, h.standing);
        foreach (var (along, side, name) in Huts)
        {
            var on = At(CrawlLine, along, out var way);
            var out_ = new Vector2(way.y, -way.x) * side;
            float wide = 4.3f + 0.5f * CapGrowth.U((int)along, 1, 8203), deep = 5f + 0.5f * CapGrowth.U((int)along, 2, 8203);
            Build(p, CapLandingKit.RootHut, on + out_ * (deep * 0.5f + 1.05f + 0.35f * CapGrowth.U((int)along, 3, 8203)), -out_, wide, deep, 2.25f, 1f, false, false, CapGrowth.Shelf, name, "home", true, CottageTrade.Labourer, Standing.Low);
        }
        Build(p, CapLandingKit.QueenHall, QueenAt, V(0f, -1f), 22f, 22f, CapLandingKit.QueenHigh, 13.5f, false, false, CityLooks.CapSkin, "the queen cap hall", "hall", false, default, Standing.High);
        Build(p, CapLandingKit.Inn, V(284.5f, 141.5f), Way(-24f), 8.8f, 8.8f, 5.7f, 2.3f, false, true, CityLooks.CapSkin, "the inn", "inn", true, CottageTrade.Alewife, Standing.High);
        Build(p, CapLandingKit.LanternWorks, V(355.5f, 187f), Way(238f), 6.8f, 8.4f, 2.6f, 1f, false, false, CapGrowth.Shelf, "the lantern works", "works", false, default, Standing.Middle);
        Build(p, CapLandingKit.DyeHouse, V(249.2f, 143.6f), Way(-90f), 8.4f, 7.4f, 2.7f, 1f, false, false, CapGrowth.Shelf, "the dye house", "works", false, default, Standing.Middle);
        Build(p, CapLandingKit.SmokeHouse, V(243.8f, 125.4f), Way(90f), 7f, 7f, 2.6f, 2.6f, false, false, CityLooks.CapSkin, "the eel smokehouse", "works", false, default, Standing.Middle);
        Build(p, CapLandingKit.SporeMill, V(243.6f, 218.8f), Way(0f), 7.6f, 9f, 2.7f, 1f, false, false, CapGrowth.Shelf, "the spore mill", "works", false, default, Standing.Middle);
    }

    static void Doors(CapLandingPlan p)
    {
        int laid = p.ways.Count;
        foreach (var b in p.buildings)
        {
            var door = DoorOf(b);
            var best = Vector2.zero;
            float near = float.MaxValue;
            for (int i = 0; i < laid; i++)
            {
                var q = Nearest(p.ways[i].line, door);
                float d = Vector2.Distance(q, door) - p.ways[i].half - (Vector2.Dot((q - door).normalized, b.front) < 0.5f ? 6f : 0f);
                if (d < near) (near, best) = (d, q);
            }
            p.ways.Add(new CapStreet($"{b.household.name}'s path", CapWay.Door, b.kit == CapLandingKit.QueenHall ? 1.6f : 0.5f, door, best));
        }
    }

    public static StemForm StemOf(CapTree c)
    {
        float foot = H(c.at);
        return new StemForm { foot = new Vector3(0f, -0.35f, 0f), top = new Vector3(c.lean.x, c.high + 0.36f * c.dome, c.lean.y), round = c.round, waist = c.round * 0.8f, spread = 0.55f, toes = 1.1f * c.round / 2.2f, number = c.Number, sides = 46, rings = 22 };
    }

    public static (Vector3 at, float round) StemAt(CapTree c, float up)
    {
        var s = StemOf(c);
        float t = Mathf.Clamp01((up - s.foot.y) / (s.top.y - s.foot.y));
        float most = 0f;
        for (int k = 0; k < 12; k++) most = Mathf.Max(most, CapGrowth.RoundAt(new StemForm { foot = s.foot, top = s.top, round = s.round, waist = s.waist, number = s.number }, t, k * 0.5236f));
        return (CapGrowth.Along(s, t), most);
    }

    public const float LandingWide = 2f;

    static void Bridges(CapLandingPlan p)
    {
        var hall = p.buildings.Find(b => b.kit == CapLandingKit.QueenHall);
        (Vector3 at, float round) End(string name)
        {
            if (name == Queen)
            {
                var (c, round) = CapLandingKit.QueenStem(hall, CapLandingKit.QueenLanding);
                return (CottageDress.World(hall, c), round + 2.7f);
            }
            var cap = p.Cap(name);
            var (s, r) = StemAt(cap, cap.landing);
            return (new Vector3(cap.at.x, H(cap.at), cap.at.y) + s, r + LandingWide);
        }
        foreach (var (from, to) in Spans)
        {
            var (a, ra) = End(from);
            var (b, rb) = End(to);
            var way = new Vector3(b.x - a.x, 0f, b.z - a.z).normalized;
            p.spans.Add(new CapSpan(from, to, a + way * (ra - 0.25f), b - way * (rb - 0.25f)));
        }
    }

    static void Stalls(CapLandingPlan p)
    {
        foreach (float reach in new[] { 6.4f, 8.6f, 11.4f })
            for (int k = 0; k < 24; k++)
            {
                float a = 15f * k + 8f;
                var at = MarketAt + Way(a) * reach;
                if (p.Off(at) < 1.05f || p.OffWalls(at) < 1.4f || p.stalls.Any(s => Vector2.Distance(s.at, at) < 3.5f) || Vector2.Distance(at, V(284.8f, 198.8f)) < 4.4f) continue;
                var to = p.ways.Find(w => w.name == StreetName).line;
                var toward = Nearest(to, at) - at;
                p.stalls.Add((at, Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg));
            }
    }

    static void Boats(CapLandingPlan p)
    {
        p.boats.Add((V(304.6f, 103f), 12f, false, false));
        p.boats.Add((V(305f, 108.2f), 80f, false, false));
        p.boats.Add((V(295.2f, 104f), 200f, false, false));
        p.boats.Add((V(294.2f, 112f), 4f, false, true));
        p.boats.Add((V(306.4f, 115f), 150f, false, false));
        p.boats.Add((V(317f, 126.6f), 30f, true, false));
        p.boats.Add((V(321.5f, 128.4f), 110f, true, false));
        p.boats.Add((V(274f, 125.6f), 30f, false, false));
        p.boats.Add((V(326f, 122.6f), 60f, false, false));
        p.boats.Add((V(249.6f, 98f), 8f, false, true));
        p.boats.Add((V(254.6f, 103f), 190f, false, false));
        p.boats.Add((V(254.4f, 97f), 170f, false, false));
    }

    static void Wild(CapLandingPlan p)
    {
        for (int i = 0; i < 13; i++)
            for (int j = 0; j < 13; j++)
            {
                int n = i * 17 + j;
                var at = V(20f + 45f * (i + 0.5f * (U(n, 8211) - 0.5f) + (j % 2) * 0.5f), 20f + 43f * (j + 0.5f * (U(n, 8212) - 0.5f)));
                float h = H(at), inland = CapLandingGround.Inland(at.x, at.y);
                if (inland < 13f || U(n, 8218) < 0.36f && Vector2.Distance(at, QueenAt) < 170f || at.x > 236f && at.x < 392f && at.y < 262f || p.Off(at, w => w.kind != CapWay.Door) < 7f || p.OffWalls(at) < 7f || p.OffPlaces(at) < 5f || CapLandingTown.OffEdge(at) < 5f || Vector2.Distance(at, CapLandingGround.Pool) < 17f || at.y < 170f && at.x > 240f && at.x < 350f) continue;
                float high = Mathf.Lerp(8f, 25f, U(n, 8213) * U(n, 8219) * 0.6f + 0.4f * U(n, 8213)) * (h > 26f ? 0.7f : 1f), reach = high * Mathf.Lerp(0.62f, 0.95f, U(n, 8214));
                if (Caps.Any(c => Vector2.Distance(c.at, at) < (c.reach + reach) * 0.72f) || Vector2.Distance(at, QueenAt) < 44f) continue;
                p.wild.Add(new CapTree("a wild cap", at.x, at.y, high * 0.085f + 0.3f, high, reach, reach * Mathf.Lerp(0.36f, 0.62f, U(n, 8215)), 0f, 3f * (U(n, 8216) - 0.5f), 3f * (U(n, 8217) - 0.5f), false, false));
            }
    }

    public static List<Vector2> Crossings(CapLandingPlan p)
    {
        var ways = p.ways.Where(w => w.kind != CapWay.Door).ToList();
        var met = new List<Vector2>();
        for (int i = 0; i < ways.Count; i++)
            foreach (var end in new[] { ways[i].line[0], ways[i].line[^1] })
                for (int k = 0; k < ways.Count; k++)
                    if (k != i && SettlementSums.Nearest(ways[k].line, end, out _) < ways[k].half + 0.3f && met.All(m => Vector2.Distance(m, end) > 4f)) met.Add(end);
        return met;
    }

    public static List<string> Faults(CapLandingPlan p)
    {
        var said = new List<string>();
        for (int i = 0; i < p.buildings.Count; i++)
            for (int k = i + 1; k < p.buildings.Count; k++)
            {
                var b = p.buildings[k];
                for (int c = 0; c < 24; c++)
                {
                    float a = 2f * Mathf.PI * c / 24f, x = Mathf.Cos(a), z = Mathf.Sin(a);
                    float reach = b.kit == CapLandingKit.QueenHall ? b.wide * 0.5f : Mathf.Pow(Mathf.Pow(Mathf.Abs(x) / (b.wide * 0.5f - 0.4f), 3f) + Mathf.Pow(Mathf.Abs(z) / (b.deep * 0.5f - 0.4f), 3f), -1f / 3f);
                    if (OffPlot(p.buildings[i], b.at + b.Across * (x * reach) + b.front * (z * reach)) >= 0f) continue;
                    said.Add($"{p.buildings[i].household.name} and {b.household.name} overlap");
                    break;
                }
            }
        foreach (var w in p.ways)
        {
            float length = LengthOf(w.line);
            foreach (var b in p.buildings)
            {
                if (w.kind == CapWay.Door && w.name == $"{b.household.name}'s path") continue;
                float worst = 9f;
                for (float s = 0f; s <= length; s += 0.4f) worst = Mathf.Min(worst, OffPlot(b, At(w.line, s, out _)) - w.half);
                if (worst < 0f) said.Add($"{b.household.name} stands {-worst:0.0} m into {w.name}");
            }
            foreach (var c in p.caps.Concat(p.wild))
                for (float s = 0f; s <= length; s += 0.4f)
                    if (Vector2.Distance(At(w.line, s, out _), c.at) < c.round * 1.25f + w.half)
                    {
                        said.Add($"{c.name}'s stem stands in {w.name}");
                        break;
                    }
        }
        foreach (var b in p.buildings)
            foreach (var c in p.caps.Concat(p.wild))
                if (OffPlot(b, c.at) < c.round * 1.2f) said.Add($"{b.household.name} stands against {c.name}'s stem");
        foreach (var o in p.places.Where(o => o.reach > 0f && o.use != CapUse.Watch))
        {
            float ways = p.Off(o.at, w => !(o.use == CapUse.Green && w.kind != CapWay.Door || o.use == CapUse.Work)), walls = p.OffWalls(o.at);
            if (ways < o.reach) said.Add($"{o.name} lies {o.reach - ways:0.0} m into a way");
            if (walls < o.reach) said.Add($"a wall stands {o.reach - walls:0.0} m into {o.name}");
            foreach (var c in p.caps.Concat(p.wild))
                if (Vector2.Distance(c.at, o.at) < c.round * 1.25f + o.reach) said.Add($"{c.name}'s stem stands in {o.name}");
            foreach (var q in p.places)
                if (q != o && q.reach > 0f && string.CompareOrdinal(q.name, o.name) < 0 && q.use != CapUse.Watch && Vector2.Distance(q.at, o.at) < q.reach + o.reach) said.Add($"{q.name} and {o.name} lie on one another");
        }
        return said.Distinct().ToList();
    }

    public static float Steepest(Vector2[] line, out Vector2 where)
    {
        float worst = 0f, length = LengthOf(line);
        where = line[0];
        for (float s = 0f; s + 2f <= length; s += 1f)
        {
            var a = At(line, s, out _);
            var b = At(line, s + 2f, out _);
            float g = Mathf.Abs(CapLandingGround.HeightAt(a.x, a.y) - CapLandingGround.HeightAt(b.x, b.y)) / 2f;
            if (g > worst) (worst, where) = (g, a);
        }
        return worst;
    }

    public static SettlementPlan Settlement()
    {
        var p = Plan;
        var v = new SettlementPlan(Key);
        v.buildings.AddRange(p.buildings);
        foreach (var w in p.ways)
            if (w.kind != CapWay.Quay) v.ways.Add((w.line, w.half));
        v.pieces.AddRange(CapLandingWorks.Pieces(p, H));
        return v;
    }

    public static ITestGround Drawn() => new WorkedGround(Key, new CapLandingGround(Trodden, Greened), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(Key), h, Key), null, null, null, _ => Floors(), null, null);

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind != CapWay.Quay).Select(w => (w.line, w.half * (w.kind is CapWay.Street or CapWay.Ring ? 0.8f : 0.9f)))));

    static float Greened(float x, float z)
    {
        float best = 0f;
        var at = new Vector2(x, z);
        foreach (var g in Plan.places)
            if (g.use == CapUse.Green) best = Mathf.Max(best, Mathf.Clamp01((g.reach + 0.6f - Vector2.Distance(g.at, at) + 0.9f * TestGround.Noise(x / 2.4f, z / 2.4f, 8223)) / 0.9f));
        return best;
    }

    static float Trodden(float x, float z)
    {
        if (Plan.OffWalls(new Vector2(x, z)) < 0.2f) return 1f;
        float market = Mathf.Clamp01((MarketReach - Vector2.Distance(new Vector2(x, z), MarketAt) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2f), square = Mathf.Clamp01((9f - Vector2.Distance(new Vector2(x, z), Square) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2.5f);
        float worn = Mathf.Max(trod.Value.Worn(x, z), 0.85f * Mathf.Max(market, square));
        var here = new Vector2(x, z);
        foreach (var o in Plan.places)
        {
            float wide = o.use switch { CapUse.Water => o.reach + 1.5f, CapUse.Washing => 2.4f, CapUse.Work => o.reach + 1f, CapUse.Gate => 6f, _ => 0f };
            if (wide > 0f) worn = Mathf.Max(worn, 0.9f * Mathf.Clamp01((wide - Vector2.Distance(here, o.at) + 0.9f * TestGround.Noise(x / 2f, z / 2f, 8224)) / 1.4f));
        }
        return Mathf.Max(worn, 0.9f * Mathf.Clamp01((6.4f - Vector2.Distance(here, DyeYard) + 0.9f * TestGround.Noise(x / 2f, z / 2f, 8224)) / 1.6f));
    }

    static IEnumerable<(Vector2[] line, float floor)> Floors()
    {
        foreach (var b in Plan.buildings)
        {
            var line = new Vector2[16];
            float round = b.kit == CapLandingKit.QueenHall ? 8.6f : 0f;
            for (int k = 0; k < 16; k++)
            {
                float a = 2f * Mathf.PI * k / 16f, c = Mathf.Cos(a), s = Mathf.Sin(a);
                float square = b.kit == CapLandingKit.RootHut ? 4.2f : 2.5f, reach = round > 0f ? round : Mathf.Pow(Mathf.Pow(Mathf.Abs(c) / (b.wide * 0.5f - (b.kit == CapLandingKit.RootHut ? 0.2f : 0.75f)), square) + Mathf.Pow(Mathf.Abs(s) / (b.deep * 0.5f - (b.kit == CapLandingKit.RootHut ? 0.3f : 0.8f)), square), -1f / square);
                line[k] = b.at + b.Across * (c * reach) + b.front * (s * reach);
            }
            yield return (line, b.floor);
        }
    }
}
