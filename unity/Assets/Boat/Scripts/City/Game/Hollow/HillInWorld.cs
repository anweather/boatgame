using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// The sleeping hills in the played world (-sleeping-hill; without it nothing here runs and no island is other than it was): handed to the islands' world before anything asks where the city in the cave stands (HillsHanded), so that with -hollow or -hollow-ways the city and its ways lie in the greatest one; the menu's Debug rows go to its beach, its cove, the hole in its roof and the back; and as the eye goes in and out of the rock the world on the other side is not drawn (HollowOutside, ShutIn). `-sleeping-hill near` stands the greatest at its near place, `beach` begins the game on its beach, `near-beach` both.
public sealed class HillInWorld : MonoBehaviour
{
    public const string Flag = StartPlace.HillFlag;
    public const int Rows = 155;
    public const float WaitsFor = 240f, StandsFor = 0.6f;

    public static HillInWorld Instance { get; private set; }

    public static bool On => CommandLine.Has(Flag);

    public static bool Stands => HillsHanded.Now?.greatest != null;

    static StandingIsle isle => HillsHanded.Now?.greatest;

    static SleepingHill hill => HillsHanded.Now?.Greatest;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void HandIn()
    {
        ShutIn.Now = false;
        HillsHanded.Stop(IslandWorld.Current);
        if (!On) return;
        double began = GameClock.WorkerSeconds;
        var lines = SleepingHillPlace.All;
        if (CommandLine.After(Flag) is StartPlace.HillNear or StartPlace.HillNearBeach) lines = System.Array.ConvertAll(lines, l => l.key == SleepingHillPlace.TheCitys ? SleepingHillPlace.NearHome : l);
        var handed = HillsHanded.HandIn(IslandWorld.Current, lines, MadeIslandsSwitch.On(CommandLine.Given, Settings.MadeIslandsKept), Islands.FirstSeed);
        foreach (var stands in handed.In(Islands.FirstSeed))
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "SLEEPING HILL {0} at {1:0} {2:0}, {3:0.0} km from home", stands.key, stands.centre.x, stands.centre.y, World.Distance(stands.centre, World.HomeCentre) / 1000f));
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "SLEEPING HILL {0} hills placed in {1:0.00} s", handed.In(Islands.FirstSeed).Count, GameClock.WorkerSeconds - began));
        if (!Stands || !StartPlace.OnTheHillsBeach) return;
        StartPlace.Eye = isle.centre + SleepingHillStands.Beach(hill);
        StartPlace.FairHeld = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Menu()
    {
        if (!Stands) return;
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || LandCrew.Mine == null) return;
            void Row(string words, System.Func<SleepingHill, Vector2> where, float yaw) => add(words, () => Instance.StartCoroutine(Instance.Goes(where(hill), yaw)));
            Row("Go to the sleeping hill's beach", SleepingHillStands.Beach, SleepingHillStands.BeachYaw(hill));
            Row("Go to the sleeping hill's cove", _ => SleepingHillStands.Cove, SleepingHillStands.CoveYaw);
            Row("Go to the hole in the hill", _ => SleepingHillStands.Hole, SleepingHillStands.HoleYaw);
            Row("Go to the sleeping hill's back", SleepingHillStands.Back, 200f);
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!Stands) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || Islands.Instance == null) return;
        var go = new GameObject("The sleeping hill");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<HillInWorld>();
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        ShutIn.Now = false;
    }

    IEnumerator Start()
    {
        while (LandCrew.Mine == null) yield return null;
        if (!StartPlace.OnTheHillsBeach) yield break;
        yield return Goes(SleepingHillStands.Beach(hill), SleepingHillStands.BeachYaw(hill));
        StartPlace.Eye = null;
    }

    IEnumerator Goes(Vector2 onIsland, float yaw)
    {
        var stand = new Vector3(isle.centre.x + onIsland.x, Mathf.Max(0f, hill.Height(onIsland)) + 0.4f, isle.centre.y + onIsland.y);
        float from = GameClock.RealFrameTime, stood = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            LandCrew.Mine.Strand(stand, yaw);
            stood = Physics.Raycast(stand + Vector3.up * 2f, Vector3.down, 6f) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "SLEEPING HILL standing {0:0.0} s after it was asked", GameClock.RealFrameTime - from));
    }

    public static float GroundOver(Vector3 at) => hill == null ? float.MaxValue : hill.Height(new Vector2(World.Near(at.x, isle.centre.x) - isle.centre.x, at.z - isle.centre.y));

    public static System.Func<float, float, float> GroundInTheHall => hill is not { } h ? null : (x, z) => h.Height(HillCape.Hall + new Vector2(x, z));

    public static bool CitySeen(Vector3 at) => !Stands || HollowOutside.CitySeen(at - HollowLaying.Middle, GroundOver(at));

    public static bool OutOfDoors(Vector3 at) => Stands && !HollowOutside.Within(at - HollowLaying.Middle, GroundOver(at));

    void Update()
    {
        using var cost = Cost.Of("HillInWorld.Update");
        var eye = Camera.main;
        if (eye == null || !HollowInWorld.On) return;
        var at = eye.transform.position;
        ShutIn.Now = (at - HollowLaying.Middle).sqrMagnitude < SleepingHillStands.CavesReach * SleepingHillStands.CavesReach && HollowOutside.Shut(at - HollowLaying.Middle, GroundOver(at));
    }
}
