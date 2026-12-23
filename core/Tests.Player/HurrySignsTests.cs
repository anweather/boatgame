// What a hurried passage makes of the weather coming (C70, #1640): a storm due within the look ahead is a storm's stop, in the game's own look (HurryWatch) as in rest's (PassingTime); one further off than the look stops nothing; and the storm's kind handed out by name is the listed one, so asking after it by == or by type gives one answer.
using NUnit.Framework;
using UnityEngine;

public class HurrySignsTests
{
    static readonly PaceSettings pace = PaceSettings.Default;
    static readonly Vector2 OpenSea = new(30000f, 30000f);

    static double StormAt(int seed, Vector2 at)
    {
        double comes = WeatherKinds.Next(Storms.Weather, seed, at, 0.0, 3600f, pace, 100.0 * pace.DaySeconds, HurryWatch.LooksStep);
        Assert.IsFalse(double.IsNaN(comes), $"seed {seed}: no storm in a hundred days");
        return comes;
    }

    [Test]
    public void AStormDueWithinTheLookAheadStopsTheHurry([Values(1, 2, 3)] int seed)
    {
        double comes = StormAt(seed, OpenSea), lead = Storms.Weather.Lead(pace);
        foreach (double before in new[] { lead - 120.0, lead * 0.5, 180.0 })
        {
            Assert.AreEqual(Hurry.Why.Storm, HurryWatch.Signs(seed, OpenSea, comes - before, pace, 0f), $"{before:0} s before it");
            Assert.IsTrue(PassingTime.StormSigns(seed, OpenSea, comes - before, pace, 0f), $"{before:0} s before it, at rest");
        }
        Assert.IsTrue(Hurry.StopsFor(Hurry.Why.Storm));
    }

    [Test]
    public void AStormFurtherOffThanTheLookStopsNothing([Values(1, 2, 3)] int seed)
    {
        double comes = StormAt(seed, OpenSea), lead = Storms.Weather.Lead(pace);
        Assert.AreNotEqual(Hurry.Why.Storm, HurryWatch.Signs(seed, OpenSea, comes - lead - 600.0, pace, 0f));
    }

    [Test]
    public void TheStormsKindIsTheListedOne()
    {
        CollectionAssert.Contains(WeatherKinds.All, Storms.Weather);
        Assert.IsInstanceOf<Storms.Overhead>(Storms.Weather);
    }
}
