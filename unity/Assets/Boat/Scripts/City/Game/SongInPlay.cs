using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The old song kept by people, in the sailing world (behind -song-in-pieces, off: without it nothing here is made, loaded or sent). The world's five cities are found on a worker; the machine that decides looks at the crew five times a second (SongSeen) and SongKeeping makes of it what it makes; what is told (SongTold) goes to the others whenever it changes and every few seconds besides, and what is saved of it is the crew's story (SongKept). Each machine then shows it by itself: the home village at its fire (VillagePeople, FireSung), the singers wherever they are (SingersShown). A number after the switch begins a new crew's story with those lines known, as if whoever has them had come: -song-in-pieces 34 (1 alone is none).
public sealed class SongInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.2f, TellsEvery = 3f, NearTheFire = 90f, AshoreWithin = 260f, FarFrom = 1500f, EyesUp = 1.6f;

    public const int SongRows = 158;

    public static SongInPlay Instance { get; private set; }

    public List<SongCity> Cities { get; private set; }
    public SongKeeping Keeping { get; private set; }
    public SongTold Told => Keeping?.told;
    public int Seed { get; private set; }

    public System.Func<SongSeen, SongSeen> AtTheQuay = s => s;
    public System.Func<float, (int atTheFire, bool wet)> AtHome;

    Task<List<SongCity>> finding;
    string arrived;
    float nextLook, nextTell, nextSingers;
    bool changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SongPieces.InPlay || Instance != null || Islands.Instance == null) return;
        Instance = new GameObject("The old song").AddComponent<SongInPlay>();
        DontDestroyOnLoad(Instance.gameObject);
        MenuRows.Place(SongRows, true, add =>
        {
            if (!Shared.Keeper || Instance == null || Instance.Told is not { } told) return;
            int line = told.story.NextUnknown();
            if (line < SongPieces.Lines) add($"The old song: line {line + 1} of {SongPieces.Lines} comes home", () => Instance.ComesHome(line));
        });
    }

    void ComesHome(int line)
    {
        Told.story.LearnsAtHome(line);
        changed = true;
        Debug.Log("SONG " + Told.Text().Replace('\n', '|'));
    }

    void Awake()
    {
        SongKept.Text = () => Told?.story.Text() ?? "";
        SongKept.Told += Arrived;
    }

    void OnDestroy()
    {
        SongKept.Told -= Arrived;
        if (Instance == this) Instance = null;
    }

    void Arrived(string text) => arrived = text;

    public SongCity CityOf(int place) => Cities.Find(c => c.place == place);

    void Update()
    {
        using var cost = Cost.Of("SongInPlay.Update");
        if (Islands.Instance == null) return;
        if (Seed != Islands.Instance.seed || Cities == null && finding == null)
        {
            Seed = Islands.Instance.seed;
            int seed = Seed;
            Cities = null;
            Keeping = null;
            finding = LowWork.OutOfSight(() => SongCities.Of(seed));
        }
        if (finding is { IsCompleted: true })
        {
            if (finding.IsFaulted) Debug.LogException(finding.Exception);
            else Cities = finding.Result;
            finding = null;
            if (Cities == null) enabled = false;
            else Begins(null);
        }
        if (Cities == null) return;
        if (SongKept.Loaded != null)
        {
            string loaded = SongKept.Loaded;
            SongKept.Loaded = null;
            Begins(loaded);
        }
        if (GameClock.Reached(nextSingers))
        {
            nextSingers = GameClock.Next(1f);
            SingersShown.Begin();
        }
        if (Shared.Keeper) Decide();
        else if (arrived != null && SongTold.TryRead(arrived, Keeping.Story.keepers, out var told)) Keeping = new SongKeeping(told, Between);
        arrived = null;
    }

    float Between(int a, int b) => SongCities.Between(Cities, a, b);

    void Begins(string text)
    {
        var keepers = SongPieces.Of(Cities.ConvertAll(c => (c.place, c.FromHome)));
        if (!SongStory.TryRead(text, keepers, out var story)) Debug.Log("SAVE what the crew knows of the old song would not read: they have heard nothing");
        if (string.IsNullOrEmpty(text)) story.Knows(SongPieces.Given);
        Keeping = new SongKeeping(new SongTold(story), Between);
        changed = true;
        Debug.Log($"SONG the five cities: {string.Join(", ", Cities.ConvertAll(c => string.Format(CultureInfo.InvariantCulture, "{0} ({1}, {2:0} km, line {3})", c.name, c.kind, c.FromHome / 1000f, SongPieces.LineOf(keepers, c.place) + 1)))}; known {story.Text()}");
    }

    void Decide()
    {
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        int chapters = Told.story.Chapters;
        if (Keeping.Step(AtTheQuay(Seen())))
        {
            if (Told.story.Chapters > chapters) KeepSoon.Ask("a chapter of the old song");
            changed = true;
            Debug.Log("SONG " + Told.Text().Replace('\n', '|'));
        }
        if (Told.story.StormGivenAt > 0.0 && !RuiningStorm.Begun(Pace.Settings)) Pace.Use(RuiningStorm.BeginAfterAny(Islands.Instance != null ? Islands.Instance.seed : 1, Pace.Settings, Told.story.StormGivenAt));
        if (!Shared.Together || !changed && !GameClock.Reached(nextTell)) return;
        changed = false;
        nextTell = GameClock.Next(TellsEvery);
        Shared.Send.SongText(Told.Text());
    }

    public static IEnumerable<(int id, Vector3 feet, Vector3 eyes, bool ashore, bool raised)> Crew()
    {
        var me = Crews.Here;
        if (me != null) yield return (Shared.Me, me.transform.position, me.transform.position + Vector3.up * EyesUp, !me.Aboard && !me.Swimming, me.HandRaised);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) yield return (c.Who, c.Feet, c.Eyes, !c.InWater && c.Deck == null, c.HandRaised);
    }

    public static Vector3? NearestEyes(Vector3 to)
    {
        Vector3? best = null;
        float least = float.PositiveInfinity;
        foreach (var c in Crew())
        {
            float d = (c.feet - to).sqrMagnitude;
            if (d >= least) continue;
            least = d;
            best = c.eyes;
        }
        return best;
    }

    SongSeen Seen()
    {
        var s = new SongSeen { world = GameClock.World, quay = SongKeeping.Nowhere, raisedTo = SongKeeping.Nowhere, listener = Shared.Me };
        var centre = World.HomeCentre;
        s.hour = SkyInScene.Handed.Here ? SkyInScene.Handed.HourAt(s.world, World.InScene(centre)) : 12f;
        s.day = s.evening = (int)TalkSettings.Default.Day(s.world, World.Of(centre));
        bool allFar = true, any = false;
        foreach (var c in Crew())
        {
            any = true;
            var at = World.Of(new Vector2(c.feet.x, c.feet.z));
            float home = World.Distance(at, centre);
            allFar &= home > FarFrom;
            s.ashoreAtHome |= c.ashore && home < AshoreWithin;
            s.byTheVillage |= home < NearTheFire;
            s.atTheDoor |= c.ashore && EveningDoorPlace.Off(at) < EveningDoorPlace.Half;
        }
        s.farFromHome = any && allFar;
        if (AtHome != null && s.byTheVillage) (s.atTheFire, s.wet) = AtHome(s.hour);
        return s;
    }
}
