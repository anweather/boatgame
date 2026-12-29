using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hulk landing's plan (docs/design/studies/city-from-ground/quarters/hulks/plan.md): the landing quarter of the city of lashed hulks on its own sheltered water: the basin between the two outer hulls where a boat ties up, the quay under the first rank's bowsprits, Hawser Street between ships' sides to the Crossing and on to the Forefoot under the flagship's figurehead, the Ring round her, the rows where one rank's sterns face the next rank's bows, the Squeeze between two hulls, the low lane of the half-sunk, the fire float cut off downwind, and the High Planks from deck to deck. Every hull lies bow to the swell and rides as one body at her own height and heel (HulkStand), the streets as short rafts between; the same plan on a crest and in a trough of a low swell (HulkSwell). No seed: every choice is written here or is a fixed hash of a name.
public enum HulkWayKind { Quay, Street, Ring, Row, Lane, Squeeze, Low, Fire, Door, Gangway, Deck, Bridge }

public sealed class HulkWay
{
    public readonly string name;
    public readonly HulkWayKind kind;
    public readonly float half, clear;
    public readonly Vector2[] line;
    public readonly float[] up;

    public HulkWay(string name, HulkWayKind kind, float half, float clear, float up, params Vector2[] line) : this(name, kind, half, clear, line, line.Select(_ => up).ToArray()) { }

    public HulkWay(string name, HulkWayKind kind, float half, float clear, Vector2[] line, float[] up)
    {
        this.name = name;
        this.kind = kind;
        this.half = half;
        this.clear = clear;
        this.line = line;
        this.up = up;
    }

    public bool Afloat => kind < HulkWayKind.Door;

    public Vector2 Within(Vector2 p, float inset = 0f)
    {
        var best = line[0];
        float least = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var way = (line[i] - line[i - 1]).normalized;
            var side = new Vector2(-way.y, way.x);
            float length = Vector2.Distance(line[i], line[i - 1]);
            var d = p - line[i - 1];
            var q = line[i - 1] + way * Mathf.Clamp(Vector2.Dot(d, way), Mathf.Min(inset, length * 0.5f), Mathf.Max(length - inset, length * 0.5f)) + side * Mathf.Clamp(Vector2.Dot(d, side), inset - half, half - inset);
            if (Vector2.Distance(q, p) >= least) continue;
            least = Vector2.Distance(q, p);
            best = q;
        }
        return best;
    }

    public float Off(Vector2 p) => Vector2.Distance(Within(p), p);

    [NonSerialized] LineBox[] box;

    public bool Under(Vector2 p) => !(box ??= new[] { new LineBox(new List<Vector2>(line)) })[0].Beyond(p, half * Corner) && Off(p) <= 0f;

    const float Corner = 1.5f;

    public bool High => kind is HulkWayKind.Deck or HulkWayKind.Bridge;
}

public sealed class HulkSwell
{
    public static readonly HulkSwell Calm = new(0f, 64f, 0f);
    public readonly float high, length, crest;

    public HulkSwell(float high, float length, float crest)
    {
        this.high = high;
        this.length = length;
        this.crest = crest;
    }

    public float At(float z) => high * Mathf.Cos(2f * Mathf.PI * (z - crest) / length);
}

public readonly struct HulkStand
{
    public readonly Vector3 corner;
    public readonly Quaternion turn;
    readonly bool mirrored;
    readonly float wide;

    public HulkStand(Vector3 corner, Quaternion turn, bool mirrored, float wide)
    {
        this.corner = corner;
        this.turn = turn;
        this.mirrored = mirrored;
        this.wide = wide;
    }

    public Vector3 World(Vector3 local) => corner + turn * (mirrored ? new Vector3(wide - local.x, local.y, local.z) : local);

    public Vector3 Way(Vector3 local) => turn * (mirrored ? new Vector3(-local.x, local.y, local.z) : local);
}

public readonly struct HulkGate
{
    public readonly string hull;
    public readonly float s;
    public readonly int hand;

    public HulkGate(string hull, float s, int hand)
    {
        this.hull = hull;
        this.s = s;
        this.hand = hand;
    }

    public bool Astern => hand == 0;
    public float Along(HullForm h) => Astern ? h.length - 0.55f : s;
}

public sealed class HulkLandingPlan
{
    public readonly List<HulkWay> ways = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<(HulkGate from, HulkGate to, float half)> spans = new();
    public readonly List<(Vector2 at, float turn, int kind)> boats = new();
    public readonly List<HulkPlace> places = new();

    public SettlementBuilding Hull(string name) => buildings.Find(b => b.household.name == name);

    public HulkWay Way(string name) => ways.Find(w => w.name == name);

    public float OffDeck(Vector2 p, Func<HulkWay, bool> of = null)
    {
        float best = float.MaxValue;
        foreach (var w in ways)
            if (of == null ? w.Afloat : of(w)) best = Mathf.Min(best, SettlementSums.Nearest(w.line, p, out _) - w.half);
        return best;
    }

    public HulkWay DeckUnder(Vector2 p) => ways.Where(w => w.Afloat).OrderBy(w => w.Off(p)).ThenBy(w => Vector2.Distance(HulkLanding.Nearest(w.line, p, out _), p)).First();

    public float OffClear(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var w in ways)
            if (w.Afloat || w.kind == HulkWayKind.Door) best = Mathf.Min(best, SettlementSums.Nearest(w.line, p, out _) - w.clear);
        return best;
    }

    public float OffHulls(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var b in buildings)
            if ((b.at - p).sqrMagnitude < 1600f) best = Mathf.Min(best, HulkLanding.OffPlot(b, p));
        return best;
    }
}

public static class HulkLanding
{
    public const string Key = "hulk-landing", Crest = "hulk-landing-crest", Trough = "hulk-landing-trough";
    public const string QuayName = "the quay", FingerName = "the finger", StreetName = "Hawser Street", RingName = "the Ring", RowName = "Figurehead Row", SternRow = "Sternlight Row", LowName = "Pump Lane", SqueezeName = "the Squeeze", Flag = "the flagship";
    public const float QuayUp = 1.15f, StreetUp = 1.3f, LowUp = 0.72f, Swept = 262f, OpenEnd = 0.35f;
    public static readonly (string name, float s, int east)[] Gangways = { ("the gangway", 18.4f, 1), ("the west gangway", 20.8f, -1) };
    public const string ScuttleName = "the Scuttlebutt", GrassName = "the grass ship", BreakersName = "the breakers' float";
    public static readonly Vector2 FlagAt = new(300f, 318f);
    static readonly HulkSwell onCrest = new(0.62f, 62f, Swept), inTrough = new(0.62f, 62f, Swept + 31f);
    static readonly Lazy<HulkLandingPlan> plan = new(Make);

    public static HulkLandingPlan Plan => plan.Value;

    public static bool Has(string key) => key is Key or Crest or Trough;

    public static HulkSwell SwellOf(string key) => key == Crest ? onCrest : key == Trough ? inTrough : HulkSwell.Calm;

    static Vector2 V(float x, float z) => new(x, z);

    public static float U(string name, int salt)
    {
        int n = 7;
        foreach (char c in name) n = n * 31 + c & 0xffffff;
        return 0.5f + 0.5f * KitNoise.Hash(n, 5, salt);
    }

    static readonly (string kit, float x, float z, float long_, float beam, char face, string tone, float mast, bool house, bool pipe, string name, string use, CottageTrade trade, Standing standing)[] Hulls =
    {
        (HulkLandingKit.HighStern, 277f, 192.5f, 25f, 8.2f, 'n', RigShapes.Tar, 25f, true, true, "the inn", "inn", CottageTrade.Alewife, Standing.High),
        (HulkLandingKit.HighStern, 305f, 195f, 21f, 7.4f, 'n', RigShapes.Brown, 21f, false, true, "the berth reeve's stern", "home", CottageTrade.Labourer, Standing.High),

        (HulkLandingKit.Broadside, 283.75f, 229.5f, 27f, 7f, 'e', RigShapes.Tar, 24f, true, true, "the lamp trimmer's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.Broadside, 276.45f, 231.25f, 21.5f, 6.8f, 'w', RigShapes.Brown, 5f, true, false, "the oar maker's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 267.35f, 230.75f, 24.5f, 6.8f, 'e', RigShapes.Tar, 19f, true, true, "the sail patcher's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.HighStern, 259.95f, 230f, 26f, 7.2f, 'n', RigShapes.Tar, 27f, true, true, "the wreck finder's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 296.25f, 231.75f, 22.5f, 7f, 'w', RigShapes.Bleached, 4.5f, true, true, "the chandler's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 303.75f, 229.55f, 26.5f, 7.2f, 'n', RigShapes.Tar, 22f, true, false, "the ferrywoman's stern", "home", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.HighStern, 311.35f, 232.4f, 21f, 7.2f, 'n', RigShapes.Brown, 6f, false, true, "the figure carver's stern", "home", CottageTrade.Woodman, Standing.Middle),

        (HulkLandingKit.Broadside, 293.75f, 267.25f, 22.5f, 7f, 'e', RigShapes.Brown, 22f, true, true, "the lasher's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 286.25f, 266.25f, 24.5f, 7.2f, 'n', RigShapes.Tar, 4f, false, true, "the net mother's stern", "home", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Broadside, 278.85f, 266.5f, 24f, 6.8f, 'w', RigShapes.Tar, 20f, true, true, "the cooper's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 269.75f, 267.25f, 20.5f, 6.8f, 'e', RigShapes.Bleached, 0f, true, false, "the bell ringer's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 262.45f, 265.9f, 25f, 7f, 'n', RigShapes.Brown, 26f, true, true, "the pilot's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 306.25f, 266.25f, 24.5f, 7f, 'w', RigShapes.Tar, 5.5f, true, true, "the salvage seller's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 313.75f, 267.35f, 21.5f, 7.2f, 'n', RigShapes.Tar, 21f, true, true, "the block maker's stern", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 321f, 265.5f, 23f, 6.6f, 'e', RigShapes.Brown, 0f, true, true, "the rope walker's hull", "home", CottageTrade.Labourer, Standing.Middle),

        (HulkLandingKit.Broadside, 281.35f, 300f, 24f, 7f, 'e', RigShapes.Tar, 21f, true, true, "the rope seller's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 273.75f, 301f, 24f, 7.4f, 'n', RigShapes.Bleached, 24f, true, true, "the knot judge's stern", "home", CottageTrade.Labourer, Standing.High),
        (HulkLandingKit.HighStern, 265.95f, 301f, 24f, 7.4f, 'n', RigShapes.Tar, 18f, true, true, "the wreck broker's stern", "home", CottageTrade.Labourer, Standing.High),
        (HulkLandingKit.HighStern, 258.15f, 301.4f, 23f, 7.2f, 'n', RigShapes.Brown, 23f, false, true, "the old captain's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 281.35f, 331.5f, 24f, 7f, 'e', RigShapes.Brown, 5f, true, true, "the cook's hull", "shop", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Broadside, 318.55f, 299.4f, 23f, 6.8f, 'w', RigShapes.Bleached, 19f, true, true, "the lantern maker's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.Broadside, 318.55f, 328.5f, 23f, 6.8f, 'w', RigShapes.Tar, 22f, true, false, "the caulker's hull", "home", CottageTrade.Labourer, Standing.Middle),

        (HulkLandingKit.Loft, 266f, 325.4f, 7.4f, 15f, 's', RigShapes.Tar, 0f, false, false, "the sail loft", "works", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Loft, 339.6f, 321f, 7.4f, 15f, 'w', RigShapes.OldTar, 0f, false, false, "the net loft", "works", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Loft, 300f, 364.4f, 7.4f, 17f, 's', RigShapes.Tar, 0f, false, false, "the rope walk", "works", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.CutHull, 353.2f, 262.4f, 13f, 6.4f, 'n', RigShapes.Tar, 6.4f, false, true, "the tar boiler", "works", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.CutHull, 361.8f, 263f, 12f, 6f, 'n', RigShapes.OldTar, 7.6f, true, false, "the smokehouse", "works", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Flagship, 300f, 318f, 50f, 13f, 's', RigShapes.Tar, 38f, true, true, Flag, "hall", CottageTrade.Labourer, Standing.High),
    };

    static readonly (float x, float z, float faces, float long_, string name)[] Sunk =
    {
        (333.2f, 214.2f, 118f, 13.5f, "the ferry boys' half hull"), (334f, 221.9f, 122f, 13.5f, "the widow's half hull"), (334.3f, 231f, 121f, 14f, "the mussel woman's half hull"), (334.8f, 239.2f, 122f, 13.5f, "the eel woman's half hull"),
        (335.8f, 247.4f, 121f, 14.5f, "the ferryman's half hull"), (336.8f, 255.2f, 124f, 13.5f, "the twins' half hull"),
        (336.4f, 281.2f, 122f, 14f, "the rag sorter's half hull"), (337f, 289.3f, 122f, 13f, "the pump mender's half hull"), (337.2f, 298f, 121f, 14f, "the old pumper's half hull"), (337.2f, 306.6f, 122f, 13f, "the bilge boys' half hull"),
        (337.4f, 344.4f, 126f, 14f, "the crab man's half hull"), (336.6f, 337.2f, 135f, 13f, "the driftwood man's half hull"), (339.2f, 193.6f, 96f, 13.5f, "the oakum pickers' half hull"), (355.4f, 281.1f, 270f, 12.5f, "the fire watcher's half hull"),
    };

    static Vector2 Faces(char c) => c switch { 'n' => V(0f, 1f), 's' => V(0f, -1f), 'e' => V(1f, 0f), _ => V(-1f, 0f) };

    static Vector2 At(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static HulkLandingPlan Make()
    {
        var p = new HulkLandingPlan();
        foreach (var h in Hulls)
        {
            bool side = h.kit is HulkLandingKit.Broadside;
            float wide = side ? h.long_ : h.beam, deep = side ? h.beam : h.long_;
            Add(p, h.kit, V(h.x, h.z), Faces(h.face), wide, deep, HulkLandingKit.Freeboard(h.kit), h.mast, h.tone, h.house, h.pipe, side && h.face == 'e', new SettlementHousehold(h.use, h.name, h.use != "hall" && h.use != "works", h.trade, h.standing));
        }
        foreach (var (x, z, faces, long_, name) in Sunk)
            Add(p, HulkLandingKit.HalfSunk, V(x, z), At(faces), 4.4f, long_, HulkLandingKit.Freeboard(HulkLandingKit.HalfSunk), 2f + 5f * U(name, 1), U(name, 2) < 0.5f ? RigShapes.OldTar : RigShapes.Brown, U(name, 3) < 0.5f, U(name, 4) < 0.6f, false, new SettlementHousehold("home", name, true, CottageTrade.Labourer, Standing.Low));
        Ways(p);
        Doors(p);
        High(p);
        Boats(p);
        return p;
    }

    public static void Add(HulkLandingPlan p, string kit, Vector2 at, Vector2 front, float wide, float deep, float floor, float mast, string tone, bool house, bool pipe, bool mirrored, SettlementHousehold who)
    {
        int seed = Mathf.RoundToInt(at.x * 11f) * 31 + Mathf.RoundToInt(at.y * 11f);
        p.buildings.Add(new SettlementBuilding(at, front, wide, deep, floor + 0.2f * (U(who.name, 11) - 0.5f), HulkLandingKit.SideOf(kit) + (kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern ? 0.22f + 0.55f * U(who.name, 14) : 0f), mast, tone, U(who.name, 12) < 0.5f ? RigShapes.Sail : U(who.name, 13) < 0.5f ? RigShapes.OldSail : RigShapes.TanSail, house, pipe, seed, who, VillageWalling.Plank, kit, mirrored));
    }

    static void Ways(HulkLandingPlan p)
    {
        void W(string name, HulkWayKind kind, float half, float clear, float up, params Vector2[] line) => p.ways.Add(new HulkWay(name, kind, half, clear, up, line));
        W(QuayName, HulkWayKind.Quay, 3.4f, 1.6f, QuayUp, V(254f, 210.6f), V(326f, 210.6f));
        W(FingerName, HulkWayKind.Quay, 1.9f, 1.1f, QuayUp - 0.1f, V(290.4f, 183f), V(290.4f, 207.4f));
        W(StreetName, HulkWayKind.Street, 2.35f, 1.35f, StreetUp, V(290f, 213.8f), V(290f, 245.6f));
        W(RowName, HulkWayKind.Row, 2.2f, 1.2f, StreetUp, V(255.5f, 247.7f), V(327.4f, 247.7f));
        W("the upper street", HulkWayKind.Street, 2.35f, 1.35f, StreetUp, V(300f, 249.7f), V(300f, 280.6f));
        W(SqueezeName, HulkWayKind.Squeeze, 0.88f, 0.55f, StreetUp - 0.1f, V(271.9f, 213.8f), V(271.9f, 245.6f));
        W("the upper Squeeze", HulkWayKind.Squeeze, 0.88f, 0.55f, StreetUp - 0.05f, V(274.3f, 249.7f), V(274.3f, 280.6f));
        W(SternRow, HulkWayKind.Row, 1.9f, 1f, StreetUp + 0.05f, V(258.6f, 282.4f), V(329f, 282.4f));
        W("the Forefoot", HulkWayKind.Ring, 2.4f, 1.6f, StreetUp + 0.08f, V(293f, 284.4f), V(307f, 284.4f));
        W(RingName, HulkWayKind.Ring, 1.85f, 1.1f, StreetUp + 0.1f, V(287f, 284f), V(287f, 349f), V(292f, 354.4f), V(308f, 354.4f), V(313f, 349f), V(313f, 284f));
        W("High Stern Row", HulkWayKind.Row, 1.5f, 0.9f, StreetUp + 0.1f, V(254f, 316f), V(285.2f, 316f));
        W(ScuttleName, HulkWayKind.Row, 1.75f, 1f, StreetUp + 0.02f, V(282.4f, 251.7f), V(297f, 251.7f));
        W("the Windward Walk", HulkWayKind.Row, 1.25f, 0.8f, StreetUp + 0.02f, V(254.1f, 214.2f), V(254.1f, 246.4f), V(256.2f, 255f), V(256.2f, 281.4f), V(252.2f, 288f), V(252.2f, 316f), V(256f, 321f), V(256f, 333.4f));
        W("the captains' green", HulkWayKind.Row, 4.1f, 0.7f, StreetUp + 0.05f, V(256.8f, 339.4f), V(272.4f, 339.4f));
        W("the north walk", HulkWayKind.Lane, 1.1f, 0.7f, StreetUp + 0.08f, V(273f, 341.6f), V(276f, 345.8f), V(283f, 346.8f), V(287.4f, 350f));
        W("the washing raft", HulkWayKind.Low, 2.3f, 1.1f, LowUp - 0.08f, V(331.2f, 314.4f), V(332.6f, 314.4f));
        W("the net green", HulkWayKind.Low, 1f, 0.6f, LowUp + 0.02f, V(330.6f, 264.8f), V(343f, 264.8f));
        W("the watch raft", HulkWayKind.Quay, 2.4f, 1.1f, QuayUp - 0.05f, V(251f, 201.2f), V(251f, 207.2f));
        W("the grass ship's step", HulkWayKind.Lane, 0.9f, 0.6f, StreetUp, V(318.9f, 245.4f), V(318.9f, 242.75f));
        W("the grass ship's plank", HulkWayKind.Lane, 0.8f, 0.5f, LowUp + 0.35f, V(325.4f, 229f), V(323f, 229f));
        W(GrassName, HulkWayKind.Deck, 2.7f, 1f, StreetUp + 0.22f, V(318.9f, 242.8f), V(318.9f, 225f));
        W("the hatch joint", HulkWayKind.Lane, 1.1f, 0.6f, StreetUp - 0.1f, V(314.8f, 313.9f), V(328.4f, 313.9f));
        W(LowName, HulkWayKind.Low, 1.15f, 0.7f, LowUp, V(325.2f, 213.4f), V(326.8f, 222f), V(325f, 235f), V(327.6f, 247f), V(329.6f, 259f), V(327.4f, 270f), V(330.4f, 282.4f), V(327.2f, 294f), V(329.6f, 305f), V(328.6f, 318f), V(330.6f, 332f), V(327.4f, 343.4f));
        W("the breakers' way", HulkWayKind.Lane, 1.2f, 0.8f, LowUp + 0.2f, V(326.2f, 208.4f), V(330.4f, 202.6f), V(344.6f, 202.6f));
        W(BreakersName, HulkWayKind.Fire, 2.1f, 1.2f, LowUp + 0.3f, V(346.4f, 201f), V(346.4f, 223f));
        W("the north planks", HulkWayKind.Low, 0.8f, 0.5f, LowUp + 0.1f, V(327.4f, 343.4f), V(326f, 345.6f), V(312.4f, 347.4f));
        W("the fire plank", HulkWayKind.Fire, 0.85f, 0.55f, LowUp + 0.2f, V(328f, 271.2f), V(349.4f, 271.2f));
        W("the fire float", HulkWayKind.Fire, 1.8f, 0.9f, LowUp + 0.35f, V(350.4f, 271.2f), V(364f, 271.2f));
        W("the island causeway", HulkWayKind.Lane, 0.8f, 0.5f, LowUp + 0.4f, V(309.6f, 354.6f), V(318f, 372f), V(322f, 400f), V(326f, 432f), V(327f, 452f));
        void P(string name, HulkUse use, float x, float z, float reach = 3f) => p.places.Add(new HulkPlace(name, use, V(x, z), reach));
        P("the Scuttlebutt", HulkUse.Water, 289.6f, 252f);
        P("the quay butt", HulkUse.Water, 311.6f, 212.8f);
        P("the captains' butt", HulkUse.Water, 256.4f, 319.6f);
        P("the Ring butt", HulkUse.Water, 304.9f, 355f);
        P("the low butt", HulkUse.Water, 327.6f, 270.4f);
        P("the washing butt", HulkUse.Water, 331.4f, 314.6f);
        P("the washing raft", HulkUse.Wash, 333.6f, 314.6f);
        P("the grass ship", HulkUse.Green, 318.9f, 232f, 11f);
        P("the captains' green", HulkUse.Green, 264.6f, 339.4f, 8f);
        P("the net green", HulkUse.Green, 338f, 264.8f, 5f);
        P("the deck gardens", HulkUse.Garden, 252.2f, 302f, 12f);
        P(BreakersName, HulkUse.Works, 346.4f, 212f, 11f);
        P("the watch", HulkUse.Watch, 251f, 204.2f);
        P("the lifting plank", HulkUse.Gate, 314.4f, 364.4f);
        P("the Crossing", HulkUse.Square, 290.4f, 249.4f, 8f);
        P("the market", HulkUse.Square, 300f, 316f, 10f);
        P("the inn's tables", HulkUse.Square, 277f, 210.6f, 7f);

    }

    public static float OffPlot(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f;
        return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z));
    }

    public static Vector2 DoorOf(SettlementBuilding b)
    {
        var d = HulkLandingKit.DoorAt(b);
        float along = (b.mirrored ? b.wide - d.x : d.x) - b.wide * 0.5f;
        return b.at + b.Across * along + b.front * (b.deep * 0.5f - d.y);
    }

    const float Alongside = 0.95f;

    public static bool Abreast(HulkLandingPlan plan, SettlementBuilding b, Vector3 local)
    {
        var p = Stand(b, HulkSwell.Calm).World(local);
        return plan.buildings.Any(o => o.household.name != b.household.name && OffPlot(o, new Vector2(p.x, p.z)) < Alongside);
    }

    public static Vector2 Nearest(Vector2[] line, Vector2 p, out float along)
    {
        var best = line[0];
        float run = 0f;
        along = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            var d = line[i] - line[i - 1];
            float t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            var q = line[i - 1] + d * t;
            if (Vector2.Distance(p, q) < Vector2.Distance(p, best) - 1e-5f || i == 1) (best, along) = (q, run + t * d.magnitude);
            run += d.magnitude;
        }
        return best;
    }

    public static void Doors(HulkLandingPlan p)
    {
        int laid = p.ways.Count;
        foreach (var b in p.buildings)
        {
            if (b.kit == HulkLandingKit.Flagship) continue;
            var door = DoorOf(b);
            var sill = b.kit == HulkLandingKit.HalfSunk ? b.at + b.front * (b.deep * 0.5f - OpenEnd) : door;
            var best = Vector2.zero;
            float near = float.MaxValue, up = 0f;
            for (int i = 0; i < laid; i++)
            {
                var q = p.ways[i].Afloat ? p.ways[i].Within(sill, Mathf.Min(p.ways[i].half, 1f)) : Nearest(p.ways[i].line, sill, out _);
                float d = Vector2.Distance(q, sill) + (p.ways[i].Afloat ? 0f : 9f) + (Vector2.Dot((q - sill).normalized, b.front) < 0.45f ? 9f : 0f);
                if (d < near) (near, best, up) = (d, q, p.ways[i].up[0]);
            }
            p.ways.Add(new HulkWay($"{b.household.name}'s brow", HulkWayKind.Door, 0.55f, 0.5f, sill == door ? new[] { door, best } : new[] { door, sill, best }, sill == door ? new[] { b.floor, up } : new[] { b.floor, b.floor, up }));
        }
    }

    static void High(HulkLandingPlan p)
    {
        void Span(string from, float s, int hand, string to, float s1, int hand1, float half = 0.65f) => p.spans.Add((new HulkGate(from, s, hand), new HulkGate(to, s1, hand1), half));
        Span(Flag, 14.5f, -1, "the rope seller's hull", 10.2f, 1);
        Span("the rope seller's hull", 10.4f, -1, "the knot judge's stern", 9.6f, 1);
        Span("the knot judge's stern", 9.6f, -1, "the wreck broker's stern", 9.6f, 1);
        Span("the wreck broker's stern", 9.8f, -1, "the old captain's stern", 9.4f, 1);
        Span("the rope seller's hull", 3f, -1, "the cooper's hull", -1.3f, 0);
        Span("the cooper's hull", 10.4f, 1, "the net mother's stern", 10.4f, -1);
        Span("the net mother's stern", 10.4f, 1, "the lasher's hull", 10.4f, -1);
        Span("the lasher's hull", 10.6f, 1, "the salvage seller's hull", 10.6f, -1, 0.75f);
        Span("the salvage seller's hull", 10.4f, 1, "the block maker's stern", 9.8f, -1);
        Span(Flag, 11.3f, 1, "the lantern maker's hull", 9.4f, -1);
        var flag = p.Hull(Flag);
        float deck = flag.floor;
        p.ways.Add(new HulkWay("the gangway", HulkWayKind.Gangway, 1.05f, 0.9f, new[] { V(311.6f, 296.6f), V(308.7f, 296.6f), V(308.7f, 311.6f), V(306.4f, 312.6f) }, new[] { StreetUp + 0.1f, StreetUp + 0.3f, deck - 0.05f, deck }));
        p.ways.Add(new HulkWay("the west gangway", HulkWayKind.Gangway, 1.05f, 0.9f, new[] { V(288.4f, 299f), V(291.3f, 299f), V(291.3f, 314f), V(293.6f, 315f) }, new[] { StreetUp + 0.1f, StreetUp + 0.3f, deck - 0.05f, deck }));
        void Deck(string hull, float from, float to) => p.ways.Add(DeckOf(p, hull, from, to));
        Deck(Flag, 12f, 33f);
        foreach (string n in p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull != Flag).Select(g => g.hull).Distinct())
        {
            var at = p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull == n).Select(g => g.Along(HulkLandingKit.FormOf(p.Hull(n)))).ToList();
            Deck(n, at.Min() - 0.8f, at.Max() + 0.8f);
        }
        foreach (var (from, to, half) in p.spans)
        {
            Vector3 a = Gate(p, from, HulkSwell.Calm), b = Gate(p, to, HulkSwell.Calm);
            p.ways.Add(new HulkWay($"the plank from {from.hull} to {to.hull}", HulkWayKind.Bridge, half, half - 0.1f, new[] { V(a.x, a.z), V(b.x, b.z) }, new[] { a.y, b.y }));
        }
    }

    public static HulkWay DeckOf(HulkLandingPlan p, string hull, float from, float to)
    {
        var b = p.Hull(hull);
        var h = HulkLandingKit.FormOf(b);
        Vector2 P(float s) => Flatten(b, h.On(s, 0f, 0f));
        var at = Enumerable.Range(0, 5).Select(i => Mathf.Lerp(from, to, i / 4f)).ToArray();
        return new HulkWay($"{hull}'s deck", HulkWayKind.Deck, hull == Flag ? 5.4f : 3.1f, 0.6f, at.Select(P).ToArray(), at.Select(s => b.floor + h.stem.y + HulkLandingKit.LevelAt(b, h, s)).ToArray());
    }

    static Vector2 Flatten(SettlementBuilding b, Vector3 local)
    {
        var w = b.at + b.Across * ((b.mirrored ? b.wide - local.x : local.x) - b.wide * 0.5f) + b.front * (b.deep * 0.5f - local.z);
        return w;
    }

    public static int HandOf(SettlementBuilding b, HullForm h, int east)
    {
        var across = b.Across * (h.abeam.x * (b.mirrored ? -1f : 1f)) - b.front * h.abeam.z;
        return across.x * east >= 0f ? 1 : -1;
    }

    public static Vector3 Gate(HulkLandingPlan p, HulkGate g, HulkSwell swell)
    {
        var b = p.Hull(g.hull);
        var h = HulkLandingKit.FormOf(b);
        float y = HulkLandingKit.LevelAt(b, h, g.Along(h));
        var local = g.Astern ? h.On(g.Along(h), y, g.s * HandOf(b, h, 1)) : h.Skin(g.s, y, HandOf(b, h, g.hand), -0.25f);
        return Stand(b, swell).World(local);
    }

    public static List<HullHole> GatesOf(SettlementBuilding b, HullForm h, HulkLandingPlan p)
    {
        var holes = new List<HullHole>();
        foreach (var (from, to, half) in p.spans)
            foreach (var g in new[] { from, to })
                if (g.hull == b.household.name) holes.Add(new HullHole(g.Astern ? 0f : HandOf(b, h, g.hand), g.Astern ? g.s * HandOf(b, h, 1) : g.s, half + 0.12f, HulkLandingKit.LevelAt(b, h, g.Along(h)) + 0.02f, 99f));
        if (b.household.name == Flag)
            foreach (var (_, s, east) in Gangways) holes.Add(new HullHole(HandOf(b, h, east), s, 1.1f, HulkLandingKit.DeckOf(b) - h.stem.y + 0.02f, 99f));
        return holes;
    }

    public static HulkStand Stand(SettlementBuilding b, HulkSwell swell)
    {
        var turn = Quaternion.Euler(0f, b.Turn, 0f);
        var c = CottageDress.Corner(b);
        var h = HulkLandingKit.FormOf(b);
        var fore = turn * new Vector3(h.fore.x * (b.mirrored ? -1f : 1f), 0f, h.fore.z);
        string name = b.household.name;
        bool sunk = b.kit == HulkLandingKit.HalfSunk, flag = b.kit == HulkLandingKit.Flagship;
        float heel = (sunk ? 3.4f : flag ? 0.7f : 2.1f) * (U(name, 21) < 0.5f ? -1f : 1f) * (0.45f + 0.55f * U(name, 22)), trim = (sunk ? 1.6f : flag ? 0.3f : 0.9f) * (2f * U(name, 23) - 1f), heave = sunk ? 0f : 0.16f * (U(name, 24) - 0.5f);
        float half = Mathf.Max(b.wide, b.deep) * 0.5f * Mathf.Abs(fore.z), rise = 0f, slope = 0f;
        for (int i = -2; i <= 2; i++) rise += swell.At(b.at.y + half * i * 0.45f) * 0.2f;
        slope = half > 1f ? (swell.At(b.at.y + half * 0.8f) - swell.At(b.at.y - half * 0.8f)) / (1.6f * half) : 0f;
        if (sunk) (rise, slope) = (rise * 0.25f, slope * 0.2f);
        var tilt = Quaternion.AngleAxis(-Mathf.Atan(slope) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(heel, fore) * Quaternion.AngleAxis(trim, Vector3.Cross(Vector3.up, fore));
        var pivot = new Vector3(b.at.x, 0f, b.at.y);
        return new HulkStand(pivot + Vector3.up * (rise + heave) + tilt * (new Vector3(c.x, b.floor, c.y) - pivot), tilt * turn, b.mirrored, b.wide);
    }

    static void Boats(HulkLandingPlan p)
    {
        foreach (var (x, z, turn, kind) in new[]
        {
            (287.2f, 187f, 3f, 0), (287f, 193.6f, -4f, 1), (287.4f, 200.4f, 6f, 0), (293.7f, 189.4f, 184f, 1), (293.9f, 197.4f, 176f, 2), (316f, 204.6f, 82f, 0), (322.4f, 204f, 96f, 1), (262f, 204.4f, 268f, 0), (267.4f, 203.8f, 84f, 2),
            (309.6f, 252.2f, 88f, 0), (309f, 361.4f, 60f, 2), (264f, 349f, 86f, 1), (346.6f, 274.8f, 80f, 0), (336f, 206.2f, 84f, 1), (266f, 286f, 92f, 1), (322f, 286.2f, 86f, 0),
        }) p.boats.Add((V(x, z), turn, kind));
    }

    public static float LengthOf(Vector2[] line)
    {
        float l = 0f;
        for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
        return l;
    }

    public static Vector2 Along(Vector2[] line, float along, out Vector2 way)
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

    public static float Shut(Vector2 p)
    {
        if (p.x < 235f || p.x > 380f || p.y < 165f || p.y > 385f) return 0f;
        float hulls = Mathf.Clamp01(1f - Mathf.Sqrt(Mathf.Max(0f, Plan.OffHulls(p)) / 11f)), decks = Mathf.Clamp01(1f - Plan.OffDeck(p) / 1.6f);
        return Mathf.Clamp01(Mathf.Max(hulls, 0.8f * decks) + 0.35f * Mathf.Min(hulls, decks));
    }

    public static List<string> Faults(HulkLandingPlan p)
    {
        var said = new List<string>();
        foreach (var b in p.buildings)
        {
            var edge = Enumerable.Range(0, 44).Select(k =>
            {
                float t = k / 11f - (k / 11), x = (k / 11) switch { 0 => t, 1 => 1f, 2 => 1f - t, _ => 0f } - 0.5f, z = (k / 11) switch { 0 => 0f, 1 => t, 2 => 1f, _ => 1f - t } - 0.5f;
                return b.at + b.Across * (x * (b.wide - 0.2f)) + b.front * (z * (b.deep - 0.2f));
            }).ToList();
            foreach (var o in p.buildings)
                if (o.household.name != b.household.name && edge.Any(q => OffPlot(o, q) < 0f)) said.Add($"{b.household.name} lies on {o.household.name}");
            foreach (var w in p.ways)
            {
                if (!w.Afloat) continue;
                float length = LengthOf(w.line), worst = 9f;
                for (float s = 0f; s <= length; s += 0.3f) worst = Mathf.Min(worst, OffPlot(b, Along(w.line, s, out _)) - w.half);
                if (worst < -0.02f) said.Add($"{b.household.name} lies {-worst:0.0} m into {w.name}");
            }
        }
        return said.Distinct().ToList();
    }

    public static SettlementPlan Settlement(string key)
    {
        var p = Plan;
        var v = new SettlementPlan(key);
        v.buildings.AddRange(p.buildings);
        foreach (var w in p.ways) v.ways.Add((w.line, w.clear));
        v.pieces.AddRange(HulkLandingWorks.Pieces(p, SwellOf(key)));
        return v;
    }
}
