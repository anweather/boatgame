// Calms as drifting discs of still air (experiment #1295, behind -calm-discs, off by default): each disc 2 to 8 km across, drifting under 1 m/s, its dead air ending within a few hundred metres; some stand on their own, some are left where a middling or great storm dies; a pure sum of the seed, the clock and the place, the same round the world.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class CalmDiscTests
{
    const int Seed = 1;

    [TearDown]
    public void Off() => CalmDiscs.On = false;

    static List<CalmDiscs.Disc> Seen(int days)
    {
        CalmDiscs.On = true;
        var pace = PaceSettings.Default;
        var all = new List<CalmDiscs.Disc>();
        var near = new List<CalmDiscs.Disc>();
        var known = new HashSet<(double, float)>();
        double from = Storms.QuietSeconds(pace);
        for (double t = from; t < from + days * pace.DaySeconds; t += 300.0)
        {
            CalmDiscs.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, World.HomeCentre, 40000f, near);
            foreach (var d in near)
                if (known.Add((d.start, d.radius))) all.Add(d);
        }
        return all;
    }

    [Test]
    public void OffUnlessAsked() => Assert.IsFalse(CalmDiscs.On);

    [Test]
    public void TwoToEightKmAcrossDriftingUnderAMetreASecond()
    {
        var discs = Seen(10);
        Assert.Greater(discs.Count, 10, "discs within 40 km of home over 10 days");
        int trailing = 0;
        foreach (var d in discs)
        {
            Assert.That(2f * d.radius, Is.InRange(CalmDiscs.LeastAcross, CalmDiscs.MostAcross));
            Assert.Less(d.drift.magnitude, 1f);
            Assert.That(d.lasts, Is.InRange(CalmDiscs.LeastLasts, CalmDiscs.MostLasts));
            if (d.trailing) trailing++;
        }
        Assert.Greater(trailing, 0, "discs left by storms");
        Assert.Less(trailing, discs.Count, "discs of their own");
    }

    [Test]
    public void ItsDeadAirEndsAtASharpEdge()
    {
        var pace = PaceSettings.Default;
        int judged = 0;
        foreach (var d in Seen(10))
        {
            double clock = d.start + 0.5 * d.lasts;
            var mid = d.At(clock);
            var outward = new Vector2(0.6f, 0.8f);
            float within = CalmDiscs.Regional(Seed, mid + outward * (d.radius - 2f * CalmDiscs.Edge), clock * pace.weatherPace, pace);
            float beyond = CalmDiscs.Regional(Seed, mid + outward * (d.radius + 2f * CalmDiscs.Edge), clock * pace.weatherPace, pace);
            if (beyond < 1f) continue;
            Assert.Less(within, 0.01f, "the wind just inside the edge");
            judged++;
        }
        Assert.Greater(judged, 5);
    }

    [Test]
    public void TheSameRoundTheWorld()
    {
        var pace = PaceSettings.Default;
        int calm = 0;
        foreach (var d in Seen(10))
        {
            double clock = d.start + 0.5 * d.lasts, weather = clock * pace.weatherPace;
            foreach (float r in new[] { 0f, 0.9f, 1.1f })
            {
                var at = d.At(clock) + new Vector2(r * d.radius, 0f);
                float here = CalmDiscs.Regional(Seed, at, weather, pace);
                Assert.AreEqual(here, CalmDiscs.Regional(Seed, at, weather, pace));
                Assert.AreEqual(here, CalmDiscs.Regional(Seed, at + new Vector2(World.Around, 0f), weather, pace), 1e-4f);
                if (here < 0.05f) calm++;
            }
        }
        Assert.Greater(calm, 0);
    }

    [Test]
    public void ALeftDiscIsBornWhereAStormDies()
    {
        var pace = PaceSettings.Default;
        var ends = new Storms.End[256];
        int judged = 0;
        foreach (var d in Seen(10))
        {
            if (!d.trailing) continue;
            double ended = d.start - CalmDiscs.Ahead(pace);
            int n = Storms.Ends(Seed, ended - 1.0, ended + 1.0, pace, d.born, 100f, ends);
            bool found = false;
            for (int k = 0; k < n; k++) found |= World.Distance(ends[k].at, d.born) < 1f && System.Math.Abs(ends[k].endsAt - ended) < 1e-3 && ends[k].size >= 1f / 3f;
            Assert.IsTrue(found, $"a storm dying at ({d.born.x:0}, {d.born.y:0}) at {ended:0} s");
            judged++;
        }
        Assert.Greater(judged, 0);
    }
}
