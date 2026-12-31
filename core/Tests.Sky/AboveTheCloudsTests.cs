using NUnit.Framework;
using UnityEngine;

// The weather round an eye over the clouds (AboveTheClouds): from the sea, a mast and the highest hill it is what it was, field by field; in the high city nothing of the grey day under it dims the sun, rains or thunders there, and the wind and the high veil stay.
public class AboveTheCloudsTests
{
    const float Base = 1500f;
    static readonly WeatherCells.Local Grey = new() { humidity = 0.6f, overcast = 0.95f, stratus = 0.4f, storm = 0.7f, mid = 0.5f, rainSheet = 0.8f, shower = 0.3f, spreadDeck = 0.6f, spreadRain = 0.5f, high = 0.3f, cirrus = 0.55f, gusty = 0.4f };

    [Test]
    public void UnderTheCloudsNothingIsChanged([Values(-3f, 1.7f, 30f, 420f, Base, Base + AboveTheClouds.From)] float eye)
    {
        Assert.AreEqual(0f, AboveTheClouds.Share(eye, Base));
        Assert.AreEqual(Grey, AboveTheClouds.Left(Grey, AboveTheClouds.Share(eye, Base)));
        Assert.AreEqual(0.4f, AboveTheClouds.SunLeft(0.4f, AboveTheClouds.Share(eye, Base)));
    }

    [Test]
    public void InTheHighCityTheGreyDayIsUnderOne()
    {
        float share = AboveTheClouds.Share(2270f + 4f, Base);
        Assert.AreEqual(1f, share);
        var left = AboveTheClouds.Left(Grey, share);
        Assert.AreEqual(0f, left.Seen.overcast + left.Seen.rainSheet + left.storm + left.stratus + left.mid + left.shower);
        Assert.AreEqual((Grey.high, Grey.cirrus, Grey.gusty, Grey.humidity), (left.high, left.cirrus, left.gusty, left.humidity));
        Assert.AreEqual(1f, AboveTheClouds.SunLeft(0.1f, share));
    }

    [Test]
    public void FlownDownThroughTheCloudsTheirShadowsOnTheSeaComeInOverManyFrames()
    {
        const float dark = 0.2f, fallsAFrame = 380f / 60f;
        var rect = new Vector4(10f, 20f, 1f / 9000f, 256f);
        float was = 1f;
        for (float eye = Base + 900f; eye > Base; eye -= fallsAFrame)
        {
            float share = AboveTheClouds.Share(eye, Base);
            float seen = AboveTheClouds.ShadowsLaid(rect, share).w < 0.5f ? 1f : AboveTheClouds.SunLeft(dark, share);
            Assert.That(was - seen, Is.InRange(-1e-5f, 0.05f), $"at {eye}");
            was = seen;
        }
        Assert.AreEqual(dark, was, 1e-5f);
    }

    [Test]
    public void ItGrowsLightWithoutAJump()
    {
        float was = 0f;
        for (float eye = Base; eye < Base + 900f; eye += 5f)
        {
            float share = AboveTheClouds.Share(eye, Base);
            Assert.That(share - was, Is.InRange(0f, 0.04f), $"at {eye}");
            was = share;
        }
        Assert.AreEqual(1f, was);
    }
}
