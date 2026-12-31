using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The castle town in play (#1824), only with -castle-town: made on a worker as its island comes near, seen over the sea as one coarse shape beside the island's own, and once the island is raised hung square by square, the nearest first and what is past some forty metres behind one last (Square.Turn), a little each frame, each square at the fineness its distance asks for and solid to a body. Let go when the island is far behind.
public interface ICastleStands
{
    CastleHanded.Isle Isle { get; }
    Transform Root { get; }
    IReadOnlyList<CastleTownInWorld.Moves> Moving { get; }
    bool Ready { get; }
    System.Func<bool> ByDay { set; }
}

public sealed class CastleTownInWorld : MonoBehaviour, ICastleStands
{
    public const float LookEvery = 0.25f, SeenFrom = CitySkyline.From, FadesOver = CitySkyline.FadesOver, WholeWithin = 3000f, LetGoPast = 4500f, SolidWithin = 260f;

    sealed class Hung
    {
        public CastlePieces.Square square;
        public Transform on;
        public readonly Transform[] levels = new Transform[CastlePieces.Levels];
        public readonly int[] skins = new int[CastlePieces.Levels];
        public readonly bool[] whole = new bool[CastlePieces.Levels];
        public readonly Task<List<CastlePieces.Skin>>[] cutting = new Task<List<CastlePieces.Skin>>[CastlePieces.Levels];
        public Task<CastlePieces.Skin> joining;
        public Task<(List<Vector3>, List<int>)> standing;
        public Mesh solid;
        public Task cooked;
        public bool stands;
        public float away, turn;
    }

    Islands isles;
    CastleHanded.Isle isle;
    Task<CastleFar> seeing;
    Task<CastlePieces> making;
    double makingFrom;
    CastleFar far;
    CastlePieces pieces;
    CastleDrawn drawn;
    CastleRoomsShown rooms;
    CastleLightKept light;
    RaisedIsland raised;
    Transform root;
    readonly List<Hung> hung = new();
    readonly CastleAtRest rest = new();
    System.Func<bool> late;
    System.Func<IslandPlan, bool> unlaidBefore;
    float nextLook;
    bool beside, broken;
    readonly List<Moves> moves = new();

    public sealed class Moves
    {
        public CastleTurning of;
        public Transform on;
        public float reach;
    }

    public CastleHanded.Isle Isle => isle;
    public Transform Root => root;
    public IReadOnlyList<Moves> Moving => moves;
    public Vector3 Origin => root != null ? root.position : Vector3.zero;

    public bool Ready { get; private set; }
    System.Func<bool> byDay = () => true;
    float burns = -1f;
    public System.Func<bool> ByDay { set => byDay = value; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleSwitch.On || CastleHanded.Current == null) return;
        var go = new GameObject("The castle town");
        DontDestroyOnLoad(go);
        go.AddComponent<CastleTownInWorld>();
    }

    void Awake()
    {
        unlaidBefore = Islands.UnlaidIsle;
        Islands.UnlaidIsle = Unlaid;
    }

    void OnDestroy()
    {
        if (Islands.UnlaidIsle == Unlaid) Islands.UnlaidIsle = unlaidBefore;
        NotBeside();
        LetGo();
    }

    bool Unlaid(IslandPlan plan) => unlaidBefore != null && unlaidBefore(plan) || isle != null && !broken && isle.Grounded(plan.made) && !Ready;

    void Update()
    {
        using var cost = Cost.Of("CastleTownInWorld.Update");
        if (isles == null) isles = FindFirstObjectByType<Islands>();
        var cam = Camera.main;
        if (broken || isles == null || cam == null || IslandPlan.SourceAlone) return;
        Taken();
        var eye = cam.transform.position;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LookEvery);
            Look(eye);
        }
        if (root == null) return;
        root.gameObject.SetActive(isles.ShowsNear(raised.plan));
        Hang(eye - root.position, cam.transform.forward);
        Turn(eye - root.position);
        burns = CastleLooks.Burns(burns, byDay(), GameClock.Step);
        drawn.LampsBurn(burns);
        rooms.Show(eye - root.position, byDay());
    }

    void Look(Vector3 eye)
    {
        isle ??= CastleHanded.Current.Of(isles.seed);
        if (isle == null) return;
        float away = World.Distance(isle.centre, new Vector2(eye.x, eye.z)) - CastleIsleLand.Reach;
        if (away > SeenFrom) NotBeside();
        else if (far == null) seeing ??= LowWork.OutOfSight(() => isle.Far);
        else if (!beside) beside = FarShapes.Beside(isle.centre, CastleDrawn.Far(far), null, null, SeenFrom, FadesOver, far.highest);
        if (raised != null && !StillRaised()) LetGo();
        if (away > LetGoPast && raised == null) pieces = null;
        if (away < WholeWithin && pieces == null && making == null)
        {
            makingFrom = GameClock.WorkerSeconds;
            var file = DarkPlaces.On ? Resources.Load<TextAsset>(CastleLightKept.Folder + "/" + CastleLightKept.File) : null;
            byte[] lit = file != null ? file.bytes : null;
            making = LowWork.First(() => Whole(lit));
        }
        if (pieces == null || raised != null) return;
        foreach (var b in isles.Raised)
            if (b.root != null && isle.Grounded(b.plan.made))
            {
                Raise(b);
                return;
            }
    }

    CastlePieces Whole(byte[] lit)
    {
        far ??= isle.Far;
        var town = new CastleTown(isle.Plan);
        new CastlePaving(isle.Plan, town.mason).Lay();
        light = lit != null ? CastleLightKept.Read(lit) : null;
        if (light != null && !light.Fits(isle.Plan.rooms)) light = null;
        if (light == null && DarkPlaces.On) Debug.LogWarning("CASTLE the light kept for its rooms is not theirs: it is laid anew, which takes minutes (core/Experiments/E1824, light)");
        return new CastlePieces(town.Faces, isle.Plan, DarkPlaces.On && light == null);
    }

    void Taken()
    {
        if (seeing is { IsCompleted: true }) far = Done(ref seeing);
        if (making is not { IsCompleted: true }) return;
        pieces = Done(ref making);
        if (pieces != null) Debug.Log(string.Format(CultureInfo.InvariantCulture, "CASTLE made on a worker in {0:0.0} s: {1} squares, {2} colours", GameClock.WorkerSeconds - makingFrom, pieces.squares.Count, pieces.looks.Colours.Count));
    }

    T Done<T>(ref Task<T> task) where T : class
    {
        var done = task;
        task = null;
        if (!done.IsFaulted) return done.Result;
        Debug.LogException(done.Exception);
        broken = true;
        return null;
    }

    bool StillRaised()
    {
        foreach (var b in isles.Raised)
            if (b == raised) return b.root != null;
        return false;
    }

    void Raise(RaisedIsland b)
    {
        raised = b;
        drawn = new CastleDrawn(pieces.looks);
        root = new GameObject("The castle town, laid").transform;
        root.SetParent(transform, false);
        root.position = new Vector3(b.plan.centre.x, 0f, b.plan.centre.y);
        foreach (var square in pieces.squares)
        {
            var on = new GameObject($"Square {square.x} {square.z}").transform;
            on.SetParent(root, false);
            hung.Add(new Hung { square = square, on = on });
        }
        rooms = new CastleRoomsShown(root, pieces, isle.Plan.rooms, light);
        foreach (var m in pieces.moving)
        {
            var on = new GameObject("What moves, " + m.of.part).transform;
            on.SetParent(root, false);
            on.localPosition = m.of.at;
            foreach (var skin in m.cut.skins[CastlePieces.Near]) drawn.Hung(on, skin, m.of.part is CastlePart.Turns or CastlePart.Leaf);
            if (m.of.part == CastlePart.Flies) on.gameObject.SetActive(false);
            moves.Add(new Moves { of = m.of, on = on, reach = m.reach });
        }
    }

    public static float SeenTo(CastlePart part) => part switch { CastlePart.Turns => 950f, CastlePart.Leaf => 700f, CastlePart.Chain => 160f, _ => 60f };

    void Turn(Vector3 eye)
    {
        float t = (float)(GameClock.World % 3600.0);
        foreach (var m in moves)
        {
            if (m.of.part == CastlePart.Flies) continue;
            bool seen = (m.of.at - eye).magnitude < SeenTo(m.of.part) + m.reach;
            if (m.of.part != CastlePart.Leaf && m.on.gameObject.activeSelf != seen) m.on.gameObject.SetActive(seen);
            if (seen && m.of.part == CastlePart.Turns) Pose(m, CastlePosed.Turns(m.of, t));
        }
    }

    public static void Pose(Moves m, CastlePosed at)
    {
        m.on.localPosition = at.at;
        m.on.localRotation = at.turn;
        m.on.localScale = Vector3.one * at.size;
    }

    void Hang(Vector3 eye, Vector3 forward)
    {
        if (rest.Rests(eye) || !FrameShare.Now.Begin("CastleTownInWorld.Hang", GameClock.Frame, GameClock.WorkerSeconds)) return;
        Hangs(eye, forward);
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    void Hangs(Vector3 eye, Vector3 forward)
    {
        foreach (var h in hung) (h.away, h.turn) = (h.square.Away(eye), h.square.Turn(eye, forward));
        hung.Sort(static (a, b) => a.turn.CompareTo(b.turn));
        late ??= Late;
        rest.Begin(eye);
        bool whole = true;
        foreach (var h in hung)
        {
            bool shown = true;
            foreach (int level in CastlePieces.Shown(h.away))
            {
                if (!Late()) Level(h, level, late);
                shown &= IsHung(h, level);
            }
            whole &= shown;
            if (shown) Show(h);
            if (!Late() && !h.stands) Stand(h);
            if (h.away < SolidWithin) whole &= h.stands;
            rest.Saw(h.away, shown && h.stands);
        }
        if (!whole || Ready) return;
        Ready = true;
        Debug.Log($"CASTLE laid on its isle: {hung.Count} squares, {drawn.Materials} materials, {pieces.Kept / 1048576} MB of faces kept");
    }

    static bool Late() => !FrameShare.Now.Left(GameClock.WorkerSeconds);

    static bool IsHung(Hung h, int level) => h.whole[level];

    void Level(Hung h, int level, System.Func<bool> late)
    {
        if (h.whole[level]) return;
        if (h.levels[level] == null)
        {
            h.levels[level] = new GameObject("Fineness " + level).transform;
            h.levels[level].SetParent(h.on, false);
            h.levels[level].gameObject.SetActive(false);
        }
        var from = pieces;
        h.cutting[level] ??= LowWork.First(() => from.Cut(h.square, level));
        if (!Come(h.cutting[level], out var skins)) return;
        bool shades = level is not (CastlePieces.Hand or CastlePieces.Sky), together = level == CastlePieces.Near;
        while (h.skins[level] < skins.Count)
        {
            var skin = skins[h.skins[level]++];
            drawn.Hung(h.levels[level], skin, shades && !(together && drawn.Hides(skin)));
            if (late()) return;
        }
        if (together && !Joined(h, skins)) return;
        h.whole[level] = true;
        h.cutting[level] = null;
    }

    bool Joined(Hung h, List<CastlePieces.Skin> skins)
    {
        if (h.joining == null)
        {
            var hiding = skins.FindAll(drawn.Hides);
            h.joining = LowWork.First(() => CastlePieces.Together(hiding));
        }
        if (!Come(h.joining, out var all)) return false;
        if (all.tris.Count > 0) drawn.Together(h.levels[CastlePieces.Near], all, true);
        h.joining = null;
        return true;
    }

    static bool Come<T>(Task<T> asked, out T made) where T : new()
    {
        made = default;
        if (!asked.IsCompleted) return false;
        if (asked.IsFaulted) Debug.LogException(asked.Exception);
        made = asked.IsFaulted ? new T() : asked.Result;
        return true;
    }

    void Show(Hung h)
    {
        var shown = CastlePieces.Shown(h.away);
        for (int level = 0; level < CastlePieces.Levels; level++)
        {
            if (h.levels[level] == null) continue;
            bool on = System.Array.IndexOf(shown, level) >= 0;
            if (h.levels[level].gameObject.activeSelf != on) h.levels[level].gameObject.SetActive(on);
            if (!on && h.away > CastleAtRest.KeptTimes * CastleAtRest.Till(level)) Dropped(h, level);
        }
    }

    void Dropped(Hung h, int level)
    {
        foreach (var filter in h.levels[level].GetComponentsInChildren<MeshFilter>(true)) drawn.Drop(filter.sharedMesh);
        Destroy(h.levels[level].gameObject);
        h.levels[level] = null;
        h.skins[level] = 0;
        h.whole[level] = false;
        h.cutting[level] = null;
        if (level == CastlePieces.Near) h.joining = null;
    }

    void Stand(Hung h)
    {
        if (!h.square.Solid)
        {
            h.stands = true;
            return;
        }
        if (h.cooked == null)
        {
            h.standing ??= LowWork.First(() => CastlePieces.SolidOf(h.square));
            if (!h.standing.IsCompleted) return;
            h.solid = drawn.Solid(h.standing.IsFaulted ? (new List<Vector3>(), new List<int>()) : h.standing.Result);
            h.standing = null;
            var id = h.solid.GetEntityId();
            h.cooked = LowWork.Run(() => Physics.BakeMesh(id, false));
            return;
        }
        if (!h.cooked.IsCompleted) return;
        if (h.cooked.IsFaulted) Debug.LogException(h.cooked.Exception);
        h.on.gameObject.AddComponent<MeshCollider>().sharedMesh = h.solid;
        h.stands = true;
    }

    void NotBeside()
    {
        if (beside) FarShapes.NotBeside(isle.centre);
        beside = false;
    }

    void LetGo()
    {
        foreach (var h in hung) h.cooked?.Wait();
        hung.Clear();
        rest.Stir();
        moves.Clear();
        if (root != null) Destroy(root.gameObject);
        drawn?.Drop();
        rooms?.Drop();
        rooms = null;
        (root, drawn, raised, Ready) = (null, null, null, false);
    }
}
