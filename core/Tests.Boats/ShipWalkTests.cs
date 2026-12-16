using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The ship's levels walked (B261, ShipWalk): from the rowers' place on the lower deck up the hatch, aft up a stair to the wheel, forward up a stair to the fore deck and into the cabin, every step on a deck or a stair; the rails, bulkheads and masts hold a walker back.
public class ShipWalkTests
{
    const float Pace = 0.05f;

    static Vector3 WalkTo(Vector3 from, Vector3 to, List<string> said, string leg)
    {
        var at = from;
        for (int i = 0; i < 4000; i++)
        {
            var flat = new Vector3(to.x - at.x, 0f, to.z - at.z);
            if (flat.magnitude < 0.1f) break;
            var next = ShipWalk.Step(at, at + flat.normalized * Mathf.Min(Pace, flat.magnitude));
            Assert.IsTrue(ShipWalk.SurfaceAt(next, out float y) && Mathf.Abs(y - next.y) < 1e-4f, $"{leg}: on a deck or stair at ({next.x:0.00}, {next.y:0.00}, {next.z:0.00})");
            Assert.IsFalse(ShipWalk.Blocked(next, out var w) && ShipWalk.Blocked(at, out _) == false, $"{leg}: walked into {w.name}");
            at = next;
        }
        said.Add($"{leg}: ({at.x:0.00}, {at.y:0.00}, {at.z:0.00}) for ({to.x:0.00}, {to.y:0.00}, {to.z:0.00})");
        Assert.That(new Vector2(at.x - to.x, at.z - to.z).magnitude, Is.LessThan(0.15f), $"{leg} reached");
        Assert.That(at.y, Is.EqualTo(to.y).Within(0.01f), $"{leg} at the height meant");
        return at;
    }

    [Test]
    public void EveryLevelIsWalkedFromTheLowerDeckToTheWheelTheForeDeckAndTheCabin()
    {
        var said = new List<string>();
        var h = ShipPlan.Hatch;
        var aftStair = ShipPlan.Stairs[1];
        foreach (var s in ShipPlan.Stairs) if (s.above == ShipPlan.WheelDeckRoom && s.foot.x > 0f) aftStair = s;
        var foreStair = ShipPlan.Stairs[1];
        foreach (var s in ShipPlan.Stairs) if (s.above == ShipPlan.ForeDeckRoom && s.foot.x > 0f) foreStair = s;
        var cabinDoor = ShipPlan.Doors[1];
        float main = ShipPlan.MainDeck, lower = ShipPlan.LowerDeck;
        var at = ShipPlan.RowingPlaces[0];
        Assert.IsTrue(ShipWalk.SurfaceAt(at, out _), "the rowers' place is on the lower deck");
        at = WalkTo(at, new Vector3(1.2f, lower, at.z), said, "beside the main mast");
        at = WalkTo(at, new Vector3(0f, lower, h.foot.z + 0.3f), said, "to the hatch's foot");
        at = WalkTo(at, new Vector3(0f, main, h.head.z - 0.4f), said, "up the hatch");
        at = WalkTo(at, new Vector3(aftStair.foot.x, main, aftStair.foot.z + 0.3f), said, "to the wheel deck's stair");
        at = WalkTo(at, new Vector3(aftStair.head.x, ShipPlan.WheelDeck, aftStair.head.z - 0.5f), said, "up to the wheel deck");
        at = WalkTo(at, ShipPlan.Helm, said, "to the wheel");
        at = WalkTo(at, new Vector3(aftStair.head.x, ShipPlan.WheelDeck, aftStair.head.z - 0.3f), said, "back to the stair");
        at = WalkTo(at, new Vector3(aftStair.foot.x, main, aftStair.foot.z + 0.4f), said, "down to the main deck");
        at = WalkTo(at, new Vector3(foreStair.foot.x, main, foreStair.foot.z - 0.3f), said, "forward past the masts");
        at = WalkTo(at, new Vector3(foreStair.head.x, ShipPlan.ForeDeck, foreStair.head.z + 0.5f), said, "up to the fore deck");
        at = WalkTo(at, new Vector3(0f, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd - 0.8f), said, "to the bow");
        at = WalkTo(at, new Vector3(foreStair.head.x, ShipPlan.ForeDeck, foreStair.head.z + 0.3f), said, "back to the stair");
        at = WalkTo(at, new Vector3(foreStair.foot.x, main, foreStair.foot.z - 0.4f), said, "down to the main deck");
        at = WalkTo(at, new Vector3(cabinDoor.x, main, cabinDoor.z - 0.6f), said, "to the cabin's door");
        at = WalkTo(at, new Vector3(cabinDoor.x, main, cabinDoor.z + 1.2f), said, "into the cabin");
        foreach (var l in said) TestContext.Out?.WriteLine(l);
    }

    [Test]
    public void TheRailsBulkheadsAndMastsHoldAWalkerBack()
    {
        var mast = ShipPlan.MainMast;
        var before = new Vector3(0f, ShipPlan.MainDeck, mast.z - 1.5f);
        var at = before;
        for (int i = 0; i < 200; i++) at = ShipWalk.Step(at, at + Vector3.forward * Pace);
        Assert.That(at.z, Is.LessThan(mast.z - mast.diameter * 0.5f - ShipWalk.Radius + 0.05f), "the mast held the walker");
        var side = new Vector3(0f, ShipPlan.MainDeck, 2.5f);
        for (int i = 0; i < 400; i++) side = ShipWalk.Step(side, side + Vector3.right * Pace);
        Assert.That(side.x, Is.LessThan(ShipParts.Half(2.5f)), "the rail held the walker aboard");
        Assert.That(side.y, Is.EqualTo(ShipPlan.MainDeck).Within(1e-4f), "still on the main deck");
        var cabin = new Vector3(1.5f, ShipPlan.MainDeck, ShipPlan.Forecastle - 0.6f);
        for (int i = 0; i < 200; i++) cabin = ShipWalk.Step(cabin, cabin + Vector3.forward * Pace);
        Assert.That(cabin.z, Is.LessThan(ShipPlan.Forecastle), "the cabin's wall beside its door held the walker");
        var edge = new Vector3(0.9f, ShipPlan.MainDeck, ShipPlan.HatchAft + 0.6f);
        for (int i = 0; i < 100; i++) edge = ShipWalk.Step(edge, edge + Vector3.left * Pace);
        Assert.That(edge.y, Is.EqualTo(ShipPlan.MainDeck).Within(1e-4f), "never down the hatch's side");
        TestContext.Out?.WriteLine($"held: at the mast z {at.z:0.00}, at the rail x {side.x:0.00}, at the cabin z {cabin.z:0.00}, at the hatch x {edge.x:0.00}");
    }

    [Test]
    public void ABattenedHatchStopsABodyOnTheStairAndOpenedTheWayIsClear()
    {
        var h = ShipPlan.Hatch;
        float main = ShipPlan.MainDeck, lower = ShipPlan.LowerDeck;
        var at = new Vector3(0f, lower, h.foot.z + 0.3f);
        var top = new Vector3(0f, main, h.head.z - 0.4f);
        for (int i = 0; i < 400; i++) at = ShipWalk.Step(at, at + (top - at).normalized * Pace, hatchShut: true);
        Assert.That(at.y + ShipWalk.Head, Is.LessThanOrEqualTo(main + Pace), $"stopped under the cover at ({at.x:0.00}, {at.y:0.00}, {at.z:0.00})");
        Assert.That(at.y, Is.GreaterThan(lower + 0.05f), "climbed the stair until the head met the cover");
        var down = at;
        for (int i = 0; i < 400; i++) down = ShipWalk.Step(down, down + (new Vector3(0f, lower, h.foot.z + 0.6f) - down).normalized * Pace, hatchShut: true);
        Assert.That(down.y, Is.EqualTo(lower).Within(0.01f), "back down the stair under the cover");
        var open = new Vector3(0f, lower, h.foot.z + 0.3f);
        for (int i = 0; i < 400; i++) open = ShipWalk.Step(open, open + (top - open).normalized * Pace);
        Assert.That(open.y, Is.EqualTo(main).Within(0.01f), "the hatch open, the way up is clear");
    }
}
