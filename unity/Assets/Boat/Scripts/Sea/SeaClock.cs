using UnityEngine;

// The sea's clock (D3): every machine must put the same wave under the same boat, so the sea runs on
// a time they share, not each one's own. Until multiplayer is in (U1 step 4) it is this machine's time
// since start-up; online, the network's synchronised time takes its place through Source.
public static class SeaClock
{
    /// <summary>Where the shared time comes from (seconds). Online, set it to the network's server time.</summary>
    public static System.Func<double> Source;

    /// <summary>Seconds on the shared clock now.</summary>
    public static double Now => Source != null ? Source() : Application.isPlaying ? Time.timeAsDouble : EditorNow();

    // In the Editor out of Play mode the sea still moves, so it can be looked at.
    static double EditorNow()
    {
#if UNITY_EDITOR
        return UnityEditor.EditorApplication.timeSinceStartup;
#else
        return Time.realtimeSinceStartupAsDouble;
#endif
    }
}
