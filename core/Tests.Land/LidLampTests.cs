// The lamp with a lid (brief 331): the hand on the lid, how far it is seen, its winks over a bad wire, three for three, the lamp in the window and its shape (LampLid, LampSeen, WinkLine, WinkAnswer, LampForTheLate, LidLampShape).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LidLampTests
{
    const float Frame = 1f / 60f, World = 2000000f;

    static Air ClearNight => Air.Of(Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, Color.black);

    static LampLid.State Held(LampLid.State s, bool hand, bool looks, float seconds)
    {
        for (float t = 0f; t < seconds; t += Frame) s = LampLid.Step(s, hand, looks, Frame);
        return s;
    }

    [Test, Category("Smoke")]
    public void LookingOutTheLidIsUpWhileTheHandIsClosedOnIt()
    {
        var s = LampLid.Begin(false);
        s = Held(s, true, false, 0.4f);
        Assert.IsTrue(s.Shows);
        s = Held(s, false, false, 0.2f);
        Assert.IsFalse(s.Shows);
        s = Held(LampLid.Begin(true), true, false, 0.4f);
        Assert.IsFalse(s.Shows, "an open lamp winks its dark");
        Assert.IsTrue(Held(s, false, false, 0.2f).Shows);
    }

    [Test]
    public void LookingAtTheLampTheLidStaysAsItWasPut()
    {
        var s = Held(LampLid.Begin(true), true, true, 0.2f);
        s = Held(s, false, false, 3f);
        Assert.IsFalse(s.Shows);
        s = Held(s, true, true, 0.2f);
        Assert.IsTrue(Held(s, false, true, 3f).Shows);
    }

    [Test]
    public void AHandOnTheLidThatLooksDownLaterStillLetsItFallBack()
    {
        var s = Held(LampLid.Begin(false), true, false, 0.3f);
        s = Held(s, true, true, 0.3f);
        Assert.IsFalse(Held(s, false, true, 1f).Shows);
    }

    [Test]
    public void TheShortestSqueezeIsStillSeen()
    {
        var s = LampLid.Step(LampLid.Begin(false), true, false, Frame);
        int shown = 0;
        for (int i = 0; i < 60; i++)
        {
            s = LampLid.Step(s, false, false, Frame);
            if (s.Shows) shown++;
        }
        Assert.GreaterOrEqual(shown, 4);
        Assert.IsFalse(s.Shows);
    }

    [Test]
    public void WaterPutsItOutAndAFireLightsItAgain()
    {
        Assert.AreEqual(0f, LampLid.Burns(1f, 0f, 0.1f, false));
        Assert.AreEqual(0f, LampLid.Burns(0f, 1f, 0f, false));
        Assert.AreEqual(1f, LampLid.Burns(0f, 1f, 0f, true));
    }

    [Test, Category("Smoke")]
    public void OnADarkClearNightItIsSeenPastTwoKilometresAndNotPastFour()
    {
        float far = LampSeen.HowFar(LampSeen.Candles, ClearNight, LampSeen.Needs(0f, 0f, false));
        TestContext.Out?.WriteLine($"clear and dark {far:0} m");
        Assert.That(far, Is.InRange(2000f, 4000f));
    }

    [Test]
    public void MoonRainDayAndOnesOwnLampEachTakeSomeOfIt()
    {
        var rain = Air.Of(Air.Clear, 0f, 1f, 0.9f, 0f, 0f, 0f, 0f, Color.black);
        var fog = Air.Of(Air.Clear, 0f, 0f, 0.9f, 0.02f, 1f, 0f, 0f, Color.black);
        float dark = LampSeen.Needs(0f, 0f, false), clear = LampSeen.HowFar(LampSeen.Candles, ClearNight, dark);
        float moon = LampSeen.HowFar(LampSeen.Candles, ClearNight, LampSeen.Needs(0f, 1f, false)), own = LampSeen.HowFar(LampSeen.Candles, ClearNight, LampSeen.Needs(0f, 0f, true));
        float wet = LampSeen.HowFar(LampSeen.Candles, rain, dark), thick = LampSeen.HowFar(LampSeen.Candles, fog, dark), day = LampSeen.HowFar(LampSeen.Candles, ClearNight, LampSeen.Needs(1f, 0f, false));
        TestContext.Out?.WriteLine($"clear {clear:0}, moon {moon:0}, own lamp open {own:0}, rain {wet:0}, fog {thick:0}, day {day:0} m");
        Assert.Less(moon, clear);
        Assert.Less(own, moon);
        Assert.Less(wet, own);
        Assert.Less(thick, wet);
        Assert.Less(day, 100f);
    }

    [Test]
    public void TheCurveAndTheSeasHideItWhereTheLineRunsLow()
    {
        Assert.IsTrue(LampSeen.Clear(1.9f, 1.2f, 2000f, World, 1f));
        Assert.IsFalse(LampSeen.Clear(1.9f, 1.2f, 2000f, World, 1.3f));
        Assert.IsFalse(LampSeen.Clear(1.9f, 1.2f, 6000f, World, 0f));
        Assert.IsTrue(LampSeen.Clear(1.9f, 6f, 6000f, World, 0f));
        Assert.AreEqual(1.2f, LampSeen.LowestLine(1.9f, 1.2f, 4000f, float.PositiveInfinity), 1e-4f);
        foreach (float d in new[] { 500f, 2000f, 4900f, 7000f })
        {
            float lowest = float.MaxValue;
            for (int i = 0; i <= 2000; i++)
            {
                float x = d * i / 2000f;
                lowest = Mathf.Min(lowest, 1.9f + (1.2f - 1.9f) * i / 2000f - x * (d - x) / (2f * World));
            }
            Assert.AreEqual(lowest, LampSeen.LowestLine(1.9f, 1.2f, d, World), 1e-3f, $"{d} m");
        }
    }

    [Test]
    public void ItIsAPointOrNothing()
    {
        float needs = LampSeen.Needs(0f, 0f, false), was = 0f;
        for (float d = 5000f; d > 1f; d *= 0.8f)
        {
            float r = LampSeen.Reaches(LampSeen.Candles, d, ClearNight), p = LampSeen.Pixels(r, needs);
            Assert.That(p, Is.InRange(LampSeen.SmallPixels, LampSeen.LargePixels));
            Assert.GreaterOrEqual(LampSeen.Bright(r, needs), Mathf.Max(was, LampSeen.Faintest) - 1e-5f);
            was = LampSeen.Bright(r, needs);
        }
        Assert.IsTrue(LampSeen.Sees(true, needs * 0.9f, needs), "one that is seen does not flicker at the edge");
        Assert.IsFalse(LampSeen.Sees(false, needs * 0.9f, needs));
    }

    [Test, Category("Smoke")]
    public void WinksKeepTheirLengthsOverABadWire()
    {
        var turns = new List<double>();
        double t = 100.0;
        for (int i = 0; i < 60; i++) turns.Add(t += 0.15 + 0.4 * Seeded.Unit(5, i));
        var wire = new List<(double at, long told)>();
        double before = 0.0;
        for (int i = 0; i < turns.Count; i++) wire.Add((before = System.Math.Max(before, turns[i] + 0.04 + 0.18 * Seeded.Unit(6, i)), WinkLine.Packed(1234, turns[i], i % 2 == 0)));
        var line = new WinkLine(false);
        var shown = new List<double>();
        int heard = 0;
        bool was = false;
        for (double now = 99.0; now < t + 2.0; now += Frame)
        {
            for (; heard < wire.Count && wire[heard].at <= now; heard++)
            {
                var (lamp, at, open) = WinkLine.Read(wire[heard].told);
                Assert.AreEqual(1234, lamp);
                line.Hear(at, open, now);
            }
            if (line.Shown(now) == was) continue;
            was = !was;
            shown.Add(now);
        }
        Assert.AreEqual(turns.Count, shown.Count);
        double worst = 0.0;
        for (int i = 1; i < shown.Count; i++) worst = System.Math.Max(worst, System.Math.Abs(shown[i] - shown[i - 1] - (turns[i] - turns[i - 1])));
        TestContext.Out?.WriteLine($"a wink's length is out by at most {worst * 1000.0:0} ms, shown {line.Behind:0.00} s late");
        Assert.Less(worst, 0.05);
    }

    [Test]
    public void AMessageHeldUpMovesTheLineAndDoesNotSqueezeIt()
    {
        var line = new WinkLine(false);
        line.Hear(10.0, true, 10.8);
        Assert.IsTrue(line.Shown(10.8));
        line.Hear(10.5, false, 10.81);
        Assert.IsTrue(line.Shown(11.2));
        Assert.IsFalse(line.Shown(11.31));
        for (double now = 11.31; now < 20.0; now += Frame) line.Shown(now);
        Assert.AreEqual(WinkLine.Late, line.Behind, 1e-4f);
    }

    [Test]
    public void TheListsWordForTheLidWaitsUntilTheWinksAreOver()
    {
        var line = new WinkLine(false);
        line.Hear(10.0, true, 10.05);
        line.Shown(10.3);
        line.Rests(false, 10.4);
        Assert.IsTrue(line.Open);
        line.Rests(false, 13.0);
        Assert.IsFalse(line.Open);
    }

    static int Answered(bool rests, int winks, float each, float apart, float dt = Frame)
    {
        var s = WinkAnswer.Begin;
        int up = 0;
        bool was = false;
        void On(bool lit, float seconds)
        {
            for (float t = 0f; t < seconds; t += dt)
            {
                s = WinkAnswer.Step(s, lit, dt);
                bool now = WinkAnswer.LidUp(s);
                if (now && !was) up++;
                was = now;
            }
        }
        On(rests, 3f);
        for (int i = 0; i < winks; i++)
        {
            On(!rests, each);
            On(rests, apart);
        }
        On(rests, 8f);
        return up;
    }

    [Test, Category("Smoke")]
    public void ThreeWinksAreAnsweredWithThreeAndNothingElseIs()
    {
        foreach (bool rests in new[] { false, true })
            for (int n = 0; n < 7; n++) Assert.AreEqual(n == 3 ? 3 : 0, Answered(rests, n, 0.3f, 0.5f), $"{n} winks, the lamp {(rests ? "open" : "shut")}");
        Assert.AreEqual(3, Answered(false, 3, 0.3f, 0.5f, 0.1f), "asked ten times a second");
        Assert.AreEqual(0, Answered(false, 3, 1.4f, 0.5f), "three long ones are something else");
        Assert.AreEqual(0, Answered(false, 3, 0.3f, 2f), "three that are far apart are three ones");
    }

    [Test]
    public void TheLampForTheLateBurnsUntilTheyHaveBeenInAWhile()
    {
        var s = default(LampForTheLate.State);
        Assert.IsFalse(LampForTheLate.Step(s, false, 900f, 1f).lit, "by day");
        Assert.IsFalse(LampForTheLate.Step(s, true, 40f, 1f).lit, "nobody is late");
        s = LampForTheLate.Step(s, true, 900f, 1f);
        Assert.IsTrue(s.lit);
        for (int i = 0; i < 50; i++) s = LampForTheLate.Step(s, true, 10f, 1f);
        Assert.IsTrue(s.lit);
        for (int i = 0; i < 20; i++) s = LampForTheLate.Step(s, true, 10f, 1f);
        Assert.IsFalse(s.lit);
    }

    [Test]
    public void TheLidHidesTheHornWhenDownAndClearsItWhenUp()
    {
        var hood = LidLampShape.Hood();
        var pane = LidLampShape.Pane();
        int all = LidLampShape.Clay().Triangles + pane.Triangles + hood.Triangles;
        TestContext.Out?.WriteLine($"{all} triangles");
        Assert.Less(all, 1200);
        float hornTop = float.MinValue, hornLow = float.MaxValue, lidTop = float.MinValue, lidLow = float.MaxValue;
        foreach (var v in pane.vertices) (hornTop, hornLow) = (Mathf.Max(hornTop, v.y), Mathf.Min(hornLow, v.y));
        foreach (var v in hood.vertices) (lidTop, lidLow) = (Mathf.Max(lidTop, v.y), Mathf.Min(lidLow, v.y));
        Assert.GreaterOrEqual(lidTop, hornTop);
        Assert.LessOrEqual(lidLow, hornLow);
        Quaternion turn = LidLampShape.LidTurn(1f);
        Vector3 at = LidLampShape.LidAt(1f);
        foreach (var v in hood.vertices)
        {
            var up = at + turn * v;
            Assert.IsTrue(up.y > hornTop - 0.02f || up.z < -0.06f, $"the open lid is before the horn at {up}");
        }
        Assert.Less((LidLampShape.LidAt(0f)).magnitude, 1e-5f);
    }

    [Test]
    public void AnAnimalComesNearerToAShutLampAtNight()
    {
        Assert.Greater(LampSeen.SeenFromAsFar(1f, true, 0f), 1.4f);
        Assert.AreEqual(1f, LampSeen.SeenFromAsFar(1f, false, 0f));
        Assert.AreEqual(1f, LampSeen.SeenFromAsFar(1f, true, 1f));
    }

    [Test]
    public void AFriendsWinksAreSeenAgain()
    {
        var line = new WinkLine(false);
        line.Hear(5000.0, true, 5000.0);
        line.ClockWentBack(5000.0, 4000.0);
        Assert.IsTrue(line.Open, "the last turn told stands");
        Assert.IsTrue(line.Quieted(4000.0));
        line.Hear(4000.0 + 1.0, false, 4000.0 + 1.0);
        Assert.IsFalse(line.Shown(4000.0 + 1.5));
    }
}
