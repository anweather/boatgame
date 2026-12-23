using NUnit.Framework;
using UnityEngine;

// Calm (B59): over 60 hours at the village, the first crossing's middle and three places 20 km apart (across20, across40, across60) none meets a storm overhead or a storm's sign, and calms come at 0.5 to 2 times the set rate in the home waters and on the crossing, at most 2 times in the stormy places (the user, 2026-11-17: a lower rate there); in a calm's middle the wind is under 0.5 m/s and the sail feels under 0.2 m/s, though the waves still take wind level 0's speed (B87), and outside a calm the sail feels the wind level's own speed; the first five calms at the village show their signs in order, the first at least 3 minutes ahead; a calm lasts its settings' minutes and covers a region 6 to 12 km across; calmDays 0 takes them away; and a forced storm's or a bench view's held weather has none.
[Category("Long")]
public class CalmTests
{
    const int Seed = 1;
    const double Hours = 60.0;

    static readonly string[] Places = { "village", "crossing", "across20", "across40", "across60" };

    static readonly string[] Home = { "village", "crossing" };

    static Vector2 Place(string name) => WeatherTables.Place(Seed, PaceSettings.Default, name);

    [Test]
    public void CalmsComeAtTheSetRateNearHomeAndNeverWithAStormOrItsSigns()
    {
        var pace = PaceSettings.Default;
        double span = Hours * 3600.0, set = span / Calm.Period(pace);
        var said = new System.Text.StringBuilder();
        bool rateOk = true;
        foreach (var name in Places)
        {
            var at = Place(name);
            var calms = WeatherKinds.Spells(Calm.Weather, Seed, at, 0.0, span, pace);
            var storms = WeatherAhead.Storms(Seed, at, 0.0, span, pace);
            double rate = calms.Count / set;
            said.Append($"{name}: {calms.Count} calms, {rate:0.00} of the set rate; ");
            if ((System.Array.IndexOf(Home, name) >= 0 && rate < 0.5) || rate > 2.0) rateOk = false;
            foreach (var c in calms)
            {
                double goes = double.IsNaN(c.goes) ? span : c.goes;
                foreach (var st in storms)
                    Assert.IsFalse(st.arrives <= goes && (double.IsNaN(st.leaves) || st.leaves >= c.comes),
                        $"{name}: the calm from {c.comes:0} s meets the storm from {st.arrives:0} s");
                for (double t = c.comes; t <= goes; t += 10.0)
                    Assert.Less(Calm.StormNear(Seed, at, pace.Weather(t), pace, null), WeatherAhead.SignAt, $"{name}: a storm's sign in the calm from {c.comes:0} s, at {t:0} s");
            }
        }
        Assert.IsTrue(rateOk, said.ToString());
    }

    [Test]
    public void TheWindIsDeadInACalmsMiddle()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        foreach (var name in Places)
        {
            var at = Place(name);
            foreach (var c in WeatherKinds.Spells(Calm.Weather, Seed, at, 0.0, Hours * 3600.0, pace))
            {
                if (double.IsNaN(c.goes)) continue;
                var m = WeatherAhead.At(Seed, at, 0.5 * (c.comes + c.goes), pace, 0f, Sky.DefaultLatitude, s);
                Assert.Less(m.wind.magnitude, 0.5f, $"{name}, the calm from {c.comes:0} s");
            }
        }
    }

    [Test]
    public void TheSailFeelsNoWindInACalmsMiddle()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        foreach (var name in Places)
        {
            var at = Place(name);
            foreach (var c in WeatherKinds.Spells(Calm.Weather, Seed, at, 0.0, Hours * 3600.0, pace))
            {
                if (double.IsNaN(c.goes)) continue;
                var m = WeatherAhead.At(Seed, at, 0.5 * (c.comes + c.goes), pace, 0f, Sky.DefaultLatitude, s);
                var felt = new SeaWeather { windStrength = m.strength, still = m.still, windToward = Vector2.up };
                Assert.Less(felt.Wind.magnitude, 0.2f, $"{name}, the calm from {c.comes:0} s");
                Assert.GreaterOrEqual(felt.WindSpeed, SeaWeather.Speeds[0], $"{name}: the waves still take wind level 0's speed at least");
            }
        }
    }

    [Test]
    public void OutsideACalmTheSailFeelsTheWindLevelsSpeed()
    {
        for (float level = 0f; level <= SeaWeather.MaxStrength; level += 0.25f)
        {
            var w = new SeaWeather { windStrength = level, windToward = Vector2.up };
            Assert.AreEqual(w.WindSpeed, w.Wind.magnitude, 1e-4f, $"level {level}");
            w.still = 1f;
            Assert.AreEqual(level >= 1f ? w.WindSpeed : SeaWeather.Speeds[1] * level, w.Wind.magnitude, 1e-4f, $"level {level}, still");
        }
    }

    [Test]
    public void TheFirstFiveAtTheVillageShowTheirSignsInOrder()
    {
        var pace = PaceSettings.Default;
        var at = Place("village");
        var calms = WeatherKinds.Spells(Calm.Weather, Seed, at, 0.0, Hours * 3600.0, pace);
        Assert.GreaterOrEqual(calms.Count, 5);
        for (int k = 0; k < 5; k++)
        {
            var signs = WeatherKinds.SignsBefore(Calm.Weather, Seed, at, calms[k].comes, pace);
            Assert.IsFalse(WeatherKinds.Bare(Calm.Weather, signs), $"calm {k + 1}: a sign missing");
            Assert.IsTrue(WeatherKinds.InOrder(Calm.Weather, signs), $"calm {k + 1}: its signs out of order");
            Assert.GreaterOrEqual(calms[k].comes - WeatherKinds.First(signs), 180.0, $"calm {k + 1}: its first sign");
        }
    }

    [Test]
    public void ACalmLastsItsMinutesOverARegionSixToTwelveKmAcross()
    {
        var pace = PaceSettings.Default;
        var at = Place("village");
        var calms = WeatherKinds.Spells(Calm.Weather, Seed, at, 0.0, Hours * 3600.0, pace);
        foreach (var c in calms)
        {
            if (double.IsNaN(c.goes)) continue;
            Assert.That(c.goes - c.comes, Is.InRange(Calm.LeastOfMost * pace[Calm.CalmMost] * 60.0, pace[Calm.CalmMost] * 60.0 + 30.0), $"the calm from {c.comes:0} s");
        }
        var answer = WeatherTables.Calms(Seed, "village", at, 0.0, 30.0, false, pace, "the default pace", Sky.DefaultLatitude).Split('|');
        Assert.That(float.Parse(answer[21], System.Globalization.CultureInfo.InvariantCulture), Is.GreaterThanOrEqualTo(6f), "the narrowest across");
        Assert.That(float.Parse(answer[22], System.Globalization.CultureInfo.InvariantCulture), Is.LessThanOrEqualTo(12f), "the widest across");
    }

    [Test]
    public void NoneWhenTakenAwayOrHeld()
    {
        var pace = PaceSettings.Default;
        pace[Calm.CalmDays] = 0f;
        Assert.AreEqual(0, WeatherKinds.Spells(Calm.Weather, Seed, Place("village"), 0.0, 6 * 3600.0, pace).Count);
        var s = new WeatherCells.Systems();
        WeatherCells.Hold(Seed, Place("village"), default, s);
        Assert.AreEqual(1f, Calm.Factor(Seed, Place("village"), s.weatherTime, PaceSettings.Default, 0f, s, 5f));
    }
}
