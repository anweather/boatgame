using System.Collections.Generic;
using UnityEngine;

// The part of a voyage that is on land (PassengerVoyage). Whoever asked the board for something that grows on a shore, flax or resin, comes to choose it themselves. Home's weaver chooses among the shores the crew has been told of and has not walked, by what they have asked least of yet, goes ashore there with the crew, does what they came for, is glad or is not (PassengerWants), and waits by the boat until somebody of the crew is aboard; there and back is one voyage, so nothing is said twice in it; on another of those shores they find something to want as well. A crew that leaves without them is called after, and a while later home's fishers have fetched them, which the crew hears of. Whoever is asked for in the evening promises the morning. And whoever comes to somebody is met first and spoken to after a while: the child at once, the old ones after a silence.
public sealed partial class PassengerVoyage
{
    public const float FirstLight = 5.1f, PromisedTo = 11f, EveningTo = 21.4f, GoesAfter = 7f, SetsOutWithin = 3f, LooksFor = 24f, SaysAfter = 8f, FetchedAfter = 150f, SilentFor = 5.5f, ThenTells = 7f, SaidAtOnce = 1.2f, ChildMetFor = 3.4f, MetFor = 8.5f;

    public static float MetAtHomeFor(int who) => who == PassengerWords.Keo ? ChildMetFor : MetFor;

    readonly List<ShoreHeardOf> heardOf = new();
    readonly List<(double at, PassengerLine line)> later = new();
    float gone;

    static bool Evening(PassengerSeen s) => s.hour > AsksTo && (s.hour < EveningTo || CastsOff(s));

    static bool SomebodyPromised(PassengerTold told, int day)
    {
        foreach (var one in told.all)
            if (one.promised == day) return true;
        return false;
    }

    static bool Wishes(PassengerTold told, int who, PassengerSeen s)
    {
        if (!PassengerTold.GoesToAShore(who)) return who == PassengerWords.Keo || told.all[who].at == PassengerIs.Stays || told.all[PassengerWords.Keo].voyages > 0;
        foreach (var x in s.told)
            if (Theirs(who, x)) return true;
        return false;
    }

    static bool Theirs(int who, ShoreHeardOf x) => x.good == null ? who == PassengerWords.Weaver && !x.walked : who == PassengerWants.Asker(x.good);

    static bool AskedFor(int who, PassengerSeen s)
    {
        foreach (var x in s.told)
            if (x.good != null && who == PassengerWants.Asker(x.good)) return true;
        return false;
    }

    ShoreHeardOf? Heard(long key)
    {
        foreach (var x in heardOf)
            if (x.key == key) return x;
        return null;
    }

    int LastAsked(PassengerWant want) => told.spoken.TryGetValue(want.asks.name, out int v) ? v : -1;

    PassengerWant OfTheBoards(string good)
    {
        PassengerWant best = null;
        foreach (var want in PassengerWants.Of(good))
            if (best == null || LastAsked(want) < LastAsked(best)) best = want;
        return best;
    }

    PassengerWant WantOn(string land)
    {
        PassengerWant best = null;
        foreach (var from in new[] { land, PassengerWants.AnyLand })
            foreach (var want in PassengerWants.Of(from))
                if (LastAsked(want) < (best == null ? from == PassengerWants.AnyLand ? int.MaxValue : 0 : LastAsked(best))) best = want;
        return best;
    }

    bool Chooses(int who, PassengerSeen s)
    {
        ShoreHeardOf? best = null;
        PassengerWant want = null;
        foreach (var x in s.told)
        {
            if (!Theirs(who, x)) continue;
            var its = x.good != null ? OfTheBoards(x.good) : WantOn(x.land);
            if (best is { good: not null } && x.good == null) continue;
            if (best != null && (best.Value.good != null || x.good == null) && (LastAsked(its) > LastAsked(want) || LastAsked(its) == LastAsked(want) && World.Distance(s.at, x.at) >= World.Distance(s.at, best.Value.at))) continue;
            (best, want) = (x, its);
        }
        if (best is not { } goal) return false;
        Goes(goal, want);
        return true;
    }

    void Goes(ShoreHeardOf to, PassengerWant want) => (told.goal, told.goalAt, told.goalHalf, told.want) = (to.key, to.at, to.half, want.name);

    bool IsTheGoal(SeaSight x) => told.goal != 0L && x.key == PassengerShores.SightOf(told.goal);

    bool TheyLongFor(int who, SeaSight x) => told.Toward(who) == PassengerShores.Told ? x.kind == SeaSightKind.Isle && IsTheGoal(x) : x.kind == SeaSightKind.Shore && x.key == told.Toward(who);

    bool IsTheGoal(long here)
    {
        if (here == told.goal) return true;
        if (Heard(here) is not { } other) return false;
        Goes(other, WantOn(other.land));
        told.spoken[told.Want.asks.name] = told.voyage;
        return false;
    }

    bool Lies(PassengerOne one, PassengerSeen s) => one.shore == PassengerShores.Told ? s.toldHere == told.goal : s.atShore == one.shore;

    static bool SetsOut(PassengerSeen s) => Nearest(s, s.at, PassengerSeats.LongOf(s.railed) + SetsOutWithin, c => true) != null;

    bool LooksRound(int who, PassengerOne one, PassengerSeen s)
    {
        double since = s.world - one.since;
        if (!asks && since >= SaysAfter)
        {
            asks = true;
            if (told.Want is { } want) return Say(want.there, PassengerTold.Everybody, s.world);
        }
        if (since < LooksFor) return false;
        one.takes = told.on?.Lasts(PassengerPaces.Walks(who)) ?? s.toTheirs / PassengerPaces.Walks(who);
        (asks, gone) = (false, 0f);
        told.brings = told.Want is { glad: true, kind: WantKind.Fetch };
        Becomes(one, PassengerIs.WaitsByHer, s.world);
        return true;
    }

    bool WaitsByHer(int who, PassengerOne one, PassengerSeen s)
    {
        bool lies = s.raft && Lies(one, s), aboard = false;
        foreach (var c in s.crew) aboard |= c.aboard;
        if (!lies)
        {
            gone += s.real;
            if (gone > FetchedAfter)
            {
                told.BringsHome(s.day);
                return Fetched(who, one, s);
            }
            return gone > CallsAfterFor && Once(who, PassengerSays.CallsAfter, s.world);
        }
        gone = 0f;
        if (s.world - one.since < one.takes) return false;
        return aboard ? GoesAboard(who, one, s) : Once(who, PassengerSays.Waits, s.world);
    }

    const float CallsAfterFor = 1f;

    bool Once(int who, PassengerSays when, double world) => !SaidThisVoyage(who, when) && Say(who, when, PassengerTold.Everybody, world);

    bool Fetched(int who, PassengerOne one, PassengerSeen s)
    {
        (one.shore, one.left, one.cameOn) = (PassengerShores.Home, true, s.day);
        (one.at, one.since) = (PassengerIs.Home, s.world);
        homeAgain.Add((who, told.goalAt));
        return true;
    }

    bool IsMet(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.world - one.since < MetAtHomeFor(who)) return false;
        told.BringsHome(s.day);
        one.met = true;
        one.takes = s.toOwn / PassengerPaces.Walks(who);
        Becomes(one, PassengerIs.GoesHome, s.world);
        return true;
    }

    void Meets(int who, PassengerOne one, double world)
    {
        later.Clear();
        if (PassengerTold.GoesToAShore(who) && told.Want is { } want)
        {
            Later(Next(who, want.glad ? PassengerSays.MetGlad : PassengerSays.MetNot), world + SilentFor * 0.5);
            Later(want.after, world + SilentFor * 0.5 + ThenTells);
            return;
        }
        bool there = one.at == PassengerIs.Stays;
        Later(Next(who, there ? PassengerSays.Met : PassengerSays.MetAgain), world + (who == PassengerWords.NetMender && there ? SilentFor : SaidAtOnce));
    }

    void Later(PassengerLine line, double at)
    {
        if (line != null) later.Add((at, line));
    }

    bool SaysLate(double world)
    {
        if (later.Count == 0 || world < later[0].at) return false;
        var line = later[0].line;
        later.RemoveAt(0);
        return Say(line, PassengerTold.Everybody, world);
    }
}
