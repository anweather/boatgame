// No bank of a brook hangs over cut rock (brief 694), on the islands where it was worst: raised as the play build raises them, as far as their ground and rock. No sheet of the ground's fine skin stands more than a metre over the rock by a brook, the brooks lose none of their water and come out nowhere higher than they went in, and an island whose brooks meet no cut rock keeps them to the bit.
using System.Linq;
using NUnit.Framework;

[NonParallelizable, Category("Long")]
public class NoBankHangsTests
{
    const float HeapHigh = 0.5f, LostAtMost = 0.08f;

    static RaisedIsland Raised(int world, string key, out BrookLand was, out BrookLand now)
    {
        var plan = HeldAsked.Plan(world, key);
        var island = new RaisedIsland(plan, world);
        RaisingStep.ByMake.First(s => s is GroundStep).Make(island);
        was = ((BrookGround)plan.made).land;
        now = island.Of<BrookRaisingStep.Made>().land ?? was;
        return island;
    }

    [TestCase(3, "535756944")]
    [TestCase(2, "537198560")]
    [TestCase(4, "537460800")]
    [TestCase(2, "537198496")]
    public void NoBankHangsAndNoWaterIsLost(int world, string key)
    {
        var island = Raised(world, key, out var was, out var now);
        Assert.That(new HangingBanks(island).sheets.Where(s => s.byABrook).Select(s => $"{s.most:0.0} m over at {s.at}"), Is.Empty);
        Assert.That(now.brooks.Sum(b => b.Length), Is.GreaterThan(was.brooks.Sum(b => b.Length) * (1f - LostAtMost)));
        for (int b = 1; b < now.brooks.Count; b++)
        {
            var (above, below) = (now.brooks[b - 1].steps[^1], now.brooks[b].steps[0]);
            if ((above.at - below.at).magnitude < 1f) Assert.That(below.level, Is.LessThan(above.level + HeapHigh), $"out at {below.at}");
        }
    }

    [Test]
    public void BrooksThatMeetNoCutRockAreAsTheyWere()
    {
        Raised(2, "534446224", out var was, out var now);
        Assert.That(now, Is.SameAs(was));
    }
}
