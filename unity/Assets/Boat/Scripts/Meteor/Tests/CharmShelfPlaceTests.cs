using NUnit.Framework;
using UnityEngine;

// The charm boards where the game lays them (X22, CharmHands): the cabin's inside the ship's cabin, within her hull's sides at every height it stands, clear of the beds and under the fore deck; the home one on the home island's ground, above the sea, its board below a walker's eyes.
public class CharmShelfPlaceTests
{
    [Test]
    public void TheCabinShelfFitsInTheCabinClearOfTheBeds()
    {
        var (foot, front) = CharmShelfPlan.Cabin(ShipPlan.MainDeck, ShipPlan.CabinEnd - ShipPlan.Wall);
        var cabin = ShipPlan.Cabin;
        float half = CharmShelfPlan.Long * 0.5f, aft = foot.z - CharmShelfPlan.PegOut - CharmShelfPlan.StoneSize, fore = foot.z + CharmShelfPlan.Deep;
        Assert.That(front, Is.EqualTo(Vector3.back));
        Assert.That(aft, Is.GreaterThan(cabin.aft));
        Assert.That(fore, Is.LessThan(cabin.fore - ShipPlan.Wall));
        Assert.That(foot.y + CharmShelfPlan.BoardHigh + 0.06f, Is.LessThan(cabin.ceiling));
        foreach (float z in new[] { aft, fore })
            foreach (float y in new[] { 0.05f, CharmShelfPlan.BoardHigh })
                Assert.That(Mathf.Abs(foot.x) + half, Is.LessThan(ShipPlan.Inside(z, foot.y + y)), $"within her sides at {z:0.00} m along, {y:0.00} m up");
        foreach (var bed in ShipPlan.Beds)
            Assert.That(aft > bed.zMax || fore < bed.zMin || foot.x + half < bed.xMin || foot.x - half > bed.xMax, Is.True, "clear of the beds");
    }

    [Test]
    public void TheHomeShelfStandsOnTheHomeIslandsGround()
    {
        var plan = IslandPlan.Home(1);
        var (foot, _) = CharmShelfPlan.Home(plan.dockFrom, plan.villageWay, 2.4f, plan.Height);
        Assert.That(plan.Height(new Vector2(foot.x, foot.z)), Is.GreaterThan(0.2f), "on the ground, above the sea");
        Assert.That(CharmShelfPlan.PegHigh, Is.LessThan(ShipPlan.Eye - 0.3f), "its pegs below the eyes");
        Assert.That(CharmShelfPlan.SymbolHigh, Is.LessThan(ShipPlan.Eye + 0.2f), "its symbols about the eyes' height");
    }
}
