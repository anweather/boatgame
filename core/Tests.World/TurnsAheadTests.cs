// Work for the frame's own thread in small steps (#1647, TurnsAhead): one step a call, in the order put in, the wanted one first, nothing called whole before its last step, and nothing done twice.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class TurnsAheadTests
{
    readonly List<string> did = new();

    IEnumerable<Action> Steps(string name, int n) => Enumerable.Range(0, n).Select(k => (Action)(() => did.Add(name + k))).ToArray();

    TurnsAhead Two()
    {
        did.Clear();
        var turns = new TurnsAhead();
        turns.Put("a", Steps("a", 2));
        turns.Put("b", Steps("b", 2));
        return turns;
    }

    [Test]
    public void OneStepACallInTheOrderPutIn()
    {
        var turns = Two();
        turns.Step();
        Assert.That(did, Is.EqualTo(new[] { "a0" }));
        Assert.That(turns.Done("a"), Is.False, "half of it is not all of it");
        turns.Step();
        Assert.That(turns.Done("a"), Is.True);
        while (turns.Step()) { }
        Assert.That(did, Is.EqualTo(new[] { "a0", "a1", "b0", "b1" }));
        Assert.That(turns.Waiting, Is.Zero);
    }

    [Test]
    public void TheWantedOneGoesFirstAndTheOtherGoesOnWhereItWas()
    {
        var turns = Two();
        turns.Step();
        turns.First("b");
        turns.First("nobody");
        while (turns.Step()) { }
        Assert.That(did, Is.EqualTo(new[] { "a0", "b0", "b1", "a1" }));
    }

    [Test]
    public void WholeDoesAllOfOneAndNoneOfTheOther()
    {
        var turns = Two();
        turns.Whole("b");
        Assert.That(did, Is.EqualTo(new[] { "b0", "b1" }));
        Assert.That(turns.Done("b") && !turns.Done("a"), Is.True);
        turns.Put("b", Steps("again", 1));
        while (turns.Step()) { }
        Assert.That(did, Has.No.Member("again0"));
        turns.Forget("b");
        turns.Put("b", Steps("again", 1));
        turns.Whole("b");
        Assert.That(did, Has.Member("again0"), "forgotten, it may be made anew");
    }

    [Test]
    public void AThingWithNoStepsIsDoneInOne()
    {
        var turns = new TurnsAhead();
        turns.Put("none", Array.Empty<Action>());
        Assert.That(turns.Step(), Is.True);
        Assert.That(turns.Done("none"), Is.True);
        Assert.That(turns.Step(), Is.False);
    }
}
