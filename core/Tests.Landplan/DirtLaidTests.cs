using System;
using System.Linq;
using NUnit.Framework;

// What the water carries off ends up somewhere (LongAges with dirtStays, SeaFilled, DirtLaid, #1819), on the made dome of LongAgesTests: the ground is the start, less what broke and with what lies, the budget closes for each size, boulders lie steeper than gravel and gravel than mud, the sea's floor only rises and is never closed where it is kept deep, and one answer to the bit.
public class DirtLaidTests
{
    static DirtLaid Laid(bool[] keptDeep = null)
    {
        var a = LongAgesTests.Dome();
        a.dirtStays = true;
        return new DirtLaid(new StreamBeds(new LongAges(a), 12000.0), keptDeep);
    }

    static readonly Lazy<DirtLaid> Worn = new(() => Laid());

    [Test]
    public void TheSameAskedAgainIsTheSameToTheBit()
    {
        var other = Laid();
        Assert.That(other.ground, Is.EqualTo(Worn.Value.ground));
        for (int k = 0; k < LongAges.Sizes; k++) Assert.That(other.lying[k], Is.EqualTo(Worn.Value.lying[k]));
    }

    [Test]
    public void TheAnswerIsTheOneKept()
    {
        uint sum = 2166136261;
        foreach (int g in Worn.Value.ground.Concat(Worn.Value.lying.SelectMany(l => l))) sum = unchecked((sum ^ (uint)g) * 16777619);
        Assert.That(sum, Is.EqualTo(Kept));
    }

    const uint Kept = 2211183209;

    [Test]
    public void TheBudgetClosesForEachSize() => DirtBudget.Closes(Worn.Value);

    [Test]
    public void TheLargeLieSteeperThanTheSmall()
    {
        var d = Worn.Value;
        var slope = new double[LongAges.Sizes];
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            double lies = 0.0;
            for (int c = 0; c < d.ground.Length; c++)
            {
                int o = c, steps = 0;
                while (steps < 8 && d.ages.Into(o) >= 0)
                {
                    o = d.ages.Into(o);
                    steps++;
                }
                if (steps < 8 || d.ages.start[c] <= 0 || d.lying[k][c] < WaterCuts.One / 8) continue;
                lies += d.lying[k][c];
                slope[k] += d.lying[k][c] * Math.Max(0.0, d.ages.ground[c] - (double)d.ages.ground[o]);
            }
            slope[k] /= lies;
        }
        TestContext.Out?.WriteLine("falls in eight cells, metres: cell " + string.Join(", ", slope.Select(s => $"{s / WaterCuts.One:0.00}")));
        Assert.That(slope[LongAges.Boulders], Is.GreaterThan(slope[LongAges.Gravel]));
        Assert.That(slope[LongAges.Gravel], Is.GreaterThan(slope[LongAges.Mud]));
    }

    [Test]
    public void WhereItIsKeptDeepNothingLies()
    {
        var kept = Worn.Value.ground.Select((_, c) => c % Worn.Value.ages.wide < Worn.Value.ages.wide / 2).ToArray();
        var d = Laid(kept);
        var beds = new StreamBeds(d.ages, 12000.0).Whole();
        for (int c = 0; c < kept.Length; c++)
            if (kept[c] && d.ages.start[c] <= 0 && d.ground[c] != beds[c]) Assert.Fail($"cell {c} rose from {beds[c]} to {d.ground[c]}");
        DirtBudget.Closes(d);
    }
}
