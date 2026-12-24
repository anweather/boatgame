using System;
using System.Globalization;

// The longest frame of a session and what it did (#1647): of the frames counted (LongestFrameSaid leaves out the game's opening and a window not in front) the longest is kept with FramePhases' words for it, and how many were over HitchMs. What a frame did is asked for only when it is the longest so far, so an ordinary frame costs a comparison.
public sealed class LongestFrame
{
    public const double HitchMs = 33.0, StallMs = 100.0;

    public double Ms { get; private set; }
    public double At { get; private set; }
    public string Did { get; private set; } = "";
    public int Frames { get; private set; }
    public int Hitches { get; private set; }
    public int Stalls { get; private set; }

    public void Frame(double ms, double at, Func<string> did)
    {
        Frames++;
        if (ms > HitchMs) Hitches++;
        if (ms > StallMs) Stalls++;
        if (ms <= Ms) return;
        (Ms, At) = (ms, at);
        Did = did();
    }

    public string Said => Frames == 0 ? "LONGEST FRAME none counted: the game ended in its first minute" : string.Format(CultureInfo.InvariantCulture,
        "LONGEST FRAME {0:0.0} ms, {1:0} s after the start {2}; {3} frames counted after the first minute, {4} over {5:0} ms, {6} over {7:0}", Ms, At, Did, Frames, Hitches, HitchMs, Stalls, StallMs);
}
