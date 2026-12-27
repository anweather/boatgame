// Everybody asks one place where the sun is (SlowSun, -slow-sun): with the sun slowed, the pace's hour at a place, the sky's local hour, the people's, the weather ahead's, the weather here's, the winds' own and the fog's agree to a tenth of a degree; the fogs come in the dawn, the calms at noon and the afternoon's storms in the afternoon by the slowed sun; the stop at dusk, the hour moved by hand and the switch's words; and with it off nothing moves.
using System;
using NUnit.Framework;
using UnityEngine;

public sealed class SlowSunAgreesTests
{
    const float TenthOfADegree = 0.1f;

    static PaceSettings Paced(float times, float nights = SlowSun.Even)
    {
        var pace = PaceSettings.Default;
        (pace[SunPace.Slow], pace[SunPace.NightPace]) = (times, nights);
        return pace;
    }

    [TearDown]
    public void TheEvenSunAgain() => Pace.Use(PaceSettings.Default);

    static float Apart(float hour, float other) => Mathf.Abs(Mathf.DeltaAngle(hour * 15f, other * 15f));

    [TestCase(SlowSun.Even)]
    [TestCase(SlowSun.NightsQuicker)]
    public void EverybodyAgreesWhereTheSunIs(float nights)
    {
        var pace = Paced(SlowSun.Asked, nights);
        Pace.Use(pace);
        Assert.IsTrue(SlowSun.Now.On, "the world's own pace is the world's own sun");
        var talk = new TalkSettings();
        var systems = new WeatherCells.Systems();
        foreach (float east in new[] { 0f, 7000f, -23000f, 60000f })
        {
            var place = World.HomeCentre + new Vector2(east, 1500f);
            float latitude = Warmth.Latitude(place.y);
            for (double world = 0.0; world < pace.DaySeconds; world += 23.0)
            {
                float hour = pace.HourAt(world, 0f, place);
                Assert.That(Apart(hour, (float)(pace.DaysAt(world, 0f, place) % 1.0 * 24.0)), Is.LessThan(TenthOfADegree), "the days");
                Assert.That(Apart(hour, Warmth.LocalHour(pace.HourAt(world, 0f), place.x)), Is.LessThan(TenthOfADegree), "the sky's and the warmth's");
                Assert.That(Apart(hour, talk.HourAt(world, place)), Is.LessThan(TenthOfADegree), "the people's");
                Assert.That(Apart(hour, (float)(AfternoonStorms.LocalDays(Storms.Clock(pace.Weather(world), pace), pace, 0f, place.x) % 1.0 * 24.0)), Is.LessThan(TenthOfADegree), "the afternoon storms'");
                if (east == 0f) Assert.That(Apart(hour, Fog.HourOf(Storms.Clock(pace.Weather(world), pace), pace)), Is.LessThan(TenthOfADegree), "the fog's");
            }
            for (double world = 100.0; world < pace.DaySeconds; world += 171.0)
            {
                var ahead = WeatherAhead.At(1, place, world, pace, 0f, latitude, systems);
                Assert.That(Apart(ahead.hour, pace.HourAt(world, 0f, place)), Is.LessThan(TenthOfADegree), "the weather ahead's");
                Assert.That(ahead.sunHeight, Is.EqualTo(Sky.SunDirection(talk.HourAt(world, place), latitude).y).Within(TenthOfADegree * Mathf.Deg2Rad), "the sun over the people");
            }
        }
    }

    [TestCase(SlowSun.Even)]
    [TestCase(SlowSun.NightsQuicker)]
    public void TheMoonAndTheStarsKeepTheirPlaceBesideTheSun(float nights)
    {
        var pace = Paced(SlowSun.Asked, nights);
        for (double world = 0.0; world < 8.0 * pace.DaySeconds; world += 37.0)
        {
            double days = pace.Days(world, 0f);
            float hour = pace.HourAt(world, 0f), month = (float)(days / 8.0 % 1.0);
            float behind = Mathf.Repeat(hour - 12f - (hour - 12f - month * 24f), 24f);
            Assert.That(Apart(behind, (float)(days / 8.0 % 1.0 * 24.0)), Is.LessThan(TenthOfADegree));
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(NightStars.Turned(hour), (float)(days % 1.0 * 360.0))), Is.LessThan(TenthOfADegree));
        }
    }

    [TestCase(SlowSun.Even)]
    [TestCase(SlowSun.NightsQuicker)]
    public void TheFogsComeInTheDawnAndTheCalmsAtNoonByTheSlowedSun(float nights)
    {
        var pace = Paced(SlowSun.Asked, nights);
        int dawn = 0, noon = 0;
        for (long i = -2; i <= 2; i++)
            for (long j = -2; j <= 2; j++)
                for (long g = 0; g < 4; g++)
                {
                    var site = Fog.SiteOf(1, new Vector2((float)((i + j * 0.5) * Fog.Spacing(pace)), j * Fog.Spacing(pace) * 0.8660254f), pace);
                    var fog = Fog.Plan(1, i, j, g, site, pace);
                    if (double.IsNaN(fog.start) || fog.why != Fog.AtDawn) continue;
                    float hour = pace.HourAt(pace.WorldAt(fog.start * pace.weatherPace), 0f, site);
                    Assert.That(hour, Is.InRange(Fog.DawnHour + Fog.DawnFrom - 0.02f, Fog.DawnHour + Fog.DawnFrom + Fog.DawnSpan + 0.02f));
                    dawn++;
                }
        Assert.That(dawn, Is.GreaterThan(3));
        float south = Warmth.WallLine - Warmth.CoastFromWall * 1000f + 4000f;
        for (long i = -3; i <= 3; i++)
            for (long g = 0; g < 4; g++)
            {
                var site = new Vector2(i * 9000f, south);
                var calm = Calm.Plan(1, i, 0, g, site, pace, 0f);
                if (double.IsNaN(calm.start)) continue;
                if (Apart(pace.HourAt(pace.WorldAt(calm.start * pace.weatherPace), 0f, site), Calm.NoonHour) < TenthOfADegree) noon++;
            }
        Assert.That(noon, Is.GreaterThan(3));
    }

    [TestCase(SlowSun.Even)]
    [TestCase(SlowSun.NightsQuicker)]
    public void DawnAndDuskStopARestAndTheHourMovedByHandLandsWhereAsked(float nights)
    {
        var pace = Paced(SlowSun.Asked, nights);
        double dusk = PassingTime.NextLight(0.0, pace, 0f), dawn = PassingTime.NextLight(dusk + 1.0, pace, 0f);
        if (nights == SlowSun.Even) Assert.That(dusk, Is.EqualTo(PassingTime.NextLight(0.0, PaceSettings.Default, 0f)).Within(1e-6), "the sun sets when it did");
        for (double world = 0.0; world < 3.0 * pace.DaySeconds; world += 41.0)
        {
            double light = PassingTime.NextLight(world, pace, 0f);
            Assert.That(light - world, Is.InRange(1e-9, pace.DaySeconds * 0.6), "the next, never one gone by or skipped");
            Assert.That(Mathf.Repeat(pace.HourAt(light, 0f) + 1f, 12f), Is.EqualTo(7f).Within(0.001f));
        }
        Assert.That(pace.HourAt(dusk, 0f), Is.EqualTo(18f).Within(0.001f));
        Assert.That(pace.HourAt(dawn, 0f), Is.EqualTo(6f).Within(0.001f));
        for (double world = 0.0; world < pace.DaySeconds; world += 61.0)
            foreach (float by in new[] { -0.5f, 0.5f, 7f, 23f })
            {
                float shift = 3f + pace.ShiftBy(by, world, 3f, 5000f);
                var place = new Vector2(World.HomeCentre.x + 5000f, 0f);
                float x = place.x;
                Assert.That(Apart(pace.HourAt(world, 3f + pace.ShiftBy(by, world, 3f, x), place), pace.HourAt(world, 3f, place) + by), Is.LessThan(TenthOfADegree));
                Assert.That(float.IsFinite(shift));
            }
    }

    [Test]
    public void TheSwitchNeedsNoNumberAndASaveOrAHostSaysWhichSun()
    {
        PaceSettings Of(params string[] words) => PaceSettings.FromFlags(words, "-", PaceSettings.Default, out _);
        Assert.AreEqual(3f, Of("Boat.exe", "-slow-sun")[SunPace.Slow]);
        Assert.AreEqual(3f, Of("Boat.exe", "-slow-sun", "-aboard")[SunPace.Slow]);
        Assert.AreEqual(2f, Of("Boat.exe", "-slow-sun", "2")[SunPace.Slow]);
        Assert.AreEqual(1f, Of("Boat.exe", "-aboard")[SunPace.Slow]);
        Assert.AreEqual(SlowSun.NightsQuicker, Of("Boat.exe", "-slow-sun", "-short-nights")[SunPace.NightPace]);
        Assert.AreEqual(1f, Of("Boat.exe", "-slow-sun")[SunPace.NightPace], "off unless asked for");
        var mine = Of("Boat.exe", "-slow-sun");
        Assert.AreEqual(1f, PaceSettings.Default.FilledFrom(mine)[SunPace.Slow], "the host's even sun is the crew's");
        var older = PaceSettings.Default;
        older[SunPace.Slow] = 0f;
        Assert.AreEqual(3f, older.FilledFrom(mine)[SunPace.Slow], "a save from before takes the world's");
    }

    [Test]
    public void OffNothingMoves()
    {
        var pace = PaceSettings.Default;
        Assert.IsFalse(pace.Sun.On);
        for (double world = 0.0; world < 3.0 * pace.DaySeconds; world += 7.3)
        {
            double days = world / (pace.dayMinutes * 60.0) + (pace.startHour + 1.7f) / 24.0;
            Assert.AreEqual(days, pace.Days(world, 1.7f));
            Assert.AreEqual((float)(days % 1.0 * 24.0), pace.HourAt(world, 1.7f));
            Assert.AreEqual(Mathf.Repeat((float)(days % 1.0 * 24.0) + Warmth.HoursEast(9000f), 24f), pace.HourAt(world, 1.7f, new Vector2(9000f, 0f)));
        }
        Assert.AreEqual(0.5f, pace.ShiftBy(0.5f, 700.0, 0f, 100f));
    }
}
