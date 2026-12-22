using System.Globalization;
using System.Text;

// What a storm met at the village writes (out of StormArrival, R47, B71): when each of the weather's signs first came and when the storm came overhead, every frame over LongFrameMs with what of ours cost most in it, the slowest frame and the slowest from the first sign, and the report's lines; StormArrival runs the build, sets the weather and reads each frame.
public sealed class StormArrivalLog
{
    public const float LongFrameMs = 16.6f, Settle = 15f;
    public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public static readonly string[] SignNames = { "cirrus", "the high veil", "the grey veil", "the storm overhead past 0.5" };

    readonly double[] signs = new double[SignNames.Length];
    readonly StringBuilder longFrames = new();
    public double Arrived { get; private set; } = double.NaN;
    int frames, over;
    float slowest, slowestFromSign;
    double slowestAt, slowestFromSignAt;

    public StormArrivalLog()
    {
        for (int k = 0; k < signs.Length; k++) signs[k] = double.NaN;
    }

    public static string Begins(double arrives, double weatherStart, double begin, double lead) =>
        string.Format(Inv, "the village's first storm of a new world at {0:0} s; the weather's start set to {1:0.000} s at {2:0.0} s of the world's clock, so it comes {3:0} s on", arrives, weatherStart, begin, lead);

    public static bool Goes(double arrived, double world, double after) => double.IsNaN(arrived) || world < arrived + after;

    public static bool TooLong(double world, double begin, double lead, double after) => world > begin + lead + after + 600.0;

    public bool Frame(float ms, double now, bool cirrus, bool high, bool mid, bool storm)
    {
        Sign(0, cirrus, now);
        Sign(1, high, now);
        Sign(2, mid, now);
        Sign(3, storm, now);
        if (double.IsNaN(Arrived) && !double.IsNaN(signs[3])) Arrived = signs[3];
        frames++;
        if (ms > slowest) { slowest = ms; slowestAt = now; }
        bool signed = !double.IsNaN(signs[0]) || !double.IsNaN(signs[1]) || !double.IsNaN(signs[2]);
        if (signed && ms > slowestFromSign) { slowestFromSign = ms; slowestFromSignAt = now; }
        if (ms <= LongFrameMs) return false;
        over++;
        return true;
    }

    public void Long(string line) => longFrames.Append(line);

    public static string LongFrame(double since, float ms, bool collected, string dearest, string phases) =>
        string.Format(Inv, " {0:0.0}:{1:0.0}{2}{3}{4}", since, ms, collected ? "gc" : "", dearest.Replace(' ', ','), phases);

    void Sign(int k, bool on, double now)
    {
        if (on && double.IsNaN(signs[k])) signs[k] = now;
    }

    public void Report(StringBuilder sb, double begin, double lead)
    {
        double storm = double.IsNaN(Arrived) ? begin + lead : Arrived;
        for (int k = 0; k < signs.Length; k++)
            sb.AppendLine(string.Format(Inv, "{0}: {1}", SignNames[k], double.IsNaN(signs[k]) ? "not seen" : signs[k] <= begin + 0.5 ? "already at the start" : string.Format(Inv, "from {0:0} s, {1:0.0} min before the storm", signs[k] - begin, (storm - signs[k]) / 60.0)));
        sb.AppendLine(string.Format(Inv, "frames {0}, over {1} ms {2}; the slowest {3:0.0} ms at {4:0} s ({5:0} s from the storm overhead); from the first sign to the end the slowest {6:0.0} ms at {7:0} s ({8:0} s from the storm overhead)",
            frames, LongFrameMs, over, slowest, slowestAt - begin, slowestAt - storm, slowestFromSign, slowestFromSignAt - begin, slowestFromSignAt - storm));
        sb.AppendLine("frames over 16.6 ms (s from the start:ms, gc, our dearest parts):" + longFrames);
    }

    public static string Settled(string what, float slowest, float slowestAt, string dearestThen) =>
        string.Format(Inv, "{0}: the slowest frame in the {1:0} s after it {2:0.0} ms, {3:0.0} s after it {4}", what, Settle, slowest, slowestAt, dearestThen);
}
