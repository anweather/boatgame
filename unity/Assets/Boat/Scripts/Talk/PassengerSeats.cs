using System.Collections.Generic;
using UnityEngine;

// Where somebody who sails along sits on the raft (-somebody-comes): never where an oar, the rudder, the mast or the sail as it swings needs room (UnderTheSail), nor on a cross beam or what lies there or in anybody's place, but the freest place left of her logs, first the port side between the oar and the aft beam; the child's place by the rudder is on that beam, across the rudder from whoever holds it. A friend's own raft is built as hers is. On the ship (OnTheShip) they sit on her main deck, on the first of a few places that is free, each clear of her ropes and rope ladders, the hatch, the gangway and all that lies there, and far under the eyes of whoever is at the wheel; where the raft has them get up she has them walk to her rail (RailOf) and stand there. In the boat's own frame, x to starboard and z to the bow.
public static class PassengerSeats
{
    public const float HalfWide = 1.2f, HalfLong = 2f, Edge = 0.22f, Room = 0.42f, Every = 0.1f, OarsFrom = 0.32f, OarsHalf = 0.42f, MastAt = 1.4f, MastRoom = 0.4f, TillerTo = -1.05f, TillerHalf = 0.4f, PassesOff = 26f, BeamAt = 1.28f, BeamRoom = 0.27f, BeamHigh = 0.15f, SailReaches = 1.85f, SailFrom = 30f, SailTill = 104f;
    public static readonly Vector2 ByTheRudder = new(-0.3f, -BeamAt - 0.03f), Rather = new(-0.8f, -0.72f);

    public static readonly (Vector2 at, float round)[] OfTheRaftMade =
    {
        (new(0.67f, 0.71f), 0.34f), (new(-0.71f, 0.7f), 0.34f), (new(-1f, -1.55f), 0.42f), (new(-1f, -0.85f), 0.42f), (new(1f, -1.55f), 0.42f), (new(1f, -0.85f), 0.42f), (new(0f, 1.8f), 0.1f),
    };

    public const float ShipHalfWide = 3.4f, ShipHalfLong = 14f;

    public static readonly Vector2[] OnTheShip = { new(-2.1f, -0.9f), new(2.1f, -0.9f), new(2.1f, 3.3f), new(-1.6f, 3.4f), new(-2.1f, -3f) };
    public static readonly Vector2[] AtTheRail = { new(-2.87f, -5.6f), new(2.87f, -5.6f), new(2.61f, 6.4f), new(-2.61f, 6.4f) };

    public static Vector2 RailOf(Vector2 seat)
    {
        var best = AtTheRail[0];
        foreach (var p in AtTheRail)
            if (p.x * seat.x > 0f && (p - seat).magnitude < (best.x * seat.x > 0f ? (best - seat).magnitude : float.PositiveInfinity)) best = p;
        return best;
    }

    public const float ByTheEdge = 1.18f, MastWants = 0.62f;
    public static readonly Vector2 ByTheMast = new(0f, MastAt - 0.3f);

    public static Vector2 PlaceOf(PassengerTold told) => told.does switch
    {
        _ when told.atTheRail => RailOf(told.seat),
        PassengerDoes.AtTheRudder or PassengerDoes.Steers => ByTheRudder,
        PassengerDoes.Trails => new Vector2(told.seat.x < 0f ? -ByTheEdge : ByTheEdge, told.seat.y),
        PassengerDoes.Naps when told.atTheMast => ByTheMast,
        _ => told.seat,
    };

    public static float WideOf(bool ship) => ship ? ShipHalfWide : HalfWide;

    public static float LongOf(bool ship) => ship ? ShipHalfLong : HalfLong;

    public static Vector2 FreeOnTheShip(IReadOnlyList<(Vector2 at, float round)> taken)
    {
        foreach (var p in OnTheShip)
        {
            bool free = true;
            foreach (var (at, round) in taken) free &= (p - at).magnitude > round + Room;
            if (free) return p;
        }
        return OnTheShip[0];
    }

    public static bool InTheWay(Vector2 p) =>
        Mathf.Abs(p.x) > HalfWide - Edge || Mathf.Abs(p.y) > HalfLong - Edge
        || Mathf.Abs(p.y) < OarsHalf && Mathf.Abs(p.x) > OarsFrom
        || Mathf.Abs(p.x) < Room && p.y < OarsHalf && p.y > -OarsHalf - Room
        || Mathf.Abs(p.x) < TillerHalf && p.y < TillerTo
        || Mathf.Abs(Mathf.Abs(p.y) - BeamAt) < BeamRoom
        || UnderTheSail(p)
        || (p - new Vector2(0f, MastAt)).magnitude < MastRoom;

    public static bool UnderTheSail(Vector2 p)
    {
        float aft = MastAt - p.y;
        return new Vector2(p.x, aft).magnitude < SailReaches && Mathf.Atan2(Mathf.Abs(p.x), aft) * Mathf.Rad2Deg is > SailFrom and < SailTill;
    }

    public static Vector2 Free(IReadOnlyList<(Vector2 at, float round)> taken, Vector2? kept = null)
    {
        float Clear(Vector2 p)
        {
            float clear = Room;
            foreach (var (at, round) in taken) clear = Mathf.Min(clear, (p - at).magnitude - round);
            return clear;
        }
        if (kept is { } same && !InTheWay(same) && Clear(same) >= Room * 0.8f) return same;
        var best = Rather;
        float most = float.NegativeInfinity;
        for (float x = -HalfWide + Edge; x <= HalfWide - Edge + 1e-3f; x += Every)
            for (float z = -HalfLong + Edge; z <= HalfLong - Edge + 1e-3f; z += Every)
            {
                var p = new Vector2(x, z);
                if (InTheWay(p)) continue;
                float score = Clear(p) - 0.03f * (p - Rather).magnitude;
                if (score > most) (most, best) = (score, p);
            }
        return best;
    }
}
