using UnityEngine;

// Hurrying a passage in play (B131): on the host (or alone), each frame counts the players aboard the host's boat and those sitting, finds whether the crew must act, only for a real danger (C70, C72: the gust's band, a storm's first signs coming, land, a reef or surf, drifting ice, the ice wall's face or a whirlpool's pull ahead within the safe distance at the boat's speed (HurryDangers, B496: the ice and the whirlpools looked for every LandEvery of the game's time), another boat under way within Hurry.BoatStops, the hull touching, tipping, water coming aboard, the mast breaking, a sheet parting or a lashing snapping), gives each frame's top (Hurry.TopFor: eight times with no land within Hurry.OpenFrom nor a boat under way within Hurry.BoatSlows, easing to four as either closes; the land looked for every LandEvery of the game's time), steps Hurry and sets the whole game's multiplier from it (its top eased down when this machine's frames cannot keep up, B195); the crew's machines follow the host's clock (NetWorld). What passes is told on every machine seated aboard while the game is hurried, each from its own look at the same world (Hurry.Tell: an ordinary weather's first signs, the light's turning at dawn and dusk, a change of wind looked at each whole WindEvery of the shared world clock, so every machine looks at the same moments, C83): a HURRY told line and its own sound (ToldSounds), and the hurry goes on. HURRY lines in the log say when it is at its top and when and where it stopped, and why. Passing time while resting (L16) is worked out here too when no passage is hurried: every player sitting or lying (ashore, or aboard a boat tied up), those lying on a bed (Sailor.InBed), a storm's first signs at the village looked for every PassingTime.LooksEvery of the world's time, dawn and dusk as the mark; PassingTime gives the world's pace and the host moves the world's time ahead by it (GameClock.MoveAhead), which every crew machine follows (NetWorld's worldAhead). PASSING lines in the log. Started with -sit-together it leaves who sits, where, and what stops them to CrewSeated (#1667) and only sets the pace it is given; what it looks at round a boat is HurryBoat's.
public class Hurrying : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Hurrying Instance { get; private set; }

    public readonly Hurry hurry = new();
    public readonly PassingTime passing = new();
    public PassingTime.Why PassingStopped { get; private set; }
    public double PassingStoppedWhen { get; private set; } = double.NaN;
    public Vector3 StoppedAt { get; private set; }
    public double StoppedWhen { get; private set; } = double.NaN;
    public Hurry.Why Reason { get; private set; }
    public Hurry.Why Now { get; private set; }
    public float Top { get; private set; } = Hurry.Top;
    public float LandNear => looks.LandNear;
    public float BoatNear => looks.BoatNear;
    public Hurry.Why LastTold { get; private set; }
    public double ToldWhen { get; private set; } = double.NaN;
    public int Told { get; private set; }

    public const float LooksEvery = HurryWatch.LooksEvery, LooksStep = HurryWatch.LooksStep, LooksFurthest = HurryWatch.LooksFurthest;
    public const float LandEvery = HurryWatch.LandEvery, WindEvery = HurryWatch.WindEvery, UnderWay = HurryWatch.UnderWay;
    public static readonly string[] ToldSounds = HurryWatch.ToldSounds;

    public string SaidLine { get; private set; }
    public HurryLines.Kind SaidKind { get; private set; }

    bool owns, atTop, passingWas, villageSigns, windRead;
    float mostWas = Hurry.Top, windLevel, windFrom;
    HurryBoat looks;
    CrewSeated crewSeated;
    double nextWind;

    void OnEnable() => Instance = this;

    void Awake()
    {
        looks = new HurryBoat(theSky);
        if (SittingTogether.On) crewSeated = new CrewSeated(hurry, passing, theSky);
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Hurrying.LateUpdate");
        Sounds.Lifted(Hurry.Lift(GameClock.Multiplier));
    }

    void Update()
    {
        using var cost = Cost.Of("Hurrying.Update");
        var net = Peers.Net;
        bool shared = net.Together;
        var me = Sailor.Mine;
        if (me == null) return;
        Tell(me);
        if (shared && !net.Hosting) return;
        int players = shared ? net.Count : 1;
        if (crewSeated != null)
        {
            Together(me, players);
            return;
        }
        var boat = me.boat;
        int aboard = 0, seated = 0;
        if (boat != null)
            foreach (var c in boat.Crew)
            {
                if (c is Sailor s) { aboard++; if (Rest.Seated(s.Pose)) seated++; }
                else if (c is IMate n) { aboard++; if (n.Seated) seated++; }
            }
        bool all = HurryWatch.AllSeated(players, aboard, seated);
        var why = all ? looks.Why(boat) : Hurry.Why.None;
        if (!all) looks.Rests();
        Now = why;
        Top = all ? looks.TopFor(boat) : Hurry.Top;
        bool stopped = hurry.Step(players, aboard, seated, why, GameClock.FrameTookSeconds, Top);
        SetsThePace(boat);
        if (!hurry.Hurrying && !owns) PassTime(shared, players);
        if (stopped) Stops(boat != null ? boat.transform.position : me.transform.position, boat);
    }

    void Together(Sailor me, int players)
    {
        bool stopped = crewSeated.Step(me, players, GameClock.FrameTookSeconds);
        Now = crewSeated.Why;
        Top = crewSeated.Top;
        SetsThePace(crewSeated.Boat);
        if (!hurry.Hurrying && !owns)
        {
            crewSeated.StepAshore(players, AdriftNear(me.transform.position));
            SaysPassing(crewSeated.Resting, players, crewSeated.InBed);
        }
        if (stopped) Stops(crewSeated.Boat != null ? crewSeated.Boat.transform.position : me.transform.position, crewSeated.Boat);
    }

    void SetsThePace(Boat boat)
    {
        if (hurry.Hurrying || owns)
        {
            float times = HurryWatch.Times(hurry.Times);
            if (GameClock.Multiplier != times) GameClock.SetMultiplier(times);
            owns = hurry.Hurrying;
        }
        if (hurry.Most < mostWas && hurry.Most < hurry.Ceiling) Debug.Log(Said(HurryWatch.Eased(hurry.Most, Hurry.FrameCarries), boat));
        mostWas = hurry.Most;
        if (HurryWatch.AtTop(atTop, hurry.Hurrying, hurry.Times, hurry.Most))
        {
            atTop = true;
            Debug.Log(Said(HurryWatch.AtTheTop(hurry.Most), boat));
        }
        if (HurryWatch.OffTop(hurry.Times, hurry.Most)) atTop = false;
    }

    void Stops(Vector3 at, Boat boat)
    {
        Reason = hurry.Stopped;
        StoppedAt = at;
        StoppedWhen = GameClock.World;
        Debug.Log(Said("HURRY stopped: " + hurry.Stopped, boat));
    }

    void PassTime(bool shared, int players)
    {
        int resting = 0, inBed = 0, underway = 0;
        void Count(Rest.Pose pose, Vector3 feet, Boat on)
        {
            if (!Rest.Seated(pose)) return;
            resting++;
            if (on == null && Sailor.InBed(feet, pose)) inBed++;
            if (on != null && on.Afloat.TiedTo == null) underway++;
        }
        var me = Sailor.Mine;
        Count(me.Pose, me.transform.position, me.boat);
        if (shared)
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Count(Rest.PoseOf(c.RestCode), c.Feet, c.Deck != null ? c.Deck.GetComponentInParent<Boat>() : null);
        var sky = theSky;
        var village = Village.Instance;
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        float shift = sky.Here ? sky.HourShift : 0f;
        var pace = Pace.Settings;
        double world = GameClock.World;
        float dt = GameClock.Step;
        if (passing.Passing && village != null && PassingTime.LooksNow(world - dt, world))
            villageSigns = PassingTime.StormSigns(seed, new Vector2(village.Fire.x, village.Fire.z), world, pace, shift);
        if (!passing.Passing && !passing.Held) villageSigns = false;
        var reason = AdriftNear(me.transform.position) ? PassingTime.Why.Adrift : villageSigns ? PassingTime.Why.Sign : GamePost.AnyPlaying ? PassingTime.Why.Playing : PassingTime.Why.None;
        double to = passing.Step(players, resting, inBed, underway, reason, dt, float.NaN, world - dt, PassingTime.NextLight(world - dt, pace, shift));
        double extra = to - world;
        if (extra > 0.0) GameClock.MoveAhead(extra);
        SaysPassing(resting, players, inBed);
    }

    void SaysPassing(int resting, int players, int inBed)
    {
        var sky = theSky;
        if (passing.Passing && !passingWas)
            Debug.Log(HurryWatch.PassingBegins(resting, players, inBed, sky.Here ? sky.Hour : -1f));
        if (!passing.Passing && passingWas)
        {
            PassingStopped = passing.Stopped;
            PassingStoppedWhen = GameClock.World;
            Debug.Log(HurryWatch.PassingStops(passing.Stopped, sky.Here ? sky.Hour : -1f, GameClock.World));
        }
        passingWas = passing.Passing;
    }

    void Tell(Sailor me)
    {
        var boat = me.boat;
        bool hurried = boat != null && GameClock.Multiplier > 1f && Rest.Seated(me.Pose);
        var sky = theSky;
        var sea = theSea;
        if (!hurried) windRead = false;
        if (hurried && sea.Here && (!windRead || GameClock.World >= nextWind))
        {
            windRead = true;
            nextWind = Hurry.NextLook(GameClock.World, WindEvery);
            windLevel = sea.Weather.windStrength;
            windFrom = HurryWatch.WindFrom(sea.Weather.windToward);
        }
        bool sign = hurried && looks.Signs(boat) == Hurry.Why.Sign;
        float levelWas = hurry.LevelTold, fromWas = hurry.FromTold;
        var told = hurry.Tell(hurried, sign, windLevel, windFrom, sky.Here ? sky.Hour : 0f);
        if (told == Hurry.Why.None) return;
        SaidKind = HurryLines.KindOf(told, sky.Here ? sky.Hour : 0f, levelWas, fromWas, windLevel, windFrom);
        SaidLine = HurryLines.Say(Islands.Instance != null ? Islands.Instance.seed : 1, SaidKind, GameClock.World);
        Debug.Log(Said("HURRY said by a crew mate: \"" + SaidLine + "\" (" + SaidKind + ")", boat));
        LastTold = told;
        ToldWhen = GameClock.World;
        Told++;
        Sounds.Once(HurryWatch.ToldSound(told), boat.transform.position + Vector3.up * 1.5f, 0.5f, 1f, 2f, 40f);
        Debug.Log(Said(HurryWatch.ToldLine(told, windLevel, windFrom, GameClock.Multiplier), boat));
    }

    static bool AdriftNear(Vector3 ear)
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed && b.Gear.StoneSays.Adrift && (b.transform.position - ear).sqrMagnitude < AnchorSign.HeardWithin * AnchorSign.HeardWithin) return true;
        return false;
    }

    static string Said(string what, Boat boat)
    {
        var p = boat != null ? boat.transform.position : Vector3.zero;
        var sky = SkyInScene.Handed;
        return HurryWatch.Said(what, p, GameClock.World, sky.Here ? sky.Hour : -1f);
    }
}
