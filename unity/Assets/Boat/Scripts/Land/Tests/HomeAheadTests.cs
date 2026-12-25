using NUnit.Framework;

// The home island begun ahead (C158): Islands takes it for the home's own plan on its seed, made whole and only once; a look on another seed, or with other options (-no-rocks), drops it so the home is made again.
public class HomeAheadTests
{
    [Test]
    public void TheHomeBegunAheadIsTakenForItsOwnPlanOnce()
    {
        var making = HomeAhead.Begin(Islands.FirstSeed);
        var plan = IslandPlan.Home(Islands.FirstSeed);
        var b = HomeAhead.Take(plan, Islands.FirstSeed);
        Assert.IsNotNull(b);
        Assert.AreSame(plan, b.plan);
        Assert.AreSame(making, b.making);
        b.making.Wait();
        Assert.IsFalse(b.making.IsFaulted, b.making.Exception?.ToString());
        Assert.IsNotNull(b.heights);
        Assert.Greater(b.n, 0);
        Assert.IsNull(HomeAhead.Take(plan, Islands.FirstSeed), "taken once");
    }

    [Test]
    public void ALookOnAnotherSeedDropsIt()
    {
        var making = HomeAhead.Begin(Islands.FirstSeed);
        try
        {
            int other = Islands.FirstSeed + 1;
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(other), other));
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(Islands.FirstSeed), Islands.FirstSeed), "dropped");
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
        var making = HomeAhead.Begin(Islands.FirstSeed);
        try
        {
            IslandWorld.Current.Options = was.WithRocksHidden(!was.rocksHidden);
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(Islands.FirstSeed), Islands.FirstSeed));
            IslandWorld.Current.Options = was;
            Assert.IsNull(HomeAhead.Take(IslandPlan.Home(Islands.FirstSeed), Islands.FirstSeed), "dropped");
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
        var making = HomeAhead.Begin(Islands.FirstSeed);
        try
        {
            Assert.IsNull(HomeAhead.Take(IslandPlan.Wreck(Islands.FirstSeed), Islands.FirstSeed));
            Assert.IsNotNull(HomeAhead.Take(IslandPlan.Home(Islands.FirstSeed), Islands.FirstSeed), "still there for the home");
        }
        finally
        {
            making.Wait();
        }
    }
}
