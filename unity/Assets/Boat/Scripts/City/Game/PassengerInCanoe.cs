using UnityEngine;

// Those who sail along in the village's own canoe (PassengerAlive; PassengerCanoe has the seconds, CanoeFinds the way): the canoe herself on the sand and on the sea, whoever paddles her walking to her, pushing her down, stepping in and paddling, and whoever rides with them waiting at the water's edge, sitting before them, climbing up the ship's side or down it, and walking up the beach. She is a boat with two bows: going back nobody turns her, they turn round in her; one with a float beside her lies with it away from the ship. All of it comes from the canoe as told, so every machine has all three in the same place.
public sealed partial class PassengerAlive
{
    public const float CanoeDraws = 0.14f, Behind = 0.45f, TurnsIn = 3f, AlongHerSide = 6f, WaitsAside = 1.15f, WaitsUp = 1.4f, FacesAbout = 1.6f, StepsOver = 1.2f;
    const int PaddlersThwart = 0, RidersThwart = 2;

    static float Heads(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    static float Nearer(float to, float turn) => Mathf.Abs(Mathf.DeltaAngle(turn, to)) > 90f ? to + 180f : to;

    static Vector2 Heading(PassengerCanoe c, float metres)
    {
        var way = c.Along(metres + TurnsIn).at - c.Along(metres - TurnsIn).at;
        return way.sqrMagnitude > 1e-4f ? way.normalized : c.Along(metres).way;
    }

    public (Vector3 at, Quaternion turn, float out_) CanoeAt(PassengerCanoe c, PassengerScene g, LiveVillage village, double world)
    {
        float metres = c.MetresGone(world), ways = Heads(Heading(c, metres)), all = c.Sand + c.Water;
        var at = g.inScene(c.Along(metres).at);
        float first = Nearer(Heads(Heading(c, 0f)), c.homeTurn), flips = Mathf.DeltaAngle(first, Heads(Heading(c, 0f))) is > 90f or < -90f ? 180f : 0f, turn = Mathf.LerpAngle(c.homeTurn, ways + flips, PersonTurns.Soft(metres / TurnsIn));
        if (!c.far && g.raft.there)
        {
            float beside = c.HasAFloat ? g.raft.Heading + (c.side < 0f ? 180f : 0f) : Nearer(g.raft.Heading, turn);
            turn = Mathf.LerpAngle(turn, beside, PersonTurns.Soft(1f - (all - metres) / AlongHerSide));
            ways = turn - flips;
        }
        var ahead = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * (c.length * 0.4f);
        float High(Vector3 off) => new Vector2(at.x + off.x, at.y + off.z) is var p ? Mathf.Max(village.High(p) + 0.02f, g.seaAt(p) - CanoeDraws) : 0f;
        float bow = High(ahead), stern = High(-ahead);
        return (new Vector3(at.x, (bow + stern) * 0.5f, at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(Mathf.Atan2(stern - bow, c.length * 0.8f) * Mathf.Rad2Deg, 0f, 0f), ways);
    }

    static Vector3 Thwart(PassengerCanoe c, (Vector3 at, Quaternion turn, float out_) lies, int which)
    {
        float along = PaddleStroke.Thwart(c.length, which);
        return lies.at + lies.turn * new Vector3(0f, PaddleStroke.Floor, (Mathf.Abs(Mathf.DeltaAngle(Turn(lies.turn * Vector3.forward), lies.out_)) > 90f ? -1f : 1f) * along);
    }

    static LiveNow InHer(PassengerCanoe c, (Vector3 at, Quaternion turn, float out_) lies, int thwart, double world, string act, float actTime)
    {
        float back = c.GoesBack(world) ? PersonTurns.Soft((float)(world - c.leaves) / FacesAbout) : 0f, turn = lies.out_ + 180f * back;
        var level = Quaternion.Euler(0f, Turn(lies.turn * Vector3.forward), 0f);
        var tilt = lies.turn * Quaternion.Inverse(level);
        return new LiveNow { seen = true, share = 1f, act = PersonActs.Of(act), actTime = actTime, at = Thwart(c, lies, thwart), turn = turn, tipped = tilt * Quaternion.Euler(0f, turn, 0f), seat = PaddleStroke.Seat };
    }

    static LiveNow Steps(LiveNow from, LiveNow to, float u)
    {
        float soft = PersonTurns.Soft(u);
        var n = u < 0.5f ? from : to;
        (n.at, n.tipped) = (Vector3.Lerp(from.at, to.at, soft), Quaternion.Slerp(from.Turned, to.Turned, soft));
        (n.act, n.actTime, n.seat) = (to.act, to.actTime, to.seat);
        (n.was, n.wasTime, n.wasSeat, n.share, n.walks) = (from.act, from.actTime, from.seat, soft, false);
        return n;
    }

    static Vector3 OnTheSand(LiveVillage village, PassengerScene g, Vector2 p, float tall) => new(p.x, Mathf.Max(village.High(p), g.sea - tall * PassengerWays.SwimsDeep), p.y);

    LiveNow PushesHer(PassengerCanoe c, PassengerScene g, LiveVillage village, double world, float height)
    {
        var lies = CanoeAt(c, g, village, world);
        float sign = c.GoesBack(world) ? -1f : 1f, metres = c.MetresGone(world);
        var way = Heading(c, metres);
        var on = new Vector2(lies.at.x, lies.at.z) - way * (sign * (c.length * 0.5f + Behind));
        var act = VillageLife.ActFor("pushing a boat", Posture.Go);
        return new LiveNow { seen = true, walks = true, share = 1f, pace = PassengerCanoe.PushesAt, act = act, actTime = (float)(world % 600.0) * act.seconds * PassengerCanoe.PushesAt / (VillageLife.StrideMetres * act.stride), at = OnTheSand(village, g, on, height), turn = Heads(way * sign), seat = PersonActing.SeatHigh };
    }

    public LiveNow Paddler(PassengerCanoe c, PassengerScene g, double world)
    {
        var village = g.villages[c.shore];
        var one = village.life.people[c.paddler];
        float gone = c.Gone(world), height = one.frame.height;
        if (c.OutOfSight(world) || c.Over(world)) return default;
        if (gone >= c.AfloatAfter)
        {
            var lies = CanoeAt(c, g, village, world);
            bool there = c.StageAt(world) == CanoeStage.AtTheEnd;
            var sits = InHer(c, lies, PaddlersThwart, world, there ? "hands on the knees, on a seat" : PaddlingHands.Paddling, there ? (float)(world % 600.0) : Mathf.Repeat((float)(world % 6000.0), PaddleStroke.Loop));
            float u = (gone - c.AfloatAfter) / PassengerCanoe.StepsInFor;
            return u >= 1f ? sits : Steps(PushesHer(c, g, village, world, height), sits, u);
        }
        if (gone >= c.walk) return PushesHer(c, g, village, world, height);
        bool back = c.GoesBack(world);
        var by = PushesHer(c, g, village, back ? c.leaves + c.Gone(c.leaves) - c.walk : c.began + c.walk, height).at;
        double set = back ? c.leaves + c.Gone(c.leaves) : c.began;
        var day = village.life.Now(one, g.t[c.shore] + (float)(set - world));
        var to = day.seen ? day.at : Door(village, c.paddler);
        var path = back ? WayUp(village, by, to) : WayUp(village, to, by);
        float all = DeckWays.Length(path), share = Mathf.Clamp01(gone / Mathf.Max(0.1f, c.walk));
        var act = PersonActs.Of("walking");
        float metres = all * (back ? 1f - share : share), pace = all / Mathf.Max(0.1f, c.walk);
        return new LiveNow { seen = true, walks = true, share = 1f, pace = pace, act = act, actTime = metres / (VillageLife.StrideMetres * act.stride * one.frame.share) * act.seconds, at = DeckWays.Along(path, metres, out _), turn = Turn(DeckWays.Heads(path, metres, 0.6f)), seat = PersonActing.SeatHigh };
    }

    public static Vector3 StepsInFrom(PassengerCanoe c, PassengerScene g, LiveVillage village, float tall)
    {
        float metres = Mathf.Max(0f, c.Sand - c.length * 0.5f - WaitsUp);
        var way = Heading(c, metres);
        float side = Vector2.Dot(Flat(g.asks[c.shore]) - g.inScene(c.Along(metres).at), new Vector2(way.y, -way.x)) < 0f ? -1f : 1f;
        if (c.HasAFloat) side = Mathf.Abs(Mathf.DeltaAngle(Nearer(Heads(way), c.homeTurn), Heads(way))) > 90f ? 1f : -1f;
        return OnTheSand(village, g, g.inScene(c.Along(metres).at) + new Vector2(way.y, -way.x) * (side * WaitsAside), tall);
    }

    Vector3 WaitsForHer(PassengerCanoe c, PassengerScene g, LiveVillage village, int who) => StepsInFrom(c, g, village, Tall(who));

    LiveNow RidesIn(int who, PassengerCanoe c, PassengerScene g, LiveVillage village, double world)
    {
        var sits = InHer(c, CanoeAt(c, g, village, world), RidersThwart, world, "hands on the knees, on a seat", (float)(world % 600.0));
        (sits.mood, sits.feels) = (FaceShape.Smile, 0.6f);
        float u = (c.Gone(world) - c.AfloatAfter) / PassengerCanoe.StepsInFor;
        return u >= 1f ? sits : Steps(StandsBy(who, c, g, village, world), sits, u);
    }

    LiveNow StandsBy(int who, PassengerCanoe c, PassengerScene g, LiveVillage village, double world)
    {
        var at = WaitsForHer(c, g, village, who);
        return One(who, at, Turn(CanoeAt(c, g, village, world).at - at), "listening", Posture.Stand, world, 0f);
    }

    static float ClimbsUp(PassengerCanoe c, double world) => (float)(world - c.began) - c.Reaches;

    LiveNow OnHerSide(int who, PassengerTold told, PassengerCanoe c, PassengerScene g, LiveVillage village, double world, float climbed)
    {
        var sits = InHer(c, CanoeAt(c, g, village, world), RidersThwart, world, "hands on the knees, on a seat", (float)(world % 600.0));
        float out_ = c.side * (PassengerSeats.ShipHalfWide + PassengerWays.OutOfHerSide);
        var low = g.raft.World(new Vector3(out_, 0f, ShipPlan.GangwayPort));
        low.y = sits.at.y + 0.2f;
        var high = g.raft.World(new Vector3(out_, ShipPlan.MainDeck + 0.2f, ShipPlan.GangwayPort));
        var port = g.raft.World(new Vector3(c.side * PassengerWays.PortInboard, ShipPlan.MainDeck, ShipPlan.GangwayPort));
        float up = PassengerCanoe.ClimbsFor - 2f * StepsOver, facing = g.raft.Heading + (c.side < 0f ? 90f : -90f);
        LiveNow Hangs(float share) => One(who, Vector3.Lerp(low, high, share), facing, "down the side, going", Posture.Go, world, share * (high.y - low.y) / 0.35f);
        if (climbed < StepsOver) return Steps(sits, Hangs(0f), climbed / StepsOver);
        if (climbed < StepsOver + up) return Hangs((climbed - StepsOver) / up);
        return Steps(Hangs(1f), One(who, port, facing, "listening", Posture.Stand, world, 0f), (climbed - StepsOver - up) / StepsOver);
    }

    LiveNow OverHerDeck(int who, PassengerCanoe c, PassengerTold told, PassengerScene g, float metres, bool toTheSeat, float pace)
    {
        var way = System.Array.ConvertAll(PassengerWays.FromThePort(c.side, told.seat), g.raft.World);
        if (!toTheSeat) System.Array.Reverse(way);
        return Goes(who, way, Mathf.Clamp(metres, 0f, DeckWays.Length(way)), "walking", pace);
    }

    LiveNow PaddledOut(int who, PassengerTold told, PassengerCanoe c, PassengerScene g, double world, float since)
    {
        var village = g.villages[c.shore];
        if (c.IsThere(world) || c.GoesBack(world) && !c.far)
        {
            float climbed = ClimbsUp(c, world), pace = PassengerPaces.Walks(who);
            return climbed < PassengerCanoe.ClimbsFor ? OnHerSide(who, told, c, g, village, world, climbed) : OverHerDeck(who, c, told, g, (climbed - PassengerCanoe.ClimbsFor) * pace, true, pace);
        }
        if (c.InTheWater(world)) return RidesIn(who, c, g, village, world);
        var way = Way(who, told, g, c.far ? PlaceAt(g, told, who, -since) : g.asks[c.shore], village, WaitsForHer(c, g, village, who));
        float all = DeckWays.Length(way), walks = PassengerPaces.Walks(who);
        return since * walks < all ? Goes(who, way, since * walks, told.all[who].Bundle ? "carrying a bundle, going" : "walking", walks) : AboardAlive.Upright(StandsBy(who, c, g, village, world), since - all / walks, GetsUpFor);
    }

    LiveNow PaddledIn(int who, PassengerTold told, PassengerCanoe c, PassengerScene g, double world)
    {
        var one = told.all[who];
        var village = g.villages[c.shore];
        float before = (float)(c.leaves - world), pace = PassengerPaces.Runs(who);
        if (before > PassengerCanoe.ClimbsFor) return OverHerDeck(who, c, told, g, (float)(world - one.since) * pace, false, pace);
        if (before > 0f) return OnHerSide(who, told, c, g, village, world, before);
        if (c.InTheWater(world)) return RidesIn(who, c, g, village, world);
        float walked = (float)(world - c.leaves) - (c.Gone(c.leaves) - c.AfloatAfter), left = (float)(one.since + one.takes - world);
        var way = Way(who, told, g, WaitsForHer(c, g, village, who), village, PlaceAt(g, told, who, left));
        float all = DeckWays.Length(way), takes = Mathf.Max(0.1f, walked + left);
        return Glad(Goes(who, way, all * Mathf.Clamp01(walked / takes), Goes(who, told), all / takes));
    }

    LiveNow ByCanoe(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        var one = told.all[who];
        if (told.CanoeOf(who) is { far: true } c && c.shore == one.shore && !c.GoesBack(world) && g.villages[c.shore] != null) return c.OutOfSight(world) ? default : PaddledOut(who, told, c, g, world, since);
        int own = PassengerTold.OwnShore(who);
        if (g.villages[own] is not { } village) return default;
        var way = WayUp(village, g.asks[own], OwnPlace(g, who, one.takes - since));
        float left = (one.takes - since) * PassengerPaces.Walks(who), all = DeckWays.Length(way);
        return left < all ? Goes(who, way, all - left, "walking", PassengerPaces.Walks(who)) : default;
    }
}
