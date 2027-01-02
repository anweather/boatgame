using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The city in the cave in the played world (-hollow; without it nothing here runs, and nothing of it is on the voyage's map): read from its file beside the game (HollowKept, Towns/hollow.town, written by the core's hollow-keep) on the workers and laid a few milliseconds a frame once somebody comes near, given back once everybody is far (CityNear), where it stands by itself in the open sea (HollowLaying.Middle, its lake 60 m over the waves), dark but for its lamps and its one beam (DarkPlaces, which this switch turns on), walked as a town with its ladders, its people by the hour; whoever falls in the lake or through anything is set back where they last stood. The game begins there, at the end of the dark way behind the ledge.
public sealed class HollowInWorld : MonoBehaviour
{
    public const string Flag = DarkPlaces.HollowFlag, File = "hollow.town";
    public const float HurriesMs = 24f, LitEvery = 0.2f, WaitsFor = 240f, StandsFor = 0.6f, Near = 3f, OnIt = 1.2f, Falls = 14f;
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

    sealed class Reading
    {
        public Task<Opened> opening;
        public string file;
        public bool awaited;
    }

    static readonly Reading reading = new();

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly CityNear near = new();
    string chairTold;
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
    readonly HollowFooting footing = new(Begins);

    public IReadOnlyList<TownPerson> Folk(float hour) => city.folk[(int)HollowLaying.FolkAt(hour)];

    public bool Laid => laid != null && laid.Done;

    public bool Arriving { get; private set; }

    static Vector3 Middle => HollowLaying.Middle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        (reading.opening, reading.file, reading.awaited) = (null, null, false);
        if (!On) return;
        string kept = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, File));
        if (!System.IO.File.Exists(kept))
        {
            Debug.LogError($"HOLLOW no file {kept}: node tools/make/hollow.mjs file writes it");
            return;
        }
        reading.file = kept;
        if (!StartPlace.OnTheHillsBeach)
        {
            Reads();
            reading.awaited = true;
            StartPlace.Eye = new Vector2(Middle.x, Middle.z);
            StartPlace.FairHeld = true;
        }
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && Crews.Here != null) add("Go to the city in the cave", () => Instance.StartCoroutine(Instance.Standing()));
        });
    }

    static void Reads()
    {
        string kept = reading.file;
        reading.opening = LowWork.Run(() => Open(kept));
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
        if (reading.file == null) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || GroundHere.Now == null) return;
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
        TownWalk.Ladders += Ladders;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        TownWalk.Here = null;
        TownWalk.Ground = null;
        TownWalk.Ladders -= Ladders;
        GivesBack();
    }

    void GivesBack()
    {
        TownInEarshot.Gone(heard);
        CanopyLight.Burn(0f, 0f, Color.black, 0f);
        DarkPlaces.Take(this);
        foreach (Transform part in transform) Destroy(part.gameObject);
        (laid, city, laying, dark, heard, chair, reading.opening, sunAt) = (null, null, null, null, null, null, null, null);
        ladders = new List<ClimbLine>();
        (burns, sunIn, longest) = (-1f, 0f, 0.0);
    }

    void LetGo()
    {
        if (chair != null) chairTold = chair.Keeping.Text();
        GivesBack();
        Debug.Log("HOLLOW let go: everybody is far from it");
    }

    public string ChairSaved
    {
        get
        {
            if (chair != null) return chair.Keeping.Saved();
            if (chairTold == null) return null;
            var left = new ChairKeeping(0);
            return left.Read(chairTold) ? left.Saved() : null;
        }
    }

    public void ChairOpens(string saved)
    {
        chairTold = null;
        if (chair != null) chair.Opens(saved);
    }

    public static bool Within(Vector3 at) => Instance != null && Instance.laid != null && (at - Middle).sqrMagnitude < HollowLaying.Reach * HollowLaying.Reach;

    static float Under(Vector3 at) => Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, Falls) ? hit.point.y : at.y - Falls;

    static IReadOnlyList<ClimbLine> Ladders(Vector3 at) => !Within(at) ? System.Array.Empty<ClimbLine>() : Instance.LaddersBy(at);

    readonly List<ClimbLine> climbs = new();

    List<ClimbLine> LaddersBy(Vector3 at)
    {
        climbs.Clear();
        foreach (var l in ladders)
            if ((l.On(l.LevelWith(at)) - at).sqrMagnitude < Near * Near) climbs.Add(l);
        return climbs;
    }

    IEnumerator Start()
    {
        while (Crews.Here == null) yield return null;
        if (StartPlace.OnTheHillsBeach) yield break;
        if (!WaysInWorld.BeginsThere) yield return Standing();
        else while (WaysInWorld.Going) yield return null;
        StartPlace.Eye = null;
        reading.awaited = false;
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var stand = Middle + Begins;
        var s = Crews.Here;
        float from = GameClock.RealFrameTime, stood = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(stand + Vector3.up * 0.3f, FirstStood.yaw);
            bool there = Laid && Physics.Raycast(stand + Vector3.up, Vector3.down, 2f);
            stood = there ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        footing.Begins(Begins);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW standing {0:0.0} s after it was asked, {1:0.0} s from the game's start", GameClock.RealFrameTime - from, GameClock.RealSeconds));
        Arriving = false;
    }

    void Footing()
    {
        var s = Crews.Here;
        if (s == null || !Laid || Arriving || !Within(s.transform.position) || DarkWalk.At(s.transform.position) || HillInWorld.OutOfDoors(s.transform.position) || s.Deck != null) return;
        var at = s.transform.position - Middle;
        if (!footing.SetsBack(at, Physics.Raycast(s.transform.position + Vector3.up * 0.3f, Vector3.down, OnIt))) return;
        s.Strand(Middle + footing.Last + Vector3.up * 0.1f, s.Yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOLLOW set back from the water at {0:0.0} {1:0.0} {2:0.0}", at.x, at.y, at.z));
    }

    void Update()
    {
        using var cost = Cost.Of("HollowInWorld.Update");
        var eye = Camera.main;
        if (eye == null) return;
        var at = eye.transform.position;
        if (!near.Step(Middle, at, reading.awaited || Arriving || WaysInWorld.Going))
        {
            if (reading.opening != null) LetGo();
            return;
        }
        if (reading.opening == null) Reads();
        if (!reading.opening.IsCompleted) return;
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
        city = reading.opening.Result.city;
        Debug.Log("HOLLOW read: " + city.took);
        laidFrom = GameClock.RealFrameTime;
        ladders = city.ladders.ConvertAll(l => new ClimbLine(l.foot + Middle, l.head + Middle, l.faces, l.wide, l.before + Middle, l.past + Middle));
        var box = city.box;
        dark = DarkPlaces.Give(this, () => box, p => p - Middle, HollowLaying.Beam);
        if (dark != null) (dark.opensTo, dark.lampsWeigh, dark.sunWeighs, dark.blackness) = (HollowLaying.EyeOpensTo, HollowLaying.LampsWeigh, HollowLaying.SunWeighs, HollowLaying.Blackness);
        if (dark != null && WaysInWorld.On) dark.owns = p => !DarkWalk.At(p);
        laid = new GameObject("Laid").AddComponent<HollowLaid>();
        laid.transform.SetParent(transform, false);
        laying = laid.Laying(city, reading.opening.Result.folk, eye, reading.opening.Result.told?.ids).GetEnumerator();
        if (ChairInPlay.On) Chair();
        heard = HollowHeard.Of(Middle, () => Hour, () => sunIn, () => sunAt);
    }

    void Chair()
    {
        chair = ChairInPlay.Begin(transform, chairTold, BroughtInPlay.Kept(ChairInPlay.Kept));
        dark.thrown = () => ChairHour.Thrown(chair.Seconds);
    }

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("HollowInWorld.Lay", Arriving ? HurriesMs : 0.0, layTill ??= LayTill);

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
            if (reading.opening.Result is { told: { } told } o) TownTalkInPlay.Begin(transform, told, o.talk, () => laid != null ? laid.About : null, () => StartPlace.FairHeld ? TalkSign.Fair : null);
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
        laid.At(reading.opening.Result.told is { } told ? told.day.PartAt(hour) : (int)HollowLaying.FolkAt(hour));
        laid.LakeInSight(city.lake == null || city.lake.From(eye) || WaysInWorld.LakeSeen);
        var sun = RenderSettings.sun;
        var toSun = dark?.thrown?.Invoke() is { } falls ? falls.toSun : sun != null ? -sun.transform.forward : Vector3.up;
        sunIn = dark != null ? dark.beam.Open(toSun) : 0f;
        sunAt = sunIn > 0f ? dark.beam.Spot(toSun, HollowPlan.MarketHigh) : null;
        var torch = DarkPlaces.Now.shadowed >= 0 ? DarkPlaces.Now.torch : Vector4.zero;
        laid.Shades(sunAt, torch - new Vector4(Middle.x, Middle.y, Middle.z) * (torch.w > 0f ? 1f : 0f));
        if (Mathf.Abs(now - burns) < 0.01f) return;
        burns = now;
        CanopyLight.Burn(burns, 0f, Color.black, 0f);
        WaysInWorld.Burn(burns);
        for (int g = 1; dark != null && g < dark.groups.Length; g++) dark.Burns(g, burns);
    }
}
