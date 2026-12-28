// The mountain's lift as a true machine (brief 312): the water it asks lifts whoever rides and no more, it comes in gently under a braking hand, one hand is too few for a full basket going down, a brake let go is heard long before it is felt and never costs more than a barrel, and its rope is never near breaking.
using NUnit.Framework;
using UnityEngine;

public class CloudPeakLiftTests
{
    static CloudPeakLift With(int riders, float water) => new() { riders = riders, water = water };

    [Test]
    public void TheWaterItAsksForLiftsThemAndALittleLessDoesNot()
    {
        for (int n = 0; n <= 4; n++)
        {
            float asked = new CloudPeakLift().WaterFor(n);
            var enough = With(n, asked);
            Assert.Greater(enough.Pull, enough.Rubs, $"{n} aboard");
            enough.water = asked * 0.8f;
            Assert.Less(enough.Pull, enough.Rubs, $"{n} aboard, a fifth too little water");
        }
    }

    [Test]
    public void MoreRidersAskMoreWaterAndFourAreTheMost()
    {
        var lift = new CloudPeakLift();
        for (int n = 1; n <= 4; n++) Assert.Greater(lift.WaterFor(n), lift.WaterFor(n - 1));
        Assert.AreEqual(4, lift.MostUp);
        Assert.LessOrEqual(lift.WaterFor(4), lift.barrelHolds);
        Assert.Greater(lift.WaterFor(5), lift.barrelHolds, "a fifth would not be lifted by a full barrel");
    }

    [Test]
    public void EmptiedAtTheFootTheBarrelIsDrawnUpByTheEmptyBasket()
    {
        var lift = With(0, 0f);
        Assert.Less(lift.Pull, 0f);
        Assert.Greater(-lift.Pull, lift.Rubs);
        Assert.AreEqual(CloudPeakLift.End.Lands, lift.Ride(false, 0, true).end);
    }

    [Test]
    public void ABrakingHandBringsItInGentlyBothWays()
    {
        for (int n = 0; n <= 4; n++)
            foreach (bool up in new[] { true, false })
            {
                var ride = new CloudPeakLift().Ride(up, n, true);
                Assert.AreEqual(CloudPeakLift.End.Lands, ride.end, $"{n} aboard, up {up}");
                Assert.Less(ride.fastest, 3f);
                Assert.Less(ride.seconds, 480f, "eight minutes a pitch, and time runs by when all sit");
            }
    }

    [Test]
    public void TwoHandsHoldAnyLoadAndOneHandDoesNotHoldTwoGoingDown()
    {
        for (int n = 0; n <= 4; n++)
        {
            Assert.IsTrue(With(n, 0f).HeldBy(2), $"{n} going down");
            Assert.IsTrue(With(n, new CloudPeakLift().WaterFor(n)).HeldBy(2), $"{n} going up");
            Assert.AreEqual(n < 2, With(n, 0f).HeldBy(1), $"{n} going down, one hand");
        }
        Assert.IsTrue(With(0, new CloudPeakLift().barrelHolds).HeldBy(2), "a full barrel against an empty basket");
    }

    [Test]
    public void LetGoUpwardWithTheRightWaterItOnlyLands()
    {
        for (int n = 0; n <= 4; n++) Assert.AreEqual(CloudPeakLift.End.Lands, new CloudPeakLift().Ride(true, n, false).end, $"{n} aboard");
    }

    [Test]
    public void LetGoDownwardItRunsAwayAndTheFanKeepsItFromMoreThanABrokenBarrel()
    {
        float before = 0f;
        for (int n = 1; n <= 4; n++)
        {
            var ride = new CloudPeakLift().Ride(false, n, false);
            Assert.AreEqual(CloudPeakLift.End.StovesTheBarrel, ride.end);
            Assert.Greater(ride.fastest, before);
            Assert.Less(ride.fastest, 12f, "the fan holds it to a galloping horse's pace");
            Assert.Greater(ride.seconds, 60f, "over a minute in which to take hold again");
            before = ride.fastest;
        }
    }

    [Test]
    public void TakenHoldOfAgainARunawayStops()
    {
        var lift = With(4, 0f);
        lift.climbed = lift.length;
        for (int k = 0; k < 400; k++) lift.Step(0f, 0, 0.05f);
        Assert.Greater(Mathf.Abs(lift.pace), 6f);
        float from = lift.climbed;
        var end = CloudPeakLift.End.Running;
        for (int k = 0; k < 2000 && end == CloudPeakLift.End.Running; k++) end = lift.Step(1f, 2, 0.05f);
        Assert.AreEqual(CloudPeakLift.End.Stands, end);
        Assert.Less(from - lift.climbed, 200f);
    }

    [Test]
    public void TheRopeIsFiveTimesAsStrongAsItsWorstLoad()
    {
        var lift = With(4, new CloudPeakLift().barrelHolds);
        Assert.Greater(lift.RopeSafety, 5f);
    }

    [Test]
    public void APitchIsAsLongAndAsSteepAsTheWallItGoesUp()
    {
        var lift = new CloudPeakLift();
        for (int k = 1; k < CloudPeakGround.LedgeHeights.Length; k++)
        {
            float up = CloudPeakGround.LedgeHeights[k] - CloudPeakGround.LedgeHeights[k - 1];
            float over = CloudPeakGround.WallRadius(CloudPeakGround.LedgeHeights[k - 1]) - CloudPeakGround.WallRadius(CloudPeakGround.LedgeHeights[k]);
            Assert.AreEqual(lift.length, Mathf.Sqrt(up * up + over * over), 20f);
            Assert.AreEqual(lift.lean, Mathf.Atan2(up, over) * Mathf.Rad2Deg, 2f);
        }
    }
}
