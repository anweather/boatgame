using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A generated island made in the background is let go again once the eye is far from it (I13), so a long sail does not keep every island it passed; asked for again, it is given as its outline and made again.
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
}
