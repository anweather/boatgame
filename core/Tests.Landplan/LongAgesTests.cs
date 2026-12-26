using System;
using System.Linq;
using NUnit.Framework;

// The long ages of erosion (LongAges, StreamBeds, #1770), on a made dome 900 m wide: valleys that join and run to the sea, high ground kept as spurs, nothing moved where it is held, a small nudge a small change, and one answer to the bit however it is asked.
public class LongAgesTests
{
    const int Wide = 225, Cell = 1024;

    public static AgesAsked Dome(Func<int, int> nudge = null)
    {
        var a = new AgesAsked { seed = 7, wide = Wide, cell = Cell, ground = new int[Wide * Wide], holds = new int[Wide * Wide] };
        for (int c = 0; c < a.ground.Length; c++)
        {
            double x = (c % Wide - Wide / 2) * 4.0, y = (c / Wide - Wide / 2) * 4.0, r = Math.Sqrt(x * x + y * y), inland = 400.0 - r;
            double u = Math.Max(-0.05, inland / 400.0), h = inland < 0.0 ? inland * 0.06 : 140.0 * u * u * (3.0 - 2.0 * u) + 3.0 * Seeded.Grain(7, c % Wide / 6, c / Wide / 6) * u;
            a.ground[c] = (int)Math.Round(h * 100.0) * 655 + (nudge == null || h <= 0.0 ? 0 : nudge(c));
            a.holds[c] = (int)Math.Round(256.0 * Math.Max(0.0, Math.Min(1.0, (inland - 8.0) / 24.0)));
        }
        a.RainFrom(100, 40);
        return a;
    }

    static readonly Lazy<LongAges> Worn = new Lazy<LongAges>(() => new LongAges(Dome()));

    [Test]
    public void TheSameAskedAgainIsTheSameToTheBit() => Assert.That(new LongAges(Dome()).ground, Is.EqualTo(Worn.Value.ground));

    [Test]
    public void TheAnswerIsTheOneKept()
    {
        uint sum = 2166136261;
        foreach (int g in new StreamBeds(Worn.Value, 12000.0).Whole()) sum = unchecked((sum ^ (uint)g) * 16777619);
        Assert.That(sum, Is.EqualTo(Kept));
    }

    const uint Kept = 3218140183;

    [Test]
    public void ItsValleysAreDeepAndItsTopStillStands()
    {
        var worn = Worn.Value;
        double deepest = Enumerable.Range(0, Wide * Wide).Max(c => worn.asked.ground[c] - (double)worn.ground[c]) / WaterCuts.One;
        Assert.That(deepest, Is.InRange(20.0, 100.0));
        Assert.That(worn.ground.Max() / (double)WaterCuts.One, Is.GreaterThan(100.0));
    }

    [Test]
    public void WhatIsHeldDoesNotMove()
    {
        var worn = Worn.Value;
        for (int c = 0; c < worn.ground.Length; c++)
            if (worn.asked.holds[c] == 0 && worn.ground[c] != worn.asked.ground[c]) Assert.Fail($"cell {c} moved from {worn.asked.ground[c]} to {worn.ground[c]}");
    }

    [Test]
    public void EveryDropComesToTheSea()
    {
        var worn = Worn.Value;
        for (int c = 0; c < worn.ground.Length; c++)
        {
            if (worn.ground[c] <= 0) continue;
            int at = c, steps = 0;
            while (worn.ground[at] > 0 && steps++ < 2000 && worn.Into(at) >= 0) at = worn.Into(at);
            if (worn.ground[at] > 0) Assert.Fail($"the water of cell {c} stays at {at}");
        }
    }

    [Test]
    public void StreamsJoinAndNoBedRises()
    {
        var beds = new StreamBeds(Worn.Value, 6000.0);
        Assert.That(beds.all.Count(s => s.into >= 0), Is.GreaterThan(beds.all.Count / 5));
        foreach (var s in beds.all)
            for (int k = 1; k < s.many; k++)
                if (s.bed[k] > s.bed[k - 1]) Assert.Fail($"a bed rises at station {k}");
    }

    [Test]
    public void ASmallNudgeIsASmallChange()
    {
        var other = new LongAges(Dome(c => Seeded.Grain(3, c, 0) < 0.5f ? 1 : 0));
        var off = other.ground.Select((g, c) => Math.Abs(g - (double)Worn.Value.ground[c]) / WaterCuts.One).OrderBy(d => d).ToArray();
        TestContext.Out?.WriteLine($"nudged by a 65th of a millimetre: the middle cell moves {off[off.Length / 2] * 1000.0:0.00} mm, one in a hundred over {off[off.Length * 99 / 100] * 100.0:0.0} cm, the most {off[off.Length - 1]:0.00} m");
        Assert.That(off[off.Length * 99 / 100], Is.LessThan(1.0));
    }
}
