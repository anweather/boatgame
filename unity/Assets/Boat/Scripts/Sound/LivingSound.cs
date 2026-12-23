using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The living of a place made heard (-ears; without it nothing here is made or run), Unity's thin side: the nearest place that is laid (Living.Here) within reach of the ears; its clips cut from their banks (Resources/LivingSound), the shared ones and its own town's only; its two beds made on a worker; each stroke LivingHeard tells of played when its moment comes, its beds turned up and down where they stand, and its people's small talk begun (HumsHeard says it).
public sealed class LivingSound : MonoBehaviour
{
    public const float Looks = 0.1f, Within = 480f, Eases = 0.8f, LateAtMost = 0.35f, BedFar = 4096f;

    readonly LivingHeard heard = new();
    readonly List<LivedStroke> strokes = new(), waiting = new();
    readonly List<LivedBed> beds = new();
    readonly Dictionary<string, AudioClip[]> clips = new();
    readonly Dictionary<string, Voice> voices = new();
    readonly Dictionary<string, float> wants = new();
    readonly Dictionary<string, Task<float[]>> making = new();
    LivingClips list;
    ILivingPlace place;
    string town;
    float next;
    double upTo;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!NewSounds.Ears) return;
        var go = new GameObject("The living of places");
        DontDestroyOnLoad(go);
        go.AddComponent<LivingSound>();
    }

    void Start()
    {
        var text = Resources.Load<TextAsset>(LivingClips.Folder + LivingClips.File);
        var said = Resources.Load<TextAsset>(LivingClips.Folder + SpokenBits.MarksFile);
        var speech = Bank(SpokenBits.File);
        if (text == null || said == null || speech == null)
        {
            Debug.LogWarning("LivingSound: no banks in Resources/LivingSound; places are silent");
            enabled = false;
            return;
        }
        list = new LivingClips(text.text);
        SpokenBits.Here = new SpokenBits(said.text, speech);
    }

    static float[] Bank(string name)
    {
        var whole = Resources.Load<AudioClip>(LivingClips.Folder + name);
        if (whole == null || whole.channels != 1 || whole.frequency != Noise.Rate || !whole.LoadAudioData()) return null;
        var data = new float[whole.samples];
        whole.GetData(data, 0);
        Resources.UnloadAsset(whole);
        return data;
    }

    void Update()
    {
        using var cost = Cost.Of("LivingSound.Update");
        var cam = Camera.main;
        if (cam == null) return;
        var ear = cam.transform.position;
        double clock = GameClock.World;
        Due(clock);
        Ease();
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(Looks);
        var nearest = Nearest(ear);
        if (nearest != place) Take(nearest, clock);
        if (place == null) return;
        if (clock - upTo > 1.0 || clock < upTo) upTo = clock - Looks;
        heard.Between(place, ear, upTo, clock, strokes);
        upTo = clock;
        foreach (var s in strokes)
            if (clips.ContainsKey(s.clip)) waiting.Add(s);
        heard.Beds(place, ear, clock, beds);
        foreach (var b in beds) Turn(b);
        place.Speaks(ear, clock);
    }

    static ILivingPlace Nearest(Vector3 ear)
    {
        ILivingPlace best = null;
        float least = Within;
        foreach (var p in Living.Here)
        {
            float d = (p.Middle - ear).magnitude - p.Reach;
            if (d < least) (best, least) = (p, d);
        }
        return best;
    }

    void Take(ILivingPlace to, double clock)
    {
        place = to;
        upTo = clock - Looks;
        waiting.Clear();
        wants.Clear();
        if (to == null) return;
        if (town != to.Town) Forget();
        town = to.Town;
        if (clips.Count > 0) return;
        var banks = new Dictionary<string, float[]>();
        foreach (var c in list.all.Values)
        {
            if (c.bank != LivingClips.Common && c.bank != LivingClips.Beds && c.bank != town) continue;
            if (!banks.TryGetValue(c.bank, out var bank)) banks[c.bank] = bank = Bank(c.bank);
            if (bank == null) continue;
            clips[c.name] = System.Array.ConvertAll(c.takes, t => Noise.Clip("Living: " + c.name, LivingClips.Cut(bank, t)));
        }
        var lines = to.Murmurs(LivingBeds.LinesFor(to.People));
        int seed = to.Seed;
        var floor = Samples("floor-talk");
        var tools = new List<(LivingRow, float[][])>();
        foreach (var r in LivingBeds.Tools(town))
            if (Samples(r.clip) is { Length: > 0 } takes) tools.Add((r, takes));
        clips["callw"] = System.Array.ConvertAll(LivingBeds.Calls(true, seed), c => Noise.Clip("Living: call", c));
        clips["callm"] = System.Array.ConvertAll(LivingBeds.Calls(false, seed), c => Noise.Clip("Living: call", c));
        making[LivingHeard.TalkBed] = Task.Run(() => LivingBeds.Talk(lines, floor?[0], seed));
        making[LivingHeard.WorkBed] = Task.Run(() => LivingBeds.Work(tools, seed));
    }

    float[][] Samples(string name) => clips.TryGetValue(name, out var c) ? System.Array.ConvertAll(c, one =>
    {
        var data = new float[one.samples];
        one.GetData(data, 0);
        return data;
    }) : null;

    void Forget()
    {
        foreach (var v in voices.Values) Voices.Forget(v);
        voices.Clear();
        making.Clear();
        foreach (var each in clips.Values)
            foreach (var c in each) Destroy(c);
        clips.Clear();
    }

    void OnDestroy() => Forget();

    void Due(double clock)
    {
        for (int i = waiting.Count - 1; i >= 0; i--)
        {
            var s = waiting[i];
            if (s.when > clock) continue;
            waiting.RemoveAt(i);
            if (clock - s.when > LateAtMost || !clips.TryGetValue(s.clip, out var takes) || takes.Length == 0) continue;
            Voices.Play(s.group, takes[s.take % takes.Length], s.at, s.loud, s.pitch, s.near, s.far);
        }
    }

    void Turn(LivedBed b)
    {
        if (!voices.TryGetValue(b.clip, out var v))
        {
            if (b.loud < 1e-3f) return;
            AudioClip clip = null;
            if (making.TryGetValue(b.clip, out var made))
            {
                if (!made.IsCompletedSuccessfully) return;
                clip = Noise.Clip("Living: " + b.clip, made.Result);
            }
            else if (clips.TryGetValue(b.clip, out var takes) && takes.Length > 0) clip = takes[0];
            if (clip == null) return;
            v = Voices.Loop("Living: beds", clip, transform, false, 1f, BedFar);
            v.fall = _ => 1f;
            v.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
            v.source.spread = b.clip is LivingHeard.Crickets or LivingHeard.DawnBirds ? 180f : 70f;
            v.source.transform.position = b.at;
            voices[b.clip] = v;
        }
        wants[b.clip] = b.loud;
        v.source.transform.position = Vector3.Lerp(v.source.transform.position, b.at, 0.15f);
    }

    void Ease()
    {
        float k = 1f - Mathf.Exp(-GameClock.Step / Eases);
        foreach (var kv in voices) kv.Value.source.volume = Mathf.Lerp(kv.Value.source.volume, wants.TryGetValue(kv.Key, out float loud) ? loud : 0f, k);
    }
}
