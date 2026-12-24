// The hollow (the city in the cave): its hall is as large as told and its lake over a third of it; the sun's spot goes from the lake over the market to the school's steps in forty minutes and no rock stands in its beam; the year's noons lie from the fall to the top terrace; every way has ground under it and room for a head; no two buildings stand in one another; and the rock is the same whoever asks.
using NUnit.Framework;
using UnityEngine;

public class HollowTests
{
    static readonly HollowSolid Solid = new();

    static float Shore(float x, float z) => HollowPlan.Nearest(new Vector2(x, z), HollowPlan.Shore, out float side) * side;

    [Test]
    public void TheHallIsAsLargeAsToldAndTheLakeOverAThirdOfIt()
    {
        int floor = 0, lake = 0;
        float west = 0f, east = 0f, high = 0f;
        for (float x = -170f; x <= 170f; x += 2f)
            for (float z = -130f; z <= 130f; z += 2f)
            {
                if (HollowSolid.Within(x, z) <= 0f) continue;
                floor++;
                if (Shore(x, z) < 0f) lake++;
                west = Mathf.Min(west, x);
                east = Mathf.Max(east, x);
                high = Mathf.Max(high, HollowSolid.Roof(x, z));
            }
        Assert.That(east - west, Is.InRange(285f, 325f));
        Assert.That(high, Is.InRange(85f, 95f));
        Assert.That(lake / (float)floor, Is.InRange(0.34f, 0.5f));
        Assert.AreEqual(12f, HollowSun.MouthRadius * 2f);
    }

    [Test]
    public void TheSpotGoesFromTheLakeOverTheMarketInFortyMinutes()
    {
        Vector3 first = HollowSun.Spot(-20f, 3f), noon = HollowSun.Spot(0f, 3f), last = HollowSun.Spot(20f, 3f);
        Assert.Less(Shore(first.x - HollowSun.MouthRadius, first.z), 6f);
        Assert.AreEqual(8f, noon.x, 0.05f);
        Assert.AreEqual(22f, noon.z, 1f);
        Assert.That(last.x - first.x, Is.InRange(30f, 36f));
        Assert.Greater(last.x + HollowSun.MouthRadius, 29f);
        Assert.AreEqual(0f, HollowSun.Lit(first, -20.1f));
        Assert.AreEqual(1f, HollowSun.Lit(noon, 0f), 1e-4f);
        Assert.AreEqual(0f, HollowSun.Lit(noon, 20.1f));
    }

    [Test]
    public void NoRockStandsInTheBeam()
    {
        for (float minutes = -19f; minutes <= 19f; minutes += 2f)
        {
            var toward = HollowSun.Toward(minutes);
            var spot = HollowSun.Spot(minutes, 4.2f);
            for (float s = 0f; spot.y + toward.y * s < HollowSun.MouthHigh - 1f; s += 1.5f)
                Assert.Less(Solid.Rock(spot + toward * s), 0f, $"{minutes} minutes from noon, {s} m up the beam");
        }
    }

    [Test]
    public void TheYearsNoonsLieFromTheFallToTheTopTerrace()
    {
        float was = float.MaxValue;
        for (int day = -23; day <= 23; day++)
        {
            float z = HollowSun.DayMark(3f, day);
            Assert.Less(z, was);
            was = z;
        }
        Assert.That(HollowSun.DayMark(HollowPlan.Top, -23.4f), Is.InRange(60f, 104f));
        Assert.Less(HollowSun.DayMark(9f, 23.4f), -70f);
    }

    [Test]
    public void EveryWayHasGroundUnderItAndRoomForAHead()
    {
        foreach (var w in HollowPlan.Ways)
            for (int k = 0; k + 1 < w.at.Length; k++)
                for (float t = 0f; t <= 1f; t += 0.125f)
                {
                    var p = Vector3.Lerp(w.at[k], w.at[k + 1], t);
                    float ground = Solid.Ground(p.x, p.z, p.y + 1.6f);
                    bool meets = System.Array.Exists(HollowPlan.Ways, o => o.name != w.name && HollowPlan.Off(o.at, p.x, p.z, out float up) < o.wide * 0.5f + 1.4f && Mathf.Abs(up - p.y) < 2.5f);
                    Assert.AreEqual(p.y, ground, meets ? 1.7f : 0.75f, $"{w.name} at {p}");
                    for (float up = 0.9f; up < 1.95f; up += 0.25f) Assert.Less(Solid.Rock(new Vector3(p.x, Mathf.Max(p.y, ground) + up, p.z)), 0f, $"{w.name} at {p}, {up} m up");
                }
    }

    [Test]
    public void NoTwoBuildingsStandInOneAnother()
    {
        var all = HollowSites.All;
        TestContext.Out?.WriteLine($"{all.Length} buildings");
        Assert.That(all.Length, Is.InRange(120, 200));
        for (int i = 0; i < all.Length; i++)
            for (int j = 0; j < all.Length; j++)
            {
                if (i == j || Mathf.Abs(all[i].at.y - all[j].at.y) > 4f) continue;
                for (float a = -0.5f; a <= 0.5f; a += 0.25f)
                    for (float b = 0f; b <= 1f; b += 0.25f)
                    {
                        var p = all[i].at + all[i].Right * (all[i].wide * a) + all[i].Into * (all[i].deep * b);
                        Assert.Greater(all[j].Off(p.x, p.z), 0.1f, $"{all[i].name} and {all[j].name}");
                    }
            }
    }

    [Test]
    public void TheRockIsTheSameWhoeverAsks()
    {
        var other = new HollowSolid();
        for (int i = 0; i < 400; i++)
        {
            var p = new Vector3(-140f + 280f * GorgeNoise.Hash(i, 1, 1, 1), 60f * GorgeNoise.Hash(i, 2, 1, 1), -100f + 200f * GorgeNoise.Hash(i, 3, 1, 1));
            Assert.AreEqual(Solid.Rock(p), other.Rock(p));
        }
    }
}
