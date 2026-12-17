// The reef's passes off the stream mouths (experiment #1234, -reef-passes): off, the home's shallow breaks stay on the seed's bearings and a made island's reef keeps its one gap; on, each break stands where a stream's mouth faces the reef past its delta, deep enough to pass, and a made island's river gets a gap in its reef off its mouth.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns -reef-passes on (ReefPasses.On), which every island fixture reads")]
public class ReefPassesTests
{
    [TearDown]
    public void Off() => ReefPasses.On = false;

    static GrownHome Home(int seed, bool on)
    {
        ReefPasses.On = on;
        var g = IslandPlan.MakeGrownHome(seed).Grown;
        ReefPasses.On = false;
        return g;
    }

    static float Crest(GrownHome g, Vector2 at)
    {
        var way = (at - g.centre).normalized;
        float least = float.MaxValue;
        for (float d = -20f; d <= 20f; d += 1f) least = Mathf.Min(least, -g.Grown(at + way * d, out _, out _, out _, true, true));
        return least;
    }

    [Test, Category("Long")]
    public void OffTheHomesBreaksStayOnTheSeedsBearings()
    {
        foreach (int seed in new[] { 1, 2 })
        {
            var g = Home(seed, false);
            Assert.AreEqual(2, g.Breaks.Count);
            for (int i = 0; i < 2; i++) Assert.AreEqual(140f + i * 110f + Seeded.Plan(seed, 1510 + i) * 60f, g.Breaks[i]);
        }
    }

    [Test, Category("Long")]
    public void OnEachShallowBreakStandsOffAStreamsMouthPastItsDeltaAndIsDeepEnoughToPass()
    {
        foreach (int seed in new[] { 1, 2 })
        {
            var g = Home(seed, true);
            Assert.AreEqual(2, g.Breaks.Count, "the falls' stream meets the reef inside its own delta's reach, so two of the three streams have a pass");
            foreach (float b in g.Breaks)
            {
                var stream = g.streams.Single(s => g.ReefOff(s, out var at) && Mathf.Abs(Mathf.DeltaAngle(g.BearingRound(at), b)) < 1e-3f);
                g.ReefOff(stream, out var pass);
                Assert.Greater((pass - stream.mouth).magnitude, GrownHome.DeltaReach);
                Assert.Greater(Crest(g, pass), 1f, $"the reef's crest off the mouth at {b:0} degrees");
                Assert.Less(Crest(Home(seed, false), pass), 0.5f, "today the reef stands there shallow");
            }
        }
    }

    [Test, Category("Long")]
    public void OnAMadeIslandsRiverHasAGapInItsReefOffItsMouthAndKeepsItsLandings()
    {
        IslandShape today = null, passes = null;
        foreach (var p in IslandLayout.All(1).Where(x => !x.recipe.Grown && x.recipe.reef != ReefKind.None && x.recipe.wetness >= IslandMaker.RiverWetness && x.recipe.peak >= IslandMaker.RiverPeak)
            .OrderBy(x => Seeded.Unit(1, x.key, 1234 + x.k)).Take(6))
        {
            today = IslandMaker.Fitted(p.recipe, out _);
            IslandMaker.Settle(today, SiteGrant.None);
            Assert.IsTrue(float.IsNaN(today.riverPass));
            ReefPasses.On = true;
            passes = IslandMaker.Fitted(p.recipe, out _);
            IslandMaker.Settle(passes, SiteGrant.None);
            ReefPasses.On = false;
            if (!float.IsNaN(passes.riverPass)) break;
        }
        Assert.IsFalse(float.IsNaN(passes.riverPass), "one of world 1's first six reefed islands that want a river has its pass");
        Assert.AreEqual(1, passes.rivers.Count);
        var river = passes.rivers[0].plan.river.ConvertAll(r => r.at);
        Assert.IsTrue(today.ReefOffMouth(river, out var at), "today the river's mouth faces the reef across the lagoon");
        Assert.AreEqual(IslandShape.Bearing(at), passes.riverPass, 1e-3f);
        today.Natural(at, out float inland, out _);
        Assert.Greater(today.ReefAt(at, inland), 0f, "today the reef stands off the mouth");
        passes.Natural(at, out inland, out _);
        Assert.AreEqual(0f, passes.ReefAt(at, inland), 1e-4f, "with the passes it is open");
        Assert.GreaterOrEqual(IslandCheck.Landings(passes).Sum(l => l.arc), IslandCheck.Landings(today).Sum(l => l.arc));
    }
}
