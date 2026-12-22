using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// Water in the air as clouds (B160): big soft clouds of spray torn off the crests that break in a gale (where the foam finds them, Breakers) and blown down the wind, and a tall plume with a drifting mist where a crest of the open sea meets a cliff or a rocky shore (SeaCliffs), when the sea's own height at the cliff's foot peaks; lit by the sun and the sky and by lightning (Boat/Spray's cloud look). For looks only: where a cloud starts is a fixed scatter (D2), and nothing here moves a boat.
public class SprayClouds : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Shader shader;
    [Tooltip("The wind strength at which breaking crests start to throw clouds of spray, and at which they throw the most.")]
    public float cloudsFrom = 3.5f, cloudsAll = 5.5f;
    [Tooltip("Crests looked at a frame at the most, and how far round the view (m).")]
    public int crestsLooked = 80;
    public float reach = 150f;
    [Tooltip("How hard a crest must break to throw a cloud (0 to 1, the foam's measure).")]
    public float breaksAtLeast = 0.15f;
    [Tooltip("How far round the view cliffs throw plumes (m), and the most cliff feet watched at once.")]
    public float cliffReach = 700f;
    public int feetWatched = 320;
    [Tooltip("A plume when the sea at a cliff's foot peaks this high over the sea's level, against its significant height.")]
    public float plumeFrom = 0.35f;
    [Tooltip("The least significant height that throws a plume at a cliff (m).")]
    public float plumeSea = 1.2f;

    public const float StillStep = 0.05f;
    public const int StillSteps = 60;
    public const float StillMoves = 1f;

    public static bool Still;

    ParticleSystem clouds, plumes;
    bool laid;
    double laidNow;
    Vector3 laidEye;
    Material material;
    uint scatter = 2891336453u;
    Vector3[] lookAt = new Vector3[128], lookFlow = new Vector3[128];
    float[] lookHeight = new float[128], lookBreaks = new float[128];
    float nextIslands;
    readonly List<IslandSeen> near = new();
    readonly Dictionary<Vector2, Shore> shores = new();
    readonly List<Shore> watched = new();
    Vector3[] footAt = new Vector3[0], footFlow = new Vector3[0];
    float[] footHeight = new float[0];
    readonly List<(Shore shore, int foot)> footOf = new();

    sealed class Shore
    {
        public Task<SeaCliff[]> finding;
        public SeaCliff[] feet;
        public float[] was;
        public bool[] rising;
        public double[] quietTill;
    }

    void OnEnable()
    {
        if (shader == null) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        material.EnableKeyword("_CLOUD");
        material.SetVector(NearFadeId, new Vector4(6f, 20f, 0f, 0f));
        clouds = Make("Spray clouds", 2500, 0.02f, 0.35f, AnimationCurve.Linear(0f, 0.55f, 1f, 1.9f), 0.35f);
        plumes = Make("Cliff plumes", 3000, 0.9f, 0.06f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 2.2f), 0f);
    }

    void OnDisable()
    {
        foreach (var ps in new[] { clouds, plumes })
            if (ps != null) Destroy(ps.gameObject);
        if (material != null) Destroy(material);
        clouds = plumes = null;
        shores.Clear();
        watched.Clear();
    }

    static readonly int NearFadeId = Shader.PropertyToID("_NearFade");

    ParticleSystem Make(string name, int most, float gravity, float slows, AnimationCurve grows, float streams)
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
        main.gravityModifier = gravity;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        var drag = ps.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = slows;
        drag.multiplyDragByParticleSize = false;
        drag.multiplyDragByParticleVelocity = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.55f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, grows);
        var draw = go.GetComponent<ParticleSystemRenderer>();
        draw.sharedMaterial = material;
        draw.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        draw.receiveShadows = false;
        draw.renderMode = streams > 0f ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
        draw.velocityScale = streams;
        draw.lengthScale = 1.6f;
        draw.sortMode = ParticleSystemSortMode.Distance;
        draw.maxParticleSize = 1.5f;
        ps.Play();
        return ps;
    }

    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    void Puff(ParticleSystem ps, Vector3 at, Vector3 velocity, float life, float size, float alpha)
    {
        ps.Emit(new ParticleSystem.EmitParams
        {
            position = at, velocity = velocity, startLifetime = life, startSize = size,
            rotation = Next() * 360f, startColor = new Color(1f, 1f, 1f, alpha),
        }, 1);
    }

    public static float Gale(float strength, float from, float all) => Mathf.Clamp01((strength - from) / Mathf.Max(all - from, 0.01f));

    void Update()
    {
        using var cost = Cost.Of("SprayClouds.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (clouds == null || sea == null || cam == null) return;
        var eye = cam.transform.position;
        var wind = sea.WindAt(eye);
        float strength = sea.weather.windStrength, hs = sea.Waves.SignificantHeight;
        if (Still)
        {
            if (!laid || System.Math.Abs(laidNow - GameClock.Now) > StillMoves || (laidEye - eye).sqrMagnitude > StillMoves * StillMoves) LayStill(sea, eye, wind, strength, hs);
            return;
        }
        if (laid)
        {
            laid = false;
            clouds.Play();
            plumes.Play();
        }
        float dt = GameClock.StepAtMost(0.05f);
        if (dt <= 0f) return;
        Crests(sea, eye, wind, strength, hs, dt);
        Cliffs(sea, eye, wind, hs);
    }

    public static uint StillScatter(double now, Vector3 eye)
    {
        unchecked
        {
            ulong h = 1469598103934665603UL;
            foreach (long part in new[] { System.BitConverter.DoubleToInt64Bits(now), (long)Mathf.RoundToInt(eye.x * 10f), (long)Mathf.RoundToInt(eye.y * 10f), (long)Mathf.RoundToInt(eye.z * 10f) })
                h = (h ^ (ulong)part) * 1099511628211UL;
            uint u = (uint)(h ^ (h >> 32));
            return u == 0u ? 2891336453u : u;
        }
    }

    public int Puffs => clouds != null ? clouds.particleCount : 0;

    public ParticleSystem.Particle[] Laid()
    {
        var all = new ParticleSystem.Particle[Puffs];
        if (clouds != null) clouds.GetParticles(all);
        return all;
    }

    public void LayStill(Sea sea, Vector3 eye, Vector3 wind, float strength, float hs)
    {
        laid = true;
        laidNow = GameClock.Now;
        laidEye = eye;
        clouds.Clear(true);
        plumes.Clear(true);
        scatter = StillScatter(System.Math.Round(laidNow), Vector3Int.RoundToInt(eye));
        for (int i = 0; i < StillSteps; i++)
        {
            Crests(sea, eye, wind, strength, hs, StillStep);
            clouds.Simulate(StillStep, true, false, false);
        }
        clouds.Pause(true);
        plumes.Pause(true);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SPRAY laid still at {0:0.000} s from ({1:0.00}, {2:0.00}, {3:0.00}): {4} puffs", laidNow, eye.x, eye.y, eye.z, clouds.particleCount));
    }

    void Crests(Sea sea, Vector3 eye, Vector3 wind, float strength, float hs, float dt)
    {
        float gale = Gale(strength * sea.Gust(eye), cloudsFrom, cloudsAll);
        int looks = Mathf.Min(Mathf.RoundToInt(crestsLooked * gale * dt * 60f), lookAt.Length);
        if (looks <= 0) return;
        for (int i = 0; i < looks; i++)
        {
            float a = Next() * Mathf.PI * 2f, r = Mathf.Lerp(10f, reach, Next());
            lookAt[i] = new Vector3(eye.x + Mathf.Cos(a) * r, 0f, eye.z + Mathf.Sin(a) * r);
        }
        sea.BreakingMany(lookAt, looks, lookBreaks);
        sea.SampleMany(lookAt, looks, lookHeight, lookFlow);
        for (int i = 0; i < looks; i++)
        {
            float breaks = lookBreaks[i];
            if (breaks < breaksAtLeast) continue;
            var at = lookAt[i];
            at.y = lookHeight[i] - sea.UndrawnHeight(at) + 0.4f;
            float big = Mathf.Clamp(hs, 1f, 9f) * (0.6f + 0.6f * breaks);
            int puffs = 2 + Mathf.RoundToInt(3f * breaks * gale * Next());
            for (int k = 0; k < puffs; k++)
                Puff(clouds, at + new Vector3((Next() - 0.5f) * big, Next() * 0.5f * big, (Next() - 0.5f) * big),
                    lookFlow[i] * 0.5f + wind * (0.55f + 0.35f * Next()) + Vector3.up * (1f + 2.5f * Next()),
                    3f + 3f * Next(), big * (0.7f + 0.7f * Next()), (0.28f + 0.2f * Next()) * (0.6f + 0.4f * breaks));
        }
    }

    void Cliffs(Sea sea, Vector3 eye, Vector3 wind, float hs)
    {
        if (GameClock.Reached(nextIslands))
        {
            nextIslands = GameClock.Next(2f);
            near.Clear();
            var isles = SeaFaces.Islands;
            if (isles.Here) IslandsSeen.Near(isles.Seed, new Vector2(eye.x, eye.z), cliffReach, near);
            watched.Clear();
            foreach (var p in near)
            {
                if (!shores.TryGetValue(p.centre, out var s))
                {
                    var plan = p;
                    shores[p.centre] = s = new Shore { finding = Task.Run(() => SeaCliffs.Of(plan)) };
                }
                watched.Add(s);
            }
        }
        if (hs < plumeSea) return;
        footOf.Clear();
        float reach2 = cliffReach * cliffReach;
        foreach (var s in watched)
        {
            if (s.feet == null)
            {
                if (s.finding == null || !s.finding.IsCompleted) continue;
                s.feet = s.finding.IsCompletedSuccessfully ? s.finding.Result : new SeaCliff[0];
                s.was = new float[s.feet.Length];
                s.rising = new bool[s.feet.Length];
                s.quietTill = new double[s.feet.Length];
                s.finding = null;
            }
            for (int i = 0; i < s.feet.Length && footOf.Count < feetWatched; i++)
            {
                var f = s.feet[i].at;
                float dx = f.x - eye.x, dz = f.y - eye.z;
                if (dx * dx + dz * dz < reach2) footOf.Add((s, i));
            }
        }
        int n = footOf.Count;
        if (n == 0) return;
        if (footAt.Length < n)
        {
            footAt = new Vector3[n];
            footFlow = new Vector3[n];
            footHeight = new float[n];
        }
        for (int i = 0; i < n; i++)
        {
            var f = footOf[i].shore.feet[footOf[i].foot].at;
            footAt[i] = new Vector3(f.x, 0f, f.y);
        }
        sea.SampleMany(footAt, n, footHeight, footFlow);
        double now = GameClock.TimeAsDouble;
        for (int i = 0; i < n; i++)
        {
            var (s, k) = footOf[i];
            float h = footHeight[i] - sea.level;
            bool rising = h > s.was[k];
            bool peaked = s.rising[k] && !rising;
            float top = s.was[k];
            s.was[k] = h;
            s.rising[k] = rising;
            if (!peaked || now < s.quietTill[k] || top < plumeFrom * hs) continue;
            s.quietTill[k] = now + 1.5;
            Plume(s.feet[k], new Vector3(footAt[i].x, sea.level + top, footAt[i].z), top, hs, wind);
        }
    }

    public static float PlumeHeight(float crest, float cliff) => Mathf.Min(10f + crest * 6f, cliff + crest * 2f + 10f);

    void Plume(SeaCliff foot, Vector3 at, float crest, float hs, Vector3 wind)
    {
        var face = new Vector3(foot.facing.x, 0f, foot.facing.y);
        var along = new Vector3(-face.z, 0f, face.x);
        float rise = PlumeHeight(crest, foot.high);
        float up = Mathf.Sqrt(2f * 9.81f * 0.9f * rise);
        float power = Mathf.Clamp01(crest / Mathf.Max(hs * 1.4f, 0.5f));
        int puffs = 14 + Mathf.RoundToInt(22f * power);
        for (int k = 0; k < puffs; k++)
            Puff(plumes, at + along * ((Next() - 0.5f) * 10f) + face * (Next() * 1.5f),
                Vector3.up * (up * (0.35f + 0.65f * Next())) + face * (1f + 4f * Next()) + along * ((Next() - 0.5f) * 3f) + wind * 0.2f,
                2.2f + 1.6f * Next(), 3f + 3f * Next() + 0.12f * rise, 0.3f + 0.2f * Next());
        int mist = 2 + Mathf.RoundToInt(4f * power);
        for (int k = 0; k < mist; k++)
            Puff(clouds, at + Vector3.up * (rise * (0.3f + 0.6f * Next())) + along * ((Next() - 0.5f) * 10f) + face * (2f + 3f * Next()),
                wind * (0.6f + 0.3f * Next()) + Vector3.up * (0.4f + 0.8f * Next()) + face * Next(),
                5f + 4f * Next(), 4f + 4f * Next() + 0.12f * rise, 0.12f + 0.1f * Next());
    }
}
