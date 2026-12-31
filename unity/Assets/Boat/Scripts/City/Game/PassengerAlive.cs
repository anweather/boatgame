using System.Collections.Generic;
using UnityEngine;

// Those who sail along (-somebody-comes) as living bodies, worked out from what is told (PassengerTold), the clock, how the raft lies and where whoever they came for is now, so that every machine has them in the same place with nothing else sent: down to the raft and waiting by her, aboard her, sitting where there is room and going with her a beat late (DeckSway), holding on, sick, cold, asleep, pointing along the true way to what is told, with a hand on the rudder; in the water beside her, swimming till they have her and hauled up between two hands; on the ship as on a raft, by her gangway or her side (PassengerWays); up the beach to whoever they wanted to see, or on a shore told of to where they do what they came for and back to wait by the boat; met (PassengerMeets); and with them from then on, a step to their side, sitting when they sit and walking when they walk, on the side where nobody else is.
public sealed class PassengerScene
{
    public ShipNow raft;
    public Vector3 rudder;
    public float sea;
    public bool railed;
    public LiveVillage[] villages = new LiveVillage[PassengerShores.Many];
    public float[] t = new float[PassengerShores.Many];
    public Vector3[] asks = new Vector3[PassengerShores.Many];
    public Vector3[] gangway;
    public Vector3 looksAt;
    public System.Func<Vector2, Vector2> inScene = p => p;
    public System.Func<Vector2, float> seaAt;

    public PassengerScene() => seaAt = _ => sea;
}

public sealed partial class PassengerAlive : LiveVillage
{
    public const float Changes = 0.7f, Neck = 0.75f, Held = 1.34f, Beside = 0.72f, Back = 0.35f, BodyWide = 0.5f, FartherOff = 1.05f, Enough = 0.4f, GetsUpFor = 0.9f, SettlesFor = 1.2f, Joy = 6f;

    static readonly string[] sits = { "arms round the knees", "leaning back", "arms round the knees" }, sitsOld = { "hands in the lap", "hands on the knees", "chin in hand" }, stands = { "listening", "shading the eyes", "hands on the hips", "listening" };

    public readonly DeckSway sway = new();
    readonly int seed;
    readonly Dictionary<(int who, double since), Vector3[]> ways = new();
    readonly Dictionary<(int village, LiveStay stay), Vector3> sides = new();

    public PassengerAlive(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int seed)
    {
        this.seed = seed;
        secondsAnHour = 50f;
        hats = new bool[PassengerWords.Many];
        var people = new List<LivePerson>();
        foreach (var (name, row) in new[] { (PassengerWords.Names[0], NearCast.Rows(rows)[NearVillageFolk.Keo]), (PassengerWords.Names[1], HomeCast.Rows(rows)[HomeCast.Famer]), (PassengerWords.Names[2], HomeCast.Rows(rows)[HomeCast.Nek]), (PassengerWords.Names[3], HomeCast.Rows(rows)[HomeCast.Sukir]) })
            people.Add(new LivePerson { index = people.Count, name = name, row = row, frame = frames[row.model] });
        life = new VillageLife(seed, people);
    }

    static bool Old(int who) => who == PassengerWords.NetMender;

    static bool Child(int who) => who == PassengerWords.Keo;

    float Tall(int who) => life.people[who].frame.height;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static float Turn(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

    LiveNow Goes(int who, Vector3[] way, float gone, string act, float pace)
    {
        var a = PersonActs.Of(act);
        return new LiveNow { seen = true, walks = true, share = 1f, pace = pace, act = a, actTime = gone / (VillageLife.StrideMetres * a.stride * life.people[who].frame.share) * a.seconds, at = DeckWays.Along(way, gone, out _), turn = Turn(DeckWays.Heads(way, gone, 0.6f)), seat = PersonActing.SeatHigh };
    }

    LiveNow Stays(int who, Vector3 at, float turn, Posture posture, IReadOnlyList<string> acts, double world) => AboardAlive.Rests(seed, 40 + who, at, turn, posture, 0f, acts, world);

    LiveNow One(int who, Vector3 at, float turn, string act, Posture posture, double world, float since, float seat = 0f)
    {
        var n = AboardAlive.Rests(seed, 40 + who, at, turn, posture, seat, new[] { act }, world);
        if (n.act.once) n.actTime = since;
        return n;
    }

    static string InTheLap(int who) => Old(who) ? "hands in the lap" : "arms round the knees";

    static string Going(int who) => Child(who) ? "running away" : "walking";

    Vector3[] Way(int who, PassengerTold told, PassengerScene g, Vector3 from, LiveVillage by, Vector3 to)
    {
        var key = (who, told.all[who].since);
        if (ways.TryGetValue(key, out var known)) return known;
        if (ways.Count > 8) ways.Clear();
        return ways[key] = WayUp(by, from, to);
    }

    public static Vector3[] WayUp(LiveVillage by, Vector3 from, Vector3 to)
    {
        var line = by.Line(Flat(from), Flat(to));
        var way = new List<Vector3> { from };
        foreach (var p in line)
            for (int k = 0; k <= 3; k++)
            {
                var q = Vector2.Lerp(Flat(way[way.Count - 1]), p, k / 3f);
                if ((q - Flat(way[way.Count - 1])).magnitude > 0.2f) way.Add(new Vector3(q.x, by.High(q), q.y));
            }
        if ((Flat(way[way.Count - 1]) - Flat(to)).magnitude > 0.05f) way.Add(to);
        return way.ToArray();
    }

    public static float Metres(LiveVillage by, Vector3 from, Vector3 to) => DeckWays.Length(WayUp(by, from, to));

    public static Vector3? StoodAt(LiveVillage village, int person, float t)
    {
        if (village == null) return null;
        var n = village.life.Now(village.life.people[person], t);
        return n.seen ? n.at : null;
    }

    static Vector3 Door(LiveVillage village, int person)
    {
        var d = village.DoorOf(person);
        return new Vector3(d.x, village.High(d), d.y);
    }

    public static Vector3 WhoWaits(PassengerScene g, int who, int shore, float later = 0f)
    {
        int person = PassengersKept.MeetsThem(who, shore);
        return StoodAt(g.villages[shore], person, g.t[shore] + later) ?? Door(g.villages[shore], person);
    }

    public static Vector3 OwnPlace(PassengerScene g, int who, float later = 0f)
    {
        int shore = PassengerTold.OwnShore(who), person = PassengersKept.IndexOf(who);
        return StoodAt(g.villages[shore], person, g.t[shore] + later) ?? Door(g.villages[shore], person);
    }

    public static Vector3 DayPlace(PassengerScene g, PassengerTold told, int who) => told.all[who].shore == PassengerTold.OwnShore(who) ? OwnPlace(g, who) : WhoWaits(g, who, told.all[who].shore);

    Vector3 PlaceAt(PassengerScene g, PassengerTold told, int who, float later)
    {
        int shore = told.all[who].shore;
        if (shore == PassengerShores.Told) return g.looksAt;
        return shore == PassengerTold.OwnShore(who) && told.all[who].at is not (PassengerIs.ComesAshore or PassengerIs.IsMet) ? OwnPlace(g, who, later) : ByTheirSide(g, who, shore, later).at;
    }

    public LiveNow Now(int who, PassengerTold told, PassengerScene g, double world)
    {
        var one = told.all[who];
        float since = Mathf.Max(0f, (float)(world - one.since));
        if (one.at is PassengerIs.Aboard or PassengerIs.InTheWater) return !g.raft.there ? default : one.at == PassengerIs.Aboard ? Aboard(who, told, g, world) : InTheWater(who, told, g, world, since);
        if (one.at == PassengerIs.Home || g.villages[one.shore] == null && one.at != PassengerIs.ByCanoe) return default;
        if (one.at == PassengerIs.ByCanoe) return ByCanoe(who, told, g, world, since);
        if (told.CanoeOf(who) is { far: false } c && c.shore == one.shore && g.raft.there && one.at is PassengerIs.Boards or PassengerIs.ComesAshore && told.way == null) return one.at == PassengerIs.Boards ? PaddledOut(who, told, c, g, world, since) : PaddledIn(who, told, c, g, world);
        return one.at switch
        {
            PassengerIs.Asks => ComesDown(who, told, g, world, since),
            PassengerIs.Boards => g.raft.there ? GetsAboard(who, told, g, since) : default,
            PassengerIs.ComesAshore => GoesUp(who, told, g, world, since),
            PassengerIs.GoesHome => GoesBack(who, told, g, since),
            PassengerIs.Looks => LooksRound(who, told, g, world, since),
            PassengerIs.WaitsByHer => WaitsByHer(who, told, g, world, since),
            _ => Meeting(who, told, g, since) is { } both && since < PassengerMeets.Lasts(who) ? both.came : ByTheirSide(g, who, one.shore, 0f, world - one.since < Joy),
        };
    }

    LiveNow ComesDown(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        var one = told.all[who];
        var at = g.asks[one.shore];
        if (since < one.takes)
        {
            var way = Way(who, told, g, PlaceAt(g, told, who, -since), g.villages[one.shore], at);
            return Goes(who, way, DeckWays.Length(way) * since / one.takes, one.promised == one.askedOn ? "carrying a bundle, going" : Going(who), DeckWays.Length(way) / one.takes);
        }
        float turn = g.raft.there ? Turn(g.raft.at - at) + (Child(who) ? 40f : 60f) : 0f;
        var n = one.Bundle ? One(who, at, turn, "a bundle held", Posture.Stand, world, since) : Stays(who, at, turn, Posture.Stand, stands, world);
        return AboardAlive.Upright(n, since - one.takes, GetsUpFor);
    }

    static Vector3 OnHer(Vector2 seat, bool railed) => new(seat.x, railed ? ShipPlan.MainDeck : RaftHigh, seat.y);

    public const float RaftHigh = 0.02f;

    public static Vector3 BesideTheSeat(PassengerTold told) => OnHer(told.seat + new Vector2(told.seat.x < 0f ? 0.36f : -0.36f, -0.1f), told.railed) + Vector3.up * 0.03f;

    LiveNow GetsAboard(int who, PassengerTold told, PassengerScene g, float since)
    {
        var one = told.all[who];
        if (told.way != null) return DownAndAboard(who, told, g, since);
        if (told.railed) return OntoTheShip(who, told, g, since);
        var from = g.asks[one.shore];
        var local = g.raft.Local(from);
        var edge = g.raft.World(new Vector3(Mathf.Clamp(local.x, -PassengerSeats.HalfWide, PassengerSeats.HalfWide), RaftHigh, Mathf.Clamp(local.z, -PassengerSeats.HalfLong, PassengerSeats.HalfLong)));
        float walks = Mathf.Max(0.1f, one.takes - PassengerVoyage.StepsAboard);
        if (since < walks)
        {
            var village = g.villages[one.shore];
            float share = since / walks, far = (edge - from).magnitude;
            var way = new[] { from, edge };
            var n = Goes(who, way, far * share, one.Bundle ? "carrying a bundle, going" : "walking", far / walks);
            float ground = Mathf.Max(village.High(Flat(n.at)), g.sea - Tall(who) * 0.5f), steps = PersonTurns.Soft((share * far - far + 0.8f) / 0.8f);
            if (steps <= 0f && PassengerWays.Swims(village.High(Flat(n.at)), g.sea, Tall(who))) return Swimming(who, n, g, since);
            n.at.y = Mathf.Lerp(ground, edge.y, steps);
            return n;
        }
        var seat = g.raft.World(OnHer(told.seat, false));
        var over = new[] { edge, seat };
        float left = DeckWays.Length(over);
        return Goes(who, over, left * Mathf.Clamp01((since - walks) / PassengerVoyage.StepsAboard), "walking", left / PassengerVoyage.StepsAboard);
    }

    static bool AtTheRudder(PassengerDoes does) => does is PassengerDoes.AtTheRudder or PassengerDoes.Steers;

    Vector3 PlaceFor(PassengerTold told, PassengerScene g) => AtTheRudder(told.does) ? new Vector3(g.rudder.x + PassengerSeats.ByTheRudder.x, RaftHigh, PassengerSeats.ByTheRudder.y) : OnHer(PassengerSeats.PlaceOf(told), told.railed);

    static float WalkedBy(int who, PassengerTold told) => (told.atTheRail ? GetsUpFor : 0f) + DeckWays.Length(OverTheDeck(told)) / PassengerPaces.Walks(who);

    static Vector3[] OverTheDeck(PassengerTold told)
    {
        var rail = PassengerSeats.RailOf(told.seat);
        return told.atTheRail ? PassengerWays.OverTheDeck(told.seat, rail) : PassengerWays.OverTheDeck(rail, told.seat);
    }

    LiveNow? CrossesTheDeck(int who, PassengerTold told, double world)
    {
        if (!told.railed || told.walkedAt <= 0.0) return null;
        float since = (float)(world - told.walkedAt), up = told.atTheRail ? GetsUpFor : 0f;
        if (since < up)
        {
            var rises = One(who, OnHer(told.seat, true), told.seat.x < 0f ? -35f : 35f, "listening", Posture.Stand, world, since);
            (rises.was, rises.wasTime, rises.wasSeat, rises.share) = (VillageLife.ActFor(InTheLap(who), Old(who) ? Posture.Floor : Posture.KneesUp), since, rises.seat, since / up);
            return rises;
        }
        var way = OverTheDeck(told);
        float gone = Mathf.Max(0f, since - up) * PassengerPaces.Walks(who);
        return gone < DeckWays.Length(way) ? Goes(who, way, gone, "walking", PassengerPaces.Walks(who)) : null;
    }

    LiveNow ByTheRail(int who, PassengerTold told, PassengerScene g, Vector3 at, double world, float since)
    {
        const float outboard = 90f;
        return told.does switch
        {
            PassengerDoes.HoldsOn => One(who, at, outboard, "holding on", Posture.Stand, world, since),
            PassengerDoes.Points => Points(who, told, g, at, world, since),
            PassengerDoes.LooksAlong => Points(who, told, g, at, world, since, "listening", Posture.Stand),
            _ => One(who, at, outboard, "at the rail", Posture.Stand, world, since),
        };
    }

    LiveNow Aboard(int who, PassengerTold told, PassengerScene g, double world)
    {
        if (CrossesTheDeck(who, told, world) is { } walks) return WithHer(walks, g.raft);
        float since = Mathf.Max(0f, (float)(world - told.doesSince)), outboard = told.seat.x < 0f ? -35f : 35f, first = (float)(world - told.all[who].since);
        var at = PlaceFor(told, g);
        if (Moves(who, told, at, world) is { } moves) return WithHer(moves, g.raft);
        var rest = Old(who) ? Posture.Floor : Posture.KneesUp;
        LiveNow n = told.atTheRail && told.railed ? ByTheRail(who, told, g, at, world, since) : told.does switch
        {
            PassengerDoes.Stands => Stays(who, at, outboard, Posture.Stand, stands, world),
            PassengerDoes.HoldsOn => One(who, at, outboard * 0.3f, "holding on", rest, world, since),
            PassengerDoes.Sick => One(who, at, outboard * 2.4f, "hands on the knees", Posture.Floor, world, since),
            PassengerDoes.Cold => One(who, at, outboard * 0.3f, Old(who) ? "rubbing the hands" : "arms round the knees", rest, world, since),
            PassengerDoes.Sleeps => One(who, at, outboard * 0.3f, "asleep on the knees", Posture.KneesUp, world, since),
            PassengerDoes.Points => Points(who, told, g, at, world, since),
            PassengerDoes.LooksAlong => Points(who, told, g, at, world, since, InTheLap(who), rest),
            PassengerDoes.Trails => One(who, at, told.seat.x < 0f ? 180f : 0f, "a hand in the water", Posture.Floor, world, since),
            PassengerDoes.Sings => One(who, at, outboard * 0.3f, InTheLap(who), rest, world, since),
            PassengerDoes.Naps => told.atTheMast ? One(who, at, 180f, "asleep leaning back", Posture.Floor, world, since) : One(who, at, outboard * 0.3f, "asleep on the knees", Posture.KneesUp, world, since),
            PassengerDoes.AtTheRudder or PassengerDoes.Steers => One(who, at, 0f, "a hand on the rudder", Posture.Seat, world, since, PassengerSeats.BeamHigh),
            _ => Stays(who, at, outboard, rest, Old(who) ? sitsOld : sits, world),
        };
        (n.mood, n.feels) = told.does switch
        {
            PassengerDoes.HoldsOn => (FaceShape.Worry, 0.6f),
            PassengerDoes.Sick => (FaceShape.Tired, 0.8f),
            PassengerDoes.Cold => (FaceShape.Worry, 0.35f),
            PassengerDoes.Points => (FaceShape.Surprise, 0.6f),
            PassengerDoes.AtTheRudder => (FaceShape.Listening, 0.6f),
            PassengerDoes.Steers => (FaceShape.Laugh, 0.7f),
            PassengerDoes.Trails => (FaceShape.Smile, 0.6f),
            PassengerDoes.Sings => (FaceShape.Smile, 0.3f),
            PassengerDoes.LooksAlong => (FaceShape.Listening, 0.5f),
            _ => (n.mood, n.feels),
        };
        float settled = told.railed && told.walkedAt > 0.0 ? Mathf.Min(first, (float)(world - told.walkedAt) - WalkedBy(who, told)) : first;
        if (since < Changes && settled > SettlesFor) (n.was, n.wasTime, n.wasSeat, n.share) = (told.railed && told.atTheRail ? PersonActs.Of("at the rail, standing") : VillageLife.ActFor("hands in the lap", Posture.Floor), 0f, n.seat, since / Changes);
        n = AboardAlive.Upright(n, settled, told.atTheRail ? Changes : SettlesFor);
        n.wet = told.does == PassengerDoes.Cold;
        return WithHer(n, g.raft);
    }

    LiveNow? Moves(int who, PassengerTold told, Vector3 to, double world)
    {
        var way = new[] { OnHer(told.leftAt, told.railed), to };
        float gone = (float)(world - told.leftSince) * PassengerVoyage.MovesPace;
        return gone < 0f || gone >= DeckWays.Length(way) ? null : Goes(who, way, gone, "walking", PassengerVoyage.MovesPace);
    }

    LiveNow Points(int who, PassengerTold told, PassengerScene g, Vector3 at, double world, float since, string act = "pointing out to sea", Posture? sits = null)
    {
        var there = g.inScene(told.sightAt);
        var far = new Vector3(there.x, g.sea + told.sightHigh, there.y);
        float bearing = Mathf.DeltaAngle(g.raft.Heading, Turn(far - g.raft.at)), outboard = told.seat.x < 0f ? -35f : 35f;
        var n = One(who, at, Mathf.LerpAngle(outboard, bearing, PersonTurns.Soft(since / 0.9f)), act, sits ?? (Old(who) ? Posture.Floor : Posture.Stand), world, since);
        n.looks = far;
        return n;
    }

    LiveNow WithHer(LiveNow n, ShipNow raft)
    {
        n.at = raft.World(n.at);
        bool stands = n.walks || n.act.posture is Posture.Stand or Posture.Go;
        n.tipped = stands ? sway.Standing(raft.turn, n.turn, 0.5f) : raft.turn * Quaternion.Euler(0f, n.turn, 0f);
        if (!stands) n.bends = sway.Back(n.turn, 0.5f);
        n.turn += raft.Heading;
        return n;
    }

    LiveNow GoesUp(int who, PassengerTold told, PassengerScene g, double world, float since)
    {
        var one = told.all[who];
        if (told.way != null) return OffHerAndUp(who, told, g, since);
        var village = g.villages[one.shore];
        var off = told.railed && g.raft.there ? PassengerWays.OffTheShip(g, told.seat) : null;
        float onHer = off != null ? DeckWays.Length(off) : 0f;
        var start = g.inScene(told.from);
        var from = off != null ? off[^1] : new Vector3(start.x, Mathf.Max(village.High(start), g.sea - Tall(who) * 0.4f), start.y);
        var way = Way(who, told, g, from, village, PlaceAt(g, told, who, one.takes - since));
        float all = DeckWays.Length(way) + onHer, share = Mathf.Clamp01(since / Mathf.Max(0.1f, one.takes)), gone = all * share, pace = all / Mathf.Max(0.1f, one.takes);
        if (gone < onHer) return OnTheShipsWay(who, told, g, off, gone, pace, since);
        var n = Goes(who, way, gone - onHer, Going(who), pace);
        if (g.gangway == null && PassengerWays.Swims(village.High(Flat(n.at)), g.sea, Tall(who)) && (Flat(n.at) - Flat(g.raft.at)).magnitude > PassengerSeats.LongOf(told.railed)) return Swimming(who, n, g, since);
        n.at.y = Mathf.Max(n.at.y, g.sea - Tall(who) * 0.4f);
        (n.mood, n.feels) = (FaceShape.Laugh, 0.8f);
        return n;
    }

    static readonly float[] round = { 90f, -90f, 60f, -60f, 30f, -30f, 125f, -125f, 155f, -155f };

    static float Clear(LiveVillage village, int person, LiveNow kin, Vector2 at, float t)
    {
        if (village.Walled(at)) return -1f;
        float clear = Enough;
        for (int k = 0; k <= 6; k++)
        {
            float when = kin.stay == null ? t : Mathf.Lerp(kin.stay.from, kin.stay.to, k / 6f);
            foreach (var o in village.life.people)
                if (o.index != person && village.life.Where(o, when) is { seen: true, walks: false } other) clear = Mathf.Min(clear, (Flat(other.at) - at).magnitude - BodyWide);
        }
        return clear;
    }

    Vector3 SideOf(LiveVillage village, int shore, int person, LiveNow kin, float t)
    {
        if (kin.stay != null && sides.TryGetValue((shore, kin.stay), out var known)) return known;
        var best = Vector3.right * Beside;
        float most = float.NegativeInfinity;
        if (!kin.walks)
            foreach (float far in new[] { Beside, FartherOff })
                foreach (float a in round)
                {
                    var off = Quaternion.Euler(0f, a, 0f) * Vector3.forward * far;
                    var at = Flat(kin.at + Quaternion.Euler(0f, kin.turn, 0f) * off);
                    float clear = Clear(village, person, kin, at, t) - (far - Beside) * 0.3f - Mathf.Abs(village.High(at) - village.High(Flat(kin.at)));
                    if (clear > most + 0.01f) (most, best) = (clear, off);
                }
        else best = new Vector3(Beside, 0f, -Back);
        if (kin.stay == null) return best;
        if (sides.Count > 200) sides.Clear();
        return sides[(shore, kin.stay)] = best;
    }

    static LiveNow BeforeTheDoor(PassengerScene g, int shore, int person)
    {
        var village = g.villages[shore];
        var door = Door(village, person);
        var out_ = g.asks[shore] - door;
        out_.y = 0f;
        var at = door + out_.normalized * Beside;
        at.y = village.High(Flat(at));
        return new LiveNow { at = at, turn = Turn(-out_) };
    }

    LiveNow ByTheirSide(PassengerScene g, int who, int shore, float later, bool met = false)
    {
        var village = g.villages[shore];
        int person = PassengersKept.MeetsThem(who, shore);
        float t = g.t[shore] + later;
        var kin = village.life.Now(village.life.people[person], t);
        if (!kin.seen || kin.Abed) return later != 0f || met ? BeforeTheDoor(g, shore, person) : default;
        var off = Quaternion.Euler(0f, kin.turn, 0f) * SideOf(village, shore, person, kin, t);
        var at = kin.at + off;
        at.y = village.High(Flat(at));
        var eyes = kin.at + Vector3.up * (kin.act.Seated ? 0.8f : 1.5f);
        if (kin.walks)
        {
            var going = PersonActs.Of("walking");
            return new LiveNow { seen = true, walks = true, share = 1f, pace = kin.pace, act = going, actTime = kin.actTime / Mathf.Max(0.1f, life.people[who].frame.share), at = at, turn = kin.turn, seat = PersonActing.SeatHigh };
        }
        double world = t;
        float toThem = Turn(kin.at - at);
        LiveNow n;
        if (met) n = One(who, at, toThem, Child(who) ? "hopping" : "nodding", Child(who) ? Posture.Own : Posture.Stand, world, 0.5f);
        else if (kin.act.posture is Posture.Stand or Posture.Go) n = Stays(who, at, Mathf.LerpAngle(kin.turn, toThem, 0.5f), Posture.Stand, stands, world);
        else n = Stays(who, at, Mathf.LerpAngle(kin.turn, toThem, 0.4f), Child(who) ? Posture.KneesUp : Posture.Floor, Child(who) ? sits : sitsOld, world);
        n.looks = eyes;
        return n;
    }

    public Vector3 Mouth(int who, LiveNow n) => n.at + (n.Tipped ? n.tipped * Vector3.up : Vector3.up) * (Tall(who) * (n.walks || n.act.posture is Posture.Stand or Posture.Go or Posture.Own ? VillageLife.EyeHigh : 0.5f));
}
