using UnityEngine;

// What the sea sounds like where the view is: the wind in your ears (by how fast the air passes
// you: the wind's speed and your own together), the sea's wash (by how high it runs and how much of
// it is breaking), water along the hull you are on (by its speed), rain, the thump and hiss of a hull
// landing off a crest, and a motor's drone. Each is a loop of noise made from numbers here (no
// recordings, and the same every time: D2), turned up and down and pitched each frame.
//
// For the ear only, on each machine. A first pass: there to tell speed and weather by, not yet to
// be good sound.
public class SeaSound : MonoBehaviour
{
    [Range(0f, 1f)] public float volume = 0.7f;

    AudioSource wind, wash, hull, rain, motor, thump, creak;
    AudioClip landing;
    Vector3 eyeBefore;
    bool had;
    float lastLanding, lastStruck, moving;
    AudioLowPassFilter muffle;
    Boat[] boats = new Boat[0];
    float nextLook;

    const int Rate = 22050;

    void OnEnable()
    {
        wind = Voice("Wind", Loop("Wind", 6f, 11u, (ref Maker m) =>
        {
            // Air past the ear: noise through a band that wanders a little, as gusts do.
            float n = m.White();
            m.a += (n - m.a) * 0.12f;
            m.b += (m.a - m.b) * 0.02f;
            m.c += (m.White() - m.c) * 0.0004f;
            return (m.a - m.b) * (0.75f + m.c * 9f);
        }));
        wash = Voice("Sea", Loop("Sea", 8f, 23u, (ref Maker m) =>
        {
            // The sea's wash: deep noise that swells and falls as crests pass.
            m.a += (m.White() - m.a) * 0.035f;
            m.b += (m.a - m.b) * 0.05f;
            float swell = 0.6f + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f / 4f) * Mathf.Sin(m.t * Mathf.PI * 2f / 8f + 1f);
            return m.b * swell * 3f;
        }));
        hull = Voice("Hull", Loop("Hull", 5f, 37u, (ref Maker m) =>
        {
            // Water along a hull: a bright hiss with a gurgle under it.
            float n = m.White();
            m.a += (n - m.a) * 0.45f;
            m.b += (m.a - m.b) * 0.1f;
            m.c += (m.White() - m.c) * 0.004f;
            return (m.a - m.b) * 0.8f + m.c * 6f * (0.5f + 0.5f * Mathf.Sin(m.t * 31f));
        }));
        rain = Voice("Rain", Loop("Rain", 4f, 51u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.6f;
            m.b += (m.a - m.b) * 0.25f;
            return (m.a - m.b) * 1.4f;
        }));
        motor = Voice("Motor", Loop("Motor", 2f, 67u, (ref Maker m) =>
        {
            // A small two-stroke: a buzz at 60 beats a second, each beat a little different, and its hum.
            float beat = m.t * 60f % 1f;
            m.a += (m.White() - m.a) * 0.3f;
            float pop = Mathf.Exp(-beat * 9f) * (0.8f + 0.5f * m.a);
            return pop * Mathf.Sin(beat * 38f) * 0.8f + Mathf.Sin(m.t * Mathf.PI * 2f * 120f) * 0.12f;
        }));
        creak = Voice("Creak", Loop("Creak", 3.2f, 97u, (ref Maker m) =>
        {
            float groan = Mathf.Repeat(m.t, 1.6f) / 1.6f;
            float swell = Mathf.Sin(Mathf.Clamp01(groan / 0.55f) * Mathf.PI);
            float rate = 34f + 40f * groan + 5f * Mathf.Sin(m.t * 9f);
            m.c += rate / Rate;
            if (m.c >= 1f)
            {
                m.c -= 1f;
                m.a = 1f + 0.35f * m.White();
            }
            m.a *= 0.92f;
            m.b += (m.a - m.b) * 0.35f;
            return (m.a - m.b * 0.6f) * swell;
        }));
        thump = Voice("Landing", null);
        thump.loop = false;
        landing = Once("Landing", 0.9f, 83u, (ref Maker m) =>
        {
            // A hull landing: a deep knock, then the hiss of the water it threw falling back.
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
        foreach (var v in new[] { wind, wash, hull, rain, motor, thump, creak })
            if (v != null)
            {
                if (v.clip != null) Destroy(v.clip);
                Destroy(v.gameObject);
            }
        if (landing != null) Destroy(landing);
    }

    void Update()
    {
        using var cost = Cost.Of("SeaSound.Update");
        var sea = Sea.Instance;
        var cam = Camera.main;
        if (sea == null || cam == null || wind == null) return;
        float dt = Mathf.Max(GameClock.Step, 1e-4f);
        var eye = cam.transform.position;
        // Under water everything is heard dull and far off.
        bool under = Sailor.Mine != null && Sailor.Mine.Under > 0.05f;
        if (muffle == null)
        {
            var ear = FindFirstObjectByType<AudioListener>();
            if (ear != null) muffle = ear.gameObject.AddComponent<AudioLowPassFilter>();
        }
        if (muffle != null)
        {
            muffle.enabled = under;
            muffle.cutoffFrequency = 500f;
        }
        // How fast the view itself moves (smoothed: it steps with the physics).
        var went = had ? (eye - eyeBefore) / dt : Vector3.zero;
        eyeBefore = eye;
        had = true;
        went.y = 0f;
        moving = Mathf.Lerp(moving, Mathf.Min(went.magnitude, 40f), 1f - Mathf.Exp(-dt / 0.5f));
        var dir = went.sqrMagnitude > 0.01f ? went.normalized : Vector3.zero;
        var sky = Sky.Instance;
        float coming = sky != null && sky.GustWarning ? sky.GustComing : 0f;
        float air = (sea.WindAt(eye) - dir * moving).magnitude + 12f * coming * coming;

        // The wind: nothing in a calm, a roar in a gale; higher the harder it blows.
        Set(wind, Mathf.Pow(Mathf.Clamp01(air / 30f), 1.4f) * 1.1f, 0.6f + air / 28f, dt);
        // The sea: by its height and how much of it is breaking.
        float hs = sea.Waves.SignificantHeight, breaking = Mathf.Clamp01((sea.weather.windStrength - 1.5f) / 3.5f);
        Set(wash, Mathf.Clamp01(0.08f + hs * 0.09f + breaking * 0.45f), 0.8f + breaking * 0.35f, dt);
        // Rain, as Spray has it falling.
        float falling = sky != null ? Mathf.Max(Mathf.Clamp01((sky.Here.storm - 0.35f) * 2.5f), sky.Here.rainSheet) : 0f;
        Set(rain, falling * 0.6f, 1f, dt);

        // The boat nearest the view: its water, its landings, its motor.
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            boats = FindObjectsByType<Boat>(FindObjectsSortMode.None);
        }
        Boat near = null;
        float best = 60f * 60f;
        foreach (var b in boats)
        {
            if (b == null || b.LashedTo != null) continue;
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
                racing = near.Motor.InWater ? 0f : 1f; // out of the water the propeller races
            }
            // Striking the ground: the same knock, deeper and with no hiss of water after it.
            if (near.StruckAt > lastStruck)
            {
                lastStruck = near.StruckAt;
                thump.pitch = 0.55f;
                thump.PlayOneShot(landing, Mathf.Clamp01(near.StruckBy / 4f) * close * volume);
            }
            if (near.Slam > 0.8f && GameClock.Time - lastLanding > 0.35f)
            {
                lastLanding = GameClock.Time;
                thump.pitch = Mathf.Clamp(1.3f - near.Slam * 0.08f, 0.7f, 1.3f) * Mathf.Clamp(1.4f - near.design.length / 14f, 0.5f, 1.2f);
                thump.PlayOneShot(landing, Mathf.Clamp01(near.Slam / 4f) * close * volume);
            }
        }
        float strained = near != null && !near.MastBroken && near.Sail != null && near.Sail.area > 0f ? Mathf.InverseLerp(0.55f, 0.95f, near.MastStrain) : 0f;
        Set(creak, Mathf.Max(strained, coming) * 0.6f * close, 0.9f + 0.2f * Mathf.Max(strained, coming), dt);
        Set(hull, Mathf.Clamp01(through / 9f) * 0.8f * close, 0.7f + through / 14f, dt);
        Set(motor, (throttle > 0.02f ? 0.25f + 0.45f * throttle : 0f) * close, 0.55f + 0.6f * throttle + 0.02f * through + 0.35f * racing * throttle, dt);
    }

    // Toward a loudness and a pitch, quickly but without a click.
    void Set(AudioSource voice, float loud, float pitch, float dt)
    {
        float k = 1f - Mathf.Exp(-dt / 0.15f);
        voice.volume = Mathf.Lerp(voice.volume, Mathf.Clamp01(loud) * volume, k);
        voice.pitch = Mathf.Lerp(voice.pitch, Mathf.Clamp(pitch, 0.3f, 2.5f), k);
    }

    AudioSource Voice(string name, AudioClip clip)
    {
        var go = new GameObject("Sound: " + name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        var voice = go.AddComponent<AudioSource>();
        voice.spatialBlend = 0f;
        voice.playOnAwake = false;
        voice.loop = true;
        voice.volume = 0f;
        voice.clip = clip;
        if (clip != null) voice.Play();
        return voice;
    }

    // A maker's memory between one sample and the next: the time, three filters and its fixed scatter.
    struct Maker
    {
        public float t, a, b, c;
        public uint state;

        public float White()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state >> 8) / 8388608f - 1f;
        }
    }

    delegate float Sample(ref Maker m);

    // A sound that goes round: made a little longer than it is, and its end faded into its start.
    static AudioClip Loop(string name, float seconds, uint seed, Sample make)
    {
        int n = (int)(seconds * Rate), lap = Rate / 2;
        var made = Make(n + lap, seed, make);
        var data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float f = i < lap ? i / (float)lap : 1f;
            data[i] = made[i] * f + (i < lap ? made[n + i] * (1f - f) : 0f);
        }
        return Clip(name, data);
    }

    static AudioClip Once(string name, float seconds, uint seed, Sample make) => Clip(name, Make((int)(seconds * Rate), seed, make));

    static float[] Make(int n, uint seed, Sample make)
    {
        var data = new float[n];
        var m = new Maker { state = seed * 2654435761u + 1u };
        // (The filters run a moment first, so the sound doesn't start from nothing.)
        for (int i = -2000; i < n; i++)
        {
            m.t = Mathf.Max(i, 0) / (float)Rate;
            float v = make(ref m);
            if (i >= 0) data[i] = v;
        }
        float peak = 1e-6f;
        foreach (float v in data) peak = Mathf.Max(peak, Mathf.Abs(v));
        for (int i = 0; i < n; i++) data[i] *= 0.9f / peak;
        return data;
    }

    static AudioClip Clip(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.hideFlags = HideFlags.DontSave;
        clip.SetData(data, 0);
        return clip;
    }
}
