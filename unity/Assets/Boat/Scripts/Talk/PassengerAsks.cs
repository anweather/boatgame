// How somebody asks to come along (PassengerVoyage): who of those who may comes down first (whoever has promised, then who wants to go where something of the crew's is meant for, then who wants to see a shore told of), what they say by day, of an evening and at first light, what a raised hand does and what none does, how one stands aside for the next, and the way aboard.
using UnityEngine;

public sealed partial class PassengerVoyage
{
    public static bool May(PassengerTold told, int who, PassengerSeen s)
    {
        var one = told.all[who];
        if (one.shore != s.atShore || !(one.at is PassengerIs.Home or PassengerIs.Stays)) return false;
        if (one.promised == s.day) return s.hour > FirstLight && s.hour < PromisedTo;
        if (one.cameOn == s.day || !Wishes(told, who, s)) return false;
        if (Evening(s)) return !s.eveningTaken && !(one.askedOn == s.day && s.world - one.since < AsksFor) && !SomebodyPromised(told, s.day + 1);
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
        if (!s.raft || s.atShore == PassengerShores.Nowhere || s.toTheRaft > (s.railed ? CallsFromAShip : CallsFrom) || s.storm) return false;
        int who = Next(told, s);
        if (who < 0) return false;
        var one = told.all[who];
        bool promised = one.promised == s.day;
        var to = Nearest(s, s.asks[s.atShore], AsksWithin, c => !c.aboard && !c.swims);
        if (!promised && to == null) return false;
        if (PassengerTold.GoesToAShore(who) && !Chooses(who, s)) return false;
        one.askedOn = s.day;
        one.met = false;
        one.takes = s.comesFrom / PassengerPaces.Runs(who);
        (asks, asked, untold, quiet, evening) = (false, false, false, AsksAgain, Evening(s) && !promised);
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
        if (!PassengerTold.GoesToAShore(who)) return Say(who, told.Rests(who) == PassengerIs.Stays ? PassengerSays.AsksHome : PassengerSays.Asks, to, s.world);
        if (!one.left) return Say(told.Want.asks, to, s.world);
        (one.left, quiet, untold) = (false, GoesAfter, true);
        return Say(who, PassengerSays.WasLeft, to, s.world);
    }

    bool GoesBack(int who, PassengerOne one, PassengerSeen s)
    {
        one.takes = s.comesFrom / PassengerPaces.Walks(who);
        Becomes(one, PassengerIs.GoesHome, s.world);
        return true;
    }

    bool Waits(int who, PassengerOne one, PassengerSeen s)
    {
        var at = s.asks[one.shore];
        bool here = s.raft && s.atShore == one.shore, tomorrow = one.promised > s.day, promised = one.promised == s.day;
        if (s.world - one.since >= one.takes) quiet -= s.real;
        bool hand = here && Nearest(s, at, HandWithin, c => Meant(c, at)) != null;
        if (tomorrow)
        {
            if (hand && !one.agreed)
            {
                one.agreed = true;
                quiet = GoesAfter;
                return Say(who, PassengerSays.Agreed, PassengerTold.Everybody, s.world);
            }
            return (quiet <= 0f || !here || s.storm) && GoesBack(who, one, s);
        }
        if (hand || promised && asks && one.agreed && here && SetsOut(s)) return GoesAboard(who, one, s);
        bool aside = asks && !one.agreed && s.world - askedAt > StandsAsideAfter && Next(told, s) >= 0;
        if (!here || s.storm || aside || (promised ? s.hour > PromisedTo : !evening && s.hour >= AsksUntil || s.world - one.since > one.takes + AsksFor)) return GoesBack(who, one, s);
        if (asks ? asked || quiet > 0f || promised && !untold : quiet >= AsksAgain) return false;
        if (Nearest(s, at, AsksWithin, c => !c.swims) is not { } to) return false;
        if (!asks) return SaysTheirAsk(who, one, to.id, s);
        asked = true;
        return untold ? Say(told.Want.asks, to.id, s.world) : Say(who, PassengerSays.AsksOnce, to.id, s.world);
    }

    bool GoesAboard(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.looking) return false;
        if (s.noWayToHer) return Once(who, PassengerSays.NoWayToHer, s.world);
        if (one.shore != PassengerShores.Told) told.voyage++;
        Aboard();
        (told.seat, told.boat, told.railed) = (s.seat, s.boat, s.railed);
        told.way = s.toHer;
        one.takes = (told.way?.Lasts(PassengerPaces.Walks(who)) ?? 0f) + s.toTheRaft / PassengerPaces.Walks(who) + StepsAboard;
        one.steered = false;
        Becomes(one, PassengerIs.Boards, s.world);
        Does(PassengerDoes.Sits, s.world);
        return true;
    }

    bool Boards(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.world - one.since < one.takes)
        {
            if (s.raft && Lies(one, s)) return false;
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
