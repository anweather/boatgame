using System.Collections.Generic;
using UnityEngine;

// How each theme lays its great city (C30): roads in three ranks laid in order (the major roads first, a simple shape held in the head and different in each theme, wide and gentle and joining the quay, the market and the great building; then the minor streets that serve the plots; then the lanes, alleys, stairs and footpaths), then the plots by zone (what needs the water on the water, what stinks or smokes downwind of where people live or by the theme's own twist, stores between the quay and the market, each trade where it needs to be (the miller on the summit, and a second mill on the highest free ground within the town's radius across its middle from the first, MillFromGreat or more from the great building, C129: a landmark for the town's far side), the great building on the best ground in sight of the sea, sacred ground set apart, the inn by the quay, the houses along the streets, the rich high, dry and upwind and the poor low, wet and downwind), then the furniture and the signs. Before the spare house plots are left open (C67), a house whose ground a street laid after it has banked into a cliff is taken out and the houses filled in again as before. Since C84, once the streets are named, they are made to meet as one surface (CityJoins) and the quay landings are chosen again on them; a major road demoted to a minor street takes its width. C123: for a theme with a street order, the main street from the landing to the market and on to the great building is laid at its order's width, the walker's way from the quay to the great building marked the main street before the wall and widened where no plot stands (MainMarked), its gaps filled with workshops and its homes traded for workshops (MainFilled, MainShops), and each street given its order's floor last (CityMainStreet.Floors). C125: each quarter laid to its plan rules' look last (CityQuarterLooks: its lanes' width before the street beds, its homes apart and its streets dressed once the households are sized), and the edges between its quarters last (C126, CityQuarterEdges).
public enum RoadRank
{
    Major,
    Minor,
    Lane,
}

public sealed class CityOrder
{
    public CityTheme theme;
    public string name;
    public Vector2 weatherFrom = Vector2.up;
    public int key, houses;
    public float radius, marketRadius;
}

public static class CityLayouts
{
    public const float MajorWalk = 260f, MarketWalk = 600f;
    public const int GreatLays = 3;
    public const float MarketFromQuayLeast = 30f;
    public const int FrontingTries = 6;
    public const float HulkMarket = 18f;

    public static float GradeOf(RoadRank rank) => Way.GradeOf(WayOf(rank));

    public static WayKind WayOf(RoadRank rank) => rank == RoadRank.Major ? WayKind.MainStreet : rank == RoadRank.Minor ? WayKind.Street : WayKind.Path;

    public static CityPlan Lay(IslandShape shape, IslandSites sites, IslandSite site, CityOrder order)
    {
        var lost = new List<Vector2>();
        int kept = -1;
        while (true)
        {
            var plan = Lay(shape, sites, site, order, lost, out var great);
            bool stands = great != null && plan.plots.Contains(great);
            if (!stands) plan.great = null;
            if (great == null || stands && (lost.Count == 0 || lost.Count == kept || CityFronting.FrontsRank(plan, great, RoadRank.Major))) return plan;
            if (stands && kept < 0) kept = lost.Count;
            if (lost.Count == GreatLays)
            {
                if (stands || kept < 0) return plan;
                lost.RemoveRange(kept, lost.Count - kept);
            }
            else lost.Add(great.at);
        }
    }

    static CityPlan Lay(IslandShape shape, IslandSites sites, IslandSite site, CityOrder order, List<Vector2> lost, out CityPlot greatLaid)
    {
        CityShore.Undo(shape);
        CityYard.Undo(shape);
        StreetBedLaying.Undo(shape);
        var w = Begun(shape, site, order);
        var plan = w.plan;
        HarbourFound(shape, plan, site);
        MarketFound(shape, plan, site);
        KeptClear(w, sites, site);
        ToTheMarket(w);
        if (!w.afloat) w.MarkCircle(plan.market, plan.marketRadius, CityWork.Kept);
        w.greatAt = w.afloat ? CityGreatGround.Flagship(w) : CityGreatGround.GreatGround(w, lost);
        greatLaid = plan.great;
        WaterfrontLaid(w);
        RoadsLaid(w);
        BuildingsLaid(w);
        PlacesLaid(w);
        ShoreAndWallLaid(w);
        RehousedByTheWall(w);
        OnTheGroundAsLaid(w);
        Dressed(w);
        plan.people = CityPlans.Households(plan, w.seed);
        if (lost.Count > 0) plan.gave.Add($"the city laid again {lost.Count} times, its {plan.theme.Of(BuildingRole.Great).name} on other ground: no street reached it before, or a street's bed cut its ground");
        return plan;
    }

    static CityWork Begun(IslandShape shape, IslandSite site, CityOrder order)
    {
        var theme = order.theme;
        int seed = shape.recipe.seed + 7919 * (int)(site.at.x * 0.1f) + 104729 * (int)(site.at.y * 0.1f);
        var plan = new CityPlan { theme = theme, centre = site.at, market = site.at, radius = order.radius > 0f ? order.radius : CityPlans.Radius, marketRadius = order.marketRadius > 0f ? order.marketRadius : CityPlans.MarketRadius, name = order.name, wind = order.weatherFrom.sqrMagnitude > 1e-6f ? order.weatherFrom.normalized : Vector2.up };
        plan.materials = CityMaterials.For(theme, shape.recipe.biome);
        plan.housesWanted = order.houses > 0 ? order.houses : CityPlans.HousesOf(seed);
        plan.poorWanted = Mathf.RoundToInt(plan.housesWanted * CityPlans.PoorShare);
        var w = new CityWork(shape, plan, seed) { wet = theme.layout == CityLayout.StiltRings, afloat = theme.afloat };
        plan.landShare = LandShare(shape, site.at, plan.radius);
        plan.spread = plan.landShare < CityPlans.HoldsAt;
        return w;
    }

    static void HarbourFound(IslandShape shape, CityPlan plan, IslandSite site)
    {
        Anchorage anchor = null;
        foreach (var a in ShipAccess.All(shape))
            if (a.quay && (anchor == null || (a.landing - site.at).sqrMagnitude < (anchor.landing - site.at).sqrMagnitude)) anchor = a;
        anchor ??= ShipAccess.Best(shape);
        plan.quay = anchor != null ? anchor.landing : site.at;
        plan.seaward = anchor != null && (anchor.at - anchor.landing).sqrMagnitude > 1f ? (anchor.at - anchor.landing).normalized : (plan.quay.sqrMagnitude > 1f ? plan.quay.normalized : Vector2.up);
        plan.quayEnd = plan.quay + plan.seaward * CityPlans.QuayLength * 0.5f;
        plan.anchorage = anchor != null ? anchor.at : plan.quayEnd;
        foreach (var f in shape.floats)
            if ((f.at - plan.quay).magnitude < ShipAccess.QuayWithin * 2f)
            {
                plan.floatingQuay = true;
                plan.quayEnd = f.to;
            }
    }

    static void MarketFound(IslandShape shape, CityPlan plan, IslandSite site)
    {
        if (plan.theme.afloat)
        {
            plan.marketRadius = HulkMarket;
            for (float t = CityGreatGround.MarketFromQuay * 0.6f; t <= CityGreatGround.MarketFromQuayMost; t += 4f)
            {
                plan.market = plan.centre = plan.quay + plan.seaward * t;
                if (shape.Height(plan.market) <= -CityPlans.FlagshipDepth) break;
            }
            return;
        }
        float fromQuay = CityGreatGround.MarketFromQuay * plan.radius / CityPlans.Radius;
        if ((site.at - plan.quay).magnitude < fromQuay) plan.market = plan.centre = FromTheQuay(shape, plan, site, fromQuay);
        else if ((plan.market - plan.quay).magnitude > CityGreatGround.MarketFromQuayMost) plan.market = CityGreatGround.Nearer(shape, plan.quay, plan.market);
    }

    static Vector2 FromTheQuay(IslandShape shape, CityPlan plan, IslandSite site, float fromQuay)
    {
        var inland = (site.at - plan.quay).sqrMagnitude > 1f ? (site.at - plan.quay).normalized : -plan.seaward;
        foreach (var dir in new[] { inland, -plan.seaward, -plan.quay.normalized })
        {
            var found = plan.quay;
            for (float t = 4f; t <= fromQuay * 1.5f; t += 4f)
            {
                var p = plan.quay + dir * t;
                float h = shape.Height(p);
                if (h < 0f && t > MarketFromQuayLeast) break;
                if (h >= CityPlans.PlotLowest + 0.5f) found = p;
                if (t >= fromQuay && (found - plan.quay).magnitude >= MarketFromQuayLeast) break;
            }
            if ((found - plan.quay).magnitude >= MarketFromQuayLeast) return found;
        }
        return site.at;
    }

    static void KeptClear(CityWork w, IslandSites sites, IslandSite site)
    {
        var (shape, plan, theme) = (w.shape, w.plan, w.theme);
        foreach (var s in sites.sites)
            if (s != site && (s.at - site.at).magnitude < plan.radius + CityPlans.Margin) w.MarkCircle(s.at, s.type.radius * 0.9f, CityWork.Kept);
        w.MarkCircle(plan.quay, 8f, CityWork.Kept);
        foreach (var way in shape.ways)
        {
            if (way.kind == WayKind.Bridge) continue;
            bool main = way.kind == WayKind.MainStreet && way.points.Count > 1 && (new Vector2(way.points[way.points.Count - 1].x, way.points[way.points.Count - 1].z) - site.at).magnitude < 20f;
            w.Add(new CityStreet { kind = main ? CityStreetKind.Main : CityStreetKind.Lane, rank = main ? RoadRank.Major : RoadRank.Lane, way = way, cut = !way.laid, island = true, name = main ? w.Name(1, "Street") : null, main = main && theme.Rules.Ordered });
        }
    }

    static void ToTheMarket(CityWork w)
    {
        var (plan, theme) = (w.plan, w.theme);
        var island = plan.streets.Find(s => s.rank == RoadRank.Major);
        if (island != null && !theme.afloat)
        {
            var end = CityStreetEnds.End(island, false);
            if ((end - plan.market).magnitude > plan.marketRadius + 4f) CityRoads.MainStreet(w, CityRoads.Major(w, end, plan.market - (plan.market - end).normalized * plan.marketRadius, null, theme.uncut));
        }
        else CityRoads.Major(w, plan.quay + (plan.market - plan.quay).normalized * 8f, plan.market - (plan.market - plan.quay).normalized * plan.marketRadius, w.Name(1, theme.afloat ? "Gangway" : "Street"), theme.uncut || theme.afloat);
    }

    static void WaterfrontLaid(CityWork w)
    {
        var plan = w.plan;
        w.MarkCircle(plan.market, plan.marketRadius, CityWork.Kept);
        var early = plan.streets.FindAll(s => s.rank == RoadRank.Major);
        w.reach = p => (p - plan.market).magnitude <= MarketWalk && early.Exists(s => s.way.Within(p, MajorWalk * 0.8f));
        CityTrades.Waterfront(w);
        w.reach = null;
    }

    static void RoadsLaid(CityWork w)
    {
        var (plan, theme, great) = (w.plan, w.theme, w.greatAt);
        switch (theme.layout)
        {
            case CityLayout.StreetAndPlots: CityPatterns.Chalk(w, great); break;
            case CityLayout.ContourTerraces: CityPatterns.Terraces(w, great, CityStreetKind.Street); break;
            case CityLayout.CliffGalleries: CityPatterns.Terraces(w, great, CityStreetKind.Gallery); break;
            case CityLayout.DikesAndPans: CityPatterns.Grid(w, great); break;
            case CityLayout.SpineAndRibs: CityPatterns.Ribs(w, great, false); break;
            case CityLayout.Girths: CityPatterns.Ribs(w, great, true); break;
            case CityLayout.StiltRings: CityPatterns.Stilts(w, great); break;
            case CityLayout.CapsAndBridges: CityPatterns.Caps(w, great); break;
            case CityLayout.Hulks: CityPatterns.Hulks(w); break;
        }
        if (!theme.afloat) CityRoads.RoadOut(w, great);
        CityRoads.QuayRoad(w);
        CityRoads.JoinMajors(w);
        plan.unforked = CityForks.Unfork(w, (from, to) => CityRoads.Spur(w, from, to));
        CityMajors.Apart(w);
        CityPlaces.Reserve(w);
        TownCore.Lay(w);
        CityStreetEnds.JoinEnds(w);
        plan.rungs = CityKnits.Rungs(w, false);
        plan.knits = CityKnits.Knit(w, false);
        w.reach = p => (p - plan.market).magnitude <= MarketWalk && plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Within(p, MajorWalk));
        if (TownCore.InPlay(plan)) CitySquares.Reserve(w);
        TownCore.Rows(w);
    }

    static void BuildingsLaid(CityWork w)
    {
        var plan = w.plan;
        CityTrades.Works(w);
        CityTrades.Ensure(w);
        CityMajors.Apart(w);
        plan.unforked += CityForks.Unfork(w, (from, to) => CityRoads.Spur(w, from, to));
        if (TownCore.InPlay(plan)) CityTrades.Ensure(w);
        CitySquares.Reserve(w);
        CityHousing.Houses(w);
        CityStandings.Rank(w);
        CityStandings.Shops(w);
        CityLandings.QuayLandings(w);
        CityWorkshops.Workshops(w);
        CityFronting.Fronting(w);
        plan.knits += CityKnits.Knit(w, true);
        CityMajors.Apart(w);
        HouseForms.Balance(w);
    }

    static void PlacesLaid(CityWork w)
    {
        var plan = w.plan;
        CityWords.NameAll(w);
        plan.places = CityPlaces.Lay(w);
        plan.joins = CityJoins.Mend(w);
        CityStreetEnds.DeadEndsHeld(w);
        CityPlaces.Lay(w, plan.places);
        CityPlaces.Hallow(plan);
        plan.squares = CitySquares.Lay(w);
        foreach (var street in plan.streets.ToArray()) CityRehoused.FormsAgain(w, plan.theme.Of(BuildingRole.House), street, "the places and the joins");
        CityRehoused.HousedAgain(w);
        CitySquareFronts.Front(w);
        if (CitySquareFronts.Trade(w) > 0) CityStandings.PoorAgain(w);
        plan.quayLandings.Clear();
        CityLandings.QuayLandings(w);
        CityWords.Quarters(w);
        CityWords.Sign(w);
        CityRehoused.Squared(w);
    }

    static void ShoreAndWallLaid(CityWork w)
    {
        var (shape, plan) = (w.shape, w.plan);
        plan.fieldCells = w.FreeLandCells(1f);
        CityYard.Squares(plan);
        plan.slip = CityYard.Lay(shape, plan);
        CityShore.Raise(shape, plan);
        CitySquareStreets.Raised(w);
        plan.doorQuays = CityYard.DoorQuays(shape, plan);
        CityRowFill.MainMarked(w);
        plan.wall = CityWalls.Lay(shape, plan, line => w.Lay(line, CityStreetKind.Lane, RoadRank.Lane, null));
        CityCornersInside.InsideTheWall(w);
        plan.offTheWall = CityRehoused.OffTheWall(w);
        plan.places.gates = CityPlaces.GateYards(w);
        CityWords.GateSigns(w);
        CityFurnishing.Furnish(w);
        CityRehoused.OffCliffsAtTheEnd(w);
        CityHooks.Unhook(w);
        plan.offTheStreets = CityRehoused.OffTheStreets(w);
    }

    static void RehousedByTheWall(CityWork w)
    {
        var plan = w.plan;
        if (CityFronting.Fronting(w, FrontingTries) > 0) CityWords.NameAll(w);
        plan.offTheStreets += CityRehoused.HousedElsewhere(w, p => !CityFronting.Fronts(plan, p), "no street", q => CityFronting.Fronts(plan, q));
        CityFronting.MovedToAStreet(w);
        CityRehoused.Squared(w);
        if (plan.Rules.FrontsAtTheLine) plan.offTheLine = CityRehoused.HousedElsewhere(w, p => CityPlotRules.OffTheLine(plan, p), "the building line", q => !CityPlotRules.OffTheLine(plan, q));
        if (CitySquareFronts.Trade(w) > 0) CityStandings.PoorAgain(w);
        if (plan.Rules.Squares)
        {
            CityJoins.Sweep(plan, plan.joins);
            CitySquares.Covered(plan);
        }
        CityRowFill.RowsFilled(w);
        CityRowFill.MainFilled(w);
        CityQuarterLooks.Pack(w);
        CityQuarterLooks.Lanes(w);
    }

    static void OnTheGroundAsLaid(CityWork w)
    {
        var (shape, plan) = (w.shape, w.plan);
        BedsLaid(w);
        if (SquareStairs.Lost(plan))
        {
            StreetBedLaying.Undo(shape, plan);
            CitySquareStreets.Raised(w);
            BedsLaid(w);
        }
        CityWalls.OnTheGroundAsLaid(shape, plan.wall);
        CityWallCliffTops.OnTheGroundAsLaid(shape, plan);
        CityRehoused.NoFrontWhollyOpen(w);
        StairBeds.Lay(shape, plan);
    }

    static void BedsLaid(CityWork w)
    {
        StreetBedLaying.Lay(w.shape, w.plan);
        CityOnTheBeds.OnTheBeds(w);
        CityOnTheBeds.StairsOnTheGroundAsLaid(w);
    }

    static void Dressed(CityWork w)
    {
        CityMainStreet.Floors(w.plan);
        CityRehoused.HouseholdsSized(w);
        CityQuarterLooks.Gardens(w);
        CityLandmarks.Lay(w);
        CityQuarterLooks.Dress(w);
        CityQuarterEdges.Lay(w);
    }

    static float LandShare(IslandShape shape, Vector2 at, float radius)
    {
        int land = 0, all = 0;
        for (float y = -radius; y <= radius; y += 10f)
            for (float x = -radius; x <= radius; x += 10f)
            {
                if (x * x + y * y > radius * radius) continue;
                all++;
                if (shape.Height(at + new Vector2(x, y)) > CityPlans.PlotLowest) land++;
            }
        return all == 0 ? 0f : land / (float)all;
    }
}
