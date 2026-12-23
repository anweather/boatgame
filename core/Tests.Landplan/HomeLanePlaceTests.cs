// The calmer lane of sea from home to the nearest great city (K17), as places: it runs from the one to the other and no further, how far off it a sailor is, its far part, the short way round the world where the seam is nearer, and none where no city is found.
using NUnit.Framework;
using UnityEngine;

public class HomeLanePlaceTests
{
    static readonly Vector2 Home = new(300f, -500f), City = new(3300f, 3500f);

    static void Same(Vector2 asked, Vector2 got, string what) => Assert.Less((asked - got).magnitude, 0.05f, $"{what}: {got}, not {asked}");

    [Test]
    public void TheLaneRunsFromHomeToTheCityAndNoFurther()
    {
        var lane = new HomeLaneEnds(Home, City, true);
        Vector2 way = new(0.6f, 0.8f), aside = new(-0.8f, 0.6f);
        Assert.AreEqual(5f, lane.Km, 1e-3f);
        Same(way, lane.Way, "its way");
        Same(aside, lane.Across, "across it");
        Same(Home + way * 2500f, lane.Middle, "its middle");
        Same(Home + way * 1000f, lane.Nearest(Home + way * 1000f + aside * 700f), "nearest to a boat beside it");
        Assert.AreEqual(700f, lane.Off(Home + way * 1000f + aside * 700f), 0.05f);
        Assert.AreEqual(700f, lane.Off(Home + way * 4000f - aside * 700f), 0.05f);
        Assert.AreEqual(0f, lane.Off(Home + way * 3000f), 0.05f);
        Same(Home, lane.Nearest(Home - way * 900f), "nearest behind home");
        Same(City, lane.Nearest(City + way * 900f), "nearest past the city");
        Assert.AreEqual(900f, lane.Off(City + way * 900f), 0.05f);
    }

    [Test]
    public void ItsPartBeyondTheHomeWatersStartsFurtherOutAndEndsAtTheCity()
    {
        var lane = new HomeLaneEnds(Home, City, true);
        var beyond = lane.Beyond(2000f);
        Same(Home + new Vector2(0.6f, 0.8f) * 2000f, beyond.home, "where it starts");
        Same(City, beyond.city, "where it ends");
        Same(City, lane.Beyond(9000f).home, "it never starts past the city");
    }

    [Test]
    public void TheLaneGoesTheShortWayRoundTheWorld()
    {
        var home = new Vector2(World.Around * 0.5f - 1000f, 0f);
        var city = new Vector2(-World.Around * 0.5f + 1000f, 0f);
        var lane = new HomeLaneEnds(home, city, true);
        Assert.AreEqual(2f, lane.Km, 0.01f);
        Assert.AreEqual(300f, lane.Off(new Vector2(-World.Around * 0.5f + 500f, 300f)), 0.1f, "a boat past the seam");
    }

    [Test]
    public void WithNoCityThereIsNoLane()
    {
        var none = new HomeLaneEnds(Home, City, false);
        Assert.AreEqual(0f, none.Km);
        Assert.AreEqual(float.PositiveInfinity, none.Off(Home));
        Assert.IsFalse(none.Beyond(100f).any);
    }
}
