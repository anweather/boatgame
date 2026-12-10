using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord island (C168, the island sizes study's fjord island, D56's step 8): fixed from home in the cold band as the valley isle is (D55), a mountain block of about 2.0 by 2.6 km whose main inlet is the fjord test ground's trough carried out to the open sea, its delta, river, walls, hanging valley and fall kept exact inside a site ground that holds the fjord village and the fjord town, and round it the island's own: the walls rising to fells, the valley's head climbing north behind the delta, a second smaller inlet with a delta of its own, an outer strandflat and skerries off it, all from the seed and never from chance. Metres, x east and z north round the island's middle; the site ground's own frame is the test ground's.
public sealed class FjordIsland
{
    public const float Away = 50500f, Bearing = 10f;
    public const float HalfAcross = 1000f, HalfLong = 1300f, Squareness = 2.6f, Wobble = 0.08f, LandReach = HalfLong * (1f + 1.6f * Wobble);
    public const float KeptWest = 240f, KeptSouth = 300f, KeptEast = 700f, KeptNorth = 910f, KeptCorner = 40f, Blend = 120f;
    public const float StrandLeast = 110f, StrandMost = 280f, StrandTop = 3.2f, StrandRough = 0.7f, FellSlope = 1f, FellTop = 640f, FellSoft = 140f, FellRough = 45f;
    public const float ShelfDrop = 0.06f, ShelfFloor = -42f, ToTroughs = 20f;
    public const float HeadRise = 300f, HeadRun = 520f, HeadBelow = 40f, HeadOn = 0.45f, SillReach = 350f;
    public const float SecondLeast = 740f, SecondMost = 860f, SecondReach = 235f, SecondRim = 340f, SecondMouthDeep = -38f, SecondHeadDeep = -18f, SecondDeltaHigh = 1.1f, SecondFlat = 0.22f;
    public const float SkerryCell = 80f, SkerryShare = 0.36f, SkerryNear = -380f, SkerryFar = -40f, SkerryLaneClear = 210f;
    public const float SeaRound = 250f, GridStep = 4f, ShipDeep = 4.5f, LaneStep = 2f, LaneSeaOut = 800f;
    public static readonly Vector2 SiteMiddle = new(450f, 400f);
    public static readonly Vector2 Centre = World.HomeCentre + IslandShape.Compass(Bearing) * Away;
    public static readonly Vector2 VillageSlipHead = new(437.5f, 579.5f), VillageSlipFoot = new(407f, 579f);

    public readonly int seed;
    public readonly SiteGround site;
    public readonly Vector2 secondMouth, secondWay;
    public readonly float secondLength;
    public readonly Vector2[] mainLane, secondLane;
    readonly Vector2 coastNoise, fellNoise, strandNoise;

    static readonly Dictionary<int, FjordIsland> made = new();

    public static FjordIsland For(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var island)) made[seed] = island = new FjordIsland(seed);
            return island;
        }
    }

    public FjordIsland(int seed)
    {
        this.seed = seed;
        float turn = InletOut - (Bearing + 180f);
        float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad);
        var place = -new Vector2(SiteMiddle.x * c - SiteMiddle.y * s, SiteMiddle.x * s + SiteMiddle.y * c);
        site = new SiteGround(FjordGround.Height, new Vector2(KeptWest, KeptSouth), new Vector2(KeptEast, KeptNorth), KeptCorner, Blend, place, turn);
        coastNoise = new Vector2(U(1) * 300f, U(2) * 300f);
        fellNoise = new Vector2(U(3) * 900f, U(4) * 900f);
        strandNoise = new Vector2(U(5) * 900f, U(6) * 900f);
        secondMouth = SiteMiddle + new Vector2(-560f + 120f * (U(7) - 0.5f), -HalfLong);
        secondWay = IslandShape.Compass(10f + 24f * (U(8) - 0.5f));
        secondLength = Mathf.Lerp(SecondLeast, SecondMost, U(9));
        mainLane = MainLane();
        secondLane = new[] { secondMouth - secondWay * LaneSeaOut, secondMouth + secondWay * (secondLength - 60f) };
    }

    float U(int k) => Seeded.Unit(seed, 168, k);

    public static float InletOut
    {
        get
        {
            var from = FjordGround.Axis[3];
            var to = FjordGround.Axis[0];
            var way = to - from;
            return Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        }
    }

    public float Reach => LandReach + SeaRound;

    public float Height(Vector2 island) => site.Blended(island, Own);

    public float Own(Vector2 island) => OwnSite(site.ToSite(island));

    public float OwnSite(Vector2 q)
    {
        float cap = Cap(q, out float inland);
        float h = SoftMin(cap, Second(q), ToTroughs);
        float axis = FjordGround.Along(FjordGround.Axis, q.y);
        if (!(h < 140f && Mathf.Abs(q.x - axis) > 260f)) h = SoftMin(h, Main(q), ToTroughs);
        if (inland < 0f) h = Mathf.Lerp(h, cap, FjordGround.Ease(Mathf.Clamp01(-inland / SillReach)));
        return h;
    }

    public float Main(Vector2 q)
    {
        float main = FjordGround.Height(q.x, q.y);
        float from = KeptNorth + Blend;
        if (q.y <= from - 60f) return main;
        float rise = q.y - from + 25f * TestGround.Noise(q.x / 120f + fellNoise.x, 1.5f, 1695);
        float lift = -HeadBelow + (HeadRise + HeadBelow) * FjordGround.Ease(Mathf.Clamp01(rise / HeadRun)) + HeadOn * SoftPlus(rise - HeadRun, 60f);
        return FjordGround.SoftMax(main, lift, 12f);
    }

    public static float SoftPlus(float x, float k) => x > 20f * k ? x : k * Mathf.Log(1f + Mathf.Exp(x / k));

    public float Inland(Vector2 q)
    {
        var u = q - SiteMiddle;
        float r = u.magnitude;
        if (r < 1e-3f) return HalfAcross;
        var d = u / r;
        float norm = Mathf.Pow(Mathf.Pow(Mathf.Abs(d.x / HalfAcross), Squareness) + Mathf.Pow(Mathf.Abs(d.y / HalfLong), Squareness), 1f / Squareness);
        float wobble = 1f + Wobble * TestGround.Noise(d.x * 2.2f + coastNoise.x, d.y * 2.2f + coastNoise.y, 1681) + 0.5f * Wobble * TestGround.Noise(d.x * 7f + coastNoise.x, d.y * 7f + coastNoise.y, 1682);
        return wobble / norm - r;
    }

    public float StrandWidth(Vector2 q)
    {
        var u = (q - SiteMiddle).normalized;
        float n = 0.5f + 0.5f * TestGround.Noise(u.x * 3f + strandNoise.x, u.y * 3f + strandNoise.y, 1683);
        return Mathf.Lerp(StrandLeast, StrandMost, n);
    }

    public float Cap(Vector2 q, out float inland)
    {
        inland = Inland(q);
        float d = inland;
        float h;
        if (d < 0f)
        {
            float drop = d > -34f ? 0.2f + d * 0.05f : -1.5f + (d + 34f) * ShelfDrop;
            h = Mathf.Max(drop, ShelfFloor + 2f * TestGround.Noise(q.x / 90f, q.y / 90f, 1684));
            h = Skerries(q, h);
        }
        else
        {
            float w = StrandWidth(q);
            float rough = StrandRough * (TestGround.Noise(q.x / 23f + strandNoise.x, q.y / 23f, 1685) + 0.5f * TestGround.Noise(q.x / 7f, q.y / 7f + strandNoise.y, 1686));
            float strand = 0.2f + StrandTop * FjordGround.Ease(Mathf.Clamp01(d / w)) + rough * Mathf.Clamp01(d / 25f);
            float up = Mathf.Max(0f, d - w);
            float fell = FjordGround.SoftMin(up * FellSlope, FellTop, FellSoft);
            float crags = FellRough * (FjordGround.Ridged(q.x / 260f + fellNoise.x, q.y / 260f + fellNoise.y, 1687) + 0.4f * TestGround.Noise(q.x / 70f, q.y / 70f + fellNoise.y, 1688)) * Mathf.Clamp01(up / 200f);
            h = strand + fell + crags;
        }
        return h;
    }

    float Skerries(Vector2 q, float h)
    {
        int ci = Mathf.FloorToInt(q.x / SkerryCell), cj = Mathf.FloorToInt(q.y / SkerryCell);
        for (int j = cj - 1; j <= cj + 1; j++)
            for (int i = ci - 1; i <= ci + 1; i++)
            {
                if (!Skerry(i, j, out var at, out float r, out float top)) continue;
                var rel = q - at;
                if (rel.sqrMagnitude > r * r * 9f) continue;
                int key = i * 7919 + j * 104729;
                float angle = Seeded.Unit(seed, key, 6) * Mathf.PI;
                float lean = 0.35f + 0.5f * Seeded.Unit(seed, key, 7);
                var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float x = Vector2.Dot(rel, along), z = (along.x * rel.y - along.y * rel.x) / lean;
                float warp = 0.35f * r * TestGround.Noise(q.x / (r * 0.7f), q.y / (r * 0.7f), 1698);
                float d = Mathf.Sqrt(x * x + z * z) + warp;
                float rock = top - (d / r) * (d / r) * (top + 6f) + 0.3f * TestGround.Noise(q.x / 4f, q.y / 4f, 1689);
                h = FjordGround.SoftMax(h, rock, 1.5f);
            }
        return h;
    }

    public bool Skerry(int i, int j, out Vector2 at, out float radius, out float top)
    {
        int key = i * 7919 + j * 104729;
        at = new Vector2((i + Seeded.Unit(seed, key, 2)) * SkerryCell, (j + Seeded.Unit(seed, key, 3)) * SkerryCell);
        radius = 7f + 16f * Seeded.Unit(seed, key, 4);
        top = 1.1f + 3f * Seeded.Unit(seed, key, 5);
        if (Seeded.Unit(seed, key, 1) >= SkerryShare) return false;
        float d = Inland(at);
        if (d < SkerryNear || d > SkerryFar) return false;
        return ToLine(mainLane, at) > SkerryLaneClear && ToLine(secondLane, at) > SkerryLaneClear;
    }

    public float Second(Vector2 q)
    {
        var rel = q - secondMouth;
        float s = Vector2.Dot(rel, secondWay), a = secondWay.y * rel.x - secondWay.x * rel.y;
        if (s < -700f) return 1e4f;
        float L = secondLength;
        float bottom = Mathf.Lerp(SecondMouthDeep, SecondHeadDeep, Mathf.Clamp01(s / L)) + 1.5f * TestGround.Noise(q.x / 40f, q.y / 40f, 1690);
        float delta = SecondDeltaHigh + 0.012f * (s - L) + 0.3f * SoftPlus(s - L - 170f, 40f);
        float floor = FjordGround.SoftMax(bottom, s <= L ? SecondDeltaHigh - 0.35f * (L - s) : delta, 4f);
        float head = Mathf.Clamp01((s - L + 120f) / 120f);
        float flat = SecondFlat * head;
        float reach = SecondReach + 25f * TestGround.Noise(s / 160f, 4.5f + fellNoise.x, 1691);
        float t = Mathf.Max(0f, Mathf.Abs(a) / reach - flat) / (1f - flat);
        float rim = SecondRim + 45f * TestGround.Noise(s / 140f, 8.5f + fellNoise.y, 1692) + 30f * FjordGround.Ridged(q.x / 170f + fellNoise.x, q.y / 170f, 1696);
        float u = floor + (rim - floor) * Mathf.Pow(t, 2.2f);
        float shoulder = rim + 0.12f * (Mathf.Abs(a) - reach * (1f + flat));
        float wall = FjordGround.SoftMax(FjordGround.SoftMin(u, shoulder, 40f), floor, 4f);
        float onWall = Mathf.Clamp01((t - 0.25f) / 0.3f) * Mathf.Clamp01(1.4f - t);
        wall += onWall * (9f * FjordGround.Ridged(q.x / 90f, q.y / 30f, 1693) + 2f * TestGround.Noise(q.x / 9f, q.y / 9f, 1694));
        wall += 700f * FjordGround.Ease(Mathf.Clamp01((s - L - 300f - 60f * TestGround.Noise(a / 90f, 2.5f, 1697)) / 500f));
        return wall;
    }

    Vector2[] MainLane()
    {
        var axis = FjordGround.Axis;
        var outward = (axis[0] - axis[1]).normalized;
        var points = new List<Vector2> { axis[0] + outward * LaneSeaOut, axis[0], axis[1], axis[2], axis[3], axis[4], axis[5] };
        foreach (var p in RiverUp()) points.Add(p);
        return points.ToArray();
    }

    static IEnumerable<Vector2> RiverUp()
    {
        var river = FjordGround.RiverLine;
        for (int k = river.Length - 1; k >= 0; k--)
        {
            var p = river[k];
            if (p.y > VillageSlipFoot.y) yield break;
            yield return p;
        }
    }

    public Vector2[] LaneInIsland()
    {
        var into = new Vector2[mainLane.Length];
        for (int k = 0; k < mainLane.Length; k++) into[k] = site.ToIsland(mainLane[k]);
        return into;
    }

    public FjordCover Cover(Vector2 island)
    {
        var s = site.ToSite(island);
        if (site.Outside(s) <= 0f) return FjordGround.Cover(s.x, s.y);
        float h = Height(island);
        if (h < FjordGround.Water) return FjordCover.Water;
        const float e = 1f;
        float hx = Height(island + new Vector2(e, 0f)) - Height(island - new Vector2(e, 0f));
        float hz = Height(island + new Vector2(0f, e)) - Height(island - new Vector2(0f, e));
        float slope = Mathf.Sqrt(hx * hx + hz * hz) / (2f * e);
        const float r = 6f;
        float hollow = (Height(island + new Vector2(r, 0f)) + Height(island - new Vector2(r, 0f)) + Height(island + new Vector2(0f, r)) + Height(island - new Vector2(0f, r))) * 0.25f - h;
        var form = h < 1.2f && slope < 0.3f ? FjordForm.Flat : h < 9f && slope < 0.3f ? FjordForm.Plain : FjordForm.Rock;
        return FjordGround.Look(s.x, s.y, h, slope, hollow, form);
    }

    public IslandGround GroundAt(Vector2 island)
    {
        var cover = Cover(island);
        float h = Height(island);
        switch (cover)
        {
            case FjordCover.Water: return h < -3f ? IslandGround.Deep : h < 0f ? IslandGround.Shallows : IslandGround.River;
            case FjordCover.Mud:
            case FjordCover.Sand:
            case FjordCover.Shingle: return IslandGround.Beach;
            case FjordCover.Grass:
            case FjordCover.Moss: return h < 60f ? IslandGround.Low : IslandGround.Mid;
            case FjordCover.Heather: return h < 200f ? IslandGround.Mid : IslandGround.High;
            case FjordCover.Snow: return IslandGround.High;
            default:
                float hx = Height(island + new Vector2(1f, 0f)) - Height(island - new Vector2(1f, 0f));
                float hz = Height(island + new Vector2(0f, 1f)) - Height(island - new Vector2(0f, 1f));
                return Mathf.Sqrt(hx * hx + hz * hz) * 0.5f > 0.9f ? IslandGround.Cliff : IslandGround.High;
        }
    }

    public float[] Grid(float step, out int points, out float from)
    {
        from = -Reach;
        points = Mathf.CeilToInt(2f * Reach / step) + 1;
        int n = points;
        float start = from;
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = Height(new Vector2(start + i * step, start + j * step));
        });
        return heights;
    }

    public static float SoftMin(float a, float b, float k) => FjordGround.SoftMin(a, b, k);

    public static float ToLine(Vector2[] line, Vector2 p) => FjordGround.Distance(line, p, out _, out _);

    public static float Length(Vector2[] line)
    {
        float l = 0f;
        for (int k = 1; k < line.Length; k++) l += Vector2.Distance(line[k - 1], line[k]);
        return l;
    }

    public static readonly Vector2 RiverMouth = new(396f, 440f);

    public float LaneLeast(bool fjord)
    {
        float least = float.MaxValue;
        bool inRiver = false;
        for (int k = 1; k < mainLane.Length; k++)
        {
            float len = Vector2.Distance(mainLane[k - 1], mainLane[k]);
            for (float t = 0f; t <= len; t += LaneStep)
            {
                var q = Vector2.Lerp(mainLane[k - 1], mainLane[k], t / len);
                if (q.y >= RiverMouth.y) inRiver = true;
                if (inRiver == fjord) continue;
                least = Mathf.Min(least, -Height(site.ToIsland(q)));
            }
        }
        return least;
    }

    public bool LandsAtTheSlip() => LandsAtTheSlip(out _);

    public bool LandsAtTheSlip(out Vector2 shore)
    {
        var head = site.ToIsland(VillageSlipHead);
        var way = site.IslandWay((VillageSlipFoot - VillageSlipHead).normalized);
        float from = Vector2.Distance(VillageSlipHead, VillageSlipFoot) + 4f;
        bool lands = IslandCheck.Landable(p => Height(head + p), p => GroundAt(head + p), way, from, out var at);
        shore = site.ToSite(head + at);
        return lands;
    }

    public List<(float z, float wide, float west, float east)> InletWidths(float fromZ = -800f, float toZ = 400f, float step = 100f)
    {
        var found = new List<(float, float, float, float)>();
        for (float z = fromZ; z <= toZ; z += step)
        {
            var mid = new Vector2(FjordGround.Along(FjordGround.Axis, z), z);
            var along = new Vector2(FjordGround.Along(FjordGround.Axis, z + 5f), z + 5f) - new Vector2(FjordGround.Along(FjordGround.Axis, z - 5f), z - 5f);
            var across = new Vector2(along.y, -along.x).normalized;
            float H(float d) => Height(site.ToIsland(mid + across * d));
            float wide = 0f, west = 0f, east = 0f;
            for (float d = 0f; d < 330f && H(-d) < 0f; d += 1f) wide += 1f;
            for (float d = 1f; d < 330f && H(d) < 0f; d += 1f) wide += 1f;
            for (float d = 0f; d < 700f; d += 5f)
            {
                west = Mathf.Max(west, H(-d));
                east = Mathf.Max(east, H(d));
            }
            found.Add((z, wide, west, east));
        }
        return found;
    }

    public const float LaneClear = 1000f, PlaceClear = 1000f;

    public static float Clearance(List<PlacedIsland> placed, List<SeaLane> lanes, IEnumerable<(Vector2 centre, float half)> planned, Vector2 at, float reach, out string what)
    {
        float clear = float.MaxValue;
        what = "";
        foreach (var p in placed)
        {
            float c = World.Distance(p.centre, at) - p.recipe.LandReach - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the maker's island {p.key}";
            }
        }
        foreach (var (centre, half) in planned)
        {
            float c = World.Distance(centre, at) - half - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the plan's island at ({centre.x:0}, {centre.y:0})";
            }
        }
        foreach (var lane in lanes)
        {
            var a = lane.a;
            var b = World.Near(lane.b, a);
            var near = World.Near(at, a);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(near - a, ab) / Mathf.Max(1f, ab.sqrMagnitude));
            float c = Vector2.Distance(near, a + ab * t) - reach - LaneClear;
            if (c < clear)
            {
                clear = c;
                what = $"the sea lane {lane.from}-{lane.to}";
            }
        }
        return clear;
    }
}
