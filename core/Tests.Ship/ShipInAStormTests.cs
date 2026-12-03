// The ship in a great storm over many starts (B338, the user's ruling of 2026-11-23): laid at 24 places and moments fixed by the seed, with the storm's gusts capped at 1.4 times its wind (B327), left beam-on with nobody pumping she is lost in most starts, the middle start between 8 and 12 minutes and none in the first two; beam-on with two at the pumps, held head to sea, or streamed on her sea anchor from beam-on she lives the 12 minutes in nearly all; and in the minutes before she goes her crew sees it coming (her roll deeper, water coming aboard, water in her).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[Category("Long")]
public class ShipInAStormTests
{
    public const float LostFrom = 480f, LostBy = 720f, NoneBefore = 120f;
    public const int NearlyAll = 22;

    static readonly Dictionary<int, List<QuickRun.StormFate>> Ran = new();

    static List<QuickRun.StormFate> Fates(int way)
    {
        lock (Ran)
        {
            if (Ran.Count == 0)
                foreach (var (w, f) in QuickRun.ShipOverStartsEveryWay())
                {
                    Ran[w] = f;
                    TestContext.Out?.WriteLine(QuickRun.StormLine(f));
                    TestContext.Out?.WriteLine(QuickRun.WarningLine(f));
                }
            return Ran[way];
        }
    }

    [Test]
    public void LeftBeamOnSheIsLostInMostStartsAboutTenMinutesIn()
    {
        var f = Fates(0);
        string line = QuickRun.StormLine(f);
        Assert.Greater(f.Count(x => !x.Lived), f.Count / 2, line);
        Assert.That(QuickRun.Middle(f), Is.InRange(LostFrom, LostBy), line);
        Assert.IsFalse(f.Any(x => !x.Lived && x.lostAt < NoneBefore), line);
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void HandledSheLivesTheTwelveMinutesInNearlyAll(int way)
    {
        var f = Fates(way);
        Assert.GreaterOrEqual(f.Count(x => x.Lived), NearlyAll, QuickRun.StormLine(f));
    }

    [Test]
    public void HerCrewSeesItComing()
    {
        var f = Fates(0);
        var lost = f.Where(x => !x.Lived && x.lostAt > 300f).ToList();
        var lived = Fates(2);
        Assume.That(lost.Count, Is.GreaterThan(2), QuickRun.StormLine(f));
        float waterLate = lost.Average(x => x.Before(60f).water), waterEarly = lost.Average(x => x.Before(300f).water);
        float rollLate = lost.Average(x => x.Before(60f).rollRms), rollEarly = lost.Average(x => x.Before(300f).rollRms);
        float headToSea = lived.Average(x => x.Before(0f).rollRms);
        string said = QuickRun.WarningLine(f);
        Assert.Greater(waterLate, waterEarly * 1.5f, said);
        Assert.Greater(rollLate, rollEarly, said);
        Assert.Greater(rollLate, headToSea, said);
    }
}
