using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// An island that stands sooner is the same island (brief 561): brought by the worker that runs in play and raised with its steps shared out, or made on the asker's thread one step after another, every number of its plan and of what each step made is the same; its landings are the same looked for on every core or in turn; the cubes kept of its broken rock are what the rock says; a city one has not come to is settled while there is nothing else to do; and once let go nothing holds its rock, though it was dropped before it was raised.
[NonParallelizable, Property("Alone", "puts its own islands' world in place and turns the islands' own plants on, which every island fixture reads")]
public class StandsSoonerTests
{
    const int Seed = 1, Pines = 537460773;

    IslandWorld before;
    bool planted;

    [SetUp]
    public void InAWorldOfItsOwn()
    {
        (planted, IslandPlantsSwitch.On) = (IslandPlantsSwitch.On, true);
        before = IslandWorld.Use(new IslandWorld());
    }

    [TearDown]
    public void AsItWas()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        IslandPlantsSwitch.On = planted;
    }

    static IslandPlan Planned(bool played)
    {
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use(played);
        source.Only = Pines;
        source.brooked = true;
        var p = source.PlacedIn(Seed).First(o => o.key == Pines);
        IslandWorld.Current.Focus = p.centre;
        var into = new List<IslandPlan>();
        bool there = SpinWait.SpinUntil(() =>
        {
            Thread.Sleep(5);
            into.Clear();
            source.In(Seed, p.i, p.j, into);
            return !into[0].outline && !into[0].coarse;
        }, 120000);
        Assert.That(source.Failed, Is.Null);
        Assert.That(there, Is.True, "the island never came");
        return into[0];
    }

    static string[] Printed(RaisedIsland island)
    {
        string Of(string name, object made)
        {
            var sum = new PrintSum();
            sum.Part(name, made);
            return name + " " + sum.Said;
        }
        return new[]
        {
            Of("plan", island.plan), Of("planted", island.plan.planted), Of("heights", island.heights), Of("standing", island.standing), Of("shade", island.shade),
            Of("ground", island.Of<GroundStep.Made>()), Of("cliffs", island.Of<BrokenCliffsStep.Made>()), Of("rocks", island.Of<RocksStep.Made>()), Of("plants", island.Of<PlantsStep.Made>()),
            Of("own plants", island.Of<IslandPlantsStep.Made>()), Of("stones", island.Of<PathStonesStep.Made>()), Of("underfoot", island.Of<UnderfootStep.Made>()),
        };
    }

    [Test]
    public void BroughtByTheWorkerAndSharedOutItIsTheSameIsland()
    {
        var island = new RaisedIsland(Planned(false), Seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        RaisingStep.TakeAllBack(island);
        var shared = new RaisedIsland(Planned(true), Seed);
        LowWork.First(() => RaisingStep.MakeAll(shared, () => 0.0)).Wait();
        RaisingStep.TakeAllBack(shared);
        Assert.That(shared.madeSteps.Select(s => s.step), Is.EquivalentTo(RaisingStep.ByMake.Select(s => s.GetType().Name)), "every step once");
        Assert.That(Printed(shared), Is.EqualTo(Printed(island)));
    }

    [Test]
    public void LetGoMeanwhileItIsMadeNoFurther()
    {
        var island = new RaisedIsland(Planned(false), Seed);
        RaisingStep.MakeAll(island, () => 0.0, () => island.madeSteps.Count >= 2);
        RaisingStep.TakeAllBack(island);
        Assert.That(island.madeSteps.Count, Is.InRange(2, 3), "but for what was begun");
    }

    [Test]
    public void ItsLandingsAreTheSameLookedForOnEveryCoreOrInTurn()
    {
        foreach (var p in MadeIslands.Use().PlacedIn(Seed).Take(40))
        {
            var shape = new IslandShape(p.recipe);
            string Said(List<Landing> all) => string.Join(" ", all.Select(l => $"{l.bearing:R}/{l.arc:R}/{l.shore.x:R}/{l.shore.y:R}"));
            Assert.That(Said(IslandCheck.Landings(shape)), Is.EqualTo(Said(IslandCheck.Landings(shape.Height, q => shape.GroundAt(q), shape.recipe.Reach))), $"{p.key}");
            Assert.That(IslandCheck.Fit(shape), Is.EqualTo(GridRows.Serially(() => IslandCheck.Fit(new IslandShape(p.recipe)))), $"{p.key}");
        }
    }

    [Test]
    public void WithNothingElseToDoTheNearestCityIsSettledIntoItsFileOnce()
    {
        string was = IslandsKept.Folder, folder = IslandsKept.Folder = Path.Combine(Path.GetTempPath(), "stands-sooner-" + Guid.NewGuid().ToString("N"));
        try
        {
            string[] Files() => Directory.Exists(folder) ? Directory.GetFiles(folder, "*" + IslandsKept.Extension, SearchOption.AllDirectories) : Array.Empty<string>();
            var source = MadeIslands.Use();
            var city = source.PlacedIn(Seed).Where(p => source.GrantOf(Seed, p) == SiteGrant.City).OrderByDescending(p => p.recipe.Reach).First();
            IslandWorld.Current.Focus = city.centre;
            IslandWorld.Current.Unmade = 10f;
            Assert.That(source.SettledAhead(), Is.False, "never while an island at hand is not made");
            IslandWorld.Current.Unmade = float.MaxValue;
            Assert.That(source.SettledAhead(), Is.True);
            Assert.That(source.Failed, Is.Null);
            Assert.That((source.CitiesAhead, Files().Length), Is.EqualTo((1, 1)));
            Assert.That(Files()[0], Does.Contain($"-k{city.key}-"));
            var again = MadeIslands.Use();
            again.PlacedIn(Seed);
            Assert.That(again.SettledAhead(), Is.True);
            Assert.That((again.CitiesAhead, Files().Length), Is.EqualTo((0, 1)), "a city that has its file is not settled again");
        }
        finally
        {
            IslandsKept.Folder = was;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference MadeAndLeft()
    {
        var island = new RaisedIsland(Planned(false), Seed);
        LowWork.Run(() => RaisingStep.MakeAll(island, () => 0.0)).Wait();
        RaisingStep.TakeAllBack(island);
        MadeIslands.Stop();
        IslandWorld.Use(new IslandWorld());
        return new WeakReference(HomesLand.Under(island.plan.made));
    }

    [Test]
    public void LeftBehindNothingHoldsIt()
    {
        var ground = MadeAndLeft();
        for (int k = 0; k < 5 && ground.IsAlive; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);
        }
        Assert.That(ground.IsAlive, Is.False, "somebody still holds the island's ground");
    }
}
