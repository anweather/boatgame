using UnityEngine;

// One line in every session's log as the game quits: its longest frame, when, and what of ours cost most in it (#1647, LongestFrame), counted from a minute after the start, for the opening is made behind the dark, and only while the window has been in front for a second. Frames of a fixed length (the tools' films) are not counted. From the moment the dark lifts each stop is said as it happens too (StopsSaid), and a line for each of the first minutes (MinutesTold), which tools/measure/play/first-minutes.mjs reads.
public sealed class LongestFrameSaid : MonoBehaviour
{
    public const float From = 60f, InFrontFor = 1f;

    const int DearestTold = 8;
    const double DearestFrom = 20.0;

    readonly LongestFrame longest = new();
    readonly MinutesTold minutes = new();
    long[] costs = new long[0];
    float behind;
    StopsSaid stops;
    PictureHeld holds;

    public static bool Opening => Castaway.HasBegun ? Castaway.Instance.Waiting : GameClock.RealSeconds < From;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Application.isEditor) return;
        var go = new GameObject("The longest frame");
        DontDestroyOnLoad(go);
        go.AddComponent<LongestFrameSaid>();
        FramePhases.Now.Install(true);
    }

    void OnEnable() => Application.quitting += Say;

    void OnDisable() => Application.quitting -= Say;

    void OnDestroy() => stops?.Dispose();

    void Say() => Debug.Log(longest.Said);

    void Update()
    {
        using var cost = Cost.Of("LongestFrameSaid.Update");
        float now = GameClock.RealSeconds;
        var held = (holds ??= new PictureHeld()).Picture();
        if (!Application.isFocused) behind = now;
        if (now - behind < InFrontFor || GameClock.FramesFixed || Opening) return;
        FramePhases.Now.LongestSoFar = System.Math.Min(longest.Ms, LongestFrame.StallMs);
        stops ??= new StopsSaid();
        if (FramePhases.Now.Ms > LongestFrame.StallMs) stops.Say(FramePhases.Now.Ms, now, held);
        if (!minutes.Done && minutes.Picture(FramePhases.Now.Ms, now, FramePhases.Now.BroughtIn, System.GC.GetTotalMemory(false), System.GC.CollectionCount(0), Cores, dearest ??= Dearest, Held) is { } minute) Debug.Log(minute);
        if (now < From) return;
        longest.Frame(FramePhases.Now.Ms, now, did);
    }

    static double Cores() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static MinutesTold.Held Held() => new(UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(), UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong(), UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong(), System.Diagnostics.Process.GetCurrentProcess().PrivateMemorySize64);

    System.Func<string> dearest;

    string Dearest() => "ours in all of it, ms " + Cost.DearestSince(ref costs, DearestTold, DearestFrom, true);

    static readonly System.Func<string> did = Did;

    static string Did() => FramePhases.Now.Said;
}
