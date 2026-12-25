using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What a stretch of play was like, in numbers (for tools/check/tour.mjs: the cheap way to see whether the
// game has got harder to play or worse to look at, without looking at pictures). Between Begin and
// Report it follows the raft (RaftWatched) and the view (ViewClear), whether you stayed aboard and the slowest
// frame. For a long stretch it can also steer the raft to a mark (ProbeHelm: a helmsman for tests, never in
// the game), say when the raft got there, and run the whole world faster meanwhile. The stretches it plays by
// itself are a file each (OwnStretch).
public class Probe : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Probe Instance { get; private set; }

    const float SlowSaidFrom = 100f, UnwatchedFor = 15f, SeaSaidEvery = 1f;
    const int FirstFramesLeftOut = 3;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly ProbeHelm helm = new();
    string label, said;
    Boat raft;
    RaftWatched fared = new(null, Vector3.zero);
    ViewClear view = new();
    SwimmerWatched swimmer;
    TourShots shots;
    float time, aboard, slowest, until, asked, multiplierBefore = 1f, seaNext;
    int frames;
    long[] costSince = new long[64];
    bool ended, hurried;

    void Awake() => Instance = this;

    public float Tipped => fared.Tipped;
    public float AboardShare => time > 0f ? aboard / time : 0f;
    public float Elapsed => time;
    public bool Ended => ended;
    public int Run { get; private set; }

    public float ArriveWithin { get => helm.ArriveWithin; set => helm.ArriveWithin = value; }

    public void Begin(string name, Vector3 way) => Begin(name, way, null);

    public void Begin(string name, Vector3 way, Boat on)
    {
        label = name;
        raft = on != null ? on : MeasuredRaft.Last();
        fared = new RaftWatched(raft, way);
        view = new ViewClear();
        swimmer = null;
        said = null;
        time = aboard = slowest = 0f;
        frames = 0;
        ended = false;
        helm.Begins();
        SoundMeter.Measuring = true;
        if (SoundMeter.Instance != null) SoundMeter.Instance.BeginStretch();
    }

    public void SteerTo(Vector3? at) => helm.SteerTo(at, raft);

    public void SteerBy(IList<Vector3> way) => helm.SteerBy(way, raft);

    public void ForgetMark() => helm.ForgetMark(raft);

    public void Hurry(float times, float forSeconds)
    {
        until = time + forSeconds;
        ended = false;
        asked = GameClock.RealSeconds;
        if (GameClock.Scripted) return;
        if (!hurried) multiplierBefore = GameClock.Multiplier;
        hurried = true;
        GameClock.SetMultiplier(times);
    }

    public void SwimsFor(float seconds)
    {
        swimmer = new SwimmerWatched(raft, seconds);
        Hurry(4f, seconds);
    }

    public bool Finished
    {
        get
        {
            asked = GameClock.RealSeconds;
            return label != null && ended;
        }
    }

    public void Say(string words) => said = words;

    public void Ends(string words)
    {
        Say(words);
        Ends();
    }

    public void Ends()
    {
        Slow();
        ended = true;
    }

    void Slow()
    {
        if (hurried) GameClock.SetMultiplier(multiplierBefore);
        hurried = false;
        until = 0f;
        helm.LetGo(raft);
    }

    void OnDisable() => Slow();

    void Update()
    {
        using var cost = Cost.Of("Probe.Update");
        if (label == null || ended) return;
        time += GameClock.Step;
        LookAtTheFrame();
        if (raft != null) LookAtTheRaft();
        if (until > 0f && (time >= until || helm.Arrived >= 0f || GameClock.RealSeconds - GameClock.FrameTookSeconds - asked > UnwatchedFor)) Ends();
        var s = Sailor.Mine;
        if (s != null && s.Aboard) aboard += GameClock.Step;
        if (swimmer != null && swimmer.JustBack(s, time)) Ends();
        LookAtTheView(s);
    }

    void LookAtTheFrame()
    {
        frames++;
        float took = GameClock.FrameTookSeconds * 1000f;
        string dearest = Cost.DearestSince(ref costSince, 4, 1.0, took >= SlowSaidFrom);
        if (frames <= FirstFramesLeftOut) return;
        slowest = Mathf.Max(slowest, took);
        if (TourRunner.Active && took >= SlowSaidFrom) Debug.Log(string.Format(Inv, "SLOW {0} frame {1}: {2:0} ms {3} gc {4}", label, frames, took, dearest, System.GC.CollectionCount(0)));
    }

    void LookAtTheRaft()
    {
        var at = raft.transform.position;
        float tipped = fared.TippedNow();
        fared.Look(label, time, at, tipped, helm.Mark, theSea);
        if (TourRunner.Active && (label.StartsWith("6 ") || label.StartsWith("7 "))) SayTheSea(at, tipped);
        helm.Look(at, time);
    }

    void SayTheSea(Vector3 at, float tipped)
    {
        if (time < seaNext - SeaSaidEvery) seaNext = 0f;
        if (time < seaNext) return;
        seaNext = time + SeaSaidEvery;
        Debug.Log(string.Format(Inv, "SEA {0}: at {1:0.0} s {2}, tipped {3:0}", label, time, SeaTransect.Said(theSea, at), tipped));
    }

    void LookAtTheView(Sailor s)
    {
        var cam = Camera.main;
        if (cam == null) return;
        if (s != null && s.Robot != null) view.Body(cam, s);
        if (TourRunner.Active) (shots ??= new TourShots()).Take(label, time);
        view.Solids(cam);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Probe.FixedUpdate");
        if (label == null || ended || raft == null) return;
        helm.Steer(raft);
    }

    public string Report()
    {
        if (label == null) return "no stretch begun";
        string line = Way() + fared.Said(time);
        line += string.Format(Inv, " | aboard {0:0}% | slowest frame {1:0} ms | {2}", AboardShare * 100f, slowest, view.SolidsSaid(frames));
        if (said != null) line += " | " + said;
        if (swimmer != null) line += swimmer.Said(time);
        line += view.BodySaid();
        if (SoundMeter.Instance != null) line += " | " + SoundMeter.Instance.Stretch();
        return line;
    }

    string Way()
    {
        if (helm.Nearest == float.MaxValue) return string.Format(Inv, "{0}: {1:0} s", label, time);
        return helm.Arrived >= 0f
            ? string.Format(Inv, "{0}: arrived in {1:0} min {2:00} s", label, (int)helm.Arrived / 60, (int)helm.Arrived % 60)
            : string.Format(Inv, "{0}: not arrived in {1:0} min: {2:0} m short at the nearest", label, time / 60f, helm.Nearest - helm.ArriveWithin);
    }

    void Underway()
    {
        label = null;
        swimmer = null;
        ended = false;
        asked = GameClock.RealSeconds;
        Run++;
    }

    void Plays(System.Func<OwnStretch> stretch)
    {
        Underway();
        StartCoroutine(stretch().Play());
    }

    public void BodyTour() => Plays(() => new BodyStretch(this));

    public void Overboard(bool storm, bool astern = false, float metres = OverboardStretch.OffTheBeam) => Plays(() => new OverboardStretch(this, storm, astern, metres));

    public void Moor() => Plays(() => new MooringStretch(this));

    public void TieUp() => Plays(() => new TyingUpStretch(this));

    public void NewMast() => Plays(() => new NewMastStretch(this));

    public void WashedUp() => Plays(() => new WashedUpStretch(this));

    public static IEnumerator Fetch(Sailor s, Boat boat, System.Action<string> said, System.Func<bool> stop) => new MastFetched(s, boat, said, stop).Fetch();
}
