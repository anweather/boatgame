using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of ships told as the plain record every part of the game reads (CityPlan), as FreshLife tells a city on land (#1794): her ways as streets at their height, each ship a plot with her door where it is cut, her trade and her people, the market on the flagship's deck, the quay the lanes lead to, the yard with its way out, the greens, the water butts and the names. What is only over people's heads, the planks from deck to deck, is no street: nobody but the player goes there, for the crowd knows one height a place. The ships themselves are not in it: ShipsAt says how to make them.
public static class HulkTold
{
    public const float MarketRound = 4.6f, Offing = 45f;

    static readonly Dictionary<string, string> Trades = new()
    {
        ["the inn"] = "inn", ["the chandler's hull"] = "chandler", ["the salvage seller's hull"] = "salvage seller", ["the rope seller's hull"] = "rope maker", ["the cook's hull"] = "fishmonger",
        ["the tar boiler"] = "tar boiler", ["the smokehouse"] = "smokehouse", ["the net loft"] = "net loft",
    };

    public static CityPlan Of(HulkCity city, CityOrder order)
    {
        var pack = city.pack;
        var place = city.place;
        var theme = order.theme;
        Vector2 finger = city.Plan.Way(HulkLanding.FingerName).line[0], end = city.Plan.Way(HulkLanding.FingerName).line[^1];
        var plan = new CityPlan
        {
            theme = theme, materials = theme.own, name = order.name, wind = order.weatherFrom, landShare = 0f, floatingQuay = true, hall = false, marketRadius = MarketRound,
            centre = place.World(HulkLanding.FlagAt), market = place.World(Market(city)), quay = place.World(finger), quayEnd = place.World(end), seaward = place.Way(end - finger).normalized, ships = city.Kept(order.key),
        };
        plan.anchorage = place.World(pack.berth) + plan.seaward * Offing;
        plan.quayLandings.Add(plan.quay);
        Streets(city, plan);
        Areas(city, plan);
        foreach (var b in city.Plan.buildings) plan.plots.Add(PlotOf(city, plan, b));
        plan.radius = plan.plots.Max(p => (p.at - plan.centre).magnitude) + 10f;
        plan.housesWanted = plan.Houses;
        Quarters(city, plan);
        People(city, plan, order.key);
        Things(city, plan);
        Signs(plan);
        Yard(city, plan);
        plan.absent.Add("stores and a temple: none by design; a ship's hold is her store, and the bell on the flagship is rung for the drowned");
        plan.reach = 0f;
        plan.places = new CityPlaces.Said { places = plan.areas.Count(a => a.kind == CityPlaces.Kind) };
        return plan;
    }

    static Vector2 Market(HulkCity city)
    {
        var deck = city.Plan.Way($"{HulkLanding.Flag}'s deck");
        return HulkLanding.Along(deck.line, HulkLanding.LengthOf(deck.line) * 0.42f, out _);
    }

    public static string Named(string way) => way.Split(',')[0];

    public static bool Walked(HulkPack pack, HulkWay w) => w.Afloat || w.kind is HulkWayKind.Gangway or HulkWayKind.Door || w.name == $"{HulkLanding.Flag}'s deck" || pack.yards.Any(y => y.way == w);

    static (CityStreetKind kind, RoadRank rank) KindOf(HulkWay w) => w.kind switch
    {
        HulkWayKind.Street => (CityStreetKind.Main, RoadRank.Major),
        HulkWayKind.Quay or HulkWayKind.Ring => (CityStreetKind.Walkway, RoadRank.Major),
        HulkWayKind.Row => (CityStreetKind.Walkway, RoadRank.Minor),
        HulkWayKind.Squeeze => (CityStreetKind.Lane, RoadRank.Lane),
        HulkWayKind.Gangway => (CityStreetKind.Walkway, RoadRank.Minor),
        _ => (CityStreetKind.Walkway, RoadRank.Lane),
    };

    static void Streets(HulkCity city, CityPlan plan)
    {
        foreach (var w in city.Plan.ways.Where(w => Walked(city.pack, w)))
        {
            var (kind, rank) = KindOf(w);
            var way = new Way { kind = WayKind.Bridge, halfWidth = w.kind == HulkWayKind.Deck ? Mathf.Min(w.half, 2.6f) : w.half, grade = 1f, laid = true };
            for (int k = 0; k < w.line.Length; k++)
            {
                var p = city.place.World(w.line[k]);
                way.points.Add(new Vector3(p.x, w.up[k], p.y));
            }
            way.Seal();
            plan.streets.Add(new CityStreet { name = w.kind is HulkWayKind.Door or HulkWayKind.Deck ? null : Named(w.name), kind = kind, rank = rank, way = way, main = kind == CityStreetKind.Main, borrowed = w.name.Contains(',') });
        }
    }

    static void Areas(HulkCity city, CityPlan plan)
    {
        plan.areas.Add(new CityArea { kind = CityYard.Square, at = plan.market, radius = MarketRound, width = MarketRound * 2f, depth = MarketRound * 2f, top = city.Plan.Hull(HulkLanding.Flag).floor, whole = true });
        foreach (var y in city.pack.yards)
        {
            Vector2 a = city.place.World(y.way.line[0]), b = city.place.World(y.way.line[^1]);
            plan.areas.Add(new CityArea { kind = y.kind == HulkYardKind.Gardens ? CityPlaces.Kind : CityOpen.Green, name = y.name, use = y.kind == HulkYardKind.Gardens ? CityPlaces.Yard : null, at = (a + b) * 0.5f, front = (b - a).normalized, width = y.way.clear * 2f, depth = (b - a).magnitude, top = y.way.up[0], plots = 3, whole = true });
        }
    }

    static CityPlot PlotOf(HulkCity city, CityPlan plan, SettlementBuilding b)
    {
        string name = b.household.name, known = name.Split(HulkHousehold.Another)[0];
        string type = b.kit switch
        {
            HulkLandingKit.Flagship => "flagship",
            HulkLandingKit.HalfSunk => "half-sunk hull",
            _ => name == known && Trades.TryGetValue(name, out var trade) ? trade : "middling hull",
        };
        var of = plan.theme.buildings.First(t => t.name == type);
        var plot = new CityPlot { type = of, zone = of.zone, at = city.place.World(b.at), front = city.place.Way(b.front).normalized, width = b.wide, depth = b.deep, floor = b.floor, filled = true, onBoards = true, mirrored = b.mirrored, name = known, standing = b.household.standing, use = name };
        if (b.kit == HulkLandingKit.Flagship) plan.great = plot;
        else plot.doorAside = Vector2.Dot(city.place.World(HulkLanding.DoorOf(b)) - plot.at, plot.Side);
        plot.street = StreetAt(city, plan, b);
        return plot;
    }

    static CityStreet StreetAt(HulkCity city, CityPlan plan, SettlementBuilding b)
    {
        if (city.Plan.Way($"{b.household.name}'s brow") is not { } brow) return plan.streets.Find(s => s.name == HulkPack.Ring);
        string on = Named(city.Plan.DeckUnder(brow.line[^1]).name);
        return plan.streets.Find(s => s.name == on);
    }

    static void Quarters(HulkCity city, CityPlan plan)
    {
        var tier = city.pack.moored.ToDictionary(m => m.ship, m => m.tier);
        void Quarter(string kind, string name, Vector2 at) => plan.quarters.Add(new CityQuarter { kind = kind, name = name, at = at });
        Vector2 Mean(string of, Vector2 none) => plan.plots.Where(p => tier[p.use] == of).Select(p => p.at).ToList() is { Count: > 0 } all ? all.Aggregate(Vector2.zero, (s, p) => s + p) / all.Count : none;
        Quarter("market", "the Flagship", plan.market);
        foreach (var t in city.recipe.tiers.GroupBy(t => t.name).Select(g => g.First()))
            Quarter(t.lee && t == city.recipe.Toward(true).Last() ? "harbour" : t.ships switch { HulkRank.Fine => "high", HulkRank.Gutted or HulkRank.Halves => "poor", _ => "rows" }, t.name, Mean(t.name, plan.centre));
        Quarter("works", HulkPack.FireFloat, Mean(HulkPack.FireFloat, plan.centre));
        foreach (var p in plan.plots) p.quarter = p == plan.great ? "the Flagship" : tier[p.use];
    }

    static void People(HulkCity city, CityPlan plan, int seed)
    {
        var homes = city.pack.moored.ToDictionary(m => m.ship, m => m.homes);
        int n = 0;
        foreach (var p in plan.plots)
        {
            if (p.type.role is not (BuildingRole.House or BuildingRole.PoorHouse)) continue;
            p.households = new int[Mathf.Max(1, homes[p.use])];
            for (int k = 0; k < p.households.Length; k++) p.households[k] = k == 0 && HulkHousehold.Of(p.use) is { } who ? who.People : CityPlans.HouseholdOf(seed, n + k);
            n += p.households.Length;
            p.dwellers = p.households.Sum();
            p.storeys = 2;
            plan.people += p.dwellers;
        }
    }

    static void Things(HulkCity city, CityPlan plan)
    {
        void Put(string kind, Vector2 at, Vector2 facing) => plan.furniture.Add(new CityThing { kind = kind, at = city.place.World(at), facing = city.place.Way(facing).normalized });
        foreach (var q in city.Plan.places.Where(q => q.use == HulkUse.Water)) Put("well-head", q.at, Vector2.up);
        var flag = city.Plan.Hull(HulkLanding.Flag);
        var stand = HulkLanding.Stand(flag, HulkSwell.Calm);
        foreach (var (x, z, turn) in HulkLandingKit.MarketStalls)
        {
            var at = stand.World(new Vector3(flag.wide * 0.5f + x, 0f, z));
            var way = stand.Way(Quaternion.Euler(0f, turn, 0f) * Vector3.forward);
            Put("stall", new Vector2(at.x, at.z), new Vector2(way.x, way.z));
        }
    }

    static void Signs(CityPlan plan)
    {
        plan.signs.Add(new CitySign { on = "quay", at = plan.quay, facing = plan.seaward, words = plan.name, picture = plan.theme.mark });
        foreach (var s in plan.streets)
            if (s.name != null && !s.borrowed && s.Length > 14f)
                foreach (var e in new[] { s.way.points[0], s.way.points[^1] }) plan.signs.Add(new CitySign { on = "street corner", at = new Vector2(e.x, e.z), facing = Vector2.up, words = s.name });
        foreach (var p in plan.plots)
            if (p.type.sign != null)
            {
                p.sign = p.type.sign;
                plan.signs.Add(new CitySign { on = "shop", at = p.Door, facing = p.front, words = p.name, picture = p.type.sign });
            }
    }

    static void Yard(HulkCity city, CityPlan plan)
    {
        if (city.pack.dock is not { } dock) return;
        var type = plan.theme.Of(BuildingRole.Shipyard);
        plan.shipyard = new CityPlot { type = type, zone = type.zone, at = city.place.World(dock.at), front = city.place.Way(dock.front).normalized, width = CityThemes.YardWide, depth = CityThemes.YardDeep, floor = CityPlans.Freeboard, filled = true, onBoards = true, quarter = "the landing", name = "the breaking yard", standing = Standing.Low, street = plan.streets.Find(s => s.name == HulkPack.BreakersWay) };
        plan.plots.Add(plan.shipyard);
        plan.slip = new CitySlip { yard = plan.shipyard, afloat = true, along = -plan.shipyard.front, head = CityYard.Head(plan.shipyard), foot = CityYard.Back(plan.shipyard), headHeight = CityPlans.Freeboard, footHeight = CityPlans.Freeboard };
    }
}
