// What fails is said once and tried again every ten seconds at most (TriedAgain), however often it is asked for.
using NUnit.Framework;

public class TriedAgainTests
{
    [Test]
    public void WhatFailsIsSaidOnceAndTriedEveryTenSecondsUntilItWorks()
    {
        var again = new TriedAgain();
        int tried = 1, said = 0;
        bool failed = true;
        void Asked(double from, double to, bool works)
        {
            for (double t = from; t < to; t += 0.1)
            {
                if (!failed) continue;
                bool due = again.Due(t, out bool says);
                if (says) said++;
                if (!due) continue;
                tried++;
                failed = !works;
                if (works) again.Worked();
            }
        }
        Asked(0.0, 35.0, false);
        Assert.AreEqual(4, tried);
        Assert.AreEqual(1, said);
        Asked(35.0, 60.0, true);
        Assert.AreEqual(5, tried, "worked, and not made anew");
        failed = true;
        Asked(60.0, 65.0, true);
        Assert.AreEqual(2, said, "a new failure after it had worked is said");
    }
}
