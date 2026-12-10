using System;
using System.Collections.Generic;
using UnityEngine;

// A village plan as the test grounds draw it (C145, the cloud's five village plans): what any plan gives (its pads levelled by the earthwork (a pad a house covers held by the house's own walls, Worked), its houses, its bounds (a gateway cut wherever a way crosses one, its gaps kept in gates and hung with posts: the user's rule of 2026-12-10, Gated), its worn ways, its boats, racks and things, its spoil heaps tipped on the ground under it, SpoilGround) in one shape, each plan's own adapter filling it; then the ground worked under it (WorkedGround: its pads cut and filled, its ways trodden) and its pieces built in the building kit's plain parts (QuarterPieces).
public readonly struct VillageHouse
{
    public readonly Vector2 at, front;
    public readonly float wide, deep, floor, eaves, rise;
    public readonly string wall, roof;
    public readonly bool lean, chimney;
    public readonly int seed;
    public readonly VillageWalling walling;

    public VillageHouse(Vector2 at, Vector2 front, float wide, float deep, float floor, float eaves, float rise, string wall, string roof, bool lean, bool chimney, int seed, VillageWalling? walling = null)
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
    }

    public float Turn => FishingQuarter.Bearing(-front);

    public bool AFrame => eaves < CottageDress.AFrameUnder;

    public VillageHouse WithEaves(float to) => new(at, front, wide, deep, floor, to, rise, wall, roof, lean, chimney, seed, walling);

    public Vector2 Across => new(-front.y, front.x);
}

public sealed class VillageDrawing
{
    public readonly List<EarthPad> pads = new();
    public readonly List<VillageHouse> houses = new();
    public readonly List<(Vector2[] line, VillageBound kind)> bounds = new();
    public readonly List<(Vector2 at, Vector2 along, float half, VillageBound kind)> gates = new();
    public readonly List<(Vector2[] line, float half)> ways = new();
    public readonly List<(Vector2 at, float heading, bool over)> boats = new();
    public readonly List<(Vector2 from, Vector2 to)> racks = new();
    public readonly List<(QuarterThing kind, Vector2 at, float turn)> things = new();
    public readonly List<(Vector2[] outline, float high)> heaps = new();

    public const float HouseCovers = 0.85f, EavesMatchMost = 0.8f;

    public VillageDrawing JoinEaves()
    {
        for (int pass = 0; pass < 3; pass++)
            for (int i = 0; i < houses.Count; i++)
            {
                if (houses[i].lean || houses[i].AFrame) continue;
                foreach (int j in QuarterPieces.Joined(Building(houses[i]), houses.ConvertAll(Building)))
                {
                    var o = houses[j];
                    if (o.lean || o.AFrame) continue;
                    float up = o.floor + o.eaves - houses[i].floor - houses[i].eaves;
                    if (up > 0.01f && up < EavesMatchMost) houses[i] = houses[i].WithEaves(houses[i].eaves + up);
                }
            }
        return this;
    }

    static SettlementBuilding Building(VillageHouse h) => new(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, default, h.walling);

    public const float GateClear = 0.4f, GateLeast = 0.5f, GateSlantMost = 0.7f, PieceLeast = 0.3f;

    public VillageDrawing Gated()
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
            bool held = houses.Exists(h => p.Holds(h.at) && h.wide * h.deep >= HouseCovers * p.wide * p.deep);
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
