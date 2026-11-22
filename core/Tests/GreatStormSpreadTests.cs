// Tests of how wide a great storm's cloud is drawn (B135, GreatStormSpread): tens of kilometres, shading out from its heart, its high veil wider, a light storm's not at all, and never less than the weather's own map.
using NUnit.Framework;
using UnityEngine;

public class GreatStormSpreadTests
{
    const int N = 128;
    const float Texel = Sky.MapSize / N;

    static float[] OneHeart(float great)
    {
        var g = new float[N * N];
        g[(N / 2) * N + N / 2] = great;
        return g;
    }

    static float At(float[] f, float km) => f[(N / 2) * N + N / 2 + Mathf.RoundToInt(km * 1000f / Texel)];

    [Test]
    public void OnlyAGreatStormSpreads()
    {
        Assert.AreEqual(0f, GreatStormSpread.Greatness(new WeatherCells.Local { storm = 1f, size = 0.3f }), 1e-6f);
        Assert.AreEqual(0f, GreatStormSpread.Greatness(new WeatherCells.Local { storm = 0f, size = 1f }), 1e-6f);
        Assert.AreEqual(1f, GreatStormSpread.Greatness(new WeatherCells.Local { storm = 1f, size = 0.9f }), 1e-6f);
    }

    [Test]
    public void TheDeckReachesTensOfKilometresAndTheVeilFurther()
    {
        var deck = new float[N * N];
        var veil = new float[N * N];
        GreatStormSpread.Spread(OneHeart(1f), N, Texel, GreatStormSpread.DeckReach, deck);
        GreatStormSpread.Spread(OneHeart(1f), N, Texel, GreatStormSpread.VeilReach, veil);
        float last = 2f;
        for (int km = 0; km <= 50; km += 5)
        {
            float d = GreatStormSpread.Shade(At(deck, km));
            TestContext.Out?.WriteLine($"{km} km: deck {d:0.00}, veil {GreatStormSpread.Shade(At(veil, km)):0.00}");
            Assert.LessOrEqual(d, last);
            last = d;
        }
        Assert.Greater(GreatStormSpread.Shade(At(deck, 12f)), 0.3f);
        Assert.Greater(GreatStormSpread.Shade(At(deck, 25f)), 0f);
        Assert.AreEqual(0f, GreatStormSpread.Shade(At(deck, 32f)), 1e-6f);
        Assert.Greater(GreatStormSpread.Shade(At(veil, 40f)), 0f);
    }

    [Test]
    public void TheDrawnMapIsNeverLessThanTheWeathers()
    {
        uint px = 0x10208040u;
        Assert.AreEqual(px, GreatStormSpread.Weather(px, 0f));
        Assert.AreEqual(px, GreatStormSpread.Sheets(px, 0f, 0f));
        uint deep = GreatStormSpread.Weather(px, 1f);
        Assert.AreEqual((px >> 8) & 255u, (deep >> 8) & 255u);
        for (int s = 0; s < 32; s += 8) Assert.GreaterOrEqual((deep >> s) & 255u, (px >> s) & 255u);
        Assert.AreEqual(Mathf.RoundToInt(GreatStormSpread.DeckDark * 255f), (int)((deep >> 16) & 255u));
    }
}
