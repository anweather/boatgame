using UnityEngine;

// The sky over the sea (Sky.shader): blue, with the sun, cirrus high up, cumulus in every size, patches
// of altocumulus, and the weather (WeatherCells): regions of clear sky, fair-weather cumulus and grey
// sheets, and cells that build into towers and then either break into storms or dissipate. All of it is
// fixed by the seed and drifts with the wind on the sea's clock (D2, D3), so every player sees the same
// sky. Where the player is, the weather sets the wind and the sea (driveSea), the light and the haze: sail
// into a storm and you're in a gale. A reflection probe that sees only the sky puts the clouds in the water.
[ExecuteAlways]
public class Sky : MonoBehaviour
{
    /// <summary>The sky in the scene, if there is one.</summary>
    public static Sky Instance { get; private set; }

    public Material material;
    public Light sun;
    public int seed = 1;
    [Tooltip("The cloud layer: the bases, and the tallest tower's top (m).")]
    public float cloudBase = 1500f, cloudTop = 11000f;
    [Tooltip("The weather where the player is sets the sea's wind (in half steps of strength). Off when the test's wind keys or a probe set it by hand.")]
    public bool driveSea = true;
    [Tooltip("How far the clouds drift for each m/s of wind at the sea (they're higher, where it blows harder).")]
    public float drift = 1.0f;

    [Header("Sun and air")]
    [Tooltip("The time of day (hours, 0-24): where the sun is. The test's 9 and 0 keys move it for now; the shared clock will later.")]
    public float hour = 15.5f;
    [Tooltip("How far north of the equator (degrees): the sun's path across the sky.")]
    public float latitude = 15f;
    [Tooltip("How bright the sky is beside the sun's own light (the air's radiance is for sunlight of 1).")]
    public float exposure = 14f;

    /// <summary>The weather map: x0, z0 of its corner and its size (m). It repeats beyond that.</summary>
    public const float MapSize = 120000f;
    const int MapTexels = 512;

    static Texture3D shape, detail;
    Texture2D weather;
    int weatherSeed = int.MinValue;
    ReflectionProbe probe;
    float nextProbe, nextRegion, nextAmbient;
    Texture2D region;
    const int RegionTexels = 128;
    readonly WeatherCells.Cell[] cells = new WeatherCells.Cell[WeatherCells.Slots];
    float sunIntensity = -1f, fogDensity = -1f;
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

    /// <summary>The weather where the camera is, in words, for the readout (the sign to read, D2).</summary>
    public string Summary
    {
        get
        {
            var h = Here;
            string near = NearestStorm(out float km);
            if (h.storm > 0.5f) return "<color=#ff6655><b>storm</b></color>: rain, a gale";
            if (h.storm > 0.15f) return "<color=#ffcc55>a storm close by</color>";
            if (h.overcast > 0.4f) return "overcast";
            string sky = h.humidity < 0.25f ? "clear" : h.tops > 0.45f ? "towers building" : "fair-weather cumulus";
            return near != null ? $"{sky}; {near} {km:0} km off" : sky;
        }
    }

    static readonly int RegionId = Shader.PropertyToID("_CloudRegion"), RegionRectId = Shader.PropertyToID("_CloudRegionRect"),
        ShapeId = Shader.PropertyToID("_CloudShape"), DetailId = Shader.PropertyToID("_CloudDetail"),
        WeatherId = Shader.PropertyToID("_CloudWeather"), RectId = Shader.PropertyToID("_CloudWeatherRect"),
        WindId = Shader.PropertyToID("_CloudWind"), CoverageId = Shader.PropertyToID("_CloudCoverage"),
        CirrusId = Shader.PropertyToID("_CirrusCover"), DensityId = Shader.PropertyToID("_CloudDensity"),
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
        if (weather == null || weatherSeed != seed)
        {
            weather = WeatherMap(seed);
            weatherSeed = seed;
        }
        SetT(ShapeId, shape);
        SetT(DetailId, detail);
        SetT(WeatherId, weather);
        SetV(RectId, new Vector4(-MapSize * 0.5f, -MapSize * 0.5f, 1f / MapSize, 0f));
        SetT(TransmittanceId, Atmosphere.TransmittanceTable);
        SetT(MultiId, Atmosphere.MultipleScatteringTable);
        if (sun != null && !sunBaseKept)
        {
            sunBase = sun.color;
            sunBaseKept = true;
        }
        nextAir = -1f;
        RenderSettings.skybox = material;
        if (Application.isPlaying) MakeProbe();
        nextRegion = 0f;
        Apply();
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        if (sun != null && sunIntensity >= 0f) sun.intensity = sunIntensity;
        if (sun != null && sunBaseKept && Application.isPlaying) sun.color = sunBase;
        if (fogDensity >= 0f) RenderSettings.fogDensity = fogDensity;
        if (probe != null) Destroy(probe.gameObject);
        probe = null;
    }

    void Update()
    {
        if (material == null) return;
        // Until the cloud pass runs for a camera this frame, the skybox marches clouds itself (a pass that's
        // off, or a camera it doesn't serve, never leaves last frame's clouds behind).
        Shader.SetGlobalFloat(FromPassId, 0f);
        Shader.SetGlobalFloat(StepScaleId, 0.35f);
        Apply();
        if (probe != null && Time.time >= nextProbe)
        {
            // The clouds move slowly: the water's picture of them needn't be fresh every frame.
            var cam = Camera.main;
            if (cam != null) probe.transform.position = cam.transform.position;
            probe.RenderProbe();
            nextProbe = Time.time + 2f;
        }
    }

    // The weather and the clock into the shader: how much cloud, how far it has drifted, where the sun is;
    // and the weather where the player is into the sea, the light and the haze.
    void Apply()
    {
        var sea = Sea.Instance;
        Vector3 wind = sea != null ? sea.weather.Wind : new Vector3(4f, 0f, 2f);
        // The clouds drift with the wind's direction at a steady fresh breeze, so a change of wind
        // strength where you are doesn't shift the whole sky.
        var toward = new Vector2(wind.x, wind.z).normalized * 8f;
        double now = SeaClock.Now;
        SetF(CoverageId, 0.9f);
        SetF(CirrusId, 0.45f);
        SetF(DensityId, 0.03f);
        SetF(LightId, 1f); // sunlight on clouds, at full
        SetF(BaseId, cloudBase);
        SetF(TopId, cloudTop);
        // Drifted with the wind, wrapped at the map's size (the noise repeats evenly inside it) to stay precise.
        var moved = new Vector2((float)(toward.x * drift * now % MapSize), (float)(toward.y * drift * now % MapSize));
        SetV(WindId, new Vector4(-moved.x, (float)(now * 1.5 % 1e5), -moved.y, (float)(now % 1e5)));

        var cam = Camera.main;
        var at = cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : Vector2.zero;
        if (Time.realtimeSinceStartup >= nextRegion)
        {
            // The regional weather round the camera, a kilometre a texel: it changes over minutes.
            nextRegion = Time.realtimeSinceStartup + 0.5f;
            var unwrapped = new Vector2((float)(toward.x * drift * now), (float)(toward.y * drift * now));
            WeatherCells.Cells(seed, now, unwrapped, cells);
            Region(at, unwrapped);
            Here = WeatherCells.At(seed, at, unwrapped, cells);
            if (Application.isPlaying) Feel(sea);
        }

        // The sun: where the time of day puts it, its light as it is above the air (the sky shader
        // takes the air's colour off it for each cloud's height).
        var dir = SunDirection(hour, latitude);
        float baseIntensity = sun != null ? (sunIntensity >= 0f ? sunIntensity : sun.intensity) : 1f;
        if (hour != airHour)
        {
            // The sun moved: the water's picture of the sky and the ambient light catch up now.
            nextProbe = 0f;
            nextAmbient = 0f;
        }
        if (Time.realtimeSinceStartup >= nextAir || hour != airHour) Air(dir, (Vector4)(sunBase.linear * baseIntensity));
        var sunLight = (Vector4)(sunBase.linear * baseIntensity * adapt);
        SetV(SunDirId, dir);
        SetV(SunColorId, sunLight);
        SetF(ExposureId, exposure * adapt);
        SetV(HorizonId, horizonLight);
        SetV(AmbientTopId, ambientTopLight);
        SetV(AmbientBottomId, ambientBottomLight);

        float gloom = Mathf.Max(Here.storm, Here.overcast * 0.6f);
        var fog = Horizon.gamma;
        RenderSettings.fogColor = Color.Lerp(new Color(Mathf.Clamp01(fog.r), Mathf.Clamp01(fog.g), Mathf.Clamp01(fog.b)), new Color(0.45f, 0.48f, 0.52f) * fog.maxColorComponent, gloom);
        if (Application.isPlaying && sun != null)
        {
            // The scene's sun is the sun through the air at sea level: white at noon, gold and dim at dusk.
            sun.transform.rotation = Quaternion.LookRotation(-dir);
            var t = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, dir.y);
            sun.color = (sunBase.linear * new Color(t.x, t.y, t.z)).gamma;
        }
    }

    /// <summary>The way to the sun at an hour, at a latitude (on an equinox: the sun rises due east at 6
    /// and sets due west at 18). World x is east, z north.</summary>
    public static Vector3 SunDirection(float hour, float latitude)
    {
        float h = (hour - 12f) * 15f * Mathf.Deg2Rad, phi = latitude * Mathf.Deg2Rad;
        return new Vector3(-Mathf.Sin(h), Mathf.Cos(phi) * Mathf.Cos(h), -Mathf.Sin(phi) * Mathf.Cos(h)).normalized;
    }

    // The air's light, marched on the CPU now and then: the horizon all round (the haze and the fog), the
    // sky's light on the tops of clouds, and on their bases the sky's light dimmed and the sea's glow.
    void Air(Vector3 dir, Vector4 sunLight)
    {
        nextAir = Time.realtimeSinceStartup + 0.5f;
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
        horizonLight = Scale(horizonSum / 8f * exposure, s);
        ambientTopLight = Scale(topSum / 24f * exposure * 1.6f, s);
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

    static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    // The weather where the player is, felt: the wind and the sea (in half steps of strength, so the
    // waves change now and then, not every frame), the sun dimmed under cloud, the haze thick in rain.
    void Feel(Sea sea)
    {
        var h = Here;
        if (sun != null)
        {
            if (sunIntensity < 0f) sunIntensity = sun.intensity;
            sun.intensity = sunIntensity * adapt * Mathf.Lerp(1f, 0.3f, h.storm) * Mathf.Lerp(1f, 0.7f, h.overcast);
        }
        if (fogDensity < 0f) fogDensity = RenderSettings.fogDensity;
        RenderSettings.fogDensity = fogDensity * Mathf.Lerp(1f, 4f, h.storm);
        if (Time.time >= nextAmbient)
        {
            nextAmbient = Time.time + 5f;
            DynamicGI.UpdateEnvironment(); // the ambient light, from the sky as it is now
        }
        if (!driveSea || sea == null) return;
        float want = Mathf.Clamp(1.4f + 1.2f * (h.humidity - 0.3f) + 2.6f * h.storm, 0.5f, 4f);
        var w = sea.weather;
        if (Mathf.Abs(want - w.windStrength) >= 0.5f)
        {
            w.windStrength = Mathf.Round(want * 2f) / 2f;
            sea.weather = w;
        }
    }

    // The nearest cell that is or will be a storm, as a direction and a distance, for the readout.
    string NearestStorm(out float km)
    {
        km = 0f;
        var cam = Camera.main;
        if (cam == null) return null;
        var at = new Vector2(cam.transform.position.x, cam.transform.position.z);
        float best = float.MaxValue;
        Vector2 way = Vector2.zero;
        foreach (var c in cells)
        {
            if (!c.fate || c.intensity < 0.3f) continue;
            var d = c.at - at;
            d.x = Mathf.Repeat(d.x + MapSize * 0.5f, MapSize) - MapSize * 0.5f;
            d.y = Mathf.Repeat(d.y + MapSize * 0.5f, MapSize) - MapSize * 0.5f;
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

    // The regional weather texture round a place: r damp, g tops, b storm, a overcast.
    void Region(Vector2 at, Vector2 drift)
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
        // Snapped to whole texels, so the weather doesn't swim as the camera moves.
        float x0 = Mathf.Floor((at.x - MapSize * 0.5f) / texel) * texel, z0 = Mathf.Floor((at.y - MapSize * 0.5f) / texel) * texel;
        var px = new Color32[RegionTexels * RegionTexels];
        for (int j = 0; j < RegionTexels; j++)
            for (int i = 0; i < RegionTexels; i++)
            {
                var l = WeatherCells.At(seed, new Vector2(x0 + (i + 0.5f) * texel, z0 + (j + 0.5f) * texel), drift, cells);
                px[j * RegionTexels + i] = new Color32((byte)(l.humidity * 255f), (byte)(Mathf.Clamp01(l.tops) * 255f), (byte)(l.storm * 255f), (byte)(l.overcast * 255f));
            }
        region.SetPixels32(px);
        region.Apply(false, false);
        SetT(RegionId, region);
        SetV(RegionRectId, new Vector4(x0, z0, 1f / MapSize, 0f));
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
        probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.Skybox;
        probe.cullingMask = 0; // the sky alone
        probe.size = new Vector3(100000f, 20000f, 100000f);
        probe.resolution = 128;
        probe.hdr = true;
        probe.importance = 10;
        nextProbe = 0f;
    }

    // ---- The weather map: r how much cloud, g how tall (a share of the layer), from the seed ----

    static Texture2D WeatherMap(int seed)
    {
        var cover = new float[MapTexels * MapTexels];
        var top = new float[MapTexels * MapTexels];
        int k = 0;
        // Small fair-weather cumulus, a few hundred metres to a kilometre tall, from scraps to fat puffs.
        // How many show, and how tall they grow, is the regional weather's (WeatherCells): this only says
        // where each one is.
        for (int i = 0; i < 1800; i++, k++)
        {
            float size = H(seed, k, 3);
            Blob(cover, top, seed, k, Lerp(250f, 1300f, size * size), Lerp(1f, 1.8f, H(seed, k, 7)), Lerp(0.55f, 0.95f, H(seed, k, 4)), Lerp(0.03f, 0.12f, H(seed, k, 5)));
        }
        // Bigger cumulus, one to three kilometres; where a weather cell builds, they grow into towers.
        for (int i = 0; i < 220; i++, k++) Blob(cover, top, seed, k, Lerp(900f, 2200f, H(seed, k, 3)), Lerp(1f, 1.6f, H(seed, k, 7)), Lerp(0.8f, 1f, H(seed, k, 4)), Lerp(0.12f, 0.3f, H(seed, k, 5)));
        // Long low clouds, stretched out along the wind.
        for (int i = 0; i < 60; i++, k++) Blob(cover, top, seed, k, Lerp(600f, 1100f, H(seed, k, 3)), Lerp(3f, 6f, H(seed, k, 6)), Lerp(0.55f, 0.8f, H(seed, k, 4)), Lerp(0.05f, 0.12f, H(seed, k, 5)));

        var tex = new Texture2D(MapTexels, MapTexels, TextureFormat.RGBA32, false, true)
        {
            name = "Cloud weather",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var px = new Color32[cover.Length];
        for (int i = 0; i < px.Length; i++)
        {
            // Blue: where the middle sky has a sheet of altocumulus, a few patches across the map.
            float u = (i % MapTexels) / (float)MapTexels, v = (i / MapTexels) / (float)MapTexels;
            float mid = Mathf.Clamp01((Patches(seed + 7, u, v) - 0.6f) * 4f);
            px[i] = new Color32((byte)(Mathf.Clamp01(cover[i]) * 255f), (byte)(Mathf.Clamp01(top[i]) * 255f), (byte)(mid * 255f), 255);
        }
        tex.SetPixels32(px);
        tex.Apply(false, false);
        return tex;
    }

    // One cloud on the map: round, or stretched along x (the way the start's wind blows) by stretch.
    static void Blob(float[] cover, float[] top, int seed, int k, float radius, float stretch, float amount, float height, Vector2? atKm = null)
    {
        float texel = MapSize / MapTexels;
        float cx = H(seed, k, 1) * MapTexels, cz = H(seed, k, 2) * MapTexels;
        if (atKm is Vector2 at)
        {
            // A place in the world at the start (the map's middle is the world's origin).
            cx = (at.x * 1000f / MapSize + 0.5f) * MapTexels;
            cz = (at.y * 1000f / MapSize + 0.5f) * MapTexels;
        }
        float rx = radius * stretch / texel, rz = radius / texel;
        int ex = Mathf.CeilToInt(rx * 1.6f), ez = Mathf.CeilToInt(rz * 1.6f);
        for (int z = -ez; z <= ez; z++)
            for (int x = -ex; x <= ex; x++)
            {
                float dx = x / rx, dz = z / rz;
                float f = Mathf.Exp(-(dx * dx + dz * dz) * 1.6f) * amount;
                if (f < 0.02f) continue;
                int ix = ((int)cx + x) & (MapTexels - 1), iz = ((int)cz + z) & (MapTexels - 1);
                int i = iz * MapTexels + ix;
                if (f > cover[i]) cover[i] = f;
                // A cloud is tallest in its middle and lower toward its edges, so a tower builds up from a
                // broad base. The tallest cloud over a place sets its top.
                float h = height * Mathf.Clamp01((f / amount - 0.1f) / 0.7f);
                if (h > top[i]) top[i] = h;
            }
    }

    static float Lerp(float a, float b, float t) => a + (b - a) * t;

    // Where the small clouds gather: smooth noise over the map (u, v in 0..1), a few patches across it, tiling.
    static float Patches(int seed, float u, float v) => 0.6f * Lattice(new Vector3(u, v, seed * 0.137f % 1f), 6) + 0.4f * Lattice(new Vector3(u, v, 0.5f), 12);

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

    static float Shape(Vector3 p) => Mathf.Clamp01(0.7f * Worley(p, 3, 0.625f, 0.25f, 0.125f) + 0.3f * Value(p, 4) + 0.05f);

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
        var px = new byte[size * size * size];
        for (int z = 0; z < size; z++)
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[(z * size + y) * size + x] = (byte)(Mathf.Clamp01(f(new Vector3(x, y, z) / size)) * 255f);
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
