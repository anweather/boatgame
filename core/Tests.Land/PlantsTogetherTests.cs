using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

// Many kinds of plants in one call (PlantsTogether): no list of places lies over another, one that grows is moved and said to be, each look's orders lie together with their own kind's numbers, and nothing is handed over again while nothing changed.
public class PlantsTogetherTests
{
    static void Asked(PlantsTogether rule, params (PlantsTogether.Row row, int count)[] rows)
    {
        rule.Begin();
        foreach (var (row, count) in rows) rule.Ask(row, count);
    }

    static void Apart(PlantsTogether rule, params PlantsTogether.Row[] rows)
    {
        var lie = rows.OrderBy(r => r.From).ToArray();
        for (int k = 0; k < lie.Length; k++) Assert.That(lie[k].From + lie[k].count, Is.LessThanOrEqualTo(k + 1 < lie.Length ? lie[k + 1].From : rule.Places));
    }

    [Test]
    public void ListsLieApartAndOnlyTheOnesThatOutgrowTheirRoomAreMoved()
    {
        var rule = new PlantsTogether();
        PlantsTogether.Row a = rule.NewRow(), b = rule.NewRow();
        Asked(rule, (a, 20), (b, 100));
        Assert.That(rule.Lay(), Is.True, "the first time the buffer is made");
        Assert.That(a.moved && b.moved, Is.True);
        Apart(rule, a, b);
        Asked(rule, (a, 30), (b, 129));
        Assert.That(rule.Lay(), Is.False, "there is room");
        Assert.That((a.moved, b.moved), Is.EqualTo((false, true)));
        Apart(rule, a, b);
    }

    [Test]
    public void ABufferMadeAnewMovesEveryListAlsoOneNotAskedForThen()
    {
        var rule = new PlantsTogether();
        PlantsTogether.Row a = rule.NewRow(), b = rule.NewRow(), c = rule.NewRow();
        Asked(rule, (a, 20), (b, 100));
        rule.Lay();
        Asked(rule, (a, 20), (c, 5000));
        Assert.That(rule.Lay(), Is.True);
        Assert.That(a.moved && c.moved, Is.True);
        Apart(rule, a, c);
        Asked(rule, (a, 20), (b, 100), (c, 5000));
        Assert.That(rule.Lay(), Is.False);
        Assert.That((a.moved, b.moved, c.moved), Is.EqualTo((false, true, false)));
        Apart(rule, a, b, c);
    }

    static PlantsTogether.Part Part(PlantsTogether.Row row, int look, int start, float barked) => new() { look = look, indices = 6, start = start, corner = start * 2, row = row, numbers = new PlantsTogether.Numbers { barked = barked } };

    [Test]
    public void EachLooksOrdersLieTogetherAndKeepTheirKindsNumbers()
    {
        var rule = new PlantsTogether();
        PlantsTogether.Row a = rule.NewRow(), b = rule.NewRow();
        Asked(rule, (a, 20), (b, 100));
        rule.Lay();
        rule.Add(Part(a, 0, 1, 11f));
        rule.Add(Part(a, 1, 2, 12f));
        rule.Add(Part(b, 0, 3, 13f));
        rule.Close(2);
        Assert.That(rule.Calls.Select(c => (c.look, c.from, c.count, c.triangles)), Is.EqualTo(new[] { (0, 0, 2, 240L), (1, 2, 1, 40L) }));
        Assert.That(rule.Orders.Take(3).Select(o => (o.start, o.corner, o.plants, o.first)), Is.EqualTo(new[] { (1, 2, 20, 0), (3, 6, 100, 0), (2, 4, 20, 0) }));
        Assert.That(rule.Kinds.Take(3).Select(n => (n.barked, n.from)), Is.EqualTo(new[] { (11f, a.From), (13f, b.From), (12f, a.From) }));
    }

    [Test]
    public void AFrameLikeTheLastIsNotHandedOverAgain()
    {
        var rule = new PlantsTogether();
        var a = rule.NewRow();
        bool Frame(int count, float barked)
        {
            Asked(rule, (a, count));
            rule.Lay();
            rule.Add(Part(a, 0, 1, barked));
            return rule.Close(1);
        }
        Assert.That(Frame(20, 1f), Is.True);
        Assert.That(Frame(20, 1f), Is.False);
        Assert.That(Frame(21, 1f), Is.True);
        Assert.That(Frame(21, 2f), Is.True);
        Assert.That(Frame(21, 2f), Is.False);
    }

    [Test]
    public void TheRowsAreAsLongAsTheCardReadsThem()
    {
        Assert.That(Marshal.SizeOf<PlantsTogether.Order>(), Is.EqualTo(PlantsTogether.Order.Bytes));
        Assert.That(Marshal.SizeOf<PlantsTogether.Numbers>(), Is.EqualTo(PlantsTogether.Numbers.Bytes));
        Assert.That(Marshal.SizeOf<Matrix4x4>(), Is.EqualTo(64));
    }
}
