using NUnit.Framework;

// The home island begun ahead (C158): Islands takes it for the home's own plan on its seed, made whole and only once; a look on another seed, or with other options (-no-rocks), drops it so the home is made again.
public class HomeAheadTests
{
    [Test]
    public void TheHomeBegunAheadIsTakenForItsOwnPlanOnce()
    {
        var making = HomeAhead.Begin(GroundHere.FirstSeed);
        var plan = IslandPlan.Home(GroundHere.FirstSeed);
        var b = HomeAhead.Take(plan, GroundHere.FirstSeed);
        Assert.IsNotNull(b);
        Assert.AreSame(plan, b.plan);
        Assert.AreSame(making, b.making);
        b.making.Wait();
        Assert.IsFalse(b.making.IsFaulted, b.making.Exception?.ToString());
        Assert.IsNotNull(b.heights);
        Assert.Greater(b.n, 0);
        Assert.IsNull(HomeAhead.Take(plan, GroundHere.FirstSeed), "taken once");
    }

    [Test]
    public void ALookOnAnotherSeedDropsIt()
    {
        var making = HomeAhead.Begin(GroundHere.FirstSeed);
        try
        {
            int other = GroundHere.FirstSeed + 1;
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(other), other));
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(GroundHere.FirstSeed), GroundHere.FirstSeed), "dropped");
        }
        finally
        {
            making.Wait();
        }
    }

    [Test]
    public void OtherOptionsDropIt()
    {
        var was = IslandWorld.Current.Options;
        var making = HomeAhead.Begin(GroundHere.FirstSeed);
        try
        {
            IslandWorld.Current.Options = was.WithRocksHidden(!was.rocksHidden);
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(GroundHere.FirstSeed), GroundHere.FirstSeed));
            IslandWorld.Current.Options = was;
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(GroundHere.FirstSeed), GroundHere.FirstSeed), "dropped");
        }
        finally
        {
            IslandWorld.Current.Options = was;
            making.Wait();
        }
    }

    [Test]
    public void APlanOfAnotherIslandLeavesItWaiting()
    {
        var making = HomeAhead.Begin(GroundHere.FirstSeed);
        try
        {
            Assert.IsNull(HomeAhead.Take(IslandPlan.Wreck(GroundHere.FirstSeed), GroundHere.FirstSeed));
            Assert.IsNotNull(HomeAhead.Take(IslandPlan.Home(GroundHere.FirstSeed), GroundHere.FirstSeed), "still there for the home");
        }
        finally
        {
            making.Wait();
        }
    }
}
