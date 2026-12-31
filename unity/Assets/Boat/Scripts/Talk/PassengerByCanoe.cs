using UnityEngine;

// The part of a voyage in the village's own canoe (PassengerVoyage, PassengerCanoe). A ship that lies too far off to swim to: whoever asked is paddled out to her side and climbs up, and whoever she has brought calls the canoe out, waits aboard till it is there, climbs down and is paddled in; if she sails off first the canoe turns round, with whoever is in it. And a crew that has come by a boat too small for a third: whoever is visiting comes down to it once, says so once, and goes home next morning with somebody of that village in its canoe, unless by then the crew lies there with a boat that can take them; the canoe is out of sight before it is half way, and they are home after CrossesFor.
public sealed partial class PassengerVoyage
{
    public const float CrossesFor = 1200f, CanoeFrom = 5.9f, WaitsTill = 9f, SailsOffAt = 1.2f, StandsReady = 4f;
    bool tells;

    bool Canoes(PassengerSeen s)
    {
        bool did = false;
        for (int k = 0; k < told.canoes.Length; k++)
        {
            if (told.canoes[k] is not { } c || !c.Over(s.world) || c.rider >= 0 && told.all[c.rider].at is PassengerIs.Boards or PassengerIs.ComesAshore && told.way == null) continue;
            told.canoes[k] = null;
            did = true;
        }
        for (int who = 0; who < told.all.Length; who++)
            if (told.all[who].at == PassengerIs.Stays && told.all[who].canoeOn >= 0) did |= SetsOutByCanoe(who, told.all[who], s);
        return did;
    }

    bool SetsOutByCanoe(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.day < one.canoeOn || s.hour < CanoeFrom || s.hour > PromisedTo || s.storm || s.awaySoon[who] && s.hour < WaitsTill) return false;
        if (s.raft && s.atShore == one.shore)
        {
            one.canoeOn = -1;
            return true;
        }
        if (s.away[who] is { } canoe && told.canoes[canoe.shore] == null)
        {
            double from = s.world + WaitsForThem(canoe, s.awayTo[who], who);
            told.canoes[canoe.shore] = canoe.SetsOut(who, from, from + CrossesFor * 2.0 - canoe.Reaches);
        }
        (one.canoeOn, one.takes) = (-1, CrossesFor);
        Becomes(one, PassengerIs.ByCanoe, s.world);
        return true;
    }

    public static int WhoSeesItIsTooSmall(PassengerTold told, PassengerSeen s)
    {
        if (s.tooSmallAt == PassengerShores.Nowhere || s.storm || s.hour < AsksFrom || s.hour > EveningTo) return -1;
        for (int who = 0; who < told.all.Length; who++)
            if (told.all[who] is { at: PassengerIs.Stays, canoeOn: < 0 } one && one.shore == s.tooSmallAt && s.up[who]) return who;
        return -1;
    }

    bool ComesToSayItIsTooSmall(PassengerSeen s)
    {
        int who = WhoSeesItIsTooSmall(told, s);
        if (who < 0 || Nearest(s, s.asks[s.tooSmallAt], AsksWithin, c => !c.aboard && !c.swims) == null) return false;
        var one = told.all[who];
        (one.askedOn, one.met, one.takes) = (s.day, false, s.comesFrom / PassengerPaces.Runs(who));
        (tells, asks, quiet) = (true, false, GoesAfter);
        Becomes(one, PassengerIs.Asks, s.world);
        return true;
    }

    bool SaysItIsTooSmall(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.world - one.since < one.takes) return false;
        if (!asks)
        {
            if (Nearest(s, s.asks[one.shore], Earshot, c => true) == null) return !(tells = false) && GoesBack(who, one, s);
            asks = true;
            one.canoeOn = s.day + 1;
            return Say(who, PassengerSays.TooSmall, PassengerTold.Everybody, s.world);
        }
        quiet -= s.real;
        if (quiet > 0f) return false;
        tells = false;
        return GoesBack(who, one, s);
    }

    static float WaitsForThem(PassengerCanoe canoe, float metres, int who) => Mathf.Max(0f, metres / PassengerPaces.Walks(who) + StandsReady - canoe.AfloatAfter);

    PassengerCanoe Brings(int who) => told.CanoeOf(who) is { far: false } c ? c : null;

    bool MayBeFetched(PassengerSeen s) => !s.storm && s.railed && s.canoe != null && s.atShore == s.canoe.shore && told.canoes[s.canoe.shore] == null;

    bool PaddledToHer(int who, PassengerOne one, PassengerSeen s)
    {
        double from = s.world + WaitsForThem(s.canoe, s.toTheCanoe, who);
        var canoe = s.canoe.SetsOut(who, from, from + s.canoe.Reaches + PassengerCanoe.ClimbsFor);
        told.canoes[canoe.shore] = canoe;
        IsTaken(who, one, s, null, (float)(from - s.world) + canoe.Reaches + PassengerCanoe.ClimbsFor + s.onHer / PassengerPaces.Walks(who));
        return true;
    }

    bool LeftInTheCanoe(int who, PassengerOne one, PassengerSeen s)
    {
        if (Brings(who) is not { } canoe || canoe.GoesBack(s.world) || canoe.IsThere(s.world)) return false;
        bool sits = canoe.InTheWater(s.world);
        float gone = canoe.Gone(s.world);
        canoe.TurnsBack(s.world);
        if (!sits)
        {
            canoe.rider = PassengerTold.Nobody;
            return GoesBack(who, one, s);
        }
        one.takes = gone - canoe.AfloatAfter + s.comesFrom / PassengerPaces.Walks(who);
        Becomes(one, PassengerIs.ComesAshore, s.world);
        return true;
    }

    bool SailsOff(int who, PassengerSeen s)
    {
        if (Brings(who) is not { } canoe || canoe.GoesBack(s.world) || s.raft && s.atShore == canoe.shore && s.speed < SailsOffAt) return false;
        canoe.TurnsBack(s.world);
        canoe.rider = PassengerTold.Nobody;
        return true;
    }

    bool CallsTheCanoe(int who, PassengerSeen s)
    {
        if (Brings(who) != null || !MayBeFetched(s)) return false;
        told.canoes[s.canoe.shore] = s.canoe.SetsOut(who, s.world, PassengerCanoe.NotYet);
        Once(who, PassengerSays.CanoeComes, s.world);
        return true;
    }

    float? FetchedIn(int who, PassengerSeen s)
    {
        if (Brings(who) is not { } canoe || !canoe.IsThere(s.world)) return null;
        float down = PassengerPaces.Runs(who);
        canoe.leaves = s.world + s.onHer / down + PassengerCanoe.ClimbsFor;
        return s.onHer / down + PassengerCanoe.ClimbsFor + canoe.Paddling + PassengerCanoe.StepsInFor + s.fromTheCanoe / down;
    }
}
