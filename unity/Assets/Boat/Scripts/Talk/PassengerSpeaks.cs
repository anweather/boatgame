using System.Collections.Generic;
using UnityEngine;

// What whoever sails along says, and when (PassengerVoyage): first of all the shore they long for, then who sits by them in a gust, a land that is not the one meant; else, once the quiet is over, one thing: what lies ahead that nobody of the crew has looked at, the rarest first and with their arm along the way to it, or how they are, or whether they may hold the rudder too, or something of the one friend to the other, or something of their own. Of the lines that fit, the one longest unsaid, and none a second time in one voyage.
public sealed partial class PassengerVoyage
{
    bool Speaks(int who, PassengerOne one, PassengerSeen s, bool held)
    {
        quiet -= s.real;
        still += s.real;
        if (FirstSightOfTheShore(who, s)) return true;
        if (rough > HoldsFrom && held && !wasHeld && quiet < QuietFrom - Shortly && Fresh(who, PassengerSays.Beside))
        {
            wasHeld = true;
            return After(Say(who, PassengerSays.Beside, Beside(s), s.world));
        }
        if (rough < HoldsTo) wasHeld = false;
        if ((s.otherLand || PassengerTold.GoesToAShore(who) && s.atShore == PassengerShores.Near) && s.speed < SlowUnder && Fresh(who, PassengerSays.WrongShore)) return After(Say(who, PassengerSays.WrongShore, PassengerTold.Everybody, s.world));
        bool begun = SaidThisVoyage(who, PassengerSays.Boards);
        if (quiet <= 0f && !begun) return After(Say(who, PassengerSays.Boards, PassengerTold.Everybody, s.world));
        if (begun && !s.Dark && told.does is not (PassengerDoes.Sick or PassengerDoes.Sleeps or PassengerDoes.Naps or PassengerDoes.Sings) && PointsAtSomething(who, s)) return true;
        if (quiet > 0f) return false;
        bool idle = told.does is PassengerDoes.Sits or PassengerDoes.Stands;
        if (idle && chatted >= ChatsFor && PassesTheTime(who, one, s)) return true;
        if (!After(told.does switch
        {
            PassengerDoes.Sick => Say(who, PassengerSays.Swell, PassengerTold.Everybody, s.world),
            PassengerDoes.Cold => Say(who, PassengerSays.Rain, PassengerTold.Everybody, s.world),
            PassengerDoes.Sleeps => false,
            _ when Passes(told.does) => false,
            _ when s.Dark => Say(who, PassengerSays.Night, PassengerTold.Everybody, s.world),
            PassengerDoes.HoldsOn => false,
            _ => WantsTheRudder(who, s) || OfTheOther(who, s) || Say(who, PassengerSays.Own, PassengerTold.Everybody, s.world),
        })) return idle && PassesTheTime(who, one, s);
        chatted++;
        return true;
    }

    bool SaidThisVoyage(int who, PassengerSays when)
    {
        foreach (var l in PassengerWords.Of(who, when))
            if (told.spoken.TryGetValue(l.name, out int v) && v == told.voyage) return true;
        return false;
    }

    bool After(bool said)
    {
        if (said) (quiet, still) = (Mathf.Lerp(QuietFrom, QuietTo, U(2)), 0f);
        return said;
    }

    bool FirstSightOfTheShore(int who, PassengerSeen s)
    {
        if (s.Dark) return false;
        var says = told.Toward(who) == PassengerTold.OwnShore(who) ? PassengerSays.ShoreAgain : PassengerSays.Shore;
        if (SaidThisVoyage(who, says)) return false;
        foreach (var x in s.sights)
        {
            if (!TheyLongFor(who, x) || World.Distance(s.at, x.at) > Mathf.Min(IsTheGoal(x) ? told.goalHalf + SeaSight.Palms : x.seenFrom, s.seesTo)) continue;
            Points(x, s.world);
            return After(Say(who, says, PassengerTold.Everybody, s.world));
        }
        return false;
    }

    void Points(SeaSight x, double world)
    {
        shown.Add(x.key);
        (told.sight, told.sightAt, told.sightHigh) = (x.kind, x.at, Mathf.Max(0.5f, x.high));
        if (told.does is PassengerDoes.Sits or PassengerDoes.Stands or PassengerDoes.Points || Passes(told.does)) (told.does, told.doesSince) = (PassengerDoes.Points, world);
    }

    static int Rare(SeaSightKind kind) => kind switch { SeaSightKind.Whale => 0, SeaSightKind.Sail => 1, SeaSightKind.Seals => 2, SeaSightKind.Mast => 3, SeaSightKind.Gulls => 4, SeaSightKind.Isle => 5, _ => 6 };

    bool PointsAtSomething(int who, PassengerSeen s)
    {
        bool speaks = quiet <= SightsSooner;
        if (still < ArmAfter) return false;
        SeaSight? best = null;
        float least = float.PositiveInfinity;
        foreach (var x in s.sights)
        {
            float far = World.Distance(s.at, x.at);
            if (x.kind == SeaSightKind.Shore || TheyLongFor(who, x) || pointed.Contains(x.key) || !speaks && shown.Contains(x.key) || far < Closest || far > Mathf.Min(x.seenFrom, s.seesTo)) continue;
            if (noticed.TryGetValue(x.key, out float looked) && looked > NoticedAfter || Mathf.Abs(Mathf.DeltaAngle(s.heading, Bearing(s.at, x.at))) > Aside || speaks && !Fresh(who, SaysOf(x.kind))) continue;
            float score = Rare(x.kind) + far / 10000f;
            if (score < least) (least, best) = (score, x);
        }
        if (best is not { } it) return false;
        Points(it, s.world);
        still = 0f;
        if (speaks) pointed.Add(it.key);
        return !speaks || After(Say(who, SaysOf(it.kind), PassengerTold.Everybody, s.world));
    }

    static PassengerSays SaysOf(SeaSightKind kind) => kind switch
    {
        SeaSightKind.Seals => PassengerSays.Seals,
        SeaSightKind.Gulls => PassengerSays.Gulls,
        SeaSightKind.Mast => PassengerSays.Mast,
        SeaSightKind.Isle => PassengerSays.Isle,
        SeaSightKind.Sail => PassengerSays.Sail,
        SeaSightKind.Whale => PassengerSays.Whale,
        _ => PassengerSays.Rock,
    };

    bool WantsTheRudder(int who, PassengerSeen s)
    {
        if (who != PassengerWords.Keo || s.railed || offered || calm < CalmFor) return false;
        foreach (var c in s.crew)
            if (c.steers) return offered = Say(who, PassengerSays.Rudder, c.id, s.world);
        return false;
    }

    bool OfTheOther(int who, PassengerSeen s)
    {
        int aboard = 0;
        foreach (var c in s.crew) aboard += c.aboard ? 1 : 0;
        if (aboard < 2) return false;
        PassengerCrew? to = null;
        float least = float.PositiveInfinity;
        foreach (var c in s.crew)
            if (c.aboard && c.id != spokeOf && (c.on - Place).magnitude is var far && far < least) (least, to) = (far, c);
        if (to is not { } hears) return false;
        foreach (var c in s.crew)
        {
            if (!c.aboard || c.id == hears.id) continue;
            var says = swam.Contains(c.id) && Fresh(who, PassengerSays.OtherSwam) ? PassengerSays.OtherSwam
                : rowed.Contains(c.id) && Fresh(who, PassengerSays.OtherRowed) ? PassengerSays.OtherRowed
                : steered.Contains(c.id) && Fresh(who, PassengerSays.OtherSteered) ? PassengerSays.OtherSteered
                : sat.TryGetValue(c.id, out float long_) && long_ > SatFor && Fresh(who, PassengerSays.OtherSat) ? PassengerSays.OtherSat : PassengerSays.Other;
            if (!Say(who, says, hears.id, s.world)) return false;
            spokeOf = hears.id;
            return true;
        }
        return false;
    }

    public bool Fresh(int who, PassengerSays when) => Next(who, when) != null;

    PassengerLine Next(int who, PassengerSays when)
    {
        PassengerLine best = null;
        int oldest = int.MaxValue;
        foreach (var l in PassengerWords.Of(who, when))
        {
            int last = told.spoken.TryGetValue(l.name, out int v) ? v : -1;
            if (last == told.voyage && told.voyage > 0 || last >= oldest) continue;
            (oldest, best) = (last, l);
        }
        return best;
    }

    bool Say(int who, PassengerSays when, int to, double world)
    {
        return Next(who, when) is { } line && Say(line, to, world);
    }

    bool Say(PassengerLine line, int to, double world)
    {
        told.Says(line, to, world);
        return true;
    }
}
