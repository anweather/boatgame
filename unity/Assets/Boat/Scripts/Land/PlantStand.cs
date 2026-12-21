using System.Collections.Generic;
using UnityEngine;

// The home island's plants in the scene (B212): BeachPlants', InlandPlants' and FallenPalms' pieces in squares of the island, each square's places worked out once, drawn many at a time with Boat/Forest Tree from a buffer of their places as the forest's trees are (ForestStand): the low ones only within Low of the eye, the bushes, screwpines and fallen palms within High, none in a square out of the view; a square crossing Low or High thins its plants away (or in) over TreeLevels.FadeSeconds (F49) rather than stopping, each place carrying its dither band (TreeLevels.Banded), and one out of the view takes its levels at once. Each kind of plant takes its own range of hue and brightness and its leaves' undersides from the flora palette (F60), and shrubs cast no shadow; the morning glory's trumpets open from 5:30 and close at 13:00 (ShoreShapes.GloryOpen). Islands makes it with the island and draws it while the island itself is shown.
public sealed class PlantStand
{
    public enum Kind { Vine, SeaGrass, Driftwood, Weed, Shells, Bush, FloweringBush, Screwpine, Fern, Thicket, FallenPalm, RottenPalm }

    public const float Square = 48f, Low = TreeLevels.PlantsLowTo, High = TreeLevels.PlantsHighTo;
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash"), FootLightId = Shader.PropertyToID("_FootLight");
    public const float OpenSkyFoot = 1f;
    public const float FlashCalm = 0.055f, FlashGale = 0.095f, Glossiest = 0f;

    public static Vector4 Flash;

    static float Hour => SkyInScene.Handed != null && SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : 12f;

    public static Vector4 FlashOf(SwayPlan.Now wind) => new Vector4(Mathf.Clamp01((wind.flapSlow + wind.flapFast - FlashCalm) / (FlashGale - FlashCalm)), wind.slowPhase, 0f, 0f);
    static readonly int Kinds = System.Enum.GetValues(typeof(Kind)).Length;

    sealed class Patch
    {
        public Bounds bounds;
        public readonly List<Matrix4x4>[] kinds = new List<Matrix4x4>[Kinds];
    }

    static Mesh[] meshes;
    static Mesh gloryClosed;
    static ForestShapes.Shape gloryClosedShape;
    readonly List<Patch> patches = new();
    readonly Material material;
    readonly List<Matrix4x4>[] near = new List<Matrix4x4>[Kinds];
    readonly Plane[] planes = new Plane[6];
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[Kinds];
    readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Kinds];
    Bounds extent;

    public int[] Counts { get; } = new int[Kinds];

    public static bool Small(Kind k) => k == Kind.Vine || k == Kind.SeaGrass || k == Kind.Weed || k == Kind.Shells || k == Kind.Fern;

    public static bool UnderOpenSky(Kind k) => k <= Kind.Shells;

    public static bool Shadowless(Kind k) => Small(k) || k == Kind.Bush || k == Kind.FloweringBush || k == Kind.Thicket;

    public static FloraKind? Flora(Kind k) => k switch
    {
        Kind.Vine => FloraKind.MorningGlory,
        Kind.SeaGrass => FloraKind.SeaGrassTuft,
        Kind.Bush => FloraKind.Bush,
        Kind.FloweringBush => FloraKind.FloweringBush,
        Kind.Screwpine => FloraKind.Screwpine,
        Kind.Fern => FloraKind.Fern,
        Kind.Thicket => FloraKind.Thicket,
        _ => null,
    };

    public static Kind Of(BeachPlants.Kind k) => (Kind)(int)k;

    public static Kind Of(InlandPlants.Kind k) => k switch
    {
        InlandPlants.Kind.Bush => Kind.Bush,
        InlandPlants.Kind.FloweringBush => Kind.FloweringBush,
        InlandPlants.Kind.Screwpine => Kind.Screwpine,
        InlandPlants.Kind.Fern => Kind.Fern,
        _ => Kind.Thicket,
    };

    public PlantStand(IslandPlan plan, List<BeachPlants.Piece> beach, List<InlandPlants.Piece> inland, List<FallenPalms.Log> fallen, Material material)
    {
        this.material = material;
        for (int k = 0; k < Kinds; k++) near[k] = new List<Matrix4x4>();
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

    static ForestShapes.Shape[] shapes;
    static readonly object shaping = new();
    static readonly string[] Names = { "Vine", "Sea grass", "Driftwood", "Weed", "Shells", "Bush", "Flowering bush", "Screwpine", "Fern", "Thicket", "Fallen palm", "Rotten palm" };

    public static void Prepare()
    {
        lock (shaping)
        {
            shapes ??= new[]
            {
                ShoreShapes.Make(FloraKind.MorningGlory, 0, true), PlantShapes.SeaGrass(), PlantShapes.Driftwood(), PlantShapes.Weed(), PlantShapes.Shells(),
                PlantShapes.Bush(false), PlantShapes.Bush(true), PlantShapes.Screwpine(), PlantShapes.Fern(), PlantShapes.Thicket(),
                PlantShapes.FallenPalm(false), PlantShapes.FallenPalm(true),
            };
            gloryClosedShape ??= ShoreShapes.GloryClosed();
        }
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
        for (int k = 0; k < shapes.Length; k++)
        {
            if (meshes[k] != null) continue;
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
        m.SetUVs(2, s.Unders().ConvertAll(c => (Vector4)c));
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
            low = new float[patches.Count];
            high = new float[patches.Count];
            stale = true;
        }
        float step = GameClock.Step;
        for (int i = 0; i < patches.Count; i++)
        {
            var p = patches[i];
            float away = Vector3.Distance(eye, p.bounds.ClosestPoint(eye));
            bool inView = GeometryUtility.TestPlanesAABB(planes, p.bounds);
            float at = inView && seen[i] ? step : -1f;
            float l = TreeLevels.Toward(low[i], away < Low, at), h = TreeLevels.Toward(high[i], away < High, at);
            if (inView != seen[i] || l != low[i] || h != high[i]) stale = true;
            seen[i] = inView;
            low[i] = l;
            high[i] = h;
        }
        bool upload = stale;
        if (stale)
        {
            stale = false;
            for (int k = 0; k < Kinds; k++) near[k].Clear();
            for (int i = 0; i < patches.Count; i++)
            {
                if (!seen[i]) continue;
                for (int k = 0; k < Kinds; k++) ForestStand.Add(near[k], patches[i].kinds[k], TreeLevels.Whole(Small((Kind)k) ? low[i] : high[i], 1f));
            }
        }
        for (int k = 0; k < Kinds; k++) Drawn(k, near[k], upload);
    }

    bool[] seen = new bool[0];
    float[] low = new float[0], high = new float[0];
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
            ForestStand.UploadedBytes += list.Count * 64L;
        }
        var block = blocks[slot] ??= new MaterialPropertyBlock();
        block.SetBuffer(TreesId, buffer);
        var flora = Flora((Kind)slot);
        block.SetVector(TintId, FloraPalette.ShaderTint(flora));
        block.SetFloat(UndersidesId, flora != null ? 1f : 0f);
        block.SetVector(LeafFlashId, Flash);
        block.SetFloat(FootLightId, UnderOpenSky((Kind)slot) ? OpenSkyFoot : material.GetFloat(FootLightId));
        var shadows = Shadowless((Kind)slot) ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
        var rp = new RenderParams(material) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = extent, matProps = block };
        var mesh = slot == (int)Kind.Vine && !ShoreShapes.GloryOpen(Hour) ? gloryClosed : meshes[slot];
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
