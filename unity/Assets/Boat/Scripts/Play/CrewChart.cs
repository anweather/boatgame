using System.Collections.Generic;
using UnityEngine;

// The crew's chart in play (H11, H12; GLOSSARY: chart): one Chart for the crew, kept by the host (or a lone player) and fed by every player in the game about once a second: each one's eyes look (how far the air lets an island's top be noticed, Air.ReachIn by the humidity here times ln 5, and no further than the fog lets one see), the boat they are aboard has sailed there (a line on the chart each, or their own while aboard none, #1665), a first step ashore lands, walking on an island walks it, and coming within the home village visits it; the crew's slowest boat afloat (the raft, a canoe, the ship: BoatPace, the boats' own data) ties the cord. Its text (ChartSaved) is written when it is asked for and the chart has changed since (Changes: the chart's own Version, and what the companies say), and goes to the crew when it changes, at most every SendsEvery, and again every ResendsEvery for one who joins; a crew member's copy is that text read back. Saved with the game (SaveGame.chart); an older save's one track is given to the boat the crew was last on (GiveTheOldTrack). ArrowOf says whose way the arrow shows, HolderOf whose eyes the sheet is seen by. With -no-arrow-at-sea (#1670) every look goes by the crew's companies (ChartCrew), and what each knows follows the chart in its text; without it nothing of that is made. Redrawn raises the sheet's re-inking (ChartSheet). Whoever may not know of it reads the chart, and who holds it up, off ChartInPlay.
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
    public int Changes => before + Chart.Version;
    public int Redraws { get; private set; }

    readonly CrewChartFeed feed = new();
    readonly ChartCrew crew = KnownInSight.On ? new ChartCrew() : null;
    readonly List<CrewEye> eyes = new();
    float nextLook, nextSend, nextResend;
    bool toWrite, crewSpoke;
    int before, writtenAt = -1;
    string text = "";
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
        PlacesTold.Chart = new ChartHeld
        {
            seen = (at, what) =>
            {
                if (Shared.Keeper && Instance != null && Instance.Chart != null) Instance.Chart.SeenFrom(at, what);
            },
            nameKnown = at => Instance != null && Instance.Chart != null && Instance.Chart.learned.ContainsKey(Chart.KeyOf(at)),
            charted = AsItIsNow,
        };
        ChartInPlay.Here.Now = () => Instance != null ? Instance.Chart : null;
        ChartInPlay.Here.Held = Holding;
        ChartInPlay.Here.Asked = null;
        var go = new GameObject("Crew chart");
        go.AddComponent<CrewChart>();
        go.AddComponent<ChartSheet>();
    }

    static System.Func<Vector2, bool> AsItIsNow()
    {
        var has = new HashSet<long>();
        if (Instance != null && Instance.Chart != null)
        {
            has.UnionWith(Instance.Chart.islands.Keys);
            has.UnionWith(Instance.Chart.seen.Keys);
        }
        return at => has.Contains(Chart.KeyOf(at));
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
        Begin(new Chart(Seed));
        crew?.companies.Clear();
    }

    void Begin(Chart chart)
    {
        if (Chart != null)
        {
            Chart.Redrawn -= OnRedrawn;
            before += Chart.Version + 1;
        }
        Chart = chart;
        Chart.Redrawn += OnRedrawn;
    }

    public string Text
    {
        get
        {
            if (writtenAt == Changes) return text;
            writtenAt = Changes;
            Write();
            return text;
        }
    }

    public long FoundBy(string who) => crew?.Of(who)?.found ?? 0L;

    string Written()
    {
        written.Clear();
        Into(Chart, crew, written);
        return written.ToString();
    }

    static void Into(Chart chart, ChartCrew crew, System.Text.StringBuilder sb)
    {
        ChartSaved.Into(chart, sb);
        if (crew != null) ChartCrewSaved.Into(crew, sb);
    }

    void OnRedrawn(ChartRedraw r)
    {
        Redraws++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CHART redrawn ({0} in all)", Redraws));
    }

    public static string SaveText() => Instance != null ? Instance.Written() : "";

    public static string TextNow() => Instance == null ? "" : Instance.crew != null ? Instance.Written() : Instance.Text;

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
        Begin(chart);
        if (crew != null) ChartCrewSaved.Read(text, Chart, crew);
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
            CrewSpeaks();
            Feed();
            toWrite = crew != null;
        }
        else CrewSpeaks();
        if (Shared.Together && Shared.Joined && (GameClock.Reached(nextResend) || GameClock.Reached(nextSend) && Text != sent))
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
        if (me != null && Camera.main != null) Deeds(Shared.Me, OwnRafts.MyKey, Camera.main.transform.position, me.transform.position, me.boat, me.Swimming, level, see);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Deeds(c.Who, c.Key, c.Eyes, c.Feet, BoatOf(c), c.InWater, level, see);
        if (crew != null)
        {
            crew.Step(Chart, eyes, LooksEvery);
            eyes.Clear();
        }
        Chart.Fleet(Slowest());
        var things = LeadingMarks.On ? LooseThings.Instance : null;
        if (things != null) Leads(things.Leading());
    }

    readonly List<Vector2> stand = new();

    void Leads(List<LeadingLine> lines)
    {
        stand.Clear();
        if (Sailor.Mine != null) stand.Add(World.Of(CrewChartFeed.Flat(Sailor.Mine.transform.position)));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) stand.Add(World.Of(CrewChartFeed.Flat(c.Feet)));
        Chart.Leads(lines, stand, LeadingMarks.FoundWithin);
    }

    void Write()
    {
        using var cost = Cost.Of("CrewChart.Write");
        Into(Chart, crew, written);
        if (!ChartSaved.Same(written, text, ref room)) text = written.ToString();
    }

    void CrewSpeaks()
    {
        if (!toWrite) return;
        toWrite = false;
        bool speaks = ChartCrewSaved.Says(crew);
        if (!speaks && !crewSpoke) return;
        crewSpoke = speaks;
        string was = text;
        Write();
        if (ReferenceEquals(was, text)) return;
        before++;
        writtenAt = Changes;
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

    void Deeds(int who, string key, Vector3 eye, Vector3 feet, Boat on, bool inWater, float level, float see)
    {
        if (crew != null)
        {
            eyes.Add(Eye(who, key, eye, feet, on, inWater, level, see));
            return;
        }
        var at = CrewChartFeed.Flat(feet);
        Chart.Look(CrewChartFeed.Flat(eye), CrewChartFeed.LooksFrom(eye.y, level), see);
        bool aboard = on != null;
        if (aboard) Chart.Sailed(at, on.Root.name, CrewChartFeed.KindOf(on.Root.design));
        else Chart.Afoot(at, key);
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
            if (NewHomeKept.Where is { } moved && (at - moved.village).magnitude < CrewChartFeed.NewHomeRound) Chart.Visited(new ChartPlace { key = CrewChartFeed.NewHomeKey, x = Mathf.RoundToInt(moved.village.x), y = Mathf.RoundToInt(moved.village.y), city = false });
        }
        feed.Was(who, ashore);
    }

    CrewEye Eye(int who, string key, Vector3 eye, Vector3 feet, Boat on, bool inWater, float level, float see)
    {
        var at = CrewChartFeed.Flat(feet);
        var sky = theSky.InScene;
        bool ashore = CrewChartFeed.Ashore(on != null, inWater, feet.y, level);
        var e = new CrewEye
        {
            who = key,
            boat = on != null ? on.Root.name : null,
            kind = on != null ? CrewChartFeed.KindOf(on.Root.design) : AskBoat.Raft,
            at = at,
            eye = CrewChartFeed.Flat(eye),
            eyeHeight = CrewChartFeed.LooksFrom(eye.y, level),
            clear = see,
            height = feet.y - level,
            heading = on != null ? on.Root.transform.eulerAngles.y : 0f,
            hour = sky != null ? sky.HourAt(GameClock.World, at) : 12f,
            moon = sky != null ? sky.MoonLit * Mathf.Clamp01(sky.MoonDirection.y * 4f) : 0f,
            ashore = ashore,
            landed = ashore && feed.Landed(who),
            visits = ashore ? Visits(at) : null,
        };
        feed.Was(who, ashore);
        return e;
    }

    ChartPlace[] Visits(Vector2 at)
    {
        var places = new List<ChartPlace>();
        var plan = IslandPlan.Home(Seed);
        if (CrewChartFeed.InVillage(plan, Village.Instance != null, at))
        {
            var middle = CrewChartFeed.VillageAt(plan);
            places.Add(new ChartPlace { key = 1, x = middle.x, y = middle.y });
        }
        if (NewHomeKept.Where is { } moved && (at - moved.village).magnitude < CrewChartFeed.NewHomeRound) places.Add(new ChartPlace { key = CrewChartFeed.NewHomeKey, x = Mathf.RoundToInt(moved.village.x), y = Mathf.RoundToInt(moved.village.y) });
        return places.Count > 0 ? places.ToArray() : null;
    }

    static Boat BoatOf(IShared mate) => !mate.InWater && mate is IMate m ? m.OnBoat : null;

    static IEnumerable<(int who, Vector3 feet)> Holding()
    {
        if (Sailor.Mine is { ChartUp: true } me) yield return (Shared.Me, me.transform.position);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate { ChartUp: true }) yield return (c.Who, c.Feet);
    }

    static IMate MateHolding(out bool mine)
    {
        IMate holder = null;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate { ChartUp: true } mate) holder = mate;
        mine = CrewChartFeed.Holds(Sailor.Mine != null && Sailor.Mine.ChartUp, holder != null);
        return holder;
    }

    public string HolderOf()
    {
        var holder = MateHolding(out bool mine);
        return mine ? OwnRafts.MyKey : holder.Key;
    }

    public (string of, bool afoot) ArrowOf()
    {
        var me = Sailor.Mine;
        var holder = MateHolding(out bool mine);
        var on = mine ? me != null ? me.boat : null : BoatOf(holder);
        if (on != null) return (on.Root.name, false);
        return (mine ? OwnRafts.MyKey : holder.Key, true);
    }

    public static void GiveTheOldTrack()
    {
        var chart = Instance != null ? Instance.Chart : null;
        var old = chart?.TrackOf(ChartTrack.Unnamed, false);
        if (old == null || !Shared.Keeper) return;
        var on = Sailor.Mine != null ? Sailor.Mine.boat : null;
        foreach (var c in Crews.Shared)
            if (on == null && Crews.Alive(c) && c.IsSpawned) on = BoatOf(c);
        var afloat = new Dictionary<string, Boat>();
        var places = new List<(string, Vector2)>();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.Root != b) continue;
            afloat[b.name] = b;
            places.Add((b.name, CrewChartFeed.Flat(b.transform.position)));
        }
        string last = CrewChartFeed.LastOn(on != null ? on.Root.name : null, new Vector2(old.End.x, old.End.y), places);
        if (last != null && afloat.TryGetValue(last, out var hers) && chart.GiveUnnamed(last, CrewChartFeed.KindOf(hers.design))) Debug.Log("CHART the crew's one old track is the " + last + "'s");
    }

    public void Unlock(bool on)
    {
        Chart.settings.wholeChartUnlocked = on;
        before++;
        Debug.Log("CHART the whole chart " + (on ? "unlocked" : "locked again"));
    }
}
