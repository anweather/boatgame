using System;

// How many shader forms are made ready in this frame (WarmAhead): as many as fit the time a frame has for it by the dearest of late, few at first and never more than one more than the time before; what a frame took beyond its time is paid back by frames that make none. What a batch cost is the greater of what the call held and how much longer the frame was than a frame that made none, which is why one frame in Breath makes none.
public sealed class WarmPace
{
    public const double FrameMs = 4.0, DarkMs = 8.0;
    public const int Breath = 8;
    const double Forgets = 0.85, Follows = 0.2;

    double each = FrameMs, owed, usual;
    int before, streak;

    public double Longest { get; private set; }
    public int Over { get; private set; }

    public double Beyond(double frameMs) => usual <= 0.0 ? 0.0 : Math.Max(0.0, frameMs - usual);

    public void Quiet(double frameMs)
    {
        if (frameMs > 0.0) usual = usual <= 0.0 ? frameMs : usual + (frameMs - usual) * Follows;
    }

    public int Next(double budget, int most)
    {
        if (owed > 0.0)
        {
            owed -= budget;
            streak = 0;
            return 0;
        }
        if (++streak >= Breath)
        {
            streak = 0;
            return 0;
        }
        int fit = (int)Math.Floor(budget / Math.Max(each, 1e-3));
        return Math.Max(1, Math.Min(Math.Min(fit, before + 1), most));
    }

    public void Took(double ms, int forms, double budget)
    {
        if (forms <= 0) return;
        before = forms;
        each = Math.Max(ms / forms, each * Forgets);
        owed = Math.Max(0.0, ms - budget);
        Longest = Math.Max(Longest, ms);
        if (ms > budget) Over++;
    }
}
