using System.Collections.Generic;
using UnityEngine;

public sealed partial class IslandPlantStand
{
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash");
    static readonly int BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");

    public const float ShadowReach = PalmStand.ShadowReach;
    const int Whole = 0, LowShading = 1, LowQuiet = 2, Far = 3, Lists = 4;
    static readonly int[] LevelOf = { 0, 1, 1, 2 };

    sealed class SlotDrawn
    {
        public int slot;
        public IslandPlantShapes.Levels to;
        public Mesh[] leafed;
        public readonly List<Matrix4x4>[] drawn = new List<Matrix4x4>[Lists];
        public readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Lists];
        public readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Lists];
        public readonly bool[] fades = new bool[Lists];
        public readonly List<Held> held = new();
        public bool stale = true, uploads, near;
    }

    sealed class Held
    {
        public Square32 square;
        public List<Matrix4x4> places, leafed;
        public float shown, whole, distant;
        public bool shades;
    }

    sealed class Square32
    {
        public Laid of;
        public Bounds bounds;
        public bool seen, wasSeen;
        public float away;
    }

    static readonly Dictionary<int, Mesh[]> meshes = new();
    static readonly Dictionary<(int, LeafSheet), Mesh[]> leafedMeshes = new();

    readonly List<SlotDrawn> slots = new();
    readonly List<Square32> squares = new();
    readonly Material material;
    readonly LeafSheet? sheet;
    Material leaves;
    readonly Plane[] planes = new Plane[6];
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    Bounds extent;

    public int Count { get; private set; }

    public static System.Collections.IEnumerable MeshesInParts(Laid laid, double msAFrame)
    {
        long from = GameClock.Ticks;
        double most = msAFrame * GameClock.TicksASecond / 1000.0;
        foreach (int slot in laid.slots)
        {
            if (meshes.TryGetValue(slot, out var known) && known[0] != null) continue;
            var shapes = ShapesOf(slot);
            var made = new Mesh[Levels];
            for (int l = 0; l < Levels; l++) made[l] = PlantStand.Make(shapes[l], KindOf(slot) + " " + slot % MostShapes + ", " + (IslandPlantShapes.Level)l);
            meshes[slot] = made;
            if (GameClock.Ticks - from < most) continue;
            yield return null;
            from = GameClock.Ticks;
        }
        if (laid.sheet is not { } sheet) yield break;
        foreach (int slot in laid.slots)
        {
            if (leafedMeshes.TryGetValue((slot, sheet), out var known) && known[0] != null || LeafedOf(slot, sheet) is not { } shapes) continue;
            var made = new Mesh[Levels];
            for (int l = 0; l < Levels; l++) made[l] = PlantStand.Make(shapes[l], KindOf(slot) + " " + slot % MostShapes + " leafed, " + (IslandPlantShapes.Level)l);
            leafedMeshes[(slot, sheet)] = made;
            if (GameClock.Ticks - from < most) continue;
            yield return null;
            from = GameClock.Ticks;
        }
    }

    readonly Dictionary<int, SlotDrawn> bySlot = new();

    public IslandPlantStand(IslandPlan plan, Laid laid, Material material)
    {
        this.material = material;
        sheet = laid.sheet;
        foreach (var _ in MeshesInParts(laid, double.MaxValue)) { }
        extent = new Bounds(new Vector3(plan.centre.x, 0f, plan.centre.y), Vector3.one);
        Put(laid);
    }

    SlotDrawn SlotOf(int k)
    {
        if (bySlot.TryGetValue(k, out var slot)) return slot;
        slot = new SlotDrawn { slot = k, to = IslandPlantShapes.LevelsOf(KindOf(k)), leafed = sheet is { } on && leafedMeshes.TryGetValue((k, on), out var made) ? made : null };
        for (int l = 0; l < Lists; l++) slot.drawn[l] = new List<Matrix4x4>();
        bySlot[k] = slot;
        slots.Add(slot);
        return slot;
    }

    public void Put(Laid laid)
    {
        foreach (var patch in laid.patches)
        {
            var bounds = new Bounds();
            bounds.SetMinMax(patch.low, patch.high);
            var square = new Square32 { bounds = bounds, of = laid };
            squares.Add(square);
            extent.Encapsulate(bounds);
            foreach (var pair in patch.kinds)
            {
                Count += pair.Value.Count;
                var slot = SlotOf(pair.Key);
                slot.held.Add(new Held { square = square, places = pair.Value, leafed = sheet is { } from && slot.leafed != null ? Leafed(pair.Key, from, pair.Value) : pair.Value });
            }
        }
    }

    public void Take(Laid laid)
    {
        squares.RemoveAll(s => s.of == laid);
        foreach (int k in laid.slots)
        {
            var slot = SlotOf(k);
            foreach (var h in slot.held)
                if (h.square.of == laid) Count -= h.places.Count;
            if (slot.held.RemoveAll(h => h.square.of == laid) > 0) slot.stale = true;
        }
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null || squares.Count == 0) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var eye = cam.transform.position;
        hidden.Look(hills, squares.Count, i => (squares[i].bounds.min, squares[i].bounds.max));
        for (int i = 0; i < squares.Count; i++)
        {
            var s = squares[i];
            s.away = Vector3.Distance(eye, s.bounds.ClosestPoint(eye));
            s.wasSeen = s.seen;
            s.seen = s.away <= ShadowReach || !hidden[i] && GeometryUtility.TestPlanesAABB(planes, s.bounds);
        }
        if (sheet is { } wanted)
        {
            var got = IslandLeavesDrawn.For(wanted, Vector3.Distance(eye, extent.ClosestPoint(eye)));
            if (got != leaves)
                foreach (var slot in slots) slot.stale |= slot.leafed != null;
            leaves = got;
        }
        float step = GameClock.Step;
        foreach (var slot in slots)
        {
            bool cut = leaves != null && slot.leafed != null;
            float far = cut ? IslandPlantShapes.LeafedTo(slot.to) : slot.to.far;
            foreach (var h in slot.held)
            {
                var s = h.square;
                if (!s.seen && !s.wasSeen) continue;
                float at = s.seen && s.wasSeen ? step : -1f;
                float shown = TreeLevels.Toward(h.shown, s.away < far, at), whole = TreeLevels.Toward(h.whole, s.away < slot.to.whole, at), distant = TreeLevels.Toward(h.distant, s.away >= slot.to.low, at);
                bool shades = slot.to.shadow && s.away < ShadowReach;
                if (s.seen != s.wasSeen || shown != h.shown || whole != h.whole || distant != h.distant || shades != h.shades) slot.stale = true;
                h.shown = shown;
                h.whole = whole;
                h.distant = distant;
                h.shades = shades;
            }
            slot.uploads = slot.stale;
            slot.near = false;
            foreach (var h in slot.held) slot.near |= h.shades && h.square.seen;
            if (slot.stale) Gather(slot, cut);
        }
        for (int which = 0; which < Lists; which++)
            foreach (var slot in slots) Drawn(slot, which, (leaves != null && slot.leafed != null ? slot.leafed : meshes[slot.slot])[LevelOf[which]], which == Whole ? slot.near : which == LowShading, slot.uploads);
    }

    static readonly System.Comparison<Held> NearestFirst = (a, b) => a.square.away.CompareTo(b.square.away);

    static void Gather(SlotDrawn slot, bool cut)
    {
        slot.stale = false;
        foreach (var list in slot.drawn) list.Clear();
        slot.held.Sort(NearestFirst);
        foreach (var h in slot.held)
        {
            if (!h.square.seen || h.shown <= 0f) continue;
            var places = cut ? h.leafed : h.places;
            ForestStand.Add(slot.drawn[Whole], places, TreeLevels.Whole(h.shown, h.whole));
            ForestStand.Add(slot.drawn[h.shades ? LowShading : LowQuiet], places, TreeLevels.Plain(h.shown, h.whole, h.distant));
            ForestStand.Add(slot.drawn[Far], places, TreeLevels.Distant(h.shown, h.whole, h.distant));
        }
    }

    void Drawn(SlotDrawn slot, int which, Mesh mesh, bool shades, bool upload)
    {
        var list = slot.drawn[which];
        if (list.Count == 0) return;
        var buffer = slot.buffers[which];
        if (buffer == null || buffer.count < list.Count)
        {
            buffer?.Release();
            buffer = slot.buffers[which] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(list.Count), 64);
            upload = true;
        }
        ForestStand.DrawnBytes += list.Count * 64L;
        if (upload)
        {
            buffer.SetData(list);
            slot.fades[which] = TreeLevels.AnyFades(list);
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = slot.blocks[which] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        block.SetVector(TintId, Tint);
        block.SetFloat(UndersidesId, 0f);
        block.SetFloat(LitAlikeId, 1f);
        block.SetFloat(BarkedId, which != Far && IslandPlantShapes.Barked(KindOf(slot.slot)) ? 1f : 0f);
        block.SetFloat(FootLightId, FootLight);
        block.SetVector(LeafFlashId, PlantStand.Flash);
        LeafGrowthShown.Put(block, ShapesOf(slot.slot)[0], LeafGrowth.Of(KindOf(slot.slot)));
        var shadows = shades ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        var rp = new RenderParams(StandInFades.Of(material, slot.fades[which])) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
        DrawsTold.Tell("island plants", rp, mesh, 0, list.Count);
        if (leaves != null && slot.leafed != null)
        {
            rp.material = leaves;
            Graphics.RenderMeshPrimitives(rp, mesh, 1, list.Count);
            return;
        }
        CutLeavesStood.Draw(rp, mesh, ShapesOf(slot.slot)[LevelOf[which]], list.Count);
    }

    public void Release()
    {
        foreach (var slot in slots)
            for (int k = 0; k < Lists; k++)
            {
                slot.buffers[k]?.Release();
                slot.buffers[k] = null;
            }
    }
}
