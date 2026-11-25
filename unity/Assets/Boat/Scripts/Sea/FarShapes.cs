using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// Every island seen from far off (B148, B164, B168): the one drawer of the islands' far shapes. Which islands want one, and how far each is seen, is Reach's (over the curve of the world from the eye, and the air not yet hiding it); which islands are wanted is worked out on a worker after the first look (T80: on the main thread it took 16 ms in a frame arriving at the gorge island), each shape is made on a worker from its plan (IslandFar.For), nearest first, and drawn where the island itself is not (Islands shows it within its hand-over, once it is built), in the air (Air.hlsl), sunk by the curve of the world and drawn nearer and smaller past Reach.DrawnAt. ForestBeacon draws the forest island's rain and cloud cap.
[ExecuteAlways]
[DefaultExecutionOrder(100)]
public class FarShapes : MonoBehaviour
{
    public const string IslandShader = "Boat/Far Island";
    public const int Workers = 2;
    public const float LookAgainPast = 250f, LookAgainHigher = Reach.LooksFrom, DropPast = 1.2f;

    public static FarShapes Instance { get; private set; }

    sealed class Far
    {
        public IslandPlan plan;
        public Task<ForestFar.Shape> making, next;
        public IslandPlan nextPlan;
        public Mesh mesh;
        public float highest;
        public int drawnAt = -1;
    }

    readonly Dictionary<long, Far> far = new();
    readonly List<IslandPlan> near = new(), wanted = new();
    readonly List<long> gone = new();
    int madeFor = int.MinValue, changesSeen = -1, round, cleared;
    Task<List<IslandPlan>> looking;
    int lookingFor;
    Vector2 lookedFrom;
    float lookedHeight = float.NaN;
    [System.NonSerialized] Material island;

    public int Drawn { get; private set; }

    public string Holding()
    {
        var detail = new int[3];
        foreach (var f in far.Values) detail[Mathf.Clamp(f.plan.Detail, 0, 2)]++;
        return $"{far.Count} far shapes, their plans {detail[0]} stand-ins, {detail[1]} coarse, {detail[2]} whole";
    }

    public void LetGoAll() => Clear();

    public bool Ready
    {
        get
        {
            foreach (var p in wanted)
                if (!far.TryGetValue(Key(p), out var f) || f.mesh == null) return false;
            return !float.IsNaN(lookedHeight) && looking == null;
        }
    }

    public static long Key(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    public static bool Has(IslandPlan plan) => Instance != null && Instance.isActiveAndEnabled && Instance.far.TryGetValue(Key(plan), out var f) && f.mesh != null;

    public static bool Top(IslandPlan plan, out float highest)
    {
        highest = 0f;
        if (Instance == null || !Instance.far.TryGetValue(Key(plan), out var f) || f.mesh == null) return false;
        highest = f.highest;
        return true;
    }

    public static bool DrewLast(IslandPlan plan, out float highest)
    {
        highest = 0f;
        if (Instance == null || !Instance.far.TryGetValue(Key(plan), out var f) || f.mesh == null || f.drawnAt != Instance.round) return false;
        highest = f.highest;
        return true;
    }

    void OnEnable()
    {
        Instance = this;
        var shader = Shader.Find(IslandShader);
        if (shader == null) Debug.LogError($"FarShapes: no shader {IslandShader} in this build");
        else island = new Material(shader) { name = IslandShader, hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Clear();
        if (island != null)
        {
            if (Application.isPlaying) Destroy(island);
            else DestroyImmediate(island);
        }
        island = null;
        madeFor = int.MinValue;
    }

    void Clear()
    {
        foreach (var f in far.Values) Free(f);
        far.Clear();
        wanted.Clear();
        lookedHeight = float.NaN;
        looking = null;
        cleared++;
    }

    static void Free(Far f)
    {
        if (f.mesh == null) return;
        if (Application.isPlaying) Destroy(f.mesh);
        else DestroyImmediate(f.mesh);
        f.mesh = null;
    }

    void Update()
    {
        using var cost = Cost.Of("FarShapes.Update");
        Drawn = 0;
        round++;
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        if (madeFor != seed)
        {
            Clear();
            madeFor = seed;
        }
        var cam = Camera.main;
        if (cam == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        float height = cam.transform.position.y;
        Looked();
        if (looking == null && (float.IsNaN(lookedHeight) || (eye - lookedFrom).magnitude > LookAgainPast || Mathf.Abs(height - lookedHeight) > LookAgainHigher || changesSeen != IslandPlan.Changes)) Look(seed, eye, height);
        Make(seed);
        if (island == null) return;
        var air = AirInPlay.Written;
        foreach (var f in far.Values)
        {
            if (f.mesh == null || islands != null && islands.ShowsNear(f.plan)) continue;
            var centre = World.Near(f.plan.centre, eye);
            float away = (centre - eye).magnitude;
            if (away - f.plan.half > Reach.SeenTo(f.plan, air, height, f.highest)) continue;
            var at = new Vector3(centre.x, 0f, centre.y);
            var rp = new RenderParams(island) { worldBounds = Bounds(cam.transform.position, at, f.plan.half, f.highest), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(rp, f.mesh, 0, Matrix4x4.Translate(at));
            f.drawnAt = round;
            Drawn++;
        }
    }

    void Look(int seed, Vector2 eye, float height)
    {
        using var cost = Cost.Of("FarShapes.Look");
        bool first = float.IsNaN(lookedHeight);
        lookedFrom = eye;
        lookedHeight = height;
        changesSeen = IslandPlan.Changes;
        if (first || !Application.isPlaying)
        {
            Reach.Wanted(seed, eye, height, near, wanted);
            DropFar(eye, height);
            return;
        }
        lookingFor = cleared;
        looking = Task.Run(() =>
        {
            var into = new List<IslandPlan>();
            Reach.Wanted(seed, eye, height, new List<IslandPlan>(), into);
            return into;
        });
    }

    void Looked()
    {
        if (looking == null || !looking.IsCompleted) return;
        using var cost = Cost.Of("FarShapes.Looked");
        var done = looking;
        looking = null;
        if (lookingFor != cleared) return;
        if (done.IsFaulted)
        {
            Debug.LogException(done.Exception);
            return;
        }
        wanted.Clear();
        wanted.AddRange(done.Result);
        DropFar(lookedFrom, lookedHeight);
    }

    void DropFar(Vector2 eye, float height)
    {
        gone.Clear();
        foreach (var pair in far)
        {
            var f = pair.Value;
            if (f.making != null || f.next != null) continue;
            if ((World.Near(f.plan.centre, eye) - eye).magnitude - f.plan.half > Reach.LooksTo(f.plan, height) * DropPast)
            {
                Free(f);
                gone.Add(pair.Key);
            }
        }
        foreach (long key in gone) far.Remove(key);
    }

    public const int RaisedAFrame = 1;

    void Make(int seed)
    {
        using var cost = Cost.Of("FarShapes.Make");
        int busy = 0, raised = 0;
        foreach (var f in far.Values)
        {
            if (f.making == null) continue;
            if (!f.making.IsCompleted && Application.isPlaying || Application.isPlaying && raised >= RaisedAFrame && !f.making.IsFaulted)
            {
                busy++;
                continue;
            }
            raised++;
            if (f.making.IsFaulted) Debug.LogException(f.making.Exception);
            else Raise(f, f.making.Result);
            f.making = null;
        }
        foreach (var f in far.Values)
        {
            if (f.next == null) continue;
            if (!f.next.IsCompleted && Application.isPlaying || Application.isPlaying && raised >= RaisedAFrame && !f.next.IsFaulted)
            {
                busy++;
                continue;
            }
            raised++;
            if (f.next.IsFaulted) Debug.LogException(f.next.Exception);
            else
            {
                Free(f);
                Raise(f, f.next.Result);
                f.plan = f.nextPlan;
            }
            f.next = null;
            f.nextPlan = null;
        }
        foreach (var p in wanted)
        {
            if (Application.isPlaying && busy >= Workers) break;
            long key = Key(p);
            if (far.TryGetValue(key, out var had))
            {
                if (p.Detail < had.plan.Detail && had.making == null && had.next == null) had.plan = p;
                else if (p.Detail > had.plan.Detail && had.making == null && had.next == null)
                {
                    var made = p;
                    had.nextPlan = made;
                    had.next = Task.Run(() => IslandFar.For(made, seed).Packed());
                    busy++;
                }
                continue;
            }
            var plan = p;
            far[key] = new Far { plan = plan, making = Task.Run(() => IslandFar.For(plan, seed).Packed()) };
            busy++;
        }
        if (Application.isPlaying) return;
        foreach (var f in far.Values)
        {
            if (f.making == null) continue;
            if (f.making.IsFaulted) Debug.LogException(f.making.Exception);
            else Raise(f, f.making.Result);
            f.making = null;
        }
    }

    static void Raise(Far f, ForestFar.Shape s)
    {
        f.mesh = new Mesh { name = "Island, far", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        f.mesh.SetVertices(s.verts);
        f.mesh.SetNormals(s.normals);
        f.mesh.SetColors(s.colors);
        const UnityEngine.Rendering.MeshUpdateFlags quick = UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices | UnityEngine.Rendering.MeshUpdateFlags.DontNotifyMeshUsers;
        f.mesh.SetIndexBufferParams(s.tris.Length, UnityEngine.Rendering.IndexFormat.UInt32);
        f.mesh.SetIndexBufferData(s.tris, 0, 0, s.tris.Length, quick | UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        f.mesh.subMeshCount = 1;
        f.mesh.SetSubMesh(0, new UnityEngine.Rendering.SubMeshDescriptor(0, s.tris.Length, MeshTopology.Triangles), quick);
        f.highest = s.highest;
    }

    public static Bounds Bounds(Vector3 eye, Vector3 at, float half, float high)
    {
        var b = new Bounds(at + Vector3.up * high * 0.5f, new Vector3(half * 2f, high + 10f, half * 2f));
        float away = (at - eye).magnitude;
        if (away < Reach.BoundsShrunkFrom) return b;
        float k = Reach.BoundsShrunkFrom / away;
        return new Bounds(eye + (b.center - eye) * k, b.size * k + Vector3.one);
    }
}
