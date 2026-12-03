using NUnit.Framework;

// The weather maps the clouds read, blended between bakes (B129, WeatherMapBlend): a new bake comes in over the time
// between bakes, never at once, from what was shown even mid-blend; the map moved with the camera keeps each place's
// weather; the first bake and a jump of the clock show at once.
public class WeatherMapBlendTests
{
    const int N = 8;

    static uint[] Filled(uint v)
    {
        var a = new uint[N * N];
        for (int i = 0; i < a.Length; i++) a[i] = v;
        return a;
    }

    [Test, Category("Smoke")]
    public void MixGoesStraightFromOneToTheOther()
    {
        uint a = 0x10204080u, b = 0xF0E0C0A0u;
        Assert.AreEqual(a, WeatherMapBlend.Mix(a, b, 0));
        Assert.AreEqual(b, WeatherMapBlend.Mix(a, b, 256));
        uint half = WeatherMapBlend.Mix(a, b, 128);
        for (int c = 0; c < 4; c++)
        {
            int x = (int)((a >> (8 * c)) & 255), y = (int)((b >> (8 * c)) & 255), m = (int)((half >> (8 * c)) & 255);
            Assert.AreEqual((x + y) / 2, m, 1, $"channel {c}");
        }
    }

    [Test]
    public void TheFirstBakeShowsAtOnce()
    {
        var blend = new WeatherMapBlend(N, 0.5f);
        blend.Begin(Filled(0x01020304u), Filled(0x05060708u), 0, 0, 3f, true);
        Assert.IsTrue(blend.Show(3f));
        Assert.AreEqual(0x01020304u, blend.Weather[0]);
        Assert.AreEqual(0x05060708u, blend.Sheets[5]);
        Assert.IsTrue(blend.Settled);
        Assert.IsFalse(blend.Show(3.1f));
    }

    [Test]
    public void ANewBakeComesInOverTheTimeBetweenBakes()
    {
        var blend = new WeatherMapBlend(N, 0.5f);
        blend.Begin(Filled(0u), Filled(0u), 0, 0, 0f, true);
        blend.Show(0f);
        blend.Begin(Filled(200u), Filled(0u), 0, 0, 1f, true);
        uint last = 0;
        int largest = 0;
        for (float t = 1f; t <= 1.6f; t += 0.0125f)
        {
            blend.Show(t);
            uint now = blend.Weather[10] & 255u;
            Assert.GreaterOrEqual(now, last);
            largest = System.Math.Max(largest, (int)(now - last));
            last = now;
        }
        TestContext.Out?.WriteLine($"largest step in a frame of 1/80 s: {largest} of 200");
        Assert.AreEqual(200u, last);
        Assert.LessOrEqual(largest, 6);
        Assert.IsTrue(blend.Settled);
    }

    [Test]
    public void ABakeMidBlendStartsFromWhatIsShown()
    {
        var blend = new WeatherMapBlend(N, 0.5f);
        blend.Begin(Filled(0u), Filled(0u), 0, 0, 0f, true);
        blend.Show(0f);
        blend.Begin(Filled(200u), Filled(0u), 0, 0, 1f, true);
        blend.Show(1.25f);
        uint shown = blend.Weather[0];
        blend.Begin(Filled(40u), Filled(0u), 0, 0, 1.25f, true);
        blend.Show(1.25f);
        Assert.AreEqual(shown, blend.Weather[0]);
    }

    [Test]
    public void AMovedMapKeepsEachPlacesWeather()
    {
        var blend = new WeatherMapBlend(N, 0.5f);
        var first = new uint[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++) first[j * N + i] = (uint)(j * 16 + i);
        blend.Begin(first, Filled(0u), 0, 0, 0f, true);
        blend.Show(0f);
        var moved = new uint[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++) moved[j * N + i] = (uint)((j + 1) * 16 + i + 2);
        blend.Begin(moved, Filled(0u), 2, 1, 1f, true);
        blend.Show(1f);
        for (int j = 0; j < N - 1; j++)
            for (int i = 0; i < N - 2; i++) Assert.AreEqual(moved[j * N + i], blend.Weather[j * N + i], $"{i},{j}");
    }

    [Test]
    public void AJumpShowsAtOnce()
    {
        var blend = new WeatherMapBlend(N, 0.5f);
        blend.Begin(Filled(0u), Filled(0u), 0, 0, 0f, true);
        blend.Show(0f);
        blend.Begin(Filled(200u), Filled(9u), 0, 0, 1f, false);
        blend.Show(1f);
        Assert.AreEqual(200u, blend.Weather[0]);
        Assert.AreEqual(9u, blend.Sheets[0]);
        blend.Begin(Filled(100u), Filled(9u), N, 0, 2f, true);
        blend.Show(2f);
        Assert.AreEqual(100u, blend.Weather[0]);
    }
}
