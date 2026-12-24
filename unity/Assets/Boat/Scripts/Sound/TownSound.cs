using System.Collections.Generic;
using UnityEngine;

// The sounds of a town laid in the world (-town-sound; without it nothing here runs), Unity's thin side: while a town has been handed over (TownHeard.Here) and the ears are near it, its plain file and clips are read from Resources/TownSound, and ten times a second TownHearing says what is heard, at most twelve, each given one of twelve sources with its own dulling behind walls and its share of a room's echo. The player's own steps on the town stay DeedSound's; its feet rows are the walk page's. Written without Unity at hand and not yet compiled.
public sealed class TownSound : MonoBehaviour
{
    public const string Folder = "TownSound/", Group = "Town";
    public const float Often = 0.1f, EasesIn = 0.12f, Within = 420f, DriesIn = 420f, Echoes = 1.1f, Lasts = 4096f;

    sealed class Slot
    {
        public Voice voice;
        public AudioLowPassFilter dulls;
        public string key;
        public float loud, cutoff, wet;
        public bool stroke;
        public Vector3 at;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<Slot> slots = new();
    readonly Dictionary<string, AudioClip[]> clips = new();
    readonly Dictionary<string, double> done = new();
    readonly HashSet<string> kept = new();
    readonly List<string> past = new();
    TownHeard of;
    TownSounds town;
    TownShape shape;
    float next, wet;
    bool lived;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!NewSounds.Town) return;
        var go = new GameObject("The town's sounds");
        DontDestroyOnLoad(go);
        go.AddComponent<TownSound>();
    }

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
        var middle = Middle();
        if (new Vector2(ear.x - middle.x, ear.z - middle.y).magnitude > Within)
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
        return of.canopies.Count > 0 ? sum / of.canopies.Count : sum;
    }

    void Wetted()
    {
        if (!theSky.Here) return;
        float rain = Mathf.Clamp01(theSky.WeatherHere.Rain * 2f);
        wet = rain > wet ? rain : Mathf.MoveTowards(wet, 0f, Often / DriesIn);
    }

    void Take(TownHeard here)
    {
        foreach (var s in slots) Voices.Forget(s.voice);
        slots.Clear();
        foreach (var each in clips.Values)
            foreach (var c in each) Destroy(c);
        clips.Clear();
        done.Clear();
        (of, town, shape) = (here, null, null);
        if (here == null) return;
        string text = here.list ?? Resources.Load<TextAsset>(Folder + here.town)?.text;
        if (text == null)
        {
            Debug.LogWarning($"TownSound: no {Folder}{here.town}; the town is silent");
            return;
        }
        var read = TownSounds.Read(text);
        if (lived) read.sounds.RemoveAll(s => TownOrLiving.BringsItself(s.clip));
        if (NewSounds.Ears)
        {
            Reads(here, read);
            return;
        }
        foreach (var s in read.sounds)
            if (s.walks == null && !clips.ContainsKey(s.clip) && !Cut(s.clip, read.clips[s.clip])) return;
        Laid(here, read);
    }

    void Reads(TownHeard here, TownSounds read)
    {
        var due = new HashSet<string>();
        foreach (var s in read.sounds) if (s.walks == null) due.Add(s.clip);
        bool wasLived = lived;
        foreach (string name in new List<string>(due))
        {
            var clip = read.clips[name];
            BankReader.Ask(Folder + System.IO.Path.GetFileNameWithoutExtension(clip.file), bank =>
            {
                if (bank == null || of != here || lived != wasLived) return;
                if (!clips.ContainsKey(name)) clips[name] = Cut(name, clip, bank.Unpacked(), bank.rate);
                due.Remove(name);
                if (due.Count == 0) Laid(here, read);
            }, true);
        }
    }

    void Laid(TownHeard here, TownSounds read)
    {
        (town, shape) = (read, ShapeOf(here));
        for (int i = 0; i < TownHearing.Most; i++)
        {
            var v = Voices.Loop(Group, null, transform, false, 1f, Lasts);
            v.fall = _ => 1f;
            v.workedOut = true;
            v.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
            slots.Add(new Slot { voice = v, dulls = v.source.gameObject.AddComponent<AudioLowPassFilter>() });
        }
    }

    bool Cut(string name, TownSounds.Clip clip)
    {
        string path = Folder + System.IO.Path.GetFileNameWithoutExtension(clip.file);
        var whole = Resources.Load<AudioClip>(path);
        if (whole == null || whole.channels != 1 || !RecordedSounds.Unpacked(whole))
        {
            Debug.LogWarning($"TownSound: no mono clip {path}; the town is silent");
            return false;
        }
        var data = new float[whole.samples];
        whole.GetData(data, 0);
        clips[name] = Cut(name, clip, data, whole.frequency);
        Resources.UnloadAsset(whole);
        return true;
    }

    static AudioClip[] Cut(string name, TownSounds.Clip clip, float[] data, int rate)
    {
        AudioClip Part(double from, double lasts)
        {
            int a = Mathf.Clamp((int)(from * rate), 0, data.Length - 1), n = Mathf.Clamp(Mathf.RoundToInt((float)lasts * rate), 1, data.Length - a);
            var part = new float[n];
            System.Array.Copy(data, a, part, 0, n);
            var made = AudioClip.Create("Town: " + name, n, 1, rate, false);
            made.SetData(part, 0);
            return made;
        }
        return clip.Loops ? new[] { Part(clip.loopFrom, clip.loopLong) } : System.Array.ConvertAll(clip.takes, t => Part(t[0], t[1]));
    }

    static double[] D(Vector3 v) => new double[] { v.x, v.y, v.z };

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

    void Hear(Vector3 ear)
    {
        using var cost = Cost.Of("TownSound.Hear");
        var now = new TownNow { clock = GameClock.World, hour = theSky.Here ? theSky.Hour : 12.0, wet = wet };
        var heard = TownHearing.Heard(town, shape, D(ear), now);
        kept.Clear();
        foreach (var h in heard) kept.Add(h.Key);
        foreach (var s in slots)
            if (s.key != null && !kept.Contains(s.key)) Let(s);
        foreach (var h in heard)
        {
            string key = h.Key;
            var slot = slots.Find(s => s.key == key);
            if (slot == null)
            {
                if (h.stroke && done.ContainsKey(key)) continue;
                slot = slots.Find(s => s.key == null && s.loud <= 1e-3f) ?? slots.Find(s => s.key == null);
                if (slot == null) continue;
                Voiced(slot, h, key, now.clock);
            }
            slot.loud = Loud(h);
            slot.cutoff = (float)TownHearing.Cutoff(h.dull);
            slot.wet = (float)h.wet;
            slot.at = of.corner + new Vector3((float)h.at[0], (float)h.at[1], (float)h.at[2]);
        }
        past.Clear();
        foreach (var kv in done)
            if (kv.Value < now.clock) past.Add(kv.Key);
        foreach (string key in past) done.Remove(key);
    }

    void Voiced(Slot slot, TownVoice h, string key, double clock)
    {
        var source = slot.voice.source;
        var clip = clips[h.clip][h.take];
        slot.key = key;
        slot.loud = Loud(h);
        slot.stroke = h.stroke;
        source.Stop();
        source.clip = clip;
        source.loop = !h.stroke;
        source.pitch = (float)h.pitch;
        source.transform.position = of.corner + new Vector3((float)h.at[0], (float)h.at[1], (float)h.at[2]);
        slot.dulls.cutoffFrequency = (float)TownHearing.Cutoff(h.dull);
        source.reverbZoneMix = (float)h.wet * Echoes;
        if (!h.stroke)
        {
            source.volume = 0f;
            source.timeSamples = (int)((clock + clip.length * TownHearing.Unit(town.seed, h.sound * TownHearing.Salted + h.spot, 0, 10)) % clip.length * clip.frequency) % clip.samples;
            source.Play();
            return;
        }
        done[key] = h.start + clip.length * 1.4;
        double late = clock - h.start;
        source.volume = late > 0.05 ? 0f : slot.loud;
        source.timeSamples = Mathf.Clamp((int)(late * h.pitch * clip.frequency), 0, clip.samples - 1);
        source.PlayDelayed((float)System.Math.Max(0.0, -late));
    }

    static float Loud(TownVoice h) => (float)h.loud * Truly.Share(Group);

    static void Let(Slot s)
    {
        s.key = null;
        s.loud = 0f;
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
