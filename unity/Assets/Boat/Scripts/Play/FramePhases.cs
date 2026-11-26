using System.Diagnostics;
using System.Text;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;

// Each whole frame's time by the player loop's phases (T83, T81): the engine's start of a frame, its early update, the physics steps (how many, and all they cost), the updates before ours, ours, the late ones, then the end of the frame split where the drawing is: the engine's late work up to rendering (draw), the rendering itself on the main thread (render), handing the frame to the render thread and the screen (present), the rest of the frame (after) and the wait for the last frame's presentation at the next frame's start (wait); with what of ours cost most in that frame and each part's dearest single frame (Cost.InAFrame, in the bench's costs file). The frame meter names the frame before a long one by it, so a long frame's cause is told from the steps caught up after it, and matches it to the engine's own timing of that frame (Began) once that comes in.
public static class FramePhases
{
    public const int Count = 11;
    static readonly string[] Names = { "start", "early", "physics", "pre", "update", "late", "draw", "render", "present", "after", "wait" };
    static readonly long[] at = new long[Count];
    static readonly double[] last = new double[Count];
    static long[] costsAt = new long[0];
    static long frameStart = -1;
    static int steps;
    static bool installed;

    public static int Steps { get; private set; }
    public static long Began { get; private set; }
    public static double Ms { get; private set; }
    public static string Dearest { get; private set; } = "";
    public static double LongerThan = 10.0;

    public static double Phase(int i) => last[i];

    public static double StallMs;
    public static int StepsAfterStall { get; private set; } = -1;
    public static double MsAfterStall { get; private set; } = -1.0;
    static int stallCounting;

    static void Stall()
    {
        Mark(4);
        if (StallMs <= 0.0) return;
        long until = Stopwatch.GetTimestamp() + (long)(StallMs * Stopwatch.Frequency / 1000.0);
        StallMs = 0.0;
        StepsAfterStall = -1;
        MsAfterStall = -1.0;
        while (Stopwatch.GetTimestamp() < until) { }
        stallCounting = 2;
    }

    static readonly string[] Watched = { "Present", "WaitFor", "Shader", "PipelineState", "Upload", "CreateGPUProgram", "AwakeFromLoad", "GC.Collect", "Readback", "Flush", "Fence", "Residen" };
    static readonly System.Collections.Generic.List<(string name, ProfilerRecorder recorder)> markers = new();

    static void WatchMarkers()
    {
        if (!UnityEngine.Debug.isDebugBuild) return;
        var all = new System.Collections.Generic.List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(all);
        foreach (var h in all)
        {
            var d = ProfilerRecorderHandle.GetDescription(h);
            if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue;
            foreach (var w in Watched)
                if (d.Name.Contains(w)) { markers.Add((d.Name, new ProfilerRecorder(h, 8, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.StartImmediately))); break; }
        }
        UnityEngine.Debug.Log($"FRAME PHASES watching {markers.Count} markers: {string.Join(", ", markers.ConvertAll(m => m.name))}");
    }

    public static string Marked
    {
        get
        {
            if (markers.Count == 0) return "";
            var sb = new StringBuilder();
            foreach (var (name, r) in markers)
            {
                if (!r.Valid) continue;
                long most = 0;
                for (int i = 0; i < r.Count; i++) most = System.Math.Max(most, r.GetSample(i).Value);
                if (most >= 500000) sb.Append(sb.Length == 0 ? "|" : ",").Append(name.Replace(' ', '_')).Append(':').Append((most / 1e6).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
            }
            return sb.Length > 0 ? sb.Append('|').ToString() : "";
        }
    }

    public static string Said
    {
        get
        {
            if (Ms <= 0.0) return "";
            var sb = new StringBuilder("{before:");
            sb.Append(Ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append("_steps:").Append(Steps);
            for (int i = 0; i < Count; i++)
                if (last[i] >= 0.5) sb.Append('_').Append(Names[i]).Append(':').Append(last[i].ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
            return sb.Append(Dearest).Append('}').ToString();
        }
    }

    public static void Install()
    {
        if (installed) return;
        installed = true;
        WatchMarkers();
        var loop = PlayerLoop.GetCurrentPlayerLoop();
        Hook(ref loop, typeof(Initialization), StartOfFrame);
        Hook(ref loop, typeof(EarlyUpdate), () => Mark(1));
        Hook(ref loop, typeof(FixedUpdate), Step);
        Hook(ref loop, typeof(PreUpdate), () => Mark(3));
        Hook(ref loop, typeof(Update), Stall);
        Hook(ref loop, typeof(PreLateUpdate), () => Mark(5));
        Hook(ref loop, typeof(PostLateUpdate), () => Mark(6));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.FinishFrameRendering), () => Mark(7));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.PresentAfterDraw), () => Mark(8));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.PlayerSendFramePostPresent), () => Mark(9));
        Hook(ref loop, typeof(TimeUpdate), () => Mark(10));
        PlayerLoop.SetPlayerLoop(loop);
    }

    static void Hook(ref PlayerLoopSystem loop, System.Type phase, PlayerLoopSystem.UpdateFunction run)
    {
        var subs = loop.subSystemList;
        for (int i = 0; i < subs.Length; i++)
        {
            if (subs[i].type != phase) continue;
            var inner = subs[i].subSystemList ?? new PlayerLoopSystem[0];
            var more = new PlayerLoopSystem[inner.Length + 1];
            more[0] = new PlayerLoopSystem { type = typeof(FramePhases), updateDelegate = run };
            System.Array.Copy(inner, 0, more, 1, inner.Length);
            subs[i].subSystemList = more;
            return;
        }
    }

    static void HookBefore(ref PlayerLoopSystem loop, System.Type phase, System.Type before, PlayerLoopSystem.UpdateFunction run)
    {
        var subs = loop.subSystemList;
        for (int i = 0; i < subs.Length; i++)
        {
            if (subs[i].type != phase) continue;
            var inner = subs[i].subSystemList ?? new PlayerLoopSystem[0];
            int at = System.Array.FindIndex(inner, s => s.type == before);
            if (at < 0) return;
            var more = new PlayerLoopSystem[inner.Length + 1];
            System.Array.Copy(inner, 0, more, 0, at);
            more[at] = new PlayerLoopSystem { type = typeof(FramePhases), updateDelegate = run };
            System.Array.Copy(inner, at, more, at + 1, inner.Length - at);
            subs[i].subSystemList = more;
            return;
        }
    }

    static void Mark(int phase) => at[phase] = Stopwatch.GetTimestamp();

    static void Step()
    {
        if (steps == 0) Mark(2);
        steps++;
    }

    static void StartOfFrame()
    {
        long now = Stopwatch.GetTimestamp();
        if (frameStart >= 0)
        {
            double tick = 1000.0 / Stopwatch.Frequency;
            for (int i = 0; i < Count; i++)
            {
                if (at[i] == 0) { last[i] = 0.0; continue; }
                long end = now;
                for (int j = i + 1; j < Count; j++) if (at[j] != 0) { end = at[j]; break; }
                last[i] = (end - at[i]) * tick;
            }
            Ms = (now - frameStart) * tick;
            Steps = steps;
            Began = frameStart;
            Dearest = Cost.InAFrame(ref costsAt, 4, 0.5, Ms > LongerThan);
            if (stallCounting > 0 && --stallCounting == 0)
            {
                StepsAfterStall = Steps;
                MsAfterStall = Ms;
            }
        }
        System.Array.Clear(at, 0, Count);
        steps = 0;
        frameStart = now;
        at[0] = now;
    }
}
