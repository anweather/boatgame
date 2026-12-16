using UnityEngine;

// What the sea sounds like where the view is: the wind in your ears (by how fast the air passes you: the wind's speed and your own together; flying, B317, only a soft wind rising with the flight's speed, where the eye's own speed at 60 m/s had it at its top, its pitch doubled), the sea's wash (by how high it runs and how much of it is breaking), water along the hull you are on (by its speed), rain, the thump and hiss of a hull landing off a crest, a motor's drone, a strained mast's creak and a whirlpool's roar, heard before its pull is felt (B162, Whirlpool.Heard) (the wind and the rain dulled inside a hut as under water, Muffle, B234); each a loop of noise made from numbers (Sound/Noise), turned up and down and pitched each frame. It puts the dulling under water (UnderEar) on the listener and then says it found the ears (EarFound), where the ears' meter puts itself after it (Measure/SoundMeter, R22).
public class SeaSound : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Range(0f, 1f)] public float volume = 0.7f;

    public const float WindFloor = 0.2f, WindTop = 0.95f, WashFloor = 0.4f, AshoreShare = 0.25f;
    public const float FlyingFloor = 0.06f, FlyingTop = 0.3f, RoarTop = 0.85f;

    Voice wind, wash, hull, rain, motor, creak, roar;
    AudioClip landing;
    Vector3 eyeBefore;
    bool had;
    float lastLanding, lastStruck, moving;
    UnderEar ear;
    System.Collections.Generic.List<Boat> boats = new();
    float nextLook;
    AudioLowPassFilter windDulled, rainDulled;

    public static float Sheltered { get; private set; }

    public static event System.Action<AudioListener> EarFound;

    void OnEnable()
    {
        wind = Voices.Loop("Wind", Noise.Loop("Wind", 6f, 11u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.12f;
            m.b += (m.a - m.b) * 0.02f;
            m.c += (m.White() - m.c) * 0.0004f;
            return (m.a - m.b) * (0.75f + m.c * 9f);
        }), transform, true);
        wash = Voices.Loop("Sea", Noise.Loop("Sea", 8f, 23u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.035f;
            m.b += (m.a - m.b) * 0.05f;
            float swell = 0.6f + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f / 4f) * Mathf.Sin(m.t * Mathf.PI * 2f / 8f + 1f);
            return m.b * swell * 3f;
        }), transform, true);
        hull = Voices.Loop("Hull", Noise.Loop("Hull", 5f, 37u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.45f;
            m.b += (m.a - m.b) * 0.1f;
            m.c += (m.White() - m.c) * 0.004f;
            return (m.a - m.b) * 0.8f + m.c * 6f * (0.5f + 0.5f * Mathf.Sin(m.t * 31f));
        }), transform, true);
        rain = Voices.Loop("Rain", Noise.Loop("Rain", 4f, 51u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.6f;
            m.b += (m.a - m.b) * 0.25f;
            return (m.a - m.b) * 1.4f;
        }), transform, true);
        motor = Voices.Loop("Motor", Noise.Loop("Motor", 2f, 67u, (ref Maker m) =>
        {
            float beat = m.t * 60f % 1f;
            m.a += (m.White() - m.a) * 0.3f;
            float pop = Mathf.Exp(-beat * 9f) * (0.8f + 0.5f * m.a);
            return pop * Mathf.Sin(beat * 38f) * 0.8f + Mathf.Sin(m.t * Mathf.PI * 2f * 120f) * 0.12f;
        }), transform, false);
        creak = Voices.Loop("Creak", Noise.Loop("Creak", 3.2f, 97u, (ref Maker m) =>
        {
            float groan = Mathf.Repeat(m.t, 1.6f) / 1.6f;
            float swell = Mathf.Sin(Mathf.Clamp01(groan / 0.55f) * Mathf.PI);
            float rate = 34f + 40f * groan + 5f * Mathf.Sin(m.t * 9f);
            m.c += rate / Noise.Rate;
            if (m.c >= 1f)
            {
                m.c -= 1f;
                m.a = 1f + 0.35f * m.White();
            }
            m.a *= 0.92f;
            m.b += (m.a - m.b) * 0.35f;
            return (m.a - m.b * 0.6f) * swell;
        }), transform, false);
        roar = Voices.Loop("Whirlpool", Noise.Loop("Whirlpool", 7f, 113u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.02f;
            m.b += (m.a - m.b) * 0.03f;
            m.c += (m.White() - m.c) * 0.0006f;
            float churn = 0.7f + 0.3f * Mathf.Sin(m.t * Mathf.PI * 2f / 3.5f) * Mathf.Sin(m.t * Mathf.PI * 2f / 7f + 0.6f);
            float gulp = Mathf.Repeat(m.t * 1.7f + m.c * 40f, 1f);
            float gurgle = Mathf.Sin(gulp * Mathf.PI * 2f * (90f + 160f * gulp)) * Mathf.Exp(-gulp * 14f) * 0.25f;
            return m.b * 5f * churn + gurgle;
        }), transform, true);
        landing = Noise.Once("Landing", 0.9f, 83u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.5f;
            m.b += (m.a - m.b) * 0.08f;
            float knock = Mathf.Sin(m.t * Mathf.PI * 2f * (70f - 40f * m.t)) * Mathf.Exp(-m.t / 0.07f);
            float hiss = (m.a - m.b) * (1f - Mathf.Exp(-m.t / 0.02f)) * Mathf.Exp(-m.t / 0.3f);
            return knock * 0.9f + hiss * 0.8f + m.b * Mathf.Exp(-m.t / 0.12f) * 2f;
        });
        had = false;
    }

    void OnDisable()
    {
        foreach (var v in new[] { wind, wash, hull, rain, motor, creak, roar })
            if (v != null)
            {
                if (v.source != null && v.source.clip != null) Destroy(v.source.clip);
                Voices.Forget(v);
            }
        if (landing != null) Destroy(landing);
    }

    void Update()
    {
        using var cost = Cost.Of("SeaSound.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || wind == null) return;
        float dt = Mathf.Max(GameClock.Step, 1e-4f);
        var eye = cam.transform.position;
        if (ear == null)
        {
            var listener = FindFirstObjectByType<AudioListener>();
            if (listener != null)
            {
                ear = listener.GetComponent<UnderEar>();
                if (ear == null) ear = listener.gameObject.AddComponent<UnderEar>();
                EarFound?.Invoke(listener);
            }
        }
        var went = had ? (eye - eyeBefore) / dt : Vector3.zero;
        eyeBefore = eye;
        had = true;
        went.y = 0f;
        moving = Mathf.Lerp(moving, Mathf.Min(went.magnitude, 40f), 1f - Mathf.Exp(-dt / 0.5f));
        var dir = went.sqrMagnitude > 0.01f ? went.normalized : Vector3.zero;
        var sky = theSky.InScene;
        float coming = sky != null && sky.GustWarning ? sky.GustComing : 0f;
        float air = (sea.WindAt(eye) - dir * moving).magnitude + 12f * coming * coming;

        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            boats = Every<Boat>.All;
        }
        var village = Village.Instance;
        float indoors = village != null && village.Indoors(eye) ? 1f : 0f;
        Sheltered = Mathf.Lerp(Sheltered, indoors, 1f - Mathf.Exp(-dt / 0.4f));
        float shelter = Muffle.Gain(Sheltered);
        Dull(ref windDulled, wind);
        Dull(ref rainDulled, rain);
        var me = Sailor.Mine;
        if (me != null && me.Flying)
        {
            float rush = Flight.Wind(me.FlightSpeed);
            Set(wind, (FlyingFloor + rush * FlyingTop) * shelter, 0.55f + 0.5f * rush, dt);
        }
        else Set(wind, (WindFloor + Mathf.Pow(Mathf.Clamp01(air / 30f), 1.4f) * WindTop) * shelter, 0.6f + air / 28f, dt);
        float hs = sea.Waves.SignificantHeight, breaking = Mathf.Clamp01((sea.weather.windStrength - 1.5f) / 3.5f);
        var isles = Islands.Instance;
        float deep = isles != null ? sea.level - isles.HeightAt(new Vector2(eye.x, eye.z)) : 100f;
        float ashore = Mathf.Lerp(AshoreShare, 1f, Mathf.InverseLerp(0.3f, 2.5f, deep));
        Set(wash, Mathf.Clamp01(WashFloor + hs * 0.07f + breaking * 0.3f) * ashore, 0.8f + breaking * 0.35f, dt);
        float heard = sea.whirlpools.Heard(new Vector2(eye.x, eye.z), GameClock.World);
        Set(roar, heard * RoarTop, 0.75f + 0.3f * heard, dt);
        float falling = sky != null ? Mathf.Max(sky.Here.Rain, sky.Here.rainSheet) : 0f;
        Set(rain, falling * 0.65f * shelter, 1f, dt);

        Boat near = null;
        float best = 60f * 60f;
        foreach (var b in boats)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            float d = (b.transform.position - eye).sqrMagnitude;
            if (d < best) { best = d; near = b; }
        }
        float close = near != null ? Mathf.Clamp01(1.2f - Mathf.Sqrt(best) / 50f) : 0f;
        float through = 0f, throttle = 0f, racing = 0f;
        if (near != null)
        {
            var v = near.Body.linearVelocity - near.Hull.WaterVelocity;
            v.y = 0f;
            through = near.Hull.Submerged > 0.001f ? v.magnitude : 0f;
            if (near.Motor != null && near.Motor.push > 0f)
            {
                throttle = Mathf.Abs(near.Motor.throttle);
                racing = near.Motor.InWater ? 0f : 1f;
            }
            if (near.Afloat.StruckAt > lastStruck)
            {
                lastStruck = near.Afloat.StruckAt;
                Voices.Play("Landing", landing, null, Mathf.Clamp01(near.Afloat.StruckBy / 4f) * close * volume * 0.8f, 0.55f);
            }
            if (near.Afloat.Slam > 0.8f && GameClock.Time - lastLanding > 0.35f)
            {
                lastLanding = GameClock.Time;
                float pitch = Mathf.Clamp(1.3f - near.Afloat.Slam * 0.08f, 0.7f, 1.3f) * Mathf.Clamp(1.4f - near.design.length / 14f, 0.5f, 1.2f);
                Voices.Play("Landing", landing, null, Mathf.Clamp01(near.Afloat.Slam / 4f) * close * volume * 0.6f, pitch);
            }
        }
        float strained = near != null && !near.Rig.MastBroken && near.Sail != null && near.Sail.area > 0f ? Mathf.InverseLerp(0.55f, 0.95f, near.Rig.MastStrain) : 0f;
        Set(creak, Mathf.Max(strained, coming) * 0.5f * close, 0.9f + 0.2f * Mathf.Max(strained, coming), dt);
        Set(hull, Mathf.Clamp01(through / 9f) * 0.6f * close, 0.7f + through / 14f, dt);
        Set(motor, (throttle > 0.02f ? 0.25f + 0.45f * throttle : 0f) * close, 0.55f + 0.6f * throttle + 0.02f * through + 0.35f * racing * throttle, dt);
    }

    void Dull(ref AudioLowPassFilter filter, Voice voice)
    {
        if (filter == null) filter = voice.source.gameObject.AddComponent<AudioLowPassFilter>();
        filter.enabled = Sheltered > 0.01f;
        filter.cutoffFrequency = Muffle.Cutoff(Sheltered);
    }

    void Set(Voice voice, float loud, float pitch, float dt)
    {
        float k = 1f - Mathf.Exp(-dt / 0.15f);
        voice.source.volume = Mathf.Lerp(voice.source.volume, Mathf.Clamp01(loud) * volume, k);
        float heard = voice.source.pitch;
        LoopPitch.Ease(ref heard, ref voice.written, ref voice.ownPitch, pitch, dt, Voices.Lift);
        voice.source.pitch = heard;
        voice.written = voice.source.pitch;
    }
}
