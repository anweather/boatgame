using NUnit.Framework;

// The village's canoe (B153, CanoeBuild) in the core and the Editor: it waits for two logs, is hollowed, shaped, waits for five lumps of resin if they are not in, is sealed and launched, each step over game hours from the moment the timber is in, the same every run; CanoeBuildTests.Table prints the steps over the clock.
public class CanoeBuildTests
{
    const double Hour = 50.0;

    [Test]
    public void TheCanoeTakesShapeOverTheHoursFromTheTimber()
    {
        double logs = 1000.0, lumps = 1200.0;
        Assert.AreEqual(CanoeBuild.Step.Waiting, CanoeBuild.At(double.NaN, lumps, 5000.0, Hour, out _));
        Assert.AreEqual(CanoeBuild.Step.Waiting, CanoeBuild.At(logs, lumps, 999.0, Hour, out _));
        Assert.AreEqual(CanoeBuild.Step.Hollowing, CanoeBuild.At(logs, lumps, logs + 3 * Hour, Hour, out float share));
        Assert.AreEqual(0.5f, share, 1e-4f);
        Assert.AreEqual(CanoeBuild.Step.Shaping, CanoeBuild.At(logs, lumps, logs + 8 * Hour, Hour, out share));
        Assert.AreEqual(0.5f, share, 1e-4f);
        Assert.AreEqual(CanoeBuild.Step.Sealing, CanoeBuild.At(logs, lumps, logs + 11 * Hour, Hour, out share));
        Assert.AreEqual(CanoeBuild.Step.Launched, CanoeBuild.At(logs, lumps, logs + 12 * Hour, Hour, out _));
        Assert.AreEqual(logs + 12 * Hour, CanoeBuild.LaunchedAt(logs, lumps, Hour), 1e-6);
        TestContext.Out?.WriteLine(Table(logs, lumps));
    }

    [Test]
    public void TheShapedHullWaitsEmptyForTheResin()
    {
        double logs = 1000.0;
        Assert.AreEqual(CanoeBuild.Step.Shaping, CanoeBuild.At(logs, double.NaN, logs + 50 * Hour, Hour, out float share));
        Assert.AreEqual(1f, share);
        Assert.IsTrue(CanoeBuild.Waits(CanoeBuild.Step.Shaping, 2, 3));
        Assert.IsTrue(CanoeBuild.Waits(CanoeBuild.Step.Waiting, 1, 5));
        Assert.IsFalse(CanoeBuild.Waits(CanoeBuild.Step.Hollowing, 2, 0));
        double late = logs + 30 * Hour;
        Assert.AreEqual(CanoeBuild.Step.Sealing, CanoeBuild.At(logs, late, late + 1 * Hour, Hour, out _));
        Assert.AreEqual(late + CanoeBuild.SealHours * Hour, CanoeBuild.LaunchedAt(logs, late, Hour), 1e-6);
    }

    [Test]
    public void TheSameEveryRun()
    {
        for (double t = 900.0; t < 2000.0; t += 13.7)
        {
            var a = CanoeBuild.At(1000.0, 1100.0, t, Hour, out float sa);
            var b = CanoeBuild.At(1000.0, 1100.0, t, Hour, out float sb);
            Assert.AreEqual(a, b);
            Assert.AreEqual(sa, sb);
        }
    }

    [Test]
    public void TheYardIsOnDrySandBesideTheDockWithWaterOffIt()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var plan = IslandPlan.Home(seed);
            Assert.IsTrue(CanoeBuild.Yard(plan, out var yard, out var water, out var toSea), $"seed {seed}");
            Assert.GreaterOrEqual(plan.Height(new UnityEngine.Vector2(yard.x, yard.z)), CanoeBuild.YardHigh);
            Assert.Less(plan.Height(new UnityEngine.Vector2(water.x, water.z)), CanoeBuild.LaunchDeep);
            float apart = new UnityEngine.Vector2(water.x - yard.x, water.z - yard.z).magnitude;
            Assert.Less(apart, 80f, $"seed {seed}: the water {apart:0} m from the yard");
            TestContext.Out?.WriteLine($"seed {seed}: the yard at {yard}, launched at {water}, {apart:0} m apart");
        }
    }

    public static string Table(double logs, double lumps)
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine($"the timber in at {logs:0} s and the resin at {lumps:0} s of the world's clock, an hour {Hour:0} s (a day of 20 minutes):");
        var was = (CanoeBuild.Step)(-1);
        for (double t = logs - Hour; t <= logs + 14 * Hour; t += Hour / 10.0)
        {
            var step = CanoeBuild.At(logs, lumps, t, Hour, out _);
            if (step == was) continue;
            was = step;
            text.AppendLine($"  {(t - logs) / Hour,5:0.0} h after the timber: {step}");
        }
        return text.ToString();
    }
}
