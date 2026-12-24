// A hull's fins ask the sea once for all of them (FinsAtOnce): slid across seed 1's swell every push is what it was asked fin by fin, to the bit, and a hull lying still asks for nothing; and places far from each other are asked together only with those near them (SeaApart).
using NUnit.Framework;
using UnityEngine;

public class FinsAtOnceTests
{
    static OpenSea Swell()
    {
        var waves = new SeaWaves();
        waves.Build(1, SeaWaves.WithFarSwell(new SeaWeather { windStrength = 4f, windToward = new Vector2(0.6f, 0.8f) }, 1, 0.0, 1f));
        return new OpenSea(waves);
    }

    [Test]
    public void EveryPushIsWhatItWasAskedFinByFin()
    {
        var sea = Swell();
        foreach (var d in new[] { BoatDesign.Ship, BoatDesign.Canoe })
        {
            var once = new FinsAtOnce(d.fins);
            var flow = new Vector3[d.fins.Length];
            int asked = 0;
            float most = 0f;
            for (int k = 0; k < 300; k++)
            {
                sea.waves.Advance(k * 0.1, 0.0, 0.0);
                PlainBody a = new() { mass = d.mass }, b = new() { mass = d.mass };
                var water = k % 10 == 0 ? Vector3.zero : new Vector3(Mathf.Sin(k), 0f, 0.7f * Mathf.Cos(k * 0.7f));
                foreach (var f in d.fins) f.Apply(a, water, at => sea.HeightAt(at));
                once.Apply(b, water, (at, n, into) => { asked++; sea.SampleMany(at, n, into, flow); });
                Assert.That((b.Force, b.Torque), Is.EqualTo((a.Force, a.Torque)), $"{d.name}, step {k}");
                most = Mathf.Max(most, a.Force.magnitude);
            }
            Assert.That(asked, Is.InRange(260, 270), "once a step, never lying still");
            Assert.That(most, Is.GreaterThan(1f));
        }
    }

    sealed class Told : IWaterSurface
    {
        public int askings;

        public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
        {
            askings++;
            for (int i = 0; i < n; i++)
            {
                Assert.That((places[i] - places[0]).magnitude, Is.LessThanOrEqualTo(SeaApart.Together));
                height[i] = places[i].x * 3f;
                velocity[i] = places[i];
            }
        }
    }

    [Test]
    public void PlacesFarApartAreAskedWithTheirOwnNeighbours()
    {
        var sea = new Told();
        var apart = new SeaApart();
        var places = new Vector3[40];
        for (int i = 0; i < places.Length; i++) places[i] = new Vector3(i % 2 * 500f + i, 0f, i * 0.5f);
        var height = new float[40];
        var flow = new Vector3[40];
        for (int round = 0; round < 2; round++)
        {
            apart.Ask(sea, places, 40, height, flow);
            for (int i = 0; i < 40; i++) Assert.That((height[i], flow[i]), Is.EqualTo((places[i].x * 3f, places[i])));
        }
        Assert.That(sea.askings, Is.EqualTo(4));
    }
}
