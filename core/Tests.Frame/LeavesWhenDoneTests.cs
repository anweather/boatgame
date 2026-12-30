// A thing let go while somebody still works at it (LeavesWhenDone) goes only when the work is done, one a look, and the look never waits.
using System.Collections.Generic;
using NUnit.Framework;

public class LeavesWhenDoneTests
{
    readonly HashSet<string> worked = new();
    readonly List<string> hidden = new(), gone = new();
    LeavesWhenDone<string> leaving;

    [SetUp]
    public void Begin()
    {
        worked.Clear();
        hidden.Clear();
        gone.Clear();
        leaving = new LeavesWhenDone<string>(worked.Contains, hidden.Add, gone.Add);
    }

    [Test]
    public void WhatNobodyWorksAtGoesAtOnce()
    {
        leaving.Go(1, "home");
        Assert.That(gone, Is.EqualTo(new[] { "home" }));
        Assert.That(hidden, Is.Empty);
    }

    [Test]
    public void WhatIsInHandIsHiddenAndGoesWhenItsWorkIsDone()
    {
        worked.Add("home");
        leaving.Go(1, "home");
        leaving.Look();
        Assert.That((hidden.Count, gone.Count), Is.EqualTo((1, 0)));
        worked.Clear();
        leaving.Look();
        Assert.That(gone, Is.EqualTo(new[] { "home" }));
        leaving.Look();
        Assert.That((gone.Count, leaving.Left), Is.EqualTo((1, 0)));
    }

    [Test]
    public void OneGoesALook()
    {
        worked.UnionWith(new[] { "home", "cay" });
        leaving.Go(1, "home");
        leaving.Go(2, "cay");
        worked.Clear();
        leaving.Look();
        Assert.That(gone.Count, Is.EqualTo(1));
        leaving.Look();
        Assert.That(gone, Is.EquivalentTo(new[] { "home", "cay" }));
    }

    [Test]
    public void OneWantedAgainIsLetGoFirst()
    {
        worked.UnionWith(new[] { "home", "cay" });
        leaving.Go(1, "home");
        leaving.Go(2, "cay");
        leaving.AtOnce(1);
        Assert.That(gone, Is.EqualTo(new[] { "home" }));
        leaving.All();
        Assert.That(gone, Is.EqualTo(new[] { "home", "cay" }));
    }
}
