using System;
using System.Collections.Generic;
using UnityEngine;

// A settlement's plan, the one plain plan every maker gives (D56, C163): its pads levelled by the earthwork (a pad a building covers held by the building's own walls, Worked), its buildings each with its household and trade (SettlementHousehold: what the building is used for, its name, whether people live in it, their trade and standing), its bounds (a gateway cut wherever a way crosses one, its gaps kept in gates and hung with posts: the user's rule of 2026-12-10, Gated), its worn ways, its boats, racks and things, its spoil heaps tipped on the ground under it (SpoilGround); then the ground worked under it on a test ground (VillageGround, WorkedGround: its pads cut and filled, its ways trodden) and its pieces built in the building kit's plain parts (QuarterPieces); a plan that stands over water or mud gives its boardwalks as decks, each walked at its own level (DeckAt).
public enum VillageBound { Rails, Wattle, Paling, DryStone, HedgeBank }

public readonly struct SettlementHousehold
{
    public readonly string use, name;
    public readonly bool lived;
    public readonly CottageTrade trade;
    public readonly Standing standing;
    public readonly int people;

    public SettlementHousehold(string use, string name, bool lived, CottageTrade trade, Standing standing, int people = 0)
    {
        this.people = people;
        this.use = use;
        this.name = name;
        this.lived = lived;
        this.trade = trade;
        this.standing = standing;
    }
}

public readonly struct SettlementBuilding
{
    public readonly Vector2 at, front;
    public readonly float wide, deep, floor, eaves, rise;
    public readonly string wall, roof;
    public readonly bool lean, chimney;
    public readonly int seed;
    public readonly VillageWalling walling;
    public readonly SettlementHousehold household;
    public readonly string kit;
    public readonly bool mirrored, sideOn;
    public readonly float doorOff, porch;

    public SettlementBuilding(Vector2 at, Vector2 front, float wide, float deep, float floor, float eaves, float rise, string wall, string roof, bool lean, bool chimney, int seed, SettlementHousehold household = default, VillageWalling? walling = null, string kit = null, bool mirrored = false, bool sideOn = false, float doorOff = 0f, float porch = 0f)
    {
        this.walling = walling ?? (wall == CityLooks.WornPlank ? VillageWalling.Plank : wall == CityLooks.Log ? VillageWalling.Log : VillageWalling.Rubble);
        this.at = at;
        this.front = front.normalized;
        this.wide = wide;
        this.deep = deep;
        this.floor = floor;
        this.eaves = eaves;
        this.rise = rise;
        this.wall = wall;
        this.roof = roof;
        this.lean = lean;
        this.chimney = chimney;
        this.seed = seed;
        this.household = household;
        this.kit = kit;
        this.mirrored = mirrored;
        this.sideOn = sideOn;
        this.doorOff = doorOff;
        this.porch = porch;
    }

    public float Turn => FishingQuarter.Bearing(-front);

    public bool AFrame => eaves < CottageDress.AFrameUnder;

    public SettlementBuilding WithEaves(float to) => new(at, front, wide, deep, floor, to, rise, wall, roof, lean, chimney, seed, household, walling, kit, mirrored, sideOn, doorOff, porch);

    public Vector2 Across => new(-front.y, front.x);
}

public sealed class SettlementPlan
{
    public readonly string key;
    public readonly List<EarthPad> pads = new();
    public readonly List<SettlementBuilding> buildings = new();
    public readonly List<(Vector2[] line, VillageBound kind)> bounds = new();
    public readonly List<(Vector2 at, Vector2 along, float half, VillageBound kind)> gates = new();
    public readonly List<(Vector2[] line, float half)> ways = new();
    public readonly List<(Vector2 at, float heading, bool over)> boats = new();
    public readonly List<(Vector2 from, Vector2 to)> racks = new();
    public readonly List<(QuarterThing kind, Vector2 at, float turn)> things = new();
    public readonly List<(Vector2[] outline, float high)> heaps = new();
    public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> pieces = new();
    public readonly List<(Vector2[] line, float half, float[] level)> decks = new();
    public Func<SettlementBuilding, Func<Vector2, float>, KitRecipe> makes = SettlementKinds.Make;

    public KitRecipe Make(SettlementBuilding b, Func<Vector2, float> below = null) => makes(b, below);

    public SettlementPlan(string key) => this.key = key;

    public float DeckAt(Vector2 p, float past = 0f)
    {
        float top = float.NegativeInfinity;
        foreach (var (line, half, level) in decks)
            for (int i = 1; i < line.Length; i++)
            {
                var ab = line[i] - line[i - 1];
                float t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
                if (Vector2.Distance(p, line[i - 1] + ab * t) <= half + past) top = Mathf.Max(top, Mathf.Lerp(level[i - 1], level[i], t));
            }
        return top;
    }

    public const float HouseCovers = 0.85f, EavesMatchMost = 0.8f;

    public SettlementPlan JoinEaves()
    {
        for (int pass = 0; pass < 3; pass++)
            for (int i = 0; i < buildings.Count; i++)
            {
                if (buildings[i].lean || buildings[i].AFrame) continue;
                foreach (int j in QuarterPieces.Joined(buildings[i], buildings))
                {
                    var o = buildings[j];
                    if (o.lean || o.AFrame) continue;
                    float up = o.floor + o.eaves - buildings[i].floor - buildings[i].eaves;
                    if (up > 0.01f && up < EavesMatchMost) buildings[i] = buildings[i].WithEaves(buildings[i].eaves + up);
                }
            }
        return this;
    }

    public const float GateClear = 0.4f, GateLeast = 0.5f, GateSlantMost = 0.7f, PieceLeast = 0.3f;

    public SettlementPlan Gated()
    {
        var kept = new List<(Vector2[] line, VillageBound kind)>();
        foreach (var (line, kind) in bounds)
        {
            var run = new List<Vector2> { line[0] };
            void Close()
            {
                float l = 0f;
                for (int k = 1; k < run.Count; k++) l += Vector2.Distance(run[k - 1], run[k]);
                if (run.Count > 1 && l >= PieceLeast) kept.Add((run.ToArray(), kind));
            }
            for (int i = 1; i < line.Length; i++)
            {
                var a = line[i - 1];
                var b = line[i];
                float length = Vector2.Distance(a, b);
                if (length < 1e-4f) continue;
                var along = (b - a) / length;
                var gaps = new List<(float from, float to)>();
                foreach (var (way, half) in ways)
                {
                    var walked = WaysThroughWalls.Walked(way);
                    for (int k = 1; k < walked.Count; k++)
                    {
                        if (!WaysThroughWalls.Crosses(walked[k - 1], walked[k], a, b, out var at)) continue;
                        var step = (walked[k] - walked[k - 1]).normalized;
                        float sin = Mathf.Abs(along.x * step.y - along.y * step.x);
                        float least = Mathf.Max(GateLeast, half + GateClear);
                        float open = Mathf.Min(least / Mathf.Max(0.35f, sin), least + GateSlantMost);
                        float mid = Vector2.Dot(at - a, along);
                        gaps.Add((mid - open, mid + open));
                        gates.Add((at, along, open, kind));
                    }
                }
                gaps.Sort((x, y) => x.from.CompareTo(y.from));
                float cursor = 0f;
                foreach (var (lo, hi) in gaps)
                {
                    if (hi <= cursor) continue;
                    if (lo > cursor) run.Add(a + along * Mathf.Min(lo, length));
                    Close();
                    cursor = Mathf.Clamp(hi, cursor, length);
                    run = new List<Vector2> { a + along * cursor };
                }
                if (cursor < length) run.Add(b);
            }
            Close();
        }
        bounds.Clear();
        bounds.AddRange(kept);
        return this;
    }

    public IEnumerable<EarthPad> Worked()
    {
        foreach (var p in pads)
        {
            bool held = buildings.Exists(h => p.Holds(h.at) && h.wide * h.deep >= HouseCovers * p.wide * p.deep);
            yield return held ? new EarthPad(p.centre, p.wide, p.deep, p.turn, p.floor, p.bare, true) : p;
        }
    }

    public static EarthPad Pad(Vector2[] corners, float floor, float bare)
    {
        var centre = (corners[0] + corners[1] + corners[2] + corners[3]) * 0.25f;
        var wideWay = corners[1] - corners[0];
        var deepWay = corners[3] - corners[0];
        return new EarthPad(centre, wideWay.magnitude, deepWay.magnitude, FishingQuarter.Bearing(deepWay), floor, bare);
    }

    public static EarthPad Pad(Vector2 centre, Vector2 front, float wide, float deep, float floor, float bare) => new(centre, wide, deep, FishingQuarter.Bearing(front), floor, bare);
}

public sealed class WornLines
{
    const float Cell = 0.25f, Spread = 3f;
    readonly float[] near;
    readonly Vector2 from;
    readonly int wide, deep;

    public WornLines(IEnumerable<(Vector2[] line, float half)> lines)
    {
        var list = new List<(Vector2[] line, float half)>(lines);
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var (line, half) in list)
            foreach (var p in line)
            {
                lo = Vector2.Min(lo, p - Vector2.one * (half + Spread));
                hi = Vector2.Max(hi, p + Vector2.one * (half + Spread));
            }
        if (list.Count == 0) return;
        from = lo;
        wide = Mathf.CeilToInt((hi.x - lo.x) / Cell);
        deep = Mathf.CeilToInt((hi.y - lo.y) / Cell);
        near = new float[wide * deep];
        for (int k = 0; k < near.Length; k++) near[k] = Spread;
        foreach (var (line, half) in list)
            for (int k = 1; k < line.Length; k++) Stamp(line[k - 1], line[k], half);
    }

    void Stamp(Vector2 a, Vector2 b, float half)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - Spread - half - from.x) / Cell));
        int i1 = Mathf.Min(wide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + Spread + half - from.x) / Cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - Spread - half - from.y) / Cell));
        int j1 = Mathf.Min(deep - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + Spread + half - from.y) / Cell));
        var ab = b - a;
        float ll = Mathf.Max(ab.sqrMagnitude, 1e-4f);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var p = from + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ll);
                float d = Mathf.Max(0f, Vector2.Distance(p, a + ab * t) - half);
                int k = j * wide + i;
                if (d < near[k]) near[k] = d;
            }
    }

    public float Past(float x, float z)
    {
        if (near == null) return Spread;
        int i = Mathf.FloorToInt((x - from.x) / Cell), j = Mathf.FloorToInt((z - from.y) / Cell);
        return i < 0 || j < 0 || i >= wide || j >= deep ? Spread : near[j * wide + i];
    }

    public float Worn(float x, float z)
    {
        float past = Past(x, z);
        return past >= Spread ? 0f : 0.9f * (1f - Mathf.Clamp01((past - 0.2f - 0.45f * TestGround.Noise(x / 2f, z / 2f, 491)) / 0.9f));
    }
}

public static class VillageGround
{
    public static WorkedGround Make(ITestGround ground, Func<SettlementPlan> plan, string key, bool dryStone = true)
    {
        SettlementPlan drawn = null;
        WornLines worn = null;
        SettlementPlan Drawn() => drawn ??= plan();
        return new WorkedGround(key, new SpoilGround(ground, () => Drawn().heaps), g => Drawn().Worked(), (x, z) => (worn ??= new WornLines(Drawn().ways)).Worn(x, z), (g, h) => QuarterPieces.Village(Drawn(), h, key), null, g => Footings(Drawn()), h => Laid(Drawn(), h), g => Floors(Drawn()), () => Ways(key), () => Drawn().ways, dryStone);
    }

    static TestGroundScatter Laid(SettlementPlan v, Func<float, float, float> height)
    {
        var s = FieldWalls.Scatter(v.bounds, height);
        CottageDress.Scatter(s, v.buildings, height);
        return s;
    }

    public static IEnumerable<Vector2[]> Ways(string key)
    {
        foreach (var l in CottageInteriors.Of(key))
            foreach (var w in ThingPieces.Ways(l)) yield return w;
    }

    public static IEnumerable<(Vector2[] line, float floor)> Floors(SettlementPlan v)
    {
        foreach (var h in v.buildings)
        {
            var a = h.Across * (h.wide * 0.5f);
            var f = h.front * (h.deep * 0.5f);
            yield return (new[] { h.at - a - f, h.at + a - f, h.at + a + f, h.at - a + f }, h.floor);
        }
    }

    public static IEnumerable<(Vector2[] line, bool stone, bool closed)> Footings(SettlementPlan v)
    {
        foreach (var h in v.buildings)
        {
            var a = h.Across * (h.wide * 0.5f);
            var f = h.front * (h.deep * 0.5f);
            yield return (new[] { h.at - a - f, h.at + a - f, h.at + a + f, h.at - a + f }, !CottageDress.Boards(h.walling), true);
        }
        foreach (var (line, kind) in v.bounds) yield return (line, FieldWalls.Laid(kind), false);
    }
}
