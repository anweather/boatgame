using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// An island's palms drawn many at a time (F49, D53, docs/design/lod-standins.md S4; PalmStand.shader): PalmGroves' palms in squares of the island, each palm's place worked out once from where PalmsStep laid it, drawn whole within TreeLevels.PalmWholeTo of the eye and plain past it, each level and shape one draw of the shape's own mesh for the trunks and one for the fronds (B409: before, a level's five shapes shared one draw pulling every corner of every triangle, each palm as many as the largest shape's, from buffers), those within ShadowReach of the eye casting shadows and those past it none (B401: past it no shadow of theirs falls in the near shadows' 50 m, and each was drawn into all four cascades); a palm crossing its line cross-fades between its two shapes over TreeLevels.FadeSeconds, none in a square out of the view unless it is near enough to shade it, and one out of the view takes its level at once; a square whose palms have all come to their levels and lie wholly on one side of each line is passed over until it crosses one (B409). PalmsStep makes it with the island and Islands draws it while the island itself is shown. Lift gives one palm back as a thing of its own (a near view's palm taken away, ViewTaker), and drawn whole from then on. With -cut-leaves (#1709) the trunks are drawn as the trees are and the fronds cut from the leaves' sheet (PalmCut, OfCut), in the same squares, levels and buffers.
public sealed partial class PalmStand
{
    static readonly int PlacesId = Shader.PropertyToID("_PalmPlaces"), TreesId = Shader.PropertyToID("_Trees"), CrownId = Shader.PropertyToID("_PalmCrown"), TintId = Shader.PropertyToID("_Tint"), FootLightId = Shader.PropertyToID("_FootLight");

    public sealed class Shapes
    {
        internal readonly Mesh[][] levels = new Mesh[Levels][];
        internal readonly int[,] triangles = new int[Levels, Parts];
        internal Material[] drawn, own;
        internal Mesh[] whole;
        internal Vector4[] crowns;

        public bool Cut => crowns != null;
        public int Count => whole.Length;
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

        public static Shapes OfCut(int worldSeed, Mesh[] whole, Material trunk, Material frond, Material stood)
        {
            var s = new Shapes { whole = whole, own = new[] { trunk, frond }, drawn = new[] { new Material(stood) { hideFlags = HideFlags.DontSave }, null }, crowns = new Vector4[whole.Length] };
            for (int i = 0; i < whole.Length; i++) s.crowns[i] = PalmCut.Crown(PalmPlan.Seed(worldSeed, i), PalmPlan.Height(i));
            for (int level = 0; level < Levels; level++)
            {
                var meshes = new Mesh[whole.Length];
                for (int i = 0; i < whole.Length; i++) meshes[i] = PlantStand.Make(PalmCut.Make(PalmPlan.Seed(worldSeed, i), PalmPlan.Height(i), (IslandPlantShapes.Level)level), $"Palm {i}, cut, {level}");
                s.Fill(level, meshes);
            }
            return s;
        }

        internal Material Drawn(int part) => Cut && part == 1 ? CutLeavesDrawn.Palms(CutLeaves.SheetOf(LeafSpray.PalmFrond)) : drawn[part];

        void Fill(int level, Mesh[] meshes)
        {
            levels[level] = meshes;
            for (int part = 0; part < Parts; part++)
            {
                int sum = 0;
                foreach (var mesh in meshes) sum += (int)mesh.GetIndexCount(part) / 3;
                triangles[level, part] = sum / Mathf.Max(1, meshes.Length);
            }
        }

        public void Release()
        {
            foreach (var m in drawn)
                if (m == null) continue;
                else if (Application.isPlaying) Object.Destroy(m);
                else Object.DestroyImmediate(m);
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
    readonly List<Matrix4x4>[] drawn;
    readonly GraphicsBuffer[] buffers;
    readonly MaterialPropertyBlock[] blocks;
    readonly int[] shapeOf;
    readonly bool[] shading, felled;
    readonly Plane[] planes = new Plane[6];
    bool[] seen;
    int[] sides;
    Bounds extent;
    bool stale = true;

    public bool Hidden;
    public int Count => places.Length;
    public int Drawn(int level) => Shading(level) + Quiet(level);
    public int Shading(int level) => Sum(level * 2);
    int Quiet(int level) => Sum(level * 2 + 1);

    int Sum(int set)
    {
        int sum = 0;
        for (int shape = 0; shape < shapes.Count; shape++) sum += drawn[set * shapes.Count + shape].Count;
        return sum;
    }

    public int Triangles(int level) => shapes.Triangles(level);

    public PalmStand(Shapes shapes, Transform root, List<PalmGroves.Palm> palms)
    {
        this.shapes = shapes;
        this.root = root;
        places = new Matrix4x4[palms.Count];
        shapeOf = new int[palms.Count];
        int lists = Levels * 2 * shapes.Count;
        drawn = Enumerable.Range(0, lists).Select(_ => new List<Matrix4x4>()).ToArray();
        buffers = new GraphicsBuffer[lists];
        blocks = new MaterialPropertyBlock[lists];
        middles = new Vector3[palms.Count];
        shading = new bool[palms.Count];
        felled = new bool[palms.Count];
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
            shapeOf[i] = p.shape;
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
        sides = Enumerable.Repeat(-1, patches.Count).ToArray();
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
            int side = Side(away, Farthest(eye, p.bounds));
            if (inView == seen[i] && side >= 0 && side == sides[i]) continue;
            seen[i] = inView;
            bool settled = side >= 0;
            foreach (int palm in p.palms)
            {
                float off = Vector3.Distance(eye, middles[palm]);
                bool near = off < TreeLevels.PalmWholeTo, far = off > TreeLevels.PalmPlainTo;
                float w = TreeLevels.Toward(whole[palm], near, at);
                float d = TreeLevels.Toward(distant[palm], far, at);
                bool shades = Shades(off);
                if (w != whole[palm] || d != distant[palm] || shades != shading[palm]) stale = true;
                whole[palm] = w;
                distant[palm] = d;
                shading[palm] = shades;
                settled &= w == (near ? 1f : 0f) && d == (far ? 1f : 0f);
            }
            sides[i] = settled ? side : -1;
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
                    if (lifted[palm] != null || felled[palm]) continue;
                    int quiet = shading[palm] ? 0 : 1, shape = shapeOf[palm], n = shapes.Count;
                    Add(drawn[quiet * n + shape], places[palm], TreeLevels.Whole(1f, whole[palm]));
                    Add(drawn[(2 + quiet) * n + shape], places[palm], TreeLevels.Plain(1f, whole[palm], distant[palm]));
                    Add(drawn[(4 + quiet) * n + shape], places[palm], TreeLevels.Distant(1f, whole[palm], distant[palm]));
                }
            }
        }
        for (int set = 0; set < drawn.Length; set++) Drawn(set, upload);
    }

    public static float Farthest(Vector3 eye, Bounds b)
    {
        var d = Vector3.Max(eye - b.min, b.max - eye);
        return d.magnitude;
    }

    static void Add(List<Matrix4x4> into, Matrix4x4 place, Vector2 band)
    {
        if (TreeLevels.Drawn(band)) into.Add(TreeLevels.Banded(place, band));
    }

    void Drawn(int list, bool upload)
    {
        var places = drawn[list];
        if (places.Count == 0) return;
        int set = list / shapes.Count, shape = list % shapes.Count, level = set / 2;
        var shadows = set % 2 == 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var buffer = buffers[list];
        if (buffer == null || buffer.count < places.Count)
        {
            buffer?.Release();
            buffer = buffers[list] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(places.Count), 64);
            upload = true;
        }
        if (upload) buffer.SetData(places);
        var block = blocks[list] ??= new MaterialPropertyBlock();
        block.SetBuffer(shapes.Cut ? TreesId : PlacesId, buffer);
        if (shapes.Cut)
        {
            block.SetVector(CrownId, shapes.crowns[shape]);
            block.SetVector(TintId, IslandPlantStand.Tint);
            block.SetFloat(FootLightId, PlantStand.OpenSkyFoot);
        }
        var mesh = shapes.levels[level][shape];
        for (int part = 0; part < Parts; part++)
        {
            if (shapes.Drawn(part) is not { } look) continue;
            var rp = new RenderParams(look) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
            Graphics.RenderMeshPrimitives(rp, mesh, part, places.Count);
        }
    }

    public int Fell(System.Predicate<Vector2> falls)
    {
        int down = 0;
        for (int i = 0; i < places.Length; i++)
        {
            var foot = places[i].MultiplyPoint3x4(Vector3.zero);
            bool was = felled[i];
            felled[i] = falls != null && falls(World.Of(new Vector2(foot.x, foot.z)));
            stale |= was != felled[i];
            if (felled[i]) down++;
        }
        return down;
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
        int shape = shapeOf[palm];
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
