using System.Collections.Generic;
using UnityEngine;

// The island flora's new kinds in the scene (F60): ShoreFlora's and GardenFlora's plants in squares of the island, drawn many at a time with Boat/Forest Tree from a buffer of their places as PlantStand's are, each kind and shape in a whole level near and a plain one further, cross-fading over TreeLevels.FadeSeconds: shrubs whole within ShrubWholeTo and plain to ShrubFarTo, casting no shadow; trees whole within TreeWholeTo and plain to TreeFarTo, with shadows; the plants standing are listed for the views to find (Standing); each kind's hue range and leaf undersides from the flora palette, its leaves flicked over in a strong wind.
public sealed partial class FloraStand
{
    static readonly int TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");
    sealed class Level
    {
        public Mesh mesh;
        public readonly StoodPlaces stood = new();
    }

    sealed class Slot
    {
        public bool shades;
        public FloraKind kind;
        public int shape;
        public readonly Level whole = new(), plain = new();
    }

    sealed class Patch
    {
        public Bounds bounds;
        public List<Matrix4x4>[] slots;
        public List<byte>[] lots;
    }

    static Mesh[] meshes;

    readonly Slot[] slots;
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    Bounds extent;
    bool[] seen = new bool[0];
    float[][] shownBy = new float[0][], wholeBy = new float[0][];
    bool stale = true;

    public int[] Counts { get; }

    public static readonly List<FloraStand> Standing = new();

    readonly List<(FloraKind kind, Vector3 at, Vector3 size)> placed = new();

    public IReadOnlyList<(FloraKind kind, Vector3 at, Vector3 size)> Placed => placed;

    static void Meshes()
    {
        foreach (var _ in MeshesInParts(double.MaxValue)) { }
    }

    public static System.Collections.IEnumerable MeshesInParts(double msAFrame)
    {
        Prepare();
        if (meshes == null || meshes.Length != shapes.Length * 2) meshes = new Mesh[shapes.Length * 2];
        long from = GameClock.Ticks;
        double most = msAFrame * GameClock.TicksASecond / 1000.0;
        for (int i = 0; i < shapes.Length; i++)
        {
            if (meshes[i * 2] != null && meshes[i * 2 + 1] != null) continue;
            meshes[i * 2] = PlantStand.Make(shapes[i].whole, shapes[i].kind + " " + shapes[i].shape);
            meshes[i * 2 + 1] = PlantStand.Make(shapes[i].plain, shapes[i].kind + " " + shapes[i].shape + " plain");
            if (i + 1 < shapes.Length && GameClock.Ticks - from >= most)
            {
                yield return null;
                from = GameClock.Ticks;
            }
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
        extent = new Bounds(c, Vector3.one);
        var bySquare = new Dictionary<long, Patch>();
        foreach (var p in pieces)
        {
            int slot = SlotOf(p.kind, p.shape);
            if (slot < 0) continue;
            var at = c + p.at + Vector3.down * 0.05f;
            long key = ((long)Mathf.FloorToInt(at.x / Square) << 32) ^ (uint)Mathf.FloorToInt(at.z / Square);
            if (!bySquare.TryGetValue(key, out var patch))
            {
                patch = new Patch { bounds = new Bounds(at, Vector3.zero), slots = new List<Matrix4x4>[slots.Length], lots = new List<byte>[slots.Length] };
                for (int k = 0; k < slots.Length; k++) (patch.slots[k], patch.lots[k]) = (new List<Matrix4x4>(), new List<byte>());
                bySquare[key] = patch;
                patches.Add(patch);
            }
            float reach = Mathf.Max(p.size.x, p.size.z) * 1.5f + 1f + 2f * p.lean.magnitude * p.size.y;
            patch.bounds.Encapsulate(new Bounds(at + Vector3.up * p.size.y * 0.5f, new Vector3(reach, p.size.y + 1f, reach)));
            var stands = p.Stood(at);
            patch.slots[slot].Add(stands);
            patch.lots[slot].Add((byte)TreeLevels.LotOf(stands));
            extent.Encapsulate(patch.bounds);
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
        bool low = Settings.LowDetail;
        foreach (var s in slots) s.shades = false;
        for (int i = hidden.Known(hills, patches.Count); i < patches.Count; i++) hidden.Add(patches[i].bounds.min, patches[i].bounds.max);
        ForestStand.Look(looked, planes, hidden, eye);
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = looked.Away[i];
            bool inView = !hidden[i] && looked.InPicture[i];
            float at = inView && seen[i] ? step : -1f;
            if (away < StandIns.To(PalmStand.ShadowReach, low) && inView)
                for (int k = 0; k < slots.Length; k++) slots[k].shades |= p.slots[k].Count > 0;
            for (int t = 0; t < 2; t++)
            {
                bool tree = t == 1;
                float s = TreeLevels.Within(shownBy[i][t], away, tree ? TreeFarTo : StandIns.To(ShrubFarTo, low), at);
                float w = TreeLevels.Within(wholeBy[i][t], away, StandIns.To(tree ? TreeWholeTo : ShrubWholeTo, low), at);
                if (s != shownBy[i][t] || w != wholeBy[i][t]) stale = true;
                shownBy[i][t] = s;
                wholeBy[i][t] = w;
            }
            if (inView != seen[i]) stale = true;
            seen[i] = inView;
        }
        bool upload = stale;
        if (stale) Gather();
        Send(upload);
    }

    void Gather()
    {
        using var gathers = Cost.Of("FloraStand.Gather");
        stale = false;
        foreach (var s in slots)
        {
            s.whole.stood.places.Clear();
            s.plain.stood.places.Clear();
        }
        for (int i = 0; i < patches.Count; i++)
        {
            if (!seen[i]) continue;
            for (int k = 0; k < slots.Length; k++)
            {
                var list = patches[i].slots[k];
                if (list.Count == 0) continue;
                int t = IsTree(slots[k].kind) ? 1 : 0;
                TreeLevels.Add(slots[k].whole.stood.places, list, TreeLevels.Form.Whole, shownBy[i][t], wholeBy[i][t], 0f, patches[i].lots[k]);
                TreeLevels.Add(slots[k].plain.stood.places, list, TreeLevels.Form.Plain, shownBy[i][t], wholeBy[i][t], 0f, patches[i].lots[k]);
            }
        }
    }

    void Send(bool upload)
    {
        using var sends = Cost.Of("FloraStand.Send");
        coming.Begins(GameClock.Scripted || GameClock.FramesFixed);
        for (int k = 0; k < slots.Length; k++)
        {
            var (whole, plain) = (slots[k].whole, slots[k].plain);
            if (whole.stood.places.Count + plain.stood.places.Count == 0 || !coming.May(k, whole.stood.Known || plain.stood.Known)) continue;
            Drawn(slots[k], whole, upload);
            Drawn(slots[k], plain, upload);
        }
    }

    readonly KindsComing coming = new();

    void Drawn(Slot slot, Level level, bool upload)
    {
        var stood = level.stood;
        if (stood.places.Count == 0) return;
        stood.Sent(upload, level.mesh);
        var block = stood.Block;
        block.SetVector(TintId, FloraPalette.ShaderTint(slot.kind));
        block.SetFloat(UndersidesId, 1f);
        block.SetFloat(LitAlikeId, 1f);
        block.SetFloat(FootLightId, FootLight(slot.kind));
        block.SetVector(LeafFlashId, PlantStand.Flash);
        LeafGrowthShown.Put(block, shapes[SlotOf(slot.kind, slot.shape)].whole, LeafGrowth.Of(slot.kind));
        var shadows = slot.shades && IsTree(slot.kind) ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        var rp = new RenderParams(StandInFades.Of(material, stood.Fades)) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = shadows == UnityEngine.Rendering.ShadowCastingMode.On ? stood.Box : extent, matProps = block };
        var (_, _, whole, plain) = shapes[SlotOf(slot.kind, slot.shape)];
        CutLeavesStood.Draw("flora", rp, level.mesh, level == slot.whole ? whole : plain, stood.places.Count);
    }

    public void Release()
    {
        Standing.Remove(this);
        foreach (var s in slots)
        {
            s.whole.stood.Release();
            s.plain.stood.Release();
        }
    }
}
