// The valley isle's mountains worn by the ages (#1770, -worn-valley): asked for only by its switch; the river, its lakes, the tarn, the valley's flat floor, the shore, the landing and the five places are the file's to the bit; the summits stand where they stood; the mountains are cut by gullies and no longer smooth; the same mountains every time; the rock keeps out of the river.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WornValleyTests
{
    static ValleyIsleDress dress;
    static IsleFileGround was;
    static WornValley worn;

    [OneTimeSetUp]
    public void Made()
    {
        was = IsleFileGroundTests.Isle().Eased(true);
        dress = ValleyIsleDress.Of(was);
        worn = new WornValley(was, dress.places.ConvertAll(p => p.at));
    }

    static void Same(int k, string what)
    {
        int x = k % was.w, y = k / was.w;
        Assert.That(worn.ground.HeightOf(x, y), Is.EqualTo(was.HeightOf(x, y)), $"{what}: the height at {was.Middle(x, y)}");
        Assert.That(worn.ground.LookOf(x, y), Is.EqualTo(was.LookOf(x, y)), $"{what}: the look at {was.Middle(x, y)}");
    }

    static int Held(string what, System.Func<Vector2, float, MadeLook, bool> which)
    {
        int many = 0;
        for (int k = 0; k < was.w * was.h; k++)
        {
            int x = k % was.w, y = k / was.w;
            if (!which(was.Middle(x, y), was.HeightOf(x, y), was.LookOf(x, y))) continue;
            Same(k, what);
            many++;
        }
        return many;
    }

    [Test]
    public void TheSwitchAloneAsksForIt()
    {
        Assert.That(WornValleySwitch.OnIn(new[] { "Boat.exe" }), Is.False);
        Assert.That(WornValleySwitch.OnIn(null), Is.False);
        Assert.That(WornValleySwitch.OnIn(new[] { "Boat.exe", "-worn-valley" }), Is.True);
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder());
        Assert.That(WornValleyCliffs.Is(world.ValleyGround), Is.False);
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true, true);
        Assert.That(WornValleyCliffs.Is(world.ValleyGround), Is.True);
    }

    [Test]
    public void TheShoreAndTheSeaAreTheFiles() => Assert.That(Held("shore", (p, high, look) => high <= WornValley.ShoreFrom - 1f || look is MadeLook.Sea or MadeLook.Beach && high < WornValley.ShoreFrom - 1f), Is.GreaterThan(1000000));

    [Test]
    public void TheWaterIsTheFiles() => Assert.That(Held("water", (p, high, look) => look is MadeLook.Lake or MadeLook.River), Is.GreaterThan(10000));

    [Test]
    public void TheRiversLandIsTheFiles() => Assert.That(Held("river", (p, high, look) => ValleyRiver.Away(p) < WornValley.RiverFrom - 4f), Is.GreaterThan(50000));

    [Test]
    public void ThePlacesStandOnTheFilesGround()
    {
        Assert.That(dress.places.Count, Is.EqualTo(5));
        Assert.That(Held("places", (p, high, look) => dress.places.Exists(a => (a.at - p).magnitude < WornValley.PlaceRound - 5f)), Is.GreaterThan(5000));
        var other = ValleyIsleDress.Of(was);
        other.Wear();
        Assert.That(other.places.Select(p => (p.Id, p.at)), Is.EqualTo(dress.places.Select(p => (p.Id, p.at))));
    }

    [Test]
    public void TheValleysFlatFloorIsTheFiles() => Assert.That(Held("floor", (p, high, look) => Mathf.Abs(p.x - 20f) < 100f && p.y > -90f && p.y < 150f && high < 4f), Is.GreaterThan(10000));

    [Test]
    public void TheRiverIsTheSameRiver()
    {
        var before = ValleyIsleDress.Rivered(was);
        var after = ValleyIsleDress.Rivered(worn.ground);
        int near = 0;
        for (float y = -1150f; y < 420f; y += 5f)
            for (float x = -240f; x < 860f; x += 5f)
            {
                var p = new Vector2(x, y);
                var a = before.land.At(p);
                if (!a.near) continue;
                var b = after.land.At(p);
                Assert.That((b.ground, b.level), Is.EqualTo((a.ground, a.level)), $"the river at {p}");
                near++;
            }
        Assert.That(near, Is.GreaterThan(5000));
    }

    [Test]
    public void TheSummitsStandWhereTheyStood()
    {
        Assert.That(worn.summits.Count, Is.GreaterThanOrEqualTo(3));
        foreach (var s in worn.summits)
        {
            float tallest = 0f;
            var at = s;
            for (float y = -40f; y <= 40f; y += 2f)
                for (float x = -40f; x <= 40f; x += 2f)
                {
                    float high = worn.ground.HeightAt(s + new Vector2(x, y));
                    if (high > tallest) (tallest, at) = (high, s + new Vector2(x, y));
                }
            Assert.That((at - s).magnitude, Is.LessThan(25f), $"the summit at {s}");
            Assert.That(tallest, Is.InRange(was.HeightAt(s) - 8f, was.HeightAt(s) + 8f), $"the summit at {s}");
        }
    }

    static float Bends(IsleFileGround of)
    {
        const float Far = 9f;
        float sum = 0f;
        int many = 0;
        for (int c = 0; c < worn.share.Length; c += 7)
        {
            if (worn.share[c] < 0.9f) continue;
            var p = worn.At(c);
            float middle = of.HeightAt(p);
            sum += Mathf.Abs(of.HeightAt(p + new Vector2(Far, 0f)) + of.HeightAt(p - new Vector2(Far, 0f)) + of.HeightAt(p + new Vector2(0f, Far)) + of.HeightAt(p - new Vector2(0f, Far)) - 4f * middle) / (Far * Far);
            many++;
        }
        return sum / many;
    }

    [Test]
    public void TheMountainsAreCutByGullies()
    {
        float before = Bends(was), after = Bends(worn.ground);
        TestContext.Out?.WriteLine($"bends {before * 100f:0.0} before, {after * 100f:0.0} after, a hundredth a metre");
        Assert.That(after, Is.GreaterThan(1.5f * before));
    }

    [Test]
    public void TheSameMountainsEveryTime()
    {
        var again = WornValley.Of(was, dress.places.ConvertAll(p => p.at));
        for (int k = 0; k < was.w * was.h; k += 3) Assert.That(again.HeightOf(k % was.w, k / was.w), Is.EqualTo(worn.ground.HeightOf(k % was.w, k / was.w)));
    }

    [Test]
    public void TheMountainsKeptAsAFileAreTheOnesWorkedOut()
    {
        var kept = WornKept.Read(IsleFileGroundTests.Folder(), was);
        Assert.That(kept, Is.Not.Null, "worn.bin is not there, or not of this isle");
        int off = 0;
        for (int k = 0; k < was.w * was.h; k++)
            if (kept.Units(k) != worn.ground.Units(k) || kept.LookOf(k % was.w, k / was.w) != worn.ground.LookOf(k % was.w, k / was.w)) off++;
        Assert.That(off, Is.Zero, "worn.bin is old: dotnet run --project core/Experiments/E1770 -c Release -- worn-file unity/Assets/StreamingAssets/ValleyIsle");
        Assert.That((kept.highest, kept.lowest, kept.Worn), Is.EqualTo((worn.ground.highest, worn.ground.lowest, true)));
    }

    [Test]
    public void TheRockKeepsOutOfTheRiver()
    {
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true, true);
        var plan = world.Valley(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.made.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
        });
        var asked = WornValleyCliffs.For(plan, new List<Vector2>(), new List<Vector2>(), heights, n, step);
        var cliffs = new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(System.IO.Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, null, asked.leaves, closes: asked.closes, choked: asked.choked, aslant: asked.aslant);
        var land = ((RiverGround)plan.made).land;
        Assert.That(cliffs.holes, Is.GreaterThan(1000));
        int wet = 0;
        foreach (var course in land.courses)
            foreach (var s in course.steps)
            {
                wet++;
                Assert.That(cliffs.InHole(s.at.x, s.at.y), Is.False, $"rock in the {course.name} at {s.at}");
            }
        Assert.That(wet, Is.GreaterThan(1000));
    }
}
