using System;
using System.Linq;
using System.Threading.Tasks;

// The raft and the ship under full sail, nobody touching a sail, taken by the hardest gust a shower may blow (ShowerWind.Safest) from every side (#1722): does a mast ever go? Sailed by #1142's own trial (BoatsTrial).
public static class Harm
{
    public static void Print()
    {
        float level = WeatherCells.Strength(ShowerWind.Safest), rise = GustFront.RiseMetres / Showers.Drift;
        foreach (bool ship in new[] { false, true })
        {
            var cases = (from course in BoatsTrial.Courses from turn in new[] { -180f, -90f, 0f, 90f } from start in ship ? new[] { 0 } : new[] { 0, 1, 2 } select (course, turn, start)).ToArray();
            var fates = new BoatsTrial.Fate[cases.Length];
            Parallel.For(0, cases.Length, k => fates[k] = BoatsTrial.Sail(ship, cases[k].course, rise, cases[k].turn, level, float.PositiveInfinity, cases[k].start));
            Console.WriteLine($"{(ship ? "ship" : "raft")}: a gust of {ShowerWind.Safest} m/s (level {level:0.00}) up in {rise:0} s, {cases.Length} runs: masts broken {fates.Count(f => f.broken)}, gone over {fates.Count(f => f.over)}, heeled {fates.Max(f => f.heel):0} degrees at most");
        }
    }
}
