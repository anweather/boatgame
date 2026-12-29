using System.Collections.Generic;
using UnityEngine;

// What is done on a place's ground (TroddenSite, -trodden-ground) given to the ground map its island draws: the starting village's and the near isle's from their village plan, an ordinary island's homes' from the settlement plan of the place with the most houses (one map an island, fine enough for one place). Does nothing unless the trodden ground is shown.
public static class TroddenGiven
{
    public const int Salt = 5;
    const float CityWet = 0.15f;

    public static VillageGroundMap To(VillageGroundMap map, HomeVillagePlan plan, Vector2 centre, IMadeGround ground = null)
    {
        if (!TroddenLook.Shown) return map;
        return Give(map, HomeVillageTrodden.Of(plan), groundAt => HomeVillageTrodden.Closed(plan, groundAt, 0f), -centre, ground);
    }

    public static VillageGroundMap To(VillageGroundMap map, IReadOnlyList<HomesLaid> places, Vector2 corner, IMadeGround ground)
    {
        if (!TroddenLook.Shown || places.Count == 0) return map;
        var most = places[0];
        foreach (var p in places)
            if (p.houses.Count > most.houses.Count) most = p;
        var plan = most.Plan();
        return Give(map, TroddenPlaces.Of(plan, WorldSites.WeatherFrom(most.home.worldSeed), most.home.Seed * 31 + Salt), groundAt => TroddenPlaces.Closed(plan, groundAt, 0f), corner, ground);
    }

    public static VillageGroundMap City(CityPlan plan, MadeGround ground)
    {
        float Ground(Vector2 p) => ground.Shape(p, out _, out _, out _);
        var site = CityTrodden.Of(plan, Ground);
        var trodden = TroddenMap.Of(site);
        if (trodden == null) return null;
        var map = new VillageGroundMap { corner = plan.market, texel = 1f, width = 1, height = 1, rgba = new byte[4], trodden = trodden };
        var colours = TroddenPlaces.Dressed(new TroddenColours());
        colours.stone = TroddenColours.Stone(ground.Look(MadeLook.Cliff), colours.earth);
        var houses = new CityHoused(plan);
        map.loose = groundAt => TroddenBits.Of(site, map.trodden, colours, p => houses.Holds(p, 0f) || groundAt(p) < CityWet);
        return map;
    }

    static VillageGroundMap Give(VillageGroundMap map, TroddenSite place, System.Func<System.Func<Vector2, float>, System.Func<Vector2, bool>> closed, Vector2 by, IMadeGround ground)
    {
        var colours = TroddenPlaces.Dressed(new TroddenColours());
        if (ground != null) colours.stone = TroddenColours.Stone(ground.Look(MadeLook.Cliff), colours.earth);
        var site = place.Moved(by);
        map.trodden = TroddenMap.Of(site);
        map.loose = groundAt =>
        {
            var shut = closed(p => groundAt(p + by));
            return TroddenBits.Of(site, map.trodden, colours, local => shut(local - by));
        };
        return map;
    }
}
