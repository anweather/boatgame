// What each part costs the main thread (B469): a scope opened on a worker, as a great city's fronts are laid on one, is not counted in the main thread's lines and leaves its tables whole, however many workers open scopes while the main thread counts and reads its own; the frame's whole counts a scope inside another once, and a measure can have each part's garbage counted (C40).
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

[NonParallelizable]
public class CostTests
{
    [Test]
    public void TheFramesWholeCountsAScopeInsideAnotherOnce()
    {
        Cost.CountThisThread();
        Cost.Report();
        using (Cost.Of("CostTests.Outer"))
        {
            Thread.Sleep(30);
            using (Cost.Of("CostTests.Inner")) Thread.Sleep(30);
        }
        string report = Cost.Report();
        double all = double.Parse(System.Text.RegularExpressions.Regex.Match(report, @"ours ([0-9.]+) ms").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        double outer = Line(report, "CostTests.Outer"), inner = Line(report, "CostTests.Inner");
        TestContext.Out?.WriteLine(report);
        Assert.That(outer, Is.GreaterThanOrEqualTo(inner + 25.0));
        Assert.That(all, Is.EqualTo(outer).Within(outer * 0.05 + 0.5));
    }

    [Test]
    public void AMeasureCountsTheGarbageEachPartMakes()
    {
        Cost.CountThisThread();
        Cost.CountsGarbage = true;
        try
        {
            Cost.Report();
            object[] kept = null;
            using (Cost.Of("CostTests.Wasteful")) kept = new object[100_000];
            using (Cost.Of("CostTests.Tidy")) Thread.SpinWait(10);
            string report = Cost.Report();
            TestContext.Out?.WriteLine(report);
            GC.KeepAlive(kept);
            StringAssert.IsMatch(@"CostTests\.Wasteful.*  [0-9]{3,}\.[0-9] KB", report);
            StringAssert.DoesNotMatch(@"CostTests\.Tidy.* KB", report);
            StringAssert.IsMatch(@"and [0-9]{3,}\.[0-9] KB of garbage", report);
        }
        finally
        {
            Cost.CountsGarbage = false;
        }
        StringAssert.DoesNotContain("garbage", Cost.Report());
    }

    static double Line(string report, string name) =>
        double.Parse(System.Text.RegularExpressions.Regex.Match(report, @"([0-9.]+)  " + System.Text.RegularExpressions.Regex.Escape(name) + @"\b").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

    [Test]
    public void ScopesOnWorkersAreNotCountedAndBreakNothing()
    {
        Cost.CountThisThread();
        var since = new long[0];
        Cost.InAFrame(ref since, 0, double.MaxValue, false);
        var go = new ManualResetEventSlim();
        var workers = Enumerable.Range(0, 6).Select(w => Task.Run(() =>
        {
            go.Wait();
            for (int k = 0; k < 4000; k++)
                using (Cost.Of("CostTests.Worker" + w + "." + (k % 40))) Thread.SpinWait(20);
        })).ToArray();
        go.Set();
        string line = "";
        int rounds = 0;
        while (!workers.All(t => t.IsCompleted) || rounds < 50)
        {
            for (int k = 0; k < 30; k++)
                using (Cost.Of("CostTests.Main" + (rounds * 30 + k) % 300)) Thread.SpinWait(100);
            line = Cost.InAFrame(ref since, 1000, 0.0, true);
            StringAssert.DoesNotContain("Worker", line, "a worker's scope is not in the main thread's frame");
            rounds++;
        }
        Task.WaitAll(workers);
        var names = Cost.Names.ToList();
        CollectionAssert.IsEmpty(names.Where(n => n.Contains("Worker")), "no worker's name is kept");
        CollectionAssert.AllItemsAreUnique(names, "every name kept once");
        for (int k = 0; k < 300; k++) CollectionAssert.Contains(names, "CostTests.Main" + k);
        StringAssert.Contains("CostTests.Main", line);
        StringAssert.DoesNotContain("Worker", Cost.Report(), "nor in the report");
    }
}
