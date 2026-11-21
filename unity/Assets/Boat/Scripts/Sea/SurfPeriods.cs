// The surf's periods that the sea's waves need (B06, T08): the shortest surf period and the ratio between one and the next, apart from Surf.cs's Unity maths so the .NET build (core/) has them too.
public static partial class Surf
{
    public const float FirstPeriod = 2.5f, PeriodRatio = 1.25f;
    public const int WashesKept = 4096;

    public static double WashCount(double time, double period)
    {
        double whole = System.Math.Floor(time / period);
        return whole - System.Math.Floor(whole / WashesKept) * WashesKept;
    }
}
