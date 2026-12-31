using System.Threading.Tasks;
using UnityEngine;

// The way between the boat and the land for whoever sails along, asked for by the machine that decides (PassengerInPlay; StepsAshore): once she lies still at a shore they may go ashore on, or somebody stands there to come aboard, the ground round her is searched on a worker, and again when she has shifted or turned; until it is known nobody goes, and then the rule tells it to all with the rest. What it asks is the raised island's own ground, rocks and trunks (RoomAshore) and the village's houses, or the ground alone where no island is raised. Where a ship lies too far off to swim to, the way of the village's canoe out to her is searched for next, and on the morning somebody goes home by it, its way over the water (CanoeFinds).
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
        (seen.way, seen.on, seen.toHer, seen.no, seen.noWayToHer, seen.looking, seen.canoe) = (null, null, null, ShoreNo.None, false, false, null);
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
        if (found.Up != null || !now.ship || now.shore == PassengerShores.Told || Told.CanoeOf(now.who) != null) return;
        if (paddled is not { } p || !p.asked.Same(now)) paddled = p = (now, PaddledFrom(now.shore, now.who, false));
        seen.looking = !p.way.IsCompleted;
        seen.canoe = p.way.IsCompletedSuccessfully ? p.way.Result : null;
    }

    (Asked asked, Task<PassengerCanoe> way)? paddled;
    readonly (int day, Task<PassengerCanoe> way)[] goHome = new (int, Task<PassengerCanoe>)[PassengerWords.Many];

    const float AsksAwayEvery = 5f;
    float nextAway;

    void FindsTheWayHome()
    {
        for (int who = 0; who < PassengerWords.Many; who++)
        {
            var one = Told.all[who];
            (seen.away[who], seen.awaySoon[who]) = (null, false);
            if (one.at != PassengerIs.Stays || one.canoeOn < 0 || seen.day < one.canoeOn || seen.hour < PassengerVoyage.CanoeFrom - 0.2f || scene.villages[one.shore] == null) continue;
            if (goHome[who].way == null || goHome[who].day != seen.day || goHome[who].way.IsCompletedSuccessfully && goHome[who].way.Result == null && GameClock.Reached(nextAway)) goHome[who] = (seen.day, PaddledFrom(one.shore, who, true));
            seen.away[who] = goHome[who].way.IsCompletedSuccessfully ? goHome[who].way.Result : null;
            seen.awaySoon[who] = seen.away[who] == null;
            if (GameClock.Reached(nextAway)) nextAway = GameClock.Next(AsksAwayEvery);
        }
    }

    Task<PassengerCanoe> PaddledFrom(int shore, int who, bool far)
    {
        var village = scene.villages[shore];
        var (plan, off) = village is NearVillageAlive near ? (near.Plan, near.Isle) : ((village as HomeVillageAlive)?.plan, Vector2.zero);
        var canoe = plan != null ? CanoeFinds.Canoe(plan, shore) : null;
        int paddler = canoe != null ? CanoeFinds.Paddler(village, shore, canoe.hut, PassengersKept.MeetsThem(who, shore), scene.t[shore]) : -1;
        if (paddler < 0) return Task.FromResult<PassengerCanoe>(null);
        var island = Isles.At(canoe.at + off);
        var (kept, ship) = (roomOn, scene.raft);
        float sea = theSea.Here ? theSea.Level : 0f, walk = CanoeFinds.Walk(village, paddler, canoe.at + off, scene.t[shore]);
        System.Func<Vector2, Vector2> world = World.Of;
        return Task.Run(() =>
        {
            var room = island == null ? null : kept.of == island ? kept.room : new RoomAshore(island);
            var on = CanoeFinds.On(plan, shore, off, village.High, p => village.Walled(p) ? -1f : room?.At(p) ?? RoomAshore.Most, sea);
            var way = far ? CanoeFinds.OverTheWater(on, canoe, shore, paddler, walk) : CanoeFinds.ToTheShip(on, canoe, shore, paddler, walk, ship);
            for (int i = 0; way != null && i < way.points.Count; i++) way.points[i] = world(way.points[i]);
            return way;
        });
    }

    void CanoesLie()
    {
        Kept.rides.Clear();
        for (int k = 0; k < Told.canoes.Length; k++)
        {
            Kept.paddles[k] = null;
            if (shown == null || Told.canoes[k] is not { } c || c.Over(GameClock.World) || scene.villages[k] is not { } village || shown.Rides(c, village) is not { } rides) continue;
            if (GameClock.World >= c.began) Kept.paddles[k] = (c.paddler, rides.paddler);
            Kept.rides[c.name] = (rides.at, rides.turn);
        }
    }

    void Searches(Asked now)
    {
        var village = now.shore == PassengerShores.Told ? null : scene.villages[now.shore];
        var island = Isles.At(now.at);
        var kept = roomOn;
        System.Func<Vector2, float> ground = village != null ? village.High : Ground;
        var inland = (now.shore == PassengerShores.Told ? World.InScene(LandOf(now.land)) : Flat(scene.asks[now.shore])) - now.at;
        float sea = theSea.Here ? theSea.Level : 0f, tall = now.who == PassengerWords.Keo ? ChildTall : StandsTall;
        var seat = now.to == null ? PassengerSeats.PlaceOf(Told) : seen.seat;
        var lies = new PassengerScene { railed = scene.railed, raft = scene.raft, gangway = scene.gangway, sea = scene.sea };
        searching = Task.Run(() =>
        {
            var room = island == null ? null : kept.of == island ? kept.room : new RoomAshore(island);
            if (room != null) roomOn = (island, room);
            float Free(Vector2 p) => village != null && village.Walled(p) ? -1f : room?.At(p) ?? RoomAshore.Most;
            return PassengerWays.Searched(ground, Free, sea, tall, lies, seat, inland, now.to);
        });
    }

    Vector2 LandOf(long key)
    {
        foreach (var x in seen.told)
            if (x.key == key) return x.at;
        return Told.goalAt;
    }
}
