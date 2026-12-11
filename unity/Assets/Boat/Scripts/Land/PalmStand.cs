using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// An island's palms drawn many at a time (F49, D53, docs/design/lod-standins.md S4; PalmStand.shader): PalmGroves' palms in squares of the island, each palm's place worked out once from where PalmsStep laid it, drawn whole within TreeLevels.PalmWholeTo of the eye and plain past it, each level one draw for the trunks and one for the fronds whatever the palms' shapes (the level's five shapes in one buffer, Shapes), those within ShadowReach of the eye casting shadows and those past it none (B401: past it no shadow of theirs falls in the near shadows' 50 m, and each was drawn into all four cascades); a palm crossing its line cross-fades between its two shapes over TreeLevels.FadeSeconds, none in a square out of the view unless it is near enough to shade it, and one out of the view takes its level at once. PalmsStep makes it with the island and Islands draws it while the island itself is shown. Lift gives one palm back as a thing of its own (a near view's palm taken away, ViewTaker), and drawn whole from then on.
public sealed class PalmStand
{
    public const string ShaderName = "Boat/Palm Stand";
    public const float ShadeNear = 120f, ShadowReach = 80f;
    public const int Levels = 3, Parts = 2;
    static readonly int PlacesId = Shader.PropertyToID("_PalmPlaces"), VertsId = Shader.PropertyToID("_PalmVerts"), IndicesId = Shader.PropertyToID("_PalmIndices"), RangesId = Shader.PropertyToID("_PalmRanges");

    [StructLayout(LayoutKind.Sequential)]
    struct Corner
    {
        public Vector3 position, normal;
        public Vector2 uv;
        public Vector4 sway, crown;
    }

    public sealed class Shapes
    {
        internal readonly GraphicsBuffer[] verts = new GraphicsBuffer[Levels], indices = new GraphicsBuffer[Levels];
        internal readonly GraphicsBuffer[,] ranges = new GraphicsBuffer[Levels, Parts];
        internal readonly int[,] most = new int[Levels, Parts];
        internal readonly int[,] triangles = new int[Levels, Parts];
        internal Material[] drawn, own;
        internal Mesh[] whole;

        public int Triangles(int level) => triangles[level, 0] + triangles[level, 1];

        public static Shapes Of(Mesh[] whole, Mesh[] plain, Mesh[] distant, Material trunk, Material frond)
        {
            var shader = Shader.Find(ShaderName);
            if (shader == null) return null;
            var s = new Shapes { whole = whole, own = new[] { trunk, frond }, drawn = new Material[Parts] };
            for (int part = 0; part < Parts; part++)
            {
                var m = new Material(shader) { name = ShaderName + ", " + (part == 0 ? "trunks" : "fronds"), hideFlags = HideFlags.DontSave };
                m.CopyPropertiesFromMaterial(s.own[part]);
                s.drawn[part] = m;
            }
            s.Fill(0, whole);
            s.Fill(1, plain);
            s.Fill(2, distant);
            return s;
        }

        void Fill(int level, Mesh[] meshes)
        {
            var corners = new List<Corner>();
            var all = new List<int>();
            var runs = new Vector2Int[Parts, meshes.Length];
            var positions = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var sways = new List<Vector4>();
            var crowns = new List<Vector4>();
            for (int k = 0; k < meshes.Length; k++)
            {
                var mesh = meshes[k];
                int first = corners.Count;
                mesh.GetVertices(positions);
                mesh.GetNormals(normals);
                mesh.GetUVs(0, uvs);
                mesh.GetUVs(3, sways);
                mesh.GetUVs(4, crowns);
                for (int v = 0; v < positions.Count; v++)
                    corners.Add(new Corner { position = positions[v], normal = normals[v], uv = v < uvs.Count ? uvs[v] : Vector2.zero, sway = v < sways.Count ? sways[v] : Vector4.zero, crown = v < crowns.Count ? crowns[v] : Vector4.zero });
                for (int part = 0; part < Parts; part++)
                {
                    var tris = mesh.GetIndices(part);
                    runs[part, k] = new Vector2Int(all.Count, tris.Length);
                    foreach (int i in tris) all.Add(first + i);
                    most[level, part] = Mathf.Max(most[level, part], tris.Length);
                    triangles[level, part] += tris.Length / 3;
                }
            }
            for (int part = 0; part < Parts; part++) triangles[level, part] /= Mathf.Max(1, meshes.Length);
            verts[level] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, corners.Count, Marshal.SizeOf<Corner>());
            verts[level].SetData(corners);
            indices[level] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, all.Count, sizeof(uint));
            indices[level].SetData(all);
            for (int part = 0; part < Parts; part++)
            {
                var run = new uint[meshes.Length * 2];
                for (int k = 0; k < meshes.Length; k++)
                {
                    run[k * 2] = (uint)runs[part, k].x;
                    run[k * 2 + 1] = (uint)runs[part, k].y;
                }
                ranges[level, part] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, meshes.Length, sizeof(uint) * 2);
                ranges[level, part].SetData(run);
            }
        }

        public void Release()
        {
            for (int level = 0; level < Levels; level++)
            {
                verts[level]?.Release();
                indices[level]?.Release();
                for (int part = 0; part < Parts; part++) ranges[level, part]?.Release();
            }
        }
    }

    sealed class Patch
    {
        public Bounds bounds;
        public readonly List<int> palms = new();
    }

    public static readonly List<PalmStand> Live = new();

    readonly Shapes shapes;
    readonly Transform root;
    readonly List<Patch> patches = new();
    readonly Matrix4x4[] places;
    readonly Vector3[] middles;
    readonly float[] whole, distant;
    readonly Transform[] lifted;
    readonly List<Matrix4x4>[] drawn = Enumerable.Range(0, Levels * 2).Select(_ => new List<Matrix4x4>()).ToArray();
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Levels * 2];
    readonly MaterialPropertyBlock[,] blocks = new MaterialPropertyBlock[Levels * 2, Parts];
    readonly bool[] shading;
    readonly Plane[] planes = new Plane[6];
    bool[] seen;
    Bounds extent;
    bool stale = true;

    public bool Hidden;
    public int Count => places.Length;
    public int Drawn(int level) => drawn[level * 2].Count + drawn[level * 2 + 1].Count;
    public int Shading(int level) => drawn[level * 2].Count;

    public static bool Shades(float away) => away < ShadowReach;
    public int Triangles(int level) => shapes.Triangles(level);

    public PalmStand(Shapes shapes, Transform root, List<PalmGroves.Palm> palms)
    {
        this.shapes = shapes;
        this.root = root;
        places = new Matrix4x4[palms.Count];
        middles = new Vector3[palms.Count];
        shading = new bool[palms.Count];
        whole = new float[palms.Count];
        distant = new float[palms.Count];
        lifted = new Transform[palms.Count];
        var toWorld = root.localToWorldMatrix;
        extent = new Bounds(root.position, Vector3.one);
        var bySquare = new Dictionary<long, Patch>();
        for (int i = 0; i < palms.Count; i++)
        {
            var p = palms[i];
            var place = toWorld * Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), Vector3.one * p.size);
            float tall = PalmPlan.Height(p.shape) * p.size;
            var foot = place.MultiplyPoint3x4(Vector3.zero);
            middles[i] = place.MultiplyPoint3x4(Vector3.up * (PalmPlan.Height(p.shape) * 0.5f));
            place.m32 = p.shape;
            places[i] = place;
            long key = ((long)Mathf.FloorToInt(foot.x / TreeLevels.Square) << 32) ^ (uint)Mathf.FloorToInt(foot.z / TreeLevels.Square);
            if (!bySquare.TryGetValue(key, out var patch))
            {
                patch = new Patch { bounds = new Bounds(foot, Vector3.zero) };
                bySquare[key] = patch;
                patches.Add(patch);
            }
            patch.palms.Add(i);
            patch.bounds.Encapsulate(new Bounds(middles[i], new Vector3(tall * 1.6f, tall * 1.3f, tall * 1.6f)));
            extent.Encapsulate(patch.bounds);
        }
        seen = new bool[patches.Count];
        Live.Add(this);
    }

    public void Draw(Camera cam)
    {
        if (cam == null || Hidden || places.Length == 0) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var eye = cam.transform.position;
        float step = GameClock.Step;
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = Vector3.Distance(eye, p.bounds.ClosestPoint(eye));
            bool inView = away <= ShadeNear || GeometryUtility.TestPlanesAABB(planes, p.bounds);
            if (inView != seen[i]) stale = true;
            float at = inView && seen[i] ? step : -1f;
            seen[i] = inView;
            foreach (int palm in p.palms)
            {
                float off = Vector3.Distance(eye, middles[palm]);
                float w = TreeLevels.Toward(whole[palm], off < TreeLevels.PalmWholeTo, at);
                float d = TreeLevels.Toward(distant[palm], off > TreeLevels.PalmPlainTo, at);
                bool shades = Shades(off);
                if (w != whole[palm] || d != distant[palm] || shades != shading[palm]) stale = true;
                whole[palm] = w;
                distant[palm] = d;
                shading[palm] = shades;
            }
        }
        bool upload = stale;
        if (stale)
        {
            stale = false;
            foreach (var list in drawn) list.Clear();
            for (int i = 0; i < patches.Count; i++)
            {
                if (!seen[i]) continue;
                foreach (int palm in patches[i].palms)
                {
                    if (lifted[palm] != null) continue;
                    int quiet = shading[palm] ? 0 : 1;
                    Add(drawn[quiet], places[palm], TreeLevels.Whole(1f, whole[palm]));
                    Add(drawn[2 + quiet], places[palm], TreeLevels.Plain(1f, whole[palm], distant[palm]));
                    Add(drawn[4 + quiet], places[palm], TreeLevels.Distant(1f, whole[palm], distant[palm]));
                }
            }
        }
        for (int set = 0; set < drawn.Length; set++) Drawn(set, upload);
    }

    static void Add(List<Matrix4x4> into, Matrix4x4 place, Vector2 band)
    {
        if (TreeLevels.Drawn(band)) into.Add(TreeLevels.Banded(place, band));
    }

    void Drawn(int set, bool upload)
    {
        var list = drawn[set];
        if (list.Count == 0) return;
        int level = set / 2;
        var shadows = set % 2 == 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var buffer = buffers[set];
        if (buffer == null || buffer.count < list.Count)
        {
            buffer?.Release();
            buffer = buffers[set] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(list.Count), 64);
            upload = true;
        }
        if (upload) buffer.SetData(list);
        for (int part = 0; part < Parts; part++)
        {
            var block = blocks[set, part] ??= new MaterialPropertyBlock();
            block.SetBuffer(PlacesId, buffer);
            block.SetBuffer(VertsId, shapes.verts[level]);
            block.SetBuffer(IndicesId, shapes.indices[level]);
            block.SetBuffer(RangesId, shapes.ranges[level, part]);
            var rp = new RenderParams(shapes.drawn[part]) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
            Graphics.RenderPrimitives(rp, MeshTopology.Triangles, shapes.most[level, part], list.Count);
        }
    }

    public static Transform Lift(Vector3 near, float beyond)
    {
        PalmStand best = null;
        int bestPalm = -1;
        float bd = float.MaxValue;
        foreach (var s in Live)
            for (int i = 0; i < s.places.Length; i++)
            {
                float d = (s.places[i].MultiplyPoint3x4(Vector3.zero) - near).magnitude;
                if (d < bd && d > beyond)
                {
                    bd = d;
                    best = s;
                    bestPalm = i;
                }
            }
        return best != null ? best.Lifted(bestPalm) : null;
    }

    Transform Lifted(int palm)
    {
        if (lifted[palm] != null) return lifted[palm];
        var place = places[palm];
        int shape = Mathf.RoundToInt(place.m32);
        place.m32 = 0f;
        var go = new GameObject("Palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        go.transform.SetParent(root, true);
        go.transform.SetPositionAndRotation(place.GetColumn(3), place.rotation);
        go.transform.localScale = Vector3.one * place.lossyScale.x / Mathf.Max(1e-6f, root.lossyScale.x);
        go.AddComponent<MeshFilter>().sharedMesh = shapes.whole[shape];
        go.AddComponent<MeshRenderer>().sharedMaterials = shapes.own;
        lifted[palm] = go.transform;
        stale = true;
        return go.transform;
    }

    public void Release()
    {
        Live.Remove(this);
        for (int i = 0; i < buffers.Length; i++)
        {
            buffers[i]?.Release();
            buffers[i] = null;
        }
    }
}
