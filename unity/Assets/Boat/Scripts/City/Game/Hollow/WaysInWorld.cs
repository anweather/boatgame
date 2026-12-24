using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The two ways to the city in the cave in the played world (-hollow-ways; without it nothing here runs, and nothing of them is on the voyage's map): read from their file beside the game (Towns/hollow-ways.town, the core's hollow-ways-keep) on the workers before the scene loads, laid a few milliseconds a frame round the city, which this switch stands up too (HollowInWorld), its rock opened where they come out. One goes in on foot by PassageBody's rules (DarkWalk), or on the crew's raft down the black river, whose water the sea answers with (CavesHere), so that her hull floats and drifts as on any current; her mast meets the roof, and a free hand pressed on rock pushes her off it. The game begins in the sea cave, or with `-hollow-ways river` aboard in the cove.
public sealed class WaysInWorld : MonoBehaviour
{
    public const string Flag = DarkPlaces.WaysFlag, File = "hollow-ways.town", River = "river";
    public const float HurriesMs = 24f, WaitsFor = 240f, StandsFor = 0.6f, LedgeFrom = 308.5f, LakeFrom = 333f, LowerThan = 14f, MastHigh = 4.2f, LowersIn = 5f, MastReach = 1.9f;
    public const int Rows = 154;

    public static WaysInWorld Instance { get; private set; }

    public static bool On => CommandLine.Has(Flag);

    static HollowWays made;
    public static HollowWays Ways
    {
        get
        {
            lock (Gate) return made ??= new HollowWays();
        }
    }

    static readonly object Gate = new();

    public static bool CitySeen => Instance == null || Instance.laid == null || !DarkWalk.At(Instance.eye) || Instance.laid.CitySeen;

    sealed class Opened
    {
        public WaysKept kept;
        public Color32[][] sheets;
        public Vector4[] beds;
        public PassageShape shape;
        public double took;
    }

    static Task<Opened> opening;

    WaysLaid laid;
    IEnumerator<int> laying;
    WaysHere here;
    DarkPlace dark;
    RiverHands hands;
    Vector3 eye;
    double longest;
    float laidFrom, lowered;

    public bool Laid => laid != null && laid.Done;

    static Vector3 Middle => HollowLaying.Middle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        opening = null;
        if (!On) return;
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, File));
        if (!System.IO.File.Exists(file))
        {
            Debug.LogError($"HOLLOW WAYS no file {file}: node tools/make/hollow.mjs file writes it");
            return;
        }
        opening = LowWork.Run(() => Open(file));
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || LandCrew.Mine == null) return;
            add("Go to the way in on foot", () => Instance.StartCoroutine(Instance.OnFoot()));
            add("Go to the black river on the raft", () => Instance.StartCoroutine(Instance.Aboard()));
        });
    }

    static Opened Open(string file)
    {
        double from = GameClock.WorkerSeconds;
        var kept = WaysKept.Read(file, () => GameClock.WorkerSeconds);
        var sheets = System.Enum.GetValues(typeof(CavePatterns.Sheet)).Cast<CavePatterns.Sheet>().Select(s => CavePatterns.Made(s)).ToArray();
        return new Opened { kept = kept, sheets = sheets, beds = CavePatterns.Beds(HollowWayIn.Seed), shape = kept.Shape(Ways), took = GameClock.WorkerSeconds - from };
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
        var go = new GameObject("The ways to the city in the cave");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<WaysInWorld>();
    }

    void Awake()
    {
        Instance = this;
        transform.position = Middle;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        DarkWalk.Leave();
        CavesHere.Take(here);
        DarkPlaces.Take(this);
    }

    public static void Burn(float much)
    {
        if (Instance != null && Instance.dark != null) Instance.dark.Burns(WaysBurn.City, much);
    }

    bool Within(Vector3 at)
    {
        if (here == null || !here.Holds(at)) return false;
        var p = here.In(at);
        return p.x < LedgeFrom || p.x < LakeFrom && p.y < LowerThan;
    }

    IEnumerator Start()
    {
        while (LandCrew.Mine == null || opening == null || !opening.IsCompleted) yield return null;
        yield return CommandLine.After(Flag) == River ? Aboard() : OnFoot();
    }

    IEnumerator Until(System.Action hold, Vector3 stand)
    {
        float from = GameClock.RealFrameTime, stood = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            hold();
            stood = Laid && Physics.Raycast(stand + Vector3.up, Vector3.down, 12f) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS begun {0:0.0} s after it was asked", GameClock.RealFrameTime - from));
    }

    IEnumerator OnFoot()
    {
        var stand = Middle + HollowWays.ToHall(WaysPlace.OnFoot);
        yield return Until(() => LandCrew.Mine.Strand(stand + Vector3.up * 0.2f, WaysPlace.YawInTheHall(WaysPlace.FootYaw)), stand);
    }

    IEnumerator Aboard()
    {
        var at = Middle + HollowWays.ToHall(WaysPlace.Aboard) + Vector3.up * 0.3f;
        var turned = Quaternion.Euler(0f, WaysPlace.YawInTheHall(WaysPlace.RaftYaw), 0f);
        if (Raft() is not { } raft || Castaway.Instance == null) yield break;
        yield return Until(() => Castaway.Instance.Place(raft, at, turned), at);
        LandCrew.Mine.BoardAt(raft.Deck, at);
    }

    static ILandBoat Raft() => LandFaces.Boats.All.FirstOrDefault(b => !LandFaces.Gone(b) && b.IsTheRaft && !b.Stowed);

    void Update()
    {
        using var cost = Cost.Of("WaysInWorld.Update");
        var cam = Camera.main;
        if (cam == null || opening == null || !opening.IsCompleted) return;
        eye = cam.transform.position;
        if (laid == null) Raise();
        if (laying != null) Lay();
        laid.Cooked();
        laid.Look(eye, (float)(GameClock.World % 3600.0));
        if (Laid) OnTheRaft();
    }

    void Raise()
    {
        var opened = opening.Result;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS read in {0}, all ready in {1:0.0} s", opened.kept.took, opened.took));
        laidFrom = GameClock.RealFrameTime;
        here = new WaysHere(Ways, Middle, () => GameClock.World);
        hands = new RiverHands(opened.shape);
        CavesHere.Give(here);
        (DarkWalk.Here, DarkWalk.In, DarkWalk.Out, DarkWalk.Rock, DarkWalk.Turned) = (Within, here.In, here.Out, opened.shape, -45f);
        dark = DarkPlaces.Give(this, () => opened.kept.box, p => p - Middle);
        if (dark != null) (dark.owns, dark.handShare) = (Within, WaysPlace.HandShare);
        laid = new GameObject("Laid").AddComponent<WaysLaid>();
        laid.transform.SetParent(transform, false);
        laying = laid.Laying(opened.kept, opened.sheets, opened.beds, eye).GetEnumerator();
    }

    void Lay()
    {
        double from = GameClock.WorkerSeconds, until = from + (Within(eye) || GameClock.RealFrameTime - laidFrom < 2f ? HurriesMs : WaysPlace.StepsMs) * 0.001, was = from;
        while (was < until)
        {
            bool more = laying.MoveNext();
            double now = GameClock.WorkerSeconds;
            longest = System.Math.Max(longest, now - was);
            was = now;
            if (more && laying.Current == 6) return;
            if (more) continue;
            laying = null;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS laid in {0:0.0} s, {1} solids, the longest step {2:0.0} ms", GameClock.RealFrameTime - laidFrom, laid.Solids, longest * 1000.0));
            return;
        }
    }

    void OnTheRaft()
    {
        var s = LandCrew.Mine;
        if (s == null || s.Deck == null || s.Deck.GetComponentInParent<Boat>() is not { } boat || boat.remote || !Within(boat.transform.position)) return;
        Mast(s, boat);
        bool left = s.Down(0) && !s.Holds(0), right = s.Down(1) && !s.Holds(1);
        if (!left && !right) return;
        var look = Camera.main.transform;
        if (hands.Pushes(here.In(look.position), HollowWays.TurnedToWays(look.forward), (left ? 1 : 0) + (right ? 1 : 0)) is not { } push) return;
        boat.Afloat.Shove(this, HollowWays.TurnedToHall(push), s.transform.position);
    }

    void Mast(ILandCrew s, Boat boat)
    {
        if (boat.Rig.MastBroken) return;
        var foot = boat.Rig.MastFoot;
        var toMast = foot + Vector3.up * 1.1f - eye;
        bool both = s.Down(0) && s.Down(1) && !s.Holds(0) && !s.Holds(1) && toMast.magnitude < MastReach && Vector3.Dot(toMast.normalized, Camera.main.transform.forward) > 0.8f;
        lowered = both ? lowered + GameClock.Step : 0f;
        if (lowered < LowersIn && !hands.MeetsTheRoof(here.In(foot), HollowWays.TurnedToWays(boat.transform.up), MastHigh)) return;
        lowered = 0f;
        boat.Rig.BreakMast();
    }
}
