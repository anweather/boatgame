using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Scripting;

// The garbage collector's setting (T92): begun by the game itself when enough has been thrown away (CollectorPace; -gc-every <MB>, 0 for as Unity begins it), incremental, at most a 1 ms slice of it in a frame (Unity's own is 3), chosen by measuring the slowest frames each way (unity/Assets/Boat/Scripts/Play/CLAUDE.md); -gc-slice <ms> gives another slice to measure against.
public sealed class Collector : MonoBehaviour
{
    public const float SliceMs = 1f;

    public static float Slice { get; private set; } = SliceMs;

    CollectorPace pace;
    bool begun;
    int pictures;
    float longest;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Set()
    {
        var args = CommandLine.Given;
        Slice = Given(args, "-gc-slice", SliceMs);
        if (GarbageCollector.isIncremental) GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)(Slice * 1e6f);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "COLLECTOR incremental {0}, a slice of {1:0.00} ms", GarbageCollector.isIncremental, GarbageCollector.incrementalTimeSliceNanoseconds / 1e6));
        long every = (long)Given(args, "-gc-every", CollectorPace.Every(SystemInfo.systemMemorySize) / CollectorPace.Mega) * CollectorPace.Mega;
        if (!Ours || !GarbageCollector.isIncremental || every <= 0) return;
        var go = new GameObject("The collector");
        DontDestroyOnLoad(go);
        go.AddComponent<Collector>().pace = new CollectorPace(every, Slice);
        Debug.Log($"COLLECTOR once one plays begun by the game, each {every / CollectorPace.Mega} MB");
    }

    static float Given(string[] args, string name, float otherwise)
    {
        int i = System.Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var given) ? given : otherwise;
    }

    void OnDestroy() => GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;

    void Update()
    {
        using var cost = Cost.Of("Collector.Update");
        bool opening = LongestFrameSaid.Opening;
        var mode = opening ? GarbageCollector.Mode.Enabled : GarbageCollector.Mode.Manual;
        if (GarbageCollector.GCMode != mode) GarbageCollector.GCMode = mode;
        if (opening) return;
        float ms = pace.Slice(Profiler.GetMonoUsedSizeLong());
        if (ms <= 0f) return;
        if (!begun) mono_gc_start_incremental_collection();
        begun = true;
        GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)(ms * 1e6f);
        double from = GameClock.WorkerSeconds;
        bool more = mono_gc_collect_a_little(0) != 0;
        float took = (float)(GameClock.WorkerSeconds - from) * 1000f;
        pace.Took(took);
        pictures++;
        longest = Mathf.Max(longest, took);
        if (more) return;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "COLLECTOR through after {0} pictures, {1:0} ms the longest", pictures, longest));
        (begun, pictures, longest) = (false, 0, 0f);
        pace.Through(Profiler.GetMonoUsedSizeLong());
    }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    static bool Ours => true;
    [DllImport("mono-2.0-bdwgc")] static extern void mono_gc_start_incremental_collection();
    [DllImport("mono-2.0-bdwgc")] static extern int mono_gc_collect_a_little(int generation);
#else
    static bool Ours => false;
    static void mono_gc_start_incremental_collection() { }
    static int mono_gc_collect_a_little(int generation) => 0;
#endif
}
