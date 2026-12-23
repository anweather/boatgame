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

    [Test]
    public void UnderAGreatStormsDeckTheSkyIsAsDarkAndWetAsTheDarkerOfTheTwo()
    {
        var clear = new WeatherCells.Local { overcast = 0.2f, humidity = 0.3f, rainSheet = 0f, high = 0.1f };
        Assert.AreEqual(0.2f, clear.Seen.overcast);
        var under = clear;
        under.spreadDeck = under.spreadRain = under.spreadAnvil = 1f;
        Assert.AreEqual(0.85f, under.Seen.overcast, 1e-4f);
        Assert.AreEqual(0.9f, under.Seen.humidity, 1e-4f);
        Assert.AreEqual(0.85f, under.Seen.rainSheet, 1e-4f);
        Assert.Greater(under.Seen.high, 0.1f);
        under.overcast = under.humidity = 1f;
        Assert.AreEqual(1f, under.Seen.overcast, "never lighter for the deck");
        Assert.AreEqual(1f, under.Seen.humidity);
    }

    [Test]
    public void AGustIsSeenEightSecondsOffRunningInAndBlowsForFour()
    {
        const double strikes = 100.0;
        Assert.AreEqual(0f, WeatherHereNow.GustComing(91.9, strikes));
        Assert.AreEqual(0.5f, WeatherHereNow.GustComing(96.0, strikes), 1e-4f);
        Assert.AreEqual(1f, WeatherHereNow.GustComing(103.9, strikes));
        Assert.AreEqual(0f, WeatherHereNow.GustComing(104.6, strikes));
        var gust = new WeatherHere.FirstBreeze { gustStrikes = strikes, toward = new Vector2(0f, 3f) };
        var place = new Vector2(40f, 50f);
        Assert.AreEqual(Vector4.zero, WeatherHereNow.SquallOf(91.0, gust, place).at, "no dark patch yet");
        var coming = WeatherHereNow.SquallOf(95.0, gust, place);
        Assert.AreEqual(1f, coming.at.w, 1e-4f);
        Assert.AreEqual(70f, coming.at.z, 1e-3f, "seventy metres off, five seconds away");
        Assert.AreEqual(1f, coming.way.y, 1e-4f);
    }

    static WeatherCells.Systems Towers(params (float east, float built)[] towers)
    {
        var s = new WeatherCells.Systems { cellCount = towers.Length };
        for (int i = 0; i < towers.Length; i++) s.cells[i] = new WeatherCells.Cell { at = new Vector2(1000f + towers[i].east, 2000f), fate = true, intensity = towers[i].built };
        return s;
    }

    [Test]
    public void TheNearestStormIsTheNearestBuiltOneWithinSixtyKilometres()
    {
        var here = new Vector2(1000f, 2000f);
        var near = WeatherHereNow.NearestStorm(here, Towers((-30000f, 0.8f), (20000f, 0.9f), (5000f, 0.1f), (40000f, 1f)));
        Assert.IsTrue(near.any);
        Assert.AreEqual(20f, near.km, 1e-3f);
        Assert.AreEqual(90f, near.bearing, 1e-2f, "due east");
        Assert.AreEqual(21000f, near.at.x, 1e-1f);
        Assert.AreEqual(270f, WeatherHereNow.NearestStorm(here, Towers((-30000f, 0.8f))).bearing, 1e-2f, "due west");
        Assert.IsFalse(WeatherHereNow.NearestStorm(here, Towers((70000f, 1f))).any);
    }

    [Test]
    public void TheForestWearsItsCloudInDampWindAndLosesItInAStorm()
    {
        var forest = IslandsSeen.Forest(1);
        ForestCap.Cap In(float humidity, float wind, float storm = 0f) => ForestCap.Of(forest, new WeatherCells.Local { humidity = humidity, storm = storm }, new Vector2(wind, 0f));
        Assert.AreEqual(1f, In(1f, 12f).amount, 1e-4f);
        Assert.AreEqual(1f, In(1f, 40f).amount, 1e-4f, "whole, never more");
        Assert.AreEqual(0f, In(0f, 12f).amount, 1e-4f, "dry air");
        Assert.AreEqual(0f, In(1f, 12f, 1f).amount, 1e-4f, "lost in the storm's own");
        Assert.That(In(1f, 0f).amount, Is.InRange(0.01f, 0.99f), "thinner with no wind to lift it");
        Assert.AreEqual(ForestCap.StreamShortest, In(1f, 0f).length, 1e-2f);
        Assert.Greater(In(1f, 8f).length, In(1f, 2f).length, "streaming farther in more wind");
        Assert.AreEqual(ForestCap.StreamLongest, In(1f, 200f).length, 1e-2f);
        Assert.AreEqual(1f, In(1f, 5f).downwind.x, 1e-4f);
    }

    [Test]
    public void AGustRunsDownwindWithTheCloudsAtElevenMetresASecond()
    {
        var now = new WindGusts();
        var later = new WindGusts();
        now.Set(1, 500.0);
        later.Set(1, 520.0);
        var way = WeatherCells.Steering(1).normalized * 220f;
        float most = 0f;
        for (int i = 0; i < 40; i++)
        {
            var at = new Vector3(i * 37f, 0f, i * -23f);
            Assert.AreEqual(now.At(at, 0.15f), later.At(at + new Vector3(way.x, 0f, way.y), 0.15f), 2e-3f, "twenty seconds on, 220 metres down the wind");
            most = Mathf.Max(most, Mathf.Abs(now.At(at, 0.15f) - later.At(at, 0.15f)));
        }
        Assert.Greater(most, 0.05f, "and changed where it was");
    }
}
