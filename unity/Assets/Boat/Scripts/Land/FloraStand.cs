using System.Collections.Generic;
using UnityEngine;

// The island flora's new kinds in the scene (F60): ShoreFlora's and GardenFlora's plants in squares of the island, drawn many at a time with Boat/Forest Tree from a buffer of their places as PlantStand's are, each kind and shape in a whole level near and a plain one further, cross-fading over TreeLevels.FadeSeconds: shrubs whole within ShrubWholeTo and plain to ShrubFarTo, casting no shadow; trees whole within TreeWholeTo and plain to TreeFarTo, with shadows; the plants standing are listed for the views to find (Standing); each kind's hue range and leaf undersides from the flora palette, its leaves flicked over in a strong wind.
public sealed class FloraStand
{
    public const float Square = 48f, ShrubWholeTo = 40f, ShrubFarTo = TreeLevels.PlantsHighTo, TreeWholeTo = 140f, TreeFarTo = 1500f;
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash");

    public static readonly FloraKind[] Kinds =
    {
        FloraKind.Naupaka, FloraKind.TreeHeliotrope, FloraKind.TropicalAlmond, FloraKind.BeachMahogany,
        FloraKind.Breadfruit, FloraKind.Ti, FloraKind.Croton, FloraKind.RedHibiscus, FloraKind.Frangipani, FloraKind.Banana,
    };

    public static bool IsTree(FloraKind k) => ShoreFlora.IsTree(k) || GardenShapes.IsTree(k);

    public static int ShapesOf(FloraKind k) => GardenShapes.Grows(k) ? GardenShapes.ShapesOf(k) : ShoreShapes.ShapesOf(k);

    public static ForestShapes.Shape Make(FloraKind k, int shape, bool whole) => GardenShapes.Grows(k) ? GardenShapes.Make(k, shape, whole) : ShoreShapes.Make(k, shape, whole);

    public static float WholeTo(FloraKind k) => IsTree(k) ? TreeWholeTo : ShrubWholeTo;

    public static float FarTo(FloraKind k) => IsTree(k) ? TreeFarTo : ShrubFarTo;

    sealed class Level
    {
        public Mesh mesh;
        public readonly List<Matrix4x4> drawn = new();
        public GraphicsBuffer buffer;
        public MaterialPropertyBlock block;
        public Bounds bounds;
        public bool bounded;

        public void Clear()
        {
            drawn.Clear();
            bounded = false;
        }

        public void Add(List<Matrix4x4> places, Vector2 band, Bounds patch)
        {
            if (places.Count == 0 || !TreeLevels.Drawn(band)) return;
            ForestStand.Add(drawn, places, band);
            if (bounded) bounds.Encapsulate(patch);
            else bounds = patch;
            bounded = true;
        }
    }

    sealed class Slot
    {
        public FloraKind kind;
        public int shape;
        public readonly Level whole = new(), plain = new();
    }

    sealed class Patch
    {
        public Bounds bounds;
        public List<Matrix4x4>[] slots;
    }

    static (FloraKind kind, int shape, ForestShapes.Shape whole, ForestShapes.Shape plain)[] shapes;
    static Mesh[] meshes;
    static readonly object shaping = new();

    readonly Slot[] slots;
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly Plane[] planes = new Plane[6];
    bool[] seen = new bool[0];
    float[][] shownBy = new float[0][], wholeBy = new float[0][];
    bool stale = true;

    public int[] Counts { get; }

    public static readonly List<FloraStand> Standing = new();

    readonly List<(FloraKind kind, Vector3 at, Vector3 size)> placed = new();

    public IReadOnlyList<(FloraKind kind, Vector3 at, Vector3 size)> Placed => placed;

    public static int SlotOf(FloraKind k, int shape)
    {
        int i = 0;
        foreach (var kind in Kinds)
        {
            if (kind == k) return i + Mathf.Clamp(shape, 0, ShapesOf(k) - 1);
            i += ShapesOf(kind);
        }
        return -1;
    }

    public static int SlotCount => SlotOf(Kinds[Kinds.Length - 1], int.MaxValue) + 1;

    public static void Prepare()
    {
        lock (shaping)
        {
            if (shapes != null) return;
            var list = new List<(FloraKind, int, ForestShapes.Shape, ForestShapes.Shape)>();
            foreach (var k in Kinds)
                for (int s = 0; s < ShapesOf(k); s++) list.Add((k, s, Make(k, s, true), Make(k, s, false)));
            shapes = list.ToArray();
        }
    }

    static void Meshes()
    {
        if (meshes != null && meshes[0] != null) return;
        Prepare();
        meshes = new Mesh[shapes.Length * 2];
        for (int i = 0; i < shapes.Length; i++)
        {
            meshes[i * 2] = PlantStand.Make(shapes[i].whole, shapes[i].kind + " " + shapes[i].shape);
            meshes[i * 2 + 1] = PlantStand.Make(shapes[i].plain, shapes[i].kind + " " + shapes[i].shape + " plain");
        }
    }

    public FloraStand(IslandPlan plan, List<FloraPiece> pieces, Material material)
    {
        this.material = material;
        Meshes();
        slots = new Slot[shapes.Length];
        for (int i = 0; i < shapes.Length; i++)
        {
            slots[i] = new Slot { kind = shapes[i].kind, shape = shapes[i].shape };
            slots[i].whole.mesh = meshes[i * 2];
            slots[i].plain.mesh = meshes[i * 2 + 1];
        }
        Counts = new int[slots.Length];
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        var bySquare = new Dictionary<long, Patch>();
        foreach (var p in pieces)
        {
            int slot = SlotOf(p.kind, p.shape);
            if (slot < 0) continue;
            var at = c + p.at + Vector3.down * 0.05f;
            long key = ((long)Mathf.FloorToInt(at.x / Square) << 32) ^ (uint)Mathf.FloorToInt(at.z / Square);
            if (!bySquare.TryGetValue(key, out var patch))
            {
                patch = new Patch { bounds = new Bounds(at, Vector3.zero), slots = new List<Matrix4x4>[slots.Length] };
                for (int k = 0; k < slots.Length; k++) patch.slots[k] = new List<Matrix4x4>();
                bySquare[key] = patch;
                patches.Add(patch);
            }
            float reach = Mathf.Max(p.size.x, p.size.z) * 1.5f + 1f;
            patch.bounds.Encapsulate(new Bounds(at + Vector3.up * p.size.y * 0.5f, new Vector3(reach, p.size.y + 1f, reach)));
            patch.slots[slot].Add(Matrix4x4.TRS(at, Quaternion.Euler(0f, p.turn, 0f), p.size));
            Counts[slot]++;
            placed.Add((p.kind, at, p.size));
        }
        Standing.Add(this);
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null || patches.Count == 0) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var eye = cam.transform.position;
        if (seen.Length != patches.Count)
        {
            seen = new bool[patches.Count];
            shownBy = new float[patches.Count][];
            wholeBy = new float[patches.Count][];
            for (int i = 0; i < patches.Count; i++)
            {
                shownBy[i] = new float[2];
                wholeBy[i] = new float[2];
            }
            stale = true;
        }
        float step = GameClock.Step;
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = Vector3.Distance(eye, p.bounds.ClosestPoint(eye));
            bool inView = GeometryUtility.TestPlanesAABB(planes, p.bounds);
            float at = inView && seen[i] ? step : -1f;
            for (int t = 0; t < 2; t++)
            {
                bool tree = t == 1;
                float s = TreeLevels.Toward(shownBy[i][t], away < (tree ? TreeFarTo : ShrubFarTo), at);
                float w = TreeLevels.Toward(wholeBy[i][t], away < (tree ? TreeWholeTo : ShrubWholeTo), at);
                if (s != shownBy[i][t] || w != wholeBy[i][t]) stale = true;
                shownBy[i][t] = s;
                wholeBy[i][t] = w;
            }
            if (inView != seen[i]) stale = true;
            seen[i] = inView;
        }
        bool upload = stale;
        if (stale)
        {
            stale = false;
            foreach (var s in slots)
            {
                s.whole.Clear();
                s.plain.Clear();
            }
            for (int i = 0; i < patches.Count; i++)
            {
                if (!seen[i]) continue;
                for (int k = 0; k < slots.Length; k++)
                {
                    var list = patches[i].slots[k];
                    if (list.Count == 0) continue;
                    int t = IsTree(slots[k].kind) ? 1 : 0;
                    slots[k].whole.Add(list, TreeLevels.Whole(shownBy[i][t], wholeBy[i][t]), patches[i].bounds);
                    slots[k].plain.Add(list, TreeLevels.Plain(shownBy[i][t], wholeBy[i][t]), patches[i].bounds);
                }
            }
        }
        foreach (var s in slots)
        {
            Drawn(s, s.whole, upload);
            Drawn(s, s.plain, upload);
        }
    }

    void Drawn(Slot slot, Level level, bool upload)
    {
        var list = level.drawn;
        if (list.Count == 0) return;
        if (level.buffer == null || level.buffer.count < list.Count)
        {
            level.buffer?.Release();
            level.buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(list.Count), 64);
            upload = true;
        }
        ForestStand.DrawnBytes += list.Count * 64L;
        if (upload)
        {
            level.buffer.SetData(list);
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = level.block ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, level.buffer);
        block.SetVector(TintId, FloraPalette.ShaderTint(slot.kind));
        block.SetFloat(UndersidesId, 1f);
        block.SetVector(LeafFlashId, PlantStand.Flash);
        var shadows = IsTree(slot.kind) ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        var rp = new RenderParams(material) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = level.bounds, matProps = block };
        Graphics.RenderMeshPrimitives(rp, level.mesh, 0, list.Count);
    }

    public Bounds DrawnBounds(FloraKind kind, bool whole)
    {
        var b = new Bounds();
        bool any = false;
        foreach (var s in slots)
        {
            if (s.kind != kind) continue;
            var level = whole ? s.whole : s.plain;
            if (!level.bounded || level.drawn.Count == 0) continue;
            if (any) b.Encapsulate(level.bounds);
            else b = level.bounds;
            any = true;
        }
        return b;
    }

    public void Release()
    {
        Standing.Remove(this);
        foreach (var s in slots)
        {
            s.whole.buffer?.Release();
            s.plain.buffer?.Release();
            s.whole.buffer = s.plain.buffer = null;
        }
    }
}
