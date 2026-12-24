using System.Collections.Generic;

// What one step on the frame's own thread may hand to the card (#1647): MostMs of a frame, counted and not timed, so that a test on a machine with no Unity holds it. MsAMegabyte is what a megabyte costs to copy into a mesh or a picture and send, from the ice wall's handing over (19.3 MB in 4 to 6 ms on the PC, 0.26 a megabyte at five) with a third more for a slower machine. Bigger things go in Slices.
public static class HandedOver
{
    public const double MostMs = 2.0, MsAMegabyte = 0.35;
    public const int SliceBytes = 1 << 20;

    public static double Ms(long bytes) => bytes / 1048576.0 * MsAMegabyte;

    public static IEnumerable<(int from, int count)> Slices(int count, int bytesEach)
    {
        int most = System.Math.Max(SliceBytes / bytesEach, 1);
        for (int from = 0; from < count; from += most) yield return (from, System.Math.Min(most, count - from));
    }
}
