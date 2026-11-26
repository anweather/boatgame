// The bridge from the island maker to the talk (D50), for the core's tests and tools: a great city's plan (CityPlan) made into the talk's town (its spots by the plan's market, quay, great building, yard, well-head, gates, shops by their signs and owners, works, stores, sacred ground and quarters; its streets' points; its homes with their quarter and street) and the islands round it as neighbours, and the weather here and now read as the sign a person sees. Play will need the same from a module that may use both the island maker and the talk.
using System.Collections.Generic;
using UnityEngine;

public static class TalkTowns
{
    public const float HomeStreetMetres = 120f, StormKm = 25f, StormOverhead = 0.3f, FogLook = 0.35f, RainFrom = 0.35f, CalmBelow = 0.4f, RisingBy = 0.6f, RisingTo = 3f;
    public const double RisingSeconds = 600.0;

    public static string StreetWord(CityStreetKind kind) => kind switch
    {
        CityStreetKind.Main => "the main street",
        CityStreetKind.Street => "the street",
        CityStreetKind.Lane => "the lane",
        CityStreetKind.Stair => "the stair",
        CityStreetKind.Dike => "the dike",
        CityStreetKind.Spine => "the spine walk",
        CityStreetKind.Rib => "the rib lane",
        CityStreetKind.Girth => "the girth",
        CityStreetKind.Walkway => "the boardwalk",
        CityStreetKind.Bridge => "the bridge",
        CityStreetKind.Gallery => "the gallery",
        _ => "the terrace",
    };

    public static TalkTown From(int seed, int place, CityPlan plan)
    {
        var t = new TalkTown { seed = seed, place = place, name = plan.name, voice = plan.theme.id, people = plan.people, kind = SettlementKind.City };
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Market, name = "the market", at = plan.market });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quay, name = "the quay", at = plan.quay });
        if (plan.great != null) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Great, name = plan.great.type.name, at = plan.great.Building });
        if (plan.shipyard != null) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Yard, name = plan.shipyard.type.name, at = plan.shipyard.Building });
        foreach (var f in plan.furniture)
            if (f.kind == "well-head") t.spots.Add(new TalkSpot { kind = TalkSpotKind.Well, name = "the well", at = f.at });
        foreach (var g in plan.signs)
            if (g.on == "gate") t.spots.Add(new TalkSpot { kind = TalkSpotKind.Gate, name = "the gate", at = g.at });
        foreach (var p in plan.plots)
        {
            var type = p.type;
            if (type.role == BuildingRole.Shop)
            {
                string owner = p.name != null && p.name.Contains("'s ") ? p.name.Substring(0, p.name.IndexOf("'s ")) : null;
                string trade = type.trade ?? (type.name == "inn" ? "innkeeper" : type.name);
                t.spots.Add(new TalkSpot { kind = type.name == "inn" ? TalkSpotKind.Inn : TalkSpotKind.Shop, name = p.name ?? "the " + type.name, owner = owner, trade = trade, at = p.Building });
            }
            else if (type.role == BuildingRole.Works) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Works, name = "the " + type.name, trade = type.trade, at = p.Building });
            else if (type.role == BuildingRole.Store) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Store, name = "the " + type.name, at = p.Building });
            else if (type.role == BuildingRole.Sacred) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Sacred, name = "the " + type.name, at = p.Building });
        }
        foreach (var q in plan.quarters) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quarter, name = q.name, at = q.at });
        foreach (var s in plan.streets)
        {
            var st = new TalkStreet { name = s.name, word = StreetWord(s.kind), rank = (int)s.rank };
            foreach (var p in s.way.points) st.points.Add(new Vector2(p.x, p.z));
            if (st.points.Count > 0) t.streets.Add(st);
        }
        foreach (var p in plan.plots)
        {
            if (p.type.role != BuildingRole.House && p.type.role != BuildingRole.PoorHouse) continue;
            var named = t.NearestStreet(p.at, true);
            var street = named != null && named.Distance(p.at) <= HomeStreetMetres ? named : t.NearestStreet(p.at);
            t.homes.Add(new TalkHome { at = p.at, quarter = p.quarter ?? t.QuarterAt(p.at), street = street?.TalkSaid ?? plan.name });
        }
        return t;
    }

    public static void Neighbours(TalkTown t, Vector2 centre, IEnumerable<(int key, string name, Vector2 centre, bool peopled)> others, int most)
    {
        var all = new List<TalkNeighbour>();
        foreach (var o in others)
        {
            if (o.key == t.place) continue;
            all.Add(new TalkNeighbour { place = o.key, name = o.name, offset = World.Offset(centre, o.centre), peopled = o.peopled });
            t.names[o.key] = o.name;
        }
        all.Sort((a, b) => a.Km != b.Km ? a.Km.CompareTo(b.Km) : a.place.CompareTo(b.place));
        for (int k = 0; k < all.Count && k < most; k++) t.neighbours.Add(all[k]);
    }

    public static float WindLevel(WeatherHereNow n) => n.ownWind.magnitude;

    public static TalkSign Sign(WeatherHereNow now, WeatherHereNow later)
    {
        if (now.stormOverhead > StormOverhead || now.nearestStorm.any && now.nearestStorm.km < StormKm || later.nearestStorm.any && later.nearestStorm.km < StormKm * 0.5f) return TalkSign.Storm;
        if (now.fog.look > FogLook) return TalkSign.Fog;
        float w = WindLevel(now), w2 = WindLevel(later);
        if (w2 - w > RisingBy || w2 >= RisingTo && w2 > w) return TalkSign.WindRising;
        if (now.rain > RainFrom) return TalkSign.Rain;
        if (w < CalmBelow) return TalkSign.Calm;
        return TalkSign.Fair;
    }

    public static WeatherHereNow Here(int seed, Vector2 at, double world, float hour)
    {
        var pace = PaceSettings.Default;
        return WeatherHereNow.Of(new WeatherHereNow.Asked
        {
            seed = seed, at = at, world = world, weather = pace.Weather(world), hour = hour, latitude = Sky.DefaultLatitude, drift = 1f, pace = pace,
            skyLight = new WeatherHereNow.SkyLight { horizon = new Vector3(0.6f, 0.7f, 0.8f), adapt = 1f }, sunThroughCloud = 1f,
            firstBreeze = new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN },
        });
    }

    public static TalkSign SignAt(int seed, Vector2 at, double world, TalkSettings s) => Sign(Here(seed, at, world, s.HourAt(world)), Here(seed, at, world + RisingSeconds, s.HourAt(world + RisingSeconds)));
}
