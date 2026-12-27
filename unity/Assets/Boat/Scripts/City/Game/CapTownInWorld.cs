using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The town in the caps in the played world (-cap-town; without it nothing here runs): its isle handed to the islands' plan and its shapes read from the file beside the game (CapTownKept; made there and then, slowly, where there is none) or made on the workers before the scene loads (CapTownMade), the town laid on the isle once it is raised (CapTownLaid), lit by the world's hour (CapTownHours), walked as a town (TownWalk), and a row on the Debug page that puts one on its quay; -cap-town-start begins the game there, on a fair evening held.
public sealed class CapTownInWorld : MonoBehaviour
{
    public const string Flag = "-cap-town", StartFlag = StartPlace.CapTownFlag;
    public const string KeptIn = "CapTown/town.bin", Called = "The town in the caps";
    public const int Rows = 150;
    public const float LaysMs = 5f, HurriesMs = 28f, NearWithin = 420f, LitEvery = 0.12f, QuayYaw = 0f, RaftYaw = 301f, RopeLong = 2.6f, WaitsFor = 180f, StandsFor = 0.6f, Smooth = 0.06f, SettlesFor = 12f;
    public static readonly Vector3 QuayStand = new(300f, CapLanding.DeckHigh, 106f), RaftBerth = new(310.9f, 0.1f, 94.9f), QuayPost = new(306.7f, CapLanding.DeckHigh, 97.35f);

    public static CapTownInWorld Instance { get; private set; }
    public static bool On => CommandLine.Has(Flag);
    public static bool StartsHere => On && CommandLine.Has(StartFlag);

    static Task<CapTownMade> making;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    CapTownLaid laid;
    IEnumerator<int> laying;
    float nextLit, laidFrom;

    public bool Laid => laid != null && laid.Done;
    public bool Arriving { get; private set; }
    public static Vector3 Corner => CapTownIsle.Corner;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        if (!On) return;
        IslandWorld.Current.CapsIsleGround = new CapTownIsle();
        if (StartsHere)
        {
            StartPlace.Eye = Flat(Corner + QuayStand);
            StartPlace.FairHeld = true;
            Sky.Waking = HoldTheEvening;
        }
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", KeptIn));
        making = File.Exists(file) ? Read(file) : LowWork.Run(() => new CapTownMade(() => GameClock.WorkerSeconds));
        if (StartsHere && File.Exists(file)) CapTownLaid.CookAhead(making.Result);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && LandCrew.Mine != null && (Castaway.Instance == null || !Castaway.Instance.Begun || Castaway.Instance.CanSkip)) add("Go to the town in the caps", () => Instance.StartCoroutine(Instance.ToTheQuay()));
        });
    }

    public static readonly WeatherCells.Local FairEvening = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.55f };
    public static readonly SeaWeather QuietSea = new() { windStrength = 1.4f, gusts = 0.12f, windToward = new Vector2(0.86f, -0.51f), swellHeight = 0.22f, swellLength = 70f, swellToward = new Vector2(0.6f, 0.8f) };

    static void HoldTheEvening(Sky sky)
    {
        int seed = sky.seed;
        sky.force = FairEvening;
        sky.held = (at, into) => WeatherCells.Hold(seed, at, FairEvening, into);
        sky.driveSea = false;
    }

    static Task<CapTownMade> Read(string file)
    {
        var opened = LowWork.Run(() => new CapTownKept.CapTownOpened(file));
        var ground = LowWork.Run(() => opened.Result.Ground());
        CapTownGround.ComesFrom(() => ground.Result);
        return LowWork.Run(() => new CapTownMade(opened.Result, () => GameClock.WorkerSeconds));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!On) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || Islands.Instance == null) return;
        var go = new GameObject("The town in the caps");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<CapTownInWorld>();
    }

    void Awake()
    {
        Instance = this;
        Arriving = StartsHere;
        dark = Arriving ? 1f : 0f;
        transform.position = Corner;
        TownWalk.Here = InTown;
        TownWalk.Ground = at => CapTownGround.The.HeightAt(at.x - Corner.x, at.z - Corner.z);
    }

    static float LandBetween(Vector3 ear, Vector3 from) => InTown(ear) ? CapTownGround.The.LandBetween(ear - Corner, from - Corner, Sounds.ShelterStep) : 0f;

    const float Lifts = 1.5f, Quiet = 0.3f;
    static GUIStyle named;
    float dark;

    void Veil()
    {
        dark = Arriving ? 1f : Mathf.MoveTowards(dark, 0f, GameClock.FrameTookSeconds / Lifts);
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, Quiet, dark);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("CapTownInWorld.OnGUI");
        if (dark <= 0f || Event.current.type != EventType.Repaint) return;
        GUI.color = new Color(0f, 0f, 0f, dark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        named ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        named.fontSize = Mathf.Max(24, Screen.height / 14);
        named.normal.textColor = new Color(0.86f, 0.83f, 0.74f);
        GUI.color = new Color(1f, 1f, 1f, dark);
        GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.2f), Called, named);
        GUI.color = Color.white;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        TownWalk.Here = null;
        TownWalk.Ground = null;
        if (Sounds.LandBetween == LandBetween) Sounds.LandBetween = null;
        TownHeard.Here = null;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        Arriving = true;
        float hour = Pace.Settings.startHour;
        while (LandCrew.Mine == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        Moor();
        if (theSky.Here) theSky.ShiftHour(Mathf.Repeat(hour - theSky.Hour + 12f, 24f) - 12f);
    }

    static bool InTown(Vector3 at)
    {
        var from = at - Corner;
        return Instance != null && Instance.laid != null && from.x > 0f && from.z > 0f && from.x < CapLandingGround.Span && from.z < CapLandingGround.Span;
    }

    public IEnumerator ToTheQuay()
    {
        var cast = Castaway.Instance;
        if (cast != null && cast.Begun && !cast.ReadyToJump()) yield break;
        yield return Standing();
        Moor();
    }

    Bollard post;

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
                go.transform.localPosition = QuayPost;
                post = go.AddComponent<Bollard>();
                post.numbered = Bollard.FirstNumbered;
                post.above = CitiesInWorld.PostHead;
                go.SetActive(true);
            }
            Castaway.Instance.Place(b, Corner + RaftBerth, Quaternion.Euler(0f, RaftYaw, 0f));
            b.LayOnSeaAgain();
            raft.Afloat.MakeFast(post, RopeLong);
            return;
        }
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var stand = Corner + QuayStand;
        var s = LandCrew.Mine;
        float from = GameClock.RealFrameTime, stood = 0f, settling = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(stand, QuayYaw);
            bool there = Laid && Islands.Instance.Ready && Physics.Raycast(stand + Vector3.up, Vector3.down, 1.5f);
            if (there) settling += GameClock.FrameTookSeconds;
            stood = there && (GameClock.FrameTookSeconds < Smooth || settling > SettlesFor) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CAP TOWN on the quay {0:0.0} s after it was asked, {1:0.0} s from the game's start", GameClock.RealFrameTime - from, GameClock.RealSeconds));
        Arriving = false;
    }

    const float Under = 1.2f, OnIt = 0.3f, Land = 0.6f, LooksEvery = 0.25f;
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
        float ground = CapTownGround.The.HeightAt(at.x, at.z);
        if (at.y > ground - OnIt) lastStood = at;
        if (ground < Land || at.y > ground - Under) return;
        var back = (lastStood - at).sqrMagnitude < 900f && lastStood != Vector3.zero ? lastStood : new Vector3(at.x, ground, at.z);
        s.Strand(Corner + back + Vector3.up * 0.1f, s.Yaw);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CAP TOWN put back on the ground from under it at {0:0.0} {1:0.0} {2:0.0}", at.x, at.y, at.z));
    }

    static bool Raised()
    {
        if (Islands.Instance == null) return false;
        foreach (var b in Islands.Instance.Raised)
            if (b.plan.made is CapTownIsle) return b.root != null && b.raising == null && b.solid;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("CapTownInWorld.Update");
        if (dark > 0f || Arriving) Veil();
        var eye = Camera.main;
        if (eye == null || making == null) return;
        var at = eye.transform.position;
        if (laid == null)
        {
            if (!making.IsCompleted || !Raised()) return;
            if (making.IsFaulted)
            {
                Debug.LogException(making.Exception);
                making = null;
                return;
            }
            Debug.Log("CAP TOWN made: " + making.Result.took);
            laidFrom = GameClock.RealFrameTime;
            laid = new GameObject("Laid").AddComponent<CapTownLaid>();
            laid.transform.SetParent(transform, false);
            TownHeard.Here = HeardFrom(making.Result.light);
            laying = laid.Laying(making.Result, at).GetEnumerator();
        }
        if (laying != null) Lay();
        laid.Cooked();
        laid.Round(at);
        if (GameClock.Reached(nextLit)) Light(at);
        if (Laid && GameClock.Reached(nextFooting)) Footing();
        KitLevels.FollowTheView();
    }

    static TownHeard HeardFrom(CapTownLight light)
    {
        var heard = new TownHeard { town = CapLanding.Key, corner = Corner };
        foreach (var r in light.rooms)
        {
            var room = new TownHeard.Room { at = r.middle, size = r.half, turn = r.turn };
            room.doors.AddRange(r.doors);
            heard.rooms.Add(room);
        }
        heard.canopies.AddRange(light.canopies);
        return heard;
    }

    static readonly string[] Stages = { "the ground's look", "the ground", "the solids", "the shapes", "the people", "the last solids" };
    readonly System.Text.StringBuilder stages = new();
    int stage = -1, frames;

    void Lay()
    {
        frames++;
        double until = GameClock.WorkerSeconds + (Arriving ? HurriesMs : LaysMs) * 0.001;
        while (GameClock.WorkerSeconds < until)
        {
            if (laying.MoveNext())
            {
                if (laying.Current != stage) stages.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, ", {0} from {1:0.0}", Stages[stage = laying.Current], GameClock.RealFrameTime - laidFrom));
                if (stage == Stages.Length - 1) return;
                continue;
            }
            laying = null;
            making = Task.FromResult<CapTownMade>(null);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CAP TOWN laid in {0:0.0} s, {1} solids{2}; {3} frames", GameClock.RealFrameTime - laidFrom, laid.Solids, stages, frames));
            return;
        }
    }

    void Light(Vector3 at)
    {
        nextLit = GameClock.Next(LitEvery);
        float hour = theSky.Here ? theSky.Hour : 12f;
        var burns = CapTownHours.At(hour);
        laid.At(CapTownHours.FolkAt(hour), hour, Camera.main != null ? Camera.main.transform : null);
        var day = Daylight();
        CanopyLight.Burn(burns.lamps, burns.small, day * burns.windows, burns.bounce);
        CapTownShown.Near(at, burns.fire, burns.lamp);
    }

    static readonly Vector3[] ways = { Vector3.up, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
    static readonly Color[] seen = new Color[ways.Length];

    static Color Daylight()
    {
        RenderSettings.ambientProbe.Evaluate(ways, seen);
        var sides = (seen[1] + seen[2] + seen[3] + seen[4]) * 0.25f;
        var sun = RenderSettings.sun;
        var day = sides + seen[0] * 0.35f + (sun != null ? sun.color.linear * (0.05f * sun.intensity) : Color.black);
        return new Color(Mathf.Max(0f, day.r) * 0.85f, Mathf.Max(0f, day.g) * 0.96f, Mathf.Max(0f, day.b) * 1.15f, 1f);
    }
}
