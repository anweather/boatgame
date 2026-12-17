// Fog's share of the time by distance from home (B510): over 40 days of the pace at eight open-sea places on each ring 5, 10, 20 and 40 km round home, sampled every 10 s, a place is in fog where the fog is 0.5 or more, and a fog has gone when it is under 0.1 (a bank's thin edge passing is the same fog); away from home a deeper fog comes as much less often as it lasts longer (Fog.Period by the site's depth), so fog holds under Fog.AwayMost of the time there (B60's once a period at a place; home's sites rest every other period, B242, so home holds about half that), and no fog deeper than home's runs back to back with another over a place (a clear spell between them at least Fog.ClearBetween); home-depth banks meet as they did before.
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class FogShareTests
{
    const int Seed = 1, Days = 40;
    const double Step = 10.0;
    const float Thick = 0.5f, Cleared = 0.1f, DeepFrom = 1.01f;

    public sealed class Share
    {
        public float km;
        public long fog, samples;
        public int spells;
        public double shortestGap = double.PositiveInfinity, longest;
        public int backToBack, deepBackToBack;
        public float Part => fog / (float)samples;
    }

    public static Share Ring(float km, int days = Days)
    {
        var pace = PaceSettings.Default;
        double from = Storms.QuietSeconds(pace) + 600.0, span = days * pace.DaySeconds;
        var each = new Share[8];
        Parallel.For(0, 8, k =>
        {
            float a = (k * 45f + 11.25f) * Mathf.Deg2Rad;
            var at = World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f;
            var r = new Share { km = km };
            double began = double.NaN, ended = double.NaN;
            float deepWas = 0f, deepNow = 0f;
            for (double t = from; t < from + span; t += Step)
            {
                var amounts = Fog.At(Seed, at, pace.Weather(t), pace);
                float f = amounts.fog;
                bool fog = f >= Thick;
                r.samples++;
                if (fog)
                {
                    r.fog++;
                    if (double.IsNaN(began))
                    {
                        began = t;
                        deepNow = amounts.deep;
                        if (!double.IsNaN(ended))
                        {
                            r.shortestGap = System.Math.Min(r.shortestGap, t - ended);
                            if (t - ended < Fog.ClearBetween)
                            {
                                r.backToBack++;
                                if (Mathf.Max(deepWas, amounts.deep) > DeepFrom) r.deepBackToBack++;
                            }
                        }
                    }
                }
                if (!double.IsNaN(began)) deepNow = Mathf.Max(deepNow, amounts.deep);
                if (!fog && !double.IsNaN(began) && f < Cleared)
                {
                    r.spells++;
                    r.longest = System.Math.Max(r.longest, t - began);
                    ended = t;
                    began = double.NaN;
                    deepWas = deepNow;
                }
            }
            each[k] = r;
        });
        var all = new Share { km = km };
        foreach (var r in each)
        {
            all.fog += r.fog;
            all.samples += r.samples;
            all.spells += r.spells;
            all.backToBack += r.backToBack;
            all.deepBackToBack += r.deepBackToBack;
            all.shortestGap = System.Math.Min(all.shortestGap, r.shortestGap);
            all.longest = System.Math.Max(all.longest, r.longest);
        }
        return all;
    }

    public static string Say(Share s) => string.Format(CultureInfo.InvariantCulture,
        "{0:0} km: in fog {1:P1}, {2} fogs, the longest {3:0.0} min, the shortest clear spell between two {4:0.0} min, {5} back to back, {6} of them deeper than home's",
        s.km, s.Part, s.spells, s.longest / 60.0, double.IsInfinity(s.shortestGap) ? 0.0 : s.shortestGap / 60.0, s.backToBack, s.deepBackToBack);

    [Test]
    public void AwayFromHomeFogHoldsAboutHomesShareAndNeverBackToBack()
    {
        var rings = new List<Share>();
        foreach (float km in new[] { 5f, 10f, 20f, 40f })
        {
            var s = Ring(km);
            rings.Add(s);
            TestContext.Out?.WriteLine(Say(s));
        }
        float home = rings[0].Part;
        foreach (var s in rings)
        {
            Assert.AreEqual(0, s.deepBackToBack, $"{s.km} km: two fogs back to back, one deeper than home's");
            if (s.km >= 20f) Assert.Less(s.Part, Fog.AwayMost, $"{s.km} km: fog holds no more than {Fog.AwayMost:P0} of the time away from home");
        }
        Assert.Greater(home, 0f, "home has its fog");
    }
}
