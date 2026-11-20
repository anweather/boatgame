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
    public const float BreezeFades = 90f;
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
    float hourShift;

    /// <summary>How far the day has been moved on or back by hand (hours): the host's, for everyone (Net/NetWorld).</summary>
    public float HourShift { get => hourShift; set => hourShift = value; }

    public double Days => Pace.Settings.Days(GameClock.World, hourShift);

    /// <summary>Puts the hour by hand, and it stands there (a tool's view).</summary>
    public void SetHour(float h)
    {
        dayByClock = false;
        hour = Mathf.Repeat(h, 24f);
    }

    /// <summary>Moves the time of day on or back (the test's keys): the day runs on from there.</summary>
    public void ShiftHour(float by)
    {
        if (dayByClock) hourShift += by;
        else hour = Mathf.Repeat(hour + by, 24f);
    }

    /// <summary>The way to the moon now, and how much of its face is lit (0 new, 1 full).</summary>
    public Vector3 MoonDirection { get; private set; } = Vector3.up;
    public float MoonLit { get; private set; }
    /// <summary>How far into the night it is (0 by day and at dusk, 1 when the stars are all out).</summary>
    public float Night { get; private set; }

    static readonly int NightId = Shader.PropertyToID("_Night"), StarXId = Shader.PropertyToID("_StarTurnX"), StarYId = Shader.PropertyToID("_StarTurnY"),
        StarZId = Shader.PropertyToID("_StarTurnZ"), StarPoleId = Shader.PropertyToID("_StarPole"), NightGlowId = Shader.PropertyToID("_NightGlow"),
        TrueSunId = Shader.PropertyToID("_TrueSun"), MoonDirId = Shader.PropertyToID("_MoonDir"), MoonSmallId = Shader.PropertyToID("_MoonSmall"),
        MoonLightId = Shader.PropertyToID("_MoonLight"), SunDiscId = Shader.PropertyToID("_SunDisc");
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
        var toStars = Matrix4x4.Rotate(Quaternion.AngleAxis(turned, pole));
        SetV(StarXId, toStars.GetRow(0));
        SetV(StarYId, toStars.GetRow(1));
        SetV(StarZId, toStars.GetRow(2));
        SetV(StarPoleId, pole);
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
    float sunIntensity = -1f, fogDensity = -1f, sunFelt = -1f, hazeFelt = -1f;
    Color sunBase = Color.white;
    bool sunBaseKept;
    float nextAir = -1f, airHour = float.NaN;
    Vector3 horizonLight, ambientTopLight, ambientBottomLight;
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
            var h = Here;
            string near = NearestStorm(out float km);
            float warm = float.NaN, cold = float.NaN;
            var cam = Camera.main;
            if (force == null && cam != null) WeatherCells.Fronts(new Vector2(cam.transform.position.x, cam.transform.position.z), systems, out warm, out cold);
            if (h.storm > 0.5f) return "<color=#ff6655><b>storm</b></color>: rain, a gale";
            if (h.storm > 0.15f) return "<color=#ffcc55>a storm close by</color>";
            if (cold > -1500f && cold < 4000f) return "<color=#ffcc55>a cold front: a squall, the wind turning</color>";
            if (cold > 0f && cold < 15000f) return "a line of towers: a cold front coming";
            if (h.rainSheet > 0.4f) return "steady rain, the wind rising: a warm front";
            if (h.stratus > 0.8f) return "fog";
            if (h.stratus > 0.4f) return "low grey cloud, damp: behind a warm front";
            if (h.mid > 0.4f) return "a grey veil, the sun dim: rain soon";
            if (h.high > 0.4f) return "a milky veil, a halo round the sun: a front coming";
            if (h.cirrus > 0.4f) return "cirrus thickening: a front coming";
            if (cold < 0f && cold > -25000f && h.humidity < 0.6f) return "clear air behind a cold front";
            if (h.overcast > 0.4f) return "overcast";
            string sky = h.humidity < 0.25f ? "clear" : h.humidity >= 0.8f ? "a deck of cloud" : h.tops > 0.45f ? "towers building" : "fair-weather cumulus";
            return near != null ? $"{sky}; {near} {km:0} km off" : sky;
        }
    }

    static readonly int Region2Id = Shader.PropertyToID("_CloudRegion2"), SunDimId = Shader.PropertyToID("_SunDim");
    static readonly int RegionId = Shader.PropertyToID("_CloudRegion"), RegionRectId = Shader.PropertyToID("_CloudRegionRect"),
        ShapeId = Shader.PropertyToID("_CloudShape"), FootId = Shader.PropertyToID("_CloudFoot"), DetailId = Shader.PropertyToID("_CloudDetail"),
        WindDirId = Shader.PropertyToID("_CloudWindDir"),
        WindId = Shader.PropertyToID("_CloudWind"), CoverageId = Shader.PropertyToID("_CloudCoverage"),
        CirrusId = Shader.PropertyToID("_CirrusCover"), StormMurkId = Shader.PropertyToID("_StormMurk"), SeaFlashId = Shader.PropertyToID("_SeaFlash"), DensityId = Shader.PropertyToID("_CloudDensity"),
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
        if (shape == null) shape = Noise3D("Cloud shape", 64, Shape);
        if (detail == null) detail = Noise3D("Cloud detail", 32, Detail);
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
        if (fogDensity >= 0f) RenderSettings.fogDensity = fogDensity;
        if (probe != null && Application.isPlaying) Destroy(probe.gameObject);
        else if (probe != null) DestroyImmediate(probe.gameObject);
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
            probeRender = probe.RenderProbe();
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
    float keptIntensity, keptFog;

    void ShowAsPlayed(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (Application.isPlaying || showing || sun == null || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)) return;
        showing = true;
        ProbesOn();
        keptTurn = sun.transform.rotation;
        keptColor = sun.color;
        keptIntensity = sun.intensity;
        keptFog = RenderSettings.fogDensity;
        var h = Here;
        var t = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, playedWay.y);
        var above = playedLight / Mathf.Max(playedBase, 1e-4f);
        sun.transform.rotation = Quaternion.LookRotation(-playedWay);
        sun.color = (new Color(above.x * t.x, above.y * t.y, above.z * t.z) * shadowWanted).gamma;
        sun.intensity = keptIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.Dark) * Mathf.Lerp(1f, 0.7f, h.overcast) * Veiled(h) * Mathf.Lerp(1f, 0.4f, h.stratus) * SunThroughFog;
        RenderSettings.fogDensity = Mathf.Max(keptFog * Mathf.Lerp(1f, 4f, Mathf.Max(h.Dark, h.rainSheet * 0.7f)), FogDensity);
        Shader.SetGlobalFloat(ShadowHereId, shadowWanted);
    }

    void PutBack(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (!showing) return;
        showing = false;
        sun.transform.rotation = keptTurn;
        sun.color = keptColor;
        sun.intensity = keptIntensity;
        RenderSettings.fogDensity = keptFog;
    }

    public SeaWeather WeatherAsPlayed(SeaWeather own) => driveSea ? Breeze(Felt(own, windHere, Here, StillHere, seed, Pace.WeatherNow), GameClock.World) : own;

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
            if (held != null) held(at, systems);
            else WeatherCells.Now(seed, now, at, systems);
            if (force != null) systems.weatherTime = double.NaN;
            StartRegion(at, unwrapped);
            Here = force ?? WeatherCells.At(seed, at, unwrapped, systems);
            BreezeHere = LandAndSeaBreeze.At(seed, at, HourAt(GameClock.World), Pace.Settings);
            OwnWindHere = WeatherCells.Wind(seed, at, systems, out float still, out float calm);
            CalmHere = calm;
            StillHere = still;
            windHere = LandAndSeaBreeze.Blow(OwnWindHere, Here.storm, BreezeHere, still);
            var bank = heldFog ?? (force != null || held != null || double.IsPositiveInfinity(breezeUntil) ? default : Fog.At(seed, at, now, Pace.Settings));
            BankHere = bank;
            FogHere = bank.fog;
            SeeHere = Fog.SeeFar(bank, Pace.Settings);
            if (Application.isPlaying) Feel(sea);
        }
        // A bake takes a few frames in play (16 rows a frame); out of play, or the first, all at once.
        if (bakeRow >= 0) Region(Application.isPlaying && region != null ? 16 : RegionTexels);
        ShowWeatherMaps();
        var hereWanted = new Vector4(force != null ? 0.45f : Mathf.Lerp(0.3f, 0.85f, Here.cirrus), Veiled(Here),
            Mathf.Max(Mathf.Max(Here.Dark, Here.overcast * 0.6f), Mathf.Max(Here.rainSheet * 0.9f, Here.stratus * 0.8f)), Murk(Here));
        hereLook = hereLookKnown && bakeSmooth ? Vector4.Lerp(hereLook, hereWanted, 1f - Mathf.Exp(-GameClock.Step / HereFollows)) : hereWanted;
        hereLookKnown = true;
        SetF(CirrusId, hereLook.x);
        SetF(StormMurkId, hereLook.w);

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
        RenderSettings.fogColor = fogColor;
        ShowFog(dir);
        if (Application.isPlaying && sun != null)
        {
            // The scene's sun is the sun through the air at sea level: white at noon, gold and dim at dusk.
            sun.transform.rotation = Quaternion.LookRotation(-dir);
            var t = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, dir.y);
            var above = lightNow / Mathf.Max(baseIntensity, 1e-4f);
            // (And through the cloud over the view: the shadows' own picture, CloudShadows.)
            CloudShadows(at);
            sun.color = (new Color(above.x * t.x, above.y * t.y, above.z * t.z) * shadowHere).gamma;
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
    }

    // Each setting goes on the skybox's material and out as a global, for the cloud pass (CloudFeature).
    void SetF(int id, float v)
    {
        material.SetFloat(id, v);
        Shader.SetGlobalFloat(id, v);
    }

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
        if (fogDensity < 0f) fogDensity = RenderSettings.fogDensity;
        hazeFelt = fogDensity * Mathf.Lerp(1f, 4f, Mathf.Max(h.Dark, h.rainSheet * 0.7f));
        if (sea != null && !driveSea && sea.weather.seaBelow != 0f)
        {
            var byHand = sea.weather;
            byHand.seaBelow = 0f;
            sea.weather = byHand;
        }
        if (!driveSea || sea == null) return;
        // The wind as it is now, for the sails; the waves follow the wind's last minutes (D12).
        var own = Felt(sea.weather, windHere, h, StillHere, seed, Pace.WeatherNow);
        ownHere = own;
        sea.weather = Breeze(own, GameClock.World);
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
        var felt = Breeze(ownHere, GameClock.World);
        w.windStrength = felt.windStrength;
        w.windToward = felt.windToward;
        w.gusts = felt.gusts;
        w.still = felt.still;
        w.seaBelow = felt.seaBelow;
        sea.weather = w;
    }

    float BreezeNow(double time, bool felt)
    {
        return StartingWind.Strength(time, gustStrikes, breezeStrength, gustStrength, gustLeaves, felt);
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
        static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "BREEZE {0} at {1:0} s of the world's clock: the wind toward {2:0.0} deg at {3:0.000}; the weather's own toward {4:0.0} deg at {5:0.000}: {6:0.0} deg and {7:0.000} apart",
            what, now, Bearing(felt.windToward), felt.windStrength, Bearing(own.windToward), own.windStrength,
            Vector2.Angle(felt.windToward, own.windToward), Mathf.Abs(felt.windStrength - own.windStrength)));
    }

    // The first breeze in place of the weather's wind at a time of the world's clock (B35): all of it before
    // breezeUntil, none of it BreezeFades seconds after, turning and changing strength evenly between.
    SeaWeather Breeze(SeaWeather w, double time, bool felt = true)
    {
        if (breezeStrength <= 0f || breezeToward.sqrMagnitude < 0.01f) return w;
        double since = time - breezeUntil;
        if (since >= BreezeFades) return w;
        float k = since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)(since / BreezeFades));
        var steady = breezeToward.normalized;
        float turn = Vector2.SignedAngle(steady, w.windToward) * k * Mathf.Deg2Rad;
        w.windToward = new Vector2(steady.x * Mathf.Cos(turn) - steady.y * Mathf.Sin(turn), steady.x * Mathf.Sin(turn) + steady.y * Mathf.Cos(turn));
        w.windStrength = Mathf.Lerp(BreezeNow(time, felt), w.windStrength, k);
        w.gusts = Mathf.Lerp(0.15f, w.gusts, k);
        w.still *= k;
        w.seaBelow *= k;
        return w;
    }

    // The sea's weather for a wind: the strength from the pressure systems' wind, and a storm's own wind
    // on top of it (a storm in a fresh breeze blows a gale and more; on a cold front's squall, a
    // hurricane). The wind is gusty under a storm and in rain.
    static SeaWeather Felt(SeaWeather w, Vector2 wind, WeatherCells.Local h, float calm, int seed, double weather)
    {
        w = SeaWaves.WithFarSwell(w, seed, weather, Pace.Settings[SeaWaves.SwellStrength]);
        w.windStrength = FeltStrength(wind, h, calm);
        w.seaBelow = w.windStrength - SeaStrength(wind, h, calm);
        w.still = calm;
        w.gusts = Mathf.Clamp01(0.15f + 0.55f * h.storm + 0.25f * h.rainSheet);
        if (wind.sqrMagnitude > 0.01f) w.windToward = wind.normalized;
        return w;
    }

    SeaWeather Past(double time)
    {
        var sea = Sea.Instance;
        var drifted = WeatherCells.Steering(seed) * 8f * drift;
        double weather = Pace.Weather(time);
        if (held != null) held(placeHere, pastSystems);
        else WeatherCells.Now(seed, weather, placeHere, pastSystems);
        if (force != null) pastSystems.weatherTime = double.NaN;
        var h = force ?? WeatherCells.At(seed, placeHere, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), pastSystems);
        var wind = WeatherCells.Wind(seed, placeHere, pastSystems, out float calm);
        return Breeze(Felt(sea != null ? sea.weather : default, wind, h, calm, seed, weather), time, false);
    }

    public float HourAt(double world) => dayByClock && Application.isPlaying ? Pace.Settings.HourAt(world, hourShift) : hour;

    public LandAndSeaBreeze.Here BreezeHere { get; private set; }

    public Vector2 OwnWindHere { get; private set; }

    public float CalmHere { get; private set; }

    public float StillHere { get; private set; }

    public float FogHere { get; private set; }

    public float SeeHere { get; private set; } = Fog.Clear;

    // The nearest cell that is or will be a storm, as a direction and a distance, for the readout.
    string NearestStorm(out float km)
    {
        km = 0f;
        var cam = Camera.main;
        if (cam == null) return null;
        var at = new Vector2(cam.transform.position.x, cam.transform.position.z);
        float best = float.MaxValue;
        Vector2 way = Vector2.zero;
        for (int i = 0; i < systems.cellCount; i++)
        {
            var c = systems.cells[i];
            if (!c.fate || c.intensity < 0.3f) continue;
            var d = c.at - at;
            if (d.magnitude < best)
            {
                best = d.magnitude;
                way = d;
            }
        }
        for (int i = 0; i < Storms.Count(systems); i++)
        {
            var site = systems.sites[i];
            if (site.towers < 0.3f) continue;
            var d = site.at - at;
            if (d.magnitude < best)
            {
                best = d.magnitude;
                way = d;
            }
        }
        if (best > 60000f) return null;
        km = best / 1000f;
        string[] names = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        return $"storm clouds {names[Mathf.RoundToInt(bearing / 45f) % 8]}";
    }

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
        float day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeFrom] - 1.5f, pace[LandAndSeaBreeze.SeaBreezeFrom] + 2f, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeTo] - 2.5f, pace[LandAndSeaBreeze.SeaBreezeTo] - 0.5f, hour))) * LandAndSeaBreeze.Stilled(Here.storm);
        for (int i = 0; i < 4; i++) landClouds[i] = Vector4.zero;
        if (islands != null && force == null && landCloudTops > 0f && day > 0f)
        {
            IslandPlan.Near(islands.seed, at, 16000f, lands);
            lands.Sort((a, b) => (a.centre - at).sqrMagnitude.CompareTo((b.centre - at).sqrMagnitude));
            for (int i = 0; i < Mathf.Min(4, lands.Count); i++)
            {
                float size = Mathf.Clamp(lands[i].half / 450f, 0.6f, 1f);
                float reach = landCloudReach * size;
                landClouds[i] = new Vector4(lands[i].centre.x, lands[i].centre.y, 1f / (reach * reach), landCloudTops * size * day);
            }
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
            var rect = new Vector4(corner.x, corner.y, 1f / shadowSpan, 1f);
            shadowMaterial.SetVector(ShadowRectId, rect);
            Graphics.Blit(null, shadows, shadowMaterial, 2);
            Shader.SetGlobalTexture(ShadowTexId, shadows);
            Shader.SetGlobalVector(ShadowRectId, rect);
            // The cloud over the view itself, read back from the picture's middle now and then.
            if (!readingShadow && SystemInfo.supportsAsyncGPUReadback)
            {
                readingShadow = true;
                UnityEngine.Rendering.AsyncGPUReadback.Request(shadows, 0, shadowTexels / 2 - 1, 2, shadowTexels / 2 - 1, 2, 0, 1, TextureFormat.R16, r =>
                {
                    readingShadow = false;
                    if (r.hasError) return;
                    var d = r.GetData<ushort>();
                    float sum = 0f;
                    for (int i = 0; i < d.Length; i++) sum += d[i] / 65535f;
                    if (d.Length > 0) shadowWanted = sum / d.Length;
                });
                if (!Application.isPlaying) UnityEngine.Rendering.AsyncGPUReadback.WaitAllRequests();
            }
        }
        shadowHere = Mathf.Lerp(shadowHere, shadowWanted, 1f - Mathf.Exp(-GameClock.Step / 0.4f));
        Shader.SetGlobalFloat(ShadowHereId, shadowHere);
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
                        tops = (byte)Mathf.Max(tops, px[k].g, (was >> 8) & 255u);
                        storm = (byte)Mathf.Max(storm, px[k].b, (was >> 16) & 255u);
                        rain = (byte)Mathf.Max(rain, px2[k].b, (wasSheets >> 16) & 255u);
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
        tex.SetPixelData(data, 0);
        tex.Apply(true, false);
        return tex;
    }

    static byte B(float v) => (byte)(Mathf.Clamp01(v) * 255f);

    public const float ForcedHearts = 9000f;

    public static float ForcedHeart(Vector2 xz, int seed)
    {
        int ci = Mathf.FloorToInt(xz.x / ForcedHearts), cj = Mathf.FloorToInt(xz.y / ForcedHearts);
        float most = 0f;
        for (int b = cj - 1; b <= cj + 1; b++)
            for (int a = ci - 1; a <= ci + 1; a++)
            {
                int cell = a * 7919 + b * 104729;
                var heart = new Vector2((a + 0.2f + 0.6f * WeatherCells.H(seed, cell, 0, 951)) * ForcedHearts, (b + 0.2f + 0.6f * WeatherCells.H(seed, cell, 0, 952)) * ForcedHearts);
                float wide = Mathf.Lerp(2600f, 4200f, WeatherCells.H(seed, cell, 0, 953));
                float r = Mathf.Clamp01((xz - heart).magnitude / wide);
                most = Mathf.Max(most, (1f - r * r) * (1f - r * r));
            }
        return most;
    }

    public static WeatherCells.Local ForcedAt(WeatherCells.Local f, Vector2 xz, int seed)
    {
        float heart = ForcedHeart(xz, seed);
        float rent = Mathf.PerlinNoise(xz.x / 5200f + seed * 0.37f, xz.y / 5200f + 11.3f);
        f.tops *= heart;
        f.rainSheet *= Mathf.Lerp(0.25f, 1f, Mathf.Max(heart, Mathf.SmoothStep(0.35f, 0.75f, rent)));
        float thick = Mathf.Max(heart, Mathf.SmoothStep(0.3f, 0.7f, rent));
        f.overcast *= Mathf.Lerp(0.1f, 1f, thick);
        f.humidity *= Mathf.Lerp(0.55f, 1f, thick);
        f.stratus *= Mathf.Lerp(0.2f, 1f, rent);
        return f;
    }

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

    static float H(int seed, int k, int salt)
    {
        unchecked
        {
            uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(k + 1) * 0x165667B1u ^ (uint)(salt + 1) * 0x9E3779B1u;
            h ^= h >> 15;
            h *= 0x85EBCA77u;
            h ^= h >> 13;
            h *= 0xC2B2AE3Du;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    // ---- Tiling 3D noise: billows (Worley, inverted) and soft lumps (value noise) ----

    // Perlin-Worley (Nubis): smooth lumps, dilated by inverted cellular noise so they keep their joins
    // but billow; mixed with a little of the cellular noise itself.
    static float Shape(Vector3 p)
    {
        float worley = Worley(p, 3, 0.625f, 0.25f, 0.125f);
        float lumps = Value(p, 4);
        float pw = Mathf.Clamp01((lumps - (1f - worley)) / Mathf.Max(worley, 1e-3f));
        return Mathf.Clamp01(0.7f * pw + 0.3f * worley);
    }

    // Where clouds stand (SkyCommon.hlsl, Density), tiling: r round cells, 1 at each one's middle and
    // falling steadily to 0 at its rim (cut low, they join into a deck with cracks; cut high, they're
    // separate heaps); g broad smooth lumps, for clouds gathering in groups.
    static Texture2D Footprints()
    {
        const int n = 256;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true)
        {
            name = "Cloud footprints",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var r = new float[n * n];
        var g = new float[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(x, y) / n;
                r[y * n + x] = 0.8f * Cells2(p, 8) + 0.2f * Cells2(p, 16);
                g[y * n + x] = Value(new Vector3(p.x, p.y, 0.4f), 3);
            }
        Stretch(r);
        Stretch(g);
        var px = new Color32[n * n];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32((byte)(r[i] * 255f), (byte)(g[i] * 255f), 0, 255);
        tex.SetPixels32(px);
        tex.Apply(false);
        return tex;
    }

    // Stretched to fill 0..1, from the 1st to the 99th percentile.
    static void Stretch(float[] v)
    {
        var sorted = (float[])v.Clone();
        System.Array.Sort(sorted);
        float lo = sorted[sorted.Length / 100], hi = sorted[sorted.Length * 99 / 100];
        for (int i = 0; i < v.Length; i++) v[i] = Mathf.Clamp01((v[i] - lo) / Mathf.Max(hi - lo, 1e-4f));
    }

    // Flat cellular noise, one minus the distance to the nearest point, tiling over [0,1)^2.
    static float Cells2(Vector2 p, int n)
    {
        var q = p * n;
        int cx = Mathf.FloorToInt(q.x), cy = Mathf.FloorToInt(q.y);
        float best = 9f;
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                int ix = cx + x, iy = cy + y;
                int k = (((iy % n) + n) % n) * n + ((ix % n) + n) % n;
                var point = new Vector2(ix + H(n, k, 31), iy + H(n, k, 32));
                float d = (point - q).sqrMagnitude;
                if (d < best) best = d;
            }
        return 1f - Mathf.Clamp01(Mathf.Sqrt(best));
    }

    static float Detail(Vector3 p) => Worley(p, 4, 0.6f, 0.3f, 0.1f);

    static Texture3D Noise3D(string name, int size, System.Func<Vector3, float> f)
    {
        var tex = new Texture3D(size, size, size, TextureFormat.R8, false)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var values = new float[size * size * size];
        for (int z = 0; z < size; z++)
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    values[(z * size + y) * size + x] = f(new Vector3(x, y, z) / size);
        // Stretched to fill 0..1 (from its 2nd to its 98th percentile), so a coverage of one half means
        // half the noise gets through, whatever the mix of octaves did to its spread.
        var sorted = (float[])values.Clone();
        System.Array.Sort(sorted);
        float lo = sorted[sorted.Length * 2 / 100], hi = sorted[sorted.Length * 98 / 100];
        var px = new byte[values.Length];
        for (int i = 0; i < values.Length; i++) px[i] = (byte)(Mathf.Clamp01((values[i] - lo) / Mathf.Max(hi - lo, 1e-4f)) * 255f);
        tex.SetPixelData(px, 0);
        tex.Apply(false);
        return tex;
    }

    // Three octaves of cellular noise, one minus the distance to the nearest point, tiling over [0,1)^3.
    static float Worley(Vector3 p, int cells, float a, float b, float c) =>
        a * Cells(p, cells) + b * Cells(p, cells * 2) + c * Cells(p, cells * 4);

    static float Cells(Vector3 p, int n)
    {
        var q = p * n;
        int cx = Mathf.FloorToInt(q.x), cy = Mathf.FloorToInt(q.y), cz = Mathf.FloorToInt(q.z);
        float best = 9f;
        for (int z = -1; z <= 1; z++)
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    int ix = cx + x, iy = cy + y, iz = cz + z;
                    int wx = ((ix % n) + n) % n, wy = ((iy % n) + n) % n, wz = ((iz % n) + n) % n;
                    int k = (wz * n + wy) * n + wx;
                    var point = new Vector3(ix + H(n, k, 11), iy + H(n, k, 12), iz + H(n, k, 13));
                    float d = (point - q).sqrMagnitude;
                    if (d < best) best = d;
                }
        return 1f - Mathf.Clamp01(Mathf.Sqrt(best));
    }

    // Two octaves of smooth value noise tiling over [0,1)^3.
    static float Value(Vector3 p, int n) => 0.65f * Lattice(p, n) + 0.35f * Lattice(p, n * 2);

    static float Lattice(Vector3 p, int n)
    {
        var q = p * n;
        int x0 = Mathf.FloorToInt(q.x), y0 = Mathf.FloorToInt(q.y), z0 = Mathf.FloorToInt(q.z);
        float fx = Smooth(q.x - x0), fy = Smooth(q.y - y0), fz = Smooth(q.z - z0);
        float V(int x, int y, int z) => H(n, ((((z % n) + n) % n * n + ((y % n) + n) % n) * n + ((x % n) + n) % n), 21);
        float a = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0), V(x0 + 1, y0, z0), fx), Mathf.Lerp(V(x0, y0 + 1, z0), V(x0 + 1, y0 + 1, z0), fx), fy);
        float b = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0 + 1), V(x0 + 1, y0, z0 + 1), fx), Mathf.Lerp(V(x0, y0 + 1, z0 + 1), V(x0 + 1, y0 + 1, z0 + 1), fx), fy);
        return Mathf.Lerp(a, b, fz);
    }

    static float Smooth(float t) => t * t * (3f - 2f * t);
}
