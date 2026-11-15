using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The open sea in a scene: gives the wave bank its energy from the weather (SeaWaves, D12), keeps the
// waves on the shared clock (SeaClock), hands them to the shader every frame, and answers "how high is
// the water here, and how is it moving" for anything that floats (Hull). One mesh follows the camera:
// fine near the view and coarser out to the horizon, snapped to its fine step so it doesn't swim. The
// mesh's place is also the origin the waves are measured from, on the CPU and in the shader.
//
// The sea remembers the wind (D12): with the weather driving it (`past`, set by Sky) each wave's energy
// is a mix of what the wind of the last minutes would raise, so the sea is still a pure function of the
// seed, the clock and the place. With the wind set by hand it eases to the new sea over a few seconds.
//
// Adapted from the 5e game's Ocean (D1): that sea rolls in toward a shore along a shore map; this one
// is the open sea, its waves running with the wind and the swell.
[ExecuteAlways]
public class Sea : MonoBehaviour
{
    public Material material;
    [Tooltip("The world's seed: it fixes the waves' directions and phases (D2).")]
    public int seed = 1;
    public SeaWeather weather = new()
    {
        windStrength = 2f,
        windToward = new Vector2(0.8f, 0.6f),
        swellHeight = 0.6f,
        swellLength = 90f,
        swellToward = new Vector2(1f, -0.2f),
    };
    [Tooltip("The sea's level at rest (m).")]
    public float level;
    [Tooltip("No waves at all, the wind still blowing: for probing a hull on its own.")]
    public bool flat;

    [Header("Mesh")]
    [Tooltip("Spacing near the view (m), and how far each way it holds.")]
    public float fineStep = 0.5f, fineHalf = 48f;
    [Tooltip("How far out the sea reaches each way (m), and how fast the spacing grows past the fine part.")]
    public float reach = 6000f, growth = 1.07f;

    /// <summary>The sea in the scene, if there is one.</summary>
    public static Sea Instance { get; private set; }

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
    float[] tickNow = new float[SeaWaves.BankSize], tickNext = new float[SeaWaves.BankSize];
    long mixedTick;
    SeaWeather mixedWeather, targetWeather;
    int mixedSeed, targetSeed;
    bool settled, remembered, mixedFlat, hasTarget;

    Mesh mesh;
    GameObject surface;
    MeshRenderer surfaceRenderer;

    static readonly int WaveAId = Shader.PropertyToID("_SeaBankA"), WaveBId = Shader.PropertyToID("_SeaBankB"),
        CountId = Shader.PropertyToID("_SeaWaveCount"), OriginId = Shader.PropertyToID("_SeaOrigin"), LevelId = Shader.PropertyToID("_SeaLevel"),
        FineId = Shader.PropertyToID("_SeaFine"), HsId = Shader.PropertyToID("_SeaHs");
    readonly Vector4[] waveA = new Vector4[SeaWaves.MaxDrawn], waveB = new Vector4[SeaWaves.MaxDrawn];

    /// <summary>The waves as they are now on the shared clock.</summary>
    public SeaWaves Waves
    {
        get
        {
            double now = SeaClock.Now;
            if (settled && now == advancedTo && originX == advancedX && originZ == advancedZ && mixedSeed == seed
                && mixedFlat == flat && Same(mixedWeather, weather)) return waves;
            Mix(now);
            waves.Set(energy, weather);
            if (flat) waves.count = waves.drawn = 0;
            waves.Advance(now, originX, originZ);
            advancedTo = now;
            advancedX = originX;
            advancedZ = originZ;
            mixedFlat = flat;
            return waves;
        }
    }

    /// <summary>The surface's height (world y) at a point, and the water's velocity there.</summary>
    public (float height, Vector3 velocity) Sample(Vector3 at)
    {
        var w = Waves;
        var (h, v) = w.Sample(new Vector2((float)(at.x - originX), (float)(at.z - originZ)));
        return (level + h, v);
    }

    /// <summary>The surface's height (world y) at a point.</summary>
    public float HeightAt(Vector3 at) => Sample(at).height;

    void OnEnable()
    {
        Instance = this;
        BuildMesh();
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        if (surface != null)
        {
            if (Application.isPlaying) Destroy(surface);
            else DestroyImmediate(surface);
        }
        surface = null;
    }

    void OnValidate() => settled = hasTarget = false;

    // The bank's energies at a time.
    void Mix(double now)
    {
        if (mixedSeed != seed) settled = remembered = false;
        waves.Bank(seed);
        if (past != null)
        {
            // The remembered sea at whole ticks of the shared clock, blended between: the same on every machine.
            // (Update and FixedUpdate read the clock a little apart: a time just outside the tick keeps it.)
            long tick = (long)System.Math.Floor(now / Tick);
            if (remembered && now / Tick > mixedTick - 0.1 && now / Tick < mixedTick + 1.1) tick = mixedTick;
            if (!remembered || tick != mixedTick)
            {
                if (remembered && tick == mixedTick + 1) (tickNow, tickNext) = (tickNext, tickNow);
                else Remember(tick, tickNow);
                Remember(tick + 1, tickNext);
                mixedTick = tick;
                remembered = true;
            }
            float f = (float)(now / Tick - tick);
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
        System.Array.Clear(into, 0, into.Length);
        var memory = SeaWaves.Memory;
        for (int j = 0; j < SeaWaves.Lags.Length; j++)
        {
            waves.WindSea(past(System.Math.Max(0.0, tick * Tick - SeaWaves.Lags[j])), scratch);
            for (int i = 0; i < into.Length; i++) into[i] += memory[SeaWaves.Band(i), j] * scratch[i];
        }
    }

    static bool Same(in SeaWeather a, in SeaWeather b) =>
        a.windStrength == b.windStrength && a.windToward == b.windToward && a.swellHeight == b.swellHeight
        && a.swellLength == b.swellLength && a.swellToward == b.swellToward;

    void Update()
    {
        Instance = this;
        Follow();
        Publish();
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
                waveB[i] = new Vector4(wave.q, w.phase[i], wave.omega, 0f);
            }
            else
            {
                waveA[i] = new Vector4(1f, 0f, 1f, 0f);
                waveB[i] = Vector4.zero;
            }
        }
        Shader.SetGlobalVectorArray(WaveAId, waveA);
        Shader.SetGlobalVectorArray(WaveBId, waveB);
        Shader.SetGlobalInt(CountId, w.drawn);
        Shader.SetGlobalVector(OriginId, new Vector4((float)originX, (float)originZ, 0f, 0f));
        Shader.SetGlobalFloat(LevelId, level);
        Shader.SetGlobalVector(FineId, new Vector4(fineStep, fineHalf, growth, 0f));
        Shader.SetGlobalFloat(HsId, w.SignificantHeight);
    }

    // The mesh under the view: centred a little ahead of the camera, on whole fine steps.
    void Follow()
    {
        if (surface == null) BuildMesh();
        if (surface == null) return;
        var cam = ViewCamera();
        if (cam == null) return;
        var t = cam.transform;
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
        var stops = Stops(fineStep, fineHalf, reach, growth);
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
        mesh = new Mesh { name = "Sea", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.vertices = positions;
        mesh.normals = normals;
        mesh.triangles = triangles;
        // The waves lift and push the surface: keep it from being culled at the view's edges.
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(reach * 2f, 40f, reach * 2f));

        surface = new GameObject("Sea surface") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        surface.transform.SetParent(transform, false);
        surface.AddComponent<MeshFilter>().sharedMesh = mesh;
        surfaceRenderer = surface.AddComponent<MeshRenderer>();
        surfaceRenderer.sharedMaterial = material;
        surfaceRenderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    // Coordinates from -reach to reach: `fine` apart within fineHalf of the middle, growing by `growth` each step past it.
    static List<float> Stops(float fine, float fineHalf, float reach, float growth)
    {
        var half = new List<float>();
        for (float x = 0f; x < fineHalf; x += fine) half.Add(x);
        float last = half[half.Count - 1];
        for (float step = fine * growth, x = last + step; x < reach; step *= growth, x += step) half.Add(x);
        half.Add(reach);
        var stops = new List<float>(half.Count * 2);
        for (int i = half.Count - 1; i > 0; i--) stops.Add(-half[i]);
        stops.AddRange(half);
        return stops;
    }
}
