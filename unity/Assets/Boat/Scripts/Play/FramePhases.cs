using System.Text;

// Each whole frame's time by the player loop's phases (T83, T81): the engine's start of a frame, its early update, the physics steps (how many, and all they cost), the updates before ours, ours, the late ones, then the end of the frame split where the drawing is: the engine's late work up to rendering (draw), the rendering itself on the main thread (render), handing the frame to the render thread and the screen (present), the rest of the frame (after) and the wait for the last frame's presentation at the next frame's start (wait); with what of ours cost most in that frame and each part's dearest single frame (Cost.InAFrame, in the bench's costs file). The frame meter names the frame before a long one by it, so a long frame's cause is told from the steps caught up after it, and matches it to the engine's own timing of that frame (Began) once that comes in. What was spent before the first picture, while the scene woke, is kept apart (BeforeTheFirst), and a long stop names many of its parts (710).
public sealed partial class FramePhases
{
    public static readonly FramePhases Now = new();

    public const int Count = 11;
    static readonly string[] Names = { "start", "early", "physics", "pre", "update", "late", "draw", "render", "present", "after", "wait" };
    readonly long[] at = new long[Count];
    readonly double[] last = new double[Count];
    long[] costsAt = new long[0];
    long frameStart = -1;
    int steps;

    public int Steps { get; private set; }
    public long Began { get; private set; }
    public double Ms { get; private set; }
    public string Dearest { get; private set; } = "";
    public string BeforeTheFirst { get; private set; } = "";
    public double LongerThan = 10.0, LongestSoFar;
    bool measured;

    public double Phase(int i) => last[i];

    const int Present = 8, Wait = 10;
    public const double LongStopMs = 300.0;
    public const int NamedInAStop = 4, NamedInALongStop = 24;

    public double Worked => Ms - last[Present] - last[Wait];

    public double StallMs;
    public int StepsAfterStall { get; private set; } = -1;
    public double MsAfterStall { get; private set; } = -1.0;
    int stallCounting;

    public long StallUntil(long now, long ticksASecond)
    {
        long until = now + (long)(StallMs * ticksASecond / 1000.0);
        StallMs = 0.0;
        StepsAfterStall = -1;
        MsAfterStall = -1.0;
        return until;
    }

    public void StallCounts() => stallCounting = 2;

    public string Said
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

    public void MarkAt(int phase, long now) => at[phase] = now;

    public void StepAt(long now)
    {
        if (steps == 0) MarkAt(2, now);
        steps++;
    }

    public void FrameStarts(long now, long ticksASecond)
    {
        if (frameStart >= 0)
        {
            double tick = 1000.0 / ticksASecond;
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
            Dearest = Cost.InAFrame(ref costsAt, Ms >= LongStopMs ? NamedInALongStop : NamedInAStop, 0.5, Ms > (measured ? LongerThan : System.Math.Max(LongerThan, LongestSoFar)));
            if (stallCounting > 0 && --stallCounting == 0)
            {
                StepsAfterStall = Steps;
                MsAfterStall = Ms;
            }
        }
        else BeforeTheFirst = Cost.InAFrame(ref costsAt, NamedInALongStop, 1.0, true);
        System.Array.Clear(at, 0, Count);
        steps = 0;
        frameStart = now;
        at[0] = now;
    }
}
