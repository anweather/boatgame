using System.Linq;
using System.Threading;
using NUnit.Framework;

// The sounds made before they are asked for (#1647, SamplesAhead): the same samples whoever makes them (kept as short numbers), each made once, one asked for early not waiting for the rest, and a broken one leaving it to the asker.
public class SamplesAheadTests
{
    [Test]
    public void MadeAheadASoundIsTheSameToAThirtyThousandthOfItsLoudest()
    {
        var recipe = AskedRecipes.Played[0].recipe;
        var ahead = new SamplesAhead();
        ahead.Ready(recipe.name, recipe.Once);
        var made = recipe.Once();
        Assert.That(ahead.Taken(recipe.name), Is.EqualTo(made).Within(made.Max(v => System.Math.Abs(v)) / 32767f));
        Assert.That(ahead.Taken(recipe.name), Is.Null, "taken once, its samples are let go");
    }

    [Test]
    public void OneAskedForWhileItIsMadeIsWaitedForAndMadeOnce()
    {
        int times = 0;
        using var begun = new ManualResetEventSlim();
        using var go = new ManualResetEventSlim();
        var ahead = new SamplesAhead();
        ahead.Ready("long", () =>
        {
            Interlocked.Increment(ref times);
            begun.Set();
            go.Wait();
            return new[] { 1f };
        });
        begun.Wait();
        var asker = System.Threading.Tasks.Task.Run(() => ahead.Taken("long"));
        go.Set();
        Assert.That(asker.Result, Is.EqualTo(new[] { 1f }));
        Assert.That(times, Is.EqualTo(1));
    }

    [Test]
    public void OneAskedForBeforeItsTurnDoesNotWaitForThoseBeforeIt()
    {
        using var go = new ManualResetEventSlim();
        var ahead = new SamplesAhead();
        ahead.Ready("first", () =>
        {
            go.Wait();
            return new[] { 1f };
        });
        ahead.Ready("second", () => new[] { 2f });
        Assert.That(ahead.Taken("second"), Is.EqualTo(new[] { 2f }));
        go.Set();
        Assert.That(ahead.Taken("first"), Is.EqualTo(new[] { 1f }));
    }

    [Test]
    public void ABrokenOneIsLeftToTheAskerAndTheRestAreMade()
    {
        var ahead = new SamplesAhead();
        ahead.Ready("broken", () => throw new System.InvalidOperationException());
        ahead.Ready("whole", () => new[] { 3f });
        Assert.That(ahead.Taken("broken"), Is.Null);
        Assert.That(ahead.Taken("whole"), Is.EqualTo(new[] { 3f }));
        Assert.That(ahead.Taken("never readied"), Is.Null);
    }

    [Test]
    public void AllOfThemTogetherAreAFewMegabytes()
    {
        double seconds = AskedRecipes.Played.Sum(p => (double)p.recipe.seconds) + WhaleRecipes.All.Sum(r => (double)r.seconds) + AskedRecipes.Played.Sum(p => AskedRecipes.TakesOf(p.recipe.name)?.Skip(1).Sum(t => (double)t.seconds) ?? 0.0);
        double megabytes = seconds * Noise.Rate * sizeof(short) / 1e6;
        TestContext.Out.WriteLine($"{seconds:0} s of sound, {megabytes:0.0} MB");
        Assert.That(megabytes, Is.LessThan(20.0));
    }
}
