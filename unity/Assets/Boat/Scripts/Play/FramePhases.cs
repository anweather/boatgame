using System.Diagnostics;
using System.Text;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

// Each whole frame's time by the player loop's phases (T83): the engine's start of a frame, its early update, the physics steps (how many, and all they cost), the updates before ours, ours, the late ones and the drawing up to the next frame, with what of ours cost most in that frame and each part's dearest single frame (Cost.InAFrame, in the bench's costs file); the frame meter names the frame before a long one by it, so a long frame's cause is told from the steps caught up after it.
public static class FramePhases
{
    public const int Count = 7;
    static readonly string[] Names = { "start", "early", "physics", "pre", "update", "late", "draw" };
    static readonly long[] at = new long[Count];
    static readonly double[] last = new double[Count];
    static long[] costsAt = new long[0];
    static long frameStart = -1;
    static int steps;
    static bool installed;

    public static int Steps { get; private set; }
    public static double Ms { get; private set; }
    public static string Dearest { get; private set; } = "";
    public static double LongerThan = 10.0;

    public static double Phase(int i) => last[i];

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
        var loop = PlayerLoop.GetCurrentPlayerLoop();
        Hook(ref loop, typeof(Initialization), StartOfFrame);
        Hook(ref loop, typeof(EarlyUpdate), () => Mark(1));
        Hook(ref loop, typeof(FixedUpdate), Step);
        Hook(ref loop, typeof(PreUpdate), () => Mark(3));
        Hook(ref loop, typeof(Update), () => Mark(4));
        Hook(ref loop, typeof(PreLateUpdate), () => Mark(5));
        Hook(ref loop, typeof(PostLateUpdate), () => Mark(6));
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
            Dearest = Cost.InAFrame(ref costsAt, 4, 0.5, Ms > LongerThan);
        }
        System.Array.Clear(at, 0, Count);
        steps = 0;
        frameStart = now;
        at[0] = now;
    }
}
