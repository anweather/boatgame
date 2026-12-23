using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The giant landing's plan (docs/design/studies/city-from-ground/quarters/giant/plan.md): the quarter where a sailor steps onto the sleeping giant: the pontoon in the lee of the jaw, the hand and its market of boats, the street up the arm to the great knot at the shoulder, the girths (each two great ropes laid flank to flank with the street a ladder of poles between them), the ledges that join them along the flank, the Fold down in a wrinkle of the neck, the market round the blowhole, and the climb to the brow house over the eye. Every house is lashed to a rope and stands on padded posts; nothing is cut or levelled. No seed: every choice is written here or is a fixed hash of a place.
public enum GiantWay { Quay, Arm, Girth, Spine, Nape, Ledge, Climb, Fold, Hand, Door }

public enum GiantRopeKind { Great, Bare, Breast, Climb }

public sealed class GiantStreet
{
    public readonly string name;
    public readonly GiantWay kind;
    public readonly float half;
    public readonly Vector2[] line;

    public GiantStreet(string name, GiantWay kind, float half, params Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        this.line = line;
    }
}

public sealed class GiantRope
{
    public readonly string name;
    public readonly GiantRopeKind kind;
    public readonly float round;
    public readonly Vector2[] line;

    public GiantRope(string name, GiantRopeKind kind, float round, Vector2[] line)
    {
        this.name = name;
        this.kind = kind;
        this.round = round;
        this.line = line;
    }
}

public sealed class GiantLandingPlan
{
    public readonly List<GiantStreet> ways = new();
    public readonly List<GiantRope> ropes = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<(Vector2 at, float turn)> stalls = new();
    public readonly List<(Vector2 at, float turn, bool drawnUp, bool sails)> boats = new();

    public GiantStreet Way(string name) => ways.Find(w => w.name == name);

    public float Off(Vector2 p, Func<GiantStreet, bool> of = null)
    {
        float best = float.MaxValue;
        foreach (var w in ways)
            if (of == null || of(w)) best = Mathf.Min(best, SettlementSums.Nearest(w.line, p, out _) - w.half);
        return best;
    }

    public float OffWalls(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var b in buildings) best = Mathf.Min(best, GiantLanding.OffPlot(b, p));
        return best;
    }

    public float OffRopes(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var r in ropes) best = Mathf.Min(best, SettlementSums.Nearest(r.line, p, out _) - r.round);
        return best;
    }
}

public static class GiantLanding
{
    public const string Key = "giant-landing", QuayName = "the Pontoon", GangwayName = "the gangway", ArmName = "the Arm", NapeName = "Nape Way", SpineName = "the Spine Walk", ClimbName = "the Brow Climb", FoldName = "the Fold", HighLedge = "the High Ledge", LowLedge = "the Low Ledge";
    public const float DeckHigh = 1.15f, RopeOff = 0.42f, GreatRound = 0.3f, MarketReach = 12.5f, PadsHigh = 0.55f;
    public static readonly Vector2 Palm = new(286f, 144f), Knot = new(266f, 262f), MarketAt = GiantLandingGround.Blowhole, Forecourt = new(153.5f, 266f), QuayHead = new(243f, 80f), QuayFoot = new(243f, 147f), GangwayFoot = new(265.5f, 143f);
    public static readonly float[] Girths = { 266f, 288f, 310f, 332f, 354f };
    static readonly string[] girthNames = { "Fadu Girth", "Sumun Girth", "Orrel Girth", "Kethi Girth", "Hanno Girth" };
    static readonly float[] bareGirths = { 244f, 376f, 398f, 420f, 442f, 462f };

    static readonly Lazy<GiantLandingPlan> plan = new(Make);

    public static GiantLandingPlan Plan => plan.Value;

    static Vector2 V(float x, float z) => new(x, z);

    public static float H(Vector2 p) => GiantLandingGround.HeightAt(p.x, p.y);

    static float U(int k, int salt) => CapGrowth.U(k, 3, salt);

    static Vector2 Toward(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static Vector2[] Curve(params Vector2[] p) => SettlementSums.Curve(p, 5);

    public static Vector2[] Beside(Vector2[] line, float off)
    {
        var to = new Vector2[line.Length];
        for (int i = 0; i < line.Length; i++)
        {
            var way = (line[Mathf.Min(line.Length - 1, i + 1)] - line[Mathf.Max(0, i - 1)]).normalized;
            to[i] = line[i] + new Vector2(way.y, -way.x) * off;
        }
        return to;
    }

    static Vector2[] Part(Vector2[] line, float from, float to)
    {
        var part = new List<Vector2>();
        float length = CapLanding.LengthOf(line);
        int n = Mathf.Max(2, Mathf.CeilToInt((to - from) / 2f));
        for (int k = 0; k <= n; k++) part.Add(CapLanding.At(line, Mathf.Clamp(Mathf.Lerp(from, to, k / (float)n), 0f, length), out _));
        return part.ToArray();
    }

    static readonly Vector2[] armLine = Curve(GangwayFoot, V(274f, 143.5f), V(283f, 149f), V(284.5f, 163f), V(280f, 184f), V(274f, 208f), V(269.5f, 232f), V(266.5f, 250f), Knot);

    static float GirthEnds(float x, bool south)
    {
        float z = 300f;
        while (H(V(x, z)) > -1.2f) z += south ? -0.5f : 0.5f;
        return z;
    }

    static Vector2[] Across(float x, float from, float to)
    {
        int n = Mathf.Max(4, Mathf.CeilToInt(Mathf.Abs(to - from) / 4f));
        return Enumerable.Range(0, n + 1).Select(k => Mathf.Lerp(from, to, k / (float)n)).Select(z => V(x + 0.8f * TestGround.Noise(x, z / 17f, 8601), z)).ToArray();
    }

    static GiantLandingPlan Make()
    {
        var p = new GiantLandingPlan();
        Ways(p);
        Ropes(p);
        Lay(p);
        Doors(p);
        Stalls(p);
        Boats(p);
        return p;
    }

    static void Ways(GiantLandingPlan p)
    {
        void Add(string name, GiantWay kind, float half, params Vector2[] line) => p.ways.Add(new GiantStreet(name, kind, half, line));
        Add(QuayName, GiantWay.Quay, 2.5f, QuayHead, QuayFoot);
        Add(GangwayName, GiantWay.Quay, 1.5f, V(243f, 143f), GangwayFoot);
        Add(ArmName, GiantWay.Arm, 2.3f, armLine);
        Add("the Palm", GiantWay.Hand, 5f, V(281f, 143f), V(291f, 144.5f));
        Add("the Finger Path", GiantWay.Hand, 1.2f, Curve(V(290f, 143f), V(293f, 131f), V(293.5f, 117f), V(294f, 101f)));
        var spine = Curve(V(217f, 296f), V(230f, 297f), V(248f, 297.5f), V(266f, 297f), V(288f, 299f), V(310f, 300f), V(332f, 300.5f), V(355f, 301f));
        Add(SpineName, GiantWay.Spine, 2f, spine);
        for (int k = 0; k < Girths.Length; k++)
        {
            float x = Girths[k], end = k == 0 ? Knot.y : k == 4 ? 254f : 231f - 0.6f * k;
            Add(girthNames[k], GiantWay.Girth, 1.9f, k == 0 ? Across(x, 297f, 268f).Append(Knot).ToArray() : Across(x, 299f, end));
        }
        Add(NapeName, GiantWay.Nape, 2.1f, Curve(Knot, V(255f, 268.5f), V(241f, 277f), V(228f, 285f), V(217f, 289.5f)));
        Add(ClimbName, GiantWay.Climb, 1.5f, GiantLandingGround.Tendon);
        Add("the forecourt", GiantWay.Climb, 3.4f, V(149.5f, 263f), V(149.5f, 269f));
        Add("the Watch", GiantWay.Climb, 1.1f, Curve(V(149f, 260f), V(143f, 256.5f), V(132f, 256.5f), V(118f, 257f)));
        Add(HighLedge, GiantWay.Ledge, 1.25f, Curve(V(266.4f, 253.5f), V(277f, 253f), V(288f, 254f), V(299f, 256f), V(310f, 257f), V(332f, 257.5f), V(354f, 257f)));
        Add("the Lap", GiantWay.Ledge, 2.7f, V(297.5f, 256f), V(300.5f, 256f));
        Add(LowLedge, GiantWay.Ledge, 1f, Curve(V(272.5f, 216f), V(281f, 224f), V(288f, 231f), V(299f, 232.5f), V(310f, 232f), V(321f, 231.5f), V(332f, 231f)));
        Add(FoldName, GiantWay.Fold, 0.8f, new[] { V(272f, 219.5f) }.Concat(GiantLandingGround.Fold).Append(V(212f, 284f)).ToArray());
    }

    static void Ropes(GiantLandingPlan p)
    {
        void Add(string name, GiantRopeKind kind, float round, Vector2[] line) => p.ropes.Add(new GiantRope(name, kind, round, line));
        for (int k = 0; k < Girths.Length; k++)
        {
            float x = Girths[k], north = GirthEnds(x, false);
            foreach (float side in new[] { -1f, 1f })
            {
                float off = side * (1.9f + RopeOff);
                if (k > 0) Add(girthNames[k], GiantRopeKind.Great, GreatRound, Across(x, north, k == 1 ? 219f : GirthEnds(x, true)).Select(q => q + V(off, 0f)).ToArray());
                else
                {
                    var arm = Beside(armLine, side * (2.3f + RopeOff));
                    arm = Part(arm, 27f, CapLanding.LengthOf(arm));
                    Add(ArmName, GiantRopeKind.Great, GreatRound, Across(x, north, 268f).Select(q => q + V(off, 0f)).Concat(arm.Reverse().SkipWhile(q => q.y > 260f)).ToArray());
                }
            }
        }
        foreach (float x in bareGirths)
            foreach (float off in new[] { -0.62f, 0.62f }) Add("a bare girth", GiantRopeKind.Bare, GreatRound, Across(x, GirthEnds(x, false), x < 250f ? 286f : GirthEnds(x, true)).Select(q => q + V(off, 0f)).ToArray());
        Add("the nape rope", GiantRopeKind.Breast, 0.17f, Part(Beside(p.Way(NapeName).line, -(2.1f + 0.4f)), 4f, 42f));
        Add("the spine rope", GiantRopeKind.Breast, 0.17f, Part(Beside(p.Way(SpineName).line, -(2f + 0.4f)), 6f, 135f));
        foreach (float side in new[] { -1f, 1f }) Add("the climb rope", GiantRopeKind.Climb, 0.2f, Part(Beside(p.Way(ClimbName).line, side * 1.9f), 0f, 49f));
        Add("the ledge rope", GiantRopeKind.Breast, 0.15f, Beside(p.Way(HighLedge).line, -1.6f));
        Add("the low rope", GiantRopeKind.Breast, 0.15f, Beside(p.Way(LowLedge).line, -1.35f));
        Add("the fold rope", GiantRopeKind.Breast, 0.17f, Beside(GiantLandingGround.Fold, 4.6f));
        Add("the fold rope", GiantRopeKind.Breast, 0.17f, Beside(GiantLandingGround.Fold, -4.6f));
        Add("the market girth", GiantRopeKind.Breast, 0.22f, Enumerable.Range(0, 41).Select(k => MarketAt + Toward(9f * k) * (14.6f + 0.4f * CapGrowth.Wave(2f * Mathf.PI * k / 40f, 7, 2, 4))).ToArray());
        foreach (float x in new[] { 114f, 124f, 134f, 144f }) Add("a brow girth", GiantRopeKind.Bare, 0.26f, Across(x, GirthEnds(x, false), 246f));
    }

    static readonly (int girth, float z, float side, float wide, int form, string name, CottageTrade trade, Standing standing)[] GirthHouses =
    {
        (0, 290.4f, -1f, 5.4f, 1, "the rope reeve's house", CottageTrade.Labourer, Standing.High), (0, 274.4f, 1f, 5f, 0, "the knot maker's house", CottageTrade.Labourer, Standing.Middle), (0, 283.6f, 1f, 5.6f, 2, "the scale trimmer's house", CottageTrade.Labourer, Standing.Middle), (0, 292f, 1f, 4.7f, 0, "the drum maker's house", CottageTrade.Woodman, Standing.High),
        (1, 291.6f, -1f, 5.2f, 3, "the weaver's house", CottageTrade.Labourer, Standing.High), (1, 283f, 1f, 4.8f, 0, "the girth-keeper's house", CottageTrade.Labourer, Standing.Middle), (1, 268f, -1f, 5.5f, 1, "the scale-gatherer's house", CottageTrade.Forester, Standing.Middle), (1, 291f, 1f, 5.2f, 2, "the old rider's house", CottageTrade.Labourer, Standing.High), (1, 244.2f, 1f, 4.8f, 0, "the pearl picker's house", CottageTrade.Fisher, Standing.Middle),
        (2, 293f, -1f, 4.8f, 0, "the net mender's house", CottageTrade.Fisher, Standing.Middle), (2, 281.4f, 1f, 5.5f, 3, "the goat herd's house", CottageTrade.Farmer, Standing.Middle), (2, 269f, -1f, 5f, 2, "the oil seller's house", CottageTrade.Miller, Standing.Middle), (2, 268.6f, 1f, 4.8f, 1, "the twins' house", CottageTrade.Labourer, Standing.Middle), (2, 243.4f, -1f, 5.2f, 0, "the diver's house", CottageTrade.Fisher, Standing.Middle),
        (3, 291.6f, -1f, 5.5f, 1, "the far reeve's house", CottageTrade.Labourer, Standing.High), (3, 278f, 1f, 4.8f, 2, "the basket maker's house", CottageTrade.Woodman, Standing.Middle), (3, 267.4f, -1f, 5f, 0, "the cord dyer's house", CottageTrade.Labourer, Standing.Middle),
        (4, 288f, -1f, 5.2f, 3, "the last house", CottageTrade.Farmer, Standing.Middle),
    };

    static readonly (string way, float along, float side, float wide, float deep, int form, float back, string kit, string name, CottageTrade trade, Standing standing)[] Beside_ =
    {
        (ArmName, 48f, -1f, 5.4f, 7f, 1, 1.5f, GiantLandingKit.GirthHouse, "the pilot's house", CottageTrade.Fisher, Standing.High),
        (ArmName, 62f, 1f, 5f, 7f, 2, 1.5f, GiantLandingKit.GirthHouse, "the boat lasher's house", CottageTrade.Woodman, Standing.Middle),
        (ArmName, 74f, -1f, 4.8f, 6.6f, 0, 1.5f, GiantLandingKit.GirthHouse, "the fishmonger's house", CottageTrade.Fisher, Standing.Middle),
        (ArmName, 112f, 1f, 5.2f, 6.8f, 3, 1.5f, GiantLandingKit.GirthHouse, "the harbour watch's house", CottageTrade.Labourer, Standing.Middle),
        (NapeName, 18f, -1f, 5.4f, 7f, 3, 1.3f, GiantLandingKit.GirthHouse, "the pearl seller's house", CottageTrade.Labourer, Standing.High),
        (NapeName, 34f, -1f, 5f, 6.6f, 0, 1.3f, GiantLandingKit.GirthHouse, "the well-keeper's house", CottageTrade.Labourer, Standing.Middle),
        (SpineName, 34f, -1f, 5.6f, 7.2f, 1, 1.3f, GiantLandingKit.GirthHouse, "the scale seller's house", CottageTrade.Labourer, Standing.High),
        (SpineName, 80.5f, -1f, 5.4f, 7f, 2, 1.3f, GiantLandingKit.GirthHouse, "the elder's house", CottageTrade.Labourer, Standing.High),
        (FoldName, 15f, -1f, 4.2f, 5.4f, 0, 0.9f, GiantLandingKit.FlankHut, "the barnacle breaker's hut", CottageTrade.Fisher, Standing.Low),
        (FoldName, 20.6f, 1f, 4f, 5.2f, 0, 0.9f, GiantLandingKit.FlankHut, "the ferry boy's hut", CottageTrade.Fisher, Standing.Low),
        (FoldName, 28f, -1f, 4.4f, 5.4f, 0, 0.9f, GiantLandingKit.FlankHut, "the widow's hut", CottageTrade.Labourer, Standing.Low),
        (FoldName, 33.4f, 1f, 4.2f, 5.2f, 0, 0.9f, GiantLandingKit.FlankHut, "the cord picker's hut", CottageTrade.Labourer, Standing.Low),
        (FoldName, 41f, -1f, 4f, 5.4f, 0, 0.9f, GiantLandingKit.FlankHut, "the water carrier's hut", CottageTrade.Labourer, Standing.Low),
        (LowLedge, 27.6f, 1f, 4.2f, 5f, 0, 1f, GiantLandingKit.FlankHut, "the scale washer's hut", CottageTrade.Labourer, Standing.Low),
        (LowLedge, 34f, 1f, 4.4f, 5f, 0, 1f, GiantLandingKit.FlankHut, "the weed cutter's hut", CottageTrade.Farmer, Standing.Low),
        (LowLedge, 53f, 1f, 4f, 5f, 0, 1f, GiantLandingKit.FlankHut, "the goat boy's hut", CottageTrade.Farmer, Standing.Low),
    };

    public static float OffPlot(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        if (b.kit == GiantLandingKit.WellHouse) return d.magnitude - b.wide * 0.5f;
        const float corner = 0.5f;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f + corner, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f + corner;
        return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z)) - corner;
    }

    static float FloorFor(Vector2 at, Vector2 front, float wide, float deep, float over)
    {
        var across = new Vector2(-front.y, front.x);
        float high = float.MinValue;
        for (int i = -4; i <= 4; i++)
            for (int j = -4; j <= 4; j++) high = Mathf.Max(high, H(at + across * (wide * 0.125f * i) + front * (deep * 0.125f * j)));
        return high + over;
    }

    public static float FloorOver(string kit) => kit is GiantLandingKit.BrowHouse or GiantLandingKit.WellHouse ? 0.06f : PadsHigh;

    static void Build(GiantLandingPlan p, string kit, Vector2 at, Vector2 front, float wide, float deep, float eaves, float rise, int form, string name, string use, bool lived, CottageTrade trade, Standing standing)
    {
        front = front.normalized;
        int seed = Mathf.RoundToInt(at.x * 11f) * 31 + Mathf.RoundToInt(at.y * 11f);
        p.buildings.Add(new SettlementBuilding(at, front, wide, deep, FloorFor(at, front, wide, deep, FloorOver(kit)), eaves, rise, GiantGrowth.Weed, GiantGrowth.Scale, (form & 1) == 1, (form & 2) == 2, seed, new SettlementHousehold(use, name, lived, trade, standing), VillageWalling.Rubble, kit));
    }

    static void Lay(GiantLandingPlan p)
    {
        foreach (var h in GirthHouses)
        {
            float x = Girths[h.girth], deep = 6.6f + 0.3f * (h.form & 1);
            Build(p, GiantLandingKit.GirthHouse, V(x + 0.8f * TestGround.Noise(x, h.z / 17f, 8601) + h.side * (1.9f + 1.3f + deep * 0.5f), h.z), V(-h.side, 0f), h.wide, deep, 1.5f, 2f + 0.25f * (h.form & 1), h.form, h.name, "home", true, h.trade, h.standing);
        }
        foreach (var h in Beside_)
        {
            var w = p.Way(h.way);
            var on = CapLanding.At(w.line, h.along, out var way);
            var out_ = new Vector2(way.y, -way.x) * h.side;
            bool hut = h.kit == GiantLandingKit.FlankHut;
            Build(p, h.kit, on + out_ * (w.half + h.back + h.deep * 0.5f), -out_, h.wide, h.deep, hut ? 2.15f : 1.5f, hut ? 0.5f : 2f + 0.25f * (h.form & 1), h.form, h.name, "home", true, h.trade, h.standing);
        }
        Build(p, GiantLandingKit.GirthHouse, V(295f, 267.6f), V(0.06f, -1f), 5.4f, 6.9f, 1.5f, 2.25f, 1, "the big family's house", "home", true, CottageTrade.Fisher, Standing.Middle);
        Build(p, GiantLandingKit.Store, V(303.6f, 146.8f), V(-1f, -0.12f), 9f, 15f, 1.1f, 4.2f, 0, "the pontoon store", "store", false, default, Standing.Middle);
        Build(p, GiantLandingKit.Inn, V(271.8f, 157.4f), V(1f, -0.12f), 7f, 10f, 1.9f, 2.6f, 0, "the inn", "inn", true, CottageTrade.Alewife, Standing.High);
        Build(p, GiantLandingKit.WellHouse, MarketAt, V(1f, 0f), 10f, 10f, 3f, 1.3f, 0, "the blowhole well-house", "well", false, default, Standing.High);
        Build(p, GiantLandingKit.BrowHouse, V(130.5f, 266f), V(1f, 0f), 11f, 31f, 3f, 5.4f, 0, "the brow house", "hall", false, default, Standing.High);
    }

    public static float StepAcross(SettlementBuilding b)
    {
        if (b.kit is not (GiantLandingKit.GirthHouse or GiantLandingKit.FlankHut)) return 0f;
        float side = b.wide * 0.5f - 0.75f;
        var face = b.at + b.front * (b.deep * 0.5f + 0.5f);
        return H(face + b.Across * side) >= H(face - b.Across * side) ? side : -side;
    }

    public static Vector2 DoorOf(SettlementBuilding b) => b.at + b.front * (b.kit == GiantLandingKit.WellHouse ? b.wide * 0.5f : b.deep * 0.5f) + b.Across * StepAcross(b);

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

    static void Doors(GiantLandingPlan p)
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
                if (Mathf.Abs(d) < near) (near, best) = (Mathf.Abs(d), q);
            }
            p.ways.Add(new GiantStreet($"{b.household.name}'s path", GiantWay.Door, 0.5f, door, best));
        }
    }

    static void Stalls(GiantLandingPlan p)
    {
        foreach (float reach in new[] { 8.8f, 11.6f })
            for (int k = 0; k < 30; k++)
            {
                float a = 12f * k + 5f;
                var at = MarketAt + Toward(a) * reach;
                if (a < 33f || a > 345f || p.Off(at) < 1.15f || p.OffWalls(at) < 1.9f || p.stalls.Any(s => Vector2.Distance(s.at, at) < 3.1f)) continue;
                p.stalls.Add((at, a + 180f));
            }
        foreach (var (x, z, turn) in new[] { (283.5f, 138f, 80f), (287.6f, 138.4f, 95f) }) p.stalls.Add((V(x, z), turn));
    }

    static void Boats(GiantLandingPlan p)
    {
        foreach (var (x, z, turn, up, sails) in new[]
        {
            (238.6f, 90f, 4f, false, true), (239.2f, 101f, 174f, false, false), (247.3f, 97f, -6f, false, false), (247.6f, 106f, 8f, false, false), (238.9f, 112f, 12f, false, false), (247.4f, 116f, 176f, false, true), (247.2f, 127.5f, 20f, false, false),
            (286.6f, 111.5f, 24f, true, false), (300.6f, 108f, -18f, true, false), (287f, 121f, 60f, true, false), (270.6f, 121f, 30f, true, false), (301.5f, 118.5f, 100f, true, false),
        }) p.boats.Add((V(x, z), turn, up, sails));
    }

    public static float Steepest(Vector2[] line, out Vector2 where)
    {
        float worst = 0f, length = CapLanding.LengthOf(line);
        where = line[0];
        for (float s = 1.5f; s < length - 1.5f; s += 0.5f)
        {
            float grade = Mathf.Abs(H(CapLanding.At(line, s + 1.5f, out _)) - H(CapLanding.At(line, s - 1.5f, out _))) / 3f;
            if (grade > worst) (worst, where) = (grade, CapLanding.At(line, s, out _));
        }
        return worst;
    }

    public static List<string> Faults(GiantLandingPlan p)
    {
        var said = new List<string>();
        for (int i = 0; i < p.buildings.Count; i++)
            for (int k = i + 1; k < p.buildings.Count; k++)
            {
                var b = p.buildings[k];
                bool meets = false;
                for (int x = -4; x <= 4; x++)
                    for (int z = -4; z <= 4; z++) meets |= OffPlot(p.buildings[i], b.at + b.Across * (b.wide * 0.125f * x) + b.front * (b.deep * 0.125f * z)) < 0f;
                if (meets) said.Add($"{p.buildings[i].household.name} and {b.household.name} overlap");
            }
        foreach (var w in p.ways)
        {
            float length = CapLanding.LengthOf(w.line);
            foreach (var b in p.buildings)
            {
                if (w.kind == GiantWay.Door && w.name == $"{b.household.name}'s path" || b.kit == GiantLandingKit.WellHouse) continue;
                float worst = 9f;
                for (float s = 0f; s <= length; s += 0.4f) worst = Mathf.Min(worst, OffPlot(b, CapLanding.At(w.line, s, out _)) - w.half);
                if (worst < 0f) said.Add($"{b.household.name} stands {-worst:0.0} m into {w.name}");
            }
        }
        foreach (var r in p.ropes)
            foreach (var b in p.buildings)
            {
                if (b.kit is GiantLandingKit.WellHouse or GiantLandingKit.BrowHouse) continue;
                float worst = 9f, length = CapLanding.LengthOf(r.line);
                for (float s = 0f; s <= length; s += 0.4f) worst = Mathf.Min(worst, OffPlot(b, CapLanding.At(r.line, s, out _)) - r.round);
                if (worst < 0f && r.kind != GiantRopeKind.Breast) said.Add($"{r.name} runs {-worst:0.0} m under {b.household.name}");
            }
        foreach (var b in p.buildings)
            if (b.kit != GiantLandingKit.WellHouse && p.Off(DoorOf(b), w => w.kind != GiantWay.Door) > 6f) said.Add($"{b.household.name}'s door is {p.Off(DoorOf(b), w => w.kind != GiantWay.Door):0.0} m off any way");
        return said;
    }

    public static SettlementPlan Settlement()
    {
        var p = Plan;
        var v = new SettlementPlan(Key);
        v.buildings.AddRange(p.buildings);
        foreach (var w in p.ways)
            if (w.kind != GiantWay.Quay) v.ways.Add((w.line, w.half));
        v.pieces.AddRange(GiantLandingWorks.Pieces(p, H));
        return v;
    }

    public static ITestGround Drawn() => new WorkedGround(Key, new GiantLandingGround(Trodden, (q, room) => Plan.Off(q) > room && Plan.OffWalls(q) > room && Plan.OffRopes(q) > 0.8f * room), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(Key), h, Key));

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind != GiantWay.Quay).Select(w => (w.line, w.half * 0.8f))));

    static float Trodden(float x, float z)
    {
        float well = Vector2.Distance(new Vector2(x, z), MarketAt), market = Mathf.Clamp01((MarketReach - well + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8621)) / 2f) * Mathf.Clamp01((well - 3.4f) / 0.8f);
        return Mathf.Max(trod.Value.Worn(x, z), 0.9f * market);
    }
}
