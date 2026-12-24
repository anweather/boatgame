// The air on the way up (WayUpAir): it rains at the harbour and not over the cloud; one sees less far the higher one climbs, a few steps inside the cloud, and out of it within seconds of the basket's pace; nowhere a leap; far out at sea it is the world's own weather; and the game's fog gives back the distance that was asked for.
using NUnit.Framework;
using UnityEngine;

public class WayUpAirTests
{
    const float Base = 1500f, Top = 1840f;

    [Test]
    public void ItRainsAtTheFootDripsUnderTheCloudAndIsDryAbove()
    {
        Assert.AreEqual(WayUpAir.Rains, WayUpAir.Rain(2f, Base, 0f), 0.01f);
        Assert.That(WayUpAir.Rain(PeakSeats.HighHigh, Base, 0f), Is.InRange(0.05f, 0.25f));
        Assert.AreEqual(0f, WayUpAir.Rain(Base + 20f, Base, 0f));
        Assert.AreEqual(0f, WayUpAir.Rain(2f, Base, 6000f));
    }

    [Test]
    public void OneSeesLessTheHigherAndThenAllOfIt()
    {
        float was = float.MaxValue;
        for (float h = 0f; h < Base + 60f; h += 10f)
        {
            float now = WayUpAir.Sees(h, Base, Top, 0f);
            Assert.LessOrEqual(now, was + 0.01f, $"{h}");
            was = now;
        }
        Assert.Less(WayUpAir.Sees(1700f, Base, Top, 0f), 13f);
        Assert.Greater(WayUpAir.Sees(Top + WayUpAir.OverTop, Base, Top, 0f), WayUpAir.Clear - 10f);
        Assert.Greater(WayUpAir.Sees(PeakHanging.BasketAt.y - PeakMountain.Sea, Base, Top, 0f), WayUpAir.Clear - 10f, "the town is in the sun");
        Assert.Greater(WayUpAir.Sees(2f, Base, Top, 8000f), WayUpAir.Clear - 10f);
    }

    [Test]
    public void NowhereALeapAtTheBasketsPace()
    {
        for (float h = 0f; h < 2300f; h += 3f) Assert.Less(Mathf.Abs(Mathf.Log(WayUpAir.Sees(h + 3f, Base, Top, 0f) / WayUpAir.Sees(h, Base, Top, 0f))), 0.4f, $"{h}");
    }

    [Test]
    public void TheGamesFogGivesTheDistanceBack()
    {
        foreach (float sees in new[] { 12f, 45f, 300f, 2600f, 30000f })
        {
            var (fog, deep) = WayUpAir.AsFog(sees);
            Assert.AreEqual(sees, Fog.SeeFar(new Fog.Amounts { fog = fog, deep = deep }, Pace.Settings), sees * 0.02f);
        }
    }
}
