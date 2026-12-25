// What tells of the first squall before it strikes (SquallSigns, -first-squall-warns): the small gust that passes, the wind that drops, the light, the ribbon, the sound; smaller for a smaller squall, nothing where nothing warns, and the wind without the switch to the bit as it was.
using NUnit.Framework;
using UnityEngine;

public class SquallSignsTests
{
    const double Passes = 100.0, Blows = 140.0;

    static WeatherHere.FirstBreeze Breeze(bool warns, float strength = StartingWind.GustStrength) => new WeatherHere.FirstBreeze
    {
        toward = new Vector2(0.6f, 0.8f), strength = 1.6f, until = double.PositiveInfinity, gustStrikes = Blows, gustStrength = strength, gustLeaves = StartingWind.GustLeaves, warns = warns, smallGust = Passes,
    };

    static float Wind(double t, bool warns, float strength = StartingWind.GustStrength) => WeatherHere.BreezeNow(t, Breeze(warns, strength), true);

    [Test]
    public void WithoutTheSwitchTheWindIsAsItWas()
    {
        for (double t = 80.0; t < 170.0; t += 0.25)
            Assert.AreEqual(StartingWind.Strength(t, Blows, 1.6f, StartingWind.GustStrength, StartingWind.GustLeaves, true), Wind(t, false));
        Assert.AreEqual(1f, SquallSigns.Light(Blows, Breeze(false).Told));
        Assert.IsFalse(SquallSigns.GustSeen(Passes, Breeze(false).Told));
        Assert.AreEqual(0f, SquallSigns.Heard(Blows, Breeze(false).Told));
    }

    [Test]
    public void ASmallGustPassesThenTheWindDropsThenItBlowsAndLeavesAsBefore()
    {
        Assert.AreEqual(1.6f, Wind(Passes - 1.0, true), 1e-5f);
        Assert.AreEqual(1.6f * SquallSigns.GustStrength, Wind(Passes + 1.5, true), 1e-4f);
        Assert.AreEqual(1.6f, Wind(Passes + 10.0, true), 1e-5f);
        Assert.AreEqual(1.6f * SquallSigns.Lull, Wind(Blows - 1.0, true), 1e-4f);
        Assert.AreEqual(StartingWind.GustStrength, Wind(Blows + 2.0, true), 1e-4f);
        Assert.AreEqual(0.8f, Wind(Blows + 10.0, true), 1e-4f);
        float before = Wind(80.0, true);
        for (double t = 80.0; t < 170.0; t += 0.02)
        {
            float now = Wind(t, true);
            Assert.Less(Mathf.Abs(now - before), 0.25f, $"the wind jumps at {t}");
            before = now;
        }
    }

    [Test]
    public void TheSeaDoesNotRememberTheSigns()
    {
        Assert.AreEqual(1.6f, WeatherHere.BreezeNow(Passes + 1.5, Breeze(true), false));
    }

    [Test]
    public void TheSmallGustIsSeenBehindThenUponHerThenRunningOnAhead()
    {
        var told = Breeze(true).Told;
        var place = new Vector2(10f, 20f);
        Assert.IsFalse(SquallSigns.GustSeen(Passes - SquallSigns.GustWarns - 0.1, told));
        Assert.Greater(SquallSigns.SmallGust(Passes - 2.0, told, place, Vector2.up).at.z, 0f);
        Assert.Less(SquallSigns.SmallGust(Passes + 5.0, told, place, Vector2.up).at.z, -50f);
        Assert.Greater(SquallSigns.SmallGust(Passes + 5.0, told, place, Vector2.up).at.w, 1f);
        Assert.AreEqual(Vector4.zero, SquallSigns.SmallGust(Blows, told, place, Vector2.up).at);
    }

    [Test]
    public void TheRibbonIsSnatchedByTheSmallGustThenHangsThenLiftsBackBeforeTheBlow()
    {
        var told = Breeze(true).Told;
        Assert.Greater(SquallSigns.RibbonPulled(Passes + 1.5, told, 3f), 0.95f);
        Assert.AreEqual(0f, SquallSigns.RibbonBack(Passes + 1.5, told));
        Assert.Less(SquallSigns.RibbonPulled(Blows - 4.9, told, 3f), 0.12f);
        Assert.AreEqual(1f, SquallSigns.RibbonBack(Blows - 1.0, told), 1e-4f);
        Assert.Greater(SquallSigns.RibbonPulled(Blows - 1.0, told, 0.5f), 0.7f);
        Assert.AreEqual(0f, SquallSigns.RibbonBack(Blows + 1.0, told));
    }

    [Test]
    public void TheLightGoesAndItIsHeardBeforeItBlows()
    {
        var told = Breeze(true).Told;
        Assert.Less(SquallSigns.Light(Blows - 2.0, told), 0.5f);
        Assert.AreEqual(1f - SquallSigns.GustDims, SquallSigns.Light(Passes + 1.0, told), 1e-4f);
        Assert.AreEqual(1f, SquallSigns.Light(Passes + 10.0, told));
        Assert.Greater(SquallSigns.Heard(Blows - 1.0, told), SquallSigns.Heard(Blows - 5.0, told));
        Assert.Greater(SquallSigns.Heard(Passes, told), 0.2f);
    }

    [Test]
    public void ASmallerSquallHasSmallerSignsAndABreezeNone()
    {
        const float Half = (SquallSigns.SmallestSquall + StartingWind.GustStrength) * 0.5f;
        Assert.Greater(Wind(Blows - 1.0, true, Half), Wind(Blows - 1.0, true));
        Assert.Greater(SquallSigns.Light(Blows - 2.0, Breeze(true, Half).Told), SquallSigns.Light(Blows - 2.0, Breeze(true).Told));
        Assert.AreEqual(1f, SquallSigns.Light(Blows - 2.0, Breeze(true, SquallSigns.SmallestSquall).Told));
        Assert.AreEqual(1.6f, Wind(Passes + 1.5, true, SquallSigns.SmallestSquall), 1e-5f);
    }
}
