// The ship in a great storm (B338, the user's rulings of 2026-11-23 and 2026-12-01), at starts fixed by the seed with the storm's gusts capped (B327). Left beam-on with nobody pumping she is lost about ten minutes in: every start is lost if it is sailed long enough (by 17 minutes), so no count at a stopping time is asked, which one start could turn. Her loss is measured in its two halves instead: how fast the sea fills her from dry (its mean over the starts hardly moves), and how soon she goes over from the water that has her nearly lost. Handled (pumped by two, held head to sea, on her sea anchor) she keeps the water down, two at the pumps winning it back from half that water; and her crew sees her loss coming. The whole twelve minutes over 24 starts: node tools/check/sailing.mjs storm.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[Category("Long")]
public class ShipInAStormTests
{
    const int Starts = 8, Alone = 0, Pumped = 1, HeadToSea = 2, OnHerAnchor = 3;
    const float Watched = 300f, NearlyLost = 60f, LostFrom = 480f, LostBy = 720f, NoneBefore = 120f;

    static readonly (int way, float water)[] Laid = { (Alone, 0f), (Alone, NearlyLost), (Pumped, NearlyLost / 2f), (HeadToSea, 0f), (OnHerAnchor, 0f) };
    static readonly Dictionary<(int, float), List<QuickRun.StormFate>> Ran = new();

    static List<QuickRun.StormFate> Fates(int way, float water = 0f)
    {
        lock (Ran)
        {
            if (Ran.Count == 0)
            {
                var all = QuickRun.ShipSails(Laid.SelectMany(l => QuickRun.FromStarts(l.way, Starts, Watched, l.water)).ToList());
                for (int k = 0; k < Laid.Length; k++)
                {
                    var f = all.GetRange(k * Starts, Starts);
                    Ran[Laid[k]] = f;
                    TestContext.Out?.WriteLine($"with {Laid[k].water:0} m3 in her from the start, {Said(f)}");
                }
            }
            return Ran[(way, water)];
        }
    }

    static float Water(List<QuickRun.StormFate> f, float at) => f.Average(x => x.At(at).water);

    static float Roll(List<QuickRun.StormFate> f, float at) => f.Average(x => x.At(at).rollRms);

    static string Said(List<QuickRun.StormFate> f) =>
        $"{QuickRun.StormLine(f)}; water after two minutes {Water(f, 120f):0.0} m3 and after five {Water(f, Watched):0.0} ({string.Join(" ", f.Select(x => x.At(Watched).water.ToString("0")))}), rolling {Roll(f, 120f):0.0} and {Roll(f, Watched):0.0} degrees rms, {f.Average(x => x.At(Watched).offTheSea):0} off the sea";

    [Test]
    public void LeftBeamOnSheIsLostAboutTenMinutesIn()
    {
        var dry = Fates(Alone);
        var laden = Fates(Alone, NearlyLost);
        Assert.IsFalse(dry.Any(x => !x.Lived && x.lostAt < NoneBefore), Said(dry));
        float lasts = QuickRun.SecondsLeftAlone(dry, laden, Watched, NearlyLost);
        TestContext.Out?.WriteLine($"left alone she lasts {lasts / 60f:0.0} minutes: the sea brings {Water(dry, Watched):0.0} m3 in the first {Watched / 60f:0}, and from {NearlyLost:0} m3 the middle start goes over in {QuickRun.Middle(laden) / 60f:0.0}");
        Assert.That(lasts, Is.InRange(LostFrom, LostBy), Said(dry) + "; " + Said(laden));
    }

    [Test]
    public void TwoAtThePumpsWinTheWaterBack()
    {
        var f = Fates(Pumped, NearlyLost / 2f);
        Assert.IsTrue(f.All(x => x.Lived), Said(f));
        Assert.Less(Water(f, Watched), NearlyLost / 4f, Said(f));
    }

    [Test]
    public void HeadToSeaSheStaysDry()
    {
        var f = Fates(HeadToSea);
        Assert.IsTrue(f.All(x => x.Lived), Said(f));
        Assert.Less(Water(f, Watched), 5f, Said(f));
    }

    [Test]
    public void OnHerSeaAnchorSheRollsLessAndTheSeaFillsHerSlower()
    {
        var f = Fates(OnHerAnchor);
        var alone = Fates(Alone);
        Assert.IsTrue(f.All(x => x.Lived), Said(f));
        Assert.Less(Water(f, Watched), Water(alone, Watched) * 0.8f, Said(f));
        Assert.Less(Roll(f, Watched), Roll(alone, Watched) * 0.75f, Said(f));
    }

    [Test]
    public void HerCrewSeesItComing()
    {
        var dry = Fates(Alone);
        var laden = Fates(Alone, NearlyLost);
        float headToSea = Roll(Fates(HeadToSea), Watched), rolls = Roll(dry, Watched), late = laden.Average(x => x.Before(0f).rollRms);
        string said = $"head to sea {headToSea:0.0} degrees rms, five minutes alone {rolls:0.0}, as she goes {late:0.0}";
        TestContext.Out?.WriteLine(said);
        Assert.Greater(Water(dry, Watched), Water(dry, 120f) * 1.5f, Said(dry));
        Assert.Greater(late, rolls * 1.1f, said);
        Assert.Greater(rolls, headToSea * 3f, said);
    }
}
