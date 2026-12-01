// The charm board's plan (X22, CharmShelfPlan): a peg for each kind of charm (the meteor and three to come), its charm on it and its symbol above, all on the board and apart, each symbol plain painted shapes inside its square; the home shelf a step off the village's dock's path, its front to the path, its foot on the ground and never under the sea; the cabin's against the fore wall, its front aft; a charm let go fades after its time on a deck or the ground and sinks over the water.
using System;
using NUnit.Framework;
using UnityEngine;

public class CharmShelfTests
{
    [Test]
    public void TheBoardHasAPegForTheMeteorAndTheThreeToCome()
    {
        Assert.That(CharmShelfPlan.Kinds, Is.EqualTo(new[] { "meteor", "wave", "lightning", "iceberg" }));
        for (int i = 0; i < CharmShelfPlan.Kinds.Length; i++)
        {
            var peg = CharmShelfPlan.Peg(i);
            var stone = CharmShelfPlan.Slot(i);
            var symbol = CharmShelfPlan.SymbolAt(i);
            Assert.That(Math.Abs(peg.x) + CharmShelfPlan.SymbolSize * 0.5f, Is.LessThanOrEqualTo(CharmShelfPlan.Long * 0.5f), $"peg {i} and its symbol on the board");
            Assert.That(peg.y, Is.InRange(CharmShelfPlan.BoardLow, CharmShelfPlan.BoardHigh), $"peg {i} out of the board");
            Assert.That(stone.y - CharmShelfPlan.StoneSize * 0.4f, Is.GreaterThanOrEqualTo(peg.y), $"charm {i} sits on its peg");
            Assert.That(stone.z, Is.InRange(peg.z, 0f), $"charm {i} along its peg");
            Assert.That(symbol.x, Is.EqualTo(peg.x), $"symbol {i} over its peg");
            Assert.That(symbol.y - CharmShelfPlan.SymbolSize * 0.5f, Is.GreaterThan(stone.y + CharmShelfPlan.StoneSize * 0.5f), $"symbol {i} above its charm");
            Assert.That(symbol.y + CharmShelfPlan.SymbolSize * 0.5f, Is.LessThanOrEqualTo(CharmShelfPlan.BoardHigh), $"symbol {i} on the board");
            if (i > 0) Assert.That(peg.x - CharmShelfPlan.Peg(i - 1).x, Is.GreaterThan(CharmShelfPlan.SymbolSize + 0.04f), $"symbol {i} apart from the last");
        }
    }

    [Test]
    public void EverySymbolIsPaintedShapesInsideItsSquare()
    {
        foreach (var kind in CharmShelfPlan.Kinds)
        {
            var marks = CharmShelfPlan.Symbol(kind);
            Assert.That(marks.Count, Is.GreaterThanOrEqualTo(3), kind);
            foreach (var m in marks)
            {
                Assert.That(m.Reach, Is.LessThanOrEqualTo(0.55f), $"{kind}: a mark inside its square");
                Assert.That(m.thick * CharmShelfPlan.SymbolSize, Is.GreaterThanOrEqualTo(0.018f), $"{kind}: a mark thick enough to read from a few metres");
            }
        }
        Assert.That(CharmShelfPlan.Symbol("no such charm"), Is.Empty);
    }

    [Test]
    public void TheHomeShelfStandsBesideTheDocksPathFacingIt()
    {
        var dockFrom = new Vector2(10f, 20f);
        var toSea = new Vector2(0f, 1f);
        var (foot, front) = CharmShelfPlan.Home(dockFrom, toSea, 2.4f, _ => 1.3f);
        var off = new Vector2(foot.x - dockFrom.x, foot.z - dockFrom.y);
        float along = Vector2.Dot(off, toSea), aside = Math.Abs(off.x);
        Assert.That(along, Is.EqualTo(-CharmShelfPlan.FromTheDockAlong).Within(1e-4f), "a step landward of the dock's foot");
        Assert.That(aside - CharmShelfPlan.Deep * 0.5f, Is.GreaterThan(2.4f * 0.5f + 1f), "clear of the dock's width and a walker beside it");
        Assert.That(foot.y, Is.EqualTo(1.3f).Within(1e-4f));
        var toPath = new Vector3(dockFrom.x - foot.x, 0f, 0f).normalized;
        Assert.That(Vector3.Dot(front, toPath), Is.GreaterThan(0.99f), "its front to the path");
    }

    [Test]
    public void TheHomeShelfStandsOnItsLowerEndAndNeverUnderTheSea()
    {
        var (foot, _) = CharmShelfPlan.Home(Vector2.zero, new Vector2(1f, 0f), 2.4f, p => 0.5f + p.x * 0.1f);
        Assert.That(foot.y, Is.EqualTo(0.5f + (foot.x - CharmShelfPlan.Long * 0.5f) * 0.1f).Within(1e-4f));
        var (wet, _) = CharmShelfPlan.Home(Vector2.zero, new Vector2(1f, 0f), 2.4f, _ => -0.4f);
        Assert.That(wet.y, Is.EqualTo(CharmShelfPlan.LeastHigh));
    }

    [Test]
    public void TheCabinShelfStandsAgainstTheForeWallFacingAft()
    {
        var (foot, front) = CharmShelfPlan.Cabin(-0.6f, 12.35f);
        Assert.That(foot.y, Is.EqualTo(-0.6f));
        Assert.That(foot.x, Is.EqualTo(0f));
        Assert.That(foot.z + CharmShelfPlan.Deep * 0.5f, Is.LessThan(12.35f), "in front of the wall");
        Assert.That(foot.z + CharmShelfPlan.Deep * 0.5f, Is.GreaterThan(12.35f - 0.3f), "against it");
        Assert.That(front.z, Is.EqualTo(-1f));
    }

    [Test]
    public void ACharmLetGoFadesAfterItsTimeAndOneOverTheWaterSinks()
    {
        Assert.That(CharmShelfPlan.Shown(0f), Is.EqualTo(1f));
        Assert.That(CharmShelfPlan.Shown(CharmShelfPlan.LaidLasts - CharmShelfPlan.FadesOver), Is.EqualTo(1f));
        Assert.That(CharmShelfPlan.Shown(CharmShelfPlan.LaidLasts - CharmShelfPlan.FadesOver * 0.5f), Is.EqualTo(0.5f).Within(1e-4f));
        Assert.That(CharmShelfPlan.Shown(CharmShelfPlan.LaidLasts), Is.EqualTo(0f));
        Assert.That(CharmShelfPlan.Sunk(0f), Is.EqualTo(0f));
        Assert.That(CharmShelfPlan.Sunk(CharmShelfPlan.SinksFor), Is.EqualTo(CharmShelfPlan.SinksTo));
        Assert.That(CharmShelfPlan.Sunk(CharmShelfPlan.SinksFor * 4f), Is.EqualTo(CharmShelfPlan.SinksTo));
    }
}
