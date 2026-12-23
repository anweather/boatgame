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
    public const float RowFillNarrower = 1f, RowFillNarrowest = 4.5f, FrontWithin = 10f, JoinWithin = 3f, JoinReach = 90f, DeadEndMost = 120f, MajorWalk = 260f, MarketWalk = 600f;
    public const int GreatLays = 3;
    public const float GreatElsewhere = 60f;
    public const float MarketFromQuay = 100f, MarketFromQuayLeast = 30f, MarketFromQuayMost = 250f, InnFromQuay = 160f, WaterTouch = 8f, SacredApart = 25f, QuietApart = 40f, HighShare = 0.2f;
    public const int GreatTries = 60, YardTries = 5, QuayRoadTries = 12, SpurTries = 3, JoinEvery = 2;
    public const float MajorJoinReach = 80f, SpurLead = 24f;
    public const float KnitReach = 160f, KnitApart = 6f, RungEvery = 40f, RungStep = 10f, RungApart = 35f, RungReach = 70f, RungDetour = 1.6f, RungSlack = 12f, NameLeast = 20f;
    public const int MostKnits = 24, KnitTries = 24, MostRungs = 160, RungMostHouses = 2, AroundCells = 40000;
    public const float AlongEvery = 8f, ShoreEvery = 3f, FillEvery = 30f, FillClear = 24f, SideStreetMost = 110f, BackClear = 2f;
    public const float StoreFromWay = 80f, NearSpot = 12f, SpotApart = 6f;
    public const int GridWorkCells = 24;
    static readonly float[] ShoreSteps = { -2f, 0f, 2f, 4f, 7f, 10f, 14f, 18f, 24f };
    static readonly float[] YardTurns = { 0f, 20f, -20f, 40f, -40f };
    public const int SpotTries = 900, NearTries = 80, InfillRounds = 3, SetDownRounds = 4, MostSideStreets = 60;
    public const float AtTheWater = 1f;
    public const float LandingApart = 70f, LandingWater = 12f, LandingFromQuayMost = 420f, WorkshopApart = 45f, WorkshopAmong = 40f, CrossOffGreat = 60f, FrontingMost = 20f, EndOnLeast = 30f, MoveMost = 120f, MoveStep = 6f;
    public const float PontoonOff = 2f;
    public static readonly float[] RowSlack = { 0f, 0.5f, 1f, 1.5f, 2f, 3f, 4f };
    static readonly float[] RowSearch = { 0f, 2f, -2f, 4f, -4f, 6f, -6f, 8f, -8f, 12f, -12f };
    public const int KeptOpenLeast = 4, FrontingTries = 6, LandingsMost = 8, HousesAWorkshop = 8, WorkshopRow = 2, YardHomes = 12;
    public const float YardRowReach = 60f, YardRowFar = 100f, YardRowAlong = 50f, YardLaneStep = 4f, YardNearest = 150f, YardLaneLowest = 2.5f;
    public const float HulkMarket = 18f, HulkRingClear = 12f, HullRow = 74f, MooringEvery = 20f, HulkOuter = 0.5f, LadderBeside = 0.4f, LadderOff = 0.1f, KerbPast = 8f;
    public const float PlotFront = 9f, PlotDeep = 26f, CrossEvery = 90f, GridEvery = 30f, RibEvery = 24f, RibCurve = 260f, GirthEvery = 20f;
    public const float RingEvery = 34f, SpokeDegrees = 28f, CapEvery = 52f, CapRing = 11f, CapLane = 6f, CapHigh = 12f, ContourRows = 22f, GreatHigh = 10f, SeaLook = 600f;
    public const int SeaBearings = 16, LeastSeaBearings = 2, MostCaps = 60, MostContours = 24, MostRibs = 40, MostGirths = 40, MostGridLines = 40;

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
            if (great == null || stands && (lost.Count == 0 || lost.Count == kept || FrontsRank(plan, great, RoadRank.Major))) return plan;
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
        StreetBeds.Undo(shape);
        var theme = order.theme;
        int seed = shape.recipe.seed + 7919 * (int)(site.at.x * 0.1f) + 104729 * (int)(site.at.y * 0.1f);
        var plan = new CityPlan { theme = theme, centre = site.at, market = site.at, radius = order.radius > 0f ? order.radius : CityPlans.Radius, marketRadius = order.marketRadius > 0f ? order.marketRadius : CityPlans.MarketRadius, name = order.name, wind = order.weatherFrom.sqrMagnitude > 1e-6f ? order.weatherFrom.normalized : Vector2.up };
        plan.materials = CityMaterials.For(theme, shape.recipe.biome);
        plan.housesWanted = order.houses > 0 ? order.houses : CityPlans.HousesOf(seed);
        plan.poorWanted = Mathf.RoundToInt(plan.housesWanted * CityPlans.PoorShare);
        var w = new CityWork(shape, plan, seed) { wet = theme.layout == CityLayout.StiltRings, afloat = theme.afloat };
        plan.landShare = w.LandShare(site.at, plan.radius);
        plan.spread = plan.landShare < CityPlans.HoldsAt;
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
        var inland = (site.at - plan.quay).sqrMagnitude > 1f ? (site.at - plan.quay).normalized : -plan.seaward;
        float fromQuay = MarketFromQuay * plan.radius / CityPlans.Radius;
        if (theme.afloat)
        {
            plan.marketRadius = HulkMarket;
            for (float t = MarketFromQuay * 0.6f; t <= MarketFromQuayMost; t += 4f)
            {
                var p = plan.quay + plan.seaward * t;
                plan.market = plan.centre = p;
                if (shape.Height(p) <= -CityPlans.FlagshipDepth) break;
            }
        }
        else if ((site.at - plan.quay).magnitude < fromQuay)
        {
            var at = site.at;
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
                if ((found - plan.quay).magnitude < MarketFromQuayLeast) continue;
                at = found;
                break;
            }
            plan.market = plan.centre = at;
        }
        else if ((plan.market - plan.quay).magnitude > MarketFromQuayMost) plan.market = Nearer(shape, plan.quay, plan.market);
        foreach (var s in sites.sites)
            if (s != site && (s.at - site.at).magnitude < plan.radius + CityPlans.Margin) w.MarkCircle(s.at, s.type.radius * 0.9f, CityWork.Kept);
        w.MarkCircle(plan.quay, 8f, CityWork.Kept);
        foreach (var way in shape.ways)
        {
            if (way.kind == WayKind.Bridge) continue;
            bool main = way.kind == WayKind.MainStreet && way.points.Count > 1 && (new Vector2(way.points[way.points.Count - 1].x, way.points[way.points.Count - 1].z) - site.at).magnitude < 20f;
            w.Add(new CityStreet { kind = main ? CityStreetKind.Main : CityStreetKind.Lane, rank = main ? RoadRank.Major : RoadRank.Lane, way = way, cut = !way.laid, island = true, name = main ? w.Name(1, "Street") : null, main = main && theme.Rules.Ordered });
        }
        var island = plan.streets.Find(s => s.rank == RoadRank.Major);
        if (island != null && !theme.afloat)
        {
            var end = End(island, false);
            if ((end - plan.market).magnitude > plan.marketRadius + 4f) MainStreet(w, Major(w, end, plan.market - (plan.market - end).normalized * plan.marketRadius, null, theme.uncut));
        }
        else Major(w, plan.quay + (plan.market - plan.quay).normalized * 8f, plan.market - (plan.market - plan.quay).normalized * plan.marketRadius, w.Name(1, theme.afloat ? "Gangway" : "Street"), theme.uncut || theme.afloat);
        if (!theme.afloat) w.MarkCircle(plan.market, plan.marketRadius, CityWork.Kept);
        var great = theme.afloat ? Flagship(w) : GreatGround(w, lost);
        greatLaid = plan.great;
        w.greatAt = great;
        w.MarkCircle(plan.market, plan.marketRadius, CityWork.Kept);
        var early = plan.streets.FindAll(s => s.rank == RoadRank.Major);
        w.reach = p => (p - plan.market).magnitude <= MarketWalk && early.Exists(s => s.way.Nearest(p, out _) <= MajorWalk * 0.8f);
        Waterfront(w);
        w.reach = null;
        switch (theme.layout)
        {
            case CityLayout.StreetAndPlots: Chalk(w, great); break;
            case CityLayout.ContourTerraces: Terraces(w, great, CityStreetKind.Street); break;
            case CityLayout.CliffGalleries: Terraces(w, great, CityStreetKind.Gallery); break;
            case CityLayout.DikesAndPans: Grid(w, great); break;
            case CityLayout.SpineAndRibs: Ribs(w, great, false); break;
            case CityLayout.Girths: Ribs(w, great, true); break;
            case CityLayout.StiltRings: Stilts(w, great); break;
            case CityLayout.CapsAndBridges: Caps(w, great); break;
            case CityLayout.Hulks: Hulks(w); break;
        }
        if (!theme.afloat) RoadOut(w, great);
        QuayRoad(w);
        JoinMajors(w);
        plan.unforked = CityPlaces.Unfork(w, (from, to) => Spur(w, from, to));
        CityMajors.Apart(w);
        CityPlaces.Reserve(w);
        TownCore.Lay(w);
        JoinEnds(w);
        plan.rungs = Rungs(w, false);
        plan.knits = Knit(w, false);
        w.reach = p => (p - plan.market).magnitude <= MarketWalk && plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Nearest(p, out _) <= MajorWalk);
        if (TownCore.InPlay(plan)) CitySquares.Reserve(w);
        TownCore.Rows(w);
        Works(w);
        Ensure(w);
        if (System.Environment.GetEnvironmentVariable("DBG") != null) foreach (var st in plan.streets) if (st.rank == RoadRank.Major) System.Console.WriteLine($"DBG ensured #{plan.streets.IndexOf(st)} {End(st, true) - plan.market} -> {End(st, false) - plan.market} {(w.joining.Contains(st) ? "joining" : "")}");
        CityMajors.Apart(w);
        plan.unforked += CityPlaces.Unfork(w, (from, to) => Spur(w, from, to));
        if (TownCore.InPlay(plan)) Ensure(w);
        CitySquares.Reserve(w);
        Houses(w);
        Rank(w);
        Shops(w);
        QuayLandings(w);
        Workshops(w);
        Fronting(w);
        plan.knits += Knit(w, true);
        CityMajors.Apart(w);
        HouseForms.Balance(w);
        NameAll(w);
        plan.places = CityPlaces.Lay(w);
        plan.joins = CityJoins.Mend(w);
        DeadEndsHeld(w);
        CityPlaces.Lay(w, plan.places);
        CityPlaces.Hallow(plan);
        plan.squares = CitySquares.Lay(w);
        foreach (var street in plan.streets.ToArray()) FormsAgain(w, plan.theme.Of(BuildingRole.House), street, "the places and the joins");
        HousedAgain(w);
        CitySquares.Front(w);
        if (CitySquares.Trade(w) > 0) PoorAgain(w);
        plan.quayLandings.Clear();
        QuayLandings(w);
        Quarters(w);
        Sign(w);
        Squared(w);
        plan.fieldCells = w.FreeLandCells(1f);
        CityYard.Squares(plan);
        plan.slip = CityYard.Lay(shape, plan);
        CityShore.Raise(shape, plan);
        CitySquares.Raised(w);
        plan.doorQuays = CityYard.DoorQuays(shape, plan);
        MainMarked(w);
        plan.wall = CityWalls.Lay(shape, plan, line => w.Lay(line, CityStreetKind.Lane, RoadRank.Lane, null));
        CityJoins.InsideTheWall(w);
        plan.offTheWall = OffTheWall(w);
        plan.places.gates = CityPlaces.GateYards(w);
        GateSigns(w);
        Furnish(w);
        OffCliffsAtTheEnd(w);
        CityJoins.Unhook(w);
        plan.offTheStreets = OffTheStreets(w);
        if (Fronting(w, FrontingTries) > 0) NameAll(w);
        plan.offTheStreets += HousedElsewhere(w, p => !Fronts(plan, p), "no street", q => Fronts(plan, q));
        MovedToAStreet(w);
        Squared(w);
        if (plan.Rules.FrontsAtTheLine) plan.offTheLine = HousedElsewhere(w, p => OffTheLine(plan, p), "the building line", q => !OffTheLine(plan, q));
        if (CitySquares.Trade(w) > 0) PoorAgain(w);
        if (plan.Rules.Squares)
        {
            CityJoins.Sweep(plan, plan.joins);
            CitySquares.Covered(plan);
        }
        RowsFilled(w);
        MainFilled(w);
        CityQuarterLooks.Pack(w);
        CityQuarterLooks.Lanes(w);
        StreetBeds.Lay(shape, plan);
        OnTheBeds(w);
        StairsOnTheGroundAsLaid(w);
        if (SquareStairs.Lost(plan))
        {
            StreetBeds.Undo(shape, plan);
            CitySquares.Raised(w);
            StreetBeds.Lay(shape, plan);
            OnTheBeds(w);
            StairsOnTheGroundAsLaid(w);
        }
        CityWalls.OnTheGroundAsLaid(shape, plan.wall);
        CityWalls.CliffTopsOnTheGroundAsLaid(shape, plan);
        NoFrontWhollyOpen(w);
        StairBeds.Lay(shape, plan);
        if (System.Environment.GetEnvironmentVariable("DBG") != null) foreach (var st in plan.streets) if (st.rank == RoadRank.Major) System.Console.WriteLine($"DBG final {st.name} {End(st, true) - plan.market} -> {End(st, false) - plan.market}");
        CityMainStreet.Floors(plan);
        HouseholdsSized(w);
        CityQuarterLooks.Gardens(w);
        CityLandmarks.Lay(w);
        CityQuarterLooks.Dress(w);
        CityQuarterEdges.Lay(w);
        plan.people = CityPlans.Households(plan, seed);
        if (lost.Count > 0) plan.gave.Add($"the city laid again {lost.Count} times, its {plan.theme.Of(BuildingRole.Great).name} on other ground: no street reached it before, or a street's bed cut its ground");
        return plan;
    }

    static int RowsFilled(CityWork w)
    {
        var plan = w.plan;
        if (!TownCore.InPlay(plan) || w.afloat) return 0;
        return Filled(w, CityRows.TerraceLanes(plan), true, TerraceFronted, "along the market's terrace's lanes");
    }

    static int MainFilled(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Ordered || w.afloat || plan.Rules.mainStreet.fronts != StreetFronts.Shops) return 0;
        int laid = Filled(w, plan.streets.FindAll(s => s.main && s.way.points.Count >= 2), false, MainFronted, "along the main street", true);
        return laid + MainShops(w);
    }

    static float MainFronted(CityPlan plan)
    {
        float fronted = 0f;
        foreach (var s in plan.streets)
            if (s.main && s.way.points.Count >= 2) fronted += CityRows.Fronted(plan, s, float.PositiveInfinity).fronted;
        return fronted;
    }

    static void MainMarked(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Ordered) return;
        int marked = CityMainStreet.Mark(plan);
        int widened = 0;
        foreach (var s in plan.streets)
            if (s.main && s.way.halfWidth < plan.Rules.MainHalf && !s.island && Widens(w, s)) widened++;
        plan.gave.Add($"the main street from the quay through the market to the great building: {marked} pieces of it marked late, {widened} of them widened to {plan.Rules.MainHalf * 2f:0} m");
    }

    static bool Widens(CityWork w, CityStreet s)
    {
        var plan = w.plan;
        float half = plan.Rules.MainHalf;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            var n = new Vector2(-(b - a).y, (b - a).x) / len;
            for (float t = 0f; t <= len; t += 1f)
                foreach (int side in new[] { 1, -1 })
                    for (float o = s.way.halfWidth; o <= half + CityPlans.StreetClear + 1e-3f; o += 0.5f)
                    {
                        var q = a + (b - a) * (t / len) + n * side * o;
                        if (plan.plots.Exists(p => (p.at - q).magnitude < p.width + p.depth && CityRows.Within(p, q)) || plan.open.Exists(p => (p.at - q).magnitude < p.width + p.depth && CityRows.Within(p, q))) return false;
                    }
        }
        s.way.halfWidth = half;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half + CityPlans.StreetClear, CityWork.Road, CityWork.Free);
        return true;
    }

    static int MainShops(CityWork w)
    {
        var plan = w.plan;
        bool OnMain(CityPlot p) => p.street != null && p.street.main;
        var homes = plan.plots.FindAll(p => CityPlans.Home(p) && OnMain(p));
        var squares = CitySquares.Fronting(plan);
        var trades = plan.plots.FindAll(p => p.type.workshop && !OnMain(p) && !squares.Contains(p) && !RowMate(plan, p));
        int swapped = 0;
        foreach (var home in homes)
        {
            int pick = -1;
            for (int k = 0; k < trades.Count; k++)
                if (trades[k].type.width <= home.width + 0.01f && trades[k].type.depth <= home.depth + 0.01f && home.type.width <= trades[k].width + 0.01f && home.type.depth <= trades[k].depth + 0.01f && (pick < 0 || (trades[k].at - home.at).sqrMagnitude < (trades[pick].at - home.at).sqrMagnitude)) pick = k;
            if (pick < 0) continue;
            var trade = trades[pick];
            trades.RemoveAt(pick);
            CitySquares.Swap(w, home, trade);
            swapped++;
        }
        if (swapped > 0) plan.gave.Add($"{swapped} workshops traded plots with houses so they front the main street");
        return swapped;
    }

    static int Filled(CityWork w, List<CityStreet> streets, bool core, System.Func<CityPlan, float> frontedOf, string where, bool shops = false)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        var reach = w.reach;
        w.reach = null;
        bool Clear(CityPlot q) => !OnACliff(w.shape, q) && !Across(plan, q) && OnTheLine(plan, q) && !(plan.wall != null && CityWalls.Crowds(plan.wall, q)) && !plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) && !plan.signs.Exists(t => Within(q, t.at)) && !plan.areas.Exists(a => OnTheArea(a, q) || CitySquares.IsSquare(a) && CityPlaces.RectOff(q.at, q.front, q.width, q.depth, a.at) <= a.radius + CitySquares.FrontReach);
        var laid = new List<CityPlot>();
        foreach (var s in streets)
            foreach (float pitch in RowFillPitches(house))
            {
                int before = plan.plots.Count;
                TownCore.Rows(w, s, house, pitch, Clear, core);
                for (int k = before; k < plan.plots.Count; k++)
                {
                    LikeItsNeighbours(plan, plan.plots[k]);
                    laid.Add(plan.plots[k]);
                }
            }
        foreach (var s in streets)
        {
            int before = plan.plots.Count;
            TownCore.Gaps(w, s, house, RowFillNarrowest, Clear, core, q => streets.Contains(q.street));
            for (int k = before; k < plan.plots.Count; k++)
            {
                LikeItsNeighbours(plan, plan.plots[k]);
                laid.Add(plan.plots[k]);
            }
        }
        w.reach = reach;
        if (laid.Count == 0) return 0;
        int opened = shops ? 0 : CityOpen.KeptOpen(w, house, laid.Count);
        var poor = plan.theme.Of(BuildingRole.PoorHouse);
        if (!shops && opened < laid.Count && poor != null)
        {
            opened += CityOpen.KeptOpen(w, poor, laid.Count - opened);
            PoorAgain(w);
        }
        var workshop = System.Array.Find(plan.theme.buildings, b => b.workshop);
        int room = workshop == null ? 0 : shops ? laid.Count : Mathf.Max(0, WorkshopsWanted(plan) - plan.plots.FindAll(q => q.type.workshop).Count);
        var spare = laid.GetRange(opened, laid.Count - opened);
        int taken = 0;
        while (spare.Count > room)
        {
            CityPlot least = null;
            float most = float.MinValue;
            foreach (var p in spare)
            {
                w.Unplace(p);
                float left = frontedOf(plan);
                w.PutBack(p);
                if (left > most) { most = left; least = p; }
            }
            spare.Remove(least);
            w.Unplace(least);
            taken++;
        }
        foreach (var p in spare)
        {
            p.type = workshop;
            p.zone = workshop.zone;
            p.standing = Standing.Middle;
        }
        int made = spare.Count;
        plan.gave.Add($"{opened + made} row buildings laid in the gaps {where}: {opened} houses, as many homes on the outskirts left open plots for them, and {made} {(shops ? "shops and workshops, the street's own" : "workshops")} ({taken} more fitted, taken up again)");
        return opened + made;
    }

    static float TerraceFronted(CityPlan plan)
    {
        float fronted = 0f;
        foreach (var s in CityRows.TerraceLanes(plan)) fronted += CityRows.Fronted(plan, s).fronted;
        return fronted;
    }

    static IEnumerable<float> RowFillPitches(BuildingType house)
    {
        for (float pitch = house.width; pitch >= RowFillNarrowest - 1e-3f; pitch -= RowFillNarrower) yield return pitch;
    }

    static bool OnTheArea(CityArea a, CityPlot q)
    {
        foreach (var c in q.Points(CityPlans.Cell))
        {
            var d = c - a.at;
            if (a.radius > 0f ? d.magnitude <= a.radius : Mathf.Abs(Vector2.Dot(d, new Vector2(a.front.y, -a.front.x))) <= a.width * 0.5f && Mathf.Abs(Vector2.Dot(d, a.front)) <= a.depth * 0.5f) return true;
        }
        return false;
    }

    static void LikeItsNeighbours(CityPlan plan, CityPlot p)
    {
        CityPlot like = null;
        foreach (var q in plan.plots)
            if (q != p && q.type == p.type && (like == null || (q.at - p.at).sqrMagnitude < (like.at - p.at).sqrMagnitude)) like = q;
        if (like == null) return;
        p.zone = like.zone;
        p.standing = like.standing;
        p.quarter = like.quarter;
    }

    static void HouseholdsSized(CityWork w)
    {
        var plan = w.plan;
        if (!TownCore.InPlay(plan) || plan.open.Count > 0 || plan.Houses + plan.Count(BuildingRole.Shop) < plan.housesWanted) return;
        int opened = CityOpen.KeptOpen(w, plan.theme.Of(BuildingRole.House), KeptOpenLeast);
        plan.housesWanted -= opened;
        if (opened > 0) plan.gave.Add($"{opened} homes on the outskirts left open plots, the households sized to the homes left");
    }

    static int OffCliffs(CityWork w, List<CityStreet> took = null)
    {
        if (w.plan.theme.afloat) return 0;
        int off = 0;
        foreach (var p in w.plan.plots.ToArray())
            if ((p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) && OnACliff(w.shape, p))
            {
                w.Unplace(p);
                off++;
                if (took != null && p.form >= 0 && p.street != null && !took.Contains(p.street)) took.Add(p.street);
            }
        return off;
    }

    static int OffCliffsAtTheEnd(CityWork w)
    {
        var took = new List<CityStreet>();
        int off = OffCliffs(w, took);
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        int keep = Mathf.Max(plan.housesWanted, plan.Houses);
        foreach (var street in took) FormsAgain(w, house, street);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= keep) break;
            if (q.type != house || q.fallback || OnACliff(w.shape, q) || plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) || !FormsKept(plan, q) || !OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add($"an open plot built on again for a house a cliff took");
        }
        return off;
    }

    static int OffTheWall(CityWork w)
    {
        var plan = w.plan;
        if (plan.wall == null || !plan.wall.Stands) return 0;
        plan.suburbs = CityWalls.Suburbs(plan.wall, plan);
        foreach (var q in plan.open.ToArray())
            if (CityWalls.Crowds(plan.wall, q))
            {
                plan.open.Remove(q);
                plan.gave.Add("an open plot taken off the wall's line");
            }
        foreach (var a in plan.areas.ToArray())
            if (a.kind == CityOpen.Green && !plan.wall.outsideAreas.Contains(a) && !plan.wall.Inside(a.at))
            {
                plan.areas.Remove(a);
                plan.gave.Add("a play green left outside the wall taken off");
            }
        int housed = HousedElsewhere(w, p => CityWalls.Crowds(plan.wall, p), "the wall's line", q => plan.wall.Inside(q.at));
        Moved(w, p => CityWalls.Crowds(plan.wall, p), "inside, off the wall's line", true);
        return housed;
    }

    public static float FrontOff(CityPlan plan, CityPlot p)
    {
        var face = Face(p);
        float best = float.MaxValue;
        foreach (var s in plan.streets)
            if (s.kind != CityStreetKind.Bridge && s.way.Near(face)) best = Mathf.Min(best, s.way.Nearest(face, out _) - s.way.halfWidth);
        foreach (var (at, r) in CitySquares.Discs(plan)) best = Mathf.Min(best, (face - at).magnitude - r);
        return best;
    }

    public static Vector2 Face(CityPlot p) => p.Building + p.front * (p.BuildingDepth * 0.5f);

    static bool OnTheLine(CityPlan plan, CityPlot q) => !plan.Rules.FrontsAtTheLine || FrontOff(plan, q) <= plan.Rules.buildingLine;

    public static bool OffTheLine(CityPlan plan, CityPlot p) => CityPlans.Home(p) && FrontOff(plan, p) > plan.Rules.buildingLine;

    static int OffTheStreets(CityWork w) => HousedElsewhere(w, p => Across(w.plan, p), "a street", q => !Across(w.plan, q));

    public static bool Across(CityPlan plan, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell))
            foreach (var s in plan.streets)
                if (s.kind != CityStreetKind.Bridge && s.way.Near(q) && s.way.Nearest(q, out _) <= s.way.halfWidth - CityPlans.Cell) return true;
        return false;
    }

    static int HousedElsewhere(CityWork w, System.Func<CityPlot, bool> off, string what, System.Func<CityPlot, bool> fits)
    {
        var plan = w.plan;
        var took = new List<CityStreet>();
        int taken = 0;
        foreach (var p in plan.plots.ToArray())
            if ((p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) && off(p))
            {
                w.Unplace(p);
                taken++;
                plan.gave.Add($"a {p.type.name} taken off {what}");
                if (p.form >= 0 && p.street != null && !took.Contains(p.street)) took.Add(p.street);
            }
        if (taken == 0) return 0;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var street in took) FormsAgain(w, house, street, what);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= plan.housesWanted) break;
            if (q.type != house || q.fallback || OnACliff(w.shape, q) || !fits(q) || plan.wall != null && CityWalls.Crowds(plan.wall, q) || plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) || !FormsKept(plan, q) || !OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add($"an open plot built on again for a house {what} took");
        }
        PoorAgain(w);
        return taken;
    }

    static void Squared(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Squares) return;
        plan.squaresCut += CitySquares.Cut(w);
        for (int pass = 0; pass < CitySquares.MostPasses; pass++)
        {
            int laid = CitySquares.Lay(w) + CitySquares.Crossed(w);
            if (laid == 0) break;
            plan.squares += laid;
            plan.squaresCut += CitySquares.Cut(w);
            HousedAgain(w);
        }
        CitySquares.Covered(plan);
    }

    static void HousedAgain(CityWork w)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var q in plan.open.ToArray())
        {
            if (plan.Houses >= plan.housesWanted) break;
            if (q.type != house || q.fallback || OnACliff(w.shape, q) || !FormsKept(plan, q) || !OnTheLine(plan, q) || plan.wall != null && CityWalls.Crowds(plan.wall, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add("an open plot built on again for a house a place took");
        }
        PoorAgain(w);
    }

    static void PoorAgain(CityWork w)
    {
        var plan = w.plan;
        var poorType = plan.theme.Of(BuildingRole.PoorHouse);
        int wanting = plan.poorWanted - plan.Count(BuildingRole.PoorHouse);
        if (poorType == null || wanting <= 0) return;
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House && p.standing != Standing.High);
        homes.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
        for (int k = 0; k < Mathf.Min(wanting, homes.Count); k++)
        {
            homes[k].type = poorType;
            homes[k].standing = Standing.Low;
        }
    }

    static void StairsOnTheGroundAsLaid(CityWork w)
    {
        var plan = w.plan;
        foreach (var t in plan.stairs)
        {
            var end = t.street.way.points[t.street.way.points.Count - 1];
            if (t.square != null) t.foot = new Vector3(t.foot.x, end.y, t.foot.z);
            else t.top = new Vector3(t.top.x, end.y, t.top.z);
        }
        foreach (var t in TerraceStairFit.Unfit(plan, w.shape.Height))
        {
            plan.stairs.Remove(t);
            var c = t.square != null ? null : TerraceAlong.Search(plan, t, w.shape.Height, out _);
            if (c != null && CarriedAlong(w, t, c)) plan.stairs.Add(c.stair);
            else plan.cutBack.Add(t);
        }
        foreach (var t in plan.cutBack)
            if (t.square == null) LandingToTheQuay(w, t);
    }

    static bool CarriedAlong(CityWork w, CityStair t, TerraceAlong.Carried c)
    {
        var plan = w.plan;
        var s = t.street;
        var bed = w.shape.beds.Carry(s, c.line);
        if (!TerraceStairFit.Fits(plan, c.stair, w.shape.Height))
        {
            w.shape.beds.Uncarry(bed);
            return false;
        }
        var end = new Vector2(t.top.x, t.top.z);
        var top = new Vector2(c.stair.top.x, c.stair.top.z);
        s.way.points.AddRange(c.line);
        s.way.Seal();
        c.stair.carriedFrom = t.top;
        foreach (var g in plan.signs)
            if (g.words == s.name && (g.at - end).magnitude < 0.01f) g.at = top;
        for (int k = 0; k < plan.quayLandings.Count; k++)
            if ((plan.quayLandings[k] - end).magnitude < StreetBeds.LandingOn) plan.quayLandings[k] = top;
        return true;
    }

    static void LandingToTheQuay(CityWork w, CityStair t)
    {
        var plan = w.plan;
        var end = new Vector2(t.top.x, t.top.z);
        for (int k = plan.quayLandings.Count - 1; k >= 0; k--)
        {
            if ((plan.quayLandings[k] - end).magnitude >= StreetBeds.LandingOn) continue;
            var own = k < plan.landingBollards.Count ? plan.landingBollards[k] : new List<CityThing>();
            if (!NearestOnTheQuay(w, end, k, out var to))
            {
                foreach (var b in own) plan.furniture.Remove(b);
                plan.quayLandings.RemoveAt(k);
                if (k < plan.landingBollards.Count) plan.landingBollards.RemoveAt(k);
                plan.landingsOff.Add((end, to));
                continue;
            }
            plan.quayLandings[k] = to;
            var laid = LandingBollards(w, to);
            plan.furniture.RemoveRange(plan.furniture.Count - laid.Count, laid.Count);
            var kept = new List<CityThing>();
            for (int i = 0; i < Mathf.Max(own.Count, laid.Count); i++)
            {
                if (i >= laid.Count) plan.furniture.Remove(own[i]);
                else if (i >= own.Count)
                {
                    plan.furniture.Add(laid[i]);
                    kept.Add(laid[i]);
                }
                else
                {
                    w.shape.beds.Moved(own[i]);
                    own[i].at = laid[i].at;
                    own[i].facing = laid[i].facing;
                    kept.Add(own[i]);
                }
            }
            if (k < plan.landingBollards.Count) plan.landingBollards[k] = kept;
            plan.toTheQuay.Add((end, to));
        }
    }

    public static bool NearestOnTheQuay(CityWork w, Vector2 p, int landing, out Vector2 nearest)
    {
        var plan = w.plan;
        nearest = default;
        bool any = false;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var pt in s.way.points)
            {
                var q = new Vector2(pt.x, pt.z);
                if (any && (q - p).sqrMagnitude >= (nearest - p).sqrMagnitude) continue;
                if ((q - plan.quay).magnitude > LandingFromQuayMost || w.H(q) < 0f || w.shape.Height(q) > CityPlans.Freeboard + AtTheWater || !ByWater(w, q)) continue;
                nearest = q;
                any = true;
            }
        }
        if (!any || (nearest - plan.quay).magnitude < LandingApart) return false;
        for (int k = 0; k < plan.quayLandings.Count; k++)
            if (k != landing && (plan.quayLandings[k] - nearest).magnitude < LandingApart) return false;
        return true;
    }

    static void OnTheBeds(CityWork w)
    {
        var plan = w.plan;
        var shape = w.shape;
        if (plan.theme.afloat || shape.beds.Count == 0) return;
        float line = CityShore.Line(shape, plan);
        var setDown = new HashSet<CityPlot>();
        var doors = new HashSet<CityPlot>();
        for (int round = 0; round < SetDownRounds; round++)
        {
            var off = plan.plots.FindAll(p => !p.type.floating && (OnACliff(shape, p) || !doors.Contains(p) && OverItsDoor(shape, plan, p)));
            if (off.Count == 0) break;
            int laid = 0;
            foreach (var p in off)
            {
                float y;
                if (OverItsDoor(shape, plan, p))
                {
                    if (!DoorHeight(shape, plan, p, out y)) continue;
                    doors.Add(p);
                }
                else if (!StreetHeight(shape, p, out y)) continue;
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, y);
                setDown.Add(p);
                laid++;
            }
            if (laid == 0) break;
        }
        plan.doorsSetDown = doors.Count;
        foreach (var p in setDown)
        {
            if (!plan.plots.Contains(p)) continue;
            float floor = line;
            foreach (var q in p.Points(CityPlans.Cell, true)) floor = Mathf.Max(floor, shape.Height(q));
            p.floor = floor;
        }
        plan.setDown = setDown.Count;
        var was = new List<CityPlot>(plan.plots);
        plan.offTheBeds = OffCliffsAtTheEnd(w);
        foreach (var p in plan.plots.ToArray())
            if (!p.type.floating && OnACliff(shape, p))
            {
                w.Unplace(p);
                plan.offTheBeds++;
                plan.gave.Add($"a {p.type.name} taken off a street bed's cut face");
            }
        FrontsBuiltAgain(w, was);
        foreach (var p in plan.plots)
            if (!was.Contains(p) && !p.type.floating && OverItsDoor(shape, plan, p) && DoorHeight(shape, plan, p, out float door))
            {
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, door);
                plan.doorsSetDown++;
            }
        foreach (var p in plan.plots)
            if (!p.type.floating) p.floor = Mathf.Max(p.floor, line);
        plan.doorsRaised = 0;
        if (plan.Rules.doorStep <= 0f) return;
        foreach (var p in plan.plots)
        {
            if (!CityPlans.Home(p)) continue;
            float floor = line;
            foreach (var q in p.Points(CityPlans.Cell, true)) floor = Mathf.Max(floor, shape.Height(q));
            p.floor = floor;
            if (DoorHeight(shape, plan, p, out float y) && y - p.floor > plan.Rules.doorStep)
            {
                p.floor = y;
                plan.doorsRaised++;
            }
        }
    }

    static bool OverItsDoor(IslandShape shape, CityPlan plan, CityPlot p)
    {
        if (plan.Rules.doorStep <= 0f || !CityPlans.Home(p) || !DoorHeight(shape, plan, p, out float y)) return false;
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = shape.Height(q);
            lowest = Mathf.Min(lowest, h);
            highest = Mathf.Max(highest, h);
        }
        return highest - y > plan.Rules.doorStep && lowest - y <= StreetBeds.Deepest;
    }

    public static bool DoorHeight(IslandShape shape, CityPlan plan, CityPlot p, out float y)
    {
        y = 0f;
        var face = Face(p);
        float best = float.MaxValue;
        foreach (var b in shape.beds.All)
            for (int k = 0; k < b.Segments; k++)
            {
                b.Nearest(k, face, out float off, out float at);
                if (off < best) { best = off; y = at; }
            }
        foreach (var a in plan.areas)
            if (CitySquares.IsSquare(a) && !float.IsNegativeInfinity(a.top) && (face - a.at).magnitude - a.radius < best)
            {
                best = (face - a.at).magnitude - a.radius;
                y = a.top;
            }
        return best <= plan.Rules.buildingLine + StreetBeds.Shoulder;
    }

    static void NoFrontWhollyOpen(CityWork w)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || q.fallback || !plan.open.Contains(q) || plan.plots.Exists(p => p.street == q.street && p.side == q.side)) continue;
            bool outside = plan.wall != null && plan.wall.Stands && !plan.wall.Inside(q.at);
            if (!outside && OnTheLine(plan, q) && q.type == house && !OnACliff(w.shape, q) && !plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) && FormsKept(plan, q))
            {
                plan.open.Remove(q);
                plan.plots.Add(q);
                q.use = null;
                plan.gave.Add("an open plot built on again, the last of its street's front");
                continue;
            }
            foreach (var r in plan.open.ToArray())
                if (r.street == q.street && r.side == q.side && !r.fallback)
                {
                    plan.open.Remove(r);
                    plan.wall?.outside.Remove(r);
                    plan.gave.Add("an open plot taken off, the whole of its street's front open outside the wall");
                }
        }
    }

    static void FrontsBuiltAgain(CityWork w, List<CityPlot> was)
    {
        var plan = w.plan;
        var house = plan.theme.Of(BuildingRole.House);
        var lost = new HashSet<(CityStreet, int)>();
        foreach (var p in was)
            if (p.street != null && !plan.plots.Contains(p)) lost.Add((p.street, p.side));
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || !lost.Contains((q.street, q.side)) || plan.plots.Exists(p => p.street == q.street && p.side == q.side)) continue;
            if (q.type != house || q.fallback || OnACliff(w.shape, q) || plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) || !FormsKept(plan, q) || !OnTheLine(plan, q)) continue;
            plan.open.Remove(q);
            plan.plots.Add(q);
            q.use = null;
            plan.gave.Add("an open plot built on again, as a street bed's cut face took the rest of its street's front");
        }
        foreach (var q in plan.open.ToArray())
        {
            if (q.street == null || !lost.Contains((q.street, q.side)) || plan.plots.Exists(p => p.street == q.street && p.side == q.side) || !OnACliff(w.shape, q)) continue;
            plan.open.Remove(q);
            plan.gave.Add("an open plot taken off a street bed's cut face, with the houses of its street's front");
        }
    }

    static bool StreetHeight(IslandShape shape, CityPlot p, out float y)
    {
        y = 0f;
        var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
        float best = float.MaxValue;
        foreach (var b in shape.beds.All)
        {
            if (p.street != null && b.street != p.street) continue;
            for (int k = 0; k < b.Segments; k++)
            {
                b.Nearest(k, door, out float off, out float at);
                if (off < best) { best = off; y = at; }
            }
        }
        if (best > FrontWithin) return false;
        float lowest = float.MaxValue;
        foreach (var q in p.Points(CityPlans.Cell, true)) lowest = Mathf.Min(lowest, shape.Height(q));
        return y < lowest && lowest - y <= StreetBeds.Deepest;
    }

    static void FormsAgain(CityWork w, BuildingType house, CityStreet street, string took = "a cliff")
    {
        var plan = w.plan;
        if (house?.forms == null) return;
        for (int over = OverAThird(plan, house, street); over >= 0; over = OverAThird(plan, house, street))
        {
            var row = plan.plots.FindAll(p => p.street == street && p.form == over && (p.type == house || p.type.role == BuildingRole.PoorHouse) && !p.byYard);
            row.Sort((a, b) => (b.at - plan.market).sqrMagnitude.CompareTo((a.at - plan.market).sqrMagnitude));
            if (row.Count == 0) return;
            if (row.Exists(p => Widen(w, house, p))) plan.gave.Add($"a house laid wider for another form, as {took} left its street with over a third of one form");
            else
            {
                var given = row.Find(p => plan.plots.Exists(q => q != p && q.street == p.street && q.side == p.side)) ?? row[0];
                CityOpen.Open(w, given);
                plan.gave.Add($"a house given to the open plots, as {took} left its street with over a third of one form");
            }
        }
    }

    static int OverAThird(CityPlan plan, BuildingType house, CityStreet street)
    {
        var row = plan.plots.FindAll(p => p.street == street && p.form >= 0);
        for (int f = 0; f < house.forms.Length; f++)
            if (row.FindAll(p => p.form == f).Count > HouseForms.MostOfOne(row.Count)) return f;
        return -1;
    }

    static bool Widen(CityWork w, BuildingType house, CityPlot p)
    {
        var plan = w.plan;
        var row = plan.plots.FindAll(x => x.street == p.street && x.form >= 0);
        var (at, width, form, mirrored, floor) = (p.at, p.width, p.form, p.mirrored, p.floor);
        int index = plan.plots.IndexOf(p);
        w.Unplace(p);
        for (int g = 0; g < house.forms.Length; g++)
        {
            var f = house.forms[g];
            if (g == form || f.width <= width + 1e-4f || f.depth > p.depth + 1e-4f || row.FindAll(x => x.form == g).Count + 1 > HouseForms.MostOfOne(row.Count)) continue;
            foreach (float toward in new[] { 1f, -1f })
                foreach (bool hand in new[] { mirrored, !mirrored })
                {
                    p.at = at + p.Side * (toward * (f.width - width) * 0.5f);
                    p.width = f.width;
                    p.form = g;
                    p.mirrored = hand;
                    if (!StandsWider(w, p)) continue;
                    plan.plots.Insert(index, p);
                    w.MarkPlot(p);
                    return true;
                }
        }
        (p.at, p.width, p.form, p.mirrored, p.floor) = (at, width, form, mirrored, floor);
        plan.plots.Insert(index, p);
        w.MarkPlot(p);
        return false;
    }

    static bool StandsWider(CityWork w, CityPlot p)
    {
        var plan = w.plan;
        if (!w.Fits(p) || OnACliff(w.shape, p) || CityYard.OverWater(w.shape, plan, p)) return false;
        if (plan.plots.Exists(x => x.type.forms == p.type.forms && x.form == p.form && x.mirrored == p.mirrored && HouseForms.SideBySide(p, x))) return false;
        var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
        if (plan.furniture.Exists(t => Within(p, t.at) || CityClear.InADoorway(t.at, door, p.front))) return false;
        foreach (var q in p.Points(CityPlans.Cell, true))
            if (CityClear.AtTheWall(plan, q)) return false;
        return true;
    }

    static bool FormsKept(CityPlan plan, CityPlot q)
    {
        if (q.form < 0 || q.type.forms == null) return true;
        var street = plan.plots.FindAll(x => x.street == q.street && x.type == q.type && x.form >= 0);
        if (street.FindAll(x => x.form == q.form).Count + 1 > HouseForms.MostOfOne(street.Count + 1)) return false;
        return !plan.plots.Exists(x => x.type.forms == q.type.forms && x.form == q.form && x.mirrored == q.mirrored && HouseForms.SideBySide(q, x));
    }

    static bool Within(CityPlot p, Vector2 at)
    {
        var d = at - p.at;
        return Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f;
    }

    static bool AtItsDoor(CityPlot q, Vector2 at)
    {
        if (!CityClear.Drawn(q)) return false;
        var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
        return CityClear.InADoorway(at, q.Building + front * (q.BuildingDepth * 0.5f), front);
    }

    static bool OnACliff(IslandShape shape, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell * 2f, true))
            if (shape.GroundAt(q) == IslandGround.Cliff) return true;
        return false;
    }

    static Vector2 Nearer(IslandShape shape, Vector2 quay, Vector2 market)
    {
        var dir = (market - quay).normalized;
        foreach (float turn in new[] { 0f, 20f, -20f, 40f, -40f, 60f, -60f })
        {
            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)dir;
            var d = new Vector2(r.x, r.y);
            for (float t = MarketFromQuayMost; t >= MarketFromQuay; t -= 4f)
            {
                var p = quay + d * t;
                float h = shape.Height(p, out _, out bool lake);
                if (h >= CityPlans.PlotLowest + 0.5f && !lake && shape.GroundAt(p) != IslandGround.Cliff) return p;
            }
        }
        return quay + dir * MarketFromQuayMost;
    }

    static Vector2 GreatGround(CityWork w, List<Vector2> lost)
    {
        var plan = w.plan;
        var shape = w.shape;
        bool Elsewhere(Vector2 p) => !lost.Exists(l => (l - p).magnitude < GreatElsewhere);
        var spots = new List<(float h, Vector2 p)>();
        for (float y = -plan.radius; y <= plan.radius; y += 25f)
            for (float x = -plan.radius; x <= plan.radius; x += 25f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (!w.Inside(p, 0.85f) || (p - plan.market).magnitude < plan.marketRadius + 30f || !Elsewhere(p)) continue;
                float h = shape.Natural(p);
                if (h < CityPlans.PlotLowest + 1f) continue;
                spots.Add((h, p));
            }
        spots.Sort((a, b) => b.h.CompareTo(a.h));
        var scored = new List<(float score, Vector2 p)>();
        for (int k = 0; k < Mathf.Min(GreatTries, spots.Count); k++)
        {
            var (h, p) = spots[k];
            int sees = SeaView(shape, p, h + GreatHigh);
            if (sees < LeastSeaBearings) continue;
            scored.Add((h / Mathf.Max(shape.recipe.peak, 1f) + sees / (float)SeaBearings * 2f - (p - plan.market).magnitude / plan.radius * 0.5f, p));
        }
        scored.Sort((a, b) => b.score.CompareTo(a.score));
        var type = w.theme.Of(BuildingRole.Great);
        foreach (var (_, p) in scored)
        {
            var toward = (plan.market - p).normalized;
            foreach (var f in new[] { toward, Perp(toward), -Perp(toward) })
            {
                var put = w.Put(type, p, f, type.width + CityPlans.NearPad, type.depth + CityPlans.NearPad);
                if (put == null) continue;
                plan.great = put;
                return put.at + put.front * (put.depth * 0.5f + w.Rules.majorHalf + 1f);
            }
        }
        plan.great = w.PlaceNear(type, plan.market + (plan.market - plan.quay).normalized * (plan.marketRadius + 30f), null, 240f, p => Elsewhere(p.at) && SeaView(shape, p.at, p.floor + GreatHigh) >= LeastSeaBearings) ?? w.PlaceNear(type, plan.market, null, 240f, p => Elsewhere(p.at));
        return plan.great != null ? plan.great.at + plan.great.front * (plan.great.depth * 0.5f + w.Rules.majorHalf + 1f) : plan.market + (plan.market - plan.quay).normalized * plan.marketRadius * 2.5f;
    }

    public static int SeaView(IslandShape shape, Vector2 p, float eye)
    {
        int clear = 0;
        for (int b = 0; b < SeaBearings; b++)
        {
            var way = IslandShape.Compass(b * 360f / SeaBearings);
            for (float t = 20f; t <= SeaLook; t += 20f)
            {
                float h = shape.Natural(p + way * t);
                if (h > eye) break;
                if (h < 0f)
                {
                    clear++;
                    break;
                }
            }
        }
        return clear;
    }

    static void MainStreet(CityWork w, CityStreet s)
    {
        if (s == null || !w.Rules.Ordered) return;
        s.main = true;
        if (s.way.halfWidth >= w.Rules.MainHalf) return;
        s.way.halfWidth = w.Rules.MainHalf;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), s.way.halfWidth + CityPlans.StreetClear, CityWork.Road, CityWork.Free);
    }

    static CityStreet Major(CityWork w, Vector2 from, Vector2 to, string word, bool straight = false)
    {
        Way way = null;
        if (!straight) way = WayFinder.Find(w.shape.Height, from, to, WayKind.MainStreet);
        if (way != null && w.Blocked(way)) way = null;
        if (way == null)
        {
            var laid = w.Street(CityWork.Line(from, to), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.4f));
            if (laid.Count > 0 && word != null) laid[0].name = w.Name(2 + w.plan.streets.Count, word);
            return laid.Count > 0 ? laid[0] : null;
        }
        way.halfWidth = w.Rules.majorHalf;
        way.laid = true;
        way.Seal();
        var s = new CityStreet { kind = CityStreetKind.Main, rank = RoadRank.Major, way = way, name = word != null ? w.Name(2 + w.plan.streets.Count, word) : null };
        w.Add(s);
        return s;
    }

    static void Spur(CityWork w, Vector2 at, Vector2 to, bool straight = false, string word = null, bool besideOk = false)
    {
        var plan = w.plan;
        int before = plan.streets.Count;
        var others = CityPlaces.Majors(plan);
        float run = (to - at).magnitude;
        if (run < 2f * SpurLead) Major(w, at, to, word, straight);
        else
        {
            var lead = at + (to - at) / run * SpurLead;
            var first = w.Street(CityWork.Line(at, lead), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.4f));
            if (first.Count > 0 && word != null) first[0].name = w.Name(2 + plan.streets.Count, word);
            Major(w, lead, to, null, straight);
        }
        if (besideOk || !Beside(plan, before, others, at, to)) return;
        while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
    }

    static bool Beside(CityPlan plan, int from, List<CityStreet> others, Vector2 at, Vector2 to)
    {
        float clear = CityPlaces.Gather + CityPlaces.ArmsOut;
        for (int k = from; k < plan.streets.Count; k++)
            foreach (var q in plan.streets[k].way.points)
            {
                var p = new Vector2(q.x, q.z);
                if ((p - at).magnitude < clear || (p - to).magnitude < clear) continue;
                foreach (var o in others)
                    if (o.way.Nearest(p, out _) < o.way.halfWidth + plan.Rules.majorHalf + JoinWithin) return true;
            }
        return false;
    }

    static void ToTheGreat(CityWork w, Vector2 greatAt, bool straight)
    {
        var plan = w.plan;
        var joiner = new CityPlaces.Joiner(plan);
        if (!joiner.FromTheMarket(greatAt))
        {
            int groups = MajorGroups(plan).Count;
            foreach (var at in joiner.From(greatAt, null, QuayRoadTries, false))
            {
                int before = plan.streets.Count;
                Spur(w, at, greatAt, straight);
                if (plan.streets.Count > before && MajorGroups(plan).Count <= groups && plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(greatAt, out _) <= s.way.halfWidth + FrontWithin)) return;
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        }
        Major(w, plan.market, greatAt, null, straight);
    }

    static Vector2 OnLand(CityWork w, Vector2 from, Vector2 toward, float most)
    {
        var dir = (toward - from).sqrMagnitude > 1e-3f ? (toward - from).normalized : Vector2.up;
        var last = from;
        bool seen = false;
        for (float t = 4f; t <= most; t += 4f)
        {
            var p = from + dir * t;
            if (!w.Land(p, CityPlans.PlotLowest + 0.5f))
            {
                if (seen) break;
                continue;
            }
            seen = true;
            last = p;
        }
        return last;
    }

    static float Run(CityWork w, Vector2 from, Vector2 dir, float most)
    {
        float t = 0f;
        for (float s = 4f; s <= most; s += 4f)
        {
            if (!w.Land(from + dir * s, CityPlans.PlotLowest + 0.5f)) break;
            t = s;
        }
        return t;
    }

    static Vector2 Perp(Vector2 v) => new Vector2(-v.y, v.x);

    static List<Vector2> Offset(Way way, float by)
    {
        var line = new List<Vector2>();
        var p = way.points;
        for (int k = 0; k < p.Count; k++)
        {
            var a = new Vector2(p[Mathf.Max(0, k - 1)].x, p[Mathf.Max(0, k - 1)].z);
            var b = new Vector2(p[Mathf.Min(p.Count - 1, k + 1)].x, p[Mathf.Min(p.Count - 1, k + 1)].z);
            var along = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.up;
            line.Add(new Vector2(p[k].x, p[k].z) + Perp(along) * by);
        }
        return line;
    }

    static void Chalk(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var up = (plan.market - plan.quay).sqrMagnitude > 1f ? (plan.market - plan.quay).normalized : -plan.seaward;
        MainStreet(w, Major(w, plan.market, greatAt, "Street"));
        Vector2 best = Perp(up);
        float longest = 0f, offBest = -1f;
        var toGreat = (greatAt - plan.market).sqrMagnitude > 1f ? (greatAt - plan.market).normalized : up;
        for (int k = -3; k <= 3; k++)
        {
            var dir = (Quaternion.Euler(0f, 0f, k * 12f) * (Vector3)Perp(up));
            var d = new Vector2(dir.x, dir.y);
            float run = Run(w, plan.market, d, plan.radius) + Run(w, plan.market, -d, plan.radius);
            float off = Mathf.Min(CrossOffGreat, Mathf.Min(Vector2.Angle(d, toGreat), Vector2.Angle(-d, toGreat)));
            if (off > offBest || off == offBest && run > longest)
            {
                offBest = off;
                longest = run;
                best = d;
            }
        }
        var east = OnLand(w, plan.market, plan.market + best, plan.radius * 0.95f);
        var west = OnLand(w, plan.market, plan.market - best, plan.radius * 0.95f);
        var cross = new List<CityStreet>();
        foreach (var end in new[] { east, west })
            if ((end - plan.market).magnitude > plan.marketRadius + CityPlans.LeastStreet)
            {
                var s = Major(w, plan.market + (end - plan.market).normalized * plan.marketRadius, end, cross.Count == 0 ? "Street" : null);
                if (s != null) cross.Add(s);
            }
        System.Func<Vector2, bool> outside = TownCore.InPlay(plan) ? p => w.Inside(p) && !TownCore.InCore(plan, p) : null;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major);
        foreach (var m in majors)
            for (float at = CrossEvery; at < m.Length - 20f; at += CrossEvery)
            {
                var p = Along(m.way, at, out var along);
                foreach (int side in new[] { -1, 1 })
                {
                    var from = p + Perp(along) * side * (w.Rules.majorHalf + 1f);
                    w.Street(CityWork.Line(from, from + Perp(along) * side * plan.radius * 2f), CityStreetKind.Street, RoadRank.Minor, null, outside);
                }
            }
        foreach (var m in plan.streets.FindAll(s => s.rank == RoadRank.Major && s.way.kind != WayKind.Bridge))
            foreach (int side in new[] { -1, 1 })
                w.Street(Offset(m.way, side * (w.Rules.HalfOf(m.rank) + CityPlans.StreetClear + CityPlans.PlotGap + PlotDeep + w.Rules.laneHalf + 1f)), CityStreetKind.Lane, RoadRank.Lane, null, outside);
    }

    static void RoadOut(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var inland = (plan.market - plan.quay).sqrMagnitude > 1f ? (plan.market - plan.quay).normalized : -plan.seaward;
        Vector2 best = inland, end = plan.market;
        float longest = 0f;
        var joiner = new CityPlaces.Joiner(plan);
        foreach (float turn in new[] { 60f, -60f, 100f, -100f })
        {
            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)inland;
            var dir = new Vector2(r.x, r.y);
            if (plan.great != null && Segment(plan.great.at, plan.market, plan.market + dir * plan.radius) < plan.great.depth * 0.5f + plan.great.width * 0.5f + w.Rules.majorHalf) continue;
            var to = OnLand(w, plan.market, plan.market + dir, plan.radius * 1.3f);
            float run = (to - plan.market).magnitude;
            if (run <= longest) continue;
            longest = run;
            best = dir;
            end = to;
        }
        if (longest <= plan.marketRadius + 30f) return;
        bool straight = w.theme.uncut || w.theme.layout == CityLayout.DikesAndPans;
        if (!joiner.FromTheMarket(end))
        {
            int groups = MajorGroups(plan).Count;
            foreach (var at in joiner.From(end, null, QuayRoadTries))
            {
                if ((at - plan.market).magnitude > (end - plan.market).magnitude) continue;
                int before = plan.streets.Count;
                Spur(w, at, end, straight, "Road");
                if (plan.streets.Count > before && MajorGroups(plan).Count <= groups && plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(end, out _) <= s.way.halfWidth + FrontWithin)) return;
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        }
        Spur(w, plan.market + best * plan.marketRadius, end, straight, "Road", true);
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
        return (a + ab * t - p).magnitude;
    }

    public static Vector2 Along(Way way, float at, out Vector2 dir)
    {
        float walked = 0f;
        var p = way.points;
        dir = Vector2.up;
        for (int k = 1; k < p.Count; k++)
        {
            var a = new Vector2(p[k - 1].x, p[k - 1].z);
            var b = new Vector2(p[k].x, p[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            dir = (b - a) / len;
            if (walked + len >= at) return a + dir * (at - walked);
            walked += len;
        }
        return new Vector2(p[p.Count - 1].x, p[p.Count - 1].z);
    }

    static Vector2 Pivot(CityWork w)
    {
        var shape = w.shape;
        float reach = shape.recipe.Reach, most = float.MinValue;
        var best = Vector2.zero;
        for (float y = -reach; y <= reach; y += 25f)
            for (float x = -reach; x <= reach; x += 25f)
            {
                float h = shape.Natural(new Vector2(x, y));
                if (h > most)
                {
                    most = h;
                    best = new Vector2(x, y);
                }
            }
        return best;
    }

    static void Terraces(CityWork w, Vector2 greatAt, CityStreetKind along)
    {
        var plan = w.plan;
        var shape = w.shape;
        var pivot = Pivot(w);
        var stairTop = OnLand(w, plan.quay, pivot, plan.radius * 1.6f);
        var stair = plan.Main;
        if (along == CityStreetKind.Gallery)
        {
            var zig = new List<Vector2>();
            var up = (stairTop - plan.market).sqrMagnitude > 1f ? (stairTop - plan.market).normalized : -plan.seaward;
            var side = Perp(up);
            float rise = (stairTop - plan.market).magnitude;
            for (int k = 0; k <= 6; k++) zig.Add(plan.market + up * (rise * k / 6f) + side * ((k % 2 == 0 ? -1f : 1f) * Mathf.Min(40f, rise * 0.15f)));
            var line = new List<Vector2>();
            for (int k = 1; k < zig.Count; k++) line.AddRange(CityWork.Line(zig[k - 1], zig[k]));
            var made = w.Street(line, CityStreetKind.Stair, RoadRank.Major, w.Name(3, "Stair"), p => w.Inside(p, 1.2f));
        }
        else Major(w, plan.market, stairTop, "Stair", true);
        Major(w, plan.market, greatAt, null);
        var level = shape.works.Find(x => x.kind == EarthworkKind.Level);
        float baseH = level != null ? level.level : shape.Natural(plan.market);
        float step = level != null && level.terrace > 0f ? level.terrace : Mathf.Max(w.theme.Rules.terrace, 3f);
        float slope = Mathf.Max(0.05f, Mathf.Abs(shape.Natural(stairTop) - shape.Natural(plan.quay)) / Mathf.Max(20f, (stairTop - plan.quay).magnitude));
        int every = Mathf.Max(1, Mathf.CeilToInt(ContourRows * slope / step));
        float top = shape.Natural(stairTop);
        int made2 = 0;
        for (int k = every; made2 < MostContours && baseH + step * k < top; k += every, made2++)
        {
            float h = baseH + step * (k + 0.39f);
            foreach (var line in w.Contour(h, pivot))
                w.Street(line, along == CityStreetKind.Street ? CityStreetKind.Terrace : along, RoadRank.Minor);
        }
        foreach (var line in w.Contour(baseH + step * 0.39f, pivot, 1f))
            w.Street(line, along == CityStreetKind.Street ? CityStreetKind.Terrace : along, along == CityStreetKind.Street ? RoadRank.Major : RoadRank.Minor);
    }

    static void Grid(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var a = -plan.seaward;
        var b = Perp(a);
        float half = GridEvery * 2f;
        var corners = new[] { plan.market + (a + b) * half, plan.market + (a - b) * half, plan.market + (-a - b) * half, plan.market + (-a + b) * half };
        for (int k = 0; k < 4; k++) w.Street(CityWork.Line(corners[k], corners[(k + 1) % 4]), CityStreetKind.Dike, RoadRank.Major, k == 0 ? w.Name(4, "Dike") : null, p => w.Inside(p, 1.2f));
        Major(w, plan.market + a * half, greatAt, null, true);
        int lines = Mathf.Min(MostGridLines, Mathf.CeilToInt(plan.radius / GridEvery));
        for (int i = -lines; i <= lines; i++)
        {
            if (Mathf.Abs(i) <= 2) continue;
            var o = plan.market + b * (i * GridEvery);
            w.Street(CityWork.Line(o - a * plan.radius * 1.2f, o + a * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
            var o2 = plan.market + a * (i * GridEvery);
            w.Street(CityWork.Line(o2 - b * plan.radius * 1.2f, o2 + b * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
        }
        for (int i = -2; i <= 2; i++)
        {
            if (i == 0) continue;
            foreach (int s in new[] { -1, 1 })
            {
                var o = plan.market + b * (i * GridEvery);
                w.Street(CityWork.Line(o + a * s * half, o + a * s * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
                var o2 = plan.market + a * (i * GridEvery);
                w.Street(CityWork.Line(o2 + b * s * half, o2 + b * s * plan.radius * 1.2f), CityStreetKind.Dike, RoadRank.Minor);
            }
        }
        var low = new List<(float h, Vector2 c)>();
        int land = 0;
        for (int i = -lines; i <= lines; i++)
            for (int j = -lines; j <= lines; j++)
            {
                var c = plan.market + a * ((i + 0.5f) * GridEvery) + b * ((j + 0.5f) * GridEvery);
                if (!w.Inside(c) || !w.Land(c, CityPlans.PlotLowest)) continue;
                land++;
                if ((c - plan.quay).magnitude > InnFromQuay && w.shape.Natural(c) < w.shape.Natural(plan.market) - 0.6f) low.Add((w.shape.Natural(c), c));
            }
        low.Sort((x, y) => x.h.CompareTo(y.h));
        int need = (plan.housesWanted + HousesFromHomes(w.theme)) / 2 + w.theme.buildings.Length + GridWorkCells;
        int pans = Mathf.Clamp(land - need, 0, low.Count);
        if (pans < low.Count) plan.gave.Add($"the pans kept to the lowest {pans} cells of the {low.Count} low enough for them, so the houses fit");
        for (int k = 0; k < pans; k++) plan.areas.Add(new CityArea { kind = "pan", at = low[k].c, front = a, width = GridEvery - 8f, depth = GridEvery - 8f });
        foreach (var pan in plan.areas)
            if (pan.kind == "pan") w.MarkCircle(pan.at, (GridEvery - 10f) * 0.5f, CityWork.Kept);
    }

    static void Ribs(CityWork w, Vector2 greatAt, bool giant)
    {
        var plan = w.plan;
        var shape = w.shape;
        float turn = shape.recipe.turn;
        var axis = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        var head = plan.market + axis * plan.radius;
        var tail = plan.market - axis * plan.radius;
        if (shape.Natural(OnLand(w, plan.market, tail, plan.radius)) > shape.Natural(OnLand(w, plan.market, head, plan.radius)))
        {
            (head, tail) = (tail, head);
            axis = -axis;
        }
        w.headward = axis;
        var spines = w.Street(CityWork.Line(tail, head), CityStreetKind.Spine, RoadRank.Major, w.Name(5, giant ? "Walk" : "Spine"), p => w.Inside(p, 1.05f));
        var across = Perp(axis);
        var from = giant ? plan.quay - plan.seaward * 6f : plan.market + across * Run(w, plan.market, across, plan.radius);
        var to = plan.market - across * Run(w, plan.market, -across, plan.radius);
        w.Street(CityWork.Line(from, to), giant ? CityStreetKind.Girth : CityStreetKind.Street, RoadRank.Major, w.Name(8, giant ? "Girth" : "Cross"), p => w.Inside(p, 1.05f));
        if ((greatAt - head).magnitude > 40f) ToTheGreat(w, greatAt, giant);
        float every = giant ? GirthEvery : RibEvery;
        float span = (head - tail).magnitude;
        int ribs = Mathf.Min(2 * (giant ? MostGirths : MostRibs), Mathf.FloorToInt(span / every));
        var side = Perp(axis);
        for (int r = 1; r < ribs; r++)
        {
            var p = tail + axis * (r * every);
            if (!spines.Exists(s => s.way.Nearest(p, out _) < s.way.halfWidth + 2f)) continue;
            if ((p - plan.market).magnitude < plan.marketRadius + every * 0.5f) continue;
            foreach (int s in new[] { -1, 1 })
            {
                var line = new List<Vector2>();
                for (float t = w.Rules.majorHalf + 1f; t <= plan.radius; t += CityPlans.Densify)
                {
                    var q = p + side * s * t - axis * (giant ? 0f : t * t / RibCurve);
                    if (giant && shape.Natural(q) < 1.5f) break;
                    line.Add(q);
                }
                w.Street(line, giant ? CityStreetKind.Girth : CityStreetKind.Rib, RoadRank.Minor);
            }
        }
    }

    static void Stilts(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var hub = plan.quay - plan.seaward * 10f;
        var inland = -plan.seaward;
        float baseA = Mathf.Atan2(inland.y, inland.x);
        for (float d = -80f; d <= 80f; d += SpokeDegrees)
        {
            float a = baseA + d * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            w.Street(CityWork.Line(hub + dir * 12f, hub + dir * plan.radius * 1.6f), CityStreetKind.Walkway, RoadRank.Major, Mathf.Abs(d) < 1f ? w.Name(6, "Walk") : null);
        }
        Major(w, plan.market, greatAt, null, true);
        for (float r = RingEvery; r <= plan.radius * 1.6f; r += RingEvery)
        {
            var line = new List<Vector2>();
            for (float d = -100f; d <= 100f; d += 2f)
            {
                float a = baseA + d * Mathf.Deg2Rad;
                line.Add(hub + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            }
            w.Street(line, CityStreetKind.Walkway, RoadRank.Minor);
        }
    }

    static void Caps(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var ring = new List<Vector2>();
        float ringR = plan.marketRadius + 40f;
        for (int k = 0; k <= 72; k++)
        {
            float a = k * Mathf.PI * 2f / 72f;
            ring.Add(plan.market + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * ringR);
        }
        w.Street(ring, CityStreetKind.Street, RoadRank.Major, w.Name(7, "Ring"));
        Major(w, plan.market, greatAt, null, true);
        var caps = new List<Vector2>();
        int n = Mathf.CeilToInt(plan.radius / CapEvery);
        for (int i = -n; i <= n && caps.Count < MostCaps; i++)
            for (int j = -n; j <= n && caps.Count < MostCaps; j++)
            {
                var c = plan.market + new Vector2(i, j) * CapEvery + new Vector2(w.U(10 + i * 31 + j) - 0.5f, w.U(400 + i * 17 + j) - 0.5f) * CapEvery * 0.4f;
                if ((c - plan.market).magnitude < ringR + CapRing + 10f || !w.Inside(c) || !w.Land(c, CityPlans.PlotLowest + 0.5f)) continue;
                caps.Add(c);
            }
        foreach (var c in caps)
        {
            plan.areas.Add(new CityArea { kind = "cap", at = c, radius = CapRing + 6f });
            var loop = new List<Vector2>();
            for (int k = 0; k <= 24; k++) loop.Add(c + IslandShape.Compass(k * 15f) * CapLane);
            w.Street(loop, CityStreetKind.Lane, RoadRank.Lane);
            w.MarkCircle(c, CapLane - w.Rules.laneHalf - 0.5f, CityWork.Kept);
        }
        foreach (var c in caps)
        {
            var toward = (plan.market - c).normalized;
            w.Street(CityWork.Line(c + toward * CapLane, plan.market - toward * (ringR - w.Rules.majorHalf)), CityStreetKind.Lane, RoadRank.Minor);
            var near = caps.FindAll(o => o != c);
            near.Sort((x, y) => (x - c).sqrMagnitude.CompareTo((y - c).sqrMagnitude));
            for (int k = 0; k < Mathf.Min(2, near.Count); k++)
                if ((near[k] - c).magnitude < CapEvery * 1.6f && c.x + c.y < near[k].x + near[k].y) w.Bridge(c, near[k], CapHigh);
        }
        plan.caps.AddRange(caps);
    }

    static Vector2 Flagship(CityWork w)
    {
        var plan = w.plan;
        var type = w.theme.Of(BuildingRole.Great);
        var toward = (plan.quay - plan.market).normalized;
        foreach (var f in new[] { Perp(toward), toward })
        {
            plan.great = w.Put(type, plan.market, f, type.width + CityPlans.NearPad, type.depth + CityPlans.NearPad);
            if (plan.great != null) break;
        }
        plan.great ??= w.PlaceNear(type, plan.market, null, 120f);
        return plan.market;
    }

    static void Hulks(CityWork w)
    {
        var plan = w.plan;
        var type = w.theme.Of(BuildingRole.Great);
        float ring = type.depth * 0.5f + HulkRingClear;
        var loop = new List<Vector2>();
        for (int k = 0; k <= 48; k++) loop.Add(plan.market + IslandShape.Compass(k * 7.5f) * ring);
        w.Street(loop, CityStreetKind.Walkway, RoadRank.Major, w.Name(9, "Ring"));
        var along = Perp(plan.wind);
        int rows = Mathf.CeilToInt(plan.radius / HullRow);
        for (int k = -rows; k <= rows; k++)
        {
            var o = plan.market + plan.wind * (k * HullRow + HullRow * 0.5f);
            w.Street(CityWork.Line(o - along * plan.radius, o + along * plan.radius), CityStreetKind.Walkway, RoadRank.Minor);
        }
        for (int k = 0; k < 4; k++)
        {
            var d = IslandShape.Compass(k * 90f + 45f);
            w.Street(CityWork.Line(plan.market + d * (ring + w.Rules.majorHalf), plan.market + d * plan.radius), CityStreetKind.Walkway, RoadRank.Minor);
        }
    }

    public static List<List<CityStreet>> MajorGroups(CityPlan plan)
    {
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge);
        var group = new int[majors.Count];
        for (int k = 0; k < group.Length; k++) group[k] = k;
        int Root(int k)
        {
            for (int guard = 0; guard < group.Length && group[k] != k; guard++) k = group[k];
            return k;
        }
        bool AtMarket(CityStreet s) => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + JoinWithin;
        bool Touch(CityStreet a, CityStreet b)
        {
            foreach (var p in a.way.points)
                if (b.way.Nearest(new Vector2(p.x, p.z), out _) <= a.way.halfWidth + b.way.halfWidth + JoinWithin) return true;
            return false;
        }
        var squares = plan.areas.FindAll(CitySquares.IsSquare);
        bool Reaches(CityStreet s, CityArea q) => s.way.Nearest(q.at, out _) <= q.radius + s.way.halfWidth + JoinWithin || SquareStairs.Serves(plan, s, q);
        bool AtSquare(CityStreet a, CityStreet b)
        {
            foreach (var q in squares)
                if (Reaches(a, q))
                    foreach (var r in squares)
                        if ((r == q || (r.at - q.at).magnitude <= r.radius + q.radius + JoinWithin) && Reaches(b, r)) return true;
            return false;
        }
        for (int a = 0; a < majors.Count; a++)
            for (int b = a + 1; b < majors.Count; b++)
                if ((AtMarket(majors[a]) && AtMarket(majors[b])) || Touch(majors[a], majors[b]) || AtSquare(majors[a], majors[b])) group[Root(a)] = Root(b);
        var by = new Dictionary<int, List<CityStreet>>();
        for (int k = 0; k < majors.Count; k++)
        {
            int r = Root(k);
            if (!by.TryGetValue(r, out var list)) by[r] = list = new List<CityStreet>();
            list.Add(majors[k]);
        }
        var groups = new List<List<CityStreet>>(by.Values);
        groups.Sort((x, y) => (x.Exists(AtMarket) ? 0 : 1).CompareTo(y.Exists(AtMarket) ? 0 : 1));
        return groups;
    }

    static void QuayRoad(CityWork w)
    {
        var plan = w.plan;
        if (plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + FrontWithin)) return;
        Link(w, plan.quay, () => plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + FrontWithin), 4f);
    }

    static void Link(CityWork w, Vector2 from, System.Func<bool> done, float off = 0f)
    {
        var plan = w.plan;
        List<Vector2> nearest = null;
        float least = float.MaxValue;
        bool Keep(Vector2 p) => w.Inside(p, 1.6f) && w.Land(p, CityPlans.WetLowest);
        int groups = MajorGroups(plan).Count;
        foreach (var to in new CityPlaces.Joiner(plan).From(from, null, QuayRoadTries))
        {
            int before = plan.streets.Count;
            var dir = (to - from).sqrMagnitude > 1f ? (to - from).normalized : -plan.seaward;
            var line = CityWork.Line(from + dir * off, to);
            w.Street(line, CityStreetKind.Main, RoadRank.Major, null, Keep);
            if (done() && MajorGroups(plan).Count <= groups)
            {
                for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                return;
            }
            for (int k = before; k < plan.streets.Count; k++)
            {
                float d = plan.streets[k].way.Nearest(from, out _);
                if (d >= least) continue;
                least = d;
                nearest = line;
            }
            while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
        }
        if (nearest != null) w.joining.UnionWith(w.Street(nearest, CityStreetKind.Main, RoadRank.Major, null, Keep));
    }

    static void JoinMajors(CityWork w)
    {
        var plan = w.plan;
        var groups = MajorGroups(plan);
        for (int g = 1; g < groups.Count; g++)
        {
            var joiner = new CityPlaces.Joiner(plan);
            var main = groups[0];
            bool atMarket = main.Exists(s => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + JoinWithin);
            Vector2 from = default, to = default;
            float most = float.MaxValue;
            foreach (var s in groups[g])
            {
                var line = CityStreetSurface.Line(s);
                for (int k = 0; k < line.Count; k += JoinEvery)
                {
                    var p = line[k];
                    bool end = (p - line[0]).magnitude < CityPlaces.JoinEndClear || (p - line[line.Count - 1]).magnitude < CityPlaces.JoinEndClear;
                    foreach (var r in joiner.From(p, main.Contains, 1, atMarket))
                    {
                        float d = (r - p).magnitude;
                        if (d >= most || !end && !CityPlaces.Joiner.Square(line, p, r)) continue;
                        most = d;
                        from = p;
                        to = r;
                    }
                }
            }
            if (most < MajorJoinReach) w.joining.UnionWith(w.Street(CityWork.Line(from, to), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.5f)));
        }
        groups = MajorGroups(plan);
        for (int g = 1; g < groups.Count; g++)
            foreach (var s in groups[g])
            {
                s.rank = RoadRank.Minor;
                s.way.halfWidth = w.Rules.minorHalf;
                s.main = false;
            }
    }

    static void JoinEnds(CityWork w)
    {
        var plan = w.plan;
        var all = new List<CityStreet>(plan.streets);
        foreach (var s in all)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            foreach (bool first in new[] { true, false })
            {
                var e = End(s, first);
                if (Joined(plan, s, e) || EndsByDesign(w, s, e)) continue;
                Vector2? best = null;
                float most = JoinReach;
                foreach (var o in plan.streets)
                {
                    if (o == s || o.kind == CityStreetKind.Bridge) continue;
                    foreach (var p in o.way.points)
                    {
                        var q = new Vector2(p.x, p.z);
                        float d = (q - e).magnitude;
                        if (d < most)
                        {
                            most = d;
                            best = q;
                        }
                    }
                }
                if (best.HasValue && most > 1f) w.Street(CityWork.Line(e, best.Value), CityStreetKind.Lane, RoadRank.Lane, null, p => w.Inside(p, 1.5f));
            }
        }
        foreach (var s in all)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge || s.Length <= DeadEndMost) continue;
            bool a = Joined(plan, s, End(s, true)) || EndsByDesign(w, s, End(s, true)), b = Joined(plan, s, End(s, false)) || EndsByDesign(w, s, End(s, false));
            if (a && b) continue;
            if (!a && !b)
            {
                plan.streets.Remove(s);
                continue;
            }
            var pts = s.way.points;
            if (!a) pts.Reverse();
            float run = 0f;
            int keep = pts.Count;
            for (int k = 1; k < pts.Count; k++)
            {
                run += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
                if (run > DeadEndMost)
                {
                    keep = k;
                    break;
                }
            }
            pts.RemoveRange(keep, pts.Count - keep);
            s.way.Seal();
        }
    }

    static void DeadEndsHeld(CityWork w)
    {
        var plan = w.plan;
        foreach (var s in plan.streets)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge || s.Length <= DeadEndMost) continue;
            bool a = Joined(plan, s, End(s, true)) || EndsByDesign(w, s, End(s, true)), b = Joined(plan, s, End(s, false)) || EndsByDesign(w, s, End(s, false));
            if (a == b) continue;
            var pts = s.way.points;
            if (!a) pts.Reverse();
            float run = 0f;
            for (int k = 1; k < pts.Count; k++)
            {
                float step = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
                if (run + step > DeadEndMost)
                {
                    pts[k] = Vector3.Lerp(pts[k - 1], pts[k], (DeadEndMost - run) / step);
                    pts.RemoveRange(k + 1, pts.Count - k - 1);
                    break;
                }
                run += step;
            }
            if (!a) pts.Reverse();
            s.way.Seal();
        }
    }

    public static Vector2 End(CityStreet s, bool first)
    {
        var p = first ? s.way.points[0] : s.way.points[s.way.points.Count - 1];
        return new Vector2(p.x, p.z);
    }

    public static bool Joined(CityPlan plan, CityStreet s, Vector2 e)
    {
        if ((e - plan.market).magnitude < plan.marketRadius + JoinWithin + plan.Rules.HalfOf(s.rank)) return true;
        if (CitySquares.OnADisc(plan, e, JoinWithin + plan.Rules.HalfOf(s.rank))) return true;
        foreach (var o in plan.streets)
        {
            if (o == s) continue;
            if (o.way.Nearest(e, out _) <= o.way.halfWidth + s.way.halfWidth + JoinWithin) return true;
        }
        return false;
    }

    public static bool EndsByDesign(CityWork w, CityStreet s, Vector2 e)
    {
        if ((End(s, true) - End(s, false)).magnitude < 1f) return true;
        if (s.kind == CityStreetKind.Rib || s.kind == CityStreetKind.Girth || s.kind == CityStreetKind.Gallery || s.kind == CityStreetKind.Terrace || s.kind == CityStreetKind.Walkway || s.kind == CityStreetKind.Dike) return true;
        return !w.Inside(e, 0.97f) || w.shape.Height(e) < CityPlans.PlotLowest + 0.4f;
    }

    public static bool TouchesWater(CityWork w, CityPlot p)
    {
        foreach (var q in p.Points(CityPlans.Cell * 2f))
            foreach (var d in new[] { p.front, -p.front, p.Side, -p.Side })
            {
                float h = w.H(q + d * WaterTouch, out bool lake);
                if (h < 0f && !lake) return true;
            }
        return false;
    }

    static Vector2 Downwind(CityWork w, bool shore)
    {
        var plan = w.plan;
        Vector2 best = plan.market;
        float most = float.MaxValue;
        for (float y = -plan.radius; y <= plan.radius; y += 15f)
            for (float x = -plan.radius; x <= plan.radius; x += 15f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (!w.Inside(p) || !w.Land(p, CityPlans.PlotLowest + 0.5f)) continue;
                float score = w.theme.zoneBy == ZoneBy.Height ? w.H(p) + (p - plan.quay).magnitude * 0.01f : Vector2.Dot(p - plan.centre, plan.wind);
                if (shore && w.shape.Height(p + (p - plan.centre).normalized * 30f) > 0f) score += 1000f;
                if (score < most)
                {
                    most = score;
                    best = p;
                }
            }
        return best;
    }

    public const float MillFromGreat = 150f;

    static Vector2 Summit(CityWork w, float within, Vector2? across = null, Vector2? great = null)
    {
        var plan = w.plan;
        Vector2 best = plan.centre;
        float most = float.MinValue;
        for (float y = -within; y <= within; y += 20f)
            for (float x = -within; x <= within; x += 20f)
            {
                var p = plan.centre + new Vector2(x, y);
                if (w.State(p) != CityWork.Free) continue;
                if (across is { } a && (Vector2.Dot(p - plan.centre, a - plan.centre) >= 0f || (p - plan.centre).magnitude > plan.radius)) continue;
                if (great is { } g && (p - g).magnitude < MillFromGreat) continue;
                float h = w.shape.Natural(p);
                if (h > most)
                {
                    most = h;
                    best = p;
                }
            }
        return best;
    }

    static CityPlot Place(CityWork w, BuildingType type, Vector2 target, System.Func<CityPlot, bool> ok = null, Vector2? facing = null, float within = 160f)
    {
        return w.PlaceNear(type, target, facing, within, ok);
    }

    static void Waterfront(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var along = Perp(plan.seaward);
        var shoreA = plan.quay + along * 45f;
        var shoreB = plan.quay - along * 45f;
        var smokyAt = Downwind(w, false);
        var downShore = w.afloat ? smokyAt : Downwind(w, true);
        if (w.afloat)
        {
            shoreA = plan.market + plan.seaward * plan.radius * 0.8f;
            shoreB = smokyAt;
        }
        if (theme.shipyard && theme.Of(BuildingRole.Shipyard).floating) plan.shipyard = Pontoon(w, theme.Of(BuildingRole.Shipyard));
        else if (theme.shipyard)
        {
            var yard = theme.Of(BuildingRole.Shipyard);
            plan.shipyard = Place(w, yard, shoreA, p => YardFits(w, p), -plan.seaward, 200f) ?? Place(w, yard, shoreB, p => YardFits(w, p), -plan.seaward, 200f);
            for (int k = 2; k <= YardTries && plan.shipyard == null; k++)
                foreach (int s in new[] { 1, -1 })
                    plan.shipyard ??= Place(w, yard, ShoreNear(w, plan.quay + along * (s * k * 60f)), p => YardFits(w, p), along, 60f);
            if (plan.shipyard == null && !w.afloat)
            {
                var reach = w.reach;
                w.reach = null;
                plan.shipyard = YardOnShore(w, yard);
                w.reach = reach;
            }
            if (plan.shipyard != null) CityYard.KeepRun(w, plan.shipyard);
        }
        foreach (var b in theme.All(BuildingRole.Works))
            if (b.water) Place(w, b, b.smoky ? downShore : shoreB, p => TouchesWater(w, p), -plan.seaward, 220f);
        foreach (var b in theme.buildings)
            if (b.water && theme.Needed(b) && !plan.plots.Exists(p => p.type == b))
            {
                var put = Spot(w, b, smokyAt);
                if (put != null && b.role == BuildingRole.Shipyard)
                {
                    plan.shipyard ??= put;
                    CityYard.KeepRun(w, put);
                }
            }
    }

    static CityPlot YardOnShore(CityWork w, BuildingType b)
    {
        var plan = w.plan;
        float width = b.width + CityPlans.PlotGap, depth = b.depth + CityPlans.PlotGap;
        var spots = new List<(float score, Vector2 at, Vector2 front)>();
        foreach (var from in new[] { plan.centre, plan.market, plan.quay - plan.seaward * 20f })
            for (float a = 0f; a < 360f; a += ShoreEvery)
            {
                var dir = IslandShape.Compass(a);
                bool land = false;
                for (float t = 0f; t <= plan.radius * 1.3f; t += 2f)
                {
                    var p = from + dir * t;
                    bool here = w.H(p) >= 0f;
                    if (land && !here)
                    {
                        foreach (float turn in YardTurns)
                        {
                            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)dir;
                            var d = new Vector2(r.x, r.y);
                            foreach (float inland in ShoreSteps)
                                spots.Add(((p - plan.quay).magnitude + inland + Mathf.Abs(turn), p - d * (depth * 0.5f + inland), -d));
                        }
                        break;
                    }
                    land |= here;
                }
            }
        spots.Sort((x, y) => x.score.CompareTo(y.score));
        var seen = new HashSet<(int, int, int)>();
        foreach (var (_, at, front) in spots)
        {
            if (!seen.Add((Mathf.RoundToInt(at.x / SpotApart), Mathf.RoundToInt(at.y / SpotApart), Mathf.RoundToInt(Mathf.Atan2(front.y, front.x) * 8f)))) continue;
            var put = w.Put(b, at, front, width, depth);
            if (put == null) continue;
            if (!Keeps(w, b, put) || !Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            return put;
        }
        return null;
    }

    static bool YardFits(CityWork w, CityPlot p) => w.afloat ? TouchesWater(w, p) : CityYard.Slips(w, p);

    static CityPlot Pontoon(CityWork w, BuildingType type)
    {
        var plan = w.plan;
        var along = plan.floatingQuay ? (plan.quayEnd - plan.quay).normalized : plan.seaward;
        var put = new CityPlot { type = type, zone = type.zone, front = -along, width = type.width, depth = type.depth, at = plan.quay + along * (type.depth * 0.5f + PontoonOff), floor = 0f };
        plan.plots.Add(put);
        return put;
    }

    static Vector2 ShoreNear(CityWork w, Vector2 at)
    {
        var toward = w.plan.seaward;
        for (float t = -150f; t <= 150f; t += 4f)
        {
            var p = at + toward * t;
            if (w.H(p) < 0f) return p - toward * 12f;
        }
        return at;
    }

    static void Works(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        if (plan.great != null && !FrontsRank(plan, plan.great, RoadRank.Major))
        {
            var front = plan.great.at + plan.great.front * (plan.great.depth * 0.5f + 1.5f);
            Link(w, front, () => FrontsRank(plan, plan.great, RoadRank.Major));
        }
        var smokyAt = Downwind(w, false);
        var downShore = w.afloat ? smokyAt : Downwind(w, true);
        var store = theme.Of(BuildingRole.Store);
        for (int k = 1; k <= 2; k++) Place(w, store, Vector2.Lerp(plan.quay, plan.market, k / 3f), p => Between(plan, p.at), null, 80f);
        foreach (var b in theme.All(BuildingRole.Works))
        {
            if (b.water || b.workshop) continue;
            if (b.smoky) Place(w, b, smokyAt, null, null, 160f);
            else if (b.trade == "miller")
            {
                var first = Place(w, b, Summit(w, plan.radius * 1.5f), null, null, 60f);
                if (first != null) Place(w, b, Summit(w, plan.radius * 1.5f, first.at, plan.great?.at), null, null, 60f);
            }
            else if (b.trade == "smith") Place(w, b, downShore, p => NearWater(w, p, 80f), null, 160f);
            else if (b.trade == "weaver") Place(w, b, Vector2.Lerp(plan.market, plan.centre - plan.wind * plan.radius * 0.3f, 0.5f), null, Vector2.up, 160f);
            else Place(w, b, Vector2.Lerp(plan.market, smokyAt, 0.5f), null, null, 160f);
        }
        var sacred = theme.Of(BuildingRole.Sacred);
        var far = plan.centre + (plan.centre - plan.quay).normalized * plan.radius * 0.8f + plan.wind * plan.radius * 0.3f;
        Place(w, sacred, far, p => Apart(plan, p, SacredApart), null, 200f);
    }

    static void Ensure(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var smokyAt = Downwind(w, false);
        var needed = plan.plots.FindAll(x => theme.Needed(x.type) && !x.type.floating || x == plan.great);
        if (needed.Remove(plan.shipyard)) needed.Add(plan.shipyard);
        foreach (var p in needed)
            if (!Fronts(plan, p) && !Nearest(w, () => Served(w, p)) && p != plan.great)
            {
                if (p == plan.shipyard) plan.shipyard = null;
                w.Unplace(p);
            }
        foreach (var b in theme.buildings)
        {
            if (!theme.Needed(b) || b.floating || plan.plots.Exists(p => p.type == b)) continue;
            var put = Spot(w, b, smokyAt);
            if (put == null && b.role == BuildingRole.Shipyard && !w.afloat) put = YardOnShore(w, b) ?? Nearest(w, () => YardOnShore(w, b));
            if (put == null)
            {
                plan.absent.Add($"{b.name}: no ground in the city fits it");
                continue;
            }
            if (b.role == BuildingRole.Shipyard)
            {
                plan.shipyard ??= put;
                CityYard.KeepRun(w, put);
            }
        }
        if (!theme.shipyard && theme.yardInstead != null) plan.absent.Add("shipyard: " + theme.yardInstead);
        foreach (var (name, why) in theme.byDesign) plan.absent.Add($"{name}: {why}");
    }

    public static bool StandsClear(CityWork w, CityPlot q)
    {
        var plan = w.plan;
        if (OnACliff(w.shape, q) || Across(plan, q) || !Fronts(plan, q) || (q.at - plan.market).magnitude > MarketWalk) return false;
        if (plan.wall != null && plan.wall.Stands && (CityWalls.Crowds(plan.wall, q) || !plan.wall.Inside(q.at))) return false;
        if (!plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Nearest(q.at, out _) <= MajorWalk)) return false;
        if (CityYard.OverWater(w.shape, plan, q)) return false;
        return !plan.furniture.Exists(t => Within(q, t.at) || AtItsDoor(q, t.at)) && !plan.signs.Exists(t => Within(q, t.at)) && !plan.areas.Exists(a => !plan.caps.Contains(a.at) && OnTheArea(a, q));
    }

    static bool Keeps(CityWork w, BuildingType b, CityPlot p)
    {
        var plan = w.plan;
        if (b.role == BuildingRole.Shipyard && !b.floating && !YardFits(w, p)) return false;
        if (b.water && !TouchesWater(w, p)) return false;
        if (b.role == BuildingRole.Store && Segment(p.at, plan.quay, plan.market) > StoreFromWay) return false;
        if (b.role == BuildingRole.Sacred && !Apart(plan, p, SacredApart)) return false;
        if (w.afloat && b.smoky && (p.at - plan.market).magnitude < HulkOuter * plan.radius) return false;
        return true;
    }

    static CityPlot Spot(CityWork w, BuildingType b, Vector2 smokyAt) => Spot(w, b, smokyAt, CityPlans.NearPad) ?? Spot(w, b, smokyAt, CityPlans.PlotGap) ?? Nearest(w, () => Spot(w, b, smokyAt, CityPlans.NearPad) ?? Spot(w, b, smokyAt, CityPlans.PlotGap));

    static T Nearest<T>(CityWork w, System.Func<T> lay)
    {
        w.nearestSpur = true;
        var laid = lay();
        w.nearestSpur = false;
        return laid;
    }

    static CityPlot Spot(CityWork w, BuildingType b, Vector2 smokyAt, float pad)
    {
        var plan = w.plan;
        float width = b.width + pad, depth = b.depth + pad;
        var spots = new List<(float score, Vector2 at, Vector2 front)>();
        float Score(Vector2 p) => b.smoky ? (p - smokyAt).magnitude : b.role == BuildingRole.Store ? (p - Vector2.Lerp(plan.quay, plan.market, 0.5f)).magnitude : b.water ? (p - plan.quay).magnitude : (p - plan.market).magnitude;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
            for (float t = AlongEvery * 0.5f; t < s.Length; t += AlongEvery)
            {
                var p = Along(s.way, t, out var dir);
                foreach (int side in new[] { -1, 1 })
                {
                    var n = Perp(dir) * side;
                    var at = p + n * (half + depth * 0.5f);
                    if (b.water && !w.afloat && w.H(at + n * (depth * 0.5f + WaterTouch)) >= 0f) continue;
                    spots.Add((Score(at), at, -n));
                }
            }
        }
        if (b.water || w.afloat)
            foreach (var from in new[] { plan.centre, plan.market, plan.quay - plan.seaward * 20f })
                for (float a = 0f; a < 360f; a += ShoreEvery)
                {
                    var dir = IslandShape.Compass(a);
                    bool land = false;
                    for (float t = 0f; t <= plan.radius * 1.3f; t += 2f)
                    {
                        var p = from + dir * t;
                        bool here = w.H(p) >= 0f;
                        if (land && !here)
                        {
                            foreach (float inland in ShoreSteps)
                            {
                                var at = p - dir * (depth * 0.5f + inland);
                                spots.Add((Score(at) + inland, at, -dir));
                            }
                            break;
                        }
                        land |= here;
                    }
                }
        spots.Sort((x, y) => x.score.CompareTo(y.score));
        var seen = new HashSet<(int, int, int)>();
        spots = spots.FindAll(x => seen.Add((Mathf.RoundToInt(x.at.x / SpotApart), Mathf.RoundToInt(x.at.y / SpotApart), Mathf.RoundToInt(Mathf.Atan2(x.front.y, x.front.x) * 4f))));
        var reach = w.reach;
        w.reach = p => (p - plan.market).magnitude <= MarketWalk;
        CityPlot found = null;
        for (int k = 0; k < Mathf.Min(SpotTries, spots.Count) && found == null; k++)
        {
            var (_, at, front) = spots[k];
            var put = w.Put(b, at, front, width, depth);
            if (put == null) continue;
            if (!Keeps(w, b, put) || !Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            found = put;
        }
        for (int k = 0; k < Mathf.Min(NearTries, spots.Count) && found == null; k++)
        {
            var put = w.PlaceNear(b, spots[k].at, spots[k].front, NearSpot, x => Keeps(w, b, x));
            if (put == null) continue;
            if (!Served(w, put))
            {
                w.Unplace(put);
                continue;
            }
            found = put;
        }
        w.reach = reach;
        return found;
    }

    static bool Served(CityWork w, CityPlot p)
    {
        var plan = w.plan;
        bool near = plan.streets.Exists(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.Nearest(p.at, out _) <= MajorWalk);
        if (near && Fronts(plan, p)) return true;
        var edge = p.at + p.front * (p.depth * 0.5f);
        var to = edge + p.front * (w.Rules.majorHalf + CityPlans.StreetClear + 1f);
        var joins = new CityPlaces.Joiner(plan).From(to, null, SpurTries);
        for (int tier = 0; tier < (w.nearestSpur ? 3 : 2); tier++)
            foreach (var from in tier < 2 ? joins : new List<Vector2> { NearestMajor(plan, to) })
            {
                int before = plan.streets.Count;
                bool far = (from - to).magnitude >= CityPlans.LeastStreet;
                if (far && tier < 2) Spur(w, from, to, false, null, tier > 0);
                if (far && tier == 2) Major(w, from, to, null);
                if ((FrontsRank(plan, p, RoadRank.Major) || near && Fronts(plan, p)) && MajorGroups(plan).Count <= 1)
                {
                    plan.spurs += plan.streets.Count - before;
                    if (tier == 2 && plan.streets.Count > before) plan.nearestSpurs++;
                    for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                    return true;
                }
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        return false;
    }

    static bool Between(CityPlan plan, Vector2 p)
    {
        var qm = plan.market - plan.quay;
        float t = Vector2.Dot(p - plan.quay, qm) / Mathf.Max(qm.sqrMagnitude, 1f);
        return t > 0f && t < 1f;
    }

    static bool NearWater(CityWork w, CityPlot p, float within)
    {
        for (float a = 0f; a < 360f; a += 30f)
            for (float t = 10f; t <= within; t += 10f)
            {
                float h = w.H(p.at + IslandShape.Compass(a) * t, out bool lake);
                if (h < 0f || lake) return true;
            }
        return false;
    }

    static bool Apart(CityPlan plan, CityPlot p, float apart)
    {
        foreach (var o in plan.plots)
            if (o.type.zone == CityZone.Dwelling && (o.at - p.at).magnitude < apart + (o.width + p.width) * 0.5f) return false;
        return true;
    }

    static int HousesFromHomes(CityTheme theme)
    {
        var shops = theme.All(BuildingRole.Shop);
        bool inn = shops.Exists(x => x.name == "inn");
        return (inn ? 1 : 0) + Mathf.Min(CityPlans.MostShops, shops.Count - (inn ? 1 : 0));
    }

    static void Houses(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var house = theme.Of(BuildingRole.House);
        int keep = plan.housesWanted + HousesFromHomes(theme), want = keep + CityOpen.Spare(keep);
        var net = new CityNetwork(plan);
        w.serves = net.Serves;
        var order = new List<CityStreet>(plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s)));
        order.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : (Mid(a) - plan.market).sqrMagnitude.CompareTo((Mid(b) - plan.market).sqrMagnitude));
        float frontage, depth;
        switch (theme.layout)
        {
            case CityLayout.StreetAndPlots: frontage = PlotFront; depth = PlotDeep; break;
            case CityLayout.DikesAndPans: frontage = GridEvery - 2f * w.Rules.minorHalf - 2f; depth = GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap; break;
            case CityLayout.SpineAndRibs: frontage = house.width + 2f; depth = RibEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f; break;
            case CityLayout.Girths: frontage = house.width + 1.5f; depth = GirthEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap - 1f; break;
            default: frontage = house.width + 2f; depth = house.depth + 4f; break;
        }
        int placed = TownCore.InPlay(plan) ? plan.Count(BuildingRole.House) : 0;
        if (theme.layout == CityLayout.DikesAndPans)
        {
            GridHouses(w, house, want);
            YardRow(w, house, frontage, depth);
            YardRow(w, house, frontage, depth, YardRowFar);
            NearestToTheYard(w, house);
            CityOpen.Leave(w, house, keep);
            return;
        }
        bool oneSide = theme.layout == CityLayout.ContourTerraces || theme.layout == CityLayout.CliffGalleries || theme.layout == CityLayout.SpineAndRibs || theme.layout == CityLayout.Girths;
        if (theme.layout == CityLayout.CapsAndBridges)
            foreach (var c in plan.caps)
                for (int k = 0; k < 6 && placed < want; k++)
                {
                    var out_ = IslandShape.Compass(k * 60f + w.U(800 + k) * 20f);
                    if (w.Put(house, c + out_ * (CapLane + w.Rules.laneHalf + CityPlans.StreetClear + CityPlans.PlotGap + depth * 0.5f), -out_, frontage, depth) != null) placed++;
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
        plan.lateRungs = Rungs(w, false, house);
        w.spare = int.MaxValue / 2;
        plan.knits += Knit(w, false, house);
        for (int again = 0; again < InfillRounds && plan.Count(BuildingRole.House) < want; again++)
        {
            int had = plan.Count(BuildingRole.House);
            Infill(w, house, frontage, depth, had, want);
            if (plan.Count(BuildingRole.House) == had) break;
        }
        for (int again = 0; again < InfillRounds && OffCliffs(w) > 0; again++) Infill(w, house, frontage, depth, plan.Count(BuildingRole.House), want);
        OffCliffs(w);
        YardRow(w, house, frontage, depth);
        YardRow(w, house, frontage, depth, YardRowFar);
        NearestToTheYard(w, house);
        CityOpen.Leave(w, house, keep);
    }

    static float AlongTo(Way way, Vector2 p, out float off)
    {
        float walked = 0f, at = 0f;
        off = float.PositiveInfinity;
        for (int k = 1; k < way.points.Count; k++)
        {
            var a = new Vector2(way.points[k - 1].x, way.points[k - 1].z);
            var ab = new Vector2(way.points[k].x, way.points[k].z) - a;
            float len = ab.magnitude;
            if (len < 1e-3f) continue;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / (len * len));
            float d = (a + ab * t - p).magnitude;
            if (d < off)
            {
                off = d;
                at = walked + t * len;
            }
            walked += len;
        }
        return at;
    }

    static int YardRow(CityWork w, BuildingType house, float frontage, float depth, float reach = YardRowReach)
    {
        var plan = w.plan;
        var yard = plan.shipyard;
        int had0 = plan.plots.FindAll(p => p.byYard && p.type == house).Count;
        if (yard == null || had0 >= YardHomes) return 0;
        var near = new List<(CityStreet s, float t, float off)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || !w.serves(s)) continue;
            float t = AlongTo(s.way, yard.at, out float off);
            if (off <= reach) near.Add((s, t, off));
        }
        near.Sort((a, b) => a.off.CompareTo(b.off));
        var had = new HashSet<CityPlot>(plan.plots);
        int laid = 0;
        foreach (var (s, t, _) in near)
            foreach (int side in new[] { 1, -1 })
                if (had0 + laid < YardHomes) laid += w.FrontAlong(s, side, _ => house, frontage, depth, YardHomes - had0 - laid, Mathf.Max(0f, t - YardRowAlong), t + YardRowAlong);
        if (laid == 0 && reach > YardRowReach && !w.afloat)
        {
            var lane = YardLane(w, yard);
            foreach (var s in lane)
            {
                float t = AlongTo(s.way, CityYard.Head(yard), out _);
                foreach (int side in new[] { 1, -1 })
                    if (had0 + laid < YardHomes) laid += w.FrontAlong(s, side, _ => house, frontage, depth, YardHomes - had0 - laid, Mathf.Max(0f, t - YardRowAlong), t + YardRowAlong);
            }
            if (laid == 0)
                foreach (var s in lane) w.Take(s);
            else if (lane.Count > 0)
            {
                float metres = 0f;
                foreach (var x in lane) metres += x.Length;
                plan.gave.Add($"a lane of {metres:0} m across the head of the {yard.type.name} for its homes");
            }
        }
        foreach (var p in plan.plots)
            if (!had.Contains(p) && p.type == house) p.byYard = true;
        if (laid > 0) plan.gave.Add($"{laid} houses by the {yard.type.name} for its shipwrights{(reach > YardRowReach ? $" within {reach:0} m" : "")}");
        return laid;
    }

    static void NearestToTheYard(CityWork w, BuildingType house)
    {
        var plan = w.plan;
        if (plan.shipyard == null) return;
        var head = CityYard.Head(plan.shipyard);
        var homes = plan.plots.FindAll(p => p.type == house && !p.byYard && (p.at - head).magnitude <= YardNearest);
        int have = plan.plots.FindAll(p => p.byYard && p.type == house).Count, took = 0;
        homes.Sort((a, b) => (a.at - head).sqrMagnitude.CompareTo((b.at - head).sqrMagnitude));
        for (int k = 0; k < homes.Count && have + took < YardHomes; k++, took++) homes[k].byYard = true;
        if (took > 0) plan.gave.Add($"{took} houses within {YardNearest:0} m of the {plan.shipyard.type.name}'s head kept for its shipwrights");
    }

    static List<CityStreet> YardLane(CityWork w, CityPlot yard)
    {
        var along = Perp(yard.front);
        var mid = CityYard.Head(yard) + yard.front * (w.Rules.laneHalf + CityWork.StreetClearOf + CityPlans.PlotGap);
        var line = new List<Vector2>();
        for (float t = -YardRowAlong; t <= YardRowAlong + 0.01f; t += YardLaneStep) line.Add(mid + along * t);
        return w.Street(line, CityStreetKind.Lane, RoadRank.Lane, null, p => w.H(p) >= YardLaneLowest);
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
        order.Sort((a, b) => (Mid(a) - plan.market).sqrMagnitude.CompareTo((Mid(b) - plan.market).sqrMagnitude));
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
                        foreach (var made in w.Street(Offset(s.way, side * back), w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, RoadRank.Lane))
                            laid += made.Length;
                }
            var backs = plan.streets.GetRange(before, plan.streets.Count - before);
            int mid = plan.streets.Count;
            float sideLaid = SideStreets(w);
            JoinEnds(w);
            plan.rungs += Rungs(w, false, null, before);
            var fresh = plan.streets.GetRange(before, plan.streets.Count - before).FindAll(x => plan.streets.Contains(x) && w.serves(x));
            fresh.Sort((a, b) => (Mid(a) - plan.market).sqrMagnitude.CompareTo((Mid(b) - plan.market).sqrMagnitude));
            int n = Along(fresh, narrow, shallow, !FaceBound(theme));
            placed += n;
            if (n > 0) plan.gave.Add($"round {round + 1}: {n} houses in a second row on {laid:0} m of back lanes and on {sideLaid:0} m of new minor streets ({plan.streets.Count - mid} pieces with their joins)");
            order = new List<CityStreet>(plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && w.serves(s)));
            order.Sort((a, b) => (Mid(a) - plan.market).sqrMagnitude.CompareTo((Mid(b) - plan.market).sqrMagnitude));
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
                if (!w.Inside(p) || (p - plan.market).magnitude > MarketWalk - FillEvery || w.State(p) != CityWork.Free || !w.Land(p, CityPlans.PlotLowest + 0.5f)) continue;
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
        var b = Perp(a);
        int lines = Mathf.CeilToInt(plan.radius / GridEvery);
        float size = GridEvery - 2f * w.Rules.minorHalf - 2f * CityPlans.StreetClear - 2f * CityPlans.PlotGap;
        float half = (size - CityPlans.PlotGap) * 0.5f;
        var cells = new List<Vector2>();
        for (int i = -lines; i <= lines; i++)
            for (int j = -lines; j <= lines; j++) cells.Add(plan.market + a * ((i + 0.5f) * GridEvery) + b * ((j + 0.5f) * GridEvery));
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
            foreach (var g in new[] { f, Perp(f) })
                foreach (int s in new[] { 1, -1 })
                {
                    if (placed >= want || got >= 2) continue;
                    var put = w.Put(house, c + g * (s * (half + CityPlans.PlotGap) * 0.5f), g * s, size, half);
                    if (put == null) continue;
                    if (!Fronts(plan, put))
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
                if (put != null && Fronts(plan, put))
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
        var a = End(s, true);
        var b = End(s, false);
        var along = (b - a).normalized;
        var toHead = w.headward;
        return Vector2.Dot(Perp(along), toHead) >= 0f ? 1 : -1;
    }

    public static Vector2 Mid(CityStreet s)
    {
        var p = s.way.points[s.way.points.Count / 2];
        return new Vector2(p.x, p.z);
    }

    public static float Upwind(CityPlan plan, Vector2 p) => Vector2.Dot(p - plan.centre, plan.wind);

    static void Rank(CityWork w)
    {
        var plan = w.plan;
        var theme = w.theme;
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House);
        if (homes.Count == 0) return;
        var foul = plan.plots.FindAll(p => p.type.smoky);
        var loud = plan.plots.FindAll(p => p.type.noisy || p.type.smoky);
        bool byHeight = theme.zoneBy == ZoneBy.Height;
        float line = float.MinValue;
        foreach (var f in foul) line = Mathf.Max(line, byHeight ? f.floor : Upwind(plan, f.at));
        homes.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
        int poor = Mathf.Min(plan.poorWanted, homes.Count / 3);
        var poorType = theme.Of(BuildingRole.PoorHouse);
        var poorest = TownCore.InPlay(plan) ? TownCore.RowsLast(homes) : homes;
        for (int k = 0; k < poor; k++)
        {
            poorest[k].type = poorType;
            poorest[k].standing = Standing.Low;
        }
        int high = Mathf.RoundToInt(homes.Count * HighShare);
        for (int k = homes.Count - 1, made = 0; k >= 0 && made < high; k--)
        {
            var p = homes[k];
            if (p.type == poorType) continue;
            float mine = byHeight ? p.floor : Upwind(plan, p.at);
            if (mine <= line + (byHeight ? 1f : 10f)) continue;
            bool quiet = true;
            foreach (var l in loud) quiet &= (l.at - p.at).magnitude >= QuietApart;
            if (!quiet) continue;
            p.standing = Standing.High;
            made++;
        }
    }

    static float PoorScore(CityPlan plan, CityPlot p) => plan.theme.zoneBy == ZoneBy.Height ? p.floor : Upwind(plan, p.at) / Mathf.Max(plan.radius, 1f) * 10f + p.floor * 0.3f;

    static void Shops(CityWork w)
    {
        var plan = w.plan;
        var shops = w.theme.All(BuildingRole.Shop);
        var homes = plan.plots.FindAll(p => p.type.role == BuildingRole.House && p.standing == Standing.Middle);
        var inn = shops.Find(s => s.name == "inn");
        if (inn != null)
        {
            homes.Sort((a, b) => (a.at - plan.quay).sqrMagnitude.CompareTo((b.at - plan.quay).sqrMagnitude));
            CityPlot put = null;
            bool spareStore = plan.Count(BuildingRole.Store) > 1;
            var near = plan.plots.FindAll(p => !p.row && (p.type.role == BuildingRole.House || spareStore && p.type.role == BuildingRole.Store) && (p.at - plan.quay).magnitude <= InnFromQuay);
            if (near.Count == 0) near = plan.plots.FindAll(p => !p.row && p.type.role == BuildingRole.PoorHouse && (p.at - plan.quay).magnitude <= InnFromQuay);
            near.Sort((a, b) => (a.at - plan.quay).sqrMagnitude.CompareTo((b.at - plan.quay).sqrMagnitude));
            if (near.Count > 0)
            {
                put = near[0];
                if (put.type.role == BuildingRole.PoorHouse)
                {
                    var middle = homes.FindAll(p => p != put);
                    middle.Sort((a, b) => PoorScore(plan, a).CompareTo(PoorScore(plan, b)));
                    if (middle.Count > 0)
                    {
                        middle[0].type = put.type;
                        middle[0].standing = Standing.Low;
                        homes.Remove(middle[0]);
                    }
                }
                put.type = inn;
                put.standing = Standing.Middle;
                homes.Remove(put);
            }
            else put = w.PlaceNear(inn, plan.quay, null, InnFromQuay, p => (p.at - plan.quay).magnitude <= InnFromQuay);
            if (put != null) put.name = w.Name(30, inn.word, true);
            shops.Remove(inn);
        }
        homes.Sort((a, b) => (a.at - plan.market).sqrMagnitude.CompareTo((b.at - plan.market).sqrMagnitude));
        for (int k = 0; k < Mathf.Min(shops.Count, Mathf.Min(CityPlans.MostShops, homes.Count)); k++)
        {
            homes[k].type = shops[k];
            homes[k].name = w.Name(31 + k, shops[k].word, true);
        }
        foreach (var p in plan.plots)
        {
            if (p.type.role == BuildingRole.Shop) p.sign = p.type.sign;
            p.zone = p.type.zone;
        }
    }

    public static int WorkshopsWanted(CityPlan plan) => plan.theme.Of(BuildingRole.Works) != null && System.Array.Exists(plan.theme.buildings, b => b.workshop) ? plan.housesWanted / HousesAWorkshop : 0;

    static void QuayLandings(CityWork w)
    {
        var plan = w.plan;
        var by = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var q in s.way.points)
            {
                var p = new Vector2(q.x, q.z);
                if (!w.Inside(p, 1f) || (p - plan.quay).magnitude > LandingFromQuayMost) continue;
                if (w.afloat ? (p - plan.market).magnitude < HulkOuter * plan.radius : w.H(p) < 0f) continue;
                if (ByWater(w, p)) by.Add(p);
            }
        }
        by.Sort((a, b) => (a - plan.quay).sqrMagnitude.CompareTo((b - plan.quay).sqrMagnitude));
        foreach (var p in by)
        {
            if (plan.quayLandings.Count >= LandingsMost) break;
            if ((p - plan.quay).magnitude < LandingApart || plan.quayLandings.Exists(l => (l - p).magnitude < LandingApart)) continue;
            plan.quayLandings.Add(p);
        }
    }

    public static Vector2 Seaward(CityWork w, Vector2 p)
    {
        for (float r = 4f; r <= LandingWater * 2f; r += 4f)
            for (int k = 0; k < 16; k++)
            {
                var d = IslandShape.Compass(k * 22.5f);
                if (w.H(p + d * r) < 0f) return d;
            }
        return w.plan.seaward;
    }

    static bool ByWater(CityWork w, Vector2 p)
    {
        for (int k = 0; k < 8; k++)
        {
            var d = IslandShape.Compass(k * 45f);
            if (w.afloat ? !w.plan.plots.Exists(x => (x.at - (p + d * LandingWater)).magnitude < Mathf.Max(x.width, x.depth) * 0.5f) && w.H(p + d * LandingWater) < 0f : w.H(p + d * LandingWater) < 0f) return true;
        }
        return false;
    }

    static void Workshops(CityWork w)
    {
        var plan = w.plan;
        var type = System.Array.Find(w.theme.buildings, b => b.workshop);
        if (type == null) return;
        int want = WorkshopsWanted(plan);
        var places = new List<Vector2> { plan.market, plan.quay };
        places.AddRange(plan.quayLandings);
        foreach (var p in plan.plots)
            if (p.type.role == BuildingRole.Works || p.type.role == BuildingRole.Shop || p.type.role == BuildingRole.Store || p.type.role == BuildingRole.Shipyard || p.type.role == BuildingRole.Great)
                places.Add(p.at);
        var homes = plan.plots.FindAll(p => p.type.zone == CityZone.Dwelling);
        var spots = new List<(CityStreet s, int side, float t, Vector2 at)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || w.serves != null && !w.serves(s)) continue;
            for (float t = AlongEvery * 0.5f; t < s.Length; t += AlongEvery)
            {
                var p = Along(s.way, t, out _);
                if ((p - plan.market).magnitude > MarketWalk || !homes.Exists(h => (h.at - p).magnitude <= WorkshopAmong)) continue;
                foreach (int side in new[] { -1, 1 }) spots.Add((s, side, t, p));
            }
        }
        var near = new float[spots.Count];
        for (int k = 0; k < spots.Count; k++)
        {
            near[k] = float.PositiveInfinity;
            foreach (var q in places) near[k] = Mathf.Min(near[k], (spots[k].at - q).sqrMagnitude);
        }
        float frontage = type.width + 2f, depth = type.depth + 4f;
        int made = 0;
        var singles = new List<(CityStreet s, int side, float t)>();
        foreach (int least in new[] { WorkshopRow, 1 })
        {
            var dead = new bool[spots.Count];
            while (made < want)
            {
                int pick = -1;
                for (int k = 0; k < spots.Count; k++)
                    if (!dead[k] && (pick < 0 || near[k] > near[pick])) pick = k;
                if (pick < 0 || near[pick] < WorkshopApart * WorkshopApart) break;
                dead[pick] = true;
                var (s, side, t, _) = spots[pick];
                var row = Row(w, type, s, side, t, frontage, depth, Mathf.Min(WorkshopRow, want - made), Mathf.Min(least, want - made), false, out float rowAt);
                if (row.Count == 0) continue;
                if (row.Count == 1) singles.Add((s, side, rowAt));
                foreach (var put in row)
                {
                    put.zone = type.zone;
                    put.standing = Standing.Middle;
                    for (int k = 0; k < spots.Count; k++) near[k] = Mathf.Min(near[k], (spots[k].at - put.at).sqrMagnitude);
                }
                made += row.Count;
            }
        }
        if (made < want && !InARow(plan)) RowOnAHouse(w, type, singles, frontage, depth);
    }

    public static bool InARow(CityPlan plan)
    {
        var shops = plan.plots.FindAll(p => p.type.workshop);
        return shops.Exists(p => shops.Exists(q => q != p && (q.at - p.at).magnitude <= p.width + CityPlans.PlotGap + RowSlack[RowSlack.Length - 1] + 0.5f));
    }

    public static bool RowMate(CityPlan plan, CityPlot p) => plan.plots.Exists(q => q != p && q.type.workshop && (q.at - p.at).magnitude <= p.width + CityPlans.PlotGap + RowSlack[RowSlack.Length - 1] + 0.5f);

    static void RowOnAHouse(CityWork w, BuildingType type, List<(CityStreet s, int side, float t)> singles, float frontage, float depth)
    {
        foreach (var (s, side, t) in singles)
        {
            var row = Row(w, type, s, side, t, frontage, depth, 1, 1, true, out _);
            if (row.Count == 0) continue;
            row[0].zone = type.zone;
            row[0].standing = Standing.Middle;
            w.plan.gave.Add("a house's plot given to a workshop beside another, so they stand in a row");
            return;
        }
    }

    static List<CityPlot> Row(CityWork w, BuildingType type, CityStreet s, int side, float t, float frontage, float depth, int most, int least, bool onAHouse, out float rowAt)
    {
        var row = new List<CityPlot>();
        rowAt = t;
        float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap;
        CityPlot Try(float at, bool among = false)
        {
            if (at < frontage * 0.5f || at > s.Length - frontage * 0.5f) return null;
            var p = Along(s.way, at, out var dir);
            var normal = Perp(dir) * side;
            foreach (float d in new[] { depth, Mathf.Min(depth, Mathf.Max(type.depth + CityPlans.PlotGap, depth * 0.6f)) })
            {
                var at2 = p + normal * (half + d * 0.5f);
                var taken = onAHouse ? w.plan.plots.FindAll(h => h.type.role == BuildingRole.House && (h.at - at2).magnitude <= frontage) : null;
                if (onAHouse && taken.Count != 1) continue;
                if (onAHouse) w.Unplace(taken[0]);
                var put = w.Put(type, at2, -normal, frontage - CityPlans.PlotGap, d);
                if (put == null)
                {
                    if (onAHouse) w.PutBack(taken[0]);
                    continue;
                }
                if (!among || w.plan.plots.Exists(h => h.type.zone == CityZone.Dwelling && (h.at - put.at).magnitude <= WorkshopAmong)) return put;
                w.Unplace(put);
                if (onAHouse) w.PutBack(taken[0]);
            }
            return null;
        }
        if (onAHouse)
        {
            foreach (float e in RowSlack)
                foreach (float dir in new[] { 1f, -1f })
                {
                    var put = Try(t + dir * (frontage + e));
                    if (put == null) continue;
                    row.Add(put);
                    return row;
                }
            return row;
        }
        CityPlot first = null;
        foreach (float off in RowSearch)
        {
            first = Try(t + off, true);
            if (first == null) continue;
            t += off;
            break;
        }
        if (first == null) return row;
        rowAt = t;
        row.Add(first);
        float right = t, left = t;
        while (row.Count < most)
        {
            CityPlot put = null;
            foreach (float e in RowSlack)
            {
                if ((put = Try(right + frontage + e)) != null)
                {
                    right += frontage + e;
                    break;
                }
                if ((put = Try(left - frontage - e)) != null)
                {
                    left -= frontage + e;
                    break;
                }
            }
            if (put == null) break;
            row.Add(put);
        }
        if (row.Count >= least) return row;
        foreach (var p in row) w.Unplace(p);
        row.Clear();
        return row;
    }

    static int Fronting(CityWork w, int tries = 1)
    {
        var blocked = w.blocked;
        w.blocked = null;
        int lanes = Footpaths(w, tries);
        w.blocked = blocked;
        return lanes;
    }

    static int Footpaths(CityWork w, int tries)
    {
        var plan = w.plan;
        int lanes = 0;
        var drop = new List<CityPlot>();
        foreach (var p in plan.plots)
        {
            var front = p.at + p.front * (p.depth * 0.5f);
            if (p.type.floating || Fronts(plan, p)) continue;
            var targets = tries > 1 ? NearestOfEachStreet(plan, front, tries) : new List<Vector2> { w.NearestStreet(front) };
            foreach (var to in targets)
            {
                var line = CityWork.Line(front + p.front * (tries > 1 ? w.Rules.laneHalf + CityPlans.Cell + 0.5f : 0.5f), to);
                bool clear = line.Count >= 2;
                foreach (var q in line)
                    if ((q - front).magnitude > 3f && (w.State(q) == CityWork.Plot || !w.Land(q))) clear = false;
                if (tries > 1 && clear)
                    for (int k = 1; k < line.Count && clear; k++)
                        for (float f = 0f; f <= 1f && clear; f += CityPlans.Cell / Mathf.Max((line[k] - line[k - 1]).magnitude, CityPlans.Cell))
                        {
                            var q = Vector2.Lerp(line[k - 1], line[k], f);
                            if ((q - to).magnitude > w.Rules.laneHalf + CityPlans.Cell && plan.streets.Exists(o => o.kind != CityStreetKind.Bridge && o.way.Nearest(q, out _) <= o.way.halfWidth + w.Rules.laneHalf)) clear = false;
                        }
                if (clear && w.Lay(line, CityStreetKind.Lane, RoadRank.Lane, null) != null) lanes++;
                if (Fronts(plan, p)) break;
            }
            if (!Fronts(plan, p) && tries == 1) drop.Add(p);
        }
        foreach (var p in drop) plan.plots.Remove(p);
        if (plan.great != null && !plan.plots.Contains(plan.great)) plan.great = null;
        if (plan.shipyard != null && !plan.plots.Contains(plan.shipyard)) plan.shipyard = null;
        return lanes;
    }

    static void MovedToAStreet(CityWork w) => Moved(w, p => !Fronts(w.plan, p), "a street, its own taken by a join");

    static void Moved(CityWork w, System.Func<CityPlot, bool> off, string to, bool orLeft = false)
    {
        var plan = w.plan;
        foreach (var p in plan.plots.ToArray())
        {
            if (p.type.floating || p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse || p == plan.great || p == plan.shipyard || !off(p)) continue;
            int at = plan.plots.IndexOf(p);
            w.Unplace(p);
            bool walled = plan.wall != null && plan.wall.Stands;
            bool inside = !walled || plan.wall.Inside(p.at) || CityWalls.Crowds(plan.wall, p);
            bool Fit(CityPlot q, bool within) => Fronts(plan, q) && !off(q) && !CityYard.OverWater(w.shape, plan, q) && (!walled || !CityWalls.Crowds(plan.wall, q) && plan.wall.Inside(q.at) == within);
            var put = NearAStreet(w, p, q => Fit(q, inside && !(walled && plan.wall.outside.Contains(p))));
            if (put == null && walled)
            {
                put = NearAStreet(w, p, q => Fit(q, false));
                if (put != null) plan.wall.outside.Add(put);
            }
            if (put == null && orLeft)
            {
                plan.absent.Add($"{p.type.name}: no ground in the city fits it off the wall's line");
                continue;
            }
            if (put == null)
            {
                w.MarkPlot(p);
                plan.plots.Insert(at, p);
                continue;
            }
            put.zone = p.zone;
            put.standing = p.standing;
            put.quarter = p.quarter;
            put.name = p.name;
            put.sign = p.sign;
            plan.gave.Add($"a {p.type.name} moved to {to}");
        }
    }

    static CityPlot NearAStreet(CityWork w, CityPlot was, System.Func<CityPlot, bool> ok)
    {
        var near = w.PlaceNear(was.type, was.at, null, MoveMost, ok);
        if (near != null) return near;
        int rings = Mathf.CeilToInt(MoveMost / MoveStep);
        for (int r = 0; r <= rings; r++)
        {
            int around = r == 0 ? 1 : Mathf.Max(6, r * 6);
            for (int k = 0; k < around; k++)
            {
                float a = (k + 0.5f * (r % 2)) * Mathf.PI * 2f / around;
                var at = was.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (r * MoveStep);
                var back = was.at - at;
                foreach (var toward in new[] { w.NearestStreet(at) - at, back, new Vector2(-back.y, back.x) })
                {
                    if (toward.sqrMagnitude < 1e-3f) continue;
                    var p = new CityPlot { type = was.type, at = at, front = toward.normalized, width = was.type.width + CityPlans.NearPad, depth = was.type.depth + CityPlans.NearPad };
                    if ((p.at - w.plan.market).magnitude > MarketWalk || !w.Fits(p) || !ok(p)) continue;
                    w.MarkPlot(p);
                    w.plan.plots.Add(p);
                    return p;
                }
            }
        }
        return null;
    }

    static List<Vector2> NearestOfEachStreet(CityPlan plan, Vector2 at, int most)
    {
        var found = new List<(float d, Vector2 p)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2 || s.Length < CityPlans.LeastStreet) continue;
            var pts = s.way.points;
            var best = Vector2.zero;
            float near = float.MaxValue;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var ab = new Vector2(pts[k].x, pts[k].z) - a;
                float t = Vector2.Dot(at - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f);
                if (t <= 0f || t >= 1f) continue;
                var q = a + ab * t;
                float d = (q - at).sqrMagnitude;
                if (d < near)
                {
                    near = d;
                    best = q;
                }
            }
            if (near <= FrontingMost * FrontingMost)
            {
                var edge = best + (at - best).normalized * (s.way.halfWidth + CityPlans.Cell);
                found.Add((near, (at - best).sqrMagnitude > s.way.halfWidth * s.way.halfWidth ? edge : best));
            }
            foreach (bool last in new[] { false, true })
            {
                var e = pts[last ? pts.Count - 1 : 0];
                var o = pts[last ? pts.Count - 2 : 1];
                var end = new Vector2(e.x, e.z);
                var outward = (end - new Vector2(o.x, o.z)).normalized;
                float d = (end - at).sqrMagnitude;
                if (d <= FrontingMost * FrontingMost && Vector2.Angle(outward, at - end) <= EndOnLeast) found.Add((d, end + outward * CityPlans.Cell));
            }
        }
        found.Sort((a, b) => a.d.CompareTo(b.d));
        return found.GetRange(0, Mathf.Min(most, found.Count)).ConvertAll(f => f.p);
    }

    static bool Walkable(CityWork w, Vector2 p, bool cliffs)
    {
        if (w.State(p) == CityWork.Plot) return false;
        float h = w.H(p, out bool lake);
        if (w.afloat) return !lake;
        if (h < -CityPlans.WaterfrontDeep && !lake) return false;
        return cliffs || w.shape.GroundAt(p) != IslandGround.Cliff;
    }

    static bool Clear(CityWork w, List<Vector2> line, bool cliffs)
    {
        foreach (var p in line)
            if (!Walkable(w, p, cliffs)) return false;
        return true;
    }

    static CityStreet Join(CityWork w, Vector2 from, Vector2 to, bool cliffs)
    {
        var line = CityWork.Line(from, to);
        if (line.Count < 2 || !Clear(w, line, cliffs)) return null;
        var way = WayFinder.Along(w.shape.Height, line, WayOf(RoadRank.Lane));
        way.halfWidth = w.Rules.laneHalf;
        way.laid = true;
        way.Seal();
        if (w.Blocked(way)) return null;
        var s = new CityStreet { kind = w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, rank = RoadRank.Lane, way = way };
        if (w.afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        w.Add(s);
        return s;
    }

    public static int Knit(CityWork w, bool dropLoose, BuildingType house = null)
    {
        var plan = w.plan;
        int laid = 0;
        var given = new HashSet<CityStreet>();
        for (int round = 0; round < MostKnits; round++)
        {
            var net = new CityNetwork(plan);
            var apart = net.PiecesApart().FindAll(q => !given.Contains(net.StreetsOf(q)[0]));
            if (apart.Count == 0) break;
            bool any = false;
            var near = new List<int>();
            foreach (int q in apart)
            {
                var pairs = net.Closest(q, KnitTries, KnitApart);
                if (pairs.Count > 0 && pairs[0].d <= KnitReach) near.Add(q);
                foreach (bool cliffs in new[] { false, true })
                {
                    foreach (var (d, from, to) in pairs)
                    {
                        if (d > KnitReach) break;
                        var dir = (to - from).sqrMagnitude > 1e-3f ? (to - from).normalized : Vector2.up;
                        if (Through(w, from - dir * 0.5f, to + dir * 0.5f, cliffs, house) == null) continue;
                        laid++;
                        any = true;
                        break;
                    }
                    if (any) break;
                }
                if (any) break;
            }
            if (!any)
                foreach (int q in near)
                {
                    if (Around(w, net, q) != null)
                    {
                        laid++;
                        any = true;
                        break;
                    }
                    given.Add(net.StreetsOf(q)[0]);
                }
            if (any) continue;
            if (!dropLoose) break;
            foreach (int q in apart)
                foreach (var st in net.StreetsOf(q))
                    if (!st.island && !plan.plots.Exists(x => FrontsOnly(plan, x, st)))
                    {
                        plan.streets.Remove(st);
                        plan.dropped += st.Length;
                    }
            break;
        }
        return laid;
    }

    static CityStreet Around(CityWork w, CityNetwork net, int which)
    {
        var from = new List<Vector2>();
        for (int k = 1; k < net.nodes.Count; k++)
            if (net.piece[k] == which) from.Add(net.nodes[k]);
        bool Roomy(Vector2 p)
        {
            if (!Walkable(w, p, false)) return false;
            for (int k = 0; k < 8; k++)
                if (w.State(p + IslandShape.Compass(k * 45f) * (w.Rules.laneHalf + CityPlans.StreetClear + 0.5f)) == CityWork.Plot) return false;
            return w.Inside(p, 1.6f);
        }
        bool Goal(Vector2 p)
        {
            int m = net.Nearest(p);
            return m >= 0 && net.Joined(m) && (net.nodes[m] - p).magnitude <= CityLayouts.JoinWithin;
        }
        var path = w.Route(from, Goal, Roomy, AroundCells);
        if (path == null || path.Count < 2) return null;
        var line = new List<Vector2> { path[0] };
        int at = 0;
        while (at < path.Count - 1)
        {
            int next = path.Count - 1;
            while (next > at + 1 && !Clear(w, CityWork.Line(path[at], path[next]), false)) next--;
            var seg = CityWork.Line(path[at], path[next]);
            for (int k = 1; k < seg.Count; k++) line.Add(seg[k]);
            at = next;
        }
        var way = WayFinder.Along(w.shape.Height, line, WayOf(RoadRank.Lane));
        way.halfWidth = w.Rules.laneHalf;
        way.laid = true;
        way.Seal();
        if (w.afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        if (w.Blocked(way)) return null;
        var s = new CityStreet { kind = w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, rank = RoadRank.Lane, way = way };
        w.Add(s);
        return s;
    }

    static bool FrontsOnly(CityPlan plan, CityPlot p, CityStreet st)
    {
        var front = p.at + p.front * (p.depth * 0.5f);
        if (st.way.Nearest(front, out _) > st.way.halfWidth + FrontWithin) return false;
        foreach (var o in plan.streets)
            if (o != st && o.way.Nearest(front, out _) <= o.way.halfWidth + FrontWithin) return false;
        return true;
    }

    static List<CityPlot> InTheWay(CityPlan plan, List<Vector2> line)
    {
        var found = new List<CityPlot>();
        float pad = plan.Rules.laneHalf + CityPlans.StreetClear + CityPlans.Cell;
        foreach (var p in plan.plots)
        {
            foreach (var q in line)
            {
                var d = q - p.at;
                if (Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f + pad && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f + pad)
                {
                    found.Add(p);
                    break;
                }
            }
        }
        return found;
    }

    static CityStreet Through(CityWork w, Vector2 from, Vector2 to, bool cliffs, BuildingType house)
    {
        var made = Join(w, from, to, cliffs);
        if (made != null || house == null) return made;
        var plan = w.plan;
        var line = CityWork.Line(from, to);
        var away = InTheWay(plan, line);
        if (away.Count == 0 || away.Count > (house.forms != null ? HouseForms.RungMostHouses : RungMostHouses) || house.forms != null && !HouseForms.Spared(plan, away) || away.Exists(x => x.type != house || x == plan.great || x == plan.shipyard || x.byYard || x.row)) return null;
        foreach (var x in away) w.Unplace(x);
        made = Join(w, from, to, cliffs);
        if (made != null)
        {
            int got = 0;
            foreach (int side in new[] { 1, -1 })
                got += w.FrontAlong(made, side, _ => house, w.narrow, w.shallow, away.Count - got);
            var elsewhere = house.forms != null && got + w.spare < away.Count ? HouseForms.Elsewhere(w, made, house, away.Count - got - w.spare) : new List<CityPlot>();
            got += elsewhere.Count;
            if (got + w.spare >= away.Count)
            {
                w.spare += got - away.Count;
                return made;
            }
            foreach (var x in elsewhere) w.Unplace(x);
            foreach (var x in w.plan.plots.FindAll(x => x.type == house && FrontsOnly(w.plan, x, made))) w.Unplace(x);
            w.Take(made);
        }
        foreach (var x in away) w.PutBack(x);
        return null;
    }

    public static int Rungs(CityWork w, bool cliffs, BuildingType house = null, int since = 0, float detour = RungDetour)
    {
        var plan = w.plan;
        var net = new CityNetwork(plan);
        var laid = new List<(Vector2 a, Vector2 b)>();
        int made = 0;
        var fresh = since > 0 ? plan.streets.GetRange(since, plan.streets.Count - since) : null;
        var order = new List<CityStreet>(net.streets.FindAll(x => fresh == null || fresh.Contains(x)));
        order.Sort((a, b) => (Mid(a) - plan.market).sqrMagnitude.CompareTo((Mid(b) - plan.market).sqrMagnitude));
        foreach (var s in order)
        {
            if (s.kind == CityStreetKind.Bridge || s.rank == RoadRank.Major && s.kind != CityStreetKind.Spine || s.Length < RungEvery) continue;
            for (float t = RungEvery * 0.5f; t < s.Length - RungEvery * 0.25f && made < MostRungs; t += RungStep)
            {
                var p = Along(s.way, t, out var dir);
                if (!w.Inside(p, 1.05f)) continue;
                int at = net.Nearest(p);
                foreach (int side in new[] { -1, 1 })
                {
                    var n = Perp(dir) * side;
                    var start = p + n * (s.way.halfWidth + CityPlans.StreetClear);
                    Vector2? hit = null;
                    for (float r = CityPlans.Cell; r <= RungReach; r += CityPlans.Cell)
                    {
                        var q = start + n * r;
                        if (!w.Inside(q, 1.05f) || house == null && !Walkable(w, q, cliffs) || house != null && !Walkable(w, q, cliffs) && w.State(q) != CityWork.Plot || w.State(q) == CityWork.Kept) break;
                        if (w.State(q) != CityWork.Road) continue;
                        int m = net.Nearest(q);
                        if (m < 0 || net.streetOf[m] == s || (net.nodes[m] - q).magnitude > w.Rules.majorHalf + 2f) continue;
                        hit = q;
                        break;
                    }
                    if (!hit.HasValue) continue;
                    var h = hit.Value;
                    if (laid.Exists(r => (p - r.a).magnitude < RungApart && (h - r.b).magnitude < RungApart || (p - r.b).magnitude < RungApart && (h - r.a).magnitude < RungApart)) continue;
                    float straight = (hit.Value - p).magnitude;
                    int to = net.Nearest(hit.Value);
                    if (net.Walk(at, to, straight * detour + RungSlack) <= straight * detour + RungSlack) continue;
                    var made2 = Through(w, start - n * 1f, hit.Value + n * 1f, cliffs, house);
                    if (made2 == null) continue;
                    laid.Add((p, hit.Value));
                    made++;
                }
            }
        }
        return made;
    }

    public static void NameAll(CityWork w)
    {
        var plan = w.plan;
        int salt = 600;
        var order = new List<CityStreet>(plan.streets);
        order.Sort((a, b) => b.Length.CompareTo(a.Length));
        foreach (var s in order)
        {
            if (s.name != null || s.Length < NameLeast) continue;
            s.name = w.Name(salt++, Word(w, s));
        }
        foreach (var s in order)
        {
            if (s.name != null) continue;
            CityStreet best = null;
            foreach (var o in plan.streets)
                if (o != s && o.name != null && !o.borrowed && (best == null || o.Length > best.Length) && (o.way.Nearest(End(s, true), out _) <= o.way.halfWidth + s.way.halfWidth + JoinWithin || o.way.Nearest(End(s, false), out _) <= o.way.halfWidth + s.way.halfWidth + JoinWithin)) best = o;
            if (best != null)
            {
                s.name = best.name;
                s.borrowed = true;
            }
            else s.name = w.Name(salt++, Word(w, s));
        }
    }

    static string Word(CityWork w, CityStreet s) => s.kind switch
    {
        CityStreetKind.Main => s.rank == RoadRank.Major ? "Street" : "Way",
        CityStreetKind.Street => "Street",
        CityStreetKind.Lane => "Lane",
        CityStreetKind.Stair => "Stair",
        CityStreetKind.Dike => "Dike",
        CityStreetKind.Spine => "Spine",
        CityStreetKind.Rib => "Rib",
        CityStreetKind.Girth => "Girth",
        CityStreetKind.Walkway => w.afloat ? "Gangway" : "Walk",
        CityStreetKind.Bridge => "Bridge",
        CityStreetKind.Gallery => "Gallery",
        _ => "Terrace",
    };

    public static bool Signed(CityStreet s) => s.rank != RoadRank.Lane;

    public static List<CityStreet> UnnamedFronted(CityPlan plan)
    {
        var found = new List<CityStreet>();
        foreach (var p in plan.plots)
        {
            if (p.type.zone != CityZone.Dwelling) continue;
            var door = CityNetwork.Door(p);
            foreach (var s in plan.streets)
                if (s.name == null && s.kind != CityStreetKind.Bridge && !found.Contains(s) && s.way.Nearest(door, out _) <= s.way.halfWidth + FrontWithin) found.Add(s);
        }
        return found;
    }

    public static bool Fronts(CityPlan plan, CityPlot p) => FrontsRank(plan, p, RoadRank.Lane);

    public static bool FrontsRank(CityPlan plan, CityPlot p, RoadRank most)
    {
        var front = p.at + p.front * (p.depth * 0.5f);
        foreach (var s in plan.streets)
            if (s.rank <= most && s.way.Nearest(front, out _) <= s.way.halfWidth + FrontWithin) return true;
        return CitySquares.Fronts(plan, front, most);
    }

    static Vector2 NearestMajor(CityPlan plan, Vector2 at)
    {
        var best = plan.market;
        float most = float.MaxValue;
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major) continue;
            foreach (var p in s.way.points)
            {
                float d = (new Vector2(p.x, p.z) - at).sqrMagnitude;
                if (d < most)
                {
                    most = d;
                    best = new Vector2(p.x, p.z);
                }
            }
        }
        return best;
    }

    static void Quarters(CityWork w)
    {
        var plan = w.plan;
        var words = w.theme.quarterWords;
        Vector2 Mean(System.Predicate<CityPlot> which, Vector2 none)
        {
            var sum = Vector2.zero;
            int n = 0;
            foreach (var p in plan.plots)
                if (which(p))
                {
                    sum += p.at;
                    n++;
                }
            return n == 0 ? none : sum / n;
        }
        plan.quarters.Add(new CityQuarter { kind = "market", at = plan.market, name = w.Name(40, words[0]) });
        plan.quarters.Add(new CityQuarter { kind = "harbour", at = plan.quay, name = w.Name(41, words[1]) });
        plan.quarters.Add(new CityQuarter { kind = "poor", at = Mean(p => p.standing == Standing.Low, plan.quay), name = w.Name(42, words[2]) });
        plan.quarters.Add(new CityQuarter { kind = "high", at = Mean(p => p.standing == Standing.High, plan.centre), name = w.Name(43, words[3]) });
        plan.quarters.Add(new CityQuarter { kind = "works", at = Mean(p => p.type.zone == CityZone.Craft, plan.centre), name = w.Name(44, words[4]) });
        plan.quarters.Add(new CityQuarter { kind = "fields", at = plan.centre - (plan.quay - plan.centre).normalized * plan.radius * 0.8f, name = w.Name(45, words[5]) });
        foreach (var p in plan.plots)
        {
            CityQuarter best = null;
            foreach (var q in plan.quarters)
                if (best == null || (q.at - p.at).sqrMagnitude < (best.at - p.at).sqrMagnitude) best = q;
            p.quarter = best.name;
        }
        foreach (var p in plan.open) p.quarter = QuarterOf(plan, p.at);
        foreach (var a in plan.areas)
            if (a.kind == CityOpen.Green) a.quarter = QuarterOf(plan, a.at);
    }

    static string QuarterOf(CityPlan plan, Vector2 at)
    {
        CityQuarter best = null;
        foreach (var q in plan.quarters)
            if (best == null || (q.at - at).sqrMagnitude < (best.at - at).sqrMagnitude) best = q;
        return best?.name;
    }

    static void Furnish(CityWork w)
    {
        var plan = w.plan;
        void Put(string kind, Vector2 at, Vector2 facing, Vector2 along)
        {
            if (CityClear.Stand(plan, at, along, out var stood)) plan.furniture.Add(new CityThing { kind = kind, at = stood, facing = facing });
        }
        void PutBy(string kind, Vector2 at, Vector2 facing) => Put(kind, at, facing, Perp(facing));
        if (plan.Rules.Squares)
        {
            PutBy(CitySquares.Stone, plan.market, Vector2.up);
            PutBy("well-head", plan.market + IslandShape.Compass(180f / CityPlans.Stalls) * plan.marketRadius * CitySquares.WellOut, Vector2.up);
        }
        else PutBy("well-head", plan.market, Vector2.up);
        for (int k = 0; k < CityPlans.Stalls; k++)
        {
            var d = IslandShape.Compass(k * 360f / CityPlans.Stalls);
            PutBy(w.theme.layout == CityLayout.StiltRings ? "raft stall" : "stall", plan.market + d * plan.marketRadius * 0.7f, -d);
        }
        for (int k = 0; k < CityPlans.Troughs; k++)
        {
            var d = IslandShape.Compass(k * 120f + 60f);
            Put("trough", plan.market + d * (plan.marketRadius + 2f), Vector2.up, Perp(d));
        }
        foreach (var place in plan.areas.FindAll(CityPlaces.IsPlace))
            foreach (var (kind, at, facing) in CityPlaces.FurnitureOf(plan, place)) PutBy(kind, at, facing);
        for (int k = 0; k < CityPlans.Bollards; k++) Beside(plan, "bollard", Vector2.Lerp(plan.quay, plan.quayEnd, k / (float)Mathf.Max(1, CityPlans.Bollards - 1)), plan.seaward, 1f, 0f, plan.seaward);
        plan.landingBollards.Clear();
        foreach (var l in plan.quayLandings) plan.landingBollards.Add(LandingBollards(w, l));
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            int n = 0;
            for (float t = CityPlans.LampEvery * 0.5f; t < s.Length; t += CityPlans.LampEvery, n++)
            {
                var p = Along(s.way, t, out var dir);
                float side = n % 2 == 0 ? 1f : -1f;
                Beside(plan, "lamp post", p, dir, side, s.way.halfWidth + 0.5f, Perp(dir));
            }
            for (float t = CityPlans.BenchEvery * 0.5f; t < s.Length; t += CityPlans.BenchEvery)
            {
                var p = Along(s.way, t, out var dir);
                Beside(plan, "bench", p, dir, 1f, s.way.halfWidth + 1f);
            }
        }
        if (w.afloat)
        {
            foreach (var s in plan.streets)
                if (s.rank == RoadRank.Major && s.kind == CityStreetKind.Walkway)
                    for (float t = 0f; t < s.Length; t += MooringEvery)
                    {
                        var p = Along(s.way, t, out var dir);
                        Put("mooring pile", p + Perp(dir) * (s.way.halfWidth + 1f), Vector2.up, dir);
                    }
            foreach (var p in plan.plots)
                if (p.type.role != BuildingRole.Great)
                {
                    var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
                    var door = p.Building + front * (p.BuildingDepth * 0.5f);
                    Put("ladder", door + p.Side * (CityClear.DoorHalf + LadderBeside) + front * (CityClear.BuildingClear + LadderOff), front, p.Side);
                }
        }
        if (w.theme.layout == CityLayout.CliffGalleries)
            foreach (var s in plan.streets)
                if (s.kind == CityStreetKind.Gallery) AtTheEnd(plan, "rope lift", s, true, plan.seaward);
        if (w.theme.layout == CityLayout.CapsAndBridges)
            foreach (var s in plan.streets)
                if (s.kind == CityStreetKind.Bridge)
                {
                    AtTheEnd(plan, "lantern", s, true, Vector2.up);
                    AtTheEnd(plan, "lantern", s, false, Vector2.up);
                }
        foreach (var p in plan.plots)
            if (p.type.name == "inn") InnYard(plan, p, w.theme);
    }

    public const int InnTables = 3;
    public const float InnBenchOff = 0.75f, InnTableHalf = 0.9f, InnFromWall = 2.2f, InnRowApart = 2.4f;
    public static readonly float[] InnAlong = { 3f, 5.5f, 8f, 10.5f };

    public static string InnLightOf(CityTheme theme) => theme.Rules.innFire ? "inn fire" : "inn lamp";

    static void InnYard(CityPlan plan, CityPlot inn, CityTheme theme)
    {
        var front = inn.front.sqrMagnitude > 1e-6f ? inn.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var door = inn.Building + front * (inn.BuildingDepth * 0.5f);
        var tries = new List<(Vector2 at, Vector2 along, Vector2 across)>();
        foreach (float fromWall in new[] { InnFromWall, InnFromWall + InnRowApart })
            foreach (float a in InnAlong)
                foreach (float sign in new[] { 1f, -1f })
                    tries.Add((door + front * fromWall + side * (sign * a), side, front));
        foreach (float sign in new[] { 1f, -1f })
            for (float back = inn.BuildingDepth * 0.5f - 1.5f; back > -inn.BuildingDepth * 0.5f + 1f; back -= InnRowApart)
                tries.Add((inn.Building + side * (sign * (inn.BuildingWidth * 0.5f + InnFromWall)) + front * back, front, side * sign));
        int laid = 0;
        foreach (var (at, along, across) in tries)
        {
            if (laid >= InnTables) break;
            var points = new[] { at, at + along * InnTableHalf, at - along * InnTableHalf, at + across * InnBenchOff, at - across * InnBenchOff, at + across * InnBenchOff + along * InnTableHalf, at - across * InnBenchOff - along * InnTableHalf };
            bool room = true;
            foreach (var q in points)
                if (!CityClear.Free(plan, q) || !CityClear.ClearOfOthers(plan, q)) room = false;
            if (!room) continue;
            plan.furniture.Add(new CityThing { kind = "inn table", at = at, facing = across });
            plan.furniture.Add(new CityThing { kind = "inn bench", at = at + across * InnBenchOff, facing = -across });
            plan.furniture.Add(new CityThing { kind = "inn bench", at = at - across * InnBenchOff, facing = across });
            laid++;
        }
        if (CityClear.Stand(plan, door + front * CityClear.DoorClear + side * (CityClear.DoorHalf + 0.8f), side, out var lit)) plan.furniture.Add(new CityThing { kind = InnLightOf(theme), at = lit, facing = front });
    }

    static List<CityThing> LandingBollards(CityWork w, Vector2 l)
    {
        var to = Seaward(w, l);
        int from = w.plan.furniture.Count;
        Beside(w.plan, "bollard", l + to * 3f, to, 1f, 2f, to);
        Beside(w.plan, "bollard", l + to * 3f, to, -1f, 2f, to);
        return w.plan.furniture.GetRange(from, w.plan.furniture.Count - from);
    }

    static bool Beside(CityPlan plan, string kind, Vector2 on, Vector2 dir, float side, float off, Vector2 facing = default)
    {
        for (float past = 0f; past <= KerbPast; past += 1f)
            foreach (float s in new[] { side, -side })
            {
                var across = Perp(dir) * s;
                if (!CityClear.Stand(plan, on + across * (off + past), dir, out var stood, false)) continue;
                plan.furniture.Add(new CityThing { kind = kind, at = stood, facing = facing.sqrMagnitude > 0f ? facing : kind == "bench" ? -across : Perp(dir) });
                return true;
            }
        return false;
    }

    static void AtTheEnd(CityPlan plan, string kind, CityStreet s, bool first, Vector2 facing)
    {
        var pts = s.way.points;
        var end = End(s, first);
        var next = first ? pts[Mathf.Min(1, pts.Count - 1)] : pts[Mathf.Max(0, pts.Count - 2)];
        var inward = new Vector2(next.x, next.z) - end;
        Beside(plan, kind, end, inward.sqrMagnitude > 1e-6f ? inward.normalized : Vector2.up, 1f, s.way.halfWidth + 0.5f, facing);
    }

    static void GateSigns(CityWork w)
    {
        var plan = w.plan;
        foreach (var g in plan.wall.gates)
            if (g.street.rank == RoadRank.Major) plan.signs.Add(new CitySign { on = "gate", at = g.at, facing = g.outward, words = plan.name, picture = w.theme.mark });
    }

    static void Sign(CityWork w)
    {
        var plan = w.plan;
        plan.signs.Add(new CitySign { on = "quay", at = plan.quay, facing = plan.seaward, words = plan.name, picture = w.theme.mark });
        foreach (var s in plan.streets)
            if (s.name != null && !s.borrowed && Signed(s))
            {
                plan.signs.Add(new CitySign { on = "street corner", at = End(s, true), facing = Vector2.up, words = s.name });
                plan.signs.Add(new CitySign { on = "street corner", at = End(s, false), facing = Vector2.up, words = s.name });
            }
        foreach (var p in plan.plots)
            if (p.type.role == BuildingRole.Shop) plan.signs.Add(new CitySign { on = p.type.name, at = p.at + p.front * (p.depth * 0.5f), facing = p.front, words = p.name, picture = p.type.sign });
        if (plan.great != null) plan.signs.Add(new CitySign { on = plan.great.type.name, at = plan.great.at + plan.great.front * (plan.great.depth * 0.5f), facing = plan.great.front, picture = w.theme.mark });
    }
}
