// How somebody asks to come along (PassengerVoyage): who of those who may comes down first (whoever has promised, then who wants to go where something of the crew's is meant for, then who wants to see a shore told of), what they say by day, of an evening and at first light, what a raised hand does and what none does, how one stands aside for the next, and the way aboard. A crew that casts off after dark is called to from the shore by whoever would have asked, if they are still up.
using UnityEngine;

public sealed partial class PassengerVoyage
{
    public static bool May(PassengerTold told, int who, PassengerSeen s)
    {
        var one = told.all[who];
        if (one.shore != s.atShore || !(one.at is PassengerIs.Home or PassengerIs.Stays)) return false;
        if (one.promised == s.day) return s.hour > FirstLight && s.hour < PromisedTo;
        if (one.cameOn == s.day || !Wishes(told, who, s)) return false;
        if (Evening(s)) return s.up[who] && !s.eveningTaken && !(one.askedOn == s.day && s.world - one.since < AsksFor) && !SomebodyPromised(told, s.day + 1);
        return one.askedOn != s.day && s.hour >= AsksFrom && s.hour <= AsksTo;
    }

    static int Order(PassengerTold told, int who, PassengerSeen s)
    {
        int toward = told.Toward(who), first = told.all[who].promised == s.day ? 0 : toward == s.carriesFor || AskedFor(who, s) ? 1 : s.carriesFor == PassengerShores.Nowhere && toward == PassengerShores.Told ? 2 : 3;
        return first * 1000 + told.all[who].voyages;
    }

    public static int Next(PassengerTold told, PassengerSeen s)
    {
        int who = -1;
        for (int i = 0; i < told.all.Length; i++)
            if (May(told, i, s) && (who < 0 || Order(told, i, s) < Order(told, who, s))) who = i;
        return who;
    }

    bool Asks(PassengerSeen s)
    {
        if (ComesToSayItIsTooSmall(s)) return true;
        if (!s.raft || s.atShore == PassengerShores.Nowhere || s.toTheRaft > (s.railed ? CallsFromAShip : CallsFrom) || s.storm) return false;
        int who = Next(told, s);
        if (who < 0) return false;
        var one = told.all[who];
        bool promised = one.promised == s.day, evening = Evening(s);
        var to = Nearest(s, s.asks[s.atShore], AsksWithin, c => !c.aboard && !c.swims);
        if (!promised && to == null && !(evening && CastsOff(s))) return false;
        if (PassengerTold.GoesToAShore(who) && !Chooses(who, s)) return false;
        one.askedOn = s.day;
        one.met = false;
        one.takes = s.comesFrom / PassengerPaces.Runs(who);
        (asks, asked, untold, tells, quiet, this.evening) = (false, false, false, false, AsksAgain, evening && !promised);
        Becomes(one, PassengerIs.Asks, s.world);
        return one.takes > 0f || to == null || SaysTheirAsk(who, one, to.Value.id, s);
    }

    bool SaysTheirAsk(int who, PassengerOne one, int to, PassengerSeen s)
    {
        (asks, askedAt) = (true, s.world);
        if (one.promised == s.day)
        {
            (quiet, untold) = (GoesAfter, PassengerTold.GoesToAShore(who));
            return Say(who, PassengerSays.Morning, to, s.world);
        }
        if (evening)
        {
            one.promised = s.day + 1;
            one.agreed = false;
            quiet = GoesAfter;
            return Say(who, PassengerSays.InTheMorning, to, s.world);
        }
        if (!one.left) return SaysTheAsk(who, to, s.world);
        (one.left, quiet, untold) = (false, GoesAfter, true);
        return Say(who, PassengerSays.WasLeft, to, s.world);
    }

    bool SaysTheAsk(int who, int to, double world) => PassengerTold.GoesToAShore(who) ? Say(told.Want.asks, to, world) : Say(who, told.Rests(who) == PassengerIs.Stays ? PassengerSays.AsksHome : PassengerSays.Asks, to, world);

    static bool CastsOff(PassengerSeen s) => s.crew.Exists(c => c.aboard);

    bool CallsAcross(int who, PassengerOne one, PassengerSeen s)
    {
        float far = World.Distance(s.at, s.asks[one.shore]);
        if (!s.raft || far > Earshot || s.storm) return GoesBack(who, one, s);
        return (s.world - one.since >= one.takes || far > CallsBefore) && SaysTheirAsk(who, one, PassengerTold.Everybody, s);
    }

    bool? SheDriftsOff(int who, PassengerOne one, PassengerSeen s)
    {
        if (!asks || s.storm || !s.raft || CastsOff(s) || World.Distance(s.at, s.asks[one.shore]) > SeenDriftingTo) return null;
        if (drifts) return quiet > 0f ? false : ComesAgain(who, one, s);
        (drifts, quiet) = (true, GoesAfter);
        return Say(who, PassengerSays.SheDrifts, PassengerTold.Everybody, s.world);
    }

    bool ComesAgain(int who, PassengerOne one, PassengerSeen s)
    {
        (drifts, one.askedOn) = (false, -1);
        return GoesBack(who, one, s);
    }

    bool GoesBack(int who, PassengerOne one, PassengerSeen s)
    {
        one.takes = s.comesFrom / PassengerPaces.Walks(who);
        Becomes(one, PassengerIs.GoesHome, s.world);
        return true;
    }

    bool Waits(int who, PassengerOne one, PassengerSeen s)
    {
        if (tells) return SaysItIsTooSmall(who, one, s);
        var at = s.asks[one.shore];
        bool here = s.raft && s.atShore == one.shore, tomorrow = one.promised > s.day, promised = one.promised == s.day;
        if (s.world - one.since >= one.takes) quiet -= s.real;
        bool hand = here && Nearest(s, at, HandWithin, c => Meant(c, at)) != null;
        if (evening && !asks && CastsOff(s)) return CallsAcross(who, one, s);
        if (tomorrow)
        {
            if ((hand || Answers(at, s)) && !one.agreed)
            {
                one.agreed = true;
                quiet = GoesAfter;
                return Say(who, PassengerSays.Agreed, PassengerTold.Everybody, s.world);
            }
            return (quiet <= 0f || !here && !CastsOff(s) || s.storm) && GoesBack(who, one, s);
        }
        if (hand || promised && asks && one.agreed && here && SetsOut(s)) return GoesAboard(who, one, s);
        bool aside = asks && !one.agreed && s.world - askedAt > StandsAsideAfter && Next(told, s) >= 0;
        if (!here && SheDriftsOff(who, one, s) is { } said) return said;
        drifts = false;
        if (!here || s.storm || aside || (promised ? s.hour > PromisedTo : !evening && s.hour >= AsksUntil || s.world - one.since > one.takes + AsksFor)) return GoesBack(who, one, s);
        if (asks ? asked || quiet > 0f || promised && !untold : quiet >= AsksAgain) return false;
        if (Nearest(s, at, AsksWithin, c => !c.swims) is not { } to) return false;
        if (!asks) return SaysTheirAsk(who, one, to.id, s);
        asked = true;
        return untold ? SaysTheAsk(who, to.id, s.world) : Say(who, PassengerSays.AsksOnce, to.id, s.world);
    }

    bool GoesAboard(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.looking) return false;
        if (s.noWayToHer) return MayBeFetched(s) ? PaddledToHer(who, one, s) : Once(who, PassengerSays.NoWayToHer, s.world);
        IsTaken(who, one, s, s.toHer, (s.toHer?.Lasts(PassengerPaces.Walks(who)) ?? 0f) + s.toTheRaft / PassengerPaces.Walks(who) + StepsAboard);
        return true;
    }

    static bool Answers(Vector2 at, PassengerSeen s) => s.crew.Exists(c => c.aboard && c.raised && World.Distance(c.at, at) < Earshot && Mathf.Abs(Mathf.DeltaAngle(c.looks, Bearing(c.at, at))) < MeansThem);

    void IsTaken(int who, PassengerOne one, PassengerSeen s, ShoreWay way, float takes)
    {
        if (one.shore != PassengerShores.Told) told.voyage++;
        Aboard();
        (told.seat, told.boat, told.railed) = (s.seat, s.boat, s.railed);
        (told.atTheRail, told.walkedAt) = (false, 0.0);
        told.way = way;
        (one.takes, one.canoeOn) = (takes, -1);
        one.steered = false;
        Becomes(one, PassengerIs.Boards, s.world);
        Does(PassengerDoes.Sits, s.world);
    }

    bool Boards(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.world - one.since < one.takes)
        {
            if (s.raft && Lies(one, s)) return false;
            if (LeftInTheCanoe(who, one, s)) return true;
            if (Brings(who) != null) return false;
            if (one.shore != PassengerShores.Told) return GoesBack(who, one, s);
            one.takes = 0f;
            Becomes(one, PassengerIs.WaitsByHer, s.world);
            return true;
        }
        one.voyages++;
        (one.promised, one.agreed) = (-1, false);
        Becomes(one, PassengerIs.Aboard, s.world);
        return true;
    }
}
