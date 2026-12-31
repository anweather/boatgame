using System.Threading.Tasks;
using UnityEngine;

// The way between the boat and the land for whoever sails along, asked for by the machine that decides (PassengerInPlay; StepsAshore): once she lies still at a shore they may go ashore on, or somebody stands there to come aboard, the ground round her is searched on a worker, and again when she has shifted or turned; until it is known nobody goes, and then the rule tells it to all with the rest. What it asks is the raised island's own ground, rocks and trunks (RoomAshore) and the village's houses, or the ground alone where no island is raised.
public sealed partial class PassengerInPlay
{
    public const float LiesStillUnder = 1f, Shifted = 0.8f, TurnedBy = 12f, StandsTall = 1.5f, ChildTall = 1.15f;

    struct Asked
    {
        public int shore, who;
        public long land;
        public Vector2 at;
        public float heading;
        public Vector2? to;
        public bool ship;

        public readonly bool Same(Asked o) => shore == o.shore && who == o.who && land == o.land && ship == o.ship && to.HasValue == o.to.HasValue && (at - o.at).magnitude < Shifted && Mathf.Abs(Mathf.DeltaAngle(heading, o.heading)) < TurnedBy && (to is not { } a || (a - o.to.Value).magnitude < Shifted);
    }

    Task<StepsAshore> searching;
    StepsAshore found;
    Asked asked;
    bool hasAsked;
    (RaisedIsland of, RoomAshore room) roomOn;

    Asked? WhatToAsk()
    {
        int who = Told.OnTheirWay;
        if (raft == null || who < 0 || seen.speed > LiesStillUnder) return null;
        var one = Told.all[who];
        var ask = new Asked { who = who, at = Flat(raft.transform.position), heading = PegPlan.Heading(raft.transform.forward), ship = scene.railed };
        if (one.at == PassengerIs.Aboard)
        {
            (ask.shore, ask.land) = seen.toldHere != 0L ? (PassengerShores.Told, seen.toldHere) : (seen.atShore, 0L);
            return ask.shore == PassengerShores.Nowhere ? null : ask;
        }
        if (one.at is not (PassengerIs.Asks or PassengerIs.WaitsByHer) || one.at == PassengerIs.WaitsByHer && Told.on == null) return null;
        (ask.shore, ask.land, ask.to) = (one.shore, one.shore == PassengerShores.Told ? Told.goal : 0L, Flat(scene.asks[one.shore]));
        return ask;
    }

    void FindsAWay()
    {
        (seen.way, seen.on, seen.toHer, seen.no, seen.noWayToHer, seen.looking) = (null, null, null, ShoreNo.None, false, false);
        if (WhatToAsk() is not { } now || scene.gangway != null) return;
        if (searching is { IsCompleted: true })
        {
            if (searching.IsFaulted) Debug.LogException(searching.Exception);
            (found, searching) = (searching.IsFaulted ? null : searching.Result, null);
        }
        if (searching == null && (!hasAsked || !asked.Same(now)))
        {
            (asked, hasAsked, found) = (now, true, null);
            Searches(now);
        }
        seen.looking = searching != null || !asked.Same(now);
        if (seen.looking || found == null) return;
        PassengerPlaces.Known(seen, found, now.to != null, World.Of);
    }

    void Searches(Asked now)
    {
        var village = now.shore == PassengerShores.Told ? null : scene.villages[now.shore];
        var island = Isles.At(now.at);
        var kept = roomOn;
        System.Func<Vector2, float> ground = village != null ? village.High : Ground;
        var inland = (now.shore == PassengerShores.Told ? World.InScene(LandOf(now.land)) : Flat(scene.asks[now.shore])) - now.at;
        float sea = theSea.Here ? theSea.Level : 0f, turn = now.heading * Mathf.Deg2Rad;
        var heading = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
        var from = now.ship ? Flat(PassengerWays.FootOfHerSide(scene, now.to == null ? Told.seat : seen.seat)) : now.at;
        searching = Task.Run(() =>
        {
            var room = island == null ? null : kept.of == island ? kept.room : new RoomAshore(island);
            if (room != null) roomOn = (island, room);
            float Free(Vector2 p)
            {
                if (village != null && village.Walled(p)) return -1f;
                float free = room?.At(p) ?? RoomAshore.Most;
                return now.ship ? Mathf.Min(free, OffHerHull(p - now.at, heading)) : free;
            }
            var steps = new StepsAshore(ground, Free, sea, now.who == PassengerWords.Keo ? ChildTall : StandsTall, from, now.ship);
            steps.Find(heading, now.ship ? 0.1f : PassengerSeats.HalfWide, now.ship ? 0.1f : PassengerSeats.HalfLong, PassengerAlive.RaftHigh, inland.normalized, now.to);
            return steps;
        });
    }

    static float OffHerHull(Vector2 off, Vector2 heading) => Mathf.Max(Mathf.Abs(Vector2.Dot(off, new Vector2(heading.y, -heading.x))) - PassengerSeats.ShipHalfWide, Mathf.Abs(Vector2.Dot(off, heading)) - PassengerSeats.ShipHalfLong) + StepsAshore.Room * 0.5f;

    Vector2 LandOf(long key)
    {
        foreach (var x in seen.told)
            if (x.key == key) return x.at;
        return Told.goalAt;
    }
}
