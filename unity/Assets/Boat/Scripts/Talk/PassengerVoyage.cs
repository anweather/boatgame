using System.Collections.Generic;
using UnityEngine;

// Somebody comes along (-somebody-comes, off; docs/work/reviews/somebody-comes-along): the rule, on the machine that decides, from what it sees (PassengerSeen) to what is told (PassengerTold). By day, when the raft lies at their shore and the crew stands by it, one of the four comes down and asks once, and once more, and goes back to their day if nobody lifts a hand; nobody is cross, and they ask again another day. In the evening whoever asks says only "in the morning", and at first light stands there with a bundle, asked by nobody (PassengerAshore). A hand raised or held out to them, and not to somebody else, takes them aboard. They sit where there is room, and all they do comes from what is there: they hold on when she rolls or lurches, get up when it is calm, are sick after a long swell, cold in rain and quiet at night; they point at what lies ahead before anybody of the crew has looked at it. One thing is said and then nothing for QuietFrom to QuietTo seconds, but for a sight, which may come SightsSooner; one that comes before that is pointed at and not a word said. No line twice in a voyage; only a fright, the shore they long for and a step ashore wait for nothing. The child's hand goes on the rudder beside the hand that is there, and has it alone when that hand lets go, until the sea gets up or a hand comes back. Whoever is up when she is thrown, with nobody by them whose hands are free, falls in, takes hold of her as she goes by, and is hauled in by a hand held out, which takes HaulsFor, or climbs up after ClimbsAfter: nobody is lost. If the raft is gone, or everybody has left her, they are ashore again at the nearer of the two shores; and when home's whole village sails away, whoever is visiting is with their own.
public sealed partial class PassengerVoyage
{
    public const float AsksWithin = 22f, HandWithin = 9f, ByThem = 1.6f, MeansThem = 35f, CallsFrom = 60f, CallsFromAShip = 260f, SeenDriftingTo = 320f, Earshot = 110f, CallsBefore = 34f, AsksFrom = 5.8f, AsksTo = 18.4f, AsksAgain = 40f, AsksFor = 150f, AsksUntil = 19f, StandsAsideAfter = 16f, StepsAboard = 1.6f;
    public const float FirstAfter = 45f, QuietFrom = 165f, QuietTo = 225f, SightsSooner = 65f, ArmAfter = 45f, Shortly = 20f, Closest = 60f, Aside = 105f, Notices = 7f, NoticedAfter = 1.5f, PointsFor = 9f;
    public const float RoughFull = 16f, RoughOver = 9f, LiesOver = 25f, RollsOver = 16f, RollsFull = 14.5f, LiesFull = 32f, RollsSick = 14f, RollLurches = 14f, RockedOver = 90f, HoldsFrom = 0.5f, HoldsTo = 0.4f, SickFrom = 0.43f, SickTo = 0.33f, CalmUnder = 0.36f, CalmFor = 20f, StandsFor = 70f, WetFrom = 0.25f;
    public const float LurchesAt = 18f, HoldsFor = 7f, Grabs = 0.8f, ThrownBy = 28f, KnockedBy = 1.3f, OverAt = 70f, RightAt = 45f, HeldWithin = 1.1f, ReachesHer = 0.9f, HauledWithin = 1.7f, HandsWithin = 2f, ClimbsAfter = 14f, Swims = 0.9f, HaulsFor = 2.2f;
    public const float RudderFor = 80f, RudderAgain = 240f, SteersWithin = 40f, SatFor = 180f, LeftBeyond = 350f, LeftFor = 240f, SlowUnder = 0.6f, LandsAfter = 1.5f, ChildsHand = 0.6f, TurnedBackAfter = 40f;

    public readonly PassengerTold told;
    readonly int seed;
    readonly HashSet<long> pointed = new(), shown = new();
    readonly Dictionary<long, float> noticed = new();
    readonly Dictionary<int, float> sat = new();
    readonly HashSet<int> rowed = new(), steered = new(), swam = new();
    float quiet, still, calm, slow, left, rudder, rough, rocked, lies, rolls;
    bool evening, drifts, untold, caught, first, asks, asked, sees, offered, wasHeld, onHer;
    double askedAt;
    int spokeOf = -1;

    public PassengerVoyage(PassengerTold told, int seed)
    {
        this.told = told;
        this.seed = seed;
        Aboard();
    }

    public readonly List<(int who, Vector2 from)> homeAgain = new();

    public float Rough => rough;

    public float Quiet => quiet;

    void Aboard()
    {
        pointed.Clear();
        shown.Clear();
        noticed.Clear();
        sat.Clear();
        rowed.Clear();
        steered.Clear();
        swam.Clear();
        gazes.Clear();
        last = PassengerDoes.Sits;
        chatted = 0;
        (quiet, still, calm, slow, left, rudder) = (FirstAfter, 0f, 0f, 0f, 0f, 0f);
        (first, sees, offered, spokeOf) = (true, false, false, -1);
        onHer = false;
    }

    float U(int salt) => Seeded.Unit(seed, told.voyage, told.next, 5880 + salt);

    public bool Step(PassengerSeen s)
    {
        foreach (var x in s.told)
            if (!Heard(x.key).HasValue) heardOf.Add(x);
        bool did = SaysLate(s.world) | Canoes(s);
        for (int i = 0; i < told.all.Length; i++)
        {
            var one = told.all[i];
            if (one.at is not (PassengerIs.GoesHome or PassengerIs.ByCanoe) || s.world - one.since < one.takes) continue;
            if (one.at == PassengerIs.ByCanoe) one.shore = PassengerTold.OwnShore(i);
            Becomes(one, told.Rests(i), s.world);
            did = true;
        }
        return Lives(s) | did;
    }

    bool Lives(PassengerSeen s)
    {
        int who = told.OnTheirWay;
        if (who < 0) return Asks(s);
        var one = told.all[who];
        return one.at switch
        {
            PassengerIs.Asks => Waits(who, one, s),
            PassengerIs.Boards => Boards(who, one, s),
            PassengerIs.Aboard => Sails(who, one, s),
            PassengerIs.InTheWater => Hangs(who, one, s),
            PassengerIs.Looks => LooksRound(who, one, s),
            PassengerIs.WaitsByHer => WaitsByHer(who, one, s),
            PassengerIs.IsMet => IsMet(who, one, s),
            _ => Runs(who, one, s),
        };
    }

    void Becomes(PassengerOne one, PassengerIs at, double world) => (one.at, one.since) = (at, world);

    bool Does(PassengerDoes does, double world)
    {
        if (told.does == does) return false;
        var was = Place;
        (told.does, told.doesSince) = (does, world);
        if (told.railed && told.atTheRail != StaysAtTheRail(does)) (told.atTheRail, told.walkedAt) = (!told.atTheRail, world);
        Leaves(was, world);
        return true;
    }

    public const float MovesBeyond = 0.25f, MovesAgain = 20f, MovesPace = 0.7f;

    void Leaves(Vector2 was, double world)
    {
        if (!told.railed && (Place - was).magnitude > MovesBeyond) (told.leftAt, told.leftSince) = (was, world);
    }

    bool SitsElsewhere(PassengerSeen s)
    {
        if (s.railed || told.railed || told.does is not (PassengerDoes.Sits or PassengerDoes.Stands) || (s.seat - told.seat).magnitude < MovesBeyond || s.world - told.leftSince < MovesAgain) return false;
        var was = Place;
        told.seat = s.seat;
        Leaves(was, s.world);
        return true;
    }

    bool StaysAtTheRail(PassengerDoes does) => does == PassengerDoes.Stands || told.atTheRail && does is PassengerDoes.Points or PassengerDoes.LooksAlong or PassengerDoes.HoldsOn or PassengerDoes.Sings;

    static PassengerCrew? Nearest(PassengerSeen s, Vector2 to, float within, System.Func<PassengerCrew, bool> which)
    {
        PassengerCrew? best = null;
        foreach (var c in s.crew)
            if (which(c) && World.Distance(c.at, to) is var far && far < within) (within, best) = (far, c);
        return best;
    }

    public static bool IsFor(Vector2 them, Vector2 from, float looks) => World.Distance(from, them) < HandWithin && (World.Distance(from, them) < ByThem || Mathf.Abs(Mathf.DeltaAngle(looks, Bearing(from, them))) < MeansThem);

    static bool Meant(PassengerCrew c, Vector2 at) => (c.raised || c.handOut) && IsFor(at, c.at, c.looks);

    public bool TheVillageHasGone(double world)
    {
        bool did = false;
        for (int who = 0; who < told.all.Length; who++)
        {
            var one = told.all[who];
            if (one.Along || one.at == PassengerIs.Home) continue;
            one.shore = PassengerTold.OwnShore(who);
            Becomes(one, PassengerIs.Home, world);
            did = true;
        }
        if (did) System.Array.Clear(told.canoes, 0, told.canoes.Length);
        return did;
    }

    bool Sails(int who, PassengerOne one, PassengerSeen s)
    {
        if (!s.raft || Left(s)) return AshoreAgain(who, one, s);
        if (SailsOff(who, s)) return true;
        Feels(s);
        Watches(s);
        if (s.heel > OverAt) return FallsIn(who, one, s, PassengerSays.Over);
        bool held = Beside(s) >= 0;
        if (!held && !s.railed && Up(s.world) && (s.heel > ThrownBy || s.knock > KnockedBy)) return FallsIn(who, one, s, PassengerSays.Fell);
        if (Lands(who, one, s)) return true;
        bool did = SitsElsewhere(s) | Settles(who, one, s, held);
        return Speaks(who, one, s, held) | did;
    }

    static bool OnTheirFeet(PassengerDoes does) => does is PassengerDoes.Stands or PassengerDoes.AtTheRudder or PassengerDoes.Steers or PassengerDoes.Points;

    bool Up(double world) => OnTheirFeet(told.does) || caught && told.does == PassengerDoes.HoldsOn && world - told.doesSince < Grabs;

    bool Left(PassengerSeen s)
    {
        bool anybody = false;
        foreach (var c in s.crew) anybody |= c.aboard || World.Distance(c.at, s.at) < LeftBeyond;
        left = anybody ? 0f : left + s.real;
        return left > LeftFor;
    }

    bool AshoreAgain(int who, PassengerOne one, PassengerSeen s)
    {
        int nearer = PassengerTold.GoesToAShore(who) || World.Distance(s.at, s.asks[PassengerShores.Home]) <= World.Distance(s.at, s.asks[PassengerShores.Near]) ? PassengerShores.Home : PassengerShores.Near;
        if (nearer != one.shore) one.cameOn = s.day;
        one.shore = nearer;
        if (!PassengerTold.GoesToAShore(who)) one.left = true;
        if (who == PassengerWords.Weaver) told.BringsHome(s.day);
        Becomes(one, told.Rests(who), s.world);
        Does(PassengerDoes.Sits, s.world);
        told.hauledBy = PassengerTold.Nobody;
        if (Brings(who) is { } canoe)
        {
            canoe.TurnsBack(s.world);
            canoe.rider = PassengerTold.Nobody;
        }
        return true;
    }

    public static float Felt(float was, float heel, float real, float over) => was + (Mathf.Clamp01(heel / RoughFull) - was) * (1f - Mathf.Exp(-real / over));

    static float Slowly(float was, float now, float real, float over) => was + (now - was) * (1f - Mathf.Exp(-real / over));

    void FeelsTheShip(PassengerSeen s)
    {
        if (!onHer) (onHer, lies, rolls, rough, rocked) = (true, s.leans, 0f, 0f, 0f);
        lies = Slowly(lies, s.leans, s.real, LiesOver);
        rolls = Slowly(rolls, (s.leans - lies) * (s.leans - lies), s.real, RollsOver);
        float about = Mathf.Sqrt(rolls);
        rough = Mathf.Clamp01(Mathf.Max(about / RollsFull, Mathf.Abs(lies) / LiesFull));
        rocked = Slowly(rocked, Mathf.Clamp01(about / RollsSick), s.real, RockedOver);
    }

    bool Lurches(PassengerSeen s, float share = 1f) => s.railed ? Mathf.Abs(s.leans - lies) > RollLurches * share : s.heel > LurchesAt * share;

    void Feels(PassengerSeen s)
    {
        if (s.railed) FeelsTheShip(s);
        else (rough, rocked) = (Felt(rough, s.heel, s.real, RoughOver), Felt(rocked, s.heel, s.real, RockedOver));
        calm = rough < CalmUnder ? calm + s.real : 0f;
        foreach (var c in s.crew)
        {
            if (c.rows) rowed.Add(c.id);
            if (c.steers) steered.Add(c.id);
            if (c.swims) swam.Add(c.id);
            sat[c.id] = c.sits ? (sat.TryGetValue(c.id, out float was) ? was : 0f) + s.real : 0f;
        }
    }

    void Watches(PassengerSeen s)
    {
        foreach (var x in s.sights)
        {
            float far = World.Distance(s.at, x.at);
            if (first && x.kind == SeaSightKind.Isle && far < x.seenFrom) pointed.Add(x.key);
            if (far > Mathf.Min(x.seenFrom, s.seesTo)) continue;
            foreach (var c in s.crew)
                if (c.aboard && Mathf.Abs(Mathf.DeltaAngle(c.looks, Bearing(s.at, x.at))) < Notices) noticed[x.key] = (noticed.TryGetValue(x.key, out float n) ? n : 0f) + s.real;
        }
        if (s.sights.Count > 0) first = false;
        Gazes(s);
    }

    static float Bearing(Vector2 from, Vector2 to)
    {
        var way = World.Offset(from, to);
        return Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
    }

    int Beside(PassengerSeen s)
    {
        foreach (var c in s.crew)
            if (c.aboard && !c.steers && !c.rows && (c.on - Place).magnitude < HeldWithin) return c.id;
        return -1;
    }

    public Vector2 Place => PassengerSeats.PlaceOf(told);

    bool Lands(int who, PassengerOne one, PassengerSeen s)
    {
        int toward = told.Toward(who);
        bool there = toward == PassengerShores.Told ? s.toldHere != 0L && !s.Dark && (who == PassengerWords.Weaver || s.toldHere == told.goal) : s.atShore == toward, back = s.atShore == one.shore && one.shore != PassengerShores.Told && sees;
        slow = (there || s.atShore != PassengerShores.Nowhere) && s.speed < SlowUnder ? slow + s.real : 0f;
        sees |= s.atShore == PassengerShores.Nowhere && s.toldHere == 0L;
        if (!(there && slow > LandsAfter) && !(back && slow > TurnedBackAfter)) return false;
        if (s.looking) return false;
        float? byCanoe = null;
        if (s.no != ShoreNo.None)
        {
            byCanoe = FetchedIn(who, s);
            if (byCanoe == null) return CallsTheCanoe(who, s) || Brings(who) == null && StaysAboard(who, s);
        }
        bool another = there && toward == PassengerShores.Told && !IsTheGoal(s.toldHere);
        if (there)
        {
            one.shore = toward;
            one.cameOn = s.day;
        }
        told.from = s.at;
        if (told.atTheRail) (told.seat, told.atTheRail, told.walkedAt) = (PassengerSeats.RailOf(told.seat), false, 0.0);
        (told.way, told.on) = (s.way, one.shore == PassengerShores.Told ? s.on?[(int)(told.Want?.kind ?? WantKind.See)] : null);
        float pace = PassengerPaces.Runs(who);
        one.takes = byCanoe ?? StepsAboard + s.toTheirs / pace + (told.way?.Lasts(pace) ?? 0f) + (told.on?.Lasts(pace) ?? 0f);
        Becomes(one, PassengerIs.ComesAshore, s.world);
        Say(who, !there ? PassengerSays.NotToday : another ? PassengerSays.ThisWillDo : one.shore == PassengerTold.OwnShore(who) ? PassengerSays.LandsAgain : PassengerSays.Lands, PassengerTold.Everybody, s.world);
        return true;
    }

    bool StaysAboard(int who, PassengerSeen s) => Once(who, s.no switch { ShoreNo.Far => PassengerSays.TooFar, ShoreNo.Grown => PassengerSays.GrownShut, _ => PassengerSays.TooSteep }, s.world);

    bool Runs(int who, PassengerOne one, PassengerSeen s)
    {
        if (s.world - one.since < one.takes) return false;
        bool came = one.cameOn == s.day;
        one.met = false;
        if (one.shore == PassengerShores.Told)
        {
            Becomes(one, PassengerIs.Looks, s.world);
            asks = false;
            return true;
        }
        Becomes(one, came && told.Rests(who) == PassengerIs.Home ? PassengerIs.IsMet : told.Rests(who), s.world);
        if (came) Meets(who, one, s.world);
        if (came && one.at is PassengerIs.Home or PassengerIs.IsMet) homeAgain.Add((who, PassengerTold.GoesToAShore(who) ? told.goalAt : s.asks[PassengerTold.KinShore(who)]));
        return true;
    }

    public bool Found(int who, int by, double world)
    {
        var one = told.all[who];
        if (one.at != PassengerIs.Stays || one.canoeOn >= 0) return false;
        return one.steered && Fresh(who, PassengerSays.StaysSteered) && Say(who, PassengerSays.StaysSteered, by, world) || Fresh(who, PassengerSays.Stays) && Say(who, PassengerSays.Stays, by, world);
    }

    bool Settles(int who, PassengerOne one, PassengerSeen s, bool held)
    {
        bool child = who == PassengerWords.Keo, has = false;
        foreach (var c in s.crew) has |= c.steers;
        var now = told.does;
        float since = (float)(s.world - told.doesSince);
        if (now == PassengerDoes.Points && since < PointsFor && rough < HoldsFrom && !Lurches(s)) return false;
        rudder = Mathf.Max(0f, rudder - s.real);
        if (rough > (now == PassengerDoes.HoldsOn && rocked < SickFrom ? HoldsTo : HoldsFrom) || Lurches(s) || now == PassengerDoes.HoldsOn && since < HoldsFor)
        {
            if (now != PassengerDoes.HoldsOn) caught = OnTheirFeet(now);
            if (now is PassengerDoes.AtTheRudder or PassengerDoes.Steers) GivesBack(who, s);
            return Does(PassengerDoes.HoldsOn, s.world);
        }
        if (rocked > (now == PassengerDoes.Sick ? SickTo : SickFrom)) return LeavesTheRudder(who, s) | Does(PassengerDoes.Sick, s.world);
        passing += s.real;
        if (Passes(now)) return (passing > PassesFor(now) || s.Dark && now is PassengerDoes.LooksAlong or PassengerDoes.Trails) && Does(PassengerDoes.Sits, s.world);
        if (s.Dark) return LeavesTheRudder(who, s) | Does(child && since > 30f || now == PassengerDoes.Sleeps ? PassengerDoes.Sleeps : PassengerDoes.Sits, s.world);
        if (s.rain > WetFrom) return LeavesTheRudder(who, s) | Does(PassengerDoes.Cold, s.world);
        if (now == PassengerDoes.AtTheRudder)
        {
            if (!has && !s.lashed)
            {
                one.steered = true;
                told.steersFor = SteersTo(s);
                Does(PassengerDoes.Steers, s.world);
                Say(who, PassengerSays.Alone, PassengerTold.Everybody, s.world);
                quiet = Mathf.Max(quiet, QuietFrom);
                return true;
            }
            if (since < RudderFor) return false;
            rudder = RudderAgain;
            return Does(PassengerDoes.Sits, s.world);
        }
        if (now == PassengerDoes.Steers)
        {
            if (has || s.lashed) return Does(PassengerDoes.AtTheRudder, s.world);
            float to = SteersTo(s);
            if (Mathf.Abs(Mathf.DeltaAngle(to, told.steersFor)) < 4f) return false;
            told.steersFor = to;
            return true;
        }
        if (offered && !s.railed && child && has && calm > CalmFor && rudder <= 0f) return Does(PassengerDoes.AtTheRudder, s.world);
        if (now == PassengerDoes.Stands) return since > StandsFor && Does(PassengerDoes.Sits, s.world);
        if (now == PassengerDoes.Sits) return calm > CalmFor && since > StandsFor * (1f + U(1)) && Does(PassengerDoes.Stands, s.world);
        return Does(PassengerDoes.Sits, s.world);
    }

    bool LeavesTheRudder(int who, PassengerSeen s)
    {
        if (told.does is not (PassengerDoes.AtTheRudder or PassengerDoes.Steers)) return false;
        return GivesBack(who, s);
    }

    bool GivesBack(int who, PassengerSeen s)
    {
        rudder = RudderAgain;
        return told.does == PassengerDoes.Steers && Say(who, PassengerSays.GivesBack, PassengerTold.Everybody, s.world);
    }

    float SteersTo(PassengerSeen s)
    {
        float far = World.Distance(s.at, told.sightAt), to = Bearing(s.at, told.sightAt), off = Mathf.DeltaAngle(s.heading, to);
        if (told.sightHigh > 0f && far > Closest && Mathf.Abs(off) < SteersWithin) return to + (off > 0f ? -1f : 1f) * Mathf.Min(30f, Mathf.Atan2(PassengerSeats.PassesOff, far) * Mathf.Rad2Deg);
        return told.does == PassengerDoes.Steers ? told.steersFor : s.heading;
    }
}

public static class PassengerPaces
{
    public static float Walks(int who) => who switch { PassengerWords.Keo => 1.3f, PassengerWords.Weaver => 1.15f, PassengerWords.Wright => 1.1f, _ => 0.8f };

    public static float Runs(int who) => who switch { PassengerWords.Keo => 2.7f, PassengerWords.Weaver => 1.35f, PassengerWords.Wright => 1.3f, _ => 0.95f };
}
