using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Afternoon thunderstorms over hot islands (W25, D57): the hot south's high islands storm on about half their afternoons, from 14 to 17 h of their own hour with their towers building from late morning and gone by dusk; the cold and the middle never; none in sight of home, and none anywhere in the first hour of play.
[NonParallelizable]
public class AfternoonStormsTests
{
    const int Seed = 1;

    static List<AfternoonStormsMeasureTests.Isle> building;

    static List<AfternoonStormsMeasureTests.Isle> Building()
    {
        if (building != null) return building;
        AfternoonStormsMeasureTests.Periods = 6.0;
        var all = AfternoonStormsMeasureTests.Islands(Seed);
        building = all.FindAll(x => x.builds);
        AfternoonStormsMeasureTests.Overhead(Seed, building, PaceSettings.Default);
        return building;
    }

    [Test]
    public void TheHotSouthBuildsTheColdAndTheMiddleNever()
    {
        Assert.AreEqual(0f, AfternoonStorms.Heat(World.HomeCentre));
        Assert.AreEqual(0f, AfternoonStorms.Heat(new Vector2(0f, Warmth.WallLine - 30000f)));
        Assert.AreEqual(1f, AfternoonStorms.Heat(new Vector2(0f, Warmth.WallLine - 100000f)));
        var isles = Building();
        Assert.Greater(isles.Count, 50);
        foreach (var x in isles)
        {
            Assert.Greater(x.fromWall, Warmth.HomeFromWall, "only south of home");
            Assert.Greater(x.fromHome, 20f, "beyond the storm sites home sees together");
            Assert.IsTrue(AfternoonStorms.Builds(new IslandSeen(x.plan).kind));
        }
    }

    [Test]
    public void TheHottestStormOnAboutHalfTheirAfternoonsAndNoMoreAtOtherHours()
    {
        float afternoon = 0f, all = 0f;
        int n = 0;
        foreach (var x in Building())
        {
            if (AfternoonStorms.Heat(x.plan.centre) < 1f) continue;
            afternoon += x.stormAfternoon;
            all += x.storm;
            n++;
        }
        afternoon /= n;
        all /= n;
        TestContext.Out?.WriteLine($"{n} of the hottest islands: a storm overhead {100f * all:0.0}% of the time, {100f * afternoon:0.0}% of their afternoons");
        Assert.Greater(afternoon, 0.35f);
        Assert.Less(afternoon, 0.65f);
        Assert.Less(all, 0.2f);
    }

    [Test]
    public void NoneInTheFirstHourOfPlay()
    {
        var pace = PaceSettings.Default;
        foreach (var x in Building())
        {
            long j = (long)System.Math.Round(x.plan.centre.y / (Storms.Spacing * 0.8660254f)), i = (long)System.Math.Round(x.plan.centre.x / Storms.Spacing - j * 0.5), c = Storms.Column(i, j);
            for (double t = 0.0; t <= 3600.0; t += 20.0)
            {
                var site = new Storms.Site();
                AfternoonStorms.Raise(Seed, c, c, j, Storms.Clock(pace.Weather(t), pace), pace, 0f, 1f, 1f, ref site);
                Assert.AreEqual(0f, site.towers, $"at {t} s");
            }
        }
    }

    [Test]
    public void TheTowerStandsFromLateMorningTheStormFromTwoToFiveAndGoneByDusk()
    {
        var pace = PaceSettings.Default;
        var x = Building().Find(b => AfternoonStorms.Heat(b.plan.centre) >= 1f);
        long j = (long)System.Math.Round(x.plan.centre.y / (Storms.Spacing * 0.8660254f)), i = (long)System.Math.Round(x.plan.centre.x / Storms.Spacing - j * 0.5), c = Storms.Column(i, j);
        double from = Storms.Clock(pace.Weather(0.0), pace);
        long day = 4;
        while (!AfternoonStorms.Comes(Seed, c, j, day, AfternoonStorms.Share.byDefault, 0.0)) day++;
        double dayStart = from + (day - pace.startHour / 24.0 - Warmth.DaysEast(x.plan.centre.x)) * pace.DaySeconds;
        float At(float hour, out float towers)
        {
            var site = new Storms.Site();
            AfternoonStorms.Raise(Seed, c, c, j, dayStart + hour / 24.0 * pace.DaySeconds, pace, 0f, 1f, 1f, ref site);
            towers = site.towers;
            return site.storm;
        }
        Assert.AreEqual(0f, At(9f, out float t9));
        Assert.AreEqual(0f, t9);
        Assert.AreEqual(0f, At(12.5f, out float t12));
        Assert.Greater(t12, 0.5f);
        Assert.AreEqual(1f, At(15.5f, out float t15), 1e-4f);
        Assert.AreEqual(1f, t15, 1e-4f);
        Assert.AreEqual(0f, At(18.6f, out float t18));
        Assert.AreEqual(0f, t18);
        var held = new Storms.Site();
        AfternoonStorms.Raise(Seed, c, c, j, dayStart + 15.5 / 24.0 * pace.DaySeconds, pace, 0f, 1f, 1f, ref held);
        Assert.AreEqual(x.plan.centre, held.at, "the tower stands over its island");
        Assert.That(held.size, Is.InRange(AfternoonStorms.LeastSize, AfternoonStorms.MostSize));
        var kept = new Storms.Site();
        AfternoonStorms.Raise(Seed, c, c, j, dayStart + 15.5 / 24.0 * pace.DaySeconds, pace, 0f, 0f, 1f, ref kept);
        Assert.AreEqual(0f, kept.towers, "none where the home waters, the lane or the stormy seas keep it");
    }
    [Test]
    public void TheStormKeepsTheSkysHourAfterTheGongOrAWashUpMovesTheDay()
    {
        var pace = PaceSettings.Default;
        const float shift = 8f;
        var x = Building().Find(b => AfternoonStorms.Heat(b.plan.centre) >= 1f);
        long j = (long)System.Math.Round(x.plan.centre.y / (Storms.Spacing * 0.8660254f)), i = (long)System.Math.Round(x.plan.centre.x / Storms.Spacing - j * 0.5), c = Storms.Column(i, j);
        double from = Storms.Clock(pace.Weather(0.0), pace);
        long day = 5;
        while (!AfternoonStorms.Comes(Seed, c, j, day, AfternoonStorms.Share.byDefault, 0.0) || AfternoonStorms.Comes(Seed, c, j, day - 1, AfternoonStorms.Share.byDefault, 0.0)) day++;
        double dayStart = from + (day - (pace.startHour + shift) / 24.0 - Warmth.DaysEast(x.plan.centre.x)) * pace.DaySeconds;
        float StormAt(float shiftedHour, float hourShift)
        {
            var site = new Storms.Site();
            AfternoonStorms.Raise(Seed, c, c, j, dayStart + shiftedHour / 24.0 * pace.DaySeconds, pace, hourShift, 1f, 1f, ref site);
            return site.storm;
        }
        Assert.AreEqual(1f, StormAt(15.5f, shift), 1e-4f, "overhead at 15 h of the sky's shifted hour");
        Assert.AreEqual(0f, StormAt(15.5f + shift, shift), "none at 15 h of the unshifted hour, which is 23 h of the sky's");
        Assert.AreEqual(1f, StormAt(15.5f + shift, 0f), 1e-4f, "with no shift the storm keeps the world's hour");
    }
}
