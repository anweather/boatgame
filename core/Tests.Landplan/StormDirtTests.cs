using System;
using System.Linq;
using NUnit.Framework;

// A storm where the dirt stays (StormGround with what the long ages left, StormStones, #1819), on the made dome of LongAgesTests: for each size what was dug lies again or is gone out, the boulders go least far and the mud farthest, a boulder let go by its bank lies lower down after the storm while one on firm ground stays, no stone hangs, the same steps give the same, and without what was left the storm is as it was.
public class StormDirtTests
{
    static readonly Lazy<(StreamBeds beds, DirtLaid dirt, int which)> Land = new(() =>
    {
        var a = LongAgesTests.Dome();
        a.dirtStays = true;
        var beds = new StreamBeds(new LongAges(a), 12000.0);
        return (beds, new DirtLaid(beds), Enumerable.Range(0, beds.all.Count).Where(k => beds.all[k].into < 0).OrderByDescending(k => beds.all[k].many).First());
    });

    static StormGround Fresh(bool withDirt = true)
    {
        var (beds, dirt, which) = Land.Value;
        return new StormGround(beds, dirt.ground, which, 170, StormGround.Town(beds.all[which], 0, 7), withDirt ? dirt : null);
    }

    static StormStones Stones(StormGround s) => new(s, Enumerable.Range(0, s.many).Where(i => i % 23 == 0 && Math.Abs(s.off[i]) < s.half[s.station[i]] + 700 && s.station[i] < s.mouth - 20).Select(i => (s.left + s.cellX[i] * StormGround.Cell, s.low + s.cellY[i] * StormGround.Cell, 200 + i % 5 * 90)));

    static (StormGround storm, StormStones stones) After(int storms = 1)
    {
        var s = Fresh();
        var stones = Stones(s);
        for (int k = 0; k < 40 * storms; k++)
        {
            s.Step(StormGround.Flood(k % 40, 40));
            stones.Step(StormGround.Flood(k % 40, 40));
        }
        return (s, stones);
    }

    [Test]
    public void ForEachSizeWhatWasDugLiesAgainOrIsGone()
    {
        var s = After().storm;
        double lost = 0.0;
        for (int i = 0; i < s.many; i++) lost += s.start[i] - (double)s.ground[i];
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            Assert.That(s.dug[k], Is.EqualTo(s.again[k] + s.onTheBar[k] + s.gone[k]), $"size {k}");
            Assert.That(s.leaves[k].Min(), Is.GreaterThanOrEqualTo(0));
        }
        TestContext.Out?.WriteLine(string.Join("; ", Enumerable.Range(0, 3).Select(k => $"size {k}: dug {s.dug[k] / WaterCuts.One / 4:0.0} m3, again {s.again[k] / WaterCuts.One / 4:0.0}, bar {s.onTheBar[k] / WaterCuts.One / 4:0.0}, gone {s.gone[k] / WaterCuts.One / 4:0.0}")));
        Assert.That(lost, Is.EqualTo(s.gone.Sum()));
        Assert.That(s.gone.Sum(), Is.GreaterThan(0.0));
        Assert.That(s.again[LongAges.Gravel] / s.dug[LongAges.Gravel], Is.GreaterThan(s.again[LongAges.Mud] / s.dug[LongAges.Mud]));
    }

    [Test]
    public void ABoulderLetGoByItsBankLiesLowerDown()
    {
        var s = Fresh();
        var was = Stones(s).all;
        var (after, stones) = After();
        int moved = 0, onward = 0;
        for (int n = 0; n < was.Count; n++)
        {
            var (a, b) = (was[n], stones.all[n]);
            if (!b.moved)
            {
                Assert.That((b.x, b.y), Is.EqualTo((a.x, a.y)));
                Assert.That(a.stood - (double)stones.Height(b), Is.LessThanOrEqualTo(StormStones.LetsGo));
                continue;
            }
            moved++;
            Assert.That(stones.Height(b), Is.LessThan(a.stood), $"stone {n}");
            if (stones.Station(b) > s.station[Enumerable.Range(0, s.many).First(i => s.left + s.cellX[i] * StormGround.Cell == a.x && s.low + s.cellY[i] * StormGround.Cell == a.y)]) onward++;
        }
        TestContext.Out?.WriteLine($"{was.Count} stones, {moved} let go, {onward} of them farther down the stream");
        Assert.That(moved, Is.InRange(1, was.Count - 1));
        Assert.That(onward, Is.GreaterThan(0));
    }

    [Test]
    public void TheSameStepsGiveTheSame()
    {
        var (a, b) = (After(), After());
        Assert.That(a.storm.ground, Is.EqualTo(b.storm.ground));
        Assert.That(a.stones.all, Is.EqualTo(b.stones.all));
    }

    [Test]
    public void TenStormsKeepToTheBound()
    {
        var s = After(10).storm;
        Assert.That(Enumerable.Range(0, s.many).Count(i => s.ground[i] < s.least[i]), Is.Zero);
    }

    [Test]
    public void WithoutWhatWasLeftNothingIsReckoned()
    {
        var s = Fresh(false);
        for (int k = 0; k < 40; k++) s.Step(StormGround.Flood(k, 40));
        Assert.That(s.leaves, Is.Null);
        Assert.That(s.dug.Sum(), Is.Zero);
        Assert.That(s.cutAll, Is.GreaterThan(0.0));
    }
}
