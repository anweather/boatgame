// How open the ground is to the sky (experiment #1536, SkyOpenness): flat ground is wholly open, the foot of a tall wall about 0.6, the bed of a narrow trench less than its rim, the same island the same map made across the cores or on one thread, and the largest island's map timed.
using System.Diagnostics;
using NUnit.Framework;
using UnityEngine;

public class SkyOpennessTests
{
    const int N = 201;
    const float Step = 2f, Half = 200f;

    static float[] Ground(System.Func<float, float, float> height)
    {
        var heights = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++) heights[j * N + i] = height(-Half + i * Step, -Half + j * Step);
        return heights;
    }

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static float OpenAt(System.Func<float, float, float> height, float x, float z)
        => SkyOpenness.Make(Ground(height), N, Step, Half).At(new Vector2(x, z));

    [Test]
    public void FlatGroundIsWhollyOpen()
    {
        Assert.That(OpenAt((x, z) => 12f, 0f, 0f), Is.EqualTo(1f).Within(0.01f));
        Assert.That(OpenAt((x, z) => 0f, 37f, -81f), Is.EqualTo(1f).Within(0.01f));
    }

    [Test]
    public void TheFootOfATallWallSeesAboutHalfTheSky()
    {
        System.Func<float, float, float> wall = (x, z) => x >= 0f ? 40f : 0f;
        float foot = OpenAt(wall, -2f, 0f);
        TestContext.Out?.WriteLine($"SKY OPEN at the foot of a 40 m wall {foot:0.000}, 30 m out {OpenAt(wall, -30f, 0f):0.000}, 150 m out {OpenAt(wall, -150f, 0f):0.000}");
        Assert.That(foot, Is.InRange(0.5f, 0.7f));
        Assert.That(OpenAt(wall, -30f, 0f), Is.GreaterThan(foot));
        Assert.That(OpenAt(wall, -30f, 0f), Is.LessThan(1f));
    }

    [Test]
    public void ANarrowTrenchsBedSeesLessThanItsRim()
    {
        System.Func<float, float, float> trench = (x, z) => Mathf.Abs(x) <= 3f ? 10f : 20f;
        float bed = OpenAt(trench, 0f, 0f), rim = OpenAt(trench, 6f, 0f);
        TestContext.Out?.WriteLine($"SKY OPEN in a 6 m trench 10 m deep: bed {bed:0.000}, rim {rim:0.000}");
        Assert.That(bed, Is.LessThan(rim - 0.3f));
        Assert.That(rim, Is.GreaterThan(0.95f));
    }

    [Test]
    public void AHillShutsOutTheSameSkyWhicheverSideOfAPlaceItStands()
    {
        foreach (float round in new[] { 0f, 45f })
        {
            float least = 1f, most = 0f;
            for (int k = 0; k < 4; k++)
            {
                float a = (round + 90f * k) * Mathf.Deg2Rad;
                var hill = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 50f;
                float open = OpenAt((x, z) => (new Vector2(x, z) - hill).magnitude < 20f ? 60f : 5f, 0f, 0f);
                least = Mathf.Min(least, open);
                most = Mathf.Max(most, open);
            }
            Assert.Less(most, 0.97f, $"a hill {round} degrees round shuts out nothing");
            Assert.Greater(least, 0.75f);
            Assert.Less(most - least, 0.03f, $"a hill shuts out more sky on one side than another, {round} degrees round");
        }
    }

    [Test]
    public void PlacesOffTheMapReadItsEdge()
    {
        var map = SkyOpenness.Make(Ground((x, z) => x >= 190f ? 40f : 0f), N, Step, Half);
        Assert.AreEqual(map.At(new Vector2(-Half, 0f)), map.At(new Vector2(-Half - 300f, 0f)));
        Assert.AreEqual(map.At(new Vector2(0f, Half)), map.At(new Vector2(0f, Half + 300f)));
    }

    [Test]
    public void TheSameIslandGivesTheSameMapAndTheLargestIsTimed()
    {
        var valley = IslandPlan.MakeValley(1, IsleFileGroundTests.Isle());
        int n = valley.GridPoints(out float step);
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = valley.Shape(valley.centre + new Vector2(-valley.half + i * step, -valley.half + j * step), out _, out _, out _);
        });
        double from = CpuMs();
        var once = GridRows.Serially(() => SkyOpenness.Make(heights, n, step, valley.half));
        double oneThread = CpuMs() - from;
        from = CpuMs();
        var map = SkyOpenness.Make(heights, n, step, valley.half);
        double spread = CpuMs() - from;
        int shut = 0;
        foreach (var b in map.open) if (b < 230) shut++;
        TestContext.Out?.WriteLine($"SKY OPEN valley isle: ground {n} x {n} at {step:0.00} m, map {map.width} x {map.height} at {map.texel:0.00} m, made in {oneThread:0} ms on one thread, {spread:0} ms of the processors' time across {System.Environment.ProcessorCount} cores, {100.0 * shut / map.open.Length:0.0}% of cells under 0.9");
        Assert.That(once.open, Is.EqualTo(map.open));
        Assert.That(SkyOpenness.Make(heights, n, step, valley.half).open, Is.EqualTo(map.open));
        Assert.That(map.texel, Is.InRange(1.5f, 2.5f));
        Assert.That(shut, Is.GreaterThan(0));
    }
}
