// A made island's high ground worn into ridges and valleys (experiment #1543, -worn-islands) on three made islands of seed 1, a ridge, a dome and a caldera, with a pair of twins and a city's: off, the ground is as it was, bit for bit; on, the shore ring does not move, the same seed grows the same ridges on any thread, the heights keep between the landform and two fifths of it, valleys cut the slopes, the islands keep their recipes and pass their checks, one written to the island cache reads back the same, and low islands, other landforms and a city's land are left alone.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "sets WornIslands.On, which every island shape reads")]
public class WornIslandsTests
{
    const float Grid = 8f;
    static readonly ulong[] KeptGround = { 16351821027028579052UL, 5024472597806837170UL, 4541238716507488517UL };

    static IslandRecipe Made(string biome, Landform form, float leastPeak)
    {
        for (int seed = 1; ; seed++)
        {
            var r = IslandRecipe.Of(Biomes.Find(biome), 1000 + seed * 7919, IslandScale.Medium);
            if (r.form == form && r.peak >= leastPeak) return r;
        }
    }

    static IslandRecipe[] Three() => new[] { Made("pines", Landform.Ridge, 60f), Made("jungle", Landform.Dome, 60f), Made("cone", Landform.Caldera, 60f) };

    static T With<T>(bool on, Func<T> make)
    {
        bool was = WornIslands.On;
        WornIslands.On = on;
        try { return make(); }
        finally { WornIslands.On = was; }
    }

    static IslandShape Shape(IslandRecipe r, bool on) => With(on, () => new IslandShape(r));

    static IEnumerable<Vector2> Over(IslandRecipe r)
    {
        for (float y = -r.Reach; y <= r.Reach; y += Grid)
            for (float x = -r.Reach; x <= r.Reach; x += Grid) yield return new Vector2(x, y);
    }

    static ulong Digest(IslandShape shape)
    {
        ulong h = 1469598103934665603UL;
        foreach (var p in Over(shape.recipe)) h = (h ^ (uint)BitConverter.SingleToInt32Bits(shape.Natural(p))) * 1099511628211UL;
        return h;
    }

    [Test]
    public void OffTheGroundIsAsItWas()
    {
        var digests = Three().Select(r => Digest(Shape(r, false))).ToArray();
        TestContext.Out?.WriteLine(string.Join(", ", digests.Select(d => d + "UL")));
        CollectionAssert.AreEqual(KeptGround, digests, "off, the ground is develop's before the change, bit for bit");
        Assert.AreEqual("", With(false, () => WornIslands.FingerprintTag), "off, the island cache's fingerprint is as it was");
        Assert.AreNotEqual("", With(true, () => WornIslands.FingerprintTag), "on, an island kept without ridges is not read back");
    }

    [Test]
    public void TheShoreRingStaysPutAndTheHighGroundIsCut()
    {
        foreach (var r in Three())
        {
            var off = Shape(r, false);
            var on = Shape(r, true);
            int ring = 0, high = 0, cut = 0;
            foreach (var p in Over(r))
            {
                float inland = off.Inland(p, out _), a = off.Natural(p), b = on.Natural(p);
                Assert.AreEqual(inland, on.Inland(p, out _), $"{r.Line()}: the shore at {p}");
                if (inland <= WornIslands.RingFrom)
                {
                    ring++;
                    Assert.AreEqual(BitConverter.SingleToInt32Bits(a), BitConverter.SingleToInt32Bits(b), $"{r.Line()}: the ground at {p}, {inland:0.0} m in");
                }
                else if (inland > WornIslands.RingTo && a > r.peak * 0.3f)
                {
                    high++;
                    if (a - b > a * 0.15f) cut++;
                    Assert.LessOrEqual(b, a + 1e-3f, "nothing is raised");
                }
            }
            TestContext.Out?.WriteLine($"{r.Line()}: {ring} points in the ring unmoved; {cut} of {high} high points cut by over 15%");
            Assert.Greater(cut, high / 4, $"{r.Line()}: valleys");
            Assert.Less(cut, high, $"{r.Line()}: the ridges between them keep their height");
        }
    }

    [Test]
    public void TheSameSeedGrowsTheSameRidgesOnEveryThread()
    {
        foreach (var r in Three())
        {
            var one = Shape(r, true);
            ulong first = Digest(one);
            var together = With(true, () => { var made = new IslandShape(r); return Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => Digest(made)))).Result; });
            foreach (ulong d in together) Assert.AreEqual(first, d, r.Line());
        }
        var other = Three()[1];
        var a = new WornIslands(Shape(other, false));
        other.seed++;
        var b = new WornIslands(Shape(other, false));
        Assert.Greater(a.ridged.Zip(b.ridged, (x, y) => Mathf.Abs(x - y)).Count(d => d > 0.1f), a.ridged.Length / 20, "another seed, other ridges");
    }

    [Test]
    public void TheRidgesOfEveryHeightLieBetweenNothingAndOne()
    {
        foreach (var r in Three())
        {
            var worn = new WornIslands(Shape(r, false));
            Assert.AreEqual(worn.across * worn.across, worn.ridged.Length);
            foreach (float v in worn.ridged) Assert.That(v, Is.InRange(0f, 1f));
            Assert.Greater(worn.ridged.Max(), 0.9f);
        }
    }

    [Test]
    public void WornTheIslandsPassTheirChecks()
    {
        foreach (var r in Three())
        {
            var off = With(false, () => IslandMaker.Fitted(r, out _));
            var on = With(true, () => IslandMaker.Fitted(r, out _));
            Assert.AreEqual(off.recipe.seed, on.recipe.seed, $"{r.Line()}: the same recipe fitted");
            Assert.IsTrue(IslandCheck.Fit(on, out var faults), $"{r.Line()}: {string.Join("; ", faults)}");
        }
    }

    [Test]
    public void TwinsGrowRidgesOnBothTheirPieces()
    {
        var r = Made("pines", Landform.Twins, 40f);
        var off = Shape(r, false);
        var on = Shape(r, true);
        var cut = new int[2];
        float c = Mathf.Cos(-r.turn), s = Mathf.Sin(-r.turn);
        foreach (var p in Over(r))
            if (off.Natural(p) - on.Natural(p) > 2f) cut[p.x * c - p.y * s < 0f ? 0 : 1]++;
        Assert.Greater(cut[0], 50);
        Assert.Greater(cut[1], 50);
    }

    [Test]
    public void AWornIslandIsKeptAndReadBackTheSame()
    {
        var r = Three()[1];
        var on = Shape(r, true);
        ulong before = Digest(on);
        var back = (IslandShape)KeptGraph.Read(KeptGraph.Write(on));
        Assert.AreEqual(before, With(false, () => Digest(back)), "the ridges travel with the island, whatever the switch says when it is read");
    }

    [Test]
    public void LowIslandsOtherLandformsAndACitysLandAreLeftAlone()
    {
        With(true, () =>
        {
            var dome = Three()[1];
            Assert.IsTrue(WornIslands.Wears(dome));
            dome.peak = WornIslands.LeastPeak - 1f;
            Assert.IsFalse(WornIslands.Wears(dome), "low");
            dome = Three()[1];
            dome.form = Landform.Mesa;
            Assert.IsFalse(WornIslands.Wears(dome), "a mesa");
            dome = Three()[1];
            dome.grownRadius = 300f;
            Assert.IsFalse(WornIslands.Wears(dome), "land grown for a city");
            var r = Three()[1];
            Assert.AreEqual(Digest(Shape(r, false)), Digest(new IslandShape(r, false)), "an island asked for plain is plain");
            var city = new IslandShape(r);
            city.LeaveUnworn();
            Assert.AreEqual(Digest(Shape(r, false)), Digest(city), "an island given a city, as IslandMaker.Settle leaves it");
            return 0;
        });
        Assert.IsFalse(With(false, () => WornIslands.Wears(Three()[1])), "off");
    }
}
