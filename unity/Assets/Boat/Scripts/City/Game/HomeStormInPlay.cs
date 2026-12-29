using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The great storm over home in the sailing world (S10, behind -storm-over-home with the made village; off, nothing here is made). Once the pace's storm is begun (RuiningStorm; the song begins it, or the Debug page's rows, or the switch's own number) the machine that decides times its signs to an afternoon, the ruin is worked out on a worker (StormOverHome) and shown by HomeStormShown; the fire, the hearths, home's birds, the wind on somebody's feet, the sea over the ground and where the storm's takings wake are all read from it by whoever asks. What it left is the village's own line of text, kept in the save and told to the others (RuinKept): the storm itself is the pace's and goes with it. Take the storm away again and home is as it was.
public sealed class HomeStormInPlay : MonoBehaviour
{
    public const int MorningRow = 418, BeginsRow = 419;
    public const float TellsEvery = 5f, LooksEvery = 5f, JustBegun = 8f, ComeDownIn = 170f;

    public static HomeStormInPlay Instance { get; private set; }

    public StormOverHome Storm { get; private set; }

    HomeStormShown shown;
    Task<StormOverHome> making;
    string text, arrived;
    bool timed;
    float day, nextTell;
    int seed, sheltered;
    RuiningStorm.Now blowing;
    double blowingAt = double.NaN;
    readonly List<HeardThing> heard = new();
    float heardTo = float.PositiveInfinity;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!StormOverHome.On || !HomeVillageLaid.Made || Instance != null || Islands.Instance == null) return;
        Instance = new GameObject("The great storm over home").AddComponent<HomeStormInPlay>();
        DontDestroyOnLoad(Instance.gameObject);
        MenuRows.Place(BeginsRow, false, add => add("The great storm: its signs begin", () => TheSignsBegin()));
        MenuRows.Place(MorningRow, false, add =>
        {
            add("The great storm: strikes in 5 minutes", () => StrikesIn(5f));
            add("The great storm: the morning after", TheMorningAfter);
        });
    }

    void Awake()
    {
        seed = Islands.Instance.seed;
        RuinKept.Text = () => Storm != null && Since >= 0f ? Storm.ruin.Text : text ?? "";
        RuinKept.Told += Arrived;
        VillagePeople.Storm = () => Storm;
        Village.FireBurns = lit => Storm == null ? lit ? 1f : 0f : Storm.Fire(Since, 0f, Pace.Settings.DaySeconds, lit);
        Village.HearthBurns = at => Storm == null || Storm.HearthBurns(InWorld(at), Since);
        RuinKept.BirdsHome = (roost, clock) => (World.Of(roost) - IslandPlan.Home(seed).centre).magnitude < IslandPlan.Home(seed).half * 1.5f ? RuiningStorm.BirdsHome(Pace.Settings, clock) : 1f;
        RuinKept.Blows = at => Storm == null || (at - Storm.plan.site.middle).magnitude > IslandPlan.Home(seed).half * 1.5f ? Vector2.zero : Storm.Blows(at, Blowing());
        RuinKept.SeaOver = at => Storm == null ? 0f : Storm.SeaOver(at, Since);
        Sounds.Stills(Stillness);
        RuinKept.ComesTo = () => Storm == null ? null : (InScene(Storm.UnderTheHill.at), Storm.UnderTheHill.facing);
    }

    void Start()
    {
        int at = System.Array.IndexOf(CommandLine.Given, StormOverHome.Flag);
        if (at >= 0 && at + 1 < CommandLine.Given.Length && float.TryParse(CommandLine.Given[at + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float minutes) && Shared.Keeper) StrikesIn(minutes);
    }

    void OnDestroy()
    {
        RuinKept.Told -= Arrived;
        VillagePeople.Storm = null;
        Village.FireBurns = null;
        Village.HearthBurns = null;
        RuinKept.BirdsHome = null;
        RuinKept.Blows = null;
        RuinKept.SeaOver = null;
        RuinKept.ComesTo = null;
        Sounds.StillsNoMore(Stillness);
        if (Instance == this) Instance = null;
    }

    float Stillness() => Storm == null ? 0f : HomeRuinHeard.Still(Since - Storm.ruin.storm.Over, Storm.ruin.storm.shape.Blow(Since) * Storm.ruin.storm.wind);

    static float Since => RuiningStorm.Since(Pace.Settings, GameClock.World);

    static Vector2 InWorld(Vector3 at) => World.Of(new Vector2(at.x, at.z));

    Vector3 InScene(Vector2 at)
    {
        var p = World.InScene(at);
        return new Vector3(p.x, Storm.plan.Ground(at) + 0.05f, p.y);
    }

    RuiningStorm.Now Blowing()
    {
        double now = GameClock.World;
        if (now == blowingAt) return blowing;
        blowingAt = now;
        return blowing = RuiningStorm.At(seed, Pace.Settings.Weather(now), Pace.Settings, RuiningStorm.Village(seed));
    }

    void Arrived(string said) => arrived = said;

    public static void StrikesIn(float minutes)
    {
        var pace = TheSignsBegin();
        GameClock.MoveWorldTo(RuiningStorm.OverheadAt(pace) - minutes * 60.0);
    }

    static PaceSettings TheSignsBegin()
    {
        var pace = StormOverHome.Timed(RuiningStorm.BeginAfterAny(Islands.Instance.seed, RuiningStorm.Without(Pace.Settings), GameClock.World), RuiningStorm.Village(Islands.Instance.seed));
        Instance?.Again();
        Pace.Use(pace);
        return pace;
    }

    public static void TheMorningAfter()
    {
        StrikesIn(-(RuiningStorm.Over(Pace.Settings) + HomeVillageRuin.SeaFalls + ComeDownIn) / 60f);
    }

    void Again()
    {
        text = null;
        timed = true;
        Storm = null;
        making = null;
        day = 0f;
        if (shown != null) shown.GoneAgain();
        shown = null;
    }

    void Update()
    {
        using var cost = Cost.Of("HomeStormInPlay.Update");
        if (Islands.Instance == null) return;
        var pace = Pace.Settings;
        if (seed != Islands.Instance.seed || !RuiningStorm.Begun(pace) || day != 0f && day != pace[RuiningStorm.RuinDay])
        {
            if (Storm != null || making != null || shown != null) Again();
            timed = false;
            seed = Islands.Instance.seed;
        }
        Reads();
        if (!RuiningStorm.Begun(pace)) return;
        if (!timed && Shared.Keeper)
        {
            timed = true;
            if (GameClock.World - RuiningStorm.BegunAt(pace) < JustBegun && pace[RuiningStorm.RuinSignDays] == RuiningStorm.RuinSignDays.byDefault)
            {
                pace = StormOverHome.Timed(pace, RuiningStorm.Village(seed));
                Pace.Use(pace);
            }
        }
        if (Storm != null && making == null && Since < Storm.LeavesFrom - StormOverHome.OutBefore && SingersShown.Sheltered.Count != sheltered) Storm = null;
        if (Storm == null && making == null)
        {
            day = pace[RuiningStorm.RuinDay];
            int world = seed;
            string said = text;
            var guests = SingersShown.Sheltered;
            sheltered = guests.Count;
            making = LowWork.OutOfSight(() => StormOverHome.Of(world, pace, said, guests));
        }
        if (making is { IsCompleted: true })
        {
            if (making.IsFaulted)
            {
                Debug.LogException(making.Exception);
                enabled = false;
                return;
            }
            Storm = making.Result;
            making = null;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "STORM over home: strikes in {0:0.0} min, leaves {1}, its people go up {2:0.0} min before", -Since / 60f, Storm.ruin.Text, -Storm.LeavesFrom / 60f));
        }
        if (Storm == null) return;
        if (shown == null && Village.Instance != null && Village.Instance.transform.Find("Home village") != null) shown = HomeStormShown.Of(Village.Instance, Storm);
        if (shown != null) shown.At(Since);
        Hear(Since);
        if (!Shared.Keeper || !Shared.Together || Since < 0f || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsEvery);
        Shared.Send.RuinText(Storm.ruin.Text);
    }

    void Hear(float since)
    {
        float from = heardTo;
        heardTo = since;
        if (Camera.main is not { } eye) return;
        HomeRuinHeard.Between(Storm.ruin, from, since, heard);
        var origin = World.InScene(Vector2.zero);
        HeardHere.Play(heard, new Vector3(origin.x, 0f, origin.y), eye.transform.position);
    }

    void Reads()
    {
        if (RuinKept.Loaded != null)
        {
            string loaded = RuinKept.Loaded;
            RuinKept.Loaded = null;
            Again();
            text = loaded.Length > 0 ? loaded : null;
        }
        if (arrived == null) return;
        string said = arrived;
        arrived = null;
        if (Shared.Keeper || Storm != null && Storm.ruin.Text == said) return;
        if (Storm == null && making != null && text == said) return;
        Again();
        text = said;
    }
}
