using System.Collections.Generic;
using UnityEngine;

// The forest island's trees in the scene (B150, B213: every kind, the growth under them drawn only within LowDrawn of the eye): ForestTrees' trees in squares of the island, each square's turns, places and sizes worked out once (ForestShapes.Stand), drawn many at a time with Boat/Forest Tree from a buffer of their places (no instancing variants: a build strips those no material asks for); whole within Whole of the eye (the canopy's shadows within ShadowReach thrown apart from what is seen, by ShadeSquares, #1647), plain past it, none in a square out of the view; a square crossing Whole, LowDrawn or ShrubWhole cross-fades its trees between their levels, or thins its low growth away, over TreeLevels.FadeSeconds (F49), each place carrying its dither band (TreeLevels.Banded), and one out of the view takes its levels at once. Islands makes it with the forest island and draws it while the island itself is shown (past that, ForestBeacon's far shape carries the canopy).
public sealed partial class ForestStand
{
    static readonly int TreesId = Shader.PropertyToID("_Trees");

    internal sealed class Patch
    {
        public Bounds bounds;
        public readonly List<Matrix4x4>[] kinds = Lists();
    }

    static Levels<Mesh> meshes;
    Material leaves;
    int[] nearestFirst = new int[0];
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly List<Matrix4x4>[] near = Lists(), far = Lists();
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Kinds * 2];
    readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Kinds * 2];
    readonly bool[] fades = new bool[Kinds * 2];
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    readonly ShadeSquares shade;
    readonly Dictionary<ShadeSquares.One, (GraphicsBuffer places, MaterialPropertyBlock block)> thrown = new();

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
        internal readonly ShadeSquares shade = new();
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
        shade = laid.shade;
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
            var box = new Bounds(at + new Vector3(t.tip.x - t.foot.x, t.tip.y - t.foot.y, t.tip.z - t.foot.z) * 0.5f, Vector3.one * (reach * 2f + 4f));
            var place = Matrix4x4.TRS(at, turn, size);
            p.bounds.Encapsulate(box);
            p.kinds[(int)t.kind].Add(place);
            if (Shades(t.kind)) laid.shade.Add((int)t.kind, place, box.min, box.max);
            extent.Encapsulate(p.bounds);
            laid.count++;
            laid.counts[(int)t.kind]++;
        }
        laid.extent = extent;
        return laid;
    }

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

    static void Shapes()
    {
        if (meshes != null && meshes.whole[0] != null) return;
        Prepare();
        Mesh[] Every(System.Func<int, ForestTrees.Kind, Mesh> of)
        {
            var all = new Mesh[Kinds];
            for (int k = 0; k < Kinds; k++) all[k] = of(k, (ForestTrees.Kind)k);
            return all;
        }
        meshes = new Levels<Mesh>
        {
            whole = Every((k, kind) => Make(shapes.whole[k], kind.ToString())),
            plain = Every((k, kind) => Make(shapes.plain[k], kind + ", far")),
            leafed = shapes.leafed == null ? null : Every((k, kind) => PlantStand.Make(shapes.leafed[k], kind + ", leafed")),
        };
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
        AskLeaves(eye);
        if (seen.Length != patches.Count)
        {
            seen = new bool[patches.Count];
            whole = new float[patches.Count];
            low = new float[patches.Count];
            shrub = new float[patches.Count];
            stale = true;
        }
        float step = GameClock.Step;
        bool less = Settings.LowDetail;
        for (int i = hidden.Known(hills, patches.Count); i < patches.Count; i++) hidden.Add(patches[i].bounds.min, patches[i].bounds.max);
        Look(looked, planes, hidden, eye);
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = looked.Away[i];
            bool inView = !hidden[i] && looked.InPicture[i];
            float at = inView && seen[i] ? step : -1f;
            float w = TreeLevels.Toward(whole[i], away < StandIns.To(Whole, less), at), l = TreeLevels.Toward(low[i], away < StandIns.To(LowDrawn, less), at), b = TreeLevels.Toward(shrub[i], away < StandIns.To(ShrubWhole, less), at);
            if (inView != seen[i] || w != whole[i] || l != low[i] || b != shrub[i]) stale = true;
            seen[i] = inView;
            whole[i] = w;
            low[i] = l;
            shrub[i] = b;
        }
        Picture(cam, less);
        Span();
        bool upload = stale;
        if (stale)
        {
            stale = false;
            Gather();
        }
        for (int k = 0; k < Kinds; k++)
        {
            Drawn(k, leaves != null ? meshes.leafed[k] : meshes.whole[k], near[k], upload);
            Drawn(Kinds + k, meshes.plain[k], far[k], upload);
        }
        Shaded(eye, StandIns.To(ShadowReach, less));
    }

    void AskLeaves(Vector3 eye)
    {
        if (meshes.leafed == null || patches.Count == 0) return;
        float away = Vector3.Distance(eye, extent.ClosestPoint(eye));
        var got = away < LeavesAsked ? IslandLeavesDrawn.For(LeafSheet.Forest, away) : null;
        if (got != leaves) stale = true;
        leaves = got;
    }

    void Gather()
    {
        for (int k = 0; k < Kinds; k++)
        {
            near[k].Clear();
            far[k].Clear();
        }
        NearestFirst();
        foreach (int i in nearestFirst)
        {
            if (!seen[i]) continue;
            var p = patches[i];
            for (int k = 0; k < Kinds; k++)
            {
                if (GatherPictured(i, k, p.kinds[k])) continue;
                var kind = (ForestTrees.Kind)k;
                float shown = ForestTrees.Low(kind) ? low[i] : 1f, w = kind == ForestTrees.Kind.Bush ? shrub[i] : whole[i];
                Add(near[k], p.kinds[k], TreeLevels.Whole(shown, w));
                Add(far[k], p.kinds[k], TreeLevels.Plain(shown, w));
            }
        }
    }

    void NearestFirst()
    {
        if (nearestFirst.Length != patches.Count)
        {
            nearestFirst = new int[patches.Count];
            for (int i = 0; i < nearestFirst.Length; i++) nearestFirst[i] = i;
        }
        if (leaves == null) return;
        for (int i = 1; i < nearestFirst.Length; i++)
        {
            int one = nearestFirst[i], j = i;
            for (; j > 0 && looked.Away[nearestFirst[j - 1]] > looked.Away[one]; j--) nearestFirst[j] = nearestFirst[j - 1];
            nearestFirst[j] = one;
        }
    }

    void Shaded(Vector3 eye, float reach)
    {
        shade.Look(eye, reach);
        foreach (var one in shade.Near)
        {
            if (!thrown.TryGetValue(one, out var made))
            {
                made = (new GraphicsBuffer(GraphicsBuffer.Target.Structured, one.places.Count, 64), new MaterialPropertyBlock());
                made.places.SetData(one.places);
                made.block.SetBuffer(TreesId, made.places);
                LeafGrowthShown.Put(made.block, shapes.whole[one.kind], LeafGrowth.Of((ForestTrees.Kind)one.kind));
                thrown[one] = made;
            }
            var box = new Bounds();
            box.SetMinMax(one.lo, one.hi);
            var rp = new RenderParams(StandInFades.Of(material, false)) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly, receiveShadows = false, worldBounds = box, matProps = made.block };
            if (leaves != null)
            {
                CutLeavesStood.Draw("the forest's shade", rp, meshes.leafed[one.kind], shapes.leafed[one.kind], leaves, one.places.Count);
                continue;
            }
            DrawsTold.Tell("the forest's shade", rp, meshes.whole[one.kind], 0, one.places.Count);
            Graphics.RenderMeshPrimitives(rp, meshes.whole[one.kind], 0, one.places.Count);
        }
    }

    internal static void Look(BoxesSeen into, Plane[] planes, HiddenBoxes boxes, Vector3 eye)
    {
        for (int k = 0; k < planes.Length; k++) into.Plane(k, planes[k].normal, planes[k].distance);
        boxes.Seen(into, eye);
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
    float[] whole = new float[0], low = new float[0], shrub = new float[0];
    bool stale = true;

    public static long DrawnBytes, UploadedBytes;

    void Drawn(int slot, Mesh mesh, List<Matrix4x4> list, bool upload)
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
            fades[slot] = TreeLevels.AnyFades(list);
            UploadedBytes += list.Count * 64L;
        }
        var block = blocks[slot] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        LeafGrowthShown.Put(block, shapes.whole[slot % Kinds], LeafGrowth.Of((ForestTrees.Kind)(slot % Kinds)));
        var rp = new RenderParams(StandInFades.Of(material, fades[slot] || pictures[slot % Kinds] != null)) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true, worldBounds = extent, matProps = block };
        if (DrawnPictured(slot, rp, list.Count)) return;
        if (leaves != null && slot < Kinds)
        {
            CutLeavesStood.Draw("forest", rp, mesh, shapes.leafed[slot], leaves, list.Count);
            return;
        }
        DrawsTold.Tell("forest", rp, mesh, 0, list.Count);
        Graphics.RenderMeshPrimitives(rp, mesh, 0, list.Count);
    }

    public void Release()
    {
        foreach (var (places, _) in thrown.Values) places.Release();
        thrown.Clear();
        for (int i = 0; i < buffers.Length; i++)
        {
            buffers[i]?.Release();
            buffers[i] = null;
        }
    }
}
