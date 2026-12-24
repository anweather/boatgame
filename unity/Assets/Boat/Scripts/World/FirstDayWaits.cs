using System;

// The first day waits (GLOSSARY; -first-day-waits, on since D66's list has it): in a new game the sun eases toward an hour past noon, slower and slower and never quite still, until the raft is under way or an hour has been played, so the first crossing, four hours of the sun long, ends at the dock at sunset, with the squall's signs still seen. The wait is a number of hours worked out from the world's clock alone. While it holds, the sky alone carries it (Sky.DayWaits), and the weather's plans, kept by the hour's shift, are left as they are; when it ends it is laid once into the hour's shift, which every save and every joining player already has. The people count their days and hours by the sun's lag too (SlowSun.Now's behind). A shift that is not nought is the sign that the first day is over; a save says whether its day was still waiting, and one that does not say so, as every save of a game without the wait, is loaded with its first day over (Loaded). A world begun later in the day than the sun eases from does not wait.
public static class FirstDayWaits
{
    public const string Asked = "-first-day-waits";

    public const float EasesFrom = 11f, Nears = 13.25f, Over = -0.001f;
    public const double MostSeconds = 3600.0;

    public static double Shown(double even) => even <= EasesFrom ? even : EasesFrom + (Nears - EasesFrom) * (1.0 - Math.Exp(-(even - EasesFrom) / (Nears - EasesFrom)));

    public static float Waits(double world, float startHour, double daySeconds)
    {
        if (startHour > EasesFrom) return 0f;
        double even = startHour + world / daySeconds * 24.0;
        return (float)(Shown(even) - even);
    }

    public static bool Holds(double world, float shift, bool underWay) => shift == 0f && !underWay && world < MostSeconds;

    public static bool Waiting(bool asked, float shift) => asked && shift == 0f;

    public static float Loaded(bool asked, float shift, bool waited) => Waiting(asked, shift) && !waited ? Over : shift;

    public static float Laid(float waits) => Math.Min(waits, Over);
}
