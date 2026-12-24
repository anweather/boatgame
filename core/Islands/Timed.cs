// How long a tool's step takes, in milliseconds, outside the game (the island tool's and the experiments' tables).
using System;
using System.Diagnostics;

public static class Timed
{
    public static double Ms(Action act)
    {
        var clock = Stopwatch.StartNew();
        act();
        return clock.Elapsed.TotalMilliseconds;
    }
}
