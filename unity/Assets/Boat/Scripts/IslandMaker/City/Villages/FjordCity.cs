using System.Collections.Generic;
using UnityEngine;

// The fjord city on the fjord ground's delta (C152), beside the fjord village and grown out of it over a bridge: the wharf's gabled store rows on the holm between the river and the delta's old channel, the market at the holm's head, the street north with its church, rectory and school, fishermen's cottages and boathouses on the west shore, potato terraces stepped up the west scree cone with a cotter's switchback above, three farm yards and their walled meadows on the east bank, and the fall's mill on the fan; every building's pad chosen from the ground, every row and lot measured off the ground's own edges, every choice fixed data or a fixed hash of the place.
public static class FjordCity
{
    public const float StreetSteepest = 1f / 6f, TrackSteepest = 1f / 6f, PathSteepest = 1f / 3f, StepsSteepest = 1.1f, DoorReach = 1.5f;
    public const float QuayBack = 3.2f, StoreDeep = 13f, BackDeep = 10f, GardWide = 6.2f, PassageWide = 2.2f, GardEvery = 17.5f;
    public const float TerraceRise = 2f, TerraceFoot = 3f;
    public const int Terraces = 6;
    public static readonly Vector2 Market = new(386f, 713f);

    static FjordCityPlan made;
    static readonly object making = new();

    public static FjordCityPlan Plan
    {
        get
        {
            lock (making) return made ??= Make();
        }
    }

    static Vector2 V(float x, float z) => new(x, z);

    static float H(Vector2 p) => FjordGround.Height(p.x, p.y);

    static float Unit(Vector2 at, int salt) => 0.5f + 0.5f * FjordGround.Hash(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    static int Pick(Vector2 at, int salt, int count) => Mathf.Min(count - 1, Mathf.FloorToInt(Unit(at, salt) * count));

    public static float RiverWest(float z, float from = 380f)
    {
        for (float x = from; x < from + 80f; x += 0.25f)
            if (FjordGround.Height(x, z) < 0.15f) return x;
        return from + 80f;
    }

    static float RiverEast(float z, float from)
    {
        for (float x = from; x < from + 80f; x += 0.25f)
            if (FjordGround.Height(x, z) > 0.4f) return x;
        return from + 80f;
    }

    public static float BankTop(float z, float from, float way)
    {
        float top = FjordGround.Height(from + way * 12f, z) - 0.25f;
        for (float x = from; Mathf.Abs(x - from) < 12f; x += way * 0.25f)
            if (FjordGround.Height(x, z) >= top) return x;
        return from + way * 12f;
    }

    public static float ContourNear(float z, float near, float high)
    {
        for (float d = 0f; d <= 10f; d += 0.25f)
            foreach (float x in new[] { near - d, near + d })
                if ((FjordGround.Height(x, z) - high) * (FjordGround.Height(x + 0.25f, z) - high) <= 0f) return x + 0.125f;
        return WestTo(z, 336f, high);
    }

    static float WestTo(float z, float from, float high)
    {
        for (float x = from; x > from - 120f; x -= 0.25f)
            if (FjordGround.Height(x, z) >= high) return x;
        return from - 120f;
    }

    static float EastTo(float z, float from, float high)
    {
        for (float x = from; x < from + 120f; x += 0.25f)
            if (FjordGround.Height(x, z) >= high) return x;
        return from + 120f;
    }

    static float ShoreSouth(float x, float from)
    {
        for (float z = from; z > from - 60f; z -= 0.25f)
            if (FjordGround.Height(x, z) < 0.35f) return z;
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

    static bool Free(FjordCityPlan plan, FjordPad pad)
    {
        foreach (var b in plan.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        foreach (var b in FjordVillage.Plan.buildings)
            if (FjordVillage.Overlap(b.pad, pad, 0.6f)) return false;
        return true;
    }

    static int Add(FjordCityPlan plan, string name, FjordCityUse use, FjordCityQuarter quarter, Vector2 at, float along, float across, float turn, FjordVillage.Rule rule, float eaves, FjordCityRoof roof, float pitch, FjordCityPaint paint, int floors, float faces, string household, string trade, int households)
    {
        var pad = FjordVillage.PadOn(at, new Vector2(along, across), turn, rule);
        if (!Free(plan, pad)) return -1;
        int age = 15 + Mathf.RoundToInt(Unit(at, 812) * 170f);
        plan.buildings.Add(new FjordCityBuilding(name, use, quarter, pad, eaves, roof, pitch, paint, floors, age, household, trade, households, PeopleOf(at, households), DoorOf(pad, faces)));
        return plan.buildings.Count - 1;
    }

    static FjordCityBoundKind[] All(int n, FjordCityBoundKind b)
    {
        var a = new FjordCityBoundKind[n];
        for (int i = 0; i < n; i++) a[i] = b;
        return a;
    }

    public static FjordCityPlan Make()
    {
        var plan = new FjordCityPlan();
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

    public static float HolmWest(float z) => EastTo(z, 336f, FjordGround.Height(380f, z) - 0.25f);

    public static float HolmTop(float z)
    {
        float most = float.MinValue;
        for (float d = -4f; d <= 4f; d += 1f) most = Mathf.Max(most, HolmWest(z + d));
        return most;
    }

    public static float BackLaneX(float z) => Mathf.Max(HolmTop(z) + 2.2f, RiverWest(z) - QuayBack - StoreDeep - 1f - BackDeep - 2.2f);

    public static (float store, float back) DepthsAt(float z)
    {
        float room = RiverWest(z) - QuayBack - BackLaneX(z) - 2.2f;
        if (room >= StoreDeep + 1f + 6f) return (StoreDeep, Mathf.Min(BackDeep, room - StoreDeep - 1f));
        if (room >= 17f) return (room - 7f, 6f);
        return (Mathf.Min(StoreDeep, room), 0f);
    }

    static void Wharf(FjordCityPlan plan)
    {
        var quay = new List<Vector2>();
        for (float z = 547f; z <= 654f; z += 2.5f) quay.Add(V(RiverWest(z) - 1f, z));
        plan.ways.Add(new FjordCityWay("the wharf", FjordCityWayKind.Quay, 4f, quay.ToArray()));
        var lane = new List<Vector2>();
        string[] rows = { "the first row", "the second row", "the third row", "the fourth row", "the fifth row", "the sixth row" };
        var backs = new float[rows.Length];
        for (int k = 0; k < rows.Length; k++)
        {
            float z = GardZ(k);
            backs[k] = float.MaxValue;
            for (int side = -1; side <= 1; side += 2)
            {
                float zc = z + side * (PassageWide * 0.5f + 0.05f + GardWide * 0.5f), edge = RiverWest(zc), lx = BackLaneX(zc);
                var (storeDeep, backDeep) = DepthsAt(zc);
                var at = V(edge - QuayBack - storeDeep * 0.5f, zc);
                int floors = 2 + Pick(at, 821, 2);
                var paint = new[] { FjordCityPaint.Red, FjordCityPaint.Ochre, FjordCityPaint.White, FjordCityPaint.Bare }[Pick(at, 822, 4)];
                float faces = side > 0 ? 270f : 90f;
                Add(plan, $"{rows[k]}'s {(side > 0 ? "north" : "south")} store", FjordCityUse.WharfStore, FjordCityQuarter.Wharf, at, storeDeep, GardWide, 0f, FjordVillage.Rule.OnGround, 2.6f * floors + 0.4f, FjordCityRoof.Board, 52f, paint, floors, faces, null, "stockfish merchant", 0);
                backs[k] = Mathf.Min(backs[k], edge - QuayBack - storeDeep - 0.6f);
                if (side > 0) plan.works.Add(new FjordCityWork($"{rows[k]}'s crane", FjordCityWorkKind.Crane, V(edge - QuayBack + 0.3f, zc), V(edge + 0.8f, zc), 0.5f, 2.6f * floors + 2f));
                if (backDeep < 6f) continue;
                var home = V(edge - QuayBack - storeDeep - 1f - backDeep * 0.5f, zc);
                int households = side > 0 ? 2 : 3 + Pick(home, 823, 2);
                string who = side > 0 ? $"{rows[k]}'s merchant" : $"{rows[k]}'s hands";
                if (Add(plan, $"{rows[k]}'s {(side > 0 ? "merchant's house" : "lodging")}", FjordCityUse.WharfHouse, FjordCityQuarter.Wharf, home, backDeep, GardWide, 0f, FjordVillage.Rule.OnGround, 5.6f, FjordCityRoof.Board, 50f, paint, 2, faces, who, side > 0 ? "stockfish merchant" : "wharf hand", households) < 0) continue;
                lane.Add(V(lx, zc - GardWide * 0.5f - 0.2f));
                lane.Add(V(lx, zc + GardWide * 0.5f + 0.2f));
            }
        }
        lane.Sort((p, q) => p.y.CompareTo(q.y));
        plan.ways.Add(new FjordCityWay("the holm lane", FjordCityWayKind.Lane, 3f, lane.ToArray()));
        for (int k = 0; k < rows.Length; k++)
        {
            float z = GardZ(k);
            bool onLane = z > lane[0].y && z < lane[lane.Count - 1].y;
            float end = onLane ? LineX(lane.ToArray(), z) + 1.4f : backs[k];
            plan.ways.Add(new FjordCityWay($"{rows[k]}'s passage", FjordCityWayKind.Passage, PassageWide, V(RiverWest(z) - 3f, z), V(end, z)));
            if (k % 2 == 1 && onLane)
            {
                var fire = V(end - 1.4f - 4.3f, z + 0.5f);
                var pad = FjordVillage.PadOn(fire, new Vector2(4.5f, 4.5f), 0f, FjordVillage.Rule.OnGround);
                if (pad.low > 0.6f && pad.floor > FjordGround.Water + 1.2f)
                    Add(plan, $"{rows[k]}'s fire house", FjordCityUse.FireHouse, FjordCityQuarter.Wharf, fire, 4.5f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordCityRoof.Slate, 38f, FjordCityPaint.Bare, 1, 0f, null, "the row's kitchen", 0);
            }
        }
        var tip = quay[quay.Count - 1] - V(2.2f, 0f);
        plan.ways.Add(new FjordCityWay("the holm bridge", FjordCityWayKind.Bridge, 3f, tip, V(386f, 688f)));
    }

    static void MarketPlace(FjordCityPlan plan)
    {
        var square = new[] { V(366f, 694f), V(410f, 697f), V(412f, 728f), V(364f, 731f) };
        plan.plots.Add(new FjordCityPlot("the market", "the town", FjordCityPlotKind.Square, square, All(4, FjordCityBoundKind.None)));
        plan.ways.Add(new FjordCityWay("the market's way", FjordCityWayKind.Street, 5f, V(386f, 688f), V(386f, 705f), V(378f, 722f), V(377.5f, 732f)));
        float z = 712f, west = BankTop(z, RiverWest(z, 400f), -1f) - 1.5f, east = BankTop(z, RiverEast(z, RiverWest(z, 400f)), 1f) + 1.5f;
        plan.ways.Add(new FjordCityWay("the market's river way", FjordCityWayKind.Lane, 3.5f, V(386f, 705f), V(west, z)));
        plan.ways.Add(new FjordCityWay("the river bridge", FjordCityWayKind.Bridge, 3.5f, V(west, z), V(east, z)));
        plan.ways.Add(new FjordCityWay("the bridge lane", FjordCityWayKind.Lane, 3.2f, V(east, z), V(455f, 701f)));
        Add(plan, "the merchant's house", FjordCityUse.MerchantHouse, FjordCityQuarter.Market, V(398f, 740f), 15f, 9f, 2f, FjordVillage.Rule.OnGround, 6.2f, FjordCityRoof.Slate, 40f, FjordCityPaint.White, 2, 270f, "the merchant", "merchant and shipowner", 2);
        Add(plan, "the merchant's warehouse", FjordCityUse.Loft, FjordCityQuarter.Market, V(410f, 726f), 7f, 11f, 2f, FjordVillage.Rule.OnGround, 5.4f, FjordCityRoof.Board, 48f, FjordCityPaint.Red, 2, 180f, "the merchant", "merchant and shipowner", 0);
        Add(plan, "the inn", FjordCityUse.Inn, FjordCityQuarter.Market, V(358f, 724f), 9f, 14f, -3f, FjordVillage.Rule.OnGround, 6f, FjordCityRoof.Slate, 42f, FjordCityPaint.Ochre, 2, 0f, "the innkeeper", "innkeeper", 2);
        Add(plan, "the customs house", FjordCityUse.CustomsHouse, FjordCityQuarter.Market, V(399f, 691f), 8f, 6f, 4f, FjordVillage.Rule.OnGround, 3.2f, FjordCityRoof.Slate, 40f, FjordCityPaint.White, 1, 180f, "the customs man", "customs officer", 1);
        Add(plan, "the bakery", FjordCityUse.Bakery, FjordCityQuarter.Market, V(358f, 704f), 7f, 9f, -5f, FjordVillage.Rule.OnGround, 3f, FjordCityRoof.Turf, 34f, FjordCityPaint.Red, 1, 0f, "the baker", "baker", 1);
        plan.works.Add(new FjordCityWork("the market well", FjordCityWorkKind.Well, V(392f, 716f), V(393.4f, 716f), 1.4f, 0.8f));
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

    static void Street(FjordCityPlan plan)
    {
        plan.ways.Add(new FjordCityWay("the street", FjordCityWayKind.Street, 5f, StreetLine));
        plan.ways.Add(new FjordCityWay("the back street", FjordCityWayKind.Lane, 3.2f, BackStreetLine));
        int n = 0;
        float BackOf(float z) => LineX(BackStreetLine, z);
        float street = new FjordCityWay("", FjordCityWayKind.Street, 5f, StreetLine).Length, back = new FjordCityWay("", FjordCityWayKind.Lane, 3.2f, BackStreetLine).Length;
        Lots(plan, StreetLine, 1, 16f, street, ref n, LotStyle.Town, (z, x) => Mathf.Clamp(RiverWest(z, x) - 5f - x, 14f, 40f));
        Lots(plan, StreetLine, -1, 70f, street - 16f, ref n, LotStyle.Town, (z, x) => Mathf.Clamp(x - (float.IsNaN(BackOf(z)) ? x - 30f : BackOf(z) + 2.4f), 12f, 40f));
        Churchyard(plan);
        int m = 0;
        Lots(plan, BackStreetLine, -1, 121f, back - 30f, ref m, LotStyle.Back, (z, x) => Mathf.Clamp(x - WestTo(z, x, 3.2f) - 0.5f, 9f, 26f));
        Lots(plan, BackStreetLine, 1, 2f, 25f, ref m, LotStyle.Back, (z, x) => Mathf.Clamp(743.2f - z, 9f, 26f));
    }

    static void Lots(FjordCityPlan plan, Vector2[] line, int side, float s, float length, ref int n, LotStyle style, System.Func<float, float, float> depthOf)
    {
        float half = style == LotStyle.Town ? 3f : 2.1f;
        int lot = 0;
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
            FjordCityUse use = style == LotStyle.Back ? FjordCityUse.Cottage : FjordCityUse.TownHouse;
            if (style == LotStyle.Town && side < 0 && lot == 0) use = FjordCityUse.Rectory;
            if (style == LotStyle.Town && side > 0 && lot == 1) use = FjordCityUse.School;
            bool gable = use != FjordCityUse.Rectory && use != FjordCityUse.School && Unit(mid, 833) < 0.45f;
            float wide = use == FjordCityUse.Rectory ? 13f : style == LotStyle.Back ? (gable ? 6f : Mathf.Min(front - 2f, 7.5f + 1.5f * Unit(mid, 862))) : gable ? 7f + 1.5f * Unit(mid, 834) : Mathf.Min(front - 2.2f, 10f + 3f * Unit(mid, 835));
            float deep = use == FjordCityUse.Rectory ? 8f : style == LotStyle.Back ? (gable ? 7.5f + Unit(mid, 863) : 5.5f) : gable ? 10f + 2f * Unit(mid, 836) : 7f + Unit(mid, 837);
            float set = style == LotStyle.Back ? 1.2f + Unit(mid, 864) : 2.5f + 1.5f * Unit(mid, 838);
            var at = mid + outward * (set + deep * 0.5f);
            float turn = gable ? Angle(outward) : Angle(dir);
            int floors = use == FjordCityUse.School || style == LotStyle.Back ? 1 : use == FjordCityUse.Rectory ? 2 : 1 + (Unit(mid, 839) < 0.62f ? 1 : 0);
            int households = use == FjordCityUse.School ? 1 : use == FjordCityUse.Rectory ? 2 : style == LotStyle.Back ? 1 + (Unit(mid, 865) < 0.4f ? 1 : 0) : floors + Pick(mid, 840, 2);
            var paint = use == FjordCityUse.Rectory ? FjordCityPaint.White : style == LotStyle.Back ? new[] { FjordCityPaint.Red, FjordCityPaint.Bare, FjordCityPaint.Tar, FjordCityPaint.Red }[Pick(mid, 866, 4)] : new[] { FjordCityPaint.Red, FjordCityPaint.Red, FjordCityPaint.Ochre, FjordCityPaint.White, FjordCityPaint.Red, FjordCityPaint.Ochre, FjordCityPaint.White, FjordCityPaint.Bare }[Pick(mid, 841, 8)];
            var roof = style == LotStyle.Back ? (Pick(mid, 867, 4) == 0 ? FjordCityRoof.Slate : FjordCityRoof.Turf) : new[] { FjordCityRoof.Slate, FjordCityRoof.Slate, FjordCityRoof.Turf, FjordCityRoof.Turf, FjordCityRoof.Slate, FjordCityRoof.Board }[Pick(mid, 842, 6)];
            n++;
            string trade = use == FjordCityUse.Rectory ? "priest" : use == FjordCityUse.School ? "schoolmaster" : Trades[Pick(mid, 843, Trades.Length)];
            string name = use == FjordCityUse.Rectory ? "the rectory" : use == FjordCityUse.School ? "the school" : style == LotStyle.Back ? $"back street cottage {n}" : $"street house {n}";
            string owner = use == FjordCityUse.Rectory ? "the priest" : use == FjordCityUse.School ? "the schoolmaster" : $"the {trade} of {name}";
            int built = Add(plan, name, use, FjordCityQuarter.Street, at, gable ? deep : wide, gable ? wide : deep, turn, FjordVillage.Rule.OnGround, 2.7f * floors + 0.3f - (style == LotStyle.Back ? 0.6f : 0f), roof, gable ? 45f : 38f, paint, floors, Angle(-outward), owner, trade, households);
            if (built >= 0)
            {
                var sides = FjordCityBoundKind.RoundpoleFence;
                var front0 = style == LotStyle.Back ? FjordCityBoundKind.RoundpoleFence : FjordCityBoundKind.PicketFence;
                var back0 = side < 0 ? FjordCityBoundKind.DryStoneWall : FjordCityBoundKind.RoundpoleFence;
                var bounds = side < 0 ? new[] { sides, back0, sides, front0 } : new[] { front0, sides, back0, sides };
                plan.plots.Add(new FjordCityPlot($"{name}'s yard and garden", owner, FjordCityPlotKind.Yard, edge, bounds));
                var house = plan.buildings[built].pad;
                float behind = Mathf.Abs(Vector2.Dot(house.Along * house.size.x * 0.5f, outward)) + Mathf.Abs(Vector2.Dot(house.Across * house.size.y * 0.5f, outward));
                int kind = use == FjordCityUse.Rectory ? 2 : style == LotStyle.Back ? 1 : Pick(mid, 844, 3);
                var shed = kind == 0 ? (FjordCityUse.Loft, 5f, 5f, 4.2f, FjordCityRoof.Board) : kind == 1 ? (FjordCityUse.Woodshed, 4.5f, 3.2f, 2.3f, FjordCityRoof.Turf) : (FjordCityUse.Barn, 10f, 7f, 3.6f, FjordCityRoof.Turf);
                float room = Mathf.Min(deepA, deepB) - set - (house.centre - mid).magnitude - behind;
                if (room > shed.Item3 + 2.5f)
                {
                    var sat = house.centre + outward * (behind + Mathf.Min(4f, room - shed.Item3 - 1.2f) + shed.Item3 * 0.5f) + dir * ((Unit(mid, 845) - 0.5f) * Mathf.Max(0f, front - shed.Item2 - 3f));
                    Add(plan, $"{name}'s {shed.Item1.ToString().ToLowerInvariant()}", shed.Item1, FjordCityQuarter.Street, sat, shed.Item2, shed.Item3, Angle(dir), FjordVillage.Rule.OnGround, shed.Item4, shed.Item5, 35f, shed.Item1 == FjordCityUse.Loft ? FjordCityPaint.Bare : paint, 1, Angle(-outward), owner, trade, 0);
                }
            }
            s += front;
            lot++;
        }
    }

    static void Churchyard(FjordCityPlan plan)
    {
        float east = 372.5f;
        var yard = new[] { V(333.5f, 744f), V(east + 0.5f, 744f), V(east - 0.5f, 786f), V(333.5f, 786f) };
        plan.plots.Add(new FjordCityPlot("the churchyard", "the parish", FjordCityPlotKind.Churchyard, yard, All(4, FjordCityBoundKind.DryStoneWall)));
        Add(plan, "the church", FjordCityUse.Church, FjordCityQuarter.Church, V(352f, 765f), 22f, 10f, 0f, FjordVillage.Rule.OnGround, 6.2f, FjordCityRoof.Slate, 50f, FjordCityPaint.White, 1, 180f, null, "the parish", 0);
        plan.ways.Add(new FjordCityWay("the church path", FjordCityWayKind.Path, 1.8f, V(376f, 772.5f), V(339f, 772.5f), V(339f, 765f), V(341f, 765f)));
    }

    static void Shore(FjordCityPlan plan)
    {
        var lane = new[] { V(326f, 537f), V(323.5f, 585f), V(326.5f, 630f), V(333f, 664f), V(350f, 688f), V(366f, 703f) };
        plan.ways.Add(new FjordCityWay("the shore lane", FjordCityWayKind.Lane, 3f, lane));
        plan.ways.Add(new FjordCityWay("the swale footbridge", FjordCityWayKind.Bridge, 1.6f, V(324.5f, 604.5f), V(BackLaneX(604.5f), 604.5f)));
        int k = 0;
        for (float x = 306f; x <= 346f; x += 6.2f)
        {
            float shore = ShoreSouth(x, 540f);
            var at = V(x, shore + 0.6f + 4.5f);
            k++;
            Add(plan, $"boathouse {k}", FjordCityUse.Boathouse, FjordCityQuarter.Shore, at, 9f, 4.8f, 90f, FjordVillage.Rule.Level, 2.2f, Pick(at, 851, 3) == 0 ? FjordCityRoof.Slate : FjordCityRoof.Turf, 34f, Pick(at, 852, 2) == 0 ? FjordCityPaint.Tar : FjordCityPaint.Bare, 1, 270f, "the boat's crew", "fisherman", 0);
            plan.works.Add(new FjordCityWork($"boathouse {k}'s hard", FjordCityWorkKind.Slipway, V(x, shore + 0.5f), V(x, shore - 5f), 3f, 0f));
        }
        plan.ways.Add(new FjordCityWay("the boathouses' hard", FjordCityWayKind.Path, 2.5f, V(326f, 537f), V(302f, 541.5f)));
        Add(plan, "the smokehouse", FjordCityUse.Smokehouse, FjordCityQuarter.Shore, V(307f, 586f), 4f, 4f, 0f, FjordVillage.Rule.OnGround, 2.1f, FjordCityRoof.Turf, 36f, FjordCityPaint.Bare, 1, 0f, null, "fish smoking", 0);
        Add(plan, "the tar house", FjordCityUse.TarHouse, FjordCityQuarter.Shore, V(339f, 547f), 5f, 4f, 0f, FjordVillage.Rule.OnGround, 2.3f, FjordCityRoof.Slate, 30f, FjordCityPaint.Tar, 1, 180f, null, "tar boiling", 0);
        for (int r = 0; r < 4; r++)
        {
            float z = 550f + 7.5f * r;
            plan.works.Add(new FjordCityWork($"the {new[] { "first", "second", "third", "fourth" }[r]} fish rack", FjordCityWorkKind.FishRack, V(304f, z), V(318f + r, z), 1.6f, 3.2f));
        }
        plan.works.Add(new FjordCityWork("the shore net rack", FjordCityWorkKind.NetRack, V(329.5f, 552f), V(329.5f, 566f), 0.4f, 2.2f));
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
            int built = Add(plan, name, FjordCityUse.Cottage, FjordCityQuarter.Shore, at, 6.5f, 4.6f, turn, FjordVillage.Rule.OnGround, 2.2f, Pick(at, 856, 4) == 0 ? FjordCityRoof.Slate : FjordCityRoof.Turf, 32f, Pick(at, 857, 3) == 0 ? FjordCityPaint.Red : FjordCityPaint.Tar, 1, faces, $"the {trade}'s household of {name}", trade, households);
            if (built >= 0) plan.plots.Add(new FjordCityPlot($"{name}'s yard", $"the {trade}'s household of {name}", FjordCityPlotKind.Yard, Yard(plan.buildings[built].pad, Facing(faces), 0.5f, 2.4f), All(4, FjordCityBoundKind.RoundpoleFence)));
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

    public static Vector2[] Contour(float high, float from, float to, float step = 4f)
    {
        var line = new List<Vector2>();
        for (float z = from; z <= to + 0.01f; z += step) line.Add(V(WestTo(z, 336f, high), z));
        return line.ToArray();
    }

    static void Scree(FjordCityPlan plan)
    {
        var walls = new List<Vector2[]>();
        for (int i = 0; i <= Terraces; i++) walls.Add(Contour(TerraceFloor(i) - 1f, TerraceFrom, TerraceTo));
        for (int i = 0; i < Terraces; i++)
        {
            float foot = i == 0 ? TerraceFoot : TerraceFloor(i - 1);
            plan.walls.Add(new FjordCityWall($"terrace {i + 1}'s wall", FjordCityBoundKind.RetainingWall, TerraceFloor(i) - foot, TerraceFloor(i), walls[i]));
            var low = walls[i];
            var high = walls[i + 1];
            var edge = new List<Vector2>(low);
            for (int k = high.Length - 1; k >= 0; k--) edge.Add(high[k]);
            var bounds = new FjordCityBoundKind[edge.Count];
            bounds[low.Length - 1] = FjordCityBoundKind.DryStoneWall;
            bounds[edge.Count - 1] = FjordCityBoundKind.DryStoneWall;
            string owner = i < 2 ? "the shore cottagers" : i < 4 ? "the rectory" : "the high cotter";
            plan.plots.Add(new FjordCityPlot($"terrace {i + 1}", owner, FjordCityPlotKind.Terrace, edge.ToArray(), bounds, TerraceFloor(i)));
        }
        var steps = new List<Vector2> { V(325f, TerraceStepsZ) };
        for (int i = 0; i <= Terraces; i++) steps.Add(V(WestTo(TerraceStepsZ, 336f, TerraceFloor(i) - 1f) - 0.6f, TerraceStepsZ));
        plan.ways.Add(new FjordCityWay("the terrace steps", FjordCityWayKind.Steps, 1.4f, steps.ToArray()));
        for (int i = 0; i < Terraces; i++)
            for (int k = 1; k < walls[i].Length; k++)
                foreach (var at in Crossings(steps.ToArray(), walls[i][k - 1], walls[i][k]))
                    plan.openings.Add(new FjordCityOpening(FjordCityOpeningKind.Steps, $"terrace {i + 1}'s wall", "the terrace steps", at, 1.6f));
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
                zig.Add(V(ContourNear(zk, zig[zig.Count - 1].x, h + 3f * k / 8f), zk));
            }
            h += 3f;
            z += dir * 13f;
            if (leg == 1 || leg == 4) houses.Add((zig[zig.Count - 1], dir));
            dir = -dir;
        }
        plan.ways.Add(new FjordCityWay("the cotters' zig-zag", FjordCityWayKind.Path, 1.2f, zig.ToArray()));
        string[] names = { "the high cotter's house", "the top cotter's house" };
        for (int k = 0; k < houses.Count; k++)
        {
            var (p, d) = houses[k];
            var fall = FjordGround.Downhill(p.x, p.y).normalized;
            var along = new Vector2(-fall.y, fall.x);
            if (along.y * d < 0f) along = -along;
            var at = p + along * 5.4f;
            bool fits = false;
            foreach (float down in new[] { 0f, 1f, -1f })
                foreach (float reach in new[] { 5.4f, 4.6f, 6.2f, 7f, 7.8f, 8.6f })
                {
                    var spot = p + along * reach + fall * down;
                    var tried = FjordVillage.PadOn(spot, new Vector2(5.5f, 3.3f), Angle(along), FjordVillage.Rule.Level);
                    if (fits || Mathf.Max(tried.cut, tried.fill) > 2.4f) continue;
                    at = spot;
                    fits = true;
                }
            int built = Add(plan, names[k], FjordCityUse.Cottage, FjordCityQuarter.Scree, at, 5.5f, 3.3f, Angle(along), FjordVillage.Rule.Level, 2.1f, FjordCityRoof.Turf, 30f, FjordCityPaint.Bare, 1, Angle(-along), k == 0 ? "the high cotter" : "the top cotter", k == 0 ? "cotter and goatherd" : "cotter and basket maker", 1);
            if (built < 0) continue;
            var pad = plan.buildings[built].pad;
            var door = plan.buildings[built].door;
            plan.ways.Add(new FjordCityWay($"{names[k]}'s steps", FjordCityWayKind.Steps, 1f, door, door - along * 0.8f, p));
            if (pad.fill >= FjordVillage.EarthworkFrom)
            {
                var o = pad.centre + pad.Across * (Mathf.Sign(Vector2.Dot(pad.Across, fall)) * (pad.size.y * 0.5f + 0.8f));
                plan.walls.Add(new FjordCityWall($"{names[k]}'s wall", FjordCityBoundKind.RetainingWall, pad.fill, pad.floor - FjordVillage.FootingHigh, o - pad.Along * (pad.size.x * 0.5f + 0.6f), o + pad.Along * (pad.size.x * 0.5f + 0.6f)));
            }
        }
    }

    public static readonly Vector2[] TrackLine = Track();

    static Vector2[] Track()
    {
        var line = new List<Vector2> { V(455f, 701f) };
        foreach (float z in new[] { 716f, 745f, 772f, 800f, 830f, 852f, 874f })
        {
            float west = RiverWest(z, 400f);
            line.Add(V(Mathf.Max(BankTop(z, RiverEast(z, west), 1f) + 4.5f, 459f), z));
        }
        return line.ToArray();
    }

    static float TrackX(float z)
    {
        for (int i = 1; i < TrackLine.Length; i++)
            if (z <= TrackLine[i].y || i == TrackLine.Length - 1) return Mathf.Lerp(TrackLine[i - 1].x, TrackLine[i].x, Mathf.Clamp01((z - TrackLine[i - 1].y) / (TrackLine[i].y - TrackLine[i - 1].y)));
        return TrackLine[TrackLine.Length - 1].x;
    }

    static Vector2[] Quad(float z0, float z1, float x0From, float x1From)
    {
        float a0 = TrackX(z0) + x0From, a1 = TrackX(z1) + x0From;
        float b0 = x1From > 0f ? TrackX(z0) + x1From : EastTo(z0, 480f, 2.6f) - 1f;
        float b1 = x1From > 0f ? TrackX(z1) + x1From : EastTo(z1, 480f, 2.6f) - 1f;
        return new[] { V(a0, z0), V(b0, z0), V(b1, z1), V(a1, z1) };
    }

    static void Farms(FjordCityPlan plan)
    {
        plan.ways.Add(new FjordCityWay("the farm track", FjordCityWayKind.Track, 3f, TrackLine));
        var smithy = V(TrackX(716f) + 7f, 716f);
        plan.plots.Add(new FjordCityPlot("the smith's yard", "the smith", FjordCityPlotKind.Yard, Quad(711f, 733f, 2.2f, 20f), All(4, FjordCityBoundKind.RoundpoleFence)));
        Add(plan, "the smithy", FjordCityUse.Smithy, FjordCityQuarter.Farms, smithy, 7f, 5.5f, 90f, FjordVillage.Rule.OnGround, 2.4f, FjordCityRoof.Slate, 30f, FjordCityPaint.Bare, 1, 180f, "the smith", "smith", 0);
        Add(plan, "the smith's house", FjordCityUse.Cottage, FjordCityQuarter.Farms, V(TrackX(727f) + 8f, 727f), 8f, 5.5f, 0f, FjordVillage.Rule.OnGround, 2.6f, FjordCityRoof.Turf, 32f, FjordCityPaint.Red, 1, 180f, "the smith", "smith", 1);
        plan.plots.Add(new FjordCityPlot("the smithy meadow", "the smith", FjordCityPlotKind.Field, Quad(711f, 733f, 20f, -1f), All(4, FjordCityBoundKind.DryStoneWall)));
        string[] farms = { "the south farm", "the middle farm", "the north farm" };
        float[] at = { 748f, 800f, 852f };
        for (int k = 0; k < farms.Length; k++)
        {
            float z = at[k];
            string farm = farms[k];
            plan.plots.Add(new FjordCityPlot($"{farm}'s yard", farm, FjordCityPlotKind.Yard, Quad(z - 14f, z + 14f, 2.2f, 34f), All(4, FjordCityBoundKind.RoundpoleFence)));
            plan.plots.Add(new FjordCityPlot($"{farm}'s home field", farm, FjordCityPlotKind.Field, Quad(z - 14f, z + 14f, 34f, -1f), All(4, FjordCityBoundKind.DryStoneWall)));
            var o = V(TrackX(z), z);
            Add(plan, $"{farm}'s house", FjordCityUse.FarmHouse, FjordCityQuarter.Farms, o + V(10f, 8f), 12f, 6.5f, 0f, FjordVillage.Rule.OnGround, 5.4f, k == 1 ? FjordCityRoof.Slate : FjordCityRoof.Turf, 38f, k == 1 ? FjordCityPaint.White : FjordCityPaint.Red, 2, 270f, $"{farm}'s farmer", "farmer", 2);
            Add(plan, $"{farm}'s loft", FjordCityUse.Loft, FjordCityQuarter.Farms, o + V(24f, 8.5f), 5f, 5f, 0f, FjordVillage.Rule.OnGround, 4.6f, FjordCityRoof.Board, 40f, FjordCityPaint.Bare, 2, 270f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s barn", FjordCityUse.Barn, FjordCityQuarter.Farms, o + V(19f, -6f), 15f, 8.5f, 0f, FjordVillage.Rule.OnGround, 4.4f, FjordCityRoof.Turf, 36f, FjordCityPaint.Red, 1, 90f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s byre", FjordCityUse.Byre, FjordCityQuarter.Farms, o + V(30.5f, 8f), 5f, 9f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordCityRoof.Turf, 32f, FjordCityPaint.Bare, 1, 180f, $"{farm}'s farmer", "farmer", 0);
            Add(plan, $"{farm}'s cotter's cottage", FjordCityUse.Cottage, FjordCityQuarter.Farms, o + V(6f, -8f), 6f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.2f, FjordCityRoof.Turf, 30f, FjordCityPaint.Bare, 1, 90f, $"{farm}'s cotter", "cotter and farmhand", 1);
            plan.ways.Add(new FjordCityWay($"{farm}'s field gate path", FjordCityWayKind.Path, 1.6f, o + V(26f, 0.5f), o + V(40f, 0.5f)));
            plan.works.Add(new FjordCityWork($"{farm}'s hay rack", FjordCityWorkKind.HayRack, o + V(41f, -10f), o + V(41f, 10f), 0.5f, 1.8f));
        }
        float[] between = { 762f, 814f, 866f };
        float[] upto = { 786f, 838f, 878f };
        for (int k = 0; k < between.Length; k++)
        {
            string name = $"the {new[] { "lower", "upper", "head" }[k]} meadow";
            plan.plots.Add(new FjordCityPlot(name, farms[k], FjordCityPlotKind.Field, Quad(between[k], upto[k], 2.2f, -1f), All(4, FjordCityBoundKind.DryStoneWall)));
            var o = V(TrackX((between[k] + upto[k]) * 0.5f), (between[k] + upto[k]) * 0.5f);
            plan.ways.Add(new FjordCityWay($"{name}'s gate path", FjordCityWayKind.Path, 1.6f, o + V(1.5f, 0f), o + V(8f, 0f)));
            plan.works.Add(new FjordCityWork($"{name}'s hay rack", FjordCityWorkKind.HayRack, o + V(20f, -6f), o + V(38f, -4f), 0.5f, 1.8f));
        }
    }

    static void Mill(FjordCityPlan plan)
    {
        var stream = FjordGround.FanStream;
        Vector2 Near(float h)
        {
            var best = stream[0];
            foreach (var p in stream)
                if (Mathf.Abs(H(p) - h) < Mathf.Abs(H(best) - h)) best = p;
            return best;
        }
        Vector2 Across(Vector2 p)
        {
            var down = FjordGround.Downhill(p.x, p.y).normalized;
            var n = new Vector2(-down.y, down.x);
            return n.y > 0f ? n : -n;
        }
        var millAt = Near(9f);
        var sawAt = Near(5.5f);
        var mill = millAt + Across(millAt) * 4.6f;
        var saw = sawAt + Across(sawAt) * 4.8f;
        var downMill = FjordGround.Downhill(millAt.x, millAt.y).normalized;
        Add(plan, "the fall's mill", FjordCityUse.Mill, FjordCityQuarter.Mill, mill, 6f, 5f, Angle(downMill), FjordVillage.Rule.Level, 3.2f, FjordCityRoof.Turf, 34f, FjordCityPaint.Bare, 1, Angle(Across(millAt)), "the miller", "miller", 0);
        Add(plan, "the saw mill", FjordCityUse.Sawmill, FjordCityQuarter.Mill, saw, 12f, 4.5f, Angle(downMill), FjordVillage.Rule.Level, 2.8f, FjordCityRoof.Board, 26f, FjordCityPaint.Bare, 1, Angle(Across(sawAt)), "the miller", "sawyer", 0);
        foreach (var (d, a) in new[] { (6f, 11f), (10f, 11f), (2f, 11f), (14f, 10f), (8f, 13f), (12f, 13f), (16f, 12f) })
        {
            var house = mill + downMill * d + Across(millAt) * a;
            var pad = FjordVillage.PadOn(house, new Vector2(9f, 6f), Angle(Across(millAt)), FjordVillage.Rule.Level);
            if (Mathf.Max(pad.cut, pad.fill) > 1.6f || !Free(plan, pad)) continue;
            Add(plan, "the miller's house", FjordCityUse.MillHouse, FjordCityQuarter.Mill, house, 9f, 6f, Angle(Across(millAt)), FjordVillage.Rule.Level, 2.8f, FjordCityRoof.Turf, 32f, FjordCityPaint.Red, 1, Angle(-downMill), "the miller", "miller", 2);
            break;
        }
        plan.works.Add(new FjordCityWork("the mill race", FjordCityWorkKind.MillRace, Near(11f) + Across(millAt) * 1.5f, mill - Across(millAt) * 2.5f, 0.8f, 0.6f));
        float z = 340f, x = 530f;
        while (x > 480f && FjordGround.Height(x, z) > 0f) x -= 0.25f;
        var shore = V(x, z);
        plan.works.Add(new FjordCityWork("the mill landing", FjordCityWorkKind.Landing, shore + V(3f, 0f), shore - V(7f, 0f), 2.5f, 0.6f));
        var millDoor = plan.buildings.Find(b => b.use == FjordCityUse.Mill).door;
        plan.ways.Add(new FjordCityWay("the mill path", FjordCityWayKind.Path, 1.4f, shore + V(3f, 0f), saw + downMill * 7.5f + Across(sawAt) * 3.6f, saw + Across(sawAt) * 3.6f - downMill * 6.5f, millDoor + Across(millAt) * 0.8f, millDoor));
    }

    public static float Reach(FjordCityPlan plan, Vector2 p, int ways)
    {
        float best = float.MaxValue;
        for (int i = 0; i < ways; i++)
        {
            var w = plan.ways[i];
            best = Mathf.Min(best, Mathf.Max(0f, FjordVillage.ToLine(w.line, p) - w.width * 0.5f));
        }
        return best;
    }

    public static bool Outbuilding(FjordCityUse use) => use is FjordCityUse.Loft or FjordCityUse.Barn or FjordCityUse.Byre or FjordCityUse.Woodshed or FjordCityUse.Boathouse or FjordCityUse.FireHouse or FjordCityUse.Mill or FjordCityUse.Sawmill;

    static void DoorPaths(FjordCityPlan plan)
    {
        int ways = plan.ways.Count;
        foreach (var b in plan.buildings)
        {
            if (Outbuilding(b.use) || Reach(plan, b.door, ways) <= DoorReach) continue;
            var step = b.door + (b.door - b.pad.centre).normalized * 0.7f;
            float far = float.MaxValue;
            var end = step;
            for (int i = 0; i < ways; i++)
            {
                var w = plan.ways[i];
                if (w.kind == FjordCityWayKind.Bridge || w.kind == FjordCityWayKind.Steps) continue;
                float d = FjordVillage.ToLine(w.line, step);
                if (d < far)
                {
                    far = d;
                    end = FjordVillage.NearestOn(w.line, step);
                }
            }
            plan.ways.Add(new FjordCityWay($"{b.name}'s path", FjordCityWayKind.Path, 1f, b.door, step, end));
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

    public static float Steepest(FjordCityWay way, out Vector2 where)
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
                float g = Mathf.Abs(H(q) - H(p)) / Mathf.Max(0.01f, Vector2.Distance(p, q));
                if (g > worst)
                {
                    worst = g;
                    where = p;
                }
            }
        }
        return worst;
    }

    public static List<(string way, string bound, Vector2 at)> Breaches(FjordCityPlan plan)
    {
        var bounds = new List<FjordCityBound>(plan.Bounds);
        foreach (var p in FjordVillage.Plan.plots)
            for (int i = 0; i < p.edge.Length; i++)
                if (p.bounds[i] != FjordBound.None) bounds.Add(new FjordCityBound(p.name, FjordCityBoundKind.DryStoneWall, p.edge[i], p.edge[(i + 1) % p.edge.Length]));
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

    static FjordCityOpeningKind OpeningFor(FjordCityBoundKind bound, FjordCityPlotKind plot) => bound switch
    {
        FjordCityBoundKind.RetainingWall => FjordCityOpeningKind.Steps,
        FjordCityBoundKind.DryStoneWall when plot == FjordCityPlotKind.Field || plot == FjordCityPlotKind.Terrace => FjordCityOpeningKind.Stile,
        _ => FjordCityOpeningKind.Gate,
    };

    static void Openings(FjordCityPlan plan)
    {
        foreach (var w in plan.ways)
        {
            var first = w.line[0];
            var last = w.line[w.line.Length - 1];
            foreach (var p in plan.plots)
            {
                if (!p.Holds(first) && !p.Holds(last)) continue;
                for (int i = 0; i < p.edge.Length; i++)
                {
                    if (p.bounds[i] == FjordCityBoundKind.None) continue;
                    foreach (var at in Crossings(w.line, p.edge[i], p.edge[(i + 1) % p.edge.Length]))
                    {
                        var kind = OpeningFor(p.bounds[i], p.kind);
                        float wide = w.kind == FjordCityWayKind.Track ? 3.2f : kind == FjordCityOpeningKind.Stile ? 0.9f : Mathf.Max(1.2f, w.width + 0.2f);
                        plan.openings.Add(new FjordCityOpening(kind, p.name, w.name, at, wide));
                    }
                }
            }
        }
    }

    static void Earthworks(FjordCityPlan plan)
    {
        foreach (var b in plan.buildings)
        {
            if (b.pad.Scarred) plan.earth.Add(new FjordCityEarth($"{b.name}'s cut", FjordCityEarthKind.Cut, b.pad.Corners, b.pad.floor, b.pad.cut, 0f));
            if (b.pad.Walled) plan.earth.Add(new FjordCityEarth($"{b.name}'s fill", FjordCityEarthKind.Fill, b.pad.Corners, b.pad.floor, 0f, b.pad.fill));
        }
        foreach (var p in plan.plots)
        {
            if (p.kind != FjordCityPlotKind.Terrace) continue;
            float cut = 0f, fill = 0f;
            foreach (var c in p.edge)
            {
                cut = Mathf.Max(cut, H(c) - p.floor);
                fill = Mathf.Max(fill, p.floor - H(c));
            }
            plan.earth.Add(new FjordCityEarth($"{p.name}'s tread", FjordCityEarthKind.Terrace, p.edge, p.floor, cut, fill));
        }
        var quay = plan.ways[0];
        var edge = new List<Vector2>();
        foreach (var p in quay.line) edge.Add(p + V(-2f, 0f));
        for (int i = quay.line.Length - 1; i >= 0; i--) edge.Add(quay.line[i] + V(2f, 0f));
        float top = 0f;
        foreach (var p in quay.line) top = Mathf.Max(top, H(p));
        plan.earth.Add(new FjordCityEarth("the wharf's crib", FjordCityEarthKind.Quay, edge.ToArray(), top + 0.3f, 0f, top + 0.3f + 1.5f));
    }
}
