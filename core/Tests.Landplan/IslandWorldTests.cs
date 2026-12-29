// The islands' world as an owned context (R30): two worlds side by side, asked at once on their own threads, each make the kept islands of the seed, keep their own home, wreck cay and forest island, their own source and their own stands, and change nothing of the current world; a world keeps at most SeedsKept seeds and forgets them all when asked; its options hide the rocks and the plants of what it builds alone; and a plan made fresh is the caller's to change, leaving the kept one as it was.
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class IslandWorldTests
{
    [Test]
    public void TwoWorldsSideBySideMakeTheSameIslandsApart()
    {
        var a = new IslandWorld();
        var b = new IslandWorld();
        var current = IslandWorld.Current;
        var printed = new string[2];
        Parallel.Invoke(() => printed[0] = IslandSeedsTests.Print(a, 1), () => printed[1] = IslandSeedsTests.Print(b, 1));
        Assert.AreEqual(IslandSeedsTests.KeptPrint(1), printed[0]);
        Assert.AreEqual(IslandSeedsTests.KeptPrint(1), printed[1]);
        Assert.AreNotSame(a.Home(1), b.Home(1));
        Assert.AreNotSame(a.Wreck(1), b.Wreck(1));
        Assert.AreNotSame(a.Forest(1), b.Forest(1));
        Assert.IsNull(a.Source);
        Assert.IsNull(b.Source);
        Assert.AreSame(current, IslandWorld.Current);
    }

    [Test]
    public void TwoWorldsAskedForTheirSeedsInOppositeOrdersMakeTheSameIslands()
    {
        var seeds = new[] { 4, 9, 14 };
        var two = new[] { new string[seeds.Length], new string[seeds.Length] };
        Parallel.For(0, 2, k =>
        {
            var world = new IslandWorld();
            for (int turn = 0; turn < seeds.Length; turn++)
            {
                int at = k == 0 ? turn : seeds.Length - 1 - turn;
                two[k][at] = IslandSeedsTests.Print(world, seeds[at]);
            }
        });
        var kept = System.Array.ConvertAll(seeds, IslandSeedsTests.KeptPrint);
        Assert.AreEqual(kept, two[0]);
        Assert.AreEqual(kept, two[1]);
    }

    [Test]
    public void WaterTakenByShipsIsCountedInAPrintAndNoneIsPassedOver()
    {
        var plan = IslandPlan.MakeWreck(1, IslandPlan.Home(1), false);
        string none = IslandSeedsTests.PrintOf(plan);
        plan.taken = new KeptGround(Vector2.zero, Vector2.one * 20f, 2f);
        string some = IslandSeedsTests.PrintOf(plan);
        plan.taken.Mark(Vector2.one * 10f, Vector2.up, 8f, 8f);
        string more = IslandSeedsTests.PrintOf(plan);
        Assert.That(new HashSet<string> { none, some, more }.Count, Is.EqualTo(3));
    }

    [Test]
    public void EachWorldHasItsOwnSourceFocusAndCounts()
    {
        var a = new IslandWorld();
        var b = new IslandWorld();
        var made = MadeIslands.Use(a);
        try
        {
            a.SourceAlone = true;
            a.Focus = new Vector2(5f, 7f);
            a.FocusSeed = 3;
            a.Changed();
            a.MakingBegins();
            Assert.AreSame(made, a.Source);
            Assert.AreSame(a, made.InWorld);
            Assert.IsNull(b.Source);
            Assert.IsFalse(b.SourceAlone);
            Assert.AreEqual(Vector2.zero, b.Focus);
            Assert.IsTrue(b.InFocus(9));
            Assert.IsFalse(a.InFocus(9));
            Assert.AreEqual(1, a.Changes);
            Assert.AreEqual(0, b.Changes);
            Assert.AreEqual(1, a.Making);
            Assert.AreEqual(0, b.Making);
            a.MakingEnds();
            var near = new List<IslandPlan>();
            b.Near(1, b.Home(1).DockHead, 2000f, near);
            Assert.That(near, Does.Contain(b.Home(1)));
            Assert.That(near, Does.Contain(b.Wreck(1)));
        }
        finally
        {
            MadeIslands.Stop(a);
        }
        Assert.IsNull(a.Source);
    }

    [Test]
    public void AWorldKeepsAtMostItsSeedsAndForgetsThem()
    {
        var w = new IslandWorld();
        var first = w.Home(1);
        Assert.AreSame(first, w.Home(1));
        for (int seed = 1; seed <= IslandWorld.SeedsKept + 3; seed++) w.Wreck(seed);
        Assert.AreEqual(IslandWorld.SeedsKept, w.SeedsHeld);
        var again = w.Home(1);
        Assert.AreNotSame(first, again);
        Assert.AreEqual(first.centre, again.centre);
        Assert.AreEqual(first.village, again.village);
        Assert.AreEqual(first.dockLength, again.dockLength);
        w.Forget();
        Assert.AreEqual(0, w.SeedsHeld);
    }

    [Test]
    public void ItsOptionsHideTheRocksAndPlantsOfWhatItBuilds()
    {
        var shown = new IslandWorld();
        var hidden = new IslandWorld(new IslandOptions(rocksHidden: true, beachPlantsHidden: true, inlandPlantsHidden: true));
        var plan = shown.Home(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed);
        Assert.Greater(BeachPlants.Build(shown.Options, plan, heights, n, step, null).Count, 0);
        Assert.Greater(IslandRocks.Build(shown.Options, plan, heights, n, step, null).rocks.Count, 0);
        Assert.Greater(InlandPlants.Build(shown.Options, plan, heights, n, step, layers, null, null, null).Count, 0);
        Assert.AreEqual(0, BeachPlants.Build(hidden.Options, plan, heights, n, step, null).Count);
        Assert.AreEqual(0, IslandRocks.Build(hidden.Options, plan, heights, n, step, null).rocks.Count);
        Assert.AreEqual(0, InlandPlants.Build(hidden.Options, plan, heights, n, step, layers, null, null, null).Count);
        Assert.IsFalse(IslandWorld.Current.Options.beachPlantsHidden);
        Assert.IsFalse(IslandWorld.Current.Options.inlandPlantsHidden);
        var some = new IslandOptions().WithInlandPlantsHidden(true);
        Assert.IsTrue(some.inlandPlantsHidden);
        Assert.IsFalse(some.beachPlantsHidden);
        Assert.IsFalse(some.rocksHidden);
    }

    [Test]
    public void AStandKeptInOneWorldIsNotFeltInAnother()
    {
        var a = new IslandWorld();
        var b = new IslandWorld();
        var plan = a.Home(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed);
        var pieces = InlandPlants.Build(a.Options, plan, heights, n, step, layers, null, null, null);
        var at = plan.centre + pieces[0].Local;
        a.Keep(new InlandPlants.Stand(plan, pieces));
        Assert.Greater(a.DenseAt(at), 0f);
        Assert.AreEqual(0f, b.DenseAt(at));
        foreach (var way in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
            Assert.AreEqual(0f, a.DenseAt(plan.centre + way * (plan.half + 5f)), "out at sea there is nothing to wade through");
        a.Drop(plan);
        Assert.AreEqual(0f, a.DenseAt(at));
    }

    [Test]
    public void AFreshPlanIsTheCallersToChange()
    {
        var w = new IslandWorld();
        var kept = w.Home(1);
        var radius = kept.radius;
        var mine = IslandPlan.MakeKeptHome(1);
        Assert.AreNotSame(kept, mine);
        mine.radius = 1f;
        mine.village = Vector2.zero;
        var wreck = IslandPlan.MakeWreck(1, kept);
        wreck.centre = Vector2.zero;
        Assert.AreEqual(radius, w.Home(1).radius);
        Assert.AreSame(kept, w.Home(1));
        Assert.AreNotEqual(Vector2.zero, w.Wreck(1).centre);
    }

    [Test]
    public void EveryIslandWithinReachIsFoundAndNoneBeyond()
    {
        var w = new IslandWorld();
        var all = new Dictionary<Vector2, IslandPlan>();
        void Into(IslandPlan p)
        {
            if (p != null) all[p.centre] = p;
        }
        for (int j = -3; j <= 3; j++)
            for (int i = -3; i <= 3; i++) Into(w.For(1, i, j));
        Into(w.Wreck(1));
        Into(w.Forest(1));
        Assert.Greater(all.Count, 10);
        var near = new List<IslandPlan>();
        int found = 0;
        for (float x = -9000f; x <= 9000f; x += 1500f)
            for (float y = -9000f; y <= 9000f; y += 1500f)
            {
                var at = new Vector2(x, y);
                foreach (float range in new[] { 50f, 2500f })
                {
                    w.Near(1, at, range, near);
                    var asked = new List<Vector2>();
                    foreach (var p in all.Values)
                        if ((p.centre - at).magnitude - p.half <= range) asked.Add(p.centre);
                    CollectionAssert.AreEquivalent(asked, near.ConvertAll(p => p.centre), $"within {range} m of {at}");
                    found += near.Count;
                }
            }
        Assert.Greater(found, 50);
    }

    [Test]
    public void InASceneLaidElsewhereTheIslandsStandShiftedWithIt()
    {
        var w = new IslandWorld();
        var here = new List<IslandPlan>();
        var there = new List<IslandPlan>();
        w.Near(1, w.Home(1).DockHead, 2000f, here);
        try
        {
            foreach (var by in new[] { new Vector2(3000f, -1000f), new Vector2(-2000f, 5000f) })
            {
                World.ShiftTo(by);
                w.Near(1, w.Home(1).DockHead - by, 2000f, there);
                Assert.AreEqual(here.Count, there.Count);
                for (int k = 0; k < here.Count; k++)
                {
                    Assert.Less((there[k].centre + by - here[k].centre).magnitude, 0.01f, $"shifted by {by}");
                    var local = new Vector2(20f, 30f);
                    Assert.AreEqual(here[k].Height(here[k].centre + local), there[k].Height(there[k].centre + local), 0.02f, "the same ground");
                }
            }
        }
        finally
        {
            World.ShiftTo(Vector2.zero);
        }
    }

    sealed class NoIslands : IIslandSource
    {
        public void In(int worldSeed, int i, int j, List<IslandPlan> into) { }
    }

    [Test]
    public void ChangingTheSourceIsCountedSoWhatWasRaisedForTheOldOneIsLetGo()
    {
        var world = new IslandWorld();
        int before = world.Sources;
        var made = new NoIslands();
        world.Source = made;
        Assert.That(world.Sources, Is.EqualTo(before + 1), "the plan's own to a made source");
        world.Source = made;
        Assert.That(world.Sources, Is.EqualTo(before + 1), "the same source again changes nothing");
        world.Source = null;
        Assert.That(world.Sources, Is.EqualTo(before + 2), "back to the plan's own");
        world.Changed();
        Assert.That(world.Sources, Is.EqualTo(before + 2), "a made island arriving is not a new source");
    }
}
