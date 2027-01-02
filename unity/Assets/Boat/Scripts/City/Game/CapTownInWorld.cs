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
    public const float HurriesMs = 28f, NearWithin = 420f, LitEvery = 0.12f, QuayYaw = 0f, RaftYaw = 301f;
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
            Sky.Waking = sky => QuayStart.Hold(sky, QuayStart.FairEvening);
        }
        string file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", KeptIn));
        making = File.Exists(file) ? Read(file) : LowWork.Run(() => new CapTownMade(() => GameClock.WorkerSeconds));
        if (StartsHere && File.Exists(file)) CapTownLaid.CookAhead(making.Result);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance != null && QuayStart.MayGo) add("Go to the town in the caps", () => Instance.StartCoroutine(Instance.ToTheQuay()));
        });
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
        if (Instance != null || GroundHere.Now == null) return;
        var go = new GameObject("The town in the caps");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<CapTownInWorld>();
    }

    void Awake()
    {
        Instance = this;
        Arriving = StartsHere;
        veil = new OpeningVeil(Arriving);
        transform.position = Corner;
        TownWalk.Here = InTown;
        TownWalk.Ground = at => CapTownGround.The.HeightAt(at.x - Corner.x, at.z - Corner.z);
    }

    static float LandBetween(Vector3 ear, Vector3 from) => InTown(ear) ? CapTownGround.The.LandBetween(ear - Corner, from - Corner, Sounds.ShelterStep) : 0f;

    OpeningVeil veil;

    void OnGUI()
    {
        using var cost = Cost.Of("CapTownInWorld.OnGUI");
        veil.Draw(Called);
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
        while (Crews.Here == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuayStart.QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        QuayStart.Moor(transform, QuayPost, RaftBerth, RaftYaw);
        if (theSky.Here) theSky.ShiftHour(QuayStart.HoursTo(hour, theSky.Hour));
    }

    static bool InTown(Vector3 at)
    {
        var from = at - Corner;
        return Instance != null && Instance.laid != null && from.x > 0f && from.z > 0f && from.x < CapLandingGround.Span && from.z < CapLandingGround.Span;
    }

    public IEnumerator ToTheQuay()
    {
        if (!QuayStart.Goes) yield break;
        yield return Standing();
        QuayStart.Moor(transform, QuayPost, RaftBerth, RaftYaw);
    }

    IEnumerator Standing()
    {
        Arriving = true;
        yield return QuayStart.Stand(Corner + QuayStand, QuayYaw, () => Laid, "CAP TOWN");
        Arriving = false;
    }

    const float Under = 1.2f, OnIt = 0.3f, Land = 0.6f, LooksEvery = 0.25f;
    Vector3 lastStood;
    float nextFooting;

    void Footing()
    {
        nextFooting = GameClock.Next(LooksEvery);
        var s = Crews.Here;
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
            if (b.plan.made is CapTownIsle) return b.Stands;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("CapTownInWorld.Update");
        veil.Step(Arriving);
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

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("CapTownInWorld.Lay", Arriving ? HurriesMs : 0.0, layTill ??= LayTill);

    void LayTill(double until)
    {
        frames++;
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
