using UnityEngine;

// Those who sail along in the water and up a boat's side (PassengerAlive): swimming with the head out and the legs behind, holding her side, drawn up over her outermost log by the two hands that have their arms (HaulOver), and on the way onto the ship or off her.
public sealed partial class PassengerAlive
{
    LiveNow OnTheShipsWay(int who, PassengerTold told, PassengerScene g, Vector3[] way, float gone, float pace, float since)
    {
        var at = DeckWays.Along(way, gone, out _);
        var local = g.raft.Local(at);
        bool deck = Mathf.Abs(local.x) < PassengerSeats.ShipHalfWide && Mathf.Abs(local.z) < PassengerSeats.ShipHalfLong, gangway = g.gangway != null;
        if (!deck && !gangway && Mathf.Abs(local.x) < PassengerSeats.ShipHalfWide + PassengerWays.OutOfHerSide + 0.05f && Mathf.Abs(local.z - ShipPlan.GangwayPort) < 0.2f)
        {
            var climbs = One(who, at, g.raft.Heading + (local.x < 0f ? 90f : -90f), "down the side, going", Posture.Go, 0.0, gone / 0.35f);
            climbs.actTime = gone / 0.35f;
            climbs.wet = true;
            return climbs;
        }
        var n = Goes(who, way, gone, "walking", pace);
        if (deck || gangway || g.villages[told.all[who].shore] is not { } village) return n;
        float ground = village.High(Flat(n.at));
        if (PassengerWays.Swims(ground, g.sea, Tall(who))) return Swimming(who, n, g, since);
        n.at.y = Mathf.Max(ground, g.sea - Tall(who) * PassengerWays.SwimsDeep);
        return n;
    }

    LiveNow OntoTheShip(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        var way = PassengerWays.OntoTheShip(g, g.asks[one.shore], told.seat);
        float all = DeckWays.Length(way), pace = all / Mathf.Max(0.1f, one.takes);
        return OnTheShipsWay(who, told, g, way, Mathf.Min(all, pace * since), pace, since);
    }

    public const float SwimsAt = 48f, HeadOut = 0.16f;

    LiveNow Swimming(int who, LiveNow n, PassengerScene g, float since)
    {
        float tilt = SwimsAt * Mathf.Deg2Rad, tall = Tall(who) * VillageLife.EyeHigh;
        var ahead = Quaternion.Euler(0f, n.turn, 0f) * Vector3.forward;
        n.walks = false;
        n.act = PersonActs.Of("swimming, standing");
        n.actTime = since;
        n.tipped = Quaternion.Euler(0f, n.turn, 0f) * Quaternion.Euler(SwimsAt, 0f, 0f);
        n.at -= ahead * (tall * Mathf.Sin(tilt));
        n.at.y = g.sea + HeadOut + 0.03f * Mathf.Sin(since * 4.2f) - tall * Mathf.Cos(tilt);
        n.wet = true;
        return n;
    }

    LiveNow InTheWater(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        float side = told.seat.x < 0f ? -1f : 1f, held = PassengerSeats.WideOf(told.railed) + Held - PassengerSeats.HalfWide, tall = Tall(who);
        var beside = new Vector3(side * held, 0f, told.holdsHer ? HoldsAt : Mathf.Clamp(told.seat.y, HoldsAt, -HoldsAt));
        if (told.hauledBy != PassengerTold.Nobody && !told.railed) return Hauled(who, told, g, (float)(world - told.hauledSince));
        var hold = g.raft.at + Quaternion.Euler(0f, g.raft.Heading, 0f) * beside;
        if (!told.holdsHer)
        {
            var from = g.inScene(told.from);
            var fell = new Vector3(from.x, 0f, from.y);
            var way = hold - fell;
            way.y = 0f;
            var swims = new LiveNow { seen = true, share = 1f, at = fell + Vector3.ClampMagnitude(way, since * PassengerVoyage.Swims), turn = Turn(way.sqrMagnitude > 0.01f ? way : g.raft.at - fell), seat = PersonActing.SeatHigh, mood = FaceShape.Surprise, feels = 0.8f, looks = g.raft.at + Vector3.up };
            float ahead = tall * VillageLife.EyeHigh * Mathf.Sin(SwimsAt * Mathf.Deg2Rad);
            swims.at += Vector3.ClampMagnitude(way.normalized * ahead, Mathf.Max(0f, way.magnitude - since * PassengerVoyage.Swims));
            return Swimming(who, swims, g, since);
        }
        hold.y = g.sea - tall * Neck + 0.04f * Mathf.Sin((float)(world * 1.7 % 6.2831853));
        return new LiveNow { seen = true, share = 1f, act = PersonActs.Of("holding her side, standing"), actTime = (float)(world % 1000.0), at = hold, turn = Turn(g.raft.at - hold - Quaternion.Euler(0f, g.raft.Heading, 0f) * Vector3.forward * -beside.z), seat = PersonActing.SeatHigh, wet = true, mood = FaceShape.Laugh, feels = 0.8f, looks = g.raft.at + Vector3.up };
    }

    public const float HoldsAt = -0.9f;

    static float Side(PassengerTold told) => told.seat.x < 0f ? -1f : 1f;

    static (Vector3 feet, Quaternion turned) Hauled(PassengerTold told, PassengerScene g, float tall, float since)
    {
        float side = Side(told), along = Mathf.Lerp(told.holdsHer ? HoldsAt : told.seat.y, Mathf.Clamp(told.hauledTo.y, HoldsAt, -HoldsAt), PersonTurns.Soft(since / 0.6f));
        var hanging = g.raft.Local(g.raft.at + Quaternion.Euler(0f, g.raft.Heading, 0f) * new Vector3(side * Held, 0f, HoldsAt) + Vector3.up * (g.sea - g.raft.at.y - tall * Neck));
        hanging.z = along;
        return HaulOver.At(since, hanging, side, PassengerSeats.HalfWide, along, OnHer(told.seat, false), tall);
    }

    LiveNow Hauled(int who, PassengerTold told, PassengerScene g, float since)
    {
        var (feet, turned) = Hauled(told, g, Tall(who), since);
        var n = new LiveNow { seen = true, share = 1f, act = PersonActs.Of("hauled in, standing"), actTime = since, at = g.raft.World(feet), turn = g.raft.Heading + (Side(told) < 0f ? 90f : -90f), seat = PersonActing.SeatHigh, wet = true, mood = FaceShape.Laugh, feels = 0.9f, tipped = g.raft.turn * turned };
        if (since < Changes) (n.was, n.wasTime, n.wasSeat, n.share) = (PersonActs.Of("holding her side, standing"), since, n.seat, since / Changes);
        return n;
    }

    public (Vector3 left, Vector3 right, Vector3 inboard, float share)? HaulingHands(PassengerTold told, PassengerScene g, double world)
    {
        int who = told.Along;
        if (who < 0 || told.railed || !g.raft.there || told.hauledBy == PassengerTold.Nobody || told.all[who].at != PassengerIs.InTheWater) return null;
        float since = (float)(world - told.hauledSince), side = Side(told);
        var (feet, turned) = Hauled(told, g, Tall(who), since);
        var frame = life.people[who].frame;
        Vector3 Hand(int i) => g.raft.World(HaulOver.Wrist(frame, feet, turned, i, since));
        var (a, b) = (Hand(0), Hand(1));
        bool swapped = Vector3.Dot(b - a, g.raft.turn * new Vector3(0f, 0f, side)) < 0f;
        return (swapped ? b : a, swapped ? a : b, g.raft.turn * new Vector3(-side, 0f, 0f), HaulOver.Held(since));
    }
}
