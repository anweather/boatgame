// What a big island is handed over by (#1727), as plain sums: things made ahead come in their order, each once, and never more than a few at a time are made and not taken; and a grid whose cells are nearly all alike reads as the array it was made from.
using System.Linq;
using System.Threading;
using NUnit.Framework;

public class MadeAheadTests
{
    [Test]
    public void TheyComeInOrderAndOnlyAFewAhead()
    {
        int made = 0, taken = 0, most = 0;
        var ahead = new MadeAhead<int>(50, 4, k =>
        {
            int waiting = Interlocked.Increment(ref made) - Volatile.Read(ref taken);
            lock (this) most = System.Math.Max(most, waiting);
            return k * k;
        });
        for (int k = 0; k < 50; k++)
        {
            Assert.IsFalse(ahead.Done);
            Assert.IsTrue(SpinWait.SpinUntil(() => ahead.Ready, 5000));
            Assert.AreEqual(k * k, ahead.Take());
            Interlocked.Increment(ref taken);
        }
        Assert.IsTrue(ahead.Done);
        Assert.IsFalse(ahead.Ready);
        Assert.AreEqual(50, made);
        Assert.LessOrEqual(most, 5);
    }

    [TestCase(0f)]
    [TestCase(-1000f)]
    public void ARareGridReadsAsItsArray(float quiet)
    {
        var all = Enumerable.Range(0, 1003).Select(k => k % 211 < 5 || k > 995 ? k * 0.5f : quiet).ToArray();
        var rare = new RareGrid(all, quiet);
        for (int k = 0; k < all.Length; k++) Assert.AreEqual(all[k], rare[k], $"cell {k}");
        Assert.AreEqual(quiet, new RareGrid(300, quiet)[299]);
    }
}
