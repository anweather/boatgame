using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The dam and its lake as they stand near by in the played world (702), only with -dam-isle: once the ground is raised and somebody is within ComesAt metres its pieces are worked out on workers, then laid under the island in the one budget a picture has for all that is brought in (InTurn): what is firm first, cooked beside the game, then the wall, the houses and the ground close by; the plants by CastlePlantsDrawn, the waters by DamWatersShown. All of it goes with the island when the island is let go.
public sealed class DamInWorld : MonoBehaviour
{
    public const float ComesAt = 1500f, LooksEvery = 0.2f;

    sealed class Worked
    {
        public readonly List<CastleIslePieces.Piece> pieces = new();
        public CastleFirmLaid firm;
        public CastleStands stands;
        public DamGround ground;
        public DamSheets.Sheet lake, stream, overflow;
        public DamFalls falls;
    }

    readonly List<(Renderer drawn, Bounds box)> shown = new();
    readonly List<Object> kept = new();
    readonly List<(Mesh mesh, Task cooked)> cooking = new();
    static readonly object waits = new();

    Task<Worked> working;
    Task<byte[]> painting;
    Islands islands;
    RaisedIsland island;
    Transform root;
    IEnumerator laying;
    CastlePlantsDrawn plants;
    float nextLook, began;

    public bool Ready => root != null && laying == null;
    public Transform Root => Ready ? root : null;
    public Transform Wheel { get; private set; }
    public Transform Beam { get; private set; }
    public Transform Barge { get; private set; }
    public Transform Boat { get; private set; }
    public DamWatersShown Waters { get; private set; }
    public Material Bed { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!DamSwitch.On) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (FindAnyObjectByType<Islands>() is not { } here || FindAnyObjectByType<DamInWorld>() != null) return;
        var go = new GameObject("The dam and its lake");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<DamInWorld>().islands = here;
        go.AddComponent<DamInPlay>();
    }

    static Worked Work()
    {
        var isle = DamIslesHanded.Whole;
        var made = new Worked();
        var parts = new System.Action[]
        {
            () => made.ground = new DamGround(isle),
            () => made.stands = new CastleStands(isle.woods.all, new List<Vector3>()),
            () => made.pieces.AddRange(isle.InGame().ConvertAll(b => CastleIslePieces.Cut(b.name, b.shape))),
            () => made.firm = new CastleFirmLaid(CastleFirm.All(isle.FirmInGame())),
            () => (made.lake, made.stream, made.overflow) = (DamSheets.Lake(isle.land), DamSheets.Stream(isle.land), DamSheets.Overflow()),
            () => made.falls = new DamFalls(isle),
        };
        LowWork.For(0, parts.Length, k => parts[k]());
        return made;
    }

    RaisedIsland Raised()
    {
        foreach (var b in islands.Raised)
            if (b.Stands && DamIslesHanded.Current.Under(b.plan.made) != null) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("DamInWorld.Update");
        var eye = Camera.main;
        if (eye == null || islands == null) return;
        if (root == null)
        {
            if (!GameClock.Reached(nextLook)) return;
            nextLook = GameClock.Next(LooksEvery);
            Comes(eye.transform.position);
            return;
        }
        if (laying != null) Lay();
        plants?.Draw(eye, root.position);
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        foreach (var (drawn, box) in shown)
        {
            bool on = box.SqrDistance(eye.transform.position - root.position) < DamIsleFar.From * DamIsleFar.From;
            if (drawn.enabled != on) drawn.enabled = on;
        }
    }

    void Comes(Vector3 eye)
    {
        if (island != null) LetGo();
        if (Raised() is not { } b || (b.root.transform.position - eye).magnitude > ComesAt) return;
        if (working == null)
        {
            began = GameClock.RealFrameTime;
            painting = LowWork.Run(CastlePlantsDrawn.Painted);
            working = LowWork.Run(Work);
        }
        if (!working.IsCompleted) return;
        if (working.IsFaulted)
        {
            Debug.LogException(working.Exception);
            enabled = false;
            return;
        }
        island = b;
        root = new GameObject("What stands at the dam").transform;
        root.SetParent(b.root.transform, false);
        laying = Laying(working.Result);
    }

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("DamInWorld.Lay", 0.0, layTill ??= LayTill);

    void LayTill(double until)
    {
        while (GameClock.WorkerSeconds < until)
        {
            if (!laying.MoveNext())
            {
                laying = null;
                return;
            }
            if (laying.Current == waits) return;
        }
    }

    IEnumerator Laying(Worked w)
    {
        foreach (var cell in w.firm.cells)
        {
            Cook(cell);
            yield return null;
        }
        var isle = DamIslesHanded.Whole;
        Material stone = Kept("Dam built"), trod = Kept("Castle ground");
        Bed = Kept("Dam bed");
        foreach (var p in w.pieces)
        {
            Show(p.name, Built(p), stone, p.low, p.high);
            yield return null;
        }
        Wheel = Moves("The great wheel", isle.gate.wheel, stone, isle.gate.wheelAt, -isle.gate.degrees);
        Beam = Moves("The toothed beam", isle.gate.beam, stone, isle.gate.beamAt, -isle.gate.degrees);
        Barge = Moves("The old barge", isle.barge, stone, Vector3.zero, 0f);
        var hull = Barge.gameObject.AddComponent<BoxCollider>();
        (hull.center, hull.size) = (new Vector3(0f, 0.1f, 0f), new Vector3(3f, 0.9f, 8f));
        Boat = Moves("The small boat on the lake", isle.boat, stone, Vector3.zero, 0f);
        yield return null;
        foreach (var p in w.ground.pieces)
        {
            Trod(p, p.bed ? Bed : trod);
            yield return null;
        }
        foreach (var (mesh, cooked) in cooking)
        {
            while (!cooked.IsCompleted) yield return waits;
            var firm = new GameObject("Firm");
            firm.transform.SetParent(root, false);
            firm.AddComponent<MeshCollider>().sharedMesh = mesh;
            yield return null;
        }
        cooking.Clear();
        plants = new CastlePlantsDrawn(w.stands, new List<Vector3>(), painting);
        yield return null;
        Waters = new DamWatersShown(root, w.lake, w.stream, w.overflow, w.falls, Kept("Castle water"), Kept("Castle water"), Kept("Castle water"));
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "DAM ISLE stands {0:0.0} s after somebody came near: {1} firm shapes, {2} pieces", GameClock.RealFrameTime - began, w.firm.cells.Count, shown.Count));
    }

    void Cook(CastleFirmLaid.Cell cell)
    {
        var mesh = new Mesh { name = "Dam isle, firm", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(cell.at);
        mesh.SetTriangles(cell.tris, 0);
        kept.Add(mesh);
        var id = mesh.GetEntityId();
        cooking.Add((mesh, LowWork.Run(() => Physics.BakeMesh(id, false))));
    }

    Material Kept(string name)
    {
        var made = new Material(Resources.Load<Material>(name)) { name = name + ", at the dam", hideFlags = HideFlags.DontSave };
        kept.Add(made);
        return made;
    }

    Mesh Built(CastleIslePieces.Piece p)
    {
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        mesh.SetColors(p.colour);
        mesh.SetUVs(0, p.laid);
        return mesh;
    }

    Transform Moves(string name, CastleShape shape, Material material, Vector3 at, float turned)
    {
        var part = RaisedIsland.Part(root, name, Built(CastleIslePieces.Cut(name, shape)), material);
        part.transform.localPosition = at;
        part.transform.localRotation = Quaternion.Euler(0f, turned, 0f);
        return part.transform;
    }

    void Trod(DamGround.Piece p, Material look)
    {
        var mesh = Made(p.bed ? "the lake's bed" : "trodden ground", p.at, p.up, p.tris, p.low, p.high);
        mesh.SetColors(p.cover);
        mesh.SetUVs(0, p.more);
        Show(p.bed ? "The lake's bed" : "Trodden ground", mesh, look, p.low, p.high).shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    Mesh Made(string name, List<Vector3> at, List<Vector3> up, List<int> tris, Vector3 low, Vector3 high)
    {
        var mesh = new Mesh { name = "Dam isle, " + name, hideFlags = HideFlags.DontSave, indexFormat = at.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(at);
        mesh.SetNormals(up);
        mesh.SetTriangles(tris, 0, false);
        mesh.bounds = new Bounds((low + high) * 0.5f, high - low);
        kept.Add(mesh);
        return mesh;
    }

    MeshRenderer Show(string name, Mesh mesh, Material material, Vector3 low, Vector3 high)
    {
        var drawn = RaisedIsland.Part(root, name, mesh, material);
        shown.Add((drawn, new Bounds((low + high) * 0.5f, high - low)));
        return drawn;
    }

    void LetGo()
    {
        plants?.Release();
        Waters?.Release();
        foreach (var (_, cooked) in cooking) cooked.Wait();
        foreach (var o in kept) Destroy(o);
        kept.Clear();
        shown.Clear();
        cooking.Clear();
        (island, plants, laying, working, painting, Waters, Bed) = (null, null, null, null, null, null, null);
        (Wheel, Beam, Barge, Boat) = (null, null, null, null);
    }

    void OnDestroy() => LetGo();
}
