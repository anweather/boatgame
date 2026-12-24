using System.Collections.Generic;
using UnityEngine;

public sealed partial class IslandPlantStand
{
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash");
    static readonly int LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");

    public const float ShadowReach = PalmStand.ShadowReach;
    const int Whole = 0, LowShading = 1, LowQuiet = 2, Far = 3, Lists = 4;

    sealed class SlotDrawn
    {
        public int slot;
        public readonly List<Matrix4x4>[] drawn = new List<Matrix4x4>[Lists];
        public readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Lists];
        public readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Lists];
        public readonly bool[] fades = new bool[Lists];
        public readonly List<Held> held = new();
        public bool near;
    }

    sealed class Held
    {
        public PlantSquares.Held at;
        public List<Matrix4x4> places;
    }

    static readonly Dictionary<int, Mesh[]> meshes = new();

    readonly List<SlotDrawn> slots = new();
    readonly List<Bounds> squares = new();
    readonly PlantSquares shown;
    readonly Material material;
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    Bounds extent;

    public int Count { get; }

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
    }

    public IslandPlantStand(IslandPlan plan, Laid laid, Material material)
    {
        this.material = material;
        foreach (var _ in MeshesInParts(laid, double.MaxValue)) { }
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        extent = new Bounds(c, Vector3.one);
        var bySlot = new Dictionary<int, int>();
        var levels = new List<IslandPlantShapes.Levels>();
        foreach (int k in laid.slots)
        {
            var slot = new SlotDrawn { slot = k };
            levels.Add(IslandPlantShapes.LevelsOf(KindOf(k)));
            for (int l = 0; l < Lists; l++) slot.drawn[l] = new List<Matrix4x4>();
            bySlot[k] = slots.Count;
            slots.Add(slot);
        }
        shown = new PlantSquares(levels.ToArray(), laid.patches.Count, ShadowReach);
        foreach (var patch in laid.patches)
        {
            var bounds = new Bounds();
            bounds.SetMinMax(patch.low + c, patch.high + c);
            squares.Add(bounds);
            extent.Encapsulate(bounds);
            foreach (var pair in patch.kinds)
            {
                var places = new List<Matrix4x4>(pair.Value.Count);
                foreach (var m in pair.Value)
                {
                    var place = m;
                    place.m03 += c.x;
                    place.m23 += c.z;
                    places.Add(place);
                }
                Count += places.Count;
                int slot = bySlot[pair.Key];
                slots[slot].held.Add(new Held { at = shown.Add(squares.Count - 1, slot), places = places });
            }
        }
    }

    public void Draw(Camera cam)
    {
        if (material == null || cam == null || squares.Count == 0) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        var eye = cam.transform.position;
        for (int i = hidden.Known(hills, squares.Count); i < squares.Count; i++) hidden.Add(squares[i].min, squares[i].max);
        ForestStand.Look(looked, planes, hidden, eye);
        float step = GameClock.Step;
        bool low = Settings.LowDetail;
        for (int i = 0; i < squares.Count; i++)
        {
            float away = looked.Away[i];
            shown.Look(i, away <= StandIns.To(ShadowReach, low) || !hidden[i] && looked.InPicture[i], away, step, low);
        }
        for (int k = 0; k < slots.Count; k++)
        {
            var slot = slots[k];
            bool upload = shown.stale[k];
            if (upload)
            {
                shown.stale[k] = false;
                Gather(slot);
            }
            var shapes = meshes[slot.slot];
            Drawn(slot, Whole, shapes[0], slot.near, upload);
            Drawn(slot, LowShading, shapes[1], true, upload);
            Drawn(slot, LowQuiet, shapes[1], false, upload);
            Drawn(slot, Far, shapes[2], false, upload);
        }
    }

    void Gather(SlotDrawn slot)
    {
        slot.near = false;
        for (int l = 0; l < Lists; l++)
        {
            slot.drawn[l].Clear();
            slot.fades[l] = false;
        }
        foreach (var h in slot.held)
        {
            var at = h.at;
            if (!shown.Seen(at.square)) continue;
            slot.near |= at.shades;
            if (at.shown <= 0f) continue;
            Add(slot, Whole, h.places, TreeLevels.Whole(at.shown, at.whole));
            Add(slot, at.shades ? LowShading : LowQuiet, h.places, TreeLevels.Plain(at.shown, at.whole, at.distant));
            Add(slot, Far, h.places, TreeLevels.Distant(at.shown, at.whole, at.distant));
        }
    }

    static void Add(SlotDrawn slot, int which, List<Matrix4x4> places, Vector2 band)
    {
        ForestStand.Add(slot.drawn[which], places, band);
        slot.fades[which] |= TreeLevels.Drawn(band) && !TreeLevels.Full(band);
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
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = slot.blocks[which] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        block.SetVector(TintId, Tint);
        block.SetFloat(UndersidesId, 0f);
        block.SetFloat(LitAlikeId, 1f);
        block.SetFloat(FootLightId, FootLight);
        block.SetVector(LeafFlashId, PlantStand.Flash);
        LeafGrowthShown.Put(block, ShapesOf(slot.slot)[0], LeafGrowth.Of(KindOf(slot.slot)));
        var shadows = shades ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        var rp = new RenderParams(StandInFades.Of(material, slot.fades[which])) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
        DrawsTold.Tell("island plants", rp, mesh, 0, list.Count);
        Graphics.RenderMeshPrimitives(rp, mesh, 0, list.Count);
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
