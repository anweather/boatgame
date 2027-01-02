using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// An island's cliffs in broken rock (#1660) in Unity: the 4 m and 2 m skins and what is solid far off raised with the island a slice a frame, then one piece of work a frame as the eye moves (CliffStream): a chunk copied to the graphics card, its solid baked on a worker and taken up, the drawn or the solid chunks changed over, a chunk given back; whoever a new solid would leave inside rock is lifted onto it. A change of fineness is half a second of dots (RockFade). The Evening Door's ring goes the same way, its loose stones laid a shape a draw. The rock is drawn by Boat/Broken Cliff in the island's own colours, the ground left on its tops by the island's ground material.
public sealed partial class BrokenCliffsStep : RaisingStep
{
    internal sealed class Shown
    {
        public MeshRenderer rock, turf;
        public Mesh rockMesh, turfMesh, solidMesh;
        public CliffSolid plain;
        public MeshCollider solid;
        public GameObject stones;
        public Vector3 lo, hi;
        public bool hidden, drawn, fading, shades = true;
        public int rockPiece = -1, turfPiece = -1, box = -1;
        public readonly List<MeshCollider> stoneSolids = new();
        public int stonesLaid;
        public System.Threading.Tasks.Task baking;
    }

    public sealed partial class Made
    {
        internal GameObject root;
        internal readonly Dictionary<CliffKey, Shown> shown = new();
        internal readonly Dictionary<CliffKey, Shown> first = new();
        internal readonly Dictionary<CliffKey, CliffSolid> stands = new();
        internal readonly Dictionary<CliffKey, MeshRenderer> dark = new();
        internal readonly List<Mesh> darkMeshes = new();
        internal readonly List<CliffKey> on = new(), off = new();
        internal readonly List<(CliffKey key, Vector2 band)> bands = new();
        internal readonly List<CliffKey> faded = new();
        internal Material rockLook, stoneLook;
        internal MaterialPropertyBlock turfBlock, bandBlock;
        internal bool drawnNear = true, hollowsTold, fineTold;
        internal double hollowsFrom, cameNear = -1.0;
        internal IEnumerator arriving;
        internal Mesh[] stones;
        internal List<Matrix4x4>[] stonesSeen;
        internal Vector3 stonesFrom = Vector3.one * float.MaxValue;
        internal int handed;
        internal CliffKey stood;
        internal Vector3 askedAt;
        internal bool allLaid, waits;
        internal readonly HiddenBoxes boxes = new();
        internal IJoinedDrawn rockJoined, turfJoined;
        internal readonly List<MeshRenderer> turfParts = new();
        internal System.Action letJoinedGo;
        internal ShadeThrown shade;
        internal Vector3 shadedFrom = Vector3.one * float.MaxValue;
    }


    public const double SliceMs = 1.2;
    public const int StonesAFrame = 10;
    public const float LooksFrom = 900f;

    const string ColumnsKeyword = "_ROCK_COLUMNS", GritKeyword = "_HEAP_GRIT", CalmKeyword = "_ROCK_CALM", LayersKeyword = "_ROCK_LAYERS", GorgeKeyword = "_ROCK_GORGE", GorgeAndLayersKeyword = "_ROCK_GORGE_LAYERS", PeakKeyword = "_ROCK_PEAK", StemKeyword = "_ROCK_STEM", PoolsKeyword = "_ROCK_POOLS", FlowsKeyword = "_ROCK_FLOWS", FeetKeyword = "_ROCK_FEET", FeetAndLayersKeyword = "_ROCK_FEET_LAYERS", MassesKeyword = "_ROCK_MASSES", GorgeAndMassesKeyword = "_ROCK_GMASSES";
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

    static readonly int OldId = Shader.PropertyToID("_RockOld"), DarkId = Shader.PropertyToID("_RockDark"), FreshId = Shader.PropertyToID("_RockFresh"), SoftId = Shader.PropertyToID("_RockSoft"), TurfId = Shader.PropertyToID("_RockTurf"), LawnId = Shader.PropertyToID("_RockLawn"), PlaceId = Shader.PropertyToID("_RockPlace"), BandId = Shader.PropertyToID("_RockBand");

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
    };

    static readonly int LaidId = Shader.PropertyToID("_RockLaid"), BeddedId = Shader.PropertyToID("_RockBedded"), PartedId = Shader.PropertyToID("_RockParted"), LinedId = Shader.PropertyToID("_RockLined"), WateredId = Shader.PropertyToID("_RockWatered"), FlowsLowId = Shader.PropertyToID("_RockFlowsLow"), FlowsHighId = Shader.PropertyToID("_RockFlowsHigh"), FlowsWayId = Shader.PropertyToID("_RockFlowsWay"), FlowsWornId = Shader.PropertyToID("_RockFlowsWorn"), GorgeOldId = Shader.PropertyToID("_GorgeOld"), GorgeDarkId = Shader.PropertyToID("_GorgeDark");

    static Mesh[] stoneShapes;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    static void Known()
    {
        Folder = System.IO.Path.Combine(Application.streamingAssetsPath, WallSets.FolderName);
        IslandWorld.Current.Assets = Application.streamingAssetsPath;
        CliffsHanded.SeenBy(FromAfar);
        RockKept.Folder = On ? CacheFolder() : null;
        RockKept.Now = () => GameClock.WallNow;
        RockKept.Shipped = System.IO.Path.Combine(Application.streamingAssetsPath, "IslandCache");
        WorkKept.CodeFrom(On ? () => WorkKept.CodeOf(CommandLine.Given, WallSets.PrintOf(Folder), typeof(RaisingStep).Assembly, IslandPlan.VillageWorks?.Method.Module.Assembly, HomePlanted.RoostsOf?.Method.Module.Assembly) : null);
    }

    static string CacheFolder()
    {
        if (CommandLine.Has(CacheOff)) return null;
        var beside = System.IO.Path.GetDirectoryName(Application.dataPath);
        if (Application.isEditor) return System.IO.Path.Combine(beside, "Builds", "island-cache", "rock");
        return System.IO.Path.Combine(Application.platform == RuntimePlatform.OSXPlayer ? System.IO.Path.Combine(Application.temporaryCachePath, "IslandCache") : System.IO.Path.Combine(beside, "IslandCache"), "rock");
    }

    const string CacheOff = "-no-island-cache";

    public override void Begin(Islands islands)
    {
        GorgeSwitch.On = GorgeSwitch.OnIn(CommandLine.Given);
        if (!On && !GorgeSwitch.On && !RockHanded.Any && !DoorRockSwitch.On(CommandLine.Given)) return;
        FrameShare.Now.Join("BrokenCliffsStep.Work");
        if (islands.brokenCliff == null && Shader.Find(Islands.BrokenCliffShader) is { } shader) islands.brokenCliff = new Material(shader) { name = Islands.BrokenCliffShader, hideFlags = HideFlags.DontSave, enableInstancing = true };
    }

    static Mesh MeshOf(string name, CliffPacked from, Vector3 lo, Vector3 hi)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(from.corners.Length, Layout);
        mesh.SetVertexBufferData(from.corners, 0, 0, from.corners.Length, 0, Quick);
        Triangles(mesh, from.tris, from.corners.Length, lo, hi);
        return mesh;
    }

    internal static Mesh StoneDrawn(CliffPiece.Part part) => MeshOf("Falling stone", new CliffPacked(part), -Vector3.one * 2f, Vector3.one * 2f);

    static void Triangles(Mesh mesh, ushort[] tris, int corners, Vector3 lo, Vector3 hi)
    {
        var bounds = new Bounds((lo + hi) * 0.5f, hi - lo + Vector3.one);
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt16);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, Quick);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles) { bounds = bounds, vertexCount = corners }, Quick);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
    }

    static Mesh TurfOf(string name, Handed from)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        int corners = GroundStep.Corners(mesh, from.turf, from.madeTurf);
        Triangles(mesh, from.turfTris, corners, from.lo, from.hi);
        return mesh;
    }

    static Mesh SolidOf(CliffSolid from)
    {
        var mesh = new Mesh { name = "Broken cliff, solid", hideFlags = HideFlags.DontSave, indexFormat = from.at.Length > CliffPacked.MostCorners ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(from.at);
        mesh.SetIndices(from.tris, MeshTopology.Triangles, 0, false);
        mesh.bounds = new Bounds((from.lo + from.hi) * 0.5f, from.hi - from.lo + Vector3.one);
        return mesh;
    }

    static Shown DrawnAs(RaisedIsland island, Made g, Handed from)
    {
        var shown = new Shown { plain = from.key.level == CliffKey.Near ? from.solid : null, lo = from.lo, hi = from.hi };
        if (!from.rock.Empty)
        {
            shown.rockMesh = MeshOf("Broken cliff", from.rock, from.lo, from.hi);
            shown.rock = RaisedIsland.Part(g.root.transform, "Cliff " + from.key, shown.rockMesh, g.rockLook);
            shown.rock.enabled = false;
            shown.rock.forceRenderingOff = !island.shown;
        }
        if (from.Turfed)
        {
            shown.turfMesh = TurfOf("Broken cliff's top", from);
            shown.turf = RaisedIsland.Part(g.root.transform, "Cliff top " + from.key, shown.turfMesh, FaceShown.Land(island));
            if (g.turfBlock != null) shown.turf.SetPropertyBlock(g.turfBlock);
            shown.turf.enabled = false;
            shown.turf.forceRenderingOff = !island.shown;
            if (from.key.level >= CliffKey.Near) UnderfootStep.Ground(island, shown.turf);
        }
        return shown;
    }

    static void Draws(Made g, Shown shown)
    {
        bool seen = shown.drawn && !shown.hidden, shades = shown.drawn && shown.shades;
        bool rockJoined = shown.rockPiece >= 0 && !shown.fading, turfJoined = shown.turfPiece >= 0;
        if (shown.rockPiece >= 0) g.rockJoined.Show(shown.rockPiece, seen && rockJoined);
        if (shown.turfPiece >= 0) g.turfJoined.Show(shown.turfPiece, seen && turfJoined);
        if (shown.rock != null) LandShownStep.Hide(shown.rock, !seen || rockJoined, shades);
        if (shown.turf != null) LandShownStep.Hide(shown.turf, !seen || turfJoined, shades);
    }

    static JoinedDrawn<T> Turfs<T>(Made g, VertexAttributeDescriptor[] layout, System.Func<Handed, T[]> cornersOf) where T : struct
    {
        var turf = new JoinedDrawn<T>(JoinedSquare, layout);
        foreach (var piece in g.kept)
            if (piece.Turfed) g.shown[piece.key].turfPiece = turf.Add(piece.lo, piece.hi, cornersOf(piece), System.Array.ConvertAll(piece.turfTris, t => (int)t));
        return turf;
    }

    static IEnumerable Joined(RaisedIsland island, Made g)
    {
        var rock = new JoinedDrawn<CliffPiece.Corner>(JoinedSquare, Layout);
        foreach (var piece in g.kept)
            if (!piece.rock.Empty) g.shown[piece.key].rockPiece = rock.Add(piece.lo, piece.hi, piece.rock.corners, System.Array.ConvertAll(piece.rock.tris, t => (int)t));
        g.rockJoined = rock;
        g.letJoinedGo += rock.Drop;
        foreach (var _ in rock.Raise(g.root.transform, "Broken cliffs, joined", g.rockLook)) yield return null;
        foreach (var wait in System.Array.Exists(g.kept, p => p.madeTurf != null) ? Joined(island, g, Turfs(g, GroundStep.LayoutWithLooks, p => p.madeTurf)) : Joined(island, g, Turfs(g, GroundStep.Layout, p => p.turf))) yield return wait;
        foreach (var shown in g.shown.Values) Draws(g, shown);
    }

    static IEnumerable Joined<T>(RaisedIsland island, Made g, JoinedDrawn<T> turf) where T : struct
    {
        g.turfJoined = turf;
        g.letJoinedGo += turf.Drop;
        foreach (var part in turf.Raise(g.root.transform, "Broken cliffs' tops, joined", FaceShown.Land(island)))
        {
            if (part != null) g.turfParts.Add(part);
            yield return null;
        }
    }

    static string Painted(IBrokenRock rock, StoneLayers layers) => rock is DoorCliffs ? ColumnsKeyword : rock is IPooledRock ? PoolsKeyword : rock is ISeaLitRock ? StemKeyword : rock is IBeddedRock ? PeakKeyword : rock is IslandCliffs { cliffs: { feet: true } } ? layers == null ? FeetKeyword : FeetAndLayersKeyword : JoinedRock.GorgeIn(rock) == null ? layers == null ? rock is IslandCliffs { cliffs: { aslant: not null } } ? CalmKeyword : null : layers.page.masses != null ? MassesKeyword : layers.page.flows != null ? FlowsKeyword : LayersKeyword : layers == null ? GorgeKeyword : layers.page.masses != null ? GorgeAndMassesKeyword : GorgeAndLayersKeyword;

    static Material LookOf(Material from, Made g, bool manyInOneDraw = false)
    {
        var look = g.look;
        var layers = JoinedRock.LayersIn(g.rock);
        var made = new Material(from) { hideFlags = HideFlags.DontSave, enableInstancing = manyInOneDraw };
        made.SetVector(OldId, look.old);
        made.SetVector(DarkId, look.dark);
        made.SetVector(FreshId, look.fresh);
        made.SetVector(SoftId, look.soft);
        made.SetVector(TurfId, look.turf);
        if (IslandWorld.Current.CliffFeet) made.SetVector(LawnId, look.lawn);
        made.SetVector(GorgeOldId, g.gorgeLook.old);
        made.SetVector(GorgeDarkId, g.gorgeLook.dark);
        if (Painted(g.rock, layers) is { } painted) made.EnableKeyword(painted);
        if (JoinedRock.GorgeIn(g.rock) == null && ((g.rock as JoinedRock)?.cliffs ?? g.rock) is IslandCliffs { cliffs: { stoned: true } }) made.EnableKeyword(GritKeyword);
        if (layers == null) return made;
        made.SetVector(LaidId, layers.Laid);
        made.SetVector(BeddedId, layers.Bedded);
        made.SetVector(PartedId, layers.Parted);
        made.SetVector(LinedId, layers.Lined);
        made.SetVector(WateredId, layers.Watered);
        if (layers.page.masses is { } masses)
        {
            made.SetVector(FlowsLowId, masses.Sizes);
            made.SetVector(FlowsHighId, masses.Leaning);
            made.SetVector(FlowsWayId, masses.Rounding);
        }
        if (layers.page.flows is not { } flows) return made;
        made.SetVector(FlowsLowId, flows.Lower);
        made.SetVector(FlowsHighId, flows.Upper);
        made.SetVector(FlowsWayId, flows.Way);
        made.SetVector(FlowsWornId, flows.Worn);
        return made;
    }

    static double Spent(double from) => (GameClock.WorkerSeconds - from) * 1000.0;

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.later == null && WorkKept.On) LowWork.Run(WorkKept.Written);
        if (g.stream == null || g.kept == null) yield break;
        g.root = new GameObject("Broken cliffs") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.root.transform.SetParent(island.root.transform, false);
        g.rockLook = LookOf(island.owner.brokenCliff, g);
        g.bandBlock = new MaterialPropertyBlock();
        double from = GameClock.WorkerSeconds;
        for (int k = 0; k < g.kept.Length; k++)
        {
            var piece = g.kept[k];
            var shown = DrawnAs(island, g, piece);
            shown.drawn = piece.key.level == CliffKey.Coarsest;
            g.shown[piece.key] = shown;
            if (!g.cores[k].Empty)
            {
                var mesh = MeshOf("Broken cliff, inside", g.cores[k], piece.lo, piece.hi);
                g.darkMeshes.Add(mesh);
                var dark = RaisedIsland.Part(g.root.transform, "Cliff inside " + piece.key, mesh, g.rockLook);
                dark.shadowCastingMode = ShadowCastingMode.Off;
                dark.enabled = false;
                g.dark[piece.key] = dark;
            }
            if (Spent(from) < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
        foreach (var (key, solid) in g.feet)
        {
            if (!solid.Empty) g.shown[key].solidMesh = SolidOf(solid);
            if (Spent(from) < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
        g.hollowsFrom = GameClock.WorkerSeconds;
        if (Camera.main is { } eye && eye != null) g.later?.Sees(eye.transform.position - island.Centre);
        g.later?.Begin();
        foreach (var wait in Joined(island, g)) yield return wait;
        g.kept = null;
        g.cores = null;
        g.feet = null;
        if (g.rock.Stones is not { } stones) yield break;
        g.stones = new Mesh[stones.Kinds];
        g.stonesSeen = new List<Matrix4x4>[stones.Kinds];
        for (int k = 0; k < g.stones.Length; k++)
        {
            g.stones[k] = MeshOf("Fallen stone", new CliffPacked(stones.Drawn(k)), -Vector3.one, Vector3.one);
            g.stonesSeen[k] = new List<Matrix4x4>();
        }
        g.stoneLook = LookOf(island.owner.brokenCliff, g, true);
        var place = island.root.transform.position;
        g.stoneLook.SetVector(PlaceId, new Vector4(place.x, place.y, place.z, 1f));
    }

    public override IEnumerable Later(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.root == null) yield break;
        g.turfBlock = new MaterialPropertyBlock();
        island.ground.GetPropertyBlock(g.turfBlock);
        foreach (var shown in g.shown.Values)
            if (shown.turf != null) shown.turf.SetPropertyBlock(g.turfBlock);
        foreach (var part in g.turfParts) part.SetPropertyBlock(g.turfBlock);
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island)
    {
        foreach (var shown in island.Of<Made>().shown.Values)
            if (shown.solidMesh != null) yield return shown.solidMesh;
    }

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        double from = GameClock.WorkerSeconds;
        foreach (var shown in g.shown.Values)
        {
            if (shown.solidMesh == null) continue;
            Harden(island, g, shown, true);
            if (Spent(from) < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (eye != null && island.shown) Hides(island, g, eye.transform.position - island.Centre);
        g.rockJoined?.Hand();
        g.turfJoined?.Hand();
        if (g.stones == null || !island.shown || eye == null) return;
        using var cost = Cost.Of("BrokenCliffsStep.Stones");
        var place = island.root.transform.position;
        var from = eye.transform.position - place;
        if ((from - g.stonesFrom).sqrMagnitude > LooseStones.MovedBy * LooseStones.MovedBy)
        {
            g.stonesFrom = from;
            g.rock.Stones.Seen(from, place, g.stonesSeen);
        }
        var parameters = new RenderParams(g.stoneLook) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(eye.transform.position, Vector3.one * (16f * DoorRock.StonesShown)) };
        for (int k = 0; k < g.stones.Length; k++)
            for (int first = 0; first < g.stonesSeen[k].Count; first += StonesADraw)
            {
                DrawsTold.Tell("fallen stones", parameters, g.stones[k], 0, Mathf.Min(StonesADraw, g.stonesSeen[k].Count - first));
                Graphics.RenderMeshInstanced(parameters, g.stones[k], 0, g.stonesSeen[k], Mathf.Min(StonesADraw, g.stonesSeen[k].Count - first), first);
            }
    }

    static void Hides(RaisedIsland island, Made g, Vector3 eye)
    {
        var hills = island.Of<LandShownStep.Made>().hills;
        if (g.root == null || hills == null) return;
        var light = LandShownStep.MainLight;
        if (g.boxes.Known(hills, HiddenBoxes.AsMany) == 0)
            foreach (var shown in g.shown.Values) shown.box = -1;
        if (!g.boxes.Changed() && g.handed == 0 && !g.shade.Turned(light) && (eye - g.shadedFrom).sqrMagnitude < LandShownStep.LooksPast * LandShownStep.LooksPast) return;
        g.handed = 0;
        g.shadedFrom = eye;
        g.shade = new ShadeThrown(eye, light);
        foreach (var shown in g.shown.Values)
        {
            if (shown.box < 0) shown.box = g.boxes.Add(shown.lo + island.Centre, shown.hi + island.Centre);
            bool hidden = g.boxes[shown.box], shades = g.shade.Falls(shown.lo, shown.hi);
            if (hidden == shown.hidden && shades == shown.shades) continue;
            shown.hidden = hidden;
            shown.shades = shades;
            Draws(g, shown);
        }
    }

    public const int StonesADraw = 500;

    static void Harden(RaisedIsland island, Made g, Shown shown, bool stands)
    {
        var on = new GameObject("Cliff, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(g.root.transform, false);
        shown.solid = on.AddComponent<MeshCollider>();
        shown.solid.enabled = stands;
        shown.solid.sharedMesh = shown.solidMesh;
        island.colliders.Add(shown.solid);
    }

    internal static Mesh StoneShape(int shape)
    {
        if (stoneShapes == null || stoneShapes[0] == null)
        {
            stoneShapes = new Mesh[CliffSolid.Shapes];
            for (int k = 0; k < stoneShapes.Length; k++)
            {
                var (at, tris) = CliffSolid.Shape(k);
                stoneShapes[k] = new Mesh { name = "Cliff stone", hideFlags = HideFlags.DontSave };
                stoneShapes[k].SetVertices(at);
                stoneShapes[k].SetTriangles(tris, 0);
            }
        }
        return stoneShapes[shape];
    }

    static bool LayStones(RaisedIsland island, Made g, Shown shown)
    {
        var stones = shown.plain.stones;
        if (stones.Count == 0) return true;
        if (shown.stones == null)
        {
            shown.stones = new GameObject("Cliff stones, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            shown.stones.transform.SetParent(g.root.transform, false);
            shown.stones.SetActive(false);
        }
        for (int k = 0; k < StonesAFrame && shown.stonesLaid < stones.Count; k++)
        {
            var stone = stones[shown.stonesLaid++];
            var on = new GameObject("Stone") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            on.transform.SetParent(shown.stones.transform, false);
            on.transform.localPosition = stone.at;
            on.transform.localRotation = Quaternion.LookRotation(stone.ahead, stone.up);
            on.transform.localScale = Vector3.one * stone.size;
            var solid = on.AddComponent<MeshCollider>();
            solid.convex = true;
            solid.sharedMesh = StoneShape(stone.shape);
            shown.stoneSolids.Add(solid);
            island.colliders.Add(solid);
        }
        return shown.stonesLaid >= stones.Count;
    }

    public override void EveryFrame(Islands islands)
    {
        using var cost = Cost.Of("BrokenCliffsStep.EveryFrame");
        var eye = Camera.main;
        if (eye == null) return;
        RaisedIsland nearest = null;
        float least = float.MaxValue;
        foreach (var island in islands.Raised)
        {
            if (island.root == null || island.raising != null || island.later != null || !island.solid) continue;
            var g = island.Of<Made>();
            if (g.stream == null || g.root == null) continue;
            ShowWithTheIsland(island, g);
            Taken(g);
            Fades(g);
            var from = eye.transform.position - island.root.transform.position;
            g.later?.Sees(from);
            Tells(island, g, from);
            if (g.later is { Settled: false }) continue;
            float away = Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.z)) - island.plan.half;
            if (away > LooksFrom && (g.later != null || g.stream.Held == g.stream.chunks.KeptCount)) continue;
            if (away >= least) continue;
            least = away;
            nearest = island;
        }
        bool worked = nearest != null && Work(nearest, nearest.Of<Made>(), eye.transform.position - nearest.root.transform.position);
        foreach (var island in islands.Raised)
        {
            if (island.root == null || island.raising != null || island.later != null || !island.solid || worked && island == nearest) continue;
            if (island.Of<Made>() is { later: not null, stream: not null } g && g.root != null) Arrives(island, g);
        }
    }

    const float Beside = 60f;

    static void Tells(RaisedIsland island, Made g, Vector3 from)
    {
        double now = GameClock.WorkerSeconds;
        if (g.cameNear < 0.0 && from.y < Beside && Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.z)) < island.plan.half) g.cameNear = now;
        if (g.hollowsTold || g.later is { Settled: false }) return;
        g.hollowsTold = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "ROCK of {0} at {1:0} {2:0}: looked over again for hollows {3:0.0} s after it stood", island.plan.kind, island.Centre.x, island.Centre.z, now - g.hollowsFrom));
    }

    static void Fine(RaisedIsland island, Made g)
    {
        if (g.fineTold || g.cameNear < 0.0) return;
        g.fineTold = true;
        double now = GameClock.WorkerSeconds;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "ROCK of {0} at {1:0} {2:0}: as fine as it gets round one {3:0.0} s after one came, {4:0.0} s after it stood", island.plan.kind, island.Centre.x, island.Centre.z, now - g.cameNear, now - g.hollowsFrom));
    }

    static void Arrives(RaisedIsland island, Made g)
    {
        if (!FrameShare.Now.Begin("BrokenCliffsStep.Work", GameClock.Frame, GameClock.WorkerSeconds)) return;
        g.arriving ??= Arriving(island, g).GetEnumerator();
        if (!g.arriving.MoveNext()) g.arriving = null;
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    static IEnumerable Arriving(RaisedIsland island, Made g)
    {
        var baking = new Queue<(CliffSolid solid, CliffKey key, Shown shown)>();
        double from = GameClock.WorkerSeconds;
        while (!g.later.Done || baking.Count > 0)
        {
            if (baking.Count > 0 && baking.Peek().shown.baking is null or { IsCompleted: true })
            {
                var (solid, key, shown) = baking.Dequeue();
                shown.baking = null;
                if (shown.solidMesh != null) Harden(island, g, shown, true);
                if (g.first.TryGetValue(key, out var first) && first == shown) g.stands[key] = solid;
                else
                {
                    g.stream.Standing(key);
                    TakesThePlace(island, g, key, solid);
                }
            }
            else if (g.later.TakeFirst(out var stands))
            {
                var shown = new Shown();
                g.first[stands.key] = shown;
                Bakes(shown, stands);
                baking.Enqueue((stands, stands.key, shown));
            }
            else if (g.later.Take(out var piece))
            {
                var shown = DrawnAs(island, g, piece);
                g.shown[piece.key] = shown;
                if (!piece.solid.Empty) Bakes(shown, piece.solid);
                baking.Enqueue((piece.solid, piece.key, shown));
            }
            else if (g.later.Failed)
            {
                Debug.LogException(g.later.Why);
                g.stream = null;
                g.later = null;
                yield break;
            }
            else
            {
                yield return null;
                from = GameClock.WorkerSeconds;
                continue;
            }
            if (Spent(from) < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
        g.stands.Clear();
        g.later = null;
    }

    static void Bakes(Shown shown, CliffSolid solid)
    {
        shown.solidMesh = SolidOf(solid);
        var id = shown.solidMesh.GetEntityId();
        shown.baking = LowWork.Run(() => Physics.BakeMesh(id, false));
    }

    static void TakesThePlace(RaisedIsland island, Made g, CliffKey key, CliffSolid solid)
    {
        var feet = FeetOn(island);
        var before = feet is { } at ? Near(g, at) : null;
        g.stands[key] = solid;
        if (before != null && CliffFeet.Buried(before, Near(g, feet.Value), feet.Value) is { } freed) LandCrew.Mine.Strand(freed + island.root.transform.position, LandCrew.Mine.Yaw);
        if (!g.first.Remove(key, out var first)) return;
        if (first.solid != null)
        {
            island.colliders.Remove(first.solid);
            first.solid.enabled = false;
            RaisedIsland.Destroy(first.solid.gameObject);
        }
        Meshes(first);
    }

    static List<CliffSolid> Near(Made g, Vector3 feet)
    {
        var near = new List<CliffSolid>();
        foreach (var (key, solid) in g.stands)
            if (key.Away(feet) <= CliffFeet.FreedWithin) near.Add(solid);
        return near;
    }

    public override bool SolidAt(RaisedIsland island, Vector2 local) => island.Of<Made>() is not { later: not null, rock: { } rock } || !rock.InHole(local.x, local.y);

    static void ShowWithTheIsland(RaisedIsland island, Made g)
    {
        if (g.drawnNear == island.shown) return;
        g.drawnNear = island.shown;
        foreach (var shown in g.shown.Values)
        {
            if (shown.rock != null) shown.rock.forceRenderingOff = !island.shown;
            if (shown.turf != null) shown.turf.forceRenderingOff = !island.shown;
        }
    }

    static void Taken(Made g)
    {
        foreach (var (key, making) in g.making)
        {
            if (making.baking != null)
            {
                if (!making.baking.IsCompleted) continue;
                making.baking = null;
                g.stream.Baked(key);
                continue;
            }
            if (g.stream.IsMade(key) || !making.work.IsCompleted) continue;
            if (making.work.IsFaulted) Debug.LogException(making.work.Exception);
            making.handed = making.work.IsFaulted ? null : making.work.Result;
            making.solid = making.handed?.solid;
            making.work = null;
            g.stream.Made(key, making.handed == null || making.handed.rock.Empty && !making.handed.Turfed);
        }
    }

    static bool Work(RaisedIsland island, Made g, Vector3 eye)
    {
        g.stream.Waits(StoodOn(island, g));
        g.stream.Look(eye);
        while (g.stream.Asks(out var key))
        {
            var asked = key;
            var (plan, rock) = (island.plan, g.rock);
            g.making[key] = new Making { work = LowWork.Run(() => Work(plan, rock, asked)) };
        }
        var job = g.stream.Next();
        if (job.work == CliffWork.Nothing && !g.stream.Busy) Fine(island, g);
        if (job.work == CliffWork.Nothing) return false;
        if (!FrameShare.Now.Begin("BrokenCliffsStep.Work", GameClock.Frame, GameClock.WorkerSeconds)) return true;
        Did(island, g, job);
        FrameShare.Now.End(GameClock.WorkerSeconds);
        return true;
    }

    static void Did(RaisedIsland island, Made g, CliffJob job)
    {
        if (!Does(island, g, job)) return;
        g.stream.Did(job, g.on, g.off, GameClock.RealFrameTime);
        if (job.work == CliffWork.Show)
        {
            foreach (var key in g.on) Draw(g, key, true);
            foreach (var key in g.off)
                if (g.dark.TryGetValue(key, out var dark)) dark.enabled = true;
            Fades(g);
        }
        if (job.work != CliffWork.Stand) return;
        foreach (var key in g.on) Stand(g, key, true);
        foreach (var key in g.off) Stand(g, key, false);
        Free(island, g);
    }

    static void Draw(Made g, CliffKey key, bool on)
    {
        if (!g.shown.TryGetValue(key, out var shown)) return;
        shown.drawn = on;
        Draws(g, shown);
    }

    static void Fades(Made g)
    {
        var fade = g.stream.fade;
        if (fade.Count == 0) return;
        fade.Step(GameClock.RealFrameTime, g.bands, g.faded);
        foreach (var (key, band) in g.bands)
        {
            if (!g.shown.TryGetValue(key, out var shown) || shown.rock == null) continue;
            g.bandBlock.SetVector(BandId, new Vector4(band.x, band.y, 0f, 0f));
            shown.rock.SetPropertyBlock(band == RockFade.Whole ? null : g.bandBlock);
            shown.rock.sharedMaterial = StandInFades.Of(g.rockLook, band != RockFade.Whole);
            if (shown.fading != (band != RockFade.Whole))
            {
                shown.fading = !shown.fading;
                Draws(g, shown);
            }
            if (band == RockFade.Whole && g.dark.TryGetValue(key, out var dark)) dark.enabled = false;
        }
        foreach (var key in g.faded)
        {
            if (g.shown.TryGetValue(key, out var gone)) gone.fading = false;
            Draw(g, key, false);
            if (!g.shown.TryGetValue(key, out var shown) || shown.rock == null) continue;
            shown.rock.SetPropertyBlock(null);
            shown.rock.sharedMaterial = g.rockLook;
        }
    }

    static void Stand(Made g, CliffKey key, bool on)
    {
        if (!g.shown.TryGetValue(key, out var shown)) return;
        if (shown.solid != null) shown.solid.enabled = on;
        if (shown.stones != null) shown.stones.SetActive(on);
    }

    static Shown Of(Made g, CliffKey key)
    {
        if (!g.shown.TryGetValue(key, out var shown)) g.shown[key] = shown = new Shown();
        return shown;
    }

    static bool Does(RaisedIsland island, Made g, CliffJob job)
    {
        g.making.TryGetValue(job.key, out var making);
        switch (job.work)
        {
            case CliffWork.Draw:
            {
                var had = Of(g, job.key);
                var drawn = DrawnAs(island, g, making.handed);
                making.handed = null;
                (had.rock, had.turf, had.rockMesh, had.turfMesh) = (drawn.rock, drawn.turf, drawn.rockMesh, drawn.turfMesh);
                (had.lo, had.hi, had.hidden) = (drawn.lo, drawn.hi, false);
                Unboxed(g, had);
                g.handed++;
                return true;
            }
            case CliffWork.Lay:
            {
                var shown = Of(g, job.key);
                shown.plain = making.solid;
                shown.solidMesh = SolidOf(shown.plain);
                var id = shown.solidMesh.GetEntityId();
                bool any = !shown.plain.Empty;
                making.baking = LowWork.Run(() =>
                {
                    if (any) Physics.BakeMesh(id, false);
                });
                return true;
            }
            case CliffWork.Harden:
            {
                var shown = Of(g, job.key);
                if (!LayStones(island, g, shown)) return false;
                if (!shown.plain.Empty) Harden(island, g, shown, false);
                return true;
            }
            case CliffWork.LetGo:
                LetGo(island, g, job.key);
                return true;
            default:
                return true;
        }
    }

    static void LetGo(RaisedIsland island, Made g, CliffKey key)
    {
        g.making.Remove(key);
        if (!g.shown.Remove(key, out var shown)) return;
        Unboxed(g, shown);
        if (shown.solid != null) island.colliders.Remove(shown.solid);
        foreach (var stone in shown.stoneSolids) island.colliders.Remove(stone);
        if (shown.rock != null) RaisedIsland.Destroy(shown.rock.gameObject);
        if (shown.turf != null) RaisedIsland.Destroy(shown.turf.gameObject);
        if (shown.solid != null) RaisedIsland.Destroy(shown.solid.gameObject);
        RaisedIsland.Destroy(shown.stones);
        Meshes(shown);
    }

    static void Unboxed(Made g, Shown shown)
    {
        if (shown.box >= 0) g.boxes.LetGo(shown.box);
        shown.box = -1;
    }

    static void Meshes(Shown shown)
    {
        shown.baking?.Wait();
        RaisedIsland.Destroy(shown.rockMesh);
        RaisedIsland.Destroy(shown.turfMesh);
        RaisedIsland.Destroy(shown.solidMesh);
    }

    const float AsksAgainAfter = 0.2f;

    static CliffKey? StoodOn(RaisedIsland island, Made g)
    {
        if (FeetOn(island) is not { } feet) return null;
        var over = CliffKey.Holding(CliffKey.Feet, feet + Vector3.down * CliffFeet.Over);
        if (!g.stream.Stood(over) || g.stream.chunks.Under(over).Length == 0) return null;
        if (!g.stood.Equals(over) || !g.allLaid || (feet - g.askedAt).sqrMagnitude > AsksAgainAfter * AsksAgainAfter)
            (g.stood, g.askedAt, g.waits) = (over, feet, Waits(g, over, feet));
        return g.waits ? over : null;
    }

    static bool Waits(Made g, CliffKey over, Vector3 feet)
    {
        g.allLaid = true;
        foreach (var under in g.stream.chunks.Under(over)) g.allLaid &= g.stream.IsLaid(under);
        if (!g.allLaid) return true;
        var finer = new List<CliffSolid>();
        foreach (var (key, shown) in g.shown)
            if (shown.plain is { Empty: false } plain && key.Away(feet) <= CliffFeet.FreedWithin && (g.stream.Stood(key) || g.stream.chunks.Over(key).Equals(over))) finer.Add(plain);
        return CliffFeet.Moves(Near(g, feet), finer, feet) > CliffFeet.MovesMost;
    }

    static void Free(RaisedIsland island, Made g)
    {
        if (FeetOn(island) is not { } feet) return;
        var near = new List<CliffSolid>();
        bool under = false;
        foreach (var (key, shown) in g.shown)
        {
            if (shown.plain == null || !g.stream.Stood(key) || key.Away(feet) > CliffFeet.FreedWithin) continue;
            near.Add(shown.plain);
            under |= g.on.Contains(key);
        }
        if (!under) return;
        var freed = CliffFeet.Freed(near, feet);
        if ((freed - feet).sqrMagnitude > 1e-4f) LandCrew.Mine.Strand(freed + island.root.transform.position, LandCrew.Mine.Yaw);
    }

    static Vector3? FeetOn(RaisedIsland island) => LandCrew.Mine is { Aboard: false, Hanging: false } mine && mine != null ? mine.transform.position - island.root.transform.position : null;

    public static float? TopUnder(RaisedIsland island, Vector3 at)
    {
        if (island.root == null || island.Of<Made>().rock is not { } rock) return null;
        var local = at - island.root.transform.position;
        return rock.InHole(local.x, local.z) ? rock.TopAt(local.x, local.z, local.y) : null;
    }

    public override bool InHand(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var making in g.making.Values)
            if (making.baking is { IsCompleted: false }) return true;
        foreach (var shown in g.shown.Values)
            if (shown.baking is { IsCompleted: false }) return true;
        foreach (var shown in g.first.Values)
            if (shown.baking is { IsCompleted: false }) return true;
        return false;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock != null) island.plan.Break(null);
        g.later?.Stop();
        g.later = null;
        g.arriving = null;
        foreach (var making in g.making.Values) making.baking?.Wait();
        foreach (var shown in g.shown.Values) Meshes(shown);
        foreach (var shown in g.first.Values) Meshes(shown);
        foreach (var mesh in g.darkMeshes) RaisedIsland.Destroy(mesh);
        g.shown.Clear();
        g.first.Clear();
        g.stands.Clear();
        g.dark.Clear();
        g.darkMeshes.Clear();
        g.letJoinedGo?.Invoke();
        g.making.Clear();
        if (g.stones != null)
            foreach (var mesh in g.stones) RaisedIsland.Destroy(mesh);
        StandInFades.LetGo(g.rockLook);
        ScarStones.LetGo(g.rockLook);
        RaisedIsland.Destroy(g.rockLook);
        RaisedIsland.Destroy(g.stoneLook);
        g.stones = null;
        g.stream = null;
        g.root = null;
    }
}

public partial class Islands
{
    [Tooltip("The broken cliffs' rock (#1660).")]
    public Material brokenCliff;
    public const string BrokenCliffShader = "Boat/Broken Cliff";
}
