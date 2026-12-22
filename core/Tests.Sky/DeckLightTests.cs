// The light under a deck and in a low sun (SkyFigures; unity/docs/sky-and-light.md, "The horizon under a deck" and "A great storm's heart"): the deck's grey from the fair sky's 1 down to UnderDeckLight at DeckFull, the far sea's colour dimmed by the deck or by a great storm's murk, whichever is darker and never both, and the sun's warmth white above SunLowFrom and LowSunWarmth on the horizon.
using NUnit.Framework;
using UnityEngine;

public class DeckLightTests
{
    [Test]
    public void TheDecksLightFallsFromFairToItsLeastAtAFullDeck()
    {
        Assert.AreEqual(1f, Sky.UnderDeck(0f), 1e-6f);
        Assert.AreEqual(0.12f, Sky.UnderDeck(Sky.DeckFull), 1e-6f);
        Assert.AreEqual(0.12f, Sky.UnderDeck(1f), 1e-6f, "past a full deck no darker");
        float last = 2f;
        for (float g = 0f; g <= 0.31f; g += 0.01f)
        {
            float l = Sky.UnderDeck(g);
            Assert.LessOrEqual(l, last + 1e-6f, $"gloom {g}");
            last = l;
        }
    }

    [Test]
    public void TheFarSeaIsDimmedByTheDeckOrTheMurkWhicheverIsDarkerNeverBoth()
    {
        Assert.AreEqual(1f, Sky.FogDimmed(0f, 0f), 1e-6f, "a fair sky leaves it");
        Assert.AreEqual(Sky.MurkDarkest, Sky.FogDimmed(0f, 1f), 1e-6f);
        Assert.AreEqual(Mathf.Pow(Sky.UnderDeckLight, 1f / 2.2f), Sky.FogDimmed(Sky.DeckFull, 0f), 1e-5f, "the deck in linear light");
        for (float gloom = 0f; gloom <= 0.4f; gloom += 0.05f)
            for (float murk = 0f; murk <= 1f; murk += 0.125f)
            {
                float deck = Mathf.Pow(Sky.UnderDeck(gloom), 1f / 2.2f), storm = Mathf.Lerp(1f, Sky.MurkDarkest, murk);
                float d = Sky.FogDimmed(gloom, murk);
                Assert.AreEqual(Mathf.Min(deck, storm), d, 1e-6f, $"gloom {gloom}, murk {murk}");
                if (deck < 1f && storm < 1f) Assert.Greater(d, deck * storm + 1e-4f, $"not both, gloom {gloom}, murk {murk}");
            }
    }

    [Test]
    public void TheSunIsWhiteAboveTheLowSunAndWarmestOnTheHorizon()
    {
        Assert.AreEqual(Vector3.one, Sky.SunWarmth(Sky.SunLowFrom));
        Assert.AreEqual(Vector3.one, Sky.SunWarmth(0.5f));
        Assert.AreEqual(Vector3.one, Sky.SunWarmth(1f));
        Assert.AreEqual(Sky.LowSunWarmth, Sky.SunWarmth(0f));
        Assert.AreEqual(Sky.LowSunWarmth, Sky.SunWarmth(-0.2f), "below the horizon no warmer than on it");
        var mid = Sky.SunWarmth(Sky.SunLowFrom * 0.5f);
        Assert.Greater(mid.x, mid.y);
        Assert.Greater(mid.y, mid.z);
        Assert.Less(mid.z, 1f);
        Assert.Greater(mid.z, Sky.LowSunWarmth.z);
        float sixDegreesUp = Mathf.Sin(6f * Mathf.Deg2Rad);
        Assert.AreEqual(Sky.SunLowFrom, sixDegreesUp, 0.006f, "the low sun from about 6 degrees up");
    }
}
