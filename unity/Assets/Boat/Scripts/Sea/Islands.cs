using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// The islands round the view (D13): each is built from its plan (IslandPlan: the seed's numbers) as
// the view comes near, and dropped when it has gone. The sea is mostly empty and the islands far
// apart, so only one or two are ever built at a time.
//
// Building never stops the game: an island's ground (a quarter of a million heights), its palms and
// its collider are worked out on other threads, and only handed to Unity on this one (the forest's and the plants'
// shapes too, and its trunks and palms a few hundred a frame, T34). Far off an
// island is drawn as a coarse copy of its ground and simple palms; near, in full; past the haze, not
// at all. Boats hit the ground (a mesh collider, once it is baked). The nearest island's depths go to
// the sea's shader, which draws pale water over the shallows and white water on the reef (its signs).
[ExecuteAlways]
public class Islands : MonoBehaviour
{
    public Material material;
    public Material grass;
    [Tooltip("The palms' trunk and fronds, and the flax's leaves.")]
    public Material palmTrunk, palmLeaf, palmFrond;
    [System.NonSerialized] Material forestTree;
    public const string ForestTreeShader = "Boat/Forest Tree";
    [Tooltip("The world's seed: it fixes which islands there are and each one's shape (D2).")]
    public int seed = 1;

    /// <summary>The islands in the scene, if there are any.</summary>
    public static Islands Instance { get; private set; }

    static readonly int PalmShadeId = Shader.PropertyToID("_PalmShade"), PalmShadeRectId = Shader.PropertyToID("_PalmShadeRect");
    static readonly int LayersId = Shader.PropertyToID("_GroundLayers"), LayersRectId = Shader.PropertyToID("_GroundLayersRect");
    static readonly int GrassBandsId = Shader.PropertyToID("_GrassBands"), GrassSwayId = Shader.PropertyToID("_GrassSway");
    static readonly int SwayBendId = Shader.PropertyToID("_SwayBend"), SwayFlapId = Shader.PropertyToID("_SwayFlap"), SwayPhaseId = Shader.PropertyToID("_SwayPhase");
    static readonly int SandId = Shader.PropertyToID("_Sand"), GrassId = Shader.PropertyToID("_Grass"), LushId = Shader.PropertyToID("_Lush"), DryId = Shader.PropertyToID("_Dry");
    static readonly int EarthId = Shader.PropertyToID("_Earth"), RockId = Shader.PropertyToID("_Rock"), WornId = Shader.PropertyToID("_Worn"), WetId = Shader.PropertyToID("_Wet"), ColumnsId = Shader.PropertyToID("_Columns"), GrassLookId = Shader.PropertyToID("_GrassLook");
    static readonly int BedId = Shader.PropertyToID("_SeaBed"), BedRectId = Shader.PropertyToID("_SeaBedRect"), ShoreWayId = Shader.PropertyToID("_SeaShoreWay");

    // An island's ground as plain numbers: made on any thread.
    sealed class Ground
    {
        public int n;
        public float step;
        public Vector3[] verts, normals, farVerts, farNormals;
        public Color[] colors, farColors;
        public int[] tris, farTris;
        public float[] heights;
        public Unity.Mathematics.float4[] shore;
        public Unity.Mathematics.float4[] shoreWays;
        public List<PalmGroves.Palm> palms;
        public List<ForestTrees.Tree> trees;
        public ForestStand.Laid laid;
        public List<BeachPlants.Piece> beach;
        public List<InlandPlants.Piece> inland;
        public List<FallenPalms.Log> fallen;
        public PalmPlan.ShadeMap shade;
        public GroundLayers.Map layers;
        public List<Vector3> flax;
        public IslandRocks.Made rocks;
        public Vector3[] pathVerts, pathNormals;
        public Color[] pathColors;
        public int[] pathTris;
    }

    sealed class Built
    {
        public IslandPlan plan;
        public Task<Ground> making;
        public Task baking;
        public GameObject root;
        public Mesh mesh, far, rocks, rocksFar, path;
        public Texture2D map, ways, shade, layers;
        public Vector4 mapRect;
        public SurfBed bed;
        public MeshCollider collider, rockCollider;
        public GrassShells grass;
        public ForestStand stand;
        public PlantStand plants;
        public Renderer[] parts;
        public Renderer ground;
        public List<Lods> lods;
        public bool shown = true;
        public IEnumerator later;
    }

    sealed class Lods
    {
        public LODGroup group;
        public Renderer[] near, far;
        public float size, nearTo, farTo;

        public void Set(float fieldOfView) => group.SetLODs(new[] { new LOD(Reach.Share(size, nearTo, fieldOfView), near), new LOD(Reach.Share(size, farTo, fieldOfView), far) });
    }

    public const float LodsFollowWithin = 1f;
    float lodsFor = 60f;

    readonly Dictionary<long, Built> built = new();
    readonly List<IslandPlan> near = new();
    readonly List<long> gone = new();
    [System.NonSerialized] Mesh[] palmShapes, palmFarShapes; // (not kept over a reload of the scripts)

    static long Key(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    void OnEnable()
    {
        Instance = this;
        if (GetComponent<ForestBeacon>() == null) gameObject.AddComponent<ForestBeacon>().hideFlags = HideFlags.DontSave;
        if (GetComponent<FarShapes>() == null) gameObject.AddComponent<FarShapes>().hideFlags = HideFlags.DontSave;
        if (forestTree == null && Shader.Find(ForestTreeShader) is { } trees) forestTree = new Material(trees) { name = ForestTreeShader, hideFlags = HideFlags.DontSave };
        Look(true);
        if (!Application.isPlaying) RenderPipelineManager.beginCameraRendering += DrawnFor;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= DrawnFor;
        if (Instance == this) Instance = null;
        foreach (var b in built.Values) Drop(b);
        built.Clear();
        Shader.SetGlobalVector(BedRectId, Vector4.zero);
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) rebuild = true;
    }

    bool rebuild;

    void Update()
    {
        using var cost = Cost.Of("Islands.Update");
        Instance = this;
        if (rebuild)
        {
            rebuild = false;
            foreach (var b in built.Values) Drop(b);
            built.Clear();
        }
        Look(!Application.isPlaying || GameClock.Scripted);
        Later();
        ShowNearOrFar();
        LodsFollowTheView();
        Grass();
        Trees();
    }

    void Trees()
    {
        var cam = Camera.main;
        foreach (var b in built.Values)
        {
            if (b.root == null || !b.shown) continue;
            b.stand?.Draw(cam);
            b.plants?.Draw(cam);
        }
    }

    public const int TrunksAFrame = 250, PalmsAFrame = 40;

    void Later()
    {
        foreach (var b in built.Values)
            if (b.later != null && b.root != null && !b.later.MoveNext()) b.later = null;
    }

    void ShowNearOrFar()
    {
        foreach (var b in built.Values)
        {
            if (b.root == null || b.parts == null) continue;
            bool show = !FarShapes.Has(b.plan) || Reach.ShownNear(b.plan, (b.plan.centre - eyes[0]).magnitude);
            if (show == b.shown) continue;
            b.shown = show;
            foreach (var part in b.parts)
                if (part != null) part.forceRenderingOff = !show;
        }
    }

    public bool ShowsNear(IslandPlan plan) => built.TryGetValue(Key(plan), out var b) && b.root != null && b.parts != null && b.shown;

    void LodsFollowTheView()
    {
        var cam = Camera.main;
        if (cam == null || Mathf.Abs(cam.fieldOfView - lodsFor) < LodsFollowWithin) return;
        lodsFor = cam.fieldOfView;
        foreach (var b in built.Values)
            if (b.lods != null)
                foreach (var l in b.lods)
                    if (l.group != null) l.Set(lodsFor);
    }

    void Grass()
    {
        double now = GameClock.Now;
        var (b0, b1, b2, b3) = GrassPlan.Bands(now);
        Shader.SetGlobalVector(GrassBandsId, new Vector4(b0, b1, b2, b3));
        Shader.SetGlobalVector(GrassSwayId, new Vector4(GrassPlan.Flutter(now), GrassPlan.Tall, GrassPlan.FadeFrom, GrassPlan.Reach));
        var sway = SwayPlan.At(now, Sea.Instance != null ? Sea.Instance.weather.WindSpeed : 0f);
        Shader.SetGlobalVector(SwayBendId, sway.Bend);
        Shader.SetGlobalVector(SwayFlapId, sway.Flap);
        Shader.SetGlobalVector(SwayPhaseId, sway.Phases);
        var eye = Camera.main;
        if (grass == null || eye == null) return;
        foreach (var b in built.Values)
            if (b.root != null && b.grass != null) b.grass.Draw(grass, eye, b.root.transform.localToWorldMatrix);
    }

    /// <summary>The ground's height (world y) at a point, of whichever island's ground it is on; the deep sea elsewhere.</summary>
    public float HeightAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half) return b.plan.Height(xz);
        }
        return -100f;
    }

    public Renderer GroundPartAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half && b.ground != null) return b.ground;
        }
        return null;
    }

    public IslandPlan PlanAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            var d = xz - b.plan.centre;
            if (Mathf.Abs(d.x) < b.plan.half && Mathf.Abs(d.y) < b.plan.half) return b.plan;
        }
        return null;
    }

    public bool IsRock(Collider c)
    {
        if (c == null) return false;
        foreach (var b in built.Values)
            if (b.rockCollider == c) return true;
        return false;
    }

    public bool IsGround(Collider c)
    {
        if (c == null) return false;
        foreach (var b in built.Values)
            if (b.collider == c) return true;
        return false;
    }

    public SurfBed BedAt(Vector2 xz)
    {
        foreach (var b in built.Values)
        {
            if (!b.bed.present) continue;
            var d = xz - b.plan.centre;
            float side = b.bed.n * b.bed.step * 0.5f;
            if (Mathf.Abs(d.x) < side && Mathf.Abs(d.y) < side) return b.bed;
        }
        return default;
    }

    /// <summary>The plans of the islands built or being built now.</summary>
    public IEnumerable<IslandPlan> Plans
    {
        get
        {
            foreach (var b in built.Values) yield return b.plan;
        }
    }

    /// <summary>Whether every island near the view is built, collider and all.</summary>
    public bool Ready
    {
        get
        {
            foreach (var b in built.Values)
                if (b.root == null || b.collider == null || (b.rocks != null && b.rockCollider == null) || b.later != null) return false;
            return true;
        }
    }

    // Which islands should be here, and the next step of each one's building. `atOnce`: wait for the
    // work (out of Play mode, where nothing ticks to pick it up later).
    void Look(bool atOnce)
    {
        Eyes(eyes);
        foreach (var at in eyes)
        {
            IslandPlan.Near(seed, at, Reach.BuildWithin, near);
            foreach (var plan in near)
            {
                long key = Key(plan);
                if (built.ContainsKey(key)) continue;
                var p = plan;
                int worldSeed = seed;
                built[key] = new Built { plan = p, making = Task.Run(() => Make(p, worldSeed)) };
            }
        }
        gone.Clear();
        foreach (var pair in built)
        {
            var b = pair.Value;
            float away = float.MaxValue;
            foreach (var at in eyes) away = Mathf.Min(away, (b.plan.centre - at).magnitude - b.plan.half);
            if (away > Reach.DropBeyond)
            {
                gone.Add(pair.Key);
                continue;
            }
            if (b.root == null)
            {
                if (atOnce) b.making.Wait();
                if (b.making.IsFaulted) Debug.LogException(b.making.Exception);
                if (b.making.IsCompleted && !b.making.IsFaulted) Raise(b, atOnce);
            }
            else if (b.collider == null && b.baking != null && b.baking.IsCompleted)
            {
                b.collider = b.root.transform.GetChild(0).gameObject.AddComponent<MeshCollider>();
                b.collider.sharedMesh = b.mesh;
                if (b.rocks != null) b.rockCollider = RockCollider(b);
            }
        }
        foreach (long key in gone)
        {
            Drop(built[key]);
            built.Remove(key);
        }
        BedFor(eyes[0]);
    }

    void BedFor(Vector2 at)
    {
        Built nearest = null;
        float nearestAt = float.MaxValue;
        foreach (var b in built.Values)
        {
            float away = (b.plan.centre - at).magnitude - b.plan.half;
            if (b.map != null && away < nearestAt)
            {
                nearestAt = away;
                nearest = b;
            }
        }
        if (nearest != null)
        {
            Shader.SetGlobalTexture(BedId, nearest.map);
            Shader.SetGlobalTexture(ShoreWayId, nearest.ways);
            Shader.SetGlobalVector(BedRectId, nearest.mapRect);
        }
        else Shader.SetGlobalVector(BedRectId, Vector4.zero);
    }

    void DrawnFor(ScriptableRenderContext context, Camera cam)
    {
        if (Application.isPlaying || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)) return;
        BedFor(new Vector2(cam.transform.position.x, cam.transform.position.z));
    }

    readonly List<Vector2> eyes = new();

    public static void Eyes(List<Vector2> into)
    {
        into.Clear();
        var main = Camera.main;
        if (Application.isPlaying || main != null) into.Add(main != null ? new Vector2(main.transform.position.x, main.transform.position.z) : Vector2.zero);
#if UNITY_EDITOR
        var scene = UnityEditor.SceneView.lastActiveSceneView;
        if (!Application.isPlaying && scene != null && scene.camera != null) into.Add(new Vector2(scene.camera.transform.position.x, scene.camera.transform.position.z));
#endif
        if (into.Count == 0) into.Add(Vector2.zero);
    }

    // An island's ground and palms, as numbers (any thread): a grid of heights fine enough for its rocks,
    // the same grid at a quarter of the fineness for far off, and where the palms stand.
    public static int GridPoints(IslandPlan plan, out float step) => plan.GridPoints(out step);

    public static IslandRocks.Made RocksOf(IslandPlan plan, int worldSeed, out float[] heights, out int n, out float step)
    {
        var g = Make(plan, worldSeed);
        heights = g.heights;
        n = g.n;
        step = g.step;
        return g.rocks;
    }

    static Ground Make(IslandPlan plan, int worldSeed)
    {
        int n = GridPoints(plan, out float step);
        var g = new Ground { n = n, step = step, heights = new float[n * n], verts = new Vector3[n * n], normals = new Vector3[n * n], colors = new Color[n * n] };
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                g.heights[j * n + i] = h;
                g.verts[j * n + i] = new Vector3(local.x, h, local.y);
                g.colors[j * n + i] = new Color(coral, rock, 0f, 1f);
            }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                float dx = (g.heights[j * n + r] - g.heights[j * n + l]) / ((r - l) * step), dz = (g.heights[u * n + i] - g.heights[d * n + i]) / ((u - d) * step);
                g.normals[j * n + i] = new Vector3(-dx, 1f, -dz).normalized;
            }
        (g.shore, g.shoreWays) = ShoreField.Make(g.heights, n, step, plan.reefAt > 0f);
        g.tris = Grid(n);
        g.layers = GroundLayers.Make(g.heights, n, step, plan.half, GroundLayers.WeatherFrom(worldSeed), plan.seed);
        // The far copy: every fourth point.
        int m = (n - 1) / 4 + 1;
        g.farVerts = new Vector3[m * m];
        g.farNormals = new Vector3[m * m];
        g.farColors = new Color[m * m];
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                int from = j * 4 * n + i * 4;
                g.farVerts[j * m + i] = g.verts[from];
                g.farNormals[j * m + i] = g.normals[from];
                g.farColors[j * m + i] = g.colors[from];
            }
        g.farTris = Grid(m);

        g.palms = PalmGroves.Place(plan, worldSeed);
        g.flax = Flax.Stands(plan);
        var clearOf = new List<Vector2>();
        foreach (var p in g.palms) clearOf.Add(p.Foot);
        g.shade = PalmPlan.Map(PalmGroves.Shade(g.palms));
        if (plan.tall != null)
        {
            g.trees = ForestTrees.Place(plan);
            g.laid = ForestStand.Lay(plan, g.trees);
            ForestStand.Prepare();
            g.shade = PalmPlan.Map(ForestStand.Shade(g.trees));
            foreach (var tree in g.trees) if (!ForestTrees.Low(tree.kind)) clearOf.Add(new Vector2(tree.foot.x, tree.foot.z));
        }
        foreach (var f in g.flax) clearOf.Add(new Vector2(f.x, f.z) - plan.centre);
        g.rocks = IslandRocks.Build(plan, g.heights, n, step, clearOf);
        if (plan.tall == null)
        {
            g.fallen = FallenPalms.Place(plan, g.palms, g.heights, n, step);
            var stems = new List<Vector2>(clearOf);
            foreach (var f in g.fallen) stems.Add(f.Middle);
            g.beach = BeachPlants.Build(plan, g.heights, n, step, stems);
            var rounds = new List<InlandPlants.Round>();
            foreach (var f in g.fallen)
                for (int k = -2; k <= 2; k++) rounds.Add(new InlandPlants.Round { at = f.Middle + f.Way * (f.length * 0.25f * k), reach = f.length * 0.15f });
            g.inland = InlandPlants.Build(plan, g.heights, n, step, g.layers, PalmGroves.Shade(g.palms), g.beach, rounds);
            PlantStand.Prepare();
            g.inland.AddRange(FallenPalms.Ferns(plan, g.palms, g.fallen, g.heights, n, step));
        }
        if (plan.path != null) Worn(plan, g);
        return g;
    }

    static void Worn(IslandPlan plan, Ground g)
    {
        var path = plan.path;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();
        float Height(Vector2 local) => IslandRocks.GroundAt(g.heights, g.n, g.step, plan.half, local);
        Vector3 NormalAt(Vector2 local)
        {
            float d = g.step;
            float dx = (Height(local + new Vector2(d, 0f)) - Height(local - new Vector2(d, 0f))) / (2f * d);
            float dz = (Height(local + new Vector2(0f, d)) - Height(local - new Vector2(0f, d))) / (2f * d);
            return new Vector3(-dx, 1f, -dz).normalized;
        }
        float[] across = { -1f, -0.55f, 0f, 0.55f, 1f };
        float[] wear = { 0f, 0.85f, 1f, 0.85f, 0f };
        int rows = 0;
        for (int i = 0; i + 1 < path.points.Count; i++)
            for (int half = 0; half < 2; half++)
            {
                if (half == 1 && i + 2 < path.points.Count) continue;
                var a = path.points[i];
                var b = path.points[i + 1];
                var at = half == 0 ? a : b;
                var side = path.Side(half == 0 ? i : i + 1);
                float wide = HillPath.Worn * (0.8f + 0.45f * (IslandPlan.Noise(new Vector2(at.x, at.z) * 0.21f) + 0.5f));
                for (int j = 0; j < across.Length; j++)
                {
                    var local = new Vector2(at.x, at.z) + side * (across[j] * wide) - plan.centre;
                    verts.Add(new Vector3(local.x, Height(local) + HillPath.Tread, local.y));
                    normals.Add(NormalAt(local));
                    colors.Add(new Color(0f, 0f, wear[j], 1f));
                }
                rows++;
            }
        int w = across.Length;
        for (int r = 0; r + 1 < rows; r++)
            for (int j = 0; j + 1 < w; j++)
            {
                int q = r * w + j;
                tris.Add(q); tris.Add(q + 1); tris.Add(q + w);
                tris.Add(q + 1); tris.Add(q + w + 1); tris.Add(q + w);
            }
        const int fan = 28;
        var middle = path.Top - plan.centre;
        int centre = verts.Count;
        verts.Add(new Vector3(middle.x, Height(middle) + HillPath.Tread, middle.y));
        normals.Add(NormalAt(middle));
        colors.Add(new Color(0f, 0f, 0.9f, 1f));
        for (int k = 0; k < fan; k++)
        {
            float a = k * Mathf.PI * 2f / fan;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (int ring = 1; ring <= 2; ring++)
            {
                float r = HillPath.Pad * (ring == 1 ? 0.55f : 0.85f) * (0.85f + 0.3f * (IslandPlan.Noise(way * 2.3f + new Vector2(17f, 5f)) + 0.5f));
                var local = middle + way * r;
                verts.Add(new Vector3(local.x, Height(local) + HillPath.Tread, local.y));
                normals.Add(NormalAt(local));
                colors.Add(new Color(0f, 0f, ring == 1 ? 0.75f : 0f, 1f));
            }
        }
        for (int k = 0; k < fan; k++)
        {
            int inner = centre + 1 + k * 2, outer = inner + 1;
            int nextInner = centre + 1 + (k + 1) % fan * 2, nextOuter = nextInner + 1;
            tris.Add(centre); tris.Add(nextInner); tris.Add(inner);
            tris.Add(inner); tris.Add(nextInner); tris.Add(outer);
            tris.Add(outer); tris.Add(nextInner); tris.Add(nextOuter);
        }
        g.pathVerts = verts.ToArray();
        g.pathNormals = normals.ToArray();
        g.pathColors = colors.ToArray();
        g.pathTris = tris.ToArray();
    }

    static int[] Grid(int n)
    {
        var tris = new int[(n - 1) * (n - 1) * 6];
        int t = 0;
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        return tris;
    }

    static void Colour(MaterialPropertyBlock block, GroundPalette palette, bool ground)
    {
        block.SetColor(GrassId, palette.grass);
        block.SetColor(LushId, palette.lush);
        block.SetColor(DryId, palette.dry);
        block.SetColor(EarthId, palette.earth);
        if (!ground)
        {
            block.SetVector(GrassLookId, new Vector4(palette.grassTall, palette.grassCover, 0f, 0f));
            return;
        }
        block.SetColor(SandId, palette.sand);
        block.SetColor(RockId, palette.rock);
        block.SetColor(WornId, palette.worn);
        block.SetFloat(WetId, palette.wet);
        block.SetFloat(ColumnsId, palette.columns);
    }

    // The island into the scene: its ground near and far, its palms, its depth map; its collider when baked.
    void Raise(Built b, bool atOnce)
    {
        var g = b.making.Result;
        var plan = b.plan;
        b.root = new GameObject($"Island ({plan.kind})") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        b.root.transform.SetParent(transform, false);
        b.root.transform.position = new Vector3(plan.centre.x, 0f, plan.centre.y);

        b.mesh = MakeMesh("Island", g.verts, g.normals, g.colors, g.tris);
        b.far = MakeMesh("Island, far", g.farVerts, g.farNormals, g.farColors, g.farTris);
        var ground = Part(b.root.transform, "Ground", b.mesh, material);
        b.ground = ground;
        var farGround = Part(b.root.transform, "Ground, far", b.far, material);
        var nearParts = new List<Renderer> { ground };
        var farParts = new List<Renderer> { farGround };
        if (g.rocks.rocks.Count > 0)
        {
            b.rocks = MakeMesh("Rocks", g.rocks.verts, g.rocks.normals, g.rocks.colors, g.rocks.tris);
            nearParts.Add(Part(b.root.transform, "Rocks", b.rocks, material));
            if (g.rocks.farVerts.Length > 0)
            {
                b.rocksFar = MakeMesh("Rocks, far", g.rocks.farVerts, g.rocks.farNormals, g.rocks.farColors, g.rocks.farTris);
                farParts.Add(Part(b.root.transform, "Rocks, far", b.rocksFar, material));
            }
        }
        if (g.pathVerts != null)
        {
            b.path = MakeMesh("Hill path", g.pathVerts, g.pathNormals, g.pathColors, g.pathTris);
            var worn = Part(b.root.transform, "Hill path", b.path, material);
            worn.shadowCastingMode = ShadowCastingMode.Off;
            nearParts.Add(worn);
        }
        var shading = new MaterialPropertyBlock();
        var palette = GroundPalette.OwnColours(plan.kind) ? GroundPalette.For(plan.kind) : null;
        if (palette != null) Colour(shading, palette, true);
        b.layers = new Texture2D(g.layers.width, g.layers.height, TextureFormat.RGBA32, false, true)
        {
            name = "Ground's layers", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        b.layers.SetPixelData(g.layers.rgba, 0);
        b.layers.Apply(false, true);
        shading.SetTexture(LayersId, b.layers);
        shading.SetVector(LayersRectId, new Vector4(g.layers.corner.x, g.layers.corner.y, g.layers.Per.x, g.layers.Per.y));
        if (g.shade != null)
        {
            b.shade = new Texture2D(g.shade.width, g.shade.height, TextureFormat.RG16, false, true)
            {
                name = "Palm shade", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };
            b.shade.SetPixelData(g.shade.rg, 0);
            b.shade.Apply(false, true);
            shading.SetTexture(PalmShadeId, b.shade);
            shading.SetVector(PalmShadeRectId, new Vector4(g.shade.corner.x, g.shade.corner.y, g.shade.Per.x, g.shade.Per.y));
        }
        foreach (var part in nearParts) part.SetPropertyBlock(shading);
        var layersMap = b.layers;
        var layersRect = new Vector4(g.layers.corner.x, g.layers.corner.y, g.layers.Per.x, g.layers.Per.y);
        var shadeMap = b.shade;
        var shadeRect = g.shade != null ? new Vector4(g.shade.corner.x, g.shade.corner.y, g.shade.Per.x, g.shade.Per.y) : Vector4.zero;
        b.grass = new GrassShells(plan, g.verts, g.normals, g.colors, g.n, g.step, block =>
        {
            block.SetTexture(LayersId, layersMap);
            block.SetVector(LayersRectId, layersRect);
            if (shadeMap != null) block.SetTexture(PalmShadeId, shadeMap);
            block.SetVector(PalmShadeRectId, shadeRect);
            if (palette != null) Colour(block, palette, false);
        });
        foreach (var part in farParts) part.SetPropertyBlock(shading);
        b.lods = new List<Lods>();
        var lod = b.root.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(1f, nearParts.ToArray()), new LOD(0.5f, farParts.ToArray()) });
        lod.RecalculateBounds();
        Keep(b, new Lods { group = lod, near = nearParts.ToArray(), far = farParts.ToArray(), size = lod.size, nearTo = Reach.GroundNear, farTo = plan.tall != null ? float.MaxValue : Reach.NearDrawnTo });
        if (g.trees != null)
        {
            b.stand = new ForestStand(g.laid ?? ForestStand.Lay(plan, g.trees), forestTree);
        }

        // The depths, a texel a point of the grid.
        b.map = new Texture2D(g.n, g.n, TextureFormat.RGBAFloat, false, true)
        {
            name = "Sea bed", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        b.map.SetPixelData(g.shore, 0);
        b.map.Apply(false, true);
        b.ways = new Texture2D(g.n, g.n, TextureFormat.RGBAFloat, false, true)
        {
            name = "Sea shore's way", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        b.ways.SetPixelData(g.shoreWays, 0);
        b.ways.Apply(false, true);
        float side = g.n * g.step;
        b.mapRect = new Vector4(plan.centre.x - side * 0.5f, plan.centre.y - side * 0.5f, 1f / side, 1f);
        b.bed = new SurfBed
        {
            cells = new NativeArray<Unity.Mathematics.float4>(g.shore, Allocator.Persistent), ways = new NativeArray<Unity.Mathematics.float4>(g.shoreWays, Allocator.Persistent), n = g.n, step = g.step,
            corner = new Unity.Mathematics.float2(b.mapRect.x, b.mapRect.y), present = true,
        };

        if (g.beach != null && g.inland != null && g.fallen != null)
        {
            if (forestTree != null) b.plants = new PlantStand(plan, g.beach, g.inland, g.fallen, forestTree);
            InlandPlants.Keep(new InlandPlants.Stand(plan, g.inland));
            var logs = new GameObject("Fallen palms") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            logs.transform.SetParent(b.root.transform, false);
            foreach (var f in g.fallen)
            {
                var log = new GameObject("Fallen palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
                log.transform.SetParent(logs.transform, false);
                log.transform.SetPositionAndRotation(new Vector3(plan.centre.x, 0f, plan.centre.y) + f.middle, Quaternion.LookRotation(f.way, Vector3.up));
                var c = log.AddComponent<CapsuleCollider>();
                c.direction = 2;
                c.radius = f.across * 0.5f;
                c.height = f.length;
            }
        }

        if (palmLeaf != null && g.flax != null)
        {
            long key = Flax.Island(plan);
            for (int i = 0; i < g.flax.Count; i++) FlaxStand.Make(b.root.transform, key, i, g.flax[i], palmLeaf);
        }

        b.parts = b.root.GetComponentsInChildren<Renderer>();
        b.later = Later(b, g);
        if (atOnce)
        {
            while (b.later.MoveNext()) { }
            b.later = null;
        }

        // The collider: baked on another thread, so a quarter of a million triangles don't stop the game.
        if (atOnce)
        {
            b.collider = ground.gameObject.AddComponent<MeshCollider>();
            b.collider.sharedMesh = b.mesh;
            if (b.rocks != null) b.rockCollider = RockCollider(b);
        }
        else
        {
            var id = b.mesh.GetEntityId();
            var rocksId = b.rocks != null ? b.rocks.GetEntityId() : default;
            bool anyRocks = b.rocks != null;
            b.baking = Task.Run(() =>
            {
                Physics.BakeMesh(id, false);
                if (anyRocks) Physics.BakeMesh(rocksId, false);
            });
        }
    }

    IEnumerator Later(Built b, Ground g)
    {
        var plan = b.plan;
        if (g.trees != null)
            foreach (var _ in ForestStand.Trunks(b.root.transform, plan, g.trees, TrunksAFrame)) yield return null;
        if (palmTrunk != null && palmLeaf != null && g.palms.Count > 0)
        {
            if (palmShapes == null)
            {
                palmShapes = new Mesh[PalmPlan.Shapes];
                palmFarShapes = new Mesh[PalmPlan.Shapes];
                for (int i = 0; i < PalmPlan.Shapes; i++)
                {
                    palmShapes[i] = PalmShape.Build(PalmPlan.Seed(seed, i), PalmPlan.Height(i), true);
                    palmFarShapes[i] = PalmShape.Build(PalmPlan.Seed(seed, i), PalmPlan.Height(i), false);
                }
            }
            var materials = new[] { palmTrunk, palmFrond != null ? palmFrond : palmLeaf };
            int made = 0;
            foreach (var p in g.palms)
            {
                var palm = new GameObject("Palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
                palm.transform.SetParent(b.root.transform, false);
                palm.transform.localPosition = p.at;
                palm.transform.localRotation = Quaternion.Euler(0f, p.turn, 0f);
                palm.transform.localScale = Vector3.one * p.size;
                var full = Part(palm.transform, "Near", palmShapes[p.shape], null);
                var simple = Part(palm.transform, "Far", palmFarShapes[p.shape], null);
                full.sharedMaterials = materials;
                simple.sharedMaterials = materials;
                var group = palm.AddComponent<LODGroup>();
                group.SetLODs(new[] { new LOD(1f, new Renderer[] { full }), new LOD(0.5f, new Renderer[] { simple }) });
                group.RecalculateBounds();
                Keep(b, new Lods { group = group, near = new Renderer[] { full }, far = new Renderer[] { simple }, size = group.size * p.size, nearTo = Reach.PalmNear, farTo = Reach.PalmsSimpleTo });
                full.forceRenderingOff = simple.forceRenderingOff = !b.shown;
                if (++made % PalmsAFrame == 0) yield return null;
            }
        }

        b.parts = b.root.GetComponentsInChildren<Renderer>();
        foreach (var part in b.parts)
            if (part != null) part.forceRenderingOff = !b.shown;
    }

    static MeshCollider RockCollider(Built b)
    {
        var collider = b.root.transform.Find("Rocks").gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = b.rocks;
        return collider;
    }

    void Keep(Built b, Lods l)
    {
        b.lods.Add(l);
        l.Set(lodsFor);
    }

    static Mesh MakeMesh(string name, Vector3[] verts, Vector3[] normals, Color[] colors, int[] tris)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.vertices = verts;
        mesh.normals = normals;
        mesh.colors = colors;
        mesh.triangles = tris;
        mesh.RecalculateBounds();
        return mesh;
    }

    static MeshRenderer Part(Transform parent, string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var draw = go.AddComponent<MeshRenderer>();
        draw.sharedMaterial = material;
        return draw;
    }

    static void Drop(Built b)
    {
        foreach (var o in new Object[] { b.root, b.mesh, b.far, b.rocks, b.rocksFar, b.path, b.map, b.ways, b.shade, b.layers })
            if (o != null)
            {
                if (Application.isPlaying) Destroy(o);
                else DestroyImmediate(o);
            }
        b.root = null;
        b.later = null;
        b.grass?.Release();
        b.stand?.Release();
        b.stand = null;
        b.plants?.Release();
        b.plants = null;
        if (b.plan != null) InlandPlants.Drop(b.plan);
        b.grass = null;
        if (b.bed.cells.IsCreated) b.bed.cells.Dispose();
        if (b.bed.ways.IsCreated) b.bed.ways.Dispose();
        b.bed = default;
    }

    // A fixed number in [0, 1) from a seed and an index (no randomness, D2).
    public static float Unit(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
