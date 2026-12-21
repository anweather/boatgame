using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The drifting ice drawn (W05): the pieces IceDrift lays round the eye, made on a worker at a moment of the world's clock (their shapes, normals and vertex data all there) and handed to the card a sixth a frame into a second set of meshes, shown when whole (W06, no hitch), again every Every seconds or MoveBy of sailing, and moved on west by Boat/IceDrift between, those within RideWithin riding the sea's own swell (IceFaces.Surface, their heights a texture), each sinking from sight as its drift carries it near the face or the land; the pieces within SolidWithin of an eye solid (a convex collider each of its own shape, set where the clock puts it every fixed step), the eyes the camera's and each boat's this machine runs (IceSolidNear, #1380: a domain's master runs a friend's boat far from its own camera), an eye the laid set does not cover having a small set of its own laid round it, so a hull that strikes one is stopped and holed as on rock (IceWallDrawn.IsIce); made again at once when a meteor bites the wall or shatters a piece (IceBreaks.Changes, W07), the broken piece gone and its fragments, or the bite's chunks, in its place.
public class IceDriftDrawn : MonoBehaviour
{
    public Shader shader;

    public const float Every = 90f, MoveBy = 300f, SolidWithin = IceSolidNear.DriftWithin, SolidEvery = 1f, RideWithin = 360f, RideFade = 80f;
    public const int RideMost = 512;

    static readonly int SinceId = Shader.PropertyToID("_IceDriftSince");
    static readonly int EveryId = Shader.PropertyToID("_IceDriftEvery");
    static readonly int SpeedId = Shader.PropertyToID("_IceDriftSpeed");
    static readonly int RideId = Shader.PropertyToID("_IceRide");

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    struct Vertex
    {
        public Vector3 at, normal;
        public Vector2 middle, look, sink, ride;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 2),
    };

    sealed class Made
    {
        public double world;
        public Vector2 at;
        public int seed, changes;
        public IceBreaks.Seen seen;
        public readonly List<IceDrift.Piece> pieces = new();
        public readonly List<int> riders = new();
        public readonly Vertex[][] vertices = new Vertex[Parts][];
        public readonly int[][] triangles = new int[Parts][];
    }

    sealed class Drawn
    {
        public readonly Mesh[] meshes = new Mesh[Parts];
        public readonly MeshRenderer[] shown = new MeshRenderer[Parts];
        public Material material;
    }

    sealed class Around
    {
        public Vector2 at;
        public double world;
        public int seed, changes;
        public bool used;
        public IceBreaks.Seen seen;
        public readonly List<IceDrift.Piece> pieces = new();
        public readonly List<Vector3> land = new();
    }

    sealed class Held
    {
        public GameObject go;
        public MeshCollider solid;
        public Mesh mesh;
        public long key = long.MinValue;
        public float u, z;
    }

    readonly Drawn[] sets = new Drawn[2];
    int front = -1, staged;
    Made drawn, pending;
    Task<Made> making;
    Texture2D rideTexture;
    readonly List<Vector3> land = new();
    readonly List<IslandPlan> islands = new();
    readonly List<Held> held = new();
    readonly Dictionary<long, Held> heldBy = new();
    readonly List<Vector3> shapePoints = new();
    readonly List<int> shapeTriangles = new();
    float nextSolid;
    bool cameraNear;
    readonly List<Vector2> eyes = new();
    readonly List<Vector2> laidEyes = new();
    readonly List<Around> around = new();
    readonly List<IslandPlan> aroundIslands = new();
    readonly HashSet<long> wanted = new();
    readonly List<Vector2> oneEye = new() { Vector2.zero };
    readonly float[] rideHeights = new float[RideMost];
    readonly Vector3[] ridePlaces = new Vector3[RideMost];
    readonly float[] rideSampled = new float[RideMost];
    readonly Vector3[] rideFlow = new Vector3[RideMost];
    readonly int[] rideOf = new int[RideMost];

    public const int Parts = 6;

    public int Pieces => drawn?.pieces.Count ?? 0;

    public int Broken
    {
        get
        {
            int n = 0;
            if (drawn != null) foreach (var p in drawn.pieces) if (p.column < 0) n++;
            return n;
        }
    }

    public bool Has(long key)
    {
        if (drawn != null) foreach (var p in drawn.pieces) if (IceBreaks.KeyOf(p) == key) return true;
        return false;
    }

    public int Vertices
    {
        get
        {
            int n = 0;
            if (drawn != null) foreach (var v in drawn.vertices) n += v?.Length ?? 0;
            return n;
        }
    }

    public int Solids { get; private set; }

    void Update()
    {
        using var cost = Cost.Of("IceDriftDrawn.Update");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        transform.position = World.InScene(Vector3.zero);
        var at = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
        double now = GameClock.World;
        bool near = IceWall.Line - at.y < IceDrift.FirstFrom + IceDrift.BergReach;
        cameraNear = near;
        if (front >= 0) foreach (var r in sets[front].shown) r.enabled = near;
        if (!near) return;
        int seed = FarFaces.Islands.Seed;
        if (making != null && making.IsCompleted)
        {
            if (making.Status == TaskStatus.RanToCompletion) { pending = making.Result; staged = 0; }
            making = null;
        }
        if (pending != null) Stage();
        else if (making == null && Stale(seed, at, now)) Make(seed, at, now);
        if (drawn != null && front >= 0)
        {
            sets[front].material.SetFloat(SinceId, (float)(now - drawn.world));
            Ride(at, now);
        }
    }

    void Ride(Vector2 at, double now)
    {
        int n = 0;
        var surface = IceFaces.Surface?.Invoke();
        System.Array.Clear(rideHeights, 0, RideMost);
        if (surface != null)
        {
            var riders = drawn.riders;
            for (int i = 0; i < riders.Count && n < RideMost; i++)
            {
                var p = drawn.pieces[riders[i]];
                float x = IceDrift.XAt(p.u, now);
                if (World.Distance(at, new Vector2(x, p.z)) > RideWithin) continue;
                ridePlaces[n] = new Vector3(x, 0f, p.z);
                rideOf[n] = i;
                n++;
            }
            if (n > 0) surface.SampleMany(ridePlaces, n, rideSampled, rideFlow);
            for (int k = 0; k < n; k++)
            {
                float d = World.Distance(at, new Vector2(ridePlaces[k].x, ridePlaces[k].z));
                rideHeights[rideOf[k]] = rideSampled[k] * Mathf.Clamp01((RideWithin - d) / RideFade);
            }
        }
        rideTexture.SetPixelData(rideHeights, 0);
        rideTexture.Apply(false);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("IceDriftDrawn.FixedUpdate");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled) return;
        double now = GameClock.World;
        if (GameClock.Reached(nextSolid))
        {
            nextSolid = GameClock.Time + SolidEvery;
            IceSolidNear.Eyes(World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z)), IceFaces.HullsRunHere, eyes);
            SetSolids(FarFaces.Islands.Seed, now);
        }
        foreach (var h in held)
            if (h.go.activeSelf) h.go.transform.localPosition = new Vector3(IceDrift.XAt(h.u, now), 0f, h.z);
    }

    bool Stale(int seed, Vector2 at, double now)
    {
        if (drawn == null || drawn.seed != seed || drawn.changes != IceBreaks.Changes) return true;
        double since = now - drawn.world;
        return since < -1.0 || since > Every || World.Distance(at, drawn.at) > MoveBy;
    }

    void Make(int seed, Vector2 at, double now)
    {
        land.Clear();
        IslandPlan.NearInWorld(seed, at, IceDrift.BergReach + 3000f, islands);
        foreach (var p in islands) land.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var landNow = new List<Vector3>(land);
        var seen = IceBreaks.SeenNow(seed, at.x, IceDrift.BergReach, now);
        int changes = IceBreaks.Changes;
        making = Task.Run(() => Of(seed, at, now, landNow, seen, changes));
    }

    static Made Of(int seed, Vector2 at, double now, List<Vector3> land, IceBreaks.Seen seen, int changes)
    {
        var m = new Made { world = now, at = at, seed = seed, seen = seen, changes = changes };
        IceDrift.Near(seed, at, now, IceDrift.BergReach, land, m.pieces, seen);
        var shape = new List<Vector3>();
        var tris = new List<int>();
        var normals = new List<Vector3>();
        var nearest = new List<(float d, int i)>();
        for (int i = 0; i < m.pieces.Count; i++)
        {
            float d = World.Distance(at, new Vector2(m.pieces[i].x, m.pieces[i].z));
            if (d < RideWithin + MoveBy + 50f) nearest.Add((d, i));
        }
        nearest.Sort((a, b) => a.d.CompareTo(b.d));
        var riderOf = new Dictionary<int, int>();
        for (int k = 0; k < nearest.Count && k < RideMost; k++) riderOf[nearest[k].i] = k;
        for (int k = 0; k < riderOf.Count; k++) m.riders.Add(0);
        foreach (var kv in riderOf) m.riders[kv.Value] = kv.Key;
        var verts = new List<Vertex>[Parts];
        var index = new List<int>[Parts];
        for (int k = 0; k < Parts; k++) { verts[k] = new List<Vertex>(); index[k] = new List<int>(); }
        for (int i = 0; i < m.pieces.Count; i++)
        {
            var p = m.pieces[i];
            float laterX = IceDrift.XAt(p.u, now + Every);
            float later = IceDrift.ClearanceOf(seed, p, laterX, now + Every, land, seen.Dent(laterX));
            float sinkNow = 1f - IceDrift.Shown(p.clear), sinkLater = 1f - IceDrift.Shown(later);
            if (sinkNow >= 1f && sinkLater >= 1f) continue;
            shape.Clear();
            tris.Clear();
            IceDrift.Shape(seed, p, shape, tris, World.Distance(at, new Vector2(p.x, p.z)) > IceDrift.CoarseFrom(p.kind) + 0.5f * MoveBy);
            Normals(shape, tris, normals);
            float widest = 0.01f;
            foreach (var q in shape) widest = Mathf.Max(widest, new Vector2(q.x, q.z).magnitude);
            int part = i % Parts;
            var into = verts[part];
            int start = into.Count;
            var middle = new Vector3(p.x, 0f, p.z);
            float rider = riderOf.TryGetValue(i, out int r) ? r : -1f;
            var look = new Vector2(p.size, 2f * (int)p.kind + p.shade * 0.98f);
            var sink = new Vector2(sinkNow, sinkLater);
            for (int k = 0; k < shape.Count; k++)
            {
                var q = shape[k];
                into.Add(new Vertex
                {
                    at = middle + q,
                    normal = normals[k],
                    middle = new Vector2(p.x, p.z),
                    look = look,
                    sink = sink,
                    ride = new Vector2(rider, 1f - new Vector2(q.x, q.z).magnitude / widest),
                });
            }
            foreach (int t in tris) index[part].Add(start + t);
        }
        for (int k = 0; k < Parts; k++)
        {
            m.vertices[k] = verts[k].ToArray();
            m.triangles[k] = index[k].ToArray();
        }
        return m;
    }

    static void Normals(List<Vector3> points, List<int> tris, List<Vector3> into)
    {
        into.Clear();
        for (int i = 0; i < points.Count; i++) into.Add(Vector3.zero);
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int a = tris[t], b = tris[t + 1], c = tris[t + 2];
            var n = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            into[a] += n;
            into[b] += n;
            into[c] += n;
        }
        for (int i = 0; i < into.Count; i++) into[i] = into[i].normalized;
    }

    Drawn SetOf(int i)
    {
        if (sets[i] != null) return sets[i];
        if (rideTexture == null) rideTexture = new Texture2D(RideMost, 1, TextureFormat.RFloat, false, true) { name = "Drifting ice ride", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        var d = new Drawn { material = new Material(shader) { name = "Drifting ice " + i } };
        d.material.SetFloat(EveryId, Every);
        d.material.SetFloat(SpeedId, IceDrift.Speed);
        d.material.SetTexture(RideId, rideTexture);
        for (int k = 0; k < Parts; k++)
        {
            d.meshes[k] = new Mesh { name = "Drifting ice", indexFormat = IndexFormat.UInt32 };
            var go = new GameObject("Drifting ice " + i + "." + k);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = d.meshes[k];
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = d.material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.enabled = false;
            d.shown[k] = r;
        }
        sets[i] = d;
        return d;
    }

    void Stage()
    {
        int back = front < 0 ? 0 : 1 - front;
        var d = SetOf(back);
        var m = pending;
        const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        var mesh = d.meshes[staged];
        var v = m.vertices[staged];
        var t = m.triangles[staged];
        mesh.SetVertexBufferParams(v.Length, Layout);
        mesh.SetVertexBufferData(v, 0, 0, v.Length, 0, quiet);
        mesh.SetIndexBufferParams(t.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(t, 0, 0, t.Length, quiet);
        var bounds = new Bounds(new Vector3(m.at.x, 0f, m.at.y), new Vector3(2f * IceDrift.BergReach + 200f, 200f, 2f * IceDrift.BergReach + 200f));
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, t.Length) { vertexCount = v.Length, bounds = bounds }, quiet);
        mesh.bounds = bounds;
        if (++staged < Parts) return;
        d.material.SetFloat(SinceId, (float)(GameClock.World - m.world));
        foreach (var r in d.shown) r.enabled = true;
        if (front >= 0 && front != back) foreach (var r in sets[front].shown) r.enabled = false;
        front = back;
        drawn = m;
        pending = null;
        nextSolid = 0f;
    }

    static long KeyOf(in IceDrift.Piece p) => IceBreaks.KeyOf(p);

    void SetSolids(int seed, double now)
    {
        wanted.Clear();
        laidEyes.Clear();
        foreach (var a in around) a.used = false;
        bool laid = drawn != null && cameraNear && drawn.seed == seed;
        foreach (var eye in eyes)
        {
            if (!IceSolidNear.IceAbout(eye)) continue;
            if (laid && IceSolidNear.Covers(drawn.at, eye)) laidEyes.Add(eye);
            else
            {
                var a = AroundOf(seed, eye, now);
                Want(seed, a.pieces, a.land, a.seen, now, eye);
            }
        }
        if (laidEyes.Count > 0) Want(seed, drawn.pieces, land, drawn.seen, now, laidEyes);
        around.RemoveAll(a => !a.used);
        int solids = 0;
        foreach (var h in held)
        {
            bool keep = h.key != long.MinValue && wanted.Contains(h.key);
            if (!keep && h.key != long.MinValue)
            {
                heldBy.Remove(h.key);
                h.key = long.MinValue;
            }
            if (h.go.activeSelf != keep) h.go.SetActive(keep);
            if (keep) solids++;
        }
        Solids = solids;
    }

    void Want(int seed, List<IceDrift.Piece> pieces, List<Vector3> by, IceBreaks.Seen seen, double now, Vector2 eye)
    {
        oneEye[0] = eye;
        Want(seed, pieces, by, seen, now, oneEye);
    }

    void Want(int seed, List<IceDrift.Piece> pieces, List<Vector3> by, IceBreaks.Seen seen, double now, List<Vector2> near)
    {
        foreach (var p in pieces)
        {
            float x = IceDrift.XAt(p.u, now);
            if (!IceSolidNear.Solid(p, x, near)) continue;
            if (IceDrift.Shown(IceDrift.ClearanceOf(seed, p, x, now, by, seen != null ? seen.Dent(x) : 0f)) < 0.5f) continue;
            long key = KeyOf(p);
            if (!wanted.Add(key)) continue;
            if (!heldBy.ContainsKey(key)) Hold(seed, p, key);
        }
    }

    Around AroundOf(int seed, Vector2 eye, double now)
    {
        int changes = IceBreaks.Changes;
        foreach (var a in around)
            if (a.seed == seed && a.changes == changes && IceSolidNear.Fresh(a.at, a.world, eye, now))
            {
                a.used = true;
                return a;
            }
        var made = new Around { at = eye, world = now, seed = seed, changes = changes, used = true };
        IslandPlan.NearInWorld(seed, eye, IceSolidNear.AroundReach + 3000f, aroundIslands);
        foreach (var p in aroundIslands) made.land.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        made.seen = IceBreaks.SeenNow(seed, eye.x, IceSolidNear.AroundReach, now);
        IceDrift.Near(seed, eye, now, IceSolidNear.AroundReach, made.land, made.pieces, made.seen);
        around.Add(made);
        return made;
    }

    void Hold(int seed, in IceDrift.Piece p, long key)
    {
        Held h = null;
        foreach (var free in held)
            if (free.key == long.MinValue) { h = free; break; }
        if (h == null)
        {
            h = new Held { go = new GameObject("Drifting ice solid") };
            h.go.transform.SetParent(transform, false);
            h.solid = h.go.AddComponent<MeshCollider>();
            h.solid.convex = true;
            h.mesh = new Mesh { name = "Drifting ice solid" };
            IceWallDrawn.Solid.Add(h.solid);
            held.Add(h);
        }
        shapePoints.Clear();
        shapeTriangles.Clear();
        IceDrift.Shape(seed, p, shapePoints, shapeTriangles);
        IceDrift.Walled(shapePoints);
        h.mesh.Clear();
        h.mesh.SetVertices(shapePoints);
        h.mesh.SetTriangles(shapeTriangles, 0);
        h.solid.sharedMesh = null;
        h.solid.sharedMesh = h.mesh;
        h.key = key;
        h.u = p.u;
        h.z = p.z;
        h.go.transform.localPosition = new Vector3(p.x, 0f, p.z);
        h.go.SetActive(true);
        heldBy[key] = h;
    }

    void OnDestroy()
    {
        foreach (var h in held) IceWallDrawn.Solid.Remove(h.solid);
    }
}
