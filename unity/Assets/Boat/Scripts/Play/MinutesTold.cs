using System;
using System.Globalization;

// The first minutes after one can move, a line each in the log: how many pictures, how even (the middle one, the slowest in a hundred, the longest), the stops, what was brought in on the game's own thread a picture, what the program asked for and how often it was swept up, how many cores all its threads took together, and what of ours cost most. The machine's own numbers are asked for once a minute; a picture costs a few sums.
public sealed class MinutesTold
{
    public const int Minutes = 5, Buckets = 400;
    public const double Seconds = 60.0, Bucket = 0.25;

    readonly int[] pictures = new int[Buckets + 1];
    int minute, counted, hitches, stalls, sweepsFrom;
    double from = double.NaN, coreFrom, longest, brought, mostBrought;
    long heap, asked;

    public bool Done => minute >= Minutes;

    public string Picture(double ms, double now, double broughtMs, long heapNow, int sweeps, Func<double> coreSeconds, Func<string> dearest)
    {
        if (Done) return null;
        if (double.IsNaN(from)) Begin(now, heapNow, sweeps, coreSeconds(), dearest);
        counted++;
        pictures[(int)Math.Min(ms / Bucket, Buckets)]++;
        if (ms > LongestFrame.HitchMs) hitches++;
        if (ms > LongestFrame.StallMs) stalls++;
        longest = Math.Max(longest, ms);
        brought += broughtMs;
        mostBrought = Math.Max(mostBrought, broughtMs);
        asked += Math.Max(0L, heapNow - heap);
        heap = heapNow;
        if (now - from < Seconds) return null;
        minute++;
        double core = coreSeconds();
        string said = string.Format(CultureInfo.InvariantCulture, "MINUTE {0}: {1:0} pictures a second, half within {2:0.0} ms, 99 in 100 within {3:0.0}, the longest {4:0}; {5} over {6:0} ms, {7} over {8:0}; brought in {9:0.00} ms a picture, {10:0.0} at most; {11:0} MB asked for, swept {12} times; {13:0.0} cores at work; {14}",
            minute, counted / (now - from), Within(0.5), Within(0.99), longest, hitches, LongestFrame.HitchMs, stalls, LongestFrame.StallMs, brought / counted, mostBrought, asked / 1048576.0, sweeps - sweepsFrom, (core - coreFrom) / (now - from), dearest());
        Begin(now, heapNow, sweeps, core, null);
        return said;
    }

    double Within(double share)
    {
        int left = (int)Math.Ceiling(share * counted), k = 0;
        while (k < Buckets && (left -= pictures[k]) > 0) k++;
        return (k + 1) * Bucket;
    }

    void Begin(double now, long heapNow, int sweeps, double core, Func<string> dearest)
    {
        Array.Clear(pictures, 0, pictures.Length);
        (from, heap, sweepsFrom, coreFrom) = (now, heapNow, sweeps, core);
        (counted, hitches, stalls, longest, brought, mostBrought, asked) = (0, 0, 0, 0.0, 0.0, 0.0, 0L);
        dearest?.Invoke();
    }
}
