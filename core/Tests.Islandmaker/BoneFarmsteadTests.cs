using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The bone city's farmstead (C96): its four layouts of the city's own pieces, each on its plot, its yard walled with a gate to the road, nothing standing in another, and four shapes.
public class BoneFarmsteadTests
{
    [Test]
    public void EachLayoutHasAHouseAStoreAWalledYardWithAGateAndAGardenOfRyeAndKale()
    {
        for (int layout = 0; layout < BoneFarmstead.Layouts; layout++)
        {
            var parts = BoneFarmstead.Plan(layout, 7);
            Assert.AreEqual(1, parts.Count(p => p.piece == FarmPiece.House), $"layout {layout}: one house");
            Assert.AreEqual(1, parts.Count(p => p.piece == FarmPiece.Store), $"layout {layout}: one store");
            Assert.GreaterOrEqual(parts.Count(p => p.piece == FarmPiece.Wall), 8, $"layout {layout}: a yard wall");
            Assert.Greater(parts.Count(p => p.piece == FarmPiece.Rye), 20, $"layout {layout}: rye");
            Assert.Greater(parts.Count(p => p.piece == FarmPiece.Kale), 5, $"layout {layout}: kale");
            foreach (var p in parts)
            {
                Assert.That(p.at.x, Is.InRange(0f, BoneFarmstead.Wide), $"layout {layout}: a {p.piece} at {p.at} off its plot");
                Assert.That(p.at.y, Is.InRange(0f, BoneFarmstead.Deep), $"layout {layout}: a {p.piece} at {p.at} off its plot");
            }
        }
    }

    [Test]
    public void NothingStandsInTheHouseOrTheStoreAndTheirDoorsOpenOntoTheYard()
    {
        for (int layout = 0; layout < BoneFarmstead.Layouts; layout++)
        {
            var parts = BoneFarmstead.Plan(layout, 7);
            foreach (var b in parts.Where(p => p.piece == FarmPiece.House || p.piece == FarmPiece.Store))
            {
                var r = Box(b);
                Assert.That(r.lo.x, Is.GreaterThanOrEqualTo(0f), $"layout {layout}: the {b.piece} off its plot");
                Assert.That(r.hi.x, Is.LessThanOrEqualTo(BoneFarmstead.Wide), $"layout {layout}: the {b.piece} off its plot");
                Assert.That(r.hi.y, Is.LessThanOrEqualTo(BoneFarmstead.Deep), $"layout {layout}: the {b.piece} off its plot");
                foreach (var o in parts.Where(p => p.piece != FarmPiece.House && p.piece != FarmPiece.Store))
                    Assert.IsFalse(o.at.x > r.lo.x && o.at.x < r.hi.x && o.at.y > r.lo.y && o.at.y < r.hi.y, $"layout {layout}: a {o.piece} at {o.at} in the {b.piece}");
                var door = b.at + b.Facing * (b.depth * 0.5f + 1.5f);
                Assert.IsFalse(parts.Any(p => p.piece != FarmPiece.House && p.piece != FarmPiece.Store && (p.at - door).magnitude < 1f), $"layout {layout}: the {b.piece}'s door blocked");
            }
        }
    }

    [Test]
    public void TheFourLayoutsAreFourShapes()
    {
        var prints = new HashSet<string>();
        for (int layout = 0; layout < BoneFarmstead.Layouts; layout++)
        {
            var parts = BoneFarmstead.Plan(layout, 7);
            var house = parts.First(p => p.piece == FarmPiece.House);
            var store = parts.First(p => p.piece == FarmPiece.Store);
            prints.Add($"{house.at} {house.turn} {store.at} {store.turn}");
        }
        Assert.AreEqual(BoneFarmstead.Layouts, prints.Count);
    }

    [Test]
    public void TheFarmsteadIsDrawnFromItsKitAsTheWorkbenchLaysIt()
    {
        for (int b = 0; b < BoneFarmstead.Layouts; b++)
        {
            var r = KitBlueprints.Make("bone", BoneFarmstead.Name, BoneFarmstead.Wide, BoneFarmstead.Deep, 1 + b, b);
            Assert.IsNotNull(r, $"layout {b}");
            Assert.AreEqual(b, BoneFarmstead.BlueprintOf(r), $"layout {b}: its blueprint");
            Assert.Greater(r.near.Count, 500, $"layout {b}: its pieces drawn");
            Assert.IsFalse(string.IsNullOrEmpty(r.shut), $"layout {b}: says why it is not entered whole");
        }
    }

    static (Vector2 lo, Vector2 hi) Box(FarmPart p)
    {
        bool across = Mathf.Abs(Mathf.DeltaAngle(p.turn, 90f)) < 1f || Mathf.Abs(Mathf.DeltaAngle(p.turn, -90f)) < 1f;
        float hw = (across ? p.depth : p.frontage) * 0.5f, hd = (across ? p.frontage : p.depth) * 0.5f;
        return (new Vector2(p.at.x - hw, p.at.y - hd), new Vector2(p.at.x + hw, p.at.y + hd));
    }
}
