// The weather's plain figures as a sailor feels, hears and sees them, where no quick test looks: how fast a wind of each strength blows and which way, a dead calm, the breeze's hours, a storm's name by its size, how thunder is heard by its distance, stars all round the sky, the sky's hours, the debug panel's steps, and an old save's world.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WeatherAsFeltTests
{
    [Test]
    public void AGaleBlowsTwentyMetresASecondTheWayItIsSaidTo()
    {
        var gale = SeaWeather.OfWind(4f);
        gale.windToward = new Vector2(0f, -3f);
        Assert.AreEqual("gale", gale.Name);
        Assert.AreEqual(20f, gale.WindSpeed, 1e-4f);
        Assert.AreEqual(20f, gale.Wind.magnitude, 1e-3f);
        Assert.AreEqual(-20f, gale.Wind.z, 1e-3f);
        Assert.AreEqual(16.5f, SeaWeather.OfWind(3.5f).WindSpeed, 1e-4f, "half way from a strong wind to a gale");
        Assert.AreEqual("hurricane", SeaWeather.OfWind(6f).Name);
        Assert.AreEqual("hurricane", SeaWeather.OfWind(7f).Name, "nothing is stronger");
        Assert.AreEqual(37f, SeaWeather.OfWind(7f).WindSpeed, 1e-4f);
    }

    [Test]
    public void InADeadCalmNothingBlowsAndALightAirIsFelt()
    {
        var calm = SeaWeather.OfWind(0f);
        Assert.AreEqual(1f, calm.FeltSpeed, 1e-4f, "a breath");
        calm.still = 1f;
        Assert.AreEqual(0f, calm.FeltSpeed, 1e-4f, "dead still");
        Assert.AreEqual(4f, SeaWeather.OfWind(1f).FeltSpeed, 1e-4f);
        Assert.AreEqual(2.5f, SeaWeather.OfWind(0.5f).FeltSpeed, 1e-4f);
    }

    [Test]
    public void TheSeaIsNeverBelowFlatHoweverFarItLagsTheWind()
    {
        var w = SeaWeather.OfWind(3f);
        w.seaBelow = 1f;
        Assert.AreEqual(2f, w.SeaStrength, 1e-4f);
        w.seaBelow = 5f;
        Assert.AreEqual(0f, w.SeaStrength);
    }

    [Test]
    public void ABreezeBlowsBetweenItsHoursEvenAcrossMidnightAndNotOutsideThem()
    {
        Assert.AreEqual(0f, LandAndSeaBreeze.Hump(20f, 21f, 3f, 7f));
        Assert.Greater(LandAndSeaBreeze.Hump(23f, 21f, 3f, 7f), 0f);
        Assert.AreEqual(1f, LandAndSeaBreeze.Hump(3f, 21f, 3f, 7f), 1e-3f, "its height after midnight");
        Assert.Greater(LandAndSeaBreeze.Hump(6f, 21f, 3f, 7f), 0f);
        Assert.AreEqual(0f, LandAndSeaBreeze.Hump(8f, 21f, 3f, 7f));
        Assert.AreEqual(0f, LandAndSeaBreeze.Hump(12f, 9f, 9f, 9f), "a breeze with no hours never blows");
    }

    [Test]
    public void AStormIsCalledLightMiddlingOrGreatByItsSize()
    {
        Assert.AreEqual("light", Storms.Kind(0.2f));
        Assert.AreEqual("middling", Storms.Kind(0.5f));
        Assert.AreEqual("great", Storms.Kind(0.9f));
    }

    [Test]
    public void NearLightningCracksAndFarOnlyRumbles()
    {
        bool was = NewSounds.On;
        NewSounds.On = false;
        try
        {
            float Loud(string name, float distance) => ThunderSound.Heard(distance, 0.0).Where(h => h.name == name).Select(h => h.loud).DefaultIfEmpty(0f).First();
            Assert.AreEqual(1f, Loud(ThunderSound.Crack, 300f), 1e-4f);
            Assert.AreEqual(0.5f, Loud(ThunderSound.Crack, 1400f), 1e-4f);
            Assert.AreEqual(0f, Loud(ThunderSound.Crack, 3000f));
            Assert.AreEqual(1f, Loud(ThunderSound.Rumble, 1400f), 1e-4f);
            Assert.AreEqual(0.2f, Loud(ThunderSound.Rumble, 11000f), 1e-4f, "far off, faint");
            NewSounds.On = true;
            StringAssert.StartsWith("Thunder: near", ThunderSound.Heard(500f, 0.0)[0].name);
            StringAssert.StartsWith("Thunder: middle", ThunderSound.Heard(3000f, 0.0)[0].name);
            StringAssert.StartsWith("Thunder: far", ThunderSound.Heard(9000f, 0.0)[0].name);
        }
        finally
        {
            NewSounds.On = was;
        }
    }

    [Test]
    public void StarsLieEvenlyAllRoundTheSky()
    {
        var stars = NightStars.Scatter(1);
        Assert.Greater(stars.Count, 1000);
        var ways = new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        foreach (float within in new[] { 20f, 40f })
        {
            var near = ways.Select(w => stars.Count(s => Vector3.Angle(s.place, w) < within)).ToArray();
            double mean = near.Average();
            foreach (int n in near) Assert.That(n / mean, Is.InRange(0.8, 1.2), $"within {within} degrees: {string.Join(" ", near)}");
        }
    }

    [Test]
    public void TheWorldsClockBeginsAtTheStartHourAndADayLaterItIsThatHourAgain()
    {
        var pace = PaceSettings.Default;
        Assert.AreEqual(pace.startHour, Fog.HourOf(0.0, pace), 1e-3f);
        Assert.AreEqual((pace.startHour + 6f) % 24f, Fog.HourOf(pace.DaySeconds / 4.0, pace), 1e-3f);
        Assert.AreEqual(pace.startHour, Fog.HourOf(3 * pace.DaySeconds, pace), 1e-3f);
        Assert.AreEqual((pace.startHour + 18f) % 24f, Fog.HourOf(-pace.DaySeconds / 4.0, pace), 1e-3f, "before the clock began");
    }

    [Test]
    public void ACalmsSignsComeItsSignMinutesBeforeIt()
    {
        var pace = PaceSettings.Default;
        pace[Calm.CalmSignMinutes] = 4f;
        Assert.AreEqual(240f, Calm.Weather.Lead(pace));
    }

    [Test]
    public void AHostsDialStepsUpAndDownAndStopsAtItsEnds()
    {
        var days = Storms.StormDays;
        Assert.IsNotNull(days.steps);
        float first = days.steps[0], last = days.steps[days.steps.Length - 1];
        float v = first;
        for (int k = 1; k < days.steps.Length; k++)
        {
            Assert.AreEqual(days.steps[k], v = days.Up(v));
            Assert.AreEqual(days.steps[k - 1], days.Down(v));
        }
        Assert.AreEqual(last, days.Up(last));
        Assert.AreEqual(first, days.Down(first));
        float between = 0.5f * (days.steps[1] + days.steps[2]);
        Assert.AreEqual(days.steps[2], days.Up(between), "from between two, the next one up");
        Assert.AreEqual(days.steps[1], days.Down(between));
        var minutes = Storms.StormMinutes;
        Assert.AreEqual(5f, minutes.Up(4f));
        Assert.AreEqual(3f, minutes.Down(4f));
        Assert.AreEqual(minutes.most, minutes.Up(minutes.most));
        Assert.AreEqual(minutes.least, minutes.Down(minutes.least));
    }

    [Test]
    public void ASaveFromBeforeTheWorldHadItsOwnSizeIsOnAWorldTheEarthsSize()
    {
        var record = PaceSettings.Default.Record;
        var kept = new List<PaceRecord.Named> { new PaceRecord.Named { name = Storms.StormDays.name, value = 2f } };
        Assert.AreEqual(WorldShapes.EarthKm, PaceSettings.Of(record, kept)[WorldRadius.Km]);
        kept.Add(new PaceRecord.Named { name = WorldRadius.Km.name, value = 2500f });
        Assert.AreEqual(2500f, PaceSettings.Of(record, kept)[WorldRadius.Km]);
    }
}
