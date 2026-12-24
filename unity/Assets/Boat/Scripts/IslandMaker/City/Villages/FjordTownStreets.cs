using System.Collections.Generic;
using UnityEngine;

// The fjord town's street quarters as they are laid (FjordTown.Make): the wharf's store rows on the holm, the market at its head, the street north and its lots, the churchyard.
public static class FjordTownStreets
{
    static Vector2 V(float x, float z) => new(x, z);

    internal static void Wharf(FjordTownPlan plan)
    {
        var g = plan.ground;
        var quay = new List<Vector2>();
        for (float z = 547f; z <= 654f; z += 2.5f) quay.Add(V(FjordTown.RiverWest(g, z) - 1f, z));
        plan.ways.Add(new FjordTownWay("the wharf", FjordTownWayKind.Quay, 4f, quay.ToArray()));
        var lane = new List<Vector2>();
        string[] rows = { "the first row", "the second row", "the third row", "the fourth row", "the fifth row", "the sixth row" };
        var backs = new float[rows.Length];
        for (int k = 0; k < rows.Length; k++)
        {
            float z = FjordTown.GardZ(k);
            backs[k] = float.MaxValue;
            for (int side = -1; side <= 1; side += 2)
            {
                float zc = z + side * (FjordTown.PassageWide * 0.5f + 0.05f + FjordTown.GardWide * 0.5f), edge = FjordTown.BankWest(g, zc, FjordTown.GardWide * 0.5f), lx = FjordTown.BackLaneX(g, zc);
                var (storeDeep, backDeep) = FjordTown.DepthsAt(g, zc);
                var at = V(edge - FjordTown.QuayBack - storeDeep * 0.5f, zc);
                int floors = 2 + FjordTown.Pick(at, 821, 2);
                var paint = FjordTown.WharfPaints[k * 2 + (side > 0 ? 1 : 0)];
                float faces = side > 0 ? 270f : 90f;
                FjordTown.Add(plan, $"{rows[k]}'s {(side > 0 ? "north" : "south")} store", FjordTownUse.WharfStore, FjordTownQuarter.Wharf, at, storeDeep, FjordTown.GardWide, 0f, FjordVillage.Rule.OnGround, 2.6f * floors + 0.4f, FjordTownRoof.Board, 52f, paint, floors, faces, null, "stockfish merchant", 0);
                backs[k] = Mathf.Min(backs[k], edge - FjordTown.QuayBack - storeDeep - 0.6f);
                if (side > 0) plan.works.Add(new FjordTownWork($"{rows[k]}'s crane", FjordTownWorkKind.Crane, V(edge - FjordTown.QuayBack + 0.3f, zc), V(edge + 0.8f, zc), 0.5f, 2.6f * floors + 2f));
                if (backDeep < 6f) continue;
                var home = V(edge - FjordTown.QuayBack - storeDeep - 1f - backDeep * 0.5f, zc);
                int households = side > 0 ? 2 : 3 + FjordTown.Pick(home, 823, 2);
                string who = side > 0 ? $"{rows[k]}'s merchant" : $"{rows[k]}'s hands";
                if (FjordTown.Add(plan, $"{rows[k]}'s {(side > 0 ? "merchant's house" : "lodging")}", FjordTownUse.WharfHouse, FjordTownQuarter.Wharf, home, backDeep, FjordTown.GardWide, 0f, FjordVillage.Rule.OnGround, 5.6f, FjordTownRoof.Board, 50f, paint, 2, faces, who, side > 0 ? "stockfish merchant" : "wharf hand", households) < 0) continue;
                lane.Add(V(lx, zc - FjordTown.GardWide * 0.5f - 0.2f));
                lane.Add(V(lx, zc + FjordTown.GardWide * 0.5f + 0.2f));
            }
        }
        lane.Sort((p, q) => p.y.CompareTo(q.y));
        plan.ways.Add(new FjordTownWay("the holm lane", FjordTownWayKind.Lane, 2.6f, lane.ToArray()));
        for (int k = 0; k < rows.Length; k++)
        {
            float z = FjordTown.GardZ(k);
            bool onLane = z > lane[0].y && z < lane[lane.Count - 1].y;
            float end = onLane ? LineX(lane.ToArray(), z) + 1.4f : backs[k];
            plan.ways.Add(new FjordTownWay($"{rows[k]}'s passage", FjordTownWayKind.Passage, FjordTown.PassageWide, V(FjordTown.RiverWest(g, z) - 3f, z), V(end, z)));
            if (k % 2 == 1 && onLane)
            {
                var fire = V(end - 1.4f - 4.9f, z + 0.5f);
                var pad = FjordVillage.PadOn(g, fire, new Vector2(4.5f, 4.5f), 0f, FjordVillage.Rule.OnGround);
                if (pad.low > 0.6f && pad.floor > g.Water + 1.2f)
                    FjordTown.Add(plan, $"{rows[k]}'s fire house", FjordTownUse.FireHouse, FjordTownQuarter.Wharf, fire, 4.5f, 4.5f, 0f, FjordVillage.Rule.OnGround, 2.4f, FjordTownRoof.Slate, 38f, FjordTownPaint.Bare, 1, 0f, null, "the row's kitchen", 0);
            }
        }
        var tip = quay[quay.Count - 1] - V(2.2f, 0f);
        plan.ways.Add(new FjordTownWay("the holm bridge", FjordTownWayKind.Bridge, 3f, tip, V(386f, 688f)));
    }

    internal static void MarketPlace(FjordTownPlan plan)
    {
        var g = plan.ground;
        var square = new[] { V(366f, 694f), V(410f, 697f), V(412f, 728f), V(364f, 731f) };
        plan.plots.Add(new FjordTownPlot("the market", "the town", FjordTownPlotKind.Square, square, FjordTown.All(4, FjordTownBoundKind.None)));
        plan.ways.Add(new FjordTownWay("the market's way", FjordTownWayKind.Street, 5f, V(386f, 688f), V(386f, 705f), V(378f, 722f), V(377.5f, 732f)));
        float z = 712f, west = FjordTown.BankTop(g, z, FjordTown.RiverWest(g, z, 400f), -1f) - 1.5f, east = FjordTown.BankTop(g, z, FjordTown.RiverEast(g, z, FjordTown.RiverWest(g, z, 400f)), 1f) + 1.5f;
        plan.ways.Add(new FjordTownWay("the market's river way", FjordTownWayKind.Lane, 3.5f, V(386f, 705f), V(west, z)));
        plan.ways.Add(new FjordTownWay("the river bridge", FjordTownWayKind.Bridge, 3.5f, V(west, z), V(east, z)));
        plan.ways.Add(new FjordTownWay("the bridge lane", FjordTownWayKind.Lane, 3.2f, V(east, z), V(455f, 701f)));
        FjordTown.Add(plan, "the merchant's house", FjordTownUse.MerchantHouse, FjordTownQuarter.Market, V(398f, 740f), 15f, 9f, 2f, FjordVillage.Rule.OnGround, 6.2f, FjordTownRoof.Slate, 40f, FjordTownPaint.White, 2, 270f, "the merchant", "merchant and shipowner", 2);
        FjordTown.Add(plan, "the merchant's warehouse", FjordTownUse.Loft, FjordTownQuarter.Market, V(410f, 726f), 7f, 11f, 2f, FjordVillage.Rule.OnGround, 5.4f, FjordTownRoof.Board, 48f, FjordTownPaint.Red, 2, 180f, "the merchant", "merchant and shipowner", 0);
        FjordTown.Add(plan, "the inn", FjordTownUse.Inn, FjordTownQuarter.Market, V(358f, 724f), 9f, 14f, -3f, FjordVillage.Rule.OnGround, 6f, FjordTownRoof.Slate, 42f, FjordTownPaint.Ochre, 2, 0f, "the innkeeper", "innkeeper", 2);
        FjordTown.Add(plan, "the customs house", FjordTownUse.CustomsHouse, FjordTownQuarter.Market, V(399f, 691f), 8f, 6f, 4f, FjordVillage.Rule.OnGround, 3.2f, FjordTownRoof.Slate, 40f, FjordTownPaint.White, 1, 180f, "the customs man", "customs officer", 1);
        FjordTown.Add(plan, "the bakery", FjordTownUse.Bakery, FjordTownQuarter.Market, V(357f, 705.2f), 7f, 9f, -5f, FjordVillage.Rule.OnGround, 3f, FjordTownRoof.Turf, 34f, FjordTownPaint.Red, 1, 0f, "the baker", "baker", 1);
        plan.works.Add(new FjordTownWork("the market well", FjordTownWorkKind.Well, V(392f, 716f), V(393.4f, 716f), 1.4f, 0.8f));
    }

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

    internal static void Street(FjordTownPlan plan)
    {
        var g = plan.ground;
        plan.ways.Add(new FjordTownWay("the street", FjordTownWayKind.Street, 5f, FjordTown.StreetLine));
        plan.ways.Add(new FjordTownWay("the back street", FjordTownWayKind.Lane, 3.2f, FjordTown.BackStreetLine));
        int n = 0;
        float BackOf(float z) => LineX(FjordTown.BackStreetLine, z);
        float street = new FjordTownWay("", FjordTownWayKind.Street, 5f, FjordTown.StreetLine).Length, back = new FjordTownWay("", FjordTownWayKind.Lane, 3.2f, FjordTown.BackStreetLine).Length;
        Lots(plan, FjordTown.StreetLine, 1, 16f, street, ref n, FjordTown.LotStyle.Town, (z, x) => Mathf.Clamp(FjordTown.RiverWest(g, z, x) - 5f - x, 14f, 40f));
        Lots(plan, FjordTown.StreetLine, -1, 70f, street - 16f, ref n, FjordTown.LotStyle.Town, (z, x) => Mathf.Clamp(x - (float.IsNaN(BackOf(z)) ? x - 30f : BackOf(z) + 2.4f), 12f, 40f));
        Churchyard(plan);
        int m = 0;
        Lots(plan, FjordTown.BackStreetLine, -1, 121f, back - 30f, ref m, FjordTown.LotStyle.Back, (z, x) => Mathf.Clamp(x - FjordTown.WestTo(g, z, x, 3.2f) - 0.5f, 9f, 26f));
        Lots(plan, FjordTown.BackStreetLine, 1, 2f, 25f, ref m, FjordTown.LotStyle.Back, (z, x) => Mathf.Clamp(743.2f - z, 9f, 26f));
    }

    static void Lots(FjordTownPlan plan, Vector2[] line, int side, float s, float length, ref int n, FjordTown.LotStyle style, System.Func<float, float, float> depthOf)
    {
        var g = plan.ground;
        float half = style == FjordTown.LotStyle.Town ? 3f : 2.1f;
        int lot = 0;
        var last = FjordTownPaint.Red;
        while (s < length - 8f)
        {
            var a = PointAt(line, s, out var da);
            float front = style == FjordTown.LotStyle.Town ? 11f + 5f * FjordTown.Unit(a, 831 + side) : 9f + 4f * FjordTown.Unit(a, 861);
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
            FjordTownUse use = style == FjordTown.LotStyle.Back ? FjordTownUse.Cottage : FjordTownUse.TownHouse;
            if (style == FjordTown.LotStyle.Town && side < 0 && lot == 0) use = FjordTownUse.Rectory;
            if (style == FjordTown.LotStyle.Town && side > 0 && lot == 1) use = FjordTownUse.School;
            bool gable = use != FjordTownUse.Rectory && use != FjordTownUse.School && FjordTown.Unit(mid, 833) < 0.45f;
            float wide = use == FjordTownUse.Rectory ? 13f : style == FjordTown.LotStyle.Back ? (gable ? 6f : Mathf.Min(front - 2f, 7.5f + 1.5f * FjordTown.Unit(mid, 862))) : gable ? 7f + 1.5f * FjordTown.Unit(mid, 834) : Mathf.Min(front - 2.2f, 10f + 3f * FjordTown.Unit(mid, 835));
            float deep = use == FjordTownUse.Rectory ? 8f : style == FjordTown.LotStyle.Back ? (gable ? 7.5f + FjordTown.Unit(mid, 863) : 5.5f) : gable ? 10f + 2f * FjordTown.Unit(mid, 836) : 7f + FjordTown.Unit(mid, 837);
            float ways = FjordTown.Unit(mid, 868), room0 = Mathf.Min(deepA, deepB) - deep, set = style == FjordTown.LotStyle.Back ? 1.2f + FjordTown.Unit(mid, 864) : 2.5f + 1.5f * FjordTown.Unit(mid, 838);
            if (style == FjordTown.LotStyle.Town && ways < 0.24f && room0 > 13f) set += 2.4f + 1.6f * FjordTown.Unit(mid, 869);
            if (style == FjordTown.LotStyle.Back && ways < 0.3f && room0 > 9f) set += 1.6f;
            float aslant = use != FjordTownUse.Rectory && ways > 0.7f ? (FjordTown.Unit(mid, 870) < 0.5f ? -1f : 1f) * (3f + 5f * FjordTown.Unit(mid, 871)) : 0f;
            float porch = use == FjordTownUse.TownHouse && set > 3.1f || use == FjordTownUse.Cottage && set > 2.4f ? (FjordTown.Unit(mid, 872) < 0.6f ? 1.25f : 0f) : 0f;
            var at = mid + outward * (set + deep * 0.5f);
            float turn = (gable ? FjordTown.Angle(outward) : FjordTown.Angle(dir)) + aslant;
            int floors = use == FjordTownUse.School || style == FjordTown.LotStyle.Back ? 1 : use == FjordTownUse.Rectory ? 2 : 1 + (FjordTown.Unit(mid, 839) < 0.62f ? 1 : 0);
            int households = use == FjordTownUse.School ? 1 : use == FjordTownUse.Rectory ? 2 : style == FjordTown.LotStyle.Back ? 1 + (FjordTown.Unit(mid, 865) < 0.4f ? 1 : 0) : floors + FjordTown.Pick(mid, 840, 2);
            var paint = use == FjordTownUse.Rectory ? FjordTownPaint.White : style == FjordTown.LotStyle.Back ? new[] { FjordTownPaint.Red, FjordTownPaint.Bare, FjordTownPaint.Tar, FjordTownPaint.Red }[FjordTown.Pick(mid, 866, 4)] : new[] { FjordTownPaint.Red, FjordTownPaint.Red, FjordTownPaint.Red, FjordTownPaint.White, FjordTownPaint.Red, FjordTownPaint.Ochre, FjordTownPaint.White, FjordTownPaint.Bare }[FjordTown.Pick(mid, 841, 8)];
            if (style == FjordTown.LotStyle.Town && paint == last && use != FjordTownUse.Rectory) paint = FjordTownPaint.Red;
            last = paint;
            var roof = style == FjordTown.LotStyle.Back ? (FjordTown.Pick(mid, 867, 4) == 0 ? FjordTownRoof.Slate : FjordTownRoof.Turf) : new[] { FjordTownRoof.Slate, FjordTownRoof.Slate, FjordTownRoof.Turf, FjordTownRoof.Turf, FjordTownRoof.Slate, FjordTownRoof.Board }[FjordTown.Pick(mid, 842, 6)];
            n++;
            string trade = use == FjordTownUse.Rectory ? "priest" : use == FjordTownUse.School ? "schoolmaster" : FjordTown.Trades[FjordTown.Pick(mid, 843, FjordTown.Trades.Length)];
            string name = use == FjordTownUse.Rectory ? "the rectory" : use == FjordTownUse.School ? "the school" : style == FjordTown.LotStyle.Back ? $"back street cottage {n}" : $"street house {n}";
            string owner = use == FjordTownUse.Rectory ? "the priest" : use == FjordTownUse.School ? "the schoolmaster" : $"the {trade} of {name}";
            int built = FjordTown.Add(plan, name, use, FjordTownQuarter.Street, at, gable ? deep : wide, gable ? wide : deep, turn, FjordVillage.Rule.OnGround, 2.7f * floors + 0.3f - (style == FjordTown.LotStyle.Back ? 0.6f : 0f), roof, gable ? 45f : 38f, paint, floors, FjordTown.Angle(-outward) + aslant, owner, trade, households, porch);
            if (built >= 0)
            {
                var sides = FjordTownBoundKind.RoundpoleFence;
                var front0 = style == FjordTown.LotStyle.Back ? FjordTownBoundKind.RoundpoleFence : FjordTownBoundKind.PicketFence;
                var back0 = side < 0 ? FjordTownBoundKind.DryStoneWall : FjordTownBoundKind.RoundpoleFence;
                var bounds = side < 0 ? new[] { sides, back0, sides, front0 } : new[] { front0, sides, back0, sides };
                plan.plots.Add(new FjordTownPlot($"{name}'s yard and garden", owner, FjordTownPlotKind.Yard, edge, bounds));
                var house = plan.buildings[built].pad;
                float behind = Mathf.Abs(Vector2.Dot(house.Along * house.size.x * 0.5f, outward)) + Mathf.Abs(Vector2.Dot(house.Across * house.size.y * 0.5f, outward));
                float room = Mathf.Min(deepA, deepB) - set - (house.centre - mid).magnitude - behind;
                int kind = use == FjordTownUse.Rectory ? 2 : style == FjordTown.LotStyle.Back ? 1 : FjordTown.Pick(mid, 844, 3);
                if (kind == 2 && room < FjordTown.BarnDeep + FjordTown.BarnBefore + 1.2f) kind = 1;
                var shed = kind == 0 ? (FjordTownUse.Loft, 4.6f + 1f * FjordTown.Unit(mid, 846), 4.6f + 0.6f * FjordTown.Unit(mid, 847), 4.0f + 0.9f * FjordTown.Unit(mid, 848), FjordTownRoof.Board) : kind == 1 ? (FjordTownUse.Woodshed, 4.5f, 3.2f, 2.3f, FjordTownRoof.Turf) : (FjordTownUse.Barn, 10f, FjordTown.BarnDeep, 3.6f, FjordTownRoof.Turf);
                if (room > shed.Item3 + 2.5f)
                {
                    var sat = house.centre + outward * (behind + Mathf.Min(4f, room - shed.Item3 - 1.2f) + shed.Item3 * 0.5f) + dir * ((FjordTown.Unit(mid, 845) - 0.5f) * Mathf.Max(0f, front - shed.Item2 - 3f));
                    FjordTown.Add(plan, $"{name}'s {shed.Item1.ToString().ToLowerInvariant()}", shed.Item1, FjordTownQuarter.Street, sat, shed.Item2, shed.Item3, FjordTown.Angle(dir), FjordVillage.Rule.OnGround, shed.Item4, shed.Item5, 35f, shed.Item1 == FjordTownUse.Loft ? FjordTownPaint.Bare : paint, 1, FjordTown.Angle(-outward), owner, trade, 0);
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
        plan.plots.Add(new FjordTownPlot("the churchyard", "the parish", FjordTownPlotKind.Churchyard, yard, FjordTown.All(4, FjordTownBoundKind.DryStoneWall)));
        FjordTown.Add(plan, "the church", FjordTownUse.Church, FjordTownQuarter.Church, V(354f, 765f), 26f, 10f, 0f, FjordVillage.Rule.OnGround, 6.2f, FjordTownRoof.Slate, 50f, FjordTownPaint.White, 1, 180f, null, "the parish", 0);
        plan.ways.Add(new FjordTownWay("the church path", FjordTownWayKind.Path, 1.8f, V(376f, 772.5f), V(339f, 772.5f), V(339f, 765f), V(341f, 765f)));
    }
}
