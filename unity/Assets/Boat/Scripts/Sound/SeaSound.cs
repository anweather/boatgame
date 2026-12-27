using UnityEngine;

// What the sea sounds like where the view is: the wind in your ears (by how fast the air passes you: the wind's speed and your own together; flying, B317, only a soft wind rising with the flight's speed, where the eye's own speed at 60 m/s had it at its top, its pitch doubled), the sea's wash (by how high it runs and how much of it is breaking), water along the hull you are on (by its speed), rain, the thump and hiss of a hull landing off a crest, a motor's drone, a strained mast's creak and a whirlpool's roar, heard before its pull is felt and from where it lies (B162, Whirlpool.Heard, HeardFrom) (the wind and the rain dulled inside a hut as under water, Muffle, B234); each a loop of noise made from numbers (Sound/Noise), turned up and down and pitched each frame. It puts the dulling under water (UnderEar) on the listener and then says it found the ears (EarFound), where the ears' meter puts itself after it (Measure/SoundMeter, R22).
public class SeaSound : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Range(0f, 1f)] public float volume = 0.7f;

    public const float WindFloor = SeaRecipes.WindFloor, WindTop = SeaRecipes.WindTop, WashFloor = SeaRecipes.WashFloor, AshoreShare = SeaRecipes.AshoreShare;
    const float SquallHeard = 14f;
    public const float FlyingFloor = SeaRecipes.FlyingFloor, FlyingTop = SeaRecipes.FlyingTop, RoarTop = SeaRecipes.RoarTop;

    Voice wind, wash, hull, rain, rainHeavy, motor, creak, roar, past;
    AudioClip landing;
    Vector3 eyeBefore;
    bool had, byEar;
    float lastLanding, lastStruck, moving;
    UnderEar ear;
    System.Collections.Generic.List<Boat> boats = new();
    float nextLook;
    AudioLowPassFilter windDulled, rainDulled, heavyDulled;

    public static float Sheltered { get; private set; }

    public static event System.Action<AudioListener> EarFound;

    void OnEnable()
    {
        byEar = NewSounds.Ears;
        had = false;
        if (byEar)
        {
            Eared();
            return;
        }
        wind = Voices.Loop("Wind", RecordedSounds.Loop(RecordedParts.Wind, SeaRecipes.WindPlayed), transform, true);
        wash = Voices.Loop("Sea", RecordedSounds.Loop(RecordedParts.Sea, SeaRecipes.SeaPlayed), transform, true);
        hull = Voices.Loop("Hull", Noise.Loop(SeaRecipes.HullPlayed), transform, true);
        rain = Voices.Loop("Rain", RecordedSounds.Loop(RecordedParts.RainLight, SeaRecipes.RainPlayed), transform, true);
        rainHeavy = SeaRecipes.TwoRains ? Voices.Loop("Rain", RecordedSounds.Loop(RecordedParts.RainHeavy, SeaRecipes.Rain2), transform, true) : null;
        motor = Voices.Loop("Motor", Noise.Loop(SeaRecipes.Motor), transform, false);
        creak = Voices.Loop("Creak", Noise.Loop(SeaRecipes.CreakPlayed), transform, false);
        roar = Voices.Loop("Whirlpool", Noise.Loop(SeaRecipes.Whirlpool), transform, true, HeardFrom.FullWithin, HeardFrom.Gone);
        past = Voices.Loop("Hull", Noise.Loop(SeaRecipes.HullPlayed), transform, true, HeardFrom.FullWithin, HeardFrom.Gone);
        landing = Noise.Once(SeaRecipes.Landing);
    }

    void Eared()
    {
        if (!TryGetComponent(out SeaByEarSound _)) gameObject.AddComponent<SeaByEarSound>();
        rain = Voices.Loop("Rain", null, transform, true);
        rainHeavy = Voices.Loop("Rain", null, transform, true);
        rain.bed = rainHeavy.bed = AllRound.Rain;
        motor = Voices.Loop("Motor", null, transform, false);
        roar = Voices.Loop("Whirlpool", null, transform, true);
        past = Voices.Loop("Hull", null, transform, true);
        LoopsHeld.Into(rain, RecordedParts.RainLight, RecordedParts.Folder, 21);
        LoopsHeld.Into(rainHeavy, RecordedParts.RainHeavy, RecordedParts.Folder, 22);
        LoopsHeld.Into(motor, SeaRecipes.Motor, 23);
        LoopsHeld.Into(roar, SeaRecipes.Whirlpool, 24);
        LoopsHeld.Into(past, SeaRecipes.HullPlayed, 25);
    }

    void OnDisable()
    {
        foreach (var v in new[] { wind, wash, hull, rain, rainHeavy, motor, creak, roar, past })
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
        if (sea == null || cam == null || rain == null) return;
        float dt = Mathf.Max(GameClock.Step, 1e-4f);
        var eye = cam.transform.position;
        if (ear == null)
        {
            var listener = FindFirstObjectByType<AudioListener>();
            if (listener != null)
            {
                if (NewSounds.Ears && listener.GetComponent<EarsHeard>() == null) listener.gameObject.AddComponent<EarsHeard>();
                ear = listener.GetComponent<UnderEar>();
                if (ear == null) ear = listener.gameObject.AddComponent<UnderEar>();
                if (NewSounds.Ears && listener.GetComponent<EarCeiling>() == null) listener.gameObject.AddComponent<EarCeiling>();
                EarFound?.Invoke(listener);
            }
        }
        var went = had ? (eye - eyeBefore) / dt : Vector3.zero;
        eyeBefore = eye;
        Voices.Ear = eye;
        had = true;
        went.y = 0f;
        moving = Mathf.Lerp(moving, Mathf.Min(went.magnitude, 40f), 1f - Mathf.Exp(-dt / 0.5f));
        var dir = went.sqrMagnitude > 0.01f ? went.normalized : Vector3.zero;
        var sky = theSky.InScene;
        float coming = sky != null && sky.GustWarning ? sky.GustComing : 0f;
        float gust = sea.Gust(SeaRecipes.GustHeardAt(eye, WindGusts.Drift(sea.seed)));
        float air = (sea.weather.Wind * gust - dir * moving).magnitude + 12f * coming * coming + (Sky.SquallWarns && sky != null ? SquallHeard * SquallSigns.Heard(GameClock.World, sky.FirstBreezeNow.Told) : 0f);

        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            boats = Every<Boat>.All;
        }
        var village = Village.Instance;
        float indoors = !NewSounds.Ears && village != null && village.Indoors(eye) ? 1f : 0f;
        Sheltered = Mathf.Lerp(Sheltered, indoors, 1f - Mathf.Exp(-dt / 0.4f));
        float shelter = Muffle.Gain(Sheltered);
        Dull(ref windDulled, wind);
        Dull(ref rainDulled, rain);
        if (rainHeavy != null) Dull(ref heavyDulled, rainHeavy);
        var me = Sailor.Mine;
        if (me != null && me.Flying)
        {
            float rush = Flight.Wind(me.FlightSpeed);
            Set(wind, (FlyingFloor + rush * FlyingTop) * shelter, 0.55f + 0.5f * rush, dt);
        }
        else if (WingHeld.Aloft)
        {
            float past = WingHeld.Mine.wing.fast;
            Set(wind, SeaRecipes.WindLoud(past * 1.5f) * (1f - 0.55f * WingHeld.Mine.Within) * Sounds.Stirring, SeaRecipes.WindPitch(past * 1.5f) * (1f - 0.25f * WingHeld.Mine.Within), dt);
        }
        else Set(wind, SeaRecipes.WindLoud(air) * shelter * HumsHeard.Room * Sounds.Stirring, RecordedParts.Pitch(SeaRecipes.WindPitch(air)), dt);
        EarsHeard.Air = air * Sounds.Stirring;
        float hs = sea.Waves.SignificantHeight, breaking = SeaRecipes.Breaking(sea.weather.windStrength);
        var isles = Islands.Instance;
        float deep = isles != null ? sea.level - isles.HeightAt(new Vector2(eye.x, eye.z)) : 100f;
        float ashore = SeaRecipes.Ashore(deep);
        Set(wash, SeaRecipes.WashLoud(hs, breaking, ashore) * SeaRecipes.GustShare(gust) * HumsHeard.Room, RecordedParts.Pitch(SeaRecipes.WashPitch(breaking)), dt);
        float heard = sea.whirlpools.Heard(new Vector2(eye.x, eye.z), GameClock.World, out var roaring);
        if (heard > 0f) (roar.source.transform.position, roar.source.spatialBlend) = HeardFrom.Round(eye, new Vector3(roaring.x, sea.level, roaring.y), Whirlpool.Core);
        Set(roar, heard * RoarTop, 0.75f + 0.3f * heard, dt);
        var carried = me != null ? me.CarriedBy : Vector3.zero;
        (past.source.transform.position, past.source.spatialBlend) = (CurrentFelt.From(eye, carried), 1f);
        Set(past, CurrentFelt.Loud(carried), 0.7f + 0.3f * CurrentFelt.Share(carried), dt);
        float falling = sky != null ? Mathf.Max(sky.Here.Rain, sky.Here.rainSheet) : 0f;
        Set(rain, SeaRecipes.RainLightLoud(falling) * SeaRecipes.GustShare(gust) * shelter, 1f, dt);
        if (rainHeavy != null) Set(rainHeavy, SeaRecipes.RainHeavyLoud(falling) * SeaRecipes.GustShare(gust) * shelter, 1f, dt);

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
            if (!byEar && near.Afloat.StruckAt > lastStruck)
            {
                lastStruck = near.Afloat.StruckAt;
                Voices.Play("Landing", landing, null, Mathf.Clamp01(near.Afloat.StruckBy / 4f) * close * volume * 0.8f, 0.55f);
                Debug.Log($"SEA thump heard: {near.name} struck at {near.Afloat.StruckBy:0.00} m/s{(near.remote ? ", run by another machine" : "")}");
            }
            if (!byEar && near.Afloat.Slam > 0.8f && GameClock.Time - lastLanding > 0.35f)
            {
                lastLanding = GameClock.Time;
                float pitch = Mathf.Clamp(1.3f - near.Afloat.Slam * 0.08f, 0.7f, 1.3f) * Mathf.Clamp(1.4f - near.design.length / 14f, 0.5f, 1.2f);
                Voices.Play("Landing", landing, null, Mathf.Clamp01(near.Afloat.Slam / 4f) * close * volume * 0.6f, pitch);
            }
        }
        float strained = near != null && !near.Rig.MastBroken && near.Sail != null && near.Sail.area > 0f ? StrainSign.MastCreak(near.Rig.MastStrain) : 0f;
        Set(creak, Mathf.Max(strained, coming) * 0.5f * close, 0.9f + 0.2f * Mathf.Max(strained, coming), dt);
        Set(hull, SeaRecipes.HullLoud(through) * close, SeaRecipes.HullPitch(through), dt);
        Set(motor, (throttle > 0.02f ? 0.25f + 0.45f * throttle : 0f) * close, 0.55f + 0.6f * throttle + 0.02f * through + 0.35f * racing * throttle, dt);
        if (NewSounds.Ears) Voices.Rested(dt);
    }

    void Dull(ref AudioLowPassFilter filter, Voice voice)
    {
        if (voice == null || NewSounds.Ears) return;
        if (filter == null) filter = voice.source.gameObject.AddComponent<AudioLowPassFilter>();
        filter.enabled = Sheltered > 0.01f;
        filter.cutoffFrequency = Muffle.Cutoff(Sheltered);
    }

    void Set(Voice voice, float loud, float pitch, float dt)
    {
        if (voice == null) return;
        float k = 1f - Mathf.Exp(-dt / 0.15f);
        voice.source.volume = Mathf.Lerp(voice.source.volume, Mathf.Clamp01(loud) * volume * Truly.LoopShare(voice.group), k);
        float heard = voice.source.pitch;
        LoopPitch.Ease(ref heard, ref voice.written, ref voice.ownPitch, pitch, dt, Voices.Lift);
        voice.source.pitch = heard;
        voice.written = voice.source.pitch;
    }
}
