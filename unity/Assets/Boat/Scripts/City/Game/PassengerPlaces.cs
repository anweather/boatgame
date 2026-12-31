using UnityEngine;

// Where whoever wants to come along stands while they ask (-somebody-comes), at each of the two villages: at home on the dock, a few steps before its head and to the side, so that a crew walks past them; at the near one on the landing beach, up from the water's edge. And how far each has to walk: from their day to that place, from there to their place aboard, from there to whoever they came for, or on a shore told of to where they do what they came for.
public static class PassengerPlaces
{
    public const float BeforeTheHead = 3.2f, ToTheSide = 0.55f, NearU = -2.4f, NearV = 40.2f, BesideHer = 1.2f, ShipWithin = 230f, PierWithin = 230f;

    public static Vector3 AsksAt(int shore, HomeVillagePlan home, HomeVillagePlan near, Vector2 nearIsle)
    {
        if (shore == PassengerShores.Home)
        {
            var on = home.site.dockFrom + home.site.toSea * (home.site.dockLength - BeforeTheHead) + home.site.Side * ToTheSide;
            return new Vector3(on.x, HomeVillageAlive.Ground(home, on), on.y);
        }
        var sand = near.site.At(NearU, NearV);
        return new Vector3(sand.x + nearIsle.x, near.Ground(sand), sand.y + nearIsle.y);
    }

    public static bool IsUp(PassengerScene g, PassengerTold told, int who)
    {
        var one = told.all[who];
        if (one.shore == PassengerShores.Told || g.villages[one.shore] is not { } village) return true;
        int person = one.at == PassengerIs.Stays ? PassengersKept.MeetsThem(who, one.shore) : PassengersKept.IndexOf(who);
        return village.life.Now(village.life.people[person], g.t[one.shore]) is { seen: true, Abed: false };
    }

    static float ToTheCanoe(PassengerScene g, PassengerCanoe c, Vector3 from) => PassengerAlive.Metres(g.villages[c.shore], from, PassengerAlive.StepsInFrom(c, g, g.villages[c.shore], 1f));

    static void GoingHome(PassengerSeen s, PassengerTold told, PassengerScene g)
    {
        for (int who = 0; who < PassengerWords.Many; who++)
            if (s.away[who] is { } c && g.villages[c.shore] != null) s.awayTo[who] = ToTheCanoe(g, c, PassengerAlive.DayPlace(g, told, who));
    }

    static void ByCanoe(PassengerSeen s, PassengerTold told, PassengerScene g)
    {
        int who = told.OnTheirWay;
        var c = who >= 0 ? told.CanoeOf(who) ?? s.canoe : s.canoe;
        if (c == null || c.far || !g.railed) return;
        s.onHer = DeckWays.Length(PassengerWays.FromThePort(c.side, told.Along >= 0 ? PassengerSeats.PlaceOf(told) : s.seat));
        if (who < 0 || g.villages[c.shore] is not { } village) return;
        s.toTheCanoe = ToTheCanoe(g, c, g.asks[c.shore]);
        var lands = g.inScene(c.Afloat);
        s.fromTheCanoe = PassengerAlive.Metres(village, new Vector3(lands.x, village.High(lands), lands.y), PassengerAlive.WhoWaits(g, who, c.shore));
    }

    public static void Metres(PassengerSeen s, PassengerTold told, PassengerScene g)
    {
        GoingHome(s, told, g);
        if (s.toldHere != 0L)
        {
            OnToldLand(s, told, g);
            return;
        }
        ByCanoe(s, told, g);
        int shore = s.atShore;
        if (shore == PassengerShores.Nowhere) shore = s.tooSmallAt;
        if (shore == PassengerShores.Nowhere || g.villages[shore] == null) return;
        if (s.atShore != PassengerShores.Nowhere) s.toTheRaft = s.toHer != null ? PassengerWays.OnHer(g, s.seat) : PassengerWays.ToTheSeat(g, shore, s.seat);
        int who = told.OnTheirWay;
        if (who < 0) who = s.atShore == PassengerShores.Nowhere ? PassengerVoyage.WhoSeesItIsTooSmall(told, s) : PassengerVoyage.Next(told, s);
        if (who < 0) return;
        var one = told.all[who];
        if (one.shore == shore && !one.Along || one.at == PassengerIs.Boards) s.comesFrom = PassengerAlive.Metres(g.villages[shore], PassengerAlive.DayPlace(g, told, who), g.asks[shore]);
        if (one.at == PassengerIs.Aboard) s.toTheirs = ToThem(s, g, shore, told.seat, PassengerAlive.WhoWaits(g, who, shore));
        if (one.at == PassengerIs.IsMet) s.toOwn = PassengerAlive.Metres(g.villages[shore], PassengerAlive.WhoWaits(g, who, shore), PassengerAlive.OwnPlace(g, who));
    }

    public static void Known(PassengerSeen s, StepsAshore found, bool toHer, System.Func<Vector2, Vector2> world)
    {
        if (toHer)
        {
            (s.toHer, s.noWayToHer) = (found.Up?.Back().Moved(world), found.Up == null);
            return;
        }
        (s.way, s.no) = (found.Up?.Moved(world), found.Why);
        if (found.Up != null) s.on = System.Array.ConvertAll(found.on, w => w.Moved(world));
    }

    static float ToThem(PassengerSeen s, PassengerScene g, int shore, Vector2 seat, Vector3 theirs)
    {
        if (s.way == null) return PassengerWays.ToThem(g, shore, seat, theirs);
        var stepsOff = g.inScene(s.way.To);
        return PassengerWays.OnHer(g, seat) + PassengerAlive.Metres(g.villages[shore], new Vector3(stepsOff.x, g.villages[shore].High(stepsOff), stepsOff.y), theirs);
    }

    static void OnToldLand(PassengerSeen s, PassengerTold told, PassengerScene g)
    {
        (s.toTheRaft, s.toTheirs) = (PassengerWays.OnHer(g, s.seat), PassengerWays.OnHer(g, told.seat));
        if (s.way != null || s.toHer != null || told.on != null) return;
        var land = g.villages[PassengerShores.Told];
        if (land == null) return;
        s.toTheRaft = PassengerWays.ToTheSeat(g, PassengerShores.Told, s.seat);
        s.toTheirs = told.all[told.OnAShore].at == PassengerIs.Looks ? PassengerAlive.Metres(land, g.looksAt, g.asks[PassengerShores.Told]) : PassengerWays.ToThem(g, PassengerShores.Told, told.seat, g.looksAt);
    }
}
