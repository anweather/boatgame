using System;
using System.Collections.Generic;
using UnityEngine;

// How a village house is dressed (C145, the villages' house variety): its walling (bare rubble laid stone by stone, limewashed or cob render, logs, boards, or rubble below and logs above), its door and windows (more of them on a lived-in house, a second row on a tall one, few on a barn, a boarded shed or barn a wide door and a vent high in an end), and for a rubble house its faces as stones in rough courses with long and short quoins at the corners, a lintel over each opening and a sill under each window; for a turf roof, grass grown on it; a hut whose turf comes down to the ground (an A-frame) has its door and a small window in its gables, its ridge running back from the door, and plinth stones under its gables only; where the ground falls away from a house held on its pad its faces go on down to the ground as an underbuild, a washed or boarded house stood on a plinth of the same stones (a log cabin's rougher, bigger and darker, set unevenly), as the valley quarter's cottages are (their doors where the quarter's plan sets them); a lived-in house's door reached over a worn threshold stone and, where the ground below is lower, steps of slabs down to it. The kit draws the walls behind and the render (QuarterPieces.Cottage); the stones and the grass go in the ground's scatter.
public enum VillageWalling { Rubble, Limewash, Cob, Log, Plank, RubbleAndLog }

public static class CottageDress
{
    public const float BigDoorFrom = 4.2f, Window = 0.7f, Sill = 0.95f, WindowHigh = 0.75f, DoorWide = 0.9f, DoorHigh = 1.85f, Storey = 2.6f, LogFrom = 1.6f;

    static float U(int a, int b, int c) => 0.5f + 0.5f * TestGround.Hash(a, b, c);

    static float H(int a, int b, int c) => TestGround.Hash(a, b, c);

    public static bool Boards(VillageWalling w) => w is VillageWalling.Log or VillageWalling.Plank;

    public static string Look(VillageWalling w, int seed) => w switch
    {
        VillageWalling.Rubble => CityLooks.Dulled,
        VillageWalling.Limewash => U(seed, 4, 901) < 0.55f ? CityLooks.Limewash : CityLooks.OldLimewash,
        VillageWalling.Cob => CityLooks.Cob,
        VillageWalling.Log => LogLook(seed),
        VillageWalling.RubbleAndLog => CityLooks.Dulled,
        _ => PlankLook(seed),
    };

    public static string PlankLook(int seed) => U(seed, 1, 801) < 0.45f ? CityLooks.Tarred : CityLooks.WornPlank;

    public static string LogLook(int seed) => U(seed, 5, 901) < 0.7f ? CityLooks.OldLog : CityLooks.Log;

    public static float Thick(VillageWalling w) => Boards(w) ? 0.12f : 0.5f;

    public const float AFrameUnder = 0.5f, GableWindow = 0.5f;

    public static float DoorAt(SettlementBuilding h) => h.AFrame ? (h.wide - DoorWide) * 0.5f : Mathf.Lerp(0.5f, Mathf.Max(0.5f, h.wide - 1.5f), U(h.seed, 3, 705));

    public static List<(int side, KitOpening o)> Openings(SettlementBuilding h, float doorAt)
    {
        var list = new List<(int, KitOpening)> { (0, new KitOpening(doorAt, DoorWide, DoorHigh)) };
        if (h.AFrame)
        {
            list.Add((1, new KitOpening((h.wide - GableWindow) * 0.5f, GableWindow, 0.45f, Sill + 0.1f)));
            return list;
        }
        float t = Thick(h.walling);
        int seed = h.seed;
        if (!h.chimney)
        {
            if (Boards(h.walling) && h.wide > BigDoorFrom)
            {
                float w = Mathf.Min(h.wide - 1.2f, 2f + 0.8f * U(seed, 11, 705));
                float at = Mathf.Clamp((h.wide - w) * (0.35f + 0.3f * U(seed, 12, 705)), 0.5f, h.wide - w - 0.5f);
                list[0] = (0, new KitOpening(at, w, Mathf.Min(h.eaves - 0.3f, 2f + 0.35f * U(seed, 13, 705))));
                if (h.deep > 4f) list.Add((U(seed, 14, 705) < 0.5f ? 2 : 3, new KitOpening((h.deep - 2f * t) * 0.5f - 0.3f, 0.6f, 0.35f, h.eaves - 0.7f)));
                return list;
            }
            if (h.wide > 4f) list.Add((0, new KitOpening(doorAt > h.wide * 0.5f ? 0.6f : h.wide - 1.1f, 0.45f, 0.4f, 1.3f)));
            return list;
        }
        bool tall = h.eaves > Storey + 1f;
        float window = Window + 0.15f * H(seed, 1, 701);
        var front = new List<float>();
        void Fill(float from, float to)
        {
            float room = to - from;
            if (room < window + 0.2f) return;
            int count = room > 2f * window + 1.6f ? 2 : 1;
            for (int i = 0; i < count; i++) front.Add(from + room * (i + 0.5f) / count - window * 0.5f);
        }
        Fill(0.45f, doorAt - 0.35f);
        Fill(doorAt + DoorWide + 0.35f, h.wide - 0.45f);
        foreach (float x in front)
        {
            list.Add((0, new KitOpening(x, window, WindowHigh, Sill)));
            if (tall) list.Add((0, new KitOpening(x, window * 0.9f, WindowHigh * 0.85f, Storey + Sill * 0.6f)));
        }
        if (tall) list.Add((0, new KitOpening(doorAt + 0.05f, window * 0.9f, WindowHigh * 0.85f, Storey + Sill * 0.6f)));
        if (h.wide > 5f && U(seed, 5, 703) < 0.7f) list.Add((1, new KitOpening(h.wide * (0.3f + 0.4f * U(seed, 6, 703)) - 0.25f, 0.5f, 0.55f, Sill + 0.15f)));
        float end = h.deep - 2f * t;
        list.Add((U(seed, 7, 703) < 0.5f ? 2 : 3, new KitOpening(end * 0.5f - 0.27f, 0.55f, 0.55f, Sill + 0.15f)));
        return list;
    }

    public static KitOpening[] On(List<(int side, KitOpening o)> all, int side) => all.FindAll(p => p.side == side).ConvertAll(p => p.o).ToArray();

    public static Vector2 Corner(SettlementBuilding h) => h.at - h.Across * (h.wide * 0.5f) + h.front * (h.deep * 0.5f);

    public const float PlinthUnderWash = 0.14f, PlinthUnderBoards = 0.45f, StepRise = 0.17f, StepTread = 0.34f, Threshold = 0.13f;

    public static void Scatter(TestGroundScatter s, IEnumerable<SettlementBuilding> houses, Func<float, float, float> height = null)
    {
        foreach (var h in houses)
        {
            if (h.kit != null) continue;
            var below = Below(h, height);
            if (h.walling is VillageWalling.Rubble or VillageWalling.RubbleAndLog) Faces(s, h, below, h.walling == VillageWalling.RubbleAndLog ? Mathf.Min(h.eaves, LogFrom) : h.eaves);
            else Faces(s, h, below, Boards(h.walling) ? PlinthUnderBoards : PlinthUnderWash);
            if (h.roof == CityLooks.Turf) Grass(s, h);
            if (h.chimney || !Boards(h.walling)) Step(s, h, below);
        }
    }

    public const float QuarterPlinthRubble = 0.38f, QuarterPlinthBoards = 0.5f;

    public static SettlementBuilding Of(QuarterHouse h) => new(h.pad.World(new Vector2(0f, -h.pad.deep * 0.5f + FishingQuarter.Apron + h.deep * 0.5f)), -h.pad.Along, h.wide, h.deep, h.pad.floor, h.eaves, h.rise, h.boards ? CityLooks.WornPlank : CityLooks.Rubble, CityLooks.Thatch, false, h.chimney, h.seed);

    public static void Plinths(TestGroundScatter s, IEnumerable<QuarterHouse> houses, Func<float, float, float> height)
    {
        foreach (var q in houses)
        {
            var h = Of(q);
            Faces(s, h, Below(h, height), q.boards ? QuarterPlinthBoards : QuarterPlinthRubble, q.doorAt);
        }
    }

    public static Func<Vector2, float> Below(SettlementBuilding h, Func<float, float, float> height)
    {
        if (height == null) return _ => 0f;
        return local =>
        {
            var w = World(h, new Vector3(local.x, 0f, local.y));
            return height(w.x, w.z) - h.floor;
        };
    }

    public static Vector2 Outside(SettlementBuilding h, int side, float along, float off = 0.15f) => side switch
    {
        0 => new Vector2(along, -off),
        1 => new Vector2(along, h.deep + off),
        2 => new Vector2(-off, along),
        _ => new Vector2(h.wide + off, along),
    };

    public static Vector3 World(SettlementBuilding h, Vector3 local)
    {
        var c = Corner(h);
        return new Vector3(c.x, h.floor, c.y) + Quaternion.Euler(0f, h.Turn, 0f) * local;
    }

    static void Step(TestGroundScatter s, SettlementBuilding h, Func<Vector2, float> below)
    {
        float doorAt = DoorAt(h);
        float mid = doorAt + DoorWide * 0.5f;
        int seed = h.seed;
        float wide = DoorWide + 0.3f + 0.2f * U(seed, 1, 961);
        float sill = Threshold * (0.85f + 0.3f * U(seed, 2, 961));
        float ground = below(new Vector2(mid, -StepTread - 0.2f));
        float top = 0.02f;
        float z = -0.5f * (0.42f + 0.1f * U(seed, 3, 961)) + 0.06f;
        int n = 0;
        while (true)
        {
            float tread = n == 0 ? 0.42f + 0.1f * U(seed, 3, 961) : StepTread * (0.9f + 0.2f * U(seed, n, 963));
            float bottom = Mathf.Max(top - sill - 0.15f, ground - 0.1f);
            float high = top - bottom;
            var c = World(h, new Vector3(mid + 0.04f * H(seed, n, 965), 0f, z));
            float w = wide * (n == 0 ? 1f : 0.9f + 0.15f * U(seed, n, 967));
            s.stones.Add(new TestStone(new Vector3(c.x, h.floor + bottom + high * 0.5f + high * 0.35f, c.z), w, high / w, h.Turn + 3f * H(seed, n, 969), 0.1f + 0.35f * U(seed, n, 971), TestGroundScatter.Shapes + (seed + n) % TestGroundScatter.Slabs, tread, 1.5f * H(seed, n, 973), true));
            n++;
            top -= StepRise * (0.9f + 0.2f * U(seed, n, 975));
            z -= tread * 0.5f + StepTread * 0.5f;
            ground = below(new Vector2(mid, z - StepTread * 0.5f - 0.1f));
            if (top < ground + 0.08f || n > 6) break;
        }
    }

    static void Faces(TestGroundScatter s, SettlementBuilding h, Func<Vector2, float> below, float top, float doorAt = float.NaN)
    {
        bool ownDoor = float.IsNaN(doorAt);
        if (ownDoor) doorAt = DoorAt(h);
        bool full = top >= h.eaves - 0.01f || h.walling == VillageWalling.RubbleAndLog;
        var openings = full ? Openings(h, doorAt) : new List<(int side, KitOpening o)>();
        float t = Thick(h.walling);
        bool gabled = h.roof != CityLooks.Thatch && !h.lean;
        float houseTone = 0.25f * H(h.seed, 9, 911);
        bool rough = h.walling == VillageWalling.Log;
        for (int side = 0; side < 4; side++)
        {
            if (h.AFrame && side >= 2) continue;
            bool alongX = side < 2;
            float length = alongX ? h.wide : h.deep;
            float shift = alongX ? 0f : t;
            var holes = new List<KitOpening>();
            foreach (var (sd, o) in openings) if (sd == side) holes.Add(new KitOpening(o.at + shift, o.wide, o.high, o.sill));
            if (!full && !ownDoor && side == 0) holes.Add(new KitOpening(doorAt, DoorWide, 1f, -0.04f));
            else if (!full)
                foreach (var (sd, o) in Openings(h, doorAt))
                    if (sd == side && o.IsDoor) holes.Add(new KitOpening(o.at + shift, o.wide, 1f, -0.04f));
            bool end = full && !alongX && gabled && h.walling == VillageWalling.Rubble;
            float lowest = 0f;
            for (float a = 0f; a <= length + 0.01f; a += 0.4f) lowest = Mathf.Min(lowest, below(Outside(h, side, Mathf.Min(a, length))));
            float y = lowest - QuarterPieces.Sunk;
            int row = 0;
            while (true)
            {
                float course = (rough ? Mathf.Lerp(0.15f, 0.3f, U(row, h.seed * 4 + side, 921)) : Mathf.Lerp(0.1f, 0.21f, U(row, h.seed * 4 + side, 921))) * (row == 0 ? 1.4f : 1f);
                float ceiling = end ? top + h.rise : top;
                if (ceiling - y < 0.05f) break;
                course = Mathf.Min(course, ceiling - y);
                bool quoinLong = (row + side) % 2 == 0;
                float x = -0.06f, last = length + 0.06f;
                int k = 0;
                while (last - x > 0.01f)
                {
                    int id = row * 211 + k++;
                    bool first = k == 1;
                    float size = first && !rough ? (quoinLong ? 0.55f : 0.28f) : rough ? Mathf.Lerp(0.22f, 0.65f, U(id, h.seed * 4 + side, 923)) : Mathf.Lerp(0.18f, 0.5f, Mathf.Pow(U(id, h.seed * 4 + side, 923), 1.6f));
                    float from = x, to = x + size;
                    if (last - to < 0.15f) to = last;
                    x = to;
                    float lift = end ? h.rise * (1f - Mathf.Abs((from + to) * 0.5f - length * 0.5f) / (length * 0.5f + 0.35f)) : 0f;
                    if (y + course * 0.5f > top + lift - 0.02f) continue;
                    float high = course * (rough ? 0.55f + 0.6f * U(id, h.seed, 925) : 0.62f + 0.38f * U(id, h.seed, 925));
                    if (y + high < below(Outside(h, side, Mathf.Clamp((from + to) * 0.5f, 0f, length))) - 0.12f) continue;
                    Cut(s, h, side, holes, from, to, y + (rough ? 0.05f * H(id, h.seed, 933) : 0f), high, row == 0, id, houseTone, length, t, rough);
                }
                y += course;
                row++;
            }
            Lintels(s, h, full, t, houseTone, side, length, holes);
        }
    }

    static void Lintels(TestGroundScatter s, SettlementBuilding h, bool full, float t, float houseTone, int side, float length, List<KitOpening> holes)
    {
        if (full)
            foreach (var o in holes)
            {
                float lintel = o.sill + o.high;
                Stone(s, h, side, o.at - 0.18f, o.at + o.wide + 0.18f, lintel, 0.2f, 0.06f, 0.4f, 0.75f + 0.2f * houseTone);
                if (!o.IsDoor) Stone(s, h, side, o.at - 0.06f, o.at + o.wide + 0.06f, o.sill - 0.08f, 0.08f, 0.09f, 0.3f, 0.8f);
            }
    }

    public const float RoughWobble = 9f, RoughTilt = 6f;


    static void Cut(TestGroundScatter s, SettlementBuilding h, int side, List<KitOpening> holes, float from, float to, float y, float high, bool foot, int id, float houseTone, float length, float t, bool rough = false)
    {
        var pieces = new List<(float, float)> { (from, to) };
        foreach (var o in holes)
        {
            float lo = o.sill, hi = o.sill + o.high + 0.2f;
            if (y + high <= lo + 0.02f || y >= hi - 0.02f) continue;
            var next = new List<(float, float)>();
            foreach (var (a, b) in pieces)
            {
                if (b <= o.at || a >= o.at + o.wide) { next.Add((a, b)); continue; }
                if (a < o.at) next.Add((a, o.at));
                if (b > o.at + o.wide) next.Add((o.at + o.wide, b));
            }
            pieces = next;
        }
        float tone = Mathf.Clamp01(U(id, h.seed * 4 + side, 927) * 0.75f + houseTone);
        float proud = (rough ? 0.03f + 0.1f * U(id, h.seed, 929) : 0.035f + 0.02f * U(id, h.seed, 929)) + (foot ? 0.08f : 0f);
        foreach (var (a, b) in pieces)
            if (b - a > 0.07f) Stone(s, h, side, a, b, y, high, proud, foot ? 0.34f : rough ? 0.3f : 0.2f, tone, rough ? RoughWobble : 2.5f, rough ? RoughTilt * H(id, h.seed, 937) : 0f, rough);
    }

    static void Stone(TestGroundScatter s, SettlementBuilding h, int side, float from, float to, float y, float high, float proud, float depth, float tone, float wobble = 2.5f, float tilt = 0f, bool dark = false)
    {
        float mid = (from + to) * 0.5f;
        float into = depth * 0.5f - proud;
        Vector3 local = side switch
        {
            0 => new Vector3(mid, 0f, into),
            1 => new Vector3(mid, 0f, h.deep - into),
            2 => new Vector3(into, 0f, mid),
            _ => new Vector3(h.wide - into, 0f, mid),
        };
        local.y = y + high * 0.5f;
        var w = World(h, local);
        float turn = h.Turn + (side < 2 ? 0f : -90f) + wobble * H((int)(mid * 97f), side, 931);
        s.stones.Add(new TestStone(new Vector3(w.x, w.y + high * 0.35f, w.z), (to - from) * 0.97f, high / Mathf.Max(0.05f, (to - from) * 0.97f), turn, tone, TestGroundScatter.Shapes + Mathf.Abs((int)(mid * 31f) + side) % TestGroundScatter.Slabs, depth, tilt, true, dark));
    }

    public const float TurfTufts = 0.6f;

    static void Grass(TestGroundScatter s, SettlementBuilding h)
    {
        float ridgeLong = h.AFrame ? h.deep : h.wide, across = h.AFrame ? h.wide : h.deep;
        float half = across * 0.5f, span = half + CottageRoof.Eave;
        float over = (GabledThatch.Body + 0.01f) / Mathf.Cos(CottageRoof.Pitch(across, h.rise));
        int n = 0;
        for (float x = -0.2f; x < ridgeLong + 0.2f; x += 0.42f)
            for (float d = 0.1f; d < span - 0.1f; d += 0.42f)
                for (int side = -1; side <= 1; side += 2)
                {
                    n++;
                    float u = U(n, h.seed, 941), v = U(n, h.seed, 943);
                    if (u < TurfTufts) continue;
                    float along = x + 0.3f * H(n, h.seed, 945), down = d + 0.3f * H(n, h.seed, 947);
                    float z = across * 0.5f + side * (span - down);
                    float y = h.eaves + h.rise * (1f - (span - down) / half) + over;
                    var w = World(h, h.AFrame ? new Vector3(h.wide - z, y, along) : new Vector3(along, y, z));
                    var kind = v < 0.08f ? TestTuftKind.Fern : TestTuftKind.Tussock;
                    s.tufts.Add(new TestTuft(w, 0.3f + 0.35f * v, 0.18f + 0.3f * u, 360f * u, 0.15f + 0.75f * v, kind));
                }
    }
}
