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
        var house = w.theme.Of(BuildingRole.House);
        int keep = plan.housesWanted + HousesFromHomes(w.theme), want = keep + CityOpen.Spare(keep);
        w.serves = new CityNetwork(plan).Serves;
        var (frontage, depth) = PlotSize(w, house);
        if (w.theme.layout == CityLayout.DikesAndPans) GridHouses(w, house, want);
        else AlongTheStreets(w, house, frontage, depth, want);
        CityYardHomes.YardRow(w, house, frontage, depth);
        CityYardHomes.YardRow(w, house, frontage, depth, YardRowFar);
        CityYardHomes.NearestToTheYard(w, house);
        CityOpen.Leave(w, house, keep);
    }

    static (float frontage, float depth) PlotSize(CityWork w, BuildingType house)
    {
        switch (w.theme.layout)
        {
            case CityLayout.StreetAndPlots: return (PlotFront, CityPatterns.PlotDeep);
            case CityLayout.DikesAndPans: return (CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f, CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap);
            case CityLayout.SpineAndRibs: return (house.width + 2f, CityPatterns.RibEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f);
            case CityLayout.Girths: return (house.width + 1.5f, CityPatterns.GirthEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f);
            default: return (house.width + 2f, house.depth + 4f);
        }
    }

    static List<CityStreet> Served(CityWork w) => w.plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s));

    static List<CityStreet> NearestFirst(CityPlan plan, List<CityStreet> streets)
    {
        streets.Sort((a, b) => (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
        return streets;
    }

    static void AlongTheStreets(CityWork w, BuildingType house, float frontage, float depth, int want)
    {
        var (plan, theme) = (w.plan, w.theme);
        int placed = TownCore.InPlay(plan) ? plan.Count(BuildingRole.House) : 0;
        var order = Served(w);
        order.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
        if (theme.layout == CityLayout.CapsAndBridges) placed += RoundTheCaps(w, house, frontage, depth, want - placed);
        placed += ByRank(w, order, house, frontage, depth, want - placed);
        if (placed < want) Infill(w, house, frontage, depth, placed, want);
        w.narrow = Narrowed(theme, frontage);
        w.shallow = Shallowed(house, depth);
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
    }

    static float Narrowed(CityTheme theme, float frontage) => theme.leastFront > 0f ? Mathf.Min(frontage, theme.leastFront) : frontage;

    static float Shallowed(BuildingType house, float depth) => Mathf.Min(depth, house.depth + CityPlans.PlotGap * 2f + 2f);

    static int RoundTheCaps(CityWork w, BuildingType house, float frontage, float depth, int want)
    {
        int placed = 0;
        foreach (var c in w.plan.caps)
            for (int k = 0; k < 6 && placed < want; k++)
            {
                var out_ = IslandShape.Compass(k * 60f + w.U(800 + k) * 20f);
                if (w.Put(house, c + out_ * (CityPatterns.CapLane + w.Rules.laneHalf + CityPlans.StreetClear + CityPlans.PlotGap + depth * 0.5f), -out_, frontage, depth) != null) placed++;
            }
        return placed;
    }

    static int ByRank(CityWork w, List<CityStreet> order, BuildingType house, float frontage, float depth, int want)
    {
        var layout = w.theme.layout;
        bool ribbed = layout == CityLayout.SpineAndRibs || layout == CityLayout.Girths, oneSide = ribbed || FaceBound(w.theme);
        int placed = 0;
        for (int pass = 0; pass < 2; pass++)
            foreach (var s in order)
            {
                if (placed >= want) return placed;
                if (pass == 0 && s.rank == RoadRank.Lane && layout != CityLayout.StreetAndPlots) continue;
                int side = ribbed ? RibSide(w, s) : oneSide ? w.UphillSide(s) : 1;
                placed += w.FrontAlong(s, side, _ => house, frontage, depth, want - placed);
                if (!oneSide || pass == 1) placed += w.FrontAlong(s, -side, _ => house, frontage, depth, want - placed);
            }
        return placed;
    }

    static bool FaceBound(CityTheme theme) => theme.layout == CityLayout.ContourTerraces || theme.layout == CityLayout.CliffGalleries;

    static void Infill(CityWork w, BuildingType house, float frontage, float depth, int placed, int want)
    {
        var plan = w.plan;
        float narrow = Narrowed(w.theme, frontage), shallow = Shallowed(house, depth);
        string sides = FaceBound(w.theme) ? "" : " on both sides of every street and lane";
        var order = NearestFirst(plan, Served(w));
        int got = AlongEach(w, order, house, narrow, depth, want - placed);
        if (got > 0) plan.gave.Add(house.forms != null ? $"{got} more houses at their forms' widths{sides}" : $"{got} houses on narrower plots ({narrow:0.#} m fronts, from {frontage:0.#} m){sides}");
        placed += got;
        for (int round = 0; round < InfillRounds && placed < want; round++)
        {
            int before = plan.streets.Count;
            float laid = FaceBound(w.theme) ? 0f : BackLanes(w, order, depth);
            int mid = plan.streets.Count;
            float sideLaid = SideStreets(w);
            CityStreetEnds.JoinEnds(w);
            plan.rungs += CityKnits.Rungs(w, false, null, before);
            var fresh = NearestFirst(plan, plan.streets.GetRange(before, plan.streets.Count - before).FindAll(x => w.serves(x)));
            int n = AlongEach(w, fresh, house, narrow, shallow, want - placed);
            placed += n;
            if (n > 0) plan.gave.Add($"round {round + 1}: {n} houses in a second row on {laid:0} m of back lanes and on {sideLaid:0} m of new minor streets ({plan.streets.Count - mid} pieces with their joins)");
            order = NearestFirst(plan, Served(w));
            int again = AlongEach(w, order, house, narrow, shallow, want - placed);
            placed += again;
            if (again > 0) plan.gave.Add($"round {round + 1}: {again} more on shallower plots ({shallow:0.#} m deep, from {depth:0.#} m) where the new streets left room");
            if (n + again == 0) break;
        }
    }

    static int AlongEach(CityWork w, List<CityStreet> streets, BuildingType house, float front, float deep, int want)
    {
        int n = 0;
        foreach (var s in streets)
        {
            if (n >= want) break;
            if (s.kind == CityStreetKind.Bridge) continue;
            if (FaceBound(w.theme)) n += w.FrontAlong(s, w.UphillSide(s), _ => house, front, deep, want - n);
            else
                foreach (int side in new[] { 1, -1 }) n += w.FrontAlong(s, side, _ => house, front, deep, want - n);
        }
        return n;
    }

    static float BackLanes(CityWork w, List<CityStreet> order, float depth)
    {
        float laid = 0f;
        foreach (var s in order)
        {
            if (s.rank == RoadRank.Lane || s.kind == CityStreetKind.Bridge) continue;
            float back = w.Rules.HalfOf(s.rank) + CityPlans.StreetClear + CityPlans.PlotGap + depth + CityPlans.PlotGap + w.Rules.laneHalf + CityWork.StreetClearOf + BackClear;
            foreach (int side in new[] { -1, 1 })
                foreach (var made in w.Street(CityLines.Offset(s.way, side * back), w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, RoadRank.Lane))
                    laid += made.Length;
        }
        return laid;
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
        float size = CityPatterns.GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap;
        var whole = new List<Vector2>();
        var broken = new List<Vector2>();
        foreach (var c in GridCells(plan))
            if (w.Inside(c) && (w.reach == null || w.reach(c))) (w.Fits(new CityPlot { type = house, at = c, front = GridFace(plan, c), width = size, depth = size }) ? whole : broken).Add(c);
        int placed = 0, halves = 0, split = 0, spare = Mathf.Max(0, whole.Count - (want - whole.Count));
        for (int k = 0; k < whole.Count && placed < want; k++)
        {
            if (k < spare && Fronting(w, w.Put(house, whole[k], GridFace(plan, whole[k]), size, size)))
            {
                placed++;
                continue;
            }
            split++;
            placed += Halves(w, house, whole[k], size, want - placed);
        }
        foreach (var c in broken) halves += Halves(w, house, c, size, want - placed - halves);
        if (split > 0) plan.gave.Add($"{split} of the grid's {whole.Count} whole cells hold two houses back to back, each fronting its own dike ({size:0.#} by {HalfOf(size):0.#} m, from {size:0.#} m square): the courtyard is narrower");
        if (halves > 0) plan.gave.Add($"{halves} houses on half cells beside the major dikes and the works, where a whole cell does not fit");
    }

    static List<Vector2> GridCells(CityPlan plan)
    {
        var a = -plan.seaward;
        var b = CityLines.Perp(a);
        int lines = Mathf.CeilToInt(plan.radius / CityPatterns.GridEvery);
        var cells = new List<Vector2>();
        for (int i = -lines; i <= lines; i++)
            for (int j = -lines; j <= lines; j++) cells.Add(plan.market + a * ((i + 0.5f) * CityPatterns.GridEvery) + b * ((j + 0.5f) * CityPatterns.GridEvery));
        cells.Sort((x, y) => (x - plan.market).sqrMagnitude.CompareTo((y - plan.market).sqrMagnitude));
        return cells;
    }

    static Vector2 GridFace(CityPlan plan, Vector2 c)
    {
        var a = -plan.seaward;
        var b = CityLines.Perp(a);
        var off = c - plan.market;
        return Mathf.Abs(Vector2.Dot(off, a)) > Mathf.Abs(Vector2.Dot(off, b)) ? -a * Mathf.Sign(Vector2.Dot(off, a)) : -b * Mathf.Sign(Vector2.Dot(off, b));
    }

    static float HalfOf(float size) => (size - CityPlans.PlotGap) * 0.5f;

    static bool Fronting(CityWork w, CityPlot put)
    {
        if (put == null) return false;
        if (CityFronting.Fronts(w.plan, put)) return true;
        w.Unplace(put);
        return false;
    }

    static int Halves(CityWork w, BuildingType house, Vector2 c, float size, int most)
    {
        int got = 0;
        float half = HalfOf(size);
        var f = GridFace(w.plan, c);
        foreach (var g in new[] { f, CityLines.Perp(f) })
            foreach (int s in new[] { 1, -1 })
                if (got < Mathf.Min(most, 2) && Fronting(w, w.Put(house, c + g * (s * (half + CityPlans.PlotGap) * 0.5f), g * s, size, half))) got++;
        return got;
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
