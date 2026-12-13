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
public partial class Sea : MonoBehaviour, IWaterSurface, IBreakingWater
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

    /// <summary>The sea in the scene, if there is one.</summary>
    internal static Sea Instance { get; private set; }

    /// <summary>The sea mesh's place (x, z): what the waves, and the small waves' squares, are measured from.</summary>
    public (double x, double z) Origin => (originX, originZ);

    /// <summary>The weather here at a time on the shared clock, when the weather drives the sea (Sky sets
    /// it): the sea remembers the wind's last minutes through it. Null when the wind is set by hand.</summary>
    public System.Func<double, SeaWeather> past;

    // How often (s on the shared clock) the remembered sea is worked out; between, it is blended.
    const double Tick = 1.0;

    readonly SeaWaves waves = new();
    double advancedTo = double.NaN, originX, originZ, advancedX, advancedZ;
    // The bank's energies now; the sea a steady wind would raise (by hand); the remembered sea at this
    // tick and the next.
    readonly float[] energy = new float[SeaWaves.BankSize], target = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
    readonly SeaWeather[] pasts = new SeaWeather[SeaWaves.Lags.Length];
    float[] tickNow = new float[SeaWaves.BankSize], tickNext = new float[SeaWaves.BankSize];
    long mixedTick;
    SeaWeather mixedWeather, targetWeather;
    int mixedSeed, targetSeed;
    bool settled, remembered, mixedFlat, hasTarget;

    Mesh mesh;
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
    static readonly int LaceId = Shader.PropertyToID("_SeaLace");
    static readonly int DetailKeptId = Shader.PropertyToID("_SeaDetailKept");
    static readonly int DetailId = Shader.PropertyToID("_SeaDetail"), WindId = Shader.PropertyToID("_SeaWind"),
        DriftAId = Shader.PropertyToID("_SeaDriftA"), DriftBId = Shader.PropertyToID("_SeaDriftB"),
        DriftCId = Shader.PropertyToID("_SeaDriftC"), MurkId = Shader.PropertyToID("_SeaMurk");
    // The small waves' texture, and how far each of the shader's five layers of it has drifted (in tiles).
    Texture2D detail, lace;
    readonly Vector2[] drifted = new Vector2[5];
    // Each layer's tile (m), turn (degrees), share of the ripples' speed, and drift across the wind (m/s):
    // the same sizes and turns as Sea.shader's.
    static readonly float[] LayerSize = { 9f, 9f, 3.7f, 3.7f, 1.3f }, LayerTurn = { 0f, 36f, 31f, 110f, 67f },
        LayerSpeed = { 1f, 0.7f, 1.25f, 0.85f, 1.6f }, LayerAcross = { 0.1f, -0.12f, -0.09f, 0.11f, 0.05f };
    double driftedAt = double.NaN;
    float streaked;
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

    readonly int[] farPicked = new int[FarWaves.PickMost];
    readonly Vector4[] farA = new Vector4[FarWaves.PickMost], farB = new Vector4[FarWaves.PickMost];
    readonly Vector4[] waveA = new Vector4[SeaWaves.MaxDrawn], waveB = new Vector4[SeaWaves.MaxDrawn], seamTurn = new Vector4[SeaWaves.MaxDrawn];

    /// <summary>The waves as they are now on the shared clock.</summary>
    public SeaWaves Waves
    {
        get
        {
            double now = GameClock.Now;
            if (settled && now == advancedTo && originX == advancedX && originZ == advancedZ && mixedSeed == seed
                && mixedFlat == flat && Same(mixedWeather, weather)) return waves;
            using (Cost.Of("Sea.Mix")) Mix(now);
            waves.Set(energy, weather);
            if (flat) waves.LayFlat();
            waves.Advance(now, originX, originZ);
            advancedTo = now;
            advancedX = originX;
            advancedZ = originZ;
            mixedFlat = flat;
            return waves;
        }
    }

    /// <summary>The surface's height (world y) at a point, and the water's velocity there.</summary>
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
        if (!SeaHeightSources.CanBreak) return;
        using var cost = Cost.Of("SeaHeightSources.Breaking");
        double world = GameClock.World;
        for (int i = 0; i < n; i++) into[i] = Mathf.Max(into[i], SeaHeightSources.BreakingAt(at[i], world));
    }

    public Unity.Jobs.JobHandle BreakingAhead(Vector3[] at, int n, Unity.Collections.NativeArray<Unity.Mathematics.float4> waves, Unity.Collections.NativeArray<float> phases, Unity.Collections.NativeArray<Unity.Mathematics.float2> places, Unity.Collections.NativeArray<float> result) =>
        BreakersForJobs.Schedule(Waves, originX, originZ, weather.windStrength, at, n, waves, phases, places, result);

    // The sea under a storm (D12): the weather's storms are over places, and the sea there is rougher
    // than where the view is; out from under one, calmer. Every wave of the bank stands that many
    // times as high there, in the shader (SeaWaves.hlsl, SeaRough) and here alike, so a boat over
    // there floats on the water drawn there. (As far as steepness lets the same waves be scaled: half
    // to twice. A storm's own long waves come only when the view, and the bank, are under it.)
    readonly float[] roughBy = new float[9];
    float stormHere;
    bool roughKnown;

    /// <summary>How many times as high the waves stand at a place as where the view is.</summary>
    public float Rough(Vector3 at)
    {
        var sky = theSky;
        if (!roughKnown || !sky.Here || !sky.HasStorms) return 1f;
        float d = Mathf.Clamp((sky.StormAt(new Vector2(at.x, at.z)) - stormHere) * 4f + 4f, 0f, 7.999f);
        int i = (int)d;
        return Mathf.Lerp(roughBy[i], roughBy[i + 1], d - i);
    }

    void SetRough()
    {
        var sky = theSky;
        var cam = Camera.main;
        roughKnown = sky.Here && sky.HasStorms && cam != null;
        if (roughKnown) stormHere = sky.StormAt(new Vector2(cam.transform.position.x, cam.transform.position.z));
        // (As the shader's foam and whitecaps have it: a storm is 2.6 strengths more wind.)
        for (int i = 0; i < 9; i++) roughBy[i] = SeaWaves.Higher(weather.windStrength, 2.6f * (i - 4) * 0.25f);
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

    // Gusts (D12): the wind's speed rises and falls in patches a hundred metres and more across, which
    // drift the way the clouds do (the steering way), so they are seen coming over the water before
    // they are felt. A few long waves of "more wind, less wind" fixed by the seed, on the shared clock:
    // the same gust for every player, and the same in the shader (dark ruffled patches).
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
        var view = new Vector2(cam.transform.position.x, cam.transform.position.z);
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
    }
    Vector4[] gust => windGusts.waves;
    double gustsAt = double.NaN;

    void Gusts(double now)
    {
        windGusts.Set(seed, now);
        gustsAt = now;
    }

    /// <summary>How much more or less than its steady speed the wind blows at a place now (1 is steady).</summary>
    public float Gust(Vector3 at)
    {
        double now = GameClock.Now;
        if (now != gustsAt) Gusts(now);
        return windGusts.At(at, weather.gusts);
    }

    /// <summary>The wind at a place now (m/s, world space): the steady wind and its gusts.</summary>
    public Vector3 WindAt(Vector3 at) => weather.Wind * Gust(at);

    /// <summary>The surface's height (world y) and the water's velocity at each of the first n places, all at
    /// once on the worker threads (SeaSampler): for a hull's corners.</summary>
    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity) => SeaSampler.Sample(this, places, n, height, velocity);

    /// <summary>The surface's height (world y) at a point.</summary>
    public float HeightAt(Vector3 at) => Sample(at).height;

    public float MeshSpacingAt(Vector3 at)
    {
        float r = Mathf.Max(Mathf.Abs((float)(at.x - originX)), Mathf.Abs((float)(at.z - originZ)));
        return SeaRings.Spacing(r, fineStep, fineHalf, growth, Mathf.Max(meshHeight, 0f));
    }

    public float UndrawnHeight(Vector3 at)
    {
        var w = Waves;
        float spacing = MeshSpacingAt(at);
        float x = (float)(at.x - originX), z = (float)(at.z - originZ);
        float undrawn = 0f;
        for (int i = 0; i < w.count; i++)
        {
            var wave = w.waves[i];
            float missing = 1f - Mathf.Clamp01((2f * Mathf.PI / wave.k / spacing - 2f) * 0.5f);
            if (missing <= 0f) continue;
            undrawn += missing * wave.a * Mathf.Sin(wave.k * (wave.dir.x * x + wave.dir.y * z) - w.phase[i]);
        }
        return undrawn * Rough(at);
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
        if (surface != null)
        {
            if (Application.isPlaying) Destroy(surface);
            else DestroyImmediate(surface);
        }
        surface = null;
    }

    void OnValidate() => settled = hasTarget = false;

    public void SettleWaves() => settled = hasTarget = false;

    public void LookAfresh()
    {
        settled = hasTarget = remembered = false;
        stormsLooked = double.NegativeInfinity;
        storms.Forget();
        stormsAhead = null;
        bendLooked = double.NegativeInfinity;
        bendView = new Vector2(float.MaxValue, float.MaxValue);
    }

    // The bank's energies at a time.
    void Mix(double now)
    {
        if (mixedSeed != seed) settled = remembered = false;
        waves.Bank(seed);
        if (past != null)
        {
            // The remembered sea at whole ticks of the shared clock, blended between: the same on every machine.
            // (Update and FixedUpdate read the clock a little apart: a time just outside the tick keeps it.)
            // (By the world's time, as the weather goes: hurried on, the sea follows the hurried weather.)
            double world = now + GameClock.Ahead;
            long tick = (long)System.Math.Floor(world / Tick);
            if (remembered && world / Tick > mixedTick - 0.1 && world / Tick < mixedTick + 1.1) tick = mixedTick;
            if (!remembered || tick != mixedTick)
            {
                if (remembered && tick == mixedTick + 1) (tickNow, tickNext) = (tickNext, tickNow);
                else Remember(tick, tickNow);
                Remember(tick + 1, tickNext);
                mixedTick = tick;
                remembered = true;
            }
            float f = (float)(world / Tick - tick);
            for (int i = 0; i < energy.Length; i++) energy[i] = Mathf.Max(0f, Mathf.LerpUnclamped(tickNow[i], tickNext[i], f));
            hasTarget = false;
        }
        else
        {
            remembered = false;
            if (!hasTarget || targetSeed != seed || !Same(targetWeather, weather))
            {
                waves.WindSea(weather, target);
                targetWeather = weather;
                targetSeed = seed;
                hasTarget = true;
            }
            float dt = Mathf.Abs((float)(now - advancedTo));
            // By hand: at once out of Play mode and the first time, else eased over a few seconds.
            float k = settled && Application.isPlaying && dt < 1f ? 1f - Mathf.Exp(-dt / 3f) : 1f;
            for (int i = 0; i < energy.Length; i++) energy[i] += (target[i] - energy[i]) * k;
        }
        mixedSeed = seed;
        mixedWeather = weather;
        settled = true;
    }

    // The sea at a tick: for each band, the wind seas of the last minutes' winds, weighted by how long
    // that band remembers.
    void Remember(long tick, float[] into)
    {
        using var cost = Cost.Of("Sea.Remember");
        SeaPastsAtOnce.Fill(past, tick * Tick, pasts);
        waves.Remembered(pasts, into, scratch);
    }

    static bool Same(in SeaWeather a, in SeaWeather b) =>
        a.windStrength == b.windStrength && a.seaBelow == b.seaBelow && a.gusts == b.gusts && a.windToward == b.windToward && a.swellHeight == b.swellHeight
        && a.swellLength == b.swellLength && a.swellToward == b.swellToward;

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

    // The waves to the shader, as globals, so anything drawn with the sea's maths (the sea, later foam
    // and spray) agrees with it.
    void Publish()
    {
        var w = Waves;
        for (int i = 0; i < SeaWaves.MaxDrawn; i++)
        {
            if (i < w.drawn)
            {
                var wave = w.waves[i];
                waveA[i] = new Vector4(wave.dir.x, wave.dir.y, wave.k, wave.a);
                waveB[i] = new Vector4(wave.q, w.phase[i], wave.omega, wave.tag);
                seamTurn[i] = w.SeamTurn(i);
            }
            else
            {
                waveA[i] = new Vector4(1f, 0f, 1f, 0f);
                waveB[i] = Vector4.zero;
                seamTurn[i] = new Vector4(1f, 0f, 0f, 0f);
            }
        }
        Shader.SetGlobalVectorArray(WaveAId, waveA);
        Shader.SetGlobalVectorArray(WaveBId, waveB);
        Shader.SetGlobalVectorArray(SeamTurnId, seamTurn);
        bool seamSeen = System.Math.Abs(originX + (w.SeamEast ? 0.0 : World.Around) - World.East) < World.SeamBand + Reach.SeaReach;
        Shader.SetGlobalVector(SeamId, new Vector4(World.East - World.SeamBand, 0.5f / World.SeamBand, w.SeamEast ? 0f : World.Around, seamSeen ? (w.SeamEast ? 1f : -1f) : 0f));
        if (w.bend != null) w.bend.Pack(bendPacked);
        else System.Array.Clear(bendPacked, 0, bendPacked.Length);
        for (int i = 0; i < bendShown.Length; i++) bendShown[i] = new Vector4(bendPacked[i * 4], bendPacked[i * 4 + 1], bendPacked[i * 4 + 2], bendPacked[i * 4 + 3]);
        Shader.SetGlobalVectorArray(BendId, bendShown);
        if (w.storms != null) w.storms.Pack(stormPacked);
        else System.Array.Clear(stormPacked, 0, stormPacked.Length);
        for (int i = 0; i < stormShown.Length; i++) stormShown[i] = new Vector4(stormPacked[i * 4], stormPacked[i * 4 + 1], stormPacked[i * 4 + 2], stormPacked[i * 4 + 3]);
        Shader.SetGlobalVectorArray(StormBendId, stormShown);
        Shader.SetGlobalInt(CountId, w.drawn);
        int farCount = FarWaves.Pick(waveA, waveB, w.drawn, Settings.Detail, farPicked);
        FarWaves.Packed(waveA, waveB, farPicked, farCount, farA, farB);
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
        Shader.SetGlobalFloat(GustsId, WindGusts.Capped(weather.gusts));

        // The ripples: they run with the wind, far slower than it, each layer at its own pace so they
        // never move as one sheet. (For looks, and kept on this machine: the wind turning must not swing
        // the pattern round the world's middle, so each layer is carried along, not laid out afresh.)
        if (detail == null) detail = Detail(seed);
        var toward = weather.windToward.sqrMagnitude > 1e-6f ? weather.windToward.normalized : Vector2.right;
        float speed = weather.WindSpeed, run = 0.25f + 0.05f * speed;
        double now = GameClock.Now;
        float dt = double.IsNaN(driftedAt) ? 0f : Mathf.Clamp((float)(now - driftedAt), 0f, 0.25f);
        driftedAt = now;
        for (int i = 0; i < drifted.Length; i++)
        {
            var move = (toward * (run * LayerSpeed[i]) + new Vector2(-toward.y, toward.x) * LayerAcross[i]) * dt;
            float a = LayerTurn[i] * Mathf.Deg2Rad, c = Mathf.Cos(a), sn = Mathf.Sin(a);
            // The ripples move with the wind, so the texture slides the other way under a fixed point.
            var d = drifted[i] - new Vector2(move.x * c - move.y * sn, move.x * sn + move.y * c) / LayerSize[i];
            drifted[i] = new Vector2(Mathf.Repeat(d.x, 1f), Mathf.Repeat(d.y, 1f));
        }
        Shader.SetGlobalTexture(DetailId, detail);
        if (lace == null) lace = Lace(seed);
        Shader.SetGlobalTexture(LaceId, lace);
        if (detailKept != null) Shader.SetGlobalFloatArray(DetailKeptId, detailKept);
        Shader.SetGlobalVector(WindId, new Vector4(toward.x, toward.y, weather.windStrength, speed));
        SetRough();
        CalmWater.Publish(this);
        PublishWhirlpools();
        Shader.SetGlobalVector(DriftAId, new Vector4(drifted[0].x, drifted[0].y, drifted[1].x, drifted[1].y));
        Shader.SetGlobalVector(DriftBId, new Vector4(drifted[2].x, drifted[2].y, drifted[3].x, drifted[3].y));
        Shader.SetGlobalVector(DriftCId, new Vector4(drifted[4].x, drifted[4].y, 0f, 0f));
        // Foam streaks run down the wind: drawn along the two of sixteen fixed ways nearest the wind's,
        // each with its share, so the lines never swing round as the wind turns.
        float windAngle = Mathf.Atan2(toward.y, toward.x) / (Mathf.PI * 2f) * 16f;
        float slot = Mathf.Floor(windAngle), share = windAngle - slot;
        streaked = Mathf.Repeat(streaked + run * 4f * dt, 46f);
        for (int i = 0; i < 2; i++)
        {
            float a = (slot + i) / 16f * Mathf.PI * 2f;
            Shader.SetGlobalVector(i == 0 ? StreakAId : StreakBId, new Vector4(Mathf.Cos(a), Mathf.Sin(a), i == 0 ? 1f - share : share, streaked));
        }
        // Murk: a high sea stirs the water up, so you see less far into it.
        Shader.SetGlobalFloat(MurkId, murk * (1f + 1.2f * Mathf.Clamp01((w.SignificantHeight - 1f) / 2.5f)));
    }

    // The small waves, painted from numbers (D2): a few dozen waves running every way, each a whole
    // number of times across the tile so it repeats without a seam. rg the slope (x, z), scaled so its
    // usual size is 1; b the height, 0 to 1. The shader lays it at sizes and turns that never line up.
    // Foam's pattern, painted from numbers (D2): bubbles packed together, as foam is. r: 0 on the walls
    // between big bubbles, 1 in their middles; g: the same for small bubbles. Fading foam goes from the
    // bubbles' middles first, so what is left is strings along the walls: lace. It tiles.
    static Texture2D Lace(int seed)
    {
        const int n = 256;
        var pixels = new Color[n * n];
        var cells = new[] { 9, 29 };
        var value = new float[2][];
        for (int layer = 0; layer < 2; layer++)
        {
            int c = cells[layer];
            var points = new Vector2[c * c];
            for (int j = 0; j < c; j++)
                for (int i = 0; i < c; i++)
                    points[j * c + i] = new Vector2(i + 0.1f + 0.8f * Unit(seed, 5000 + layer * 4000 + (j * c + i) * 2), j + 0.1f + 0.8f * Unit(seed, 5001 + layer * 4000 + (j * c + i) * 2));
            var v = value[layer] = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var at = new Vector2((x + 0.5f) * c / n, (y + 0.5f) * c / n);
                    int ci = (int)at.x, cj = (int)at.y;
                    float nearest = 9f, next = 9f;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            int i = ci + di, j = cj + dj;
                            var point = points[(j + c) % c * c + (i + c) % c] + new Vector2(i - (i + c) % c, j - (j + c) % c);
                            float d = (point - at).magnitude;
                            if (d < nearest) { next = nearest; nearest = d; }
                            else if (d < next) next = d;
                        }
                    v[y * n + x] = Mathf.Clamp01((next - nearest) * 1.6f);
                }
        }
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(value[0][i], value[1][i], 0f, 1f);
        var texture = new Texture2D(n, n, TextureFormat.RGHalf, true, true)
        {
            name = "Sea lace", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4,
            hideFlags = HideFlags.DontSave,
        };
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }

    static Texture2D Detail(int seed)
    {
        const int n = 256, count = 56;
        var height = new float[n * n];
        var sx = new float[n * n];
        var sz = new float[n * n];
        var cu = new float[n];
        var su = new float[n];
        var cv = new float[n];
        var sv = new float[n];
        for (int w = 0; w < count; w++)
        {
            float angle = Unit(seed, w * 3) * Mathf.PI * 2f;
            float cycles = Mathf.Lerp(2f, 34f, Mathf.Pow(Unit(seed, w * 3 + 1), 1.4f));
            int kx = Mathf.RoundToInt(cycles * Mathf.Cos(angle)), kz = Mathf.RoundToInt(cycles * Mathf.Sin(angle));
            if (kx == 0 && kz == 0) kx = 2;
            float k = Mathf.Sqrt(kx * kx + kz * kz), a = 1f / Mathf.Pow(k, 1.6f), phase = Unit(seed, w * 3 + 2) * Mathf.PI * 2f;
            for (int i = 0; i < n; i++)
            {
                float fu = 2f * Mathf.PI * kx * i / n + phase, fv = 2f * Mathf.PI * kz * i / n;
                cu[i] = Mathf.Cos(fu);
                su[i] = Mathf.Sin(fu);
                cv[i] = Mathf.Cos(fv);
                sv[i] = Mathf.Sin(fv);
            }
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    // cos and sin of (fu + fv).
                    float c = cu[x] * cv[y] - su[x] * sv[y], sn = su[x] * cv[y] + cu[x] * sv[y];
                    int at = y * n + x;
                    height[at] += a * c;
                    sx[at] -= a * kx * sn;
                    sz[at] -= a * kz * sn;
                }
        }
        float low = float.MaxValue, high = float.MinValue, sumSq = 0f;
        for (int i = 0; i < height.Length; i++)
        {
            low = Mathf.Min(low, height[i]);
            high = Mathf.Max(high, height[i]);
            sumSq += sx[i] * sx[i] + sz[i] * sz[i];
        }
        float usual = Mathf.Sqrt(sumSq / height.Length);
        // How much of the slopes' variance is left in each smaller copy of the texture (each halves it,
        // averaging four texels into one): what a far or glancing pixel no longer sees of the ripples
        // the shader lights as roughness instead.
        var kept = new float[10];
        for (int level = 0; level < 9; level++)
        {
            int block = 1 << level, m = n / block;
            double sum = 0.0;
            for (int by = 0; by < m; by++)
                for (int bx = 0; bx < m; bx++)
                {
                    float ax = 0f, az = 0f;
                    for (int y = 0; y < block; y++)
                        for (int x = 0; x < block; x++)
                        {
                            int at = (by * block + y) * n + bx * block + x;
                            ax += sx[at];
                            az += sz[at];
                        }
                    ax /= block * block; az /= block * block;
                    sum += ax * ax + az * az;
                }
            kept[level] = (float)(sum / (m * m)) / (usual * usual);
        }
        detailKept = kept;
        var pixels = new Color[n * n];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(sx[i] / usual, sz[i] / usual, (height[i] - low) / (high - low), 1f);
        var texture = new Texture2D(n, n, TextureFormat.RGBAHalf, true, true)
        {
            name = "Sea detail", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8,
            hideFlags = HideFlags.DontSave,
        };
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }

    // A fixed number in [0, 1) from the seed and an index (no randomness, D2).
    static float Unit(int seed, int i) => Seeded.Unit(seed, unchecked(i + 7918));

    // The mesh under the view: centred a little ahead of the camera, on whole fine steps.
    void Follow(Camera cam)
    {
        if (surface == null) BuildMesh();
        if (surface == null) return;
        if (cam == null) return;
        var t = cam.transform;
        float height = SeaRings.HeightStep(t.position.y - level, meshHeight), reach = SeaRings.ReachFor(WorldShapes.Now);
        if (height != meshHeight || reach != meshReach) Rings(reach, height);
        var ahead = Vector3.ProjectOnPlane(t.forward, Vector3.up);
        ahead = ahead.sqrMagnitude > 1e-4f ? ahead.normalized : Vector3.zero;
        var centre = t.position + ahead * Mathf.Min(fineHalf * 0.4f, 20f);
        float snap = fineStep * 2f;
        surface.transform.position = new Vector3(Mathf.Round(centre.x / snap) * snap, level, Mathf.Round(centre.z / snap) * snap);
        // The waves are measured from here, by the shader (the mesh's own coordinates) and the CPU alike.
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
        meshReach = reach;
        meshHeight = height;
        var stops = SeaRings.Stops(fineStep, fineHalf, reach, growth, height);
        int n = stops.Count;
        var positions = new Vector3[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                positions[j * n + i] = new Vector3(stops[i], 0f, stops[j]);
        var triangles = new int[(n - 1) * (n - 1) * 6];
        int t = 0;
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = b;
                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        var normals = new Vector3[positions.Length];
        System.Array.Fill(normals, Vector3.up);
        var old = mesh;
        mesh = new Mesh { name = "Sea", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.vertices = positions;
        mesh.normals = normals;
        mesh.triangles = triangles;
        // The waves lift and push the surface: keep it from being culled at the view's edges.
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(reach * 2f, 40f + 2f * WorldShapes.Now.Drop(reach * 1.5f, 0f), reach * 2f));
        surface.GetComponent<MeshFilter>().sharedMesh = mesh;
        if (old != null)
        {
            if (Application.isPlaying) Destroy(old);
            else DestroyImmediate(old);
        }
    }
}
