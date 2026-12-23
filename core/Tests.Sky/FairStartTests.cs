// A new world begins fair on every seed (FairStart): at the starting island, on the first crossing and at the village the sky is blue with heaped clouds for the first half hour, the world's own wind blows steadily for the village, one storm stands far off and never nears, no fog or calm comes, no front fades in over the crew as it ends, and nothing jumps while the seed's own weather takes over.
using NUnit.Framework;
using UnityEngine;

public class FairStartTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 77, 1288 };

    const double Fair = 30 * 60.0, HeapsCover = 0.36, Torn = 0.235;

    static Vector2[] Places(int seed)
    {
        var home = IslandPlan.Home(seed).DockHead;
        var wreck = IslandPlan.Wreck(seed).dockFrom;
        return new[] { wreck, 0.5f * (wreck + home), home };
    }

    static WeatherAhead.Moment At(int seed, Vector2 at, double world, WeatherCells.Systems s) => WeatherAhead.At(seed, at, world, PaceSettings.Default, 0f, Sky.DefaultLatitude, s);

    [Test]
    public void TheFirstHalfHourIsBlueWithHeapedCloudsOnEverySeed()
    {
        var s = new WeatherCells.Systems();
        foreach (int seed in Seeds)
            foreach (var at in Places(seed))
                for (double t = 0.0; t <= Fair; t += 120.0)
                {
                    var m = At(seed, at, t, s);
                    var l = m.local.Seen;
                    string where = $"seed {seed} at {at}, {t / 60.0:0} min";
                    Assert.That(l.humidity * 0.9, Is.InRange(FairStart.Driest * 0.9f - 1e-4, HeapsCover * 1.21), where + ": heaps with blue between");
                    Assert.Less(l.overcast, Torn, where + ": no deck");
                    Assert.Less(Mathf.Max(l.high, Mathf.Max(l.mid, Mathf.Max(l.rainSheet, l.stratus))), 0.3f, where + ": no veil, rain or low grey");
                    Assert.AreEqual(0f, m.fog, where + ": no fog");
                    Assert.AreEqual(0f, m.calm, where + ": no calm");
                    WeatherCells.Fronts(at, s, out float warm, out float cold);
                    Assert.That(float.IsNaN(warm) && float.IsNaN(cold), where + ": no front");
                }
    }

    [Test]
    public void TheWorldsOwnWindBlowsSteadilyForTheVillage()
    {
        var s = new WeatherCells.Systems();
        foreach (int seed in Seeds)
        {
            var places = Places(seed);
            var way = places[2] - places[0];
            foreach (var at in places)
                for (double t = 0.0; t <= Fair; t += 120.0)
                {
                    var own = At(seed, at, t, s).own;
                    Assert.Less(Vector2.Angle(own, way), 5f, $"seed {seed}, {t / 60.0:0} min");
                    Assert.AreEqual(IslandPlan.BreezeStrength, WeatherCells.Strength(own.magnitude), 0.01f, "as hard as the starting wind");
                }
        }
    }

    [Test]
    public void OneStormStandsFarOffAndNeverNears()
    {
        var s = new WeatherCells.Systems();
        foreach (int seed in Seeds)
        {
            var home = IslandPlan.Home(seed).DockHead;
            float nearest = float.MaxValue;
            bool stormed = false;
            for (double t = 60.0; t <= 25 * 60.0; t += 60.0)
            {
                WeatherCells.Now(seed, t, PaceSettings.Default, home, s);
                int seen = 0;
                for (int i = 0; i < s.cellCount; i++)
                {
                    float off = (s.cells[i].at - home).magnitude;
                    if (s.cells[i].intensity < 0.3f || off > WeatherHereNow.NearestReach) continue;
                    seen++;
                    nearest = Mathf.Min(nearest, off);
                    stormed |= s.cells[i].storm > 0.9f && off < 26000f;
                }
                Assert.AreEqual(1, seen, $"seed {seed}, {t / 60.0:0} min: one storm");
                Assert.AreEqual(0f, WeatherCells.StormAt(home, s));
            }
            Assert.Greater(nearest, 19000f, $"seed {seed}");
            Assert.That(stormed, $"seed {seed}: it storms where it is seen");
        }
    }

    [Test]
    public void NothingJumpsAsTheSeedsOwnWeatherTakesOver()
    {
        var s = new WeatherCells.Systems();
        foreach (int seed in Seeds)
        {
            var at = IslandPlan.Home(seed).DockHead;
            var last = At(seed, at, Fair - 60.0, s);
            for (double t = Fair - 50.0; t <= Fair + FairStart.HandsOver + 60.0; t += 10.0)
            {
                var m = At(seed, at, t, s);
                string when = $"seed {seed}, {t:0} s";
                Assert.Less(Mathf.Abs(m.local.humidity - last.local.humidity), 0.06f, when);
                Assert.Less(Mathf.Abs(m.local.overcast - last.local.overcast), 0.06f, when);
                Assert.Less((m.own - last.own).magnitude, 3f, when);
                Assert.Less(m.local.rainSheet, 0.3f, when + ": no rain out of a fair sky");
                last = m;
            }
        }
    }

    [Test]
    public void AtNoughtTheWorldBeginsUnderTheStartsOwnLowAsBefore()
    {
        var pace = PaceSettings.Default;
        pace[FairStart.Minutes] = 0f;
        var s = new WeatherCells.Systems();
        var home = IslandPlan.Home(1).DockHead;
        Assert.Greater(WeatherAhead.At(1, home, 750.0, pace, 0f, Sky.DefaultLatitude, s).local.rainSheet, 0.9f);
        Assert.IsFalse(FairStart.On(pace));
    }

    [Test]
    public void AWorldBegunFartherIntoItsWeatherHasNoFairStart()
    {
        var pace = PaceSettings.Default;
        pace.weatherStart = 10.0 * pace.DaySeconds;
        Assert.AreEqual(0f, FairStart.Share(Vector2.zero, pace.Weather(0.0), pace));
        Assert.AreEqual(1f, FairStart.Share(Vector2.zero, 0.0, PaceSettings.Default));
    }
}
