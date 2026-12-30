using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle town's drawbridges (#1824): drawn up and let down only while a hand is on the windlass, never under anybody nor on them, the same for a friend who is told and for a save read again; and the leaf stands and its chains meet it wherever it is.
public class CastleBridgesTests
{
    static readonly Func<int, bool> Nobody = _ => false;

    static CastleBridges After(CastleBridges b, float seconds, int hands, Func<int, bool> on = null, double from = 100.0)
    {
        for (float t = 0f; t < seconds; t += 0.05f) b.Step(from + t, 0.05f, new[] { hands, 0 }, on ?? Nobody);
        return b;
    }

    [Test]
    public void AHandDrawsItUpAndLetGoItStays()
    {
        var b = After(new CastleBridges(2), 4f, 1);
        float half = b.all[0].down;
        Assert.That(half, Is.InRange(0.55f, 0.75f));
        Assert.That(b.all[1].down, Is.EqualTo(1f));
        After(b, 10f, 0, null, 104.0);
        Assert.That(b.all[0].down, Is.EqualTo(half));
        After(b, 10f, 1, null, 114.0);
        Assert.That(b.all[0].down, Is.EqualTo(1f), "taken again it did not go the other way");
        Assert.That(b.Down(0), Is.True);
    }

    [Test]
    public void TwoDrawItFasterThanOne()
    {
        Assert.That(After(new CastleBridges(2), 4f, 2).all[0].down, Is.LessThan(After(new CastleBridges(2), 4f, 1).all[0].down - 0.15f));
    }

    [Test]
    public void ItNeverMovesWithSomebodyOnItOrUnderIt()
    {
        var b = After(new CastleBridges(2), 5f, 1, _ => true);
        Assert.That(b.all[0].down, Is.EqualTo(1f));
        Assert.That(b.all[0].blocked, Is.True);
        After(b, 12f, 1, null, 110.0);
        Assert.That(b.all[0].down, Is.Zero, "they are off it, and it goes on");
        After(b, 1f, 0, null, 125.0);
        After(b, 5f, 1, _ => true, 130.0);
        Assert.That(b.all[0].down, Is.Zero, "let down on somebody");
    }

    [Test]
    public void WhenItWasUpIsKeptAndToldAndRead()
    {
        var b = After(new CastleBridges(2), 12f, 1);
        Assert.That(b.Version, Is.EqualTo(1));
        Assert.That(b.Shuts().Single().to, Is.EqualTo(double.PositiveInfinity));
        After(b, 1f, 0, null, 120.0);
        var told = new CastleBridges(2);
        Assert.That(told.Hears(b.Text()), Is.True);
        Assert.That(told.Version, Is.EqualTo(1));
        Assert.That(told.all[0].down, Is.Zero);
        After(b, 8f, 1, null, 130.0);
        Assert.That(told.Hears(b.Text(false)), Is.True);
        Assert.That(told.Shuts().Single().from, Is.EqualTo(100.0).Within(0.5));
        Assert.That(told.Shuts().Single().to, Is.EqualTo(136.0).Within(0.6));
        Assert.That(told.Text(false), Is.EqualTo(b.Text(false)));
        Assert.That(new CastleBridges(2).Text(), Is.Empty, "a save with every bridge down has a line for it");
        Assert.That(told.Hears(""), Is.True);
        Assert.That(told.AsLaid, Is.True);
        foreach (string wrong in new[] { "bridges 2", "bridges 1|1,0", "bridges 1|x,0,0,1|1,0,0,-1", "bridges 1|1,0,0,-1" }) Assert.That(told.Hears(wrong), Is.False, wrong);
        b.Step(100.0 + CastleBridges.KeptFor * 2, 0.05f, new[] { 0, 0 }, Nobody);
        Assert.That(b.past, Is.Empty);
    }

    [Test]
    public void AFriendFollowsBetweenTwoTellings()
    {
        var b = After(new CastleBridges(2), 2f, 1);
        var friend = new CastleBridges(2);
        friend.Hears(b.Text());
        After(b, 1f, 1, null, 102.0);
        for (int k = 0; k < 20; k++) friend.Follows(0.05f);
        Assert.That(friend.all[0].down, Is.EqualTo(b.all[0].down).Within(0.01f));
    }

    [Test]
    public void TheLeafStandsAndItsChainsMeetIt()
    {
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        _ = new CastleTown(plan);
        for (int g = 0; g < plan.gates.Count; g++)
        {
            var leaf = plan.turning.Single(t => t.gate == g && t.part == CastlePart.Leaf);
            Assert.That(plan.turning.Count(t => t.gate == g && t.part == CastlePart.Chain), Is.EqualTo(2));
            Assert.That(plan.turning.Count(t => t.gate == g && t.part == CastlePart.Crank), Is.EqualTo(1));
            Assert.That((plan.gates[g].windlass - leaf.at).magnitude, Is.InRange(3f, 12f), $"the windlass of {plan.gates[g].name}");
            Vector3 lip = leaf.other - leaf.at;
            foreach (float down in new[] { 1f, 0.6f, 0.2f, 0f })
            {
                var at = CastlePosed.Leaf(leaf, down);
                Vector3 now = at.turn * lip;
                if (down == 1f) Assert.That((now - lip).magnitude, Is.LessThan(0.001f));
                if (down == 0f) Assert.That(now.normalized.y, Is.GreaterThan(0.99f), "drawn up it does not stand");
                foreach (var chain in plan.turning.Where(t => t.gate == g && t.part == CastlePart.Chain))
                {
                    var c = CastlePosed.Chain(chain, leaf, down);
                    Vector3 end = c.at + c.turn * (chain.other - chain.at) * c.size, on = leaf.at + at.turn * (chain.other - leaf.at);
                    Assert.That((end - on).magnitude, Is.LessThan(0.01f), $"a chain hangs beside its leaf at {down}");
                }
            }
        }
    }
}
