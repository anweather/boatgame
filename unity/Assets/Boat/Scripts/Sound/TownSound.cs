using System.Collections.Generic;
using UnityEngine;

// The sounds of a town laid in the world (-town-sound; without it nothing here runs), Unity's thin side: while a town has been handed over (TownHeard.Here) and the ears are near it, its plain file is read from Resources/TownSound and ten times a second TownHearing says what is heard, at most twelve, each given one of twelve sources with its own dulling behind walls and its share of a room's echo. A clip is asked for when it is first heard and let go again (TownBank), read and cut off the main thread and streamed from its packed samples. A town that knows its shape has its wind worked out where the ears are (WindByShape); one that knows its clouds, its daylight or its lift hands those on. The player's own steps stay DeedSound's; its feet rows are the walk page's.
public sealed class TownSound : MonoBehaviour, IRemembersTime
{
    public const string Folder = "TownSound/", Group = "Town", Calls = "Shout";
    public const float Often = 0.1f, EasesIn = 0.12f, Within = 420f, DriesIn = 420f, Echoes = 1.1f, Lasts = 4096f, StandsAgain = 0.5f, TurnsAgain = 0.03f, KnownFor = 2f, Streams = 1f, AnswersOver = 6f, LetsGoEvery = 5f;

    sealed class Slot
    {
        public Voice voice;
        public AudioLowPassFilter dulls;
        public AudioClip streamed;
        public string key;
        public float loud, cutoff, wet;
        public bool stroke;
        public Vector3 at;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<Slot> slots = new();
    readonly Dictionary<string, double> done = new();
    readonly Dictionary<HeldSamples, AudioClip> shorts = new();
    readonly HashSet<string> kept = new();
    readonly List<string> past = new();
    TownBank bank = new();
    TownHeard of;
    TownSounds town;
    TownShape shape;
    WindStood stood;
    double[] stoodAt, stoodFrom;
    float next, wet, nextLetGo, stoodSince;
    bool lived;
    int seeds;

    public double Megabytes => bank.Megabytes;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!NewSounds.Town) return;
        var go = new GameObject("The town's sounds");
        DontDestroyOnLoad(go);
        go.AddComponent<TownSound>();
    }

    void OnEnable()
    {
        AudioSettings.OnAudioConfigurationChanged += Lost;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now) => done.Clear();

    void OnDisable() => AudioSettings.OnAudioConfigurationChanged -= Lost;

    void Lost(bool byTheSpeakers) => Take(null);

    void Update()
    {
        using var cost = Cost.Of("TownSound.Update");
        var cam = Camera.main;
        if (cam == null) return;
        var here = TownHeard.Here;
        bool livedNow = NewSounds.Ears && here != null && TownOrLiving.At(here.corner, Within);
        if (here != of || livedNow != lived)
        {
            lived = livedNow;
            Take(here);
        }
        if (town == null) return;
        var ear = cam.transform.position - of.corner;
        Ease();
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(Often);
        Wetted();
        if (GameClock.Reached(nextLetGo))
        {
            nextLetGo = GameClock.Next(LetsGoEvery);
            bank.LetGo(GameClock.RealSeconds, Gone);
        }
        var middle = Middle();
        if (new Vector2(ear.x - middle.x, ear.z - middle.y).magnitude > (of.within > 0f ? of.within : Within))
        {
            foreach (var s in slots) Let(s);
            return;
        }
        Hear(ear);
    }

    Vector2 Middle()
    {
        var sum = Vector2.zero;
        foreach (var c in of.canopies) sum += new Vector2(c.x, c.z);
        return of.canopies.Count > 0 ? sum / of.canopies.Count : new Vector2(of.middle.x, of.middle.z);
    }

    void Wetted()
    {
        if (!theSky.Here) return;
        float rain = Mathf.Clamp01(theSky.WeatherHere.Rain * 2f);
        wet = rain > wet ? rain : Mathf.MoveTowards(wet, 0f, Often / DriesIn);
    }

    void Take(TownHeard here)
    {
        foreach (var s in slots)
        {
            Voices.Forget(s.voice);
            Ends(s);
        }
        slots.Clear();
        done.Clear();
        foreach (var clip in shorts.Values) Voices.LetGo(clip);
        shorts.Clear();
        bank = new TownBank();
        stoodAt = null;
        (of, town, shape) = (here, null, null);
        if (here == null) return;
        string text = here.list ?? Resources.Load<TextAsset>(Folder + here.town)?.text;
        if (text == null)
        {
            Debug.LogWarning($"TownSound: no {Folder}{here.town}; the town is silent");
            return;
        }
        town = TownSounds.Read(text);
        if (lived) town.sounds.RemoveAll(s => TownOrLiving.BringsItself(s.clip));
        shape = ShapeOf(here);
        for (int i = 0; i < TownHearing.Most; i++)
        {
            var v = Voices.Loop(Group, null, transform, false, 1f, Lasts);
            v.fall = _ => 1f;
            v.workedOut = true;
            v.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
            slots.Add(new Slot { voice = v, dulls = v.source.gameObject.AddComponent<AudioLowPassFilter>() });
        }
    }

    void Ask(string name)
    {
        var (asked, clip) = (bank, town.clips[name]);
        BankReader.Ask(Folder + System.IO.Path.GetFileNameWithoutExtension(clip.file), whole =>
        {
            if (whole != null && asked == bank) BankReader.Made(() => TownBank.Cut(clip, whole), parts => asked.Came(name, parts));
        }, true);
    }

    void Gone(HeldSamples part)
    {
        if (shorts.Remove(part, out var clip)) Voices.LetGo(clip);
    }

    static double[] D(Vector3 v) => new double[] { v.x, v.y, v.z };

    static Vector3 V(double[] v) => new((float)v[0], (float)v[1], (float)v[2]);

    public static TownShape ShapeOf(TownHeard here)
    {
        var s = new TownShape();
        foreach (var r in here.rooms)
        {
            double a = r.turn * System.Math.PI / 180.0;
            s.rooms.Add(new TownShape.Room(D(r.at), D(r.size), System.Math.Sin(a), System.Math.Cos(a), r.doors.ConvertAll(D).ToArray()));
        }
        foreach (var c in here.canopies) s.canopies.Add(new double[] { c.x, c.y, c.z, c.w });
        return s;
    }

    static bool Near(double[] a, double[] b, double by) => a != null && System.Math.Abs(a[0] - b[0]) + System.Math.Abs(a[1] - b[1]) + System.Math.Abs(a[2] - b[2]) < by;

    void Blows(double[] ear, ref TownNow now)
    {
        if (town.windByDay == null || of.reach == null) return;
        using var cost = Cost.Of("TownSound.Blows");
        double bearing = TownHearing.ShareAt(town.windFrom, now.hour) * System.Math.PI / 180.0;
        double[] from = { System.Math.Sin(bearing), 0.0, System.Math.Cos(bearing) };
        if (!Near(stoodAt, ear, StandsAgain) || !Near(stoodFrom, from, TurnsAgain) || GameClock.Time - stoodSince > KnownFor)
        {
            stood = WindByShape.At(ear, from, (at, way, most) => of.reach(of.corner + V(at), V(way), (float)most));
            (stoodAt, stoodFrom, stoodSince) = (ear, from, GameClock.Time);
        }
        double open = System.Math.Max(TownHearing.ShareAt(town.windByDay, now.hour), of.wind != null ? of.wind(of.corner + V(ear)) : 0f);
        (now.air, now.over, now.from) = (open * stood.speed * TownHearing.WindAt(now.clock), stood.over, from);
    }

    void Draws(Vector3 at, ref TownNow now)
    {
        if (of.draught == null) return;
        var air = of.draught(of.corner + at);
        now.air = air.magnitude;
        if (now.air > 1e-3) now.from = D(-air.normalized);
    }

    void Hear(Vector3 at)
    {
        using var cost = Cost.Of("TownSound.Hear");
        var ear = D(at);
        var now = new TownNow { clock = GameClock.World, hour = of.hour != null ? of.hour() : theSky.Here ? theSky.Hour : 12.0, wet = wet };
        if (of.grey != null) now.grey = of.grey(of.corner + at);
        if (of.lit != null) now.lit = of.lit();
        if (of.light?.Invoke() is { } light) now.light = D(light);
        if (of.gone?.Invoke() is { } gone) now.evening = gone;
        if (of.stirred != null) now.stirred = of.stirred();
        if (of.close != null) now.close = of.close(of.corner + at);
        of.listens?.Invoke(at);
        now.comes = of.comes;
        Blows(ear, ref now);
        Draws(at, ref now);
        var heard = TownHearing.Heard(town, shape, ear, now);
        kept.Clear();
        foreach (var h in heard) kept.Add(h.Key);
        foreach (var s in slots)
            if (s.key != null && !kept.Contains(s.key)) Let(s);
        foreach (var h in heard)
        {
            string key = h.Key;
            var parts = bank.Of(h.clip, GameClock.RealSeconds, Ask);
            var slot = slots.Find(s => s.key == key);
            if (slot == null)
            {
                if (parts == null || h.stroke && done.ContainsKey(key)) continue;
                slot = slots.Find(s => s.key == null && s.loud <= 1e-3f && !s.voice.source.isPlaying) ?? slots.Find(s => s.key == null);
                if (slot == null) continue;
                Voiced(slot, h, key, now.clock, parts[h.take]);
            }
            slot.loud = Loud(h);
            slot.cutoff = (float)TownHearing.Cutoff(h.dull);
            slot.wet = (float)h.wet;
            slot.at = of.corner + V(h.at);
        }
        past.Clear();
        foreach (var kv in done)
            if (kv.Value < now.clock) past.Add(kv.Key);
        foreach (string key in past) done.Remove(key);
    }

    AudioClip Short(string name, HeldSamples part)
    {
        if (shorts.TryGetValue(part, out var clip)) return clip;
        shorts[part] = clip = AudioClip.Create(name, part.Length, 1, part.rate, false);
        clip.SetData(part.Unpacked(), 0);
        return clip;
    }

    AudioClip Streamed(string name, HeldSamples part, bool goesRound)
    {
        if (goesRound && part.Seconds >= NeverTwice.Worth) return Noise.Endless(name, part, ++seeds);
        var take = new TakeRead(part);
        var clip = AudioClip.Create(name, part.Length, 1, part.rate, true, take.Read, take.From);
        Voices.Endless(clip, part);
        return clip;
    }

    void Voiced(Slot slot, TownVoice h, string key, double clock, HeldSamples part)
    {
        var source = slot.voice.source;
        source.Stop();
        Ends(slot);
        bool isShort = part.Seconds < Streams;
        var clip = isShort ? Short("Town: " + h.clip, part) : slot.streamed = Streamed("Town: " + h.clip, part, !h.stroke);
        slot.key = key;
        slot.loud = Loud(h);
        slot.stroke = h.stroke;
        source.clip = clip;
        source.loop = !h.stroke;
        source.pitch = (float)h.pitch;
        source.transform.position = of.corner + V(h.at);
        slot.dulls.cutoffFrequency = (float)TownHearing.Cutoff(h.dull);
        source.reverbZoneMix = (float)h.wet * Echoes;
        if (!h.stroke)
        {
            source.volume = 0f;
            source.Play();
            return;
        }
        done[key] = h.start + clip.length * 1.4;
        double late = clock - h.start;
        source.volume = late > 0.05 ? 0f : slot.loud;
        source.timeSamples = Mathf.Clamp((int)(late * h.pitch * clip.frequency), 0, clip.samples - 1);
        source.PlayDelayed((float)System.Math.Max(0.0, -late));
        var s = town.sounds[h.sound];
        if (late <= 0.05 && s.answered && isShort) EarsHeard.Called(Calls, clip, source.transform.position, Mathf.Min((float)s.level, AnswersOver * (float)h.loud) * Truly.Share(Group), (float)h.pitch, (float)System.Math.Max(0.0, -late));
    }

    static float Loud(TownVoice h) => (float)h.loud * Truly.Share(Group);

    static void Let(Slot s)
    {
        s.key = null;
        s.loud = 0f;
    }

    static void Ends(Slot s)
    {
        if (s.streamed == null) return;
        Voices.LetGo(s.streamed);
        s.streamed = null;
    }

    void Ease()
    {
        float k = 1f - Mathf.Exp(-GameClock.Step / EasesIn);
        foreach (var s in slots)
        {
            var source = s.voice.source;
            source.volume = Mathf.Lerp(source.volume, s.loud, k);
            if (s.key == null)
            {
                if (source.isPlaying && source.volume < 1e-3f) source.Stop();
                continue;
            }
            source.transform.position = Vector3.Lerp(source.transform.position, s.at, k);
            s.dulls.cutoffFrequency = Mathf.Lerp(s.dulls.cutoffFrequency, s.cutoff, k);
            source.reverbZoneMix = Mathf.Lerp(source.reverbZoneMix, s.wet * Echoes, k);
        }
    }
}
