using UnityEngine;

// The sky over the sea (Sky.shader): blue, with the sun, cirrus high up, cumulus in every size, patches
// of altocumulus, and the weather (WeatherCells): regions of clear sky, fair-weather cumulus and grey
// sheets, and cells that build into towers and then either break into storms or dissipate. All of it is
// fixed by the seed and drifts with the wind on the sea's clock (D2, D3), so every player sees the same
// sky. Where the player is, the weather sets the wind and the sea (driveSea), the light and the haze: sail
// into a storm and you're in a gale. A reflection probe that sees only the sky puts the clouds in the water.
[ExecuteAlways]
public partial class Sky : MonoBehaviour
{
    /// <summary>The sky in the scene, if there is one.</summary>
    public static Sky Instance { get; private set; }

    public Material material;
    public ComputeShader ambientCompute;
    public Light sun;
    public int seed = DefaultSeed;
    [Tooltip("The cloud layer: the bases, and the tallest tower's top (m).")]
    public float cloudBase = DefaultCloudBase, cloudTop = DefaultCloudTop;
    [Tooltip("The weather where the player is sets the sea's wind (in half steps of strength). Off when the test's wind keys or a probe set it by hand.")]
    public bool driveSea = true;
    [Tooltip("How far the clouds drift for each m/s of wind at the sea (they're higher, where it blows harder).")]
    public float drift = 1.0f;
    /// <summary>The same weather everywhere, set by hand (tools/sky.sh, to look at one kind of sky); null
    /// for the weather from the seed and the clock.</summary>
    public WeatherCells.Local? force;
    public System.Action<Vector2, WeatherCells.Systems> held;
    /// <summary>The first breeze (B35; GLOSSARY: first breeze): while the world's time is before `breezeUntil` the wind
    /// where the player is blows this way at this strength, steady, whatever the weather's own wind is doing, and
    /// the sea is the sea that wind raises; after it, over BreezeFades seconds, the weather's own again. The sky
    /// stays the weather's throughout. Land/Castaway sets it (no strength: no breeze).</summary>
    public Vector2 breezeToward;
    public float breezeStrength;
    public double breezeUntil = double.NegativeInfinity;
    /// <summary>How long the first breeze takes to give way to the weather's own wind (s).</summary>
    public const float BreezeFades = WeatherHere.BreezeFades;
    public double gustStrikes = double.NaN;
    public Vector2 gustPlace;
    public float gustStrength, gustLeaves = 1f;
    public const float GustWarns = StartingWind.Warns, GustHolds = StartingWind.Holds, GustRises = StartingWind.Rises, GustRuns = 14f, GustWide = 70f;

    public float GustComing
    {
        get
        {
            if (double.IsNaN(gustStrikes)) return 0f;
            double t = GameClock.World - gustStrikes;
            if (t < -GustWarns) return 0f;
            if (t < 0.0) return (float)((t + GustWarns) / GustWarns);
            if (t < GustHolds) return 1f;
            return Mathf.Clamp01(1f - (float)(t - GustHolds) / GustRises);
        }
    }

    public bool GustWarning => !double.IsNaN(gustStrikes) && GameClock.World >= gustStrikes - GustWarns && GameClock.World < gustStrikes;

    [Header("Sun and air")]
    [Tooltip("The time of day (hours, 0-24): where the sun is. The test's 9 and 0 keys move it for now; the shared clock will later.")]
    public float hour = 15.5f;
    [Tooltip("How far north of the equator (degrees): the sun's path across the sky.")]
    public float latitude = DefaultLatitude;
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

    /// <summary>How far the day has been moved on or back by hand (hours): the host's, for everyone (Net/NetWorld).</summary>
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

    public void ShiftTo(float to, double at)
    {
        shiftTo = to;
        shiftAt = at;
    }

    public double Days => Pace.Settings.Days(GameClock.World, Shift);

    public Vector2 PlaceHere => placeHere;

    /// <summary>Puts the hour by hand, and it stands there (a tool's view).</summary>
    public void SetHour(float h)
    {
        dayByClock = false;
        hour = Mathf.Repeat(h, 24f);
    }

    /// <summary>Moves the time of day on or back (the test's keys): the day runs on from there.</summary>
    public void ShiftHour(float by)
    {
        if (dayByClock) HourShift += by;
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
        shiftTo = from + by;
        shiftAt = at;
    }

    /// <summary>The way to the moon now, and how much of its face is lit (0 new, 1 full).</summary>
    public Vector3 MoonDirection { get; private set; } = Vector3.up;
    public float MoonLit { get; private set; }
    /// <summary>How far into the night it is (0 by day and at dusk, 1 when the stars are all out).</summary>
    public float Night { get; private set; }

    static readonly int NightId = Shader.PropertyToID("_Night"), StarXId = Shader.PropertyToID("_StarTurnX"), StarYId = Shader.PropertyToID("_StarTurnY"),
        StarZId = Shader.PropertyToID("_StarTurnZ"), PoleStarId = Shader.PropertyToID("_PoleStar"), NightGlowId = Shader.PropertyToID("_NightGlow"),
        TrueSunId = Shader.PropertyToID("_TrueSun"), MoonDirId = Shader.PropertyToID("_MoonDir"), MoonSmallId = Shader.PropertyToID("_MoonSmall"),
        MoonLightId = Shader.PropertyToID("_MoonLight"), SunDiscId = Shader.PropertyToID("_SunDisc");
    static readonly int[] PointerIds = { Shader.PropertyToID("_StarPointer0"), Shader.PropertyToID("_StarPointer1"), Shader.PropertyToID("_StarPointer2") };
    static readonly Color MoonTint = new(0.62f, 0.74f, 1f), NightGlow = new(0.010f, 0.014f, 0.026f);

    // The night sky's own things (D15): the moon and its small moon where the day of the month puts
    // them, the stars turned about the pole by the hour and the day of the year. And whose light it
    // is: the sun's, or deep in the night the moon's (the same air and clouds, lit far more dimly:
    // the view adjusts, Adapt). Returns the way to that light and its colour above the air.
    Vector3 NightSky(Vector3 sunDir, float baseIntensity, out Vector4 light)
    {
        double days = Days;
        float month = (float)(days / monthDays % 1.0);
        // The moon lags the sun by the day of the month (it rises about three hours later each night),
        // and swings north and south of the sun's path.
        MoonDirection = SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        MoonLit = 0.5f * (1f - Vector3.Dot(MoonDirection, sunDir));
        Night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sunDir.y));

        // The small moon goes round the moon, a little tilted: in front of it for half its round, behind for half.
        float round = (float)(days / smallMoonDays % 1.0) * 2f * Mathf.PI, r = moonRadius * Mathf.Deg2Rad;
        var side = Vector3.Cross(MoonDirection, Vector3.up).normalized;
        var up = Vector3.Cross(side, MoonDirection);
        var small = (MoonDirection + (side * Mathf.Cos(round) + up * (0.35f * Mathf.Sin(round))) * (r * 4.2f)).normalized;

        // The stars' sphere: turned about the pole once a day and once more a year.
        var pole = new Vector3(0f, Mathf.Sin(latitude * Mathf.Deg2Rad), Mathf.Cos(latitude * Mathf.Deg2Rad));
        float turned = (float)((days * (1.0 + 1.0 / yearDays)) % 1.0) * 360f;
        var toStars = Matrix4x4.Rotate(Quaternion.AngleAxis(-turned, pole));
        SetV(StarXId, toStars.GetRow(0));
        SetV(StarYId, toStars.GetRow(1));
        SetV(StarZId, toStars.GetRow(2));
        var figure = Figure();
        SetV(PoleStarId, Star(figure.pole));
        for (int i = 0; i < PointerIds.Length; i++) SetV(PointerIds[i], i < figure.pointers.Length ? Star(figure.pointers[i]) : Vector4.zero);
        float gloom = Mathf.Max(Mathf.Max(Here.Dark, Here.overcast), Mathf.Max(Here.rainSheet, Here.stratus));
        SetV(NightId, new Vector4(Night, 1f - 0.5f * MoonLit * Mathf.Clamp01(MoonDirection.y * 4f), seed, 0f));
        SetV(NightGlowId, (Vector4)(NightGlow * (1f + 2f * MoonLit * Mathf.Clamp01(MoonDirection.y * 3f))));
        SetV(TrueSunId, sunDir);
        SetV(MoonDirId, new Vector4(MoonDirection.x, MoonDirection.y, MoonDirection.z, r));
        SetV(MoonSmallId, new Vector4(small.x, small.y, small.z, r * 0.27f * (Mathf.Sin(round) < 0f ? -1f : 1f)));
        SetV(MoonLightId, (Vector4)(new Color(1f, 0.98f, 0.92f) * Mathf.Lerp(0.3f, 1.1f, Night)));

        // Whose light: the sun's until it is well down, then the moon's while it is up.
        float byMoon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.17f, -0.27f, sunDir.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, MoonDirection.y));
        bool moonlit = sunDir.y < -0.17f && byMoon > 0f;
        SetF(SunDiscId, moonlit ? 0f : 1f);
        light = moonlit ? (Vector4)(MoonTint * (moonBright * MoonLit * byMoon * baseIntensity)) : (Vector4)(sunBase.linear * baseIntensity);
        return moonlit ? MoonDirection : sunDir;
    }

    const int MapTexels = 512;

    static Texture3D shape, detail;
    static Texture2D footprints;
    ReflectionProbe probe;
    /// <summary>For measuring: the water's picture of the sky is not redrawn.</summary>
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
    const int RegionTexels = 128;
    public const int RowsAFrame = 4, ScriptedRowsAFrame = 16;
    readonly WeatherCells.Systems systems = new();
    Vector2 windHere, placeHere, driftNow;

    /// <summary>The weather at a place now (within about 90 km of the camera, where the systems are gathered).</summary>
    public WeatherCells.Local WeatherAt(Vector2 xz) => force ?? WeatherCells.At(seed, xz, driftNow, systems);

    readonly WeatherCells.Systems pastSystems = new();
    System.Func<double, SeaWeather> pastWeather;
    // The bake under way: the next row to do (-1 none), its corner and the clouds' drift.
    int bakeRow = -1;
    float bakeX0, bakeZ0;
    Vector2 bakeDrift;
    [System.NonSerialized] Color32[] px, px2; // (not kept over a reload of the scripts: they would come back empty)
    float sunIntensity = -1f, sunFelt = -1f;
    Color sunBase = Color.white;
    bool sunBaseKept;
    float nextAir = -1f, airHour = float.NaN;
    Vector3 horizonLight, ambientTopLight, ambientBottomLight;
    [System.NonSerialized] FarHaze far;
    [System.NonSerialized] bool regionMade;

    public FarHaze Far => far ??= new FarHaze();
    float adapt = 1f;
    static float noonHorizon = -1f;

    /// <summary>How much the view is brightened as the light fades (an eye or a camera adjusting): 1 by
    /// day, more at dusk. The sky, the sun and the ambient light are all scaled by it alike.</summary>
    public float Adapt => adapt;

    /// <summary>The sky's colour along the horizon now (linear), for the fog and the haze.</summary>
    public Color Horizon => new(horizonLight.x, horizonLight.y, horizonLight.z);

    /// <summary>The weather where the camera is now.</summary>
    public WeatherCells.Local Here { get; private set; }

    /// <summary>The weather's own wind where the camera is (m/s, the way it blows toward), before the
    /// sea takes it in steps.</summary>
    public Vector2 WindHere => windHere;

    /// <summary>The systems and cells gathered round the camera at the last bake.</summary>
    public WeatherCells.Systems Systems => systems;

    /// <summary>The weather where the camera is, in words, for the readout (the sign to read, D2).</summary>
    public string Summary
    {
        get
        {
            var cam = Camera.main;
            Vector2? at = cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : (Vector2?)null;
            return WeatherHere.Summary(Here, at, systems, force != null);
        }
    }

    static readonly int Region2Id = Shader.PropertyToID("_CloudRegion2"), SunDimId = Shader.PropertyToID("_SunDim");
    static readonly int RegionId = Shader.PropertyToID("_CloudRegion"), RegionRectId = Shader.PropertyToID("_CloudRegionRect"),
        ShapeId = Shader.PropertyToID("_CloudShape"), FootId = Shader.PropertyToID("_CloudFoot"), DetailId = Shader.PropertyToID("_CloudDetail"),
        WindDirId = Shader.PropertyToID("_CloudWindDir"),
        WindId = Shader.PropertyToID("_CloudWind"), RainFallId = Shader.PropertyToID("_RainFall"), CoverageId = Shader.PropertyToID("_CloudCoverage"),
        CirrusId = Shader.PropertyToID("_CirrusCover"), SeaFlashId = Shader.PropertyToID("_SeaFlash"), DensityId = Shader.PropertyToID("_CloudDensity"),
        BaseId = Shader.PropertyToID("_CloudBase"), TopId = Shader.PropertyToID("_CloudTop"),
        SunDirId = Shader.PropertyToID("_SunDirection"), SunColorId = Shader.PropertyToID("_SunColor"),
        FromPassId = Shader.PropertyToID("_CloudsFromPass"), StepScaleId = Shader.PropertyToID("_CloudStepScale"),
        HorizonId = Shader.PropertyToID("_HorizonColor"), LightId = Shader.PropertyToID("_CloudLight"), ExposureId = Shader.PropertyToID("_SkyExposure"),
        AmbientTopId = Shader.PropertyToID("_AmbientTop"), AmbientBottomId = Shader.PropertyToID("_AmbientBottom"),
        TransmittanceId = Shader.PropertyToID("_AtmoTransmittance"), MultiId = Shader.PropertyToID("_AtmoMulti");

    void OnEnable()
    {
        Instance = this;
        if (material == null) return;
        if (shape == null) shape = Noise3D("Cloud shape", CloudNoise.ShapeSize, CloudNoise.Shape);
        if (detail == null) detail = Noise3D("Cloud detail", CloudNoise.DetailSize, CloudNoise.Detail);
        SetT(ShapeId, shape);
        SetT(DetailId, detail);
        if (footprints == null) footprints = Footprints();
        SetT(FootId, footprints);
        SetT(TransmittanceId, Atmosphere.TransmittanceTable);
        SetT(MultiId, Atmosphere.MultipleScatteringTable);
        if (sun != null && !sunBaseKept)
        {
            sunBase = sun.color;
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
        EnvironmentAsPlayed();
    }

    void OnDisable()
    {
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= ShowAsPlayed;
        UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= PutBack;
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= FlashOutOfProbe;
        UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= FlashBack;
        if (Instance == this) Instance = null;
        Shader.SetGlobalVector(StormsRectId, Vector4.zero);
        Shader.SetGlobalVector(ShadowRectId, Vector4.zero);
        if (shadows != null) { shadows.Release(); DestroyImmediate(shadows); shadows = null; }
        if (shadowMaterial != null) { DestroyImmediate(shadowMaterial); shadowMaterial = null; }
        storms = null;
        if (sun != null && sunIntensity >= 0f) sun.intensity = sunIntensity;
        if (sun != null && sunBaseKept && Application.isPlaying) sun.color = sunBase;
        if (probe != null)
        {
            probe.enabled = false;
            probe.gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(probe.gameObject);
            else DestroyImmediate(probe.gameObject);
        }
        probe = null;
        probeRender = -1;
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

    System.Threading.Tasks.Task<Fog.Amounts> fogAhead;
    PaceSettings fogPace;
    bool fogPaceKnown;

    Fog.Amounts FogNow(Vector2 at, double now)
    {
        var pace = Pace.Settings;
        if (fogAhead != null)
        {
            if (!fogAhead.IsCompleted) return BankHere;
            fogAhead = null;
        }
        else if (fogPaceKnown && !pace.Equals(fogPace) && Application.isPlaying && !GameClock.Scripted)
        {
            fogPace = pace;
            int s = seed;
            fogAhead = System.Threading.Tasks.Task.Run(() => Fog.At(s, at, now, pace));
            return BankHere;
        }
        fogPace = pace;
        fogPaceKnown = true;
        return Fog.At(seed, at, now, pace);
    }

    void Update()
    {
        using var cost = Cost.Of("Sky.Update");
        if (material == null) return;
        // Until the cloud pass runs for a camera this frame, the skybox marches clouds itself (a pass that's
        // off, or a camera it doesn't serve, never leaves last frame's clouds behind).
        Shader.SetGlobalFloat(FromPassId, 0f);
        Shader.SetGlobalFloat(StepScaleId, 0.35f);
        Apply();
        Gust();
        FogWall();
        if (Application.isPlaying && probe != null && GameClock.Reached(nextProbe) && !noProbe)
        {
            // The clouds move slowly: the water's picture of them needn't be fresh every frame.
            var cam = Camera.main;
            if (cam != null) probe.transform.position = cam.transform.position;
            using (Cost.Of("Sky.Probe")) probeRender = probe.RenderProbe();
            nextProbe = GameClock.Next(2f);
        }
        if (Application.isPlaying && probeRender >= 0 && probe != null && probe.IsFinishedRendering(probeRender) && !noAmbient)
        {
            ambient ??= ambientCompute != null && SystemInfo.supportsComputeShaders ? new SkyAmbient(ambientCompute) : null;
            ambient?.From(probe.realtimeTexture);
            probeRender = -1;
        }
        if (!Application.isPlaying && GameClock.Reached(nextEnvironment)) EnvironmentAsPlayed();
    }

    float nextEnvironment, nextShadowsInEditor;

    void EnvironmentAsPlayed()
    {
        if (Application.isPlaying || material == null || noAmbient) return;
        nextEnvironment = GameClock.Next(5f);
        Shader.SetGlobalFloat(FromPassId, 0f);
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
        var h = Here;
        var t = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, playedWay.y);
        var above = playedLight / Mathf.Max(playedBase, 1e-4f);
        sun.transform.rotation = Quaternion.LookRotation(-playedWay);
        var warm = SunWarmth(playedWay.y);
        sun.color = (new Color(above.x * t.x * warm.x, above.y * t.y * warm.y, above.z * t.z * warm.z) * shadowWanted).gamma;
        sun.intensity = keptIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.Dark) * Mathf.Lerp(1f, 0.7f, h.overcast) * Veiled(h) * Mathf.Lerp(1f, 0.4f, h.stratus) * SunThroughFog;
        Shader.SetGlobalFloat(ShadowHereId, shadowWanted);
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
        toward = breezeToward, strength = breezeStrength, until = breezeUntil, gustStrikes = gustStrikes, gustStrength = gustStrength, gustLeaves = gustLeaves,
    };

    // The weather and the clock into the shader: how much cloud, how far it has drifted, where the sun is;
    // and the weather where the player is into the sea, the light and the haze.
    void Apply()
    {
        var sea = Sea.Instance;
        // The clouds drift the steering way (the way the pressure systems go, fixed by the seed) at a
        // steady fresh breeze, so neither a change of wind strength nor a turn of the wind where you are
        // shifts the whole sky.
        var toward = WeatherCells.Steering(seed) * 8f;
        GameClock.Run();
        double now = Pace.WeatherNow;
        SetF(CoverageId, 0.9f);
        SetF(DensityId, 0.03f);
        SetF(LightId, 1f); // sunlight on clouds, at full
        SetF(BaseId, cloudBase);
        SetF(TopId, cloudTop);
        // Drifted with the wind, wrapped at the map's size (the noise repeats evenly inside it) to stay precise.
        var moved = new Vector2((float)(toward.x * drift * now % MapSize), (float)(toward.y * drift * now % MapSize));
        SetV(WindId, new Vector4(-moved.x, (float)(now * 1.5 % 1e5), -moved.y, (float)(now % 1e5)));
        SetV(WindDirId, toward.normalized);

        var cam = Camera.main;
        var at = cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : Vector2.zero;
        placeHere = at;
        LandCloudsNow(at);
        var fall = sea != null && cam != null ? Spray.RainFall(sea.WindAt(cam.transform.position), sea.weather.windStrength) : Vector3.down * 8f;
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
        // The sea remembers the wind through the weather, while the weather drives it.
        if (sea != null) sea.past = driveSea ? pastWeather ??= Past : null;
        if (bakeRow < 0 && GameClock.Reached(nextRegion))
        {
            // The regional weather round the camera, a kilometre a texel: it changes over minutes.
            nextRegion = GameClock.Next(0.5f);
            bakeSmooth = Application.isPlaying && Mathf.Abs((float)(now - bakeWeather)) <= WeatherJumpSnaps && object.Equals(force, bakeForce) && held == bakeHeld;
            bakeWeather = now;
            bakeForce = force;
            bakeHeld = held;
            var unwrapped = new Vector2((float)(toward.x * drift * now), (float)(toward.y * drift * now));
            driftNow = unwrapped;
            using (Cost.Of("Sky.Cells"))
            {
                if (held != null) held(at, systems);
                else WeatherCells.Now(seed, now, at, systems);
            }
            if (force != null) systems.weatherTime = double.NaN;
            using (Cost.Of("Sky.StartRegion")) StartRegion(at, unwrapped);
            float still, calm;
            using (Cost.Of("Sky.Here"))
            {
                Here = force ?? WeatherCells.At(seed, at, unwrapped, systems);
                BreezeHere = LandAndSeaBreeze.At(seed, at, HourAt(GameClock.World), Pace.Settings);
                OwnWindHere = WeatherCells.Wind(seed, at, systems, out still, out calm);
            }
            CalmHere = calm;
            StillHere = still;
            windHere = LandAndSeaBreeze.Blow(OwnWindHere, Here.storm, BreezeHere, still);
            Fog.Amounts bank;
            using (Cost.Of("Sky.Fog")) bank = heldFog ?? (force != null || held != null || double.IsPositiveInfinity(breezeUntil) ? default : FogNow(at, now));
            BankHere = bank;
            FogHere = bank.fog;
            SeeHere = Fog.SeeFar(bank, Pace.Settings);
            if (Application.isPlaying) using (Cost.Of("Sky.Feel")) Feel(sea);
        }
        using (Cost.Of("Sky.Region")) if (bakeRow >= 0) Region(Application.isPlaying && region != null ? GameClock.Scripted ? ScriptedRowsAFrame : RowsAFrame : RegionTexels);
        ShowWeatherMaps();
        var hereWanted = new Vector4(force != null ? 0.45f : Mathf.Lerp(0.3f, 0.85f, Here.cirrus), Veiled(Here),
            Mathf.Max(Mathf.Max(Here.Dark, Here.overcast * 0.6f), Mathf.Max(Here.rainSheet * 0.9f, Here.stratus * 0.8f)), Murk(Here));
        hereLook = hereLookKnown && bakeSmooth ? Vector4.Lerp(hereLook, hereWanted, 1f - Mathf.Exp(-GameClock.Step / HereFollows)) : hereWanted;
        hereLookKnown = true;
        SetF(CirrusId, hereLook.x);

        // The sun: where the time of day puts it, its light as it is above the air (the sky shader
        // takes the air's colour off it for each cloud's height).
        if (dayByClock && Application.isPlaying) hour = (float)(Days % 1.0 * 24.0);
        Colony.hourStandsStill = !(dayByClock && Application.isPlaying);
        float baseIntensity = sun != null ? (sunIntensity >= 0f ? sunIntensity : sun.intensity) : 1f;
        var dir = NightSky(SunDirection(hour, latitude), baseIntensity, out var lightNow);
        if (Mathf.Abs(Mathf.DeltaAngle(hour * 15f, airHour * 15f)) > 0.75f || float.IsNaN(airHour))
        {
            // The sun moved: the water's picture of the sky and the ambient light catch up now.
            nextProbe = 0f;
        }
        if (GameClock.Reached(nextAir) || Mathf.Abs(Mathf.DeltaAngle(hour * 15f, airHour * 15f)) > 0.75f || float.IsNaN(airHour)) Air(dir, lightNow);
        var sunLight = lightNow * adapt;
        // Under a veil the sun reaching the lower clouds is dimmer.
        SetF(SunDimId, hereLook.y);
        BreezeWater(at);
        SetV(SunDirId, dir);
        SetV(SunColorId, sunLight);
        SetF(ExposureId, exposure * adapt);
        SetV(HorizonId, horizonLight);
        SetV(AmbientTopId, ambientTopLight);
        SetV(AmbientBottomId, ambientBottomLight);

        float gloom = hereLook.z;
        var fog = Horizon.gamma;
        var fogColor = Color.Lerp(new Color(Mathf.Clamp01(fog.r), Mathf.Clamp01(fog.g), Mathf.Clamp01(fog.b)), new Color(0.45f, 0.48f, 0.52f) * fog.maxColorComponent, gloom) * FogDimmed(gloom, hereLook.w);
        var flash = Shader.GetGlobalVector(SeaFlashId);
        if (hereLook.w > 0f && flash.x > 0f)
            fogColor = (fogColor.linear + new Color(flash.x, flash.y, flash.z) * (MurkFlash * hereLook.w)).gamma;
        ShowFog(dir, fogColor);
        FarHazeNow(dir, sunLight, fogColor);
        if (Application.isPlaying && sun != null)
        {
            // The scene's sun is the sun through the air at sea level: white at noon, gold and dim at dusk.
            sun.transform.rotation = Quaternion.LookRotation(-dir);
            var t = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, dir.y);
            var above = lightNow / Mathf.Max(baseIntensity, 1e-4f);
            // (And through the cloud over the view: the shadows' own picture, CloudShadows.)
            CloudShadows(at);
            var warm = SunWarmth(dir.y);
            sun.color = (new Color(above.x * t.x * warm.x, above.y * t.y * warm.y, above.z * t.z * warm.z) * shadowHere).gamma;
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

    // The air's light, marched on the CPU now and then: the horizon all round (the haze and the fog), the
    // sky's light on the tops of clouds, and on their bases the sky's light dimmed and the sea's glow.
    void Air(Vector3 dir, Vector4 sunLight)
    {
        nextAir = GameClock.Next(0.5f);
        airHour = hour;
        var s = new Vector3(sunLight.x, sunLight.y, sunLight.z);
        Vector3 horizonSum = Vector3.zero, topSum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            horizonSum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, dir);
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f })
                topSum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, dir);
        }
        // Adjust to the light: as the horizon dims below its brightness at noon, brighten everything,
        // but only partly (the square root), so dusk is still dusk.
        if (noonHorizon < 0f) noonHorizon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, SunDirection(12f, latitude)));
        adapt = Mathf.Clamp(Mathf.Sqrt(noonHorizon / Mathf.Max(Luminance(horizonSum / 8f), 1e-6f)), 1f, 8f);
        s *= adapt;
        // (By night the sky is never quite black: its own faint glow, more under a moon.)
        var glow = (Vector4)(NightGlow * (Night * (1f + 2f * MoonLit * Mathf.Clamp01(MoonDirection.y * 3f))));
        horizonLight = Scale(horizonSum / 8f * exposure, s) + new Vector3(glow.x, glow.y, glow.z);
        ambientTopLight = Scale(topSum / 24f * exposure * 1.6f, s) + new Vector3(glow.x, glow.y, glow.z) * 0.8f;
        var sea = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, dir.y) * Mathf.Max(dir.y, 0f) * 0.06f;
        ambientBottomLight = ambientTopLight * 0.4f + Scale(sea, s);
        FarHazeLit(dir);
    }

    void FarHazeLit(Vector3 dir)
    {
        var cam = Camera.main;
        var eye = cam != null ? cam.transform.position : Vector3.zero;
        float over = eye.y - (Sea.Instance != null ? Sea.Instance.level : 0f);
        Far.Lit(dir, eye.y * 0.001f);
        hazeShape = WorldShapes.Now;
        hazeEye = new Vector2(eye.x, eye.z);
        hazeOver = over;
        deckAt ??= DeckAt;
        deckAlong ??= DeckAlong;
        Far.Decked(deckAlong);
    }

    IWorldShape hazeShape;
    Vector2 hazeEye;
    float hazeOver;
    System.Func<Vector2, float> deckAt;
    System.Func<int, FarHaze.Deck> deckAlong;

    FarHaze.Deck DeckAlong(int i) => regionMade ? FarHaze.Along(FarHaze.Way(i), hazeEye, hazeOver, cloudBase, hazeShape, deckAt) : default;

    float DeckAt(Vector2 xz)
    {
        var l = force is { } forced ? ForcedAt(forced, xz, seed) : WeatherCells.At(seed, xz, bakeDrift, systems);
        return FarHaze.DeckOf(l.Dark, l.overcast, l.rainSheet, l.stratus);
    }

    void FarHazeNow(Vector3 dir, Vector4 sunLight, Color weatherGrey)
    {
        var cam = Camera.main;
        var glow = (Vector4)(NightGlow * (1f + 2f * MoonLit * Mathf.Clamp01(MoonDirection.y * 3f)));
        var grey = Color.Lerp(weatherGrey, global::Air.Grey(weatherGrey), FogLook).linear;
        Far.Fill(new FarHaze.Sky
        {
            sun = dir.normalized,
            sunColor = sunLight,
            exposure = exposure * adapt,
            eyeKm = cam != null ? cam.transform.position.y * 0.001f : 0.001f,
            nightGlow = glow,
            night = Night,
            horizon = horizonLight,
            grey = new Vector3(grey.r, grey.g, grey.b),
            gloom = hereLook.z,
            wet = Mathf.Clamp01(Mathf.Max(Here.Dark, Here.rainSheet) / FarHaze.WetDeckHazeFull),
            murk = hereLook.w,
            fogDepth = AirHere.depth,
        });
        var mean = Far.Mean;
        AirHere = AirHere.Hazed(new Color(mean.x, mean.y, mean.z).gamma, Far);
    }

    // Each setting goes on the skybox's material and out as a global, for the cloud pass (CloudFeature).
    void SetF(int id, float v)
    {
        material.SetFloat(id, v);
        Shader.SetGlobalFloat(id, v);
    }

    [System.NonSerialized] NightStars.Figure figure;
    [System.NonSerialized] int figureSeed = int.MinValue;
    [System.NonSerialized] float figureLatitude = float.NaN;

    public NightStars.Figure Figure()
    {
        if (figureSeed != seed || figureLatitude != latitude)
        {
            figure = NightStars.Plan(seed, latitude);
            figureSeed = seed;
            figureLatitude = latitude;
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

    // How much of the sun gets through the veils and sheets above a place.
    static float Veiled(WeatherCells.Local h) =>
        Mathf.Lerp(1f, 0.85f, h.high) * Mathf.Lerp(1f, 0.35f, h.mid) * Mathf.Lerp(1f, 0.5f, h.rainSheet);

    static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    // The weather where the player is, felt: the wind and the sea, the sun dimmed under cloud, the haze
    // thick in rain.
    void Feel(Sea sea)
    {
        var h = Here;
        if (sun != null)
        {
            if (sunIntensity < 0f) sunIntensity = sun.intensity;
            sunFelt = sunIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.Dark) * Mathf.Lerp(1f, 0.7f, h.overcast)
                * Veiled(h) * Mathf.Lerp(1f, 0.4f, h.stratus);
        }
        if (sea != null && !driveSea && sea.weather.seaBelow != 0f)
        {
            var byHand = sea.weather;
            byHand.seaBelow = 0f;
            sea.weather = byHand;
        }
        if (!driveSea || sea == null) return;
        // The wind as it is now, for the sails; the waves follow the wind's last minutes (D12).
        var own = WeatherHere.Felt(sea.weather, windHere, h, StillHere, seed, Pace.WeatherNow, Pace.Settings);
        ownHere = own;
        sea.weather = WeatherHere.Breeze(own, GameClock.World, FirstBreezeNow);
        SayBreeze(own, sea.weather, GameClock.World);
    }

    SeaWeather ownHere;
    static readonly int SquallId = Shader.PropertyToID("_SeaSquall"), SquallWayId = Shader.PropertyToID("_SeaSquallWay");

    void Gust()
    {
        double t = double.IsNaN(gustStrikes) ? double.NegativeInfinity : GameClock.World - gustStrikes;
        float shown = double.IsInfinity(t) ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-GustWarns, -GustWarns + 2f, (float)t)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(GustHolds, GustHolds + 20f, (float)t)));
        var way = breezeToward.sqrMagnitude > 0.01f ? breezeToward.normalized : Vector2.up;
        Shader.SetGlobalVector(SquallId, shown > 0f ? new Vector4(gustPlace.x, gustPlace.y, (float)(-t * GustRuns), shown) : Vector4.zero);
        Shader.SetGlobalVector(SquallWayId, new Vector4(way.x, way.y, GustWide, GustRuns * GustHolds));
        var sea = Sea.Instance;
        if (!Application.isPlaying || !driveSea || sea == null || t < -0.1 || t > GustHolds + GustRises + 1.0) return;
        var w = sea.weather;
        var felt = WeatherHere.Breeze(ownHere, GameClock.World, FirstBreezeNow);
        w.windStrength = felt.windStrength;
        w.windToward = felt.windToward;
        w.gusts = felt.gusts;
        w.still = felt.still;
        w.seaBelow = felt.seaBelow;
        sea.weather = w;
    }

    // The first breeze in the log (B35's proofs): a line a minute while it blows, and once let go, at 0, 30, 60, 90
    // and 100 s after, each the wind felt beside the weather's own.
    double breezeSaidFor = double.NaN;
    int breezeSaid;
    double breezeNext;
    static readonly float[] BreezeSayAt = { 0f, 30f, 60f, 90f, 100f };

    void SayBreeze(SeaWeather own, SeaWeather felt, double now)
    {
        if (breezeStrength <= 0f || double.IsNegativeInfinity(breezeUntil)) return;
        if (!breezeUntil.Equals(breezeSaidFor)) { breezeSaidFor = breezeUntil; breezeSaid = 0; breezeNext = now; }
        string what;
        if (double.IsPositiveInfinity(breezeUntil))
        {
            if (now < breezeNext) return;
            breezeNext = now + 60.0;
            what = "blowing";
        }
        else
        {
            if (breezeSaid >= BreezeSayAt.Length || now - breezeUntil < BreezeSayAt[breezeSaid]) return;
            what = string.Format(System.Globalization.CultureInfo.InvariantCulture, "+{0:0} s after let go", BreezeSayAt[breezeSaid++]);
        }
        Debug.Log(WeatherHere.BreezeLine(what, now, own, felt));
    }

    SeaWeather Past(double time)
    {
        var sea = Sea.Instance;
        return WeatherHere.Past(sea != null ? sea.weather : default, time, seed, placeHere, drift, force, held, pastSystems, Pace.Settings, FirstBreezeNow);
    }

    public float HourAt(double world) => dayByClock && Application.isPlaying ? Pace.Settings.HourAt(world, Shift) : hour;

    public LandAndSeaBreeze.Here BreezeHere { get; private set; }

    public Vector2 OwnWindHere { get; private set; }

    public float CalmHere { get; private set; }

    public float StillHere { get; private set; }

    public float FogHere { get; private set; }

    public float FogAt(Vector2 xz) => heldFog?.fog ?? (force != null || held != null || double.IsPositiveInfinity(breezeUntil) ? 0f : Fog.At(seed, xz, Pace.WeatherNow, Pace.Settings).fog);

    public float SeeHere { get; private set; } = Fog.Clear;

    // A cloud standing over land (D13: a sign of an island past the haze). By day the sun warms an
    // island more than the sea round it, the air over it rises, and a cloud heaps up there and stays
    // while the others drift by: taller than the fair-weather clouds, building from mid-morning, gone
    // after dusk. The bigger the island, the bigger its cloud. From the islands' plans (the seed).
    [Header("A cloud over land")]
    [Tooltip("How tall the cloud over an island builds (as the weather's building cells: 0 none).")]
    public float landCloudTops = 0.75f;
    [Tooltip("How far out from an island's middle its cloud reaches (m).")]
    public float landCloudReach = 1400f;
    readonly System.Collections.Generic.List<IslandPlan> lands = new();
    readonly Vector4[] landClouds = new Vector4[4];
    static readonly int LandId = Shader.PropertyToID("_CloudLand4");

    // The four islands nearest the view, to the cloud shader: (x, z, 1 / reach squared, how much cloud).
    // (Not through the regional weather's picture: the clouds read that pushed about by kilometres.)
    void LandClouds(Vector2 at)
    {
        var islands = FindFirstObjectByType<Islands>();
        var pace = Pace.Settings;
        landDay = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeFrom] - 1.5f, pace[LandAndSeaBreeze.SeaBreezeFrom] + 2f, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeTo] - 2.5f, pace[LandAndSeaBreeze.SeaBreezeTo] - 0.5f, hour))) * LandAndSeaBreeze.Stilled(Here.storm);
        if (islands != null && force == null && landCloudTops > 0f && landDay > 0f) IslandPlan.Near(islands.seed, at, LandCloudsGather + LandCloudsMargin, lands);
        else lands.Clear();
        LandCloudsNow(at);
    }

    const float LandCloudsMargin = 1000f;
    float landDay;
    float[] landApart = new float[16];
    readonly int[] landNearest = new int[LandCloudsDrawn + 1];
    readonly float[] landShare = new float[LandCloudsDrawn];

    void LandCloudsNow(Vector2 at)
    {
        if (landApart.Length < lands.Count) landApart = new float[lands.Count * 2];
        for (int i = 0; i < lands.Count; i++) landApart[i] = (lands[i].centre - at).magnitude;
        int drawn = LandCloudsNearest(landApart, lands.Count, landNearest, landShare);
        for (int k = 0; k < landClouds.Length; k++)
        {
            if (k >= drawn)
            {
                landClouds[k] = Vector4.zero;
                continue;
            }
            var land = lands[landNearest[k]];
            float size = Mathf.Clamp(land.half / 450f, 0.6f, 1f);
            float reach = landCloudReach * size;
            landClouds[k] = new Vector4(land.centre.x, land.centre.y, 1f / (reach * reach), landCloudTops * size * landDay * landShare[k]);
        }
        Shader.SetGlobalVectorArray(LandId, landClouds);
    }

    readonly System.Collections.Generic.List<IslandPlan> breezing = new();
    readonly Vector4[] breezeAt = new Vector4[4], breezeWay = new Vector4[4];
    static readonly int BreezeAtId = Shader.PropertyToID("_SeaBreeze4"), BreezeWayId = Shader.PropertyToID("_SeaBreezeWay4");

    void BreezeWater(Vector2 at)
    {
        var pace = Pace.Settings;
        float h = HourAt(GameClock.World);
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
                breezeAt[n] = new Vector4(plan.centre.x, plan.centre.y, LandAndSeaBreeze.ShoreRadius(plan), front);
                breezeWay[n++] = new Vector4(Mathf.Cos(plan.turn), Mathf.Sin(plan.turn), plan.stretch, share * k);
            }
        Shader.SetGlobalVectorArray(BreezeAtId, breezeAt);
        Shader.SetGlobalVectorArray(BreezeWayId, breezeWay);
    }

    void BreezingNear(Vector2 at)
    {
        var islands = FindFirstObjectByType<Islands>();
        if (islands == null) { breezing.Clear(); return; }
        IslandPlan.Near(islands.seed, at, 9000f, breezing);
        breezing.Sort((a, b) => (a.centre - at).sqrMagnitude.CompareTo((b.centre - at).sqrMagnitude));
    }

    // The clouds' shadows (CloudShadow.hlsl): a picture from above of how much sun gets through to each
    // place round the view, traced by the cloud shader's third pass. The sea and the land shade
    // themselves by it; the scene's sun is dimmed by the cloud over the view itself (read back from the
    // picture's middle), so the boat you stand on darkens as a cloud comes over.
    [Header("Cloud shadows")]
    [Tooltip("The side of the square of shadows round the view (m), and its texels a side.")]
    public float shadowSpan = 9000f;
    public int shadowTexels = 256;
    RenderTexture shadows;
    Material shadowMaterial;
    float shadowHere = 1f, shadowWanted = 1f;
    bool readingShadow;
    static readonly int ShadowTexId = Shader.PropertyToID("_CloudShadowTex"), ShadowRectId = Shader.PropertyToID("_CloudShadowRect"),
        ShadowHereId = Shader.PropertyToID("_CloudShadowHere");

    /// <summary>How much of the sun gets through the clouds to the view now (1 clear, toward 0.12 under thick cloud).</summary>
    public float SunThroughHere => shadowHere;

    void CloudShadows(Vector2 at)
    {
        if (shadowMaterial == null)
        {
            var shader = Shader.Find("Hidden/Boat/Cloud Pass");
            if (shader == null) return;
            shadowMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        }
        if (shadows == null)
        {
            shadows = new RenderTexture(shadowTexels, shadowTexels, 0, RenderTextureFormat.R16, RenderTextureReadWrite.Linear)
            {
                name = "Cloud shadows", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };
            shadows.Create();
        }
        // Every other frame is plenty (clouds drift slowly); on whole texels, so the shadows don't swim.
        if (!Application.isPlaying || GameClock.Frame % 2 == 0)
        {
            float texel = shadowSpan / shadowTexels;
            var corner = new Vector2(Mathf.Floor((at.x - shadowSpan * 0.5f) / texel) * texel, Mathf.Floor((at.y - shadowSpan * 0.5f) / texel) * texel);
            var rect = new Vector4(corner.x, corner.y, 1f / shadowSpan, shadowTexels);
            shadowMaterial.SetVector(ShadowRectId, rect);
            Graphics.Blit(null, shadows, shadowMaterial, 2);
            Shader.SetGlobalTexture(ShadowTexId, shadows);
            Shader.SetGlobalVector(ShadowRectId, rect);
            // The cloud over the view itself, read back from the picture's middle now and then.
            if (!readingShadow && SystemInfo.supportsAsyncGPUReadback)
            {
                readingShadow = true;
                UnityEngine.Rendering.AsyncGPUReadback.Request(shadows, 0, shadowTexels / 2 - 1, 2, shadowTexels / 2 - 1, 2, 0, 1, TextureFormat.R16, shadowRead ??= ShadowRead);
                if (!Application.isPlaying) UnityEngine.Rendering.AsyncGPUReadback.WaitAllRequests();
            }
        }
        shadowHere = Mathf.Lerp(shadowHere, shadowWanted, 1f - Mathf.Exp(-GameClock.Step / 0.4f));
        Shader.SetGlobalFloat(ShadowHereId, shadowHere);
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

    [System.NonSerialized] byte[] storms; // (not kept over a reload of the scripts: it would come back empty)
    float stormsX0, stormsZ0;
    static readonly int StormsId = Shader.PropertyToID("_SeaStorms"), StormsRectId = Shader.PropertyToID("_SeaStormsRect");

    /// <summary>Whether the storms round the view are known yet.</summary>
    public bool HasStorms => storms != null && storms.Length >= RegionTexels * RegionTexels;

    /// <summary>How much of a storm is over a place (0 to 1), as the regional weather has it: read as the shader reads its picture.</summary>
    public float StormAt(Vector2 xz)
    {
        if (storms == null || storms.Length < RegionTexels * RegionTexels) return Here.storm;
        const int n = RegionTexels;
        float u = Mathf.Clamp((xz.x - stormsX0) / MapSize * n - 0.5f, 0f, n - 1f), v = Mathf.Clamp((xz.y - stormsZ0) / MapSize * n - 0.5f, 0f, n - 1f);
        if (float.IsNaN(u) || float.IsNaN(v)) return Here.storm;
        int i = Mathf.Clamp((int)u, 0, n - 2), j = Mathf.Clamp((int)v, 0, n - 2);
        float fu = u - i, fv = v - j;
        float low = Mathf.Lerp(storms[j * n + i], storms[j * n + i + 1], fu), high = Mathf.Lerp(storms[(j + 1) * n + i], storms[(j + 1) * n + i + 1], fu);
        return Mathf.Lerp(low, high, fv) / 255f;
    }

    public const float MidLayerTop = 5350f;
    const int CeilingCells = 32, CeilingReach = 3;
    const float TowersBroad = 1.6f;
    Texture2D ceilings;
    [System.NonSerialized] float[] ceilingShare, ceilingPx;
    static readonly int CeilingsId = Shader.PropertyToID("_CloudCeilings");

    void Ceilings()
    {
        int per = RegionTexels / CeilingCells;
        ceilingShare ??= new float[CeilingCells * CeilingCells];
        ceilingPx ??= new float[CeilingCells * CeilingCells];
        for (int cj = 0; cj < CeilingCells; cj++)
            for (int ci = 0; ci < CeilingCells; ci++)
            {
                byte tops = 0, storm = 0, rain = 0;
                for (int j = cj * per; j < (cj + 1) * per; j++)
                    for (int i = ci * per; i < (ci + 1) * per; i++)
                    {
                        int k = j * RegionTexels + i;
                        uint was = mapBlend != null ? mapBlend.FromWeather[k] : 0u, wasSheets = mapBlend != null ? mapBlend.FromSheets[k] : 0u;
                        tops = Most(tops, px[k].g, (was >> 8) & 255u);
                        storm = Most(storm, px[k].b, (was >> 16) & 255u);
                        rain = Most(rain, px2[k].b, (wasSheets >> 16) & 255u);
                    }
                float share = Mathf.Max(0.16f, Mathf.Max(0.6f * Rise(Mathf.Min(1f, tops / 255f * TowersBroad) / 0.8f), 0.85f * Rise((storm / 255f - 0.03f) / 0.75f)));
                if (rain > 0) share = Mathf.Max(share, 0.5f);
                if (storm / 255f > 0.02f) share = 1f;
                ceilingShare[cj * CeilingCells + ci] = share;
            }
        for (int cj = 0; cj < CeilingCells; cj++)
            for (int ci = 0; ci < CeilingCells; ci++)
            {
                float share = 0f;
                for (int j = Mathf.Max(0, cj - CeilingReach); j <= Mathf.Min(CeilingCells - 1, cj + CeilingReach); j++)
                    for (int i = Mathf.Max(0, ci - CeilingReach); i <= Mathf.Min(CeilingCells - 1, ci + CeilingReach); i++)
                        share = Mathf.Max(share, ceilingShare[j * CeilingCells + i]);
                ceilingPx[cj * CeilingCells + ci] = Mathf.Max(cloudBase + share * (cloudTop - cloudBase), MidLayerTop) + 100f;
            }
        if (ceilings == null)
        {
            ceilings = new Texture2D(CeilingCells, CeilingCells, TextureFormat.RFloat, false, true)
            {
                name = "Cloud ceilings",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point,
                hideFlags = HideFlags.DontSave,
            };
        }
        ceilings.SetPixelData(ceilingPx, 0);
        ceilings.Apply(false, false);
        SetT(CeilingsId, ceilings);
    }

    static byte Most(byte a, byte b, uint c) => (byte)System.Math.Max(System.Math.Max(a, b), c);

    static float Rise(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    // The regional weather textures round a place: r damp, g tops, b storm, a overcast; and the sheets,
    // r the high veil, g the middle veil, b the rain sheet, a stratus. Started here, baked by Region.
    void StartRegion(Vector2 at, Vector2 drift)
    {
        float texel = MapSize / RegionTexels;
        // Snapped to whole texels, so the weather doesn't swim as the camera moves.
        bakeX0 = Mathf.Floor((at.x - MapSize * 0.5f) / texel) * texel;
        bakeZ0 = Mathf.Floor((at.y - MapSize * 0.5f) / texel) * texel;
        bakeDrift = drift;
        bakeRow = 0;
        LandClouds(at);
        ForestCapNear(at);
        BreezingNear(at);
    }

    // Some more rows of the bake under way; when it's done, the textures go to the shader.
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
        px ??= new Color32[RegionTexels * RegionTexels];
        px2 ??= new Color32[RegionTexels * RegionTexels];
        float texel = MapSize / RegionTexels;
        int end = Mathf.Min(RegionTexels, bakeRow + rows);
        for (int j = bakeRow; j < end; j++)
            for (int i = 0; i < RegionTexels; i++)
            {
                var xz = new Vector2(bakeX0 + (i + 0.5f) * texel, bakeZ0 + (j + 0.5f) * texel);
                var l = force is { } forced ? ForcedAt(forced, xz, seed) : WeatherCells.At(seed, xz, bakeDrift, systems);

                px2[j * RegionTexels + i] = new Color32(B(l.high), B(l.mid), B(l.rainSheet), B(l.stratus));
                px[j * RegionTexels + i] = new Color32(B(l.humidity), B(l.tops), B(l.Dark), B(l.overcast));
            }
        bakeRow = end;
        if (bakeRow < RegionTexels) return;
        bakeRow = -1;
        regionMade = true;
        region.SetPixels32(px);
        region.Apply(false, false);
        mapBlend ??= new WeatherMapBlend(RegionTexels, BakesBlendOver);
        mapBlend.Begin(System.Runtime.InteropServices.MemoryMarshal.Cast<Color32, uint>(px), System.Runtime.InteropServices.MemoryMarshal.Cast<Color32, uint>(px2),
            Mathf.RoundToInt(bakeX0 / texel), Mathf.RoundToInt(bakeZ0 / texel), GameClock.Time, bakeSmooth);
        ShowWeatherMaps();
        Ceilings();
        SetV(RegionRectId, new Vector4(bakeX0, bakeZ0, 1f / MapSize, 1f));
        // The storms again for the sea (Sea.Rough): the same picture, and its numbers kept here for the boats.
        if (storms == null || storms.Length != RegionTexels * RegionTexels) storms = new byte[RegionTexels * RegionTexels];
        for (int i = 0; i < storms.Length; i++) storms[i] = px[i].b;
        stormsX0 = bakeX0;
        stormsZ0 = bakeZ0;
        Shader.SetGlobalTexture(StormsId, region);
        Shader.SetGlobalVector(StormsRectId, new Vector4(bakeX0, bakeZ0, 1f / MapSize, 1f));
    }

    void ShowWeatherMaps()
    {
        if (mapBlend == null || !mapBlend.Show(GameClock.Time)) return;
        regionShown = Shown(regionShown, "Cloud region shown", mapBlend.Weather);
        sheetsShown = Shown(sheetsShown, "Cloud region sheets shown", mapBlend.Sheets);
        SetT(RegionId, regionShown);
        SetT(Region2Id, sheetsShown);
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

    static byte B(float v) => (byte)(Mathf.Clamp01(v) * 255f);

    public static WeatherCells.Local ForcedAt(WeatherCells.Local f, Vector2 xz, int seed) =>
        WeatherHere.ForcedAt(f, xz, seed, Mathf.PerlinNoise(WeatherHere.ForcedRentX(xz, seed), WeatherHere.ForcedRentY(xz)));

    void MakeProbe()
    {
        // The probe only renders if the quality settings allow realtime probes (they were off: the sea
        // showed a stale sky).
        QualitySettings.realtimeReflectionProbes = true;
        var go = new GameObject("Sky reflection") { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        probe = go.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
        probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.IndividualFaces; // a face a frame: all six at once was an 85 ms hitch every 2 s
        probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.Skybox;
        probe.cullingMask = 0; // the sky alone
        probe.size = new Vector3(100000f, 20000f, 100000f);
        probe.resolution = 128;
        probe.hdr = true;
        probe.importance = 10;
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
        var tex = new Texture3D(size, size, size, TextureFormat.R8, false)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        tex.SetPixelData(CloudNoise.Volume(size, f), 0);
        tex.Apply(false);
        return tex;
    }
}
