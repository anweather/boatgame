using NUnit.Framework;
using UnityEngine;

// Washing up (B11): when a swimmer is lost, and where they come to.
public class WashUpTests
{
    const float Step = 0.02f;

    static float Swim(float seconds, bool swimming, bool hangingOn, bool aboard, float nearestBoat, bool shallows, out float lostAt)
    {
        float adrift = 0f;
        lostAt = -1f;
        for (float t = 0f; t < seconds; t += Step)
        {
            adrift = WashUp.Tick(adrift, WashUp.InOpenWater(swimming, hangingOn, aboard), WashUp.FarFromAll(nearestBoat, shallows), Step);
            if (lostAt < 0f && WashUp.IsLost(adrift)) lostAt = t + Step;
        }
        return adrift;
    }

    [Test]
    public void LostAfterNinetySecondsFarFromEverything()
    {
        Swim(120f, true, false, false, 300f, false, out float lostAt);
        Assert.AreEqual(WashUp.LostAfter, lostAt, 0.1f);
    }

    [Test]
    public void NotLostTwentyMetresFromTheRaftForFiveMinutes()
    {
        Swim(300f, true, false, false, 20f, false, out float lostAt);
        Assert.Less(lostAt, 0f);
    }

    [Test]
    public void NotLostHangingOnOrStandingInTheShallowsOrAboard()
    {
        Swim(300f, true, true, false, 300f, false, out float hanging);
        Swim(300f, false, false, false, 300f, false, out float wading);
        Swim(300f, true, false, false, 300f, true, out float nearShallows);
        Swim(300f, false, false, true, 300f, false, out float aboard);
        Assert.Less(hanging, 0f, "hanging on");
        Assert.Less(wading, 0f, "standing in the shallows");
        Assert.Less(nearShallows, 0f, "swimming with shallows near");
        Assert.Less(aboard, 0f, "aboard");
    }

    [Test]
    public void TakingHoldClearsIt()
    {
        float adrift = Swim(80f, true, false, false, 300f, false, out _);
        Assert.Greater(adrift, 70f);
        adrift = WashUp.Tick(adrift, WashUp.InOpenWater(true, true, false), true, Step);
        Assert.AreEqual(0f, adrift);
    }

    [Test]
    public void TheSignComesFromFortyFiveSeconds()
    {
        Assert.AreEqual(0f, WashUp.Weariness(30f));
        Assert.AreEqual(0f, WashUp.Weariness(WashUp.SignFrom));
        Assert.AreEqual(0.5f, WashUp.Weariness((WashUp.SignFrom + WashUp.LostAfter) * 0.5f), 1e-4f);
        Assert.AreEqual(1f, WashUp.Weariness(WashUp.LostAfter));
    }

    [Test]
    public void ShallowsNearTheVillageAndNoneAtTheStorm()
    {
        var storm = new Vector2(CastawayPlaces.StormAt.x, CastawayPlaces.StormAt.z);
        Assert.IsFalse(WashUp.ShallowsNear(1, storm));
        Assert.IsTrue(WashUp.ShallowsNear(1, IslandPlan.Home(1).DockHead));
    }

    [Test]
    public void FromTheStormTheNearestBeachIsAMetreAboveTheSea()
    {
        var storm = new Vector2(CastawayPlaces.StormAt.x, CastawayPlaces.StormAt.z);
        var shores = WashUp.Shores(1, storm);
        Assert.Greater(shores.Count, 0);
        var first = shores[0];
        Assert.AreEqual(WashUp.AboveSea, first.at.y, 0.25f);
        var inland = Quaternion.Euler(0f, first.facing, 0f) * Vector3.forward;
        var seaward = new Vector2(first.at.x - inland.x * 4f, first.at.z - inland.z * 4f);
        Assert.Less(first.plan.Height(seaward), WashUp.AboveSea, "seaward of it is lower");
        var land = new Vector2(first.at.x + inland.x * 6f, first.at.z + inland.z * 6f);
        Assert.GreaterOrEqual(first.plan.Height(land), WashUp.AboveSea, "inland of it is land");
        Assert.Greater(first.away, 1000f);
        Assert.Less(first.away, 6000f);
        for (int i = 1; i < shores.Count; i++) Assert.GreaterOrEqual(shores[i].away, first.away);
    }

    [Test]
    public void LostWithNoShoreInReachOneComesToTheHomeIslandsBeach()
    {
        const int seed = 1;
        var lost = IslandPlan.Home(seed).DockHead + IslandPlan.Home(seed).villageWay * 900f;
        Assert.AreEqual(0, WashUp.Shores(seed, lost, 360, 1f).Count, "no shore within a metre: before B336, nowhere to come to");
        var shores = WashUp.OrHome(seed, WashUp.Shores(seed, lost, 360, 1f), out bool home);
        Assert.IsTrue(home);
        Assert.Greater(shores.Count, 0);
        var homePlan = IslandPlan.Home(seed);
        Assert.AreEqual(homePlan.centre, shores[0].plan.centre, "the home island");
        TestContext.Out?.WriteLine($"no shore in reach: comes to ({shores[0].at.x:0.0}, {shores[0].at.z:0.0}) on the home island, {(new Vector2(shores[0].at.x, shores[0].at.z) - homePlan.DockHead).magnitude:0} m from the dock's head");
        WashUp.OrHome(seed, WashUp.Shores(seed, lost), out bool stillHome);
        Assert.IsFalse(stillHome, "with a shore in reach, the nearest as before");
    }
}
