using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town on the fjord ground's delta (C152), beside the fjord village and grown out of it over a bridge: the wharf's gabled store rows on the holm between the river and the delta's old channel, the market at the holm's head, the street north with its church, rectory and school, fishermen's cottages and boathouses on the west shore, potato terraces stepped up the west scree cone with a cotter's switchback above, three farm yards and their walled meadows on the east bank, and the fall's mill on the fan; every building's pad chosen from the ground, every row and lot measured off the ground's own edges, every choice fixed data or a fixed hash of the place.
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

    static float H(ISettlementGround g, Vector2 p) => g.Height(p.x, p.y);

    static float Unit(Vector2 at, int salt) => 0.5f + 0.5f * SettlementSums.Hash(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    static int Pick(Vector2 at, int salt, int count) => Mathf.Min(count - 1, Mathf.FloorToInt(Unit(at, salt) * count));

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

    static float RiverEast(ISettlementGround g, float z, float from)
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

    static float WestTo(ISettlementGround g, float z, float from, float high)
    {
        for (float x = from; x > from - 120f; x -= 0.25f)
            if (g.Height(x, z) >= high) return x;
        return from - 120f;
    }

    static float EastTo(ISettlementGround g, float z, float from, float high)
    {
        for (float x = from; x < from + 120f; x += 0.25f)
            if (g.Height(x, z) >= high) return x;
        return from + 120f;
    }

    static float ShoreSouth(ISettlementGround g, float x, float from)
    {
        for (float z = from; z > from - 60f; z -= 0.25f)
            if (g.Height(x, z) < 0.35f) return z;
        return from - 60f;
    }

    static Vector2 Facing(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static Vector2 DoorOf(FjordPad pad, float faces)
    {
        var f = Facing(faces);
        float a = Vector2.Dot(f, pad.Along), c = Vector2.Dot(f, pad.Across);
        return Mathf.Abs(a) * pad.size.y > Mathf.Abs(c) * pad.size.x ? pad.centre + pad.Along * (Mathf.Sign(a) * pad.size.x * 0.5f) : pad.centre + pad.Across * (Mathf.Sign(c) * pad.size.y * 0.5f);
    }

    static float Angle(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

    static readonly string[] Trades = { "fisherman", "skipper", "boatwright", "cooper", "carpenter", "tailor", "shoemaker", "carter", "sailmaker", "ropemaker", "pilot", "post rider", "widow taking lodgers", "day labourer", "trader", "net maker" };

    public static int PeopleOf(Vector2 at, int households)
    {
        int n = 0;
        for (int k = 0; k < households; k++) n += 3 + Pick(at, 811 + k, 5);
        return n;
    }

    static bool Free(FjordTownPlan plan, FjordPad pad)
    {
        var g = plan.ground;
        foreach (var b in plan.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        foreach (var b in plan.village.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        return true;
    }

    static int Add(FjordTownPlan plan, string name, FjordTownUse use, FjordTownQuarter quarter, Vector2 at, float along, float across, float turn, FjordVillage.Rule rule, float eaves, FjordTownRoof roof, float pitch, FjordTownPaint paint, int floors, float faces, string household, string trade, int households, float porch = 0f)
    {
        var g = plan.ground;
        var pad = FjordVillage.PadOn(g, at, new Vector2(along, across), turn, rule);
        if (!Free(plan, pad)) return -1;
        var middle = DoorOf(pad, faces);
        var outward = (middle - pad.centre).normalized;
        int age = 15 + Mathf.RoundToInt(Unit(at, 812) * 170f);
        plan.buildings.Add(new FjordTownBuilding(name, use, quarter, pad, eaves, roof, pitch, paint, floors, age, household, trade, households, PeopleOf(at, households), middle, outward, porch));
        var laid = plan.buildings[plan.buildings.Count - 1];
        plan.buildings[plan.buildings.Count - 1] = laid.Doored(middle + laid.Side * FjordTownKit.DoorOff(laid.HalfWide * 2f, laid.HalfDeep * 2f, use, paint, floors, SeedOf(plan.buildings.Count - 1)));
        return plan.buildings.Count - 1;
    }

    static FjordTownBoundKind[] All(int n, FjordTownBoundKind b)
    {
        var a = new FjordTownBoundKind[n];
        for (int i = 0; i < n; i++) a[i] = b;
        return a;
    }

    public static FjordTownPlan Make(FjordVillagePlan village)
    {
        var plan = new FjordTownPlan(village);
        Wharf(plan);
        MarketPlace(plan);
        Street(plan);
        Shore(plan);
        Scree(plan);
        Farms(plan);
        Mill(plan);
        DoorPaths(plan);
        Openings(plan);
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

    static readonly FjordTownPaint[] WharfPaints =
    {
        FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.White, FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.Red,
        FjordTownPaint.Red, FjordTownPaint.White, FjordTownPaint.Bare, FjordTownPaint.Ochre, FjordTownPaint.Red, FjordTownPaint.White,
    };

    static void Wharf(FjordTownPlan plan)
    {
        var g = plan.ground;
        var quay = new List<Vector2>();
        for (float z = 547f; z <= 654f; z += 2.5f) quay.Add(V(RiverWest(g, z) - 1f, z));
        plan.ways.Add(new FjordTownWay("the wharf", FjordTownWayKind.Quay, 4f, quay.ToArray()));
        var lane = new List<Vector2>();
        string[] rows = { "the first row", "the second row", "the third row", "the fourth row", "the fifth row", "the sixth row" };
        var backs = new float[rows.Length];
        for (int k = 0; k < rows.Length; k++)
        {
            float z = GardZ(k);
            backs[k] = float.MaxValue;
            for (int side = -1; side <= 1; side += 2)
            {
                float zc = z + side * (PassageWide * 0.5f + 0.05f + GardWide * 0.5f), edge = BankWest(g, zc, GardWide * 0.5f), lx = BackLaneX(g, zc);
                var (storeDeep, backDeep) = DepthsAt(g, zc);
                var at = V(edge - QuayBack - storeDeep * 0.5f, zc);
                int floors = 2 + Pick(at, 821, 2);
                var paint = WharfPaints[k * 2 + (side > 0 ? 1 : 0)];
                float faces = side > 0 ? 270f : 90f;
                Add(plan, $"{rows[k]}'s {(side > 0 ? "north" : "south")} store", FjordTownUse.WharfStore, FjordTownQuarter.Wharf, at, storeDeep, GardWide, 0f, FjordVillage.Rule.OnGround, 2.6f * floors + 0.4f, FjordTownRoof.Board, 52f, paint, floors, faces, null, "stockfish merchant", 0);
                backs[k] = Mathf.Min(backs[k], edge - QuayBack - storeDeep - 0.6f);
                if (side > 0) plan.works.Add(new FjordTownWork($"{rows[k]}'s crane", FjordTownWorkKind.Crane, V(edge - QuayBack + 0.3f, zc), V(edge + 0.8f, zc), 0.5f, 2.6f * floors + 2f));
                if (backDeep < 6f) continue;
                var home = V(edge - QuayBack - storeDeep - 1f - backDeep * 0.5f, zc);
                int households = side > 0 ? 2 : 3 + Pick(home, 823, 2);
                string who = side > 0 ? $"{rows[k]}'s merchant" : $"{rows[k]}'s hands";
                if (Add(plan, $"{rows[k]}'s {(side > 0 ? "merchant's house" : "lodging")}", FjordTownUse.WharfHouse, FjordTownQuarter.Wharf, home, backDeep, GardWide, 0f, FjordVillage.Rule.OnGround, 5.6f, FjordTownRoof.Board, 50f, paint, 2, faces, who, side > 0 ? "stockfish merchant" : "wharf hand", households) < 0) continue;
                lane.Add(V(lx, zc - GardWide * 0.5f - 0.2f));
                lane.Add(V(lx, zc + GardWide * 0.5f + 0.2f));
            }
        }
        lane.Sort((p, q) => p.y.CompareTo(q.y));
        plan.ways.Add(new FjordTownWay("the holm lane", FjordTownWayKind.Lane, 2.6f, lane.ToArray()));
        for (int k = 0; k < rows.Length; k++)
        {
            float z = GardZ(k);
            bool onLane = z > lane[0].y && z < lane[lane.Count - 1].y;
            float end = onLane ? LineX(lane.ToArray(), z) + 1.4f : backs[k];
            plan.ways.Add(new FjordTownWay($"{rows[k]}'s passage", FjordTownWayKind.Passage, PassageWide, V(RiverWest(g, z) - 3f, z), V(end, z)));
            if (k % 2 == 1 && onLane)
            {
                var fire = V(end - 1.4f - 4.9f, z + 0.5f);
                var pad = FjordVillage.PadOn(g, fire, new Vector2(4.5f, 4.5f), 0f, FjordVillage.Rule.OnGround);
                if (pad.low > 0.6f && pad.floor > g.Water + 1.2f)
                    Add(plan, $"{rows[k]}'s fire house", FjordTownUse.FireHouse, FjordTownQuarter.Wharf, fire, 4.5f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Slate, 38f, FjordTownPaint.Bare, 1, 0f, null, "the row's kitchen", 0);
            }
        }
        var tip = quay[quay.Count - 1] - V(2.2f, 0f);
        plan.ways.Add(new FjordTownWay("the holm bridge", FjordTownWayKind.Bridge, 3f, tip, V(386f, 688f)));
    }

    static void MarketPlace(FjordTownPlan plan)
    {
        var g = plan.ground;
        var square = new[] { V(366f, 694f), V(410f, 697f), V(412f, 728f), V(364f, 731f) };
        plan.plots.Add(new FjordTownPlot("the market", "the town", FjordTownPlotKind.Square, square, All(4, FjordTownBoundKind.None)));
        plan.ways.Add(new FjordTownWay("the market's way", FjordTownWayKind.Street, 5f, V(386f, 688f), V(386f, 705f), V(378f, 722f), V(377.5f, 732f)));
        float z = 712f, west = BankTop(g, z, RiverWest(g, z, 400f), -1f) - 1.5f, east = BankTop(g, z, RiverEast(g, z, RiverWest(g, z, 400f)), 1f) + 1.5f;
        plan.ways.Add(new FjordTownWay("the market's river way", FjordTownWayKind.Lane, 3.5f, V(386f, 705f), V(west, z)));
        plan.ways.Add(new FjordTownWay("the river bridge", FjordTownWayKind.Bridge, 3.5f, V(west, z), V(east, z)));
        plan.ways.Add(new FjordTownWay("the bridge lane", FjordTownWayKind.Lane, 3.2f, V(east, z), V(455f, 701f)));
        Add(plan, "the merchant's house", FjordTownUse.MerchantHouse, FjordTownQuarter.Market, V(398f, 740f), 15f, 9f, 2f, FjordVillage.Rule.OnGround, 6.2f, FjordTownRoof.Slate, 40f, FjordTownPaint.White, 2, 270f, "the merchant", "merchant and shipowner", 2);
        Add(plan, "the merchant's warehouse", FjordTownUse.Loft, FjordTownQuarter.Market, V(410f, 726f), 7f, 11f, 2f, FjordVillage.Rule.OnGround, 5.4f, FjordTownRoof.Board, 48f, FjordTownPaint.Red, 2, 180f, "the merchant", "merchant and shipowner", 0);
        Add(plan, "the inn", FjordTownUse.Inn, FjordTownQuarter.Market, V(358f, 724f), 9f, 14f, -3f, FjordVillage.Rule.OnGround, 6f, FjordTownRoof.Slate, 42f, FjordTownPaint.Ochre, 2, 0f, "the innkeeper", "innkeeper", 2);
        Add(plan, "the customs house", FjordTownUse.CustomsHouse, FjordTownQuarter.Market, V(399f, 691f), 8f, 6f, 4f, FjordVillage.Rule.OnGround, 3.2f, FjordTownRoof.Slate, 40f, FjordTownPaint.White, 1, 180f, "the customs man", "customs officer", 1);
        Add(plan, "the bakery", FjordTownUse.Bakery, FjordTownQuarter.Market, V(357f, 705.2f), 7f, 9f, -5f, FjordVillage.Rule.OnGround, 3f, FjordTownRoof.Turf, 34f, FjordTownPaint.Red, 1, 0f, "the baker", "baker", 1);
        plan.works.Add(new FjordTownWork("the market well", FjordTownWorkKind.Well, V(392f, 716f), V(393.4f, 716f), 1.4f, 0.8f));
    }

    public static readonly Vector2[] StreetLine = { V(377.5f, 732f), V(376f, 760f), V(373f, 795f), V(375f, 830f), V(381f, 862f), V(387f, 884f) };

    static Vector2 PointAt(Vector2[] line, float s, out Vector2 along)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (s <= l || i == line.Length - 1)
            {
                along = (line[i] - line[i - 1]).normalized;
                return Vector2.Lerp(line[i - 1], line[i], Mathf.Clamp01(s / l));
            }
            s -= l;
        }
        along = Vector2.up;
        return line[line.Length - 1];
    }

    public static readonly Vector2[] BackStreetLine = { V(365f, 712.5f), V(341f, 713.5f), V(329.5f, 723f), V(329f, 787f), V(343.5f, 795f), V(346f, 850f), V(350f, 874f), V(371f, 881f), V(386.5f, 883.5f) };

    public static float LineX(Vector2[] line, float z)
    {
        for (int i = 1; i < line.Length; i++)
        {
            var a = line[i - 1];
            var b = line[i];
            if ((z - a.y) * (z - b.y) <= 0f && Mathf.Abs(b.y - a.y) > 1e-3f) return Mathf.Lerp(a.x, b.x, (z - a.y) / (b.y - a.y));
        }
        return float.NaN;
    }

    enum LotStyle { Town, Back }

    static void Street(FjordTownPlan plan)
    {
        var g = plan.ground;
        plan.ways.Add(new FjordTownWay("the street", FjordTownWayKind.Street, 5f, StreetLine));
        plan.ways.Add(new FjordTownWay("the back street", FjordTownWayKind.Lane, 3.2f, BackStreetLine));
        int n = 0;
        float BackOf(float z) => LineX(BackStreetLine, z);
        float street = new FjordTownWay("", FjordTownWayKind.Street, 5f, StreetLine).Length, back = new FjordTownWay("", FjordTownWayKind.Lane, 3.2f, BackStreetLine).Length;
        Lots(plan, StreetLine, 1, 16f, street, ref n, LotStyle.Town, (z, x) => Mathf.Clamp(RiverWest(g, z, x) - 5f - x, 14f, 40f));
        Lots(plan, StreetLine, -1, 70f, street - 16f, ref n, LotStyle.Town, (z, x) => Mathf.Clamp(x - (float.IsNaN(BackOf(z)) ? x - 30f : BackOf(z) + 2.4f), 12f, 40f));
        Churchyard(plan);
        int m = 0;
        Lots(plan, BackStreetLine, -1, 121f, back - 30f, ref m, LotStyle.Back, (z, x) => Mathf.Clamp(x - WestTo(g, z, x, 3.2f) - 0.5f, 9f, 26f));
        Lots(plan, BackStreetLine, 1, 2f, 25f, ref m, LotStyle.Back, (z, x) => Mathf.Clamp(743.2f - z, 9f, 26f));
    }

    static void Lots(FjordTownPlan plan, Vector2[] line, int side, float s, float length, ref int n, LotStyle style, System.Func<float, float, float> depthOf)
    {
        var g = plan.ground;
        float half = style == LotStyle.Town ? 3f : 2.1f;
        int lot = 0;
        var last = FjordTownPaint.Red;
        while (s < length - 8f)
        {
            var a = PointAt(line, s, out var da);
            float front = style == LotStyle.Town ? 11f + 5f * Unit(a, 831 + side) : 9f + 4f * Unit(a, 861);
            if (s + front > length - 2f) break;
            var b = PointAt(line, s + front, out var db);
            var na = side < 0 ? new Vector2(-da.y, da.x) : new Vector2(da.y, -da.x);
            var nb = side < 0 ? new Vector2(-db.y, db.x) : new Vector2(db.y, -db.x);
            var fa = a + na * half;
            var fb = b + nb * half;
            float deepA = depthOf(fa.y, fa.x), deepB = depthOf(fb.y, fb.x);
            var edge = side < 0 ? new[] { fa, fa + na * deepA, fb + nb * deepB, fb } : new[] { fa, fb, fb + nb * deepB, fa + na * deepA };
            var mid = (fa + fb) * 0.5f;
            var dir = (fb - fa).normalized;
            var outward = (na + nb).normalized;
            FjordTownUse use = style == LotStyle.Back ? FjordTownUse.Cottage : FjordTownUse.TownHouse;
            if (style == LotStyle.Town && side < 0 && lot == 0) use = FjordTownUse.Rectory;
            if (style == LotStyle.Town && side > 0 && lot == 1) use = FjordTownUse.School;
            bool gable = use != FjordTownUse.Rectory && use != FjordTownUse.School && Unit(mid, 833) < 0.45f;
            float wide = use == FjordTownUse.Rectory ? 13f : style == LotStyle.Back ? (gable ? 6f : Mathf.Min(front - 2f, 7.5f + 1.5f * Unit(mid, 862))) : gable ? 7f + 1.5f * Unit(mid, 834) : Mathf.Min(front - 2.2f, 10f + 3f * Unit(mid, 835));
            float deep = use == FjordTownUse.Rectory ? 8f : style == LotStyle.Back ? (gable ? 7.5f + Unit(mid, 863) : 5.5f) : gable ? 10f + 2f * Unit(mid, 836) : 7f + Unit(mid, 837);
            float ways = Unit(mid, 868), room0 = Mathf.Min(deepA, deepB) - deep, set = style == LotStyle.Back ? 1.2f + Unit(mid, 864) : 2.5f + 1.5f * Unit(mid, 838);
            if (style == LotStyle.Town && ways < 0.24f && room0 > 13f) set += 2.4f + 1.6f * Unit(mid, 869);
            if (style == LotStyle.Back && ways < 0.3f && room0 > 9f) set += 1.6f;
            float aslant = use != FjordTownUse.Rectory && ways > 0.7f ? (Unit(mid, 870) < 0.5f ? -1f : 1f) * (3f + 5f * Unit(mid, 871)) : 0f;
            float porch = use == FjordTownUse.TownHouse && set > 3.1f || use == FjordTownUse.Cottage && set > 2.4f ? (Unit(mid, 872) < 0.6f ? 1.25f : 0f) : 0f;
            var at = mid + outward * (set + deep * 0.5f);
            float turn = (gable ? Angle(outward) : Angle(dir)) + aslant;
            int floors = use == FjordTownUse.School || style == LotStyle.Back ? 1 : use == FjordTownUse.Rectory ? 2 : 1 + (Unit(mid, 839) < 0.62f ? 1 : 0);
            int households = use == FjordTownUse.School ? 1 : use == FjordTownUse.Rectory ? 2 : style == LotStyle.Back ? 1 + (Unit(mid, 865) < 0.4f ? 1 : 0) : floors + Pick(mid, 840, 2);
            var paint = use == FjordTownUse.Rectory ? FjordTownPaint.White : style == LotStyle.Back ? new[] { FjordTownPaint.Red, FjordTownPaint.Bare, FjordTownPaint.Tar, FjordTownPaint.Red }[Pick(mid, 866, 4)] : new[] { FjordTownPaint.Red, FjordTownPaint.Red, FjordTownPaint.Red, FjordTownPaint.White, FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.White, FjordTownPaint.Bare }[Pick(mid, 841, 8)];
            if (style == LotStyle.Town && paint == last && use != FjordTownUse.Rectory) paint = FjordTownPaint.Red;
            last = paint;
            var roof = style == LotStyle.Back ? (Pick(mid, 867, 4) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf) : new[] { FjordTownRoof.Slate, FjordTownRoof.Slate, FjordTownRoof.Turf, FjordTownRoof.Turf, FjordTownRoof.Slate, FjordTownRoof.Board }[Pick(mid, 842, 6)];
            n++;
            string trade = use == FjordTownUse.Rectory ? "priest" : use == FjordTownUse.School ? "schoolmaster" : Trades[Pick(mid, 843, Trades.Length)];
            string name = use == FjordTownUse.Rectory ? "the rectory" : use == FjordTownUse.School ? "the school" : style == LotStyle.Back ? $"back street cottage {n}" : $"street house {n}";
            string owner = use == FjordTownUse.Rectory ? "the priest" : use == FjordTownUse.School ? "the schoolmaster" : $"the {trade} of {name}";
            int built = Add(plan, name, use, FjordTownQuarter.Street, at, gable ? deep : wide, gable ? wide : deep, turn, FjordVillage.Rule.OnGround, 2.7f * floors + 0.3f - (style == LotStyle.Back ? 0.6f : 0f), roof, gable ? 45f : 38f, paint, floors, Angle(-outward) + aslant, owner, trade, households, porch);
            if (built >= 0)
            {
                var sides = FjordTownBoundKind.RoundpoleFence;
                var front0 = style == LotStyle.Back ? FjordTownBoundKind.RoundpoleFence : FjordTownBoundKind.PicketFence;
                var back0 = side < 0 ? FjordTownBoundKind.DryStoneWall : FjordTownBoundKind.RoundpoleFence;
                var bounds = side < 0 ? new[] { sides, back0, sides, front0 } : new[] { front0, sides, back0, sides };
                plan.plots.Add(new FjordTownPlot($"{name}'s yard and garden", owner, FjordTownPlotKind.Yard, edge, bounds));
                var house = plan.buildings[built].pad;
                float behind = Mathf.Abs(Vector2.Dot(house.Along * house.size.x * 0.5f, outward)) + Mathf.Abs(Vector2.Dot(house.Across * house.size.y * 0.5f, outward));
                float room = Mathf.Min(deepA, deepB) - set - (house.centre - mid).magnitude - behind;
                int kind = use == FjordTownUse.Rectory ? 2 : style == LotStyle.Back ? 1 : Pick(mid, 844, 3);
                if (kind == 2 && room < BarnDeep + BarnBefore + 1.2f) kind = 1;
                var shed = kind == 0 ? (FjordTownUse.Loft, 4.6f + 1f * Unit(mid, 846), 4.6f + 0.6f * Unit(mid, 847), 4.0f + 0.9f * Unit(mid, 848), FjordTownRoof.Board) : kind == 1 ? (FjordTownUse.Woodshed, 4.5f, 3.2f, 2.3f, FjordTownRoof.Turf) : (FjordTownUse.Barn, 10f, BarnDeep, 3.6f, FjordTownRoof.Turf);
                if (room > shed.Item3 + 2.5f)
                {
                    var sat = house.centre + outward * (behind + Mathf.Min(4f, room - shed.Item3 - 1.2f) + shed.Item3 * 0.5f) + dir * ((Unit(mid, 845) - 0.5f) * Mathf.Max(0f, front - shed.Item2 - 3f));
                    Add(plan, $"{name}'s {shed.Item1.ToString().ToLowerInvariant()}", shed.Item1, FjordTownQuarter.Street, sat, shed.Item2, shed.Item3, Angle(dir), FjordVillage.Rule.OnGround, shed.Item4, shed.Item5, 35f, shed.Item1 == FjordTownUse.Loft ? FjordTownPaint.Bare : paint, 1, Angle(-outward), owner, trade, 0);
                }
            }
            s += front;
            lot++;
        }
    }

    static void Churchyard(FjordTownPlan plan)
    {
        var g = plan.ground;
        float east = 372.5f;
        var yard = new[] { V(333.5f, 744f), V(east + 0.5f, 744f), V(east - 0.5f, 786f), V(333.5f, 786f) };
        plan.plots.Add(new FjordTownPlot("the churchyard", "the parish", FjordTownPlotKind.Churchyard, yard, All(4, FjordTownBoundKind.DryStoneWall)));
        Add(plan, "the church", FjordTownUse.Church, FjordTownQuarter.Church, V(354f, 765f), 26f, 10f, 0f, FjordVillage.Rule.OnGround, 6.2f, FjordTownRoof.Slate, 50f, FjordTownPaint.White, 1, 180f, null, "the parish", 0);
        plan.ways.Add(new FjordTownWay("the church path", FjordTownWayKind.Path, 1.8f, V(376f, 772.5f), V(339f, 772.5f), V(339f, 765f), V(341f, 765f)));
    }

    static void Shore(FjordTownPlan plan)
    {
        var g = plan.ground;
        var lane = new[] { V(326f, 537f), V(323.5f, 585f), V(326.5f, 630f), V(333f, 664f), V(350f, 688f), V(366f, 703f) };
        plan.ways.Add(new FjordTownWay("the shore lane", FjordTownWayKind.Lane, 3f, lane));
        plan.ways.Add(new FjordTownWay("the swale footbridge", FjordTownWayKind.Bridge, 1.6f, V(324.5f, 604.5f), V(BackLaneX(g, 604.5f), 604.5f)));
        int k = 0;
        for (float x = 306f; x <= 346f; x += 6.2f)
        {
            float shore = ShoreSouth(g, x, 540f);
            var at = V(x, shore + 0.6f + 4.5f);
            k++;
            Add(plan, $"boathouse {k}", FjordTownUse.Boathouse, FjordTownQuarter.Shore, at, 9f, 4.8f, 90f, FjordVillage.Rule.Level, 2.2f, Pick(at, 851, 3) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 34f, Pick(at, 852, 2) == 0 ? FjordTownPaint.Tar : FjordTownPaint.Bare, 1, 270f, "the boat's crew", "fisherman", 0);
            plan.works.Add(new FjordTownWork($"boathouse {k}'s hard", FjordTownWorkKind.Slipway, V(x, shore + 0.5f), V(x, shore - 5f), 3f, 0f));
        }
        plan.ways.Add(new FjordTownWay("the boathouses' hard", FjordTownWayKind.Path, 2.5f, V(326f, 537f), V(302f, 541.5f)));
        Add(plan, "the smokehouse", FjordTownUse.Smokehouse, FjordTownQuarter.Shore, V(307f, 586f), 4f, 4f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Turf, 36f, FjordTownPaint.Bare, 1, 0f, null, "fish smoking", 0);
        Add(plan, "the tar house", FjordTownUse.TarHouse, FjordTownQuarter.Shore, V(339f, 547f), 5f, 4f, 0f, FjordVillage.Rule.OnGround, 2.3f, FjordTownRoof.Slate, 30f, FjordTownPaint.Tar, 1, 180f, null, "tar boiling", 0);
        for (int r = 0; r < 4; r++)
        {
            float z = 550f + 7.5f * r;
            plan.works.Add(new FjordTownWork($"the {new[] { "first", "second", "third", "fourth" }[r]} fish rack", FjordTownWorkKind.FishRack, V(304f, z), V(318f + r, z), 1.6f, 3.2f));
        }
        plan.works.Add(new FjordTownWork("the shore net rack", FjordTownWorkKind.NetRack, V(329.5f, 552f), V(329.5f, 566f), 0.4f, 2.2f));
        var spots = new List<(Vector2 at, float faces)>
        {
            (V(313f, 595f), 0f), (V(313.5f, 606f), 0f), (V(339.5f, 643f), 190f), (V(343.5f, 654.5f), 200f), (V(349f, 665f), 215f), (V(357f, 673.5f), 225f), (V(366.5f, 681f), 235f),
        };
        int c = 0;
        foreach (var (at, faces) in spots)
        {
            c++;
            string name = $"shore cottage {c}";
            int households = 1 + (Unit(at, 853) < 0.35f ? 1 : 0);
            string trade = Pick(at, 854, 3) == 0 ? "net maker" : "fisherman";
            float turn = faces + 90f + (Unit(at, 855) - 0.5f) * 8f;
            int built = Add(plan, name, FjordTownUse.Cottage, FjordTownQuarter.Shore, at, 6.5f, 4.6f, turn, FjordVillage.Rule.OnGround, 2.2f, Pick(at, 856, 4) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 32f, Pick(at, 857, 3) == 0 ? FjordTownPaint.Red : FjordTownPaint.Tar, 1, faces, $"the {trade}'s household of {name}", trade, households);
            if (built >= 0) plan.plots.Add(new FjordTownPlot($"{name}'s yard", $"the {trade}'s household of {name}", FjordTownPlotKind.Yard, Yard(plan.buildings[built].pad, Facing(faces), 0.5f, 2.4f), All(4, FjordTownBoundKind.RoundpoleFence)));
        }
    }

    static Vector2[] Yard(FjordPad pad, Vector2 front, float before, float behind)
    {
        var c = pad.Corners;
        var edge = new Vector2[4];
        for (int i = 0; i < 4; i++)
        {
            var d = c[i] - pad.centre;
            var side = d - front * Vector2.Dot(d, front);
            edge[i] = c[i] + side.normalized * 0.8f + (Vector2.Dot(d, front) > 0f ? front * before : -front * behind);
        }
        var mid = pad.centre;
        var list = new List<Vector2>(edge);
        list.Sort((a, b) => Mathf.Atan2(a.y - mid.y, a.x - mid.x).CompareTo(Mathf.Atan2(b.y - mid.y, b.x - mid.x)));
        return list.ToArray();
    }

    public const float TerraceFrom = 612f, TerraceTo = 676f, TerraceStepsZ = 641f;

    public static float TerraceFloor(int i) => TerraceFoot + 1f + TerraceRise * i;

    public static Vector2[] Contour(ISettlementGround g, float high, float from, float to, float step = 4f)
    {
        var line = new List<Vector2>();
        for (float z = from; z <= to + 0.01f; z += step) line.Add(V(WestTo(g, z, 336f, high), z));
        return line.ToArray();
    }

    static void Scree(FjordTownPlan plan)
    {
        var g = plan.ground;
        var walls = new List<Vector2[]>();
        for (int i = 0; i <= Terraces; i++) walls.Add(Contour(g, TerraceFloor(i) - 1f, TerraceFrom, TerraceTo));
        for (int i = 0; i < Terraces; i++)
        {
            float foot = i == 0 ? TerraceFoot : TerraceFloor(i - 1);
            plan.walls.Add(new FjordTownWall($"terrace {i + 1}'s wall", FjordTownBoundKind.RetainingWall, TerraceFloor(i) - foot, TerraceFloor(i), walls[i]));
            var low = walls[i];
            var high = walls[i + 1];
            var edge = new List<Vector2>(low);
            for (int k = high.Length - 1; k >= 0; k--) edge.Add(high[k]);
            var bounds = new FjordTownBoundKind[edge.Count];
            bounds[low.Length - 1] = FjordTownBoundKind.DryStoneWall;
            bounds[edge.Count - 1] = FjordTownBoundKind.DryStoneWall;
            string owner = i < 2 ? "the shore cottagers" : i < 4 ? "the rectory" : "the high cotter";
            plan.plots.Add(new FjordTownPlot($"terrace {i + 1}", owner, FjordTownPlotKind.Terrace, edge.ToArray(), bounds, TerraceFloor(i)));
        }
        var steps = new List<Vector2> { V(LineX(plan.ways.Find(w => w.name == "the shore lane").line, TerraceStepsZ), TerraceStepsZ) };
        for (int i = 0; i <= Terraces; i++) steps.Add(V(WestTo(g, TerraceStepsZ, 336f, TerraceFloor(i) - 1f) - 0.6f, TerraceStepsZ));
        plan.ways.Add(new FjordTownWay("the terrace steps", FjordTownWayKind.Steps, 1.4f, steps.ToArray()));
        for (int i = 0; i < Terraces; i++)
            for (int k = 1; k < walls[i].Length; k++)
                foreach (var at in Crossings(steps.ToArray(), walls[i][k - 1], walls[i][k]))
                    plan.openings.Add(new FjordTownOpening(FjordTownOpeningKind.Steps, $"terrace {i + 1}'s wall", "the terrace steps", at, 1.6f));
        var top = steps[steps.Count - 1];
        var zig = new List<Vector2> { top };
        float h = TerraceFloor(Terraces) - 1f;
        float z = top.y;
        int dir = 1;
        var houses = new List<(Vector2 at, int dir)>();
        for (int leg = 0; leg < 5; leg++)
        {
            for (int k = 1; k <= 8; k++)
            {
                float zk = z + dir * 13f * k / 8f;
                zig.Add(V(ContourNear(g, zk, zig[zig.Count - 1].x, h + 3f * k / 8f), zk));
            }
            h += 3f;
            z += dir * 13f;
            if (leg == 1 || leg == 4) houses.Add((zig[zig.Count - 1], dir));
            dir = -dir;
        }
        plan.ways.Add(new FjordTownWay("the cotters' zig-zag", FjordTownWayKind.Path, 1.2f, zig.ToArray()));
        string[] names = { "the high cotter's house", "the top cotter's house" };
        for (int k = 0; k < houses.Count; k++)
        {
            var (p, d) = houses[k];
            var fall = SettlementSums.Downhill(g, p.x, p.y).normalized;
            var along = new Vector2(-fall.y, fall.x);
            if (along.y * d < 0f) along = -along;
            var at = p + along * 5.4f;
            bool fits = false;
            foreach (float down in new[] { 0f, 1f, -1f })
                foreach (float reach in new[] { 5.4f, 4.6f, 6.2f, 7f, 7.8f, 8.6f })
                {
                    var spot = p + along * reach + fall * down;
                    var tried = FjordVillage.PadOn(g, spot, new Vector2(5.5f, 3.3f), Angle(along), FjordVillage.Rule.Level);
                    if (fits || Mathf.Max(tried.cut, tried.fill) > 2.4f) continue;
                    at = spot;
                    fits = true;
                }
            int built = Add(plan, names[k], FjordTownUse.Cottage, FjordTownQuarter.Scree, at, 5.5f, 3.3f, Angle(along), FjordVillage.Rule.Level, 2.1f, FjordTownRoof.Turf, 30f, FjordTownPaint.Bare, 1, Angle(-along), k == 0 ? "the high cotter" : "the top cotter", k == 0 ? "cotter and goatherd" : "cotter and basket maker", 1);
            if (built < 0) continue;
            var pad = plan.buildings[built].pad;
            var door = plan.buildings[built].door;
            plan.ways.Add(new FjordTownWay($"{names[k]}'s steps", FjordTownWayKind.Steps, 1f, door, door - along * 0.8f, p));
            if (pad.fill >= FjordVillage.EarthworkFrom)
            {
                var o = pad.centre + pad.Across * (Mathf.Sign(Vector2.Dot(pad.Across, fall)) * (pad.size.y * 0.5f + 0.8f));
                plan.walls.Add(new FjordTownWall($"{names[k]}'s wall", FjordTownBoundKind.RetainingWall, pad.fill, pad.floor - FjordVillage.FootingHigh, o - pad.Along * (pad.size.x * 0.5f + 0.6f), o + pad.Along * (pad.size.x * 0.5f + 0.6f)));
            }
        }
    }

    static Vector2[] Track(ISettlementGround g)
    {
        var line = new List<Vector2> { V(455f, 701f) };
        foreach (float z in new[] { 716f, 745f, 772f, 800f, 830f, 852f, 874f })
        {
            float west = RiverWest(g, z, 400f);
            line.Add(V(Mathf.Max(BankTop(g, z, RiverEast(g, z, west), 1f) + 4.5f, 459f), z));
        }
        return line.ToArray();
    }

    static float TrackX(ISettlementGround g, float z)
    {
        var track = Track(g);
        for (int i = 1; i < track.Length; i++)
            if (z <= track[i].y || i == track.Length - 1) return Mathf.Lerp(track[i - 1].x, track[i].x, Mathf.Clamp01((z - track[i - 1].y) / (track[i].y - track[i - 1].y)));
        return track[track.Length - 1].x;
    }

    static Vector2[] Quad(ISettlementGround g, float z0, float z1, float x0From, float x1From)
    {
        float a0 = TrackX(g, z0) + x0From, a1 = TrackX(g, z1) + x0From;
        float b0 = x1From > 0f ? TrackX(g, z0) + x1From : EastTo(g, z0, 480f, 2.6f) - 1f;
        float b1 = x1From > 0f ? TrackX(g, z1) + x1From : EastTo(g, z1, 480f, 2.6f) - 1f;
        return new[] { V(a0, z0), V(b0, z0), V(b1, z1), V(a1, z1) };
    }

    static void Farms(FjordTownPlan plan)
    {
        var g = plan.ground;
        plan.ways.Add(new FjordTownWay("the farm track", FjordTownWayKind.Track, 3f, Track(g)));
        var smithy = V(TrackX(g, 716f) + 7f, 716f);
        plan.plots.Add(new FjordTownPlot("the smith's yard", "the smith", FjordTownPlotKind.Yard, Quad(g, 711f, 733f, 2.2f, 20f), All(4, FjordTownBoundKind.RoundpoleFence)));
        Add(plan, "the smithy", FjordTownUse.Smithy, FjordTownQuarter.Farms, smithy, 7f, 5.5f, 90f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Slate, 30f, FjordTownPaint.Bare, 1, 180f, "the smith", "smith", 0);
        Add(plan, "the smith's house", FjordTownUse.Cottage, FjordTownQuarter.Farms, V(TrackX(g, 727f) + 8f, 727f), 8f, 5.5f, 0f, FjordVillage.Rule.OnGround, 2.6f, FjordTownRoof.Turf, 32f, FjordTownPaint.Red, 1, 180f, "the smith", "smith", 1);
        plan.plots.Add(new FjordTownPlot("the smithy meadow", "the smith", FjordTownPlotKind.Field, Quad(g, 711f, 733f, 20f, -1f), All(4, FjordTownBoundKind.DryStoneWall)));
        string[] farms = { "the south farm", "the middle farm", "the north farm" };
        float[] at = { 748f, 800f, 852f };
        for (int k = 0; k < farms.Length; k++)
        {
            float z = at[k];
            string farm = farms[k];
            plan.plots.Add(new FjordTownPlot($"{farm}'s yard", farm, FjordTownPlotKind.Yard, Quad(g, z - 14f, z + 14f, 2.2f, 34f), All(4, FjordTownBoundKind.RoundpoleFence)));
            plan.plots.Add(new FjordTownPlot($"{farm}'s home field", farm, FjordTownPlotKind.Field, Quad(g, z - 14f, z + 14f, 34f, -1f), All(4, FjordTownBoundKind.DryStoneWall)));
            var o = V(TrackX(g, z), z);
            Add(plan, $"{farm}'s house", FjordTownUse.FarmHouse, FjordTownQuarter.Farms, o + V(10f, 8f), 12f, 6.5f, 0f, FjordVillage.Rule.OnGround, 5.4f, k == 1 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 38f, k == 1 ? FjordTownPaint.White : FjordTownPaint.Red, 2, 270f, $"{farm}'s farmer", "farmer", 2);
            Add(plan, $"{farm}'s loft", FjordTownUse.Loft, FjordTownQuarter.Farms, o + V(24f, 8.5f), 5f, 5f, 0f, FjordVillage.Rule.OnGround, 4.6f, FjordTownRoof.Board, 40f, FjordTownPaint.Bare, 2, 270f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s barn", FjordTownUse.Barn, FjordTownQuarter.Farms, o + V(18.3f, -6f), 14f, 8.5f, 0f, FjordVillage.Rule.OnGround, 4.4f, FjordTownRoof.Turf, 36f, FjordTownPaint.Red, 1, 90f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s byre", FjordTownUse.Byre, FjordTownQuarter.Farms, o + V(30.5f, 8f), 5f, 9f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Turf, 32f, FjordTownPaint.Bare, 1, 180f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s cotter's cottage", FjordTownUse.Cottage, FjordTownQuarter.Farms, o + V(7.4f, -8f), 6f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.2f, FjordTownRoof.Turf, 30f, FjordTownPaint.Bare, 1, 90f, $"{farm}'s cotter", "cotter and farmhand", 1);
            plan.ways.Add(new FjordTownWay($"{farm}'s field gate path", FjordTownWayKind.Path, 1.6f, o + V(0f, 0.5f), o + V(26f, 0.5f), o + V(40f, 0.5f)));
            plan.works.Add(new FjordTownWork($"{farm}'s hay rack", FjordTownWorkKind.HayRack, o + V(42f, -10f), o + V(42f, 10f), 0.5f, 1.8f));
        }
        float[] between = { 762f, 814f, 866f };
        float[] upto = { 786f, 838f, 878f };
        for (int k = 0; k < between.Length; k++)
        {
            string name = $"the {new[] { "lower", "upper", "head" }[k]} meadow";
            plan.plots.Add(new FjordTownPlot(name, farms[k], FjordTownPlotKind.Field, Quad(g, between[k], upto[k], 2.2f, -1f), All(4, FjordTownBoundKind.DryStoneWall)));
            var o = V(TrackX(g, (between[k] + upto[k]) * 0.5f), (between[k] + upto[k]) * 0.5f);
            plan.ways.Add(new FjordTownWay($"{name}'s gate path", FjordTownWayKind.Path, 1.6f, o + V(-1f, 0f), o + V(8f, 0f)));
            plan.works.Add(new FjordTownWork($"{name}'s hay rack", FjordTownWorkKind.HayRack, o + V(20f, -2f), o + V(38f, 0f), 0.5f, 1.8f));
        }
    }

    static void Mill(FjordTownPlan plan)
    {
        var g = plan.ground;
        var stream = g.Marks.LineOf(FanStream);
        Vector2 Near(float h)
        {
            var best = stream[0];
            foreach (var p in stream)
                if (Mathf.Abs(H(g, p) - h) < Mathf.Abs(H(g, best) - h)) best = p;
            return best;
        }
        Vector2 Across(Vector2 p)
        {
            var down = SettlementSums.Downhill(g, p.x, p.y).normalized;
            var n = new Vector2(-down.y, down.x);
            return n.y > 0f ? n : -n;
        }
        var millAt = Near(9f);
        var sawAt = Near(5.5f);
        var mill = millAt + Across(millAt) * 4.6f;
        var saw = sawAt + Across(sawAt) * 4.8f;
        var downMill = SettlementSums.Downhill(g, millAt.x, millAt.y).normalized;
        Add(plan, "the fall's mill", FjordTownUse.Mill, FjordTownQuarter.Mill, mill, 6f, 5f, Angle(downMill), FjordVillage.Rule.Level, 3.2f, FjordTownRoof.Turf, 34f, FjordTownPaint.Bare, 1, Angle(Across(millAt)), "the miller", "miller", 0);
        Add(plan, "the saw mill", FjordTownUse.Sawmill, FjordTownQuarter.Mill, saw, 12f, 4.5f, Angle(downMill), FjordVillage.Rule.Level, 2.8f, FjordTownRoof.Board, 26f, FjordTownPaint.Bare, 1, Angle(Across(sawAt)), "the miller", "sawyer", 0);
        foreach (var (d, a) in new[] { (6f, 11f), (10f, 11f), (2f, 11f), (14f, 10f), (8f, 13f), (12f, 13f), (16f, 12f) })
        {
            var house = mill + downMill * d + Across(millAt) * a;
            var pad = FjordVillage.PadOn(g, house, new Vector2(9f, 6f), Angle(Across(millAt)), FjordVillage.Rule.Level);
            if (Mathf.Max(pad.cut, pad.fill) > 1.6f || !Free(plan, pad)) continue;
            Add(plan, "the miller's house", FjordTownUse.MillHouse, FjordTownQuarter.Mill, house, 9f, 6f, Angle(Across(millAt)), FjordVillage.Rule.Level, 2.8f, FjordTownRoof.Turf, 32f, FjordTownPaint.Red, 1, Angle(-downMill), "the miller", "miller", 2);
            break;
        }
        plan.works.Add(new FjordTownWork("the mill race", FjordTownWorkKind.MillRace, Near(11f) + Across(millAt) * 1.5f, mill - Across(millAt) * 2.5f, 0.8f, 0.6f));
        float z = 340f, x = 530f;
        while (x > 480f && g.Height(x, z) > 0f) x -= 0.25f;
        var shore = V(x, z);
        plan.works.Add(new FjordTownWork("the mill landing", FjordTownWorkKind.Landing, shore + V(3f, 0f), shore - V(7f, 0f), 2.5f, 0.6f));
        var millDoor = plan.buildings.Find(b => b.use == FjordTownUse.Mill).door;
        plan.ways.Add(new FjordTownWay("the mill path", FjordTownWayKind.Path, 1.4f, shore + V(3f, 0f), saw + downMill * 7.5f + Across(sawAt) * 3.6f, saw + Across(sawAt) * 3.6f - downMill * 6.5f, millDoor + Across(millAt) * 0.8f, millDoor));
    }

    public static float Reach(FjordTownPlan plan, Vector2 p, int ways)
    {
        var g = plan.ground;
        float best = float.MaxValue;
        for (int i = 0; i < ways; i++)
        {
            var w = plan.ways[i];
            best = Mathf.Min(best, Mathf.Max(0f, FjordVillage.ToLine(w.line, p) - w.width * 0.5f));
        }
        return best;
    }

    public static bool Outbuilding(FjordTownUse use) => use is FjordTownUse.Loft or FjordTownUse.Barn or FjordTownUse.Byre or FjordTownUse.Woodshed or FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Mill or FjordTownUse.Sawmill;

    static void DoorPaths(FjordTownPlan plan)
    {
        var g = plan.ground;
        int ways = plan.ways.Count;
        foreach (var b in plan.buildings)
        {
            if (Outbuilding(b.use) || Reach(plan, b.door, ways) <= DoorReach) continue;
            var step = b.door + b.outward * (0.7f + b.porch);
            float far = float.MaxValue;
            var end = step;
            for (int i = 0; i < ways; i++)
            {
                var w = plan.ways[i];
                if (w.kind == FjordTownWayKind.Bridge || w.kind == FjordTownWayKind.Steps) continue;
                float d = FjordVillage.ToLine(w.line, step);
                if (d < far)
                {
                    far = d;
                    end = FjordVillage.NearestOn(w.line, step);
                }
            }
            plan.ways.Add(new FjordTownWay($"{b.name}'s path", FjordTownWayKind.Path, 1f, b.door, step, end));
        }
    }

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
        var g = plan.ground;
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

    static FjordTownOpeningKind OpeningFor(FjordTownBoundKind bound, FjordTownPlotKind plot) => bound switch
    {
        FjordTownBoundKind.RetainingWall => FjordTownOpeningKind.Steps,
        FjordTownBoundKind.DryStoneWall when plot == FjordTownPlotKind.Field || plot == FjordTownPlotKind.Terrace => FjordTownOpeningKind.Stile,
        _ => FjordTownOpeningKind.Gate,
    };

    static void Openings(FjordTownPlan plan)
    {
        var g = plan.ground;
        foreach (var w in plan.ways)
        {
            foreach (var p in plan.plots)
            {
                if (!System.Array.Exists(w.line, p.Holds)) continue;
                for (int i = 0; i < p.edge.Length; i++)
                {
                    if (p.bounds[i] == FjordTownBoundKind.None) continue;
                    foreach (var at in Crossings(w.line, p.edge[i], p.edge[(i + 1) % p.edge.Length]))
                    {
                        var kind = OpeningFor(p.bounds[i], p.kind);
                        float wide = w.kind == FjordTownWayKind.Track ? 3.2f : kind == FjordTownOpeningKind.Stile ? 0.9f : Mathf.Max(1.2f, w.width + 0.2f);
                        plan.openings.Add(new FjordTownOpening(kind, p.name, w.name, at, wide));
                    }
                }
            }
        }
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

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Make(FjordVillage.Make(ground)));

    public static SettlementPlan Settlement(FjordTownPlan plan)
    {
        var village = FjordVillage.Settlement(plan.village);
        var v = new SettlementPlan(Key);
        v.pads.AddRange(village.pads);
        v.buildings.AddRange(village.buildings);
        v.bounds.AddRange(village.bounds);
        v.gates.AddRange(village.gates);
        v.ways.AddRange(village.ways);
        v.boats.AddRange(village.boats);
        v.racks.AddRange(village.racks);
        v.things.AddRange(village.things);
        foreach (var b in plan.buildings) v.pads.Add(new EarthPad(b.pad.centre, b.pad.size.x, b.pad.size.y, -b.pad.turn, b.pad.floor, 0.6f));
        foreach (var p in plan.plots)
        {
            if (p.kind != FjordTownPlotKind.Terrace) continue;
            int n = p.edge.Length / 2;
            for (int k = 0; k + 1 < n; k++) v.pads.Add(SettlementPlan.Pad(new[] { p.edge[k], p.edge[k + 1], p.edge[2 * n - 2 - k], p.edge[2 * n - 1 - k] }, p.floor, 0f));
        }
        for (int i = 0; i < plan.buildings.Count; i++) v.buildings.Add(BuildingOf(plan.buildings[i], SeedOf(i)));
        foreach (var bound in plan.Bounds)
        {
            if (bound.kind is FjordTownBoundKind.None or FjordTownBoundKind.RetainingWall) continue;
            foreach (var clear in ClearOfHouses(plan, bound)) v.bounds.Add((clear, bound.kind switch { FjordTownBoundKind.DryStoneWall => VillageBound.DryStone, FjordTownBoundKind.PicketFence => VillageBound.Paling, _ => VillageBound.Rails }));
        }
        foreach (var w in plan.ways)
            if (w.kind is not FjordTownWayKind.Bridge and not FjordTownWayKind.Quay) v.ways.Add((w.line, w.width * 0.5f));
        foreach (var w in plan.works)
        {
            if (w.kind is FjordTownWorkKind.Slipway or FjordTownWorkKind.Landing) v.ways.Add((new[] { w.from, w.to }, w.width * 0.5f));
        }
        v.pieces.AddRange(FjordTownWorks.Of(plan));
        var worked = new GroundWorks(plan.ground.Height, (_, _) => GroundWorks.Stands(false), v.Worked());
        foreach (var w in plan.ways)
            if (w.kind == FjordTownWayKind.Steps) v.pieces.AddRange(FjordTownWorks.Flight(w, worked.Height));
        int before = v.things.Count;
        foreach (var b in plan.buildings) AtTheDoor(v, b);
        foreach (var t in FjordTownLife.Of(plan, v.things.Skip(before).Select(k => k.at))) v.pieces.Add((t.recipe, new Vector3(t.at.x, t.up, t.at.y), t.turn));
        foreach (var b in plan.buildings)
            if (b.Home || b.use is FjordTownUse.Church or FjordTownUse.School) v.ways.Add((new[] { b.door - (b.door - b.pad.centre).normalized * 0.2f, b.door + Outward(b) * DoorstepLong }, DoorstepHalf));
        var paths = plan.buildings.Where(b => b.use == FjordTownUse.Loft).Select(b => ToAWay(plan, b)).Where(p => p != null).ToList();
        foreach (var path in paths) v.ways.Add((path, 0.5f));
        v.Gated();
        v.gates.RemoveAll(o => paths.Exists(p => FjordVillage.ToLine(p, o.at) < 0.3f) || plan.buildings.Exists(b => Vector2.Distance(o.at, b.door) < DoorstepLong));
        for (int i = v.gates.Count - 1; i > 0; i--)
            if (v.gates.FindIndex(o => Vector2.Distance(o.at, v.gates[i].at) < 0.5f) < i) v.gates.RemoveAt(i);
        return v;
    }

    const float HouseClear = 0.35f;

    static IEnumerable<Vector2[]> ClearOfHouses(FjordTownPlan plan, FjordTownBound bound)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(bound.a, bound.b) / 0.1f));
        var hit = plan.buildings.FindAll(b => Built(b, bound.a, bound.b));
        int from = 0;
        for (int i = 0; i <= n + 1; i++)
        {
            bool open = i <= n && !hit.Exists(b => Within(b, Vector2.Lerp(bound.a, bound.b, i / (float)n)));
            if (open) continue;
            if (i - from > 5) yield return new[] { Vector2.Lerp(bound.a, bound.b, from / (float)n), Vector2.Lerp(bound.a, bound.b, (i - 1) / (float)n) };
            from = i + 1;
        }
    }

    static bool Within(FjordTownBuilding b, Vector2 p)
    {
        var d = p - b.pad.centre;
        var along = b.pad.Along;
        return Mathf.Abs(Vector2.Dot(d, along)) < b.pad.size.x * 0.5f + HouseClear && Mathf.Abs(Vector2.Dot(d, new Vector2(-along.y, along.x))) < b.pad.size.y * 0.5f + HouseClear;
    }

    const float DoorstepLong = 2.2f, DoorstepHalf = 0.9f;

    static Vector2[] ToAWay(FjordTownPlan plan, FjordTownBuilding b)
    {
        var step = b.door + Outward(b) * DoorstepLong;
        Vector2[] best = null;
        foreach (var w in plan.ways)
        {
            if (w.kind is FjordTownWayKind.Bridge or FjordTownWayKind.Quay) continue;
            for (int i = 1; i < w.line.Length; i++)
                for (float t = 0f; t <= 1f; t += 0.1f)
                {
                    var to = Vector2.Lerp(w.line[i - 1], w.line[i], t);
                    if (best != null && Vector2.Distance(step, to) >= Vector2.Distance(best[1], best[2]) || Vector2.Distance(step, to) > 40f) continue;
                    if (!plan.buildings.Exists(o => Built(o, step, to))) best = new[] { b.door, step, to };
                }
        }
        var side = new Vector2(-Outward(b).y, Outward(b).x);
        for (float far = 9f; best == null && far > 4f; far -= 1f)
            foreach (float s in new[] { 1f, -1f })
                if (best == null && !plan.buildings.Exists(o => Built(o, step, step + side * (s * far)))) best = new[] { b.door, step, step + side * (s * far) };
        return best;
    }

    static bool Built(FjordTownBuilding b, Vector2 from, Vector2 to)
    {
        int n = Mathf.CeilToInt(Vector2.Distance(from, to) / 0.4f);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(from, to, k / (float)Mathf.Max(1, n)) - b.pad.centre;
            if (Mathf.Abs(Vector2.Dot(p, b.pad.Along)) < b.pad.size.x * 0.5f + 0.4f && Mathf.Abs(Vector2.Dot(p, b.pad.Across)) < b.pad.size.y * 0.5f + 0.4f) return true;
        }
        return false;
    }

    static Vector2 Outward(FjordTownBuilding b)
    {
        var way = b.door - b.pad.centre;
        float along = Vector2.Dot(way, b.pad.Along) / b.pad.size.x, across = Vector2.Dot(way, b.pad.Across) / b.pad.size.y;
        return Mathf.Abs(along) > Mathf.Abs(across) ? b.pad.Along * Mathf.Sign(along) : b.pad.Across * Mathf.Sign(across);
    }

    static void AtTheDoor(SettlementPlan v, FjordTownBuilding b)
    {
        var outward = b.outward;
        var side = new Vector2(-outward.y, outward.x);
        void Put(QuarterThing kind, Vector2 at, int salt) => v.things.Add((kind, at, 360f * Unit(at, salt)));
        if (!b.Home || b.use == FjordTownUse.WharfHouse) return;
        float half = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, side)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, side));
        float hand = Mathf.Abs(b.DoorOff) > 0.4f ? -Mathf.Sign(b.DoorOff) : Unit(b.door, 875) < 0.5f ? -1f : 1f;
        var corner = b.Front + side * (hand * (half - 0.6f)) + outward * 0.55f;
        Put(Unit(b.door, 876) < 0.55f ? QuarterThing.Barrel : QuarterThing.Tub, corner, 877);
    }

    static int SeedOf(int i) => 9001 + (i + 1) * 37;

    static SettlementBuilding BuildingOf(FjordTownBuilding b, int seed)
    {
        var pad = b.pad;
        var toDoor = b.door - pad.centre;
        bool endOn = Mathf.Abs(Vector2.Dot(toDoor, pad.Along)) * pad.size.y > Mathf.Abs(Vector2.Dot(toDoor, pad.Across)) * pad.size.x;
        var front = endOn ? pad.Along * Mathf.Sign(Vector2.Dot(toDoor, pad.Along)) : pad.Across * Mathf.Sign(Vector2.Dot(toDoor, pad.Across));
        float wide = endOn ? pad.size.y : pad.size.x, deep = endOn ? pad.size.x : pad.size.y;
        float rise = Mathf.Min(wide, deep) * 0.5f * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
        bool fire = b.Home || b.use is FjordTownUse.FireHouse or FjordTownUse.Smithy or FjordTownUse.Smokehouse;
        var household = new SettlementHousehold(b.use.ToString(), b.name, b.Home, TradeOf(b.trade), StandingOf(b), b.people);
        return new SettlementBuilding(pad.centre, front, wide, deep, pad.floor, b.eaves, rise, WallOf(b), RoofOf(b.roof), false, fire, seed, household, WallingOf(b), KitOf(b), b.use == FjordTownUse.WharfStore && front.y > 0f, doorOff: b.DoorOff, porch: b.porch);
    }

    static string KitOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.WharfStore => FjordTownKit.WharfStore,
        FjordTownUse.Church => FjordTownKit.Church,
        FjordTownUse.Loft => FjordTownKit.Loft,
        FjordTownUse.Boathouse => FjordTownKit.Boathouse,
        FjordTownUse.WharfHouse or FjordTownUse.TownHouse or FjordTownUse.MerchantHouse or FjordTownUse.Inn or FjordTownUse.CustomsHouse or FjordTownUse.Bakery or FjordTownUse.Rectory or FjordTownUse.School or FjordTownUse.FarmHouse or FjordTownUse.MillHouse => FjordTownKit.TownHouse,
        FjordTownUse.Cottage => b.paint is FjordTownPaint.Tar or FjordTownPaint.Bare ? FjordTownKit.Cottage : FjordTownKit.TownHouse,
        FjordTownUse.Barn => FjordTownKit.Barn,
        FjordTownUse.Byre => FjordTownKit.Byre,
        FjordTownUse.Smithy or FjordTownUse.FireHouse => FjordTownKit.HearthHouse,
        FjordTownUse.Mill or FjordTownUse.Sawmill => FjordTownKit.Mill,
        FjordTownUse.Woodshed or FjordTownUse.TarHouse or FjordTownUse.Smokehouse => FjordTownKit.Shed,
        _ => throw new System.ArgumentException($"no kind for {b.use}"),
    };

    static CottageTrade TradeOf(string trade) => trade switch
    {
        "farmer" or "cotter and farmhand" or "cotter and goatherd" => CottageTrade.Farmer,
        "smith" => CottageTrade.Smith,
        "miller" => CottageTrade.Miller,
        "innkeeper" => CottageTrade.Alewife,
        "fisherman" or "skipper" or "net maker" or "pilot" => CottageTrade.Fisher,
        _ => CottageTrade.Labourer,
    };

    static Standing StandingOf(FjordTownBuilding b) => b.paint == FjordTownPaint.White ? Standing.High : b.use is FjordTownUse.Cottage || b.paint is FjordTownPaint.Tar or FjordTownPaint.Bare ? Standing.Low : Standing.Middle;

    static string WallOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Smithy => CityLooks.Rubble,
        _ => b.paint switch
        {
            FjordTownPaint.Red => CityLooks.RedBoard,
            FjordTownPaint.Ochre => CityLooks.OchreBoard,
            FjordTownPaint.White => CityLooks.WhiteBoard,
            FjordTownPaint.Tar => CityLooks.Tarred,
            _ => CityLooks.WornPlank,
        },
    };

    static string RoofOf(FjordTownRoof roof) => roof switch
    {
        FjordTownRoof.Turf => CityLooks.Turf,
        FjordTownRoof.Slate => CityLooks.Slate,
        _ => CityLooks.OldPlank,
    };

    static VillageWalling WallingOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Smithy => VillageWalling.Rubble,
        FjordTownUse.Cottage or FjordTownUse.Loft or FjordTownUse.Byre => VillageWalling.Log,
        _ => VillageWalling.Plank,
    };
}
