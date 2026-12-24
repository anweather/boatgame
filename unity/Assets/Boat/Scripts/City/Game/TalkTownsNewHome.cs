// The new village on the Evening Door as the talk's town (#1631, 206), for the same twenty-four with the names, the households and the words they had at home (TalkTowns.Home), so whoever was talked to there knows the crew here: its homes, the fire, the landing, the loom, the shed and its worn ways, in the world's own metres. It has no neighbours over the sea to point to yet, and nobody's reasons for the hour: their days here are NewHomeAlive's.
using System.Collections.Generic;
using UnityEngine;

public static partial class TalkTowns
{
    public static TalkTown NewHome(NewVillagePlan laid, Vector2 centre, int seed)
    {
        var plan = laid.village;
        var t = new TalkTown { seed = seed, place = 0, centre = plan.site.middle + centre, name = "home", voice = HomeVoice, cast = PeopleLines.Home, kind = SettlementKind.Village, habits = Habits(), standing = Standing(), waysMeetWithin = WaysMeet };
        void Add(TalkSpotKind kind, TalkZone zone, string building, string name, Vector2 at) => t.spots.Add(new TalkSpot { kind = kind, zone = zone, building = building, name = name, at = at + centre });
        Add(TalkSpotKind.Great, TalkZone.Civic, TheFire, "the fire", plan.site.middle);
        Add(TalkSpotKind.Quay, TalkZone.Waterfront, "dock", "the landing", plan.Piece(HomePieceKind.Landing).at);
        Add(TalkSpotKind.Works, TalkZone.Craft, TheShed, "the canoe shed", plan.huts[HomeVillageData.Shed].at);
        if (plan.Has(HomePieceKind.Shelter)) Add(TalkSpotKind.Works, TalkZone.Craft, TheLoom, "the loom", plan.Piece(HomePieceKind.Shelter).at);
        foreach (var w in plan.ways)
        {
            var line = new List<Vector2>();
            foreach (var p in w.line) line.Add(p + centre);
            Street(t, w.kind == HomeWayKind.Landing ? "the way up from the water" : "the path", w.kind == HomeWayKind.Landing ? 0 : 1, w.wide * 0.5f, line, WayEvery);
        }
        foreach (var h in plan.huts)
        {
            if (h.household.People == 0) continue;
            var way = t.NearestStreet(h.DoorOut + centre);
            t.homes.Add(new TalkHome { at = h.at + centre, door = h.Door + centre, front = h.Front, quarter = NameOf(h), street = way.TalkSaid, dwellers = h.household.People, household = Household(h.household, h.index == HomeVillageData.Kept) });
            t.people += h.household.People;
        }
        return t;
    }
}
