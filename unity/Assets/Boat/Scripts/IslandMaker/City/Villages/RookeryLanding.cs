using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rookery landing's plan (docs/design/studies/city-from-ground/quarters/rookery/plan.md): the landing quarter of the cliff city of the birds on its own hand-shaped cliff: the quay and the shelf at the cliff's foot, the egg market's deck along the rock, the Gut between the cliff-foot houses and the nest huts, the zigzag stair up its rib to the Low and High Galleries and on to the hall's ledge, the rope lifts, the gannet hall under the prow's brow and the Count Stair to the lookout over it all. Everything stands by its place along the cliff (RookeryCliff) and its ledge; no seed.
public enum RookWay { Quay, Street, Deck, Stair, Gallery, Lane, Path, Door }

public sealed class RookStreet
{
    public readonly string name;
    public readonly RookWay kind;
    public readonly Vector3[] line;
    public readonly float[] halves;

    public RookStreet(string name, RookWay kind, Vector3[] line, float[] halves)
    {
        this.name = name;
        this.kind = kind;
        this.line = line;
        this.halves = halves;
    }

    public float Narrowest => halves.Min();
    public float Widest => halves.Max();

    public float Off(Vector3 p, float reach = 3f)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            Vector2 a = new(line[i - 1].x, line[i - 1].z), d = new Vector2(line[i].x, line[i].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(new Vector2(p.x, p.z) - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            if (Mathf.Abs(Mathf.Lerp(line[i - 1].y, line[i].y, t) - p.y) > reach) continue;
            best = Mathf.Min(best, Vector2.Distance(a + d * t, new Vector2(p.x, p.z)) - Mathf.Lerp(halves[i - 1], halves[i], t));
        }
        return best;
    }

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += Vector3.Distance(line[i - 1], line[i]);
            return l;
        }
    }

    public float Steepest
    {
        get
        {
            float worst = 0f;
            for (int i = 1; i < line.Length; i++) worst = Mathf.Max(worst, Mathf.Abs(line[i].y - line[i - 1].y) / Mathf.Max(0.05f, new Vector2(line[i].x - line[i - 1].x, line[i].z - line[i - 1].z).magnitude));
            return worst;
        }
    }
}

public sealed class RookPlan
{
    public readonly List<RookStreet> ways = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<RookeryFace.Room> rooms = new();
    public readonly List<(Vector3 at, float turn)> stalls = new();
    public readonly List<(Vector2 at, float heading, bool over)> boats = new();

    public RookStreet Way(string name) => ways.Find(w => w.name == name);

    public float Off(Vector3 p) => ways.Min(w => w.Off(p));

    public string Nearest(Vector3 p) => ways.OrderBy(w => w.Off(p)).First().name;

    public float OffWalls(Vector3 p)
    {
        float best = float.MaxValue;
        foreach (var b in buildings)
            if (p.y > b.floor - 3f && p.y < b.floor + b.eaves + 2f) best = Mathf.Min(best, RookeryLanding.OffPlot(b, new Vector2(p.x, p.z)));
        return best;
    }
}

public static class RookeryLanding
{
    public const string Key = "rookery-landing", QuayName = "the quay", GutName = "the Gut", WeighName = "the weighing ground", MarketName = "the egg market", StreetName = "Landing Street", LowName = "the Low Gallery", HighName = "the High Gallery", CountName = "the Count Stair", NestName = "the Nest Stair";
    public const float QuayX = 284f, QuayFrom = 262f, QuayTo = 303f, QuayDeck = 2.05f, WeighReach = 5.2f, MarketDeck = 3.95f, MarketFrom = 243.5f, MarketTo = 290.5f, MarketOut = 8.2f, Deep = 6.6f;

    public static readonly Vector2 Weigh = new(296.5f, 318f), Basin = new(237.8f, 334.4f), Green = new(224.4f, 326.4f), Evening = new(333.4f, 325.4f), Slip = new(243f, 304.6f);
    public static readonly (CliffLedge ledge, float x)[] Cisterns = { (CliffLedge.LowGallery, 224.4f), (CliffLedge.LowGallery, 277.8f), (CliffLedge.LowGallery, 342.4f), (CliffLedge.HighGallery, 343.6f), (CliffLedge.HighGallery, 234.6f), (CliffLedge.HighGallery, 251.2f) };
    public static readonly (CliffLedge ledge, float x) HighGreen = (CliffLedge.HighGallery, 220.4f);

    static readonly Lazy<RookPlan> plan = new(Make);

    public static RookPlan Plan => plan.Value;

    public static float Height(float x, float z) => RookeryLandingGround.HeightAt(x, z);

    static Vector3 G(float x, float z) => new(x, Height(x, z), z);

    public static float U(int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, 7, salt);

    readonly struct Home
    {
        public readonly CliffLedge? ledge;
        public readonly float x, wide, eaves;
        public readonly bool lean, chimney;
        public readonly string kit, name, use;
        public readonly CottageTrade trade;
        public readonly Standing standing;

        public Home(CliffLedge? ledge, float x, float wide, float eaves, bool lean, bool chimney, string name, CottageTrade trade = CottageTrade.Labourer, Standing standing = Standing.Middle, string kit = RookeryLandingKit.GalleryHouse, string use = "home")
        {
            this.ledge = ledge;
            this.x = x;
            this.wide = wide;
            this.eaves = eaves;
            this.lean = lean;
            this.chimney = chimney;
            this.name = name;
            this.trade = trade;
            this.standing = standing;
            this.kit = kit;
            this.use = use;
        }
    }

    const CliffLedge Low = CliffLedge.LowGallery, High = CliffLedge.HighGallery;
    const float One = 3f, Two = 5.6f;

    static readonly Home[] Homes =
    {
        new(null, 206.2f, 5.6f, One, false, true, "the old gutter's house", CottageTrade.Fisher, Standing.Low), new(null, 213.6f, 6.2f, 5.2f, true, false, "the salter's house", CottageTrade.Fisher), new(null, 222.4f, 5.2f, One, false, false, "the bait girl's house", CottageTrade.Fisher, Standing.Low), new(null, 231.4f, 6.4f, 5.2f, false, true, "the net mender's house", CottageTrade.Fisher),
        new(null, 248.4f, 6.4f, 3.1f, false, false, "the fishmonger", CottageTrade.Fisher, Standing.Middle, RookeryLandingKit.LedgeShop, "fishmonger"), new(null, 258.6f, 6.8f, 3.35f, false, false, "the egg seller", CottageTrade.Alewife, Standing.Middle, RookeryLandingKit.LedgeShop, "egg seller"),
        new(null, 271.4f, 6.4f, 3.2f, false, false, "the feather seller", CottageTrade.Labourer, Standing.Middle, RookeryLandingKit.LedgeShop, "feather seller"), new(null, 283.4f, 6f, 3f, false, false, "the guano trader", CottageTrade.Quarrier, Standing.Middle, RookeryLandingKit.LedgeShop, "guano trader"),
        new(null, 343.2f, 10.4f, 5.8f, true, true, "the inn", CottageTrade.Alewife, Standing.High, RookeryLandingKit.Inn, "inn"),

        new(Low, 201.8f, 5.4f, One, true, false, "the digger's house", CottageTrade.Quarrier, Standing.Low), new(Low, 209.2f, 6.6f, Two, false, true, "the basket weaver's house"), new(Low, 217.8f, 5.6f, One, false, false, "the sweeper's house", CottageTrade.Labourer, Standing.Low),
        new(Low, 245.9f, 5.8f, Two, true, false, "the climber's house", CottageTrade.Labourer, Standing.High), new(Low, 253f, 5.2f, One, true, true, "the rope walker's house"), new(Low, 263.4f, 7.2f, Two, true, true, "the egg counter's house", CottageTrade.Alewife, Standing.High), new(Low, 271.8f, 5.4f, One, false, false, "the oil woman's house"),
        new(Low, 285.6f, 4.6f, 2.9f, false, false, "the market lift", CottageTrade.Labourer, Standing.Middle, RookeryLandingKit.LiftHouse, "lift"), new(Low, 338.4f, 5.6f, One, false, true, "the harbour watcher's house", CottageTrade.Fisher), new(Low, 346.4f, 6.4f, Two, true, false, "the pilot's house", CottageTrade.Fisher, Standing.High),

        new(High, 212.6f, 6.6f, Two, true, true, "the grandmother's house", CottageTrade.Labourer, Standing.High), new(High, 220.6f, 5.4f, One, true, false, "the young couple's house"), new(High, 229f, 6.8f, Two, false, true, "the seven sisters' house"),
        new(High, 257.4f, 5.4f, One, false, true, "the quilter's house"), new(High, 265f, 6.4f, Two, true, false, "the first egg-taker's house", CottageTrade.Labourer, Standing.High), new(High, 272.6f, 5.6f, One, true, false, "the skua watcher's house"), new(High, 281f, 4.6f, 2.9f, false, false, "the gallery lift", CottageTrade.Labourer, Standing.Middle, RookeryLandingKit.LiftHouse, "lift"),
        new(High, 339f, 6.6f, Two, false, true, "the guano master's house", CottageTrade.Quarrier, Standing.High), new(High, 347.6f, 5.6f, One, true, false, "the elder's house", CottageTrade.Labourer, Standing.High),

        new(CliffLedge.HallLedge, 359.4f, 4.8f, 2.9f, true, false, "the long lift", CottageTrade.Labourer, Standing.High, RookeryLandingKit.LiftHouse, "lift"), new(CliffLedge.HallLedge, 394f, 23f, 12.6f, false, false, "the gannet hall", CottageTrade.Labourer, Standing.High, RookeryLandingKit.GannetHall, "hall"),
    };

    static readonly (float x, float off, float wide, float deep, string name)[] Huts =
    {
        (203.6f, 0.1f, 4.8f, 4.6f, "the widow's hut"), (210.6f, 0.5f, 5.2f, 4.4f, "the dung diggers' hut"), (217.6f, 0f, 4.6f, 4.8f, "the ferryman's hut"), (225f, 0.7f, 5.4f, 4.6f, "the brothers' hut"), (232.6f, 0.2f, 4.7f, 4.5f, "the rat catcher's hut"),
    };

    static readonly (float x, float z, float faces, string name)[] ShoreHuts = { (195.2f, 314.5f, 118f, "the wrecker's hut"), (214.5f, 312.5f, 262f, "the oar maker's hut"), (232.5f, 316.5f, 283f, "the boat girl's hut") };

    public static float OffPlot(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f + 0.15f, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f + 0.2f;
        return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z));
    }

    public static Vector3 DoorOf(SettlementBuilding b)
    {
        var p = b.at + b.front * (b.deep * 0.5f + 0.1f);
        return new Vector3(p.x, b.floor, p.y);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public static Vector3 Rock(CliffLedge? ledge, float s, float y, float out_ = 0f) => ledge is { } k ? RookeryCliff.On(k, s, out_) : RookeryCliff.At(s, RookeryCliff.Back(s, y, 0) - out_, y);

    public static float FootHigh(float x) => x > MarketFrom - 2f && x < MarketTo + 2f ? MarketDeck : x > 330f ? 3.55f : 3.05f;

    static RookPlan Make()
    {
        var p = new RookPlan();
        foreach (var h in Homes) Lay(p, h);
        foreach (var (x, off, wide, deep, name) in Huts)
        {
            float s = RookeryCliff.AlongAt(x), y = FootHigh(x);
            var rock = Rock(null, s, y);
            var out_ = -Across(s, y, null, 2f);
            var at = Flat(rock) + out_ * (RookeryParts.Rock + 1.75f + off + deep * 0.5f);
            Hut(p, at, -out_, wide, deep, name);
        }
        foreach (var (x, z, faces, name) in ShoreHuts) Hut(p, new Vector2(x, z), new Vector2(Mathf.Cos(faces * Mathf.Deg2Rad), Mathf.Sin(faces * Mathf.Deg2Rad)), 4.8f, 4.6f, name);
        Ways(p);
        Doors(p);
        Stalls(p);
        Boats(p);
        return p;
    }

    static Vector2 Across(float s, float y, CliffLedge? ledge, float half)
    {
        var d = Flat(Rock(ledge, s + half, y)) - Flat(Rock(ledge, s - half, y));
        return new Vector2(-d.y, d.x).normalized;
    }

    static void Lay(RookPlan p, Home h)
    {
        bool hall = h.kit == RookeryLandingKit.GannetHall, lift = h.kit == RookeryLandingKit.LiftHouse;
        float s = RookeryCliff.AlongAt(h.x), y = h.ledge is { } k ? RookeryCliff.Level(k, s) : FootHigh(h.x), deep = hall ? 17f : h.kit == RookeryLandingKit.Inn ? 7.6f : Deep;
        var into = Across(s, y, h.ledge, h.wide * 0.42f);
        Vector2 rock = Vector2.zero;
        foreach (float t in new[] { -0.4f, 0f, 0.4f }) rock += Flat(Rock(h.ledge, s + t * h.wide, y)) / 3f;
        var at = rock + into * (deep * 0.5f - RookeryParts.Rock);
        float drop = !lift ? 1f : h.ledge == CliffLedge.HighGallery ? y - RookeryCliff.Level(Low, s) : y - (h.ledge == Low ? MarketDeck : 3.1f);
        int seed = Mathf.RoundToInt(h.x * 11f) + Mathf.RoundToInt(y * 97f);
        p.buildings.Add(new SettlementBuilding(at, -into, h.wide, deep, y + 0.1f, h.eaves, drop, RookeryParts.White, RookeryParts.Turf, h.lean, h.chimney, seed, new SettlementHousehold(h.use, h.name, h.use is "home" or "inn", h.trade, h.standing), VillageWalling.Rubble, h.kit, U(seed, 9001) < 0.5f));
        float Reach(float way)
        {
            var across = new Vector2(into.y, -into.x);
            float d = 0f;
            while (d < h.wide && Mathf.Abs(Vector2.Dot(Flat(Rock(h.ledge, s + way * d, y)) - rock, across)) < h.wide * 0.5f) d += 0.05f;
            return d;
        }
        p.rooms.Add(new RookeryFace.Room(s - Reach(-1f), s + Reach(1f), y, y + h.eaves + 0.45f));
    }

    static void Hut(RookPlan p, Vector2 at, Vector2 front, float wide, float deep, string name)
    {
        float high = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++) high = Mathf.Max(high, Height(at.x + i * wide * 0.35f, at.y + j * deep * 0.35f));
        int seed = Mathf.RoundToInt(at.x * 13f + at.y * 7f);
        p.buildings.Add(new SettlementBuilding(at, front, wide, deep, high + 0.12f, 2.35f, 1.35f + 0.3f * U(seed, 9002), RookeryParts.Black, RookeryParts.Straw, false, false, seed, new SettlementHousehold("home", name, true, CottageTrade.Fisher, Standing.Low), VillageWalling.Rubble, RookeryLandingKit.NestHut, false));
    }

    static void Way(RookPlan p, string name, RookWay kind, float half, params Vector3[] line) => p.ways.Add(new RookStreet(name, kind, line, Enumerable.Repeat(half, line.Length).ToArray()));

    static Vector3[] Ground(params Vector2[] points) => SettlementSums.Curve(points, 5).Select(q => G(q.x, q.y)).ToArray();

    static Vector2 V(float x, float z) => new(x, z);

    static void Along(RookPlan p, string name, RookWay kind, CliffLedge ledge, float s0, float s1, float most = 9f)
    {
        var line = new List<Vector3>();
        var halves = new List<float>();
        int n = Mathf.Max(2, Mathf.RoundToInt((s1 - s0) / 1.5f));
        for (int i = 0; i <= n; i++)
        {
            float s = Mathf.Lerp(s0, s1, i / (float)n), wide = RookeryCliff.Wide(ledge, s), taken = 0f;
            foreach (var r in p.rooms)
                if (Mathf.Abs(r.low - RookeryCliff.Level(ledge, s)) < 1.2f && (r.high - r.low < 9f || ledge == CliffLedge.HallLedge)) taken = Mathf.Max(taken, (RookeryParts.Rock + (r.high - r.low > 9f ? 4.4f : 0.55f)) * Mathf.Clamp01(1f - Mathf.Max(0f, Mathf.Max(r.from - s, s - r.to) - 1.5f) / 2f));
            float half = Mathf.Min(most, (wide - 0.35f - taken) * 0.5f);
            line.Add(RookeryCliff.On(ledge, s, taken + 0.05f + half));
            halves.Add(half);
        }
        p.ways.Add(new RookStreet(name, kind, line.ToArray(), halves.ToArray()));
    }

    static Vector3 Beside(float x, float out_, float y)
    {
        float s = RookeryCliff.AlongAt(x);
        var q = Rock(null, s, y, out_);
        return new Vector3(q.x, y, q.z);
    }

    static Vector3 OnGround(Vector3 q) => G(q.x, q.z);

    static void Ways(RookPlan p)
    {
        float from = RookeryCliff.FlightFrom, to = RookeryCliff.FlightTo;
        Way(p, QuayName, RookWay.Quay, 2.3f, new Vector3(QuayX, QuayDeck, QuayFrom), new Vector3(QuayX, QuayDeck, QuayTo));
        Way(p, StreetName, RookWay.Street, 2.6f, Ground(V(QuayX, QuayTo - 1f), V(QuayX + 0.5f, 312f), V(281f, 324f), V(275f, 334f), V(272.4f, 341f), V(271.6f, 346.5f)));
        var steps = new List<Vector3>();
        for (float x = MarketFrom + 1f; x <= MarketTo - 1f; x += 2.5f) steps.Add(Beside(x, 3.6f, MarketDeck));
        Way(p, MarketName, RookWay.Deck, 1.5f, steps.ToArray());
        Way(p, "the market steps", RookWay.Path, 1.6f, OnGround(Beside(273f, MarketOut + 2.2f, 3f)), Beside(273f, MarketOut - 0.3f, MarketDeck), Beside(273f, 3.6f, MarketDeck));
        var gut = new List<Vector3>();
        for (float x = MarketFrom - 2.6f; x >= 199.5f; x -= 2.2f) gut.Add(OnGround(Beside(x, x > 240f ? 2.8f : 2.55f, FootHigh(x))));
        Way(p, GutName, RookWay.Lane, 0.72f, gut.ToArray());
        Way(p, "the market's west steps", RookWay.Path, 0.9f, Beside(MarketFrom + 1f, 3.6f, MarketDeck), OnGround(Beside(MarketFrom - 1.6f, 3f, 3.1f)), gut[0]);
        Way(p, "the beach path", RookWay.Path, 1.2f, Ground(V(gut[^1].x, gut[^1].z), V(199.5f, 326f), V(203f, 317f), V(212f, 308.8f), V(224f, 307.8f), V(240f, 309.6f), V(262f, 312f), V(283f, 316f)));
        Way(p, "the well path", RookWay.Path, 1.15f, Ground(V(gut[0].x + 0.6f, gut[0].z - 1f), V(243f, 334f), V(244f, 322f), V(241f, 309.8f)));
        Vector3 stair = RookeryCliff.On(CliffLedge.FirstFlight, from + 1.2f, 1.35f);
        Way(p, "Stairfoot", RookWay.Street, 1.9f, Ground(V(283f, 318.5f), V(292f, 324.5f), V(299f, 328.6f), V(stair.x - 2f, stair.z - 1.2f), V(stair.x, stair.z)));
        Way(p, "the market's east steps", RookWay.Path, 1.1f, Beside(MarketTo - 1.6f, 3.6f, MarketDeck), OnGround(Beside(293.5f, 4.4f, 3.2f)), G(298f, 330f));
        Way(p, "the inn's way", RookWay.Street, 1.7f, Ground(V(286f, 309f), V(300f, 310f), V(316f, 313f), V(328f, 316.5f), V(336f, 319.4f), V(340.2f, 323.2f)));
        Way(p, "the lift's landing", RookWay.Path, 1.4f, Ground(V(331f, 316.5f), V(341f, 308f), V(350f, 302.6f), V(353.5f, 302f)));
        string[] names = { "the First Flight", "", "the Second Flight", "", "the Third Flight", "the Fourth Flight", "the Fifth Flight" };
        for (int k = 0; k <= (int)CliffLedge.FifthFlight; k++)
            if (names[k] != "") Along(p, names[k], RookWay.Stair, (CliffLedge)k, from + 0.6f, to - 0.6f, 1.1f);
        float nest0 = RookeryCliff.AlongAt(187.4f), nest1 = RookeryCliff.AlongAt(200.6f), nest2 = RookeryCliff.AlongAt(203.2f);
        Along(p, NestName, RookWay.Stair, CliffLedge.FirstFlight, nest0, nest1, 1.1f);
        Along(p, "the upper Nest Stair", RookWay.Stair, CliffLedge.SecondFlight, nest0, nest2, 1.1f);
        Way(p, "the Nest Stair's foot", RookWay.Lane, 1f, OnGround(RookeryCliff.On(CliffLedge.FirstFlight, nest1, 1.3f)), G(gut[^1].x, gut[^1].z));
        void Turn(string name, CliffLedge a, CliffLedge b, float s) => Way(p, name, RookWay.Stair, 1f, RookeryCliff.On(a, s, 1.3f), RookeryCliff.On(b, s, 1.3f));
        Turn("the Low Turn", CliffLedge.FirstFlight, CliffLedge.SecondFlight, to - 1.2f);
        Turn("the High Turn", CliffLedge.SecondFlight, CliffLedge.ThirdFlight, from + 1.2f);
        Turn("the Third Turn", CliffLedge.ThirdFlight, CliffLedge.FourthFlight, to - 1.2f);
        Turn("the Fourth Turn", CliffLedge.FourthFlight, CliffLedge.FifthFlight, from + 1.2f);
        Turn("the Nest Turn", CliffLedge.FirstFlight, CliffLedge.SecondFlight, nest0 + 0.6f);
        Turn("the Grandmother's Turn", CliffLedge.SecondFlight, CliffLedge.HighGallery, nest2 - 0.3f);
        Turn("the Hall Turn", CliffLedge.FifthFlight, CliffLedge.HallLedge, to - 1.2f);
        Along(p, LowName, RookWay.Gallery, Low, RookeryCliff.AlongAt(187f), RookeryCliff.AlongAt(352f), 1.45f);
        Along(p, HighName, RookWay.Gallery, High, RookeryCliff.AlongAt(202.6f), RookeryCliff.AlongAt(353.5f), 1.35f);
        Along(p, "Hath Ledge", RookWay.Gallery, CliffLedge.HallLedge, to - 2f, RookeryCliff.AlongAt(368f), 1.3f);
        Along(p, "the hall's terrace", RookWay.Street, CliffLedge.HallLedge, RookeryCliff.AlongAt(367f), RookeryCliff.AlongAt(416f), 2.6f);
        Along(p, CountName, RookWay.Stair, CliffLedge.CountStair, RookeryCliff.AlongAt(338.5f), RookeryCliff.AlongAt(375f), 1f);
        float turn = RookeryCliff.AlongAt(374.5f);
        Way(p, "the Count Stair's foot", RookWay.Stair, 0.95f, RookeryCliff.On(CliffLedge.CountStair, turn, 1f), RookeryCliff.On(CliffLedge.HallLedge, turn, 6f));
    }

    static void Doors(RookPlan p)
    {
        int laid = p.ways.Count;
        foreach (var b in p.buildings)
        {
            var door = DoorOf(b);
            var best = door;
            float near = float.MaxValue;
            for (int i = 0; i < laid; i++)
            {
                if (p.ways[i].kind == RookWay.Quay) continue;
                var line = p.ways[i].line;
                for (int k = 1; k < line.Length; k++)
                    for (int m = 0; m <= 8; m++)
                    {
                        var q = Vector3.Lerp(line[k - 1], line[k], m / 8f);
                        var d = Flat(q) - Flat(door);
                        if (Mathf.Abs(q.y - door.y) > 1.2f) continue;
                        float off = d.magnitude + (Vector2.Dot(d.normalized, b.front) < 0.4f && d.magnitude > 0.6f ? 8f : 0f);
                        if (off < near) (near, best) = (off, q);
                    }
            }
            Way(p, $"{b.household.name}'s step", RookWay.Door, 0.5f, door, best);
        }
    }

    static void Stalls(RookPlan p)
    {
        foreach (float x in new[] { 246.6f, 251.2f, 255.4f, 260.8f, 265f, 278.6f, 282.6f, 287.2f })
        {
            float s = RookeryCliff.AlongAt(x);
            var at = Beside(x, MarketOut - 1.75f, MarketDeck);
            var into = RookeryCliff.Into(s);
            p.stalls.Add((at, Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg));
        }
    }

    static void Boats(RookPlan p)
    {
        p.boats.Add((V(QuayX - 4.3f, 270f), 4f, false));
        p.boats.Add((V(QuayX + 4.4f, 277f), 176f, false));
        p.boats.Add((V(QuayX - 4.4f, 283f), 182f, false));
        p.boats.Add((V(QuayX + 4.6f, 288.5f), 8f, false));
        p.boats.Add((V(207f, 304.4f), 338f, false));
        p.boats.Add((V(219.5f, 302.4f), 12f, false));
        p.boats.Add((V(228f, 303.4f), 350f, false));
        p.boats.Add((V(205.4f, 322.8f), 70f, true));
        p.boats.Add((V(222.8f, 314f), 100f, true));
        p.boats.Add((V(248.5f, 304.6f), 25f, true));
        p.boats.Add((V(262f, 276f), 70f, false));
        p.boats.Add((V(318f, 284f), 215f, false));
    }

    public static List<string> Faults(RookPlan p)
    {
        var said = new List<string>();
        IEnumerable<Vector2> Edge(SettlementBuilding b)
        {
            for (int k = 0; k <= 6; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    yield return b.at + b.Across * (b.wide * (k / 6f - 0.5f) * 0.94f) + b.front * (s * (b.deep * 0.5f - 0.3f));
                    yield return b.at + b.Across * (s * b.wide * 0.47f) + b.front * ((b.deep - 0.6f) * (k / 6f - 0.5f));
                }
        }
        for (int i = 0; i < p.buildings.Count; i++)
            for (int k = i + 1; k < p.buildings.Count; k++)
            {
                SettlementBuilding a = p.buildings[i], b = p.buildings[k];
                if (a.floor > b.floor + b.eaves + 0.25f || b.floor > a.floor + a.eaves + 0.25f) continue;
                if (Edge(b).Any(q => OffPlot(a, q) < 0f)) said.Add($"{a.household.name} and {b.household.name} overlap");
            }
        foreach (var w in p.ways)
            foreach (var b in p.buildings)
            {
                if (w.kind == RookWay.Door) continue;
                float worst = Edge(b).Min(q => w.Off(new Vector3(q.x, b.floor, q.y), 2f));
                if (worst < -0.12f) said.Add($"{b.household.name} stands {-worst:0.0} m into {w.name}");
            }
        return said.Distinct().ToList();
    }

    public static SettlementPlan Settlement()
    {
        var p = Plan;
        var v = new SettlementPlan(Key);
        v.buildings.AddRange(p.buildings);
        foreach (var w in p.ways)
            if (w.kind != RookWay.Quay) v.ways.Add((w.line.Select(Flat).ToArray(), w.Widest));
        foreach (var (at, heading, over) in p.boats) v.boats.Add((at, heading, over));
        v.pieces.AddRange(RookeryLandingWorks.Pieces(p));
        return v;
    }

    public static ITestGround Drawn() => new WorkedGround(Key, new RookeryLandingGround(Trodden), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(Key), h, Key), null, null, null, _ => Floors(), null, null);

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind is RookWay.Street or RookWay.Path or RookWay.Lane or RookWay.Door && w.line[0].y < 5f).Select(w => (w.line.Select(Flat).ToArray(), w.Widest * 0.9f))));

    static float Trodden(float x, float z) => trod.Value.Worn(x, z);

    static IEnumerable<(Vector2[] line, float floor)> Floors()
    {
        foreach (var b in Plan.buildings)
        {
            bool hut = b.kit == RookeryLandingKit.NestHut;
            float x = b.wide * 0.5f - (hut ? 0.4f : 0.05f), z0 = hut ? 0.75f : 0.65f, z1 = b.deep + (hut ? -0.75f : 0.6f);
            Vector2 P(float a, float z) => b.at + b.Across * a + b.front * (b.deep * 0.5f - z);
            yield return (new[] { P(-x, z0), P(x, z0), P(x, z1), P(-x, z1) }, b.floor);
        }
    }
}
