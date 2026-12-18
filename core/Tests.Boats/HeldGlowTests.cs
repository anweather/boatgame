using NUnit.Framework;
using UnityEngine;

// The glow on the mast rare and sure (experiment #1343, -glow-held): one glow a storm, held while its charge lasts (a second only on a lower mast once the tallest is struck); with her crew idle a strike follows in most storms, with her sail furled from the glow on in under a quarter; off, the glow is as it was.
public class HeldGlowTests
{
    const double StormFor = 49 * 60.0;

    static float FlashAt(double t)
    {
        float r = Mathf.Abs(2f * (float)(t / StormFor) - 1f);
        return t >= StormFor ? 0f : MastLightning.FlashFull * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1f, r)));
    }

    static (int glows, int strikes) Storms(float set, int storms)
    {
        int glows = 0, strikes = 0;
        for (long place = 0; place < storms; place++)
        {
            var ship = BoatDesign.Ship;
            var sails = new Sail[ship.masts];
            for (int m = 0; m < sails.Length; m++) sails[m] = new Sail(ship) { set = set };
            var book = new ChanceBook(5);
            var mast = new MastLightning(place);
            double start = 10000.0 + place * 4000.0;
            for (double t = 0; t <= StormFor + 60; t += 1.0)
                if (mast.Step(book, start + t, FlashAt(t), ship, sails) == ChanceEnd.Happened) strikes++;
            glows += book.Begun;
        }
        return (glows, strikes);
    }

    [Test]
    public void OneGlowAStormAndMostStrikeUnlessHerSailIsFurled()
    {
        HeldGlow.On = true;
        try
        {
            var (glows, strikes) = Storms(1f, 300);
            Assert.That(glows, Is.InRange(300, 309), "one glow a storm, a second only on a lower mast after the tallest is struck");
            Assert.That(strikes / 300f, Is.GreaterThan(0.6f), "idle, a strike in most storms");
            var (furledGlows, furledStrikes) = Storms(0f, 300);
            Assert.That(furledGlows, Is.InRange(300, 309));
            Assert.That(furledStrikes / 300f, Is.LessThan(0.3f), "furled, in few");
        }
        finally
        {
            HeldGlow.On = false;
        }
    }

    [Test]
    public void OffTheGlowComesAndGoesAsItWas()
    {
        Assert.IsFalse(HeldGlow.On);
        var (glows, _) = Storms(1f, 50);
        Assert.That(glows, Is.GreaterThan(150), "many short glows a storm");
    }
}
