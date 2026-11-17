using NUnit.Framework;
using UnityEngine;

// The storms of their own (B50): every place meets one about every stormDays, whatever the weather's pace; how long
// one is overhead and how long its signs come before it are as set; none in the quiet start; each comes with its
// signs in order.
public class StormTests
{
    const int Seed = 1;

    static readonly Vector2[] Places =
    {
        Vector2.zero, new(8093f, 18685f), new(-23000f, 4100f), new(51234f, -37777f), new(-3999f, -60001f), new(12000f, 6928f),
    };

    [Test]
    public void EveryPlaceMeetsOneAboutEveryInterval()
    {
        var pace = PaceSettings.Default;
        double span = 40 * pace.StormSeconds;
        foreach (var at in Places)
        {
            var storms = WeatherAhead.Storms(Seed, at, 0.0, span + pace.QuietSeconds, pace);
            Assert.That(storms.Count >= 32 && storms.Count <= 48, $"{storms.Count} storms over {at} in 40 intervals");
            for (int i = 1; i < storms.Count; i++)
                Assert.Less(storms[i].arrives - storms[i - 1].arrives, 2.0 * pace.StormSeconds, $"a gap over {at} at {storms[i].arrives}");
        }
    }

    [Test]
    public void TheWeathersPaceDoesNotHurryTheStorms()
    {
        var one = PaceSettings.Default;
        var two = one;
        two.weatherPace = 2f;
        var at = Places[1];
        var a = WeatherAhead.Storms(Seed, at, 0.0, 6 * 3600.0, one);
        var b = WeatherAhead.Storms(Seed, at, 0.0, 6 * 3600.0, two);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i].arrives, b[i].arrives, 10.0);
    }

    [Test]
    public void AStormLastsAndIsAnnouncedAsSet()
    {
        foreach (var (over, signs) in new[] { (4f, 6f), (2f, 10f) })
        {
            var pace = PaceSettings.Default;
            pace.stormMinutes = over;
            pace.signMinutes = signs;
            var storms = WeatherAhead.Storms(Seed, Places[2], 0.0, 6 * 3600.0, pace);
            Assert.Greater(storms.Count, 5);
            foreach (var st in storms)
            {
                if (double.IsNaN(st.leaves)) continue;
                double lasted = (st.leaves - st.arrives) / 60.0;
                Assert.That(lasted >= over && lasted <= over + 2.0, $"{lasted:0.0} min overhead, set to {over}");
                var seen = WeatherAhead.SignsBefore(Seed, Places[2], st.arrives, pace);
                Assert.IsFalse(seen.Bare, $"the storm at {st.arrives} came bare");
                Assert.IsTrue(seen.InOrder, $"the storm at {st.arrives}: its signs out of order");
                Assert.GreaterOrEqual((st.arrives - seen.First) / 60.0, signs, $"the storm at {st.arrives}");
            }
        }
    }

    [Test]
    public void NoneInTheQuietStart()
    {
        var home = IslandPlan.Home(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        foreach (float days in new[] { 1f, 3f })
        {
            var pace = PaceSettings.Default;
            pace.quietDays = days;
            foreach (var at in new[] { home.DockHead, wreck.dockFrom, Places[1] })
            {
                var storms = WeatherAhead.Storms(Seed, at, 0.0, pace.QuietSeconds + 3 * pace.StormSeconds, pace);
                Assert.Greater(storms.Count, 0);
                Assert.Greater(storms[0].arrives, pace.QuietSeconds, $"none over {at} in {days} quiet days");
            }
        }
    }
}
