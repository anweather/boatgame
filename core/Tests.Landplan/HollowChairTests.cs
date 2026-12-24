// The chair in the hollow's Light: the spot stays on a chair some forty seconds and a minute at most, whoever looks where it will be carries it three or four times and gives away the last seat; the old one rises slowly, waits when left behind, is not fetched without the chair, turns to the sun, laughs once at a chair set too late; the Light goes up the wall and is gone; a crowd parts for a chair; two in step carry it, two out of step set it down.
using NUnit.Framework;
using UnityEngine;

public class HollowChairTests
{
    const float Dt = 1f / 30f, Second = 40f / 190f;

    static HollowChair Fresh() => new(-27f, 28.4f, 2.8f);

    static float Lasts(float x, float z)
    {
        float s = 0f;
        for (float t = HollowChair.Before; t < HollowChair.Before + HollowChair.Lasts; t += 0.1f)
            if (HollowChair.Lit(x, HollowChair.Floor + HollowChair.HeadHigh, z, HollowChair.Minutes(t)) > 0.5f) s += 0.1f;
        return s;
    }

    static HollowChair SetAt(float x, float z, float faces, float minutes, out float clock)
    {
        var c = Fresh();
        c.Takes(-26.4f, 27f, Mathf.Atan2(-0.6f, 1.4f));
        for (clock = 0f; clock < 3f; clock += Dt) c.Step(Dt, -26.4f, 27f, 0f, minutes);
        Assert.AreEqual(ChairOld.Stands, c.old);
        c.Down(x, z, faces);
        c.oldX = x + 1f;
        c.oldZ = z + 1f;
        for (clock = 0f; clock < 8f && !(c.old == ChairOld.Sits && c.since > 1.8f); clock += Dt) c.Step(Dt, x, z + 3f, 0f, minutes);
        Assert.AreEqual(ChairOld.Sits, c.old);
        return c;
    }

    [Test]
    public void AChairOnTheLineHasTheLightAMinuteAndOneSetInItsMiddleHalfOfThat()
    {
        Assert.That(Lasts(6f, 22.1f), Is.InRange(55f, 75f));
        Assert.That(Lasts(6f, 26f), Is.InRange(40f, 60f));
        float at = 0f;
        for (float m = 0f; HollowChair.Lit(8f, 4.1f, 22.1f, m) > 0.5f; m += Second * 0.1f) at += 0.1f;
        Assert.That(at, Is.InRange(27f, 42f));
        Assert.AreEqual(0f, Lasts(6f, 32f), 0.01f);
    }

    [Test]
    public void TheClockGivesTwoMinutesBeforeAndHundredAndNinetySecondsOfLight()
    {
        Assert.AreEqual(HollowChair.From, HollowChair.Minutes(120f), 1e-3f);
        Assert.AreEqual(HollowChair.To, HollowChair.Minutes(310f), 1e-3f);
        for (float t = 1f; t < 500f; t += 1f) Assert.GreaterOrEqual(HollowChair.Minutes(t), HollowChair.Minutes(t - 1f));
    }

    [Test]
    public void TheOldOneRisesSlowlyAndGoesNowhereWithoutTheChair()
    {
        var c = Fresh();
        Assert.AreEqual(ChairHand.Nothing, c.Would(-20f, 28f, 0f));
        Assert.AreEqual(ChairHand.Arm, c.Takes(-26.4f, 27f, Mathf.Atan2(-0.6f, 1.4f)));
        c.Step(1f, -26.4f, 27f, 0f, -30f);
        Assert.AreEqual(ChairOld.Rises, c.old);
        for (int i = 0; i < 60; i++) c.Step(Dt, -26.4f, 27f, 0f, -30f);
        Assert.IsTrue(c.holds);
        for (int i = 0; i < 300; i++) c.Step(Dt, -10f, 24f, 0f, -30f);
        Assert.IsFalse(c.holds);
        Assert.Less(Mathf.Abs(c.oldX + 27f), 3f);
        for (int i = 0; i < 900; i++) c.Step(Dt, -10f, 24f, 0f, -30f);
        Assert.AreEqual(ChairOld.Sits, c.old, "left alone they sit down again");
    }

    [Test]
    public void LeftBehindTheyWaitAndTakeTheSleeveAgain()
    {
        var c = Fresh();
        c.Takes(-26.4f, 27f, Mathf.Atan2(-0.6f, 1.4f));
        for (int i = 0; i < 90; i++) c.Step(Dt, -26.4f, 27f, 0f, -30f);
        Assert.AreEqual(ChairHand.Chair, c.Takes(-26.4f, 27f, Mathf.Atan2(-0.6f, 1.4f)));
        c.Step(Dt, -15f, 24f, 1.5f, -30f);
        c.Step(Dt, -15f, 24f, 1.5f, -30f);
        Assert.IsFalse(c.holds);
        float was = c.oldX;
        for (int i = 0; i < 60; i++) c.Step(Dt, -15f, 24f, 1.5f, -30f);
        Assert.AreEqual(was, c.oldX);
        for (int i = 0; i < 3; i++) c.Step(Dt, c.oldX + 0.8f, c.oldZ, 1.5f, -30f);
        Assert.IsTrue(c.holds);
    }

    [Test]
    public void TheyTurnTheChairToTheSunButNotAllTheWayRound()
    {
        float sun = HollowChair.SunYaw(-6f);
        foreach (float off in new[] { 0f, 1f, -1.5f, 1.9f })
        {
            var c = SetAt(4f, 22f, sun + off, -6f, out _);
            for (int i = 0; i < 240; i++) c.Step(Dt, 4f, 19f, 0f, -6f);
            Assert.AreEqual(ChairMood.Basks, c.mood, $"set {off} from the sun");
            Assert.AreEqual(1f, c.warm, 1e-3f);
            Assert.AreEqual(1, c.times);
        }
    }

    [Test]
    public void TooLateTheyLaughOnceAndTheNextTimeSayNothing()
    {
        var c = SetAt(-6f, 22f, Mathf.PI, 4f, out _);
        for (int i = 0; i < 30; i++) c.Step(Dt, -6f, 19f, 0f, 4f);
        Assert.AreEqual(ChairMood.Laughs, c.mood);
        for (int i = 0; i < 240; i++) c.Step(Dt, -6f, 19f, 0f, 4f);
        Assert.AreEqual(ChairMood.Gone, c.mood);
        c.Takes(-6f, 20.6f, 0f);
        for (int i = 0; i < 90; i++) c.Step(Dt, -6f, 20.6f, 0f, 4f);
        c.Down(-5f, 21f, Mathf.PI);
        for (int i = 0; i < 300; i++) c.Step(Dt, -5f, 18f, 0f, 5f);
        Assert.AreEqual(ChairMood.Still, c.mood);
    }

    [Test]
    public void WhereItIsStillToComeTheyWaitForIt()
    {
        var c = SetAt(10f, 22f, Mathf.PI, -10f, out _);
        for (int i = 0; i < 30; i++) c.Step(Dt, 10f, 19f, 0f, -10f);
        Assert.AreEqual(ChairMood.Coming, c.mood);
    }

    [TestCase(4.2f, 3)]
    [TestCase(1f, 4)]
    public void WhoeverLooksWhereItGoesHasThreeSeatsOrFourAndGivesAwayTheLast(float before, int seats)
    {
        var c = Fresh();
        float x = -34f, z = 29f, yaw = 1.4f, gave = 0f;
        for (float t = 40f; t < 320f; t += Dt)
        {
            float m = HollowChair.Minutes(t), spot = HollowSun.Spot(Mathf.Max(m, HollowChair.From), HollowChair.Floor).x;
            bool last = m > 8f;
            float goalX = last ? HollowChair.SeatX : Mathf.Min(spot + before, 20f), goalZ = last ? HollowChair.SeatZ : 21.8f, toX, toZ;
            if (c.carried)
            {
                toX = goalX;
                toZ = goalZ;
            }
            else
            {
                toX = c.x;
                toZ = c.z;
            }
            float far = Mathf.Sqrt((toX - x) * (toX - x) + (toZ - z) * (toZ - z)), look = Mathf.Atan2(toX - x, toZ - z);
            yaw += Mathf.Clamp(HollowChair.Turn(yaw, look), -3f * Dt, 3f * Dt);
            float go = Mathf.Min(Mathf.Max(0f, far - 0.9f), (c.carried ? HollowChair.CarryPace : 1.75f) * Dt);
            if (c.carried && !c.holds) go = 0f;
            x += Mathf.Sin(look) * go;
            z += Mathf.Cos(look) * go;
            c.Step(Dt, x, z, yaw, m);
            bool wants = c.old == ChairOld.Sits ? c.first || c.mood == ChairMood.Gone : c.old == ChairOld.Stands || c.old == ChairOld.Shows;
            if (wants && (c.carried ? far < 1.05f : c.old != ChairOld.Stands || !c.moved)) c.Takes(x, z, yaw);
            if (c.seated && gave == 0f) gave = m;
        }
        Assert.IsTrue(c.given, $"{c.old} {c.mood} at {c.x}, {c.z}");
        Assert.AreEqual(seats, c.times + 1);
        Assert.Less(gave, 17.5f, "in time to sit in it");
        Assert.AreEqual(0, c.late);
    }

    [Test]
    public void BeforeTheEndTheyOpenTheirEyesAndWantToTheWall()
    {
        var c = SetAt(14f, 22f, Mathf.PI, 8f, out _);
        for (int i = 0; i < 150; i++) c.Step(Dt, 14f, 19f, 0f, 9f);
        Assert.AreEqual(ChairMood.Basks, c.mood);
        for (int i = 0; i < 60; i++) c.Step(Dt, 14f, 19f, 0f, 11.5f);
        Assert.Greater(c.Light(11.5f), 0.5f);
        Assert.AreEqual(ChairMood.Gone, c.mood);
        Assert.AreEqual(0, c.late);
        for (int i = 0; i < 300; i++) c.Step(Dt, 14f, 19f, 0f, 12.5f);
        Assert.AreEqual(ChairOld.Stands, c.old, "and get up by themselves");
        Assert.That(c.oldX - c.x, Is.InRange(1.8f, 2.4f), "a few steps ahead of the chair");
        Assert.AreEqual(ChairHand.Chair, c.Takes(14f, 20.5f, 0f));
        for (int i = 0; i < 60; i++) c.Step(Dt, c.oldX, c.oldZ - 1f, 0f, 12.6f);
        Assert.IsTrue(c.holds);
    }

    [Test]
    public void SetDownShortOfTheWallTheyGoAheadToItAndGiveItAwayWhereItStandsWhenTimeIsUp()
    {
        var c = SetAt(HollowChair.SeatX - 4.4f, HollowChair.SeatZ, 4f, 5f, out _);
        Assert.IsFalse(c.atWall);
        for (int i = 0; i < 300; i++) c.Step(Dt, 22f, 17f, 0f, 13f);
        Assert.AreEqual(ChairOld.Stands, c.old);
        Assert.Less(Mathf.Abs(c.oldX - HollowChair.SeatX), 1.2f);
        for (int i = 0; i < 240; i++) c.Step(Dt, 22f, 17f, 0f, 16.5f);
        Assert.AreEqual(ChairOld.Shows, c.old);
        Assert.AreEqual(ChairHand.Seat, c.Takes(c.x - 1f, c.z, Mathf.PI / 2f));
        Assert.IsTrue(c.given);
    }

    [Test]
    public void WhenItIsOverTheyTakeTheArmAgainAndAreAtRest()
    {
        var c = SetAt(HollowChair.SeatX, HollowChair.SeatZ, 4f, 5f, out _);
        for (int i = 0; i < 240; i++) c.Step(Dt, 24f, 20f, 0f, 13f);
        c.Step(Dt, 24f, 20f, 0f, 21f);
        float toThem = Mathf.Atan2(c.oldX - 25.5f, c.oldZ - 20f);
        Assert.AreEqual(ChairHand.Arm, c.Takes(25.5f, 20f, toThem));
        Assert.AreEqual(ChairOld.Stands, c.old);
        Assert.IsTrue(c.holds);
        c.Down(20f, 20f, 0f);
        c.oldX = c.oldZ = 21f;
        for (int i = 0; i < 240; i++) c.Step(Dt, 20f, 23f, 0f, 24f);
        Assert.AreEqual(ChairMood.Rests, c.mood);
    }

    [Test]
    public void AtTheWallTheLightGrowsNarrowGoesUpAndIsGone()
    {
        float wx = HollowChair.SeatX - Mathf.Sin(HollowChair.SeatFaces) * HollowChair.WallBehind, wz = HollowChair.SeatZ - Mathf.Cos(HollowChair.SeatFaces) * HollowChair.WallBehind;
        float At(float up, float m) => HollowChair.Lit(wx, HollowChair.Floor + up, wz, m);
        Assert.AreEqual(1f, HollowChair.Lit(HollowChair.SeatX, 4.1f, HollowChair.SeatZ, 15.5f), 1e-3f);
        Assert.AreEqual(1f, HollowChair.Lit(HollowChair.SeatX - 3f, 3f, 22f, 15.5f), 1e-3f);
        Assert.AreEqual(0f, HollowChair.Lit(HollowChair.SeatX - 3f, 3f, 21f, 18f));
        Assert.AreEqual(1f, At(3f, 18f), 1e-3f);
        float was = -1f;
        for (float m = 18.2f; m < 19.8f; m += 0.2f)
        {
            float low = 0f;
            while (low < 5f && At(low, m) < 0.5f) low += 0.1f;
            Assert.GreaterOrEqual(low, was);
            was = low;
        }
        Assert.Greater(was, 3f);
        for (float up = 0f; up < 6f; up += 0.25f) Assert.AreEqual(0f, At(up, 19.96f));
    }

    [Test]
    public void BorneByTwoTheyStaySeatedAndHaveTheLightWhereTheyAreSetDown()
    {
        var c = Fresh();
        for (int i = 0; i < 300; i++)
        {
            c.Borne(Mathf.Lerp(-27f, 4f, i / 299f), 22f, HollowChair.SunYaw(-6f) + 1f);
            c.Step(Dt, c.x, c.z, 0f, -6f);
            Assert.AreEqual(ChairOld.Sits, c.old);
        }
        c.LetDown();
        for (int i = 0; i < 150; i++) c.Step(Dt, 4f, 20f, 0f, -6f);
        Assert.AreEqual(ChairMood.Basks, c.mood);
        Assert.AreEqual(1, c.times);
        c.Borne(HollowChair.SeatX + 0.5f, HollowChair.SeatZ, 0f);
        c.LetDown();
        for (int i = 0; i < 300; i++) c.Step(Dt, 22f, 20f, 0f, 14f);
        Assert.AreEqual(ChairOld.Shows, c.old);
    }

    [Test]
    public void ACrowdPartsForAChairAndForNobodyBehindIt()
    {
        Vector2 a = HollowChair.Aside(0.2f, 1.5f, 0f, 0f, 0f, 1f, 3f, 1f), b = HollowChair.Aside(-0.2f, 1.5f, 0f, 0f, 0f, 1f, 3f, 1f);
        Assert.AreEqual(1f, 0.2f + a.x, 1e-3f);
        Assert.AreEqual(-1f, -0.2f + b.x, 1e-3f);
        Assert.AreEqual(Vector2.zero, HollowChair.Aside(0.2f, -1.5f, 0f, 0f, 0f, 1f, 3f, 1f));
        Assert.AreEqual(Vector2.zero, HollowChair.Aside(1.2f, 1.5f, 0f, 0f, 0f, 1f, 3f, 1f));
    }

    [Test]
    public void TwoInStepCarryItAndTwoOutOfStepSetItDown()
    {
        var together = new ChairForTwo();
        for (int i = 0; i < 600; i++) Assert.IsFalse(together.Step(Dt, 0f, 1f, 0f, 1f));
        Assert.AreEqual(0f, together.sway);
        Assert.AreEqual(ChairForTwo.Pace, together.goZ, 1e-4f);
        var apart = new ChairForTwo();
        for (int i = 0; i < 8; i++) apart.Step(Dt, 0f, 1f, 0f, 0f);
        bool down = false;
        for (int i = 0; i < 150; i++) down |= apart.Step(Dt, 0f, 1f, 0f, 1f);
        Assert.IsTrue(down, $"{apart.Off()} out of step");
        var again = new ChairForTwo();
        for (int i = 0; i < 8; i++) again.Step(Dt, 0f, 1f, 0f, 0f);
        for (int i = 0; i < 12; i++) again.Step(Dt, 0f, 0f, 0f, 0f);
        for (int i = 0; i < 300; i++) Assert.IsFalse(again.Step(Dt, 0f, 1f, 0f, 1f), "stood still a moment and set off together");
        foreach (int late in new[] { 8, 24 })
        {
            var far = new ChairForTwo();
            down = false;
            for (int i = 0; i < 200; i++)
            {
                far.AllowsForTheLine(Dt);
                down |= far.Step(Dt, 0f, 1f, 0f, i < late ? 0f : 1f);
            }
            Assert.AreEqual(late == 24, down, $"{late * Dt} s late over a line");
        }
        var pulled = new ChairForTwo();
        down = false;
        for (int i = 0; i < 60; i++) down |= pulled.Step(Dt, 1f, 0f, -1f, 0f);
        Assert.IsTrue(down);
    }
}
