using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// The garbage collector's setting (T92): incremental, at most a 1 ms slice of it in a frame (Unity's own is 3), chosen by measuring the slowest frames each way (unity/Assets/Boat/Scripts/Play/CLAUDE.md); -gc-slice <ms> gives another slice to measure against.
public static class Collector
{
    public const float SliceMs = 1f;

    public static float Slice { get; private set; } = SliceMs;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Set()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-gc-slice");
        Slice = i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) ? ms : SliceMs;
        if (GarbageCollector.isIncremental) GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)(Slice * 1e6f);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "COLLECTOR incremental {0}, a slice of {1:0.00} ms", GarbageCollector.isIncremental, GarbageCollector.incrementalTimeSliceNanoseconds / 1e6));
    }
}
