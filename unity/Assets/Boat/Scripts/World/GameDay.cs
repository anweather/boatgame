// The game's day in minutes of play (the owner's ruling, 2026-11-25, said once here when K17's pace met K22's economy, K27's provisions and G03's fish): the world's clock counts seconds of play; one game day is 20 minutes of it (a new world's pace, a board's day, a village's day of jobs, the economy's step, a day of a hireling's wages, a day of provisions); deadlines and spoiling are minutes of play, and a fresh fish keeps 90 of them, about four and a half game days.
public static class GameDay
{
    public const float Minutes = 20f, FreshFishMinutes = 90f;
    public const double Seconds = Minutes * 60.0;

    public static double Of(double seconds) => seconds / Seconds;
}
