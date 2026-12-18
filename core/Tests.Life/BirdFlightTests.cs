// The birds' round fits a day of any length (B51, Life's CLAUDE.md): no flight out or home longer than 2.5 hours of the day, so in a day of 20 minutes a tern fishes about 1.1 km off, and never nearer than 320 m past its island's edge.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "sets the pace's day length, which every bird reads")]
public class BirdFlightTests
{
    static void InADayOf(float minutes, System.Action run)
    {
        var was = Pace.Settings;
        try
        {
            var day = was;
            day.dayMinutes = minutes;
            Pace.Use(day);
            run();
        }
        finally
        {
            Pace.Use(was);
        }
    }

    static List<Colony> Home()
    {
        var all = new List<Colony>();
        Colony.Of(IslandPlan.For(1, 0, 0), all);
        return all;
    }

    [Test]
    public void InADayOfTwentyMinutesATernFishesAboutAKilometreOff()
    {
        InADayOf(20f, () => Assert.That(Colony.Furthest(BirdKind.Tern), Is.EqualTo(1100f).Within(100f)));
    }

    [Test]
    public void AFlightOutTakesNoMoreThanTwoAndAHalfHoursOfTheDay([Values(20f, 48f)] float dayMinutes)
    {
        InADayOf(dayMinutes, () =>
        {
            foreach (var c in Home())
            {
                if (c.kind.hunter) continue;
                if (c.Far > Colony.Furthest(c.kind)) continue;
                Assert.That(c.FlightSeconds / Colony.Hour, Is.LessThanOrEqualTo(Colony.FlightHours + 1e-3f), $"a {c.kind.name}'s flight out in a day of {dayMinutes} minutes");
            }
        });
    }

    [Test]
    public void TheFishingLiesAtLeast320MetresPastTheIslandsEdge([Values(1f, 20f, 48f)] float dayMinutes)
    {
        InADayOf(dayMinutes, () =>
        {
            foreach (var c in Home())
                Assert.That(c.Far, Is.GreaterThanOrEqualTo(c.island.half + 320f), $"a {c.kind.name} in a day of {dayMinutes} minutes");
        });
    }
}
