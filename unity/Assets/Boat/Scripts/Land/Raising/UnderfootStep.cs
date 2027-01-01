using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The loose things near the eye raised (#1709, -ground-underfoot): laid round the eye on a worker, again when it has moved UnderfootBits.MovedBy, as one mesh drawn once with the plants' material and once with the island's own sheet of leaves where that is held; nothing is laid or drawn at the menu's low detail. The step also says each frame whether the grass's word is compiled in (LooksCompiled), and gives the cells of the island's ground near the eye (UnderfootNear, UnderfootCells: runs of a mesh's triangles, each a part of the mesh, which needs the mesh's main-memory copy: without it Unity falls, so InRuns says so as an error and leaves the mesh as it is, #1801) the material that has the ground's own word on, the rest the one without. An island with gravel along its streams (GravelFine) hands its map to the shaders while the eye is near and no island with streams is nearer (UnderfootNear.StreamsTake: they hold one map at a time), and then the cells a stream runs through and its grass wear materials with the streams' word on. An island with mud the water left hands the shader its runnels (MudRunnels) while the eye is on it.
public sealed partial class UnderfootStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh mesh;
        public Vector2 middle;
        public Task<ShapeReady> laying;
        public Vector2 layingAt;
        public GraphicsBuffer place;
        public Texture2D dots, at, lines, turf;
        public Vector4 rect, size;
        public bool streams, streamsLooked;
        public MaterialPropertyBlock block;
        public Texture2D runs, runsAt, fine, fineAt;
        public Vector4 runsRect, runsSize, fineRect, fineSize;
        public bool cut, solid, asked, wet, turned;
        public int due, piece;
        public Vector3 looked = Vector3.one * float.MaxValue;
        public readonly List<Piece> pieces = new();
        public readonly HashSet<Renderer> known = new();
    }

    public sealed class Piece
    {
        public Renderer drawn;
        public Mesh mesh;
        public UnderfootCells cells;
        public bool near, left;

        public float Further => left ? UnderfootNear.LeftFurther : 0f;
    }

    const string Word = "LAND_UNDERFOOT", WordLeft = "LAND_LEFT";
    static readonly Dictionary<Material, Material> nears = new(), nearsLeft = new();

    public static Material Grass(RaisedIsland island, Material grass) => grass != null && island.Of<Made>().streams ? StreamsShown.On(grass) : grass;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins()
    {
        nears.Clear();
        nearsLeft.Clear();
    }

    static Material NearOf(Material land, bool left)
    {
        var nears = left ? nearsLeft : UnderfootStep.nears;
        if (nears.TryGetValue(land, out var known) && known != null) return known;
        var near = new Material(land) { name = land.name + ", near", hideFlags = HideFlags.DontSave };
        near.EnableKeyword(left ? WordLeft : Word);
        return nears[land] = near;
    }

    public static void Lie(Material copy)
    {
        bool shows = UnderfootLook.Drawn(Settings.Detail);
        if (!shows && !copy.IsKeywordEnabled(WordLeft)) StreamsShown.Off(copy);
        if (copy.IsKeywordEnabled(Word) == shows) return;
        if (shows) copy.EnableKeyword(Word);
        else copy.DisableKeyword(Word);
    }

    public static void Ground(RaisedIsland island, Renderer drawn, Mesh mesh = null, UnderfootCells cells = null)
    {
        if (!UnderfootLook.On || drawn == null) return;
        var g = island.Of<Made>();
        if (!g.known.Add(drawn)) return;
        if (cells != null) MeshCopies.Rewritten(mesh);
        g.pieces.Add(new Piece { drawn = drawn, mesh = mesh, cells = cells, left = island.plan.made is ILeftByWater { Left: true } });
        g.looked = Vector3.one * float.MaxValue;
    }

    static void Look(RaisedIsland island, Made g, Vector3 eye, bool shows)
    {
        bool wet = TroddenLook.Shown && TroddenLook.Wet.x > 0f;
        bool turned = g.streams != g.streamsLooked;
        if (turned || g.asked != shows || g.wet != wet || shows && (eye - g.looked).sqrMagnitude >= UnderfootNear.LooksPast * UnderfootNear.LooksPast)
        {
            (g.asked, g.looked, g.wet, g.streamsLooked) = (shows, eye, wet, g.streams);
            g.pieces.RemoveAll(p => p.drawn == null && g.known.Remove(p.drawn));
            g.due = g.pieces.Count;
            g.turned |= turned;
        }
        if (g.due == 0) return;
        using var cost = Cost.Of("UnderfootStep.Look");
        var land = FaceShown.Land(island);
        for (bool changed = false; g.due > 0 && (!changed || GameClock.Scripted); g.due--)
        {
            var p = g.pieces[g.piece = (g.piece + 1) % g.pieces.Count];
            if (p.drawn == null) continue;
            changed = p.cells != null ? ByCells(p, eye - island.root.transform.position, shows, wet, land, g.streams, g.turned) : Whole(p, eye, shows, land);
        }
        if (g.due == 0) g.turned = false;
    }

    static bool Whole(Piece p, Vector3 eye, bool shows, Material land)
    {
        var bounds = p.drawn.bounds;
        bool near = shows && UnderfootNear.At(UnderfootNear.Away(eye, bounds.min, bounds.max), p.near, p.Further);
        if (near == p.near) return false;
        p.near = near;
        p.drawn.sharedMaterial = near ? NearOf(land, p.left) : land;
        return true;
    }

    static readonly List<Material> looks = new();

    static readonly List<SubMeshDescriptor> cut = new();

    public const string LetGoAlready = "Error UNDERFOOT a mesh of ground whose main-memory copy was let go is not cut again:";

    public static bool InRuns(Mesh mesh, IReadOnlyList<UnderfootCells.Run> runs)
    {
        if (!mesh.isReadable)
        {
            Debug.LogError($"{LetGoAlready} {mesh.name}");
            return false;
        }
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
        var bounds = mesh.bounds;
        int corners = mesh.vertexCount;
        cut.Clear();
        foreach (var run in runs) cut.Add(new SubMeshDescriptor(run.first, run.count, MeshTopology.Triangles) { bounds = bounds, vertexCount = corners });
        mesh.SetSubMeshes(cut, quick);
        mesh.bounds = bounds;
        return true;
    }

    static bool ByCells(Piece p, Vector3 eye, bool shows, bool wet, Material land, bool streams, bool turned)
    {
        if (!p.cells.Look(eye, shows, wet, p.Further) && !turned) return false;
        looks.Clear();
        foreach (var run in p.cells.Runs) looks.Add(!run.near ? land : run.streams && streams ? StreamsShown.On(NearOf(land, p.left)) : NearOf(land, p.left));
        if (InRuns(p.mesh, p.cells.Runs)) p.drawn.SetSharedMaterials(looks);
        else p.cells = null;
        return true;
    }

    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");

    static System.Collections.IEnumerable RaiseStreams(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.gravel is not { } gravel) yield break;
        var turn = InParts.Turn();
        g.dots = RaisedIsland.Map("Gravel along the streams", GravelFine.Across * GravelFine.Side, gravel.rows * GravelFine.Side, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.dots, gravel.dots, turn)) yield return null;
        g.at = RaisedIsland.Map("Where a stream runs", gravel.wide, gravel.wide, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.at, gravel.at, turn)) yield return null;
        g.turf = RaisedIsland.Map("Turf by the streams", GravelFine.Across * GravelFine.Side, gravel.rows * GravelFine.Side, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.turf, gravel.turf, turn)) yield return null;
        g.lines = RaisedIsland.Map("How far down the streams", GravelFine.Across * GravelFine.Side, gravel.rows * GravelFine.Side, TextureFormat.RGFloat);
        foreach (var _ in InParts.Filled(g.lines, gravel.lines, turn)) yield return null;
        (g.rect, g.size) = (gravel.Rect, gravel.Size);
        g.gravel = null;
    }

    sealed class StreamsHeld
    {
        public Made of;
        public float away;
    }

    static void Streams(RaisedIsland island, Made g, Vector3 eye, bool shows)
    {
        if (g.lines == null) return;
        var shown = island.owner.Kept<StreamsHeld>();
        var off = eye - island.root.transform.position;
        float away = Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.z)) - island.plan.half;
        bool held = shown.of == g;
        g.streams = shows && UnderfootNear.StreamsTake(away, held, shown.of != null, shown.away);
        if (held && !g.streams) shown.of = null;
        if (!g.streams) return;
        shown.away = away;
        if (held) return;
        shown.of = g;
        ((IStreamBanks)island.plan.made).Looks(out var gravel, out _);
        StreamsShown.Hand(g.dots, g.turf, g.at, g.lines, g.rect, g.size, gravel);
    }

    static readonly int RunnelsId = Shader.PropertyToID("_MudRunnels"), RunnelsAtId = Shader.PropertyToID("_MudRunnelsAt"), RunnelsRectId = Shader.PropertyToID("_MudRunnelsRect"), RunnelsSizeId = Shader.PropertyToID("_MudRunnelsSize");

    sealed class RunsShown
    {
        public Made of;
    }

    public override System.Collections.IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var part in RaiseStreams(island)) yield return part;
        var turn = InParts.Turn();
        if (g.leftFine is { } fine)
        {
            g.fine = RaisedIsland.Map("What the water left, finely", LeftFine.Across * LeftFine.Side, fine.rows * LeftFine.Side, TextureFormat.RGBA32);
            foreach (var _ in InParts.Filled(g.fine, fine.dots, turn)) yield return null;
            g.fineAt = RaisedIsland.Map("Where the water left it", fine.wide, fine.wide, TextureFormat.RGBA32);
            foreach (var _ in InParts.Filled(g.fineAt, fine.at, turn)) yield return null;
            (g.fineRect, g.fineSize) = (fine.Rect, fine.Size);
            g.leftFine = null;
        }
        if (g.runnels is not { } runnels) yield break;
        g.runs = RaisedIsland.Map("Runnels in the mud", MudRunnels.Across * MudRunnels.Side, runnels.rows * MudRunnels.Side, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.runs, runnels.dots, turn)) yield return null;
        g.runsAt = RaisedIsland.Map("Where the mud has runnels", runnels.wide, runnels.deep, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.runsAt, runnels.at, turn)) yield return null;
        (g.runsRect, g.runsSize) = (runnels.Rect, runnels.Size);
        g.runnels = null;
    }

    static readonly int FineId = Shader.PropertyToID("_LeftFine"), FineAtId = Shader.PropertyToID("_LeftFineAt"), FineRectId = Shader.PropertyToID("_LeftFineRect"), FineSizeId = Shader.PropertyToID("_LeftFineSize"), GravelId = Shader.PropertyToID("_LeftGravel"), MudId = Shader.PropertyToID("_LeftMud"), WaterId = Shader.PropertyToID("_LeftWater");

    static void Runs(Islands islands, Made g, ILeftByWater left = null)
    {
        var runs = islands.Kept<RunsShown>();
        if (runs.of == g) return;
        runs.of = g;
        Shader.SetGlobalVector(RunnelsRectId, g?.runsRect ?? Vector4.zero);
        Shader.SetGlobalVector(FineRectId, g?.fineRect ?? Vector4.zero);
        if (g == null) return;
        if (g.runs != null)
        {
            Shader.SetGlobalTexture(RunnelsId, g.runs);
            Shader.SetGlobalTexture(RunnelsAtId, g.runsAt);
            Shader.SetGlobalVector(RunnelsSizeId, g.runsSize);
        }
        Shader.SetGlobalTexture(FineId, g.fine);
        Shader.SetGlobalTexture(FineAtId, g.fineAt);
        Shader.SetGlobalVector(FineSizeId, g.fineSize);
        left.OpenLooks(out var gravel, out var mud, out var water);
        Shader.SetGlobalVector(GravelId, gravel);
        Shader.SetGlobalVector(MudId, mud);
        Shader.SetGlobalVector(WaterId, water);
    }

    public override void EveryFrame(Islands islands) => LooksCompiled.Underfoot(UnderfootLook.Drawn(Settings.Detail));

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        var material = island.owner.forestTree;
        if (eye == null || !island.shown) return;
        bool shows = UnderfootLook.Drawn(Settings.Detail);
        Streams(island, g, eye.transform.position, shows);
        if (g.pieces.Count > 0 && island.solid) Look(island, g, eye.transform.position, shows);
        Feet(island, g, eye.transform.position, shows);
        if (g.bits == null || material == null || !shows) return;
        var origin = island.root.transform.position;
        var at = eye.transform.position - origin;
        var here = new Vector2(at.x, at.z);
        float seen = island.plan.half + UnderfootNear.Till + UnderfootNear.LeftFurther;
        if (g.fine != null && Mathf.Abs(here.x) < seen && Mathf.Abs(here.y) < seen) Runs(island.owner, g, (ILeftByWater)island.plan.made);
        float edge = island.plan.half + UnderfootBits.Reach;
        if (Mathf.Abs(here.x) > edge || Mathf.Abs(here.y) > edge || at.y > GrassPlan.HighestEye) return;
        if (g.laying is { IsCompleted: true }) Taken(g, origin);
        else if (g.laying == null && (g.place == null || (here - g.middle).sqrMagnitude > UnderfootBits.MovedBy * UnderfootBits.MovedBy))
        {
            var bits = g.bits;
            g.layingAt = here;
            g.laying = LowWork.Run(() => new ShapeReady(bits.Round(here), PlantStand.Glossiest));
        }
        if (g.mesh == null) return;
        var bounds = g.mesh.bounds;
        var rp = new RenderParams(material) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true, worldBounds = new Bounds(bounds.center + origin, bounds.size), matProps = g.block };
        if (g.solid) Graphics.RenderMeshPrimitives(rp, g.mesh, 0, 1);
        if (!g.cut || g.bits.sheet is not { } sheet || IslandLeavesDrawn.For(sheet, 0f) is not { } leaves) return;
        rp.material = leaves;
        Graphics.RenderMeshPrimitives(rp, g.mesh, 1, 1);
    }

    static void Taken(Made g, Vector3 origin)
    {
        using var cost = Cost.Of("UnderfootStep.Taken");
        var ready = g.laying.Result;
        var shape = ready.shape;
        g.laying = null;
        g.middle = g.layingAt;
        RaisedIsland.Destroy(g.mesh);
        g.mesh = shape.tris.Count > 0 ? PlantStand.Make(ready, "Underfoot") : null;
        g.solid = shape.CutFrom > 0;
        g.cut = shape.Cut;
        if (g.place != null) return;
        g.place = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 1, 64);
        g.place.SetData(new[] { Matrix4x4.Translate(origin) });
        g.block = new MaterialPropertyBlock();
        g.block.SetBuffer(TreesId, g.place);
        g.block.SetVector(TintId, new Vector4(0f, 0f, 1f, 1f));
        g.block.SetFloat(UndersidesId, 0f);
        g.block.SetFloat(LitAlikeId, 1f);
        g.block.SetFloat(BarkedId, 0f);
        g.block.SetFloat(FootLightId, 1f);
    }

    public override bool InHand(RaisedIsland island) => island.Of<Made>().laying is { IsCompleted: false } || island.Of<Made>().footing is { IsCompleted: false };

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.lines != null && island.owner != null && island.owner.Kept<StreamsHeld>() is { } shown && shown.of == g) shown.of = null;
        RaisedIsland.Destroy(g.dots);
        RaisedIsland.Destroy(g.at);
        RaisedIsland.Destroy(g.lines);
        RaisedIsland.Destroy(g.turf);
        (g.dots, g.at, g.lines, g.turf, g.streams) = (null, null, null, null, false);
        if (island.owner != null && island.owner.Kept<RunsShown>().of == g) Runs(island.owner, null);
        RaisedIsland.Destroy(g.runs);
        RaisedIsland.Destroy(g.runsAt);
        RaisedIsland.Destroy(g.fine);
        RaisedIsland.Destroy(g.fineAt);
        g.runs = g.runsAt = g.fine = g.fineAt = null;
        FeetGone(island, g);
        g.pieces.Clear();
        g.known.Clear();
        g.laying?.Wait();
        g.laying = null;
        RaisedIsland.Destroy(g.mesh);
        g.mesh = null;
        g.place?.Release();
        g.place = null;
    }
}
