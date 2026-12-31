// Many pieces drawn as a few (#1647): each wide square's list holds the triangles of just the pieces shown, pointing at their own corners, is written again only where something changed, and its box holds what is shown and no more.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class JoinedPiecesTests
{
    static readonly int[] Face = { 0, 1, 2 }, Two = { 0, 1, 2, 2, 1, 3 };

    static JoinedPieces Row(out int[] pieces)
    {
        var all = new JoinedPieces(100f);
        pieces = Enumerable.Range(0, 6).Select(k => all.Add(new Vector3(40f * k, k, 0f), new Vector3(40f * k + 10f, k + 1f, 10f), k % 2 == 0 ? 3 : 4, k % 2 == 0 ? Face : Two)).ToArray();
        return all;
    }

    [Test]
    public void ASquareHoldsTheTrianglesOfWhatIsShownOnly()
    {
        var all = Row(out var pieces);
        Assert.AreEqual(3, all.Groups.Count);
        all.Show(pieces[0], true);
        all.Show(pieces[1], true);
        var into = new int[64];
        Assert.AreEqual(9, all.Groups[0].Wanted);
        Assert.AreEqual(9, all.Write(all.Groups[0], into));
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4, 5, 5, 4, 6 }, into.Take(9));
        Assert.AreEqual(50f, all.Groups[0].hi.x);
        all.Show(pieces[0], false);
        Assert.AreEqual(6, all.Write(all.Groups[0], into));
        CollectionAssert.AreEqual(new[] { 3, 4, 5, 5, 4, 6 }, into.Take(6), "a piece's corners stay where they are");
        Assert.AreEqual(40f, all.Groups[0].lo.x, "a box no wider than what is shown");
        all.Show(pieces[1], false);
        Assert.AreEqual(0, all.Write(all.Groups[0], into));
        Assert.AreEqual(0, all.Groups[0].Wanted);
    }

    [Test]
    public void OnlyASquareWithAChangeIsWrittenAgain()
    {
        var all = Row(out var pieces);
        foreach (int k in pieces) all.Show(k, true);
        foreach (var g in all.Groups) all.Write(g, new int[64]);
        foreach (int k in pieces) all.Show(k, true);
        Assert.IsFalse(all.Groups.Any(g => g.stale), "nothing changed");
        all.Show(pieces[5], false);
        Assert.AreEqual(1, all.Groups.Count(g => g.stale));
        Assert.IsTrue(all.Groups[all.GroupOf(pieces[5])].stale);
    }

    [Test]
    public void NoSquareEverAsksForMoreRoomThanItWasGiven()
    {
        var all = Row(out var pieces);
        Assert.IsTrue(all.Groups.All(g => g.Most > 0 && g.Wanted == 0));
        foreach (int k in pieces)
        {
            all.Show(k, true);
            Assert.IsTrue(all.Groups.All(g => g.Wanted <= g.Most));
        }
        Assert.IsTrue(all.Groups.All(g => g.Wanted == g.Most), "with every piece shown the room is full");
    }

    [Test]
    public void OfAPieceOnlyTheTrianglesKeptAreWritten()
    {
        var all = Row(out var pieces);
        var into = new int[64];
        all.Show(pieces[0], true);
        all.Show(pieces[1], true);
        all.Write(all.Groups[0], into);
        all.Keep(pieces[1], new[] { 2u }, 1);
        Assert.IsTrue(all.Groups[0].stale);
        Assert.AreEqual(6, all.Groups[0].Wanted);
        Assert.AreEqual(6, all.Write(all.Groups[0], into));
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 5, 4, 6 }, into.Take(6));
        all.Show(pieces[1], false);
        all.Keep(pieces[1], null, 0);
        Assert.AreEqual(3, all.Groups[0].Wanted);
        all.Show(pieces[1], true);
        Assert.AreEqual(9, all.Groups[0].Wanted, "whole again");
        all.Keep(pieces[1], new[] { 0u }, 0);
        Assert.AreEqual(3, all.Write(all.Groups[0], into), "nothing of it");
    }
}
