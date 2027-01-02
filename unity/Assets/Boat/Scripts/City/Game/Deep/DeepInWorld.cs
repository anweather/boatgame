using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The city under the sea in the played world (-the-deep; without it nothing here runs, brief 361): read from its file beside the game (DeepKept, Towns/the-deep.town, written by the core's deep-keep) on the workers, laid in open water a few milliseconds a frame once somebody comes near and given back once everybody is far (CityNear), its water, its people and one's own body there; with -the-deep-start the game opens with one's head out of the water in the bell that hangs over it, and the menu has a row that brings one there. Nothing of it is on the voyage's map.
public sealed class DeepInWorld : MonoBehaviour
{
    public const string Flag = StartPlace.Deep, StartFlag = StartPlace.DeepFlag, Kept = "the-deep.town";
    public const int Rows = 152;
    public const float HurriesMs = 20f, WaitsFor = 90f, EyeHigh = 1.62f, StormMoves = 0.35f;
    public static readonly Vector3 Seat = new(0f, 0.72f, 0f);

    public static DeepInWorld Instance { get; private set; }

    public static bool Asked => CommandLine.Has(Flag);

    static readonly List<DeepExtra> Nothing = new();
    sealed class Reading
    {
        public string file, people;
        public Task<DeepOpened> opening;
        public Task<DeepFolkKept> gathering;
    }

    static readonly Reading reading = new();

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    DeepOpened opened;
    DeepSwum body;
    DeepBellShared bell;
    DeepShown shown;
    DeepGrown grown;
    DeepFolk folk;
    DeepFolkShown people;
    DeepHeld held;
    DeepMet met;
    DeepWaterShown water;
    IEnumerator<int> laying;
    readonly CityNear near = new();
    bool awaited = CommandLine.Has(StartFlag);
    string thirdTold;
    float began;
    TownHeard heard;

    public bool Laid => laying == null && shown != null && shown.Done;
    public DeepSwum Body => body;
    public DeepKept Place => opened.kept;
    public DeepTurned Lies => new(transform.position);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        (reading.opening, reading.gathering, reading.file) = (null, null, null);
        if (!Asked) return;
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, Kept));
        if (!File.Exists(file))
        {
            Debug.LogError($"DEEP no file {file}: node tools/make/deep.mjs file writes it");
            return;
        }
        string people = Path.Combine(Path.GetDirectoryName(file), DeepFolkKept.File_);
        reading.people = File.Exists(people) ? people : null;
        if (reading.people == null) Debug.LogError($"DEEP nobody lives there, no file {people}: node tools/make/deep.mjs file writes it");
        reading.file = file;
        if (CommandLine.Has(StartFlag)) Reads();
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && Crews.Here != null) add("Go to the city under the sea", () => Instance.StartCoroutine(Instance.ToTheBell()));
        });
    }

    static void Reads()
    {
        var (file, people, third) = (reading.file, reading.people, ThirdInPlay.On);
        if (people != null) reading.gathering = LowWork.Run(() => DeepFolkKept.Read(people));
        reading.opening = LowWork.Run(() =>
        {
            var read = new DeepOpened(DeepKept.Read(file, () => GameClock.WorkerSeconds));
            if (third) read.shapes.AddRange(ThirdShapes.All());
            return read;
        });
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
        var go = new GameObject("The city under the sea");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<DeepInWorld>();
    }

    void Awake()
    {
        Instance = this;
        var sea = SeaInScene.Handed;
        transform.SetPositionAndRotation(DeepSpot.Of(sea.Seed) + Vector3.up * sea.Level, Quaternion.Euler(0f, DeepTurned.Half, 0f));
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        GivesBack();
    }

    void GivesBack()
    {
        if (SwumPlace.Now == body) SwumPlace.Now = null;
        TownInEarshot.Gone(heard);
        bell?.Gone();
        grown?.Gone();
        people?.Gone();
        foreach (Transform part in transform) Destroy(part.gameObject);
        (opened, body, shown, met, water, grown, people, folk, held, laying, heard) = (null, null, null, null, null, null, null, null, null, null, null);
        (reading.opening, reading.gathering) = (null, null);
    }

    void LetGo()
    {
        if (folk?.third != null) thirdTold = folk.third.kept.Text();
        GivesBack();
        Debug.Log("DEEP let go: everybody is far from it");
    }

    IEnumerator Start()
    {
        while (Crews.Here == null || !SeaInScene.Handed.Here) yield return null;
        if (!CommandLine.Has(StartFlag)) yield break;
        yield return ToTheBell();
        if (ThirdInPlay.BeginsThere && Crews.Here is { } me) ThirdInPlay.ToTheChild(me, Lies);
    }

    public IEnumerator ToTheBell()
    {
        float from = GameClock.RealFrameTime;
        awaited = true;
        do
        {
            if (!Shared.Crew) body?.ride.FromTheTop();
            var hangs = Shared.Crew && body != null ? body.ride.at : new Vector3(DeepRide.Over, DeepRide.Above, DeepRock.Edge(DeepRide.Over) + DeepRide.Out);
            Crews.Here.Strand(Lies.World(hangs + Seat) - Vector3.up * EyeHigh, 0f);
            yield return null;
        }
        while (!Laid && GameClock.RealFrameTime - from < WaitsFor);
        awaited = false;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "DEEP in the bell {0:0.0} s after it was asked", GameClock.RealFrameTime - from));
    }

    void Opens()
    {
        opened = reading.opening.Result;
        body = new DeepSwum(opened.kept.solid, transform.position);
        SwumPlace.Now = body;
        bell = new DeepBellShared(body);
        heard = DeepHeard.Of(body, transform.position);
        shown = Part<DeepShown>("Rock and houses");
        met = Part<DeepMet>("Solids");
        met.Begin(opened);
        water = Part<DeepWaterShown>("Water");
        water.Begin(opened.kept, body);
        grown = new DeepGrown(opened.kept);
        began = GameClock.RealFrameTime;
        laying = Lays().GetEnumerator();
        Debug.Log("DEEP read: " + opened.kept.took);
    }

    T Part<T>(string called) where T : MonoBehaviour
    {
        var part = new GameObject(called).AddComponent<T>();
        part.transform.SetParent(transform, false);
        return part;
    }

    IEnumerable<int> Lays()
    {
        foreach (int _ in shown.Laying(opened, body.ride.at, DeepRide.Ship)) yield return 1;
        foreach (int _ in grown.Laying(opened, transform, gameObject.layer)) yield return 2;
        if (reading.gathering == null) yield break;
        var kept = reading.gathering.Result;
        var some = new DeepFolkShown(kept, opened.kept, gameObject.layer, ThirdInPlay.On);
        people = some;
        foreach (int _ in some.Laying()) yield return 3;
        (held, folk) = (new DeepHeld(kept, opened.kept), new DeepFolk(kept, opened.kept.solid));
        if (!ThirdInPlay.On) yield break;
        folk.third = ThirdInPlay.Begin(this, kept).Folk;
        if (thirdTold != null) folk.third.kept.Read(thirdTold);
    }

    void Update()
    {
        using var cost = Cost.Of("DeepInWorld.Update");
        var cam = Camera.main;
        if (cam == null) return;
        if (!near.Step(transform.position, cam.transform.position, awaited))
        {
            if (reading.opening != null) LetGo();
            return;
        }
        if (opened == null)
        {
            if (reading.opening == null) Reads();
            if (!reading.opening.IsCompleted || reading.gathering != null && !reading.gathering.IsCompleted) return;
            Opens();
        }
        if (laying != null) Lay();
    }

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("DeepInWorld.Lay", awaited ? HurriesMs : 0.0, layTill ??= LayTill);

    void LayTill(double until)
    {
        while (GameClock.WorkerSeconds < until)
        {
            if (laying.MoveNext()) continue;
            laying = null;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "DEEP laid in {0:0.0} s", GameClock.RealFrameTime - began));
            return;
        }
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("DeepInWorld.LateUpdate");
        var cam = Camera.main;
        if (cam == null || opened == null) return;
        bell.Step(GameClock.StepAtMost(0.05f));
        var eye = Lies.Own(cam.transform.position);
        float hour = theSky.Here ? theSky.Hour : 12f;
        water.Shows(cam, hour);
        shown.Rides(body.ride.at);
        bool close = DeepPicked.Off(eye, DeepRock.Lo, new Vector3(DeepRock.Hi.x, 0f, DeepRock.Hi.z)) < DeepPicked.Far;
        shown.gameObject.SetActive(close);
        if (!close) return;
        shown.Picks(eye);
        met.Round(eye);
        if (!Laid) return;
        if (people != null) Peopled(cam, eye, DeepHours.OfTheClock(hour));
        grown.Draw(cam, eye, held?.all ?? Nothing);
    }

    void Peopled(Camera cam, Vector3 eye, float h)
    {
        var way = DeepTurned.Way(cam.transform.forward);
        if (TownTalkInPlay.On) folk.Raises(Crews.Here is { HandRaised: true }, (int)TalkSettings.Default.Day(GameClock.World), h, theSky.Here && theSky.StormAt(new Vector2(cam.transform.position.x, cam.transform.position.z)) > StormMoves, eye, way, GameClock.StepAtMost(0.1f));
        folk.Goes((float)GameClock.Now, GameClock.StepAtMost(0.1f), h, eye, way);
        if (body.Rescue != null) folk.Helps(body.Rescue, GameClock.StepAtMost(0.1f));
        people.Draw(cam, eye, Lies, folk.about);
        held.Of(folk.about);
        folk.third?.Things(held, eye);
        DeepFishes.All(held, folk.Pens, (float)GameClock.Now, h, eye);
    }
}
