using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The open sea in a scene: gives the wave bank its energy from the weather (SeaWaves, D12), keeps the
// waves on the shared clock (GameClock), hands them to the shader every frame, and answers "how high is
// the water here, and how is it moving" for anything that floats (Hull). One mesh follows the camera:
// fine near the view and coarser out to the horizon, snapped to its fine step so it doesn't swim. The
// mesh's place is also the origin the waves are measured from, on the CPU and in the shader.
//
// The sea remembers the wind (D12): with the weather driving it (`past`, from the weather here and now the sky makes, SeaWeatherFelt.cs) each wave's energy
// is a mix of what the wind of the last minutes would raise, so the sea is still a pure function of the
// seed, the clock and the place. With the wind set by hand it eases to the new sea over a few seconds.
//
// Adapted from the 5e game's Ocean (D1): that sea rolls in toward a shore along a shore map; this one
// is the open sea, its waves running with the wind and the swell.
[ExecuteAlways]
// (First among the scripts each frame: the mesh's place, which the waves are measured from, moves here,
// and everything that lays itself by that place the same frame must see it moved. The small waves
// once read it a frame late, and the whole sea flickered for one frame at every step of the mesh.)
[DefaultExecutionOrder(-100)]
public partial class Sea : MonoBehaviour, IWaterSurface, IBreakingWater, ISteadyWater, SeaMemory.IPasts, ISprayedSea
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public Material material;
    [Tooltip("The world's seed: it fixes the waves' directions and phases (D2).")]
    public int seed = 1;
    public SeaWeather weather = SeaWeather.Default;
    [Tooltip("The sea's level at rest (m).")]
    public float level;
    [Tooltip("No waves at all, the wind still blowing: for probing a hull on its own.")]
    public bool flat;
    [Tooltip("How murky the water is: 1 is clear ocean water (sand shows through about ten metres); more hides the bed sooner.")]
    public float murk = 1f;

    [Header("Mesh")]
    [Tooltip("Spacing near the view (m), and how far each way it holds.")]
    public float fineStep = 0.5f, fineHalf = 48f;
    [Tooltip("How fast the spacing grows past the fine part (the sea reaches Reach.SeaReach each way).")]
    public float growth = 1.07f;

    public readonly WhirlpoolWaters whirlpools = new WhirlpoolWaters();
    SeaStream stream;
    public readonly SeaCurrentWaters currents = new SeaCurrentWaters();

    public Vector3 SteadyFlow(Vector3 at)
    {
        if (CavesHere.Water(at, out _, out var carries)) return carries;
        currents.Around(seed, new Vector2(at.x, at.z));
        return currents.Flow(at);
    }

    internal static Sea Instance { get; private set; }

    public (double x, double z) Origin => (originX, originZ);

    public System.Func<double, SeaWeather> past;

    readonly SeaWaves waves = new();
    double advancedTo = double.NaN, originX, originZ, advancedX, advancedZ;
    readonly SeaMemory memory = new();

    Mesh mesh;
    readonly Dictionary<float, Mesh> meshes = new();
    SeaGridsAhead grids;
    float meshReach = -1f, meshHeight = -1f;
    GameObject surface;
    MeshRenderer surfaceRenderer;

    static readonly int WaveAId = Shader.PropertyToID("_SeaWaveSetA"), WaveBId = Shader.PropertyToID("_SeaWaveSetB"),
        CountId = Shader.PropertyToID("_SeaWaveCount"), OriginId = Shader.PropertyToID("_SeaOrigin"), LevelId = Shader.PropertyToID("_SeaLevel"),
        FineId = Shader.PropertyToID("_SeaFine"), FarId = Shader.PropertyToID("_SeaFar"), HsId = Shader.PropertyToID("_SeaHs"),
        SurfId = Shader.PropertyToID("_SeaSurf"), SurfPhaseId = Shader.PropertyToID("_SeaSurfPhase"), SurfWashId = Shader.PropertyToID("_SeaSurfWash"),
        SeamId = Shader.PropertyToID("_SeaSeam"), SeamTurnId = Shader.PropertyToID("_SeaWaveSeam"),
        FarWavesId = Shader.PropertyToID("_SeaFarWaves"), FarCapsId = Shader.PropertyToID("_SeaFarCaps"), FarPixelsId = Shader.PropertyToID("_SeaFarPixels"), FarAId = Shader.PropertyToID("_SeaFarA"), FarBId = Shader.PropertyToID("_SeaFarB");
    static float[] detailKept;
    static readonly int LaceId = Shader.PropertyToID("_SeaLace"), NoiseId = Shader.PropertyToID("_SeaNoise");
    static readonly int DetailKeptId = Shader.PropertyToID("_SeaDetailKept");
    static readonly int DetailId = Shader.PropertyToID("_SeaDetail"), WindId = Shader.PropertyToID("_SeaWind"),
        DriftAId = Shader.PropertyToID("_SeaDriftA"), DriftBId = Shader.PropertyToID("_SeaDriftB"),
        DriftCId = Shader.PropertyToID("_SeaDriftC"), MurkId = Shader.PropertyToID("_SeaMurk"), BlueId = Shader.PropertyToID("_SeaBlue"), LampId = Shader.PropertyToID("_SeaLamp"), GlowId = Shader.PropertyToID("_SeaGlow"), BeachId = Shader.PropertyToID("_BeachLook");
    Texture2D detail, lace, noise;
    readonly SeaDrift drift = new();
    static readonly int GustId = Shader.PropertyToID("_SeaGust"), GustsId = Shader.PropertyToID("_SeaGusts");
    static readonly int StreakAId = Shader.PropertyToID("_SeaStreakA"), StreakBId = Shader.PropertyToID("_SeaStreakB");

    static readonly int PoolsId = Shader.PropertyToID("_SeaPools"), PoolsMoreId = Shader.PropertyToID("_SeaPoolsMore"), PoolCountId = Shader.PropertyToID("_SeaPoolCount");
    public const int MostPoolsDrawn = 4;
    readonly Vector4[] poolsDrawn = new Vector4[MostPoolsDrawn], poolsMore = new Vector4[MostPoolsDrawn];

    void PublishWhirlpools()
    {
        var eye = new Vector2((float)originX, (float)originZ);
        whirlpools.Around(seed, eye);
        int n = whirlpools.Drawn(eye, GameClock.World, poolsDrawn, poolsMore);
        Shader.SetGlobalVectorArray(PoolsId, poolsDrawn);
        Shader.SetGlobalVectorArray(PoolsMoreId, poolsMore);
        Shader.SetGlobalFloat(PoolCountId, n);
    }

    static class CompiledIn
    {
        public static readonly GlobalKeyword FromHigh = GlobalKeyword.Create(SeaFromHigh.Keyword);
    }

    static readonly int FromHighId = Shader.PropertyToID("_SeaFromHigh");
    readonly int[] farPicked = new int[FarWaves.PickMost];
    readonly Vector4[] farA = new Vector4[FarWaves.PickMost], farB = new Vector4[FarWaves.PickMost];
    readonly Vector4[] waveA = new Vector4[SeaWaves.MaxDrawn], waveB = new Vector4[SeaWaves.MaxDrawn], seamTurn = new Vector4[SeaWaves.MaxDrawn];

    public SeaWaves Waves
    {
        get
        {
            double now = GameClock.Now;
            if (memory.settled && now == advancedTo && originX == advancedX && originZ == advancedZ && memory.mixedSeed == seed
                && memory.mixedFlat == flat && SeaMemory.Same(memory.mixedWeather, weather)) return waves;
            HoursFollowed();
            if (rememberedWithout && !PlansAway.Working)
            {
                rememberedWithout = false;
                memory.KnowsMore();
            }
            using (Cost.Of("Sea.Mix")) memory.Mix(waves, seed, weather, past != null, now, advancedTo, Application.isPlaying, this);
            waves.Set(memory.energy, weather);
            if (flat) waves.LayFlat();
            waves.Advance(now, originX, originZ);
            advancedTo = now;
            advancedX = originX;
            advancedZ = originZ;
            memory.mixedFlat = flat;
            return waves;
        }
    }

    public (float height, Vector3 velocity) Sample(Vector3 at) => SeaSampler.One(this, at);

    public bool Breaks => !flat || SeaHeightSources.CanBreak;
    float BreaksAs => SeaHeightSources.CanBreak ? Mathf.Max(weather.windStrength, Breakers.GaleStrength) : weather.windStrength;
    float IBreakingWater.Reach => SeaHeightSources.CanBreak ? Mathf.Max(Breakers.ReachAt(BreaksAs), SeaHeightSources.Deck.Reach) : Breakers.ReachAt(BreaksAs);
    float IBreakingWater.Inflow => SeaHeightSources.CanBreak ? Mathf.Max(Breakers.InflowAt(BreaksAs), SeaHeightSources.Deck.Inflow) : Breakers.InflowAt(BreaksAs);
    float IBreakingWater.Surge => SeaHeightSources.CanBreak ? Mathf.Max(Breakers.SurgeAt(BreaksAs), SeaHeightSources.Deck.Surge) : Breakers.SurgeAt(BreaksAs);
    float IBreakingWater.Square => Breakers.SquareAt(BreaksAs);
    public Vector3 CrestVelocity => SeaHeightSources.CanBreak ? SeaHeightSources.CrestVelocity : Breakers.CrestVelocity(Waves);

    public float BreakingAt(Vector3 at)
    {
        if (CavesHere.At(at) != null) return 0f;
        float added = SeaHeightSources.BreakingAt(at, GameClock.World);
        if (flat) return added;
        var sea = Waves;
        return Mathf.Max(added, Breakers.BreakingAt(sea, new Vector2((float)(at.x - originX), (float)(at.z - originZ)), weather.windStrength));
    }

    public void BreakingMany(Vector3[] at, int n, float[] into)
    {
        if (flat)
            for (int i = 0; i < n; i++) into[i] = 0f;
        else BreakersForJobs.Many(Waves, originX, originZ, weather.windStrength, at, n, into);
        CavesHere.Unbroken(at, n, into);
        if (!SeaHeightSources.CanBreak) return;
        using var cost = Cost.Of("SeaHeightSources.Breaking");
        double world = GameClock.World;
        for (int i = 0; i < n; i++) into[i] = Mathf.Max(into[i], SeaHeightSources.BreakingAt(at[i], world));
    }

    public Unity.Jobs.JobHandle BreakingAhead(Vector3[] at, int n, Unity.Collections.NativeArray<Unity.Mathematics.float4> waves, Unity.Collections.NativeArray<float> phases, Unity.Collections.NativeArray<Unity.Mathematics.float2> places, Unity.Collections.NativeArray<float> result) =>
        BreakersForJobs.Schedule(Waves, originX, originZ, weather.windStrength, at, n, waves, phases, places, result);

    readonly float[] roughBy = new float[9];
    float stormHere;
    bool roughKnown;

    public float Rough(Vector3 at)
    {
        var sky = theSky;
        if (!roughKnown || !sky.Here || !sky.HasStorms) return 1f;
        return SeaPublished.Rough(roughBy, sky.StormAt(new Vector2(at.x, at.z)), stormHere);
    }

    void SetRough()
    {
        var sky = theSky;
        var cam = Camera.main;
        roughKnown = sky.Here && sky.HasStorms && cam != null;
        if (roughKnown) stormHere = sky.StormAt(new Vector2(cam.transform.position.x, cam.transform.position.z));
        SeaPublished.RoughBy(shown.windStrength, roughBy);
        Shader.SetGlobalVector(RoughHereId, new Vector4(stormHere, 0f, 0f, 0f));
        Shader.SetGlobalFloatArray(RoughById, roughBy);
        Shader.SetGlobalFloatArray(SpeedById, SeaWeather.Speeds);
        var foam = SeaFoam.Instance;
        for (int i = 0; i < 7; i++) foldBy[i] = foam != null ? foam.FoldAt(i) : 0.4f;
        Shader.SetGlobalFloatArray(FoldById, foldBy);
    }

    readonly float[] foldBy = new float[7];
    static readonly int RoughHereId = Shader.PropertyToID("_SeaRoughHere"), RoughById = Shader.PropertyToID("_SeaRoughBy9"),
        SpeedById = Shader.PropertyToID("_SeaSpeedBy7"), FoldById = Shader.PropertyToID("_SeaFoldBy7");

    readonly WindGusts windGusts = new WindGusts();
    readonly SwellBend bend = new SwellBend(), bendFound = new SwellBend();
    readonly float[] bendPacked = new float[SwellBend.MostIslands * SwellBend.NumbersPerIsland * 4];
    readonly Vector4[] bendShown = new Vector4[SwellBend.MostIslands * SwellBend.NumbersPerIsland];
    static readonly int BendId = Shader.PropertyToID("_SeaBend");
    double bendLooked = double.NegativeInfinity;
    Vector2 bendView = new(float.MaxValue, float.MaxValue);
    public const float BendLooksEvery = 2f, BendLooksPast = 250f;

    public SwellBend Bend => bend;

    readonly StormSwell storms = new StormSwell();
    readonly float[] stormPacked = new float[StormSwell.MostSwells * StormSwell.NumbersPerSwell];
    readonly Vector4[] stormShown = new Vector4[StormSwell.MostSwells * StormSwell.NumbersPerSwell / 4];
    static readonly int StormBendId = Shader.PropertyToID("_SeaStormBend");
    double stormsLooked = double.NegativeInfinity;
    public const float StormsLookEvery = 5f;

    public StormSwell Storms => storms;

    void FollowStorms(Camera cam)
    {
        var sky = theSky.InScene;
        if (cam == null || sky == null || !sky.driveSea || flat || !Application.isPlaying)
        {
            waves.storms = null;
            return;
        }
        var view = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
        double now = GameClock.World;
        using (Cost.Of("Sea.StormsAhead")) GatherStormsAhead(sky.seed, view);
        if (now - stormsLooked >= StormsLookEvery || now < stormsLooked)
        {
            stormsLooked = now;
            using (Cost.Of("Sea.Storms")) storms.Find(sky.seed, Pace.WeatherNow, Pace.Settings, view);
            advancedTo = double.NaN;
        }
        else using (Cost.Of("Sea.StormsFollow")) storms.Follow(Pace.WeatherNow, Pace.Settings, view);
        waves.storms = storms.count > 0 ? storms : null;
    }

    System.Threading.Tasks.Task<StormSwell.Gathered> stormsAhead;

    void GatherStormsAhead(int seed, Vector2 view)
    {
        if (stormsAhead != null)
        {
            if (!stormsAhead.IsCompleted) return;
            if (!stormsAhead.IsFaulted) storms.Offer(stormsAhead.Result);
            stormsAhead = null;
            return;
        }
        double weather = Pace.WeatherNow;
        var pace = Pace.Settings;
        if (GameClock.Scripted || storms.HasAhead || !storms.Due(seed, weather, pace, view)) return;
        stormsAhead = System.Threading.Tasks.Task.Run(() => StormSwell.GatherAhead(seed, weather, pace, view));
    }

    void FindBend(Camera cam)
    {
        if (cam == null) return;
        var view = new Vector2(cam.transform.position.x, cam.transform.position.z);
        double now = GameClock.World;
        if (now - bendLooked < BendLooksEvery && (view - bendView).sqrMagnitude < BendLooksPast * BendLooksPast && bendView.x != float.MaxValue) return;
        bendLooked = now;
        bendView = view;
        var isles = SeaFaces.Islands;
        bendFound.Find(isles.Here ? isles.Seed : seed, view, weather.swellToward);
        if (!bend.Same(bendFound))
        {
            bend.CopyFrom(bendFound);
            advancedTo = double.NaN;
        }
        waves.bend = weather.swellHeight > 0.01f && !flat ? bend : null;
        FindWindShadow(isles.Here ? isles.Seed : seed, view);
    }
    Vector4[] gust => windGusts.waves;
    double gustsAt = double.NaN;

    void Gusts(double now)
    {
        windGusts.Set(seed, now);
        gustsAt = now;
        BlowWindShadow(now);
    }

    float OpenGust(Vector3 at)
    {
        double now = GameClock.Now;
        if (now != gustsAt) Gusts(now);
        return windGusts.At(at, weather.gusts);
    }

    public float Gust(Vector3 at)
    {
        float open = OpenGust(at);
        return WindTurned.Share(at, weather.Wind, Shadowed ? windShadow.Gust(open, new Vector2(at.x, at.z)) : open);
    }

    public Vector3 WindAt(Vector3 at) => CavesHere.At(at) is { } cave ? cave.Air(at) : WindTurned.At(at, weather.Wind, Shadowed ? ShadowedWind(at) : weather.Wind * OpenGust(at));

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity) => SeaSampler.Sample(this, places, n, height, velocity);

    public float HeightAt(Vector3 at) => Sample(at).height;

    public float MeshSpacingAt(Vector3 at) => SpacingOut(FromOrigin(at));

    float FromOrigin(Vector3 at) => Mathf.Max(Mathf.Abs((float)(at.x - originX)), Mathf.Abs((float)(at.z - originZ)));

    float SpacingOut(float r) => SeaRings.Spacing(r, fineStep, fineHalf, growth, Mathf.Max(meshHeight, 0f));

    public float UndrawnMost(Vector3 eye, float within) =>
        SeaPublished.UndrawnMost(Waves, SpacingOut(FromOrigin(eye) + within)) * (roughKnown ? SeaPublished.RoughMost(roughBy) : 1f);

    public float UndrawnHeight(Vector3 at)
    {
        var w = Waves;
        float spacing = MeshSpacingAt(at);
        float x = (float)(at.x - originX), z = (float)(at.z - originZ);
        return SeaPublished.Undrawn(w, spacing, x, z) * Rough(at);
    }

    void OnEnable()
    {
        Instance = this;
        BuildMesh();
        if (!Application.isPlaying) RenderPipelineManager.beginCameraRendering += DrawnFor;
        Sky.Felt += FeelWeather;
        Sky.Framed += FollowWeather;
        Sky.RainFallHere = RainFallAtEye;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= DrawnFor;
        Sky.Felt -= FeelWeather;
        Sky.Framed -= FollowWeather;
        if (Instance == this) Instance = null;
        if (stream != null) SeaStream.None();
        SeaSampler.Release();
        if (detail != null)
        {
            if (Application.isPlaying) Destroy(detail);
            else DestroyImmediate(detail);
        }
        detail = null;
        if (lace != null)
        {
            if (Application.isPlaying) Destroy(lace);
            else DestroyImmediate(lace);
        }
        lace = null;
        if (noise != null)
        {
            if (Application.isPlaying) Destroy(noise);
            else DestroyImmediate(noise);
        }
        noise = null;
        if (surface != null)
        {
            if (Application.isPlaying) Destroy(surface);
            else DestroyImmediate(surface);
        }
        surface = null;
    }

    void OnValidate() => memory.settled = memory.hasTarget = false;

    public void SettleWaves() => memory.settled = memory.hasTarget = false;

    public void LookAfresh()
    {
        memory.settled = memory.hasTarget = memory.remembered = false;
        stormsLooked = double.NegativeInfinity;
        storms.Forget();
        stormsAhead = null;
        bendLooked = double.NegativeInfinity;
        bendView = new Vector2(float.MaxValue, float.MaxValue);
    }

    double SeaMemory.IPasts.Ahead => GameClock.Ahead;

    float SeaMemory.IPasts.Runs => PlansAway.Runs;

    bool rememberedWithout;
    int hoursMoved;

    void HoursFollowed()
    {
        if (pastFrom == null) return;
        _ = pastFrom.HoursHad;
        if (hoursMoved == pastFrom.HoursMoved) return;
        hoursMoved = pastFrom.HoursMoved;
        memory.remembered = false;
    }

    void SeaMemory.IPasts.Remember(long tick, float[] into)
    {
        using var cost = Cost.Of("Sea.Remember");
        int missed = PlansAway.MissedWaitedFor;
        if (pastFrom != null) pastFrom.PastsToBeAsked();
        SeaPastsAtOnce.Fill(past, tick * SeaMemory.Tick, memory.pasts);
        rememberedWithout |= PlansAway.MissedWaitedFor != missed;
        waves.Remembered(memory.pasts, into, memory.scratch);
    }

    void Start() => ReadyBeforeBoatsAreLaid();

    void ReadyBeforeBoatsAreLaid()
    {
        var cam = ViewCamera();
        FindBend(cam);
        FollowStorms(cam);
        Follow(cam);
        advancedTo = double.NaN;
    }

    void Update()
    {
        using var cost = Cost.Of("Sea.Update");
        Instance = this;
        using (Cost.Of("Sea.Bend")) FindBend(ViewCamera());
        FollowStorms(ViewCamera());
        using (Cost.Of("Sea.Follow")) Follow(ViewCamera());
        using (Cost.Of("Sea.Publish")) Publish();
        if (SeaStream.On && ViewCamera() is { } looks) (stream ??= new SeaStream()).Show(seed, looks.transform.position);
    }

    void DrawnFor(ScriptableRenderContext context, Camera cam)
    {
        if (Application.isPlaying || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)) return;
        Instance = this;
        var own = weather;
        if (theSky.Here) weather = theSky.InScene.WeatherAsPlayed(own);
        Follow(cam);
        Publish();
        if (SmallWaves.InEditor != null) SmallWaves.InEditor.Work();
        weather = own;
    }

    public int TornWaves(Vector4[] longer, Vector4[] shortWay, Vector4[] shortFold) => FoamTorn.Waves(waveA, waveB, Waves.drawn, shown.windToward, longer, shortWay, shortFold);

    readonly SeaFromHigh.Crossing crossing = new();
    SeaWeather shown;
    bool shownKnown;

    void Publish()
    {
        var w = Waves;
        bool follows = shownKnown && Application.isPlaying;
        shown = follows ? SeaDrift.Follows(shown, weather, GameClock.Step) : weather;
        shareShown = follows ? Mathf.Lerp(shareShown, shadowedShare, SeaDrift.Followed(GameClock.Step)) : shadowedShare;
        shownKnown = true;
        SeaPublished.Waves(w, waveA, waveB, seamTurn);
        Shader.SetGlobalVectorArray(WaveAId, waveA);
        Shader.SetGlobalVectorArray(WaveBId, waveB);
        Shader.SetGlobalVectorArray(SeamTurnId, seamTurn);
        Shader.SetGlobalVector(SeamId, SeaPublished.Seam(w, originX));
        if (w.bend != null) w.bend.Pack(bendPacked);
        else System.Array.Clear(bendPacked, 0, bendPacked.Length);
        SeaPublished.Spread(bendPacked, bendShown);
        Shader.SetGlobalVectorArray(BendId, bendShown);
        if (w.storms != null) w.storms.Pack(stormPacked);
        else System.Array.Clear(stormPacked, 0, stormPacked.Length);
        SeaPublished.Spread(stormPacked, stormShown);
        Shader.SetGlobalVectorArray(StormBendId, stormShown);
        Shader.SetGlobalInt(CountId, w.drawn);
        int farCount = FarWaves.Pick(waveA, waveB, w.drawn, Settings.Detail, farPicked);
        FarWaves.Packed(waveA, waveB, farPicked, farCount, farA, farB);
        var viewer = ViewCamera();
        float eyeOver = viewer != null ? viewer.transform.position.y - level : 0f;
        bool fromHigh = SeaFromHigh.Drawn(SeaBlue.Shown, eyeOver);
        if (fromHigh)
        {
            crossing.Follow(shown.windToward, w.SignificantHeight, Application.isPlaying ? GameClock.Step : float.MaxValue);
            farCount = crossing.Into(w.SignificantHeight, GameClock.Now, originX, originZ, farA, farB, farCount);
        }
        Shader.SetKeyword(CompiledIn.FromHigh, fromHigh);
        Shader.SetGlobalVector(FromHighId, SeaFromHigh.Packed(SeaBlue.Shown, eyeOver));
        Shader.SetGlobalVectorArray(FarAId, farA);
        Shader.SetGlobalVectorArray(FarBId, farB);
        Shader.SetGlobalVector(FarWavesId, FarWaves.Packed(farCount, true));
        Shader.SetGlobalVector(FarCapsId, FarWaves.Caps);
        Shader.SetGlobalVector(FarPixelsId, FarWaves.Pixels);
        Shader.SetGlobalVector(OriginId, new Vector4((float)originX, (float)originZ, 0f, 0f));
        Shader.SetGlobalFloat(LevelId, level);
        Shader.SetGlobalVector(FineId, new Vector4(fineStep, fineHalf, growth, Mathf.Max(meshHeight, 0f)));
        Shader.SetGlobalVector(FarId, new Vector4(Reach.SeaReach, SeaRings.FarGrowth - growth, meshReach, 0f));
        Shader.SetGlobalFloat(HsId, w.SignificantHeight);
        var surf = w.SurfNow(level);
        Shader.SetGlobalVector(SurfId, new Vector4(surf.periodA, surf.periodB, surf.blend, surf.on ? 1f : 0f));
        Shader.SetGlobalVector(SurfPhaseId, new Vector4(surf.phaseA, surf.phaseB, surf.toward.x, surf.toward.y));
        Shader.SetGlobalVector(SurfWashId, new Vector4(surf.washA, surf.washB, 0f, 0f));

        Gusts(GameClock.Now);
        Shader.SetGlobalVectorArray(GustId, gust);
        Shader.SetGlobalFloat(GustsId, WindGusts.Capped(shown.gusts));
        PublishWindShadow();

        if (detail == null) detail = Detail(seed);
        var toward = SeaDrift.Toward(shown.windToward);
        float speed = shown.WindSpeed, run = SeaDrift.Run(speed);
        float dt = drift.Drift(toward, run, GameClock.Now);
        Shader.SetGlobalTexture(DetailId, detail);
        if (lace == null) lace = Lace(seed);
        Shader.SetGlobalTexture(LaceId, lace);
        if (noise == null) noise = Noise();
        Shader.SetGlobalTexture(NoiseId, noise);
        if (detailKept != null) Shader.SetGlobalFloatArray(DetailKeptId, detailKept);
        Shader.SetGlobalVector(WindId, new Vector4(toward.x, toward.y, shown.windStrength, speed));
        SetRough();
        CalmWater.Publish(this, eyeOver);
        PublishWhirlpools();
        Shader.SetGlobalVector(DriftAId, drift.A);
        Shader.SetGlobalVector(DriftBId, drift.B);
        Shader.SetGlobalVector(DriftCId, drift.C);
        drift.Streaks(toward, run, dt, out var streakA, out var streakB);
        Shader.SetGlobalVector(StreakAId, streakA);
        Shader.SetGlobalVector(StreakBId, streakB);
        Shader.SetGlobalFloat(MurkId, SeaDrift.Murk(murk, w.SignificantHeight));
        LooksDrawn(SeaLooks.Drawn(SeaBlue.Shown, FoamTorn.Switched, SeaGlow.Switched, Sky.MoonSilverStrength));
        Shader.SetGlobalFloat(BlueId, SeaBlue.Shown);
        if (SeaLamp.Lit) Shader.SetGlobalVector(LampId, SeaLamp.Held);
        Shader.SetGlobalVector(BeachId, new Vector4(BeachLook.Shown, 0f, 0f, 0f));
        Shader.SetGlobalVector(GlowId, SeaGlow.Shown(SeaGlow.Switched, SeaGlow.Thickness));
    }

    [System.NonSerialized] string looksDrawn;

    void LooksDrawn(string asked)
    {
        bool air = AirLooks.Drawn(Sky.FogDriftsStrength, UnderwaterClear.Shown);
        string keyword = SeaLooks.For(asked, BeachLook.Shown > 0f || air, Sky.DuskSteady, manyStars: ManyStars.Switched, lamp: SeaLamp.Lit, low: Settings.Detail <= 0);
        if (looksDrawn == keyword) return;
        if (AllLooks.DrawnByTheMix(asked, keyword) is string said) Debug.Log(said);
        looksDrawn = keyword;
        foreach (string k in SeaLooks.Every)
        {
            if (k == keyword) Shader.EnableKeyword(k);
            else Shader.DisableKeyword(k);
        }
    }

    static Texture2D Lace(int seed)
    {
        const int n = SeaTextures.Side;
        var pixels = SeaTextures.LacePixels(seed);
        var texture = new Texture2D(n, n, TextureFormat.RGHalf, true, true)
        {
            name = "Sea lace", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4,
            hideFlags = HideFlags.DontSave,
        };
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }

    static Texture2D Noise()
    {
        const int n = SeaTextures.Side;
        var texture = new Texture2D(n, n, TextureFormat.RHalf, false, true)
        {
            name = "Sea noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, anisoLevel = 0, hideFlags = HideFlags.DontSave,
        };
        texture.SetPixels(SeaTextures.NoisePixels());
        texture.Apply(false, true);
        return texture;
    }

    static Texture2D Detail(int seed)
    {
        const int n = SeaTextures.Side;
        var pixels = SeaTextures.DetailPixels(seed, out var kept);
        detailKept = kept;
        var texture = new Texture2D(n, n, TextureFormat.RGBAHalf, true, true)
        {
            name = "Sea detail", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8,
            hideFlags = HideFlags.DontSave,
        };
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }

    void Follow(Camera cam)
    {
        if (surface == null) BuildMesh();
        if (surface == null) return;
        if (cam == null) return;
        var t = cam.transform;
        float height = SeaRings.HeightStep(t.position.y - level, meshHeight), reach = SeaRings.ReachFor(WorldShapes.Now);
        Rings(reach, height);
        var ahead = Vector3.ProjectOnPlane(t.forward, Vector3.up);
        ahead = ahead.sqrMagnitude > 1e-4f ? ahead.normalized : Vector3.zero;
        var centre = t.position + ahead * Mathf.Min(fineHalf * 0.4f, 20f);
        float snap = fineStep * 2f;
        surface.transform.position = new Vector3(Mathf.Round(centre.x / snap) * snap, level, Mathf.Round(centre.z / snap) * snap);
        if (surfaceRenderer.forceRenderingOff != ShutIn.Now) surfaceRenderer.forceRenderingOff = ShutIn.Now;
        originX = surface.transform.position.x;
        originZ = surface.transform.position.z;
    }

    static Camera ViewCamera()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && UnityEditor.SceneView.lastActiveSceneView != null)
            return UnityEditor.SceneView.lastActiveSceneView.camera;
#endif
        return Camera.main;
    }

    void BuildMesh()
    {
        if (material == null) return;
        if (surface != null) return;
        surface = new GameObject("Sea surface") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        surface.transform.SetParent(transform, false);
        surface.AddComponent<MeshFilter>();
        surfaceRenderer = surface.AddComponent<MeshRenderer>();
        surfaceRenderer.sharedMaterial = material;
        surfaceRenderer.shadowCastingMode = ShadowCastingMode.Off;
        Rings(SeaRings.ReachFor(WorldShapes.Now), 0f);
    }

    void Rings(float reach, float height)
    {
        if (mesh != null && height == meshHeight && reach == meshReach) return;
        if (reach != meshReach || !meshes.TryGetValue(height, out var next))
        {
            grids ??= new SeaGridsAhead((far, high) => SeaGridsAhead.Of(fineStep, fineHalf, far, growth, high));
            if (!grids.Ready(reach, height, mesh == null || !Application.isPlaying, out var grid)) return;
            if (reach != meshReach) Forget();
            meshes[height] = next = Meshed(grid, reach);
        }
        (mesh, meshReach, meshHeight) = (next, reach, height);
        surface.GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    static Mesh Meshed(SeaGridsAhead.Grid grid, float reach) => new()
    {
        name = "Sea", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave,
        vertices = grid.positions, normals = grid.normals, triangles = grid.triangles,
        bounds = new Bounds(Vector3.zero, new Vector3(reach * 2f, 40f + 2f * WorldShapes.Now.Drop(reach * 1.5f, 0f), reach * 2f)),
    };

    void Forget()
    {
        foreach (var old in meshes.Values)
            if (Application.isPlaying) Destroy(old);
            else DestroyImmediate(old);
        meshes.Clear();
    }
}
