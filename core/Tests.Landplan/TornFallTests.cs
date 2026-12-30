// A river's fall torn (-torn-falls, 597, 612): every thread leaves the lip and only ever falls, quicker further down and never back into the rock; a great fall has more ropes and mist than a thin one; the same made twice; and the pool under a fall is one whole sheet, no coarse square beside the fine ones the boil lifts, for the slit between them was a dark sliver in the foam.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class TornFallTests
{
    static RiverFall Fall(float half, float high) => new() { lip = 12, at = new Vector2(3f, 4f), way = new Vector2(0.6f, 0.8f), top = 10f + high, foot = 10f, half = half };

    [Test]
    public void TheFallsHaveASwitchOfTheirOwn()
    {
        Assert.That(TornFallsSwitch.OnIn(null), Is.False);
        Assert.That(TornFallsSwitch.OnIn(new[] { "Boat.exe", CliffFeetSwitch.Asked }), Is.False);
        Assert.That(TornFallsSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked }), Is.True);
        Assert.That(CliffFeetSwitch.OnIn(new[] { "Boat.exe", TornFallsSwitch.Asked }), Is.False);
    }

    [TestCase(0.5f, 1.2f)]
    [TestCase(1.6f, 5.2f)]
    [TestCase(2.5f, 8f)]
    public void EveryThreadLeavesTheLipAndOnlyFalls(float half, float high)
    {
        var fall = Fall(half, high);
        var p = TornFall.Of(fall, 7);
        Assert.That(p.falls && p.tris.All(t => t >= 0 && t < p.at.Count));
        Assert.That(new[] { p.run.Count, p.more.Count, p.way.Count }, Is.All.EqualTo(p.at.Count));
        var threads = Enumerable.Range(0, p.at.Count).Where(k => p.run[k].w < 1.5f).GroupBy(k => (p.run[k].z, p.run[k].w));
        foreach (var thread in threads)
        {
            var rows = thread.GroupBy(k => p.run[k].y).OrderBy(r => r.Key).Select(r => (since: r.Key, down: fall.top - r.Average(k => p.at[k].y), out_: r.Average(k => Vector2.Dot(new Vector2(p.at[k].x, p.at[k].z) - fall.at, fall.way)))).ToList();
            Assert.That(rows[0].down, Is.LessThan(0.1f));
            Assert.That(rows[^1].down, Is.EqualTo(fall.High).Within(0.1f));
            for (int k = 2; k < rows.Count; k++)
            {
                Assert.That(rows[k].down - rows[k - 1].down, Is.GreaterThan(rows[k - 1].down - rows[k - 2].down), "a drop slows");
                Assert.That(rows[k].out_, Is.GreaterThan(rows[k - 1].out_), "a drop goes back into the rock");
            }
        }
    }

    [Test]
    public void AGreatFallAndAThinOneDiffer()
    {
        static int Threads(RiverWater.Piece p, float kind) => p.run.Where(r => r.w == kind).Select(r => r.z).Distinct().Count();
        RiverWater.Piece thin = TornFall.Of(Fall(0.4f, 1.3f), 7), great = TornFall.Of(Fall(2.4f, 6f), 7);
        TestContext.Out.WriteLine($"ropes {Threads(thin, TornFall.Rope)} and {Threads(great, TornFall.Rope)}, puffs {Threads(thin, TornFall.Mist)} and {Threads(great, TornFall.Mist)}, triangles {thin.tris.Count / 3} and {great.tris.Count / 3}");
        Assert.That(Threads(great, TornFall.Rope), Is.GreaterThan(2 * Threads(thin, TornFall.Rope)));
        Assert.That(Threads(great, TornFall.Mist), Is.GreaterThan(3 * Threads(thin, TornFall.Mist)));
        Assert.That(TornFall.Of(Fall(2.4f, 6f), 7).at, Is.EqualTo(great.at));
    }

    [Test]
    public void ThePoolUnderAFallHasNoSlitInIt()
    {
        var land = ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground).land;
        var pieces = RiverWater.Whole(land, new RiverThings(land, new Color(0.5f, 0.5f, 0.5f)).stones);
        int beside = 0;
        foreach (var p in pieces.Where(p => !p.falls))
            for (int t = 0; t < p.tris.Count; t += 3)
            {
                var c = Enumerable.Range(0, 3).Select(k => p.tris[t + k]).ToArray();
                float longest = c.Max(a => c.Max(b => new Vector2(p.at[a].x - p.at[b].x, p.at[a].z - p.at[b].z).magnitude));
                if (c.All(k => p.more[k].w <= 0f)) continue;
                beside++;
                Assert.That(longest, Is.LessThan(RiverWater.Fine * 1.5f), $"a coarse square in the boil at {p.at[c[0]]}");
            }
        Assert.That(beside, Is.GreaterThan(300));
    }
}
