// The sea behind a hill (#1183): the waves the wind raises lie lower in its wind shadow, for the surface, for what floats and for the crests that break aboard; with no shadow, and out of its reach, every height is the same to the bit.
using NUnit.Framework;
using UnityEngine;

public class WindShadowSeaTests
{
    static WindShadow Shadow(Vector2 top)
    {
        var s = new WindShadow();
        s.Lay(new WindShadow.Hill { top = top, centre = top, turned = Vector2.right, high = 150f, whole = 1f, half = 400f, stretch = 1f, seed = 7 });
        s.Blow(new Vector2(0f, -1f), 4f, 1f, 50.0);
        return s;
    }

    static SeaWaves Sea(WindShadow shadow)
    {
        var w = SeaWeather.OfWind(4f);
        w.windToward = new Vector2(0f, -1f);
        w.swellHeight = 0f;
        var waves = new SeaWaves();
        waves.Build(1, w);
        waves.windShadow = shadow;
        waves.Advance(50.0);
        return waves;
    }

    static float Rms(SeaWaves waves, Vector2 round)
    {
        double sum = 0.0;
        for (int i = 0; i < 900; i++)
        {
            float h = waves.Sample(round + new Vector2((i % 30) * 7f, (i / 30) * 7f)).height;
            sum += h * h;
        }
        return Mathf.Sqrt((float)(sum / 900.0));
    }

    [Test]
    public void TheWavesLieLowerInTheShadow()
    {
        var at = new Vector2(-100f, -1100f);
        float open = Rms(Sea(null), at), lee = Rms(Sea(Shadow(Vector2.zero)), at);
        TestContext.Out?.WriteLine($"a gale's waves 7 heights behind a hill: {lee:0.00} m rms, {open:0.00} in the open");
        Assert.That(lee / open, Is.InRange(0.33f, 0.42f));
    }

    [Test]
    public void OutOfItsReachTheSeaIsTheSameToTheBit()
    {
        var none = Sea(null);
        var far = Sea(Shadow(new Vector2(0f, 60000f)));
        var places = new Vector3[64];
        float[] a = new float[64], b = new float[64];
        Vector3[] va = new Vector3[64], vb = new Vector3[64];
        for (int i = 0; i < 64; i++) places[i] = new Vector3(i * 13f, 0f, i * -7f);
        none.SampleMany(places, 64, a, va, 0f);
        far.SampleMany(places, 64, b, vb, 0f);
        for (int i = 0; i < 64; i++)
        {
            Assert.AreEqual(a[i], b[i], 0f);
            Assert.AreEqual(va[i], vb[i]);
            var xz = new Vector2(places[i].x, places[i].z);
            Assert.AreEqual(none.Sample(xz), far.Sample(xz));
            Assert.AreEqual(Breakers.BreakingAt(none, xz, 4f), Breakers.BreakingAt(far, xz, 4f), 0f);
        }
    }

    [Test]
    public void AskedAsTheHullsAskItLiesAsLowAsAskedAtOnePlace()
    {
        var lee = Sea(Shadow(Vector2.zero));
        var place = new Vector3[1];
        var height = new float[1];
        var flow = new Vector3[1];
        for (int i = 0; i < 32; i++)
        {
            place[0] = new Vector3(i * 11f - 200f, 0f, i * -9f - 1000f);
            lee.SampleMany(place, 1, height, flow, 0f);
            Assert.AreEqual(lee.Sample(new Vector2(place[0].x, place[0].z)).height, height[0], 1e-4f);
        }
    }

    [Test]
    public void FewerCrestsBreakInIt()
    {
        float Broken(WindShadow s)
        {
            var sea = Sea(s);
            float sum = 0f;
            for (int i = 0; i < 1600; i++) sum += Breakers.BreakingAt(sea, new Vector2((i % 40) * 5f - 100f, (i / 40) * 5f - 1100f), 4f);
            return sum;
        }
        float open = Broken(null), lee = Broken(Shadow(Vector2.zero));
        TestContext.Out?.WriteLine($"crests breaking over 200 by 200 m: {open:0} in the open, {lee:0} in the lee");
        Assert.Greater(open, 2f);
        Assert.Less(lee, 0.25f * open);
    }
}
