using UnityEngine;

// The sky over the sea (Sky.shader): blue, with the sun, cirrus high up, cumulus in every size, patches
// of altocumulus, and the weather (WeatherCells): regions of clear sky, fair-weather cumulus and grey
// sheets, and cells that build into towers and then either break into storms or dissipate. All of it is
// fixed by the seed and drifts with the wind on the sea's clock (D2, D3), so every player sees the same
// sky. Where the player is, the weather sets the wind and the sea (driveSea), the light and the haze: sail
// into a storm and you're in a gale. A reflection probe that sees only the sky puts the clouds in the water.
[ExecuteAlways]
public partial class Sky : MonoBehaviour, IAirMaker
{
    internal static Sky Instance { get; private set; }

    public Material material;

    Material IAirMaker.Skybox => material;

    public ComputeShader ambientCompute;
    public Shader skyTable;
    SkyTable table;
    public Light sun;
    public int seed = DefaultSeed;
    [Tooltip("The cloud layer: the bases, and the tallest tower's top (m).")]
    public float cloudBase = DefaultCloudBase, cloudTop = DefaultCloudTop;
    [System.NonSerialized] public bool eyeInTheWhite;
    [System.NonSerialized] public bool mountainStands;
    [Tooltip("The weather where the player is sets the sea's wind (in half steps of strength). Off when the test's wind keys or a probe set it by hand.")]
    public bool driveSea = true;
    [Tooltip("How far the clouds drift for each m/s of wind at the sea (they're higher, where it blows harder).")]
    public float drift = 1.0f;
    public WeatherCells.Local? force;
    public System.Action<Vector2, WeatherCells.Systems> held;
    public Vector2 breezeToward;
    public float breezeStrength;
    public double breezeUntil = double.NegativeInfinity;
    public const float BreezeFades = WeatherHere.BreezeFades;
    public double gustStrikes = double.NaN;
    public Vector2 gustPlace;
    public double smallGust = double.NaN;
    public Vector2 smallGustPlace;
    public static readonly bool SquallWarns = CommandLine.Has(SquallSigns.Flag);
    public float gustStrength, gustLeaves = 1f;
    public const float GustWarns = StartingWind.Warns, GustHolds = StartingWind.Holds, GustRises = StartingWind.Rises, GustRuns = WeatherHereNow.GustRuns, GustWide = WeatherHereNow.GustWide;

    public float GustComing => WeatherHereNow.GustComing(GameClock.World, gustStrikes);

    public WeatherHereNow Now => now;

    public static event System.Action<WeatherHereNow> Felt, Framed;

    public static System.Func<Vector3> RainFallHere;

    WeatherHereNow now;

    public bool GustWarning => !double.IsNaN(gustStrikes) && GameClock.World >= gustStrikes - GustWarns && GameClock.World < gustStrikes;

    [Header("Sun and air")]
    [Tooltip("The time of day where the eye is (hours, 0-24): an hour later for every 10 km east of home (W21). Put by hand, it stands there wherever the eye goes.")]
    public float hour = 15.5f;
    [Tooltip("How bright the sky is beside the sun's own light (the air's radiance is for sunlight of 1).")]
    public float exposure = 14f;

    [Header("Day and night (D15)")]
    [Tooltip("The day runs by the shared clock (in play), as long as the pace's day (Pace). Off: the hour stands where it is put (the tools' views).")]
    public bool dayByClock = true;
    [Tooltip("Days from one full moon to the next; days for the moon's own small moon to go round it; days in a year (the stars rise a little earlier each night).")]
    public float monthDays = 8f, smallMoonDays = 2.6f, yearDays = 48f;
    [Tooltip("The full moon's light as a share of the sun's (far more than the real one's: the eye's adjusting is only partly shown).")]
    public float moonBright = 0.02f;
    [Tooltip("How big the moon looks (its radius, degrees; the real one's is a quarter of a degree).")]
    public float moonRadius = 1.1f;
    float hourShift, shiftTo;
    double shiftAt = double.PositiveInfinity;

    public float HourShift
    {
        get => Shift;
        set
        {
            if (Pending) shiftTo += value - hourShift;
            else shiftAt = double.PositiveInfinity;
            hourShift = value;
        }
    }

    float Shift => GameClock.Now >= shiftAt ? shiftTo : hourShift;

    bool Pending => GameClock.Now < shiftAt && !double.IsPositiveInfinity(shiftAt);

    public (float to, double at) NextShift => (shiftTo, shiftAt);

    HoursHad had;
    float hadTill = float.NaN;

    public int HoursMoved { get; private set; }

    public HoursHad HoursHad
    {
        get
        {
            FollowHours();
            return had;
        }
    }

    public void HadHours(HoursHad heard)
    {
        if (!had.Equals(heard)) HoursMoved++;
        had = heard;
        hadTill = Shift;
    }

    double wentTo = double.NaN;

    void FollowPace()
    {
        double world = GameClock.World;
        if (Application.isPlaying && !double.IsNaN(wentTo)) PlansAway.WorldWent(world - wentTo, GameClock.FrameTookSeconds);
        wentTo = world;
    }

    void FollowHours()
    {
        if (!Application.isPlaying) return;
        double world = GameClock.World;
        var kept = had.Before(world);
        if (!float.IsNaN(hadTill) && hadTill != Shift) kept = kept.Moved(world, hadTill);
        hadTill = Shift;
        if (kept.Equals(had)) return;
        had = kept;
        HoursMoved++;
    }

    public void ShiftTo(float to, double at)
    {
        shiftTo = to;
        shiftAt = at;
    }

    public static readonly bool FirstDayWaiting = CommandLine.Has(FirstDayWaits.Asked);

    public float DayWaits { get; set; }

    public float NightWaits { get; set; }

    public float NightShift => Shift + NightWaits;

    float Waits => DayWaits + NightWaits;

    public double Days => Pace.Settings.Days(GameClock.World, Shift + Waits);

    public Vector2 PlaceHere => World.InScene(placeHere);

    public float Latitude => Warmth.Latitude(placeHere.y);

    public float HourHere => hour;

    public void SetHour(float h)
    {
        dayByClock = false;
        hour = Mathf.Repeat(h, 24f);
    }

    public void ShiftHour(float by)
    {
        if (dayByClock) HourShift += Pace.Settings.ShiftBy(by, GameClock.World, Shift, placeHere.x);
        else hour = Mathf.Repeat(hour + by, 24f);
    }

    public void ShiftHourAt(float by, double at)
    {
        if (!dayByClock)
        {
            ShiftHour(by);
            return;
        }
        float from = Pending ? shiftTo : Shift;
        hourShift = Shift;
        shiftTo = from + Pace.Settings.ShiftBy(by, GameClock.World + (at - GameClock.Now), from, placeHere.x);
        shiftAt = at;
    }

    public Vector3 MoonDirection { get; private set; } = Vector3.up;
    public float MoonLit { get; private set; }
    public float Night { get; private set; }

    static readonly int NightId = Shader.PropertyToID("_Night"), StarXId = Shader.PropertyToID("_StarTurnX"), StarYId = Shader.PropertyToID("_StarTurnY"),
        StarZId = Shader.PropertyToID("_StarTurnZ"), PoleStarId = Shader.PropertyToID("_PoleStar"), NightGlowId = Shader.PropertyToID("_NightGlow"),
        TrueSunId = Shader.PropertyToID("_TrueSun"), MoonDirId = Shader.PropertyToID("_MoonDir"), MoonSmallId = Shader.PropertyToID("_MoonSmall"),
        MoonLightId = Shader.PropertyToID("_MoonLight"), SunDiscId = Shader.PropertyToID("_SunDisc"), MoonSilverId = Shader.PropertyToID("_MoonSilver"), FogDriftsId = Shader.PropertyToID("_FogDrifts"), DuskSteadyId = Shader.PropertyToID("_DuskSteady"), CloudGlowId = Shader.PropertyToID("_CloudGlow");
    static readonly int[] PointerIds = { Shader.PropertyToID("_StarPointer0"), Shader.PropertyToID("_StarPointer1"), Shader.PropertyToID("_StarPointer2") };
    static readonly Color MoonTint = new(0.62f, 0.74f, 1f), NightGlow = new(0.010f, 0.014f, 0.026f);

    Vector3 NightSky(Vector3 sunDir, float baseIntensity, out Vector4 light)
    {
        double days = Days;
        float month = MoonStart.Month(days, monthDays, Pace.Settings), hourHere = HourHere, latitudeHere = Latitude;
        MoonDirection = SunDirection(hourHere - 12f - month * 24f, latitudeHere + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        MoonLit = 0.5f * (1f - Vector3.Dot(MoonDirection, sunDir));
        Night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sunDir.y));

        float round = (float)(days / smallMoonDays % 1.0) * 2f * Mathf.PI, r = moonRadius * Mathf.Deg2Rad;
        var side = Vector3.Cross(MoonDirection, Vector3.up).normalized;
        var up = Vector3.Cross(side, MoonDirection);
        var small = (MoonDirection + (side * Mathf.Cos(round) + up * (0.35f * Mathf.Sin(round))) * (r * 4.2f)).normalized;

        var toStars = Matrix4x4.Rotate(Quaternion.AngleAxis(-NightStars.Turned(hourHere), NightStars.Pole(NightStars.HomeLatitude)) * Quaternion.Inverse(NightStars.Tipped(latitudeHere)));
        SetV(StarXId, toStars.GetRow(0));
        SetV(StarYId, toStars.GetRow(1));
        SetV(StarZId, toStars.GetRow(2));
        var figure = Figure();
        SetV(PoleStarId, Star(figure.pole));
        for (int i = 0; i < PointerIds.Length; i++) SetV(PointerIds[i], i < figure.pointers.Length ? Star(figure.pointers[i]) : Vector4.zero);
        if (ManyStars.Switched) ManyStarsShown.Set(seed, Night, MoonLit, MoonDirection.y, windHere.magnitude, GameClock.Now, EveningStar.Direction(seed, days, hourHere, latitudeHere), EveningStar.Shown(seed, days, sunDir.y));
        var seen = Here.Seen;
        float gloom = Mathf.Max(Mathf.Max(seen.Dark, seen.overcast), Mathf.Max(seen.rainSheet, seen.stratus));
        SetV(NightId, new Vector4(Night, 1f - 0.5f * MoonLit * Mathf.Clamp01(MoonDirection.y * 4f), seed, DarkNights.Moon(MoonLit, MoonDirection.y)));
        SetV(NightGlowId, (Vector4)(NightGlow * (1f + 2f * MoonLit * Mathf.Clamp01(MoonDirection.y * 3f))));
        SetV(TrueSunId, sunDir);
        SetV(MoonDirId, new Vector4(MoonDirection.x, MoonDirection.y, MoonDirection.z, r));
        SetV(MoonSmallId, new Vector4(small.x, small.y, small.z, r * 0.27f * (Mathf.Sin(round) < 0f ? -1f : 1f)));
        SetV(MoonLightId, (Vector4)(new Color(1f, 0.98f, 0.92f) * Mathf.Lerp(0.3f, 1.1f, Night)));

        float byMoon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(MoonTakesOver, -0.27f, sunDir.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, MoonDirection.y));
        bool moonlit = sunDir.y < MoonTakesOver && byMoon > 0f;
        SetF(SunDiscId, moonlit ? 0f : 1f);
        SetF(DuskSteadyId, DuskSteady ? 1f : 0f);
        SkyParts.RaysNow = SkyParts.RaysIn(sunDir.y, moonlit);
        SetF(MoonSilverId, MoonSilver.Shown(MoonSilverStrength, byMoon, MoonLit));
        SetF(FogDriftsId, FogDriftsStrength);
        light = moonlit ? (Vector4)(MoonTint * (moonBright * MoonLit * byMoon * baseIntensity)) : (Vector4)(sunBase.linear * (baseIntensity * SunKept(sunDir.y, MoonDirection.y, DuskSteady)));
        return moonlit ? MoonDirection : sunDir;
    }

    static Texture3D shape, detail;
    static Texture2D footprints;
    ReflectionProbe probe;
    SkyMirrored mirrored;
    public static bool noProbe, noAmbient;
    float nextProbe, nextRegion;
    int probeRender = -1;
    SkyAmbient ambient;
    Texture2D region, regionShown, sheetsShown;
    WeatherMapBlend mapBlend;
    const float BakesBlendOver = 0.5f, HereFollows = 0.25f, WeatherJumpSnaps = 300f;
    double bakeWeather = double.NaN;
    bool bakeSmooth, hereLookKnown;
    WeatherCells.Local? bakeForce;
    System.Action<Vector2, WeatherCells.Systems> bakeHeld;
    Vector4 hereLook;
    public float StormGradeHere { get; private set; }
    public static float GradeNow { get; private set; }
    static readonly int StormGradeId = Shader.PropertyToID("_StormGrade");
    const int RegionTexels = 128;
    public const int RowsAFrame = 4, ScriptedRowsAFrame = 16;
    readonly WeatherCells.Systems systems = new();
    Vector2 windHere, placeHere, driftNow;

    public bool Held => force != null;

    public WeatherCells.Local WeatherAt(Vector2 xz) => force ?? WeatherCells.At(seed, World.Of(xz), driftNow, systems);

    [System.ThreadStatic] static WeatherCells.Systems pastSystems;
    int bakeRow = -1;
    float bakeX0, bakeZ0;
    [System.NonSerialized] WeatherMapBake bake;
    [System.NonSerialized] bool bakeAway;
    [System.NonSerialized] bool landWhenDone;
    static System.Func<WeatherCells.Local, Vector2, int, WeatherCells.Local> forcedAt;
    float sunIntensity = -1f, sunFelt = -1f, landRaised = 1f;
    Color sunBase = Color.white;
    LightShadows sunShadows;
    bool sunBaseKept;
    float nextAir = -1f, airHour = float.NaN;
    Vector3 horizonLight, ambientTopLight, ambientBottomLight, horizonMean, aloftMean;

    public static readonly float DeepStrength = SkyDeep.Strength(CommandLine.Given);
    public static readonly float GoldStrength = CloudGold.Strength(CommandLine.Given);
    public static readonly float RimStrength = CloudRim.Strength(CommandLine.Given);
    public static readonly float MoonSilverStrength = MoonSilver.Strength(CommandLine.Given);
    public static readonly float FogDriftsStrength = FogDrifts.Strength(CommandLine.Given);
    public static readonly float SunsetBlueStrength = SunsetBlue.Strength(CommandLine.Given);
    public static readonly float AfterglowStrength = Afterglow.Strength(CommandLine.Given);
    [System.NonSerialized] FarHaze far;

    public FarHaze Far => far ??= new FarHaze();
    float adapt = 1f;
    static float noonHorizon = -1f;

    public float Adapt => adapt;

    public Color Horizon => new(horizonLight.x, horizonLight.y, horizonLight.z);

    public WeatherCells.Local Here { get; private set; }

    public Vector2 WindHere => windHere;

    public WeatherCells.Systems Systems => systems;

    public string Summary
    {
        get
        {
            var cam = Camera.main;
            Vector2? at = cam != null ? World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z)) : (Vector2?)null;
            return WeatherHere.Summary(Here, at, systems, force != null);
        }
    }

    const float CloudStuff = 0.03f;

    static readonly int Region2Id = Shader.PropertyToID("_CloudRegion2"), SunDimId = Shader.PropertyToID("_SunDim"), CloudsLeastId = Shader.PropertyToID("_CloudShadowLeast"), LandOverId = Shader.PropertyToID("_LandOver");
    static readonly int RegionId = Shader.PropertyToID("_CloudRegion"), RegionRectId = Shader.PropertyToID("_CloudRegionRect"), RegionEyeId = Shader.PropertyToID("_CloudRegionEye"),
        ShapeId = Shader.PropertyToID("_CloudShape"), FootId = Shader.PropertyToID("_CloudFoot"), DetailId = Shader.PropertyToID("_CloudDetail"),
        WindDirId = Shader.PropertyToID("_CloudWindDir"),
        WindId = Shader.PropertyToID("_CloudWind"), ById = Shader.PropertyToID("_CloudBy"), CirrusGridId = Shader.PropertyToID("_CirrusGrid"), RainFallId = Shader.PropertyToID("_RainFall"), CoverageId = Shader.PropertyToID("_CloudCoverage"),
        CirrusId = Shader.PropertyToID("_CirrusCover"), SeaFlashId = Shader.PropertyToID("_SeaFlash"), DensityId = Shader.PropertyToID("_CloudDensity"),
        BaseId = Shader.PropertyToID("_CloudBase"), TopId = Shader.PropertyToID("_CloudTop"),
        SunDirId = Shader.PropertyToID("_SunDirection"), SunColorId = Shader.PropertyToID("_SunColor"),
        StepScaleId = Shader.PropertyToID("_CloudStepScale"),
        HorizonId = Shader.PropertyToID("_HorizonColor"), LightId = Shader.PropertyToID("_CloudLight"), ExposureId = Shader.PropertyToID("_SkyExposure"), SkyDeepId = Shader.PropertyToID("_SkyDeep"), CloudFluffId = Shader.PropertyToID("_CloudFluff"), CloudSeaId = Shader.PropertyToID("_CloudSea"), CloudGoldId = Shader.PropertyToID("_CloudGold"), CloudRimId = Shader.PropertyToID("_CloudRim"), SunsetBlueId = Shader.PropertyToID("_SunsetBlue"), AfterglowId = Shader.PropertyToID("_Afterglow"), SeaDuskId = Shader.PropertyToID("_SeaDusk"),
        AmbientTopId = Shader.PropertyToID("_AmbientTop"), AmbientBottomId = Shader.PropertyToID("_AmbientBottom"),
        TransmittanceId = Shader.PropertyToID("_AtmoTransmittance"), MultiId = Shader.PropertyToID("_AtmoMulti");

    public static System.Action<Sky> Waking;

    void OnEnable()
    {
        Instance = this;
        if (Application.isPlaying) Waking?.Invoke(this);
        AirInPlay.Maker = this;
        if (material == null) return;
        if (shape == null) shape = Noise3D("Cloud shape", CloudNoise.ShapeSize, CloudNoise.Shape);
        if (detail == null) detail = Noise3D("Cloud detail", CloudNoise.DetailSize, CloudNoise.Detail);
        SetT(ShapeId, shape);
        PeakCloudShown.Stuff(shape, CloudStuff);
        SetT(DetailId, detail);
        if (footprints == null) footprints = Footprints();
        SetT(FootId, footprints);
        SetT(TransmittanceId, Atmosphere.TransmittanceTable);
        SetT(MultiId, Atmosphere.MultipleScatteringTable);
        if (sun != null && !sunBaseKept)
        {
            sunBase = sun.color;
            sunShadows = sun.shadows;
            sunBaseKept = true;
        }
        nextAir = -1f;
        RenderSettings.skybox = material;
        if (GetComponent<AirInPlay>() == null) gameObject.AddComponent<AirInPlay>().hideFlags = HideFlags.DontSave;
        if (Application.isPlaying)
        {
            MakeProbe();
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += FlashOutOfProbe;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += FlashBack;
        }
        else
        {
            MakeEditorProbe();
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += ShowAsPlayed;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += PutBack;
        }
        nextRegion = 0f;
        bakeRow = -1;
        Apply();
        FillTable();
        Gust();
        EnvironmentAsPlayed();
    }

    void OnDisable()
    {
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= ShowAsPlayed;
        UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= PutBack;
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= FlashOutOfProbe;
        UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= FlashBack;
        if (Instance == this) Instance = null;
        if (ReferenceEquals(AirInPlay.Maker, this)) AirInPlay.Maker = null;
        Shader.SetGlobalVector(StormsRectId, Vector4.zero);
        CloudShadowsShown.None();
        MountainGone();
        if (shadows != null) { shadows.Release(); DestroyImmediate(shadows); shadows = null; }
        if (disc != null) { disc.Release(); DestroyImmediate(disc); disc = null; }
        if (shadowMaterial != null) { DestroyImmediate(shadowMaterial); shadowMaterial = null; }
        storms = null;
        if (sun != null && sunIntensity >= 0f) sun.intensity = sunIntensity;
        if (sun != null && sunBaseKept && Application.isPlaying) (sun.color, sun.shadows) = (sunBase, sunShadows);
        if (probe != null)
        {
            probe.enabled = false;
            probe.gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(probe.gameObject);
            else DestroyImmediate(probe.gameObject);
        }
        probe = null;
        probeRender = -1;
        mirrored?.Dispose();
        mirrored = null;
        ambient?.Dispose();
        ambient = null;
    }

    static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
    Vector4 flashOutside;
    bool flashHidden;

    void FlashOutOfProbe(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (cam.cameraType != CameraType.Reflection) return;
        flashOutside = Shader.GetGlobalVector(FlashColorId);
        flashHidden = true;
        Shader.SetGlobalVector(FlashColorId, Vector4.zero);
    }

    void FlashBack(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (!flashHidden || cam.cameraType != CameraType.Reflection) return;
        flashHidden = false;
        Shader.SetGlobalVector(FlashColorId, flashOutside);
    }

    readonly Fog.Ahead fogAhead = new();

    bool FogKnown(Vector2 at, double weather, PaceSettings pace, float within) =>
        !Application.isPlaying || GameClock.Scripted || fogAhead.Ready(seed, at, weather, pace, within, Shift);

    Fog.Amounts FogNow(Vector2 at, double now)
    {
        var pace = Pace.Settings;
        int missed = PlansAway.Missed;
        if (FogKnown(at, now, pace, Fog.BankSeenFrom))
        {
            var bank = Fog.At(seed, at, now, pace, Shift);
            if (PlansAway.Missed == missed) return bank;
        }
        fogLate.Misses();
        return BankHere;
    }

    static bool PlansWait => Application.isPlaying && !GameClock.FramesFixed;

    void Update()
    {
        using var cost = Cost.Of("Sky.Update");
        PlansAway.Here = pastsWait = PlansWait;
        windLate.Step(GameClock.Step);
        fogLate.Step(GameClock.Step);
        FollowPace();
        FollowHours();
        if (material == null) return;
        CloudsNotFromPass();
        Shader.SetGlobalFloat(StepScaleId, 0.35f);
        Apply();
        using (Cost.Of("Sky.Table")) FillTable();
        Gust();
        FogWall();
        if (Application.isPlaying && probe != null && GameClock.Reached(nextProbe) && !noProbe && mirrored is not { Settled: false })
        {
            var cam = Camera.main;
            if (cam != null) probe.transform.position = cam.transform.position;
            using (Cost.Of("Sky.Probe")) probeRender = probe.RenderProbe();
            nextProbe = GameClock.Next(2f);
        }
        if (Application.isPlaying && probeRender >= 0 && probe != null && probe.IsFinishedRendering(probeRender))
        {
            mirrored?.Took(probe);
            if (!noAmbient) ambient ??= ambientCompute != null && SystemInfo.supportsComputeShaders ? new SkyAmbient(ambientCompute) : null;
            ambient?.From(probe.realtimeTexture);
            probeRender = -1;
        }
        mirrored?.Onward(GameClock.Step);
        ambient?.Onward(GameClock.Step);
        if (!Application.isPlaying && GameClock.Reached(nextEnvironment)) EnvironmentAsPlayed();
    }

    float nextEnvironment, nextShadowsInEditor;

    void EnvironmentAsPlayed()
    {
        if (Application.isPlaying || material == null || noAmbient) return;
        nextEnvironment = GameClock.Next(5f);
        CloudsNotFromPass();
        Shader.SetGlobalFloat(StepScaleId, 0.35f);
        DynamicGI.UpdateEnvironment();
        if (probe == null || noProbe) return;
        var cam = Camera.main;
        if (cam != null) probe.transform.position = cam.transform.position;
        ProbesOn();
        probe.RenderProbe();
    }

    void MakeEditorProbe()
    {
        if (probe != null) return;
        var go = new GameObject("Sky reflection") { hideFlags = HideFlags.HideAndDontSave };
        probe = go.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
        probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.Skybox;
        probe.cullingMask = 0;
        probe.size = new Vector3(100000f, 20000f, 100000f);
        probe.resolution = 128;
        probe.hdr = true;
        probe.importance = 10;
    }

    void ProbesOn()
    {
        if (QualitySettings.realtimeReflectionProbes) return;
        QualitySettings.realtimeReflectionProbes = true;
        QualitySettingsUnchanged();
    }

    public void BeforeBuild() => QualitySettingsUnchanged();

    static void QualitySettingsUnchanged()
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.ClearDirty(QualitySettings.GetQualitySettings());
#endif
    }

    Vector3 playedWay = Vector3.down;
    Vector4 playedLight;
    float playedBase = 1f;
    bool showing;
    Quaternion keptTurn;
    Color keptColor;
    float keptIntensity;

    void ShowAsPlayed(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (Application.isPlaying || showing || sun == null || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)) return;
        showing = true;
        ProbesOn();
        keptTurn = sun.transform.rotation;
        keptColor = sun.color;
        keptIntensity = sun.intensity;
        var h = Here.Seen;
        var t = SunsDisc.Through(playedWay, DuskSteady);
        var above = playedLight / Mathf.Max(playedBase, 1e-4f);
        sun.transform.rotation = Quaternion.LookRotation(-SunsDisc.Way(playedWay, DuskSteady));
        var warm = SunWarmth(playedWay.y);
        sun.color = (new Color(above.x * t.x * warm.x, above.y * t.y * warm.y, above.z * t.z * warm.z) * shadowWanted).gamma;
        sun.intensity = keptIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.Dark) * Mathf.Lerp(1f, 0.7f, h.overcast) * Veiled(h) * Mathf.Lerp(1f, 0.4f, h.stratus) * SunThroughFog;
        CloudShadowsShown.Here(shadowWanted);
    }

    void PutBack(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (!showing) return;
        showing = false;
        sun.transform.rotation = keptTurn;
        sun.color = keptColor;
        sun.intensity = keptIntensity;
    }

    public SeaWeather WeatherAsPlayed(SeaWeather own) => driveSea ? WeatherHere.Breeze(WeatherHere.Felt(own, windHere, Here, StillHere, seed, Pace.WeatherNow, Pace.Settings), GameClock.World, FirstBreezeNow) : own;

    public WeatherHere.FirstBreeze FirstBreezeNow => new WeatherHere.FirstBreeze
    {
        toward = breezeToward, strength = breezeStrength, until = breezeUntil, gustStrikes = gustStrikes, gustStrength = gustStrength, gustLeaves = gustLeaves, warns = SquallWarns, smallGust = smallGust,
    };

    void FillTable()
    {
        if (skyTable == null) return;
        table ??= new SkyTable(skyTable);
        var eye = Camera.main;
        table.Fill(eye != null ? eye.transform.position.y : 2f);
    }

    void Apply()
    {
        var toward = WeatherCells.Steering(seed) * 8f;
        GameClock.Run();
        double now = Pace.WeatherNow;
        SetF(CoverageId, 0.9f);
        SetF(DensityId, CloudStuff);
        SetF(LightId, 1f);
        SetF(BaseId, cloudBase);
        SetF(TopId, cloudTop);
        var moved = new Vector2((float)(toward.x * drift * now % MapSize), (float)(toward.y * drift * now % MapSize));
        SetV(WindId, new Vector4(-moved.x, (float)(now * 1.5 % 1e5), -moved.y, (float)(now % 1e5)));
        SetV(WindDirId, toward.normalized);
        SetV(ById, new Vector4(World.By.x, 0f, World.By.y, 0f));
        SetV(CirrusGridId, CirrusGrid.Shown(toward, -2.0 * toward.x * drift * now + World.By.x, -2.0 * toward.y * drift * now + World.By.y));

        var cam = Camera.main;
        var at = World.Of(cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : Vector2.zero);
        placeHere = at;
        LandCloudsNow(at);
        MountainNow(at);
        var fall = RainFallHere != null ? RainFallHere() : Vector3.down * 8f;
        SetV(RainFallId, new Vector4(fall.x, fall.y, fall.z, (float)(GameClock.World % 1e5)));
        if (Application.isPlaying && cam != null && GameClock.Time > 2f && GameClock.SourceKind != GameClock.Kind.Host && Pace.StormInAsked(out float stormIn))
        {
            WeatherAhead.StormIn(seed, at, stormIn);
            now = Pace.WeatherNow;
        }
        if (Application.isPlaying && cam != null && GameClock.Time > 2f && GameClock.SourceKind != GameClock.Kind.Host && Pace.CalmInAsked(out float calmIn))
        {
            WeatherAhead.CalmIn(seed, at, calmIn);
            now = Pace.WeatherNow;
        }
        if (Application.isPlaying && cam != null && GameClock.Time > 2f && GameClock.SourceKind != GameClock.Kind.Host && Pace.FogInAsked(out float fogIn))
        {
            WeatherAhead.FogIn(seed, at, fogIn);
            now = Pace.WeatherNow;
        }
        if (bakeRow < 0 && GameClock.Reached(nextRegion) && Gathered(at, now, out double then))
        {
            nextRegion = GameClock.Next(0.5f);
            bakeSmooth = Application.isPlaying && Mathf.Abs((float)(then - bakeWeather)) <= WeatherJumpSnaps && object.Equals(force, bakeForce) && held == bakeHeld;
            bakeWeather = then;
            bakeForce = force;
            bakeHeld = held;
            var unwrapped = new Vector2((float)(toward.x * drift * then), (float)(toward.y * drift * then));
            driftNow = unwrapped;
            if (force != null) systems.weatherTime = double.NaN;
            using (Cost.Of("Sky.StartRegion")) StartRegion(at, unwrapped);
            StormsOut(at, toward);
            float still, calm;
            using (Cost.Of("Sky.Here"))
            {
                Here = AboveTheClouds.Left(force ?? WeatherCells.At(seed, at, unwrapped, systems), OverClouds());
                highClouds.Weather(seed, at, Here, systems, force == null);
                BreezeHere = LandAndSeaBreeze.At(seed, at, HourAt(GameClock.World, World.InScene(at)), Pace.Settings, Here.overcast);
                int missed = PlansAway.Missed;
                var ownWind = WeatherCells.Wind(seed, at, systems, out still, out calm);
                if (PlansAway.Missed != missed)
                {
                    if ((at - windAt).sqrMagnitude < WindStandsWithin * WindStandsWithin) (ownWind, still, calm) = (OwnWindHere, StillHere, CalmHere);
                    else windAt = at;
                    windLate.Misses();
                    windBefore = (ownWind, still, calm);
                }
                else
                {
                    windAt = at;
                    float share = windLate.Share;
                    if (windLate.Coming) (ownWind, still, calm) = (Vector2.Lerp(windBefore.wind, ownWind, share), Mathf.Lerp(windBefore.still, still, share), Mathf.Lerp(windBefore.calm, calm, share));
                }
                OwnWindHere = ownWind;
            }
            CalmHere = calm;
            StillHere = still;
            windHere = LandAndSeaBreeze.Blow(OwnWindHere, RuiningStorm.Hushes(Here.storm, at, systems.ruin), BreezeHere, still);
            Fog.Amounts bank;
            using (Cost.Of("Sky.Fog")) bank = heldFog ?? (force != null || held != null || double.IsPositiveInfinity(breezeUntil) ? default : FogNow(at, then));
            BankHere = bank;
            FogHere = bank.fog;
            SeeHere = Mathf.Min(Fog.SeeFar(bank, Pace.Settings), SkyFaces.SeeThroughMist(seed, at, then));
            HereNow(at, unwrapped, bank);
            if (Application.isPlaying) using (Cost.Of("Sky.Feel")) Feel();
        }
        using (Cost.Of("Sky.Region")) if (bakeRow >= 0) Region(Application.isPlaying && region != null ? GameClock.Scripted ? ScriptedRowsAFrame : RowsAFrame : RegionTexels);
        SetV(RegionEyeId, new Vector4((at.x - stormsX0) / MapSize, (at.y - stormsZ0) / MapSize, storms != null ? 1f : 0f, 0f));
        ShowWeatherMaps();
        var hereWanted = new Vector4(force != null && !CirrusCombed.On ? 0.45f : Mathf.Lerp(0.3f, 0.85f, force != null ? force.Value.cirrus : Here.cirrus), Veiled(Here),
            Gloom(Here), Murk(Here));
        hereLook = hereLookKnown && bakeSmooth ? Vector4.Lerp(hereLook, hereWanted, 1f - Mathf.Exp(-GameClock.Step / HereFollows)) : hereWanted;
        float gradeWanted = StormGrade(Here);
        StormGradeHere = hereLookKnown && bakeSmooth ? Mathf.Lerp(StormGradeHere, gradeWanted, 1f - Mathf.Exp(-GameClock.Step / HereFollows)) : gradeWanted;
        GradeNow = StormGradeHere;
        Shader.SetGlobalFloat(StormGradeId, StormGradeHere);
        clearEvening.Follow(Here, FogHere, hereLookKnown && bakeSmooth, 1f - Mathf.Exp(-GameClock.Step / HereFollows));
        highClouds.Follow(hereLookKnown && bakeSmooth, GameClock.Step);
        hereLookKnown = true;
        SetF(CirrusId, hereLook.x);

        if ((FirstDayWaiting || global::NightWaits.Wanted) && Application.isPlaying) SlowSun.Use(new SlowSun(Pace.Settings[SunPace.Slow], (Shift + Waits) / 24.0, Pace.Settings[SunPace.NightPace]));
        if (dayByClock && Application.isPlaying) hour = Warmth.LocalHour((float)(Days % 1.0 * 24.0), at.x);
        this.now.hourByHand = !(dayByClock && Application.isPlaying);
        float baseIntensity = sun != null ? (sunIntensity >= 0f ? sunIntensity : sun.intensity) : 1f;
        var trueSun = SunDirection(HourHere, Latitude);
        float sunUp = trueSun.y;
        var dir = NightSky(trueSun, baseIntensity, out var lightNow);
        GreenFlash.Set(Here.Seen, FogLook, HourHere, Latitude, Pace.HourSeconds);
        CirrusWispsShown.Set();
        Shader.SetGlobalFloat(CloudFluffId, CloudFluff.Strength);
        Shader.SetGlobalFloat(CloudSeaId, CloudSea.Strength);
        LooksDrawn(SkyLooks.For(LooksAsked, DuskSteady));
        highClouds.Set(SkyLooks.Shown);
        clearEvening.Set(SkyLooks.Shown, AfterglowStrength);
        if (CloudsAtOnce.On) Shader.EnableKeyword(CloudsAtOnce.Keyword);
        if (NoStripes.On) Shader.SetKeyword(UnityEngine.Rendering.GlobalKeyword.Create(NoStripes.Keyword), NoStripes.Drawn(SkyLooks.Shown, true));
        CloudsBaked();
        if (Mathf.Abs(Mathf.DeltaAngle(HourHere * 15f, airHour * 15f)) > 0.75f || float.IsNaN(airHour))
        {
            nextProbe = 0f;
        }
        if (GameClock.Reached(nextAir) || Mathf.Abs(Mathf.DeltaAngle(HourHere * 15f, airHour * 15f)) > 0.75f || float.IsNaN(airHour)) Air(dir, sunUp, lightNow);
        var eye = Camera.main;
        FireDim = Application.isPlaying && eye != null ? FireDims(FireLights.AtEye(eye.transform.position), SunDirection(HourHere, Latitude).y) : 1f;
        CloudsGlow(bakeSmooth);
        float shadeLost = ambient != null ? ambient.ShadeLost : 1f;
        landRaised = EveningLight.Sun(sunUp);
        float shadeRaised = EveningLight.Shade(shadeLost, sunUp);
        float moonGives = DarkNights.Moon(MoonLit, MoonDirection.y);
        LowSunLight.Set(landRaised, EveningLight.SunThrough(sunUp), EveningLight.ThroughFrom, EveningLight.ThroughWhole, EveningLight.BladesCatch(sunUp));
        LeafLightShown.Set(sunUp);
        ambient?.Dimmed(FireDim * shadeRaised * DarkNights.Shown(Night, MoonLit, MoonDirection.y) * NightEye.Things(usedToTheDark, closedHere, DarkNights.Switched), EveningLight.ShadeTint(sunUp));
        SetV(NightEyeId, NightEye.Shown(NightEye.NoColour(usedToTheDark, Night, moonGives, DarkNights.Switched)));
        IndoorLight.Lifted(shadeLost / shadeRaised);
        var sunLight = lightNow * (adapt * FireDim);
        SetF(SunDimId, hereLook.y);
        BreezeWater(at);
        SetV(SunDirId, dir);
        SetV(SunColorId, sunLight);
        SetF(ExposureId, exposure * adapt * FireDim);
        SetV(HorizonId, horizonLight * FireDim);
        var deepNow = SkyDeep.Powers(DeepStrength, dir.y);
        float untinted = SunsetBlue.Untinted(SunsetBlueStrength, sunUp);
        SetV(SkyDeepId, new Vector4(deepNow.x, deepNow.y, Luminance(Scale(horizonMean, SunsetBlue.Tint(new Vector3(sunLight.x, sunLight.y, sunLight.z), untinted))) * exposure * adapt * FireDim, 0f));
        SetV(SunsetBlueId, new Vector4(untinted, SunsetBlue.Deepened(SunsetBlueStrength, sunUp) * Afterglow.DarksLeft(AfterglowStrength, sunUp, clearEvening.Now), SunsetBlue.Pivot, SunsetBlue.Least));
        var glow = Afterglow.Shown(AfterglowStrength, sunUp, FireDim, clearEvening.Now);
        SetV(AfterglowId, glow);
        SetV(SeaDuskId, ClearEvening.Sea(clearEvening.Now, glow.x));
        SetF(LandOverId, SkyFaces.SeaLevel);
        SetV(CloudGoldId, CloudGold.Shown(GoldStrength, sunUp));
        SetV(CloudRimId, CloudRim.Shown(RimStrength, sunUp));
        SetV(AmbientTopId, ambientTopLight * FireDim);
        SetV(AmbientBottomId, ambientBottomLight * FireDim);

        float gloom = hereLook.z;
        var fog = Horizon.gamma;
        var fogColor = Color.Lerp(new Color(Mathf.Clamp01(fog.r), Mathf.Clamp01(fog.g), Mathf.Clamp01(fog.b)), new Color(0.45f, 0.48f, 0.52f) * fog.maxColorComponent, gloom) * FogDimmed(gloom, hereLook.w);
        var flash = Shader.GetGlobalVector(SeaFlashId);
        if (hereLook.w > 0f && flash.x > 0f)
            fogColor = (fogColor.linear + new Color(flash.x, flash.y, flash.z) * (MurkFlash * hereLook.w)).gamma;
        ShowFog(dir, fogColor);
        FarHazeNow(fogColor, EveningLight.ShadeCooled(sunUp));
        if (Application.isPlaying && sun != null)
        {
            sun.transform.rotation = Quaternion.LookRotation(-SunsDisc.Way(dir, DuskSteady));
            var t = SunsDisc.Through(dir, DuskSteady);
            var above = lightNow / Mathf.Max(baseIntensity, 1e-4f);
            CloudShadows(at);
            var warm = SunWarmth(dir.y);
            var onLand = EveningLight.Colour(new Vector3(above.x * t.x * warm.x, above.y * t.y * warm.y, above.z * t.z * warm.z), sunUp);
            sun.color = (new Color(onLand.x, onLand.y, onLand.z) * shadowHere).gamma;
            var shades = SunsDisc.Shades(onLand * (shadowHere * sun.intensity)) ? sunShadows : LightShadows.None;
            if (sun.shadows != shades) sun.shadows = shades;
        }
        else if (!Application.isPlaying)
        {
            playedWay = dir;
            playedLight = lightNow;
            playedBase = baseIntensity;
            if (GameClock.Reached(nextShadowsInEditor))
            {
                nextShadowsInEditor = GameClock.Next(5f);
                CloudShadows(at);
            }
        }
    }

    static float Lid(WeatherCells.Local l) => Mathf.Max(Mathf.Max(l.overcast, l.stratus), Mathf.Max(l.Dark, l.rainSheet));

    static string LooksAsked => SkyLooks.Drawn(CloudFluff.Strength, GoldStrength, RimStrength, CloudSea.Strength, CirrusCombed.On, AfterglowStrength, MoonSilverStrength, FogDriftsStrength);

    public static bool DuskSteady => SunsDisc.Steady(Pace.Settings.Sun.On, LooksAsked, SunsetBlueStrength);

    static void CloudsNotFromPass()
    {
        Shader.DisableKeyword(SkyParts.Kept);
        Shader.DisableKeyword(SkyParts.KeptRays);
        Shader.DisableKeyword(SkyParts.KeptStars);
        Shader.DisableKeyword(SkyParts.KeptRaysStars);
        if (DarkNights.Switched) Shader.EnableKeyword(SkyParts.StarsHeld);
    }

    [System.NonSerialized] string looksDrawn;

    void LooksDrawn(string keyword)
    {
        if (looksDrawn == keyword) return;
        if (AllLooks.DrawnByTheMix(LooksAsked, keyword) is string said) Debug.Log(said);
        looksDrawn = keyword;
        SkyLooks.Shown = keyword;
        foreach (string k in SkyLooks.Every)
        {
            if (k == keyword) Shader.EnableKeyword(k);
            else Shader.DisableKeyword(k);
        }
    }

    void Air(Vector3 dir, float sunUp, Vector4 sunLight)
    {
        nextAir = GameClock.Next(0.5f);
        airHour = HourHere;
        var s = new Vector3(sunLight.x, sunLight.y, sunLight.z);
        Vector3 horizonSum = Vector3.zero, topSum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            horizonSum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, dir);
        }
        horizonMean = horizonSum / 8f;
        var deep = SkyDeep.Powers(DeepStrength, dir.y);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f })
                topSum += SkyDeep.Deepened(Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, dir), horizonMean, deep);
        }
        aloftMean = FogAloft.Over(dir, horizonMean, deep);
        if (noonHorizon < 0f) noonHorizon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, SunDirection(12f, DefaultLatitude)));
        adapt = Mathf.Clamp(Mathf.Sqrt(noonHorizon / Mathf.Max(Luminance(horizonSum / 8f), 1e-6f)), 1f, FlashSeen.EyeWidest);
        s *= adapt;
        var glow = (Vector4)(NightGlow * (Night * (1f + 2f * MoonLit * Mathf.Clamp01(MoonDirection.y * 3f))));
        horizonLight = Scale(horizonSum / 8f * exposure, s) + new Vector3(glow.x, glow.y, glow.z);
        ambientTopLight = Scale(topSum / 24f * (exposure * adapt) * 1.6f, SunsetBlue.Tint(s, SunsetBlue.Untinted(SunsetBlueStrength, sunUp))) + new Vector3(glow.x, glow.y, glow.z) * 0.8f;
        DarkPlaces.Now.outside = Luminance(ambientTopLight);
        var sea = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, dir.y) * Mathf.Max(dir.y, 0f) * 0.06f;
        ambientBottomLight = ambientTopLight * 0.4f + Scale(sea, s);
    }

    public const float FireTakesTheEye = 4f;

    public const float FireFeltTill = -0.05f, FireOutshoneBy = 0.15f;

    public static float FireDims(float fireAtEye, float sunHigh = -1f) => 1f / (1f + FireTakesTheEye * Mathf.Sqrt(Mathf.Max(fireAtEye, 0f)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FireFeltTill, FireOutshoneBy, sunHigh))));

    public float FireDim { get; private set; } = 1f;

    public static readonly int NightEyeId = Shader.PropertyToID("_NightEye");

    float closedHere, usedToTheDark;

    void CloudsGlow(bool smooth)
    {
        float wanted = NightClouds.Closed(Here.Seen), moon = DarkNights.Moon(MoonLit, MoonDirection.y);
        closedHere = smooth ? Mathf.Lerp(closedHere, wanted, 1f - Mathf.Exp(-GameClock.Step / HereFollows)) : wanted;
        float dark = NightEye.Darkness(closedHere, DarkNights.Switched);
        usedToTheDark = Application.isPlaying ? NightClouds.Eye(usedToTheDark, dark, Night, moon, FireDim, GameClock.Step) : dark * Night * (1f - moon);
        SetV(CloudGlowId, NightClouds.Glow(closedHere, Night, moon, usedToTheDark, FireDim));
    }

    public static float Gloom(WeatherCells.Local l) => Mathf.Max(Mathf.Max(l.Dark, l.overcast * GloomOvercast), Mathf.Max(l.rainSheet * GloomRainSheet, l.stratus * GloomStratus));

    const float GloomOvercast = 0.6f, GloomRainSheet = 0.8f, GloomStratus = 0.7f, WetDeckHazeFull = 0.3f;
    static readonly int HazeGreyId = Shader.PropertyToID("_HazeGrey"), SkyHereId = Shader.PropertyToID("_SkyHere");

    void FarHazeNow(Color weatherGrey, float shadeCooled)
    {
        var grey = Color.Lerp(weatherGrey, global::Air.Grey(weatherGrey), FogLook).linear;
        Shader.SetGlobalVector(HazeGreyId, new Vector4(grey.r, grey.g, grey.b, 1f));
        SetV(SkyHereId, new Vector4(hereLook.z, Mathf.Clamp01(Mathf.Max(Here.Dark, Here.Seen.rainSheet) / WetDeckHazeFull), Here.Seen.overcast, shadeCooled));
        if (!Far.IsDrawn) Far.Fill(horizonLight);
        var mean = Far.Mean;
        AirHere = AirHere.Hazed(new Color(mean.x, mean.y, mean.z).gamma, Far).Lying(FogAloft.Of(FogDriftsStrength, FogAdded, horizonMean, aloftMean, Lid(Here.Seen)));
    }

    void SetF(int id, float v)
    {
        material.SetFloat(id, v);
        Shader.SetGlobalFloat(id, v);
    }

    [System.NonSerialized] NightStars.Figure figure;
    [System.NonSerialized] int figureSeed = int.MinValue;

    public NightStars.Figure Figure()
    {
        if (figureSeed != seed)
        {
            figure = NightStars.Plan(seed);
            figureSeed = seed;
        }
        return figure;
    }

    static Vector4 Star(NightStars.Star s) => new(s.place.x, s.place.y, s.place.z, s.peak);

    void SetV(int id, Vector4 v)
    {
        material.SetVector(id, v);
        Shader.SetGlobalVector(id, v);
    }

    void SetT(int id, Texture t)
    {
        material.SetTexture(id, t);
        Shader.SetGlobalTexture(id, t);
    }

    static float Veiled(WeatherCells.Local h) =>
        Mathf.Lerp(1f, 0.85f, h.high) * Mathf.Lerp(1f, 0.35f, h.mid) * Mathf.Lerp(1f, 0.5f, h.rainSheet);

    static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    void HereNow(Vector2 at, Vector2 drifted, Fog.Amounts bank)
    {
        now.at = at;
        now.seed = seed;
        now.weather = Pace.WeatherNow;
        now.drift = drifted;
        now.systems = systems;
        now.forced = force != null;
        now.sky = Here;
        now.rain = Mathf.Max(Here.Rain, Here.Seen.rainSheet);
        now.ownWind = OwnWindHere;
        now.wind = windHere;
        now.breeze = BreezeHere;
        now.calm = CalmHere;
        now.still = StillHere;
        now.stormOverhead = Here.storm;
        now.fog.bank = bank;
        now.fog.see = SeeHere;
    }

    void Feel()
    {
        var h = Here.Seen;
        if (sun != null)
        {
            if (sunIntensity < 0f) sunIntensity = sun.intensity;
            sunFelt = sunIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.Dark) * Mathf.Lerp(1f, 0.7f, h.overcast)
                * Veiled(h) * Mathf.Lerp(1f, 0.4f, h.stratus) * landRaised;
        }
        now.world = GameClock.World;
        now.drivesSea = driveSea;
        now.firstBreeze = FirstBreezeNow;
        Felt?.Invoke(now);
    }

    static readonly int SquallId = Shader.PropertyToID("_SeaSquall"), SquallWayId = Shader.PropertyToID("_SeaSquallWay"), SquallCrestsId = Shader.PropertyToID("_SeaSquallCrests");


    void Gust()
    {
        now.world = GameClock.World;
        now.hour = HourHere;
        now.drivesSea = driveSea;
        now.firstBreeze = FirstBreezeNow;
        now.gustComing = GustComing;
        now.gustWarning = GustWarning;
        bool small = SquallWarns && SquallSigns.GustSeen(now.world, now.firstBreeze.Told);
        now.squall = small ? SquallSigns.SmallGust(now.world, now.firstBreeze.Told, smallGustPlace, breezeToward) : WeatherHereNow.SquallOf(now.world, now.firstBreeze, gustPlace);
        bool crests = SquallWarns && now.squall.at.w > 0f;
        LooksCompiled.Squall(crests);
        Shader.SetGlobalFloat(SquallCrestsId, crests ? 1f : 0f);
        Shader.SetGlobalVector(SquallId, Scene(now.squall.at));
        Shader.SetGlobalVector(SquallWayId, now.squall.way);
        Framed?.Invoke(now);
    }

    float pastsShift;

    public void PastsToBeAsked() => pastsShift = Shift;

    public SeaWeather PastAt(SeaWeather seaNow, double time)
    {
        using var waited = PlansAway.WaitedFor(pastsWait);
        return WeatherHere.Past(seaNow, time, seed, placeHere, drift, force, held, pastSystems ??= new WeatherCells.Systems(), Pace.Settings, FirstBreezeNow, had.At(time, pastsShift));
    }

    bool pastsWait;

    public float HourAt(double world) => dayByClock && Application.isPlaying ? Pace.Settings.HourAt(world, Shift + Waits) : SlowSun.Now.LocalHour(hour, -Warmth.HoursEast(placeHere.x));

    public float HourAt(double world, Vector2 place) => Warmth.LocalHour(HourAt(world), World.Of(place).x);

    static Vector4 Scene(Vector4 v) => new Vector4(v.x - World.By.x, v.y - World.By.y, v.z, v.w);

    public LandAndSeaBreeze.Here BreezeHere { get; private set; }

    public Vector2 OwnWindHere { get; private set; }

    const float WindStandsWithin = 2000f;
    Vector2 windAt = new(float.MaxValue, 0f);
    ComesLate windLate, fogLate;
    (Vector2 wind, float still, float calm) windBefore;

    public float CalmHere { get; private set; }

    public float StillHere { get; private set; }

    public float FogHere { get; private set; }

    public float FogAt(Vector2 xz) => FogAtInWorld(World.Of(xz));

    float FogAtInWorld(Vector2 xz) => heldFog?.fog ?? (force != null || held != null || double.IsPositiveInfinity(breezeUntil) || !FogKnown(xz, Pace.WeatherNow, Pace.Settings, 0f) ? 0f : Fog.At(seed, xz, Pace.WeatherNow, Pace.Settings, Shift).fog);

    public float SeeHere { get; private set; } = Fog.Clear;

    [Header("A cloud over land")]
    [Tooltip("How tall the cloud over the highest island builds (as the weather's building cells: 0 none); a lower one's less, a small flat one's none (LandCloud).")]
    public float landCloudTops = 0.75f;
    [Tooltip("How far out from the middle of a great island its cloud reaches (m); over a small one less (LandCloud).")]
    public float landCloudReach = 1400f;
    readonly System.Collections.Generic.List<IslandSeen> lands = new();
    readonly System.Collections.Generic.List<LandCloud> overLands = new();
    readonly Vector4[] landClouds = new Vector4[4];
    static readonly int StormAfarId = Shader.PropertyToID("_StormAfar"), StormAfarWayId = Shader.PropertyToID("_StormAfarWay"), StormAfarLifeId = Shader.PropertyToID("_StormAfarLife");
    readonly StormOnTheSeaShown stormOnTheSea = new();
    readonly HighCloudsShown highClouds = new();
    readonly ClearEveningShown clearEvening = new();
    readonly Vector4[] stormsAfar = new Vector4[StormsAfar.Most], stormsLife = new Vector4[StormsAfar.Most];

    void StormsOut(Vector2 at, Vector2 toward)
    {
        int count = StormsStand = CloudFluff.Strength > 0f && force == null ? StormsAfar.Find(systems, at, World.By, stormsAfar, stormsLife, StormsAfar.GoneAt(SunDirection(HourHere, Latitude).y), StormOnTheSeaShown.Switched) : 0;
        Shader.SetGlobalVectorArray(StormAfarId, stormsAfar);
        Shader.SetGlobalVectorArray(StormAfarLifeId, stormsLife);
        SetV(StormAfarWayId, StormsAfar.Way(toward, cloudBase, cloudTop, count));
        stormOnTheSea.Set(systems, at, World.By, stormsAfar, count);
        StormBelow(toward);
    }

    static readonly int TurretsId = Shader.PropertyToID("_StormTurrets"), StormAloftId = Shader.PropertyToID("_StormAloft");
    readonly Vector4[] turrets = new Vector4[StormAloft.Turrets];
    public int StormsStand { get; private set; }
    public double LastFlash { get; set; } = double.NegativeInfinity;

    void StormBelow(Vector2 toward)
    {
        if (StormsStand == 0) return;
        var way = StormsAfar.Way(toward, cloudBase, cloudTop, StormsStand);
        StormAloft.Stand(stormsAfar[0], stormsLife[0], new Vector2(way.x, way.y), StormAloft.Slice(stormsAfar[0]), GameClock.World, cloudBase, way.z, turrets);
        Shader.SetGlobalVectorArray(TurretsId, turrets);
        SetV(StormAloftId, StormAloft.Told(stormsAfar[0].w * stormsLife[0].x));
    }

    void ClearVeils(float texel)
    {
        var eye = Camera.main;
        if (eye == null || !StormAloft.Seen(eye.transform.position.y, cloudBase, StormsStand, CloudSea.Strength)) return;
        for (int k = 0; k < StormsStand; k++)
            StormAloft.ClearVeils(bake.sheets, RegionTexels, bakeX0, bakeZ0, texel, stormsAfar[k] + new Vector4(World.By.x, World.By.y, 0f, 0f));
    }

    static readonly int LandId = Shader.PropertyToID("_CloudLand4");

    void LandClouds(Vector2 at)
    {
        at = World.InScene(at);
        int islands = IslandsSeen.FocusSeed;
        var pace = Pace.Settings;
        landDay = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeFrom] - 1.5f, pace[LandAndSeaBreeze.SeaBreezeFrom] + 2f, HourHere)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeTo] - 2.5f, pace[LandAndSeaBreeze.SeaBreezeTo] - 0.5f, HourHere))) * LandAndSeaBreeze.Stilled(Here.storm);
        if (LandLitPass.On) landDay = LandUnder.ByNight(landDay, LandAndSeaBreeze.Stilled(Here.storm));
        if (islands != IslandsSeen.AnySeed && force == null && landCloudTops > 0f && landDay > 0f) {
            IslandsSeen.Near(islands, at, LandCloudsGather + LandCloudsMargin, lands);
            if (Mountain is { } mountain) lands.RemoveAll(land => (World.Of(land.centre) - MountainNear(mountain, World.Of(land.centre))).magnitude < mountain.shore);
        }
        else lands.Clear();
        LandCloud.Over(lands, overLands, landCloudTops, landCloudReach);
        LandCloudsNow(at);
    }

    const float LandCloudsMargin = 1000f;
    float landDay;
    float[] landApart = new float[16];
    readonly int[] landNearest = new int[LandCloudsDrawn + 1];
    readonly float[] landShare = new float[LandCloudsDrawn];

    void LandCloudsNow(Vector2 at)
    {
        at = World.InScene(at);
        if (landApart.Length < lands.Count) landApart = new float[lands.Count * 2];
        for (int i = 0; i < lands.Count; i++) landApart[i] = (lands[i].centre - at).magnitude;
        int drawn = LandCloudsNearest(landApart, lands.Count, landNearest, landShare);
        for (int k = 0; k < landClouds.Length; k++)
        {
            if (k >= drawn)
            {
                landClouds[k] = Vector4.zero;
                if (LandLitPass.On) LandLitPass.Lay(k, Vector4.zero, 0f);
                continue;
            }
            landClouds[k] = overLands[landNearest[k]].Laid(lands[landNearest[k]].centre, landDay * landShare[k]);
            if (LandLitPass.On) LandLitPass.Lay(k, LandUnder.Of(lands[landNearest[k]], overLands[landNearest[k]]), landShare[k] * LandUnder.Lit(SunDirection(HourHere, Latitude).y));
        }
        Shader.SetGlobalVectorArray(LandId, landClouds);
    }

    readonly System.Collections.Generic.List<IslandSeen> breezing = new();
    readonly Vector4[] breezeAt = new Vector4[4], breezeWay = new Vector4[4];
    static readonly int BreezeAtId = Shader.PropertyToID("_SeaBreeze4"), BreezeWayId = Shader.PropertyToID("_SeaBreezeWay4");

    void BreezeWater(Vector2 at)
    {
        var pace = Pace.Settings;
        float h = HourAt(GameClock.World, World.InScene(at));
        float sea = LandAndSeaBreeze.SeaShape(h, pace) * (pace[LandAndSeaBreeze.SeaBreeze] > 0f ? 1f : 0f), land = LandAndSeaBreeze.LandShape(h, pace) * (pace[LandAndSeaBreeze.LandBreeze] > 0f ? 1f : 0f);
        float front = pace[LandAndSeaBreeze.BreezeKm] * 1000f * (sea >= land
            ? LandAndSeaBreeze.Front(h, pace[LandAndSeaBreeze.SeaBreezeFrom], pace[LandAndSeaBreeze.SeaBreezeMost], pace[LandAndSeaBreeze.SeaBreezeTo])
            : LandAndSeaBreeze.Front(h, pace[LandAndSeaBreeze.LandBreezeFrom], pace[LandAndSeaBreeze.LandBreezeMost], pace[LandAndSeaBreeze.LandBreezeTo]));
        float k = LandAndSeaBreeze.Yields(WeatherCells.Strength(OwnWindHere.magnitude)) * LandAndSeaBreeze.Stilled(Here.storm) * Mathf.Max(sea, land);
        for (int i = 0; i < 4; i++) breezeAt[i] = breezeWay[i] = Vector4.zero;
        if (k > 0f && force == null)
            for (int i = 0, n = 0; i < breezing.Count && n < 4; i++)
            {
                var plan = breezing[i];
                float share = LandAndSeaBreeze.Share(plan.kind);
                if (share <= 0f) continue;
                var extent = plan.Extent;
                breezeAt[n] = new Vector4(extent.centre.x, extent.centre.y, extent.ShoreRadius, front);
                breezeWay[n++] = new Vector4(Mathf.Cos(extent.turn), Mathf.Sin(extent.turn), extent.stretch, share * k);
            }
        Shader.SetGlobalVectorArray(BreezeAtId, breezeAt);
        Shader.SetGlobalVectorArray(BreezeWayId, breezeWay);
    }

    void BreezingNear(Vector2 at)
    {
        at = World.InScene(at);
        int islands = IslandsSeen.FocusSeed;
        if (islands == IslandsSeen.AnySeed) { breezing.Clear(); return; }
        IslandsSeen.Near(islands, at, 9000f, breezing);
        breezing.Sort((a, b) => (a.centre - at).sqrMagnitude.CompareTo((b.centre - at).sqrMagnitude));
    }

    [Header("Cloud shadows")]
    [Tooltip("The side of the square of shadows round the view (m), and its texels a side.")]
    public float shadowSpan = 9000f;
    public int shadowTexels = 256;
    RenderTexture shadows, disc;
    Material shadowMaterial;
    float shadowHere = 1f, shadowWanted = 1f;
    bool readingShadow;

    public float SunThroughHere => shadowHere;

    void CloudsBaked()
    {
        if (shadowMaterial == null)
        {
            var shader = Shader.Find("Hidden/Boat/Cloud Pass");
            if (shader == null) return;
            shadowMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        }
        CloudFields.Make(shadowMaterial, CloudFluff.Strength > 0f);
    }

    [System.NonSerialized] public float? overTheClouds;

    float OverClouds()
    {
        var eye = Application.isPlaying ? Camera.main : null;
        return eye == null ? 0f : overTheClouds ?? AboveTheClouds.Share(eye.transform.position.y - SkyFaces.SeaLevel, cloudBase);
    }

    void CloudShadows(Vector2 at)
    {
        if (shadowMaterial == null) return;
        if (shadows == null)
        {
            shadows = new RenderTexture(shadowTexels, shadowTexels, 0, RenderTextureFormat.R16, RenderTextureReadWrite.Linear)
            {
                name = "Cloud shadows", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };
            shadows.Create();
        }
        if (!Application.isPlaying || GameClock.Frame % 2 == 0)
        {
            float texel = shadowSpan / shadowTexels;
            var corner = new Vector2(Mathf.Floor((at.x - shadowSpan * 0.5f) / texel) * texel, Mathf.Floor((at.y - shadowSpan * 0.5f) / texel) * texel);
            var rect = new Vector4(corner.x - World.By.x, corner.y - World.By.y, 1f / shadowSpan, shadowTexels);
            shadowMaterial.SetVector(CloudShadowsShown.RectId, rect);
            shadowMaterial.SetFloat(CloudsLeastId, EveningLight.CloudsLeast(SunDirection(HourHere, Latitude).y));
            if (SkyLooks.Shown != SkyLooks.None) SunsDiscThroughClouds();
            Graphics.Blit(null, shadows, shadowMaterial, ShadowPass);
            CloudShadowsShown.Picture(shadows, AboveTheClouds.ShadowsLaid(rect, OverClouds()));
            if (!readingShadow && SystemInfo.supportsAsyncGPUReadback)
            {
                readingShadow = true;
                UnityEngine.Rendering.AsyncGPUReadback.Request(shadows, 0, shadowTexels / 2 - 1, 2, shadowTexels / 2 - 1, 2, 0, 1, TextureFormat.R16, shadowRead ??= ShadowRead);
                if (!Application.isPlaying) UnityEngine.Rendering.AsyncGPUReadback.WaitAllRequests();
            }
        }
        shadowHere = Mathf.Lerp(shadowHere, AboveTheClouds.SunLeft(shadowWanted, OverClouds()), 1f - Mathf.Exp(-GameClock.Step / 0.4f));
        CloudShadowsShown.Here(shadowHere);
        CloudShadowsShown.Over(OverClouds());
    }

    const int ShadowPass = 2, DiscPass = 10, DiscDots = 32;
    static readonly int DiscId = Shader.PropertyToID("_CloudDiscTex");

    void SunsDiscThroughClouds()
    {
        if (disc == null)
        {
            disc = new RenderTexture(DiscDots, DiscDots, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear)
            {
                name = "The sun's disc through the clouds", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave,
            };
            disc.Create();
        }
        Graphics.Blit(null, disc, shadowMaterial, DiscPass);
        shadowMaterial.SetTexture(DiscId, disc);
    }

    System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> shadowRead;

    void ShadowRead(UnityEngine.Rendering.AsyncGPUReadbackRequest r)
    {
        readingShadow = false;
        if (r.hasError) return;
        var d = r.GetData<ushort>();
        float sum = 0f;
        for (int i = 0; i < d.Length; i++) sum += d[i] / 65535f;
        if (d.Length > 0) shadowWanted = sum / d.Length;
    }

    [System.NonSerialized] byte[] storms;
    float stormsX0, stormsZ0;
    static readonly int StormsId = Shader.PropertyToID("_SeaStorms"), StormsRectId = Shader.PropertyToID("_SeaStormsRect");

    public bool HasStorms => storms != null && storms.Length >= RegionTexels * RegionTexels;

    public float StormAt(Vector2 xz)
    {
        if (storms == null || storms.Length < RegionTexels * RegionTexels) return Here.storm;
        const int n = RegionTexels;
        xz = World.Of(xz);
        float u = Mathf.Clamp((xz.x - stormsX0) / MapSize * n - 0.5f, 0f, n - 1f), v = Mathf.Clamp((xz.y - stormsZ0) / MapSize * n - 0.5f, 0f, n - 1f);
        if (float.IsNaN(u) || float.IsNaN(v)) return Here.storm;
        int i = Mathf.Clamp((int)u, 0, n - 2), j = Mathf.Clamp((int)v, 0, n - 2);
        float fu = u - i, fv = v - j;
        float low = Mathf.Lerp(storms[j * n + i], storms[j * n + i + 1], fu), high = Mathf.Lerp(storms[(j + 1) * n + i], storms[(j + 1) * n + i + 1], fu);
        return Mathf.Lerp(low, high, fv) / 255f;
    }

    public const float MidLayerTop = 5350f;
    const int CeilingCells = WeatherMapBake.CeilingCells;
    Texture2D ceilings;
    [System.NonSerialized] float[] ceilingShare, ceilingAcross, ceilingPx, plainPx, dampPx, dampWas, ceilingShown;
    [System.NonSerialized] byte[] wasTops, wasStorm, wasRain, overcastMost;
    static readonly int CeilingsId = Shader.PropertyToID("_CloudCeilings");

    static readonly int NeedsId = Shader.PropertyToID("_CloudNeeds"), NeedsLookId = Shader.PropertyToID("_CloudNeedsLook"), RoofId = Shader.PropertyToID("_CloudRoof"), WildsId = Shader.PropertyToID("_CloudWilds");
    [System.NonSerialized] CloudNeeds needs;
    [System.NonSerialized] System.Threading.Tasks.Task<CloudNeeds> needsMade;
    Texture2D needsShown;

    void Needs()
    {
        bool plain = CloudFluff.Strength <= 0f && CloudSea.Strength <= 0f, gathered = CloudFluff.Strength >= 1f;
        if (needsShown == null) SetT(NeedsId, Texture2D.blackTexture);
        if (needs != null && needs.gathered != gathered) needs = null;
        if (needs == null && (plain || gathered))
        {
            needsMade ??= System.Threading.Tasks.Task.Run(() => CloudNeeds.Of(gathered));
            if (!Application.isPlaying || GameClock.FramesFixed) needsMade.Wait();
            if (needsMade.IsCompleted)
            {
                needs = needsMade.Result;
                needsMade = null;
                if (needsShown != null) DestroyImmediate(needsShown);
                needsShown = new Texture2D(needs.cells, needs.cells, TextureFormat.RGBAFloat, false, true)
                {
                    name = "Cloud needs", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave,
                };
                needsShown.SetPixelData(needs.needs, 0);
                needsShown.Apply(false, true);
                SetT(NeedsId, needsShown);
            }
        }
        SetV(NeedsLookId, needs != null && (plain || gathered) ? needs.Look : Vector4.zero);
    }

    Texture2D wildsShown;
    [System.NonSerialized] float[] wildsPx;
    [System.NonSerialized] CloudWilds wildsBefore;
    [System.NonSerialized] int wildsX, wildsZ;
    [System.NonSerialized] bool wildsKnown, wildsOfTwo;

    void Wilds(bool gathered)
    {
        bool known = wildsKnown && mapBlend.CornerX == wildsX && mapBlend.CornerZ == wildsZ;
        wildsKnown = gathered;
        if (!gathered)
        {
            SetT(WildsId, Texture2D.blackTexture);
            return;
        }
        wildsPx ??= new float[bake.wilds.Length];
        wildsBefore ??= new CloudWilds();
        wildsOfTwo = mapBlend.FromShown;
        if (wildsOfTwo && !known) wildsBefore.Fill(mapBlend.FromWeather, mapBlend.FromSheets, MapSize);
        if (wildsOfTwo) wildsBefore.And(bake.wild);
        else wildsBefore.Same(bake.wild);
        wildsBefore.Into(wildsPx);
        wildsBefore.Same(bake.wild);
        (wildsX, wildsZ) = (mapBlend.CornerX, mapBlend.CornerZ);
        WildsShown();
    }

    void WildsSettled()
    {
        if (!wildsKnown || !wildsOfTwo) return;
        wildsOfTwo = false;
        wildsBefore.Into(wildsPx);
        WildsShown();
    }

    void WildsShown()
    {
        if (wildsShown == null)
            wildsShown = new Texture2D(CloudWilds.Cells, CloudWilds.Cells, TextureFormat.RGBAFloat, false, true)
            {
                name = "Cloud wilds", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave,
            };
        wildsShown.SetPixelData(wildsPx, 0);
        wildsShown.Apply(false, false);
        SetT(WildsId, wildsShown);
    }

    void Ceilings()
    {
        Needs();
        Wilds(CloudFluff.Strength >= 1f && CloudFields.Made);
        const int cells = CeilingCells * CeilingCells;
        ceilingShare ??= new float[cells];
        ceilingAcross ??= new float[cells];
        ceilingPx ??= new float[cells];
        byte[] tops = bake.tops, storm = bake.storm, rain = bake.rain;
        if (mapBlend.FromShown)
        {
            wasTops ??= new byte[cells];
            wasStorm ??= new byte[cells];
            wasRain ??= new byte[cells];
            System.Array.Copy(tops, wasTops, cells);
            System.Array.Copy(storm, wasStorm, cells);
            System.Array.Copy(rain, wasRain, cells);
            WeatherMapBake.Gather(mapBlend.FromWeather, mapBlend.FromSheets, wasTops, wasStorm, wasRain);
            tops = wasTops;
            storm = wasStorm;
            rain = wasRain;
        }
        float fairLeast = CloudFluff.Strength >= 1f && needs != null ? needs.Ceiling : CloudFluff.Strength > 0f ? CloudFluff.CeilingLeast : CloudSea.Strength > 0f ? CloudSea.CeilingLeast : 0.16f;
        WeatherMapBake.Ceilings(tops, storm, rain, cloudBase, cloudTop, ceilingShare, ceilingAcross, ceilingPx, fairLeast);
        MountainLid(fairLeast);
        plainPx ??= new float[cells];
        ceilingShown ??= new float[cells * 4];
        if (CloudFluff.Strength >= 1f && CloudFields.Made)
        {
            overcastMost ??= new byte[cells];
            System.Array.Copy(bake.overcast, overcastMost, cells);
            if (mapBlend.FromShown) WeatherMapBake.GatherOvercast(mapBlend.FromWeather, overcastMost);
            WeatherMapBake.Plain(tops, storm, rain, overcastMost, ceilingShare, ceilingAcross, plainPx);
        }
        else System.Array.Clear(plainPx, 0, cells);
        dampPx ??= new float[cells];
        System.Array.Copy(bake.damp, dampPx, cells);
        if (mapBlend.FromShown)
        {
            dampWas ??= new float[cells];
            WeatherMapBake.Damp(mapBlend.FromWeather, mapBlend.FromSheets, CloudFluff.Strength <= 0f, dampWas);
            for (int k = 0; k < cells; k++) dampPx[k] = Mathf.Max(dampPx[k], dampWas[k]);
        }
        SetF(RoofId, RoofOver(WeatherMapBake.Shown(ceilingPx, plainPx, dampPx, cloudBase, cloudTop, MidLayerTop, ceilingShown)));
        if (ceilings == null)
        {
            ceilings = new Texture2D(CeilingCells, CeilingCells, TextureFormat.RGBAFloat, false, true)
            {
                name = "Cloud ceilings",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point,
                hideFlags = HideFlags.DontSave,
            };
        }
        ceilings.SetPixelData(ceilingShown, 0);
        ceilings.Apply(false, false);
        SetT(CeilingsId, ceilings);
    }

    [System.NonSerialized] WeatherGathered gathered;

    bool Gathered(Vector2 at, double now, out double then)
    {
        then = now;
        using var cost = Cost.Of("Sky.Cells");
        if (held != null)
        {
            held(at, systems);
            return true;
        }
        if (!Application.isPlaying || region == null || GameClock.FramesFixed)
        {
            WeatherCells.Now(seed, now, Pace.Settings, at, systems, hourShift: Shift);
            return true;
        }
        gathered ??= new WeatherGathered();
        if (gathered.Begun && !gathered.Done) return false;
        if (gathered.Gathers(seed, now, Pace.Settings, at, Shift))
        {
            then = gathered.Weather;
            gathered.Land(systems);
            return true;
        }
        if (gathered.Begun)
        {
            gathered.Forget();
            WeatherCells.Now(seed, now, Pace.Settings, at, systems, hourShift: Shift);
            return true;
        }
        gathered.Begin(seed, now, Pace.Settings, at, Shift, CapsNear(at));
        return false;
    }

    void StartRegion(Vector2 at, Vector2 drift)
    {
        float texel = MapSize / RegionTexels;
        bakeX0 = WeatherMapBake.Corner(at.x, texel);
        bakeZ0 = WeatherMapBake.Corner(at.y, texel);
        bakeRow = 0;
        if (bake == null || bake.Busy) bake = new WeatherMapBake();
        bake.Begin(seed, bakeX0, bakeZ0, texel, drift, systems, CloudFluff.Strength <= 0f, force, forcedAt ??= ForcedAt);
        bakeAway = Application.isPlaying && region != null && !GameClock.Scripted && (force == null || !GameClock.FramesFixed);
        landWhenDone = bakeAway && !GameClock.FramesFixed;
        if (bakeAway) bake.BakeAway();
        using (Cost.Of("Sky.LandClouds")) LandClouds(at);
        using (Cost.Of("Sky.ForestCapNear")) ForestCapNear(at);
        using (Cost.Of("Sky.MountainWeather")) MountainWeather(at);
        using (Cost.Of("Sky.BreezingNear")) BreezingNear(at);
    }

    void Region(int rows)
    {
        if (region == null)
        {
            region = new Texture2D(RegionTexels, RegionTexels, TextureFormat.RGBA32, false, true)
            {
                name = "Cloud region",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
        }
        float texel = MapSize / RegionTexels;
        if (landWhenDone && bake.Busy) return;
        int end = landWhenDone ? RegionTexels : Mathf.Min(RegionTexels, bakeRow + rows);
        if (!bakeAway) bake.RowsAtOnce(bakeRow, end);
        bakeRow = end;
        if (bakeRow < RegionTexels) return;
        bakeRow = -1;
        if (bakeAway) bake.Finish();
        else bake.Gathered();
        region.SetPixelData(bake.weather, 0);
        region.Apply(false, false);
        mapBlend ??= new WeatherMapBlend(RegionTexels, BakesBlendOver);
        ClearVeils(texel);
        mapBlend.Begin(bake.drawn, bake.sheets,
            Mathf.RoundToInt(bakeX0 / texel), Mathf.RoundToInt(bakeZ0 / texel), GameClock.Time, bakeSmooth);
        ShowWeatherMaps();
        Ceilings();
        SetV(RegionRectId, new Vector4(bakeX0 - World.By.x, bakeZ0 - World.By.y, 1f / MapSize, 1f));
        if (storms == null || storms.Length != RegionTexels * RegionTexels) storms = new byte[RegionTexels * RegionTexels];
        System.Array.Copy(bake.storms, storms, storms.Length);
        stormsX0 = bakeX0;
        stormsZ0 = bakeZ0;
        Shader.SetGlobalTexture(StormsId, region);
        Shader.SetGlobalVector(StormsRectId, new Vector4(bakeX0 - World.By.x, bakeZ0 - World.By.y, 1f / MapSize, 1f));
    }

    void ShowWeatherMaps()
    {
        if (mapBlend == null || !mapBlend.Show(GameClock.Time)) return;
        regionShown = Shown(regionShown, "Cloud region shown", mapBlend.Weather);
        sheetsShown = Shown(sheetsShown, "Cloud region sheets shown", mapBlend.Sheets);
        SetT(RegionId, regionShown);
        SetT(Region2Id, sheetsShown);
        if (mapBlend.Settled) WildsSettled();
    }

    static Texture2D Shown(Texture2D tex, string name, uint[] data)
    {
        if (tex == null)
        {
            tex = new Texture2D(RegionTexels, RegionTexels, TextureFormat.RGBA32, true, true)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
        }
        tex.GetPixelData<uint>(0).CopyFrom(data);
        tex.Apply(true, false);
        return tex;
    }

    public static WeatherCells.Local ForcedAt(WeatherCells.Local f, Vector2 xz, int seed) =>
        WeatherHere.ForcedAt(f, xz, seed, Mathf.PerlinNoise(WeatherHere.ForcedRentX(xz, seed), WeatherHere.ForcedRentY(xz)));

    void MakeProbe()
    {
        QualitySettings.realtimeReflectionProbes = true;
        var go = new GameObject("Sky reflection") { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        probe = go.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
        probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.IndividualFaces;
        probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.Skybox;
        probe.cullingMask = 0;
        probe.size = new Vector3(100000f, 20000f, 100000f);
        probe.resolution = 128;
        probe.hdr = true;
        probe.importance = 10;
        if (ambientCompute != null && SystemInfo.supportsComputeShaders) mirrored ??= new SkyMirrored(ambientCompute, probe);
        nextProbe = 0f;
    }

    static Texture2D Footprints()
    {
        const int n = CloudNoise.FootprintSize;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true)
        {
            name = "Cloud footprints",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        CloudNoise.Footprints(n, out var r, out var g);
        var px = new Color32[n * n];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(r[i], g[i], 0, 255);
        tex.SetPixels32(px);
        tex.Apply(false);
        return tex;
    }

    static Texture3D Noise3D(string name, int size, System.Func<Vector3, float> f)
    {
        var tex = new Texture3D(size, size, size, TextureFormat.R8, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Trilinear,
            hideFlags = HideFlags.DontSave,
        };
        tex.SetPixelData(CloudNoise.Volume(size, f), 0);
        tex.Apply(true);
        return tex;
    }
}
