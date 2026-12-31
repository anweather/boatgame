// A mistake while an evening is put back does not leave the game saying it still loads (StepsGuarded): the work's own yields go through, a work it waits for is stepped too, and a mistake in either ends it and is told once; and the evening the half of it came from is not saved over (WorldToSave).
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

public class StepsGuardedTests
{
    static IEnumerator Inner(bool breaks)
    {
        yield return 2;
        if (breaks) throw new InvalidOperationException("the boats");
        yield return 3;
    }

    static IEnumerator Work(bool breaks)
    {
        yield return 1;
        yield return Inner(breaks);
        yield return null;
    }

    static List<object> Run(bool breaks, List<string> told)
    {
        var given = new List<object>();
        var steps = StepsGuarded.Of(Work(breaks), e => told.Add(e.Message), () => false, () => told.Add("given up"));
        while (steps.MoveNext()) given.Add(steps.Current);
        return given;
    }

    [Test]
    public void AMistakeIsToldAndTheRestGoesThrough()
    {
        var told = new List<string>();
        CollectionAssert.AreEqual(new object[] { 1, 2, 3, null }, Run(false, told));
        Assert.IsEmpty(told);
        CollectionAssert.AreEqual(new object[] { 1, 2 }, Run(true, told));
        CollectionAssert.AreEqual(new[] { "the boats" }, told);
    }

    [Test]
    public void ASaveStillLoadingWhenAFriendsWorldIsJoinedIsGivenUpInItsMiddle()
    {
        bool joined = false;
        var told = new List<string>();
        var given = new List<object>();
        var steps = StepsGuarded.Of(Work(false), e => told.Add(e.Message), () => joined, () => told.Add("given up"));
        while (steps.MoveNext())
        {
            given.Add(steps.Current);
            joined = given.Count == 2;
        }
        CollectionAssert.AreEqual(new object[] { 1, 2 }, given, "nothing of it is laid in the friend's world");
        CollectionAssert.AreEqual(new[] { "given up" }, told);
    }
}
