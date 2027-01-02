using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class IslandPlantStand
{
    static readonly int TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash");
    static readonly int BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight"), LineId = Shader.PropertyToID("_StandInLine");

    static readonly int[] LevelOf = { 0, 1, 1, 2 };

    sealed class SlotDrawn : SlotLevels
    {
        public Mesh[] leafed;
        public TreePictures.One picture;
        public readonly StoodPlaces[] stood;
        public readonly PlantsTogether.Row[] rows = new PlantsTogether.Row[Lists];
        public ForestShapes.Shape[] shapes;
        public Mesh[] meshes;
        public PlantsTogether.Numbers numbers;
        public bool barked;

        public SlotDrawn() => stood = StoodPlaces.Of(drawn);
    }

    sealed partial class Square32
    {
        public Bounds bounds;
    }

    sealed partial class Block
    {
        public Bounds bounds;
    }

    public const float BlockWide = 256f;

    static readonly Dictionary<int, Mesh[]> meshes = new();
    static readonly Dictionary<(int, LeafSheet), Mesh[]> leafedMeshes = new();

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
    const int Sides = 4;
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new(), beside = new();
    readonly SquaresTaken taken = new();
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    readonly PlantsTogetherShown together = new();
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
        Alike(together.block);
        extent = new Bounds(new Vector3(plan.centre.x, 0f, plan.centre.y), Vector3.one);
        Put(laid);
    }

    SlotDrawn SlotOf(int k)
    {
        if (bySlot.TryGetValue(k, out var slot)) return slot;
        slot = new SlotDrawn { slot = k, to = IslandPlantShapes.LevelsOf(KindOf(k)), leafed = sheet is { } on && leafedMeshes.TryGetValue((k, on), out var cut) ? cut : null, shapes = ShapesOf(k), meshes = meshes[k], barked = IslandPlantShapes.Barked(KindOf(k)) };
        (slot.numbers.crown, slot.numbers.lets) = LeafGrowthShown.Of(slot.shapes[0], LeafGrowth.Of(KindOf(k))) ?? PlantsTogether.Numbers.NoLeaves;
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
            var square = new Square32 { bounds = bounds, across = bounds.size.magnitude };
            block.squares.Add(square);
            foreach (var pair in patch.kinds)
            {
                Count += pair.Value.Count;
                var (smallest, tallest) = Talls(pair.Value);
                HeldIn(SlotOf(pair.Key), block).Add(new Held { smallest = smallest, tallest = tallest, square = square, places = pair.Value, leafed = patch.leafed.TryGetValue(pair.Key, out var fewer) ? fewer : pair.Value });
            }
        }
    }

    static List<Held> HeldIn(SlotDrawn slot, Block block)
    {
        for (int k = slot.stands.Count - 1; k >= 0; k--)
            if (slot.stands[k].block == block) return slot.stands[k].held;
        var stand = new Stand(block);
        slot.stands.Add(stand);
        return stand.held;
    }

    void LetGo(Block block)
    {
        foreach (var s in block.squares)
            if (s.box >= 0) hidden.LetGo(s.box);
    }

    public void Take(Laid laid)
    {
        foreach (var block in blocks)
            if (block.of == laid) LetGo(block);
        blocks.RemoveAll(b => b.of == laid);
        foreach (int k in laid.slots)
        {
            var slot = SlotOf(k);
            foreach (var stand in slot.stands)
                if (stand.block.of == laid) Count -= stand.held.ConvertAll(h => h.places.Count).Sum();
            if (slot.stands.RemoveAll(b => b.block.of == laid) > 0) slot.stale = true;
        }
    }

    void See(Block block, Vector3 eye)
    {
        block.comes = forced != Forced.No || Vector3.Distance(eye, block.bounds.ClosestPoint(eye)) <= ShadowReach || GeometryUtility.TestPlanesAABB(planes, block.bounds);
        if (!block.comes && !block.near) return;
        if (block.lo == null)
        {
            block.lo = block.squares.ConvertAll(s => s.bounds.min).ToArray();
            block.hi = block.squares.ConvertAll(s => s.bounds.max).ToArray();
        }
        looked.Look(eye, block.lo, block.hi, block.lo.Length);
        beside.Look(eye, block.lo, block.hi, block.lo.Length);
        for (int k = 0; k < block.lo.Length; k++)
        {
            var s = block.squares[k];
            s.away = looked.Away[k];
            bool close = s.away <= ShadowReach;
            s.comes = block.comes && (close || beside.InPicture[k] && !Hidden(s));
            taken.Look(s.seen, s.comes && (close || looked.InPicture[k]), s.comes);
        }
    }

    static void Take(Block block, bool anew)
    {
        block.wasNear = block.near;
        if (anew) block.near = block.comes;
        block.turned = false;
        if (!block.near && !block.wasNear) return;
        foreach (var s in block.squares)
        {
            s.wasSeen = s.seen;
            if (anew) s.seen = block.near && s.comes;
            block.turned |= s.seen != s.wasSeen;
        }
    }

    void Look(Camera cam, Vector3 eye)
    {
        using var cost = Cost.Of("IslandPlantStand.Look");
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var ahead = cam.transform.forward;
        for (int k = 0; k < planes.Length; k++)
        {
            looked.Plane(k, planes[k].normal, planes[k].distance);
            if (k < Sides) planes[k] = new Plane(SquaresTaken.Wider(planes[k].normal, ahead), eye);
            beside.Plane(k, planes[k].normal, planes[k].distance);
        }
        AskTheHills();
        taken.Begin();
        foreach (var block in blocks) See(block, eye);
        bool anew = taken.Anew(GameClock.Step) || forced != Forced.No;
        foreach (var block in blocks) Take(block, anew);
    }

    bool Hidden(Square32 s)
    {
        if (s.box < 0) s.box = hidden.Add(s.bounds.min, s.bounds.max);
        return hidden[s.box];
    }

    void AskTheHills()
    {
        if (hidden.Known(hills, HiddenBoxes.AsMany) > 0) return;
        foreach (var block in blocks)
            foreach (var s in block.squares) s.box = -1;
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null || blocks.Count == 0) return;
        var eye = cam.transform.position;
        Look(cam, eye);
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
            bool cut = leaves != null && slot.leafed != null, sheeted = cut || slot.shapes[1].Cut;
            float far = cut ? IslandPlantShapes.LeafedTo(slot.to) : slot.to.far;
            float to = StandIns.To(far, low && !slot.to.shadow);
            var picture = sheeted && !low ? Pictured(slot) : null;
            float line = StandIns.To(picture != null ? TreeLevels.OwnFar(slot.meshes[1].bounds.max.y) : slot.to.low, low) * zoom;
            if (!TreeLevels.LineMoved(slot.line, line)) line = slot.line;
            bool drawnOtherwise = picture != slot.picture || TreeLevels.LineMoved(slot.line, line);
            if (drawnOtherwise || low != slot.wasLow || TreeLevels.LineMoved(slot.wasFar, to))
                foreach (var stand in slot.stands) stand.Unsettle();
            slot.stale |= drawnOtherwise;
            (slot.picture, slot.pictured, slot.line) = (picture, picture != null, line);
            (slot.wasFar, slot.wasLow) = (to, low);
            Level(slot, eye, new Lines(slot, to, step, low, forced == Forced.No && HeldNear && slot.to.shadow ? Forced.Low : forced));
            slot.uploads = slot.stale;
            if (!slot.stale) continue;
            using var gathers = Cost.Of("IslandPlantStand.Gather");
            slot.nears = Shades(slot);
            Gather(slot, cut);
        }
        using (Cost.Of("IslandPlantStand.Together")) Together();
        using var sends = Cost.Of("IslandPlantStand.Send");
        for (int which = 0; which < Lists; which++)
            foreach (var slot in slots) Drawn(slot, which, (leaves != null && slot.leafed != null ? slot.leafed : slot.meshes)[LevelOf[which]], which == Whole ? slot.nears : which == LowShading, slot.uploads);
    }

    static void Level(SlotDrawn slot, Vector3 eye, in Lines lines)
    {
        using var cost = Cost.Of("IslandPlantStand.Level");
        foreach (var stand in slot.stands)
            if (stand.block.near || stand.block.wasNear) Level(slot, stand, eye, lines);
    }

    bool Out(SlotDrawn slot, int which) => slot.stood[which].places.Count == 0 || HeldOut && slot.to.shadow && slot.to.far >= PicturedFrom;

    bool Pictures(SlotDrawn slot, int which) => which == Far && slot.picture != null && forced != Forced.OldFar;

    bool Fades(SlotDrawn slot, int which) => slot.stood[which].Fades || slot.picture != null && which != Whole;

    Vector4 Line(SlotDrawn slot, int which) => slot.picture == null || which == Whole || forced != Forced.No || HeldNear ? Vector4.zero : TreeLevels.OwnLine(slot.line, which != Far, spread);

    PlantsShapes.Lies[] GoesTogether(SlotDrawn slot, int which)
    {
        if (!PlantsTogetherShown.On || forced != Forced.No || which == LowShading || which == Whole && slot.nears || Out(slot, which) || Pictures(slot, which)) return null;
        return PlantsShapes.Of((leaves != null && slot.leafed != null ? slot.leafed : slot.meshes)[LevelOf[which]]);
    }

    void Together()
    {
        together.Begin();
        foreach (var slot in slots)
            for (int which = 0; which < Lists; which++)
                if (GoesTogether(slot, which) != null) together.rule.Ask(slot.rows[which] ??= together.rule.NewRow(), slot.stood[which].places.Count);
        together.Lay();
        foreach (var slot in slots)
            for (int which = 0; which < Lists; which++)
            {
                if (slot.rows[which] is not { asked: true } row || GoesTogether(slot, which) is not { } lies) continue;
                var stood = slot.stood[which];
                bool sent = slot.uploads || row.moved;
                if (sent) together.Upload(row, stood.places);
                stood.SentTogether(sent, slot.fades[which]);
                var numbers = slot.numbers;
                numbers.far = Line(slot, which);
                numbers.barked = which != Far && slot.barked ? 1f : 0f;
                if (leaves != null && slot.leafed != null)
                {
                    together.Add(leaves, false, lies[1], row, numbers);
                    continue;
                }
                var shape = slot.shapes[LevelOf[which]];
                if (shape.CutFrom > 0) together.Add(material, Fades(slot, which), lies[0], row, numbers);
                if (shape.Cut && CutLeavesDrawn.Stood(shape.cutSheet) is { } worn && worn != null) together.Add(worn, false, lies[1], row, numbers);
            }
        together.Draw("island plants", extent);
    }

    TreePictures.One Pictured(SlotDrawn slot)
    {
        if (!slot.to.shadow || slot.to.far < PicturedFrom) return null;
        bool own = leaves != null && slot.leafed != null;
        return TreePictures.Of((own ? slot.leafed : slot.meshes)[1], own ? leaves : CutLeavesDrawn.Stood(slot.shapes[1].cutSheet));
    }

    public const float PicturedFrom = 900f;

    void Drawn(SlotDrawn slot, int which, Mesh mesh, bool shades, bool upload)
    {
        var stood = slot.stood[which];
        if (Out(slot, which) || slot.rows[which] is { asked: true }) return;
        upload = stood.Sent(upload, which is Whole or LowShading ? mesh : null, slot.fades[which]);
        var block = stood.Block;
        if (upload) Dressed(slot, which, block);
        bool pictured = Pictures(slot, which);
        block.SetVector(LineId, Line(slot, which));
        var shadows = shades ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        bool own = leaves != null && slot.leafed != null;
        var wears = pictured ? TreePictures.Drawn : own ? leaves : StandInFades.Of(material, Fades(slot, which));
        var rp = new RenderParams(wears) { shadowCastingMode = shadows, receiveShadows = forced != Forced.Unshaded, worldBounds = shades ? stood.Box : extent, matProps = block };
        if (pictured)
        {
            TreePictures.Dress(block, slot.picture);
            CutLeavesStood.Part("far trees", rp, TreePictures.Card, 0, stood.places.Count);
            return;
        }
        if (own)
        {
            CutLeavesStood.Part("island plants", rp, mesh, 1, stood.places.Count);
            return;
        }
        CutLeavesStood.Draw("island plants", rp, mesh, slot.shapes[LevelOf[which]], stood.places.Count);
    }

    static void Dressed(SlotDrawn slot, int which, MaterialPropertyBlock block)
    {
        Alike(block);
        block.SetFloat(BarkedId, which != Far && slot.barked ? 1f : 0f);
        LeafGrowthShown.Put(block, slot.shapes[0], LeafGrowth.Of(KindOf(slot.slot)));
    }

    static void Alike(MaterialPropertyBlock block)
    {
        block.SetVector(TintId, Tint);
        block.SetFloat(UndersidesId, 0f);
        block.SetFloat(LitAlikeId, 1f);
        block.SetFloat(FootLightId, FootLight);
        block.SetVector(LeafFlashId, PlantStand.Flash);
    }

    public void Release()
    {
        together.Release();
        foreach (var slot in slots)
            foreach (var stood in slot.stood) stood.Release();
    }
}
