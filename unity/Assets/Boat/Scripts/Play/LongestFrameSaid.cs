using UnityEngine;

// One line in every session's log as the game quits: its longest frame, when, and what of ours cost most in it (#1647, LongestFrame), counted from a minute after the start, for the opening is made behind the dark, and only while the window has been in front for a second. Frames of a fixed length (the tools' films) are not counted. From the moment the dark lifts each stop is said as it happens too (StopsSaid).
public sealed class LongestFrameSaid : MonoBehaviour
{
    public const float From = 60f, InFrontFor = 1f;

    readonly LongestFrame longest = new();
    float behind;
    StopsSaid stops;

    static bool Opening => Castaway.Instance != null && Castaway.Instance.Begun ? Castaway.Instance.Waiting : GameClock.RealSeconds < From;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Application.isEditor) return;
        var go = new GameObject("The longest frame");
        DontDestroyOnLoad(go);
        go.AddComponent<LongestFrameSaid>();
        FramePhases.Install(true);
    }

    void OnEnable() => Application.quitting += Say;

    void OnDisable() => Application.quitting -= Say;

    void OnDestroy() => stops?.Dispose();

    void Say() => Debug.Log(longest.Said);

    void Update()
    {
        using var cost = Cost.Of("LongestFrameSaid.Update");
        float now = GameClock.RealSeconds;
        if (!Application.isFocused) behind = now;
        if (now - behind < InFrontFor || GameClock.FramesFixed || Opening) return;
        FramePhases.LongestSoFar = System.Math.Min(longest.Ms, LongestFrame.StallMs);
        if (stops == null) stops = new StopsSaid();
        else if (FramePhases.Ms > LongestFrame.StallMs) stops.Say(FramePhases.Ms, now);
        if (now < From) return;
        longest.Frame(FramePhases.Ms, now, Did);
    }

    static string Did() => FramePhases.Said;
}
