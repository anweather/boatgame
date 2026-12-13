using System.Collections.Generic;
using UnityEngine;

// The forest island's trees in the scene (B150, B213: every kind, the growth under them drawn only within LowDrawn of the eye): ForestTrees' trees in squares of the island, each square's turns, places and sizes worked out once (ForestShapes.Stand), drawn many at a time with Boat/Forest Tree from a buffer of their places (no instancing variants: a build strips those no material asks for); whole within Whole of the eye (and casting the canopy's shadows within ShadowReach, as the palms', B409), plain past it, none in a square out of the view unless it is near enough to shade it; a square crossing Whole, LowDrawn or ShrubWhole cross-fades its trees between their levels, or thins its low growth away, over TreeLevels.FadeSeconds (F49), each place carrying its dither band (TreeLevels.Banded), and one out of the view takes its levels at once. Islands makes it with the forest island and draws it while the island itself is shown (past that, ForestBeacon's far shape carries the canopy).
public sealed class ForestStand
{
    public const float Whole = TreeLevels.ForestWholeTo, Square = TreeLevels.Square, ShadeNear = 120f, ShadowReach = PalmStand.ShadowReach, FootShade = 1.5f, TimberShade = 6f, ResinShade = 8f, PineShade = 5f, SpruceShade = 3.5f, AspenShade = 3.5f, LowDrawn = TreeLevels.LowGrowthTo, ShrubWhole = TreeLevels.ShrubWholeTo;
    static readonly int Kinds = System.Enum.GetValues(typeof(ForestTrees.Kind)).Length;
    static readonly int TreesId = Shader.PropertyToID("_Trees");

    internal sealed class Patch
    {
        public Bounds bounds;
        public readonly List<Matrix4x4>[] kinds = Lists();
    }

    static Mesh[] wholeMeshes, plainMeshes;
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly List<Matrix4x4>[] near = Lists(), quiet = Lists(), far = Lists();
    readonly Plane[] planes = new Plane[6];
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Kinds * 3];
    readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Kinds * 3];

    static List<Matrix4x4>[] Lists()
    {
        var lists = new List<Matrix4x4>[Kinds];
        for (int k = 0; k < Kinds; k++) lists[k] = new List<Matrix4x4>();
        return lists;
    }

    public int[] Counts { get; } = new int[Kinds];
    Bounds extent;

    public int Count { get; }

    public sealed class Laid
    {
        internal readonly List<Patch> patches = new();
        internal readonly int[] counts = new int[Kinds];
        internal Bounds extent;
        internal int count;
    }

    public ForestStand(IslandPlan plan, List<ForestTrees.Tree> trees, Material material) : this(Lay(plan, trees), material) { }

    public ForestStand(Laid laid, Material material)
    {
        this.material = material;
        Shapes();
        patches.AddRange(laid.patches);
        extent = laid.extent;
        Count = laid.count;
        System.Array.Copy(laid.counts, Counts, Kinds);
    }

    public static Laid Lay(IslandPlan plan, List<ForestTrees.Tree> trees)
    {
        var laid = new Laid();
        var patches = laid.patches;
        var extent = new Bounds(new Vector3(plan.centre.x, 0f, plan.centre.y), Vector3.one);
        var bySquare = new Dictionary<long, Patch>();
        foreach (var t in trees)
        {
            ForestShapes.Stand(t, plan.centre, out var at, out var turn, out var size);
            long key = ((long)Mathf.FloorToInt(at.x / Square) << 32) ^ (uint)Mathf.FloorToInt(at.z / Square);
            if (!bySquare.TryGetValue(key, out var p))
            {
                p = new Patch { bounds = new Bounds(at, Vector3.zero) };
                bySquare[key] = p;
                patches.Add(p);
            }
            float reach = t.kind == ForestTrees.Kind.Windfall ? t.height : t.height * 0.45f;
            p.bounds.Encapsulate(new Bounds((at + new Vector3(t.tip.x - t.foot.x, t.tip.y - t.foot.y, t.tip.z - t.foot.z) * 0.5f), Vector3.one * (reach * 2f + 4f)));
            p.kinds[(int)t.kind].Add(Matrix4x4.TRS(at, turn, size));
            extent.Encapsulate(p.bounds);
            laid.count++;
            laid.counts[(int)t.kind]++;
        }
        laid.extent = extent;
        return laid;
    }

    public static List<PalmPlan.Standing> Shade(List<ForestTrees.Tree> trees)
    {
        var shade = new List<PalmPlan.Standing>();
        foreach (var t in trees)
        {
            if (!ForestTrees.Standing(t.kind)) continue;
            shade.Add(new PalmPlan.Standing
            {
                foot = new Vector2(t.foot.x, t.foot.z),
                crown = new Vector2(t.tip.x, t.tip.z),
                footReach = t.Across * FootShade,
                crownReach = t.kind switch { ForestTrees.Kind.Resin => ResinShade, ForestTrees.Kind.Pine => PineShade, ForestTrees.Kind.Spruce => SpruceShade, ForestTrees.Kind.Aspen => AspenShade, _ => TimberShade },
            });
        }
        return shade;
    }

    public const int SolidTrunksForest = 0;

    public static IEnumerable<int> Trunks(Transform parent, IslandPlan plan, List<ForestTrees.Tree> trees, int each)
    {
        SolidTrunks.Drop(plan, SolidTrunksForest);
        var root = new GameObject("Trunks") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        root.transform.SetParent(parent, false);
        long island = Flax.Island(plan);
        for (int index = 0; index < trees.Count; index++)
        {
            var t = trees[index];
            if (ForestTrees.Low(t.kind) && t.kind != ForestTrees.Kind.Sapling) continue;
            ForestShapes.Stand(t, plan.centre, out var at, out var turn, out _);
            if (index > 0 && index % each == 0) yield return index;
            var go = new GameObject("Trunk") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            go.transform.SetParent(root.transform, false);
            go.transform.SetPositionAndRotation(at, turn);
            var c = go.AddComponent<CapsuleCollider>();
            float radius = t.Across * 0.5f;
            c.radius = radius;
            if (t.kind == ForestTrees.Kind.Windfall)
            {
                c.direction = 2;
                c.height = t.height;
                c.center = new Vector3(0f, 0f, t.height * 0.5f);
            }
            else
            {
                float tall = t.height * t.kind switch { ForestTrees.Kind.Resin => ForestShapes.ResinCrownFrom, ForestTrees.Kind.Pine => ForestShapes.PineCrownFrom, ForestTrees.Kind.Aspen => ForestShapes.AspenCrownFrom, ForestTrees.Kind.Spruce => 0.3f, ForestTrees.Kind.Sapling => 0.6f, _ => ForestShapes.CrownFrom };
                c.height = tall;
                c.center = new Vector3(0f, tall * 0.5f, 0f);
                SolidTrunks.Add(plan, SolidTrunksForest, at, at + turn * Vector3.up * Mathf.Min(tall, SolidTrunks.High + 0.5f), radius, t.kind.ToString());
            }
            if (t.kind != ForestTrees.Kind.Resin) continue;
            var resin = go.AddComponent<ResinTree>();
            resin.Island = island;
            resin.Index = index;
            resin.Radius = radius;
        }
    }

    static ForestShapes.Shape[] wholeShapes, plainShapes;
    static readonly object shaping = new();

    public static void Prepare()
    {
        lock (shaping)
        {
            if (wholeShapes != null) return;
            var w = new ForestShapes.Shape[Kinds];
            var p = new ForestShapes.Shape[Kinds];
            for (int k = 0; k < Kinds; k++)
            {
                w[k] = ForestShapes.Of((ForestTrees.Kind)k, true);
                p[k] = ForestShapes.Of((ForestTrees.Kind)k, false);
            }
            plainShapes = p;
            wholeShapes = w;
        }
    }

    static void Shapes()
    {
        if (wholeMeshes != null && wholeMeshes[0] != null) return;
        Prepare();
        wholeMeshes = new Mesh[Kinds];
        plainMeshes = new Mesh[Kinds];
        for (int k = 0; k < Kinds; k++)
        {
            var kind = (ForestTrees.Kind)k;
            wholeMeshes[k] = Make(wholeShapes[k], kind.ToString());
            plainMeshes[k] = Make(plainShapes[k], kind + ", far");
        }
    }

    static Mesh Make(ForestShapes.Shape s, string name)
    {
        var m = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        m.SetVertices(s.verts);
        m.SetNormals(s.normals);
        m.SetColors(s.colors);
        m.SetUVs(3, s.sway);
        m.SetTriangles(s.tris, 0);
        m.RecalculateBounds();
        return m;
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null) return;
        Shapes();
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var eye = cam.transform.position;
        if (seen.Length != patches.Count)
        {
            seen = new bool[patches.Count];
            whole = new float[patches.Count];
            shades = new bool[patches.Count];
            low = new float[patches.Count];
            shrub = new float[patches.Count];
            stale = true;
        }
        float step = GameClock.Step;
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = Vector3.Distance(eye, p.bounds.ClosestPoint(eye));
            bool inView = away <= ShadeNear || GeometryUtility.TestPlanesAABB(planes, p.bounds);
            float at = inView && seen[i] ? step : -1f;
            float w = TreeLevels.Toward(whole[i], away < Whole, at), l = TreeLevels.Toward(low[i], away < LowDrawn, at), b = TreeLevels.Toward(shrub[i], away < ShrubWhole, at);
            bool shade = away < ShadowReach;
            if (inView != seen[i] || w != whole[i] || l != low[i] || b != shrub[i] || shade != shades[i]) stale = true;
            seen[i] = inView;
            shades[i] = shade;
            whole[i] = w;
            low[i] = l;
            shrub[i] = b;
        }
        bool upload = stale;
        if (stale)
        {
            stale = false;
            for (int k = 0; k < Kinds; k++)
            {
                near[k].Clear();
                quiet[k].Clear();
                far[k].Clear();
            }
            for (int i = 0; i < patches.Count; i++)
            {
                if (!seen[i]) continue;
                var p = patches[i];
                for (int k = 0; k < Kinds; k++)
                {
                    var kind = (ForestTrees.Kind)k;
                    float shown = ForestTrees.Low(kind) ? low[i] : 1f, w = kind == ForestTrees.Kind.Bush ? shrub[i] : whole[i];
                    Add(shades[i] ? near[k] : quiet[k], p.kinds[k], TreeLevels.Whole(shown, w));
                    Add(far[k], p.kinds[k], TreeLevels.Plain(shown, w));
                }
            }
        }
        for (int k = 0; k < Kinds; k++)
        {
            Drawn(k, wholeMeshes[k], near[k], ForestTrees.Low((ForestTrees.Kind)k) && k != (int)ForestTrees.Kind.Sapling ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On, upload);
            Drawn(Kinds + k, plainMeshes[k], far[k], UnityEngine.Rendering.ShadowCastingMode.Off, upload);
            Drawn(Kinds * 2 + k, wholeMeshes[k], quiet[k], UnityEngine.Rendering.ShadowCastingMode.Off, upload);
        }
    }

    internal static void Add(List<Matrix4x4> into, List<Matrix4x4> places, Vector2 band)
    {
        if (places.Count == 0 || !TreeLevels.Drawn(band)) return;
        if (TreeLevels.Full(band))
        {
            into.AddRange(places);
            return;
        }
        foreach (var m in places) into.Add(TreeLevels.Banded(m, band));
    }

    bool[] seen = new bool[0];
    bool[] shades = new bool[0];
    float[] whole = new float[0], low = new float[0], shrub = new float[0];
    bool stale = true;

    public static long DrawnBytes, UploadedBytes;

    void Drawn(int slot, Mesh mesh, List<Matrix4x4> list, UnityEngine.Rendering.ShadowCastingMode shadows, bool upload)
    {
        if (list.Count == 0) return;
        var buffer = buffers[slot];
        if (buffer == null || buffer.count < list.Count)
        {
            buffer?.Release();
            buffer = buffers[slot] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(list.Count), 64);
            upload = true;
        }
        DrawnBytes += list.Count * 64L;
        if (upload)
        {
            buffer.SetData(list);
            UploadedBytes += list.Count * 64L;
        }
        var block = blocks[slot] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        var rp = new RenderParams(material) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
        Graphics.RenderMeshPrimitives(rp, mesh, 0, list.Count);
    }

    public void Release()
    {
        for (int i = 0; i < buffers.Length; i++)
        {
            buffers[i]?.Release();
            buffers[i] = null;
        }
    }
}
