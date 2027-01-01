using System.Collections.Generic;
using UnityEngine;

// The village's twenty-four as living bodies while they are carried over the sea (#1631), worked out from what is told (PeopleCarried), the clock and where the ship lies, so every machine has them in the same places with nothing else sent: waiting on the beach; getting up when their household is asked, taking up what is theirs, down to the gangway and up it one behind the other, the old one on an arm, a child running back for the thing he forgot; living on her decks by day, in a heap by night, below in heavy weather; and over her side, along the line and through the shallows with the fire first and the old one on a back. They make room for whoever walks among them, and go with her a beat late (DeckSway).
public sealed class CarryGround
{
    public Vector3[] beach, landed;
    public float[] beachTurn, landedTurn;
    public Vector3[][] down;
    public Vector3[] toTheGangway;
    public Vector3 gangwayHead;
    public int gangwaySide = -1;
    public System.Func<Vector2, float> height = _ => -100f;
    public float sea;
}

public struct ShipNow
{
    public bool there;
    public Vector3 at;
    public Quaternion turn;

    public readonly Vector3 World(Vector3 local) => at + turn * local;

    public readonly Vector3 Local(Vector3 world) => Quaternion.Inverse(turn) * (world - at);

    public readonly float Heading
    {
        get
        {
            var ahead = turn * Vector3.forward;
            return Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg;
        }
    }
}

public sealed class AboardAlive : LiveVillage
{
    public const float Clear = 0.58f, StepsAside = 2.4f, MostAside = 0.75f, SeenComing = 0.55f, ActsFrom = 9f, ActsMore = 6f, Changes = 0.6f, HipHigh = 0.17f, Afloat = 0.74f, InWater = 0.62f, StepsDownIn = 2f, AlongTheLine = 0.8f, PortInboard = 2.55f, LadderOut = 0.42f, Points = 11f, LooksAfter = 1.6f, BowlFrom = 11.9f, BowlHolds = 7f, BowlPasses = 1.6f, BackUp = 0.98f, BackBehind = 0.33f, Mounts = 1.6f, TurnsRound = 1.2f, StaysWet = 600f, SleepFrom = 21.5f, StaysAwake = 0.2f;

    static readonly string[] waits = { "arms round the knees", "leaning back" }, waitsOld = { "hands in the lap", "chin in hand", "hands on the knees" }, ashore = { "listening", "shading the eyes", "hands on the hips", "listening" }, onSand = { "arms round the knees", "leaning back" };

    public static IEnumerable<(string name, Posture posture)> Besides
    {
        get
        {
            foreach (string a in waits) yield return (a, Posture.KneesUp);
            foreach (string a in waitsOld) yield return (a, Posture.Floor);
            foreach (string a in ashore) yield return (a, Posture.Stand);
            yield return ("hands on the knees", Posture.Squat);
        }
    }

    public readonly int seed;
    public readonly DeckWays ways;
    public DeckSway sway = new();
    public System.Func<int, bool> taken = _ => true;
    readonly Vector3[] aside = new Vector3[CarryPlan.Everybody];
    readonly Dictionary<int, Vector3> stood = new();
    readonly float[] height = new float[CarryPlan.Everybody];

    public AboardAlive(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, IReadOnlyList<string> names, int seed, float secondsAnHour = 50f)
    {
        this.seed = seed;
        this.secondsAnHour = secondsAnHour;
        hats = new bool[CarryPlan.People];
        var cast = HomeCast.Rows(rows);
        var people = new List<LivePerson>();
        for (int i = 0; i < CarryPlan.People; i++)
        {
            people.Add(new LivePerson { index = i, name = names != null ? names[i] : cast[i].name, row = cast[i], frame = frames[cast[i].model] });
            height[i] = people[i].frame.height;
        }
        life = new VillageLife(seed, people);
        for (int k = 0; k < CarryPlan.Singers; k++) Sings(k, people[HomeCast.Kas].frame);
        var sitters = new List<Vector3>();
        for (int i = 0; i < CarryPlan.Everybody; i++) sitters.Add(CarryPlan.SeatOf(i, DeckHours.Day).at);
        ways = new DeckWays(sitters);
    }

    public void Prepare()
    {
        for (int i = 0; i < CarryPlan.Everybody; i++)
        {
            foreach (int side in new[] { -1, 1 }) ToTheirPlace(i, side, DeckHours.Day);
            foreach (var (from, to) in new[] { (DeckHours.Day, DeckHours.Night), (DeckHours.Night, DeckHours.Day), (DeckHours.Day, DeckHours.Below), (DeckHours.Below, DeckHours.Day), (DeckHours.Night, DeckHours.Below), (DeckHours.Below, DeckHours.Night) }) Between(i, from, to);
        }
    }

    static Vector3 Port(int side) => new(side * PortInboard, ShipPlan.MainDeck, ShipPlan.GangwayPort);

    Vector3[] ToTheirPlace(int who, int side, DeckHours g) => ways.Way(Port(side), CarryPlan.SeatOf(who, g).at) ?? new[] { Port(side), CarryPlan.SeatOf(who, g).at };

    Vector3[] Between(int who, DeckHours from, DeckHours to) => ways.Way(CarryPlan.SeatOf(who, from).at, CarryPlan.SeatOf(who, to).at) ?? new[] { CarryPlan.SeatOf(who, from).at, CarryPlan.SeatOf(who, to).at };

    public float DeckMetres(int who, int side, DeckHours g) => DeckWays.Length(ToTheirPlace(who, side == 0 ? -1 : side, g));

    static Vector3[] Joined(Vector3 from, Vector3[] rest)
    {
        var all = new Vector3[rest.Length + 1];
        all[0] = from;
        rest.CopyTo(all, 1);
        return all;
    }

    public float GangwayMetres(int who, CarryGround g) => DeckWays.Length(Joined(g.beach[who], g.toTheGangway));

    public PersonFrame[] singers = new PersonFrame[CarryPlan.Singers];

    public void Sings(int k, PersonFrame frame) => (singers[k], height[CarryPlan.People + k]) = (frame, frame.height);

    float Share(int who) => CarryPlan.Guest(who) ? singers[who - CarryPlan.People].share : life.people[who].frame.share;

    float U(int a, int b, int c) => Seeded.Unit(seed, a, b, 16310 + c);

    LiveNow Walk(int who, Vector3 at, Vector3 heading, float metres, string act, float pace)
    {
        var a = PersonActs.Of(act);
        return new LiveNow { seen = true, walks = true, share = 1f, pace = pace, act = a, actTime = metres / (VillageLife.StrideMetres * a.stride * Share(who)) * a.seconds, at = at, turn = Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg, seat = PersonActing.SeatHigh };
    }

    LiveNow Rests(int who, Vector3 at, float turn, Posture posture, float seat, IReadOnlyList<string> acts, double world) => Rests(seed, who, at, turn, posture, seat, acts, world);

    public static LiveNow Rests(int seed, int who, Vector3 at, float turn, Posture posture, float seat, IReadOnlyList<string> acts, double world)
    {
        float Own(int b, int c) => Seeded.Unit(seed, who, b, 16310 + c);
        float beat = ActsFrom + ActsMore * Own(0, 1);
        double k = System.Math.Floor(world / beat + Own(0, 2));
        float into = (float)(world - (k - Own(0, 2)) * beat);
        PersonAct Of(double b) => VillageLife.ActFor(acts[Mathf.Min(acts.Count - 1, (int)(Own((int)(b % 100000), 3) * acts.Count))], posture);
        var now = Of(k);
        var n = new LiveNow { seen = true, share = 1f, act = now, actTime = now.once ? into : (float)(world % 3600.0) + 7f * who, at = at, turn = turn, seat = posture == Posture.Seat || posture == Posture.Own ? seat : PersonActing.SeatHigh };
        var was = Of(k - 1);
        if (into < Changes && was != now) (n.was, n.wasTime, n.wasSeat, n.share) = (was, was.once ? beat : n.actTime, n.seat, into / Changes);
        return n;
    }

    public static LiveNow Upright(LiveNow n, float since, float takes)
    {
        if (since >= takes) return n;
        (n.was, n.wasTime, n.wasSeat, n.share) = (PersonActs.Of("listening, standing"), 0f, n.seat, Mathf.Clamp01(since / takes));
        return n;
    }

    static LiveNow Instead(LiveNow n, string act, Posture posture, float since, float until = float.PositiveInfinity)
    {
        var to = VillageLife.ActFor(act, posture);
        if (to == null) return n;
        (n.was, n.wasTime, n.wasSeat, n.share) = (n.act, n.actTime, n.seat, Mathf.Clamp01(Mathf.Min(since, until) / Changes));
        (n.act, n.actTime) = (to, to.once ? since : since + 2f);
        return n;
    }

    public string Going(int who, PeopleCarried c)
    {
        if (c.Bears(who)) return "carrying the fire, going";
        if (who == CarryPlan.GivesTheArm && c.people[CarryPlan.OldOne].where == CarriedAt.Boarding) return "giving an arm, going";
        if (who == CarryPlan.OldOne && c.people[CarryPlan.GivesTheArm].where == CarriedAt.Boarding) return "on an arm, going";
        foreach (var (giver, old) in CarryPlan.Arms)
        {
            if (giver == CarryPlan.GivesTheArm) continue;
            if (who == giver) return "giving an arm, going";
            if (who == old) return "on an arm, going";
        }
        if (who == CarryPlan.PotBetween.left) return "the pot between two, left hand, going";
        return Saves(who).Any && who != CarryPlan.BringsTheFire ? Named(Saves(who).going) : "walking";
    }

    static Saved Saves(int who) => CarryPlan.Saves[who];

    static string Named(string act) => PersonActs.Has(act) ? act : act + ", going";

    public string InTheWater(int who, PeopleCarried c, bool deep)
    {
        if (c.Bears(who)) return "the fire held high, going";
        if (who == CarryPlan.GivesTheArm) return "bearing somebody, going";
        foreach (var (thing, name) in ActsAboard.OnTheHead)
            if (Saves(who).thing == thing && who != CarryPlan.BringsTheFire) return name + ", going";
        return deep ? "along a line, going" : "wading, going";
    }

    public static float DownMetres(int who, CarryGround g) => g.down != null && g.down[who] is { Length: > 1 } way ? DeckWays.Length(way) : 0f;

    LiveNow ComesDown(int who, PeopleCarried c, CarryGround g, double world)
    {
        var way = g.down[who];
        float pace = PeopleCarried.Pace(who), gone = Mathf.Max(0f, (float)(world - c.Of(who).at) * pace);
        var at = DeckWays.Along(way, gone, out _);
        if (g.height(new Vector2(at.x, at.z)) is > -50f and var ground) at.y = ground + StoodOver(way[0], g) * (1f - PersonTurns.Soft(gone / StepsDownIn));
        return Walk(who, at, DeckWays.Heads(way, gone, 0.7f), gone, Going(who, c), pace);
    }

    static float StoodOver(Vector3 from, CarryGround g) => g.height(new Vector2(from.x, from.z)) is > -50f and var ground ? from.y - ground : 0f;

    LiveNow WaitsAshore(int who, PeopleCarried c, CarryGround g, double world)
    {
        float left = (float)(c.Of(who).at - world) + DownMetres(who, g) / PeopleCarried.Pace(who);
        if (c.Of(who).where == CarriedAt.Ashore && left > 0f) return ComesDown(who, c, g, world);
        bool sits = CarryPlan.AgeOf(who) != AgeBand.Old;
        if (who == CarryPlan.BringsTheFire && c.pot is not { embers: { Out: true } }) return Rests(who, g.beach[who], g.beachTurn[who], Posture.KneesUp, 0f, new[] { "holding the fire" }, world);
        return Rests(who, g.beach[who], g.beachTurn[who], sits ? Posture.KneesUp : Posture.Floor, 0f, sits ? waits : waitsOld, world);
    }

    LiveNow GetsUp(int who, PeopleCarried c, CarryGround g, double world, float to)
    {
        var sitting = WaitsAshore(who, c, g, world);
        if (to > PeopleCarried.GetsUp + PeopleCarried.PicksUp) return sitting;
        var bent = VillageLife.ActFor(c.Bears(who) ? "holding the fire" : "hands on the knees", c.Bears(who) ? Posture.Stand : Posture.Squat);
        if (to > PeopleCarried.GetsUp) return Eased(sitting, bent, (PeopleCarried.GetsUp + PeopleCarried.PicksUp - to) / PeopleCarried.PicksUp);
        sitting.act = bent;
        return Eased(sitting, PersonActs.Of(c.Bears(who) ? "holding the fire, standing" : "listening, standing"), 1f - to / PeopleCarried.GetsUp);
    }

    LiveNow WalksBeside(int who, int lead, PeopleCarried c, CarryGround g, double world)
    {
        var theirs = Joined(g.beach[lead], g.toTheGangway);
        float long_ = DeckWays.Length(theirs), pace = PeopleCarried.Pace(lead), gone = long_ - (float)(c.people[lead].gate - world) * pace;
        if (gone < 0f) return GetsUp(who, c, g, world, -gone / pace);
        string going = Going(who, c);
        var by = DeckWays.Along(theirs, Mathf.Min(gone, long_), out _);
        var heads = DeckWays.Heads(theirs, Mathf.Min(gone, long_), 0.7f);
        var beside = by + new Vector3(heads.z, 0f, -heads.x) * ((who == CarryPlan.PotBetween.left ? 0.62f : 0.47f) * Mathf.Clamp01((long_ + pace * PeopleCarried.PairApart - gone) / 1.2f));
        float up = g.height(new Vector2(beside.x, beside.z)), share = PersonTurns.Soft(gone / 3.5f);
        if (Mathf.Abs(up - by.y) < 0.4f) beside.y = up;
        var at = Vector3.Lerp(g.beach[who], beside, share);
        return Walk(who, at, share < 0.5f && (beside - g.beach[who]).sqrMagnitude > 0.5f ? beside - g.beach[who] : heads, gone, going, pace);
    }

    static LiveNow Wide(LiveNow n, float share, float way)
    {
        float a = n.turn * Mathf.Deg2Rad;
        n.at -= new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a)) * (1.1f * PersonTurns.Soft(share) * way);
        return n;
    }

    LiveNow Boards(int who, PeopleCarried c, ShipNow ship, CarryGround g, double world, out bool onDeck)
    {
        onDeck = false;
        int lead = PeopleCarried.Leads(who);
        if (lead >= 0 && c.people[lead].where == CarriedAt.Boarding && c.people[lead].at == c.Of(who).at && world < c.Of(who).gate) return WalksBeside(who, lead, c, g, world);
        var way = Joined(g.beach[who], g.toTheGangway);
        float metres = DeckWays.Length(way), pace = PeopleCarried.Pace(who);
        double gate = c.Of(who).gate, leaves = gate - metres / pace;
        bool fetches = who == CarryPlan.ForgetsSomething;
        float share = PeopleCarried.FetchShare * metres;
        if (fetches) leaves -= 2f * share / PeopleCarried.RunsBack + PeopleCarried.FetchTakes;
        if (world < leaves) return GetsUp(who, c, g, world, (float)(leaves - world));
        float gone = (float)(world - leaves) * pace;
        string going = Going(who, c);
        if (world < gate)
        {
            if (fetches)
            {
                float out_ = share / pace, back = share / PeopleCarried.RunsBack, since = (float)(world - leaves);
                float ahead = since * pace, home = share - (since - out_) * PeopleCarried.RunsBack;
                if (since < out_) return Wide(Walked(who, way, ahead, "walking", pace), (ahead - share + 2f) / 2f, 1f);
                if (since < out_ + back) return Wide(Walked(who, way, home, "running away", PeopleCarried.RunsBack, true), home / 4f, -1f);
                if (since < out_ + back + PeopleCarried.FetchTakes)
                {
                    var at = Rests(who, way[0], g.beachTurn[who], Posture.Squat, 0f, new[] { "hands on the knees" }, world);
                    return Upright(at, Mathf.Min(since - out_ - back, out_ + back + PeopleCarried.FetchTakes - since), 0.7f);
                }
                since -= out_ + back + PeopleCarried.FetchTakes;
                float gains = since * PeopleCarried.RunsBack, goes = share + (since - back) * pace;
                if (since < back) return Wide(Walked(who, way, gains, "a toy held close, going", PeopleCarried.RunsBack), gains / 4f, 1f);
                return Wide(Walked(who, way, goes, going, pace), (metres - goes - 1f) / 2.5f, 1f);
            }
            return Walked(who, way, gone, going, pace);
        }
        float up_ = (float)(world - gate);
        if (up_ < PeopleCarried.UpTheGangway)
        {
            var foot = g.toTheGangway[g.toTheGangway.Length - 1];
            var head = ship.there ? ship.World(Head(g.gangwaySide)) : g.gangwayHead;
            var over = ship.there ? ship.World(Port(g.gangwaySide)) : g.gangwayHead;
            const float plank = 0.72f;
            float s = up_ / PeopleCarried.UpTheGangway;
            var at = s < plank ? Vector3.Lerp(foot, head, s / plank) : Vector3.Lerp(head, over, (s - plank) / (1f - plank));
            return Walk(who, at, head - foot, metres + s * ((head - foot).magnitude + (over - head).magnitude), going, 0.8f);
        }
        onDeck = true;
        return Comes(who, ToTheirPlace(who, g.gangwaySide, c.now), (up_ - PeopleCarried.UpTheGangway) * PeopleCarried.Moves, going, c, world);
    }

    public static Vector3 Head(int side) => new(side * (ShipParts.Half(ShipPlan.GangwayPort) - Gang), ShipParts.SideTop(ShipPlan.GangwayPort) + ShipParts.CapThick, ShipPlan.GangwayPort);

    const float Gang = 0.15f;

    public static LiveNow Eased(LiveNow from, PersonAct to, float u)
    {
        (from.was, from.wasTime, from.wasSeat, from.share) = (from.act, from.actTime, from.seat, Mathf.Clamp01(u));
        (from.act, from.actTime) = (to, 0f);
        return from;
    }

    LiveNow Walked(int who, Vector3[] way, float metres, string act, float pace, bool back = false)
    {
        var at = DeckWays.Along(way, metres, out _);
        var heads = DeckWays.Heads(way, metres, pace > 2f ? 2.6f : 0.28f);
        return Walk(who, at, back ? -heads : heads, metres, act, pace);
    }

    LiveNow Comes(int who, Vector3[] way, float metres, string going, PeopleCarried c, double world)
    {
        float length = DeckWays.Length(way);
        if (metres < length) return Walked(who, way, metres, going, PeopleCarried.Moves);
        return Upright(Sits(who, c, c.now, world), (metres - length) / PeopleCarried.Moves, PeopleCarried.Settles);
    }

    LiveNow Sits(int who, PeopleCarried c, DeckHours g, double world)
    {
        var s = CarryPlan.SeatOf(who, g);
        if (s.Lies) return new LiveNow { seen = true, share = 1f, act = VillageLife.ActFor("asleep", Posture.Curled), actTime = (float)(world % 3600.0) + 7f * who, at = s.at, turn = s.turn, seat = PersonActing.SeatHigh };
        var n = Rests(who, s.at, s.turn, s.posture, s.seat, s.acts, world);
        bool handing = world < c.fireAt + PeopleCarried.Passing;
        if (c.Bears(who) || handing && c.fireFrom == who && c.fire >= 0) n = Instead(n, "holding the fire", s.posture, Changes);
        if (handing && (c.fireFrom >= 0 || c.pot != null) && (who == c.fire || who == c.fireFrom))
        {
            int other = who == c.fire ? c.fireFrom : c.fire;
            var to = Quaternion.Euler(0f, -s.turn, 0f) * ((other >= 0 ? CarryPlan.SeatOf(other, g).at : c.pot.at) - s.at);
            float since = (float)(world - c.fireAt);
            bool mine = other < 0 ? who == c.fire : who == c.fireFrom == since < PeopleCarried.Passing * 0.5f;
            n = Instead(n, (mine ? "handing on the fire to the " : "reaching to the ") + (to.x < 0f ? "left" : "right"), s.posture, since + 0.2f, PeopleCarried.Passing - since);
            if (n.act.thing == PersonThing.None && n.was != null && n.was.thing == PersonThing.FirePot && !mine) n.was = VillageLife.ActFor("arms round the knees", s.posture) ?? VillageLife.ActFor("hands in the lap", s.posture);
        }
        else if (c.pot is { offeredTo: >= 0 } held && c.Bears(who) && world < held.offeredAt + PotAboard.OffersFor)
        {
            float since = (float)(world - held.offeredAt), side = (Quaternion.Euler(0f, -s.turn, 0f) * (held.at - s.at)).x;
            n = Instead(n, "handing on the fire to the " + (side < 0f ? "left" : "right"), s.posture, since, PotAboard.OffersFor - since);
        }
        else if (c.pot != null && c.Bears(who) && c.pot.embers.sinceBreath < 1f) n = Instead(n, "breathing on the fire", s.posture, Changes);
        else if (c.lively && g == DeckHours.Day && !c.Bears(who) && n.act.thing != PersonThing.Spoon) n = Instead(n, "holding on", s.posture == Posture.Own ? Posture.Seat : s.posture, Changes);
        return n;
    }

    public bool Moving(PeopleCarried c, double world) => world < c.gathered + PeopleCarried.MovesTake && c.now != c.was;

    int[] order;
    (DeckHours, DeckHours) ordered = (DeckHours.Day, DeckHours.Day);

    int[] OrderFor(DeckHours was, DeckHours now)
    {
        var by = new List<int>();
        for (int i = 0; i < CarryPlan.Everybody; i++) by.Add(i);
        by.Sort((a, b) => DeckWays.Length(Between(a, was, now)) is var la && DeckWays.Length(Between(b, was, now)) is var lb && la != lb ? la.CompareTo(lb) : a.CompareTo(b));
        var turns = new int[CarryPlan.Everybody];
        for (int k = 0; k < by.Count; k++) turns[by[k]] = k;
        return turns;
    }

    int TurnOf(int who, PeopleCarried c)
    {
        if (order == null || ordered != (c.was, c.now))
        {
            order = OrderFor(c.was, c.now);
            ordered = (c.was, c.now);
        }
        return order[who];
    }

    LiveNow Lives(int who, PeopleCarried c, ShipNow ship, double world, float hour)
    {
        if (Moving(c, world))
        {
            float since = (float)(world - c.gathered) - 1f - TurnOf(who, c) * PeopleCarried.MovesApart;
            var from = CarryPlan.SeatOf(who, c.was);
            if (since < 0f) return Sits(who, c, c.was, world);
            if (since < PeopleCarried.Settles)
            {
                var up = Sits(who, c, c.was, world);
                if (up.act.posture == Posture.Curled) up.act = VillageLife.ActFor("arms round the knees", Posture.KneesUp);
                return Eased(up, PersonActs.Of("listening, standing"), since / PeopleCarried.Settles);
            }
            return Comes(who, Between(who, c.was, c.now), (since - PeopleCarried.Settles) * PeopleCarried.Moves, c.Bears(who) ? "carrying the fire, going" : "walking", c, world);
        }
        if (Looks(who, c, ship, world) is { } looking) return looking;
        var n = Sits(who, c, c.now, world);
        if (c.pot != null && Heeds(who, ref n, c, ship, world)) return n;
        if (c.now == DeckHours.Below && (hour >= SleepFrom || hour < PeopleCarried.DayFrom) && !c.Bears(who) && world > c.fireAt + PeopleCarried.Passing && U(who, 9, 9) > StaysAwake) n = Instead(n, CarryPlan.SeatOf(who, DeckHours.Below).posture == Posture.Seat ? "nodding off" : "asleep on the knees", CarryPlan.SeatOf(who, DeckHours.Below).posture, Changes);
        if (c.now != DeckHours.Day || c.lively || world < c.fireAt + PeopleCarried.Passing) return n;
        n = Bowl(who, n, c, hour);
        return Sight(who, n, c, ship, world);
    }

    public const float Heeding = 1.7f, AskFor = 7f, PotOver = 0.42f;

    LiveNow? Looks(int who, PeopleCarried c, ShipNow ship, double world)
    {
        if (c.pot == null || c.pot.curious != who || world < c.pot.looksAt || c.now != DeckHours.Day) return null;
        var way = ways.Way(CarryPlan.SeatOf(who, DeckHours.Day).at, c.pot.looksFrom);
        if (way == null) return null;
        float since = (float)(world - c.pot.looksAt), up = PeopleCarried.Settles, walk = DeckWays.Length(way) / PotAboard.WalksAt, there = up + walk, back = there + PotAboard.LooksFor;
        if (since > back + walk + up) return null;
        if (since < up) return Eased(Sits(who, c, c.now, world), PersonActs.Of("listening, standing"), since / up);
        if (since < there) return Walked(who, way, (since - up) * PotAboard.WalksAt, "walking", PotAboard.WalksAt);
        if (since < back)
        {
            var pot = c.pot.Where(c) ?? c.pot.looksFrom;
            var to = pot - c.pot.looksFrom;
            var n = Rests(who, c.pot.looksFrom, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, Posture.Squat, 0f, new[] { "hands on the knees" }, world);
            if (ship.there) n.looks = ship.World(pot + Vector3.up * PotOver);
            (n.mood, n.feels) = (FaceShape.Surprise, 0.55f);
            return Upright(n, Mathf.Min(since - there, back - since), 0.7f);
        }
        if (since < back + walk) return Walked(who, way, DeckWays.Length(way) - (since - back) * PotAboard.WalksAt, "walking", PotAboard.WalksAt, true);
        return Upright(Sits(who, c, c.now, world), since - back - walk, up);
    }

    bool Heeds(int who, ref LiveNow n, PeopleCarried c, ShipNow ship, double world)
    {
        if (!ship.there || c.pot.embers.Out || c.pot.Where(c) is not { } pot) return false;
        float since = (float)(world - c.pot.saidAt);
        if (who == CarryPlan.OldOne && (c.pot.Says == PotSays.Asks || c.pot.Says == PotSays.Grey && c.now == DeckHours.Night) && since < AskFor && !c.Bears(who))
        {
            var seat = CarryPlan.SeatOf(who, c.now);
            n = Instead(n, seat.posture == Posture.KneesUp ? "arms round the knees" : "hands in the lap", seat.posture, since, AskFor - since);
            n.looks = ship.World(pot + Vector3.up * PotOver);
            return true;
        }
        if (c.pot.embers.sinceBreath < 1f && !c.Bears(who) && n.act.look != FaceShape.Blink && !n.act.atWork && (n.at - pot).magnitude < Heeding) n.looks = ship.World(pot + Vector3.up * PotOver);
        return false;
    }

    LiveNow Bowl(int who, LiveNow n, PeopleCarried c, float hour)
    {
        float t = (hour - BowlFrom) * secondsAnHour, each = BowlHolds + BowlPasses;
        if (t < 0f || t > each * CarryPlan.BowlGoes.Length) return n;
        int turn = 0;
        foreach (int i in CarryPlan.BowlGoes)
        {
            if (i == c.fire || !c.InTheShip(i)) continue;
            float since = t - turn++ * each;
            if (i != who || since < -BowlPasses || since > each) continue;
            if (since < 0f) return turn == 1 ? n : Instead(n, "reaching to the right", CarryPlan.Day[who].posture, since + BowlPasses);
            return since < BowlHolds ? Instead(n, "drinking from the bowl", Posture.Floor, since + Changes) : Instead(n, "handing on the bowl", Posture.Floor, since - BowlHolds + 0.2f);
        }
        return n;
    }

    public static int PointsTo(float bearing)
    {
        int best = HomeCast.Kal;
        float least = float.PositiveInfinity;
        foreach (int who in new[] { HomeCast.Moralik, HomeCast.Niloth, HomeCast.Kal })
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(CarryPlan.Day[who].turn, bearing));
            if (off < least) (least, best) = (off, who);
        }
        return best;
    }

    LiveNow Sight(int who, LiveNow n, PeopleCarried c, ShipNow ship, double world)
    {
        float since = (float)(world - c.sightAt);
        if (since < 0f || since > Points || !ship.there) return n;
        var here = World.Of(new Vector2(ship.at.x, ship.at.z));
        var to = World.Offset(here, c.sight);
        float bearing = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg - ship.Heading;
        int points = PointsTo(bearing);
        var far = ship.at + new Vector3(to.x, 0f, to.y).normalized * 400f + Vector3.up * 8f;
        if (who == points)
        {
            n = Instead(n, "pointing out to sea", Posture.Stand, since, Points - since);
            n.turn = Mathf.LerpAngle(CarryPlan.Day[who].turn, bearing, PersonTurns.Soft(Mathf.Min(since, Points - since) / 1.2f));
            n.looks = far;
        }
        else if (since > LooksAfter + 1.5f * U(who, 7, 4) && since < Points - U(who, 7, 5) && !n.act.atWork) n.looks = far;
        return n;
    }

    public static Vector2 Bow(ShipNow ship)
    {
        var bow = ship.World(ShoreLine.AtTheBow);
        return new Vector2(bow.x, bow.z);
    }

    public Vector3[] ToTheShore(int who, PeopleCarried c, ShipNow ship, CarryGround g)
    {
        var foot = ship.World(Outside(c.land.side));
        var shore = World.InScene(c.land.shore);
        var line = ShoreLine.Joins(Bow(ship), shore, new Vector2(foot.x, foot.z));
        return new[] { new Vector3(foot.x, 0f, foot.z), new Vector3(line.x, 0f, line.y), new Vector3(shore.x, 0f, shore.y), new Vector3(g.landed[who].x, 0f, g.landed[who].z) };
    }

    public static Vector3 Outside(int side) => new(side * (ShipParts.Half(ShipPlan.GangwayPort) + LadderOut), ShipPlan.MainDeck, ShipPlan.GangwayPort);

    public float ShoreSeconds(int who, PeopleCarried c, ShipNow ship, CarryGround g) => DeckWays.Length(ToTheShore(who == CarryPlan.OldOne ? CarryPlan.GivesTheArm : who, c, ship, g)) / InWater;

    LiveNow GoesAshore(int who, PeopleCarried c, ShipNow ship, CarryGround g, double world, out bool onDeck)
    {
        onDeck = true;
        int borne = CarryPlan.OldOne;
        if (who == borne && c.people[CarryPlan.GivesTheArm].where == CarriedAt.Landing) return Borne(c, ship, g, world, out onDeck);
        var way = ToTheirPlace(who, c.land.side, c.now);
        float metres = DeckWays.Length(way), out_ = metres / PeopleCarried.Moves;
        double gate = c.Of(who).gate;
        float to = (float)(gate - world);
        string going = who == CarryPlan.GivesTheArm ? "bearing somebody, going" : Going(who, c);
        if (to > out_ + PeopleCarried.Settles) return Sits(who, c, c.now, world);
        if (to > out_) return Eased(Sits(who, c, c.now, world), PersonActs.Of(c.Bears(who) ? "holding the fire, standing" : "listening, standing"), 1f - (to - out_) / PeopleCarried.Settles);
        if (to > 0f) return Walked(who, way, to * PeopleCarried.Moves, going, PeopleCarried.Moves, true);
        float down = -to;
        var outside = Outside(c.land.side);
        if (down < PeopleCarried.DownTheSide)
        {
            float s = down / PeopleCarried.DownTheSide;
            var top = ship.World(new Vector3(outside.x, ShipPlan.MainDeck, outside.z));
            var wet = new Vector3(top.x, Feet(who, new Vector2(top.x, top.z), g), top.z);
            var at = s < 0.15f ? Vector3.Lerp(ship.World(Port(c.land.side)), top, s / 0.15f) : Vector3.Lerp(top, wet, (s - 0.15f) / 0.85f);
            onDeck = false;
            var n = Walk(who, at, ship.turn * new Vector3(-c.land.side, 0f, 0f), down * 0.7f, "down the side, going", 0.6f);
            n.turn = Mathf.LerpAngle(n.turn + 180f, n.turn, PersonTurns.Soft(down / TurnsRound));
            return n;
        }
        onDeck = false;
        var shore = ToTheShore(who, c, ship, g);
        float length = DeckWays.Length(shore), gone = (down - PeopleCarried.DownTheSide) * InWater;
        if (gone >= length) return StaysAshore(who, c, g, world, gate + PeopleCarried.DownTheSide + length / InWater);
        var wades = InTheShallows(who, c, g, shore, gone);
        var in_ = ship.turn * new Vector3(-c.land.side, 0f, 0f);
        wades.turn = Mathf.LerpAngle(Mathf.Atan2(in_.x, in_.z) * Mathf.Rad2Deg, wades.turn, PersonTurns.Soft(gone / InWater / TurnsRound));
        return wades;
    }

    float Feet(int who, Vector2 at, CarryGround g) => Mathf.Max(g.height(at), g.sea - Afloat * height[who]);

    LiveNow InTheShallows(int who, PeopleCarried c, CarryGround g, Vector3[] shore, float gone)
    {
        var at = DeckWays.Along(shore, gone, out var heads);
        var flat = new Vector2(at.x, at.z);
        float ground = g.height(flat), feet = Feet(who, flat, g), deep = g.sea - feet;
        at.y = feet;
        string act = deep > 0.3f ? InTheWater(who, c, feet > ground + 0.02f) : who == CarryPlan.GivesTheArm ? "bearing somebody, going" : Going(who, c);
        return Walk(who, at, heads, gone, act, InWater);
    }

    LiveNow Borne(PeopleCarried c, ShipNow ship, CarryGround g, double world, out bool onDeck)
    {
        int bearer = CarryPlan.GivesTheArm, who = CarryPlan.OldOne;
        var n = GoesAshore(bearer, c, ship, g, world, out onDeck);
        if (!n.walks) return c.people[bearer].gate > world ? Sits(who, c, c.now, world) : StaysAshore(who, c, g, world, c.people[bearer].gate + PeopleCarried.DownTheSide + ShoreSeconds(bearer, c, ship, g));
        var way = ToTheirPlace(bearer, c.land.side, c.now);
        float since = DeckWays.Length(way) / PeopleCarried.Moves - (float)(c.people[bearer].gate - world);
        var on = Quaternion.Euler(0f, n.turn, 0f);
        n.act = PersonActs.Of("on somebody's back");
        n.actTime = (float)(world % 600.0);
        n.walks = false;
        n.at += on * new Vector3(0f, BackUp * life.people[bearer].frame.share, -BackBehind);
        if (since >= Mounts) return n;
        var sat = Sits(who, c, c.now, world);
        float u = PersonTurns.Soft(since / Mounts);
        sat.at = Vector3.Lerp(sat.at, n.at, u);
        sat.turn = Mathf.LerpAngle(sat.turn, n.turn, u);
        return Eased(sat, n.act, since / Mounts);
    }

    LiveNow StaysAshore(int who, PeopleCarried c, CarryGround g, double world, double since) => StaysAshore(seed, who, c.Bears(who), g.landed, g.landedTurn, world, since, who == CarryPlan.OldOne ? OnHisBack(c, g) : default);

    Vector3 OnHisBack(PeopleCarried c, CarryGround g)
    {
        var shore = World.InScene(c.land.shore);
        var ahead = g.landed[CarryPlan.GivesTheArm] - new Vector3(shore.x, 0f, shore.y);
        ahead.y = 0f;
        return ahead.normalized * -BackBehind + Vector3.up * (BackUp * life.people[CarryPlan.GivesTheArm].frame.share);
    }

    public static LiveNow StaysAshore(int seed, int who, bool fire, Vector3[] landed, float[] landedTurn, double world, double since, Vector3 back = default)
    {
        LiveNow Rests(int who, Vector3 at, float turn, Posture posture, float seat, IReadOnlyList<string> acts, double world) => AboardAlive.Rests(seed, who, at, turn, posture, seat, acts, world);
        float t = (float)(world - since), sitsAt = who == CarryPlan.SitsDownFirst ? 0.4f : 22f + 70f * Seeded.Unit(seed, who, 3, 16316);
        var at = who == CarryPlan.OldOne && t < Mounts ? Vector3.Lerp(landed[CarryPlan.GivesTheArm] + back, landed[who], PersonTurns.Soft(t / Mounts)) : landed[who];
        bool old = CarryPlan.AgeOf(who) == AgeBand.Old;
        if (fire) return Rests(who, at, landedTurn[who], Posture.Stand, 0f, new[] { "holding the fire" }, world);
        if (t < sitsAt) return Rests(who, at, landedTurn[who], Posture.Stand, 0f, ashore, world);
        return Upright(Rests(who, at, landedTurn[who], old ? Posture.Floor : Posture.KneesUp, 0f, old ? waitsOld : onSand, world), t - sitsAt, 1.8f);
    }

    public bool SailSpread(PeopleCarried c, ShipNow ship, out Vector3 at, out Quaternion turn)
    {
        (at, turn) = (ship.there ? ship.World(CarryPlan.SailAt) : default, ship.turn * Quaternion.Euler(0f, 4f, 0f));
        return ship.there && c.now == DeckHours.Night && c.Count(CarriedAt.Aboard) > 0;
    }

    public bool Lies(int who, PeopleCarried c, ShipNow ship, CarryGround g, double world, out PersonThing thing, out Vector3 at, out Quaternion turn)
    {
        thing = Saves(who).thing;
        (at, turn) = (default, Quaternion.identity);
        if (thing is PersonThing.None or PersonThing.FirePot) return false;
        var n = Local(who, c, ship, g, world, 12f, out _);
        if (!n.seen || n.act.thing == thing || n.act.posture == Posture.Go && c.Of(who).where is CarriedAt.Boarding or CarriedAt.Landing && !(who == CarryPlan.ForgetsSomething && world < c.Of(who).gate)) return false;
        float high = thing switch { PersonThing.NetRoll => 0.12f, PersonThing.CookPot => 0.34f, PersonThing.Gourd => 0.09f, PersonThing.Comb or PersonThing.Toy => 0.03f, _ => 0.14f };
        var deck = c.Of(who).where;
        if (deck == CarriedAt.Aboard || deck == CarriedAt.Landing || deck == CarriedAt.Boarding && world > c.Of(who).gate)
        {
            if (!ship.there || !CarryPlan.LiesStowed(who, out var lies)) return false;
            at = ship.World(lies);
            turn = ship.turn * Quaternion.Euler(0f, 40f * who, 0f);
            return true;
        }
        var (by, facing) = deck is CarriedAt.Landed or CarriedAt.Home ? (g.landed[who], g.landedTurn[who]) : (g.beach[who], g.beachTurn[who]);
        turn = Quaternion.Euler(0f, facing + 35f, 0f);
        at = by + Quaternion.Euler(0f, facing, 0f) * new Vector3(0.52f, 0f, 0.1f);
        at.y = g.height(new Vector2(at.x, at.z)) + high;
        return true;
    }

    Vector3[] ahead = System.Array.Empty<Vector3>();

    public void MakeRoom(PeopleCarried c, IReadOnlyList<Vector3> crew, IReadOnlyList<Vector3> where, float dt, int carries = -1)
    {
        if (ahead.Length != crew.Count) ahead = new Vector3[crew.Count];
        for (int k = 0; k < ahead.Length; k++)
        {
            var goes = stood.TryGetValue(k, out var was) && dt > 1e-4f ? (crew[k] - was) / dt : Vector3.zero;
            goes.y = 0f;
            ahead[k] = goes.magnitude < 4f ? goes * SeenComing : Vector3.zero;
            stood[k] = crew[k];
        }
        for (int i = 0; i < aside.Length; i++)
        {
            var wants = Vector3.zero;
            if (c.Comes(i) && c.Of(i).where is CarriedAt.Aboard or CarriedAt.Boarding or CarriedAt.Landing)
                for (int k = 0; k < ahead.Length; k++)
                {
                    var off = where[i] - crew[k];
                    if (Mathf.Abs(off.y) > 1f) continue;
                    off.y = 0f;
                    var feet = crew[k] + ahead[k] * (ahead[k].sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector3.Dot(off, ahead[k]) / ahead[k].sqrMagnitude) : 0f);
                    off = where[i] - feet;
                    off.y = 0f;
                    float d = off.magnitude;
                    float room = Clear + 0.12f + (k == carries ? PotAboard.MoreRoom : 0f);
                    if (d < room) wants = Aside(where[i], feet, d, room);
                }
            var to = wants - aside[i];
            aside[i] = to.magnitude <= StepsAside * dt ? wants : aside[i] + to.normalized * (StepsAside * dt);
            for (int tries = 0; tries < 5 && aside[i] != Vector3.zero && ShipWalk.Blocked(where[i] + aside[i], out _) && !ShipWalk.Blocked(where[i], out _); tries++) aside[i] = tries == 4 ? Vector3.zero : aside[i] * 0.6f;
        }
    }

    static Vector3 Aside(Vector3 seat, Vector3 feet, float d, float room)
    {
        var away = d > 0.03f ? new Vector3(seat.x - feet.x, 0f, seat.z - feet.z) / d : Vector3.right * (seat.x > 0f ? -1f : 1f);
        var best = Vector3.zero;
        float most = d;
        foreach (float turn in new[] { 0f, 35f, -35f, 70f, -70f, 105f, -105f, 140f, -140f })
            for (float far = 0.15f; far <= MostAside; far += 0.15f)
            {
                var step = Quaternion.Euler(0f, turn, 0f) * away * far;
                var at = seat + step;
                if (!ShipWalk.SurfaceAt(at, out float y) || Mathf.Abs(y - seat.y) > 0.12f || !DeckWays.Free(new Vector3(at.x, y, at.z), 0f)) break;
                float clear = new Vector2(at.x - feet.x, at.z - feet.z).magnitude;
                if (clear > most + 0.01f && most < room) (most, best) = (clear, step);
            }
        return best;
    }

    public Vector3 Aside(int who) => aside[who];

    public LiveNow Local(int who, PeopleCarried c, ShipNow ship, CarryGround g, double world, float hour, out bool onDeck)
    {
        onDeck = false;
        if (!c.Comes(who)) return default;
        switch (c.Of(who).where)
        {
            case CarriedAt.Ashore: return g.beach == null || who >= g.beach.Length ? default : WaitsAshore(who, c, g, world);
            case CarriedAt.Boarding: return g.beach == null || g.toTheGangway == null ? default : Boards(who, c, ship, g, world, out onDeck);
            case CarriedAt.Aboard:
                onDeck = true;
                return Lives(who, c, ship, world, hour);
            case CarriedAt.Home when taken(who): return default;
            case CarriedAt.Landing: return g.landed == null ? default : GoesAshore(who, c, ship, g, world, out onDeck);
            default: return g.landed == null ? default : StaysAshore(who, c, g, world, c.Of(who).at);
        }
    }

    static CrossingPart PartOf(int who, PeopleCarried c, double world, float hour) => c.Of(who).where switch
    {
        CarriedAt.Ashore => CrossingPart.OldBeach,
        CarriedAt.Boarding => world < c.Of(who).gate - 6.0 ? CrossingPart.OldBeach : CrossingPart.Plank,
        CarriedAt.Aboard => c.lively || c.now == DeckHours.Below ? CrossingPart.Rough : hour >= CrossingSong.From - 1f || hour < PeopleCarried.DayFrom ? CrossingPart.Dusk : CrossingPart.Aboard,
        CarriedAt.Landing when world < c.Of(who).gate + PeopleCarried.DownTheSide + 4.0 => CrossingPart.Plank,
        _ => CrossingPart.Ashore,
    };

    public LiveNow Now(int who, PeopleCarried c, ShipNow ship, CarryGround g, double world, float hour, int line = 0, int evening = 0)
    {
        var n = Local(who, c, ship, g, world, hour, out bool onDeck);
        if (!n.seen || onDeck && !ship.there) return default;
        CrossingFaces.Lay(ref n, who, PartOf(who, c, world, hour));
        n.wet = who != CarryPlan.OldOne && (c.Of(who).where is CarriedAt.Landed or CarriedAt.Home ? world < c.Of(who).at + StaysWet : c.Of(who).where == CarriedAt.Landing && world > c.Of(who).gate + PeopleCarried.DownTheSide);
        bool lies = n.act.posture == Posture.Curled;
        var lying = lies ? Quaternion.LookRotation(Quaternion.Euler(0f, n.turn - 90f, 0f) * Vector3.forward, Quaternion.Euler(0f, n.turn, 0f) * Vector3.forward) : Quaternion.identity;
        if (lies) n.at += Vector3.up * (HipHigh * Share(who));
        if (!onDeck) return n;
        n.at = ship.World(n.at + aside[who]);
        float own = U(who, 0, 8);
        bool stands = n.walks || n.act.posture is Posture.Stand or Posture.Go || n.act.posture == Posture.Own && n.act.movesSeat < 0f;
        n.tipped = lies ? ship.turn * lying : stands ? sway.Standing(ship.turn, n.turn, own) : ship.turn * Quaternion.Euler(0f, n.turn, 0f);
        if (!stands && !lies) n.bends = sway.Back(n.turn, own);
        n.turn += ship.Heading;
        return n;
    }

    public bool AtSong(int who, PeopleCarried c, double world) => c.Comes(who) && c.Of(who).where == CarriedAt.Aboard && c.InTheShip(CarryPlan.Sings) && !c.lively && c.now == DeckHours.Day && !Moving(c, world);

    public float? Voice(int who, PeopleCarried c, double world, float hour, int line, int evening) => AtSong(who, c, world) && c.sailedOn >= 0 ? CrossingSong.Mouth(who, hour, secondsAnHour, line, evening, c.singers) : null;
}
