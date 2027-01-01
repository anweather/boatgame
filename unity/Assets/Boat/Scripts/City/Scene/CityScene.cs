using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The city's own scene (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first"): one great city on its island and the sea round it, with the game's own sky, sea, islands, boats and player, and no other island, no village and no start. On waking it has the game (its faces, CityFaces: T114, the scene an assembly of its own that names none of the game's classes) hand the islands' plan only the city's island on its seed (Seed, the city of bone on seed 13: the core's CityPlanTests' own); first the raft is put just off the island with the player aboard (OffshoreOff past its reach), as the island maker makes only what lies near the view; once its plan is made (asked for each frame until it is) it puts the raft alongside the quay's end and stands the player (CityFaces.Crew) at the quay's middle facing the city, so the island is raised round them; once raised it lays the city from its plan a few streets and plots a frame (CityPaving: streets, squares and the quay; CityBlocks and CityHouses: every building a plain shape, every main and side street's name signs; how much of the buildings lies on a street counted on a worker, OnStreets) and stands the player on the quay again, the quay now under them (Ready says so to anyone listening); and the try-works smoke (CitySmoke). What is laid is queued by CityLaying and made a few jobs a frame by CityJobs; CityHitches watches the frames. Started by -city (CityStart) or the Debug page's row; another city by -city-at <theme>:<seed> (or BOAT_CITY_AT in the Editor's environment, C61: the inn's evening where it has company). Since C68 its laying stands apart from the scene's start: in the sailing world a CityScene is laid by CitiesInWorld round a great city's island once it is raised (InTheWorld, handed that island's face: nothing seeded or installed, no boat moved or left out, the player never stood), Ready said once it is laid, and let go with its island (LetGo: every mesh it made destroyed, then its object); the scene's start (offshore, alongside, on the quay) runs only in its own scene. -city-weigh logs its meshes and the game's memory as it is laid (CITY WEIGHED, CityWeighed). Alone in its own scene, the scene stands shifted from the world round its city (F38: World.ShiftTo by ShiftFor, the city's middle to the whole kilometre, set as the city is found and undone as the scene goes; not with -city-unshifted or BOAT_CITY_UNSHIFTED=1, the measures' before), so nothing near the eye holds a number of 100 km; its Centre is the city's middle in the scene.
[DefaultExecutionOrder(-900)]
public class CityScene : MonoBehaviour
{
    public const int Seed = 13;
    public const float OffshoreOff = 150f, ReadyAfter = 0.5f, LineWithin = 0.05f;
    public const float ShiftStep = 1000f;
    public const string UnshiftedFlag = "-city-unshifted", UnshiftedVariable = "BOAT_CITY_UNSHIFTED";
    public const string SceneName = "City", Soot = "bone.soot";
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
        if (Quickly) letting.Step(double.MaxValue);
        else
        {
            if (!FrameShare.Now.Begin("CityScene.LetsGo", GameClock.Frame, GameClock.WorkerSeconds)) return;
            letting.Step(System.Math.Min(LetGoMsAFrame, FrameShare.Now.LeftMs(GameClock.WorkerSeconds)));
            FrameShare.Now.End(GameClock.WorkerSeconds);
        }
        CopiesLetGo = letting.Let;
        if (letting.Done) letting = null;
    }
    public bool Placed { get; private set; }
    public bool Arrived { get; private set; }
    public CityPaving Paving { get; private set; }
    public StreetWeeds Weeds { get; private set; }
    public int LaidFrames { get; private set; }
    public CityBlocks Blocks { get; private set; }
    public SquaresLaid Squares { get; private set; }
    public CityUnderfoot Underfoot { get; private set; }
    public int SignsLaid { get; private set; }
    public string Waterfront { get; private set; } = "";
    public System.Threading.Tasks.Task<float> OnStreets { get; private set; }

    bool begun, layingBegun, offshore;
    float reach;
    readonly CityHitches hitches = new();
    public string SlowestArriving => hitches.SlowestArriving;
    public string SlowestSince => hitches.SlowestSince;
    public int FramesOver => hitches.FramesOver;
    public List<string> Hitches => hitches.Hitches;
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
        LetMakingGo();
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
        if (!layingBegun)
        {
            layingBegun = true;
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

    [System.Flags]
    public enum Reads { Rain = 1, Rooms = 2, All = Rain | Rooms }

    int read;
    bool said, makingGone;

    public void HasRead(Reads who)
    {
        int was;
        do was = read;
        while (System.Threading.Interlocked.CompareExchange(ref read, was | (int)who, was) != was);
    }

    void LetMakingGo()
    {
        if (makingGone || !said || (System.Threading.Volatile.Read(ref read) | (CityWardrobe.On ? 0 : (int)Reads.Rain)) != (int)Reads.All) return;
        makingGone = true;
        Ships?.LetMakingGo();
        Furniture?.tiles.Clear();
    }

    public string Phase => Plan == null ? "waiting for its plan" : RaisedAt < 0f ? "raising its island" : !Laid ? "laying its streets" : "arrived";

    void Watch()
    {
        if (WeighsHeap && heapAt != Phase)
        {
            heapAt = Phase;
            Debug.Log("CITY HEAP " + heapAt + ": " + CityWeighed.Heap());
        }
        if (RaisedAt >= 0f && !Laid) sinceRaised += GameClock.FrameTookSeconds;
        hitches.Frame(Phase, Arrived);
    }

    public float Line => LineOf(Plan);

    static float LineOf(CityPlan plan) => (plan.reach > float.NegativeInfinity ? plan.reach : CityFaces.SeaLevel) + CityShore.Margin - LineWithin;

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

    public const string LayGround = "CityScene.Lay ground drawn", LayQuay = "CityScene.Lay quay", LayBuildings = "CityScene.Lay buildings drawn", LaySigns = "CityScene.Lay signs", LayFurniture = "CityScene.Lay furniture, lamps and smoke", LayPeople = "CityScene.Lay people begun";

    public const string LaySums = "CityScene.Lay sums on a worker", LayColliders = "CityScene.Lay colliders baked", LaySaid = "CityScene.Lay said", LayLetting = "CityScene.Lay copies to let go";

    public int SumFrames { get; private set; }
    public float SumSeconds { get; private set; }
    public int MadeFrames { get; private set; }
    public float MadeSeconds { get; private set; }
    public float Budget => LayingPace.Ms(Quickly, InWorld, Laid) / 1000f;
    public bool Quickly { get; set; }
    const string LaysTurn = "CityScene.Lays", HardensTurn = "CityScene.Hardens";
    System.Action<double> stepped, given;

    double Hurries => LayingPace.Awaited(Quickly, InWorld, Laid) ? Budget * 1000.0 : 0.0;

    void Stepped(double until) => jobs.Round.Step(EyeLocal(), Forward(), System.Math.Max(0.0, until - GameClock.WorkerSeconds));

    void Given(double until) => jobs.GiveColliders((float)System.Math.Max(0.0, until - GameClock.WorkerSeconds), LayingPace.Colliders(Quickly, InWorld, Laid));

    readonly CityJobs jobs = new();

    Vector3 EyeLocal()
    {
        var cam = Camera.main;
        return cam != null ? cam.transform.position - new Vector3(Centre.x, 0f, Centre.y) : Vector3.zero;
    }

    static Vector3 Forward()
    {
        var cam = Camera.main;
        return cam != null ? cam.transform.forward : Vector3.forward;
    }

    public bool SeenWhole { get; private set; }
    public float SeenWholeAt { get; private set; } = -1f;

    public bool Stands(int tile) => jobs.Round != null && jobs.Round.Stands(tile);

    public bool PlainStand => jobs.Round != null && jobs.Round.RootsStand;

    public LayingPieces Pieces { get; private set; }

    public List<Renderer> Fresh => jobs.Fresh;

    public CitySums Ahead { get; set; }
    public System.Threading.Tasks.Task Summing { get; set; }

    void Seen()
    {
        if (SeenWhole || !jobs.Round.SeenWhole) return;
        SeenWhole = true;
        SeenWholeAt = GameClock.Time;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY seen whole {0:0.0} s after its island was raised: {1} of {2} pieces laid, put in order {3} times", sinceRaised, jobs.Round.LaidCount, jobs.Round.Count, jobs.Round.Orders));
    }

    public static CitySums SumsOf(CityPlan plan, System.Func<Vector2, float> ground, IslandShape shape)
    {
        var already = new HashSet<CityPaving.Surface>();
        foreach (CityPaving.Surface s in System.Enum.GetValues(typeof(CityPaving.Surface)))
            if (CityGround.CobbledAlready(s)) already.Add(s);
        return new CitySums(plan, ground, LineOf(plan), CityFaces.SeaLevel, already) { shape = shape, afarFolder = AfarWorn.Folder, afarShipped = AfarWorn.Shipped, clock = () => GameClock.WorkerSeconds };
    }

    IEnumerator Lay()
    {
        float began = GameClock.RealSeconds;
        jobs.Part(LaySums);
        var sums = Ahead ?? SumsOf(Plan, GroundLocal, Isles?.Shape);
        var work = Summing ?? LayingRound.Awaits(sums.Sum);
        (Ahead, Summing) = (null, null);
        jobs.PartDone();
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
        Squares = sums.squares;
        Underfoot = sums.underfoot;
        sums.steps.Underfoot(Underfoot);
        Weeds = sums.weeds;
        Fronts = sums.fronts;
        Ships = sums.ships;
        Furniture = sums.furniture;
        CitySigns.SignsMoved = sums.signsMoved;
        CitySigns.SignsLeftOut = sums.signsLeftOut;
        CityHouses.thinned = sums.houses.thinned;
        SignsLaid = sums.signs.Count;
        SumsSaid(sums);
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
        jobs.Begin();
        Pieces = sums.pieces;
        var laying = new CityLaying(jobs, sums, Plan, root, GroundLocal, letters, Isles.Ground);
        laying.Queue(windows, Night);
        ShipsDrawn = laying.Ships;
        jobs.Add(new LayingPiece(LayingKind.Small, Vector3.zero, 0f, 0f, 0f, "the lamps"), LayFurniture, () =>
        {
            CityHouses.SignsLettered();
            int was = root.childCount;
            Lamps = gameObject.AddComponent<CityLamps>();
            float paving = GroundLamps.Seen(CityGround.PavedColour(Plan.theme.id));
            Lamps.Lay(root, Furniture.placed, GroundLocal, glow, Night, paving);
            Lamps.LayPosts(root, Furniture.placed, GroundLocal, windows, farLights, paving);
            Lamps.burns = ShipsDrawn == null ? null : ShipsDrawn.Burn;
            for (int i = was; i < root.childCount; i++) jobs.Fresh.AddRange(root.GetChild(i).GetComponentsInChildren<Renderer>(true));
        });
        jobs.Add(new LayingPiece(LayingKind.Small, Vector3.zero, 0f, 0f, 0f, "the smoke"), LayFurniture, () => { Smokes = CitySmoke.Lay(root, smoke, Blocks, Plan, seed); });
        began = GameClock.RealSeconds;
        while (jobs.Left)
        {
            InTurn.Lay(LaysTurn, Hurries, stepped ??= Stepped);
            InTurn.Lay(HardensTurn, Hurries, given ??= Given);
            Seen();
            LaidFrames++;
            MadeFrames++;
            yield return null;
        }
        Seen();
        Waterfront = laying.Waterfront;
        jobs.Part(LayColliders);
        while (jobs.Baking)
        {
            InTurn.Lay(HardensTurn, Hurries, given ??= Given);
            jobs.PartDone();
            if (jobs.Baking)
            {
                LaidFrames++;
                MadeFrames++;
                yield return null;
                jobs.Part(LayColliders);
            }
        }
        jobs.PartDone();
        MadeSeconds = GameClock.RealSeconds - began;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY made a few a frame: {0} jobs and {1} colliders baked on a worker over {2} frames, {3:0.00} s, within {4:0} ms a frame; the longest job {5:0.0} ms ({6})", jobs.Count, jobs.Colliders, MadeFrames, MadeSeconds, Budget * 1000f, jobs.LongestJob * 1000f, jobs.LongestJobWas));
        Debug.Log("CITY the longest jobs: " + jobs.LongestJobs());
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY what each kind took: {0}; at most {1:0} MB made ready ahead", jobs.Kinds(), jobs.Round.MostHeld / 1048576.0));
        jobs.Clear();
        Done();
        if (!Quickly) yield return null;
        jobs.Part(LayLetting);
        letting = new MeshCopies.Letting(transform);
        jobs.PartDone();
        if (!Quickly) yield return null;
        Said();
        if (sums.houses.shapedLater != null) yield return FromAfar(sums, laying);
        laying.Stands();
        Pieces = null;
    }

    IEnumerator FromAfar(CitySums sums, CityLaying laying)
    {
        double from = GameClock.WorkerSeconds;
        var work = LowWork.Run(sums.houses.shapedLater);
        while (!work.IsCompleted) yield return null;
        if (work.IsFaulted)
        {
            Debug.LogError("CITY its far-off shapes failed on the worker, so it stays plain all the way: " + work.Exception);
            yield break;
        }
        jobs.Begin();
        laying.QueueLater();
        while (jobs.Left)
        {
            InTurn.Lay(LaysTurn, Hurries, stepped ??= Stepped);
            yield return null;
        }
        jobs.Clear();
        while (letting != null) yield return null;
        letting = new MeshCopies.Letting(transform);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY its far-off shapes came {0:0.0} s after it stood", GameClock.WorkerSeconds - from));
    }

    void SumsSaid(CitySums sums)
    {
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY sums on a worker: {0:0} ms of work ({1}) over {2} frames, {3:0.00} s", sums.Ms, sums.Said(), SumFrames, SumSeconds));
        Debug.Log("CITY fronts: " + sums.frontsSaid);
        Debug.Log("CITY farmsteads: " + sums.farmsteads + (sums.hinterland != null ? ", of the hinterland's " + sums.hinterland.Count(HinterlandPlaceKind.Farmstead) : ", no hinterland") + "; " + string.Join(" ", sums.farmsteads.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}")));
        Debug.Log("CITY hamlets: " + sums.hamlets + (sums.hinterland != null ? ", of the hinterland's " + sums.hinterland.Count(HinterlandPlaceKind.Hamlet) : ", no hinterland") + "; " + string.Join(" ", sums.hamlets.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}, {f.huts} huts")));
        Debug.Log("CITY villages: " + sums.villages + "; " + string.Join(" ", sums.villages.laid.ConvertAll(f => $"({f.at.x - Plan.market.x:0},{f.at.y - Plan.market.y:0}) from the market, layout {f.layout + 1}{(f.mirrored ? " mirrored" : "")}, {f.houses} homes")));
        Debug.Log("CITY field walls: " + sums.fieldWalls);
    }

    void Done()
    {
        jobs.Part(LayPeople);
        Debug.Log("CITY street furniture: " + Furniture.Said());
        var plan = Plan;
        var counted = Blocks;
        OnStreets = LowWork.Run(() =>
        {
            counted.CountOnStreets(plan);
            return counted.onStreets;
        });
        Laid = true;
        LaidAt = GameClock.Time;
        LaidAfterRaisedReally = sinceRaised;
        People = gameObject.AddComponent<CityPeople>();
        People.Begin(this);
        jobs.PartDone();
    }

    void Said()
    {
        said = true;
        jobs.Part(LaySaid);
        Debug.Log("CITY hulls stepping: " + (CityFaces.Boats != null ? CityFaces.Boats.Stepping() : "none"));
        if (Weighs) Debug.Log("CITY WEIGHED laid, " + Plan.name + "'s meshes: " + CityWeighed.Of(transform) + "; " + CityWeighed.Memory());
        if (Weighs) Debug.Log("CITY WEIGHED levels, " + Plan.name + "'s buildings: " + CityWeighed.Levels(transform));
        if (InWorld) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid in the sailing world: {0} of {1} {2:0.0} s after its island was raised ({4:0.0} s of the game's clock), over {3} frames", Plan.name, theme, LaidAfterRaisedReally, LaidFrames, LaidAfterRaised));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid: {0} streets ({1:0} m, {4:0} m of them under the plan's line, {9:0} m laid by the plan over the ground as drawn), the waterfront ({8}), {2} squares, the quay, {5} buildings ({6} open over water, {18} laid with no box of their own: shells, open recipes and those over water) and {7} street signs ({13} moved off another street, {14} left out) over {3} frames; {10} door quays paved; the yard's cradle {11} blocks and {12} shores; the market laid {15:0} m from the plan's middle on ground falling {16:0.0} m under it ({17:0.0} at the plan's middle)", Paving.streets, Paving.metres, Paving.squares, LaidFrames, Paving.wet, Blocks.blocks.Count, Blocks.overWater, SignsLaid, Waterfront, Paving.raised, Paving.doorQuays, Blocks.cradles, Blocks.shores, CitySigns.SignsMoved, CitySigns.SignsLeftOut, (Blocks.marketAt - Plan.market).magnitude, Blocks.marketFall, Blocks.marketFallAtPlan, Blocks.open));
        jobs.PartDone();
    }

    public CityFurniture Furniture { get; private set; }
    public CityLamps Lamps { get; private set; }

    CityNight night;

    public CityNight Night => night ?? (Plan?.theme == null ? CityNights.Unlit : night = CityNights.In(Plan, CityFaces.Nights?.Of(Plan.theme) ?? CityNights.Unlit));
    public CityPeople People { get; private set; }

    public int Smokes { get; private set; }

    public CityFronts Fronts { get; private set; }

    public ShipsLaid Ships { get; private set; }
    public ShipsDrawn ShipsDrawn { get; private set; }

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
        ShipsDrawn?.LetGo();
        StopAllCoroutines();
        jobs.PartDone();
        int meshes = CityWeighed.LetGo(transform);
        Debug.Log("CITY let go: " + (Plan != null ? Plan.name : theme) + ", " + meshes + " meshes destroyed");
        return meshes;
    }

    public float FacingInland => Mathf.Atan2(-Plan.seaward.x, -Plan.seaward.y) * Mathf.Rad2Deg;
}
