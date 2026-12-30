// What a home village's day costs to lay, in plain code, one world after another (brief 589): its plan, its people's day, its animals' and its night, the least of three makings each, in milliseconds of all cores together, so that two versions can be compared on one machine.
using System;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "takes the time")]
public class DayCostTests
{
    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static readonly int[] worlds = { 1, 2, 3, 9, 37, 57, 86, 89, 115, 142, 168, 200, 236, 270 };

    [Test, Category("Long")]
    public void WhatADayCosts()
    {
        var sum = new double[4];
        var sky = DaySky.Fair();
        foreach (int w in worlds)
        {
            var least = Enumerable.Repeat(double.MaxValue, 4).ToArray();
            for (int again = 0; again < 3; again++)
            {
                var world = new StartedWorld(w);
                var one = new[] { 0.0, 0.0, 0.0, 0.0 };
                double T(Action does)
                {
                    double from = CpuMs();
                    does();
                    return CpuMs() - from;
                }
                HomeVillagePlan plan = null;
                one[0] = T(() => plan = HomeVillage.Lay(world.plan.site, world.plan.layout));
                HomeVillageAlive alive = null;
                one[1] = T(() => alive = world.Alive(3, sky));
                one[2] = T(() => new VillageBeasts(alive));
                one[3] = T(() => alive.NightLaid());
                for (int k = 0; k < 4; k++) least[k] = Math.Min(least[k], one[k]);
            }
            TestContext.Out.WriteLine($"C {w}: plan {least[0]:0} ms, people {least[1]:0}, animals {least[2]:0}, night {least[3]:0}");
            for (int k = 0; k < 4; k++) sum[k] += least[k] / worlds.Length;
        }
        TestContext.Out.WriteLine($"C mean: plan {sum[0]:0.0} ms, people {sum[1]:0.0}, animals {sum[2]:0.0}, night {sum[3]:0.0}, a day {sum[1] + sum[2] + sum[3]:0.0}, all {sum.Sum():0.0}");
    }
}
