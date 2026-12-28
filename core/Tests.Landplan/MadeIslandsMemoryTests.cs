using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A long sail among generated islands holds no more of them at its end than at its start (I16): the eye sails past the gorge island as the bench does, the worker makes what it asks for, and the managed heap after a full collection is weighed at each end with what the island maker holds. An island is kept a little past where it is made, so both ends are come to over the same last stretch, and each is weighed only once the maker has let go of what is due.
[Category("Long")]
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsMemoryTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    static readonly Vector2 Gorge = new(29635f, 260f), ArriveWay = new(0.6f, -0.8f), PassSide = new(0.8f, 0.6f);

    static double Settled()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        return System.GC.GetTotalMemory(true) / 1048576.0;
    }

    const float LastStretch = 10000f, Step = 250f;

    static void Idle(MadeIslands source, Vector2 eye, List<IslandPlan> near)
    {
        string held = null;
        for (int tries = 0; tries < 600; tries++)
        {
            IslandPlan.Focus = eye;
            IslandPlan.Near(1, eye, 40000f, near);
            bool made = source.Busy(eye) == 0;
            string holds = made ? source.Holding() : null;
            if (made && holds == held) return;
            held = holds;
            System.Threading.Thread.Sleep(made ? (int)(MadeIslands.LookAgainEvery * 2000f) : 100);
        }
        Assert.Fail("the worker never idle");
    }

    static void Sail(MadeIslands source, Vector2 from, Vector2 to, int wait, List<IslandPlan> near)
    {
        float far = (to - from).magnitude;
        for (float along = 0f; along <= far; along += Step)
        {
            var eye = Vector2.Lerp(from, to, along / far);
            IslandPlan.Focus = eye;
            IslandPlan.Near(1, eye, 40000f, near);
            System.Threading.Thread.Sleep(wait);
        }
        Idle(source, to, near);
    }

    [Test]
    public void ASailPastTheGorgeIslandAndBackHoldsAsMuchAtItsEndAsAtItsStart()
    {
        var source = MadeIslands.Use(true);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, Gorge, 10f, near);
        var gorge = near.Find(p => (p.centre - Gorge).magnitude < 1f);
        float from = 15000f + gorge.half;
        Vector2 At(float along) => gorge.centre + ArriveWay * along + PassSide * (gorge.half + 500f);

        Idle(source, At(from - LastStretch), near);
        Sail(source, At(from - LastStretch), At(from), 100, near);
        double start = Settled();
        string held0 = source.Holding();
        Sail(source, At(from), At(-from), 200, near);
        string heldThere = source.Holding();
        Sail(source, At(-from), At(from), 100, near);
        double end = Settled();
        string held1 = source.Holding();
        TestContext.Out?.WriteLine($"start {start:0.0} MB: {held0}");
        TestContext.Out?.WriteLine($"past it: {heldThere}");
        TestContext.Out?.WriteLine($"back again {end:0.0} MB: {held1}");
        Assert.That(source.Failed, Is.Null);
        Assert.That(end, Is.LessThan(start * 1.1 + 2.0));
    }
}
