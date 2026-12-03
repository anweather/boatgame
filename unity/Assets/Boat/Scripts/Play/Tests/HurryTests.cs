using NUnit.Framework;
using UnityEngine;

// Hurrying a passage (B131) without Play mode: every player aboard sitting eases the game up to its top speed; standing, leaving or a reason drops it within a second; a reason holds it until the crew stands and sits again; land ahead within the safe distance at the boat's speed; tipping; dawn and dusk passing without a stop while every other reason still stops it and four times stays the top (C67); only real dangers stopping it, an ordinary weather's sign and a change of wind told and passed, eight times on open sea easing to four as land or a boat closes and land ahead stopping it, a caller that gives no top kept at four (C70); how it shows (B176): the wake and the wind lines stretch and the sound lifts a little, from the multiplier alone; and a seated body's stroke goes at the plain pace hurried and catches up without a jump after (B220). What passes is told once each as it begins while hurried (C72).
public class HurryTests
{
    static void Run(Hurry h, int aboard, int seated, Hurry.Why why, float seconds)
    {
        for (float t = 0f; t < seconds - 1e-4f; t += 0.05f) h.Step(2, aboard, seated, why, 0.05f);
    }

    [Test]
    public void EveryoneSittingEasesUpToTheTop()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 1f);
        Assert.That(h.Times, Is.GreaterThan(1.5f).And.LessThan(Hurry.Top));
        Run(h, 2, 2, Hurry.Why.None, Hurry.Rises);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void NobodyAboardOrOneStandingNeverHurries()
    {
        var h = new Hurry();
        Run(h, 0, 0, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
        Run(h, 2, 1, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
    }

    [Test]
    public void StandingDropsItWithinASecond()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Run(h, 2, 1, Hurry.Why.None, Hurry.Falls);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Standing, h.Stopped);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        Run(h, 1, 1, Hurry.Why.None, Hurry.Falls);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Left, h.Stopped);
    }

    [Test]
    public void AReasonHoldsItUntilTheCrewStandsAndSitsAgain()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        bool stopped = false;
        for (float t = 0f; t < Hurry.Falls + 0.01f; t += 0.05f) stopped |= h.Step(2, 2, 2, Hurry.Why.Warning, 0.05f);
        Assert.IsTrue(stopped);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Warning, h.Stopped);
        Run(h, 2, 2, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
        Assert.IsTrue(h.Held);
        Run(h, 2, 1, Hurry.Why.None, 0.5f);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void LandAheadWithinTheSafeDistance()
    {
        float Shore(Vector2 p) => p.x > 300f ? 1f : -20f;
        Assert.IsTrue(Hurry.LandAhead(Shore, Vector2.zero, Vector2.right, 3f));
        Assert.IsFalse(Hurry.LandAhead(Shore, Vector2.zero, Vector2.right, 1f));
        Assert.IsFalse(Hurry.LandAhead(Shore, Vector2.zero, Vector2.left, 3f));
        Assert.IsTrue(Hurry.LandAhead(p => p.x > 100f ? -1f : -20f, Vector2.zero, Vector2.right, 0f));
    }

    [Test]
    public void TippingIsAReasonAndTheLightTurningIsSeen()
    {
        Assert.IsTrue(Hurry.Tipped(25f));
        Assert.IsFalse(Hurry.Tipped(10f));
        Assert.IsTrue(Hurry.LightTurns(5.9f, 6.01f));
        Assert.IsTrue(Hurry.LightTurns(17.99f, 18.2f));
        Assert.IsFalse(Hurry.LightTurns(12f, 12.5f));
        Assert.IsFalse(Hurry.LightTurns(23.9f, 0.1f));
        Assert.IsFalse(Hurry.LightTurns(-1f, 6.5f));
    }

    [Test]
    public void DawnAndDuskPassWithoutStoppingAHurriedPassage()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.IsFalse(Hurry.StopsFor(Hurry.Why.Light));
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        Assert.AreEqual(Hurry.Why.None, h.Stopped);
        Assert.IsFalse(h.Held);
        Assert.IsFalse(Hurry.StopsFor(Hurry.Why.None));
    }

    [Test]
    public void EveryOtherReasonStillStopsItAndFourTimesStaysTheTop()
    {
        Assert.AreEqual(4f, Hurry.Top);
        foreach (var why in new[] { Hurry.Why.Warning, Hurry.Why.Land, Hurry.Why.Touched, Hurry.Why.Tipped, Hurry.Why.Water })
        {
            var h = new Hurry();
            Run(h, 2, 2, Hurry.Why.None, 6f);
            Assert.AreEqual(Hurry.Top, h.Times, 1e-4f, $"{why}");
            Run(h, 2, 2, why, Hurry.Falls + 0.05f);
            Assert.AreEqual(1f, h.Times, $"{why}");
            Assert.AreEqual(why, h.Stopped);
            Assert.IsTrue(h.Held, $"{why}");
            Assert.IsTrue(Hurry.StopsFor(why), $"{why}");
        }
    }

    const float Sixtieth = 1f / 60f;

    [Test]
    public void AtEightTimesAFrameOfAThirtiethCarriesTooMuchOfTheWorldAndEasesIt()
    {
        var h = new Hurry();
        for (float t = 0f; t < 10f; t += 1f / 30f) h.Step(2, 2, 2, Hurry.Why.None, 1f / 30f, Hurry.OpenSea);
        Assert.That(h.Most, Is.LessThan(Hurry.OpenSea), "B195's quarter second a frame: eight times needs 32 frames a second");
        Assert.That(h.Most, Is.GreaterThanOrEqualTo(Hurry.FrameCarries * 30f - Hurry.EasesBy));
    }

    [Test]
    public void OnlyRealDangersStopItAndAnOrdinarySignAChangeOfWindOrTheLightIsTold()
    {
        foreach (var why in new[] { Hurry.Why.Storm, Hurry.Why.Land, Hurry.Why.Boat, Hurry.Why.Breaking, Hurry.Why.Touched, Hurry.Why.Tipped, Hurry.Why.Water, Hurry.Why.Warning })
        {
            var h = new Hurry();
            for (float t = 0f; t < 10f; t += Sixtieth) h.Step(2, 2, 2, Hurry.Why.None, Sixtieth, Hurry.OpenSea);
            Assert.AreEqual(Hurry.OpenSea, h.Times, 1e-4f, $"{why}");
            for (float t = 0f; t < Hurry.Falls + 0.05f; t += Sixtieth) h.Step(2, 2, 2, why, Sixtieth, Hurry.OpenSea);
            Assert.AreEqual(1f, h.Times, $"{why}: down within a second from eight times");
            Assert.AreEqual(why, h.Stopped);
            Assert.IsTrue(h.Held);
            Assert.IsTrue(Hurry.StopsFor(why), $"{why}");
            Assert.IsFalse(Hurry.Told(why), $"{why}");
        }
        foreach (var why in new[] { Hurry.Why.Sign, Hurry.Why.Wind, Hurry.Why.Light })
        {
            var h = new Hurry();
            bool stopped = false;
            for (float t = 0f; t < 10f; t += Sixtieth) stopped |= h.Step(2, 2, 2, t < 6f ? Hurry.Why.None : why, Sixtieth, Hurry.OpenSea);
            Assert.IsFalse(stopped, $"{why}");
            Assert.AreEqual(Hurry.OpenSea, h.Times, 1e-4f, $"{why}");
            Assert.IsFalse(h.Held, $"{why}");
            Assert.IsFalse(Hurry.StopsFor(why), $"{why}");
            Assert.IsTrue(Hurry.Told(why), $"{why}");
        }
    }

    [Test]
    public void OnOpenSeaItRisesToEightTimesInTheSameFourSecondsAndACallerGivingNoTopKeepsFour()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, Hurry.Rises + 1f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        var open = new Hurry();
        for (float t = 0f; t < Hurry.Rises - 0.5f; t += Sixtieth) open.Step(2, 2, 2, Hurry.Why.None, Sixtieth, Hurry.OpenSea);
        Assert.That(open.Times, Is.GreaterThan(Hurry.Top).And.LessThan(Hurry.OpenSea));
        for (float t = 0f; t < 0.6f; t += Sixtieth) open.Step(2, 2, 2, Hurry.Why.None, Sixtieth, Hurry.OpenSea);
        Assert.AreEqual(Hurry.OpenSea, open.Times, 1e-4f);
        Assert.AreEqual(Hurry.OpenSea, open.Most, 1e-4f);
        for (float t = 0f; t < 0.6f; t += Sixtieth) open.Step(2, 2, 2, Hurry.Why.None, Sixtieth, Hurry.Top);
        Assert.AreEqual(Hurry.Top, open.Times, 1e-4f, "land closing eases it to four within a second, no stop");
        Assert.AreEqual(Hurry.Why.None, open.Stopped);
        Assert.IsFalse(open.Held);
    }

    [Test]
    public void TheTopEasesFromEightToFourAsLandClosesAndLandAheadStopsIt()
    {
        float speed = 2f;
        float open = Hurry.OpenFrom(speed), near = Hurry.NearFrom(speed), ahead = Hurry.Ahead(speed);
        Assert.AreEqual(3200f, open, 1e-3f);
        Assert.AreEqual(1600f, near, 1e-3f);
        Assert.AreEqual(270f, ahead, 1e-3f);
        float far = float.PositiveInfinity;
        Assert.AreEqual(Hurry.OpenSea, Hurry.TopFor(far, far, speed));
        Assert.AreEqual(Hurry.OpenSea, Hurry.TopFor(open, far, speed));
        Assert.AreEqual(6f, Hurry.TopFor((open + near) / 2f, far, speed), 1e-4f);
        Assert.AreEqual(Hurry.Top, Hurry.TopFor(near, far, speed));
        Assert.AreEqual(Hurry.Top, Hurry.TopFor(ahead, far, speed));
        Assert.That(Hurry.TopFor(open - 100f, far, speed), Is.LessThan(Hurry.OpenSea).And.GreaterThan(Hurry.TopFor(open - 1000f, far, speed)));
        float Shore(Vector2 p) => p.x > 2000f ? 1f : -20f;
        Assert.AreEqual(2000f, Hurry.LandNear(Shore, Vector2.zero, 5000f), Hurry.NearStep);
        Assert.AreEqual(2000f, Hurry.LandNear(p => p.x < -2000f ? 1f : -20f, Vector2.zero, 5000f), Hurry.NearStep, "behind counts as near, not only ahead");
        Assert.IsTrue(float.IsPositiveInfinity(Hurry.LandNear(Shore, Vector2.zero, 1500f)));
        Assert.AreEqual(Hurry.Top, Hurry.TopFor(Hurry.LandNear(p => p.y < -1200f ? 1f : -20f, Vector2.zero, open), far, speed), "land abeam 1.2 km holds it to four");
        Assert.IsFalse(Hurry.LandAhead(Shore, new Vector2(1700f, 0f), Vector2.right, speed));
        Assert.IsTrue(Hurry.LandAhead(Shore, new Vector2(1750f, 0f), Vector2.right, speed));
    }

    [Test]
    public void ABoatNearHoldsItToFourAndOneCloseStopsIt()
    {
        float far = float.PositiveInfinity;
        Assert.AreEqual(Hurry.OpenSea, Hurry.TopFor(far, Hurry.BoatSlows, 1f));
        Assert.AreEqual(Hurry.Top, Hurry.TopFor(far, Hurry.BoatSlows - 1f, 1f));
        Assert.IsFalse(Hurry.BoatClose(Hurry.BoatStops));
        Assert.IsTrue(Hurry.BoatClose(Hurry.BoatStops - 1f));
    }

    [Test]
    public void AChangeOfWindIsALevelOrFortyFiveDegrees()
    {
        Assert.IsTrue(Hurry.WindTurned(1f, 90f, 2f, 90f));
        Assert.IsFalse(Hurry.WindTurned(1f, 90f, 1.9f, 120f));
        Assert.IsTrue(Hurry.WindTurned(1f, 350f, 1f, 35f));
        Assert.IsFalse(Hurry.WindTurned(1f, 350f, 1f, 30f));
    }

    [Test]
    public void WhileHurriedASignTheLightAndAChangeOfWindAreEachToldOnceAsTheyBegin()
    {
        var h = new Hurry();
        Assert.AreEqual(Hurry.Why.None, h.Tell(false, true, 2f, 90f, 5.9f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, true, 2f, 90f, 5.9f));
        Assert.AreEqual(Hurry.Why.Light, h.Tell(true, true, 2f, 90f, 6.01f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, true, 2f, 90f, 6.1f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, false, 2f, 90f, 6.2f));
        Assert.AreEqual(Hurry.Why.Sign, h.Tell(true, true, 2f, 90f, 6.3f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, true, 2.9f, 130f, 6.4f));
        Assert.AreEqual(Hurry.Why.Wind, h.Tell(true, true, 3f, 130f, 6.5f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, true, 3.5f, 170f, 6.6f));
        Assert.AreEqual(Hurry.Why.Wind, h.Tell(true, true, 3.5f, 176f, 6.7f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(false, false, 1f, 0f, 17.9f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, true, 1f, 0f, 17.95f));
        Assert.AreEqual(Hurry.Why.Light, h.Tell(true, true, 1f, 0f, 18.05f), "a sign already on when the hurry began is not told");
    }

    [Test]
    public void WaterAboardStopsTheHurryByWhatTheHullHoldsNotTheRafts()
    {
        Assert.AreEqual(Hurry.WaterAt, Hurry.WaterTroubles(0f), "a raft holds none");
        Assert.AreEqual(Hurry.WaterAt, Hurry.WaterTroubles(0.8f), "a canoe's fiftieth is under the least");
        Assert.AreEqual(457f * Hurry.WaterShare, Hurry.WaterTroubles(457f), 1e-4f);
        Assert.Greater(Hurry.WaterTroubles(457f), 10f * Hurry.WaterAt, "a bucket or two aboard the ship does not stop her hurry");
    }

    [Test]
    public void AHullWithSidesTipsAtThirtyDegreesWhereItsDeckBeginsToSlideOneOffARaftAtTwenty()
    {
        Assert.IsTrue(Hurry.Tipped(21f));
        Assert.IsTrue(Hurry.Tipped(21f, true));
        Assert.IsFalse(Hurry.Tipped(21f, false));
        Assert.IsFalse(Hurry.Tipped(29f, false));
        Assert.IsTrue(Hurry.Tipped(31f, false));
    }

    [Test]
    public void AnHourThatJumpsAsACrewMachinesClockCatchesTheHostsTellsNoDawn()
    {
        var h = new Hurry();
        h.Tell(true, false, 1f, 0f, 5.5f);
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, false, 1f, 0f, 7.9f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, false, 1f, 0f, 17.95f));
        Assert.AreEqual(Hurry.Why.None, h.Tell(true, false, 1f, 0f, 17.99f));
        Assert.AreEqual(Hurry.Why.Light, h.Tell(true, false, 1f, 0f, 18.01f));
    }

    [Test]
    public void TheTellingSpeaksOfThingsThatPassAndNeverStopsTheHurry()
    {
        foreach (var why in new[] { Hurry.Why.Sign, Hurry.Why.Light, Hurry.Why.Wind })
        {
            Assert.IsTrue(Hurry.Told(why));
            Assert.IsFalse(Hurry.StopsFor(why));
        }
    }

    [Test]
    public void TheHurryShowsInTheWakeTheWindLinesAndThePitch()
    {
        Assert.AreEqual(1f, Hurry.Stretch(1f));
        Assert.AreEqual(1f, Hurry.Lift(1f));
        Assert.AreEqual(1f, Hurry.Stretch(0.5f));
        Assert.AreEqual(1f, Hurry.Lift(0.5f));
        Assert.Greater(Hurry.Stretch(2f), 1f);
        Assert.Less(Hurry.Stretch(2f), Hurry.Stretch(Hurry.Top));
        Assert.AreEqual(2.5f, Hurry.Stretch(Hurry.Top), 1e-4f);
        Assert.That(Hurry.Lift(Hurry.Top), Is.GreaterThan(1.05f).And.LessThan(1.2f));
        Assert.LessOrEqual(Hurry.Lift(100f), Hurry.MostLift);
    }

    [Test]
    public void FramesThatCarryTooMuchOfTheWorldEaseTheTopDownAndStandingPutsItBack()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        Assert.AreEqual(Hurry.Top - Hurry.EasesBy, h.Most, 1e-4f);
        Run(h, 2, 2, Hurry.Why.None, 10f);
        Assert.AreEqual(h.Most, h.Times, 1e-4f);
        Assert.IsTrue(h.Hurrying);
        Assert.AreEqual(Hurry.Why.None, h.Stopped);
        Run(h, 2, 1, Hurry.Why.None, 2f);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void AfterABurstOfLongFramesFramesThatWouldFitBringTheTopBackButASlowMachineStaysWhereItCan()
    {
        var h = new Hurry();
        for (float t = 0f; t < 6f; t += 1f / 60f) h.Step(1, 1, 1, Hurry.Why.None, 1f / 60f, Hurry.OpenSea);
        Assert.AreEqual(Hurry.OpenSea, h.Times, 1e-3f);
        for (int i = 0; i < 4; i++) h.Step(1, 1, 1, Hurry.Why.None, 0.3f, Hurry.OpenSea);
        Assert.LessOrEqual(h.Most, Hurry.OpenSea - 1f);
        for (float t = 0f; t < Hurry.ComesBackAfter * 6f + 5f; t += 1f / 60f) h.Step(1, 1, 1, Hurry.Why.None, 1f / 60f, Hurry.OpenSea);
        Assert.AreEqual(Hurry.OpenSea, h.Most, 1e-3f);
        Assert.AreEqual(Hurry.OpenSea, h.Times, 1e-3f);
        var slow = new Hurry();
        for (float t = 0f; t < 30f; t += 1f / 25f) slow.Step(1, 1, 1, Hurry.Why.None, 1f / 25f, Hurry.OpenSea);
        float settled = slow.Most;
        for (float t = 0f; t < 30f; t += 1f / 25f) slow.Step(1, 1, 1, Hurry.Why.None, 1f / 25f, Hurry.OpenSea);
        Assert.AreEqual(settled, slow.Most, 1e-4f, "at 25 frames a second it settles where its frames fit and never climbs back to ease again");
        Assert.LessOrEqual(slow.Most / 25f, Hurry.FrameCarries);
        Assert.Greater((slow.Most + Hurry.EasesBy) / 25f, Hurry.FrameCarries);
    }

    [Test, Category("Smoke")]
    public void OneHitchDoesNotEaseIt()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.4f);
        Run(h, 2, 2, Hurry.Why.None, 2f);
        Assert.AreEqual(Hurry.Top, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void SlowFramesNeverEaseItUnderTheLeast()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        for (int i = 0; i < 200; i++) h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        Assert.AreEqual(Hurry.Least, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Least, h.Times, 1e-4f);
    }

    const float Frame = 1f / 30f;

    static float Wrapped(float d) => Mathf.Repeat(d + 0.5f, 1f) - 0.5f;

    [Test]
    public void HurriedABodyStrokesAtThePlainPace()
    {
        float live = 0f, behind = 0f, shownWent = 0f, liveWent = 0f;
        for (float t = 0f; t < 3f - 1e-4f; t += Frame)
        {
            float step = Frame * Hurry.Top, shownWas = live - behind;
            live = Mathf.Repeat(live + step, 1f);
            behind = Hurry.Behind(behind, step, 1f, Hurry.Top, Frame);
            shownWent += Wrapped(live - behind - shownWas);
            liveWent += step;
        }
        Assert.AreEqual(12f, liveWent, 0.01f);
        Assert.AreEqual(3f, shownWent, 0.01f);
    }

    [Test]
    public void StandingFromTheHurryCatchesUpWithoutAJump()
    {
        var h = new Hurry();
        float live = 0f, behind = 0f, most = 0f;
        for (int i = 0; i < 600; i++)
        {
            bool seated = i < 300;
            h.Step(1, 1, seated ? 1 : 0, Hurry.Why.None, Frame);
            float step = Frame * h.Times, shownWas = live - behind;
            live = Mathf.Repeat(live + step, 1f);
            behind = Hurry.Behind(behind, step, 1f, seated ? h.Times : 1f, Frame);
            if (i > 0) most = Mathf.Max(most, Mathf.Abs(Wrapped(live - behind - shownWas)));
        }
        Assert.That(most, Is.LessThan(Frame * Hurry.Top + 0.04f));
        Assert.That(Mathf.Abs(behind), Is.LessThan(1e-3f));
    }

    [Test]
    public void NeverHurriedTheBodyKeepsTheLivePace()
    {
        float behind = 0f;
        for (int i = 0; i < 100; i++) behind = Hurry.Behind(behind, Frame, 1f, 1f, Frame);
        Assert.AreEqual(0f, behind);
        Assert.AreEqual(1f, Hurry.BodyPace(1f));
        Assert.AreEqual(0.25f, Hurry.BodyPace(4f));
    }

    [Test]
    public void TheWindIsLookedAtOnTheSharedClocksWholeMinutesWhereverAMachineBegan()
    {
        Assert.AreEqual(600.0, Hurry.NextLook(545.0, 60f), 1e-9, "the host, its last look at 540");
        Assert.AreEqual(600.0, Hurry.NextLook(544.9, 60f), 1e-9, "the joiner, 5 s behind it before C83's mend, looks at the same moment");
        Assert.AreEqual(660.0, Hurry.NextLook(600.0, 60f), 1e-9, "a look on the minute waits for the next");
    }
}
