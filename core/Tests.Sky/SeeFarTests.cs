using NUnit.Framework;
using UnityEngine;

// How far you see (B242, the user's playtest of 0.0.10: "way too much fog"): the distance where a dark shape is half lost, on a dry clear day, a damp grey one, under a storm's dark and rain, in the haze before a fog, a quarter and half way into a fog and at its thickest, now and as it was before B242 (kept here); clear and grey days, the fog's haze and its thin edge see about twice as far or more, half way in about one and a half times, a fog's thickest is still the setting, and near home a fog site rests every other period.
public class SeeFarTests
{
    static class Before
    {
        public static float Seen(float d, float humidity, float dark, float rain, float fogDensity)
        {
            float reach = Mathf.Lerp(30000f, 9000f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.9f, humidity)));
            float felt = Mathf.Max(Air.Clear * Mathf.Lerp(1f, 4f, Mathf.Max(dark, rain * 0.7f)), fogDensity);
            float extra = Mathf.Sqrt(Mathf.Max(0f, felt * felt - Air.Clear * Air.Clear));
            return Mathf.Exp(-d / reach) * Mathf.Exp(-(extra * d) * (extra * d));
        }

        public static float FogDensity(float share, float fogSee)
        {
            float clearSee = 1.73f / Air.Clear, thick = Mathf.Min(fogSee, clearSee);
            float look = Mathf.Pow(share, 1.5f);
            return look > 0f ? 1.73f / (clearSee * Mathf.Pow(thick / clearSee, look)) : 0f;
        }
    }

    static float HalfLost(System.Func<float, float> seen)
    {
        float lo = 0f, hi = 200000f;
        for (int i = 0; i < 60; i++)
        {
            float mid = 0.5f * (lo + hi);
            if (seen(mid) > 0.5f) lo = mid;
            else hi = mid;
        }
        return lo;
    }

    static float FogDensityNow(float share, float fogSee)
    {
        float look = Mathf.Pow(share, 1.5f);
        return look > 0f ? 1.73f / Fog.DrawnSee(look, 1.73f / Air.Clear, fogSee) : 0f;
    }

    static float Now(float humidity, float dark, float rain, float share, float fogSee)
    {
        var air = Air.Of(Air.Clear, dark, rain, humidity, FogDensityNow(share, fogSee), share, 0f, 0f, Color.white);
        return HalfLost(air.Seen);
    }

    static float Then(float humidity, float dark, float rain, float share, float fogSee) =>
        HalfLost(d => Before.Seen(d, humidity, dark, rain, Before.FogDensity(share, fogSee)));

    [Test]
    public void ClearAndGreyDaysAndTheHazeSeeTwiceAsFarAndAFogsThickestIsTheSetting()
    {
        var pace = PaceSettings.Default;
        float see = pace[Fog.FogSee];
        float haze = Mathf.Log(Fog.Clear / Fog.HazeSee) / Mathf.Log(Fog.Clear / see);
        var days = new (string what, float humidity, float dark, float rain, float share, float least)[]
        {
            ("a dry clear day", 0.25f, 0f, 0f, 0f, 1.9f),
            ("a middling day", 0.55f, 0f, 0f, 0f, 1.9f),
            ("a damp grey day", 0.9f, 0f, 0f, 0f, 1.9f),
            ("a grey day under a storm's edge", 0.7f, 0.3f, 0f, 0f, 1.9f),
            ("a storm's dark and rain", 0.9f, 0.8f, 0.8f, 0f, 1.9f),
            ("the haze before a fog", 0.6f, 0f, 0f, haze, 1.9f),
            ("a quarter way into a fog", 0.8f, 0f, 0f, 0.25f, 1.9f),
            ("half way into a fog", 0.8f, 0f, 0f, 0.5f, 1.4f),
        };
        foreach (var d in days)
        {
            float then = Then(d.humidity, d.dark, d.rain, d.share, see), now = Now(d.humidity, d.dark, d.rain, d.share, see);
            TestContext.Out?.WriteLine($"{d.what}: half lost at {then:0} m before B242, {now:0} m now ({now / then:0.00} times)");
            Assert.That(now / then, Is.GreaterThanOrEqualTo(d.least), d.what);
        }
        float thickThen = Then(0.9f, 0f, 0f, 1f, see), thickNow = Now(0.9f, 0f, 0f, 1f, see);
        TestContext.Out?.WriteLine($"a fog's thickest: half lost at {thickThen:0.0} m before B242, {thickNow:0.0} m now");
        Assert.That(thickNow, Is.EqualTo(thickThen).Within(thickThen * 0.02f));
        Assert.That(Fog.DrawnSee(1f, 1.73f / Air.Clear, see), Is.EqualTo(see).Within(0.01f));
        Assert.That(Fog.DrawnSee(0f, 1.73f / Air.Clear, see), Is.EqualTo(Fog.Clear));
    }

    [Test]
    public void NearHomeAFogSiteRestsEveryOtherPeriodAndFarOutNever()
    {
        var pace = PaceSettings.Default;
        var home = IslandPlan.Home(1).centre;
        var far = home + new Vector2(40000f, 0f);
        Assert.That(Fog.RestsNearHome(1, home, 1, pace), Is.True);
        Assert.That(Fog.RestsNearHome(1, home, 2, pace), Is.False);
        Assert.That(Fog.RestsNearHome(1, far, 1, pace), Is.False);
        Assert.That(Fog.RestsNearHome(1, far, 2, pace), Is.False);
    }
}
