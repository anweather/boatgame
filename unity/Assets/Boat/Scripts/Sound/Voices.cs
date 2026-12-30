using System.Collections.Generic;
using UnityEngine;

// Every sound the game plays, kept in one place (B05) so the ears' meter (SoundMeter) can say how loud each is where the listener is: voices that go round, turned up and down each frame by whoever owns them, and one-shots from a shared pool; each placed in the world and falling off with distance unless it is the player's own, or by a fall of its own (a crew mate's voice, Net/NetVoice).
public sealed class Voice
{
    public string group;
    public AudioSource source;
    public bool weather, placed;
    public float near, far, position, loud = 1f, ownPitch = 1f, written = -1f;
    public System.Func<float, float> fall;
    public AllRound bed;
    public bool onThings, workedOut;
    public Vector2 from;
    public float topHz = 16000f;
}

public struct Shot
{
    public string group;
    public AudioClip clip;
    public float start, volume, pitch, near, far;
    public Vector3 at;
    public bool placed;
}

public static class Voices
{
    public const float Master = Settings.SoundDefault, Pan = 0.7071f;

    public static readonly List<Voice> Loops = new();
    public static readonly List<Shot> Shots = new();
    public static readonly List<EarPathPlayed> Paths = new();
    public static bool Tracking { get; set; }
    public static float Lift { get; private set; } = 1f;
    public static Vector3? Ear { get; set; }
    public static int Unheard { get; private set; }
    public static int GaveWay { get; private set; }

    static readonly Dictionary<AudioClip, float[]> data = new();
    static readonly Dictionary<long, AnimationCurve> curves = new();
    static AudioSource[] pool;
    static bool[] busy;
    static int[] matters;
    static Transform root;
    static int next, played;
    static Playing[] playing;
    static (Vector3 at, float near, float far)[] places;
    static readonly Dictionary<Voice, (LoopAsleep sleep, AudioClip clip)> asleep = new();
    static readonly Dictionary<AudioClip, HeldSamples> endless = new();

    public const int RealAtOnce = 80;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void RoomForAll()
    {
        if (!NewSounds.Ears) return;
        var set = AudioSettings.GetConfiguration();
        if (set.numRealVoices >= RealAtOnce) return;
        set.numRealVoices = RealAtOnce;
        if (!AudioSettings.Reset(set)) Debug.LogWarning($"Voices: the speakers would not take {RealAtOnce} voices; the quietest are left out by Unity");
    }

    static void MakePool()
    {
        if (pool != null && root != null) return;
        root = new GameObject("Sounds") { hideFlags = HideFlags.DontSave }.transform;
        pool = new AudioSource[40];
        playing = new Playing[pool.Length];
        places = new (Vector3 at, float near, float far)[pool.Length];
        busy = new bool[pool.Length];
        matters = new int[pool.Length];
        for (int i = 0; i < pool.Length; i++)
        {
            var go = new GameObject("Sound: one-shot") { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(root, false);
            pool[i] = go.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
            pool[i].dopplerLevel = 0f;
            if (NewSounds.Ears) Path(pool[i], null).shot = true;
        }
    }

    public static Voice Loop(string group, AudioClip clip, Transform parent, bool weather, float near = 0f, float far = 0f)
    {
        MakePool();
        var go = new GameObject("Sound: " + group) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(parent, false);
        var source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.volume = 0f;
        source.clip = clip;
        source.dopplerLevel = 0f;
        Place(source, near, far);
        var voice = new Voice { group = group, source = source, weather = weather, placed = far > 0f, near = near, far = far };
        if (NewSounds.Ears) Path(source, voice);
        if (clip != null) source.Play();
        Loops.Add(voice);
        return voice;
    }

    static bool OfTheBoat(string group) => group is "Hull" or "Creak" or "Sail";

    static EarPathPlayed Path(AudioSource source, Voice voice)
    {
        var path = source.gameObject.AddComponent<EarPathPlayed>();
        path.voice = voice;
        path.ofTheBoat = voice != null && OfTheBoat(voice.group);
        path.near = voice?.near ?? 0f;
        path.far = voice?.far ?? 0f;
        Paths.Add(path);
        return path;
    }

    public static void Placed(AudioSource source, float near, float far)
    {
        var path = Path(source, null);
        path.near = near;
        path.far = far;
        source.spatialBlend = 0f;
        if (EarsHeard.On) EarsHeard.Instance.Begins(path);
    }

    public static void Reaches(Voice voice, float near, float far)
    {
        voice.near = near;
        voice.far = far;
        if (!voice.source.TryGetComponent<EarPathPlayed>(out var path)) return;
        path.near = near;
        path.far = far;
    }

    public static void Given(Voice voice, AudioClip clip)
    {
        voice.source.clip = clip;
        if (voice.source.TryGetComponent<EarPathPlayed>(out var path)) path.Again();
        voice.source.Play();
    }

    const float LetsGoAfter = 120f;

    public static void Forget(Voice voice)
    {
        if (voice == null) return;
        Loops.Remove(voice);
        asleep.Remove(voice);
        bool itsOwn = LoopsHeld.Gave(voice);
        LoopsHeld.Leaves(voice);
        if (voice.source == null) return;
        Dropped(voice.source.clip, itsOwn);
        Object.Destroy(voice.source.gameObject);
    }

    public static void LetsClipGo(Voice voice)
    {
        var clip = voice.source.clip;
        voice.source.Stop();
        voice.source.clip = null;
        Dropped(clip, true);
    }

    static void Dropped(AudioClip clip, bool itsOwn)
    {
        if (clip is null || !(endless.Remove(clip) | itsOwn)) return;
        data.Remove(clip);
        if (clip != null) Object.Destroy(clip);
    }

    const float RingsOut = 4f;

    public static void LetGo(AudioClip clip)
    {
        if (clip == null) return;
        endless.Remove(clip);
        data.Remove(clip);
        Object.Destroy(clip, RingsOut);
    }

    static AudioSource Free(int matter)
    {
        for (int k = 0; k < pool.Length; k++) busy[k] = pool[k].isPlaying;
        int chosen = VoiceRoom.For(busy, matters, next, matter);
        if (chosen == VoiceRoom.None) return null;
        matters[chosen] = matter;
        next = (next + 1) % pool.Length;
        return pool[chosen];
    }

    public static void Echo(AudioClip clip, float volume, float pitch, EarWant want)
    {
        if (clip == null || volume <= 1e-4f || !NewSounds.Ears) return;
        MakePool();
        var s = Gives(volume, WhichPlays.Echoes);
        if (s == null) return;
        places[System.Array.IndexOf(pool, s)] = default;
        var path = s.GetComponent<EarPathPlayed>();
        s.Stop();
        path.echoed = true;
        path.echo = want;
        path.Again();
        path.Ask(want);
        s.spatialBlend = 0f;
        s.clip = clip;
        s.volume = Mathf.Clamp01(volume);
        s.pitch = Mathf.Clamp(pitch * Lift, 0.3f, 2.5f);
        s.Play();
    }

    static AudioSource Fitted(string group, Vector3? at, ref float volume, ref float pitch, float near, float far, int matter)
    {
        volume *= Truly.Share(group) * NeverTwice.Jig(group, played, 1);
        pitch *= NeverTwice.Jig(group, played++, 0);
        var s = Gives(volume * (at.HasValue && Ear.HasValue ? Fall(near, far, (at.Value - Ear.Value).magnitude) : 1f), WhichPlays.Matters(group, matter));
        if (s != null) places[System.Array.IndexOf(pool, s)] = (at ?? Vector3.zero, near, at.HasValue ? far : 0f);
        return s;
    }

    public static void Play(string group, AudioClip clip, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f, int matter = HeardHere.Usual, float late = 0f, float degreesWide = 0f)
    {
        if (clip == null || volume <= 1e-4f) return;
        MakePool();
        var s = NewSounds.Ears ? Fitted(group, at, ref volume, ref pitch, near, far, matter) : Free(matter);
        if (s == null) return;
        bool placed = at.HasValue;
        Place(s, near, placed ? far : 0f);
        if (placed) (s.transform.position, s.spatialBlend) = (at.Value, HeardFrom.Lean(degreesWide));
        s.clip = clip;
        s.volume = Mathf.Clamp01(volume);
        s.pitch = Mathf.Clamp(pitch * Lift, 0.3f, 2.5f);
        if (NewSounds.Ears) Started(s, group, clip, at, near, far, pitch, late);
        if (late > 0f) s.PlayDelayed(late);
        else s.Play();
        if (Tracking)
            Shots.Add(new Shot { group = group, clip = clip, start = GameClock.Time + late, volume = s.volume, pitch = s.pitch, near = near, far = far, at = placed ? at.Value : Vector3.zero, placed = placed });
    }

    static AudioSource Gives(float asks, int matter)
    {
        if (!WhichPlays.Starts(asks))
        {
            Unheard++;
            return null;
        }
        for (int i = 0; i < pool.Length; i++)
        {
            var c = pool[i];
            if (!c.isPlaying)
            {
                matters[i] = matter;
                return c;
            }
            var from = places[i];
            playing[i] = new Playing { loud = c.volume * (from.far > 0f && Ear.HasValue ? Fall(from.near, from.far, (from.at - Ear.Value).magnitude) : 1f), gone = c.time, lasts = c.clip.length, matters = matters[i] };
        }
        int gives = WhichPlays.GivesWay(playing, pool.Length, asks, matter);
        GaveWay++;
        if (gives < 0) return null;
        matters[gives] = matter;
        return pool[gives];
    }

    public static void Rested(float dt)
    {
        if (!Ear.HasValue) return;
        foreach (var v in Loops)
        {
            if (v.source == null) continue;
            if (v.source.clip == null)
            {
                if (LoopsHeld.Rests(v) && v.source.volume * Gain(v, Ear.Value) > WhichPlays.Wakes) LoopsHeld.Wakes(v);
                continue;
            }
            var clip = v.source.clip;
            if (!asleep.TryGetValue(v, out var held) || held.clip != clip) asleep[v] = held = (new LoopAsleep(), clip);
            var sleep = held.sleep;
            bool slept = sleep.Asleep;
            if (!sleep.Step(v.source.volume * Gain(v, Ear.Value), v.source.pitch, dt, clip.frequency, clip.samples, slept ? 0 : v.source.timeSamples))
            {
                if (sleep.Asleep && sleep.For > LetsGoAfter && LoopsHeld.LetsGo(v))
                {
                    v.source.clip = null;
                    Dropped(clip, true);
                }
                continue;
            }
            if (!slept) v.source.Pause();
            else if (!v.source.isPlaying)
            {
                if (!endless.ContainsKey(clip)) v.source.timeSamples = sleep.At;
                v.source.UnPause();
            }
        }
    }

    static void Started(AudioSource s, string group, AudioClip clip, Vector3? at, float near, float far, float pitch, float late)
    {
        var path = s.GetComponent<EarPathPlayed>();
        path.echoed = false;
        path.near = near;
        path.far = at.HasValue ? far : 0f;
        path.longer = path.longerWanted = path.round = path.roundWanted = 0f;
        path.ofTheBoat = OfTheBoat(group);
        path.bed = group == "Thunder" ? AllRound.Sky : AllRound.None;
        path.Again();
        if (EarsHeard.On) EarsHeard.Instance.Begins(path);
        if (at is { } from) EarsHeard.Called(group, clip, from, s.volume, pitch, late);
    }

    public static void Lifted(float lift)
    {
        Lift = lift;
        foreach (var v in Loops)
        {
            if (v.source == null) continue;
            float heard = v.source.pitch;
            LoopPitch.Lift(ref heard, ref v.written, ref v.ownPitch, lift);
            if (heard != v.source.pitch) v.source.pitch = heard;
            v.written = v.source.pitch;
        }
    }

    public static float Fall(float near, float far, float distance, float steep = 1f) => Farness.Fall(near, far, distance, steep);

    public static float Gain(Voice v, Vector3 ear)
    {
        if (!v.placed) return v.loud;
        float distance = (v.source.transform.position - ear).magnitude;
        return v.loud * (v.fall != null ? v.fall(distance) : Fall(v.near, v.far, distance));
    }

    public static void Endless(AudioClip clip, HeldSamples samples) => endless[clip] = samples;

    public static AudioClip Another(AudioClip clip, int seed) => Noise.Endless(clip.name, endless[clip], seed);

    public static float[] Data(AudioClip clip)
    {
        if (clip == null) return null;
        if (!data.TryGetValue(clip, out var d))
        {
            if (endless.TryGetValue(clip, out var packed)) d = packed.Unpacked();
            else
            {
                d = new float[clip.samples * clip.channels];
                clip.GetData(d, 0);
            }
            data[clip] = d;
        }
        return d;
    }

    public static void Changed(AudioClip clip) => data.Remove(clip);

    static void Place(AudioSource s, float near, float far)
    {
        if (far <= 0f)
        {
            s.spatialBlend = 0f;
            return;
        }
        if (NewSounds.Ears)
        {
            s.spatialBlend = 0f;
            return;
        }
        s.spatialBlend = 1f;
        s.rolloffMode = AudioRolloffMode.Custom;
        s.minDistance = Mathf.Max(near, 0.1f);
        s.maxDistance = far;
        s.spread = 30f;
        s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Curve(near, far));
    }

    public static AnimationCurve Curve(float near, float far, float steep = 1f)
    {
        long key = ((long)Mathf.RoundToInt(near * 100f) << 40) ^ ((long)Mathf.RoundToInt(far * 100f) << 12) ^ Mathf.RoundToInt(steep * 1000f);
        if (!curves.TryGetValue(key, out var curve))
        {
            var keys = new Keyframe[40];
            for (int i = 0; i < keys.Length; i++)
            {
                float x = Mathf.Pow(i / (keys.Length - 1f), 2f);
                keys[i] = new Keyframe(x, Fall(near, far, x * far, steep));
            }
            for (int i = 0; i < keys.Length; i++)
            {
                int a = Mathf.Max(i - 1, 0), b = Mathf.Min(i + 1, keys.Length - 1);
                float slope = (keys[b].value - keys[a].value) / Mathf.Max(keys[b].time - keys[a].time, 1e-6f);
                keys[i].inTangent = keys[i].outTangent = slope;
            }
            curve = new AnimationCurve(keys);
            curves[key] = curve;
        }
        return curve;
    }
}
