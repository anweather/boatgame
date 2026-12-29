using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The castle island as it stands near by in the played world (#1823), only with -castle-isle: once its ground is raised and somebody is within ComesAt metres its pieces are worked out on a worker (CastlePieces, CastleFirm, CastleStands), then laid under the island a few milliseconds a frame: what is firm first, then what is built, each in a look of the material library, then the waters; the plants are drawn by CastlePlantsDrawn. Each piece is shown between its own two distances. All of it goes with the island when the island is let go.
public sealed class CastleInWorld : MonoBehaviour
{
    public const float ComesAt = 1600f, LooksEvery = 0.2f, LaysMs = 2.5f, MeanSide = 8f, StillKind = 3f, RunsKind = 2f, Thick = 0.55f;
    static readonly int KindId = Shader.PropertyToID("_Kind");

    sealed class Worked
    {
        public CastlePieces pieces;
        public List<CastleFirm> firm;
        public CastleStands stands;
    }

    readonly List<(Renderer drawn, Bounds box, float from, float to)> shown = new();
    readonly List<Object> kept = new();
    readonly Dictionary<CastleWear, Material> wears = new();
    Task<Worked> working;
    Islands islands;
    RaisedIsland island;
    Transform root;
    IEnumerator laying;
    CastlePlantsDrawn plants;
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleSwitch.On) return;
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

    static Worked Work()
    {
        var isle = CastleIslesHanded.Whole;
        return new Worked { pieces = new CastlePieces(isle), firm = CastleFirm.All(isle.Solids()), stands = new CastleStands(isle.woods) };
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
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        Shown(eye.transform.position - root.position);
    }

    void Comes(Vector3 eye)
    {
        if (island != null) LetGo();
        if (Raised() is not { } b || (b.root.transform.position - eye).magnitude > ComesAt) return;
        working ??= LowWork.Run(Work);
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

    void Lay()
    {
        double until = GameClock.WorkerSeconds + LaysMs * 0.001;
        while (GameClock.WorkerSeconds < until)
            if (!laying.MoveNext())
            {
                laying = null;
                return;
            }
    }

    IEnumerator Laying(Worked w)
    {
        float from = GameClock.RealFrameTime;
        var solid = Child("Firm");
        foreach (var f in w.firm)
        {
            Firm(solid, f);
            yield return null;
        }
        foreach (var p in w.pieces.pieces)
        {
            Built(p);
            yield return null;
        }
        var water = Resources.Load<Material>("Square water");
        foreach (var p in w.pieces.waters)
        {
            if (water != null) Wet(p, water);
            yield return null;
        }
        plants = new CastlePlantsDrawn(w.stands);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "CASTLE ISLE laid in {0:0.0} s: {1} firm, {2} pieces in {3} looks", GameClock.RealFrameTime - from, w.firm.Count, shown.Count, wears.Count));
    }

    Transform Child(string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root, false);
        return t;
    }

    void Firm(Transform under, CastleFirm f)
    {
        var go = new GameObject("Firm");
        go.transform.SetParent(under, false);
        go.transform.SetLocalPositionAndRotation(f.middle, Quaternion.Euler(0f, f.yaw, 0f));
        if (!f.slopes)
        {
            go.AddComponent<BoxCollider>().size = f.size;
            return;
        }
        var mesh = new Mesh { name = "A stair's slope", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(f.Corners());
        mesh.SetTriangles(CastleFirm.Faces, 0);
        kept.Add(mesh);
        var c = go.AddComponent<MeshCollider>();
        c.convex = true;
        c.sharedMesh = mesh;
    }

    Material Wears(CastleWear w)
    {
        if (wears.TryGetValue(w, out var known)) return known;
        var made = MaterialFaces.Materials.Averaging(w.look, w.Colour, (int)MeanSide, "Castle isle, " + w.look);
        if (made != null) kept.Add(made);
        return wears[w] = made;
    }

    void Built(CastlePieces.Piece p)
    {
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        Show(p.name, mesh, Wears(p.wear), p.low, p.high, p.from, p.to);
        if (!p.solid) return;
        Child("Firm " + p.name).gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    void Wet(CastlePieces.Water p, Material from)
    {
        var mesh = Made(p.name, p.at, p.up, p.tris, p.low, p.high);
        mesh.SetUVs(0, p.uv);
        mesh.SetUVs(1, p.at.ConvertAll(_ => Vector4.zero));
        mesh.SetColors(p.at.ConvertAll(_ => new Color(1f, 1f, 1f, Thick)));
        var m = new Material(from) { name = "Castle isle, " + p.name, hideFlags = HideFlags.DontSave };
        m.SetFloat(KindId, p.runs ? RunsKind : StillKind);
        kept.Add(m);
        Show(p.name, mesh, m, p.low, p.high, 0f, 1e9f).shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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
            bool on = off >= from && off < to && off < CastleFar.From;
            if (drawn.enabled != on) drawn.enabled = on;
        }
    }

    void LetGo()
    {
        plants?.Release();
        foreach (var o in kept) Destroy(o);
        kept.Clear();
        shown.Clear();
        wears.Clear();
        (island, plants, laying, working) = (null, null, null, null);
    }

    void OnDestroy() => LetGo();
}
