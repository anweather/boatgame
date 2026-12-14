// The world's warmth (W09, D57): the study's table read back row by row (the noon sun, the air at 14 h and 5 h, the sea), the sand's wider swing, cloud halving it, the air's fall with height, the local hour sweeping east and joining at the seam, frost only near the wall, and the same answer for the same place and moment wherever it is asked.
using NUnit.Framework;
using UnityEngine;

public class WarmthTests
{
    static Vector2 FromWall(float km) => new Vector2(World.HomeCentre.x, Warmth.WallLine - km * 1000f);

    static Vector2 Home => World.HomeCentre;

    [TestCase(0f, 30f, -4f, -12f, -1.5f)]
    [TestCase(12f, 40f, 3f, -3f, 0f)]
    [TestCase(30f, 54f, 15f, 8f, 10f)]
    [TestCase(86f, 82f, 34f, 25f, 28f)]
    [TestCase(120f, 90f, 36f, 26f, 29f)]
    public void TheTableReadsBackRowByRow(float km, float sun, float at14, float at5, float sea)
    {
        var at = FromWall(km);
        Assert.That(Warmth.SunAtNoon(at.y), Is.EqualTo(sun).Within(1f));
        Assert.That(Warmth.Air(at, 14f), Is.EqualTo(at14).Within(1e-3f));
        Assert.That(Warmth.Air(at, 5f), Is.EqualTo(at5).Within(1e-3f));
        Assert.That(Warmth.Sea(at.y), Is.EqualTo(sea).Within(1e-3f));
    }

    [Test]
    public void HomeKeepsItsSunAndIsWarm()
    {
        Assert.That(Warmth.HomeFromWall, Is.EqualTo(56f).Within(0.5f));
        Assert.That(Warmth.Latitude(Home.y), Is.EqualTo(15f).Within(1e-4f));
        Assert.That(Warmth.SunAtNoon(Home.y), Is.EqualTo(75f).Within(1e-4f));
        Assert.That(Warmth.Air(Home, 14f), Is.EqualTo(29f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 5f), Is.EqualTo(23f).Within(1e-3f));
        Assert.That(Warmth.Sea(Home.y), Is.EqualTo(26f).Within(1e-3f));
        Assert.That(Warmth.Latitude(FromWall(0f).y), Is.EqualTo(60f).Within(1e-4f));
        Assert.That(Warmth.Latitude(FromWall(120f).y), Is.EqualTo(0f).Within(1e-4f));
    }

    [Test]
    public void TheSandSwingsWideAndAnIslandWiderThanTheSea()
    {
        var coast = FromWall(120f);
        Assert.That(Warmth.Air(coast, 14f, Warmth.Ground.Sand), Is.EqualTo(41f).Within(1e-3f));
        Assert.That(Warmth.Air(coast, 5f, Warmth.Ground.Sand), Is.EqualTo(19f).Within(1e-3f));
        Assert.That(Warmth.DaySwing(Home.y, Warmth.Ground.Sea), Is.EqualTo(3f).Within(1e-3f));
        Assert.That(Warmth.DaySwing(Home.y, Warmth.Ground.Island), Is.EqualTo(6f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 14f, Warmth.Ground.Island), Is.EqualTo(32f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 5f, Warmth.Ground.Island), Is.EqualTo(20f).Within(1e-3f));
    }

    [Test]
    public void ColdestBeforeDawnAndWarmestAtTwoInTheAfternoon()
    {
        float coldest = 0f, warmest = 0f, low = float.MaxValue, high = float.MinValue;
        for (float h = 0f; h < 24f; h += 0.05f)
        {
            float air = Warmth.Air(Home, h, Warmth.Ground.Island);
            if (air < low) { low = air; coldest = h; }
            if (air > high) { high = air; warmest = h; }
        }
        Assert.That(coldest, Is.EqualTo(5f).Within(0.06f));
        Assert.That(warmest, Is.EqualTo(14f).Within(0.06f));
        Assert.That(Warmth.Air(Home, 23.999f), Is.EqualTo(Warmth.Air(Home, 0f)).Within(1e-3f));
    }

    [Test]
    public void CloudHalvesTheSwing()
    {
        Assert.That(Warmth.Air(Home, 14f, cloud: 1f), Is.EqualTo(27.5f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 5f, cloud: 1f), Is.EqualTo(24.5f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 14f, cloud: 0.5f), Is.EqualTo(28.25f).Within(1e-3f));
    }

    [Test]
    public void TheAirIsCoolerHigherUp()
    {
        Assert.That(Warmth.Air(Home, 14f, Warmth.Ground.Island, height: 600f), Is.EqualTo(32f - 3.9f).Within(1e-3f));
        Assert.That(Warmth.Air(Home, 14f, height: -20f), Is.EqualTo(29f).Within(1e-3f));
    }

    [Test]
    public void TheSeaLagsAndNeverFreezesAboveSaltWater()
    {
        for (float km = -5f; km <= 130f; km += 0.5f)
            Assert.That(Warmth.Sea(FromWall(km).y), Is.GreaterThanOrEqualTo(Warmth.SeaFreezes));
        var halfway = FromWall(30f);
        Assert.That(Warmth.At(halfway, 5f, cloud: 1f).Sea, Is.EqualTo(Warmth.At(halfway, 14f).Sea));
    }

    [Test]
    public void FrostOnlyNearTheWall()
    {
        for (float km = 0f; km <= 12f; km += 0.5f)
            Assert.That(Warmth.Air(FromWall(km), 5f), Is.LessThan(0f), $"{km} km");
        for (float km = 17f; km <= 120f; km += 0.5f)
            Assert.That(Warmth.Air(FromWall(km), 5f), Is.GreaterThan(0f), $"{km} km");
    }

    [Test]
    public void TheLocalHourSweepsEastAndJoinsAtTheSeam()
    {
        Assert.That(Warmth.LocalHour(8f, Home.x), Is.EqualTo(8f).Within(1e-4f));
        Assert.That(Warmth.LocalHour(8f, Home.x + 30000f), Is.EqualTo(11f).Within(1e-3f));
        Assert.That(Warmth.LocalHour(8f, Home.x - 10000f), Is.EqualTo(7f).Within(1e-3f));
        Assert.That(Warmth.LocalHour(0f, Home.x + 117000f), Is.EqualTo(11.7f).Within(1e-3f));
        float east = Warmth.LocalHour(0f, World.East - 1f), west = Warmth.LocalHour(0f, World.West);
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(east * 15f, west * 15f)) / 15f, Is.LessThan(0.01f));
        Assert.That(Warmth.LocalHour(20f, Home.x + 60000f), Is.EqualTo(2f).Within(1e-3f));
        var noonHere = new Vector2(Home.x + 60000f, Home.y);
        Assert.That(Warmth.Air(noonHere, 8f), Is.EqualTo(29f).Within(1e-3f));
    }

    [Test]
    public void TheSameAnswerForTheSamePlaceAndMoment()
    {
        for (float x = World.West; x < World.East; x += 7919f)
            for (float km = 0f; km <= 120f; km += 13f)
            {
                var at = new Vector2(x, Warmth.WallLine - km * 1000f);
                var once = Warmth.At(at, 9.25f, Warmth.Ground.Island, 0.3f, 120f);
                var again = Warmth.At(at, 9.25f, Warmth.Ground.Island, 0.3f, 120f);
                Assert.That(again.Air, Is.EqualTo(once.Air));
                Assert.That(again.Sea, Is.EqualTo(once.Sea));
                var roundTheWorld = Warmth.At(new Vector2(x + World.Around, at.y), 9.25f, Warmth.Ground.Island, 0.3f, 120f);
                Assert.That(roundTheWorld.Air, Is.EqualTo(once.Air).Within(1e-3f));
            }
    }

    [Test]
    public void NoSeasonChangesNothingAndATiltMovesTheSun()
    {
        Assert.That(Warmth.Air(Home, 14f, declination: 0f), Is.EqualTo(Warmth.Air(Home, 14f)));
        Assert.That(Warmth.SunAtNoon(Home.y, 15f), Is.EqualTo(90f).Within(1e-4f));
        var wall = FromWall(0f);
        Assert.That(Warmth.DaySwing(wall.y, declination: 20f), Is.GreaterThan(Warmth.DaySwing(wall.y)));
    }
}
