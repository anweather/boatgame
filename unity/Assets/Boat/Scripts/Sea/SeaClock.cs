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

    // The world's time: the day, the weather, the clouds, the birds and the lightning go by this. It is
    // the shared clock, and as far ahead of it as time has been hurried on (the test's keys: to watch a
    // front come through or a whole day pass without waiting 48 minutes). The waves themselves stay on
    // Now: water that moved several times too fast would be no sea to judge. Online, how far ahead is
    // one more number the host shares.
    /// <summary>How many times as fast as the shared clock the world's time runs (1: together).</summary>
    public static float Speed = 1f;
    /// <summary>How far the world's time has run ahead of the shared clock (s).</summary>
    public static double Ahead;
    /// <summary>Seconds of the world's time now: the day, the weather and the living things go by it.</summary>
    public static double World => Now + Ahead;

    static int ranOn = -1;

    /// <summary>Runs the world's time on for this frame (once a frame, whoever calls first).</summary>
    public static void Run()
    {
        if (!Application.isPlaying || Time.frameCount == ranOn) return;
        ranOn = Time.frameCount;
        Ahead += (Speed - 1f) * (double)Time.deltaTime;
    }

    /// <summary>The speeds the test's key steps through.</summary>
    public static readonly float[] Speeds = { 1f, 2f, 3f, 6f, 12f, 30f };

    /// <summary>The next speed up (after the fastest, back to 1).</summary>
    public static void Faster()
    {
        int i = System.Array.IndexOf(Speeds, Speed);
        Speed = Speeds[(i + 1) % Speeds.Length];
    }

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
