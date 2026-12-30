using System;
using System.Collections.Generic;
using NUnit.Framework;

// The one rule for a clock that goes back (WentBack, GameDay.cs): whoever remembers a moment is told once, when the world's time goes back by more than a second and never when it goes on; one said twice is told once, and one nobody has any more is not kept.
[NonParallelizable]
public class WentBackTests
{
    sealed class Remembers : IRemembersTime
    {
        public readonly List<(double was, double now)> told = new();

        public void ClockWentBack(double was, double now)
        {
            told.Add((was, now));
        }
    }

    static void Tells(IRemembersTime one, double was, double now) => one.ClockWentBack(was, now);

    [Test]
    public void WhoeverRemembersAMomentIsToldOnceThatTheClockWentBack()
    {
        var one = new Remembers();
        WentBack.Tells(one);
        WentBack.Tells(one);
        WentBack.Tell(500.0, 200.0, Tells);
        CollectionAssert.AreEqual(new[] { (500.0, 200.0) }, one.told);
    }

    [TestCase(200.0, 500.0)]
    [TestCase(200.0, 200.0)]
    [TestCase(200.0, 199.5)]
    [TestCase(double.NegativeInfinity, 7.0)]
    [TestCase(double.NaN, 7.0)]
    public void NobodyIsToldWhenItGoesOnOrOnlyTrembles(double was, double now)
    {
        var one = new Remembers();
        WentBack.Tells(one);
        WentBack.Tell(was, now, Tells);
        Assert.IsEmpty(one.told);
    }

    static WeakReference Left()
    {
        var gone = new Remembers();
        WentBack.Tells(gone);
        return new WeakReference(gone);
    }

    [Test]
    public void OneNobodyHasAnyMoreIsNotKept()
    {
        var left = Left();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.IsFalse(left.IsAlive);
    }
}
