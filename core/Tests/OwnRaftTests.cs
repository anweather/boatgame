// A raft of one's own (B182, OwnRaftPlan): laid beside a player on deep enough water, or at the nearest such water off the shore they stand on, never on the sand; and each owner keeps their own raft, a second asking gets the same one, none is given twice.
using NUnit.Framework;
using UnityEngine;

public class OwnRaftTests
{
    const float Level = 0f;

    static float Beach(Vector2 p) => 2f - 0.1f * p.x;

    [Test]
    public void OnTheSeaItLiesBesideYou()
    {
        Assert.IsTrue(OwnRaftPlan.Where(new Vector2(100f, 0f), new Vector2(0f, 1f), Beach, Level, out var at));
        Assert.AreEqual(OwnRaftPlan.Beside, (at - new Vector2(100f, 0f)).magnitude, 1e-3f);
        Assert.IsTrue(OwnRaftPlan.Afloat(at, Beach, Level));
    }

    [Test]
    public void AshoreItLiesAtTheNearestWaterDeepEnough()
    {
        var feet = new Vector2(-10f, 0f);
        Assert.IsTrue(OwnRaftPlan.Where(feet, new Vector2(0f, 1f), Beach, Level, out var at));
        Assert.IsTrue(OwnRaftPlan.Afloat(at, Beach, Level));
        Assert.That(Beach(at), Is.LessThanOrEqualTo(Level - OwnRaftPlan.Deep));
        Assert.That(at.x, Is.InRange(32f, 34f), "the nearest water 1.2 m deep is 12 m past the shore line at 20 m");
        Assert.That((at - feet).magnitude, Is.LessThan(44.1f));
        TestContext.Out?.WriteLine($"ashore at ({feet.x}, {feet.y}): laid at ({at.x:0.0}, {at.y:0.0}), {(at - feet).magnitude:0.0} m off, the ground {Beach(at):0.00} m");
    }

    [Test]
    public void FarInlandThereIsNone()
    {
        Assert.IsFalse(OwnRaftPlan.Where(new Vector2(-1000f, 0f), new Vector2(0f, 1f), Beach, Level, out _));
    }

    [Test]
    public void EachKeepsTheirOwn()
    {
        var book = new OwnRaftBook(3);
        Assert.AreEqual(0, book.Take("host"));
        Assert.AreEqual(1, book.Take("client 1"));
        Assert.AreEqual(0, book.Take("host"), "asked again, the same raft");
        Assert.AreEqual(2, book.Take("client 2"));
        Assert.AreEqual(-1, book.Take("client 3"), "none left");
        Assert.AreEqual(1, book.Of("client 1"));
        Assert.AreEqual(-1, book.Take(""));
        book.Set(1, null);
        Assert.AreEqual(1, book.Take("client 3"));
        book.Clear();
        Assert.AreEqual(-1, book.Of("host"));
    }
}
