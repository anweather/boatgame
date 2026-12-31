using System.Collections.Generic;
using UnityEngine;

// The plants of the beach (B95), as numbers: creeping vines reaching down onto the sand from where the land's shader begins its grass, tufts of sea grass on the dry upper beach, in companies with bare sand between, tallest in their middles, and the wrack line (driftwood, weed and shells) along the line of weed and shell it draws where the waves leave off (LandLook). Each piece's kind, place, turn and size come from the island's ground as drawn and its seed (D2); none in the water, in the village or its way to the dock, on the hill path, by a palm or a flax stand, nor across the line where a swimmer washes up. Plain arithmetic for the island's worker thread; Islands draws them.
public static class BeachPlants
{
    public enum Kind { Vine, SeaGrass, Driftwood, Weed, Shells }

    public const float Cell = 1.5f, WashUpAt = 1f, WashedUpBelow = 0.05f, WashUpSpotClear = 0.6f, SeaForSure = 3f, WashedUpClear = 0.25f, WrackBand = 0.08f, AboveWrack = 0.4f, UprightFrom = 0.62f;
    public const float VineGreenLow = 0.3f, VineGreenHigh = 0.85f, OnSand = 0.5f, GrassGreenAtMost = 0.2f, ClearOfStem = 1.5f;
    public const float LowestGrown = 0.5f, HighestGrown = 6f;
    public const int Most = 6000;
    public const float CompanyWide = 5.5f, CompanyFrom = -0.02f, CompanyWhole = 0.2f, CompanyFull = 2.6f, StraysOut = 0.05f, SmallestOut = 0.55f;

    public struct Piece
    {
        public Kind kind;
        public Vector3 at, size;
        public float turn;
        public int shape;

        public Vector2 Local => new Vector2(at.x, at.z);
        public Vector2 Way => new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
        public Vector2 Tip => Local + Way * size.z;
    }

    public static bool IsWrack(Kind kind) => kind == Kind.Driftwood || kind == Kind.Weed || kind == Kind.Shells;

    public static float GroundAt(float[] heights, int n, float step, float half, Vector2 local)
    {
        float fx = (local.x + half) / step, fz = (local.y + half) / step;
        int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fz - j);
        float a = heights[j * n + i], b = heights[j * n + i + 1], c = heights[(j + 1) * n + i], d = heights[(j + 1) * n + i + 1];
        return IslandPlan.Between(a, b, c, d, u, v);
    }

    public static Vector3 NormalAt(float[] heights, int n, float step, float half, Vector2 local)
    {
        float dx = (GroundAt(heights, n, step, half, local + new Vector2(step, 0f)) - GroundAt(heights, n, step, half, local - new Vector2(step, 0f))) / (2f * step);
        float dz = (GroundAt(heights, n, step, half, local + new Vector2(0f, step)) - GroundAt(heights, n, step, half, local - new Vector2(0f, step))) / (2f * step);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    public static float[] Heights(IslandPlan plan, out int n, out float step)
    {
        n = plan.GridPoints(out step);
        var heights = new float[n * n];
        int across = n;
        float s = step;
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < across; i++)
                heights[j * across + i] = plan.Height(plan.centre + new Vector2(-plan.half + i * s, -plan.half + j * s));
        });
        return heights;
    }

    public static List<Vector2> Footprint(Piece p)
    {
        var at = p.Local;
        var way = p.Way;
        var across = new Vector2(way.y, -way.x);
        var points = new List<Vector2> { at };
        if (p.kind == Kind.Vine)
        {
            points.Add(at + way * (p.size.z * 0.5f) + across * (p.size.x * 0.5f));
            points.Add(at + way * (p.size.z * 0.5f) - across * (p.size.x * 0.5f));
            points.Add(p.Tip);
        }
        else
        {
            float along = p.size.z * 0.5f, side = p.size.x * 0.5f;
            points.Add(at + way * along);
            points.Add(at - way * along);
            points.Add(at + across * side);
            points.Add(at - across * side);
        }
        return points;
    }

    public static List<Piece> Build(IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf) => Build(IslandWorld.Current.Options, plan, heights, n, step, clearOf);

    public static List<Piece> Build(IslandOptions options, IslandPlan plan, float[] heights, int n, float step, List<Vector2> clearOf)
    {
        var pieces = new List<Piece>();
        if (options.beachPlantsHidden || (plan.radius <= 0f && plan.kind != IslandKind.Atoll)) return pieces;
        var laid = new Laying(plan, heights, n, step);
        float half = laid.half;
        float Ground(Vector2 l) => laid.Ground(l);
        clearOf = laid.FromPlan(clearOf);
        var near = new Dictionary<long, List<int>>();
        var spots = WithinReach.Of(WashUpSpots(plan, Ground), WashUpSpotClear);
        var stems = WithinReach.Of(clearOf, ClearOfStem);
        int cells = Mathf.FloorToInt(half * 2f / Cell), most = Laying.Most(plan, Most);
        var all = laid.CellsBetween(cells, Cell, LowestGrown, HighestGrown);
        var found = new Piece[all.Count];
        var stands = new bool[all.Count];
        GridRows.Each(all.Count, k =>
        {
            int cx = all[k].x, cz = all[k].z, index = all[k].index;
            var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 1) - 0.5f) * 0.9f) * Cell, -half + (cz + 0.5f + (U(plan, index, 2) - 0.5f) * 0.9f) * Cell);
            float h = Ground(local);
            if (h < LowestGrown || h > HighestGrown) return;
            var normal = laid.Normal(local);
            if (normal.y < UprightFrom) return;
            if (!Choose(laid, local, h, normal, U(plan, index, 3), out var kind)) return;
            var downhill = new Vector2(normal.x, normal.z);
            var piece = Make(laid, index, kind, local, h, downhill);
            if (!Fits(piece, Ground, laid.Normal)) return;
            if (!Clear(plan, laid.anchor, piece, stems)) return;
            if (!ClearOfSpots(piece, spots)) return;
            found[k] = piece;
            stands[k] = true;
        });
        for (int k = 0; k < all.Count; k++)
        {
            if (pieces.Count >= most) break;
            if (!stands[k]) continue;
            if (!Apart(pieces, near, found[k])) continue;
            Keep(pieces, near, found[k]);
        }
        if (laid.moved)
            for (int k = 0; k < pieces.Count; k++)
            {
                var p = pieces[k];
                p.at = laid.ToPlan(p.at);
                pieces[k] = p;
            }
        return pieces;
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 37 + salt * 1291, 1300000 + index);

    static float Share(IslandKind island, Kind kind)
    {
        switch (island)
        {
            case IslandKind.High: return kind == Kind.Vine ? 0.55f : kind == Kind.SeaGrass ? 0.35f : 0.8f;
            case IslandKind.Atoll: return kind == Kind.Vine ? 0.5f : kind == Kind.SeaGrass ? 0.3f : 0.8f;
            case IslandKind.Cay: return kind == Kind.Vine ? 0.6f : kind == Kind.SeaGrass ? 0.4f : 0.85f;
            default: return kind == Kind.Vine ? 0.25f : kind == Kind.SeaGrass ? 0.15f : 0.3f;
        }
    }

    static bool Choose(Laying laid, Vector2 local, float h, Vector3 normal, float roll, out Kind kind)
    {
        kind = Kind.Vine;
        var plan = laid.plan;
        var world = laid.World(local);
        float clump = Mathf.Clamp01(IslandPlan.Noise(world * 0.05f + new Vector2(57f, 413f)) * 1.8f + 0.5f);
        float green = LandLook.GreenAt(local, h, normal.y);
        float sand = LandLook.SandAt(local, h, normal.y);
        float water = LandLook.HighWaterAt(local);
        if (green >= VineGreenLow && green <= VineGreenHigh) kind = Kind.Vine;
        else if (green <= GrassGreenAtMost && sand >= 0.6f && h >= water + AboveWrack) kind = Kind.SeaGrass;
        else if (Mathf.Abs(h - water) <= WrackBand && sand >= 0.7f)
        {
            float pick = IslandPlan.Noise(world * 0.3f + new Vector2(19f, 7f)) + 0.5f;
            kind = pick < 0.3f ? Kind.Driftwood : pick < 0.7f ? Kind.Weed : Kind.Shells;
            return roll < Share(plan.kind, kind) * (0.6f + 0.6f * clump);
        }
        else return false;
        return roll < Share(plan.kind, kind) * clump * clump * (kind == Kind.SeaGrass ? Mathf.Lerp(StraysOut, CompanyFull, Company(world)) : 1f);
    }

    public static float Company(Vector2 world)
    {
        float t = Mathf.Clamp01((IslandPlan.Noise(world / CompanyWide + new Vector2(211f, 83f)) - CompanyFrom) / (CompanyWhole - CompanyFrom));
        return t * t * (3f - 2f * t);
    }

    static Piece Make(Laying laid, int index, Kind kind, Vector2 local, float h, Vector2 downhill)
    {
        var plan = laid.plan;
        float a = U(plan, index, 4), b = U(plan, index, 5), c = U(plan, index, 6), d = U(plan, index, 7);
        float down = downhill.sqrMagnitude > 1e-8f ? Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg : d * 360f;
        Vector3 size;
        float turn;
        switch (kind)
        {
            case Kind.Vine:
                size = new Vector3(Mathf.Lerp(0.8f, 1.8f, a), Mathf.Lerp(0.08f, 0.18f, b), Mathf.Lerp(1.5f, 5f, c * c));
                turn = down + (d - 0.5f) * 70f;
                break;
            case Kind.SeaGrass:
            {
                float within = Mathf.Lerp(SmallestOut, 1.1f, Company(laid.World(local))), wide = Mathf.Lerp(0.35f, 0.9f, a) * within;
                size = new Vector3(wide, Mathf.Lerp(0.3f, 0.7f, b) * within, wide * Mathf.Lerp(0.8f, 1.2f, c));
                turn = d * 360f;
                break;
            }
            case Kind.Driftwood:
                size = new Vector3(Mathf.Lerp(0.1f, 0.3f, a), Mathf.Lerp(0.1f, 0.3f, a), Mathf.Lerp(0.8f, 3f, b * b));
                turn = down + 90f + (c - 0.5f) * 50f;
                break;
            case Kind.Weed:
                size = new Vector3(Mathf.Lerp(0.3f, 0.7f, a), 0.05f, Mathf.Lerp(0.6f, 1.8f, b));
                turn = down + 90f + (c - 0.5f) * 30f;
                break;
            default:
            {
                float wide = Mathf.Lerp(0.3f, 0.8f, a);
                size = new Vector3(wide, 0.03f, wide * Mathf.Lerp(0.7f, 1.3f, b));
                turn = down + 90f + (c - 0.5f) * 60f;
                break;
            }
        }
        turn = Mathf.Repeat(turn, 360f);
        return new Piece { kind = kind, at = new Vector3(local.x, h, local.y), size = size, turn = turn, shape = Mathf.Min((int)(U(plan, index, 8) * 4f), 3) };
    }

    static bool Fits(Piece p, System.Func<Vector2, float> ground, System.Func<Vector2, Vector3> normalAt)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var q in Footprint(p))
        {
            float g = ground(q);
            low = Mathf.Min(low, g);
            high = Mathf.Max(high, g);
        }
        if (low <= 0.3f) return false;
        if (high > WashUpAt - WashedUpBelow && low < WashUpAt + WashedUpClear) return false;
        if (p.kind == Kind.Vine)
        {
            var tip = p.Tip;
            float t = ground(tip);
            if (LandLook.SandAt(tip, t, normalAt(tip).y) < OnSand) return false;
            if (t >= p.at.y) return false;
        }
        if (IsWrack(p.kind) && high - low > 0.35f) return false;
        return true;
    }

    public static List<Vector2> WashUpSpots(IslandPlan plan, System.Func<Vector2, float> drawn, int bearings = 360)
    {
        var anchor = plan.Anchor;
        var found = new Vector2?[bearings];
        GridRows.Each(bearings, k =>
        {
            float a = k * 2f * Mathf.PI / bearings;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            bool Land(float d) => drawn(way * d) > WashUpAt - SeaForSure && plan.Height(anchor + way * d) >= WashUpAt;
            float r = Laying.Inward(plan.RaysFrom, plan.RaysBeyond, Land);
            if (r > 0f) found[k] = way * r;
        });
        var spots = new List<Vector2>();
        foreach (var f in found) if (f.HasValue) spots.Add(f.Value);
        return spots;
    }

    static bool ClearOfSpots(Piece p, WithinReach<Vector2> spots)
    {
        foreach (var q in Footprint(p))
            foreach (var s in spots.At(q))
                if ((s - q).sqrMagnitude < WashUpSpotClear * WashUpSpotClear) return false;
        return true;
    }

    public static bool Clear(IslandPlan plan, Piece p, List<Vector2> clearOf) => Clear(plan, plan.centre, p, WithinReach.Of(clearOf, ClearOfStem));

    static bool Clear(IslandPlan plan, Vector2 origin, Piece p, WithinReach<Vector2> stems)
    {
        foreach (var q in Footprint(p))
        {
            var world = origin + q;
            if ((p.kind == Kind.SeaGrass || p.kind == Kind.Vine) && RiverGround.WetsDaily(plan.made, world - plan.centre)) return false;
            if (plan.bare != null && plan.bare(q) || plan.built != null && plan.built.Kept(q)) return false;
            if (plan.villageRound > 0f)
            {
                var v = world - plan.village;
                if (v.magnitude < plan.villageRound * 1.6f) return false;
                float along = Vector2.Dot(v, plan.villageWay);
                float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + 12f;
                if (along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < 10f) return false;
                if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, world)) return false;
            }
            if (plan.path != null && (plan.path.From(world) < HillPath.Worn + 0.6f || (world - plan.path.Top).magnitude < HillPath.Pad * 1.6f)) return false;
            foreach (var c in stems.At(q))
                if ((c - q).sqrMagnitude < ClearOfStem * ClearOfStem) return false;
        }
        return true;
    }

    const float BucketSize = 4f;

    static long Bucket(int x, int z) => ((long)x << 32) ^ (uint)z;

    static float ReachOf(Piece p) => 0.45f * Mathf.Max(p.size.x, p.size.z);

    static float FromSegment(Vector2 q, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude) : 0f;
        return (q - (a + ab * t)).magnitude;
    }

    static bool TooNear(Piece o, Piece p)
    {
        if (o.kind == Kind.Vine && p.kind == Kind.Vine) return (o.Local - p.Local).magnitude < (o.size.x + p.size.x) * 0.5f;
        if (o.kind == Kind.Vine) return FromSegment(p.Local, o.Local, o.Tip) < o.size.x * 0.5f + ReachOf(p);
        if (p.kind == Kind.Vine) return FromSegment(o.Local, p.Local, p.Tip) < p.size.x * 0.5f + ReachOf(o);
        return (o.Local - p.Local).magnitude < ReachOf(o) + ReachOf(p);
    }

    static bool Apart(List<Piece> pieces, Dictionary<long, List<int>> near, Piece p)
    {
        int bx = Mathf.FloorToInt(p.at.x / BucketSize), bz = Mathf.FloorToInt(p.at.z / BucketSize);
        for (int z = bz - 2; z <= bz + 2; z++)
            for (int x = bx - 2; x <= bx + 2; x++)
            {
                if (!near.TryGetValue(Bucket(x, z), out var list)) continue;
                foreach (int k in list)
                    if (TooNear(pieces[k], p)) return false;
            }
        return true;
    }

    static void Keep(List<Piece> pieces, Dictionary<long, List<int>> near, Piece p)
    {
        long key = Bucket(Mathf.FloorToInt(p.at.x / BucketSize), Mathf.FloorToInt(p.at.z / BucketSize));
        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
        list.Add(pieces.Count);
        pieces.Add(p);
    }
}
