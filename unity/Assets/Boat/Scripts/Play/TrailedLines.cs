using System.Collections.Generic;
using UnityEngine;

// A fishing line trailed from a boat's stern in play (B293, D23, D7): a coil at the stern of each boat a player stands aboard; an empty hand that looks at it and closes throws the baited line out, its float riding the sea Trails metres astern in the wake, and closes again to haul it in. On the keeper the line is the core's FishingLine, stepped against the fish under its float (looked at every LooksEvery seconds) and the game's one chance book (ChancesInPlay); its bite is the book's moment, shared, so every player sees the float bob while it waits. Hauled in it lands a fish on the deck by the coil (LooseKind.Fish, a made thing every player gets) or a bare hook, baited again when next thrown out; another player's haul goes to the keeper (Shared.Send.HaulLine) and the line's state comes back to all (LineState). BITE lines in the log.
public class TrailedLines : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Trails = TrailedLinePlan.Trails, Reach = TrailedLinePlan.Reach, FloatSize = TrailedLinePlan.FloatSize, LooksEvery = TrailedLinePlan.LooksEvery, LineWide = TrailedLinePlan.LineWide, ToldAgainEvery = TrailedLinePlan.ToldAgainEvery;

    public sealed class Line
    {
        public Boat boat;
        public string key;
        public FishingLine core;
        public bool trailed, baited = true;
        public Transform coil, buoy;
        public LineRenderer drawn;
        public float water;
        public double waterAt = double.NegativeInfinity;
        public bool wasWaiting;
        public bool hookedTold, hookedSent;
        public void Hook() => core.Hook();
        public bool HookedShown => Shared.Keeper ? core.Hooked : hookedTold;
    }

    static TrailedLines here;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        here = null;
        ChancesInPlay.Forget();
        _ = Here;
    }
    readonly Dictionary<string, Line> lines = new();
    double toldAgainAt = double.NegativeInfinity;
    bool wasClosed, pointed, kept = true;

    public static int Bites { get; private set; }
    public static int Fish { get; private set; }
    public static int BareHooks { get; private set; }

    public static TrailedLines Here
    {
        get
        {
            if (here == null) here = new GameObject("Trailed lines").AddComponent<TrailedLines>();
            return here;
        }
    }

    public IReadOnlyDictionary<string, Line> Lines => lines;

    public static long PlaceOf(string key) => TrailedLinePlan.PlaceOf(key);

    int Seed => GroundHere.Seed;

    public Line LineOf(Boat boat)
    {
        if (boat == null) return null;
        if (lines.TryGetValue(boat.name, out var had) && had.boat == boat) return had;
        var line = new Line { boat = boat, key = boat.name, core = new FishingLine(PlaceOf(boat.name)) };
        line.coil = Shape("Line coil", PrimitiveType.Cylinder, new Vector3(TrailedLinePlan.CoilRound * 2f, TrailedLinePlan.CoilHalf, TrailedLinePlan.CoilRound * 2f), KitLook.Rope, boat.transform);
        line.coil.GetComponent<MeshFilter>().sharedMesh = FittingMeshes.Of(BoatFittings.Kind.Coil);
        line.coil.localPosition = CoilAt(boat);
        line.buoy = Shape("Line float", PrimitiveType.Sphere, Vector3.one * FloatSize, KitLook.Resin, transform);
        line.buoy.gameObject.SetActive(false);
        var go = new GameObject("Line");
        go.transform.SetParent(transform, false);
        line.drawn = go.AddComponent<LineRenderer>();
        line.drawn.widthMultiplier = LineWide;
        line.drawn.positionCount = 2;
        line.drawn.sharedMaterial = BuildingKit.Of(KitLook.Rope);
        line.drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.drawn.enabled = false;
        lines[boat.name] = line;
        return line;
    }

    static Vector3 CoilAt(Boat boat) => TrailedLinePlan.CoilAt(boat.design);

    static Transform Shape(string name, PrimitiveType shape, Vector3 scale, KitLook look, Transform parent)
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localScale = scale;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(look);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    public bool Waiting(Line line)
    {
        var book = ChancesInPlay.Book;
        return book != null && line.trailed && line.core.Waiting(book);
    }

    public Vector3 FloatAt(Line line)
    {
        var b = line.boat.transform;
        var back = -b.forward;
        back.y = 0f;
        back = back.sqrMagnitude > 1e-4f ? back.normalized : Vector3.back;
        var at = b.TransformPoint(new Vector3(0f, 0f, -line.boat.design.length * 0.5f)) + back * Trails;
        at.y = theSea.Here ? theSea.HeightAt(at) : 0f;
        return at;
    }

    void Update()
    {
        using var cost = Cost.Of("TrailedLines.Update");
        var me = Sailor.Mine;
        if (me != null && me.boat != null && !me.boat.Stowed) LineOf(me.boat);
        double now = GameClock.World;
        var book = ChancesInPlay.Of(Seed, now);
        bool keeper = Shared.Keeper;
        if (kept && !keeper) AllIn();
        kept = keeper;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        foreach (var line in lines.Values)
        {
            if (line.boat == null) continue;
            if (keeper && line.trailed) Step(line, book, now);
            if (keeper && line.core.Hooked != line.hookedSent) Told(line);
            Show(line, book);
            if (me != null && me.boat == line.boat) Hand(line, me);
        }
        if (me != null) wasClosed = me.HandClosed;
        if (keeper && TrailedLinePlan.ToldAgain(GameClock.Now, toldAgainAt))
        {
            toldAgainAt = GameClock.Now;
            foreach (var line in lines.Values)
                if (line.boat != null) Told(line);
        }
        ChancesInPlay.Share(now, keeper, Shared.Together && Shared.Joined, c => Shared.Send.Chance(c.waiting.kind, c.waiting.place, c.waiting.began, c.waiting.settles, c.quietUntil, c.bitesHarmless));
    }

    void Step(Line line, ChanceBook book, double now)
    {
        if (TrailedLinePlan.LooksAgain(now, line.waterAt))
        {
            line.waterAt = now;
            var at = FloatAt(line);
            var xz = new Vector2(at.x, at.z);
            float hour = theSky.Here ? theSky.Hour : 12f;
            float storm = theSky.Here ? theSky.StormAt(xz) : 0f;
            line.water = line.core.Water(Seed, xz, hour, now, storm);
        }
        var end = line.core.Step(book, now, line.water);
        if (end is ChanceEnd.Happened or ChanceEnd.Passed)
        {
            line.baited = false;
            Debug.Log(TrailedLinePlan.Bitten(line.key, end));
            Told(line);
        }
    }

    void Show(Line line, ChanceBook book)
    {
        bool waiting = line.trailed && line.core.Waiting(book);
        if (waiting && !line.wasWaiting)
        {
            Bites++;
            Debug.Log(TrailedLinePlan.Bobs(line.key, line.water));
        }
        line.wasWaiting = waiting;
        line.buoy.gameObject.SetActive(line.trailed);
        line.drawn.enabled = line.trailed;
        if (!line.trailed) return;
        var at = FloatAt(line);
        float t = (float)(GameClock.World % 1000.0);
        at.y = TrailedLinePlan.FloatShown(at.y, waiting, !waiting && line.HookedShown, t);
        line.buoy.position = at;
        line.drawn.SetPosition(0, line.coil.position + Vector3.up * 0.05f);
        line.drawn.SetPosition(1, at);
    }

    void Hand(Line line, Sailor me)
    {
        var cam = Camera.main;
        if (cam == null || !me.HandsEmpty) return;
        var look = cam.transform;
        var to = line.coil.position - look.position;
        if (to.magnitude > me.ArmsReach + Reach || Vector3.Angle(look.forward, to) > 12f) return;
        me.LooseAt = line.coil.position;
        pointed = true;
        if (me.HandClosed && !wasClosed) Pull(line.key);
    }

    public void Pull(string key)
    {
        if (Shared.Crew) Shared.Send.HaulLine(key);
        else HauledHere(key);
    }

    public static void HauledHere(string key)
    {
        var h = Here;
        if (!h.lines.TryGetValue(key, out var line))
        {
            Boat boat = null;
            foreach (var b in Every<Boat>.All)
                if (b != null && b.name == key && !b.Stowed) boat = b;
            line = h.LineOf(boat);
            if (line == null) return;
        }
        var book = ChancesInPlay.Of(h.Seed, GameClock.World);
        if (!line.trailed)
        {
            line.core.Bait();
            line.baited = line.core.Baited;
            line.trailed = true;
            line.waterAt = double.NegativeInfinity;
            Debug.Log(TrailedLinePlan.Thrown(key, line.baited));
        }
        else
        {
            var haul = line.core.HaulIn(book, GameClock.World);
            line.trailed = false;
            if (haul == LineHaul.Fish)
            {
                Fish++;
                var at = line.coil.position + Vector3.up * 0.25f + line.boat.transform.right * 0.3f;
                var things = LooseThings.Instance;
                if (things != null) things.MakeNew(LooseKind.Fish, at, line.boat.transform.rotation * Quaternion.Euler(0f, 90f, 0f));
            }
            else if (haul == LineHaul.BareHook) BareHooks++;
            line.baited = line.core.Baited;
            Debug.Log($"BITE {key}: hauled in, {(haul == LineHaul.Fish ? "a fish" : haul == LineHaul.BareHook ? "a bare hook" : "nothing on it")}");
        }
        h.Told(line);
    }

    public static void AllIn()
    {
        foreach (var line in Here.lines.Values)
        {
            line.core = new FishingLine(PlaceOf(line.key));
            line.trailed = line.hookedTold = line.wasWaiting = false;
            line.baited = true;
            line.waterAt = double.NegativeInfinity;
            Here.Told(line);
        }
    }

    void Told(Line line)
    {
        line.hookedSent = line.core.Hooked;
        if (Shared.Together && Shared.Joined && Shared.Keeper) Shared.Send.LineState(line.key, line.trailed, line.baited, line.core.Hooked);
    }

    public static void Shown(string key, bool trailed, bool baited, bool hooked)
    {
        var h = Here;
        if (!h.lines.TryGetValue(key, out var line))
        {
            foreach (var b in Every<Boat>.All)
                if (b != null && b.name == key && !b.Stowed) line = h.LineOf(b);
            if (line == null) return;
        }
        line.trailed = trailed;
        line.baited = baited;
        line.hookedTold = hooked;
    }
}
