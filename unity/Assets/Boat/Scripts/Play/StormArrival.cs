using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A storm met at the village in a build (B71; -storm-village <file> [lead s] [after s], tools/measure/weather/storm-hitch.mjs): as pace.mjs village does in the Editor, the raft tied at the dock and the weather's start set so the village's first storm of a new world (the home waters as stormy as anywhere) comes overhead lead seconds on; then, Settle seconds on (the weather's tables made again for the new start, a tool's own hitch), every frame's length until after seconds past it, at the game's own pace. Writes each frame over 16.6 ms (when, from the storm overhead; its length; gc when the collector ran in it; the dearest of our parts in it, the frame's phases as FramePhases has them), when each sign first came, and the slowest frame from the first sign to the end, then quits. With -storm-deed it presses the Debug page's "a storm in 10 minutes" at the dock instead (WorldDeeds, T94) and writes what the press and the frames for Settle seconds after it took.
public class StormArrival : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float LongFrameMs = 16.6f, Settle = 15f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly string[] SignNames = { "cirrus", "the high veil", "the grey veil", "the storm overhead past 0.5" };

    string file;
    double lead, after;
    bool deed;

    public static void Run(string file, double lead, double after)
    {
        var t = new GameObject("Storm arrival").AddComponent<StormArrival>();
        t.file = file;
        t.lead = lead;
        t.after = after;
    }

    public static void FromArgs(string[] args)
    {
        int i = System.Array.IndexOf(args, "-storm-village");
        if (i < 0 || i + 1 >= args.Length) return;
        double lead = i + 2 < args.Length && double.TryParse(args[i + 2], NumberStyles.Float, Inv, out var l) ? l : 600.0;
        double after = i + 3 < args.Length && double.TryParse(args[i + 3], NumberStyles.Float, Inv, out var a) ? a : 420.0;
        Run(args[i + 1], lead, after);
        var t = FindAnyObjectByType<StormArrival>();
        if (t != null) t.deed = System.Array.IndexOf(args, "-storm-deed") >= 0;
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        var sb = new StringBuilder();
        float from = GameClock.Time;
        while ((Castaway.Instance == null || !Castaway.Instance.CanSkip || Sailor.Mine == null || Village.Instance == null || !theSky.Here) && GameClock.Time - from < 120f) yield return null;
        yield return Wait(4f);
        Castaway.Instance.SkipToVillage();
        yield return Wait(3f);
        TieTheRaft(sb);
        yield return Wait(4f);
        if (deed)
        {
            yield return Deed(sb);
            End(sb);
            yield break;
        }
        int seed = Village.Instance.seed;
        var anywhere = PaceSettings.Default;
        anywhere[Storms.HomeShare] = 1f;
        var storms = WeatherAhead.Storms(seed, IslandPlan.Home(seed).DockHead, 0.0, 12 * 3600.0, anywhere);
        if (storms.Count == 0)
        {
            sb.AppendLine("no storm at the village in 12 hours");
            End(sb);
            yield break;
        }
        double begin = GameClock.World;
        var q = PaceSettings.Default;
        q[Storms.HomeShare] = 1f;
        q.weatherStart = storms[0].arrives - (begin + lead);
        Pace.Use(q);
        sb.AppendLine(string.Format(Inv, "the village's first storm of a new world at {0:0} s; the weather's start set to {1:0.000} s at {2:0.0} s of the world's clock, so it comes {3:0} s on", storms[0].arrives, q.weatherStart, begin, lead));
        var signs = new double[SignNames.Length];
        for (int k = 0; k < signs.Length; k++) signs[k] = double.NaN;
        double arrived = double.NaN;
        var longFrames = new StringBuilder();
        FramePhases.Install();
        long[] since = new long[64];
        Cost.DearestSince(ref since, 0, double.MaxValue, false);
        int gc = System.GC.CollectionCount(0), frames = 0, over = 0;
        float slowest = 0f, slowestFromSign = 0f;
        double slowestAt = 0, slowestFromSignAt = 0;
        yield return Settled(sb, "setting the weather (the tool's own search for the storm in the frame before)", since, true);
        Cost.DearestSince(ref since, 0, double.MaxValue, false);
        gc = System.GC.CollectionCount(0);
        while (double.IsNaN(arrived) || GameClock.World < arrived + after)
        {
            yield return null;
            if (GameClock.World > begin + lead + after + 600.0) break;
            float ms = GameClock.FrameTookSeconds * 1000f;
            double now = GameClock.World;
            int gcNow = System.GC.CollectionCount(0);
            bool collected = gcNow != gc;
            gc = gcNow;
            string dearest = Cost.DearestSince(ref since, 3, 1.0, ms > LongFrameMs);
            var h = theSky.WeatherHere;
            Sign(signs, 0, h.cirrus >= 0.4f, now);
            Sign(signs, 1, h.high >= 0.4f, now);
            Sign(signs, 2, h.mid >= 0.4f, now);
            Sign(signs, 3, h.storm >= 0.5f, now);
            if (double.IsNaN(arrived) && !double.IsNaN(signs[3])) arrived = signs[3];
            frames++;
            if (ms > slowest) { slowest = ms; slowestAt = now; }
            bool signed = !double.IsNaN(signs[0]) || !double.IsNaN(signs[1]) || !double.IsNaN(signs[2]);
            if (signed && ms > slowestFromSign) { slowestFromSign = ms; slowestFromSignAt = now; }
            if (ms <= LongFrameMs) continue;
            over++;
            longFrames.Append(string.Format(Inv, " {0:0.0}:{1:0.0}{2}{3}{4}", now - begin, ms, collected ? "gc" : "", dearest.Replace(' ', ','), FramePhases.Said.Replace(' ', ',') + FramePhases.Marked));
        }
        double storm = double.IsNaN(arrived) ? begin + lead : arrived;
        for (int k = 0; k < signs.Length; k++)
            sb.AppendLine(string.Format(Inv, "{0}: {1}", SignNames[k], double.IsNaN(signs[k]) ? "not seen" : signs[k] <= begin + 0.5 ? "already at the start" : string.Format(Inv, "from {0:0} s, {1:0.0} min before the storm", signs[k] - begin, (storm - signs[k]) / 60.0)));
        sb.AppendLine(string.Format(Inv, "frames {0}, over {1} ms {2}; the slowest {3:0.0} ms at {4:0} s ({5:0} s from the storm overhead); from the first sign to the end the slowest {6:0.0} ms at {7:0} s ({8:0} s from the storm overhead)",
            frames, LongFrameMs, over, slowest, slowestAt - begin, slowestAt - storm, slowestFromSign, slowestFromSignAt - begin, slowestFromSignAt - storm));
        sb.AppendLine("frames over 16.6 ms (s from the start:ms, gc, our dearest parts):" + longFrames);
        End(sb);
    }

    IEnumerator Settled(StringBuilder sb, string what, long[] since, bool skipTheSettingFrame)
    {
        if (skipTheSettingFrame) yield return null;
        float settleFrom = GameClock.Time, slowest = 0f, slowestAt = 0f;
        string dearestThen = "";
        while (GameClock.Time - settleFrom < Settle)
        {
            yield return null;
            float ms = GameClock.FrameTookSeconds * 1000f;
            string dearest = Cost.DearestSince(ref since, 3, 1.0, ms > LongFrameMs);
            if (ms <= slowest) continue;
            slowest = ms;
            slowestAt = GameClock.Time - settleFrom;
            dearestThen = dearest.Replace(' ', ',') + FramePhases.Said.Replace(' ', ',') + FramePhases.Marked;
        }
        sb.AppendLine(string.Format(Inv, "{0}: the slowest frame in the {1:0} s after it {2:0.0} ms, {3:0.0} s after it {4}", what, Settle, slowest, slowestAt, dearestThen));
    }

    IEnumerator Deed(StringBuilder sb)
    {
        FramePhases.Install();
        long[] since = new long[64];
        Cost.DearestSince(ref since, 0, double.MaxValue, false);
        var dock = IslandPlan.Home(Village.Instance.seed).DockHead;
        var was = Pace.Settings.weatherStart;
        WorldDeeds.Do(WorldDeeds.Deed.Storm, 0f, dock);
        bool comes = Pace.Settings.weatherStart != was;
        yield return null;
        float pressFrame = GameClock.FrameTookSeconds * 1000f;
        sb.AppendLine(string.Format(Inv, "the Debug page's \"a storm in 10 minutes\" at the dock: {0}; the frame it was pressed in {1:0.0} ms", comes ? "it comes" : "none comes", pressFrame));
        yield return Settled(sb, "after the press", since, false);
    }

    static void Sign(double[] signs, int k, bool on, double now)
    {
        if (on && double.IsNaN(signs[k])) signs[k] = now;
    }

    static void TieTheRaft(StringBuilder sb)
    {
        Boat raft = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft) raft = b;
        if (raft == null) return;
        Bollard best = null;
        float d = float.MaxValue;
        var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
        foreach (var post in Bollard.All)
        {
            float e = (post.Top - bow).magnitude;
            if (e < d) { d = e; best = post; }
        }
        if (best == null) return;
        var flat = new Vector3(bow.x - best.Top.x, 0f, bow.z - best.Top.z);
        var shift = new Vector3(best.Top.x, bow.y, best.Top.z) + flat.normalized * 3f - bow;
        var p = raft.Body.position + shift;
        raft.Body.position = p;
        raft.transform.position = p;
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.MakeFast(best, 3f);
        sb.AppendLine("the raft made fast to post " + best.Index + " on 3 m of line");
    }

    void End(StringBuilder sb)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
        File.WriteAllText(file, sb.ToString());
        Debug.Log("STORM ARRIVAL done: " + file);
        Application.Quit();
    }

    static IEnumerator Wait(float seconds)
    {
        float from = GameClock.Time;
        while (GameClock.Time - from < seconds) yield return null;
    }
}
