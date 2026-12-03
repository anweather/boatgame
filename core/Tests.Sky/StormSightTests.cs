// Storm towers in sight from home (B132, B211): over two of the storms' periods (three game days before K17, 90 minutes of play since) from the village and the hilltop, how many towers (middling and great storms' clouds built over 0.3, not the light ones' showers) stand within 40 km, with and without the stormy seas' own, and the share of the time with none, one, two or more.
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "asks for the home islands of seeds 1, 2 and 3 in turn, and IslandPlan keeps one seed's home: beside a fixture on seed 1 each ask makes the island again under its lock, and the run never ends")]
public class StormSightTests
{
    const float SightKm = 40f;
    const double Periods = 2.0, Step = 10.0;

    public struct Seen
    {
        public int samples, none, one, more, most;
        public double towersTime, showersTime;
    }

    public static Seen Count(int seed, Vector2 place, PaceSettings pace, bool anySize, bool seas)
    {
        var seasAt = Storms.SeasMiddle(seed, pace);
        var all = new WeatherCells.Systems();
        var seen = new Seen();
        double from = Storms.QuietSeconds(pace), span = Periods * Storms.Period(pace);
        for (double t = from; t < from + span; t += Step)
        {
            Storms.Gather(seed, pace.Weather(t), pace, place, SightKm * 1000f, all);
            int towers = 0, showers = 0;
            for (int n = 0; n < Storms.Count(all); n++)
            {
                var site = all.sites[n];
                if (site.towers < WeatherAhead.TowersAt || (site.at - place).magnitude > SightKm * 1000f) continue;
                if (!seas && Storms.Seas(site.ground, seasAt, pace) > 0f) continue;
                if (anySize || Storms.Tower(site.size)) towers++;
                else showers++;
            }
            seen.samples++;
            if (towers == 0) seen.none++;
            else if (towers == 1) seen.one++;
            else seen.more++;
            seen.most = Mathf.Max(seen.most, towers);
            seen.towersTime += towers;
            seen.showersTime += showers;
        }
        return seen;
    }

    static string Say(string where, Seen s) => string.Format(CultureInfo.InvariantCulture,
        "{0}: towers in sight none {1:0.0}%, one {2:0.0}%, two or more {3:0.0}%, most at once {4}, on average {5:0.00} towers and {6:0.00} showers",
        where, 100.0 * s.none / s.samples, 100.0 * s.one / s.samples, 100.0 * s.more / s.samples, s.most, s.towersTime / s.samples, s.showersTime / s.samples);

    static readonly Vector2 HillTopSeed1 = new(-15f, 357f);

    [Test]
    public void FromHomeOneTowerAtATimeAndNoneMostOfTheTime()
    {
        var pace = PaceSettings.Default;
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var places = seed == 1 ? new[] { ("village", IslandPlan.Home(seed).DockHead), ("hilltop", HillTopSeed1) } : new[] { ("village", IslandPlan.Home(seed).DockHead) };
            foreach (var (name, at) in places)
            {
                var all = Count(seed, at, pace, false, true);
                TestContext.Out?.WriteLine(Say("seed " + seed + " " + name + ", the stormy seas too", all));
                Assert.That(all.most, Is.LessThanOrEqualTo(2), "seed " + seed + " " + name + ", the stormy seas too");
                Assert.That((double)all.none / all.samples, Is.GreaterThanOrEqualTo(0.5), "seed " + seed + " " + name + ", the stormy seas too");
                var s = Count(seed, at, pace, false, false);
                TestContext.Out?.WriteLine(Say("seed " + seed + " " + name + ", the stormy seas left out", s));
                Assert.That(s.most, Is.LessThanOrEqualTo(2), "seed " + seed + " " + name);
                Assert.That((double)s.none / s.samples, Is.GreaterThanOrEqualTo(0.5), "seed " + seed + " " + name);
                Assert.That((double)s.none / s.samples, Is.LessThan(0.9), "seed " + seed + " " + name);
            }
        }
    }
}
