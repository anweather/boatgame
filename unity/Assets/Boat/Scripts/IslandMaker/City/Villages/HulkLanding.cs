using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hulk landing's plan (docs/design/studies/city-from-ground/quarters/hulks/plan.md): the landing quarter of the city of lashed hulks on its own sheltered water: the basin between the two outer hulls where a boat ties up, the quay under the first rank's bowsprits, Hawser Street between ships' sides to the Crossing and on to the Forefoot under the flagship's figurehead, the Ring round her, the rows where one rank's sterns face the next rank's bows, the Squeeze between two hulls, the low lane of the half-sunk, the fire float cut off downwind, and the High Planks from deck to deck. Every hull lies bow to the swell and rides as one body at her own height and heel (HulkStand), the streets as short rafts between; the same plan on a crest and in a trough of a low swell (HulkSwell). No seed: every choice is written here or is a fixed hash of a name.
public enum HulkWayKind { Quay, Street, Ring, Row, Lane, Squeeze, Low, Fire, Green, Door, Gangway, Deck, Bridge }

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
}

public enum HulkStandKind { Rain, Bench, Table, Swing, Climb, SeeSaw, Steps, Pool, Fence, Bell }

public readonly struct HulkPlace
{
    public readonly HulkStandKind kind;
    public readonly Vector2 at;
    public readonly float turn, room;
    public readonly string way;

    public HulkPlace(HulkStandKind kind, Vector2 at, float turn, float room, string way)
    {
        this.kind = kind;
        this.at = at;
        this.turn = turn;
        this.room = room;
        this.way = way;
    }
}

public sealed class HulkLandingPlan
{
    public readonly List<HulkPlace> places = new();
    public readonly List<HulkWay> ways = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<(HulkGate from, HulkGate to, float half)> spans = new();
    public readonly List<(Vector2 at, float turn, int kind)> boats = new();

    public SettlementBuilding Hull(string name) => buildings.Find(b => b.household.name == name);

    public HulkWay Way(string name) => ways.Find(w => w.name == name);

    public float OffDeck(Vector2 p, Func<HulkWay, bool> of = null)
    {
        float best = float.MaxValue;
        foreach (var w in ways)
            if (of == null ? w.Afloat : of(w)) best = Mathf.Min(best, SettlementSums.Nearest(w.line, p, out _) - w.half);
        return best;
    }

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
    public const string WalkName = "the Upwind Walk", SwingRaft = "the swing raft", PoolRaft = "the pool raft", NorthRaft = "the north raft";
    public const float QuayUp = 1.15f, StreetUp = 1.3f, LowUp = 0.72f, Swept = 262f;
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
        (HulkLandingKit.HighStern, 277f, 192.5f, 25f, 8.2f, 'n', HulkShapes.Tar, 25f, true, true, "the inn", "inn", CottageTrade.Alewife, Standing.High),
        (HulkLandingKit.HighStern, 305f, 195f, 21f, 7.4f, 'n', HulkShapes.Brown, 21f, false, true, "the berth reeve's stern", "home", CottageTrade.Labourer, Standing.High),

        (HulkLandingKit.Broadside, 283.75f, 229.5f, 27f, 7f, 'e', HulkShapes.Tar, 24f, true, true, "the lamp trimmer's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.Broadside, 276.45f, 231.25f, 21.5f, 6.8f, 'w', HulkShapes.Brown, 5f, true, false, "the oar maker's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 267.35f, 230.75f, 24.5f, 6.8f, 'e', HulkShapes.Tar, 19f, true, true, "the sail patcher's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.HighStern, 259.95f, 230f, 26f, 7.2f, 'n', HulkShapes.Tar, 27f, true, true, "the wreck finder's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 296.25f, 231.75f, 22.5f, 7f, 'w', HulkShapes.Bleached, 4.5f, true, true, "the chandler's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 303.75f, 229.55f, 26.5f, 7.2f, 'n', HulkShapes.Tar, 22f, true, false, "the ferrywoman's stern", "home", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.HighStern, 311.35f, 232.4f, 21f, 7.2f, 'n', HulkShapes.Brown, 6f, false, true, "the figure carver's stern", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 318.8f, 230.35f, 23.5f, 6.8f, 'e', HulkShapes.Tar, 17f, true, true, "the pump mender's hull", "home", CottageTrade.Labourer, Standing.Middle),

        (HulkLandingKit.Broadside, 293.75f, 267.25f, 22.5f, 7f, 'e', HulkShapes.Brown, 22f, true, true, "the lasher's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 286.25f, 266.25f, 24.5f, 7.2f, 'n', HulkShapes.Tar, 4f, false, true, "the net mother's stern", "home", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Broadside, 278.85f, 266.5f, 24f, 6.8f, 'w', HulkShapes.Tar, 20f, true, true, "the cooper's hull", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 269.75f, 267.25f, 20.5f, 6.8f, 'e', HulkShapes.Bleached, 0f, true, false, "the bell ringer's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 262.45f, 265.9f, 25f, 7f, 'n', HulkShapes.Brown, 26f, true, true, "the pilot's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 306.25f, 266.25f, 24.5f, 7f, 'w', HulkShapes.Tar, 5.5f, true, true, "the salvage seller's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 313.75f, 267.35f, 21.5f, 7.2f, 'n', HulkShapes.Tar, 21f, true, true, "the block maker's stern", "home", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Broadside, 321f, 265.5f, 23f, 6.6f, 'e', HulkShapes.Brown, 0f, true, true, "the head pumper's hull", "home", CottageTrade.Labourer, Standing.Middle),

        (HulkLandingKit.Broadside, 281.35f, 300f, 24f, 7f, 'e', HulkShapes.Tar, 21f, true, true, "the rope seller's hull", "shop", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.HighStern, 273.75f, 301f, 24f, 7.4f, 'n', HulkShapes.Bleached, 24f, true, true, "the knot judge's stern", "home", CottageTrade.Labourer, Standing.High),
        (HulkLandingKit.HighStern, 265.95f, 301f, 24f, 7.4f, 'n', HulkShapes.Tar, 18f, true, true, "the wreck broker's stern", "home", CottageTrade.Labourer, Standing.High),
        (HulkLandingKit.HighStern, 258.15f, 301.4f, 23f, 7.2f, 'n', HulkShapes.Brown, 23f, false, true, "the old captain's stern", "home", CottageTrade.Fisher, Standing.High),
        (HulkLandingKit.Broadside, 281.35f, 331.5f, 24f, 7f, 'e', HulkShapes.Brown, 5f, true, true, "the fish hull", "shop", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Broadside, 318.55f, 299.4f, 23f, 6.8f, 'w', HulkShapes.Bleached, 19f, true, true, "the lantern maker's hull", "home", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.Broadside, 318.55f, 328.5f, 23f, 6.8f, 'w', HulkShapes.Tar, 22f, true, false, "the hatch keeper's hull", "home", CottageTrade.Labourer, Standing.Middle),

        (HulkLandingKit.Loft, 266f, 325.4f, 7.4f, 15f, 's', HulkShapes.Tar, 0f, false, false, "the sail loft", "works", CottageTrade.Woodman, Standing.Middle),
        (HulkLandingKit.Loft, 339.6f, 321f, 7.4f, 15f, 'w', HulkShapes.OldTar, 0f, false, false, "the net loft", "works", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Loft, 300f, 364.4f, 7.4f, 17f, 's', HulkShapes.Tar, 0f, false, false, "the rope walk", "works", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.CutHull, 353.2f, 262.4f, 13f, 6.4f, 'n', HulkShapes.Tar, 6.4f, false, true, "the tar boiler", "works", CottageTrade.Labourer, Standing.Middle),
        (HulkLandingKit.CutHull, 361.8f, 263f, 12f, 6f, 'n', HulkShapes.OldTar, 7.6f, true, false, "the smokehouse", "works", CottageTrade.Fisher, Standing.Middle),
        (HulkLandingKit.Flagship, 300f, 318f, 50f, 13f, 's', HulkShapes.Tar, 38f, true, true, Flag, "hall", CottageTrade.Labourer, Standing.High),
    };

    static readonly (float x, float z, float faces, float long_, string name)[] Sunk =
    {
        (333.8f, 209.4f, 118f, 14.5f, "the ferry boys' half hull"), (334.2f, 225.5f, 132f, 14f, "the widow's half hull"), (337f, 241.5f, 112f, 14.5f, "the eel woman's half hull"), (337.5f, 256.6f, 138f, 13.5f, "the twins' half hull"),
        (335.8f, 283.6f, 122f, 14f, "the rag sorter's half hull"), (337.2f, 299.4f, 140f, 14.5f, "the old pumper's half hull"), (336.6f, 192.6f, 122f, 13.5f, "the oakum pickers' half hull"), (335.8f, 341.4f, 128f, 14f, "the crab man's half hull"),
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
            Add(p, HulkLandingKit.HalfSunk, V(x, z), At(faces), 4.4f, long_, HulkLandingKit.Freeboard(HulkLandingKit.HalfSunk), 2f + 5f * U(name, 1), U(name, 2) < 0.5f ? HulkShapes.OldTar : HulkShapes.Brown, U(name, 3) < 0.5f, U(name, 4) < 0.6f, false, new SettlementHousehold("home", name, true, CottageTrade.Labourer, Standing.Low));
        Ways(p);
        Doors(p);
        High(p);
        Boats(p);
        Places(p);
        return p;
    }

    static void Places(HulkLandingPlan p)
    {
        void At(HulkStandKind kind, string way, float x, float z, float turn, float room) => p.places.Add(new HulkPlace(kind, V(x, z), turn, room, way));
        At(HulkStandKind.Rain, QuayName, 300.2f, 208f, 0f, 1.1f);
        At(HulkStandKind.Rain, RowName, 295.3f, 249.25f, 180f, 0.75f);
        At(HulkStandKind.Rain, SternRow, 263.6f, 283.7f, 180f, 0.75f);
        At(HulkStandKind.Rain, SwingRaft, 250.7f, 260.9f, 0f, 1.1f);
        At(HulkStandKind.Rain, PoolRaft, 331.4f, 268.7f, 180f, 0.9f);
        At(HulkStandKind.Rain, NorthRaft, 323.8f, 348.9f, 270f, 1.1f);
        foreach (float x in new[] { 270.6f, 283.6f }) At(HulkStandKind.Table, QuayName, x, 208.05f, 0f, 1.5f);
        At(HulkStandKind.Table, QuayName, 267.6f, 208.05f, 0f, 1.5f);
        At(HulkStandKind.Bell, QuayName, 294.6f, 208.3f, 0f, 0.8f);
        foreach (var (way, x, z, turn) in new[] { (RowName, 283.6f, 249.35f, 180f), (RowName, 306.4f, 249.35f, 180f), ("the Forefoot", 294.2f, 286.2f, 180f), ("the Forefoot", 305.8f, 286.2f, 180f), (WalkName, 252.4f, 239f, 90f), (WalkName, 252.4f, 299f, 90f), (SwingRaft, 251.4f, 268.4f, 270f), (SwingRaft, 251.4f, 264.6f, 270f), (PoolRaft, 339.8f, 265f, 0f), (PoolRaft, 335.4f, 265f, 0f), (NorthRaft, 319f, 355.4f, 135f), (NorthRaft, 318.7f, 350.4f, 90f) })
            At(HulkStandKind.Bench, way, x, z, turn, 0.8f);
        At(HulkStandKind.Swing, SwingRaft, 246.4f, 268f, 90f, 1.6f);
        At(HulkStandKind.Climb, SwingRaft, 246f, 262.6f, 0f, 1.5f);
        At(HulkStandKind.Pool, PoolRaft, 338.4f, 268.6f, 0f, 1f);
        At(HulkStandKind.SeeSaw, PoolRaft, 335f, 268.8f, 90f, 0.7f);
        At(HulkStandKind.Steps, NorthRaft, 323.6f, 354.4f, 0f, 1.2f);
        At(HulkStandKind.SeeSaw, NorthRaft, 319.4f, 352.8f, 0f, 0.7f);
    }

    static void Add(HulkLandingPlan p, string kit, Vector2 at, Vector2 front, float wide, float deep, float floor, float mast, string tone, bool house, bool pipe, bool mirrored, SettlementHousehold who)
    {
        int seed = Mathf.RoundToInt(at.x * 11f) * 31 + Mathf.RoundToInt(at.y * 11f);
        p.buildings.Add(new SettlementBuilding(at, front, wide, deep, floor + 0.2f * (U(who.name, 11) - 0.5f), HulkLandingKit.SideOf(kit) + (kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern ? 0.75f * U(who.name, 14) : 0f), mast, tone, U(who.name, 12) < 0.5f ? HulkShapes.Sail : U(who.name, 13) < 0.5f ? HulkShapes.OldSail : HulkShapes.TanSail, house, pipe, seed, who, VillageWalling.Plank, kit, mirrored));
    }

    static void Ways(HulkLandingPlan p)
    {
        void W(string name, HulkWayKind kind, float half, float clear, float up, params Vector2[] line) => p.ways.Add(new HulkWay(name, kind, half, clear, up, line));
        W(QuayName, HulkWayKind.Quay, 3.4f, 1.6f, QuayUp, V(254f, 210.6f), V(326f, 210.6f));
        W(FingerName, HulkWayKind.Quay, 1.9f, 1.1f, QuayUp - 0.1f, V(290.4f, 183f), V(290.4f, 207.4f));
        W(StreetName, HulkWayKind.Street, 2.35f, 1.35f, StreetUp, V(290f, 213.8f), V(290f, 245.6f));
        W(RowName, HulkWayKind.Row, 2.2f, 1.2f, StreetUp, V(254.4f, 247.7f), V(327.4f, 247.7f));
        W("the upper street", HulkWayKind.Street, 2.35f, 1.35f, StreetUp, V(300f, 249.7f), V(300f, 280.6f));
        W(SqueezeName, HulkWayKind.Squeeze, 0.88f, 0.55f, StreetUp - 0.1f, V(271.9f, 213.8f), V(271.9f, 245.6f));
        W("the upper Squeeze", HulkWayKind.Squeeze, 0.88f, 0.55f, StreetUp - 0.05f, V(274.3f, 249.7f), V(274.3f, 280.6f));
        W(SternRow, HulkWayKind.Row, 1.9f, 1f, StreetUp + 0.05f, V(254.4f, 282.4f), V(329f, 282.4f));
        W("the Forefoot", HulkWayKind.Ring, 2.4f, 1.6f, StreetUp + 0.08f, V(293f, 284.4f), V(307f, 284.4f));
        W(RingName, HulkWayKind.Ring, 1.85f, 1.1f, StreetUp + 0.1f, V(287f, 284f), V(287f, 349f), V(292f, 354.4f), V(308f, 354.4f), V(313f, 349f), V(313f, 284f));
        W("High Stern Row", HulkWayKind.Row, 1.5f, 0.9f, StreetUp + 0.1f, V(254.4f, 316f), V(285.2f, 316f));
        W("the hatch joint", HulkWayKind.Lane, 1.1f, 0.6f, StreetUp - 0.1f, V(314.8f, 313.9f), V(328.4f, 313.9f));
        W("the walk planks", HulkWayKind.Lane, 1.3f, 0.8f, StreetUp, V(300f, 356.2f), V(300f, 358.6f));
        W(LowName, HulkWayKind.Low, 1.15f, 0.7f, LowUp, V(325.2f, 212f), V(326.8f, 222f), V(325f, 235f), V(327.6f, 247f), V(329.6f, 259f), V(327.4f, 270f), V(330.4f, 282.4f), V(327.2f, 294f), V(329.6f, 305f), V(328.6f, 318f), V(330.6f, 332f), V(327.4f, 343.4f));
        W("the pickers' planks", HulkWayKind.Low, 0.8f, 0.5f, LowUp + 0.05f, V(326.5f, 207.6f), V(329.4f, 198.4f));
        W("the north planks", HulkWayKind.Low, 0.8f, 0.5f, LowUp + 0.1f, V(327.4f, 343.4f), V(326f, 345.6f), V(312.4f, 347.4f));
        W("the fire plank", HulkWayKind.Fire, 0.55f, 0.4f, LowUp + 0.2f, V(328f, 271.2f), V(349.4f, 271.2f));
        W("the fire float", HulkWayKind.Fire, 1.8f, 0.9f, LowUp + 0.35f, V(350.4f, 271.2f), V(364f, 271.2f));
        W("the island causeway", HulkWayKind.Lane, 0.8f, 0.5f, LowUp + 0.4f, V(309.6f, 354.6f), V(318f, 372f), V(322f, 400f), V(326f, 432f), V(327f, 452f));
        W(WalkName, HulkWayKind.Lane, 1.05f, 0.65f, StreetUp - 0.02f, V(255.6f, 213.8f), V(253.2f, 217.4f), V(253.2f, 247.7f), V(253.2f, 282.4f), V(253.2f, 317.2f));
        W(SwingRaft, HulkWayKind.Green, 3.9f, 0.6f, StreetUp - 0.05f, V(248.2f, 259.6f), V(248.2f, 270.4f));
        W(PoolRaft, HulkWayKind.Green, 2.6f, 0.6f, LowUp + 0.03f, V(329f, 267f), V(341f, 267f));
        W(NorthRaft, HulkWayKind.Green, 3.4f, 0.6f, LowUp + 0.12f, V(321.4f, 347.2f), V(321.4f, 356.4f));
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

    static void Doors(HulkLandingPlan p)
    {
        int laid = p.ways.Count;
        foreach (var b in p.buildings)
        {
            if (b.kit == HulkLandingKit.Flagship) continue;
            var door = DoorOf(b);
            var best = Vector2.zero;
            float near = float.MaxValue, up = 0f;
            for (int i = 0; i < laid; i++)
            {
                var q = Nearest(p.ways[i].line, door, out _);
                float d = Vector2.Distance(q, door) - p.ways[i].half + (Vector2.Dot((q - door).normalized, b.front) < 0.45f ? 9f : 0f);
                if (d < near) (near, best, up) = (d, q, p.ways[i].up[0]);
            }
            p.ways.Add(new HulkWay($"{b.household.name}'s brow", HulkWayKind.Door, 0.55f, 0.5f, new[] { door, best }, new[] { b.floor, up }));
        }
    }

    static void High(HulkLandingPlan p)
    {
        void Span(string from, float s, int hand, string to, float s1, int hand1, float half = 0.65f) => p.spans.Add((new HulkGate(from, s, hand), new HulkGate(to, s1, hand1), half));
        Span(Flag, 14.5f, -1, "the rope seller's hull", 10.2f, 1);
        Span("the rope seller's hull", 10.4f, -1, "the knot judge's stern", 9.6f, 1);
        Span("the knot judge's stern", 9.6f, -1, "the wreck broker's stern", 9.6f, 1);
        Span("the wreck broker's stern", 9.8f, -1, "the old captain's stern", 9.4f, 1);
        Span("the rope seller's hull", 3f, -1, "the cooper's hull", 22.6f, -1);
        Span("the cooper's hull", 10.4f, 1, "the net mother's stern", 10.4f, -1);
        Span("the net mother's stern", 10.4f, 1, "the lasher's hull", 10.4f, -1);
        Span("the lasher's hull", 10.6f, 1, "the salvage seller's hull", 10.6f, -1, 0.75f);
        Span("the salvage seller's hull", 10.4f, 1, "the block maker's stern", 9.8f, -1);
        Span(Flag, 17f, 1, "the lantern maker's hull", 13f, -1);
        var flag = p.Hull(Flag);
        float deck = flag.floor;
        p.ways.Add(new HulkWay("the gangway", HulkWayKind.Gangway, 1.05f, 0.9f, new[] { V(311.6f, 296.6f), V(308.7f, 296.6f), V(308.7f, 311.6f), V(306.4f, 312.6f) }, new[] { StreetUp + 0.1f, StreetUp + 0.3f, deck - 0.05f, deck }));
        void Deck(string hull, float from, float to)
        {
            var b = p.Hull(hull);
            var h = HulkLandingKit.FormOf(b);
            Vector2 P(float s) => Flatten(b, h.On(s, 0f, 0f));
            var at = Enumerable.Range(0, 5).Select(i => Mathf.Lerp(from, to, i / 4f)).ToArray();
            p.ways.Add(new HulkWay($"{hull}'s deck", HulkWayKind.Deck, hull == Flag ? 5.4f : 3.1f, 0.6f, at.Select(P).ToArray(), at.Select(s => b.floor + h.stem.y + HulkLandingKit.LevelAt(b, h, s)).ToArray()));
        }
        Deck(Flag, 12f, 33f);
        foreach (string n in p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull != Flag).Select(g => g.hull).Distinct())
        {
            var at = p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull == n).Select(g => g.s).ToList();
            Deck(n, at.Min() - 0.8f, at.Max() + 0.8f);
        }
        foreach (var (from, to, half) in p.spans)
        {
            Vector3 a = Gate(p, from, HulkSwell.Calm), b = Gate(p, to, HulkSwell.Calm);
            p.ways.Add(new HulkWay($"the plank from {from.hull} to {to.hull}", HulkWayKind.Bridge, half, half - 0.1f, new[] { V(a.x, a.z), V(b.x, b.z) }, new[] { a.y, b.y }));
        }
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
        float y = HulkLandingKit.LevelAt(b, h, g.s);
        var local = h.Skin(g.s, y, HandOf(b, h, g.hand), -0.25f);
        return Stand(b, swell).World(local);
    }

    public static List<HullHole> GatesOf(SettlementBuilding b, HullForm h)
    {
        var holes = new List<HullHole>();
        var p = Plan;
        foreach (var (from, to, half) in p.spans)
            foreach (var g in new[] { from, to })
                if (g.hull == b.household.name) holes.Add(new HullHole(HandOf(b, h, g.hand), g.s, half + 0.12f, HulkLandingKit.LevelAt(b, h, g.s) + 0.02f, 99f));
        if (b.household.name == Flag) holes.Add(new HullHole(HandOf(b, h, 1), 18.4f, 1.1f, HulkLandingKit.DeckOf(b) - h.stem.y + 0.02f, 99f));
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
            (309.6f, 252.2f, 88f, 0), (283f, 252.6f, 266f, 1), (262f, 337f, 20f, 1), (272f, 340f, -14f, 0), (292.6f, 251.9f, 92f, 1), (356f, 275.4f, 80f, 0), (266f, 286f, 92f, 1), (322f, 286.2f, 86f, 0),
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

    public static IEnumerable<(HulkWay way, float along, float side, bool red, Vector2 at)> Lamps(HulkLandingPlan p)
    {
        int n = 0;
        foreach (var (name, first, each, red) in new[] { (QuayName, 5f, 12f, false), (FingerName, 1.2f, 9f, true), (StreetName, 2f, 9.6f, true), (RowName, 5f, 11f, false), ("the upper street", 4f, 9.6f, true), (SternRow, 6f, 11f, false), (RingName, 4f, 10.5f, true), ("High Stern Row", 5f, 12f, false), (LowName, 9f, 17f, false), ("the fire float", 3f, 20f, false), ("the island causeway", 12f, 22f, false), (WalkName, 3f, 16f, false), (SqueezeName, 16f, 40f, false), ("the upper Squeeze", 16f, 40f, false), (SwingRaft, 5.4f, 20f, false), (PoolRaft, 7f, 20f, false), (NorthRaft, 4.6f, 20f, false), ("the hatch joint", 7f, 20f, false), ("the north planks", 9f, 20f, false) })
        {
            var w = p.Way(name);
            float length = LengthOf(w.line);
            for (float s = first; s < length; s += each, n++)
                foreach (var (moved, turned) in new[] { (0f, 1f), (0f, -1f), (1.2f, 1f), (-1.2f, 1f), (1.2f, -1f), (-1.2f, -1f), (2.4f, 1f), (-2.4f, 1f), (2.4f, -1f), (-2.4f, -1f) })
                {
                    float along = Mathf.Clamp(s + moved, 0.3f, length - 0.3f), side = (n % 2 == 0 ? 1f : -1f) * turned;
                    var at = Along(w.line, along, out var way) + new Vector2(way.y, -way.x) * side * (w.half - (w.half < 1f ? 0.1f : 0.2f));
                    if (p.OffClear(at) < (w.half < 1f ? 0.12f : 0.15f) || p.OffHulls(at) < (w.half < 1f ? 0f : 0.12f) || p.places.Any(o => Vector2.Distance(o.at, at) < o.room)) continue;
                    yield return (w, along, side, red, at);
                    break;
                }
        }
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
