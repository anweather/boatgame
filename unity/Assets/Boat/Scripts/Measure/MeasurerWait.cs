using System.Collections;

// The measurers' waits: seconds of the game's clock, or of real time whatever the game's does.
public static class MeasurerWait
{
    public static IEnumerator Game(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until) yield return null;
    }

    public static IEnumerator Real(float seconds)
    {
        float until = GameClock.RealSeconds + seconds;
        while (GameClock.RealSeconds < until) yield return null;
    }
}
