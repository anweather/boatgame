// How hard the sea breaks at many places asked at once (Breakers.Many, brief 671) against the same places asked one at a time (Breakers.BreakingAt): the same bits at every strength from a breeze to a great storm; and the sea's height and flow sixteen places at a time against eight (SeaWaves.SixteenAtOnce).
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class BreakersSideBySideTests
{
    const int Seed = 1, Places = 47, Times = 40;

    static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

    static float Unit(int n) => Seeded.Unit(Seed, 670000 + n);

    static SeaWaves Sea(float strength)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, SeaWaves.WithFarSwell(new SeaWeather { windStrength = strength, windToward = new Vector2(0.6f, 0.8f) }, Seed, 0.0, 1f));
        return waves;
    }

    static Vector3[] Asked(int time) => Enumerable.Range(0, Places).Select(i => new Vector3((Unit(time * 1000 + i * 2) - 0.5f) * 300f, 1f, (Unit(time * 1000 + i * 2 + 1) - 0.5f) * 300f)).ToArray();

    [TestCase(1.5f)]
    [TestCase(3f)]
    [TestCase(4.6f)]
    [TestCase(6f)]
    public void ManyPlacesBreakAsHardAsEachAloneToTheBit(float strength)
    {
        var sea = Sea(strength);
        var many = new float[Places];
        int breaking = 0;
        for (int t = 0; t < Times; t++)
        {
            sea.Advance(40000.0 + Unit(900 + t) * 3600.0, 1234.5, -987.25);
            var at = Asked(t);
            Breakers.Many(sea, at, Places, many, strength);
            for (int i = 0; i < Places; i++)
            {
                float alone = Breakers.BreakingAt(sea, new Vector2(at[i].x, at[i].z), strength);
                Assert.That(Bits(many[i]), Is.EqualTo(Bits(alone)), $"place {i} at time {t}: {many[i]:R} against {alone:R}");
                if (alone > 0f) breaking++;
            }
        }
        if (strength > 4f) Assert.That(breaking, Is.GreaterThan(10), "a sea that breaks");
    }

    [TestCase(false)]
    [TestCase(true)]
    public void SixteenPlacesAtATimeAreTheSameAsEight(bool drifts)
    {
        if (!SeaWaves.SixteenAtOnce) Assert.Ignore("this processor has no vectors of sixteen");
        var sea = Sea(6f);
        sea.drifts = drifts;
        float[] high = new float[Places], highWas = new float[Places];
        Vector3[] flow = new Vector3[Places], flowWas = new Vector3[Places];
        try
        {
            for (int t = 0; t < Times; t++)
            {
                sea.Advance(40000.0 + Unit(900 + t) * 3600.0, 1234.5, -987.25);
                var at = Asked(t);
                SeaWaves.SixteenAtOnce = true;
                sea.SampleMany(at, Places, high, flow, 0.25f);
                SeaWaves.SixteenAtOnce = false;
                sea.SampleMany(at, Places, highWas, flowWas, 0.25f);
                Assert.That(high.Select(Bits), Is.EqualTo(highWas.Select(Bits)));
                Assert.That(flow.SelectMany(v => new[] { Bits(v.x), Bits(v.y), Bits(v.z) }), Is.EqualTo(flowWas.SelectMany(v => new[] { Bits(v.x), Bits(v.y), Bits(v.z) })));
            }
        }
        finally { SeaWaves.SixteenAtOnce = true; }
    }
}
