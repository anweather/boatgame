using System.Collections.Generic;
using UnityEngine;

// The fjord town's outer quarters as they are laid (FjordTown.Make): the cottages and boathouses on the west shore, the potato terraces up the scree with the switchback above, the farms on the east bank, the mills at the fall.
public static class FjordTownOutskirts
{
    static Vector2 V(float x, float z) => new(x, z);

    internal static void Shore(FjordTownPlan plan)
    {
        var g = plan.ground;
        var lane = new[] { V(326f, 537f), V(323.5f, 585f), V(326.5f, 630f), V(333f, 664f), V(350f, 688f), V(366f, 703f) };
        plan.ways.Add(new FjordTownWay("the shore lane", FjordTownWayKind.Lane, 3f, lane));
        plan.ways.Add(new FjordTownWay("the swale footbridge", FjordTownWayKind.Bridge, 1.6f, V(324.5f, 604.5f), V(FjordTown.BackLaneX(g, 604.5f), 604.5f)));
        int k = 0;
        for (float x = 306f; x <= 346f; x += 6.2f)
        {
            float shore = FjordTown.ShoreSouth(g, x, 540f);
            var at = V(x, shore + 0.6f + 4.5f);
            k++;
            FjordTown.Add(plan, $"boathouse {k}", FjordTownUse.Boathouse, FjordTownQuarter.Shore, at, 9f, 4.8f, 90f, FjordVillage.Rule.Level, 2.2f, FjordTown.Pick(at, 851, 3) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 34f, FjordTown.Pick(at, 852, 2) == 0 ? FjordTownPaint.Tar : FjordTownPaint.Bare, 1, 270f, "the boat's crew", "fisherman", 0);
            plan.works.Add(new FjordTownWork($"boathouse {k}'s hard", FjordTownWorkKind.Slipway, V(x, shore + 0.5f), V(x, shore - 5f), 3f, 0f));
        }
        plan.ways.Add(new FjordTownWay("the boathouses' hard", FjordTownWayKind.Path, 2.5f, V(326f, 537f), V(302f, 541.5f)));
        FjordTown.Add(plan, "the smokehouse", FjordTownUse.Smokehouse, FjordTownQuarter.Shore, V(307f, 586f), 4f, 4f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Turf, 36f, FjordTownPaint.Bare, 1, 0f, null, "fish smoking", 0);
        FjordTown.Add(plan, "the tar house", FjordTownUse.TarHouse, FjordTownQuarter.Shore, V(339f, 547f), 5f, 4f, 0f, FjordVillage.Rule.OnGround, 2.3f, FjordTownRoof.Slate, 30f, FjordTownPaint.Tar, 1, 180f, null, "tar boiling", 0);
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
            int households = 1 + (FjordTown.Unit(at, 853) < 0.35f ? 1 : 0);
            string trade = FjordTown.Pick(at, 854, 3) == 0 ? "net maker" : "fisherman";
            float turn = faces + 90f + (FjordTown.Unit(at, 855) - 0.5f) * 8f;
            int built = FjordTown.Add(plan, name, FjordTownUse.Cottage, FjordTownQuarter.Shore, at, 6.5f, 4.6f, turn, FjordVillage.Rule.OnGround, 2.2f, FjordTown.Pick(at, 856, 4) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 32f, FjordTown.Pick(at, 857, 3) == 0 ? FjordTownPaint.Red : FjordTownPaint.Tar, 1, faces, $"the {trade}'s household of {name}", trade, households);
            if (built >= 0) plan.plots.Add(new FjordTownPlot($"{name}'s yard", $"the {trade}'s household of {name}", FjordTownPlotKind.Yard, Yard(plan.buildings[built].pad, FjordTown.Facing(faces), 0.5f, 2.4f), FjordTown.All(4, FjordTownBoundKind.RoundpoleFence)));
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

    public static float TerraceFloor(int i) => FjordTown.TerraceFoot + 1f + FjordTown.TerraceRise * i;

    public static Vector2[] Contour(ISettlementGround g, float high, float from, float to, float step = 4f)
    {
        var line = new List<Vector2>();
        for (float z = from; z <= to + 0.01f; z += step) line.Add(V(FjordTown.WestTo(g, z, 336f, high), z));
        return line.ToArray();
    }

    internal static void Scree(FjordTownPlan plan)
    {
        var g = plan.ground;
        var steps = TerracesAndSteps(plan, g);
        var houses = ZigZag(plan, g, steps);
        CottersHouses(plan, g, houses);
    }

    static List<Vector2> TerracesAndSteps(FjordTownPlan plan, ISettlementGround g)
    {
        var walls = new List<Vector2[]>();
        for (int i = 0; i <= FjordTown.Terraces; i++) walls.Add(Contour(g, TerraceFloor(i) - 1f, FjordTown.TerraceFrom, FjordTown.TerraceTo));
        for (int i = 0; i < FjordTown.Terraces; i++)
        {
            float foot = i == 0 ? FjordTown.TerraceFoot : TerraceFloor(i - 1);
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
        var steps = new List<Vector2> { V(FjordTownStreets.LineX(plan.ways.Find(w => w.name == "the shore lane").line, FjordTown.TerraceStepsZ), FjordTown.TerraceStepsZ) };
        for (int i = 0; i <= FjordTown.Terraces; i++) steps.Add(V(FjordTown.WestTo(g, FjordTown.TerraceStepsZ, 336f, TerraceFloor(i) - 1f) - 0.6f, FjordTown.TerraceStepsZ));
        plan.ways.Add(new FjordTownWay("the terrace steps", FjordTownWayKind.Steps, 1.4f, steps.ToArray()));
        for (int i = 0; i < FjordTown.Terraces; i++)
            for (int k = 1; k < walls[i].Length; k++)
                foreach (var at in FjordTown.Crossings(steps.ToArray(), walls[i][k - 1], walls[i][k]))
                    plan.openings.Add(new FjordTownOpening(FjordTownOpeningKind.Steps, $"terrace {i + 1}'s wall", "the terrace steps", at, 1.6f));
        return steps;
    }

    static List<(Vector2 at, int dir)> ZigZag(FjordTownPlan plan, ISettlementGround g, List<Vector2> steps)
    {
        var top = steps[steps.Count - 1];
        var zig = new List<Vector2> { top };
        float h = TerraceFloor(FjordTown.Terraces) - 1f;
        float z = top.y;
        int dir = 1;
        var houses = new List<(Vector2 at, int dir)>();
        for (int leg = 0; leg < 5; leg++)
        {
            for (int k = 1; k <= 8; k++)
            {
                float zk = z + dir * 13f * k / 8f;
                zig.Add(V(FjordTown.ContourNear(g, zk, zig[zig.Count - 1].x, h + 3f * k / 8f), zk));
            }
            h += 3f;
            z += dir * 13f;
            if (leg == 1 || leg == 4) houses.Add((zig[zig.Count - 1], dir));
            dir = -dir;
        }
        plan.ways.Add(new FjordTownWay("the cotters' zig-zag", FjordTownWayKind.Path, 1.2f, zig.ToArray()));
        return houses;
    }

    static void CottersHouses(FjordTownPlan plan, ISettlementGround g, List<(Vector2 at, int dir)> houses)
    {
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
                    var tried = FjordVillage.PadOn(g, spot, new Vector2(5.5f, 3.3f), FjordTown.Angle(along), FjordVillage.Rule.Level);
                    if (fits || Mathf.Max(tried.cut, tried.fill) > 2.4f) continue;
                    at = spot;
                    fits = true;
                }
            int built = FjordTown.Add(plan, names[k], FjordTownUse.Cottage, FjordTownQuarter.Scree, at, 5.5f, 3.3f, FjordTown.Angle(along), FjordVillage.Rule.Level, 2.1f, FjordTownRoof.Turf, 30f, FjordTownPaint.Bare, 1, FjordTown.Angle(-along), k == 0 ? "the high cotter" : "the top cotter", k == 0 ? "cotter and goatherd" : "cotter and basket maker", 1);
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
            float west = FjordTown.RiverWest(g, z, 400f);
            line.Add(V(Mathf.Max(FjordTown.BankTop(g, z, FjordTown.RiverEast(g, z, west), 1f) + 4.5f, 459f), z));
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
        float b0 = x1From > 0f ? TrackX(g, z0) + x1From : FjordTown.EastTo(g, z0, 480f, 2.6f) - 1f;
        float b1 = x1From > 0f ? TrackX(g, z1) + x1From : FjordTown.EastTo(g, z1, 480f, 2.6f) - 1f;
        return new[] { V(a0, z0), V(b0, z0), V(b1, z1), V(a1, z1) };
    }

    internal static void Farms(FjordTownPlan plan)
    {
        var g = plan.ground;
        plan.ways.Add(new FjordTownWay("the farm track", FjordTownWayKind.Track, 3f, Track(g)));
        var smithy = V(TrackX(g, 716f) + 7f, 716f);
        plan.plots.Add(new FjordTownPlot("the smith's yard", "the smith", FjordTownPlotKind.Yard, Quad(g, 711f, 733f, 2.2f, 20f), FjordTown.All(4, FjordTownBoundKind.RoundpoleFence)));
        FjordTown.Add(plan, "the smithy", FjordTownUse.Smithy, FjordTownQuarter.Farms, smithy, 7f, 5.5f, 90f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Slate, 30f, FjordTownPaint.Bare, 1, 180f, "the smith", "smith", 0);
        FjordTown.Add(plan, "the smith's house", FjordTownUse.Cottage, FjordTownQuarter.Farms, V(TrackX(g, 727f) + 8f, 727f), 8f, 5.5f, 0f, FjordVillage.Rule.OnGround, 2.6f, FjordTownRoof.Turf, 32f, FjordTownPaint.Red, 1, 180f, "the smith", "smith", 1);
        plan.plots.Add(new FjordTownPlot("the smithy meadow", "the smith", FjordTownPlotKind.Field, Quad(g, 711f, 733f, 20f, -1f), FjordTown.All(4, FjordTownBoundKind.DryStoneWall)));
        string[] farms = { "the south farm", "the middle farm", "the north farm" };
        float[] at = { 748f, 800f, 852f };
        for (int k = 0; k < farms.Length; k++)
        {
            float z = at[k];
            string farm = farms[k];
            plan.plots.Add(new FjordTownPlot($"{farm}'s yard", farm, FjordTownPlotKind.Yard, Quad(g, z - 14f, z + 14f, 2.2f, 34f), FjordTown.All(4, FjordTownBoundKind.RoundpoleFence)));
            plan.plots.Add(new FjordTownPlot($"{farm}'s home field", farm, FjordTownPlotKind.Field, Quad(g, z - 14f, z + 14f, 34f, -1f), FjordTown.All(4, FjordTownBoundKind.DryStoneWall)));
            var o = V(TrackX(g, z), z);
            FjordTown.Add(plan, $"{farm}'s house", FjordTownUse.FarmHouse, FjordTownQuarter.Farms, o + V(10f, 8f), 12f, 6.5f, 0f, FjordVillage.Rule.OnGround, 5.4f, k == 1 ? FjordTownRoof.Slate : FjordTownRoof.Turf, 38f, k == 1 ? FjordTownPaint.White : FjordTownPaint.Red, 2, 270f, $"{farm}'s farmer", "farmer", 2);
            FjordTown.Add(plan, $"{farm}'s loft", FjordTownUse.Loft, FjordTownQuarter.Farms, o + V(24f, 8.5f), 5f, 5f, 0f, FjordVillage.Rule.OnGround, 4.6f, FjordTownRoof.Board, 40f, FjordTownPaint.Bare, 2, 270f, $"{farm}'s farmer", "farmer", 0);
            FjordTown.Add(plan, $"{farm}'s barn", FjordTownUse.Barn, FjordTownQuarter.Farms, o + V(18.3f, -6f), 14f, 8.5f, 0f, FjordVillage.Rule.OnGround, 4.4f, FjordTownRoof.Turf, 36f, FjordTownPaint.Red, 1, 90f, $"{farm}'s farmer", "farmer", 0);
            FjordTown.Add(plan, $"{farm}'s byre", FjordTownUse.Byre, FjordTownQuarter.Farms, o + V(30.5f, 8f), 5f, 9f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Turf, 32f, FjordTownPaint.Bare, 1, 180f, $"{farm}'s farmer", "farmer", 0);
            FjordTown.Add(plan, $"{farm}'s cotter's cottage", FjordTownUse.Cottage, FjordTownQuarter.Farms, o + V(7.4f, -8f), 6f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.2f, FjordTownRoof.Turf, 30f, FjordTownPaint.Bare, 1, 90f, $"{farm}'s cotter", "cotter and farmhand", 1);
            plan.ways.Add(new FjordTownWay($"{farm}'s field gate path", FjordTownWayKind.Path, 1.6f, o + V(0f, 0.5f), o + V(26f, 0.5f), o + V(40f, 0.5f)));
            plan.works.Add(new FjordTownWork($"{farm}'s hay rack", FjordTownWorkKind.HayRack, o + V(42f, -10f), o + V(42f, 10f), 0.5f, 1.8f));
        }
        float[] between = { 762f, 814f, 866f };
        float[] upto = { 786f, 838f, 878f };
        for (int k = 0; k < between.Length; k++)
        {
            string name = $"the {new[] { "lower", "upper", "head" }[k]} meadow";
            plan.plots.Add(new FjordTownPlot(name, farms[k], FjordTownPlotKind.Field, Quad(g, between[k], upto[k], 2.2f, -1f), FjordTown.All(4, FjordTownBoundKind.DryStoneWall)));
            var o = V(TrackX(g, (between[k] + upto[k]) * 0.5f), (between[k] + upto[k]) * 0.5f);
            plan.ways.Add(new FjordTownWay($"{name}'s gate path", FjordTownWayKind.Path, 1.6f, o + V(-1f, 0f), o + V(8f, 0f)));
            plan.works.Add(new FjordTownWork($"{name}'s hay rack", FjordTownWorkKind.HayRack, o + V(20f, -2f), o + V(38f, 0f), 0.5f, 1.8f));
        }
    }

    internal static void Mill(FjordTownPlan plan)
    {
        var g = plan.ground;
        var stream = g.Marks.LineOf(FjordTown.FanStream);
        Vector2 Near(float h)
        {
            var best = stream[0];
            foreach (var p in stream)
                if (Mathf.Abs(FjordTown.H(g, p) - h) < Mathf.Abs(FjordTown.H(g, best) - h)) best = p;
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
        FjordTown.Add(plan, "the fall's mill", FjordTownUse.Mill, FjordTownQuarter.Mill, mill, 6f, 5f, FjordTown.Angle(downMill), FjordVillage.Rule.Level, 3.2f, FjordTownRoof.Turf, 34f, FjordTownPaint.Bare, 1, FjordTown.Angle(Across(millAt)), "the miller", "miller", 0);
        FjordTown.Add(plan, "the saw mill", FjordTownUse.Sawmill, FjordTownQuarter.Mill, saw, 12f, 4.5f, FjordTown.Angle(downMill), FjordVillage.Rule.Level, 2.8f, FjordTownRoof.Board, 26f, FjordTownPaint.Bare, 1, FjordTown.Angle(Across(sawAt)), "the miller", "sawyer", 0);
        foreach (var (d, a) in new[] { (6f, 11f), (10f, 11f), (2f, 11f), (14f, 10f), (8f, 13f), (12f, 13f), (16f, 12f) })
        {
            var house = mill + downMill * d + Across(millAt) * a;
            var pad = FjordVillage.PadOn(g, house, new Vector2(9f, 6f), FjordTown.Angle(Across(millAt)), FjordVillage.Rule.Level);
            if (Mathf.Max(pad.cut, pad.fill) > 1.6f || !FjordTown.Free(plan, pad)) continue;
            FjordTown.Add(plan, "the miller's house", FjordTownUse.MillHouse, FjordTownQuarter.Mill, house, 9f, 6f, FjordTown.Angle(Across(millAt)), FjordVillage.Rule.Level, 2.8f, FjordTownRoof.Turf, 32f, FjordTownPaint.Red, 1, FjordTown.Angle(-downMill), "the miller", "miller", 2);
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
}
