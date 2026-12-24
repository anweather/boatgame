using UnityEngine;

// One line in every session's log as the game quits: its longest frame, when, and what of ours cost most in it (#1647, LongestFrame), counted from a minute after the start, for the opening is made behind the dark, and only while the window has been in front for a second. Frames of a fixed length (the tools' films) are not counted.
public sealed class LongestFrameSaid : MonoBehaviour
{
    public const float From = 60f, InFrontFor = 1f;

    readonly LongestFrame longest = new();
    float behind;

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

    void Say() => Debug.Log(longest.Said);

    void Update()
    {
        using var cost = Cost.Of("LongestFrameSaid.Update");
        float now = GameClock.RealSeconds;
        if (!Application.isFocused) behind = now;
        if (now < From || now - behind < InFrontFor || GameClock.FramesFixed) return;
        FramePhases.LongestSoFar = longest.Ms;
        longest.Frame(FramePhases.Ms, now, Did);
    }

    static string Did() => FramePhases.Said;
}
