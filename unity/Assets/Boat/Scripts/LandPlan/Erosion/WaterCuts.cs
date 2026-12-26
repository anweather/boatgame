using System;

// The one rule of erosion, both clocks' (#1770): much water down a steep bed cuts, more in soil than in soft rock and least in hard; what is cut is carried; where the water slackens it lies down; a bank too steep to stand slumps. Heights are whole numbers, One to a metre. Every sum here gives a whole number under 2^53, kept in a double, so it is exact however a machine or a browser adds: only a division and a root are rounded, both the same everywhere, and both floored at once.
public static class WaterCuts
{
    public const int One = 65536;
    public const double Whole = 1048576.0;
    public const int Plain = 256;

    public static double Root(double square) => Math.Floor(Math.Sqrt(square));

    public static double Force(double softness, double years, double rootOfWater, double link) => Math.Floor(softness * years * rootOfWater / (64.0 * link));

    public static double Cut(double height, double below, double force) => below + Math.Floor((height - below) * Whole / (Whole + force));

    public static double Stands(double below, double link, double steepest) => below + Math.Floor(link * steepest);

    public static double Lies(double load, double drained, double slack) => Math.Min(Math.Floor(load * slack / (256.0 * Math.Max(drained, 1.0))), Math.Floor(load * 0.5));

    public static double Bites(double softness, double rootOfWater, double slope, double share, double withstands) => Math.Max(0.0, Math.Floor(rootOfWater * slope * share / 4096.0) - withstands) * softness;
}
