// The days after a night that waited (NightWaits), as the machine that keeps the world has them: a crew at it the whole deep night of the second evening, then nights they lie down through or are awake in; `first-hour <nights> after` says how far behind the sun is from day to day.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class DaysAfter
{
    public const float Shift = -1.5f, Step = 0.25f, LiesDownFrom = 22f, Hurried = 30f, Frame = 1f / 30f;

    public static PaceSettings AsPlayed()
    {
        var pace = PaceSettings.Default;
        pace[SunPace.Slow] = SlowSun.Asked;
        pace[SunPace.NightPace] = SlowSun.NightsQuicker;
        return pace;
    }

    public static IEnumerable<(double world, NightWaits night, bool hurried)> Goes(int nights, bool sleeps)
    {
        var pace = Pace.Settings;
        var night = new NightWaits();
        double world = (pace.Sun.ClockDays(1.0 + 19.6 / 24.0) - (pace.startHour + Shift) / 24.0) * pace.DaySeconds;
        while (true)
        {
            double days = pace.Days(world, Shift + night.Behind);
            if (days > nights) yield break;
            float hour = (float)((days - Math.Floor(days)) * 24.0);
            bool at = days < 2.3, abed = !at && sleeps && (hour > LiesDownFrom || hour < 6f);
            if (at) night.Stirred();
            float seconds = abed ? Hurried * Frame : Step;
            yield return (world, night, abed);
            night.Step(seconds, hour, at, pace.DaySeconds, abed);
            world += seconds;
        }
    }

    public static IEnumerable<string> Of(int nights)
    {
        Pace.Use(AsPlayed());
        foreach (bool sleeps in new[] { true, false })
        {
            int was = 2;
            foreach (var (world, night, _) in Goes(nights, sleeps))
            {
                double days = Pace.Settings.Days(world, Shift + night.Behind);
                if ((int)Math.Floor(days - 0.5) < was) continue;
                was++;
                yield return FormattableString.Invariant($"{(sleeps ? "they lie down" : "they are awake")}, noon of day {was}: the sun is {-night.Behind:0.0} h behind");
            }
        }
    }
}
