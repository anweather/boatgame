using System.Collections.Generic;
using UnityEngine;

// What somebody on an ordinary island says to a crew that has landed (HomesAlive.Hears), once a visit, in the talk's own way (D50): a line of the talk's (TalkLine, a Reason) by a person of a town of its own (TalkTown, in the voice of the nearest great city's people), two short sentences and no number, with the murmur it is hummed in (Murmur). Said hands on the line, who says it and where their mouth is, to whoever shows or sounds words: the raised hand's words in the air (#1567) join by one line there. Nobody listening, only the talking hands are seen.
public static class HomesTalk
{
    public static System.Action<TalkLine, LivePerson, System.Func<Vector3>> Said;

    static readonly Dictionary<string, TalkTown> towns = new();

    public static TalkTown TownOf(HomesLaid laid, Vector2 at)
    {
        lock (towns)
        {
            if (towns.TryGetValue(laid.key, out var known)) return known;
            var home = laid.home;
            return towns[laid.key] = new TalkTown { seed = home.worldSeed, place = home.island.key, people = laid.People, centre = laid.middle + at, name = home.name, voice = home.people, kind = home.kind == HomesKind.Farmstead ? SettlementKind.Farmstead : SettlementKind.SmallVillage };
        }
    }

    public static TalkLine Line(HomesAlive alive, string words, double now, TalkSettings settings = null)
    {
        var town = TownOf(alive.laid, alive.at);
        var one = alive.life.people[alive.Teller];
        var who = new Person { town = town, index = one.index, name = one.name.Split(' ')[0], trade = "", age = AgeBand.Grown };
        return new TalkLine { kind = TalkKind.Reason, who = who, words = words, moment = (settings ?? TalkSettings.Default).Moment(now) };
    }
}
