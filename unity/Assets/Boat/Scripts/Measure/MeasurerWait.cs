using System.Collections;
using UnityEngine;

// The measurers' waits: seconds of the game's clock, of the scaled time Unity waits by, or of real time whatever the game's does.
public static class MeasurerWait
{
    public static IEnumerator Game(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until) yield return null;
    }

    public static IEnumerator Scaled(float seconds) { yield return new WaitForSeconds(seconds); }

    public static IEnumerator Real(float seconds)
    {
        float until = GameClock.RealSeconds + seconds;
        while (GameClock.RealSeconds < until) yield return null;
    }
}
