// In the water beside her (PassengerVoyage): where they fell in, how they come to her as she goes by and have hold of her, how a hand held out has them by the arms and up in HaulsFor, and how without one they climb up by themselves.
using UnityEngine;

public sealed partial class PassengerVoyage
{
    bool FallsIn(int who, PassengerOne one, PassengerSeen s, PassengerSays says)
    {
        Becomes(one, PassengerIs.InTheWater, s.world);
        Does(PassengerDoes.HoldsOn, s.world);
        float side = Place.x < 0f ? -1f : 1f, a = s.heading * Mathf.Deg2Rad;
        var over = new Vector2(side * (PassengerSeats.WideOf(s.railed) + 0.5f), Place.y);
        told.from = World.Wrap(s.at + new Vector2(over.x * Mathf.Cos(a) + over.y * Mathf.Sin(a), over.y * Mathf.Cos(a) - over.x * Mathf.Sin(a)));
        told.holdsHer = says == PassengerSays.Over;
        Say(who, says, PassengerTold.Everybody, s.world);
        return true;
    }

    bool Hangs(int who, PassengerOne one, PassengerSeen s)
    {
        if (!s.raft || Left(s)) return AshoreAgain(who, one, s);
        if (!told.holdsHer)
        {
            var off = World.Offset(told.from, s.at);
            float gone = (float)(s.world - one.since) * Swims, far = off.magnitude - PassengerSeats.LongOf(s.railed);
            if (far - gone > ReachesHer) return false;
            told.holdsHer = true;
            one.since = s.world;
            return true;
        }
        if (s.heel > RightAt)
        {
            if (told.hauledBy == PassengerTold.Nobody) return false;
            told.hauledBy = PassengerTold.Nobody;
            return true;
        }
        if (told.hauledBy != PassengerTold.Nobody) return s.world - told.hauledSince >= HaulsFor && IsUp(who, one, s, true);
        foreach (var c in s.crew)
        {
            if (!c.handOut && !c.raised || World.Distance(c.at, s.at) > PassengerSeats.LongOf(s.railed) + HauledWithin) continue;
            if (c.aboard && !s.railed && Mathf.Abs(c.on.x - (Place.x < 0f ? -1f : 1f) * PassengerSeats.HalfWide) > HandsWithin) continue;
            (told.hauledBy, told.hauledSince, told.hauledTo) = (c.id, s.world, c.aboard ? c.on : new Vector2(0f, Place.y));
            return true;
        }
        return s.world - one.since >= ClimbsAfter && IsUp(who, one, s, false);
    }

    bool IsUp(int who, PassengerOne one, PassengerSeen s, bool hauled)
    {
        bool over = told.said.Count > 0 && PassengerWords.Named(told.said[told.said.Count - 1].line)?.when == PassengerSays.Over;
        Becomes(one, PassengerIs.Aboard, s.world);
        Does(PassengerDoes.Sits, s.world);
        (told.holdsHer, told.hauledBy) = (false, PassengerTold.Nobody);
        quiet = QuietFrom;
        Say(who, over ? PassengerSays.Righted : hauled ? PassengerSays.Hauled : PassengerSays.Climbed, PassengerTold.Everybody, s.world);
        return true;
    }
}
