// The board (AskBoard.For, copied with the pieces a mend changes): the kinds a rule says are not offered are left out of the draw, and an ask of the same kind for the same good, or to the same place, as one the board as built hung on any of the last daysApart days is passed over for the next kind; the first three may be held to the boat's reach; and the first to a place this crew has not landed on within the raft's reach. With none of them it is AskBoard.For itself. A sum of the seed, the place, the day and what is known, as before.
using System;
using System.Collections.Generic;
using System.Linq;

public static class BoardTrial
{
    public static List<Ask> For(int seed, int place, int day, EveningSea world, float reachKm, EveningRules rules)
    {
        if (rules.BoardAsBuilt) return AskBoard.For(seed, place, day, world, AskBoard.Slots, rules.pace);
        var before = new HashSet<string>();
        for (int d = Math.Max(0, day - rules.daysApart); d < day; d++)
            foreach (var a in AskBoard.For(seed, place, d, world, AskBoard.Slots, rules.pace)) before.Add(Same(a));
        var asks = new List<Ask>();
        for (int slot = 0; slot < AskBoard.Slots; slot++)
        {
            var ask = slot == 0 && rules.oneSomewhereNew ? SomewhereNew(seed, place, day, world, rules, before) : null;
            ask ??= Draw(Offered(Archetype.All, rules), new AskSeed(seed, place, day, slot, rules.pace, rules.withinReach ? reachKm : float.PositiveInfinity), world, x => before.Contains(Same(x)) || asks.Exists(y => y.archetype == x.archetype));
            if (ask != null) asks.Add(ask);
        }
        var near = new List<Ask>();
        for (int k = 0; k < rules.pace.nearAsks; k++)
        {
            var ask = Draw(Offered(Archetype.Near, rules), new AskSeed(seed, place, day, AskBoard.Slots + k, rules.pace, rules.pace.nearKm), world, x => before.Contains(Same(x)) || asks.Concat(near).Any(y => Same(x) == Same(y)));
            if (ask != null) near.Add(ask);
        }
        asks.AddRange(near);
        return asks;
    }

    static Ask SomewhereNew(int seed, int place, int day, EveningSea sea, EveningRules rules, HashSet<string> before)
    {
        bool New(Ask a) => a.steps.Exists(s => s.where >= 0 && s.where != place && !sea.visited.Contains(s.where));
        return Draw(Offered(Archetype.All, rules), new AskSeed(seed, place, day, 0, rules.pace, rules.pace.raftReachKm), sea, x => !New(x) || before.Contains(Same(x)));
    }

    static Archetype[] Offered(Archetype[] kinds, EveningRules rules) => kinds.Where(k => !rules.notOffered.Contains(k.Id)).ToArray();

    static string Same(Ask a) => $"{a.archetype}|{a.steps[0].what}|{a.steps[0].where}|{a.steps[^1].where}";

    static Ask Draw(Archetype[] kinds, AskSeed s, IAskWorld world, Func<Ask, bool> taken)
    {
        float pick = s.U(0) * kinds.Sum(k => k.Weight);
        int first = 0;
        for (; first < kinds.Length - 1; first++)
        {
            pick -= kinds[first].Weight;
            if (pick < 0f) break;
        }
        for (int k = 0; k < kinds.Length; k++)
        {
            var ask = kinds[(first + k) % kinds.Length].Make(s, world);
            if (ask != null && !taken(ask)) return ask;
        }
        return null;
    }
}
