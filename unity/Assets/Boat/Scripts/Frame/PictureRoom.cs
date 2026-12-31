using System;

// How much room a picture still has for what is brought in (FrameShare.Room): what is left to the length of a picture at 120 a second, or, on a machine whose pictures are longer, to its usual one and the whole budget. What this picture has taken is read from its start (Starts); what the rest of it will take is what the rest of the last ones took, and what they took is told without their waiting for the screen. A stop is followed no further than LongestFollowed, so that one does not count as usual; and where no start was told for a second (Forgotten: nobody tells them any more), the whole budget is there.
public sealed class PictureRoom
{
    public const double PictureMs = 1000.0 / 120.0, LongestFollowed = 50.0, Forgotten = 1000.0;
    const double Follows = 0.1;

    double from = double.NaN, gone, rest, usual;
    bool asked;

    public void Starts(double seconds, double lastMs, double broughtMs)
    {
        if (!double.IsNaN(from) && lastMs > 0.0)
        {
            double others = Math.Clamp(lastMs - (asked ? broughtMs : 0.0), 0.0, LongestFollowed);
            usual = usual <= 0.0 ? others : usual + Follows * (others - usual);
            if (asked) rest += Follows * (Math.Max(0.0, others - gone) - rest);
        }
        (from, asked) = (seconds, false);
    }

    public double Left(double seconds, double broughtMs)
    {
        if (double.IsNaN(from)) return FrameShare.BudgetMs;
        double taken = (seconds - from) * 1000.0 - broughtMs;
        if (taken > Forgotten) return FrameShare.BudgetMs;
        if (!asked) (asked, gone) = (true, taken);
        return Math.Max(PictureMs, usual + FrameShare.BudgetMs) - Math.Max(gone + rest, taken);
    }
}
