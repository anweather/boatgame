using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The two ways to the city in the cave in the played world (-hollow-ways; without it nothing here runs, and nothing of them is on the voyage's map): read from their file beside the game (Towns/hollow-ways.town, the core's hollow-ways-keep) on the workers and laid a few milliseconds a frame round the city once somebody comes near, given back once everybody is far (CityNear), which this switch stands up too (HollowInWorld), its rock opened where they come out. One goes in on foot by PassageBody's rules (DarkWalk), or on the crew's raft down the black river, whose water the sea answers with (CavesHere), so that her hull floats and drifts as on any current; her mast meets the roof, and a free hand pressed on rock pushes her off it. The game begins in the sea cave, or with `-hollow-ways river` aboard in the cove.
public sealed class WaysInWorld : MonoBehaviour
{
    public const string Flag = DarkPlaces.WaysFlag, File = "hollow-ways.town", River = "river";
    public const float HurriesMs = 24f, WaitsFor = 240f, StandsFor = 0.6f, MastHigh = 4.2f, LowersIn = 5f, MastReach = 1.9f;
    public const int Rows = 154;

    public static WaysInWorld Instance { get; private set; }

    public static bool On => CommandLine.Has(Flag);

    public static bool BeginsThere => CommandLine.BeginsThere(Flag);

    public static HollowWays Ways => HillsHanded.Ways;

    public static bool CitySeen => Instance == null || Instance.laid == null || !DarkWalk.At(Instance.eye) || Instance.laid.CitySeen;

    public static bool LakeSeen => Instance != null && CitySeen && DarkWalk.At(Instance.eye);

    sealed class Opened
    {
        public WaysKept kept;
        public Color32[][][] sheets;
        public Vector4[] beds;
        public PassageShape shape;
        public double took;
    }

    sealed class Reading
    {
        public Task<Opened> opening;
        public string file;
    }

    static readonly Reading reading = new();

    public static bool Going => Instance != null && Instance.Arriving;

    readonly CityNear near = new();
    WaysLaid laid;
    IEnumerator<int> laying;
    WaysHere here;
    DarkPlace dark;
    RiverHands hands;
    Vector3 eye;
    double longest;
    float laidFrom, lowered;

    public bool Arriving { get; private set; } = true;

    public bool Laid => laid != null && laid.Done;

    static Vector3 Middle => HollowLaying.Middle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        (reading.opening, reading.file) = (null, null);
        if (!On) return;
        string kept = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, File));
        if (!System.IO.File.Exists(kept))
        {
            Debug.LogError($"HOLLOW WAYS no file {kept}: node tools/make/hollow.mjs file writes it");
            return;
        }
        reading.file = kept;
        if (!StartPlace.OnTheHillsBeach) Reads();
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || Crews.Here == null) return;
            add("Go to the way in on foot", () => Instance.StartCoroutine(Instance.OnFoot()));
            add("Go to the black river on the raft", () => Instance.StartCoroutine(Instance.Aboard()));
        });
    }

    static void Reads()
    {
        string kept = reading.file;
        reading.opening = LowWork.Run(() => Open(kept));
    }

    static Opened Open(string file)
    {
        double from = GameClock.WorkerSeconds;
        var kept = WaysKept.Read(file, () => GameClock.WorkerSeconds);
        var sheets = System.Enum.GetValues(typeof(CavePatterns.Sheet)).Cast<CavePatterns.Sheet>().Select(s => CavePatterns.Halved(CavePatterns.Made(s))).ToArray();
        LowWork.For(0, kept.rock.Count, i => kept.rock[i].Readied());
        return new Opened { kept = kept, sheets = sheets, beds = CavePatterns.Beds(HollowWayIn.Seed), shape = kept.Shape(Ways), took = GameClock.WorkerSeconds - from };
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (reading.file == null) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || GroundHere.Now == null) return;
        var go = new GameObject("The ways to the city in the cave");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<WaysInWorld>();
    }

    void Awake()
    {
        Instance = this;
        transform.position = Middle;
        Awaits();
    }

    static void Awaits() => CavesHere.Await(new WaysHere(Ways, Middle, () => GameClock.World));

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        GivesBack();
        CavesHere.Await(null);
    }

    void GivesBack()
    {
        CavesHere.Take(here);
        DarkPlaces.Take(this);
        foreach (Transform part in transform) Destroy(part.gameObject);
        (laid, laying, here, dark, hands, reading.opening) = (null, null, null, null, null, null);
        longest = 0.0;
    }

    void LetGo()
    {
        Awaits();
        GivesBack();
        Debug.Log("HOLLOW WAYS let go: everybody is far from them");
    }

    public static void Burn(float much)
    {
        if (Instance != null && Instance.dark != null) Instance.dark.Burns(WaysBurn.City, much);
    }

    bool Within(Vector3 at) => here != null && here.Walked(at);

    IEnumerator Start()
    {
        while (Crews.Here == null) yield return null;
        if (BeginsThere && !StartPlace.OnTheHillsBeach) yield return CommandLine.After(Flag) == River ? Aboard() : OnFoot();
        Arriving = false;
    }

    IEnumerator Until(System.Action hold, Vector3 stand)
    {
        float from = GameClock.RealFrameTime, stood = 0f;
        Arriving = true;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            hold();
            stood = Laid && Physics.Raycast(stand + Vector3.up, Vector3.down, 12f) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Arriving = false;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS begun {0:0.0} s after it was asked", GameClock.RealFrameTime - from));
    }

    IEnumerator OnFoot()
    {
        var stand = Middle + HollowWays.ToHall(WaysPlace.OnFoot);
        yield return Until(() => Crews.Here.Strand(stand + Vector3.up * 0.2f, WaysPlace.YawInTheHall(WaysPlace.FootYaw)), stand);
    }

    IEnumerator Aboard()
    {
        var at = Middle + HollowWays.ToHall(WaysPlace.Aboard) + Vector3.up * 0.3f;
        var turned = Quaternion.Euler(0f, WaysPlace.YawInTheHall(WaysPlace.RaftYaw), 0f);
        if (Raft() is not { } raft || Castaway.Instance == null)
        {
            yield return OnFoot();
            yield break;
        }
        yield return Until(() => Castaway.Instance.Place(raft, at, turned), at);
        Crews.Here.BoardAt(raft.Deck, at);
    }

    static ILandBoat Raft() => LandFaces.Boats.All.FirstOrDefault(b => !LandFaces.Gone(b) && b.IsTheRaft && !b.Stowed);

    void Update()
    {
        using var cost = Cost.Of("WaysInWorld.Update");
        var cam = Camera.main;
        if (cam == null) return;
        eye = cam.transform.position;
        if (!near.Step(Middle, eye, Arriving))
        {
            if (reading.opening != null) LetGo();
            return;
        }
        if (reading.opening == null) Reads();
        if (!reading.opening.IsCompleted) return;
        if (laid == null) Raise();
        if (laying != null) Lay();
        if (dark != null) dark.handShare = WaysPlace.HandShareAt(eye - Middle);
        laid.Cooked();
        laid.Look(eye, (float)(GameClock.World % 3600.0));
        if (Laid) OnTheRaft();
    }

    void Raise()
    {
        var opened = reading.opening.Result;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS read in {0}, all ready in {1:0.0} s", opened.kept.took, opened.took));
        laidFrom = GameClock.RealFrameTime;
        here = new WaysHere(Ways, Middle, () => GameClock.World, opened.shape);
        hands = new RiverHands(opened.shape);
        CavesHere.Give(here);
        dark = DarkPlaces.Give(this, () => opened.kept.box, p => p - Middle);
        if (dark != null) dark.owns = Within;
        laid = new GameObject("Laid").AddComponent<WaysLaid>();
        laid.transform.SetParent(transform, false);
        laying = laid.Laying(opened.kept, opened.sheets, opened.beds, eye).GetEnumerator();
    }

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("WaysInWorld.Lay", Within(eye) || GameClock.RealFrameTime - laidFrom < 2f ? HurriesMs : 0.0, layTill ??= LayTill);

    void LayTill(double until)
    {
        double was = GameClock.WorkerSeconds;
        while (was < until)
        {
            bool more = laying.MoveNext();
            double now = GameClock.WorkerSeconds;
            longest = System.Math.Max(longest, now - was);
            was = now;
            if (more && laying.Current == 6) return;
            if (more) continue;
            laying = null;
            CavesHere.Await(null);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW WAYS laid in {0:0.0} s, {1} solids, the longest step {2:0.0} ms", GameClock.RealFrameTime - laidFrom, laid.Solids, longest * 1000.0));
            return;
        }
    }

    void OnTheRaft()
    {
        var s = Crews.Here;
        if (s == null || s.Deck == null || s.Deck.GetComponentInParent<Boat>() is not { } boat || boat.remote || !Within(boat.transform.position)) return;
        Mast(s, boat);
        bool left = s.Down(0) && !s.Holds(0), right = s.Down(1) && !s.Holds(1);
        if (!left && !right) return;
        var look = Camera.main.transform;
        if (hands.Pushes(here.In(look.position), HollowWays.TurnedToWays(look.forward), (left ? 1 : 0) + (right ? 1 : 0)) is not { } push) return;
        boat.Afloat.Shove(this, HollowWays.TurnedToHall(push), s.transform.position);
    }

    void Mast(IHere s, Boat boat)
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
