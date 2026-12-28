using NUnit.Framework;
using UnityEngine;

// Tomorrow's kite (TomorrowsKite): the wind it stands in is, to the bit, the wind there is a day later, whoever asks and in whatever order; the two kites differ to the eye on most days; how a kite stands by the wind's speed; and a sheet hung where tomorrow's wind blows outward is never lost a day later.
public class TomorrowsKiteTests
{
    static readonly Vector2 Peak = World.HomeCentre + new Vector2(Mathf.Sin(206f * Mathf.Deg2Rad), Mathf.Cos(206f * Mathf.Deg2Rad)) * 53500f;

    static double At(int day, double hour) => WeatherAhead.DayBegins(day, PaceSettings.Default) + hour / 24.0 * PaceSettings.Default.DaySeconds;

    [Test]
    public void WhatItStandsInTodayIsTheWindThereIsTomorrow()
    {
        var pace = PaceSettings.Default;
        WeatherCells.Systems one = new(), other = new();
        for (int day = 30; day < 36; day++)
            foreach (double hour in new[] { 9.0, 15.0 })
            {
                var told = TomorrowsKite.Tomorrow(1, Peak, At(day, hour), pace, one);
                TomorrowsKite.Now(1, Peak, At(day, hour) + 77.0, pace, other);
                var came = TomorrowsKite.Now(1, Peak, At(day + 1, hour), pace, other);
                Assert.That(told.speed, Is.EqualTo(came.speed));
                Assert.That(told.toward, Is.EqualTo(came.toward));
                Assert.That(told.storm, Is.EqualTo(came.storm));
            }
    }

    [Test]
    public void TheTwoDifferToTheEyeOnMostDays()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        int apart = 0;
        for (int day = 4; day < 24; day++)
            if (TomorrowsKite.Apart(TomorrowsKite.Now(1, Peak, At(day, 15.0), pace, s), TomorrowsKite.Tomorrow(1, Peak, At(day, 15.0), pace, s))) apart++;
        Assert.That(apart, Is.InRange(8, 19));
    }

    [Test]
    public void ItHangsInNoWindClimbsInOneAndIsPressedFlatterInAGale()
    {
        Assert.That(TomorrowsKite.Rise(0f), Is.EqualTo(TomorrowsKite.HangsAt));
        Assert.That(TomorrowsKite.Flies(2f), Is.False);
        Assert.That(TomorrowsKite.Flies(6f), Is.True);
        Assert.That(TomorrowsKite.Rise(12f), Is.EqualTo(TomorrowsKite.StandsAt));
        Assert.That(TomorrowsKite.Rise(30f), Is.InRange(TomorrowsKite.LeastStands, TomorrowsKite.StandsAt - 5f));
        Assert.That(TomorrowsKite.Rise(100f), Is.EqualTo(TomorrowsKite.LeastStands));
    }

    [Test]
    public void ASheetHungWhereTheBlueKitePointsIsStillThereADayLater()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var sides = new[] { Vector2.up, Vector2.right, Vector2.down, Vector2.left };
        int lostByToday = 0;
        for (int day = 4; day < 24; day++)
        {
            var today = TomorrowsKite.Now(1, Peak, At(day, 15.0), pace, s);
            var tomorrow = TomorrowsKite.Tomorrow(1, Peak, At(day, 15.0), pace, s);
            var came = TomorrowsKite.Now(1, Peak, At(day + 1, 15.0), pace, s);
            Assert.That(TomorrowsKite.Lost(came, Best(sides, tomorrow.toward)), Is.False);
            if (TomorrowsKite.Lost(came, Best(sides, today.toward))) lostByToday++;
        }
        Assert.That(lostByToday, Is.GreaterThan(3));
        Assert.That(TomorrowsKite.Dry(0.5f), Is.EqualTo(0f));
        Assert.That(TomorrowsKite.Dry(1f), Is.EqualTo(1f));
    }

    static Vector2 Best(Vector2[] sides, Vector2 toward)
    {
        var best = sides[0];
        foreach (var side in sides)
            if (Vector2.Dot(side, toward) > Vector2.Dot(best, toward)) best = side;
        return best;
    }
}
