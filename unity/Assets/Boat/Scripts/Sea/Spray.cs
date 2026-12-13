using System.Collections.Generic;
using UnityEngine;

// Water in the air (D12): spray torn off the highest crests in a strong wind, spray thrown up where a
// bow slams into a wave or drives through one, and rain round the view under a rain cloud. Specks from
// two particle systems, for looks only (and a splash in the wake where a bow lands).
//
// Where each speck starts is a fixed scatter (no dice, D2), and nothing here moves a boat.
public class Spray : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Shader shader;
    [Tooltip("The wind strength at which crests start to throw spray, and how many crests are looked at a frame in a gale.")]
    public float crestsFrom = 2.4f;
    public int crestsLooked = 90;
    [Tooltip("How far round the view crests throw spray (m).")]
    public float reach = 90f;
    [Tooltip("Rain: drops a second in the heaviest rain.")]
    public float rainDrops = 3000f;

    [Tooltip("Rain's streaks: as long as a drop falls in this many seconds, and none this near the eye (m).")]
    public float rainStreak = 0.05f, rainClear = 1f;
    [Tooltip("Rain sheets' veils: as long as they are carried in this many seconds, and none this near the eye (m), all of them this much further on.")]
    public float sheetStreak = 0.45f, sheetClear = 6f, sheetFull = 8f;

    [Tooltip("Spindrift, the spray a gale tears off its crests: none this near the eye (m), all of it this much further on.")]
    public float spindriftClear = 4f, spindriftFull = 12f;
    [Tooltip("The wind strength at which spray thrown up by crests, bows and seas over a deck starts to tear into fine streaks, and how much stronger it blows when all of it is torn.")]
    public float tearsFrom = 3.6f, tearsAll = 1f;
    [Tooltip("Any other spray: none this near the eye (m), all of it this much further on.")]
    public float sprayClear = 0.5f, sprayFull = 3f;
    [Tooltip("Crest spray this far from the eye (m) starts to be drawn as a thin torn mist blown down the wind, and all of it is from this far.")]
    public float mistFrom = 12f, mistAll = 25f;

    ParticleSystem spray, rain, sheets, drift, torn, mist;
    Material material, driftMaterial, rainMaterial, sheetMaterial, tornMaterial, mistMaterial;
    float tornShare;
    IReadOnlyList<ISeaHull> hulls = new List<ISeaHull>();
    readonly Dictionary<ISeaHull, Rigidbody> bodies = new();
    readonly Dictionary<ISeaHull, bool> under = new();
    Vector3[] lookAt, lookFlow;
    float[] lookHeight;
    readonly Dictionary<ISeaHull, float> landed = new();
    readonly Dictionary<ISeaHull, bool> awash = new();
    float nextLook, rainOwed, bowOwed, sheetOwed;
    uint scatter = 2463534242u;
    bool laid;
    double laidNow;
    Vector3 laidEye;

    void OnEnable()
    {
        if (shader == null) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        driftMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        material.SetVector(NearFadeId, new Vector4(sprayClear, sprayFull, 0f, 0f));
        driftMaterial.SetVector(NearFadeId, new Vector4(spindriftClear, spindriftFull, 0f, 0f));
        tornMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        tornMaterial.SetVector(NearFadeId, new Vector4(sprayClear, sprayFull, 0f, 0f));
        rainMaterial = Falling(rainClear, 1f);
        sheetMaterial = Falling(sheetClear, sheetFull);
        spray = Make("Spray", 5000, false);
        rain = Make("Rain", 8000, true, rainMaterial);
        Parallel(rain);
        drift = Make("Spindrift", 6000, true, driftMaterial);
        drift.GetComponent<ParticleSystemRenderer>().velocityScale = 0.09f;
        var driftMain = drift.main;
        driftMain.gravityModifier = 0.6f;
        Fades(drift);
        torn = Make("Torn spray", 8000, true, tornMaterial);
        torn.GetComponent<ParticleSystemRenderer>().velocityScale = 0.09f;
        var tornMain = torn.main;
        tornMain.gravityModifier = 0.7f;
        Fades(torn);
        mistMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        mistMaterial.EnableKeyword("_MIST");
        mistMaterial.SetVector(NearFadeId, new Vector4(mistFrom * 0.75f, mistFrom * 0.5f, 0f, 0f));
        mist = Make("Crest mist", 6000, true, mistMaterial);
        var mistDraw = mist.GetComponent<ParticleSystemRenderer>();
        mistDraw.velocityScale = 0.25f;
        mistDraw.lengthScale = 1.2f;
        var mistMain = mist.main;
        mistMain.gravityModifier = 0.03f;
        Fades(mist);
        var mistGrows = mist.sizeOverLifetime;
        mistGrows.enabled = true;
        mistGrows.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 1.6f));
        // Sheets of rain: tall soft veils that sweep by on the gusts.
        sheets = Make("Rain sheets", 600, true, sheetMaterial);
        Parallel(sheets);
    }

    static readonly int FallId = Shader.PropertyToID("_Fall");
    static readonly List<ParticleSystemVertexStream> FallingStreams = new()
    {
        ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV,
        ParticleSystemVertexStream.Center, ParticleSystemVertexStream.SizeX,
    };

    Material Falling(float clear, float full)
    {
        var m = new Material(shader) { hideFlags = HideFlags.DontSave };
        m.EnableKeyword("_FALLING");
        m.SetVector(NearFadeId, new Vector4(clear, full, 0f, 0f));
        return m;
    }

    static void Parallel(ParticleSystem ps)
    {
        var draw = ps.GetComponent<ParticleSystemRenderer>();
        draw.renderMode = ParticleSystemRenderMode.Billboard;
        draw.SetActiveVertexStreams(FallingStreams);
    }

    void OnDisable()
    {
        foreach (var ps in new[] { spray, rain, sheets, drift, torn, mist })
            if (ps != null) Destroy(ps.gameObject);
        if (material != null) Destroy(material);
        if (driftMaterial != null) Destroy(driftMaterial);
        if (rainMaterial != null) Destroy(rainMaterial);
        if (sheetMaterial != null) Destroy(sheetMaterial);
        if (tornMaterial != null) Destroy(tornMaterial);
        if (mistMaterial != null) Destroy(mistMaterial);
        spray = rain = sheets = drift = torn = mist = null;
    }

    static readonly int NearFadeId = Shader.PropertyToID("_NearFade");

    static void Fades(ParticleSystem ps)
    {
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
    }

    ParticleSystem Make(string name, int most, bool streaks, Material drawWith = null)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.startSpeed = 0f;
        main.gravityModifier = streaks ? 0f : 0.7f;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        var draw = go.GetComponent<ParticleSystemRenderer>();
        draw.sharedMaterial = drawWith != null ? drawWith : material;
        draw.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        draw.receiveShadows = false;
        if (streaks)
        {
            // A drop is drawn as a streak along its fall.
            draw.renderMode = ParticleSystemRenderMode.Stretch;
            draw.velocityScale = 0.05f;
            draw.lengthScale = 1f;
        }
        else
        {
            // Spray spreads and thins as it flies.
            Fades(ps);
            var grow = ps.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.45f, 1f, 1f));
        }
        ps.Play();
        return ps;
    }

    // The next number of a fixed scatter, 0 to 1.
    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    void Speck(ParticleSystem ps, Vector3 at, Vector3 velocity, float life, float size, float alpha)
    {
        ps.Emit(new ParticleSystem.EmitParams
        {
            position = at, velocity = velocity, startLifetime = life, startSize = size,
            startColor = new Color(1f, 1f, 1f, alpha),
        }, 1);
    }

    void Thrown(Vector3 at, Vector3 velocity, float life, float size, float alpha)
    {
        if (tornShare > 0f && Next() < tornShare) Speck(torn, at, velocity, life * 0.7f, Mathf.Clamp(size * 0.2f, 0.06f, 0.22f), alpha);
        else Speck(spray, at, velocity, life, size, alpha);
    }

    public static Vector3 RainFall(Vector3 wind, float strength) => Vector3.down * 11f + wind * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01((strength - 4f) / 1.4f));

    void Update()
    {
        using var cost = Cost.Of("Spray.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (spray == null || sea == null || cam == null) return;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            hulls = SeaFaces.HullsHere;
        }
        var eye = cam.transform.position;
        if (SprayClouds.Still)
        {
            if (!laid || System.Math.Abs(laidNow - GameClock.Now) > SprayClouds.StillMoves || (laidEye - eye).sqrMagnitude > SprayClouds.StillMoves * SprayClouds.StillMoves) LayStill(sea, eye);
            return;
        }
        if (laid)
        {
            laid = false;
            foreach (var ps in Systems) ps.Play();
        }
        float dt = GameClock.StepAtMost(0.05f);
        if (dt <= 0f) return;
        Step(sea, eye, dt);
    }

    ParticleSystem[] Systems => new[] { spray, rain, sheets, drift, torn, mist };

    public int Specks
    {
        get
        {
            int n = 0;
            foreach (var ps in Systems) if (ps != null) n += ps.particleCount;
            return n;
        }
    }

    public void LayStill(Sea sea, Vector3 eye)
    {
        laid = true;
        laidNow = GameClock.Now;
        laidEye = eye;
        foreach (var ps in Systems) ps.Clear(true);
        rainOwed = bowOwed = sheetOwed = 0f;
        under.Clear();
        awash.Clear();
        landed.Clear();
        scatter = SprayClouds.StillScatter(System.Math.Round(laidNow), Vector3Int.RoundToInt(eye));
        for (int i = 0; i < SprayClouds.StillSteps; i++)
        {
            Step(sea, eye, SprayClouds.StillStep);
            foreach (var ps in Systems) ps.Simulate(SprayClouds.StillStep, true, false, false);
        }
        foreach (var ps in Systems) ps.Pause(true);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SPRAY specks laid still at {0:0.000} s from ({1:0.00}, {2:0.00}, {3:0.00}): {4}", laidNow, eye.x, eye.y, eye.z, Specks));
    }

    void Step(Sea sea, Vector3 eye, float dt)
    {
        var wind = sea.WindAt(eye);
        float strength = sea.weather.windStrength, hs = sea.Waves.SignificantHeight;

        // The crests: the higher and the harder it blows, the more of them tear. Spray leaves a crest
        // with the water's own motion and is carried off down the wind.
        float tearing = Mathf.Clamp01((strength * sea.Gust(eye) - crestsFrom) / (4f - crestsFrom));
        float spindrift = Mathf.Clamp01((strength - 4f) / 1.4f);
        tornShare = Mathf.Clamp01((strength - tearsFrom) / tearsAll);
        int looks = Mathf.RoundToInt(crestsLooked * tearing * (1f + 2f * spindrift) * dt * 60f);
        // (The sea at every place looked at, all at once: SeaSampler.)
        if (lookAt == null || lookAt.Length < looks)
        {
            lookAt = new Vector3[Mathf.Max(looks, 128)];
            lookHeight = new float[lookAt.Length];
            lookFlow = new Vector3[lookAt.Length];
        }
        for (int i = 0; i < looks; i++)
        {
            float a = Next() * Mathf.PI * 2f, r = Mathf.Sqrt(Next()) * reach;
            lookAt[i] = new Vector3(eye.x + Mathf.Cos(a) * r, 0f, eye.z + Mathf.Sin(a) * r);
        }
        if (looks > 0) sea.SampleMany(lookAt, looks, lookHeight, lookFlow);
        for (int i = 0; i < looks; i++)
        {
            var at = lookAt[i];
            float h = lookHeight[i] - sea.UndrawnHeight(at);
            var water = lookFlow[i];
            if (h - sea.level < hs * (0.5f - 0.2f * tearing)) continue;
            at.y = h + 0.1f;
            float far = new Vector2(at.x - eye.x, at.z - eye.z).magnitude;
            if (Next() < Mathf.InverseLerp(mistFrom, mistAll, far))
            {
                int wisps = 1 + Mathf.RoundToInt((tearing + spindrift) * 1.5f * Next());
                for (int k = 0; k < wisps; k++)
                    Speck(mist, at + new Vector3((Next() - 0.5f) * 3f, Next() * 0.3f, (Next() - 0.5f) * 3f),
                        water * 0.4f + wind * (0.55f + 0.35f * Next()) + Vector3.up * (0.3f + 0.7f * Next()),
                        1.4f + 1.4f * Next(), 0.7f + 1.1f * Next(), 0.07f + 0.07f * Next());
                continue;
            }
            int specks = 1 + Mathf.RoundToInt(tearing * 2f * Next());
            for (int k = 0; k < specks; k++)
                Thrown(at + new Vector3(Next() - 0.5f, Next() * 0.3f, Next() - 0.5f) * 1.5f,
                    water * 0.5f + wind * (0.3f + 0.35f * Next()) + Vector3.up * (0.8f + 2.2f * Next()),
                    0.9f + 1.1f * Next(), (0.8f + 1.8f * Next()) * (1f - 0.6f * spindrift), 0.4f + 0.3f * Next());
            int torn = Mathf.RoundToInt(spindrift * (2f + 5f * Next()));
            for (int k = 0; k < torn; k++)
                Speck(drift, at + new Vector3((Next() - 0.5f) * 2.5f, Next() * 0.25f, (Next() - 0.5f) * 2.5f),
                    water * 0.3f + wind * (0.7f + 0.3f * Next()) + Vector3.up * (0.3f + 0.9f * Next()),
                    0.5f + 0.8f * Next(), 0.1f + 0.18f * Next(), 0.3f + 0.3f * Next());
        }

        // The bows: a burst where one comes down into the water or meets a wave fast, and a steady
        // feather off it at speed.
        bowOwed += dt;
        for (int n = 0; n < hulls.Count; n++)
        {
            var hull = hulls[n];
            if (SeaFaces.Gone(hull) || !hull.isActiveAndEnabled || hull.Shape == null) continue;
            if (!bodies.TryGetValue(hull, out var body)) bodies[hull] = body = hull.transform.GetComponentInParent<Rigidbody>();
            if (body == null) continue;
            var b = hull.Shape.bounds;
            // A hull landing hard off a crest throws a sheet out from both its sides; a motor throws
            // a tail up astern.
            if (hull.IsBoat && (hull.transform.position - eye).sqrMagnitude < 200f * 200f)
            {
                landed.TryGetValue(hull, out float last);
                float slam = hull.Slam / (body.mass * 9.81f);
                if (slam > 0.8f && GameClock.Time - last > 0.35f)
                {
                    landed[hull] = GameClock.Time;
                    var mid = hull.transform.TransformPoint(new Vector3(0f, 0f, b.size.z * 0.15f));
                    mid.y = sea.HeightAt(mid) + 0.05f;
                    var along = hull.transform.forward;
                    var across = hull.transform.right;
                    var going = body.linearVelocity; going.y = 0f;
                    int thrown = Mathf.Clamp(Mathf.RoundToInt(slam * 45f + b.size.x * 14f), 16, 220);
                    for (int k = 0; k < thrown; k++)
                    {
                        float way = (k & 1) == 0 ? -1f : 1f;
                        Thrown(mid + along * ((Next() - 0.35f) * b.size.z * 0.6f) + across * (way * b.size.x * 0.5f),
                            going * 0.6f + across * (way * (1.5f + (2f + slam) * Next())) + Vector3.up * (1f + (1.5f + 0.8f * slam) * Next()) + wind * 0.2f,
                            0.5f + 0.7f * Next(), (0.2f + 0.5f * Next()) * Mathf.Sqrt(Mathf.Max(b.size.x, 0.6f)), 0.45f + 0.35f * Next());
                    }
                    Wake.Splash(mid, 0.4f + b.size.x * 0.35f, Mathf.Min(0.12f + 0.05f * slam, 0.4f));
                }
                float thrust = hull.Thrust;
                if (Mathf.Abs(thrust) > 0.2f && bowOwed >= 0.03f)
                {
                    var stern = hull.transform.TransformPoint(new Vector3(0f, 0f, b.min.z - 0.2f));
                    stern.y = sea.HeightAt(stern) + 0.05f;
                    float pushing = Mathf.Abs(thrust), astern = Mathf.Sign(thrust);
                    int thrown = Mathf.Clamp(Mathf.RoundToInt(pushing * 4f), 1, 4);
                    for (int k = 0; k < thrown; k++)
                        Thrown(stern + hull.transform.right * ((Next() - 0.5f) * 0.3f),
                            body.linearVelocity * 0.5f - hull.transform.forward * (astern * (1f + 2f * Next()) * pushing) + hull.transform.right * (Next() - 0.5f) + Vector3.up * ((1.2f + 2.2f * Next()) * pushing),
                            0.4f + 0.5f * Next(), 0.25f + 0.45f * Next(), 0.4f + 0.3f * Next());
                }
            }
            Awash(hull, body, b, sea, wind, eye);
            var bow = hull.transform.TransformPoint(new Vector3(0f, b.min.y + b.size.y * 0.55f, b.max.z * 0.94f));
            if ((bow - eye).sqrMagnitude > 200f * 200f) continue;
            var (h, water) = sea.Sample(bow);
            bool isUnder = h > bow.y;
            under.TryGetValue(hull, out bool was);
            under[hull] = isUnder;
            if (!isUnder) continue;
            var rel = body.GetPointVelocity(bow) - water;
            var ahead = hull.transform.forward;
            var side = hull.transform.right;
            float into = Vector3.Dot(rel, ahead), plunge = -rel.y;
            float beam = Mathf.Max(b.size.x, 0.6f);
            var surface = new Vector3(bow.x, h + 0.05f, bow.z);
            if (!was && (plunge > 1f || into > 2.5f))
            {
                int specks = Mathf.Clamp(Mathf.RoundToInt(plunge * 14f + into * 5f + beam * 6f), 8, 90);
                for (int k = 0; k < specks; k++)
                {
                    float way = Next() < 0.5f ? -1f : 1f;
                    Thrown(surface + side * (way * beam * 0.3f * Next()),
                        ahead * (into * 0.4f + Next()) + side * (way * (1f + 3f * Next())) + Vector3.up * (1.5f + (2f + plunge) * Next()) + wind * 0.25f,
                        0.7f + 0.9f * Next(), (0.4f + 1f * Next()) * Mathf.Sqrt(beam), 0.5f + 0.35f * Next());
                }
                Wake.Splash(surface, 0.5f + beam * 0.5f, 0.1f + 0.03f * plunge);
            }
            if (into > 2f && bowOwed >= 0.03f)
            {
                int specks = Mathf.Clamp(Mathf.RoundToInt((into - 2f) * 1.5f), 1, 6);
                for (int k = 0; k < specks; k++)
                {
                    float way = Next() < 0.5f ? -1f : 1f;
                    Thrown(surface + side * (way * beam * 0.25f),
                        ahead * (into * 0.3f) + side * (way * (0.8f + 1.6f * Next())) + Vector3.up * (0.8f + 1.4f * Next()) + wind * 0.15f,
                        0.5f + 0.5f * Next(), 0.3f + 0.5f * Next(), 0.4f + 0.3f * Next());
                }
            }
        }
        if (bowOwed >= 0.03f) bowOwed = 0f;

        // Rain round the view: slanting down the wind.
        var sky = theSky;
        float falling = sky.Here ? Mathf.Max(sky.WeatherHere.Rain, sky.WeatherHere.rainSheet) : 0f;
        // Heavier in a gust, thinner in a lull: the rain comes in sheets.
        float gusting = sea.Gust(eye);
        falling *= Mathf.Clamp(1f + (gusting - 1f) * 1.6f, 0.3f, 2.2f);
        rainOwed += falling * rainDrops * dt;
        int drops = Mathf.Min((int)rainOwed, 400);
        rainOwed -= drops;
        var fall = RainFall(wind, strength);
        rainMaterial.SetVector(FallId, new Vector4(fall.x, fall.y, fall.z, rainStreak));
        sheetMaterial.SetVector(FallId, new Vector4(fall.x, fall.y, fall.z, sheetStreak * 0.9f));
        for (int i = 0; i < drops; i++)
        {
            var at = eye + new Vector3((Next() - 0.5f) * 44f, 4f + Next() * 12f, (Next() - 0.5f) * 44f) - fall * 0.4f;
            Speck(rain, at, fall, 1.5f, 0.035f + 0.03f * Next(), 0.4f + 0.25f * Next());
        }
        sheetOwed += Mathf.Max(0f, falling - 0.4f) * 70f * dt;
        while (sheetOwed >= 1f)
        {
            sheetOwed -= 1f;
            float a = Next() * Mathf.PI * 2f, r = 12f + Next() * 70f;
            var at = eye + new Vector3(Mathf.Cos(a) * r, 6f + Next() * 10f, Mathf.Sin(a) * r) - fall * 0.5f;
            Speck(sheets, at, fall * 0.9f, 2.2f, 2.5f + 4f * Next(), 0.05f + 0.06f * Next());
        }
    }

    void Awash(ISeaHull hull, Rigidbody body, Bounds b, Sea sea, Vector3 wind, Vector3 eye)
    {
        if ((hull.transform.position - eye).sqrMagnitude > 60f * 60f) return;
        var deck = hull.transform.TransformPoint(new Vector3(b.center.x, b.max.y, b.center.z));
        var (h, water) = sea.Sample(deck);
        bool over = h > deck.y + 0.15f;
        awash.TryGetValue(hull, out bool was);
        awash[hull] = over;
        if (!over || was) return;
        var across = hull.transform.right;
        var along = hull.transform.forward;
        float wide = Mathf.Max(b.size.x, 1f), longer = Mathf.Max(b.size.z, 2f);
        for (int k = 0; k < 160; k++)
        {
            var at = deck + across * ((Next() - 0.5f) * wide) + along * ((Next() - 0.5f) * longer);
            at.y = h + 0.1f;
            Thrown(at, water * 0.8f + wind * (0.3f + 0.4f * Next()) + Vector3.up * (1.5f + 4f * Next()) + across * ((Next() - 0.5f) * 4f),
                0.8f + 1f * Next(), 0.2f + 0.6f * Next(), 0.55f + 0.3f * Next());
        }
        Wake.Splash(new Vector3(deck.x, h, deck.z), 0.6f + wide, 0.35f);
    }
}
