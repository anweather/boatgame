// The second village made into the talk's town (#1724, D61), as the starting one is (TalkTownsHome): from its plan and its twelve people by name (NearVillageFolk) its five homes with the household each holds, in the order the twelve are numbered; its places (the fire, the landing, the stall, the well, the hammock house, the pans and the dip, the flax, the rope walk and its wheel, the reef, the tern on the hill) and its worn ways. It is laid where its isle stands. Its people's days are not planned here: they live the days written out for them (NearDays), which NearVillageAlive hands to the talk.
using System.Collections.Generic;
using UnityEngine;

public static partial class TalkTowns
{
    public const string NearVoice = "near", NearName = "the palm island";
    public const int NearPlace = 5;

    public static TalkTown Near(HomeVillagePlan plan, Vector2 isle, int place = NearPlace)
    {
        var t = new TalkTown { seed = plan.site.seed, place = place, centre = plan.site.middle + isle, name = NearName, voice = NearVoice, cast = PeopleLines.Near, kind = SettlementKind.SmallVillage, waysMeetWithin = WaysMeet };
        foreach (var p in NearTold.Places) t.spots.Add(new TalkSpot { kind = p.kind, zone = p.zone, building = p.building, name = p.name, at = plan.site.At(p.u, p.v) + isle });
        foreach (var w in plan.ways) Street(t, w.name != null && w.name.StartsWith("the ") ? w.name : "the path", w.kind == HomeWayKind.Landing ? 0 : 1, w.wide * 0.5f, System.Array.ConvertAll(w.line, p => p + isle), WayEvery);
        foreach (var h in plan.huts)
        {
            var household = new List<TalkMember>();
            for (int i = 0; i < NearVillageFolk.People.Length; i++)
                if (NearVillageFolk.People[i].hut == h.index) household.Add(new TalkMember(NearTold.Trades[i].age, NearTold.Trades[i].job, NearTold.Trades[i].trade, NearVillageFolk.People[i].name));
            if (household.Count == 0) continue;
            var door = h.Door + isle;
            t.homes.Add(new TalkHome { at = h.at + isle, door = door, front = h.Front, quarter = h.name, street = t.NearestStreet(door).TalkSaid, dwellers = household.Count, household = household.ToArray() });
            t.people += household.Count;
        }
        return t;
    }
}
