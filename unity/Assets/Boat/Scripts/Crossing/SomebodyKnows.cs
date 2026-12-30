using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's book of shores in play (-somebody-knows; KnownShores), kept by the machine that keeps the world and sent whole to every other as it changes and every ResendsEvery seconds, so one who joins later has it too; in the save through ShoresKept. As anybody of the crew comes within Lands of an island's shore, that island's people, or the seat at its view, are given the nearest shore the crew's chart does not say it has walked (KnownIsles, on a low worker), and half way to it one of six things is laid (HalfWay). It answers the talk (KnownHere). It marks a thing met when somebody of the crew is within Meets of it, and does what a hand does to one (Does): the cask opened, the hatch reached, a fish taken, the canoe taken in tow and brought home, where they know whose it is.
public sealed class SomebodyKnows : MonoBehaviour
{
    public const float LooksEvery = 1f, SendsEvery = 10f, Lands = 700f, Meets = 130f, WhaleMeets = 1500f, HomeWithin = 90f, RaftReach = 25f, ShipReach = 60f, SeesFrom = 12000f;
    public const int HalfWayRows = 167;
    public const float ShortOf = 600f;
    public const string RumasCanoe = "That is Ruma's. See the knot.";

    public static SomebodyKnows Instance { get; private set; }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public readonly KnownShores book = new();
    public KnownIsles Isles { get; private set; }
    public SeaLaidNear OnTheWay { get; private set; }

    Task<KnownIsles> laying;
    Task<(ShoresHeard asked, List<ShoresHeard.Heard> heard)> asking;
    (long told, int walked) alone = (0L, -1);
    readonly List<Vector2> crew = new();
    readonly HashSet<long> walked = new();
    float nextLook, nextSend;
    int sent = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        Shared.ShoresTold = null;
        Shared.ShoreDone = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SomebodyKnowsSwitch.On || Instance != null) return;
        var go = new GameObject("Somebody knows");
        go.AddComponent<SomebodyKnows>();
        go.AddComponent<HalfWayShown>();
        go.AddComponent<SeatsAtViews>();
        Debug.Log("SHORES somebody always knows one, and something lies half way");
        MenuRows.Place(HalfWayRows, true, add =>
        {
            if (Instance == null || Castaway.Instance == null || !Castaway.Instance.CanSkip || Instance.NextThing() is not { } thing) return;
            add($"Sail to what lies half way: {HalfWay.Things[thing.thing]}", () => Instance.SailTo(thing));
        });
    }

    ThingMet NextThing()
    {
        if (Isles == null) return null;
        foreach (var m in book.Things)
            if (m.stage == ThingMet.Lies) return m;
        return null;
    }

    void SailTo(ThingMet thing)
    {
        var from = Isles.Of(thing.from)?.centre ?? World.HomeCentre;
        var way = World.Offset(from, thing.at).normalized;
        var start = World.InScene(World.Wrap(thing.at - way * ShortOf));
        Castaway.Instance.SkipTo(new Vector3(start.x, 0.2f, start.y), Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up), true);
    }

    void Awake()
    {
        Instance = this;
        ShoresKept.Text = book.Text;
        Shared.ShoresTold = text =>
        {
            if (!Shared.Keeper) book.Take(text);
        };
        Shared.ShoreDone = Does;
        KnownHere.From = From;
        KnownHere.Numbered = book.Numbered;
        if (ThreeHours.On) AlsoTells();
        KnownHere.Overheard = () => book.Overheard;
        KnownHere.Overhears = evening =>
        {
            book.Overheard = evening;
            book.Changed();
        };
        KnownHere.Whose = Whose;
        KnownHere.Board.Signs = key => Isles?.SignsOf(key);
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        ShoresKept.Text = null;
        Shared.ShoresTold = null;
        Shared.ShoreDone = null;
        KnownHere.Reset();
    }

    ShoreTold From(Vector2 world) => Isles?.Nearest(world, Lands) is { } isle ? book.From(isle.key) : null;

    string Whose(Vector2 world)
    {
        var canoe = book.Thing(System.Array.IndexOf(HalfWay.Things, HalfWay.Canoe));
        return canoe is { stage: ThingMet.Done } && World.Distance(world, World.HomeCentre) < 900f ? RumasCanoe : null;
    }

    void AlsoTells()
    {
        KnownHere.Two.Other = world => Isles != null && World.Distance(world, World.HomeCentre) < Lands ? book.Other(Chart.KeyOf(IslandPlan.Home(Isles.seed).centre)) : null;
        KnownHere.Two.ToAnswer = world => World.Distance(world, World.HomeCentre) < Lands && book.ToAnswer() is { } asked ? asked.number : 0;
        KnownHere.Two.Answers = book.Answers;
        if (CommandLine.Has("-asks-that-send")) return;
        KnownHere.Two.Question = number => WhyThere.Of(book.AskedOf(number)?.wonder)?.question;
        KnownHere.Two.Answer = number => WhyThere.Of(book.AskedOf(number)?.wonder)?.answer;
    }

    static int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    void Update()
    {
        using var cost = Cost.Of("SomebodyKnows.Update");
        if (Isles == null)
        {
            Lay();
            return;
        }
        if (Isles.seed != Seed)
        {
            Isles = null;
            OnTheWay = null;
            return;
        }
        if (!Shared.Keeper) return;
        if (ShoresKept.Loaded != null)
        {
            var read = book.Take(ShoresKept.Loaded);
            ShoresKept.Loaded = null;
            if (read is KnownShores.ReadAs.Newer or KnownShores.ReadAs.WillNotRead) Debug.Log($"SAVE the shores told would not read ({read}): forgotten");
        }
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Look();
        }
        if (!Shared.Together || !Shared.Joined || book.Changes == sent && !GameClock.Reached(nextSend)) return;
        sent = book.Changes;
        nextSend = GameClock.Next(SendsEvery);
        Shared.Send.ShoresText(book.Text());
    }

    void Lay()
    {
        if (laying == null)
        {
            int seed = Seed;
            var pace = Pace.Settings;
            if (!MadeIslandsInPlay.On) return;
            laying = LowWork.OutOfSight(() => new KnownIsles(seed, pace));
        }
        if (!laying.IsCompleted) return;
        if (laying.IsFaulted)
        {
            Debug.LogException(laying.Exception);
            enabled = false;
            return;
        }
        Isles = laying.Result;
        if (SomebodyComesSwitch.On)
        {
            SeaSights.Here.near = Isles.FromTheRaft(book, () => OnTheWay?.Things).Near;
            SeaSights.Here.told = into => SightsFromTheRaft.HeardOf(new[] { book.From(HomeKey), book.Other(HomeKey) }, HeardOf, Walked(), into);
        }
        OnTheWay = SeaOnTheWaySwitch.On ? new SeaLaidNear(Isles, WindBelts.For(Isles.seed, Pace.Settings)) : null;
        laying = null;
    }

    void Look()
    {
        crew.Clear();
        if (Crews.Here != null) crew.Add(Flat(Crews.Here.transform.position));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) crew.Add(Flat(c.Feet));
        foreach (var m in book.Things)
        {
            float within = HalfWay.Things[m.thing] == HalfWay.Whale ? WhaleMeets : Meets;
            foreach (var at in crew)
                if (World.Distance(at, m.at) < within && book.Comes(m, ThingMet.Met)) Debug.Log($"SHORES half way: {HalfWay.Things[m.thing]}");
        }
        Tows();
        if (asking != null)
        {
            if (!asking.IsCompleted) return;
            if (asking.IsFaulted) Debug.LogException(asking.Exception);
            else Hear(asking.Result);
            asking = null;
            return;
        }
        foreach (var at in crew)
            if (Isles.Nearest(at, Lands) is { } isle && Ask(isle)) return;
    }

    static Vector2 Flat(Vector3 scene) => World.Wrap(World.Of(new Vector2(scene.x, scene.z)));

    long HomeKey => Chart.KeyOf(IslandPlan.Home(Isles.seed).centre);

    ShoreHeardOf? HeardOf(long key) => Isles.Of(key) is { byHand: false } isle ? new ShoreHeardOf { key = key, land = isle.biome, at = isle.centre, half = isle.half } : null;

    static Chart CrewsChart => CrewChart.Instance != null ? CrewChart.Instance.Chart : null;

    HashSet<long> Walked()
    {
        walked.Clear();
        if (CrewsChart is not { } chart) return walked;
        foreach (var c in chart.islands)
            if (c.Value.Best >= Charted.Landed) walked.Add(c.Key);
        return walked;
    }

    bool Ask(KnownIsles.Isle isle)
    {
        if (CrewsChart == null) return false;
        book.Been(Walked());
        var next = new ShoresHeard
        {
            isles = Isles, isle = isle.key, seed = Isles.seed, walked = new HashSet<long>(walked), known = book.From(isle.key), given = book.Given(), asked = new List<ShoreAsked>(book.Asked), boat = CrewChart.Slowest(),
            hour = theSky.Here ? theSky.HourAt(GameClock.World, World.InScene(isle.centre)) : 12f, whales = WhalesSwitch.On, anotherLand = ThreeHours.On || KnownHere.Board.tellsOfAnotherLand,
            two = ThreeHours.On && World.Distance(isle.centre, IslandPlan.Home(Isles.seed).centre) < 1f,
        };
        if (next.two) book.NoLongerTellsOf(isle.key, walked);
        next.second = next.two ? book.Other(isle.key) : null;
        next.reachKm = next.boat == AskBoat.Ship ? ShipReach : RaftReach;
        if (!next.Tells && (!next.TellsTwo || alone == (next.known.to, walked.Count))) return false;
        asking = LowWork.Run(() => (next, next.Next()));
        return true;
    }

    void Hear((ShoresHeard asked, List<ShoresHeard.Heard> heard) next)
    {
        foreach (var told in ShoresHeard.Into(book, next.heard)) Debug.Log($"SHORES told: {KnownHere.Words("home", told)} Half way {(told.thing >= 0 ? HalfWay.Things[told.thing] : "only the sea")}");
        if (next.asked.two && book.From(next.asked.isle) is { } one && next.heard.TrueForAll(h => h.told.from == one.from)) alone = (one.to, next.asked.walked.Count);
    }

    public void Hand(int thing, string boat, Vector3 scene)
    {
        if (Shared.Crew) Shared.Send.ShoreDeed(thing, boat, World.Of(scene));
        else Does(thing, boat, World.Of(scene));
    }

    void Does(int thing, string boat, Vector3 world)
    {
        if (!Shared.Keeper || book.Thing(thing) is not { } m) return;
        string what = HalfWay.Things[thing];
        if (what == HalfWay.Canoe)
        {
            if (m.stage >= ThingMet.Done) return;
            m.at = World.Wrap(new Vector2(world.x, world.z));
            m.boat = m.boat == boat ? "" : boat;
            book.Comes(m, ThingMet.Used);
            book.Changed();
            Debug.Log($"SHORES the canoe is {(m.boat.Length > 0 ? "in tow" : "let go")}");
            return;
        }
        if (what is HalfWay.Whale or HalfWay.Seals || !book.Comes(m, ThingMet.Used)) return;
        var things = LooseThings.Instance;
        if (things == null) return;
        var kind = what == HalfWay.Cask ? LooseKind.Cloth : what == HalfWay.Mast ? LooseKind.Mould : LooseKind.Fish;
        var at = World.InScene(world);
        var turn = Quaternion.Euler(0f, m.turn, 0f);
        things.DropAt(things.MakeNew(kind, at, turn), at, turn, Vector3.zero);
        Debug.Log($"SHORES a hand took something from {what}");
    }

    void Tows()
    {
        foreach (var m in book.Things)
            if (HalfWayShown.Named(m.boat) is { } boat && KnownShores.TowedOutOfSight(m, Flat(boat.transform.position))) Towed(m, HalfWayShown.SternOf(boat));
    }

    public void Towed(ThingMet m, Vector3 scene)
    {
        if (!Shared.Keeper) return;
        m.at = World.Wrap(World.Of(new Vector2(scene.x, scene.z)));
        var home = IslandPlan.Home(Seed);
        if (World.Distance(m.at, home.DockHead) > HomeWithin) return;
        m.boat = "";
        book.Comes(m, ThingMet.Done);
        Debug.Log("SHORES the canoe is home");
    }
}
