using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// Any place of the list in the played world (-town <place>; without it nothing here runs): the place read from its file beside the game (TownKept, Towns/<place>.town, written by the core's town-keep) on the workers before the scene loads, its isle handed to the islands' plan (TownSpots; the home village, on the home island, has its own switch, -home-village-made), the town laid on it once it is raised (TownLaid), lit by the world's hour, walked as a town (TownWalk) and whoever falls through its ground set back on it, and a row on the Debug page that puts one on its quay; -town-start begins the game there with the raft made fast. The town in the caps' own way (-cap-town, CapTownInWorld) comes first where both are asked for.
public sealed class TownInWorld : MonoBehaviour
{
    public const string Flag = StartPlace.Town, StartFlag = StartPlace.TownFlag, StormFlag = "-town-storm", KeptIn = "Towns", Kind = ".town";
    public const int Rows = 151;
    public const float LaysMs = 3.5f, HurriesMs = 28f, LitEvery = 0.12f, RopeLong = 2.6f, WaitsFor = 180f, StandsFor = 0.6f, Smooth = 0.06f, SettlesFor = 12f;

    public static TownInWorld Instance { get; private set; }

    public static string Asked
    {
        get
        {
            var given = CommandLine.Given;
            int i = System.Array.IndexOf(given, Flag);
            return i >= 0 && i + 1 < given.Length && !CommandLine.Has(StartPlace.Caps) ? given[i + 1] : null;
        }
    }

    public static bool StartsHere => Asked != null && CommandLine.Has(StartFlag);

    sealed class Opened
    {
        public TownKept town;
        public TownFolkMade[] folk;
        public Vector3 corner;
        public TownIsle isle;
        public MadePlace place;
        public TownLift.Shapes lift;
        public TownTold told;
        public Folk talk;
        public WayUpInPlay.Opened wayUp;
    }

    static Task<Opened> opening;
    static string called;
    static bool overTheCloud;
    static Vector2 middle;
    static Task<MountainCloud> mountain;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    TownStart start;
    TownLand land;
    TownIsle isle;
    TownLaid laid;
    IEnumerator<int> laying;
    OverTheEdge edge;
    TownLift lift;
    TownHeard heard;
    TownTalkInPlay talk;
    WayUpInPlay wayUp;
    Bollard post;
    float nextLit, laidFrom, dark;
    static GUIStyle named;

    public static IReadOnlyList<TownPerson> Folk(float hour) => opening.Result.town.folk[(int)TownHours.FolkAt(hour)];

    public bool Laid => laid != null && laid.Done;
    public bool Arriving { get; private set; }
    public Vector3 Corner => transform.position;
    public TownStart Begins => start;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        opening = null;
        if (Asked is not { } key) return;
        if (TownSpots.Of(key) is not { } spot)
        {
            Debug.LogError($"TOWN no isle for {key} in TownSpots (the home village has its own switch, -home-village-made)");
            return;
        }
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", KeptIn, key + Kind));
        if (!File.Exists(file))
        {
            Debug.LogError($"TOWN no file {file}: write it with the core's town-keep {key}");
            return;
        }
        called = key.Replace('-', ' ');
        var up = WayUpInPlay.Open(k => Path.Combine(Path.GetDirectoryName(file), k + Kind));
        opening = LowWork.Run(() => Open(file, spot, up));
        overTheCloud = spot.OverTheCloud;
        middle = spot.centre;
        mountain = PlaceRocks.Mountain(spot) is { } m ? LowWork.Run(() => MountainCloud.Of(spot.centre + m.off, m.reach, m.high)) : null;
        if (mountain != null || StartsHere) Sky.Waking = SkyWakes;
        if (StartsHere)
        {
            StartPlace.Eye = spot.centre;
            StartPlace.FairHeld = true;
        }
        IslandWorld.Current.StandTown(spot, opening.Result.isle);
        RockHanded.HandIn(PlaceRocks.Handed(spot, opening.Result.isle));
        if (StartsHere) TownLaid.CookAhead(opening.Result.town);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && LandCrew.Mine != null && (Castaway.Instance == null || !Castaway.Instance.Begun || Castaway.Instance.CanSkip)) add("Go to the " + called, () => Instance.StartCoroutine(Instance.ToTheQuay()));
        });
    }

    static Opened Open(string file, TownSpot spot, WayUpInPlay.Opened up)
    {
        var town = TownKept.Read(file, () => GameClock.WorkerSeconds, TownHandsInWorld.On);
        var place = PlaceList.All.First(p => p.key == town.key);
        var told = TownTalkInPlay.On ? TownTalkInPlay.Told(town.key) : null;
        var corner = spot.CornerAt(town.land.sea);
        return new Opened
        {
            town = town, folk = TownTold.Hours(told, town.folk).Select(f => new TownFolkMade(place, RopeInPlay.On ? PeakTold.ClearOfTheRope(f) : f, told != null, HandsOpened.In(FarTown.Peak, told))).ToArray(), corner = corner, isle = new TownIsle(town.land), place = place, lift = TownLift.Shapes.Of(place),
            told = told, talk = TownTalking.PeopleOf(told, corner, town.folk), wayUp = up,
        };
    }

    public static readonly WeatherCells.Local FairEvening = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.55f };
    public static readonly WeatherCells.Local CloudUnderOne = new() { humidity = 0.6f, overcast = 0.95f, cirrus = 0.55f };
    public static readonly SeaWeather QuietSea = new() { windStrength = 1.4f, gusts = 0.12f, windToward = new Vector2(0.86f, -0.51f), swellHeight = 0.22f, swellLength = 70f, swellToward = new Vector2(0.6f, 0.8f) };

    static void SkyWakes(Sky sky)
    {
        if (mountain != null) sky.Raise(mountain.Result);
        if (StartsHere) HoldTheEvening(sky);
    }

    static (float km, float bearing, float size)? StormAsked()
    {
        var given = CommandLine.Given;
        int i = System.Array.IndexOf(given, StormFlag);
        var said = i >= 0 && i + 1 < given.Length ? given[i + 1].Split('@', ':') : new string[0];
        float Of(int k) => float.Parse(said[k], CultureInfo.InvariantCulture);
        return said.Length == 3 ? (Of(0), Of(1), Of(2)) : null;
    }

    static TalkSign? SignHeld() => !StartsHere ? null : StormAsked() != null ? TalkSign.Storm : TalkSign.Fair;

    static void HoldTheEvening(Sky sky)
    {
        int seed = sky.seed;
        var weather = overTheCloud ? CloudUnderOne : FairEvening;
        if (StormAsked() is { } storm)
        {
            float b = storm.bearing * Mathf.Deg2Rad;
            var from = middle + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (storm.km * 1000f);
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, at, weather, into);
                Storms.Hold(seed, from, storm.size, into);
            };
            sky.driveSea = false;
            return;
        }
        sky.force = weather;
        sky.held = (at, into) => WeatherCells.Hold(seed, at, weather, into);
        sky.driveSea = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (opening == null) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || Islands.Instance == null) return;
        var go = new GameObject("The town: " + called);
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<TownInWorld>();
    }

    void Awake()
    {
        Instance = this;
        var o = opening.Result;
        transform.position = o.corner;
        (start, land, isle) = (WayUpInPlay.Begins(RopeInPlay.Begins(o.town.start), o.wayUp), o.town.land, o.isle);
        Arriving = StartsHere;
        dark = Arriving ? 1f : 0f;
        edge = new OverTheEdge(o.place.lostUnder);
        if (o.wayUp != null) wayUp = WayUpInPlay.Begin(transform, o.place, o.wayUp);
        else if (o.lift != null)
        {
            lift = new GameObject("The lift").AddComponent<TownLift>();
            lift.transform.SetParent(transform, false);
            lift.Begin(o.lift);
        }
        TownWalk.Here = InTown;
        TownWalk.Ground = at => land.Height(at.x - Corner.x, at.z - Corner.z) + Corner.y;
        heard = TownInEarshot.Of(o.place.key, Corner, o.town.lamps.rooms, lift);
        if (wayUp != null) wayUp.Walked();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        TownWalk.Here = null;
        TownWalk.Ground = null;
        if (Sounds.LandBetween == LandBetween) Sounds.LandBetween = null;
        TownInEarshot.Gone(heard);
    }

    static float LandBetween(Vector3 ear, Vector3 from) => InTown(ear) ? Instance.land.LandBetween(ear - Instance.Corner, from - Instance.Corner, Sounds.ShelterStep) : 0f;

    const float Grey = 0.62f, Under = 1.2f, OnIt = 0.3f, Dry = 0.6f, LooksEvery = 0.25f;
    Vector3 lastStood;
    float nextFooting;

    void Footing()
    {
        nextFooting = GameClock.Next(LooksEvery);
        var s = LandCrew.Mine;
        if (s == null || !InTown(s.transform.position)) return;
        Sounds.LandBetween ??= LandBetween;
        if (s.Aboard) return;
        var at = s.transform.position - Corner;
        float ground = land.Height(at.x, at.z);
        if (at.y > ground - OnIt) lastStood = at;
        if (ground < land.sea + Dry || at.y > ground - Under) return;
        var back = (lastStood - at).sqrMagnitude < 900f && lastStood != Vector3.zero ? lastStood : new Vector3(at.x, ground, at.z);
        s.Strand(Corner + back + Vector3.up * 0.1f, s.Yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN put back on the ground from under it at {0:0.0} {1:0.0} {2:0.0}", at.x, at.y, at.z));
    }

    void Edge()
    {
        var s = LandCrew.Mine;
        if (s == null || Arriving || lift != null && lift.Rides || wayUp != null && !edge.Falls && wayUp.Bears(s.transform.position) || !edge.Falls && (s.Aboard || !Laid || !InTown(s.transform.position))) return;
        if (!edge.Step(s.transform.position.y - Corner.y, GameClock.FrameTookSeconds)) return;
        s.Strand(Corner + start.stand, start.yaw);
        if (talk != null) talk.Fell();
        Debug.Log("TOWN set back where one begins from over the edge");
    }

    static bool InTown(Vector3 at)
    {
        if (Instance == null || Instance.laid == null) return false;
        var from = at - Instance.Corner;
        return Instance.land.Within(from.x, from.z) > 0f;
    }

    void Veil()
    {
        const float lifts = 1.5f, quiet = 0.3f;
        dark = Arriving ? 1f : Mathf.MoveTowards(dark, 0f, GameClock.FrameTookSeconds / lifts);
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, quiet, dark);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("TownInWorld.OnGUI");
        float shut = Mathf.Max(dark, edge.Dark);
        if (shut <= 0f || Event.current.type != EventType.Repaint) return;
        GUI.color = edge.Falls ? new Color(Grey, Grey, Grey * 1.04f, shut) : new Color(0f, 0f, 0f, dark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        if (edge.Falls)
        {
            GUI.color = Color.white;
            return;
        }
        named ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        named.fontSize = Mathf.Max(24, Screen.height / 14);
        named.normal.textColor = new Color(0.86f, 0.83f, 0.74f);
        GUI.color = new Color(1f, 1f, 1f, dark);
        GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.2f), called, named);
        GUI.color = Color.white;
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        Arriving = true;
        float hour = Pace.Settings.startHour;
        while (LandCrew.Mine == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        if (lift != null && !RopeInPlay.BeginsThere) lift.Take(LandCrew.Mine);
        Moor();
        if (theSky.Here) theSky.ShiftHour(Mathf.Repeat(hour - theSky.Hour + 12f, 24f) - 12f);
    }

    public IEnumerator ToTheQuay()
    {
        var cast = Castaway.Instance;
        if (cast != null && cast.Begun && !cast.ReadyToJump()) yield break;
        yield return Standing();
        Moor();
    }

    void Moor()
    {
        foreach (var b in LandFaces.BoatsHere)
        {
            if (!b.IsTheRaft || b.remote || b.Stowed || !(b is Boat raft) || Castaway.Instance == null) continue;
            if (post == null)
            {
                var go = new GameObject("The quay's post");
                go.SetActive(false);
                go.transform.SetParent(transform, false);
                go.transform.localPosition = start.post;
                post = go.AddComponent<Bollard>();
                post.numbered = Bollard.FirstNumbered;
                post.above = CitiesInWorld.PostHead;
                go.SetActive(true);
            }
            Castaway.Instance.Place(b, Corner + start.berth, Quaternion.Euler(0f, start.berthYaw, 0f));
            b.LayOnSeaAgain();
            raft.Afloat.MakeFast(post, RopeLong);
            return;
        }
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var stand = Corner + start.stand;
        var s = LandCrew.Mine;
        float from = GameClock.RealFrameTime, stood = 0f, settling = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(stand, start.yaw);
            bool there = Laid && Islands.Instance.Ready && Physics.Raycast(stand + Vector3.up, Vector3.down, 1.5f);
            if (there) settling += GameClock.FrameTookSeconds;
            stood = there && (GameClock.FrameTookSeconds < Smooth || settling > SettlesFor) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN on the quay {0:0.0} s after it was asked, {1:0.0} s from the game's start", GameClock.RealFrameTime - from, GameClock.RealSeconds));
        Arriving = false;
    }

    bool Raised()
    {
        if (Islands.Instance == null) return false;
        foreach (var b in Islands.Instance.Raised)
            if (b.plan.made == isle) return b.root != null && b.raising == null && b.solid;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("TownInWorld.Update");
        if (dark > 0f || Arriving) Veil();
        Edge();
        var eye = Camera.main;
        if (eye == null) return;
        var at = eye.transform.position;
        if (laid == null)
        {
            if (!Raised()) return;
            var o = opening.Result;
            Debug.Log("TOWN read: " + o.town.took);
            laidFrom = GameClock.RealFrameTime;
            laid = new GameObject("Laid").AddComponent<TownLaid>();
            laid.transform.SetParent(transform, false);
            laying = laid.Laying(o.town, o.folk, at, o.told?.ids).GetEnumerator();
            if (wayUp != null) wayUp.Stands(laid);
        }
        if (laying != null) Lay();
        laid.Cooked();
        laid.Round(at);
        if (talk != null && lift != null && lift.Rides) talk.Rode();
        if (GameClock.Reached(nextLit)) Light(at);
        if (Laid && GameClock.Reached(nextFooting)) Footing();
        KitLevels.FollowTheView();
    }

    void Lay()
    {
        double until = GameClock.WorkerSeconds + (Arriving ? HurriesMs : LaysMs) * 0.001;
        while (GameClock.WorkerSeconds < until)
        {
            if (laying.MoveNext())
            {
                if (laying.Current == 6) return;
                continue;
            }
            laying = null;
            if (RopeInPlay.On) RopeInPlay.Begin(transform);
            if (opening.Result is { told: { } told } o) talk = TownTalkInPlay.Begin(transform, told, o.talk, () => laid.Folk, SignHeld);
            if (TownHandsInWorld.On) gameObject.AddComponent<TownHandsInWorld>().Begin(opening.Result.town, laid);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN laid in {0:0.0} s, {1} solids", GameClock.RealFrameTime - laidFrom, laid.Solids));
            return;
        }
    }

    void Light(Vector3 at)
    {
        nextLit = GameClock.Next(LitEvery);
        float hour = theSky.Here ? theSky.Hour : 12f;
        var burns = TownHours.At(hour);
        laid.At(opening.Result.told?.day is { } day ? day.PartAt(hour) : (int)TownHours.FolkAt(hour));
        CanopyLight.Burn(burns.lamps, burns.small, TownDaylight.Now() * burns.windows, burns.bounce);
        if (wayUp == null || !wayUp.Elsewhere) laid.Lit(at, burns.fire, burns.lamp);
    }
}
