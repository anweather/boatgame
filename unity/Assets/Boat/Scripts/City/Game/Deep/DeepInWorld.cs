using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The city under the sea in the played world (-the-deep; without it nothing here runs, brief 361): read from its file beside the game (DeepKept, Towns/the-deep.town, written by the core's deep-keep) on the workers before the scene loads, laid in open water a few milliseconds a frame, its water, its people and one's own body there; with -the-deep-start the game opens with one's head out of the water in the bell that hangs over it, and the menu has a row that brings one there. Nothing of it is on the voyage's map.
public sealed class DeepInWorld : MonoBehaviour
{
    public const string Flag = StartPlace.Deep, StartFlag = StartPlace.DeepFlag, Kept = "the-deep.town";
    public const int Rows = 152;
    public const float LaysMs = 3f, HurriesMs = 20f, WaitsFor = 90f, EyeHigh = 1.62f;
    public static readonly Vector3 Bell = new(27.5f, -10.9f, 9.6f), Ship = new(-1f, 11f, 3.5f), Seat = new(0f, 0.72f, 0f);

    public static DeepInWorld Instance { get; private set; }

    public static bool Asked => CommandLine.Has(Flag);

    static readonly List<DeepExtra> Nothing = new();
    static Task<DeepOpened> opening;
    static Task<DeepFolkKept> gathering;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    DeepOpened opened;
    DeepSwum body;
    DeepShown shown;
    DeepGrown grown;
    DeepFolk folk;
    DeepFolkShown people;
    DeepHeld held;
    DeepMet met;
    DeepWaterShown water;
    IEnumerator<int> laying;
    float began;

    public bool Laid => laying == null && shown != null && shown.Done;
    public DeepSwum Body => body;
    public DeepKept Place => opened.kept;
    public DeepTurned Lies => new(transform.position);

    static Vector3 BellAt => new(Bell.x, Bell.y, DeepRock.Edge(Bell.x) + Bell.z);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        opening = null;
        gathering = null;
        if (!Asked) return;
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", TownInWorld.KeptIn, Kept));
        if (!File.Exists(file))
        {
            Debug.LogError($"DEEP no file {file}: node tools/make/deep.mjs file writes it");
            return;
        }
        string people = Path.Combine(Path.GetDirectoryName(file), DeepFolkKept.File_);
        if (File.Exists(people)) gathering = LowWork.Run(() => DeepFolkKept.Read(people));
        else Debug.LogError($"DEEP nobody lives there, no file {people}: node tools/make/deep.mjs file writes it");
        opening = LowWork.Run(() => new DeepOpened(DeepKept.Read(file, () => GameClock.WorkerSeconds)));
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && LandCrew.Mine != null) add("Go to the city under the sea", () => Instance.StartCoroutine(Instance.ToTheBell()));
        });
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
        if (SwumPlace.Now == body) SwumPlace.Now = null;
        grown?.Gone();
        people?.Gone();
    }

    IEnumerator Start()
    {
        while (LandCrew.Mine == null || !SeaInScene.Handed.Here) yield return null;
        if (CommandLine.Has(StartFlag)) yield return ToTheBell();
    }

    public IEnumerator ToTheBell()
    {
        float from = GameClock.RealFrameTime;
        var stand = Lies.World(BellAt + Seat) - Vector3.up * EyeHigh;
        do
        {
            LandCrew.Mine.Strand(stand, 0f);
            yield return null;
        }
        while (!Laid && GameClock.RealFrameTime - from < WaitsFor);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "DEEP in the bell {0:0.0} s after it was asked", GameClock.RealFrameTime - from));
    }

    void Opens()
    {
        opened = opening.Result;
        opened.kept.solid.hanging = true;
        opened.kept.solid.hangs = BellAt;
        opened.kept.solid.bells = WithTheBell(opened.kept.solid.bells);
        body = new DeepSwum(opened.kept.solid, transform.position);
        SwumPlace.Now = body;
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

    static DeepAir[] WithTheBell(DeepAir[] bells)
    {
        var all = new List<DeepAir>(bells) { new() { at = BellAt + Vector3.up * 0.22f, wide = 1.32f, high = 2.5f, sits = 0.82f } };
        return all.ToArray();
    }

    T Part<T>(string called) where T : MonoBehaviour
    {
        var part = new GameObject(called).AddComponent<T>();
        part.transform.SetParent(transform, false);
        return part;
    }

    IEnumerable<int> Lays()
    {
        foreach (int _ in shown.Laying(opened, BellAt, BellAt + Ship, BellAt)) yield return 1;
        foreach (int _ in grown.Laying(opened, transform, gameObject.layer)) yield return 2;
        if (gathering == null) yield break;
        var kept = gathering.Result;
        var some = new DeepFolkShown(kept, opened.kept, gameObject.layer);
        foreach (int _ in some.Laying()) yield return 3;
        (held, folk, people) = (new DeepHeld(kept, opened.kept), new DeepFolk(kept, opened.kept.solid), some);
    }

    void Update()
    {
        using var cost = Cost.Of("DeepInWorld.Update");
        if (opened == null)
        {
            if (!opening.IsCompleted || gathering != null && !gathering.IsCompleted) return;
            Opens();
        }
        if (laying != null) Lay();
    }

    void Lay()
    {
        double until = GameClock.WorkerSeconds + (CommandLine.Has(StartFlag) ? HurriesMs : LaysMs) * 0.001;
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
        var eye = Lies.Own(cam.transform.position);
        float hour = theSky.Here ? theSky.Hour : 12f;
        water.Shows(cam, hour);
        bool near = DeepPicked.Off(eye, DeepRock.Lo, new Vector3(DeepRock.Hi.x, 0f, DeepRock.Hi.z)) < DeepPicked.Far;
        shown.gameObject.SetActive(near);
        if (!near) return;
        shown.Picks(eye);
        met.Round(eye);
        if (!Laid) return;
        if (people != null) Peopled(cam, eye, DeepHours.OfTheClock(hour));
        grown.Draw(cam, eye, held?.all ?? Nothing);
    }

    void Peopled(Camera cam, Vector3 eye, float h)
    {
        folk.Goes(GameClock.Time, GameClock.StepAtMost(0.1f), h, eye, DeepTurned.Way(cam.transform.forward));
        Leads();
        people.Draw(cam, eye, Lies, folk.about);
        held.Of(folk.about);
        DeepFishes.All(held, folk.Pens, GameClock.Time, h, eye);
    }

    void Leads()
    {
        var hand = body.Rescue;
        if (hand == null) return;
        var beside = Vector3.Lerp(hand.from, hand.eye + hand.way * 0.76f + new Vector3(hand.way.z, 0f, -hand.way.x).normalized * 0.42f - Vector3.up * 0.33f, hand.Near);
        folk.Helps(beside, hand.way, hand.Holds, hand.eye, GameClock.StepAtMost(0.1f));
    }
}
