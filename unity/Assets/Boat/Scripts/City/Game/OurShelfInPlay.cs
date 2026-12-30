using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's wall at home in play (-our-shelf, OurShelf), the thin half of ShelfRules: lays the wall once the home island stands (ShelfAtHome, worked out on a low worker), tells the loose things where it is, and on the machine that keeps the world writes down where each thing was first taken up, asks the rules a few times a second what home's people do with what hangs there and does it, and tells the book whenever it changed and again every few seconds. The great storm puts its wreck in its place and the new home its own wall (OurShelfMoves). On every machine a hand of home's people goes to what it takes (ShelfReach) and the thing is held where that hand is, or worn where the head is; the ground before the wall is trodden further each day (ShelfWear); and the talk is told what is known of the wall.
[DefaultExecutionOrder(500)]
public sealed partial class OurShelfInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.25f, TellsAgainEvery = 4f, HomeWithin = 140f, NearHome = 60f, OnTheDock = 4.5f, OverTheShoulder = 2.4f;

    sealed class Laid
    {
        public HomeVillagePlan plan;
        public ShelfAtHome.Place at;
        public KitMesh mesh;
        public List<PlaceSolids.Box> solids;
    }

    readonly ShelfRules rules = new();
    readonly List<ShelfRules.Thing> there = new(), near = new(), lies = new(), saved = new();
    readonly List<Vector2> crew = new();
    volatile ShelfBook shown = new();
    Task<Laid> laying;
    Laid laid;
    Transform stands;
    OurShelfShown drawn;
    string told, heard;
    float nextLook, nextTell;
    readonly HashSet<int> holds = new();
    readonly List<int> freed = new();
    System.Action<string> hears;
    RaisedIsland worn;
    int wornDay = -1;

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
        wall.At = () => Now is { } at ? new Vector2(at.foot.x, at.foot.z) : new Vector2(1e6f, 1e6f);
        wall.Question = about => rules.book.Of(about / 2) is { } row ? ShelfWords.Asks(row, about % 2 == 1) : null;
        wall.Mistaken = number => rules.book.Of(number) is { } row ? ShelfWords.Wrong(row) : null;
        wall.Lacking = ShelfWords.Lacks;
        ShelfKept.Now.asks = Asks;
        ShelfKept.Now.cameHome = (who, from) => cameHome.Enqueue((who, from));
        if (NewHomeLaid.Handed is not { } home) return;
        home.alsoClear = p => ShelfKeeps.OfTheNew(home.Plan) is { } at && ShelfAtHome.Covers(at, p, NewHomeLaid.PieceKeeps);
        home.alsoWorn = (p, rising) => ShelfKeeps.WornFor(rising) is > 0f and var days && ShelfKeeps.OfTheNew(home.Plan) is { } at ? ShelfWear.At(at, p, days) : 0f;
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
        stands = Stood(ShelfAtHome.Name, laid.at, laid.mesh, laid.solids);
        laid.mesh = null;
        drawn = new OurShelfShown(transform);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WALL the crew's wall stands at ({0:0.0}, {1:0.0}), turned {2:0}", laid.at.foot.x, laid.at.foot.z, laid.at.turn));
    }

    Transform Stood(string name, ShelfAtHome.Place at, KitMesh mesh, List<PlaceSolids.Box> solids)
    {
        var root = new GameObject(name).transform;
        root.SetParent(transform, false);
        root.SetPositionAndRotation(at.foot, at.Turn);
        KitDrawn.Draw(root, name, mesh, false);
        foreach (var b in solids)
        {
            var solid = new GameObject(b.what);
            solid.transform.SetParent(root, false);
            solid.transform.SetPositionAndRotation(b.middle, b.turn);
            solid.AddComponent<BoxCollider>().size = b.size;
        }
        OwnMeshes.Keep(root);
        return root;
    }

    void Update()
    {
        using var cost = Cost.Of("OurShelfInPlay.Update");
        if (LooseThings.OfHome is not { } home) return;
        (things, seed) = (home.things, home.islands.seed);
        Lay();
        if (laid == null) return;
        Hears();
        Moves();
        Wears();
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

    static ShelfRules.Thing ThingOf(Loose x, ShelfRest rest) => new() { id = x.Id, kind = x.Kind, rest = rest, from = TakenUpAt.Read(x.From) };

    static ShelfRules.Thing AsItLies(Loose x) => LooseThings.RestsAt(x) is var (at, turn) ? ThingOf(x, new ShelfRest(x.Kind, at, turn)) : default;

    void Keeps()
    {
        WritesWhere();
        there.Clear();
        near.Clear();
        lies.Clear();
        saved.Clear();
        foreach (var x in things.All)
        {
            if (x == null) continue;
            if (x.OnTheWall is { } on && x.Slot == WallRests.Slot)
            {
                if (Now is { } at && (on.at - at.foot).magnitude < LooseThings.WallHolds) there.Add(ThingOf(x, LooseThings.OwnRest(x, (at.foot, at.Turn))));
            }
            else if (x.State == LooseState.Stood && x.Slot == WallRests.Lies) lies.Add(AsItLies(x));
            else if (x.State == LooseState.Stood && x.Slot == WallRests.Saved) saved.Add(AsItLies(x));
            else if (Lying(x) is { } free) near.Add(free);
        }
        foreach (var list in new[] { there, near, lies, saved }) list.Sort((a, b) => a.id.CompareTo(b.id));
        rules.Of(there);
        rules.book.down = Down;
        Crew();
        TheStormTakes();
        TheyMove();
        TheyBring();
        if (Living is { alive: { } alive, t: var t })
        {
            foreach (var deed in rules.Step(alive, Now, GameClock.World, t, there, Lies)) Does(deed);
            if (Now is { } wall && !Down && rules.Helps(alive, wall, t, near, crew)) Goes("goes to hang the crew's first thing", alive);
            TheySave(alive, t);
        }
        Tells();
    }

    ShelfRules.Thing? Lies(int id)
    {
        if (things.Find(id) is not { } x) return null;
        return x.State == LooseState.Stood && x.Slot is WallRests.Lies or WallRests.Saved && !x.Pinned ? AsItLies(x) : Lying(x);
    }

    void Goes(string what, LiveVillage alive)
    {
        var e = rules.book.errands[^1];
        Debug.Log($"WALL {alive.life.people[e.who].name} {what}, {e.thing}");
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
        if (NewHomeKept.Where is { } moved && World.Distance(World.Wrap(World.Of(flat)), moved.village) < HomeWithin) return TakenUpAt.Home;
        if ((flat - site.middle).magnitude < HomeWithin && laid.plan.Ground(flat) > 0f || HomeWay.Segment(flat, site.dockFrom, site.DockHead) < OnTheDock) return TakenUpAt.Home;
        var on = Strewn.On(seed, flat);
        if (on == null || on.Height(flat) < -0.6f) return TakenUpAt.Sea;
        return on.villageRound > 0f ? TakenUpAt.Home : on.planted?.biome ?? "shore";
    }

    void Does(ShelfRules.Deed deed)
    {
        if (things.Find(deed.id) is not { } x) return;
        if (x.State == LooseState.Held) return;
        things.Stand(x, deed.slot, deed.at, deed.turn);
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
        if (Now is { } at) drawn.Look(things, at, holds);
        else drawn.Nothing();
    }

    ShelfKept.Asked? Asks(int who, Vector3 stands, bool atTheWall)
    {
        double world = GameClock.World;
        if (rules.book.HeldBy(who, world) is { } h)
        {
            var (at, much) = ShelfReach.Hand(h, world);
            return new ShelfKept.Asked { reaches = at, much = much, looks = much > 0f ? at : null, hops = h.worn ? ShelfReach.Hop(h, world) : 0f, empty = ShelfReach.Free(h, world) };
        }
        if (!atTheWall) return null;
        var asked = new ShelfKept.Asked { empty = true };
        foreach (var other in rules.book.held)
            if (other.At(world) && things != null && things.Find(other.thing) is { } x && (x.transform.position - stands).magnitude < OverTheShoulder) asked.looks = x.transform.position;
        return asked;
    }

    void InTheHand()
    {
        double world = GameClock.World;
        freed.Clear();
        foreach (int id in holds)
            if (rules.book.HeldOf(id) is not { } still || !still.At(world) || ShelfKept.Now.hand?.Invoke(still.who) == null) freed.Add(id);
        foreach (int id in freed)
        {
            holds.Remove(id);
            if (things.Find(id) is not { } was) continue;
            was.Pinned = false;
            if (was.OnTheWall is { } rest) was.transform.SetPositionAndRotation(rest.at, rest.turn);
        }
        foreach (var h in rules.book.held)
        {
            if (!h.At(world) || ShelfKept.Now.hand?.Invoke(h.who) is not { } hand || things.Find(h.thing) is not { State: LooseState.Stood } x || !WallRests.Laid(x.Slot)) continue;
            holds.Add(h.thing);
            x.Pinned = true;
            var (at, turn) = ShelfReach.Thing(h, world, hand.palm, hand.head, hand.turn);
            x.transform.SetPositionAndRotation(at, turn);
        }
    }

    void Wears()
    {
        if (!shown.Any) return;
        int day = (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre);
        RaisedIsland home = null;
        foreach (var b in Islands.Instance.Raised)
            if (b.root != null && b.plan.villageRound > 0f) home = b;
        if (home == null || home == worn && day == wornDay) return;
        var middle = new Vector2(laid.at.foot.x, laid.at.foot.z) - home.plan.centre;
        float days = day - shown.sinceDay + 0.4f;
        if (!WornMore.On(home, middle, ShelfWear.Reach, p => ShelfWear.At(laid.at, p + home.plan.centre, days))) return;
        (worn, wornDay) = (home, day);
    }
}
