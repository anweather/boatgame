using System.Collections.Generic;
using UnityEngine;

// The home island's plants in the scene (B212): BeachPlants', InlandPlants' and FallenPalms' pieces in squares of the island, each square's places worked out once, drawn many at a time with Boat/Forest Tree from a buffer of their places as the forest's trees are (ForestStand): the low ones only within Low of the eye, the bushes, screwpines and fallen palms within High, none in a square out of the view; a square crossing Low or High thins its plants away (or in) over TreeLevels.FadeSeconds (F49) rather than stopping, a bush, a thicket or a screwpine is whole within WholeTo and its plain form (PlantAfar) from there to AfarTo (450), a thicket with one more between them to MiddleTo, each place carrying its dither band (TreeLevels.Banded), and one out of the view takes its levels at once. Each kind of plant takes its own range of hue and brightness and its leaves' undersides from the flora palette (F60), and shrubs cast no shadow; the morning glory's trumpets open from 5:30 and close at 13:00 (ShoreShapes.GloryOpen). Islands makes it with the island and draws it while the island itself is shown.
public sealed partial class PlantStand
{
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash"), FootLightId = Shader.PropertyToID("_FootLight"), LitAlikeId = Shader.PropertyToID("_LitAlike");
    static float Hour => SkyInScene.Handed != null && SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : 12f;

    sealed class Patch
    {
        public Bounds bounds;
        public readonly List<Matrix4x4>[] kinds = new List<Matrix4x4>[Kinds];
    }

    static Mesh[] meshes;
    static Mesh gloryClosed;
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly List<Matrix4x4>[] near = new List<Matrix4x4>[Kinds * Forms];
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Kinds * Forms];
    readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Kinds * Forms];
    readonly bool[] fades = new bool[Kinds * Forms];
    readonly Bounds[] boxes = new Bounds[Kinds * Forms];
    readonly HiddenBoxes hidden = new();
    public HillsSeen hills;
    Bounds extent;

    public int[] Counts { get; } = new int[Kinds];

    public PlantStand(IslandPlan plan, List<BeachPlants.Piece> beach, List<InlandPlants.Piece> inland, List<FallenPalms.Log> fallen, Material material)
    {
        this.material = material;
        for (int k = 0; k < near.Length; k++) near[k] = new List<Matrix4x4>();
        Shapes();
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        extent = new Bounds(c, Vector3.one);
        var bySquare = new Dictionary<long, Patch>();
        void Add(Kind kind, Vector3 at, Quaternion turn, Vector3 size)
        {
            long key = ((long)Mathf.FloorToInt(at.x / Square) << 32) ^ (uint)Mathf.FloorToInt(at.z / Square);
            if (!bySquare.TryGetValue(key, out var p))
            {
                p = new Patch { bounds = new Bounds(at, Vector3.zero) };
                for (int k = 0; k < Kinds; k++) p.kinds[k] = new List<Matrix4x4>();
                bySquare[key] = p;
                patches.Add(p);
            }
            p.bounds.Encapsulate(new Bounds(at + Vector3.up * size.y * 0.5f, new Vector3(Mathf.Max(size.x, size.z), size.y, Mathf.Max(size.x, size.z)) * 1.5f + Vector3.one));
            p.kinds[(int)kind].Add(Matrix4x4.TRS(at, turn, size));
            extent.Encapsulate(p.bounds);
            Counts[(int)kind]++;
        }
        foreach (var b in beach)
        {
            var turn = Quaternion.Euler(0f, b.turn, 0f);
            var at = c + b.at + (b.kind == BeachPlants.Kind.Driftwood ? Vector3.zero : Vector3.down * 0.02f);
            if (b.kind == BeachPlants.Kind.Driftwood) at += Vector3.down * b.size.y * 0.35f;
            Add(Of(b.kind), at, turn, b.size);
        }
        foreach (var p in inland) Add(Of(p.kind), c + p.at + Vector3.down * 0.05f, Quaternion.Euler(0f, p.turn, 0f), p.size);
        foreach (var f in fallen) Add(f.rotten ? Kind.RottenPalm : Kind.FallenPalm, c + f.middle + Vector3.down * f.across * 0.6f, Quaternion.LookRotation(f.way, Vector3.up), new Vector3(f.across, f.across, f.length));
    }

    static void Shapes()
    {
        foreach (var _ in ShapesInParts(double.MaxValue)) { }
    }

    public static System.Collections.IEnumerable ShapesInParts(double msAFrame)
    {
        Prepare();
        if (meshes == null || meshes.Length != shapes.Length) meshes = new Mesh[shapes.Length];
        long from = GameClock.Ticks;
        double most = msAFrame * GameClock.TicksASecond / 1000.0;
        for (int k = 0; k < Kinds; k++)
        {
            if (meshes[k] != null) continue;
            if (shapes[Kinds + k] != null) meshes[Kinds + k] = Make(shapes[Kinds + k], Names[k] + ", plain");
            if (shapes[2 * Kinds + k] != null) meshes[2 * Kinds + k] = Make(shapes[2 * Kinds + k], Names[k] + ", far");
            meshes[k] = Make(shapes[k], Names[k]);
            if (GameClock.Ticks - from >= most)
            {
                yield return null;
                from = GameClock.Ticks;
            }
        }
        if (gloryClosed == null) gloryClosed = Make(gloryClosedShape, "Vine closed");
    }

    internal static Mesh Make(ForestShapes.Shape s, string name)
    {
        var m = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        m.SetVertices(s.verts);
        m.SetNormals(s.normals);
        m.SetColors(s.colors.ConvertAll(c => new Color(c.r, c.g, c.b, Mathf.Min(c.a, Glossiest))));
        m.SetUVs(2, s.Second());
        m.SetUVs(3, s.sway);
        if (s.Cut) m.subMeshCount = 2;
        m.SetTriangles(s.tris, 0, s.CutFrom, 0);
        if (s.Cut) m.SetTriangles(s.tris, s.CutFrom, s.tris.Count - s.CutFrom, 1);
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
            low = new float[patches.Count];
            high = new float[patches.Count];
            whole = new float[patches.Count];
            beyond = new float[patches.Count];
            distant = new float[patches.Count];
            sizesCalm = new CalmBand[patches.Count];
            formsCalm = new CalmBand[patches.Count];
            stale = true;
        }
        float step = GameClock.Step;
        bool less = Settings.LowDetail;
        System.Array.Clear(shades, 0, Kinds);
        if (less != calmLess)
        {
            System.Array.Clear(sizesCalm, 0, sizesCalm.Length);
            System.Array.Clear(formsCalm, 0, formsCalm.Length);
            calmLess = less;
        }
        float lowTo = StandIns.To(Low, less), highTo = StandIns.To(High, less), wholeTo = StandIns.To(WholeTo, less), afarTo = StandIns.To(AfarTo, less), middleTo = StandIns.To(MiddleTo, less);
        for (int i = hidden.Known(hills, patches.Count); i < patches.Count; i++) hidden.Add(patches[i].bounds.min, patches[i].bounds.max);
        ForestStand.Look(looked, planes, hidden, eye);
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = looked.Away[i];
            bool inView = !hidden[i] && looked.InPicture[i];
            if (away < StandIns.To(PalmStand.ShadowReach, less) && inView)
                for (int k = 0; k < Kinds; k++) shades[k] |= p.kinds[k].Count > 0;
            if (inView == seen[i] && sizesCalm[i].Holds(away) && formsCalm[i].Holds(away)) continue;
            float at = inView && seen[i] ? step : -1f;
            float l = TreeLevels.Within(low[i], away, lowTo, at), h = TreeLevels.Within(high[i], away, highTo, at);
            float w = TreeLevels.Within(whole[i], away, wholeTo, at), b = TreeLevels.Within(beyond[i], away, afarTo, at), d = TreeLevels.Beyond(distant[i], away, middleTo, at);
            sizesCalm[i] = CalmBand.Of(away, (l, lowTo), (h, highTo), (d, middleTo), 0f);
            formsCalm[i] = CalmBand.Of(away, (b, afarTo), (w, wholeTo), (d, middleTo), 0f);
            if (inView != seen[i] || l != low[i] || h != high[i] || w != whole[i] || b != beyond[i] || d != distant[i]) stale = true;
            seen[i] = inView;
            low[i] = l;
            high[i] = h;
            whole[i] = w;
            beyond[i] = b;
            distant[i] = d;
        }
        bool upload = stale;
        if (stale) Gather();
        for (int k = 0; k < near.Length; k++) Drawn(k, near[k], upload);
    }

    void Gather()
    {
        stale = false;
        foreach (var list in near) list.Clear();
        for (int i = 0; i < patches.Count; i++)
        {
            if (!seen[i]) continue;
            for (int k = 0; k < Kinds; k++)
            {
                if (shapes[Kinds + k] == null)
                {
                    TreeLevels.Add(near[k], patches[i].kinds[k], TreeLevels.Form.Whole, Small((Kind)k) ? low[i] : high[i], 1f);
                    continue;
                }
                TreeLevels.Add(near[k], patches[i].kinds[k], TreeLevels.Form.Whole, beyond[i], whole[i]);
                float last = shapes[2 * Kinds + k] == null ? 0f : distant[i];
                TreeLevels.Add(near[Kinds + k], patches[i].kinds[k], TreeLevels.Form.Plain, beyond[i], whole[i], last);
                if (last > 0f) TreeLevels.Add(near[2 * Kinds + k], patches[i].kinds[k], TreeLevels.Form.Distant, beyond[i], whole[i], last);
            }
        }
    }

    readonly bool[] shades = new bool[Kinds];
    bool[] seen = new bool[0];
    float[] low = new float[0], high = new float[0], whole = new float[0], beyond = new float[0], distant = new float[0];
    CalmBand[] sizesCalm = new CalmBand[0], formsCalm = new CalmBand[0];
    bool calmLess;
    bool stale = true;

    void Drawn(int slot, List<Matrix4x4> list, bool upload)
    {
        if (list.Count == 0) return;
        var buffer = buffers[slot];
        if (buffer == null || buffer.count < list.Count)
        {
            buffer?.Release();
            buffer = buffers[slot] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(list.Count), 64);
            upload = true;
        }
        ForestStand.DrawnBytes += list.Count * 64L;
        if (upload)
        {
            buffer.SetData(list);
            fades[slot] = TreeLevels.AnyFades(list);
            boxes[slot] = CutLeavesStood.Box(list, meshes[slot]);
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = blocks[slot] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        int kind = slot % Kinds;
        var flora = Flora((Kind)kind);
        block.SetVector(TintId, FloraPalette.ShaderTint(flora));
        block.SetFloat(UndersidesId, flora != null ? 1f : 0f);
        block.SetVector(LeafFlashId, Flash);
        block.SetFloat(LitAlikeId, slot == kind ? 0f : 1f);
        LeafGrowthShown.Put(block, shapes[kind], flora is { } leafy ? LeafGrowth.Of(leafy) : (LeafGrowth.None, 0f, false));
        block.SetFloat(FootLightId, UnderOpenSky((Kind)kind) ? OpenSkyFoot : material.GetFloat(FootLightId));
        var shadows = slot != kind || !shades[kind] || Shadowless((Kind)kind) ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
        var rp = new RenderParams(StandInFades.Of(material, fades[slot])) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = shadows == UnityEngine.Rendering.ShadowCastingMode.On ? boxes[slot] : extent, matProps = block };
        bool closed = slot == (int)Kind.Vine && !ShoreShapes.GloryOpen(Hour);
        CutLeavesStood.Draw("plants", rp, closed ? gloryClosed : meshes[slot], closed ? gloryClosedShape : shapes[slot], list.Count);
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
