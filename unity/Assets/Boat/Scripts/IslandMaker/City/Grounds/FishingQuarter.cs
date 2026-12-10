using System.Collections.Generic;
using UnityEngine;

// The valley's poor fishing quarter (C145, the user 2026-12-08: "river, road, homes", in a plain look; the brief, village-brief.md): on the strip between the river's north bank and the hill. A road follows the river's curve a few metres above the water's dry edge, levelled across on its own pads. Cramped plots face it in a row, and two more rows climb the hill behind on earthwork terraces, each house's pad cut and filled to its floor; a lane every few plots runs up between them. Fences front the road and part the front gardens. Between road and water: boats drawn up on the bank, some turned over, net racks hung with nets, a landing stage. A small green for children by the road, open grass with a swing and benches. Every choice is a fixed hash of its number, never a seed; its road and lanes climb the pads' retaining walls by flights of steps (Climbs, C149).
public enum QuarterThing { Woodpile, Barrel, Crate, Basket, Table, Bench, Pot, Coil, Oars }

public readonly struct QuarterHouse
{
    public readonly EarthPad pad;
    public readonly float wide, deep, eaves, rise, doorAt;
    public readonly bool boards, chimney;
    public readonly int row, seed;

    public QuarterHouse(EarthPad pad, float wide, float deep, float eaves, float rise, float doorAt, bool boards, bool chimney, int row, int seed)
    {
        this.pad = pad;
        this.wide = wide;
        this.deep = deep;
        this.eaves = eaves;
        this.rise = rise;
        this.doorAt = doorAt;
        this.boards = boards;
        this.chimney = chimney;
        this.row = row;
        this.seed = seed;
    }

    public Vector2 Door => pad.World(new Vector2(-wide * 0.5f + doorAt + 0.45f, -pad.deep * 0.5f + FishingQuarter.Apron));
}

public sealed class QuarterPlan
{
    public readonly List<Vector2> road = new();
    public readonly List<float> roadFloor = new();
    public readonly List<EarthPad> pads = new();
    public readonly List<QuarterHouse> houses = new();
    public readonly List<Vector2[]> fences = new();
    public readonly List<bool> wattle = new();
    public readonly List<(Vector2 at, float heading, bool over)> boats = new();
    public readonly List<(Vector2 from, Vector2 to)> racks = new();
    public readonly List<(QuarterThing kind, Vector2 at, float turn)> things = new();
    public readonly List<Vector2[]> lanes = new();
    public Vector2 green;
    public float greenTurn;
    public (Vector2 from, Vector2 to) landing;
}

public static class FishingQuarter
{
    public const string Key = "valley-quarter";
    public const float RoadFrom = 132f, RoadTo = 344f, RoadWide = 4f, FromDryEdge = 8f, Verge = 1.4f, Apron = 1.6f, RowGap = 2.6f, GreenLong = 24f, GreenAt = 0.62f, LaneWide = 2.4f, RowPitch = 9.4f;
    public const int Rows = 6;

    public static WorkedGround Make()
    {
        var ground = new RiverValleyGround();
        return new(Key, ground, g => Plan(g).pads, Worn, (g, h) => QuarterPieces.Built(Plan(g), h), g => QuarterPieces.Trees(Plan(g), g.Height), g => Footings(Plan(g)), h => Plinths(Plan(ground), h), g => Floors(Plan(g)), () => VillageGround.Ways(Key), () => Climbs(Plan(ground)));
    }

    public static IEnumerable<(Vector2[] line, float half)> Climbs(QuarterPlan plan)
    {
        yield return (plan.road.ToArray(), RoadWide * 0.5f);
        foreach (var lane in plan.lanes) yield return (lane, LaneWide * 0.5f);
    }

    static TestGroundScatter Plinths(QuarterPlan plan, System.Func<float, float, float> height)
    {
        var s = new TestGroundScatter();
        CottageDress.Plinths(s, plan.houses, height);
        return s;
    }

    public static IEnumerable<(Vector2[] line, float floor)> Floors(QuarterPlan plan)
    {
        foreach (var h in plan.houses)
        {
            float front = -h.pad.deep * 0.5f + Apron;
            yield return (new[] { h.pad.World(new Vector2(-h.wide * 0.5f, front)), h.pad.World(new Vector2(h.wide * 0.5f, front)), h.pad.World(new Vector2(h.wide * 0.5f, front + h.deep)), h.pad.World(new Vector2(-h.wide * 0.5f, front + h.deep)) }, h.pad.floor);
        }
    }

    public static IEnumerable<(Vector2[] line, bool stone, bool closed)> Footings(QuarterPlan plan)
    {
        foreach (var h in plan.houses)
        {
            float front = -h.pad.deep * 0.5f + Apron;
            var foot = new[] { h.pad.World(new Vector2(-h.wide * 0.5f, front)), h.pad.World(new Vector2(h.wide * 0.5f, front)), h.pad.World(new Vector2(h.wide * 0.5f, front + h.deep)), h.pad.World(new Vector2(-h.wide * 0.5f, front + h.deep)) };
            yield return (foot, !h.boards, true);
        }
        foreach (var f in plan.fences) yield return (f, false, false);
    }

    static QuarterPlan made;

    public static QuarterPlan Plan(ITestGround g) => made ??= Lay(g);

    static float U(int i, int salt) => 0.5f + 0.5f * TestGround.Hash(i, 17, salt);

    static float RiverZ(float x)
    {
        var line = TestGround.RiverLine;
        for (int i = 1; i < line.Length; i++)
            if (line[i].x >= x && line[i - 1].x <= x) return Mathf.Lerp(line[i - 1].y, line[i].y, (x - line[i - 1].x) / (line[i].x - line[i - 1].x));
        return 200f;
    }

    public static QuarterPlan Lay(ITestGround g)
    {
        var plan = new QuarterPlan();
        var raw = new List<Vector2>();
        for (float x = RoadFrom; x <= RoadTo; x += 3f)
        {
            float z = RiverZ(x);
            while (z < 300f && (g.Height(x, z) < g.Water + 0.5f || TestGround.FromRiver(x, z) < TestGround.HalfAt(TestGround.RiverAt(x, z).along) + 1f)) z += 0.25f;
            raw.Add(new Vector2(x, z + FromDryEdge));
        }
        for (int pass = 0; pass < 4; pass++)
            for (int i = 1; i < raw.Count - 1; i++) raw[i] = (raw[i - 1] + raw[i] * 2f + raw[i + 1]) * 0.25f;
        float along = 0f;
        plan.road.Add(raw[0]);
        for (int i = 1; i < raw.Count; i++)
        {
            float d = Vector2.Distance(raw[i - 1], raw[i]);
            for (float s = 2f - along; s <= d; s += 2f) plan.road.Add(Vector2.Lerp(raw[i - 1], raw[i], s / d));
            along = (along + d) % 2f;
        }
        var heights = new float[plan.road.Count];
        for (int i = 0; i < heights.Length; i++) heights[i] = g.Height(plan.road[i].x, plan.road[i].y);
        for (int i = 0; i < heights.Length; i++)
        {
            float sum = 0f;
            int n = 0;
            for (int k = Mathf.Max(0, i - 4); k <= Mathf.Min(heights.Length - 1, i + 4); k++, n++) sum += heights[k];
            plan.roadFloor.Add(sum / n);
        }
        for (int i = 0; i < plan.road.Count - 1; i++)
        {
            var a = plan.road[i];
            var b = plan.road[i + 1];
            var dir = (b - a).normalized;
            var north = new Vector2(-dir.y, dir.x);
            plan.pads.Add(new EarthPad((a + b) * 0.5f, Vector2.Distance(a, b) + 0.6f, RoadWide, Bearing(north), (plan.roadFloor[i] + plan.roadFloor[i + 1]) * 0.5f, 0.1f));
        }
        float length = (plan.road.Count - 1) * 2f;
        float greenFrom = length * GreenAt;
        Houses(g, plan, length, greenFrom);
        Waterside(g, plan, length, greenFrom);
        return plan;
    }

    public static float Bearing(Vector2 dir) => Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;

    public static Vector2 RoadAt(QuarterPlan plan, float s, out Vector2 dir, out float floor)
    {
        float f = Mathf.Clamp(s / 2f, 0f, plan.road.Count - 1.001f);
        int i = Mathf.FloorToInt(f);
        dir = (plan.road[i + 1] - plan.road[i]).normalized;
        floor = Mathf.Lerp(plan.roadFloor[i], plan.roadFloor[i + 1], f - i);
        return Vector2.Lerp(plan.road[i], plan.road[i + 1], f - i);
    }

    static void Houses(ITestGround g, QuarterPlan plan, float length, float greenFrom)
    {
        var laneAt = new List<float>();
        for (float l = 18f + 8f * U(0, 399); l < length - 10f; l += 30f + 10f * U((int)l, 399)) laneAt.Add(l);
        int seed = 0;
        for (int row = 0; row < Rows; row++)
        {
            float s = 2f + 3.1f * row * U(row, 397);
            int plot = 0;
            while (s < length - 6f)
            {
                plot++;
                seed++;
                float plotWide = 6f + 2.6f * U(seed, 401);
                bool lane = laneAt.Exists(l => s < l + LaneWide * 0.5f + 0.4f && s + plotWide > l - LaneWide * 0.5f - 0.4f);
                bool green = row < 2 && s + plotWide > greenFrom && s < greenFrom + GreenLong;
                if (lane || green)
                {
                    s += lane ? 2.2f : 3f;
                    continue;
                }
                float wide = Mathf.Min(plotWide - 0.9f - 0.8f * U(seed, 403), 4.6f + 2.2f * U(seed, 405));
                float deep = 4.6f + 1.8f * U(seed, 407);
                float side = (plotWide - wide) * (U(seed, 409) - 0.5f) * 0.8f;
                var at = RoadAt(plan, s + plotWide * 0.5f + side, out var dir, out float roadFloor);
                var north = new Vector2(-dir.y, dir.x);
                float padDeep = deep + Apron;
                float outRow = RoadWide * 0.5f + Verge + padDeep * 0.5f + row * (RowPitch + 1.6f * TestGround.Hash(seed, 7, 413));
                var centre = at + north * outRow;
                float turn = Bearing(north);
                if (row > 0) turn = Mathf.LerpAngle(turn, ValleyEarthwork.Uphill(g, centre), 0.5f) + 6f * TestGround.Hash(seed, 5, 415);
                var pad = new EarthPad(centre, wide + 0.6f, padDeep, turn, 0f, 0.85f);
                float floor = row == 0 ? roadFloor + 0.12f : GroundWorks.Balanced(g.Height, centre, pad.Along, pad.wide, pad.deep);
                if (MostCut(g, pad, floor) > 3.6f || plan.pads.Exists(o => o.floor > 0f && Vector2.Distance(o.centre, centre) < (o.wide + pad.wide) * 0.5f + 1.6f && Mathf.Abs(Vector2.Dot(o.centre - centre, north)) < (o.deep + pad.deep) * 0.5f + 1.6f && o.deep > RoadWide + 0.1f))
                {
                    s += plotWide;
                    continue;
                }
                pad = new EarthPad(centre, wide + 0.6f, padDeep, turn, floor, row == 0 ? 0.9f : 0.75f);
                plan.pads.Add(pad);
                float eaves = 2.2f + 0.5f * U(seed, 417);
                bool boards = U(seed, 419) < 0.3f;
                float doorAt = Mathf.Lerp(0.6f, wide - 1.6f, U(seed, 421));
                var house = new QuarterHouse(pad, wide, deep, eaves, 2.1f + 0.6f * U(seed, 423), doorAt, boards, U(seed, 425) < 0.7f, row, seed);
                plan.houses.Add(house);
                Dress(plan, house);
                if (row == 0) Fence(plan, at, dir, north, s, plotWide, house, seed);
                else plan.lanes.Add(new[] { house.Door - pad.Along * 0.2f, house.Door - pad.Along * (1.4f + 0.8f * U(seed, 427)) });
                s += plotWide;
            }
        }
        foreach (float l in laneAt)
        {
            var at = RoadAt(plan, l, out var dir, out _);
            var north = new Vector2(-dir.y, dir.x);
            var line = new List<Vector2>();
            for (float d = RoadWide * 0.5f; d < RoadWide + Rows * RowPitch; d += 2f) line.Add(at + north * d + dir * (0.8f * Mathf.Sin(d / 5f + l)));
            plan.lanes.Add(line.ToArray());
        }
    }

    static float MostCut(ITestGround g, EarthPad pad, float floor)
    {
        float most = 0f;
        for (float a = -0.5f; a <= 0.5f; a += 0.25f)
            for (float b = -0.5f; b <= 0.5f; b += 0.25f)
            {
                var p = pad.World(new Vector2(a * pad.wide, b * pad.deep));
                most = Mathf.Max(most, Mathf.Abs(g.Height(p.x, p.y) - floor));
            }
        return most;
    }

    static void Fence(QuarterPlan plan, Vector2 at, Vector2 dir, Vector2 north, float s, float plotWide, QuarterHouse house, int seed)
    {
        var front = at - dir * (plotWide * 0.5f) + north * (RoadWide * 0.5f + 0.7f);
        var door = Vector2.Dot(house.Door - front, dir);
        float gate = 1.1f;
        var a = front;
        var b = front + dir * Mathf.Max(0.3f, door - gate * 0.5f);
        var c = front + dir * Mathf.Min(plotWide - 0.3f, door + gate * 0.5f);
        var d = front + dir * plotWide;
        bool wattle = U(seed, 431) < 0.45f;
        if (U(seed, 433) > 0.15f) { plan.fences.Add(new[] { a, b }); plan.wattle.Add(wattle); }
        if (U(seed, 435) > 0.15f) { plan.fences.Add(new[] { c, d }); plan.wattle.Add(wattle); }
        if (U(seed, 437) < 0.6f)
        {
            float back = Vector2.Dot(house.pad.centre - front, north) - house.pad.deep * 0.5f + FishingQuarter.Apron * 0.3f;
            plan.fences.Add(new[] { d, d + north * Mathf.Max(0.8f, back) });
            plan.wattle.Add(!wattle);
        }
        var path = new List<Vector2>();
        for (float t = 0f; t <= 1f; t += 0.2f) path.Add(Vector2.Lerp(front + dir * door - north * 0.8f, house.Door, t));
        plan.lanes.Add(path.ToArray());
    }

    static void Dress(QuarterPlan plan, QuarterHouse h)
    {
        var p = h.pad;
        float y0 = -p.deep * 0.5f + 0.5f;
        int k = 0;
        void Put(QuarterThing kind, float x, float z, float turn)
        {
            plan.things.Add((kind, p.World(new Vector2(x, z)), p.turn + turn));
            k++;
        }
        float left = -h.wide * 0.5f, right = h.wide * 0.5f;
        float door = left + h.doorAt + 0.45f;
        if (U(h.seed, 441) < 0.55f) Put(QuarterThing.Woodpile, right - 0.7f, y0 + 0.5f, 90f * Mathf.Round(U(h.seed, 443)));
        if (U(h.seed, 445) < 0.6f) Put(QuarterThing.Barrel, door < 0f ? right - 0.4f : left + 0.45f, y0 + 0.9f, 0f);
        if (U(h.seed, 447) < 0.4f) Put(QuarterThing.Crate, door + 1.3f, y0 + 0.4f, 20f * TestGround.Hash(h.seed, 9, 449));
        if (U(h.seed, 451) < 0.5f) Put(QuarterThing.Basket, door - 1.1f, y0 + 0.3f, 0f);
        if (U(h.seed, 453) < 0.3f) Put(QuarterThing.Table, door + (door < 0f ? 2.2f : -2.2f), y0 + 0.2f, 0f);
        if (U(h.seed, 455) < 0.35f) Put(QuarterThing.Bench, door + (door < 0f ? 1.4f : -1.5f), y0 + 1.05f, 0f);
        if (U(h.seed, 457) < 0.3f) Put(QuarterThing.Pot, left + 0.5f, y0 + 0.2f, 40f * U(h.seed, 459));
        if (U(h.seed, 461) < 0.25f) Put(QuarterThing.Coil, right - 1.6f, y0 + 0.2f, 0f);
    }

    static void Waterside(ITestGround g, QuarterPlan plan, float length, float greenFrom)
    {
        int n = 0;
        for (float s = 6f; s < length - 6f; s += 7f + 6f * U(n, 471))
        {
            n++;
            var at = RoadAt(plan, s, out var dir, out _);
            var north = new Vector2(-dir.y, dir.x);
            float kind = U(n, 473);
            if (kind < 0.55f)
            {
                var p = at - north * (RoadWide * 0.5f + 3.2f + 2.5f * U(n, 475));
                if (g.Height(p.x, p.y) < g.Water + 0.15f) p += north * 1.5f;
                plan.boats.Add((p, Bearing(north) + 35f * TestGround.Hash(n, 1, 477), U(n, 479) < 0.25f));
                if (U(n, 481) < 0.6f) plan.things.Add((U(n, 483) < 0.5f ? QuarterThing.Oars : QuarterThing.Basket, p + dir * 1.6f, Bearing(dir) + 30f * TestGround.Hash(n, 2, 485)));
            }
            else if (kind < 0.85f)
            {
                var a = at - north * (RoadWide * 0.5f + 1.3f) - dir * 1.8f;
                plan.racks.Add((a, a + dir * (3f + 1.5f * U(n, 487))));
            }
            else
            {
                var p = at - north * (RoadWide * 0.5f + 1.4f);
                plan.things.Add((QuarterThing.Barrel, p, 0f));
                plan.things.Add((QuarterThing.Coil, p + dir * 0.9f, 0f));
                plan.things.Add((QuarterThing.Crate, p - dir * 0.9f, Bearing(dir)));
            }
        }
        var gAt = RoadAt(plan, greenFrom + GreenLong * 0.5f, out var gd, out _);
        var gn = new Vector2(-gd.y, gd.x);
        plan.green = gAt + gn * (RoadWide * 0.5f + Verge + 7f);
        plan.greenTurn = Bearing(gn);
        var land = RoadAt(plan, greenFrom - 10f, out var ld, out _);
        var ln = new Vector2(-ld.y, ld.x);
        var from = land - ln * (RoadWide * 0.5f + 1f);
        var to = from;
        for (int i = 0; i < 40 && g.Height(to.x, to.y) > g.Water - 0.6f; i++) to -= ln * 0.5f;
        plan.landing = (from, to - ln * 2.5f);
    }

    const float WornCell = 0.25f, WornReach = 3f;
    static float[] wornNear;
    static Vector2 wornFrom;
    static int wornWide, wornDeep;

    public static float Worn(float x, float z)
    {
        var plan = made;
        if (plan == null) return 0f;
        if (wornNear == null) WearIn(plan);
        int i = Mathf.FloorToInt((x - wornFrom.x) / WornCell), j = Mathf.FloorToInt((z - wornFrom.y) / WornCell);
        if (i < 0 || j < 0 || i >= wornWide || j >= wornDeep) return 0f;
        float lane = wornNear[j * wornWide + i];
        float road = wornNear[wornWide * wornDeep + j * wornWide + i];
        float trodden = 1f - Mathf.Clamp01((lane - 0.5f - 0.35f * TestGround.Noise(x / 2f, z / 2f, 491)) / 0.7f);
        float bank = road > WornReach - 0.01f ? 0f : (1f - Mathf.Clamp01((road + 0.3f - 0.7f * TestGround.Noise(x / 2.5f, z / 2.5f, 493)) / 1.4f)) * 0.95f;
        return Mathf.Max(trodden * 0.9f, bank);
    }

    static void WearIn(QuarterPlan plan)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in plan.road) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        foreach (var line in plan.lanes) foreach (var p in line) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        lo -= Vector2.one * (WornReach + RoadWide);
        hi += Vector2.one * (WornReach + RoadWide);
        wornFrom = lo;
        wornWide = Mathf.CeilToInt((hi.x - lo.x) / WornCell);
        wornDeep = Mathf.CeilToInt((hi.y - lo.y) / WornCell);
        var near = new float[wornWide * wornDeep * 2];
        for (int k = 0; k < near.Length; k++) near[k] = WornReach;
        void Stamp(Vector2 a, Vector2 b, int layer, float less)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - WornReach - less - lo.x) / WornCell));
            int i1 = Mathf.Min(wornWide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + WornReach + less - lo.x) / WornCell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - WornReach - less - lo.y) / WornCell));
            int j1 = Mathf.Min(wornDeep - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + WornReach + less - lo.y) / WornCell));
            var ab = b - a;
            float ll = Mathf.Max(ab.sqrMagnitude, 1e-4f);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    var p = lo + new Vector2((i + 0.5f) * WornCell, (j + 0.5f) * WornCell);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ll);
                    float d = Vector2.Distance(p, a + ab * t) - less;
                    int k = layer * wornWide * wornDeep + j * wornWide + i;
                    if (d < near[k]) near[k] = Mathf.Max(d, 0f);
                }
        }
        foreach (var line in plan.lanes)
            for (int k = 1; k < line.Length; k++) Stamp(line[k - 1], line[k], 0, 0f);
        for (int k = 1; k < plan.road.Count; k++) Stamp(plan.road[k - 1], plan.road[k], 1, RoadWide * 0.5f);
        wornNear = near;
    }
}
