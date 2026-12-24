// The boats scratched into the wall by the landing of the ring with one gap (brief 440): of every seed as many old ones, no two alike, none over another, all in a hand's reach and none with more than strokes; most faint and a few fresh; a crew may scratch its own once for a storm it waited out there and not for a breeze; and it stays in the world's save, the same boat at the same place, fainter with the years.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WaitedWallTests
{
    static readonly WaitedMark Ours = new(WaitedMark.Hull.Raft, 9f, 1, true, 2, 3, 5, 0f, 0f, 0f);

    [Test]
    public void OldBoatsNoTwoAlikeNoneOverAnother([Values(1, 440, 77, 90210)] int seed)
    {
        var wall = new WaitedWall(seed);
        Assert.AreEqual(WaitedWall.Old, wall.old.Count);
        for (int a = 0; a < wall.old.Count; a++)
        {
            var m = wall.old[a];
            Assert.That(m.up, Is.GreaterThanOrEqualTo(WaitedWall.Low));
            Assert.LessOrEqual(m.up + m.Tall, WaitedWall.HandsReach + 0.25f, "out of a hand's reach");
            Assert.Less(Mathf.Abs(m.u) + 0.5f * m.Wide, RingShelter.RoomHalf);
            Assert.GreaterOrEqual(m.Strokes().Count, 3);
            for (int b = a + 1; b < wall.old.Count; b++)
            {
                var o = wall.old[b];
                Assert.IsFalse(m.Like(o), $"{a} and {b} are alike");
                Assert.IsFalse(Mathf.Abs(m.u - o.u) < 0.5f * (m.Wide + o.Wide) && m.up < o.up + o.Tall && o.up < m.up + m.Tall, $"{a} lies over {b}");
            }
        }
        Assert.That(wall.old.Count(m => m.Seen > 0.9f), Is.InRange(2, 6));
        Assert.Greater(wall.old.Count(m => m.Seen < 0.65f), WaitedWall.Old / 3);
    }

    [Test]
    public void ACrewMayScratchOnceForAStormItWaitedOut()
    {
        var waits = new WaitedWall.Waits();
        void For(float seconds, bool within, float blows)
        {
            for (float t = 0f; t < seconds; t += 1f) waits.Step(within, blows, 1f);
        }
        For(900f, true, 2f);
        Assert.IsFalse(waits.MayScratch, "for a breeze");
        For(600f, true, 5f);
        Assert.IsFalse(waits.MayScratch, "before it is over");
        For(60f, true, 1.5f);
        Assert.IsTrue(waits.MayScratch);
        Assert.IsTrue(waits.Scratched());
        For(60f, true, 1.5f);
        Assert.IsFalse(waits.Scratched(), "twice for one storm");
        For(600f, true, 5f);
        For(10f, false, 5f);
        For(60f, true, 1f);
        Assert.IsFalse(waits.MayScratch, "sailed out into it");
    }

    [Test]
    public void ItsBoatStaysInTheWorldsSaveAndFadesWithTheYears()
    {
        var wall = new WaitedWall(440);
        Assert.AreEqual("", wall.Saved);
        var mark = wall.Scratch(Ours, 12.5);
        Assert.IsNotNull(mark);
        Assert.IsNotNull(wall.Scratch(new WaitedMark(WaitedMark.Hull.Ship, 28f, 2, false, 4, 0, 6, 0f, 0f, 0f), 80.0));
        string kept = wall.Saved;
        var again = new WaitedWall(440);
        Assert.IsTrue(again.Load(kept, 80.0));
        Assert.AreEqual(2, again.own.Count);
        Assert.IsTrue(again.own[0].Like(mark.Value));
        Assert.AreEqual(mark.Value.u, again.own[0].u, 0.001f);
        Assert.AreEqual(mark.Value.Strokes().Count, again.own[0].Strokes().Count);
        Assert.AreEqual(wall.Saved, again.Saved);
        var later = new WaitedWall(440);
        later.Load(kept, 12.5 + 30.0 * WaitedWall.DaysAYear);
        Assert.Less(later.own[0].Seen, 0.7f);
        Assert.IsTrue(again.Load("", 0.0));
        Assert.AreEqual(0, again.own.Count);
        Assert.IsFalse(again.Load("something else", 0.0));
    }

    [Test]
    public void TheWallHoldsAsManyAsItIsSaidTo()
    {
        var wall = new WaitedWall(77);
        int laid = Enumerable.Range(0, 40).Count(k => wall.Scratch(new WaitedMark(WaitedMark.Hull.Raft, 6f + 0.2f * k, 1, true, 1 + k % 4, k % 5, k, 0f, 0f, 0f), k) != null);
        TestContext.Out?.WriteLine($"{laid} of our own beside {wall.old.Count} old ones");
        Assert.Greater(laid, 7);
        Assert.LessOrEqual(laid, WaitedWall.MostOwn);
    }
}
