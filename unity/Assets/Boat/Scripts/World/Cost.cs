using System.Collections.Generic;
using System.Diagnostics;

// What each part of the game costs the main thread: every Update, LateUpdate, FixedUpdate and OnGUI
// of ours opens with `using var cost = Cost.Of("Class.Method");`, and the time until it returns is
// added up under that name. `Cost.Report()` gives the milliseconds a frame each has cost since the
// last report, dearest first (tools/cost.sh prints it). It costs two clock readings a call.
public static class Cost
{
    public readonly struct Scope : System.IDisposable
    {
        readonly int id;
        readonly long from;
        public Scope(int id) { this.id = id; from = Stopwatch.GetTimestamp(); }
        public void Dispose() => ticks[id] += Stopwatch.GetTimestamp() - from;
    }

    static readonly Dictionary<string, int> ids = new();
    static readonly List<string> names = new();
    static long[] ticks = new long[64];
    static long[] atLastLook = new long[64];
    static int sinceFrame = -1;

    static readonly List<(string name, double ms)> spentSince = new();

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
        if (!ids.TryGetValue(name, out int id))
        {
            ids[name] = id = names.Count;
            names.Add(name);
            if (id >= ticks.Length) System.Array.Resize(ref ticks, ticks.Length * 2);
        }
        return new Scope(id);
    }

    public static string Report()
    {
        int frames = UnityEngine.Time.frameCount - sinceFrame;
        sinceFrame = UnityEngine.Time.frameCount;
        var rows = new List<(string name, double ms, double most)>();
        double all = 0.0;
        if (mostInAFrame.Length < ticks.Length) System.Array.Resize(ref mostInAFrame, ticks.Length);
        for (int i = 0; i < names.Count; i++)
        {
            double ms = ticks[i] * 1000.0 / Stopwatch.Frequency / System.Math.Max(frames, 1);
            ticks[i] = 0;
            all += ms;
            rows.Add((names[i], ms, mostInAFrame[i]));
            mostInAFrame[i] = 0.0;
        }
        rows.Sort((a, b) => b.ms.CompareTo(a.ms));
        var sb = new System.Text.StringBuilder($"{frames} frames, ours {all:0.00} ms a frame (and the most in one frame)\n");
        foreach (var (name, ms, most) in rows) if (ms >= 0.005) sb.Append($"{ms,6:0.00}  {name}{(most > 0.0 ? $"  ({most:0.00} in one frame)" : "")}\n");
        return sb.ToString();
    }
}
