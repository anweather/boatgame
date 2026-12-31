using System.Collections.Generic;

// What somebody in a village can be seen doing, each by a name and as data: how the body rests (standing, on a seat, on the ground, down on the heels, lying asleep, going), the move laid over it if one of the moves is it, else what the hands do by themselves (PersonHands), what each hand has in it, the look on the face, and whether the eyes are on the work. PersonActing lays one on a body at any second of it; the crowd's baked frames are the same acts (CrowdBake).
public enum Posture { Stand, Seat, Floor, KneesUp, Squat, Kneel, Own, Go, Lying, Curled, Back }

public enum HandJob { None, Lap, Knees, Hips, Drink, Eat, Plait, Whittle, Cord, HugKnees, LeanBack, Chin, Cradle, Jar, Ropes, Push, Hang, Dig, Fill, Grate, Cup, Toy, Rub, Mat, Weft, Offer, Pot, PotHigh, PassLeft, PassRight, BowlUp, Steady, Rail, RailHard, Point, Curl, Asleep, Nods, Hug, HangLeft, HangRight, GivesArm, TakesArm, Bears, Neck, Wade, Line, Rungs, Load, Strike, Tow, Climb, Pay, Lantern, Lamp, PotClose, BlowsLow, Guard, Loose, Staff, Pail, Tote, Dons, PalmOut, Folded, SkyUp, Over, HoldsHood, Spreads, OnTheRudder, Paddle, LightHeld, Sup, BowlLow, BowlTells, Ladle, Swims, HangsOn, Hauled, HaulsIn, ByTheArms, Swings, Swung, Pulls, Gives, Trails, LeansAsleep }

public enum PersonThing { None, Cup, Plate, Basket, Stick, Knife, Cord, Jar, Gourd, Net, Needle, Spoon, Mallet, Broom, Bowl, SmallSpoon, Fish, FullBasket, Log, Toy, Scraper, Leaf, Nut, FirePot, CookPot, NetRoll, Comb, BirdBasket, Bundle, SailSpread, Lamp, MatRoll, Frond, Lantern, SailRoll, Chest, Blanket, BlanketOnTheSide, Spear, Bow, Kettle, Quiver, Rake, Crook, Staff, LampStaff, Paddle, Pail, Coil, Plank, Bale, TownBasket, HandLamp, Tool, Tray, HayRake, Board, CanoePaddle }

public sealed class PersonAct
{
    public string name, move;
    public PersonAct moves;
    public Posture posture;
    public HandJob hands;
    public PersonThing thing, other;
    public float seconds, movesSeat = -1f, stride = 1f, stoops, leans;
    public FaceShape look = FaceShape.Smile;
    public float much = 0.2f;
    public bool speaks, atWork, child, once, grounds;

    string does;

    public string Does => does ??= name.IndexOf(',') is >= 0 and var comma ? name.Substring(0, comma) : name;

    public bool Seated => posture is Posture.Seat || movesSeat >= 0f;
}

public static class PersonActs
{
    public const float Rests = 6f;

    static readonly Dictionary<string, PersonAct> all = new();
    static readonly List<PersonAct> inOrder = new(), aboard = new();

    public static IReadOnlyList<PersonAct> All => inOrder;

    public static IReadOnlyList<PersonAct> Aboard => aboard;

    public static PersonAct Of(string name) => all.TryGetValue(name, out var a) ? a : throw new KeyNotFoundException("no act " + name);

    static readonly System.Collections.Concurrent.ConcurrentDictionary<PersonAct, PersonAct> graver = new();

    public static PersonAct Gravely(PersonAct a) => a == null ? null : graver.GetOrAdd(a, w => new PersonAct
    {
        moves = w, name = w.name, move = w.move, posture = w.posture, hands = w.hands, thing = w.thing, other = w.other, seconds = w.seconds, movesSeat = w.movesSeat, speaks = w.speaks, atWork = w.atWork, child = w.child, once = w.once,
        look = w.look is FaceShape.Effort or FaceShape.Squint or FaceShape.SayMm ? w.look : FaceShape.Tired, much = w.look is FaceShape.Effort or FaceShape.Squint or FaceShape.SayMm ? w.much : 0.35f,
    });

    public static bool Has(string name) => all.ContainsKey(name);

    static void Add(PersonAct a)
    {
        all[a.name] = a;
        inOrder.Add(a);
    }

    static void Hand(string name, HandJob hands, PersonThing thing = PersonThing.None, PersonThing other = PersonThing.None, float seconds = Rests, bool work = false, FaceShape look = FaceShape.Smile, float much = 0.2f, params Posture[] on)
    {
        foreach (var p in on) Add(new PersonAct { name = name + ", " + Word(p), posture = p, hands = hands, thing = thing, other = other, seconds = seconds, atWork = work, look = look, much = much });
    }

    static void Move(string name, string move, float seconds, bool speaks, FaceShape look, float much, bool once, params Posture[] on)
    {
        foreach (var p in on) Add(new PersonAct { name = name + ", " + Word(p), posture = p, move = move, seconds = seconds, speaks = speaks, look = look, much = much, once = once, hands = p == Posture.Stand ? HandJob.None : p == Posture.Seat ? HandJob.Knees : HandJob.Lap });
    }

    static void Own(string name, string move, float seconds, PersonThing thing = PersonThing.None, PersonThing other = PersonThing.None, float seat = -1f, bool work = true, FaceShape look = FaceShape.Smile, float much = 0.1f, bool child = false, Posture posture = Posture.Own) =>
        Add(new PersonAct { name = name, posture = posture, move = move, seconds = seconds, thing = thing, other = other, movesSeat = seat, atWork = work, look = look, much = much, child = child });

    public static string Word(Posture p) => p switch { Posture.Stand => "standing", Posture.Seat => "on a seat", Posture.Floor => "on the ground", Posture.KneesUp => "knees up", Posture.Squat => "on the heels", Posture.Kneel => "kneeling", Posture.Lying => "lying", Posture.Curled => "lying", Posture.Back => "on a back", _ => "going" };

    static PersonActs()
    {
        const Posture St = Posture.Stand, Se = Posture.Seat, Fl = Posture.Floor, Up = Posture.KneesUp, Sq = Posture.Squat, Kn = Posture.Kneel;
        Move("talking", "Talk", 6f, true, FaceShape.Smile, 0.25f, false, St, Se, Fl);
        Move("telling them no", "No", 0f, true, FaceShape.Stern, 0.3f, true, St, Se, Fl);
        Move("shrugging", "Shrug", 0f, true, FaceShape.Smile, 0.2f, true, St, Se, Fl);
        Move("pointing up", "PointSky", 0f, true, FaceShape.Surprise, 0.25f, true, St, Se, Fl);
        Move("pointing the way", "ThatWay", 0f, true, FaceShape.Smile, 0.2f, true, St, Se);
        Move("a hand to the ear", "Listen", 0f, false, FaceShape.Listening, 0.7f, true, St, Se, Fl);
        Move("clapping", "Clap", 0f, false, FaceShape.Laugh, 0.8f, true, St, Se, Fl);
        Move("hushing", "Hush", 0f, false, FaceShape.Listening, 0.4f, true, St, Se, Fl);
        Move("nodding", "Yes", 0f, false, FaceShape.Smile, 0.5f, true, St, Se, Fl);
        Move("beckoning", "Beckon", 0f, true, FaceShape.Smile, 0.6f, true, St, Se);
        Move("greeting", "Greet", 0f, true, FaceShape.Smile, 0.8f, true, St, Se, Fl);
        Move("hailing", "Hail", 0f, true, FaceShape.Laugh, 0.6f, true, St);
        Move("calling the news", "Hail", 0f, true, FaceShape.Surprise, 0.7f, true, St);
        Move("cheering", "Cheer", 0f, true, FaceShape.Laugh, 1f, true, St, Fl);
        Move("thanking", "Thanks", 0f, true, FaceShape.Smile, 0.7f, true, St, Se);
        Move("shading the eyes", "ShieldEyes", 0f, false, FaceShape.Squint, 0.5f, true, St, Se);
        Add(new PersonAct { name = "listening, standing", posture = St, move = "Hark", seconds = 6f, look = FaceShape.Listening, much = 0.35f });
        Add(new PersonAct { name = "warming the hands, standing", posture = Posture.Own, move = "WarmHands", seconds = 5f, much = 0.25f });

        Hand("hands in the lap", HandJob.Lap, on: new[] { Se, Fl, Kn });
        Hand("hands on the knees", HandJob.Knees, on: new[] { Se, Fl, Sq });
        Hand("hands on the hips", HandJob.Hips, on: new[] { St });
        Hand("drinking", HandJob.Drink, PersonThing.Cup, on: new[] { St, Se, Fl });
        Hand("eating", HandJob.Eat, PersonThing.None, PersonThing.Plate, 4f, look: FaceShape.SayMm, much: 0.3f, on: new[] { St, Se, Fl });
        Hand("plaiting a basket", HandJob.Plait, PersonThing.None, PersonThing.Basket, 3f, true, on: new[] { Se, Fl });
        Hand("whittling", HandJob.Whittle, PersonThing.Knife, PersonThing.Stick, 2.4f, true, FaceShape.Squint, 0.25f, Se, Fl);
        Hand("twisting cord", HandJob.Cord, PersonThing.None, PersonThing.Cord, 2.8f, true, on: new[] { Se, Fl });
        Hand("arms round the knees", HandJob.HugKnees, on: new[] { Up });
        Hand("leaning back", HandJob.LeanBack, on: new[] { Fl, Up });
        Hand("chin in hand", HandJob.Chin, look: FaceShape.Listening, much: 0.4f, on: new[] { Se, Fl });
        Hand("holding a child", HandJob.Cradle, look: FaceShape.Smile, much: 0.4f, on: new[] { Fl });
        Hand("rubbing the hands", HandJob.Rub, seconds: 4f, on: new[] { Se, Fl, Sq });
        Hand("a cup in the hand", HandJob.Cup, PersonThing.Cup, on: new[] { St, Se });
        Hand("holding it out", HandJob.Offer, on: new[] { St, Se, Fl });
        Hand("on a swing", HandJob.Ropes, look: FaceShape.Laugh, much: 0.7f, on: new[] { Se });
        Hand("pushing a swing", HandJob.Push, seconds: 2.6f, look: FaceShape.Laugh, much: 0.6f, on: new[] { St });
        Hand("a lamp lifted", HandJob.Lamp, PersonThing.Lamp, seconds: 2.4f, look: FaceShape.Squint, much: 0.25f, on: new[] { St });
        Hand("hanging fish", HandJob.Hang, PersonThing.Fish, seconds: 5f, work: true, on: new[] { St });
        Hand("picking fruit", HandJob.Hang, seconds: 4f, work: true, on: new[] { St });
        Hand("hanging mats", HandJob.Mat, PersonThing.Leaf, seconds: 5f, work: true, on: new[] { St });
        Hand("weaving at the loom", HandJob.Weft, PersonThing.Needle, seconds: 3f, work: true, look: FaceShape.Listening, much: 0.15f, on: new[] { St });
        Hand("digging", HandJob.Dig, PersonThing.Stick, seconds: 2.2f, work: true, look: FaceShape.Effort, much: 0.15f, on: new[] { Sq });
        Hand("turning fish", HandJob.Dig, PersonThing.Fish, seconds: 5f, work: true, on: new[] { Sq });
        Hand("filling a gourd", HandJob.Fill, PersonThing.Gourd, seconds: 6f, work: true, on: new[] { Sq });
        Hand("grating a nut", HandJob.Grate, PersonThing.Nut, seconds: 1.8f, work: true, look: FaceShape.Effort, much: 0.12f, on: new[] { Kn, Se });
        Hand("playing with a canoe", HandJob.Toy, PersonThing.Toy, seconds: 4f, work: true, look: FaceShape.Smile, much: 0.5f, on: new[] { Sq, Kn, Fl });

        Own("mending a net", "MendNet", 4.5f, PersonThing.Needle, PersonThing.Net, 0.36f, look: FaceShape.Squint, much: 0.1f);
        Own("weaving", "Weave", 3f, seat: 0.4f);
        Own("elbows on the knees", "SitByFire", 6f, seat: 0.32f, work: false, much: 0.2f);
        Own("dozing", "Doze", 8f, seat: 0.34f, work: false, look: FaceShape.Tired, much: 0.3f);
        Own("feeding a child", "FeedChild", 4f, PersonThing.SmallSpoon, PersonThing.Bowl, 0.32f, look: FaceShape.Smile, much: 0.4f);
        Own("being fed", "Fed", 4f, seat: 0.3f, work: false, much: 0.4f);
        Own("stirring a pot", "StirPot", 4f, PersonThing.Spoon);
        Own("hammering", "Hammer", 3f, PersonThing.Mallet, look: FaceShape.Effort, much: 0.15f);
        Own("sweeping", "Sweep", 3.2f, PersonThing.Broom);
        Own("scraping a hull", "ScrapeHull", 2.8f, PersonThing.Scraper, look: FaceShape.Effort, much: 0.2f);
        Own("skipping a stone", "SkipStone", 0f, work: false, look: FaceShape.Smile, much: 0.4f, child: true);
        Own("hopping", "Hop", 2.24f, work: false, look: FaceShape.Laugh, much: 0.4f, child: true);
        Own("getting the breath back", "Winded", 2.4f, work: false, look: FaceShape.Laugh, much: 0.4f);
        Own("hauling", "Haul", 4f, look: FaceShape.Effort, much: 0.5f);

        Hand("paying out a rope", HandJob.Pay, PersonThing.Cord, seconds: 2.2f, work: true, look: FaceShape.Effort, much: 0.15f, on: new[] { St });
        Hand("packing a basket", HandJob.Weft, seconds: 3f, work: true, look: FaceShape.Listening, much: 0.15f, on: new[] { St });
        Hand("holding a lamp", HandJob.Lantern, PersonThing.Lantern, seconds: 3f, look: FaceShape.Listening, much: 0.4f, on: new[] { St });
        Hand("taking down", HandJob.Hang, PersonThing.MatRoll, seconds: 4f, work: true, look: FaceShape.Effort, much: 0.15f, on: new[] { St });
        Hand("laying fronds on a roof", HandJob.Hang, PersonThing.Frond, seconds: 4f, work: true, look: FaceShape.Effort, much: 0.3f, on: new[] { St });
        Hand("drawing a wall shut", HandJob.Push, seconds: 2.6f, work: true, look: FaceShape.Effort, much: 0.2f, on: new[] { St });
        Hand("covering the fire", HandJob.Dig, PersonThing.Stick, seconds: 2.2f, work: true, look: FaceShape.Squint, much: 0.3f, on: new[] { Sq });
        Hand("striking the gong", HandJob.Strike, PersonThing.Mallet, seconds: 1.6f, work: true, look: FaceShape.Effort, much: 0.5f, on: new[] { St });
        Own("tying down", "HulkKnots", 0f, look: FaceShape.Effort, much: 0.2f);
        Own("bracing", "Brace", 0f, look: FaceShape.Effort, much: 0.6f);
        Own("carrying rolled mats", "CarryInHands", 1.2f, PersonThing.MatRoll, work: false, posture: Posture.Go);
        Add(new PersonAct { name = "towing a boat", posture = Posture.Go, move = "Walk", hands = HandJob.Tow, seconds = 1.12f, look = FaceShape.Effort, much = 0.6f, atWork = true });
        Add(new PersonAct { name = "pushing a boat", posture = Posture.Go, move = "Walk", hands = HandJob.Push, seconds = 1.12f, look = FaceShape.Effort, much = 0.6f, atWork = true });
        Add(new PersonAct { name = "climbing", posture = Posture.Go, move = "Walk", hands = HandJob.Climb, seconds = 1.12f, look = FaceShape.Effort, much = 0.3f, child = true });

        Own("walking", "Walk", 1.12f, work: false, posture: Posture.Go);
        Own("carrying a basket", "CarryInHands", 1.2f, PersonThing.FullBasket, work: false, posture: Posture.Go);
        Own("carrying a log", "CarryOnShoulder", 1.2f, PersonThing.Log, work: false, posture: Posture.Go);
        Own("chasing", "Chase", 0.6f, work: false, look: FaceShape.Laugh, much: 0.8f, child: true, posture: Posture.Go);
        Own("running away", "Flee", 0.6f, work: false, look: FaceShape.Laugh, much: 1f, child: true, posture: Posture.Go);
        Add(new PersonAct { name = "a jar on the head, going", posture = Posture.Go, move = "Walk", hands = HandJob.Jar, thing = PersonThing.Jar, seconds = 1.12f, much = 0.15f });
        Add(new PersonAct { name = "a jar on the head, standing", posture = St, hands = HandJob.Jar, thing = PersonThing.Jar, seconds = Rests, much = 0.25f });
        Add(new PersonAct { name = "asleep on the back, lying", posture = Posture.Lying, seconds = 8f, look = FaceShape.Blink, much = 1f });
        Add(new PersonAct { name = "asleep on the side, lying", posture = Posture.Lying, hands = HandJob.HugKnees, seconds = 8f, look = FaceShape.Blink, much = 1f });
        foreach (var a in ActsAtArms.Rows()) all[a.name] = a;
        foreach (var a in ActsInTown.Rows()) all[a.name] = a;
        foreach (var a in ActsInRain.Rows()) all[a.name] = a;
        foreach (var a in ActsAtSupper.Rows()) all[a.name] = a;
        foreach (var a in PaddlingHands.Rows()) all[a.name] = a;
        foreach (var a in ActsAboard.Rows())
        {
            all[a.name] = a;
            aboard.Add(a);
        }
        Add(new PersonAct { name = "asleep, lying", posture = Posture.Lying, seconds = 8f, look = FaceShape.Blink, much = 1f });
    }
}
