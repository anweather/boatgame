using Unity.Jobs;
using UnityEngine;

// The hulls' sea asked at the start of each physics step (T93), before any boat's own step, so the worker threads work it out while the rest of the step runs; the first hull to step waits on it (Wait). A hull whose places moved in between asks the sea itself, so the answers are the same to the bit. It owns the step's asking for every hull (R29): when the hulls were last asked, the early ask and its jobs, reset as each play session begins (SubsystemRegistration), and the jobs finished when a hull goes.
[DefaultExecutionOrder(-90)]
public class HullsAhead : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static HullsAhead instance;
    static double askedAt = double.NaN;
    static double earlyAt = double.NaN;
    static JobHandle early;

    public static bool Asked => !double.IsNaN(askedAt) || !double.IsNaN(earlyAt);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        early.Complete();
        early = default;
        askedAt = earlyAt = double.NaN;
        instance = null;
    }

    public static void Begin()
    {
        if (instance != null || !Application.isPlaying) return;
        var go = new GameObject("Hulls' sea ahead");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<HullsAhead>();
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("HullsAhead.FixedUpdate");
        AskEarly(theSea.InScene);
    }

    public static void AskEarly(Sea sea)
    {
        double now = GameClock.TimeAsDouble;
        if (sea == null || now == askedAt || now == earlyAt) return;
        earlyAt = now;
        early = ScheduleAll(sea);
        JobHandle.ScheduleBatchedJobs();
    }

    public static void Wait(Sea sea, double now)
    {
        if (now == askedAt) return;
        askedAt = now;
        using var wait = Cost.Of("Hull.SeaWait");
        if (now == earlyAt)
        {
            early.Complete();
            return;
        }
        early.Complete();
        ScheduleAll(sea).Complete();
    }

    public static void Finish() => early.Complete();

    static JobHandle ScheduleAll(Sea sea)
    {
        JobHandle all = default;
        foreach (var hull in Every<Hull>.All)
            if (hull != null && hull.isActiveAndEnabled && hull.Water.Loaded && hull.theSea.InScene == sea) all = JobHandle.CombineDependencies(all, hull.Ask(sea));
        return all;
    }
}
