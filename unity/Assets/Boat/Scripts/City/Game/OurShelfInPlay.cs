using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's wall at home in play (-our-shelf, OurShelf), the thin half of ShelfRules: lays the wall once the home island stands (ShelfAtHome, worked out on a low worker), tells the loose things where it is, and on the machine that keeps the world writes down where each thing was first taken up, asks the rules a few times a second what home's people do with what hangs there and does it, and tells the book whenever it changed and again every few seconds. On every machine a thing somebody of home has in the hand is held where their hand is, or worn where their head is; and the talk is told what is known of the wall.
[DefaultExecutionOrder(500)]
public sealed class OurShelfInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.25f, TellsAgainEvery = 4f, HomeWithin = 140f, NearHome = 60f, OnTheDock = 4.5f, HatOverBrow = 0.02f;

    sealed class Laid
    {
        public HomeVillagePlan plan;
        public ShelfAtHome.Place at;
        public KitMesh mesh;
        public List<PlaceSolids.Box> solids;
    }

    readonly ShelfRules rules = new();
    readonly List<ShelfRules.Thing> there = new(), near = new();
    readonly List<Vector2> crew = new();
    volatile ShelfBook shown = new();
    Task<Laid> laying;
    Laid laid;
    OurShelfShown drawn;
    string told, heard;
    float nextLook, nextTell;
    int holds;
    System.Action<string> hears;

    LooseThings things;
    int seed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!OurShelf.On || !HomeVillageLaid.Made) return;
        var go = new GameObject("The crew's wall");
        DontDestroyOnLoad(go);
        go.AddComponent<OurShelfInPlay>();
        go.AddComponent<ShelfFindsInPlay>();
    }

    void Awake()
    {
        ShelfKept.Now.book = () => shown;
        ShelfKept.Now.says = () => rules.book.Saved;
        Shared.Wall.told = hears = text => heard = text;
        var wall = KnownHere.Wall;
        wall.Asks = rules.Asks;
        wall.Asked = rules.Asked;
        wall.CarriedBy = (player, number) => rules.book.Of(number) is { } row && row.from.who == TakenUpAt.Key(KeyOf(player));
        wall.Wrong = rules.Wrong;
        wall.ToldWrong = rules.ToldWrong;
        wall.Lacks = rules.Lacks;
        wall.Wondered = rules.Wondered;
        wall.At = () => laid != null ? new Vector2(laid.at.foot.x, laid.at.foot.z) : new Vector2(1e6f, 1e6f);
        wall.Question = about => rules.book.Of(about / 2) is { } row ? ShelfWords.Asks(row, about % 2 == 1) : null;
        wall.Mistaken = number => rules.book.Of(number) is { } row ? ShelfWords.Wrong(row) : null;
        wall.Lacking = ShelfWords.Lacks;
    }

    void OnDestroy()
    {
        ShelfKept.Now.Forget();
        KnownHere.Wall.Forget();
        if (Shared.Wall.told == hears) Shared.Wall.told = null;
    }

    static string KeyOf(int player)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == player) return c.Key;
        return OwnRafts.MyKey;
    }

    static Laid Lays(int seed)
    {
        var home = IslandPlan.Home(seed);
        if (!HomeVillageLaid.Ready(home)) return null;
        var plan = HomeVillageLaid.PlanOf(home);
        return ShelfVisits.PlaceOf(plan) is { } at ? new Laid { plan = plan, at = at, mesh = KitMesh.Of(ShelfAtHome.Of(plan, at)), solids = ShelfAtHome.Solids(at) } : null;
    }

    void Lay()
    {
        if (laid != null) return;
        int seed = this.seed;
        laying ??= LowWork.OutOfSight(() => Lays(seed));
        if (!laying.IsCompleted) return;
        if (laying.IsFaulted || laying.Result == null)
        {
            Debug.LogError($"WALL no place for the crew's wall in world {seed}: {laying.Exception}");
            enabled = false;
            return;
        }
        laid = laying.Result;
        transform.SetPositionAndRotation(laid.at.foot, laid.at.Turn);
        KitDrawn.Draw(transform, ShelfAtHome.Name, laid.mesh, false);
        laid.mesh = null;
        foreach (var b in laid.solids)
        {
            var solid = new GameObject(b.what);
            solid.transform.SetParent(transform, false);
            solid.transform.SetPositionAndRotation(b.middle, b.turn);
            solid.AddComponent<BoxCollider>().size = b.size;
        }
        ShelfKept.Now.wall = (laid.at.foot, laid.at.Turn);
        drawn = new OurShelfShown(transform);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WALL the crew's wall stands at ({0:0.0}, {1:0.0}), turned {2:0}", laid.at.foot.x, laid.at.foot.z, laid.at.turn));
    }

    void Update()
    {
        using var cost = Cost.Of("OurShelfInPlay.Update");
        if (LooseThings.OfHome is not { } home) return;
        (things, seed) = (home.things, home.islands.seed);
        Lay();
        if (laid == null) return;
        Hears();
        if (Shared.Keeper && GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Keeps();
        }
    }

    void Hears()
    {
        if (ShelfKept.Now.loaded is { } save)
        {
            if (Shared.Keeper) rules.book = ShelfBook.Read(save) ?? new ShelfBook();
            ShelfKept.Now.loaded = null;
            told = null;
        }
        if (heard != null && !Shared.Keeper && ShelfBook.Read(heard) is { } book) shown = rules.book = book;
        heard = null;
    }

    void Keeps()
    {
        WritesWhere();
        there.Clear();
        near.Clear();
        var wall = (laid.at.foot, laid.at.Turn);
        foreach (var x in things.All)
        {
            if (x == null) continue;
            if (x.OnTheWall != null) there.Add(new ShelfRules.Thing { id = x.Id, kind = x.Kind, rest = LooseThings.OwnRest(x, wall), from = TakenUpAt.Read(x.From) });
            else if (Lying(x) is { } lies) near.Add(lies);
        }
        there.Sort((a, b) => a.id.CompareTo(b.id));
        rules.Of(there);
        var (alive, t) = VillagePeople.Home;
        if (alive is HomeVillageAlive home)
        {
            Crew();
            foreach (var deed in rules.Step(home, GameClock.World, t, there, id => Lying(things.Find(id)))) Does(deed);
            if (rules.Helps(home, t, near, crew)) Debug.Log($"WALL {home.life.people[rules.book.errand.who].name} goes to hang the crew's first thing, {rules.book.errand.thing}");
        }
        Tells();
    }

    ShelfRules.Thing? Lying(Loose x)
    {
        if (x == null || !x.OneHanded || x.Pinned || x.From.Length == 0 || x.State is not (LooseState.Free or LooseState.Aboard or LooseState.Stood) || x.OnTheWall != null) return null;
        var at = x.transform.position;
        if ((at - laid.at.foot).sqrMagnitude > NearHome * NearHome || laid.plan.Ground(new Vector2(at.x, at.z)) < 0.2f || x.State == LooseState.Aboard) return null;
        return new ShelfRules.Thing { id = x.Id, kind = x.Kind, rest = new ShelfRest(x.Kind, at, x.transform.rotation), from = TakenUpAt.Read(x.From) };
    }

    void Crew()
    {
        crew.Clear();
        if (Crews.Here is { } me) crew.Add(new Vector2(me.transform.position.x, me.transform.position.z));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) crew.Add(new Vector2(c.Feet.x, c.Feet.z));
    }

    void WritesWhere()
    {
        foreach (var x in things.All)
        {
            if (x == null || !x.OneHanded || x.State != LooseState.Held || x.From.Length > 0) continue;
            var at = x.transform.position;
            var flat = new Vector2(at.x, at.z);
            var world = World.Wrap(World.Of(flat));
            x.From = rules.book.Took(world, LandOf(flat), (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre), KeyOf(x.Who)).Text;
        }
    }

    string LandOf(Vector2 flat)
    {
        var site = laid.plan.site;
        if ((flat - site.middle).magnitude < HomeWithin && laid.plan.Ground(flat) > 0f || HomeWay.Segment(flat, site.dockFrom, site.DockHead) < OnTheDock) return TakenUpAt.Home;
        var on = Strewn.On(seed, flat);
        if (on == null || on.Height(flat) < -0.6f) return TakenUpAt.Sea;
        return on.villageRound > 0f ? TakenUpAt.Home : on.planted?.biome ?? "shore";
    }

    void Does(ShelfRules.Deed deed)
    {
        if (things.Find(deed.id) is not { } x) return;
        if (x.State == LooseState.Held) return;
        things.Stand(x, WallRests.Slot, laid.at.World(deed.rest.at), laid.at.Turn * deed.rest.turn);
    }

    void Tells()
    {
        string text = rules.book.Text;
        if (text != told) shown = ShelfBook.Read(text) ?? shown;
        if (!Shared.Together || text == told && !GameClock.Reached(nextTell))
        {
            told = text;
            return;
        }
        told = text;
        nextTell = GameClock.Next(TellsAgainEvery);
        Shared.Send.WallText(text);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("OurShelfInPlay.LateUpdate");
        if (laid == null || things == null) return;
        InTheHand();
        drawn.Look(things, laid.at, holds);
    }

    void InTheHand()
    {
        var held = rules.book.held;
        var hand = held.At(GameClock.World) ? ShelfKept.Now.hand?.Invoke(held.who) : null;
        int now = hand != null ? held.thing : 0;
        if (holds != 0 && holds != now && things.Find(holds) is { } was)
        {
            was.Pinned = false;
            if (was.OnTheWall is { } rest) was.transform.SetPositionAndRotation(rest.at, rest.turn);
        }
        holds = now;
        if (now == 0 || things.Find(now) is not { OnTheWall: not null } x) return;
        x.Pinned = true;
        var h = hand.Value;
        float since = (float)(GameClock.World - held.from);
        var turn = Quaternion.Euler(0f, h.turn, 0f);
        if (held.worn) x.transform.SetPositionAndRotation(h.head + Vector3.up * HatOverBrow, turn * Quaternion.Euler(9f, 0f, 5f));
        else x.transform.SetPositionAndRotation(h.palm + Vector3.up * 0.05f, turn * Quaternion.Euler(-20f, 40f + 35f * Mathf.Sin(since * 1.1f), 0f));
    }
}
