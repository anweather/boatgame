using System.Collections.Generic;
using UnityEngine;

// The houses along a city's streets (C30, C32): the theme's own frontage and depth, near the market first, on narrower plots and second rows till the town's homes are laid; the grid's houses by their cells, whole or halved.
public static class CityHousing
{
    public const float FillEvery = 30f, FillClear = 24f, SideStreetMost = 110f, BackClear = 2f;
    public const int InfillRounds = 3, MostSideStreets = 60;
    public const float YardRowFar = 100f;
    public const float PlotFront = 9f;

    internal static int HousesFromHomes(CityTheme theme)
    {
        var shops = theme.All(BuildingRole.Shop);
        bool inn = shops.Exists(x => x.name == "inn");
        return (inn ? 1 : 0) + Mathf.Min(CityPlans.MostShops, shops.Count - (inn ? 1 : 0));
    }

    internal static void Houses(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var house = theme.Of(BuildingRole.House);
        int keep = plan.housesWanted + HousesFromHomes(theme), want = keep + CityOpen.Spare(keep);
        var net = new CityNetwork(plan);
        w.serves = net.Serves;
        var order = new List<CityStreet>(plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s)));
        order.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
        float frontage, depth;
        switch (theme.layout)
        {
            case CityLayout.StreetAndPlots: frontage = PlotFront; depth = CityPatterns.PlotDeep; break;
            case CityLayout.DikesAndPans: frontage = CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f; depth = CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap; break;
            case CityLayout.SpineAndRibs: frontage = house.width + 2f; depth = CityPatterns.RibEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f; break;
            case CityLayout.Girths: frontage = house.width + 1.5f; depth = CityPatterns.GirthEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f; break;
            default: frontage = house.width + 2f; depth = house.depth + 4f; break;
        }
        int placed = TownCore.InPlay(plan) ? plan.Count(BuildingRole.House) : 0;
        if (theme.layout == CityLayout.DikesAndPans)
        {
            GridHouses(w, house, want);
            CityYardHomes.YardRow(w, house, frontage, depth);
            CityYardHomes.YardRow(w, house, frontage, depth, YardRowFar);
            CityYardHomes.NearestToTheYard(w, house);
            CityOpen.Leave(w, house, keep);
            return;
        }
        bool oneSide = theme.layout == CityLayout.ContourTerraces || theme.layout == CityLayout.CliffGalleries || theme.layout == CityLayout.SpineAndRibs || theme.layout == CityLayout.Girths;
        if (theme.layout == CityLayout.CapsAndBridges)
            foreach (var c in plan.caps)
                for (int k = 0; k < 6 && placed < want; k++)
                {
                    var out_ = IslandShape.Compass(k * 60f + w.U(800 + k) * 20f);
                    if (w.Put(house, c + out_ * (CityPatterns.CapLane + w.Rules.laneHalf + CityPlans.StreetClear + CityPlans.PlotGap + depth * 0.5f), -out_, frontage, depth) != null) placed++;
                }
        for (int pass = 0; pass < 2 && placed < want; pass++)
            foreach (var s in order)
            {
                if (placed >= want) break;
                if (pass == 0 && s.rank == RoadRank.Lane && theme.layout != CityLayout.StreetAndPlots) continue;
                int side = oneSide ? (theme.layout == CityLayout.SpineAndRibs || theme.layout == CityLayout.Girths ? RibSide(w, s) : w.UphillSide(s)) : 1;
                placed += w.FrontAlong(s, side, _ => house, frontage, depth, want - placed);
                if (!oneSide || pass == 1) placed += w.FrontAlong(s, -side, _ => house, frontage, depth, want - placed);
            }
        if (placed < want) placed = Infill(w, house, frontage, depth, placed, want);
        w.narrow = theme.leastFront > 0f ? Mathf.Min(frontage, theme.leastFront) : frontage;
        w.shallow = Mathf.Min(depth, house.depth + CityPlans.PlotGap * 2f + 2f);
        w.spare = plan.Count(BuildingRole.House) - want;
        plan.lateRungs = CityKnits.Rungs(w, false, house);
        w.spare = int.MaxValue / 2;
        plan.knits += CityKnits.Knit(w, false, house);
        for (int again = 0; again < InfillRounds && plan.Count(BuildingRole.House) < want; again++)
        {
            int had = plan.Count(BuildingRole.House);
            Infill(w, house, frontage, depth, had, want);
            if (plan.Count(BuildingRole.House) == had) break;
        }
        for (int again = 0; again < InfillRounds && CityRehoused.OffCliffs(w) > 0; again++) Infill(w, house, frontage, depth, plan.Count(BuildingRole.House), want);
        CityRehoused.OffCliffs(w);
        CityYardHomes.YardRow(w, house, frontage, depth);
        CityYardHomes.YardRow(w, house, frontage, depth, YardRowFar);
        CityYardHomes.NearestToTheYard(w, house);
        CityOpen.Leave(w, house, keep);
    }

    static bool FaceBound(CityTheme theme) => theme.layout == CityLayout.ContourTerraces || theme.layout == CityLayout.CliffGalleries;

    static int Infill(CityWork w, BuildingType house, float frontage, float depth, int placed, int want)
    {
        var plan = w.plan;
        var theme = w.theme;
        float narrow = theme.leastFront > 0f ? Mathf.Min(frontage, theme.leastFront) : frontage;
        float shallow = Mathf.Min(depth, house.depth + CityPlans.PlotGap * 2f + 2f);
        int Along(IEnumerable<CityStreet> streets, float front, float deep, bool both)
        {
            int n = 0;
            foreach (var s in streets)
            {
                if (placed + n >= want) break;
                if (s.kind == CityStreetKind.Bridge) continue;
                if (both)
                {
                    n += w.FrontAlong(s, 1, _ => house, front, deep, want - placed - n);
                    n += w.FrontAlong(s, -1, _ => house, front, deep, want - placed - n);
                }
                else n += w.FrontAlong(s, w.UphillSide(s), _ => house, front, deep, want - placed - n);
            }
            return n;
        }
        var order = new List<CityStreet>(plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s)));
        order.Sort((a, b) => (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
        int got = Along(order, narrow, depth, !FaceBound(theme));
        if (got > 0) plan.gave.Add(house.forms != null ? $"{got} more houses at their forms' widths{(FaceBound(theme) ? "" : " on both sides of every street and lane")}" : $"{got} houses on narrower plots ({narrow:0.#} m fronts, from {frontage:0.#} m){(FaceBound(theme) ? "" : " on both sides of every street and lane")}");
        placed += got;
        for (int round = 0; round < InfillRounds && placed < want; round++)
        {
            int before = plan.streets.Count;
            float laid = 0f;
            if (!FaceBound(theme))
                foreach (var s in order)
                {
                    if (s.rank == RoadRank.Lane || s.kind == CityStreetKind.Bridge) continue;
                    float back = w.Rules.HalfOf(s.rank) + CityPlans.StreetClear + CityPlans.PlotGap + depth + CityPlans.PlotGap + w.Rules.laneHalf + CityWork.StreetClearOf + BackClear;
                    foreach (int side in new[] { -1, 1 })
                        foreach (var made in w.Street(CityLines.Offset(s.way, side * back), w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, RoadRank.Lane))
                            laid += made.Length;
                }
            var backs = plan.streets.GetRange(before, plan.streets.Count - before);
            int mid = plan.streets.Count;
            float sideLaid = SideStreets(w);
            CityStreetEnds.JoinEnds(w);
            plan.rungs += CityKnits.Rungs(w, false, null, before);
            var fresh = plan.streets.GetRange(before, plan.streets.Count - before).FindAll(x => plan.streets.Contains(x) && w.serves(x));
            fresh.Sort((a, b) => (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
            int n = Along(fresh, narrow, shallow, !FaceBound(theme));
            placed += n;
            if (n > 0) plan.gave.Add($"round {round + 1}: {n} houses in a second row on {laid:0} m of back lanes and on {sideLaid:0} m of new minor streets ({plan.streets.Count - mid} pieces with their joins)");
            order = new List<CityStreet>(plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s)));
            order.Sort((a, b) => (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
            int again = Along(order, narrow, shallow, !FaceBound(theme));
            placed += again;
            if (again > 0) plan.gave.Add($"round {round + 1}: {again} more on shallower plots ({shallow:0.#} m deep, from {depth:0.#} m) where the new streets left room");
            if (n + again == 0) break;
        }
        return placed;
    }

    static float SideStreets(CityWork w)
    {
        var plan = w.plan;
        var spots = new List<Vector2>();
        for (float y = -plan.radius; y <= plan.radius; y += FillEvery)
            for (float x = -plan.radius; x <= plan.radius; x += FillEvery)
            {
                var p = plan.centre + new Vector2(x, y);
                if (!w.Inside(p) || (p - plan.market).magnitude > CityLayouts.MarketWalk - FillEvery || w.State(p) != CityWork.Free || !w.Land(p, CityPlans.PlotLowest + 0.5f)) continue;
                if (w.reach != null && !w.reach(p)) continue;
                spots.Add(p);
            }
        spots.Sort((a, b) => (a - plan.market).sqrMagnitude.CompareTo((b - plan.market).sqrMagnitude));
        float laid = 0f;
        int made = 0;
        foreach (var p in spots)
        {
            if (made >= MostSideStreets) break;
            if (w.State(p) != CityWork.Free) continue;
            var q = w.NearestStreet(p);
            float off = (p - q).magnitude;
            if (off < FillClear) continue;
            var dir = (p - q) / off;
            var from = q + dir * (w.Rules.majorHalf + 1f);
            var line = CityWork.Line(from, from + dir * SideStreetMost);
            foreach (var s in w.Street(line, w.afloat ? CityStreetKind.Walkway : CityStreetKind.Street, RoadRank.Minor))
            {
                laid += s.Length;
                made++;
            }
        }
        return laid;
    }

    static void GridHouses(CityWork w, BuildingType house, int want)
    {
        var plan = w.plan;
        var a = -plan.seaward;
        var b = CityLines.Perp(a);
        int lines = Mathf.CeilToInt(plan.radius / CityPatterns.GridEvery);
        float size = CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap;
        float half = (size - CityPlans.PlotGap) * 0.5f;
        var cells = new List<Vector2>();
        for (int i = -lines; i <= lines; i++)
            for (int j = -lines; j <= lines; j++) cells.Add(plan.market + a * ((i + 0.5f) * CityPatterns.GridEvery) + b * ((j + 0.5f) * CityPatterns.GridEvery));
        cells.Sort((x, y) => (x - plan.market).sqrMagnitude.CompareTo((y - plan.market).sqrMagnitude));
        Vector2 Face(Vector2 c)
        {
            var off = c - plan.market;
            return Mathf.Abs(Vector2.Dot(off, a)) > Mathf.Abs(Vector2.Dot(off, b)) ? -a * Mathf.Sign(Vector2.Dot(off, a)) : -b * Mathf.Sign(Vector2.Dot(off, b));
        }
        var whole = new List<Vector2>();
        var broken = new List<Vector2>();
        foreach (var c in cells)
        {
            if (!w.Inside(c) || (w.reach != null && !w.reach(c))) continue;
            if (w.Fits(new CityPlot { type = house, at = c, front = Face(c), width = size, depth = size })) whole.Add(c);
            else broken.Add(c);
        }
        int placed = 0, halves = 0, split = 0;
        int Halves(Vector2 c)
        {
            int got = 0;
            var f = Face(c);
            foreach (var g in new[] { f, CityLines.Perp(f) })
                foreach (int s in new[] { 1, -1 })
                {
                    if (placed >= want || got >= 2) continue;
                    var put = w.Put(house, c + g * (s * (half + CityPlans.PlotGap) * 0.5f), g * s, size, half);
                    if (put == null) continue;
                    if (!CityFronting.Fronts(plan, put))
                    {
                        w.Unplace(put);
                        continue;
                    }
                    placed++;
                    got++;
                }
            return got;
        }
        int spare = Mathf.Max(0, whole.Count - (want - whole.Count));
        for (int k = 0; k < whole.Count && placed < want; k++)
        {
            if (k < spare)
            {
                var put = w.Put(house, whole[k], Face(whole[k]), size, size);
                if (put != null && CityFronting.Fronts(plan, put))
                {
                    placed++;
                    continue;
                }
                if (put != null) w.Unplace(put);
            }
            split++;
            Halves(whole[k]);
        }
        foreach (var c in broken)
        {
            if (placed >= want) break;
            halves += Halves(c);
        }
        if (split > 0) plan.gave.Add($"{split} of the grid's {whole.Count} whole cells hold two houses back to back, each fronting its own dike ({size:0.#} by {half:0.#} m, from {size:0.#} m square): the courtyard is narrower");
        if (halves > 0) plan.gave.Add($"{halves} houses on half cells beside the major dikes and the works, where a whole cell does not fit");
    }

    static int RibSide(CityWork w, CityStreet s)
    {
        var a = CityStreetEnds.End(s, true);
        var b = CityStreetEnds.End(s, false);
        var along = (b - a).normalized;
        var toHead = w.headward;
        return Vector2.Dot(CityLines.Perp(along), toHead) >= 0f ? 1 : -1;
    }
}
