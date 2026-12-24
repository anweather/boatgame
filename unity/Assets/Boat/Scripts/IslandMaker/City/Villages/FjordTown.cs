using System.Collections.Generic;
using UnityEngine;

// The fjord town on the fjord ground's delta (C152), beside the fjord village and grown out of it over a bridge: the wharf's gabled store rows on the holm between the river and the delta's old channel, the market at the holm's head, the street north with its church, rectory and school, fishermen's cottages and boathouses on the west shore, potato terraces stepped up the west scree cone with a cotter's switchback above, three farm yards and their walled meadows on the east bank, and the fall's mill on the fan; every building's pad chosen from the ground, every row and lot measured off the ground's own edges, every choice fixed data or a fixed hash of the place. Its quarters are laid in FjordTownStreets and FjordTownOutskirts, its paths and openings in FjordTownWays, and FjordTownSettled hands it on as a settlement plan.
public static class FjordTown
{
    public const float StreetSteepest = 1f / 6f, TrackSteepest = 1f / 6f, PathSteepest = 1f / 3f, StepsSteepest = 1.1f, DoorReach = 1.5f;
    public const float QuayBack = 3.2f, StoreDeep = 13f, BackDeep = 10f, GardWide = 6.2f, PassageWide = 2.2f, GardEvery = 17.5f;
    public const float TerraceRise = 2f, TerraceFoot = 3f;
    public const float BarnDeep = 7f, BarnBefore = 3f;
    public const int Terraces = 6;
    public const string Key = "fjord-town", FanStream = "fan stream";
    public const float GroundSize = 900f;
    public static readonly Vector2 Market = new(386f, 713f);

    static Vector2 V(float x, float z) => new(x, z);

    internal static float H(ISettlementGround g, Vector2 p) => g.Height(p.x, p.y);

    internal static float Unit(Vector2 at, int salt) => 0.5f + 0.5f * SettlementSums.Hash(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    internal static int Pick(Vector2 at, int salt, int count) => Mathf.Min(count - 1, Mathf.FloorToInt(Unit(at, salt) * count));

    public static float RiverWest(ISettlementGround g, float z, float from = 380f)
    {
        for (float x = from; x < from + 80f; x += 0.25f)
            if (g.Height(x, z) < 0.15f) return x;
        return from + 80f;
    }

    public static float BankWest(ISettlementGround g, float z, float reach)
    {
        float edge = float.MaxValue;
        for (float d = -reach; d <= reach + 0.01f; d += reach * 0.25f) edge = Mathf.Min(edge, RiverWest(g, z + d));
        return edge;
    }

    internal static float RiverEast(ISettlementGround g, float z, float from)
    {
        for (float x = from; x < from + 80f; x += 0.25f)
            if (g.Height(x, z) > 0.4f) return x;
        return from + 80f;
    }

    public static float BankTop(ISettlementGround g, float z, float from, float way)
    {
        float top = g.Height(from + way * 12f, z) - 0.25f;
        for (float x = from; Mathf.Abs(x - from) < 12f; x += way * 0.25f)
            if (g.Height(x, z) >= top) return x;
        return from + way * 12f;
    }

    public static float ContourNear(ISettlementGround g, float z, float near, float high)
    {
        for (float d = 0f; d <= 10f; d += 0.25f)
            foreach (float x in new[] { near - d, near + d })
                if ((g.Height(x, z) - high) * (g.Height(x + 0.25f, z) - high) <= 0f) return x + 0.125f;
        return WestTo(g, z, 336f, high);
    }

    internal static float WestTo(ISettlementGround g, float z, float from, float high)
    {
        for (float x = from; x > from - 120f; x -= 0.25f)
            if (g.Height(x, z) >= high) return x;
        return from - 120f;
    }

    internal static float EastTo(ISettlementGround g, float z, float from, float high)
    {
        for (float x = from; x < from + 120f; x += 0.25f)
            if (g.Height(x, z) >= high) return x;
        return from + 120f;
    }

    internal static float ShoreSouth(ISettlementGround g, float x, float from)
    {
        for (float z = from; z > from - 60f; z -= 0.25f)
            if (g.Height(x, z) < 0.35f) return z;
        return from - 60f;
    }

    internal static Vector2 Facing(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static Vector2 DoorOf(FjordPad pad, float faces)
    {
        var f = Facing(faces);
        float a = Vector2.Dot(f, pad.Along), c = Vector2.Dot(f, pad.Across);
        return Mathf.Abs(a) * pad.size.y > Mathf.Abs(c) * pad.size.x ? pad.centre + pad.Along * (Mathf.Sign(a) * pad.size.x * 0.5f) : pad.centre + pad.Across * (Mathf.Sign(c) * pad.size.y * 0.5f);
    }

    internal static float Angle(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

    internal static readonly string[] Trades = { "fisherman", "skipper", "boatwright", "cooper", "carpenter", "tailor", "shoemaker", "carter", "sailmaker", "ropemaker", "pilot", "post rider", "widow taking lodgers", "day labourer", "trader", "net maker" };

    public static int PeopleOf(Vector2 at, int households)
    {
        int n = 0;
        for (int k = 0; k < households; k++) n += 3 + Pick(at, 811 + k, 5);
        return n;
    }

    internal static bool Free(FjordTownPlan plan, FjordPad pad)
    {
        foreach (var b in plan.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        foreach (var b in plan.village.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        return true;
    }

    internal static int Add(FjordTownPlan plan, string name, FjordTownUse use, FjordTownQuarter quarter, Vector2 at, float along, float across, float turn, FjordVillage.Rule rule, float eaves, FjordTownRoof roof, float pitch, FjordTownPaint paint, int floors, float faces, string household, string trade, int households, float porch = 0f)
    {
        var g = plan.ground;
        var pad = FjordVillage.PadOn(g, at, new Vector2(along, across), turn, rule);
        if (!Free(plan, pad)) return -1;
        var middle = DoorOf(pad, faces);
        var outward = (middle - pad.centre).normalized;
        int age = 15 + Mathf.RoundToInt(Unit(at, 812) * 170f);
        plan.buildings.Add(new FjordTownBuilding(name, use, quarter, pad, eaves, roof, pitch, paint, floors, age, household, trade, households, PeopleOf(at, households), middle, outward, porch));
        var laid = plan.buildings[plan.buildings.Count - 1];
        plan.buildings[plan.buildings.Count - 1] = laid.Doored(middle + laid.Side * FjordHouseKit.DoorOff(laid.HalfWide * 2f, laid.HalfDeep * 2f, use, paint, floors, FjordTownSettled.SeedOf(plan.buildings.Count - 1)));
        return plan.buildings.Count - 1;
    }

    internal static FjordTownBoundKind[] All(int n, FjordTownBoundKind b)
    {
        var a = new FjordTownBoundKind[n];
        for (int i = 0; i < n; i++) a[i] = b;
        return a;
    }

    public static FjordTownPlan Make(FjordVillagePlan village)
    {
        var plan = new FjordTownPlan(village);
        FjordTownStreets.Wharf(plan);
        FjordTownStreets.MarketPlace(plan);
        FjordTownStreets.Street(plan);
        FjordTownOutskirts.Shore(plan);
        FjordTownOutskirts.Scree(plan);
        FjordTownOutskirts.Farms(plan);
        FjordTownOutskirts.Mill(plan);
        FjordTownWays.DoorPaths(plan);
        FjordTownWays.Openings(plan);
        Earthworks(plan);
        return plan;
    }

    public static float GardZ(int k) => 557f + GardEvery * k;

    public static float HolmWest(ISettlementGround g, float z) => EastTo(g, z, 336f, g.Height(380f, z) - 0.25f);

    public static float HolmTop(ISettlementGround g, float z)
    {
        float most = float.MinValue;
        for (float d = -4f; d <= 4f; d += 1f) most = Mathf.Max(most, HolmWest(g, z + d));
        return most;
    }

    public static float BackLaneX(ISettlementGround g, float z) => Mathf.Max(HolmTop(g, z) + 1.9f, BankWest(g, z, GardWide * 0.5f) - QuayBack - StoreDeep - 1f - BackDeep - 2.2f);

    public static (float store, float back) DepthsAt(ISettlementGround g, float z)
    {
        float lane = float.MinValue;
        for (float d = -5f; d <= 5.01f; d += 1f) lane = Mathf.Max(lane, BackLaneX(g, z + d));
        float room = BankWest(g, z, GardWide * 0.5f) - QuayBack - lane - 2.2f;
        if (room >= StoreDeep + 1f + 6f) return (StoreDeep, Mathf.Min(BackDeep, room - StoreDeep - 1f));
        if (room >= 17f) return (room - 7f, 6f);
        return (Mathf.Min(StoreDeep, room), 0f);
    }

    internal static readonly FjordTownPaint[] WharfPaints =
    {
        FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.White, FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.Red,
        FjordTownPaint.Red, FjordTownPaint.White, FjordTownPaint.Bare, FjordTownPaint.Ochre, FjordTownPaint.Red, FjordTownPaint.White,
    };

    public static readonly Vector2[] StreetLine = { V(377.5f, 732f), V(376f, 760f), V(373f, 795f), V(375f, 830f), V(381f, 862f), V(387f, 884f) };

    public static readonly Vector2[] BackStreetLine = { V(365f, 712.5f), V(341f, 713.5f), V(329.5f, 723f), V(329f, 787f), V(343.5f, 795f), V(346f, 850f), V(350f, 874f), V(371f, 881f), V(386.5f, 883.5f) };

    internal enum LotStyle { Town, Back }

    public const float TerraceFrom = 612f, TerraceTo = 676f, TerraceStepsZ = 641f;

    public static IEnumerable<Vector2> Crossings(Vector2[] line, Vector2 a, Vector2 b)
    {
        for (int i = 1; i < line.Length; i++)
            if (Cross(line[i - 1], line[i], a, b, out var at)) yield return at;
    }

    public static bool Cross(Vector2 p, Vector2 q, Vector2 a, Vector2 b, out Vector2 at)
    {
        at = Vector2.zero;
        var r = q - p;
        var s = b - a;
        float d = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(d) < 1e-6f) return false;
        float t = ((a.x - p.x) * s.y - (a.y - p.y) * s.x) / d;
        float u = ((a.x - p.x) * r.y - (a.y - p.y) * r.x) / d;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        at = p + r * t;
        return true;
    }

    public static float Steepest(ISettlementGround g, FjordTownWay way, out Vector2 where)
    {
        float worst = 0f;
        where = way.line[0];
        for (int i = 1; i < way.line.Length; i++)
        {
            var a = way.line[i - 1];
            var b = way.line[i];
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 2f));
            for (int k = 0; k < n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                var q = Vector2.Lerp(a, b, (k + 1) / (float)n);
                float grade = Mathf.Abs(H(g, q) - H(g, p)) / Mathf.Max(0.01f, Vector2.Distance(p, q));
                if (grade > worst)
                {
                    worst = grade;
                    where = p;
                }
            }
        }
        return worst;
    }

    public static List<(string way, string bound, Vector2 at)> Breaches(FjordTownPlan plan)
    {
        var bounds = new List<FjordTownBound>(plan.Bounds);
        foreach (var p in plan.village.plots)
            for (int i = 0; i < p.edge.Length; i++)
                if (p.bounds[i] != FjordBound.None) bounds.Add(new FjordTownBound(p.name, FjordTownBoundKind.DryStoneWall, p.edge[i], p.edge[(i + 1) % p.edge.Length]));
        var found = new List<(string, string, Vector2)>();
        foreach (var w in plan.ways)
            foreach (var b in bounds)
                foreach (var at in Crossings(w.line, b.a, b.b))
                {
                    bool open = false;
                    foreach (var o in plan.openings)
                        if (o.of == b.of && Vector2.Distance(o.at, at) <= o.width * 0.5f + 0.4f) open = true;
                    if (!open) found.Add((w.name, b.of, at));
                }
        return found;
    }

    static void Earthworks(FjordTownPlan plan)
    {
        var g = plan.ground;
        foreach (var b in plan.buildings)
        {
            if (b.pad.Scarred) plan.earth.Add(new FjordTownEarth($"{b.name}'s cut", FjordTownEarthKind.Cut, b.pad.Corners, b.pad.floor, b.pad.cut, 0f));
            if (b.pad.Walled) plan.earth.Add(new FjordTownEarth($"{b.name}'s fill", FjordTownEarthKind.Fill, b.pad.Corners, b.pad.floor, 0f, b.pad.fill));
        }
        foreach (var p in plan.plots)
        {
            if (p.kind != FjordTownPlotKind.Terrace) continue;
            float cut = 0f, fill = 0f;
            foreach (var c in p.edge)
            {
                cut = Mathf.Max(cut, H(g, c) - p.floor);
                fill = Mathf.Max(fill, p.floor - H(g, c));
            }
            plan.earth.Add(new FjordTownEarth($"{p.name}'s tread", FjordTownEarthKind.Terrace, p.edge, p.floor, cut, fill));
        }
        var quay = plan.ways[0];
        var edge = new List<Vector2>();
        foreach (var p in quay.line) edge.Add(p + V(-2f, 0f));
        for (int i = quay.line.Length - 1; i >= 0; i--) edge.Add(quay.line[i] + V(2f, 0f));
        float top = 0f;
        foreach (var p in quay.line) top = Mathf.Max(top, H(g, p));
        plan.earth.Add(new FjordTownEarth("the wharf's crib", FjordTownEarthKind.Quay, edge.ToArray(), top + 0.3f, 0f, top + 0.3f + 1.5f));
    }
}
