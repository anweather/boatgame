using NUnit.Framework;
using UnityEngine;

// The fire carried in a pot, the fire that takes its time and the fire of two sticks, as plain rules (#1744, #1742, #1743): off by default; how long embers live alone, what a breath is and gives, what the weather takes; the minute and a half from a glow to the logs; and the three tries timed from films that the two sticks were fitted to.
public class EmberPotTests
{
    static readonly EmberHands Nobody = default, Held = new() { both = true }, Close = new() { both = true, close = true };

    static float Lasts(EmberAir air, EmberHands hands = default)
    {
        var e = PotEmbers.Fresh;
        float t = 0f;
        for (; !e.Out && t < 5000f; t += 0.2f) e = EmberPot.Step(e, air, hands, 0.2f);
        return t;
    }

    [Test]
    public void ItIsOffUnlessAskedFor() => Assert.IsFalse(EmberPot.On);

    [Test]
    public void AloneTheEmbersLiveTenMinutes()
    {
        Assert.AreEqual(600f, Lasts(default), 5f);
        Assert.AreEqual(600f, Lasts(default, Held), 5f, "held and not breathed on");
    }

    [Test]
    public void RainAndSprayTakeThemSoonerAndTheLeeOfABodyLater()
    {
        float open = Lasts(new EmberAir { rain = 1f }), lee = Lasts(new EmberAir { rain = 1f, close = true });
        Assert.That(open, Is.InRange(60f, 80f));
        Assert.Greater(lee, open * 2f);
        Assert.AreEqual(600f, Lasts(new EmberAir { rain = 1f, spray = 1f, sheltered = true }), 5f, "below deck");
        Assert.That(Lasts(new EmberAir { spray = 1f }), Is.InRange(220f, 260f));
    }

    [Test]
    public void OneSeaOverTheDeckIsNotTheEndAndAFallIntoTheWaterIs()
    {
        var e = EmberPot.Step(PotEmbers.Fresh, new EmberAir { over = true }, Held, 0.2f);
        Assert.That(e.life, Is.InRange(0.5f, 0.6f));
        float after = e.life;
        e = EmberPot.Step(e, new EmberAir { over = true }, Held, 0.2f);
        Assert.AreEqual(after, e.life, 0.01f, "the same sea takes once");
        Assert.IsTrue(EmberPot.Step(PotEmbers.Fresh, new EmberAir { inTheSea = true }, Close, 0.2f).Out);
    }

    [Test]
    public void ABreathIsThePotHeldCloseByAStillBody()
    {
        Assert.IsTrue(EmberPot.Breathes(Close));
        Assert.IsFalse(EmberPot.Breathes(Held));
        Assert.IsFalse(EmberPot.Breathes(Nobody));
        Assert.IsFalse(EmberPot.Breathes(new EmberHands { both = true, close = true, moves = 1f }));
        Assert.IsFalse(EmberPot.Breathes(new EmberHands { both = true, close = true, turns = 60f }));
    }

    [Test]
    public void ABreathFlaresAndIsDarkAgainASecondLater()
    {
        var e = new PotEmbers { life = 0.4f, sinceBreath = 100f };
        float dull = EmberPot.Glow(e), most = 0f;
        for (float t = 0f; t < 3.05f; t += 0.1f)
        {
            e = EmberPot.Step(e, default, Close, 0.1f);
            most = Mathf.Max(most, EmberPot.Glow(e));
        }
        Assert.Greater(e.life, 0.6f);
        Assert.Greater(most, dull + 0.5f);
        for (float t = 0f; t < 1.3f; t += 0.1f) e = EmberPot.Step(e, default, Held, 0.1f);
        Assert.Less(EmberPot.Glow(e), dull + 0.16f);
    }

    [Test]
    public void OutStaysOut()
    {
        var e = new PotEmbers { life = 0.0001f };
        e = EmberPot.Step(e, default, Held, 1f);
        Assert.IsTrue(e.Out);
        for (int i = 0; i < 100; i++) e = EmberPot.Step(e, default, Close, 0.2f);
        Assert.IsTrue(e.Out);
        Assert.AreEqual(0f, EmberPot.Glow(e));
    }

    [Test]
    public void ABreathEveryFewMinutesKeepsItForEver()
    {
        var e = PotEmbers.Fresh;
        float hands = 0f;
        for (float t = 0f; t < 3600f; t += 0.2f)
        {
            bool breathes = e.life < EmberPot.Dull || e.held > 0f;
            hands += breathes ? 0.2f : 0f;
            e = EmberPot.Step(e, default, breathes ? Close : Held, 0.2f);
        }
        Assert.IsFalse(e.Out);
        Assert.Less(hands / 3600f, 0.03f, "the share of an hour spent breathing");
    }

    [Test]
    public void TheFirstFireTakesAMinuteAndAHalfAndNeverGoesBack()
    {
        Assert.AreEqual(FireStep.Nothing, FirstFire.At(-1f, true).step);
        Assert.AreEqual(0f, FirstFire.At(24f, true).flame);
        Assert.That(FirstFire.At(26f, true).flame, Is.InRange(0.05f, 0.1f), "as long as a finger");
        Assert.AreEqual(FireStep.SmallWood, FirstFire.At(40f, true).step);
        Assert.AreEqual(FireStep.Logs, FirstFire.At(70f, true).step);
        Assert.AreEqual(FireStep.Whole, FirstFire.At(90f, true).step);
        Assert.AreEqual(FireStep.Whole, FirstFire.At(float.PositiveInfinity, true).step);
        var was = FirstFire.At(25f, true);
        for (float t = 25f; t < 95f; t += 0.25f)
        {
            var now = FirstFire.At(t, true);
            Assert.GreaterOrEqual(now.flame, was.flame - 1e-4f);
            Assert.GreaterOrEqual(now.Light, was.Light - 1e-4f);
            Assert.Less(now.flame - was.flame, 0.12f, $"a leap at {t}");
            was = now;
        }
        Assert.Greater(FirstFire.At(20f, true).smoke, FirstFire.At(80f, true).smoke, "the lighting smokes more than the fire");
        Assert.AreEqual(FireStep.Rubbing, FirstFire.At(5f, false).step);
        Assert.AreEqual(FirstFire.At(40f, true).flame, FirstFire.At(40f + FirstFire.HandsFirst, false).flame, 1e-4f);
    }

    static float CoalAt(float strokes, bool wet = false, bool mate = false, float rain = 0f)
    {
        var s = new SticksNow();
        for (float t = 0f; t < 120f; t += 0.1f)
        {
            s = TwoSticks.Step(s, strokes, wet, mate, rain, 0.1f);
            if (s.HasCoal) return t;
        }
        return float.PositiveInfinity;
    }

    [Test]
    public void TwoSticksAskForAPaceAndNotForTime()
    {
        Assert.That(CoalAt(2.5f), Is.InRange(12f, 14f));
        Assert.That(CoalAt(3f), Is.InRange(8f, 10f));
        Assert.IsTrue(float.IsPositiveInfinity(CoalAt(1.9f)));
        Assert.Less(CoalAt(1.5f, mate: true), 12f, "a slow hand with a mate on the stick");
        Assert.IsTrue(float.IsPositiveInfinity(CoalAt(4f, wet: true)));
        Assert.IsTrue(float.IsPositiveInfinity(CoalAt(4f, rain: 1f)));
    }

    [Test]
    public void TheHeapThatSmokesOnByItselfHasACoalInIt()
    {
        SticksNow Rubbed(float strokes, float seconds)
        {
            var s = new SticksNow();
            for (float t = 0f; t < seconds; t += 0.1f) s = TwoSticks.Step(s, strokes, false, false, 0f, 0.1f);
            return s;
        }
        SticksNow good = TwoSticks.Step(Rubbed(3f, 11f), 0f, false, false, 0f, 1f), bad = TwoSticks.Step(Rubbed(3f, 5f), 0f, false, false, 0f, 1f);
        Assert.Greater(TwoSticks.Smoke(good, false), 0.15f);
        Assert.AreEqual(0f, TwoSticks.Smoke(bad, false));
        for (int i = 0; i < TwoSticks.Breaths; i++)
        {
            Assert.IsFalse(good.Burns);
            for (int k = 0; k < 30; k++) good = TwoSticks.Step(good, 0f, false, false, 0f, 0.1f);
            good = TwoSticks.Blown(good);
        }
        Assert.IsTrue(good.Burns);
        var left = Rubbed(3f, 11f);
        for (int k = 0; k < 95; k++) left = TwoSticks.Step(left, 0f, false, false, 0f, 1f);
        Assert.IsFalse(left.HasCoal, "nobody blew");
        Assert.IsFalse(TwoSticks.Blown(left).Burns);
    }
}
