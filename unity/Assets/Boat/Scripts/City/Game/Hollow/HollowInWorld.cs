using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The city in the cave in the played world (-hollow; without it nothing here runs, and nothing of it is on the voyage's map): read from its file beside the game (HollowKept, Towns/hollow.town, written by the core's hollow-keep) on the workers before the scene loads, laid a few milliseconds a frame where it stands by itself in the open sea (HollowLaying.Middle, its lake 60 m over the waves), dark but for its lamps and its one beam (DarkPlaces, which this switch turns on), walked as a town with its ladders, its people by the hour; whoever falls in the lake or through anything is set back where they last stood. The game begins there, at the end of the dark way behind the ledge.
public sealed class HollowInWorld : MonoBehaviour
{
    public const string Flag = DarkPlaces.HollowFlag, File = "hollow.town";
    public const float LaysMs = 3f, HurriesMs = 24f, LitEvery = 0.2f, WaitsFor = 240f, StandsFor = 0.6f, Near = 3f, OnIt = 1.2f, Falls = 14f;
    public const int Rows = 153;

    public static HollowInWorld Instance { get; private set; }

    public static bool On => CommandLine.Has(Flag) || WaysInWorld.On;

    sealed class Opened
    {
        public HollowKept city;
        public TownFolkMade[][] folk;
        public TownTold told;
        public Folk talk;
    }

    static Task<Opened> opening;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    HollowLaid laid;
    HollowKept city;
    IEnumerator<int> laying;
    List<ClimbLine> ladders = new();
    DarkPlace dark;
    TownHeard heard;
    Vector3? sunAt;
    float nextLit, laidFrom, burns = -1f, sunIn;
    double longest;
    static (Vector3 at, float yaw) FirstStood => ChairInPlay.BeginsThere ? (ChairInPlay.Begins, ChairInPlay.BeginsYaw) : WaysInWorld.On ? (HollowLaying.OnTheLedge, HollowLaying.LedgeYaw) : (HollowLaying.Begins, HollowLaying.BeginsYaw);

    static Vector3 Begins => FirstStood.at;

    ChairInPlay chair;
    Vector3 lastStood = Begins;

    public IReadOnlyList<TownPerson> Folk(float hour) => city.folk[(int)HollowLaying.FolkAt(hour)];

    public bool Laid => laid != null && laid.Done;

    public bool Arriving { get; private set; }

    static Vector3 Middle => HollowLaying.Middle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        opening = null;
        if (!On) return;
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, File));
        if (!System.IO.File.Exists(file))
        {
            Debug.LogError($"HOLLOW no file {file}: node tools/make/hollow.mjs file writes it");
            return;
        }
        opening = LowWork.Run(() => Open(file));
        if (!StartPlace.OnTheHillsBeach)
        {
            StartPlace.Eye = new Vector2(Middle.x, Middle.z);
            StartPlace.FairHeld = true;
        }
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && LandCrew.Mine != null) add("Go to the city in the cave", () => Instance.StartCoroutine(Instance.Standing()));
        });
    }

    static Opened Open(string file)
    {
        var city = HollowKept.Read(file, () => GameClock.WorkerSeconds);
        if (WaysInWorld.On) CityOpened.Open(WaysInWorld.Ways, city.rock);
        IReadOnlyList<TownPerson> There(IReadOnlyList<TownPerson> all) => ChairInPlay.On ? all.Where(p => !HollowLaying.InTheCrowd(p.who.number)).ToArray() : all;
        if (HillInWorld.GroundInTheHall is { } ground) CityOpened.UnderAHill(city.rock, ground);
        var told = TownTalkInPlay.On ? HollowTold.Of(city.folk) : null;
        return new Opened { city = city, folk = TownTold.Hours(told, city.folk).Select(f => HollowLaying.Parted(There(f)).Select(p => new TownFolkMade(city.wardrobe.place, p, told != null, HandsOpened.In(FarTown.Hollow, told))).ToArray()).ToArray(), told = told, talk = TownTalking.PeopleOf(told, Middle, city.folk) };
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
        var go = new GameObject("The city in the cave");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<HollowInWorld>();
    }

    void Awake()
    {
        Instance = this;
        transform.position = Middle;
        TownWalk.Here = Within;
        TownWalk.Ground = Under;
        TownWalk.Ladders = Ladders;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        TownInEarshot.Gone(heard);
        TownWalk.Here = null;
        TownWalk.Ground = null;
        TownWalk.Ladders = null;
        CanopyLight.Burn(0f, 0f, Color.black, 0f);
        DarkPlaces.Take(this);
    }

    static bool Within(Vector3 at) => Instance != null && Instance.laid != null && (at - Middle).sqrMagnitude < HollowLaying.Reach * HollowLaying.Reach;

    static float Under(Vector3 at) => Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, Falls) ? hit.point.y : at.y - Falls;

    static IReadOnlyList<ClimbLine> Ladders(Vector3 at) => !Within(at) ? System.Array.Empty<ClimbLine>() : Instance.ladders.FindAll(l => (l.On(l.LevelWith(at)) - at).sqrMagnitude < Near * Near);

    IEnumerator Start()
    {
        while (LandCrew.Mine == null) yield return null;
        if (StartPlace.OnTheHillsBeach) yield break;
        if (!WaysInWorld.BeginsThere) yield return Standing();
        StartPlace.Eye = null;
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var stand = Middle + Begins;
        var s = LandCrew.Mine;
        float from = GameClock.RealFrameTime, stood = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(stand + Vector3.up * 0.3f, FirstStood.yaw);
            bool there = Laid && Physics.Raycast(stand + Vector3.up, Vector3.down, 2f);
            stood = there ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        lastStood = Begins;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW standing {0:0.0} s after it was asked, {1:0.0} s from the game's start", GameClock.RealFrameTime - from, GameClock.RealSeconds));
        Arriving = false;
    }

    void Footing()
    {
        var s = LandCrew.Mine;
        if (s == null || !Laid || Arriving || !Within(s.transform.position) || DarkWalk.At(s.transform.position) || HillInWorld.OutOfDoors(s.transform.position) || s.Deck != null) return;
        var at = s.transform.position - Middle;
        bool sunk = at.y < HollowPlan.Lake - HollowLaying.WadesTo;
        if (!sunk && Physics.Raycast(s.transform.position + Vector3.up * 0.3f, Vector3.down, OnIt) && at.y > HollowPlan.Lake) lastStood = at;
        if (!sunk) return;
        s.Strand(Middle + lastStood + Vector3.up * 0.1f, s.Yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW set back from the water at {0:0.0} {1:0.0} {2:0.0}", at.x, at.y, at.z));
    }

    void Update()
    {
        using var cost = Cost.Of("HollowInWorld.Update");
        var eye = Camera.main;
        if (eye == null || opening == null || !opening.IsCompleted) return;
        var at = eye.transform.position;
        if (laid == null) Raise(at);
        if (laying != null) Lay();
        laid.Cooked();
        if (laying == null) laid.Comes();
        if ((WaysInWorld.On || HillInWorld.Stands) && laying == null) laid.Shown(WaysInWorld.CitySeen && HillInWorld.CitySeen(at));
        if (GameClock.Reached(nextLit)) Light(at - Middle);
        KitLevels.FollowTheView();
    }

    void Raise(Vector3 eye)
    {
        city = opening.Result.city;
        Debug.Log("HOLLOW read: " + city.took);
        laidFrom = GameClock.RealFrameTime;
        ladders = city.ladders.ConvertAll(l => new ClimbLine(l.foot + Middle, l.head + Middle, l.faces, l.wide, l.before + Middle, l.past + Middle));
        dark = DarkPlaces.Give(this, () => city.box, p => p - Middle, HollowLaying.Beam);
        if (dark != null) (dark.opensTo, dark.lampsWeigh, dark.blackness) = (HollowLaying.EyeOpensTo, HollowLaying.LampsWeigh, HollowLaying.Blackness);
        if (dark != null && WaysInWorld.On) dark.owns = p => !DarkWalk.At(p);
        laid = new GameObject("Laid").AddComponent<HollowLaid>();
        laid.transform.SetParent(transform, false);
        laying = laid.Laying(city, opening.Result.folk, eye, opening.Result.told?.ids).GetEnumerator();
        if (ChairInPlay.On) Chair();
        heard = HollowHeard.Of(Middle, () => Hour, () => sunIn, () => sunAt);
    }

    void Chair()
    {
        chair = ChairInPlay.Begin(transform);
        dark.thrown = () => ChairHour.Thrown(chair.Seconds);
    }

    void Lay()
    {
        double from = GameClock.WorkerSeconds, until = from + (Arriving ? HurriesMs : LaysMs) * 0.001, was = from;
        while (was < until)
        {
            bool more = laying.MoveNext();
            double now = GameClock.WorkerSeconds;
            longest = System.Math.Max(longest, now - was);
            was = now;
            if (more && laying.Current == 6) return;
            if (more) continue;
            laying = null;
            if (opening.Result is { told: { } told } o) TownTalkInPlay.Begin(transform, told, o.talk, () => laid.About, () => StartPlace.FairHeld ? TalkSign.Fair : null);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW laid in {0:0.0} s, {1} solids, the longest step {2:0.0} ms", GameClock.RealFrameTime - laidFrom, laid.Solids, longest * 1000.0));
            return;
        }
    }

    float Hour => chair != null ? chair.Hour : theSky.Here ? theSky.Hour : 12f;

    void Light(Vector3 eye)
    {
        nextLit = GameClock.Next(LitEvery);
        Footing();
        float hour = Hour, now = HollowLaying.Burn(hour);
        laid.At(opening.Result.told is { } told ? told.day.PartAt(hour) : (int)HollowLaying.FolkAt(hour));
        laid.LakeInSight(city.lake == null || city.lake.From(eye) || WaysInWorld.LakeSeen);
        var sun = RenderSettings.sun;
        var toSun = dark?.thrown?.Invoke() is { } falls ? falls.toSun : sun != null ? -sun.transform.forward : Vector3.up;
        sunIn = dark != null ? dark.beam.Open(toSun) : 0f;
        sunAt = sunIn > 0f ? dark.beam.Spot(toSun, HollowPlan.MarketHigh) : null;
        laid.Shades(sunAt);
        if (Mathf.Abs(now - burns) < 0.01f) return;
        burns = now;
        CanopyLight.Burn(burns, 0f, Color.black, 0f);
        WaysInWorld.Burn(burns);
        for (int g = 1; dark != null && g < dark.groups.Length; g++) dark.Burns(g, burns);
    }
}
