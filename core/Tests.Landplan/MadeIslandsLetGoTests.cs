using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island made in the background is let go again once the eye is far from it (I13), so a long sail does not keep every island it passed; asked for again, it is given as its outline and made again. Nearer than that, an island made whole is kept whole until the eye is 6.5 km off it, and is its coarse self from there on.
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsLetGoTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    static IslandPlan At(Vector2 where, List<IslandPlan> near)
    {
        IslandPlan.Near(1, where, 100f, near);
        return near.Find(p => (p.centre - where).magnitude < 1f);
    }

    static void Until(System.Func<bool> done, string what)
    {
        for (int tries = 0; !done(); tries++)
        {
            Assert.That(tries, Is.LessThan(1200), what);
            System.Threading.Thread.Sleep(100);
        }
    }

    [Test]
    public void AnIslandFarBehindIsLetGoAndMadeAgainWhenAskedFor()
    {
        var source = MadeIslands.Use(true);
        var islet = new Vector2(-5370f, -6324f);
        var near = new List<IslandPlan>();
        IslandPlan.Focus = islet;
        Assert.That(At(islet, near).outline, Is.True);
        Until(() => !At(islet, near).outline, "the islet made");
        int held = source.Held;
        Assert.That(held, Is.GreaterThan(0));

        var away = islet + new Vector2(MadeIslands.LetGoPast + 20000f, 0f);
        IslandPlan.Focus = away;
        IslandPlan.Near(1, away, 3000f, near);
        Until(() => source.LetGo > 0 && At(islet, near).outline, "the islet let go");
        TestContext.Out?.WriteLine($"{held} held near the islet, {source.LetGo} let go from {MadeIslands.LetGoPast / 1000f:0} km away, {source.Held} held there");

        IslandPlan.Focus = islet;
        Until(() => !At(islet, near).outline, "the islet made again");
        Assert.That(source.Failed, Is.Null);
    }

    [Test]
    public void AnIslandThatCannotBeMadeIsSaid()
    {
        var said = new System.Collections.Concurrent.ConcurrentQueue<System.Exception>();
        try
        {
            MadeIslands.SaysFailed = said.Enqueue;
            MadeIslands.Making = _ => throw new System.InvalidOperationException("no such rock");
            MadeIslands.Use(true);
            var islet = new Vector2(-5370f, -6324f);
            IslandPlan.Focus = islet;
            At(islet, new List<IslandPlan>());
            Until(() => !said.IsEmpty, "a fault nobody is told of");
            Assert.That(said.TryPeek(out var first) && first.Message == "no such rock");
        }
        finally { (MadeIslands.SaysFailed, MadeIslands.Making) = (null, null); }
    }

    static void LookFrom(Vector2 eye, List<IslandPlan> near)
    {
        IslandPlan.Focus = eye;
        IslandPlan.Near(1, eye, 40000f, near);
    }

    static bool Whole(IslandPlan plan) => !plan.outline && !plan.coarse;

    [Test]
    public void AWholeIslandIsKeptWholeToSixAndAHalfKilometresAndIsCoarseAgainPastIt()
    {
        const float StillWhole = 6300f, CoarseAgain = 6700f;
        var source = MadeIslands.Use(true);
        var islet = new Vector2(-5370f, -6324f);
        var near = new List<IslandPlan>();
        LookFrom(islet, near);
        Until(() => Whole(At(islet, near)), "the islet made whole");
        float reach = At(islet, near).half;

        LookFrom(islet + new Vector2(reach + StillWhole, 0f), near);
        Until(() => source.Busy(IslandPlan.Focus) == 0, "the islands near the first stop made");
        Assert.That(source.Waiting, Is.GreaterThan(0), "islands further off wait, so the maker still looks");
        System.Threading.Thread.Sleep((int)(MadeIslands.LookAgainEvery * 4000f));
        Assert.That(Whole(At(islet, near)), Is.True, "whole while the eye is 6.3 km off");

        LookFrom(islet + new Vector2(reach + CoarseAgain, 0f), near);
        Until(() => At(islet, near).coarse, "the islet coarse again with the eye 6.7 km off");
        Assert.That(At(islet, near).outline, Is.False);
        Assert.That(source.Failed, Is.Null);
    }
}
