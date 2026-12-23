// Beaches in the bays and cliffs on the points (I40, after experiment #1207): with the recipe's beachesInBays a made island's beaches lie in the bays its outline already has, the biggest first, and its cliffs on its points at the island's own share of cliff. On the experiment's 87 islands of 60 m or more the beaches' middles on points fall from about 38% to about 8% and the cliff shore in bays from about 39% to about 19%; every island keeps a landing; the plan is the same on every run; a twin's two lobes are both read; the sea floor off the shore takes the cliff of the shore nearest it, not of its bearing; and an island costs at most a third more to make.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class IslandShoreTests
{
    sealed class Pair
    {
        public BaysTool.Island island;
        public IslandShape bays;
        public IslandShore read;
    }

    static List<Pair> pairs;

    static List<Pair> Pairs()
    {
        if (pairs != null) return pairs;
        pairs = new List<Pair>();
        foreach (var isl in BaysTool.Islands())
        {
            var r = isl.today.recipe;
            pairs.Add(new Pair
            {
                island = isl,
                bays = new IslandShape(r.WithBeachesInBays()),
                read = r.radius >= IslandShore.SmallestRadius ? new IslandShore(p => isl.today.Inland(p, out _), r) : null,
            });
        }
        return pairs;
    }

    static int Percent(int[] counts, ShorePlace place) => Mathf.RoundToInt(100f * counts[(int)place] / Mathf.Max(1, counts.Sum()));

    static void Tally(IslandShape shape, IslandShore read, int[] middles, int[] cliffShore)
    {
        foreach (var b in shape.beachBearings) middles[(int)read.PlaceOnBearing(b)]++;
        for (int b = 0; b < 360; b++)
        {
            float beach = shape.BeachOnBearing(b);
            if (beach <= 0.5f && shape.recipe.cliffs > 0f && shape.CliffOnBearing(b) * (1f - beach) > 0.5f) cliffShore[(int)read.PlaceOnBearing(b)]++;
        }
    }

    [Test]
    public void ReadFinelyOnlyNearTheWaterTheShoreIsTheOneReadWhole()
    {
        int points = 0;
        foreach (var x in Pairs().Where(x => x.read != null))
        {
            float whole = IslandShore.StepOf(x.island.today.recipe) * 10f;
            var full = new IslandShore(p => Mathf.Clamp(x.island.today.Inland(p, out _), -whole, whole), x.island.today.recipe);
            Assert.AreEqual(full.loops.Count, x.read.loops.Count, x.island.today.recipe.Line());
            for (int l = 0; l < full.loops.Count; l++) CollectionAssert.AreEqual(full.loops[l], x.read.loops[l], x.island.today.recipe.Line());
            points += full.loops.Sum(l => l.Count);
        }
        Assert.Greater(points, 20000);
    }

    [Test]
    public void OnTheExperimentsIslandsTheBeachesLeaveThePointsAndTheCliffsTheBays()
    {
        var all = Pairs();
        Assert.AreEqual(120, all.Count);
        var read = all.Where(x => x.read != null).ToList();
        Assert.AreEqual(96, read.Count);
        int[] todayMiddles = new int[3], baysMiddles = new int[3], todayCliffs = new int[3], baysCliffs = new int[3];
        foreach (var x in read)
        {
            Tally(x.island.today, x.read, todayMiddles, todayCliffs);
            Tally(x.bays, x.read, baysMiddles, baysCliffs);
        }
        int todayOnPoints = Percent(todayMiddles, ShorePlace.Point), baysOnPoints = Percent(baysMiddles, ShorePlace.Point);
        int todayInBays = Percent(todayCliffs, ShorePlace.Bay), baysInBays = Percent(baysCliffs, ShorePlace.Bay);
        TestContext.Out?.WriteLine($"beaches' middles on points: today {todayOnPoints}% of {todayMiddles.Sum()}, in bays {baysOnPoints}% of {baysMiddles.Sum()}; in bays {Percent(todayMiddles, ShorePlace.Bay)}% to {Percent(baysMiddles, ShorePlace.Bay)}%");
        TestContext.Out?.WriteLine($"cliff shore in bays: today {todayInBays}% of {todayCliffs.Sum()} bearings, in bays {baysInBays}% of {baysCliffs.Sum()}; on points {Percent(todayCliffs, ShorePlace.Point)}% to {Percent(baysCliffs, ShorePlace.Point)}%");
        Assert.That(todayOnPoints, Is.InRange(30, 46), "today's beaches on points, about 38%");
        Assert.That(baysOnPoints, Is.InRange(2, 14), "beaches on points in bays, about 8%");
        Assert.That(todayInBays, Is.InRange(31, 47), "today's cliff shore in bays, about 39%");
        Assert.That(baysInBays, Is.InRange(12, 26), "cliff shore in bays in bays, about 19%");
        Assert.GreaterOrEqual(baysMiddles.Sum(), todayMiddles.Sum() * 9 / 10, "at most a few beaches lost where there is no room between bays");
    }

    [Test]
    public void EveryIslandKeepsALanding()
    {
        foreach (var x in Pairs())
        {
            Assert.Greater(IslandCheck.Landings(x.bays).Count, 0, x.bays.recipe.Line());
            var fitted = IslandMaker.Fitted(x.island.today.recipe.WithBeachesInBays(), out _);
            Assert.IsTrue(fitted.recipe.beachesInBays, fitted.recipe.Line());
        }
    }

    [Test]
    public void ATwinsTwoLobesAreBothRead()
    {
        var twins = Pairs().Where(x => x.read != null && x.island.today.recipe.form == Landform.Twins).ToList();
        Assert.Greater(twins.Count, 0);
        Assert.IsTrue(twins.Any(x => x.read.loops.Count >= 2), "some twin has its two lobes apart");
        foreach (var x in twins.Where(t => t.read.loops.Count >= 2))
            Assert.IsTrue(Enumerable.Range(0, 360).Any(b => x.bays.Shore.LoopOnBearing(b) > 0), "the second lobe is the shore a boat meets on some bearing: " + x.bays.recipe.Line());
    }

    [Test]
    public void ThePlanIsTheSameOnEveryRun()
    {
        foreach (var x in Pairs().Where(p => p.read != null).Take(30))
        {
            var again = new IslandShape(x.island.today.recipe.WithBeachesInBays());
            Assert.AreEqual(x.bays.beachBearings, again.beachBearings, x.bays.recipe.Line());
            float reach = x.bays.recipe.Reach;
            for (int k = 0; k < 400; k++)
            {
                var p = new Vector2((k % 20 - 9.5f) / 10f * reach, (k / 20 - 9.5f) / 10f * reach);
                Assert.AreEqual(x.bays.Height(p), again.Height(p), x.bays.recipe.Line());
            }
        }
    }

    [Test]
    public void OffNothingIsRead()
    {
        foreach (var x in Pairs().Take(20))
        {
            Assert.IsNull(x.island.today.Shore);
            Assert.IsFalse(x.island.today.recipe.beachesInBays);
        }
    }

    [Test]
    public void TheSeaFloorTakesTheCliffOfTheNearestShore()
    {
        int checkedPoints = 0;
        float apart = 0f;
        foreach (var x in Pairs().Where(p => p.read != null && p.bays.recipe.cliffs > 0.1f && p.bays.Shore != null))
        {
            var shore = x.bays.Shore;
            var line = new List<(Vector2 at, int loop, int i)>();
            for (int l = 0; l < shore.loops.Count; l++)
                for (int i = 0; i < shore.loops[l].Count; i++) line.Add((shore.loops[l][i], l, i));
            float reach = x.bays.recipe.OwnLandReach;
            for (int k = 0; k < 900; k++)
            {
                var p = new Vector2((k % 30 - 14.5f) / 14.5f * reach * 1.2f, (k / 30 - 14.5f) / 14.5f * reach * 1.2f);
                if (x.bays.Inland(p, out _) > -6f) continue;
                var near = line.OrderBy(s => (s.at - p).sqrMagnitude).First();
                if ((near.at - p).magnitude > IslandShape.ShoreShelf) continue;
                apart += Mathf.Abs(shore.SeaCliff(p) - shore.CliffAtShore(near.loop, near.i));
                checkedPoints++;
            }
        }
        Assert.Greater(checkedPoints, 500);
        TestContext.Out?.WriteLine($"{checkedPoints} points off the shore, the sea's cliff {apart / checkedPoints:0.000} from the nearest shore's on average");
        Assert.Less(apart / checkedPoints, 0.08f);
    }

    [Test]
    public void AnIslandCostsAtMostAThirdMoreToMake()
    {
        var chosen = Pairs().Where(p => p.read != null).Select(p => p.island.today.recipe).ToList();
        double Make(Func<IslandRecipe, IslandRecipe> how)
        {
            double best = double.MaxValue;
            for (int run = 0; run < 2; run++)
            {
                double from = Spent();
                float sink = 0f;
                foreach (var r in chosen)
                {
                    var shape = IslandMaker.Fitted(how(r), out _);
                    sink += new IslandDraft(shape).LandArea;
                }
                best = Math.Min(best, Spent() - from + (sink < 0f ? 1 : 0));
            }
            return best;
        }
        Make(r => r);
        double today = Make(r => r), bays = Make(r => r.WithBeachesInBays());
        TestContext.Out?.WriteLine($"making {chosen.Count} islands: today {today / chosen.Count:0.0} ms an island, in bays {bays / chosen.Count:0.0} ms ({bays / today:0.00} times)");
        Assert.LessOrEqual(bays, today * 4.0 / 3.0);
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
}
