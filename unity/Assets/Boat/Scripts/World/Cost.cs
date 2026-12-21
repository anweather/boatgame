using System.Collections.Generic;
using System.Diagnostics;

// What each part of the game costs the main thread: every Update, LateUpdate, FixedUpdate and OnGUI
// of ours opens with `using var cost = Cost.Of("Class.Method");`, and the time until it returns is
// added up under that name. `Cost.Report()` gives the milliseconds a frame each has cost since the
// last report, dearest first (tools/cost.sh prints it), the frame's whole counting each scope once however they nest
// (a part's own line still holds the parts inside it), and with CountsGarbage (a measure's) the garbage each made on
// the main thread. It costs two clock readings a call. A scope
// opened off the main thread (a great city's fronts laid on a worker, B469) counts nothing and
// touches no table: the worker's own steps travel by their own sums (CitySums.took).
public static class Cost
{
    public readonly struct Scope : System.IDisposable
    {
        readonly int id;
        readonly long from, fromBytes;
        readonly bool outer;

        public Scope(int id)
        {
            this.id = id;
            outer = id >= 0 && depth == 0;
            if (id >= 0) depth++;
            fromBytes = id >= 0 && CountsGarbage ? System.GC.GetAllocatedBytesForCurrentThread() : -1L;
            from = id >= 0 ? Stopwatch.GetTimestamp() : 0L;
        }

        public void Dispose()
        {
            if (id < 0) return;
            long spent = Stopwatch.GetTimestamp() - from;
            ticks[id] += spent;
            depth--;
            if (fromBytes >= 0L)
            {
                long made = System.GC.GetAllocatedBytesForCurrentThread() - fromBytes;
                bytes[id] += made;
                if (outer) outerBytes += made;
            }
            if (outer) outerTicks += spent;
        }
    }

    public static bool CountsGarbage { get; set; }

    static int depth;
    static long outerTicks, outerBytes;
    static long[] bytes = new long[64];

    static readonly Dictionary<string, int> ids = new();
    static readonly List<string> names = new();
    static long[] ticks = new long[64];
    static long[] atLastLook = new long[64];
    static int sinceFrame = -1;

    static readonly List<(string name, double ms)> spentSince = new();
    static int mainThread = System.Environment.CurrentManagedThreadId;

    public static IReadOnlyList<string> Names => names;

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void CountThisThread() => mainThread = System.Environment.CurrentManagedThreadId;

    public static string DearestSinceLastLook(int most, double atLeast, bool say) => DearestSince(ref atLastLook, most, atLeast, say);

    static double[] mostInAFrame = new double[64];

    public static string InAFrame(ref long[] since, int most, double atLeast, bool say)
    {
        if (mostInAFrame.Length < ticks.Length) System.Array.Resize(ref mostInAFrame, ticks.Length);
        if (since.Length < ticks.Length) System.Array.Resize(ref since, ticks.Length);
        for (int i = 0; i < names.Count; i++)
        {
            long spent = ticks[i] - since[i];
            if (spent < 0) spent = ticks[i];
            mostInAFrame[i] = System.Math.Max(mostInAFrame[i], spent * 1000.0 / Stopwatch.Frequency);
        }
        return DearestSince(ref since, most, atLeast, say);
    }

    public static double SpentSince(long[] since, System.Func<string, bool> counted)
    {
        double ms = 0.0;
        for (int i = 0; i < names.Count; i++)
        {
            if (!counted(names[i])) continue;
            long spent = ticks[i] - (i < since.Length ? since[i] : 0L);
            if (spent < 0) spent = ticks[i];
            ms += spent * 1000.0 / Stopwatch.Frequency;
        }
        return ms;
    }

    public static string DearestSince(ref long[] since, int most, double atLeast, bool say)
    {
        if (since.Length < ticks.Length) System.Array.Resize(ref since, ticks.Length);
        spentSince.Clear();
        for (int i = 0; i < names.Count; i++)
        {
            long spent = ticks[i] - since[i];
            if (spent < 0) spent = ticks[i];
            since[i] = ticks[i];
            double ms = spent * 1000.0 / Stopwatch.Frequency;
            if (say && ms >= atLeast) spentSince.Add((names[i], ms));
        }
        if (spentSince.Count == 0) return "";
        spentSince.Sort((a, b) => b.ms.CompareTo(a.ms));
        var sb = new System.Text.StringBuilder("[");
        for (int i = 0; i < spentSince.Count && i < most; i++) sb.Append(i > 0 ? " " : "").Append(spentSince[i].name.Replace(' ', '_')).Append(':').Append(spentSince[i].ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
        return sb.Append(']').ToString();
    }

    public static Scope Of(string name)
    {
        if (System.Environment.CurrentManagedThreadId != mainThread) return new Scope(-1);
        if (!ids.TryGetValue(name, out int id))
        {
            ids[name] = id = names.Count;
            names.Add(name);
            if (id >= ticks.Length) System.Array.Resize(ref ticks, ticks.Length * 2);
            if (id >= bytes.Length) System.Array.Resize(ref bytes, ticks.Length);
        }
        return new Scope(id);
    }

    static int FrameNow()
    {
#if UNITY_5_3_OR_NEWER
        return UnityEngine.Time.frameCount;
#else
        return sinceFrame + 1;
#endif
    }

    public static string Report()
    {
        int frames = FrameNow() - sinceFrame;
        sinceFrame = FrameNow();
        var rows = new List<(string name, double ms, double most, double kb)>();
        int per = System.Math.Max(frames, 1);
        double all = outerTicks * 1000.0 / Stopwatch.Frequency / per, garbage = outerBytes / 1024.0 / per;
        outerTicks = 0;
        outerBytes = 0;
        if (mostInAFrame.Length < ticks.Length) System.Array.Resize(ref mostInAFrame, ticks.Length);
        if (bytes.Length < ticks.Length) System.Array.Resize(ref bytes, ticks.Length);
        for (int i = 0; i < names.Count; i++)
        {
            double ms = ticks[i] * 1000.0 / Stopwatch.Frequency / per;
            ticks[i] = 0;
            rows.Add((names[i], ms, mostInAFrame[i], bytes[i] / 1024.0 / per));
            bytes[i] = 0;
            mostInAFrame[i] = 0.0;
        }
        rows.Sort((a, b) => b.ms.CompareTo(a.ms));
        var sb = new System.Text.StringBuilder($"{frames} frames, ours {all:0.00} ms a frame{(CountsGarbage ? $" and {garbage:0.0} KB of garbage" : "")} (and the most in one frame)\n");
        foreach (var (name, ms, most, kb) in rows) if (ms >= 0.005 || kb >= 0.05) sb.Append($"{ms,6:0.00}  {name}{(most > 0.0 ? $"  ({most:0.00} in one frame)" : "")}{(CountsGarbage && kb >= 0.05 ? $"  {kb:0.0} KB" : "")}\n");
        return sb.ToString();
    }
}
