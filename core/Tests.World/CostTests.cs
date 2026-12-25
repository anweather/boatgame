// What each part costs the main thread (B469): a scope opened on a worker, as a great city's fronts are laid on one, is not counted in the main thread's lines and leaves its tables whole, however many workers open scopes while the main thread counts and reads its own; the frame's whole counts a scope inside another once, and while it weighs garbage each part's line says what it made (C40).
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

    static bool BlamedForOthers(string report) => System.Text.RegularExpressions.Regex.IsMatch(report, @"CostTests\.Tidy[^\n]*KB");

    [Test]
    public void WhileItWeighsGarbageEachPartSaysWhatItMade()
    {
        Cost.CountThisThread();
        Cost.Report();
        Cost.WeighsGarbage = true;
        var kept = new System.Collections.Generic.List<byte[]>();
        try
        {
            string report = null;
            for (int tries = 0; tries < 5 && (report == null || BlamedForOthers(report)); tries++)
            {
                using (Cost.Of("CostTests.Litters")) for (int k = 0; k < 4000; k++) kept.Add(new byte[1000]);
                using (Cost.Of("CostTests.Tidy")) Thread.SpinWait(1000);
                report = Cost.Report();
            }
            TestContext.Out?.WriteLine(report);
            StringAssert.Contains("garbage a frame, the most first: CostTests.Litters", report);
            double kb = double.Parse(System.Text.RegularExpressions.Regex.Match(report, @"CostTests\.Litters[^\n]*?  ([0-9.]+) KB\n").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.That(kb, Is.GreaterThan(3000.0));
            Assert.IsFalse(BlamedForOthers(report), "a part that makes nothing is never blamed five times running");
        }
        finally
        {
            Cost.WeighsGarbage = false;
        }
        GC.KeepAlive(kept);
        StringAssert.DoesNotContain("garbage", Cost.Report(), "not weighed when off");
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
