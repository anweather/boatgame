using UnityEngine;

// Water in the air as clouds (B160): big soft clouds of spray torn off the crests that break in a gale (where the foam finds them, Breakers) and blown down the wind, and a tall plume with a drifting mist where a crest of the open sea meets a cliff or a rocky shore (SeaCliffs), when the sea's own height at the cliff's foot peaks; lit by the sun and the sky and by lightning (Boat/Spray's cloud look). For looks only: where a cloud starts is a fixed scatter (D2), and nothing here moves a boat.
public class SprayClouds : MonoBehaviour, ISprayDrawn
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
    readonly SprayCloudsThrown thrown = new();
    float nextIslands;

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
        thrown.Forget();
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

    void ISprayDrawn.Emit(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation)
    {
        (system == SprayCloudsThrown.Plumes ? plumes : clouds).Emit(new ParticleSystem.EmitParams
        {
            position = at, velocity = velocity, startLifetime = life, startSize = size,
            rotation = rotation, startColor = new Color(1f, 1f, 1f, alpha),
        }, 1);
    }

    void Tune()
    {
        thrown.cloudsFrom = cloudsFrom;
        thrown.cloudsAll = cloudsAll;
        bool low = Settings.LowDetail;
        thrown.crestsLooked = low ? crestsLooked / 2 : crestsLooked;
        thrown.reach = reach;
        thrown.breaksAtLeast = breaksAtLeast;
        thrown.cliffReach = StandIns.To(cliffReach, low);
        thrown.feetWatched = low ? feetWatched / 4 : feetWatched;
        thrown.plumeFrom = plumeFrom;
        thrown.plumeSea = plumeSea;
    }

    public static float Gale(float strength, float from, float all) => SprayCloudsThrown.Gale(strength, from, all);

    void Update()
    {
        using var cost = Cost.Of("SprayClouds.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (clouds == null || sea == null || cam == null) return;
        Tune();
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
        thrown.Crests(sea, this, eye, wind, strength, hs, dt);
        if (GameClock.Reached(nextIslands))
        {
            nextIslands = GameClock.Next(2f);
            var isles = SeaFaces.Islands;
            thrown.Watch(isles.Here, isles.Here ? isles.Seed : 0, eye);
        }
        thrown.Cliffs(sea, this, sea.level, eye, wind, hs, GameClock.TimeAsDouble);
    }

    public static uint StillScatter(double now, Vector3 eye) => SprayScatter.StillScatter(now, eye);

    public static void FromTheStart(ParticleSystem puffs, uint scatter)
    {
        puffs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        puffs.useAutoRandomSeed = false;
        puffs.randomSeed = scatter;
        puffs.Play(true);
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
        uint scatter = StillScatter(System.Math.Round(laidNow), Vector3Int.RoundToInt(eye));
        FromTheStart(clouds, scatter);
        FromTheStart(plumes, scatter);
        Tune();
        thrown.scatter = new SprayScatter(scatter);
        for (int i = 0; i < StillSteps; i++)
        {
            thrown.Crests(sea, this, eye, wind, strength, hs, StillStep);
            clouds.Simulate(StillStep, true, false, false);
        }
        clouds.Pause(true);
        plumes.Pause(true);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SPRAY laid still at {0:0.000} s from ({1:0.00}, {2:0.00}, {3:0.00}): {4} puffs", laidNow, eye.x, eye.y, eye.z, clouds.particleCount));
    }

    public static float PlumeHeight(float crest, float cliff) => SprayCloudsThrown.PlumeHeight(crest, cliff);
}
