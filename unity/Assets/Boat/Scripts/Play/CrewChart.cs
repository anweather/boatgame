using UnityEngine;

// The crew's chart in play (H11, H12; GLOSSARY: chart): one Chart for the crew, kept by the host (or a lone player) and fed by every player in the game about once a second: each one's eyes look (how far the air lets an island's top be noticed, Air.ReachIn by the humidity here times ln 5, and no further than the fog lets one see), the boat they are aboard has sailed there, a first step ashore lands, walking on an island walks it, and coming within the home village visits it; the crew's slowest boat afloat (the raft, a canoe, the ship: BoatPace, the boats' own data) ties the cord. Its text (ChartSaved) goes to the crew when it changes, at most every SendsEvery, and again every ResendsEvery for one who joins; a crew member's copy is that text read back. Saved with the game (SaveGame.chart). Redrawn raises the sheet's re-inking (ChartSheet).
public class CrewChart : MonoBehaviour
{
    public const int ChartRows = 900;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(ChartRows, true, add =>
    {
        var chart = Instance;
        if (chart == null || !Shared.Keeper) return;
        bool whole = chart.Chart.settings.wholeChartUnlocked;
        add(whole ? "The chart as found" : "The whole chart", () => chart.Unlock(!whole));
    });

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float LooksEvery = 1f, SendsEvery = 2f, ResendsEvery = 10f, AshoreOver = CrewChartFeed.AshoreOver;

    public static CrewChart Instance { get; private set; }

    public Chart Chart { get; private set; }
    public int Changes { get; private set; }
    public int Redraws { get; private set; }
    public string Text { get; private set; } = "";

    readonly CrewChartFeed feed = new();
    float nextLook, nextSend, nextResend;
    bool toWrite;
    readonly System.Text.StringBuilder written = new();
    char[] room;
    string sent = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Make()
    {
        if (Instance != null) return;
        PlacesTold.NameOf = at => Instance != null && Instance.Chart != null ? ChartNames.Of(Instance.Chart.worldSeed, Chart.KeyOf(at)) : null;
        PlacesTold.Named = (at, name) =>
        {
            if (Shared.Keeper && Instance != null && Instance.Chart != null) Instance.Chart.NameLearned(at, name);
        };
        var go = new GameObject("Crew chart");
        go.AddComponent<CrewChart>();
        go.AddComponent<ChartSheet>();
    }

    int Seed => Islands.Instance != null ? Islands.Instance.seed : 1;

    void OnEnable()
    {
        Instance = this;
        Fresh();
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void Fresh()
    {
        if (Chart != null) Chart.Redrawn -= OnRedrawn;
        Chart = new Chart(Seed);
        Chart.Redrawn += OnRedrawn;
        Text = ChartSaved.Write(Chart);
        Changes++;
    }

    void OnRedrawn(ChartRedraw r)
    {
        Redraws++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CHART redrawn ({0} in all)", Redraws));
    }

    public static string SaveText() => Instance != null ? ChartSaved.Write(Instance.Chart) : "";

    public static void Load(string text)
    {
        if (Instance == null) return;
        Instance.Take(text, true);
    }

    public void Take(string text, bool said)
    {
        var read = ChartSaved.Parse(text, Seed, Chart != null ? Chart.settings : null, out var chart);
        if (chart == null)
        {
            if (said) Debug.Log("CHART not read (" + read + "): a new chart");
            Fresh();
            return;
        }
        if (Chart != null) Chart.Redrawn -= OnRedrawn;
        Chart = chart;
        Chart.Redrawn += OnRedrawn;
        Text = ChartSaved.Write(Chart);
        Changes++;
        if (said) Debug.Log("CHART loaded (" + read + "), " + Chart.islands.Count + " islands");
    }

    void Update()
    {
        using var cost = Cost.Of("CrewChart.Update");
        if (Chart == null) return;
        Chart.Advance(GameClock.Step);
        if (!Shared.Keeper) return;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            if (toWrite) Write();
            Feed();
            toWrite = true;
        }
        else if (toWrite)
        {
            toWrite = false;
            Write();
        }
        if (Shared.Together && Shared.Joined && (Text != sent && GameClock.Reached(nextSend) || GameClock.Reached(nextResend)))
        {
            nextSend = GameClock.Next(SendsEvery);
            nextResend = GameClock.Next(ResendsEvery);
            sent = Text;
            Shared.Send.ChartText(Text);
        }
    }

    void Feed()
    {
        using var cost = Cost.Of("CrewChart.Feed");
        var sea = theSea;
        float level = sea.Here ? sea.Level : 0f;
        float see = SeeMetres();
        var me = Sailor.Mine;
        if (me != null && Camera.main != null) Deeds(Shared.Me, Camera.main.transform.position, me.transform.position, me.boat != null, me.Swimming, level, see);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Deeds(c.Who, c.Eyes, c.Feet, c.Deck != null, c.InWater, level, see);
        Chart.Fleet(Slowest());
    }

    void Write()
    {
        using var cost = Cost.Of("CrewChart.Write");
        ChartSaved.Into(Chart, written);
        if (!ChartSaved.Same(written, Text, ref room))
        {
            Text = written.ToString();
            Changes++;
        }
    }

    public static AskBoat Slowest()
    {
        AskBoat? slowest = null;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || !b.gameObject.activeInHierarchy) continue;
            slowest = CrewChartFeed.Slower(slowest, CrewChartFeed.KindOf(b.design));
        }
        return slowest ?? AskBoat.Raft;
    }

    float SeeMetres()
    {
        var sky = theSky.InScene;
        float humidity = sky != null ? sky.Here.humidity : 0.5f;
        return CrewChartFeed.SeeMetres(sky != null, humidity, sky != null ? sky.SeeHere : 0f);
    }

    void Deeds(int who, Vector3 eye, Vector3 feet, bool aboard, bool inWater, float level, float see)
    {
        var at = CrewChartFeed.Flat(feet);
        Chart.Look(CrewChartFeed.Flat(eye), CrewChartFeed.LooksFrom(eye.y, level), see);
        if (aboard) Chart.Sailed(at);
        bool ashore = CrewChartFeed.Ashore(aboard, inWater, feet.y, level);
        if (ashore)
        {
            if (feed.Landed(who)) Chart.Landed(at);
            Chart.Walked(at, feet.y - level);
            var village = Village.Instance;
            var plan = IslandPlan.Home(Seed);
            if (CrewChartFeed.InVillage(plan, village != null, at))
            {
                var middle = CrewChartFeed.VillageAt(plan);
                Chart.Visited(new ChartPlace { key = 1, x = middle.x, y = middle.y, city = false });
            }
        }
        feed.Was(who, ashore);
    }

    public void Unlock(bool on)
    {
        Chart.settings.wholeChartUnlocked = on;
        Changes++;
        Debug.Log("CHART the whole chart " + (on ? "unlocked" : "locked again"));
    }
}
