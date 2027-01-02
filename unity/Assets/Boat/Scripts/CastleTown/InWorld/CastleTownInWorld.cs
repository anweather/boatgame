using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The castle town in play (#1824), only with -castle-town: made on a worker as its island comes near, seen over the sea as one coarse shape beside the island's own, and once the island is raised hung a piece at a time, the nearest first and what is past some forty metres behind one last (Square.Turn), a little each frame, each square at the fineness its distance asks for and as many squares in one piece as stand at the same (CastleGathered; a block of ground changes from one set of pieces to the next in one frame, CastleBlock), and solid to a body. Let go when the island is far behind.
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
        public Task<(List<Vector3>, List<int>)> standing;
        public Mesh solid;
        public Task cooked;
        public bool stands;
        public float away, turn;
    }

    sealed class Drawn
    {
        public CastleGathered.Piece piece;
        public List<CastlePieces.Square> squares;
        public Task<CastlePacked> packing;
        public MeshRenderer hung;
        public bool whole;
    }

    sealed class Block
    {
        public readonly List<Hung> squares = new();
        public readonly CastleBlock turn = new();
        public readonly Dictionary<CastleGathered.Piece, Drawn> pieces = new();
        public float waits;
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
    readonly List<Block> blocks = new();
    readonly List<CastleGathered.Piece> gone = new();
    readonly List<(CastlePieces.Square square, float away)> asked = new();
    Transform laid;
    readonly CastleAtRest rest = new();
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
        laid = new GameObject("Its pieces").transform;
        laid.SetParent(root, false);
        var blockOf = new Dictionary<(int, int), Block>();
        foreach (var square in pieces.squares)
        {
            var on = new GameObject($"Square {square.x} {square.z}").transform;
            on.SetParent(root, false);
            var h = new Hung { square = square, on = on };
            hung.Add(h);
            var at = (CastleGathered.Block(square.x), CastleGathered.Block(square.z));
            if (!blockOf.TryGetValue(at, out var block)) blocks.Add(blockOf[at] = block = new Block());
            block.squares.Add(h);
        }
        rooms = new CastleRoomsShown(root, pieces, isle.Plan.rooms, light);
        foreach (var m in pieces.moving)
        {
            var on = new GameObject("What moves, " + m.of.part).transform;
            on.SetParent(root, false);
            on.localPosition = m.of.at;
            drawn.Hung(on, CastlePacked.Of(m.cut.skins[CastlePieces.Near]), m.of.part is CastlePart.Turns or CastlePart.Leaf, false);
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
        foreach (var b in blocks)
        {
            b.waits = float.MaxValue;
            foreach (var h in b.squares)
            {
                (h.away, h.turn) = (h.square.Away(eye), h.square.Turn(eye, forward));
                b.waits = Mathf.Min(b.waits, h.turn);
            }
            b.squares.Sort(static (a, c) => a.turn.CompareTo(c.turn));
        }
        blocks.Sort(static (a, b) => a.waits.CompareTo(b.waits));
        rest.Begin(eye);
        bool whole = true;
        foreach (var b in blocks)
        {
            bool shown = Gathered(b);
            whole &= shown;
            foreach (var h in b.squares)
            {
                if (!Late() && !h.stands) Stand(h);
                if (h.away < SolidWithin) whole &= h.stands;
                rest.Saw(h.away, shown && h.stands);
            }
        }
        if (!whole || Ready) return;
        Ready = true;
        Debug.Log($"CASTLE laid on its isle: {hung.Count} squares, {drawn.Materials} materials, {pieces.Kept / 1048576} MB of faces kept");
    }

    static bool Late() => !FrameShare.Now.Left(GameClock.WorkerSeconds);

    bool Gathered(Block b)
    {
        asked.Clear();
        foreach (var h in b.squares) asked.Add((h.square, h.away));
        bool settled = b.turn.Asks(asked);
        bool ready = true;
        for (int k = 0; k < b.turn.Next.Count; k++)
        {
            var piece = b.turn.Next[k];
            if (!b.pieces.TryGetValue(piece, out var d)) b.pieces[piece] = d = new Drawn { piece = piece, squares = Within(b, piece) };
            if (!d.whole && !Late()) Made(d);
            ready &= d.whole;
        }
        if (ready && b.turn.Turns())
            foreach (var d in b.pieces.Values)
                if (d.hung != null) d.hung.gameObject.SetActive(b.turn.Shows(d.piece));
        gone.Clear();
        foreach (var d in b.pieces.Values)
            if (b.turn.LetsGo(d.piece, Away(b, d.piece))) gone.Add(d.piece);
        foreach (var piece in gone) Dropped(b, piece);
        return ready && settled;
    }

    static List<CastlePieces.Square> Within(Block b, CastleGathered.Piece piece)
    {
        var its = new List<CastlePieces.Square>();
        foreach (var h in b.squares)
            if (piece.Holds(h.square.x, h.square.z)) its.Add(h.square);
        return its;
    }

    static float Away(Block b, CastleGathered.Piece piece)
    {
        float least = float.MaxValue;
        foreach (var h in b.squares)
            if (piece.Holds(h.square.x, h.square.z)) least = Mathf.Min(least, h.away);
        return least;
    }

    static Task<CastlePacked> Packing(CastlePieces from, Drawn d) => LowWork.First(() => CastlePacked.Of(from.Cut(d.squares, d.piece.level)));

    void Made(Drawn d)
    {
        d.packing ??= Packing(pieces, d);
        if (!d.packing.IsCompleted) return;
        if (d.packing.IsFaulted) Debug.LogException(d.packing.Exception);
        else d.hung = drawn.Hung(laid, d.packing.Result, d.piece.level is not (CastlePieces.Hand or CastlePieces.Sky), d.piece.level == CastlePieces.Near);
        if (d.hung != null) d.hung.gameObject.SetActive(false);
        d.packing = null;
        d.whole = true;
    }

    void Dropped(Block b, CastleGathered.Piece piece)
    {
        if (b.pieces[piece].hung is { } was && was != null)
        {
            drawn.Drop(was.GetComponent<MeshFilter>().sharedMesh);
            Destroy(was.gameObject);
        }
        b.pieces.Remove(piece);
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
        blocks.Clear();
        rest.Stir();
        moves.Clear();
        if (root != null) Destroy(root.gameObject);
        drawn?.Drop();
        rooms?.Drop();
        rooms = null;
        (root, drawn, raised, Ready) = (null, null, null, false);
    }
}
