// A river's fall torn (-torn-falls, 597, 612): every thread leaves the lip and only ever falls, quicker further down and never back into the rock; a great fall has more water and mist than a thin one; the water is one sheet, hanging whole at the lip and with gaps between ropes of unlike width at the foot; the same made twice; and the pool under a fall is one whole sheet, no coarse square beside the fine ones the boil lifts, for the slit between them was a dark sliver in the foam.
using System.Collections.Generic;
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
        int across = p.run.Count(r => r.w == TornFall.Water) / (TornFall.Rows + TornFall.Before + 1);
        var threads = Enumerable.Range(0, p.at.Count).Where(k => p.run[k].w < 1.5f).Where(k => p.run[k].y >= 0f).GroupBy(k => k % across);
        foreach (var thread in threads)
        {
            var rows = thread.GroupBy(k => p.run[k].y).OrderBy(r => r.Key).Select(r => (since: r.Key, down: fall.top - r.Average(k => p.at[k].y), out_: r.Average(k => Vector2.Dot(new Vector2(p.at[k].x, p.at[k].z) - fall.at, fall.way)))).ToList();
            Assert.That(rows[0].down, Is.LessThan(0.1f));
            Assert.That(rows[^1].down, Is.EqualTo(fall.High).Within(0.1f));
            for (int k = 2; k < rows.Count; k++)
            {
                Assert.That(rows[k].down - rows[k - 1].down, Is.GreaterThan(rows[k - 1].down - rows[k - 2].down - 0.006f), "a drop slows");
                Assert.That(rows[k].out_, Is.GreaterThan(rows[k - 1].out_), "a drop goes back into the rock");
            }
        }
    }

    static int Puffs(RiverWater.Piece p) => p.run.Count(r => r.w == TornFall.Mist) / 4;

    static float[] HangsAt(RiverWater.Piece p, float share)
    {
        float last = p.run.Where(r => r.w == TornFall.Water).Max(r => r.y);
        return p.run.Where(r => r.w == TornFall.Water && Mathf.Abs(r.y - share * last) < 0.001f * last).OrderBy(r => r.z).Select(r => r.x).ToArray();
    }

    static List<int> WidthsOf(float[] row)
    {
        var widths = new List<int> { 0 };
        foreach (float hangs in row)
            if (hangs > 0.42f) widths[^1]++;
            else if (widths[^1] > 0) widths.Add(0);
        return widths.Where(w => w > 0).ToList();
    }

    [Test]
    public void AGreatFallAndAThinOneDiffer()
    {
        RiverWater.Piece thin = TornFall.Of(Fall(0.4f, 1.3f), 7), great = TornFall.Of(Fall(2.4f, 6f), 7);
        TestContext.Out.WriteLine($"puffs {Puffs(thin)} and {Puffs(great)}, triangles {thin.tris.Count / 3} and {great.tris.Count / 3}, ropes {string.Join(" ", WidthsOf(HangsAt(great, 1f)))}");
        Assert.That(Puffs(great), Is.GreaterThan(2 * Puffs(thin)));
        Assert.That(TornFall.Of(Fall(2.4f, 6f), 7).at, Is.EqualTo(great.at));
    }

    [Test]
    public void TheSheetIsWholeAtTheLipAndRopesOfUnlikeWidthAtTheFoot()
    {
        int unlike = 0, gaps = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var p = TornFall.Of(Fall(2.2f, 5f), seed);
            Assert.That(HangsAt(p, 0f), Is.All.GreaterThan(0.99f), "a gap at the lip");
            var widths = WidthsOf(HangsAt(p, 1f));
            Assert.That(widths.Count, Is.InRange(2, 14));
            gaps += HangsAt(p, 1f).Count(h => h < 0.42f);
            if (widths.Max() >= 2 * widths.Min()) unlike++;
        }
        Assert.That(unlike, Is.GreaterThan(14));
        Assert.That(gaps / 20, Is.InRange(6, 26), "corners in a gap at the foot, of 46");
    }

    [Test]
    public void TheWaterIsOneSheetAndNeverTwoOverEachOther()
    {
        var p = TornFall.Of(Fall(2.4f, 6f), 7);
        int water = p.run.Count(r => r.w == TornFall.Water);
        var sheet = Enumerable.Range(0, p.tris.Count / 3).Select(t => p.tris.GetRange(3 * t, 3)).Where(t => t.All(k => k < water));
        foreach (var t in sheet)
        {
            Vector2 A = Flat(t[0]), B = Flat(t[1]), C = Flat(t[2]);
            Assert.That((B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x), Is.LessThan(0f), "the sheet folds over itself");
        }
        Vector2 Flat(int k) => new(p.run[k].z, p.run[k].y);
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
