using System.Collections.Generic;
using UnityEngine;

// What the crew has promised home's board that grows on another shore, flax or resin (CrewAsks), as a shore whoever asked for it may come to and choose it (-somebody-comes; PassengerWants.Asker, PassengerSeen.told): the nearest place that has it and is neither village. It stands before the same shore told of by anybody.
public static class AskedOfTheBoard
{
    public static void Into(IEnumerable<Ask> taken, IEnumerable<AskPlace> places, Vector2 home, List<ShoreHeardOf> told)
    {
        foreach (var ask in taken)
        {
            if (ask.state != AskState.Taken || ask.giver != AskPlaces.Home || ask.steps.Count == 0) continue;
            string good = ask.steps[ask.steps.Count - 1].what;
            if (good is not (AskPlaces.FlaxGood or AskPlaces.ResinGood) || told.Exists(x => x.good == good) || Nearest(places, home, good) is not { } place) continue;
            told.RemoveAll(x => x.key == place.island && x.good == null);
            told.Add(new ShoreHeardOf { key = place.island, land = good, good = good, at = place.at, half = place.wide });
        }
    }

    static AskPlace? Nearest(IEnumerable<AskPlace> places, Vector2 home, string good)
    {
        AskPlace? best = null;
        foreach (var p in places)
            if (p.key is not (AskPlaces.Home or AskPlaces.Near) && System.Array.IndexOf(p.goods, good) >= 0 && (best == null || World.Distance(p.at, home) < World.Distance(best.Value.at, home))) best = p;
        return best;
    }
}
