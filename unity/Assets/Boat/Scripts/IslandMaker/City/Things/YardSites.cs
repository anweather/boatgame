using System.Collections.Generic;
using UnityEngine;

// The valley's fishing quarter and the six village plans as yard sites (C148): each lived-in house a home with its door and its household, its trade from the plan (the building's use and name, the village's work), every other building, way, door path, bound, boat, rack and thing already laid kept clear of; the ground the worked ground's own.
public static class YardSites
{
    public const string Quarter = "quarter", Coastal = "coastal", Field = "field", Fjord = "fjord", Forest = "forest", Mountain = "mountain", Tundra = "tundra";

    public static readonly string[] All = { Quarter, Coastal, Field, Fjord, Forest, Mountain, Tundra };

    static readonly Dictionary<string, YardSite> made = new();

    public static YardSite Of(string key)
    {
        if (made.TryGetValue(key, out var site)) return site;
        site = key switch
        {
            Quarter => FishingQuarterSite(),
            Coastal => VillageSite(Coastal, CoastalVillageDrawn.Key, CoastalVillageDrawn.Of(TestGroundVillages.Coastal), CoastalUses()),
            Field => VillageSite(Field, FieldVillageDrawn.Key, FieldVillageDrawn.Of(TestGroundVillages.Field), FieldUses()),
            Fjord => VillageSite(Fjord, FjordVillageDrawn.Key, FjordVillageDrawn.Of(TestGroundVillages.Fjord), FjordUses()),
            Forest => VillageSite(Forest, ForestVillageDrawn.Key, ForestVillageDrawn.Of(), ForestUses()),
            Tundra => VillageSite(Tundra, TundraVillageDrawn.Key, TundraVillageDrawn.Of(), TundraUses()),
            _ => VillageSite(Mountain, MountainVillageDrawn.Key, MountainVillageDrawn.Of(), MountainUses()),
        };
        made[key] = site;
        return site;
    }

    public static YardSite FishingQuarterSite()
    {
        var ground = TestGrounds.Of(FishingQuarter.Key);
        var plan = TestGroundVillages.Quarter;
        var site = new YardSite(Quarter, ground.Height, ground.WaterAt);
        int n = 0;
        foreach (var h in plan.houses)
        {
            var front = -h.pad.Along;
            var corner = h.pad.World(new Vector2(-h.wide * 0.5f, -h.pad.deep * 0.5f + FishingQuarter.Apron));
            var centre = corner + h.pad.Across * (h.wide * 0.5f) - front * (h.deep * 0.5f);
            var trade = Seeded.Unit(h.seed, YardHousehold.Salt + 9) < 0.85f ? YardTrade.Fisher : YardTrade.Cottager;
            site.homes.Add(new YardHome(centre, front, h.Door, h.wide, h.deep, h.pad.floor, 31000 + h.seed, $"quarter home {++n} (row {h.row})", YardHousehold.Of(trade, 31000 + h.seed)));
        }
        var road = plan.road.ToArray();
        site.ways.Add((road, FishingQuarter.RoadWide * 0.5f));
        foreach (var lane in plan.lanes)
        {
            float length = 0f;
            for (int i = 1; i < lane.Length; i++) length += Vector2.Distance(lane[i - 1], lane[i]);
            site.ways.Add((lane, length > 12f ? FishingQuarter.LaneWide * 0.5f : 0.45f));
        }
        site.bounds.AddRange(plan.fences);
        foreach (var (at, _, _) in plan.boats) site.laid.Add((at, 2.6f, null));
        foreach (var (from, to) in plan.racks)
            for (float t = 0f; t <= 1f; t += 0.25f) site.laid.Add((Vector2.Lerp(from, to, t), 0.6f, null));
        foreach (var (kind, at, _) in plan.things) site.laid.Add((at, YardSizes.Reach(kind), YardSizes.OfQuarter(kind)));
        site.laid.Add((plan.green, 10f, null));
        for (float t = 0f; t <= 1f; t += 0.2f) site.laid.Add((Vector2.Lerp(plan.landing.from, plan.landing.to, t), 1.2f, null));
        return site;
    }

    public static YardSite VillageSite(string key, string groundKey, VillageDrawing v, List<(string use, string name)> uses)
    {
        var ground = TestGrounds.Of(groundKey);
        var site = new YardSite(key, ground.Height, ground.WaterAt);
        for (int i = 0; i < v.houses.Count; i++)
        {
            var h = v.houses[i];
            var (use, name) = i < uses.Count ? uses[i] : ("", "");
            var trade = TradeOf(key, use, name);
            if (trade == null)
            {
                site.buildings.Add(new YardBuilding(h.at, h.front, h.wide, h.deep));
                continue;
            }
            var door = CottageDress.Corner(h) + h.Across * (CottageDress.DoorAt(h) + CottageDress.DoorWide * 0.5f);
            int seed = 32000 + h.seed;
            site.homes.Add(new YardHome(h.at, h.front, door, h.wide, h.deep, h.floor, seed, name.Length > 0 ? name : $"{key} {use} {i + 1}", YardHousehold.Of(trade.Value, seed)));
        }
        foreach (var (line, half) in v.ways) site.ways.Add((line, half));
        foreach (var (line, _) in v.bounds) site.bounds.Add(line);
        foreach (var (at, _, _) in v.boats) site.laid.Add((at, 2.6f, null));
        foreach (var (from, to) in v.racks)
            for (float t = 0f; t <= 1f; t += 0.25f) site.laid.Add((Vector2.Lerp(from, to, t), 0.6f, null));
        foreach (var (kind, at, _) in v.things) site.laid.Add((at, YardSizes.Reach(kind), YardSizes.OfQuarter(kind)));
        return site;
    }

    public static YardTrade? TradeOf(string village, string use, string name)
    {
        string n = name.ToLowerInvariant();
        bool home = use is "Cottage" or "House" or "Alehouse" or "Farmhouse" or "Smithy" or "MillHouse" or "Manor" or "Hovel" or "Lodge" or "BurnersHut" or "MillerHouse" or "Bakehouse";
        if (!home) return null;
        if (use == "Manor") return YardTrade.Gentry;
        if (use == "Smithy" || n.Contains("smith")) return YardTrade.Smith;
        if (use is "MillHouse" or "MillerHouse" || n.Contains("mill")) return YardTrade.Miller;
        if (use == "Bakehouse" || n.Contains("baker")) return YardTrade.Baker;
        if (use == "Farmhouse") return YardTrade.Farmer;
        if (n.Contains("quarr") || n.Contains("slate")) return YardTrade.Quarryman;
        if (n.Contains("farm") || n.Contains("shepherd") || n.Contains("herd")) return YardTrade.Farmer;
        if (n.Contains("fisher") || n.Contains("boat") || n.Contains("net") || n.Contains("seal")) return YardTrade.Fisher;
        if (n.Contains("wood") || n.Contains("saw") || n.Contains("fell") || n.Contains("hew") || n.Contains("burner") || n.Contains("cart") || n.Contains("collier")) return YardTrade.Woodman;
        return village switch
        {
            Coastal or Fjord => use == "Alehouse" ? YardTrade.Cottager : YardTrade.Fisher,
            Forest => YardTrade.Woodman,
            Mountain => use == "House" ? YardTrade.Farmer : YardTrade.Quarryman,
            Tundra => use == "House" ? YardTrade.Farmer : YardTrade.Fisher,
            _ => use == "House" ? YardTrade.Farmer : YardTrade.Cottager,
        };
    }

    static List<(string, string)> CoastalUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in TestGroundVillages.Coastal.buildings) list.Add((b.use == CoastalUse.House && b.standing == CoastalStanding.Gentry ? "Manor" : b.use.ToString(), b.name ?? ""));
        return list;
    }

    static List<(string, string)> FieldUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in TestGroundVillages.Field.buildings) list.Add((b.use.ToString(), b.name ?? ""));
        return list;
    }

    static List<(string, string)> FjordUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in TestGroundVillages.Fjord.buildings)
            if (b.use != FjordUse.Garden) list.Add((b.use.ToString(), b.name ?? ""));
        return list;
    }

    static List<(string, string)> ForestUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in ForestVillage.Buildings)
            if (b.roof != ForestVillage.Roof.None) list.Add((b.use.ToString(), b.name ?? ""));
        return list;
    }

    static List<(string, string)> TundraUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in TundraVillage.Buildings) list.Add((b.use.ToString(), b.name ?? ""));
        return list;
    }

    static List<(string, string)> MountainUses()
    {
        var list = new List<(string, string)>();
        foreach (var b in MountainVillage.Buildings) list.Add((b.use.ToString(), b.name ?? ""));
        return list;
    }
}
