using UnityEngine;

// Those who sail along on the land (PassengerAlive): met by whoever they came for, on the way back to their day, and on a shore told of doing what they came for and waiting by the boat.
public sealed partial class PassengerAlive
{
    public (LiveNow kin, LiveNow came)? Meeting(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        if (one.at == PassengerIs.GoesHome && one.met) since += PassengerMeets.Lasts(who);
        else if (one.at is not (PassengerIs.Stays or PassengerIs.IsMet)) return null;
        if (since > PassengerMeets.Lasts(who) + PassengerMeets.GoesOn || g.villages[one.shore] is not { } village) return null;
        var kin = village.life.people[PassengersKept.MeetsThem(who, one.shore)];
        var stood = village.life.Now(kin, g.t[one.shore] - since);
        if (!stood.seen || stood.Abed)
        {
            if (one.at == PassengerIs.Stays) return null;
            var door = Door(village, kin.index);
            stood = new LiveNow { seen = true, share = 1f, act = PersonActs.Of("listening, standing"), at = door, turn = Turn(g.asks[one.shore] - door), seat = PersonActing.SeatHigh };
        }
        var both = PassengerMeets.At(who, stood, ByTheirSide(g, who, one.shore, -since).at, kin.frame.height, Tall(who), Mathf.Min(since, PassengerMeets.Lasts(who)), told.brings && PassengerTold.GoesToAShore(who));
        if (since > PassengerMeets.Lasts(who)) both.kin = PassengerMeets.GoesBackTo(village.life.Now(kin, g.t[one.shore]), stood, since - PassengerMeets.Lasts(who));
        return both;
    }

    LiveNow GoesBack(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        var way = Way(who, told, g, one.met ? ByTheirSide(g, who, one.shore, -since, true).at : g.asks[one.shore], g.villages[one.shore], one.met ? OwnPlace(g, who, one.takes - since) : PlaceAt(g, told, who, one.takes - since));
        float all = DeckWays.Length(way), pace = all / Mathf.Max(0.1f, one.takes);
        return Goes(who, way, Mathf.Min(all, pace * since), "walking", pace);
    }

    LiveNow LooksRound(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        var toLand = g.inScene(told.goalAt);
        float inland = Turn(new Vector3(toLand.x, 0f, toLand.y) - g.looksAt);
        var kind = told.Want?.kind ?? WantKind.See;
        LiveNow n = kind switch
        {
            WantKind.Fetch when since > 4f => One(who, g.looksAt, inland + 50f, "pulling a stalk", Posture.Squat, world, since),
            WantKind.Stand when since > 12f => One(who, g.looksAt, inland + 180f, "arms round the knees", Posture.KneesUp, world, since),
            WantKind.See when since < 7f => One(who, g.looksAt, inland, "shading the eyes", Posture.Stand, world, since),
            _ => One(who, g.looksAt, inland + (kind == WantKind.Stand ? 150f : 0f), kind == WantKind.See ? "hands on the hips" : "listening", Posture.Stand, world, since),
        };
        float changed = kind == WantKind.Fetch ? 4f : kind == WantKind.Stand ? 12f : float.PositiveInfinity;
        if (since > changed && since < changed + SettlesFor) (n.was, n.wasTime, n.wasSeat, n.share) = (PersonActs.Of("listening, standing"), 0f, n.seat, (since - changed) / SettlesFor);
        bool glad = told.Want is { glad: true };
        if (since > PassengerVoyage.SaysAfter) (n.mood, n.feels) = glad ? (FaceShape.Laugh, 0.6f) : (FaceShape.Tired, 0.4f);
        return n;
    }

    (ShoreWay on, ShoreWay back) turned;

    ShoreWay BackTo(ShoreWay on)
    {
        if (turned.on != on) turned = (on, on.Back());
        return turned.back;
    }

    LiveNow WaitsByHer(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        var one = told.all[who];
        var by = g.asks[PassengerShores.Told];
        if (since < one.takes)
        {
            if (told.on != null) return OnTheWay(who, g, g.villages[PassengerShores.Told], BackTo(told.on), since, PassengerPaces.Walks(who), "walking");
            var way = Way(who, told, g, g.looksAt, g.villages[PassengerShores.Told], by);
            float all = DeckWays.Length(way);
            return Goes(who, way, all * since / one.takes, "walking", all / one.takes);
        }
        float turn = g.raft.there ? Turn(g.raft.at - by) : 0f;
        var n = Stays(who, by, turn + 25f, Posture.KneesUp, sits, world);
        return AboardAlive.Upright(n, since - one.takes, SettlesFor);
    }
}
