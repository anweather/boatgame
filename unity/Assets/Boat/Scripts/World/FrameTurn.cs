using System;

// A share of a frame for work done in parts (#1647): Spent says, before the next part, whether this frame's milliseconds are gone; the one who asks then yields, and says Again as the next frame's begin.
public sealed class FrameTurn
{
    readonly double seconds;
    readonly Func<double> clock;
    double from;

    public FrameTurn(double ms, Func<double> clock)
    {
        seconds = ms / 1000.0;
        this.clock = clock;
        Again();
    }

    public bool Spent => clock() - from >= seconds;

    public void Again() => from = clock();
}
