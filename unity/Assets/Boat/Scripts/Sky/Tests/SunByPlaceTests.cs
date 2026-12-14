using NUnit.Framework;
using UnityEngine;

// The sun by place (W21, D57): the hour at a place is home's hour and an hour more for every 10 km east, the same as home's at home and joined across the seam, the days at a place turning over at its own midnight; the noon sun stands as high as the latitude lets it, 75 degrees at home, 30 by the ice wall, overhead on the sand coast.
public class SunByPlaceTests
{
    static readonly PaceSettings Pace = PaceSettings.Default;
    static readonly Vector2 Home = World.HomeCentre;

    [Test]
    public void TheHourAtAPlaceRunsAnHourLaterForEveryTenKilometresEast()
    {
        for (double world = 0.0; world < 3.0 * Pace.DaySeconds; world += 517.0)
        {
            float home = Pace.HourAt(world, 0f);
            Assert.AreEqual(home, Pace.HourAt(world, 0f, Home), 1e-4f, "home keeps its hour");
            Assert.AreEqual(home, Pace.HourAt(world, 1.5f, Home + new Vector2(0f, 40000f)) - 1.5f, 1e-3f, "north and south share an hour");
            Assert.AreEqual(0f, Mathf.DeltaAngle(15f * (home + 3f), 15f * Pace.HourAt(world, 0f, Home + new Vector2(30000f, 0f))), 0.02f, "30 km east is three hours later");
            Assert.AreEqual(0f, Mathf.DeltaAngle(15f * (home - 5f), 15f * Pace.HourAt(world, 0f, Home - new Vector2(50000f, 0f))), 0.02f, "50 km west is five hours earlier");
            float east = Pace.HourAt(world, 0f, new Vector2(World.East - 1f, 0f)), west = Pace.HourAt(world, 0f, new Vector2(World.West, 0f));
            Assert.AreEqual(0f, Mathf.DeltaAngle(east * 15f, west * 15f), 0.02f, "the seam joins");
        }
    }

    [Test]
    public void TheDaysAtAPlaceTurnAtItsOwnMidnight()
    {
        var east = Home + new Vector2(60000f, 0f);
        for (double world = 0.0; world < 2.0 * Pace.DaySeconds; world += 211.0)
        {
            double days = Pace.DaysAt(world, 0f, east);
            Assert.AreEqual(Pace.HourAt(world, 0f, east), (float)((days - System.Math.Floor(days)) * 24.0), 2e-3f);
            Assert.AreEqual(Pace.Days(world, 0f), Pace.DaysAt(world, 0f, Home), 1e-9);
        }
    }

    [TestCase(0f, 30f)]
    [TestCase(55.8f, 75f)]
    [TestCase(120f, 90f)]
    public void TheNoonSunStandsAsHighAsTheLatitudeLets(float kmFromWall, float noon)
    {
        float y = Warmth.WallLine - kmFromWall * 1000f;
        float up = Mathf.Asin(Sky.SunDirection(12f, Warmth.Latitude(y)).y) * Mathf.Rad2Deg;
        Assert.AreEqual(noon, up, 0.3f);
        Assert.AreEqual(90f - Warmth.Latitude(y), up, 0.01f);
    }
}
