using UnityEngine;

// Under the water (a dive: Sailor.Under), what there is to see where there is nothing: the water's own
// colour all round (brighter up toward the surface, dark below, darker and bluer the deeper you go, the red and green taken first, #1505: there is no
// bed to draw out in the deep), the sun's shafts slanting down, your own breath going up as bubbles,
// a burst of them where you went under, and specks adrift in the water, so you can tell you are moving.
// The haze is the water's colour down here, so anything real (a hull from below, the bed near a
// shore, fish) fades into the same water with distance. The sea's shader draws its own underside.
//
// For the eye only. Where each bubble and speck starts is a fixed scatter (no dice, D2).
public class Underwater : MonoBehaviour, IEyeInWater
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public Shader shader, specks;
    [Tooltip("The water's colour level with the eye, in full daylight just under the surface.")]
    public Color water = new(0.012f, 0.13f, 0.32f);
    [Tooltip("How far down the light falls to a third (m).")]
    public float lightFalls = 10f;
    [Tooltip("How far you can see through the water (m), about.")]
    public float seeFor = 22f;

    public static readonly Vector3 FallsByColour = new(0.45f, 1.2f, 3f);
    public const float GlowFalls = 2.5f;

    Material material, speckMaterial;
    GameObject ball;
    ParticleSystem bubbles, drift, bits;
    ParticleSystem.Particle[] afloat = new ParticleSystem.Particle[CurrentFelt.BitsMost];
    float breathIn, was;
    uint scatter = 3141592653u;

    static readonly int UnderId = Shader.PropertyToID("_SeaUnder"), ColorId = Shader.PropertyToID("_UnderColor"), SunId = Shader.PropertyToID("_UnderSun"), GlowId = Shader.PropertyToID("_UnderGlow"), TealId = Shader.PropertyToID("_UnderTeal"),
        ClearId = Shader.PropertyToID("_UnderClear"), BedId = Shader.PropertyToID("_UnderBed"), LineId = Shader.PropertyToID("_UnderLine"), LineBendId = Shader.PropertyToID("_UnderLineBend"), SurgeId = Shader.PropertyToID("_UnderSurge");

    readonly Vector4[] ways = new Vector4[SeaWaves.MaxDrawn], phases = new Vector4[SeaWaves.MaxDrawn], seams = new Vector4[SeaWaves.MaxDrawn], surge = new Vector4[UnderSurge.Kept];
    readonly Vector3[] upward = { Vector3.up };
    readonly Color[] skyLight = new Color[1];

    public static Underwater Instance { get; private set; }

    [System.NonSerialized] public bool veiled;

    public bool Showing { get; private set; }

    public Color Level { get; private set; }

    public float Density => UnderwaterClear.Shown > 0f ? UnderwaterClear.Thickens : 1.2f / Mathf.Max(seeFor, 1f);

    public float Fades => UnderwaterClear.Shown > 0f ? UnderwaterClear.Fades : 0f;

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        Instance = this;
        FarFaces.Water = this;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Under water";
        ball.hideFlags = HideFlags.DontSave;
        Destroy(ball.GetComponent<Collider>());
        var r = ball.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        ball.transform.localScale = Vector3.one * 60f;
        ball.SetActive(false);
        if (specks != null)
        {
            speckMaterial = new Material(specks) { hideFlags = HideFlags.DontSave };
            bubbles = Make("Bubbles", 400, -0.35f);
            drift = Make("Specks adrift", 300, 0f);
            bits = Make("Foam a current carries", CurrentFelt.BitsMost, 0f);
        }
    }

    void OnDisable()
    {
        Above();
        if (Instance == this) Instance = null;
        if (ReferenceEquals(FarFaces.Water, this)) FarFaces.Water = null;
        if (ball != null) Destroy(ball);
        foreach (var ps in new[] { bubbles, drift, bits })
            if (ps != null) Destroy(ps.gameObject);
        if (material != null) Destroy(material);
        if (speckMaterial != null) Destroy(speckMaterial);
    }

    ParticleSystem Make(string name, int most, float gravity)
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
        var draw = go.GetComponent<ParticleSystemRenderer>();
        draw.sharedMaterial = speckMaterial;
        draw.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        draw.receiveShadows = false;
        return ps;
    }

    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    void Speck(ParticleSystem ps, Vector3 at, Vector3 velocity, float life, float size, float alpha)
    {
        ps.Emit(new ParticleSystem.EmitParams { position = at, velocity = velocity, startLifetime = life, startSize = size, startColor = new Color(0.85f, 0.95f, 1f, alpha) }, 1);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Underwater.LateUpdate");
        var sailor = SeaFaces.Mine;
        var cam = Camera.main;
        carried = SeaFaces.Gone(sailor) || cam == null || !OwnEyes(cam.transform.position, sailor) ? Vector3.zero : sailor.CarriedBy;
        CarriedFoam(cam);
        if (UnderwaterClear.Shown > 0f)
        {
            Clear(cam);
            return;
        }
        float under = cam == null || SeaFaces.DrawsFromBehind(cam) ? 0f : UnderFor(cam.transform.position, sailor);
        if (under <= 0.05f || cam == null)
        {
            Above();
            was = 0f;
            return;
        }
        float dt = GameClock.StepAtMost(0.05f);
        var eye = cam.transform;

        var light = RenderSettings.ambientLight.maxColorComponent > 0.001f ? RenderSettings.ambientLight : Color.gray;
        float day = Mathf.Clamp(light.maxColorComponent * 2.2f, 0.06f, 1f), dim = Mathf.Exp(-under / lightFalls);
        Shader.SetGlobalFloat(TealId, UnderTeal.Strength);
        var level = Deepened(UnderTeal.Tinted(water), under, lightFalls) * day;
        Showing = true;
        Level = level;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = level;
        ball.SetActive(true);
        ball.transform.position = eye.position;
        var sun = theSky.Here && theSky.InScene.sun != null ? -theSky.InScene.sun.transform.forward : Vector3.up;
        float through = theSky.Here ? Mathf.Clamp01(theSky.SunThroughHere * 1.2f - 0.2f) : 1f;
        float shafts = Mathf.Clamp01(sun.y * 3f) * through * Mathf.Exp(-under / (lightFalls * 1.6f));
        Shader.SetGlobalFloat(UnderId, 1f);
        Shader.SetGlobalVector(ColorId, new Vector4(level.r, level.g, level.b, under));
        Shader.SetGlobalVector(SunId, new Vector4(sun.x, sun.y, sun.z, shafts));
        Shader.SetGlobalFloat(GlowId, (0.35f + 0.65f * through) * Mathf.Exp(-under / (lightFalls * GlowFalls)));

        Adrift(eye, under, dim, dt);
    }

    Vector3 carried;

    void CarriedFoam(Camera cam)
    {
        if (bits == null) return;
        var sea = SeaInScene.Handed;
        int wanted = cam != null && sea.Here ? CurrentFelt.Bits(carried) : 0, now = bits.particleCount;
        if (wanted == 0 && now == 0) return;
        for (int i = 0; i < Mathf.Min(wanted - now, 2); i++)
            Speck(bits, CurrentFelt.BitAt(cam.transform.position, cam.transform.forward, carried, Next(), Next()), CurrentFelt.Speck(carried), CurrentFelt.BitsLast * (0.6f + 0.4f * Next()), 0.03f + 0.05f * Next(), 0.75f);
        now = bits.GetParticles(afloat);
        for (int i = 0; i < now; i++)
        {
            var at = afloat[i].position;
            afloat[i].position = new Vector3(at.x, sea.HeightAt(at) + 0.01f, at.z);
        }
        bits.SetParticles(afloat, now);
    }

    void Adrift(Transform eye, float under, float dim, float dt)
    {
        if (bubbles == null) return;
        if (was <= 0.05f)
            for (int i = 0; i < 46; i++)
                Speck(bubbles, eye.position + new Vector3(Next() - 0.5f, Next() * 0.9f - 0.2f, Next() - 0.5f) * 1.3f,
                    new Vector3(Next() - 0.5f, -0.6f * Next(), Next() - 0.5f) * 0.8f, Mathf.Min(0.8f + under / 0.5f, 2.5f) * (0.6f + 0.6f * Next()), 0.012f + 0.03f * Next(), 0.6f);
        was = under;
        breathIn -= dt;
        if (breathIn <= 0f)
        {
            breathIn = 2.2f + 1.6f * Next();
            int n = 3 + (int)(Next() * 5f);
            for (int i = 0; i < n; i++)
                Speck(bubbles, eye.position + eye.forward * 0.4f - eye.up * 0.16f + new Vector3(Next() - 0.5f, Next() - 0.5f, Next() - 0.5f) * 0.1f,
                    eye.forward * 0.3f + new Vector3(Next() - 0.5f, 0.6f, Next() - 0.5f) * 0.3f, Mathf.Clamp(under / 0.45f, 0.4f, 7f), 0.01f + 0.02f * Next(), 0.7f);
        }
        float teal = UnderTeal.Share;
        Streaked(teal);
        int rising = Mathf.RoundToInt(UnderTeal.RisingBubbles * teal) - bubbles.particleCount;
        for (int i = 0; i < Mathf.Min(rising, 2); i++)
            Speck(bubbles, eye.position + new Vector3(Next() - 0.5f, -0.4f - 0.6f * Next(), Next() - 0.5f) * 3f + eye.forward * (1.2f + 2f * Next()),
                new Vector3(Next() - 0.5f, 0.4f, Next() - 0.5f) * 0.3f, 5f + 4f * Next(), UnderTeal.BubbleLeast + UnderTeal.BubbleSpread * Next(), 0.6f);
        int short_ = Mathf.RoundToInt(Mathf.Lerp(160, UnderTeal.Specks, teal)) - drift.particleCount;
        for (int i = 0; i < Mathf.Min(short_, 12); i++)
            Speck(drift, eye.position + new Vector3(Next() - 0.5f, Next() - 0.5f, Next() - 0.5f) * 16f + eye.forward * 3f - CurrentFelt.Speck(carried) * 2f,
                CurrentFelt.Speck(carried) + new Vector3(Next() - 0.5f, Next() - 0.5f, Next() - 0.5f) * 0.06f, 4f + 5f * Next(), 0.012f + 0.02f * Next(), Mathf.Lerp(0.22f, UnderTeal.SpeckAlpha, teal) * dim + 0.05f);
    }

    public static (UnderwaterClear.Water water, UnderwaterClear.Line line) LineFor(Camera cam)
    {
        var sea = SeaInScene.Handed;
        var eye = cam.transform.position;
        float over = sea.HeightAt(eye);
        if (UnderwaterClear.FarFromTheLine(over - eye.y)) return UnderwaterClear.Still(over, eye.y);
        var water = UnderwaterClear.Round(off =>
        {
            var at = eye + new Vector3(off.x, 0f, off.y);
            return sea.HeightAt(at) + (sea.InScene != null ? DrawnMore(sea.InScene, at) : 0f);
        }, eye.y);
        var turned = cam.transform;
        return (water, UnderwaterClear.Seen(water, turned.forward, turned.right, turned.up, Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), cam.aspect));
    }

    static float DrawnMore(Sea sea, Vector3 at)
    {
        var islands = SeaFaces.Islands;
        var bed = islands.Here ? islands.BedAt(new Vector2(at.x, at.z)) : default;
        var surf = sea.Waves.SurfNow(sea.level);
        var world = new Unity.Mathematics.float2(at.x, at.z);
        float undrawn = sea.UndrawnHeight(at);
        if (!bed.present || !surf.on) return -undrawn;
        float open = Surf.Height0(surf.hs, sea.Rough(at)), more = -undrawn * Surf.OpenSeaHere(bed, world, surf.level, open, surf.toward);
        if (!WashTongues.On(bed, world, surf)) return more;
        float stands = sea.HeightAt(at) - sea.level - SeaHeightSources.HeightAt(at, GameClock.World);
        return more + WashTongues.More(bed, world, Surf.Height0Here(bed, world, open, surf.toward), surf, stands);
    }

    void Clear(Camera cam)
    {
        var sea = SeaInScene.Handed;
        if (cam == null || !sea.Here || SeaFaces.DrawsFromBehind(cam))
        {
            Above();
            was = 0f;
            return;
        }
        var (water, line) = LineFor(cam);
        if (line.side == UnderwaterClear.Over)
        {
            Above();
            was = 0f;
            return;
        }
        var eye = cam.transform.position;
        float under = Mathf.Max(water.depth, 0f);
        var islands = SeaFaces.Islands;
        var bed = UnderwaterClear.Bed(off =>
        {
            var at = new Vector2(eye.x + off.x, eye.z + off.y);
            return islands.Here ? sea.Level - islands.BedAt(at).At(new Unity.Mathematics.float2(at.x, at.y)).x : UnderwaterClear.OpenBed;
        });
        var sun = theSky.Here && theSky.InScene.sun != null ? -theSky.InScene.sun.transform.forward : Vector3.up;
        float through = UnderwaterClear.SunThrough(theSky.Here ? theSky.SunThroughHere : 1f, sun.y);
        Shader.SetGlobalVector(ClearId, new Vector4(UnderwaterClear.Shown, under, through, 0f));
        Shader.SetGlobalVector(BedId, new Vector4(bed.x, bed.y, bed.z, 0f));
        Shader.SetGlobalVector(LineId, new Vector4(water.here, water.slope.x, water.slope.y, UnderwaterClear.Lens));
        Shader.SetGlobalVector(LineBendId, new Vector4(water.bend.x, water.bend.y, water.bend.z, UnderwaterClear.BendWider));
        Surged(sea, eye, bed.x);
        Shader.SetGlobalFloat(UnderId, line.side == UnderwaterClear.Under ? 1f : 2f);
        if (line.side == UnderwaterClear.Cut)
        {
            Dry(cam);
            was = under;
            return;
        }
        RenderSettings.ambientProbe.Evaluate(upward, skyLight);
        Level = UnderwaterClear.Level(skyLight[0], theSky.Here && theSky.InScene.sun != null ? theSky.InScene.sun.color.linear * theSky.InScene.sun.intensity : Color.black, sun.y, through, under, bed.x).gamma;
        Showing = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = veiled ? Color.black : Level;
        ball.SetActive(!veiled);
        ball.transform.position = eye;
        Adrift(cam.transform, under, Mathf.Exp(-under / (lightFalls * GlowFalls)), GameClock.StepAtMost(0.05f));
    }

    void Surged(ISea sea, Vector3 eye, float bed)
    {
        var drawn = sea.InScene;
        if (drawn == null) return;
        SeaPublished.Waves(drawn.Waves, ways, phases, seams);
        UnderSurge.Pick(ways, phases, drawn.Waves.drawn, new Vector2((float)(eye.x - drawn.Origin.x), (float)(eye.z - drawn.Origin.z)), bed, surge);
        Shader.SetGlobalVectorArray(SurgeId, surge);
    }

    void Streaked(float teal)
    {
        var draw = drift.GetComponent<ParticleSystemRenderer>();
        var mode = teal > 0f || CurrentFelt.Share(carried) > 0f ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
        if (draw.renderMode != mode) draw.renderMode = mode;
        if (mode == ParticleSystemRenderMode.Billboard) return;
        draw.velocityScale = 0f;
        draw.lengthScale = teal > 0f ? UnderTeal.StreakLength : Mathf.Lerp(1f, CurrentFelt.StreakLength, CurrentFelt.Share(carried));
    }

    public const float OwnEyesWithin = 2.5f;

    public static Color Deepened(Color water, float under, float falls) => new(
        water.r * Mathf.Exp(-under / (falls * FallsByColour.x)),
        water.g * Mathf.Exp(-under / (falls * UnderTeal.Falls(FallsByColour.y, 1))),
        water.b * Mathf.Exp(-under / (falls * FallsByColour.z)), 1f);

    public static float UnderFor(Vector3 eye, ISwimmer sailor)
    {
        if (OwnEyes(eye, sailor)) return sailor.Under;
        var sea = SeaInScene.Handed.InScene;
        return sea != null ? Mathf.Max(0f, sea.HeightAt(eye) - eye.y) : 0f;
    }

    static bool OwnEyes(Vector3 eye, ISwimmer sailor) => !SeaFaces.Gone(sailor) && sailor.isActiveAndEnabled && (eye - sailor.transform.position).sqrMagnitude < OwnEyesWithin * OwnEyesWithin;

    public static bool DryAboard(Vector3 eye, ISwimmer sailor) => OwnEyes(eye, sailor) && sailor.Aboard && sailor.Under <= 0f;

    void Above()
    {
        Shader.SetGlobalFloat(UnderId, 0f);
        Dry(Camera.main);
    }

    void Dry(Camera cam)
    {
        if (ball != null && ball.activeSelf) ball.SetActive(false);
        if (Showing)
        {
            Showing = false;
            if (cam != null) cam.clearFlags = CameraClearFlags.Skybox;
            if (bubbles != null) bubbles.Clear();
            if (drift != null) drift.Clear();
        }
    }
}
