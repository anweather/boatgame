using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The castle island as it stands near by in the played world (#1823), only with -castle-isle: once its ground is raised and somebody is within ComesAt metres its pieces are worked out on workers (CastleIslePieces, CastleFirmLaid, CastleStands), then laid under the island a few milliseconds a frame: what is firm first, joined into a shape a square and cooked beside the game, then what is built, each in a look of the material library, then the waters; the plants are drawn by CastlePlantsDrawn. Each piece is shown between its own two distances. All of it goes with the island when the island is let go.
public sealed class CastleInWorld : MonoBehaviour, ICastleStanding
{
    public const float ComesAt = 1600f, LooksEvery = 0.2f;
    static readonly int NightId = Shader.PropertyToID("_CastleNight"), RunsId = Shader.PropertyToID("_CastleRuns");

    sealed class Worked
    {
        public CastleIslePieces pieces;
        public CastleFirmLaid firm;
        public CastleStands stands;
        public CastleTreads treads;
        public CastleHeard heard;
    }

    readonly List<(Renderer drawn, Bounds box, float from, float to)> shown = new();
    readonly List<Object> kept = new();
    public bool Ready => root != null && laying == null;
    public Transform Root => Ready ? root : null;
    public List<Vector3> Lamps => CastleIslesHanded.Whole.lamps.ConvertAll(l => l.at);

    Material looks;
    Transform cane;
    CastleHeard heard;

    public CastleHeard Heard => Ready ? heard : null;
    CastleLively lively;
    float night;

    public void Darkens(float by)
    {
        night = by;
        if (looks != null) looks.SetFloat(NightId, by);
        plants?.Darkens(by);
    }

    Task<Worked> working;
    Task<byte[]> painting;
    readonly List<(Mesh mesh, Task cooked)> cooking = new();
    static readonly object waits = new();
    float began;
    Islands islands;
    RaisedIsland island;
    Transform root;
    IEnumerator laying;
    CastlePlantsDrawn plants;
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleIsleSwitch.On) return;
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (FindAnyObjectByType<Islands>() is not { } here || FindAnyObjectByType<CastleInWorld>() != null) return;
        var go = new GameObject("The castle island");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<CastleInWorld>().islands = here;
    }

    static Worked Work(CastleSpared spared)
    {
        var isle = CastleIslesHanded.Whole;
        var made = new Worked();
        var parts = new System.Action[]
        {
            () => made.treads = new CastleTreads(isle, spared),
            () => made.stands = new CastleStands(isle.woods, isle.lamps.ConvertAll(l => l.at)),
            () => made.pieces = new CastleIslePieces(isle),
            () => made.firm = new CastleFirmLaid(CastleFirm.All(isle.Solids())),
            () => made.heard = new CastleHeard(isle),
        };
        LowWork.For(0, parts.Length, k => parts[k]());
        return made;
    }

    RaisedIsland Raised()
    {
        foreach (var b in islands.Raised)
            if (b.Stands && CastleIslesHanded.Current.Under(b.plan.made) != null) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("CastleInWorld.Update");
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
        lively?.Draw(eye.transform, root.position);
        if (cane != null) cane.localRotation = Quaternion.Euler(0f, -CastleIslesHanded.Whole.spout.degrees, 0f) * Quaternion.Euler(0f, 0f, CastleSpout.Lean(GameClock.World));
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        Shown(eye.transform.position - root.position);
    }

    void Comes(Vector3 eye)
    {
        if (island != null) LetGo();
        if (Raised() is not { } b || (b.root.transform.position - eye).magnitude > ComesAt) return;
        if (working == null)
        {
            began = GameClock.RealFrameTime;
            painting = LowWork.Run(CastlePlantsDrawn.Painted);
            working = LowWork.Run(() => Work(CastleIslesHanded.Current.Under(b.plan.made).Spared));
        }
        if (!working.IsCompleted) return;
        if (working.IsFaulted)
        {
            Debug.LogException(working.Exception);
            enabled = false;
            return;
        }
        island = b;
        root = new GameObject("What stands on the castle island").transform;
        root.SetParent(b.root.transform, false);
        laying = Laying(working.Result);
    }

    System.Action<double> layTill;

    void Lay() => InTurn.Lay("CastleInWorld.Lay", 0.0, layTill ??= LayTill);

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
        float from = GameClock.RealFrameTime;
        foreach (var cell in w.firm.cells)
        {
            Cook(Firm(cell));
            yield return null;
        }
        looks = Kept("Castle built");
        foreach (var p in w.pieces.pieces)
        {
            Built(p);
            yield return null;
        }
        Cane();
        yield return null;
        var trod = Kept("Castle ground");
        foreach (var p in w.treads.pieces)
        {
            Trod(p, trod);
            yield return null;
        }
        Material still = Kept("Castle water"), runs = Kept("Castle water");
        runs.SetFloat(RunsId, 1f);
        foreach (var p in w.pieces.waters)
        {
            Wet(p, p.runs ? runs : still);
            yield return null;
        }
        foreach (var (mesh, cooked) in cooking)
        {
            while (!cooked.IsCompleted) yield return waits;
            Child("Firm").gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            yield return null;
        }
        cooking.Clear();
        plants = new CastlePlantsDrawn(w.stands, Lamps, painting);
        plants.Darkens(night);
        yield return null;
        lively = CastleLively.Read();
        heard = w.heard;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "CASTLE ISLE laid in {0:0.0} s, {1:0.0} s after somebody came near: {2} firm shapes, {3} pieces", GameClock.RealFrameTime - from, GameClock.RealFrameTime - began, w.firm.cells.Count, shown.Count));
    }

    Transform Child(string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root, false);
        return t;
    }

    void Cook(Mesh mesh)
    {
        var id = mesh.GetEntityId();
        cooking.Add((mesh, LowWork.Run(() => Physics.BakeMesh(id, false))));
    }

    Mesh Firm(CastleFirmLaid.Cell cell)
    {
        var mesh = new Mesh { name = "Castle isle, firm", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(cell.at);
        mesh.SetTriangles(cell.tris, 0);
        kept.Add(mesh);
        return mesh;
    }

    Material Kept(string name)
    {
        var made = new Material(Resources.Load<Material>(name)) { name = name + ", here", hideFlags = HideFlags.DontSave };
        kept.Add(made);
        return made;
    }

    void Built(CastleIslePieces.Piece p)
    {
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        mesh.SetColors(p.colour);
        mesh.SetUVs(0, p.laid);
        Show(p.name, mesh, looks, p.low, p.high, p.from, p.to);
        if (p.solid) Cook(mesh);
    }

    void Cane()
    {
        var p = CastleIslePieces.Cut("a cane that tips", CastleSpout.Cane());
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        mesh.SetColors(p.colour);
        mesh.SetUVs(0, p.laid);
        cane = RaisedIsland.Part(root, p.name, mesh, looks).transform;
        cane.localPosition = CastleIslesHanded.Whole.spout.at + Vector3.up * CastleSpout.High;
    }

    void Trod(CastleTreads.Piece p, Material look)
    {
        var mesh = Made("trodden ground", p.at, p.up, p.tris, p.low, p.high);
        mesh.SetColors(p.cover);
        mesh.SetUVs(0, p.more);
        Show("Trodden ground", mesh, look, p.low, p.high, 0f, 1e9f).shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void Wet(CastleIslePieces.Water p, Material look)
    {
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        mesh.SetUVs(0, p.uv);
        mesh.SetColors(p.colour);
        Show(p.name, mesh, look, p.low, p.high, 0f, 1e9f).shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    Mesh Made(string name, List<Vector3> at, List<Vector3> up, List<int> tris, Vector3 low, Vector3 high)
    {
        var mesh = new Mesh { name = "Castle isle, " + name, hideFlags = HideFlags.DontSave, indexFormat = at.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(at);
        mesh.SetNormals(up);
        mesh.SetTriangles(tris, 0, false);
        mesh.bounds = new Bounds((low + high) * 0.5f, high - low);
        kept.Add(mesh);
        return mesh;
    }

    MeshRenderer Show(string name, Mesh mesh, Material material, Vector3 low, Vector3 high, float from, float to)
    {
        var drawn = RaisedIsland.Part(root, name, mesh, material);
        shown.Add((drawn, new Bounds((low + high) * 0.5f, high - low), from, to));
        return drawn;
    }

    void Shown(Vector3 eye)
    {
        foreach (var (drawn, box, from, to) in shown)
        {
            float off = Mathf.Sqrt(box.SqrDistance(eye));
            bool on = off >= from && off < to && off < CastleIsleFar.From;
            if (drawn.enabled != on) drawn.enabled = on;
        }
    }

    void LetGo()
    {
        plants?.Release();
        lively?.Release();
        foreach (var (_, cooked) in cooking) cooked.Wait();
        foreach (var o in kept) Destroy(o);
        kept.Clear();
        shown.Clear();
        cooking.Clear();
        (island, plants, laying, working, looks, lively, painting) = (null, null, null, null, null, null, null);
        (cane, heard) = (null, null);
    }

    void OnDestroy() => LetGo();
}
