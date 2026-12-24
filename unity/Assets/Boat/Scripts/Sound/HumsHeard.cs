using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The murmurs of people talking, and the old song sung line by line (SungLines), as the ears have them (#1567, HumMade): each line made on a worker, then played from the speaker's mouth wherever it goes, full at arm's length and gone at fourteen metres, dulled and quieter when something solid stands between; a person's next line cuts off their last, softly.
public sealed class HumsHeard : MonoBehaviour, Hums.IAnswer, SungHere.IAnswer
{
    public const float Near = HumRoom.Near, Far = HumRoom.Far, Volume = HumRoom.Volume, SungAhead = 0.05f, Eases = 0.08f, Looks = 0.25f, Open = 9000f, Behind = 750f, BehindLoud = 0.5f;

    sealed class Playing
    {
        public int who;
        public System.Func<Vector3> mouth;
        public Task<float[]> making;
        public AudioSource source;
        public AudioLowPassFilter dull;
        public float near = Near, far = Far, volume = Volume, since, asked, loud = 1f, cut = Open, wantLoud = 1f, wantCut = Open, looks;
        public bool ends, sung;
    }

    static HumsHeard instance;
    readonly List<Playing> all = new();
    float softened;

    public static float Room => instance != null ? HumRoom.Share(instance.softened) : 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Answer()
    {
        if (instance != null) return;
        var go = new GameObject("Murmurs") { hideFlags = HideFlags.DontSave };
        instance = go.AddComponent<HumsHeard>();
        Hums.AnsweredBy(instance);
        SungHere.AnsweredBy(instance);
    }

    public void Said(HumLine line, System.Func<Vector3> mouth, float since)
    {
        foreach (var p in all)
            if (p.who == line.mouth.seed && !p.sung) p.ends = true;
        all.Add(new Playing { who = line.mouth.seed, mouth = mouth, since = since, asked = GameClock.Time, near = Near * line.carries, far = Far * line.carries, making = Task.Run(() => VoicesMade.Of(line)) });
    }

    public void Sings(SungLine line, System.Func<Vector3> from, float since) =>
        all.Add(new Playing { who = line.Who, sung = true, mouth = from, since = since, asked = GameClock.Time, near = SungLines.Near, far = SungLines.Far, volume = SungLines.Loud * line.loud, making = Task.Run(() => SungLines.Of(line)) });

    public void Hush()
    {
        foreach (var p in all)
            if (p.sung) p.ends = true;
    }

    void Update()
    {
        using var cost = Cost.Of("HumsHeard.Update");
        softened = HumRoom.Step(softened, Hums.TalkedTo, GameClock.Step);
        for (int i = all.Count - 1; i >= 0; i--)
            if (!Step(all[i])) all.RemoveAt(i);
    }

    bool Step(Playing p)
    {
        if (p.source == null)
        {
            if (p.ends || p.making.IsFaulted) return false;
            return !p.making.IsCompleted || Late(p) < -SungAhead || Begin(p);
        }
        p.loud = Mathf.MoveTowards(p.loud, p.ends ? 0f : p.wantLoud, GameClock.Step / Eases * 0.5f);
        p.cut = Mathf.Lerp(p.cut, p.wantCut, 1f - Mathf.Exp(-GameClock.Step / Eases));
        p.source.transform.position = p.mouth();
        p.source.volume = LoudNow(p);
        p.dull.cutoffFrequency = p.cut;
        if (GameClock.Reached(p.looks)) Look(p);
        if (p.source.isPlaying && !(p.ends && p.loud <= 0f)) return true;
        Destroy(p.source.clip);
        Destroy(p.source.gameObject);
        return false;
    }

    static float LoudNow(Playing p) => p.volume * p.loud * Truly.Share(p.sung ? "Song" : "Murmur");

    static float Late(Playing p) => p.since + GameClock.Time - p.asked;

    bool Begin(Playing p)
    {
        var data = p.making.Result;
        float late = Late(p);
        if (data.Length == 0 || late * Noise.Rate >= data.Length - 1) return false;
        var go = new GameObject("Murmur") { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        go.transform.position = p.mouth();
        p.source = go.AddComponent<AudioSource>();
        p.dull = go.AddComponent<AudioLowPassFilter>();
        p.source.clip = Noise.Clip("Murmur", data);
        p.source.spatialBlend = 1f;
        p.source.dopplerLevel = 0f;
        p.source.spread = 20f;
        p.source.rolloffMode = AudioRolloffMode.Custom;
        p.source.minDistance = p.near;
        p.source.maxDistance = p.far;
        p.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Voices.Curve(p.near, p.far));
        if (NewSounds.Ears) Voices.Placed(p.source, p.near, p.far);
        Look(p);
        p.loud = p.wantLoud;
        p.cut = p.wantCut;
        p.dull.cutoffFrequency = p.cut;
        p.source.volume = LoudNow(p);
        if (late > 0.05f) p.source.time = late;
        p.source.Play();
        return true;
    }

    static void Look(Playing p)
    {
        p.looks = GameClock.Next(Looks);
        var ear = Camera.main;
        if (ear == null || NewSounds.Ears) return;
        bool behind = Physics.Linecast(ear.transform.position, p.source.transform.position, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && (hit.point - ear.transform.position).magnitude > 0.5f && (hit.point - p.source.transform.position).magnitude > 0.45f;
        p.wantLoud = behind ? BehindLoud : 1f;
        p.wantCut = behind ? Behind : Open;
    }
}
