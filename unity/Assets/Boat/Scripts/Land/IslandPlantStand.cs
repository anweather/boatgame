using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class IslandPlantStand
{
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash");
    static readonly int BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight"), LineId = Shader.PropertyToID("_StandInLine");

    public const float ShadowReach = PalmStand.ShadowReach;
    const int Whole = 0, LowShading = 1, LowQuiet = 2, Far = 3, Lists = 4;
    static readonly int[] LevelOf = { 0, 1, 1, 2 };

    sealed class SlotDrawn
    {
        public int slot;
        public IslandPlantShapes.Levels to;
        public Mesh[] leafed;
        public TreePictures.One picture;
        public float line;
        public readonly List<Matrix4x4>[] drawn = new List<Matrix4x4>[Lists];
        public readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Lists];
        public readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Lists];
        public readonly bool[] fades = new bool[Lists];
        public readonly Bounds[] boxes = new Bounds[Lists];
        public readonly List<(Block block, List<Held> held)> stands = new();
        public bool stale = true, uploads, nears, wasLow;
        public float wasFar = -1f;
    }

    sealed class Held
    {
        public Square32 square;
        public List<Matrix4x4> places, leafed;
        public float shown, whole, distant, smallest, tallest;
        public bool shades, nears, fars;
        public CalmBand calm;
    }

    sealed class Square32
    {
        public Bounds bounds;
        public bool seen, wasSeen, hides;
        public int hidesAt = -1;
        public float away;
    }

    sealed class Block
    {
        public Laid of;
        public Bounds bounds;
        public readonly List<Square32> squares = new();
        public bool near, wasNear;
        public Vector3[] lo, hi;
    }

    public const float BlockWide = 256f;

    static readonly Dictionary<int, Mesh[]> meshes = new();
    static readonly Dictionary<(int, LeafSheet), Mesh[]> leafedMeshes = new();

    public enum Forced { No, Whole, Low, Unshaded, OldFar, Picture }

    static readonly Material[] worn = new Material[1];

    public static Material Worn => worn[0];

    static readonly string TreesHeld = CommandLine.After("-trees-held");
    static readonly bool HeldNear = TreesHeld == "near", HeldOut = TreesHeld == "none";

    public Forced forced;
    public float spread = TreeLevels.OwnSpread;

    readonly List<SlotDrawn> slots = new();
    readonly List<Block> blocks = new();
    readonly Material material;
    readonly LeafSheet? sheet;
    Material leaves;
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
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
        worn[0] = this.material = material;
        sheet = laid.sheet;
        foreach (var _ in MeshesInParts(laid, double.MaxValue)) { }
        extent = new Bounds(new Vector3(plan.centre.x, 0f, plan.centre.y), Vector3.one);
        Put(laid);
    }

    SlotDrawn SlotOf(int k)
    {
        if (bySlot.TryGetValue(k, out var slot)) return slot;
        slot = new SlotDrawn { slot = k, to = IslandPlantShapes.LevelsOf(KindOf(k)), leafed = sheet is { } on && leafedMeshes.TryGetValue((k, on), out var cut) ? cut : null };
        for (int l = 0; l < Lists; l++) slot.drawn[l] = new List<Matrix4x4>();
        bySlot[k] = slot;
        slots.Add(slot);
        return slot;
    }

    public void Put(Laid laid)
    {
        var made = new Dictionary<(int x, int z), Block>();
        foreach (var patch in laid.patches)
        {
            var bounds = new Bounds();
            bounds.SetMinMax(patch.low, patch.high);
            var cell = (Mathf.FloorToInt(bounds.center.x / BlockWide), Mathf.FloorToInt(bounds.center.z / BlockWide));
            if (!made.TryGetValue(cell, out var block))
            {
                made[cell] = block = new Block { of = laid, bounds = bounds };
                blocks.Add(block);
            }
            block.bounds.Encapsulate(bounds);
            extent.Encapsulate(bounds);
            var square = new Square32 { bounds = bounds };
            block.squares.Add(square);
            foreach (var pair in patch.kinds)
            {
                Count += pair.Value.Count;
                var (smallest, tallest) = Talls(pair.Value);
                HeldIn(SlotOf(pair.Key), block).Add(new Held { smallest = smallest, tallest = tallest, square = square, places = pair.Value, leafed = patch.leafed.TryGetValue(pair.Key, out var fewer) ? fewer : pair.Value });
            }
        }
    }

    static (float smallest, float tallest) Talls(List<Matrix4x4> places)
    {
        float least = float.MaxValue, most = 0f;
        foreach (var m in places)
        {
            float tall = m.GetColumn(1).magnitude;
            least = Mathf.Min(least, tall);
            most = Mathf.Max(most, tall);
        }
        return (least, most);
    }

    static List<Held> HeldIn(SlotDrawn slot, Block block)
    {
        for (int k = slot.stands.Count - 1; k >= 0; k--)
            if (slot.stands[k].block == block) return slot.stands[k].held;
        var held = new List<Held>();
        slot.stands.Add((block, held));
        return held;
    }

    public void Take(Laid laid)
    {
        blocks.RemoveAll(b => b.of == laid);
        foreach (int k in laid.slots)
        {
            var slot = SlotOf(k);
            foreach (var (block, held) in slot.stands)
                if (block.of == laid) Count -= held.ConvertAll(h => h.places.Count).Sum();
            if (slot.stands.RemoveAll(b => b.block.of == laid) > 0) slot.stale = true;
        }
    }

    void Look(Block block, Vector3 eye)
    {
        block.wasNear = block.near;
        block.near = forced != Forced.No || Vector3.Distance(eye, block.bounds.ClosestPoint(eye)) <= ShadowReach || GeometryUtility.TestPlanesAABB(planes, block.bounds);
        if (!block.near && !block.wasNear) return;
        if (block.lo == null)
        {
            block.lo = block.squares.ConvertAll(s => s.bounds.min).ToArray();
            block.hi = block.squares.ConvertAll(s => s.bounds.max).ToArray();
        }
        looked.Look(eye, block.lo, block.hi, block.lo.Length);
        for (int k = 0; k < block.lo.Length; k++)
        {
            var s = block.squares[k];
            s.away = looked.Away[k];
            s.wasSeen = s.seen;
            s.seen = block.near && (s.away <= ShadowReach || looked.InPicture[k] && !Hidden(s));
        }
    }

    bool Hidden(Square32 s)
    {
        if (hills == null) return false;
        if (s.hidesAt != hills.Version) (s.hidesAt, s.hides) = (hills.Version, hills.Hides(s.bounds.min, s.bounds.max));
        return s.hides;
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null || blocks.Count == 0) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        for (int k = 0; k < planes.Length; k++) looked.Plane(k, planes[k].normal, planes[k].distance);
        var eye = cam.transform.position;
        foreach (var block in blocks) Look(block, eye);
        if (sheet is { } wanted)
        {
            var got = IslandLeavesDrawn.For(wanted, Vector3.Distance(eye, extent.ClosestPoint(eye)));
            if (got != leaves)
                foreach (var slot in slots) slot.stale |= slot.leafed != null;
            leaves = got;
        }
        float step = GameClock.Step;
        bool low = Settings.LowDetail;
        float zoom = Mathf.Tan(30f * Mathf.Deg2Rad) / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        foreach (var slot in slots)
        {
            bool cut = leaves != null && slot.leafed != null, sheeted = cut || ShapesOf(slot.slot)[1].Cut;
            float far = cut ? IslandPlantShapes.LeafedTo(slot.to) : slot.to.far;
            float to = StandIns.To(far, low && !slot.to.shadow);
            var picture = sheeted && !low ? Pictured(slot) : null;
            float line = StandIns.To(picture != null ? TreeLevels.OwnFar(meshes[slot.slot][1].bounds.max.y) : slot.to.low, low) * zoom;
            if (to != slot.wasFar || low != slot.wasLow || picture != slot.picture || line != slot.line)
                foreach (var (_, held) in slot.stands)
                    foreach (var h in held) h.calm = default;
            if (picture != slot.picture || line != slot.line) slot.stale = true;
            (slot.picture, slot.line) = (picture, line);
            (slot.wasFar, slot.wasLow) = (to, low);
            foreach (var (block, held) in slot.stands)
                if (block.near || block.wasNear) Level(slot, held, to, step, low, forced == Forced.No && HeldNear && slot.to.shadow ? Forced.Low : forced);
            slot.uploads = slot.stale;
            if (!slot.stale) continue;
            slot.nears = Shades(slot);
            Gather(slot, cut);
        }
        for (int which = 0; which < Lists; which++)
            foreach (var slot in slots) Drawn(slot, which, (leaves != null && slot.leafed != null ? slot.leafed : meshes[slot.slot])[LevelOf[which]], which == Whole ? slot.nears : which == LowShading, slot.uploads);
    }

    TreePictures.One Pictured(SlotDrawn slot)
    {
        if (!slot.to.shadow || slot.to.far < PicturedFrom) return null;
        bool own = leaves != null && slot.leafed != null;
        return TreePictures.Of((own ? slot.leafed : meshes[slot.slot])[1], own ? leaves : CutLeavesDrawn.Stood(ShapesOf(slot.slot)[1].cutSheet));
    }

    public const float PicturedFrom = 900f;

    static readonly System.Comparison<Held> NearestFirst = (a, b) => a.square.away.CompareTo(b.square.away);
    static readonly List<Held> before = new();

    static bool Shades(SlotDrawn slot)
    {
        foreach (var (block, held) in slot.stands)
            if (block.near && held.Exists(h => h.shades && h.square.seen)) return true;
        return false;
    }

    static void Level(SlotDrawn slot, List<Held> held, float far, float step, bool low, Forced forced)
    {
        float wholeTo = StandIns.To(slot.to.whole, low), lowTo = StandIns.To(slot.to.low, low), shadeTo = StandIns.To(ShadowReach, low);
        foreach (var h in held)
        {
            var s = h.square;
            if (!s.seen && !s.wasSeen) continue;
            bool stays = s.seen && s.wasSeen;
            if (stays && forced == Forced.No && h.calm.Holds(s.away)) continue;
            float at = stays ? step : -1f;
            float shown = TreeLevels.Within(h.shown, s.away, far, at), whole = TreeLevels.Within(h.whole, s.away, wholeTo, at), distant = TreeLevels.Beyond(h.distant, s.away, lowTo, at);
            if (forced != Forced.No) (shown, whole, distant) = (1f, forced == Forced.Whole ? 1f : 0f, forced >= Forced.OldFar ? 1f : 0f);
            bool owns = slot.picture != null && forced == Forced.No;
            float least = owns ? TreeLevels.OwnLeast(slot.line, h.smallest) - s.bounds.size.magnitude : 0f, most = owns ? TreeLevels.OwnMost(slot.line, h.tallest) : 0f;
            bool nears = owns && s.away < most, fars = owns && s.away > least;
            bool shades = forced != Forced.Unshaded && slot.to.shadow && s.away < shadeTo;
            h.calm = forced == Forced.No ? CalmBand.Of(s.away, (shown, far), (whole, wholeTo), (distant, lowTo), shadeTo, least, most) : default;
            if (s.seen != s.wasSeen || shown != h.shown || whole != h.whole || distant != h.distant || shades != h.shades || nears != h.nears || fars != h.fars) slot.stale = true;
            h.shown = shown;
            h.whole = whole;
            h.distant = distant;
            h.shades = shades;
            h.nears = nears;
            h.fars = fars;
        }
    }

    static void Gather(SlotDrawn slot, bool cut)
    {
        slot.stale = false;
        foreach (var list in slot.drawn) list.Clear();
        before.Clear();
        foreach (var (block, held) in slot.stands)
            if (block.near) before.AddRange(held);
        before.Sort(NearestFirst);
        foreach (var h in before)
        {
            if (!h.square.seen || h.shown <= 0f) continue;
            var places = cut ? h.leafed : h.places;
            TreeLevels.Add(slot.drawn[Whole], places, TreeLevels.Form.Whole, h.shown, h.whole);
            if (h.nears || h.fars)
            {
                if (h.nears) TreeLevels.Add(slot.drawn[h.shades ? LowShading : LowQuiet], places, TreeLevels.Form.Plain, h.shown, h.whole);
                if (h.fars) TreeLevels.Add(slot.drawn[Far], places, TreeLevels.Form.Plain, h.shown, h.whole);
                continue;
            }
            TreeLevels.Add(slot.drawn[h.shades ? LowShading : LowQuiet], places, TreeLevels.Form.Plain, h.shown, h.whole, h.distant);
            TreeLevels.Add(slot.drawn[Far], places, TreeLevels.Form.Distant, h.shown, h.whole, h.distant);
        }
    }

    void Drawn(SlotDrawn slot, int which, Mesh mesh, bool shades, bool upload)
    {
        var list = slot.drawn[which];
        if (list.Count == 0 || HeldOut && slot.to.shadow && slot.to.far >= PicturedFrom) return;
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
            if (which is Whole or LowShading) slot.boxes[which] = CutLeavesStood.Box(list, mesh);
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = slot.blocks[which] ??= new MaterialPropertyBlock();
        if (upload) Dressed(slot, which, block, buffer);
        bool pictured = which == Far && slot.picture != null && forced != Forced.OldFar;
        block.SetVector(LineId, slot.picture == null || which == Whole || forced != Forced.No || HeldNear ? Vector4.zero : TreeLevels.OwnLine(slot.line, which != Far, spread));
        var shadows = shades ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        bool own = leaves != null && slot.leafed != null;
        var wears = pictured ? TreePictures.Drawn : own ? leaves : StandInFades.Of(material, slot.fades[which] || slot.picture != null && which != Whole);
        var rp = new RenderParams(wears) { shadowCastingMode = shadows, receiveShadows = forced != Forced.Unshaded, worldBounds = shades ? slot.boxes[which] : extent, matProps = block };
        if (pictured)
        {
            TreePictures.Dress(block, slot.picture);
            CutLeavesStood.Part("far trees", rp, TreePictures.Card, 0, list.Count);
            return;
        }
        if (own)
        {
            CutLeavesStood.Part("island plants", rp, mesh, 1, list.Count);
            return;
        }
        CutLeavesStood.Draw("island plants", rp, mesh, ShapesOf(slot.slot)[LevelOf[which]], list.Count);
    }

    static void Dressed(SlotDrawn slot, int which, MaterialPropertyBlock block, GraphicsBuffer buffer)
    {
        block.SetBuffer(TreesId, buffer);
        block.SetVector(TintId, Tint);
        block.SetFloat(UndersidesId, 0f);
        block.SetFloat(LitAlikeId, 1f);
        block.SetFloat(BarkedId, which != Far && IslandPlantShapes.Barked(KindOf(slot.slot)) ? 1f : 0f);
        block.SetFloat(FootLightId, FootLight);
        block.SetVector(LeafFlashId, PlantStand.Flash);
        LeafGrowthShown.Put(block, ShapesOf(slot.slot)[0], LeafGrowth.Of(KindOf(slot.slot)));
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
