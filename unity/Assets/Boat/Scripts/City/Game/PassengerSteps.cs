using System.Collections.Generic;
using UnityEngine;

// Those who sail along on the way between a boat and the land as it was found for them (PassengerAlive; ShoreWay, StepsAshore): off her logs, wading with their feet on the ground, swimming where it is deep, over a gap in one jump, up a ledge with hands and feet, and round what stands there; each move goes over into the next, and the way back is the same one turned round.
public sealed partial class PassengerAlive
{
    public const float GoesOver = 0.5f, Tread = 0.24f, JumpsHigh = 0.32f;

    readonly Dictionary<ShoreWay, (Vector2 from, ShoreWay way)> here = new();

    ShoreWay Here(ShoreWay told, PassengerScene g)
    {
        var from = g.inScene(told.From);
        if (here.TryGetValue(told, out var known) && known.from == from) return known.way;
        if (here.Count > 8) here.Clear();
        var way = told.Moved(g.inScene);
        here[told] = (from, way);
        return way;
    }

    float FeetAt(int who, LiveVillage by, PassengerScene g, Vector2 p) => Mathf.Max(by.High(p), g.sea - Tall(who) * PassengerWays.SwimsDeep);

    float Treads(int who, LiveVillage by, PassengerScene g, Vector2 p, Vector2 ahead)
    {
        float under = FeetAt(who, by, g, p), before = FeetAt(who, by, g, p + ahead), behind = FeetAt(who, by, g, p - ahead);
        return under + (Mathf.Clamp(before - under, -StepsAshore.StepsUp, StepsAshore.StepsUp) + Mathf.Clamp(behind - under, -StepsAshore.StepsUp, StepsAshore.StepsUp)) * 0.25f;
    }

    string ActOf(int who, ShoreMove how) => how switch
    {
        ShoreMove.Wades => "wading, going",
        ShoreMove.Climbs => "down the side, going",
        _ => Going(who),
    };

    LiveNow OnTheWay(int who, PassengerScene g, LiveVillage by, ShoreWay told, float seconds, float pace, string goes = null)
    {
        var way = Here(told, g);
        var n = Moves(who, g, by, way, seconds, pace, goes);
        float changed = way.ChangedAt(seconds, pace);
        return seconds - changed < GoesOver ? GoesInto(Moves(who, g, by, way, changed - 0.01f, pace, goes), n, seconds - changed) : n;
    }

    static LiveNow GoesInto(LiveNow last, LiveNow n, float since)
    {
        float u = since / GoesOver;
        if (u >= 1f) return n;
        float soft = PersonTurns.Soft(u);
        n.tipped = Quaternion.Slerp(last.Turned, n.Turned, soft);
        n.at = Vector3.Lerp(last.at, n.at, soft);
        (n.was, n.wasTime, n.wasSeat, n.share) = (last.act, last.actTime, last.seat, soft);
        return n;
    }

    LiveNow Moves(int who, PassengerScene g, LiveVillage by, ShoreWay way, float seconds, float pace, string goes)
    {
        var (at, from, to, how, share) = way.At(seconds, pace);
        bool offHer = from == way.From, ontoHer = to == way.To && way.points.Count > 1;
        var ahead = way.At(seconds + 0.45f, pace).at - at;
        if (ahead.sqrMagnitude < 1e-3f) ahead = to - from;
        float turn = Turn(new Vector3(ahead.x, 0f, ahead.y)), a = End(from, offHer), b = End(to, ontoHer), stride = VillageLife.StrideMetres * life.people[who].frame.share;
        string named = how is ShoreMove.Walks or ShoreMove.Jumps or ShoreMove.Swims && goes != null ? goes : ActOf(who, how);
        var act = PersonActs.Of(named);
        float going = how == ShoreMove.Wades ? pace * ShoreWay.WadesAt : pace;
        var n = new LiveNow { seen = true, walks = true, share = 1f, pace = going, act = act, actTime = how == ShoreMove.Climbs ? seconds : seconds * going / (stride * act.stride) * act.seconds, at = new Vector3(at.x, Treads(who, by, g, at, ahead.normalized * Tread), at.y), turn = turn, seat = PersonActing.SeatHigh };
        n.wet = how is ShoreMove.Wades or ShoreMove.Swims or ShoreMove.Climbs;
        if (how == ShoreMove.Jumps) n.at.y = Mathf.Lerp(a, b, share) + JumpsHigh * 4f * share * (1f - share);
        else if (how == ShoreMove.Climbs) n.at.y = Mathf.Lerp(a, b, PersonTurns.Soft(share / 0.8f));
        else if (how == ShoreMove.Swims) return Swimming(who, n, g, seconds);
        return n;

        float End(Vector2 p, bool hers) => hers && !g.railed && g.raft.there && ByHer(p, g) ? g.sea + RaftHigh : FeetAt(who, by, g, p);
    }

    static bool ByHer(Vector2 p, PassengerScene g) => g.raft.Local(new Vector3(p.x, g.raft.at.y, p.y)) is var l && Mathf.Abs(l.x) < PassengerSeats.WideOf(g.railed) + 1f && Mathf.Abs(l.z) < PassengerSeats.LongOf(g.railed) + 1f;

    LiveNow OffHerAndUp(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        var village = g.villages[one.shore];
        float pace = PassengerPaces.Runs(who), left = since;
        var off = told.railed && g.raft.there ? PassengerWays.OffTheShip(g, told.seat) : new[] { g.raft.there ? g.raft.World(OnHer(told.seat, false)) : Vector3.zero, OverHer(g, g.inScene(told.way.From)) };
        float metres = DeckWays.Length(off), onHer = PassengerVoyage.StepsAboard + (told.railed ? metres / pace : 0f);
        if (left < onHer) return g.raft.there ? told.railed ? OnTheShipsWay(who, told, g, off, metres * left / onHer, metres / onHer, since) : Goes(who, off, metres * left / onHer, "walking", metres / onHer) : default;
        left -= onHer;
        float up = told.way.Lasts(pace);
        if (left < up)
        {
            var goes = OnTheWay(who, g, village, told.way, left, pace, Goes(who, told));
            return Glad(told.railed && g.raft.there ? GoesInto(OnTheShipsWay(who, told, g, off, metres, metres / onHer, since), goes, left) : goes);
        }
        left -= up;
        if (told.on != null && one.shore == PassengerShores.Told) return Glad(OnTheWay(who, g, village, told.on, Mathf.Min(left, told.on.Lasts(pace)), pace));
        var shore = g.inScene(told.way.To);
        var way = Way(who, told, g, new Vector3(shore.x, village.High(shore), shore.y), village, PlaceAt(g, told, who, one.takes - since));
        float all = DeckWays.Length(way), takes = Mathf.Max(0.1f, one.takes - onHer - up);
        var n = Goes(who, way, all * Mathf.Clamp01(left / takes), Goes(who, told), all / takes);
        if (PassengerWays.Swims(village.High(Flat(n.at)), g.sea, Tall(who))) return Glad(Swimming(who, n, g, left));
        n.at.y = Mathf.Max(n.at.y, g.sea - Tall(who) * PassengerWays.SwimsDeep);
        return Glad(n);
    }

    static string Goes(int who, PassengerTold told) => told.brings && PassengerTold.GoesToAShore(who) ? "carrying a bundle, going" : Going(who);

    static Vector3 OverHer(PassengerScene g, Vector2 p) => new(p.x, g.sea + RaftHigh, p.y);

    static LiveNow Glad(LiveNow n)
    {
        (n.mood, n.feels) = (FaceShape.Laugh, 0.8f);
        return n;
    }

    LiveNow DownAndAboard(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        float pace = PassengerPaces.Walks(who), down = told.way.Lasts(pace), left = since - down;
        if (left < 0f) return OnTheWay(who, g, g.villages[one.shore], told.way, since, pace, one.Bundle || told.brings ? "carrying a bundle, going" : "walking");
        var from = OverHer(g, g.inScene(told.way.To));
        if (told.railed)
        {
            var deck = PassengerWays.UpTheShip(g, told.seat);
            float all = DeckWays.Length(deck), takes = Mathf.Max(0.1f, one.takes - down);
            return GoesInto(OnTheWay(who, g, g.villages[one.shore], told.way, down, pace), OnTheShipsWay(who, told, g, deck, all * Mathf.Clamp01(left / takes), all / takes, since), left);
        }
        var over = new[] { from, g.raft.World(OnHer(told.seat, false)) };
        float far = DeckWays.Length(over);
        return Goes(who, over, far * Mathf.Clamp01(left / PassengerVoyage.StepsAboard), "walking", far / PassengerVoyage.StepsAboard);
    }
}
