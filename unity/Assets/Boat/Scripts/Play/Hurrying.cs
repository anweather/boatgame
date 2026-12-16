using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Hurrying a passage in play (B131): on the host (or alone), each frame counts the players aboard the host's boat and those sitting, finds whether the crew must act, only for a real danger (C70, C72: the gust's band, a storm's first signs coming, land, a reef or surf, drifting ice, the ice wall's face or a whirlpool's pull ahead within the safe distance at the boat's speed (HurryDangers, B496: the ice and the whirlpools looked for every LandEvery of the game's time), another boat under way within Hurry.BoatStops, the hull touching, tipping, water coming aboard, the mast breaking, a sheet parting or a lashing snapping), gives each frame's top (Hurry.TopFor: eight times with no land within Hurry.OpenFrom nor a boat under way within Hurry.BoatSlows, easing to four as either closes; the land looked for every LandEvery of the game's time), steps Hurry and sets the whole game's multiplier from it (its top eased down when this machine's frames cannot keep up, B195); the crew's machines follow the host's clock (NetWorld). What passes is told on every machine seated aboard while the game is hurried, each from its own look at the same world (Hurry.Tell: an ordinary weather's first signs, the light's turning at dawn and dusk, a change of wind looked at each whole WindEvery of the shared world clock, so every machine looks at the same moments, C83): a HURRY told line and its own sound (ToldSounds), and the hurry goes on. HURRY lines in the log say when it is at its top and when and where it stopped, and why. Passing time while resting (L16) is worked out here too when no passage is hurried: every player sitting or lying (ashore, or aboard a boat tied up), those lying on a bed (Sailor.InBed), a storm's first signs at the village looked for every PassingTime.LooksEvery of the world's time, dawn and dusk as the mark; PassingTime gives the world's pace and the host moves the world's time ahead by it (GameClock.MoveAhead), which every crew machine follows (NetWorld's worldAhead). PASSING lines in the log.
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
    public float LandNear { get; private set; } = float.PositiveInfinity;
    public float BoatNear { get; private set; } = float.PositiveInfinity;
    public Hurry.Why LastTold { get; private set; }
    public double ToldWhen { get; private set; } = double.NaN;
    public int Told { get; private set; }

    public const float LooksEvery = 10f, LooksStep = 60f, LooksFurthest = 1800f;
    public const float LandEvery = 1f, WindEvery = 60f, UnderWay = 0.3f;
    public static readonly string[] ToldSounds = { "Hurry: sign", "Hurry: light", "Hurry: wind" };

    public string SaidLine { get; private set; }
    public HurryLines.Kind SaidKind { get; private set; }
    float saidLeft;
    GUIStyle saidStyle;

    bool owns, atTop, passingWas, villageSigns, windRead;
    Hurry.Why signsNear;
    float bilgeLeast = float.PositiveInfinity, nextLook, nextLand, nextDangers, mostWas = Hurry.Top, windLevel, windFrom;
    int brokenWas = -1, beamsWas = -1;
    Boat brokenOn;
    double nextWind;
    static readonly List<IslandPlan> near = new();
    readonly HurryDangers dangers = new();

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Hurrying.LateUpdate");
        Sounds.Lifted(Hurry.Lift(GameClock.Multiplier));
    }

    void OnGUI()
    {
        using var cost = Cost.Of("Hurrying.OnGUI");
        if (saidLeft <= 0f || string.IsNullOrEmpty(SaidLine) || Event.current.type != EventType.Repaint) return;
        saidStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(18, Screen.height / 40), richText = false };
        var shade = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(saidLeft));
        var r = new Rect(0f, Screen.height * 0.82f, Screen.width, Screen.height * 0.06f);
        saidStyle.normal.textColor = new Color(0f, 0f, 0f, 0.7f);
        GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), SaidLine, saidStyle);
        saidStyle.normal.textColor = new Color(1f, 0.95f, 0.85f);
        GUI.Label(r, SaidLine, saidStyle);
        GUI.color = shade;
    }

    void Update()
    {
        using var cost = Cost.Of("Hurrying.Update");
        if (saidLeft > 0f) saidLeft -= GameClock.FrameTookSeconds;
        var net = Peers.Net;
        bool shared = net.Together;
        var me = Sailor.Mine;
        if (me == null) return;
        Tell(me);
        if (shared && !net.Hosting) return;
        int players = shared ? net.Count : 1;
        var boat = me.boat;
        int aboard = 0, seated = 0;
        if (boat != null)
            foreach (var c in boat.Crew)
            {
                if (c is Sailor s) { aboard++; if (Rest.Seated(s.Pose)) seated++; }
                else if (c is IMate n) { aboard++; if (n.Seated) seated++; }
            }
        bool all = players > 0 && aboard >= players && seated >= players;
        var why = all ? Why(boat) : Hurry.Why.None;
        if (!all) bilgeLeast = float.PositiveInfinity;
        Now = why;
        Top = all ? TopFor(boat) : Hurry.Top;
        bool stopped = hurry.Step(players, aboard, seated, why, GameClock.FrameTookSeconds, Top);
        if (hurry.Hurrying || owns)
        {
            float times = Mathf.Round(hurry.Times * 20f) / 20f;
            if (GameClock.Multiplier != times) GameClock.SetMultiplier(times);
            owns = hurry.Hurrying;
        }
        if (hurry.Most < mostWas && hurry.Most < hurry.Ceiling) Debug.Log(Said("HURRY eased to " + hurry.Most.ToString("0.0", CultureInfo.InvariantCulture) + " times: each frame carried over " + Hurry.FrameCarries.ToString("0.00", CultureInfo.InvariantCulture) + " s of the world", boat));
        mostWas = hurry.Most;
        if (!atTop && hurry.Hurrying && hurry.Times >= hurry.Most - 0.01f)
        {
            atTop = true;
            Debug.Log(Said("HURRY at the top, the whole game " + hurry.Most.ToString("0.#", CultureInfo.InvariantCulture) + " times as fast", boat));
        }
        if (hurry.Times < hurry.Most - 0.5f) atTop = false;
        if (!hurry.Hurrying && !owns) PassTime(shared, players);
        if (stopped)
        {
            Reason = hurry.Stopped;
            StoppedAt = boat != null ? boat.transform.position : me.transform.position;
            StoppedWhen = GameClock.World;
            Debug.Log(Said("HURRY stopped: " + hurry.Stopped, boat));
        }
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
        var reason = villageSigns ? PassingTime.Why.Sign : GamePost.AnyPlaying ? PassingTime.Why.Playing : PassingTime.Why.None;
        double to = passing.Step(players, resting, inBed, underway, reason, dt, float.NaN, world - dt, PassingTime.NextLight(world - dt, pace, shift));
        double extra = to - world;
        if (extra > 0.0) GameClock.MoveAhead(extra);
        if (passing.Passing && !passingWas)
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PASSING the world's time runs on, {0} of {1} resting, {2} in bed, at {3:0.00} h", resting, players, inBed, sky.Here ? sky.Hour : -1f));
        if (!passing.Passing && passingWas)
        {
            PassingStopped = passing.Stopped;
            PassingStoppedWhen = GameClock.World;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PASSING stopped: {0} at {1:0.00} h, the world's clock {2:0.0} s", passing.Stopped, sky.Here ? sky.Hour : -1f, GameClock.World));
        }
        passingWas = passing.Passing;
    }

    Hurry.Why Why(Boat boat)
    {
        var sky = theSky;
        if (sky.Here && sky.GustComing > 0f) return Hurry.Why.Warning;
        if (Signs(boat) == Hurry.Why.Storm) return Hurry.Why.Storm;
        if (boat.Afloat.Aground || GameClock.Time - boat.Afloat.StruckAt < 2f) return Hurry.Why.Touched;
        if (Hurry.Tipped(Vector3.Angle(boat.transform.up, Vector3.up), boat.design.awash)) return Hurry.Why.Tipped;
        var bilge = boat.Bilge;
        if (bilge != null)
        {
            bilgeLeast = Mathf.Min(bilgeLeast, bilge.Water);
            if (bilge.Water - bilgeLeast > Hurry.WaterTroubles(bilge.Hold)) return Hurry.Why.Water;
        }
        if (Broke(boat)) return Hurry.Why.Breaking;
        var ahead = DangerAhead(boat);
        if (ahead != Hurry.Why.None) return ahead;
        if (Hurry.BoatClose(NearestBoat(boat))) return Hurry.Why.Boat;
        return Hurry.Why.None;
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
            var toward = sea.Weather.windToward;
            windFrom = Mathf.Repeat(Mathf.Atan2(-toward.x, -toward.y) * Mathf.Rad2Deg, 360f);
        }
        bool sign = hurried && Signs(boat) == Hurry.Why.Sign;
        float levelWas = hurry.LevelTold, fromWas = hurry.FromTold;
        var told = hurry.Tell(hurried, sign, windLevel, windFrom, sky.Here ? sky.Hour : 0f);
        if (told == Hurry.Why.None) return;
        SaidKind = HurryLines.KindOf(told, sky.Here ? sky.Hour : 0f, levelWas, fromWas, windLevel, windFrom);
        SaidLine = HurryLines.Say(Islands.Instance != null ? Islands.Instance.seed : 1, SaidKind, GameClock.World);
        saidLeft = HurryLines.SaidFor;
        Debug.Log(Said("HURRY said by a crew mate: \"" + SaidLine + "\" (" + SaidKind + ")", boat));
        LastTold = told;
        ToldWhen = GameClock.World;
        Told++;
        Sounds.Once(told == Hurry.Why.Sign ? ToldSounds[0] : told == Hurry.Why.Light ? ToldSounds[1] : ToldSounds[2], boat.transform.position + Vector3.up * 1.5f, 0.5f, 1f, 2f, 40f);
        Debug.Log(Said("HURRY told: " + told + (told == Hurry.Why.Wind ? string.Format(CultureInfo.InvariantCulture, " (level {0:0.0} from {1:0} degrees)", windLevel, windFrom) : "") + ", the whole game " + GameClock.Multiplier.ToString("0.#", CultureInfo.InvariantCulture) + " times as fast", boat));
    }

    float TopFor(Boat boat)
    {
        float speed = Speed(boat);
        if (!GameClock.Reached(nextLand)) return Hurry.TopFor(LandNear, BoatNear, speed);
        nextLand = GameClock.Next(LandEvery);
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        float far = Hurry.OpenFrom(speed);
        IslandPlan.Near(seed, at, far + 600f, near);
        LandNear = near.Count == 0 ? float.PositiveInfinity : Hurry.LandNear(Highest, at, far);
        BoatNear = NearestBoat(boat);
        return Hurry.TopFor(LandNear, BoatNear, speed);
    }

    static float Speed(Boat boat)
    {
        var v = boat.Body.linearVelocity;
        return new Vector2(v.x, v.z).magnitude;
    }

    static float NearestBoat(Boat boat)
    {
        float nearest = float.PositiveInfinity;
        var root = boat.Root;
        var at = boat.transform.position;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Root == root || b.Stowed || b.Afloat.TiedTo != null || b.Body == null || !b.isActiveAndEnabled) continue;
            var v = b.Body.linearVelocity;
            if (new Vector2(v.x, v.z).magnitude < UnderWay) continue;
            var d = b.transform.position - at;
            nearest = Mathf.Min(nearest, new Vector2(d.x, d.z).magnitude);
        }
        return nearest;
    }

    bool Broke(Boat boat)
    {
        var root = boat.Root;
        int broken = 0, beams = 0;
        foreach (var b in root.Craft)
        {
            if (b.Rig.MastBroken) broken++;
            for (int m = 0; m < b.MastCount; m++) if (b.SailOf(m).SheetParted) broken++;
            beams += b.Lashing.Beams.Count;
        }
        bool broke = brokenOn == root && (broken > brokenWas || beams < beamsWas);
        brokenOn = root;
        brokenWas = broken;
        beamsWas = beams;
        return broke;
    }

    Hurry.Why Signs(Boat boat)
    {
        if (!GameClock.Reached(nextLook)) return signsNear;
        nextLook = GameClock.Next(LooksEvery);
        var sky = theSky;
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        var pace = Pace.Settings;
        signsNear = Hurry.Why.None;
        foreach (var kind in WeatherKinds.All)
        {
            float lead = Mathf.Min(kind.Lead(pace), LooksFurthest);
            if (lead <= 0f) continue;
            if (double.IsNaN(WeatherKinds.Next(kind, seed, at, GameClock.World, 0f, pace, lead, LooksStep, sky.Here ? sky.HourShift : 0f))) continue;
            if (kind == Storms.Weather) return signsNear = Hurry.Why.Storm;
            signsNear = Hurry.Why.Sign;
        }
        return signsNear;
    }

    Hurry.Why DangerAhead(Boat boat)
    {
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var v = boat.Body.linearVelocity;
        var heading = new Vector2(v.x, v.z);
        float speed = heading.magnitude;
        if (speed < 0.3f) heading = new Vector2(boat.transform.forward.x, boat.transform.forward.z);
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        IslandPlan.Near(seed, at, Hurry.Ahead(speed) + 600f, near);
        if (GameClock.Reached(nextDangers) || dangers.TurnedFrom(heading))
        {
            nextDangers = GameClock.Next(LandEvery);
            dangers.Look(seed, at, heading, Hurry.Ahead(speed), GameClock.World);
        }
        return dangers.Ahead(near.Count == 0 ? null : Highest, at, heading, speed);
    }

    static float Highest(Vector2 at)
    {
        float most = -1000f;
        foreach (var plan in near) most = Mathf.Max(most, plan.Height(at));
        return most;
    }

    static string Said(string what, Boat boat)
    {
        var p = boat != null ? boat.transform.position : Vector3.zero;
        var sky = SkyInScene.Handed;
        return string.Format(CultureInfo.InvariantCulture, "{0} at ({1:0}, {2:0}), the world's clock {3:0.0} s, {4:00.00} h", what, p.x, p.z, GameClock.World, sky.Here ? sky.Hour : -1f);
    }
}
