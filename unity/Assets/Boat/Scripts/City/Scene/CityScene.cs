using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The city's own scene (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first"): one great city on its island and the sea round it, with the game's own sky, sea, islands, boats and player, and no other island, no village and no start. On waking it has the game (its faces, CityFaces: T114, the scene an assembly of its own that names none of the game's classes) hand the islands' plan only the city's island on its seed (Seed, the city of bone on seed 13: the core's CityPlanTests' own); first the raft is put just off the island with the player aboard (OffshoreOff past its reach), as the island maker makes only what lies near the view; once its plan is made (asked for each frame until it is) it puts the raft alongside the quay's end and stands the player (CityFaces.Crew) at the quay's middle facing the city, so the island is raised round them; once raised it lays the city from its plan a few streets and plots a frame (CityPaving: streets, squares and the quay; CityBlocks and CityHouses: every building a plain shape, every main and side street's name signs; how much of the buildings lies on a street counted on a worker, OnStreets) and stands the player on the quay again, the quay now under them (Ready says so to anyone listening); and the try-works smoke from its chimney's sooted top (Smoke, C53: the guide's "black smoke leaning off the tail end where the try-works boil", what the city shows from the sea; since C54 grey-brown and thin at the chimney, spreading, paling and fading as it rises and leaning downwind, as a black column read as a mass over the street), in the village fire's smoke shader, leaning downwind. Started by -city (CityStart) or the Debug page's row; another city by -city-at <theme>:<seed> (or BOAT_CITY_AT in the Editor's environment, C61: the inn's evening where it has company). Since C68 its laying stands apart from the scene's start: in the sailing world a CityScene is laid by CitiesInWorld round a great city's island once it is raised (InTheWorld, handed that island's face: nothing seeded or installed, no boat moved or left out, the player never stood), Ready said once it is laid, and let go with its island (LetGo: every mesh it made destroyed, then its object); the scene's start (offshore, alongside, on the quay) runs only in its own scene. -city-weigh logs its meshes and the game's memory as it is laid (CITY WEIGHED, CityWeighed). Alone in its own scene, the scene stands shifted from the world round its city (F38: World.ShiftTo by ShiftFor, the city's middle to the whole kilometre, set as the city is found and undone as the scene goes; not with -city-unshifted or BOAT_CITY_UNSHIFTED=1, the measures' before), so nothing near the eye holds a number of 100 km; its Centre is the city's middle in the scene.
[DefaultExecutionOrder(-900)]
public class CityScene : MonoBehaviour
{
    public const int Seed = 13;
    public const float OffshoreOff = 150f, ReadyAfter = 0.5f, FrameLong = 16.6f, LineWithin = 0.05f, HitchOver = 33f;
    public const int HitchesKept = 200;
    public const float ShiftStep = 1000f;
    public const string UnshiftedFlag = "-city-unshifted", UnshiftedVariable = "BOAT_CITY_UNSHIFTED";
    public const string SceneName = "City";
    public static string Theme => WorldSites.GameSeedsNearestCity;

    public static CityScene Instance { get; private set; }

    public ICityIslands Isles { get; private set; }
    public bool InWorld { get; private set; }
    public float RaisedAt { get; private set; } = -1f;
    public float LaidAt { get; private set; } = -1f;
    public float LaidAfterRaised => LaidAt >= 0f && RaisedAt >= 0f ? LaidAt - RaisedAt : -1f;
    public double LaidAfterRaisedReally { get; private set; } = -1.0;
    double sinceRaised;

    public static System.Action<CityScene> Ready;

    public string theme = Theme;
    public int seed = Seed;
    public Material letters;
    public Shader smoke;
    public Shader fade;
    public Shader doorwayDark;
    public Shader windows;
    public Shader farLights;
    public Material glow;

    public CityPlan Plan { get; private set; }
    public Vector2 Centre { get; private set; }
    public bool Laid { get; private set; }
    public int CopiesLetGo { get; private set; }

    public const double LetGoMsAFrame = 1.0;
    MeshCopies.Letting letting;

    void LetCopiesGo()
    {
        if (letting == null) return;
        letting.Step(Quickly ? double.MaxValue : LetGoMsAFrame);
        CopiesLetGo = letting.Let;
        if (letting.Done) letting = null;
    }
    public bool Placed { get; private set; }
    public bool Arrived { get; private set; }
    public CityPaving Paving { get; private set; }
    public int LaidFrames { get; private set; }
    public CityBlocks Blocks { get; private set; }
    public int SignsLaid { get; private set; }
    public string Waterfront { get; private set; } = "";
    public System.Threading.Tasks.Task<float> OnStreets { get; private set; }

    bool begun, laying, offshore;
    float reach;
    long[] costSince = new long[0];
    int lastCollections;

    public float SlowestArrivingMs { get; private set; }
    public float SlowestSinceMs { get; private set; }
    public string SlowestArriving { get; private set; } = "";
    public string SlowestSince { get; private set; } = "";
    public int FramesOver { get; private set; }
    public readonly List<string> Hitches = new();
    Transform root;

    public const string AskedFlag = "-city-at", AskedVariable = "BOAT_CITY_AT", WeighFlag = "-city-weigh", HeapFlag = "-city-heap";

    public static bool Weighs => CommandLine.Has(WeighFlag);

    public static bool WeighsHeap => CommandLine.Has(HeapFlag);

    string heapAt;

    public static void Asked(string[] args, string variable, ref string theme, ref int seed)
    {
        int i = System.Array.IndexOf(args, AskedFlag);
        string at = i >= 0 && i + 1 < args.Length ? args[i + 1] : variable;
        if (string.IsNullOrEmpty(at)) return;
        var parts = at.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[1], out int asked)) return;
        theme = parts[0];
        seed = asked;
    }

    public void InTheWorld(ICityIslands island)
    {
        Isles = island;
        InWorld = true;
    }

    void Awake()
    {
        Instance = this;
        if (!InWorld)
        {
            Asked(CommandLine.Given, System.Environment.GetEnvironmentVariable(AskedVariable), ref theme, ref seed);
            Isles = CityFaces.Islands;
            CityHouses.WarmLetters();
            KitDrawn.WarmLooks();
        }
        if (Isles == null || !Isles.Begin(seed, theme, out var centre, out reach))
        {
            Debug.LogWarning("CITY no " + theme + " city on seed " + seed);
            return;
        }
        begun = true;
        if (!InWorld && !CommandLine.Has(UnshiftedFlag) && System.Environment.GetEnvironmentVariable(UnshiftedVariable) != "1")
        {
            global::World.ShiftTo(ShiftFor(centre));
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the scene stands shifted from the world by ({0:0}, {1:0}), its city's middle at ({2:0}, {3:0}) in it", global::World.By.x, global::World.By.y, centre.x - global::World.By.x, centre.y - global::World.By.y));
        }
        Centre = global::World.InScene(centre);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, InWorld ? "CITY the city of {0} on seed {1}: its island at ({2:0}, {3:0}) raised in the sailing world" : "CITY the city of {0} on seed {1}: its island at ({2:0}, {3:0}), the only island", theme, seed, Centre.x, Centre.y));
    }

    void OnDestroy()
    {
        if (Sounds.LandBetween == LandBetween) Sounds.LandBetween = null;
        if (Instance != this) return;
        Instance = null;
        if (begun) Isles?.End();
        if (begun && !InWorld) global::World.ShiftTo(Vector2.zero);
    }

    void Update()
    {
        using var cost = Cost.Of("CityScene.Update");
        Watch();
        KitLevels.FollowTheView();
        LetCopiesGo();
        if (!begun) return;
        if (!InWorld && !offshore && GameClock.Time > ReadyAfter)
        {
            offshore = true;
            CityFaces.Boats?.LayRaft(World(new Vector3(0f, 0f, reach + OffshoreOff)), Quaternion.LookRotation(Vector3.back));
            Arrive();
            return;
        }
        if (Plan == null)
        {
            var plan = Isles.PlanOf();
            if (plan == null) return;
            Plan = plan;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0}'s plan: {1} streets, {2} plots, {3} squares ({8} areas), the quay from ({4:0}, {5:0}) to ({6:0}, {7:0}); {9}", Plan.name, Plan.streets.Count, Plan.plots.Count, Plan.areas.FindAll(CityPaving.Paved).Count, Plan.quay.x, Plan.quay.y, Plan.quayEnd.x, Plan.quayEnd.y, Plan.areas.Count, SlipSaid()));
            if (!InWorld) Place();
            return;
        }
        if (!Isles.Made) return;
        if (!laying)
        {
            laying = true;
            StartCoroutine(Lay());
        }
        if (RaisedAt < 0f && Isles.Raised)
        {
            RaisedAt = GameClock.Time;
            if (Weighs) Debug.Log("CITY WEIGHED before laying: " + CityWeighed.Memory());
        }
        if (Laid && !Arrived)
        {
            Debug.Log("CITY the slowest frame arriving: " + SlowestArriving + "; frames over 16.6 ms so far " + FramesOver);
            Arrived = true;
            Sounds.LandBetween = LandBetween;
            if (InWorld) Ready?.Invoke(this);
            else Arrive();
        }
    }

    public string Phase => Plan == null ? "waiting for its plan" : RaisedAt < 0f ? "raising its island" : !Laid ? "laying its streets" : "arrived";

    void Watch()
    {
        if (WeighsHeap && heapAt != Phase)
        {
            heapAt = Phase;
            Debug.Log("CITY HEAP " + heapAt + ": " + CityWeighed.Heap());
        }
        float ms = GameClock.FrameTookSeconds * 1000f;
        if (RaisedAt >= 0f && !Laid) sinceRaised += GameClock.FrameTookSeconds;
        string parts = Cost.InAFrame(ref costSince, 3, 1.0, true);
        int gc = System.GC.CollectionCount(0);
        int collected = gc - lastCollections;
        lastCollections = gc;
        if (GameClock.Time < ReadyAfter) return;
        if (ms > FrameLong) FramesOver++;
        if (ms > HitchOver && Hitches.Count < HitchesKept)
        {
            Hitches.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0} ms at {1:0.0} s {2} ({3}){4}", ms, GameClock.Time, Phase, parts, collected > 0 ? " gc " + collected : ""));
            Debug.Log("CITY HITCH " + Hitches[Hitches.Count - 1]);
        }
        string said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} ms {1} at {2:0.0} s ({3})", ms, Phase, GameClock.Time, parts);
        if (!Arrived && ms > SlowestArrivingMs)
        {
            SlowestArrivingMs = ms;
            SlowestArriving = said;
        }
        else if (Arrived && ms > SlowestSinceMs)
        {
            SlowestSinceMs = ms;
            SlowestSince = said;
        }
    }

    public float Line => (Plan.reach > float.NegativeInfinity ? Plan.reach : CityFaces.SeaLevel) + CityShore.Margin - LineWithin;

    public float GroundLocal(Vector2 local)
    {
        var isles = Isles;
        if (isles == null || !isles.Made) return 0f;
        float h = isles.Height(local + Centre);
        var shape = isles.Shape;
        return shape != null ? Mathf.Max(h, shape.banks.Masonry(local)) : h;
    }

    public const float LandOver = 0.5f;

    public float LandBetween(Vector3 ear, Vector3 from)
    {
        var a = new Vector2(ear.x - Centre.x, ear.z - Centre.y);
        var b = new Vector2(from.x - Centre.x, from.z - Centre.y);
        float length = (b - a).magnitude, land = 0f, sea = CityFaces.SeaLevel + LandOver;
        int steps = Mathf.Max(1, Mathf.CeilToInt(length / Sounds.ShelterStep));
        for (int i = 0; i < steps; i++)
            if (GroundLocal(Vector2.Lerp(a, b, (i + 0.5f) / steps)) > sea) land += length / steps;
        return land;
    }

    public static Vector2 ShiftFor(Vector2 centre) => new Vector2(Mathf.Round(centre.x / ShiftStep) * ShiftStep, Mathf.Round(centre.y / ShiftStep) * ShiftStep);

    public Vector3 World(Vector3 local) => new Vector3(local.x + Centre.x, local.y, local.z + Centre.y);

    public const string LayStreets = "CityScene.Lay streets", LayGround = "CityScene.Lay ground drawn", LayQuay = "CityScene.Lay quay", LayPlots = "CityScene.Lay plots", LayFronts = "CityScene.Lay market, paths and fronts", LayBuildings = "CityScene.Lay buildings drawn", LaySigns = "CityScene.Lay signs", LayFurniture = "CityScene.Lay furniture, lamps and smoke", LayPeople = "CityScene.Lay people begun";

    Cost.Scope step;
    bool stepping;

    void Step(string part)
    {
        Stepped();
        step = Cost.Of(part);
        stepping = true;
    }

    void Stepped()
    {
        if (stepping) step.Dispose();
        stepping = false;
    }

    public const string LaySums = "CityScene.Lay sums on a worker", LayColliders = "CityScene.Lay colliders baked", LaySaid = "CityScene.Lay said", LayLetting = "CityScene.Lay copies to let go";
    public const float BudgetMs = 4f, LoadingBudgetMs = 50f;
    public const int CollidersAFrame = 8;
    public const int BlocksAJob = 16;

    public int SumFrames { get; private set; }
    public float SumSeconds { get; private set; }
    public int MadeFrames { get; private set; }
    public float MadeSeconds { get; private set; }
    public int Jobs { get; private set; }
    public float LongestJob { get; private set; }
    public string LongestJobWas { get; private set; } = "";
    public float Budget => (Quickly ? LoadingBudgetMs : BudgetMs) / 1000f;
    public bool Quickly { get; set; }

    readonly struct Job
    {
        public readonly int phase, order;
        public readonly float far;
        public readonly string part, what;
        public readonly System.Action make;

        public Job(int phase, int order, float far, string part, System.Action make, string what)
        {
            this.phase = phase;
            this.order = order;
            this.far = far;
            this.part = part;
            this.make = make;
            this.what = what;
        }
    }

    readonly List<Job> jobs = new();
    readonly List<(MeshCollider collider, Mesh mesh, System.Threading.Tasks.Task baked)> baking = new();

    public const MeshColliderCookingOptions Cooking = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.WeldColocatedVertices | MeshColliderCookingOptions.UseFastMidphase;

    Vector3 EyeLocal()
    {
        var cam = Camera.main;
        return cam != null ? cam.transform.position - new Vector3(Centre.x, 0f, Centre.y) : Vector3.zero;
    }

    void Add(int phase, Vector3 at, string part, System.Action make, string what = null) => jobs.Add(new Job(phase, jobs.Count, (at - eye).sqrMagnitude, part, make, what));

    void First(string part, System.Action make, string what = null) => jobs.Add(new Job(-1, jobs.Count, 0f, part, make, what));

    public const int LongestKept = 5;
    readonly List<(float took, string was)> longest = new();

    void Weigh(float took, Job j)
    {
        if (longest.Count == LongestKept && took <= longest[LongestKept - 1].took) return;
        longest.Add((took, j.what != null ? j.part + ": " + j.what : j.part));
        longest.Sort((a, b) => b.took.CompareTo(a.took));
        if (longest.Count > LongestKept) longest.RemoveAt(LongestKept);
    }

    public string LongestJobs()
    {
        var said = new System.Text.StringBuilder();
        foreach (var (took, was) in longest) said.Append(said.Length > 0 ? "; " : "").Append((took * 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(" ms ").Append(was);
        return said.ToString();
    }

    Vector3 eye;

    IEnumerator Lay()
    {
        Step(LaySums);
        var already = new HashSet<CityPaving.Surface>();
        foreach (CityPaving.Surface s in System.Enum.GetValues(typeof(CityPaving.Surface)))
            if (CityGround.CobbledAlready(s)) already.Add(s);
        var sums = new CitySums(Plan, GroundLocal, Line, CityFaces.SeaLevel, already) { shape = Isles?.Shape };
        float began = GameClock.RealSeconds;
        var work = System.Threading.Tasks.Task.Run(sums.Sum);
        Stepped();
        while (!work.IsCompleted)
        {
            SumFrames++;
            LaidFrames++;
            yield return null;
        }
        SumSeconds = GameClock.RealSeconds - began;
        if (work.IsFaulted)
        {
            Debug.LogError("CITY its sums failed on the worker: " + work.Exception);
            yield break;
        }
        Paving = sums.paving;
        Blocks = sums.blocks;
        Fronts = sums.fronts;
        Furniture = sums.furniture;
        CityHouses.SignsMoved = sums.signsMoved;
        CityHouses.SignsLeftOut = sums.signsLeftOut;
        CityHouses.thinned = sums.houses.thinned;
        SignsLaid = sums.signs.Count;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY sums on a worker: {0:0} ms of work ({1}) over {2} frames, {3:0.00} s", sums.Ms, sums.Said(), SumFrames, SumSeconds));
        Debug.Log("CITY fronts: " + sums.frontsSaid);
        Debug.Log("CITY farmsteads: " + sums.farmsteads + (sums.hinterland != null ? ", of the hinterland's " + sums.hinterland.Count(HinterlandPlaceKind.Farmstead) : ", no hinterland") + "; " + string.Join(" ", sums.farmsteads.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}")));
        Debug.Log("CITY hamlets: " + sums.hamlets + (sums.hinterland != null ? ", of the hinterland's " + sums.hinterland.Count(HinterlandPlaceKind.Hamlet) : ", no hinterland") + "; " + string.Join(" ", sums.hamlets.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}, {f.huts} huts")));
        Debug.Log("CITY villages: " + sums.villages + "; " + string.Join(" ", sums.villages.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}, {f.houses} homes")));
        Debug.Log("CITY field walls: " + sums.fieldWalls);
        foreach (var kv in sums.cobbles) CityGround.Worked(kv.Key, kv.Value);
        int waitedToRise = 0;
        while (RaisedAt < 0f)
        {
            waitedToRise++;
            LaidFrames++;
            yield return null;
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY its sums begun once its island was made; {0}", waitedToRise > 0 ? "done " + waitedToRise + " frames before it was raised" : "the island raised before they were done"));
        root = new GameObject("City of " + Plan.name).transform;
        root.SetParent(transform, false);
        root.position = new Vector3(Centre.x, 0f, Centre.y);
        Queue(sums);
        began = GameClock.RealSeconds;
        int i = 0;
        while (i < jobs.Count)
        {
            float from = GameClock.RealSeconds;
            do
            {
                var j = jobs[i++];
                float took = GameClock.RealSeconds;
                Step(j.part);
                j.make();
                Stepped();
                took = GameClock.RealSeconds - took;
                Weigh(took, j);
                if (took > LongestJob)
                {
                    LongestJob = took;
                    LongestJobWas = j.part;
                }
            }
            while (i < jobs.Count && GameClock.RealSeconds - from < Budget);
            LaidFrames++;
            MadeFrames++;
            yield return null;
        }
        Step(LayColliders);
        int k = 0;
        while (k < baking.Count)
        {
            float from = GameClock.RealSeconds;
            int given = 0;
            while (k < baking.Count && baking[k].baked.IsCompleted && GameClock.RealSeconds - from < Budget && (Quickly || given++ < CollidersAFrame))
            {
                var (collider, mesh, _) = baking[k++];
                collider.cookingOptions = Cooking;
                collider.sharedMesh = mesh;
            }
            Stepped();
            if (k < baking.Count)
            {
                LaidFrames++;
                MadeFrames++;
                yield return null;
                Step(LayColliders);
            }
        }
        Stepped();
        MadeSeconds = GameClock.RealSeconds - began;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY made a few a frame: {0} jobs and {1} colliders baked on a worker over {2} frames, {3:0.00} s, within {4:0} ms a frame; the longest job {5:0.0} ms ({6})", Jobs, baking.Count, MadeFrames, MadeSeconds, Budget * 1000f, LongestJob * 1000f, LongestJobWas));
        Debug.Log("CITY the longest jobs: " + LongestJobs());
        jobs.Clear();
        baking.Clear();
        Done();
        if (!Quickly) yield return null;
        Step(LayLetting);
        letting = new MeshCopies.Letting(transform);
        Stepped();
        if (!Quickly) yield return null;
        Said();
    }

    void Queue(CitySums sums)
    {
        jobs.Clear();
        longest.Clear();
        baking.Clear();
        eye = EyeLocal();
        string theme = Plan.theme.id;
        foreach (var cut in sums.cuts) Add(0, cut.middle, LayGround, () => CityGround.Draw(root, cut, theme));
        var (qf, qt) = CityPaving.QuayLine(Plan);
        var quayAt = new Vector3((qf.x + qt.x) * 0.5f, 0f, (qf.y + qt.y) * 0.5f);
        Add(0, quayAt, LayQuay, () => CityGround.Quay(root, Plan, CityFaces.SeaLevel, GroundLocal));
        Add(0, quayAt, LayQuay, () => Waterfront = CityGround.Waterfront(root, Plan, CityFaces.SeaLevel, GroundLocal));
        Transform houses = null, all = null, solid = null, signs = null, street = null;
        First(LayBuildings, () =>
        {
            houses = CityHouses.Houses(root);
            CityHouses.Plain(houses, Plan, Blocks);
            all = CityHouses.Child(houses, "Buildings from their recipes");
            solid = CityHouses.Solids(houses);
            signs = CityHouses.SignsRoot(root);
            street = CityHouses.Child(root, "Street furniture");
        }, "the houses' roots and the plain houses");
        foreach (var t in sums.houses.tiles)
        {
            Transform tile = null, wholeRoot = null;
            Renderer[] plain = null, block = null;
            var whole = new List<Renderer>();
            var wholeSkins = t.whole.skins.FindAll(s => s.vertices.Count > 0);
            Add(0, t.at, LayBuildings, () =>
            {
                tile = CityHouses.Child(all, "Tile");
                wholeRoot = KitDrawn.Root(tile, CityHouses.WholeLevel);
                block = CityHouses.One(KitDrawn.Paletted(tile, CityHouses.BlockLevel, t.block));
                CityHouses.Lods(tile, null, null, block);
            }, "a tile's block shape");
            Add(0, t.at, LayBuildings, () =>
            {
                plain = CityHouses.One(KitDrawn.Paletted(tile, CityHouses.PlainLevel, t.plain));
                CityHouses.Lods(tile, null, plain, block);
            }, "a tile's plain shape");
            for (int s = 0; s < wholeSkins.Count; s++)
            {
                var skin = wholeSkins[s];
                bool last = s == wholeSkins.Count - 1;
                Add(1, t.at, LayBuildings, () =>
                {
                    var r = KitDrawn.Skin(wholeRoot, CityHouses.WholeLevel, skin, false);
                    r.enabled = false;
                    whole.Add(r);
                    if (!last) return;
                    foreach (var n in whole) n.enabled = true;
                    CityHouses.Lods(tile, whole.ToArray(), plain, block);
                }, "a tile's whole skin of " + skin.vertices.Count + " vertices" + (last ? ", the last, and its levels" : ""));
            }
            if (t.walkedInto.Triangles > 0)
                Add(2, t.at, LayBuildings, () =>
                {
                    var open = KitDrawn.Root(all, "Open buildings, solid");
                    foreach (var skin in t.walkedInto.skins)
                    {
                        var r = KitDrawn.Skin(open, "Open buildings, solid", skin, false);
                        if (r == null) continue;
                        r.enabled = false;
                        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                        int id = mesh.GetInstanceID();
                        baking.Add((r.gameObject.AddComponent<MeshCollider>(), mesh, System.Threading.Tasks.Task.Run(() => Physics.BakeMesh(id, false, Cooking))));
                    }
                }, "a tile's walked-into buildings, " + t.walkedInto.Triangles + " triangles");
        }
        foreach (var (k, boxes) in Blocks.held)
        {
            int at = k;
            var held = boxes;
            Add(2, Blocks.kits[at].corner, LayBuildings, () => CityHouses.Shell(solid, Blocks, at, held), "a shell's boxes");
        }
        for (int b = 0; b < Blocks.blocks.Count; b += BlocksAJob)
        {
            int from = b;
            Add(2, Blocks.blocks[from].centre, LayBuildings, () =>
            {
                for (int n = from; n < Mathf.Min(from + BlocksAJob, Blocks.blocks.Count); n++) CityHouses.Block(solid, Blocks.blocks[n]);
            }, BlocksAJob + " blocks' boxes");
        }
        var named = new System.Text.StringBuilder();
        foreach (var s in sums.signs) named.Append(s.name);
        string signNames = named.ToString();
        First(LaySigns, () => CityHouses.WarmLetters(signNames));
        foreach (var s in sums.signs)
        {
            var sign = s;
            Add(2, new Vector3(sign.at.x, sign.foot, sign.at.y), LaySigns, () => CityHouses.Sign(signs, sign, letters));
        }
        foreach (var kv in Furniture.tiles)
        {
            var mesh = kv.Value;
            var at = CityFurniture.MiddleOf(kv.Key.tile);
            int size = kv.Key.size;
            Add(2, at, LayFurniture, () => Furniture.DrawTile(street, mesh, size));
        }
        Add(2, Vector3.zero, LayFurniture, () =>
        {
            CityHouses.SignsLettered();
            Lamps = gameObject.AddComponent<CityLamps>();
            Lamps.Lay(root, Furniture.placed, GroundLocal, glow, Night);
            Lamps.LayPosts(root, Furniture.placed, GroundLocal, windows, farLights);
        });
        Add(2, Vector3.zero, LayFurniture, () => Smokes = Smoke());
        jobs.Sort((a, b) => a.phase != b.phase ? a.phase.CompareTo(b.phase) : a.far != b.far ? a.far.CompareTo(b.far) : a.order.CompareTo(b.order));
        Jobs = jobs.Count;
    }

    void Done()
    {
        Step(LayPeople);
        Debug.Log("CITY street furniture: " + Furniture.Said());
        var plan = Plan;
        var counted = Blocks;
        OnStreets = System.Threading.Tasks.Task.Run(() =>
        {
            counted.CountOnStreets(plan);
            return counted.onStreets;
        });
        Laid = true;
        LaidAt = GameClock.Time;
        LaidAfterRaisedReally = sinceRaised;
        People = gameObject.AddComponent<CityPeople>();
        People.Begin(this);
        Stepped();
    }

    void Said()
    {
        Step(LaySaid);
        Debug.Log("CITY hulls stepping: " + (CityFaces.Boats != null ? CityFaces.Boats.Stepping() : "none"));
        if (Weighs) Debug.Log("CITY WEIGHED laid, " + Plan.name + "'s meshes: " + CityWeighed.Of(transform) + "; " + CityWeighed.Memory());
        if (Weighs) Debug.Log("CITY WEIGHED levels, " + Plan.name + "'s buildings: " + CityWeighed.Levels(transform));
        if (InWorld) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid in the sailing world: {0} of {1} {2:0.0} s after its island was raised ({4:0.0} s of the game's clock), over {3} frames", Plan.name, theme, LaidAfterRaisedReally, LaidFrames, LaidAfterRaised));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid: {0} streets ({1:0} m, {4:0} m of them under the plan's line, {9:0} m laid by the plan over the ground as drawn), the waterfront ({8}), {2} squares, the quay, {5} buildings ({6} open over water, {18} laid with no box of their own: shells, open recipes and those over water) and {7} street signs ({13} moved off another street, {14} left out) over {3} frames; {10} door quays paved; the yard's cradle {11} blocks and {12} shores; the market laid {15:0} m from the plan's middle on ground falling {16:0.0} m under it ({17:0.0} at the plan's middle)", Paving.streets, Paving.metres, Paving.squares, LaidFrames, Paving.wet, Blocks.blocks.Count, Blocks.overWater, SignsLaid, Waterfront, Paving.raised, Paving.doorQuays, Blocks.cradles, Blocks.shores, CityHouses.SignsMoved, CityHouses.SignsLeftOut, (Blocks.marketAt - Plan.market).magnitude, Blocks.marketFall, Blocks.marketFallAtPlan, Blocks.open));
        Stepped();
    }

    public CityFurniture Furniture { get; private set; }
    public CityLamps Lamps { get; private set; }

    CityNight night;

    public CityNight Night => night ?? (Plan?.theme == null ? CityNights.Unlit : night = CityFaces.Nights?.Of(Plan.theme) ?? CityNights.Unlit);
    public CityPeople People { get; private set; }

    public const string SmokesFrom = "try-works";
    public const float SmokeLife = 50f, SmokeRise = 3.2f, SmokeWide = 34f, SmokeRate = 5f, SmokeLean = 3.6f;
    public const int SmokeMost = 360;
    public static readonly Color SmokeBrown = new(0.3f, 0.26f, 0.21f), SmokeGrey = new(0.46f, 0.44f, 0.41f), SmokePale = new(0.62f, 0.61f, 0.59f);

    public int Smokes { get; private set; }

    public static Vector3 ChimneyTop(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        var fwd = turn * Vector3.forward;
        var front = new Vector2(-fwd.x, -fwd.z);
        float best = float.MinValue;
        var at = Vector3.zero;
        foreach (var sd in r.near)
        {
            if (sd.look != "bone.soot") continue;
            float top = sd.at.y + sd.size.y * 0.5f;
            if (top <= best) continue;
            best = top;
            at = sd.at;
        }
        if (best == float.MinValue) return new Vector3(float.NaN, 0f, 0f);
        var p = CityBlocks.Placed(r, corner, front, mirrored, at.x, at.z);
        return new Vector3(p.x, corner.y + best, p.y);
    }

    int Smoke()
    {
        if (smoke == null || Blocks == null) return 0;
        int n = 0;
        foreach (var k in Blocks.kits)
        {
            if (k.recipe.type != SmokesFrom) continue;
            var top = ChimneyTop(k.recipe, k.corner, k.turn, k.mirrored);
            if (float.IsNaN(top.x)) continue;
            var go = new GameObject("Smoke of the " + SmokesFrom);
            go.transform.SetParent(root, false);
            go.transform.localPosition = top;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = (uint)(seed * 7919 + n);
            var main = ps.main;
            main.startLifetime = SmokeLife;
            main.startSpeed = new ParticleSystem.MinMaxCurve(SmokeRise * 0.85f, SmokeRise * 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.startColor = Color.white;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = SmokeMost;
            main.prewarm = true;
            var emission = ps.emission;
            emission.rateOverTime = SmokeRate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 6f;
            shape.radius = 0.25f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var grow = ps.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(SmokeWide, new AnimationCurve(new Keyframe(0f, 0.025f), new Keyframe(0.08f, 0.07f), new Keyframe(0.35f, 0.35f), new Keyframe(1f, 1f)));
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(SmokeBrown, 0f), new GradientColorKey(SmokeGrey, 0.25f), new GradientColorKey(SmokePale, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.42f, 0.02f), new GradientAlphaKey(0.32f, 0.2f), new GradientAlphaKey(0.16f, 0.6f), new GradientAlphaKey(0f, 1f) });
            fade.color = g;
            var carried = ps.velocityOverLifetime;
            carried.enabled = true;
            carried.space = ParticleSystemSimulationSpace.World;
            var lee = -Plan.wind.normalized * SmokeLean;
            var rise = new AnimationCurve(new Keyframe(0f, 0.25f), new Keyframe(0.25f, 0.85f), new Keyframe(1f, 1f));
            carried.x = new ParticleSystem.MinMaxCurve(lee.x, rise);
            carried.y = new ParticleSystem.MinMaxCurve(0f, rise);
            carried.z = new ParticleSystem.MinMaxCurve(lee.y, rise);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = new Material(smoke) { hideFlags = HideFlags.DontSave };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.sortMode = ParticleSystemSortMode.Distance;
            ps.Play();
            n++;
        }
        Debug.Log("CITY smoke: " + n + " from the " + SmokesFrom + "' chimneys");
        return n;
    }

    public CityFronts Fronts { get; private set; }

    public Vector3 QuayMiddle()
    {
        var (from, to) = CityPaving.QuayLine(Plan);
        var m = (from + to) * 0.5f;
        return World(new Vector3(m.x, CityPaving.QuayDeck(CityFaces.SeaLevel) + 0.05f, m.y));
    }

    public Vector3 Berth(float off, out Quaternion turn)
    {
        var (from, to) = CityPaving.QuayLine(Plan);
        var dir = (to - from).normalized;
        var side = new Vector2(dir.y, -dir.x);
        var at = to - dir * 6f + side * (CityPaving.QuayWide * 0.5f + off);
        turn = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        return World(new Vector3(at.x, 0f, at.y));
    }

    public string SlipSaid()
    {
        var slip = Plan != null ? Plan.slip : null;
        if (slip == null) return "no slip";
        if (slip.afloat) return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the {0} afloat, {1:0.0} m at its end", slip.yard.type.name, slip.depth);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the {0}'s slip from its head {1:0.0} m up to its foot {2:0.0} m under, {3:0.0} m of water there by the plan, {4:0} m of way out{5}", slip.yard.type.name, slip.headHeight, -slip.footHeight, slip.depth, WayOutMetres(slip), slip.dredged ? ", dredged" : "");
    }

    static float WayOutMetres(CitySlip slip)
    {
        float m = 0f;
        for (int i = 1; i < slip.wayOut.Count; i++) m += (slip.wayOut[i] - slip.wayOut[i - 1]).magnitude;
        return m;
    }

    public float ShallowestUnder(Vector2 from, Vector2 dir, float length, float beam)
    {
        float sea = CityFaces.SeaLevel, most = float.MaxValue;
        var side = new Vector2(dir.y, -dir.x);
        for (float t = -length * 0.5f; t <= length * 0.5f + 1e-3f; t += 1f)
            for (int s = -1; s <= 1; s++)
                most = Mathf.Min(most, sea - GroundLocal(from + dir * t + side * (s * beam * 0.5f)));
        return most;
    }

    void Place()
    {
        var left = CityFaces.Boats != null ? CityFaces.Boats.LeaveOut() : "";
        if (left.Length > 0) Debug.Log("CITY boats left out of the city's scene: " + left);
        var at = Berth(2.5f, out var turn);
        CityFaces.Boats?.LayRaft(at, turn);
        Placed = true;
        Debug.Log("CITY the raft laid alongside the quay");
        Arrive();
    }

    void Arrive()
    {
        var crew = CityFaces.Crew;
        if (crew != null)
        {
            if (Plan == null)
            {
                crew.Aboard();
                Debug.Log("CITY the player aboard the raft off the city's island");
            }
            else
            {
                crew.Stand(QuayMiddle(), FacingInland);
                Debug.Log("CITY the player on the quay facing the city");
            }
        }
        Ready?.Invoke(this);
    }

    public int LetGo()
    {
        StopAllCoroutines();
        Stepped();
        int meshes = CityWeighed.LetGo(transform);
        Debug.Log("CITY let go: " + (Plan != null ? Plan.name : theme) + ", " + meshes + " meshes destroyed");
        return meshes;
    }

    public float FacingInland => Mathf.Atan2(-Plan.seaward.x, -Plan.seaward.y) * Mathf.Rad2Deg;
}
