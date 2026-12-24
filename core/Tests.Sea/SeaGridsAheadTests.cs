// The sea's grid for a new height is made on a worker (#1647, SeaGridsAhead): the first is there at once, the next is waited for with no frame held, it is the one asked for last, and it is the same to the bit.
using System.Threading;
using NUnit.Framework;

public class SeaGridsAheadTests
{
    static SeaGridsAhead.Grid Made(float reach, float height) => SeaGridsAhead.Of(0.5f, 48f, reach, 1.07f, height);

    static SeaGridsAhead.Grid Waited(SeaGridsAhead ahead, float reach, float height)
    {
        for (int looks = 0; looks < 20000; looks++)
        {
            if (ahead.Ready(reach, height, false, out var grid)) return grid;
            Thread.Sleep(1);
        }
        return null;
    }

    [Test]
    public void TheFirstIsThereAtOnceAndTheNextIsAWorkers()
    {
        int here = Thread.CurrentThread.ManagedThreadId, madeOn = 0;
        var ahead = new SeaGridsAhead((reach, height) =>
        {
            madeOn = Thread.CurrentThread.ManagedThreadId;
            return Made(reach, height);
        });
        Assert.That(ahead.Ready(20000f, 256f, true, out var first), Is.True);
        Assert.That(madeOn, Is.EqualTo(here));
        Assert.That(ahead.Ready(20000f, 128f, false, out var none), Is.False);
        Assert.That(none, Is.Null);
        var next = Waited(ahead, 20000f, 128f);
        Assert.That(madeOn, Is.Not.EqualTo(here));
        Assert.That(next.positions, Is.EqualTo(Made(20000f, 128f).positions));
        Assert.That(next.triangles, Is.EqualTo(Made(20000f, 128f).triangles));
        Assert.That(first.positions.Length, Is.Not.EqualTo(next.positions.Length));
    }

    [Test]
    public void OneAskedForLaterIsTheOneHandedOver()
    {
        var ahead = new SeaGridsAhead(Made);
        ahead.Ready(20000f, 64f, false, out _);
        var last = Waited(ahead, 20000f, 256f);
        Assert.That(last.positions.Length, Is.EqualTo(Made(20000f, 256f).positions.Length));
    }
}
