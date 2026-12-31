using System.Collections.Generic;
using UnityEngine;

// The living of a place made heard (-ears; without it nothing here is made or run), Unity's thin side: the nearest place that is laid (Living.Here) within reach of the ears; its banks (Resources/LivingSound), the shared ones and its own town's only, read in the background and kept packed; its two beds made on a worker; each stroke LivingHeard tells of played when its moment comes, its beds turned up and down where they stand, and its people's small talk begun (HumsHeard says it).
public sealed class LivingSound : MonoBehaviour
{
    public const float Looks = 0.1f, Within = 480f, Eases = 0.8f, LateAtMost = 0.35f, BedFar = 4096f;
    public const string Beds = "Living: beds";

    readonly LivingHeard heard = new();
    readonly List<LivedStroke> strokes = new(), waiting = new();
    readonly List<LivedBed> beds = new();
    readonly Dictionary<string, HeldSamples> banks = new();
    readonly Dictionary<string, HeldSamples[]> calls = new();
    readonly Dictionary<string, System.Func<float[]>> makes = new();
    readonly Dictionary<string, Voice> voices = new();
    readonly Dictionary<string, float> wants = new();
    readonly HashSet<string> quiet = new();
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
        if (text == null || said == null)
        {
            Debug.LogWarning("LivingSound: no lists in Resources/LivingSound; places are silent");
            enabled = false;
            return;
        }
        list = new LivingClips(text.text);
        string marks = said.text;
        BankReader.Ask(LivingClips.Folder + SpokenBits.File, speech =>
        {
            if (speech != null) BankReader.Made(() => new SpokenBits(marks, speech), bits => SpokenBits.Here = bits);
        });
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
            if (calls.ContainsKey(s.clip) || list.all.ContainsKey(s.clip)) waiting.Add(s);
        heard.Beds(place, ear, clock, beds);
        quiet.Clear();
        foreach (string key in wants.Keys) quiet.Add(key);
        foreach (var b in beds)
        {
            Turn(b);
            quiet.Remove(b.Key);
        }
        foreach (string key in quiet) wants[key] = 0f;
        Stilled();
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
        if (banks.Count > 0) return;
        foreach (var c in list.all.Values)
        {
            if (c.bank != LivingClips.Common && c.bank != LivingClips.Beds && c.bank != town || banks.ContainsKey(c.bank)) continue;
            string bank = c.bank, forTown = town;
            banks[bank] = null;
            BankReader.Ask(LivingClips.Folder + bank, read =>
            {
                if (town != forTown) return;
                banks[bank] = read;
                foreach (var one in banks.Values) if (one == null) return;
                MakeBeds(to);
            });
        }
    }

    void MakeBeds(ILivingPlace of)
    {
        int seed = of.Seed;
        var lines = of.Murmurs(LivingBeds.LinesFor(of.People));
        var tools = LivingBeds.Tools(town);
        var read = new Dictionary<string, HeldSamples>(banks);
        makes[LivingHeard.TalkBed] = () => LivingBeds.Talk(lines, Samples(read, "floor-talk")?[0], seed);
        makes[LivingHeard.WorkBed] = () => LivingBeds.Work(Taken(read, tools), seed);
        if (list.all.ContainsKey(LivingHeard.DawnBirds)) makes[LivingHeard.DawnBirds] = () => Samples(read, LivingHeard.DawnBirds)[0];
        if (list.all.ContainsKey(NightSingers.Clip)) makes[NightSingers.Clip] = () => NightSingers.Cricket(Samples(read, NightSingers.Clip)[0]);
        string forTown = town;
        foreach (bool woman in new[] { true, false })
            BankReader.Made(() => System.Array.ConvertAll(LivingBeds.Calls(woman, seed), HeldSamples.Of), made =>
            {
                if (town == forTown) calls[woman ? "callw" : "callm"] = made;
            });
    }

    float[][] Samples(Dictionary<string, HeldSamples> read, string name) => list.all.TryGetValue(name, out var c) && c.takes.Length > 0 && read.TryGetValue(c.bank, out var bank) ? System.Array.ConvertAll(c.takes, t => bank.Cut(t.from, t.length)) : null;

    List<(LivingRow, float[][])> Taken(Dictionary<string, HeldSamples> read, List<LivingRow> tools)
    {
        var all = new List<(LivingRow, float[][])>();
        foreach (var r in tools) if (Samples(read, r.clip) is { } takes) all.Add((r, takes));
        return all;
    }

    void Forget()
    {
        foreach (var v in voices.Values) Voices.Forget(v);
        voices.Clear();
        makes.Clear();
        calls.Clear();
        banks.Clear();
    }

    void OnDestroy() => Forget();

    void Due(double clock)
    {
        for (int i = waiting.Count - 1; i >= 0; i--)
        {
            var s = waiting[i];
            if (s.when > clock) continue;
            waiting.RemoveAt(i);
            if (clock - s.when > LateAtMost) continue;
            if (calls.TryGetValue(s.clip, out var called))
            {
                var call = called[s.take % called.Length];
                OneShots.Play(s.group, call, 0, call.Length, s.at, s.loud, s.pitch, s.near, s.far);
                continue;
            }
            if (!list.all.TryGetValue(s.clip, out var c) || c.takes.Length == 0 || !banks.TryGetValue(c.bank, out var bank)) continue;
            var (from, length) = c.takes[s.take % c.takes.Length];
            OneShots.Play(s.group, bank, from, length, s.at, s.loud, s.pitch, s.near, s.far);
        }
    }

    string NameOf(string bed) => $"Living: {town}, {bed}";

    void Stilled()
    {
        quiet.Clear();
        foreach (var kv in voices) if (NightSingers.Gone(kv.Key, wants, kv.Value.source.volume)) quiet.Add(kv.Key);
        foreach (string key in quiet)
        {
            Voices.Forget(voices[key]);
            voices.Remove(key);
            wants.Remove(key);
        }
    }

    void Turn(LivedBed b)
    {
        if (!voices.TryGetValue(b.Key, out var v))
        {
            if (b.loud < 1e-3f) return;
            if (!makes.TryGetValue(b.clip, out var make)) return;
            v = Voices.Loop(Beds, null, transform, false, 1f, BedFar);
            LoopsHeld.Into(v, NameOf(b.clip), make, 70 + voices.Count);
            v.fall = _ => 1f;
            if (b.clip == LivingHeard.DawnBirds) v.bed = AllRound.Life;
            v.source.transform.position = b.at;
            voices[b.Key] = v;
            if (b.pitch > 0f) v.source.pitch = b.pitch;
        }
        wants[b.Key] = b.loud;
        v.source.transform.position = Vector3.Lerp(v.source.transform.position, b.at, 0.15f);
    }

    void Ease()
    {
        float slow = 1f - Mathf.Exp(-GameClock.Step / Eases), quick = 1f - Mathf.Exp(-GameClock.Step / NightSingers.Follows);
        foreach (var kv in voices) kv.Value.source.volume = Mathf.Lerp(kv.Value.source.volume, wants.TryGetValue(kv.Key, out float loud) ? loud * Truly.Share(Beds) : 0f, kv.Key.StartsWith("cricket") ? quick : slow);
    }
}
