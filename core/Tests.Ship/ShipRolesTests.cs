// The ship's parts by role (C179): her furniture, ceiling and lower deck are inside, her masts and yards rigging, her wheel and oars gear, her planking hull; every role has parts.
using NUnit.Framework;

public class ShipRolesTests
{
    [Test]
    public void HerInsideIsInsideAndEveryRoleHasParts()
    {
        var counts = new int[4];
        foreach (var p in ShipParts.All)
        {
            var g = PartRoles.Of(p);
            counts[(int)g]++;
            if (p.kind is ShipParts.Kind.Ceiling or ShipParts.Kind.BedFrame or ShipParts.Kind.Chest) Assert.That(g, Is.EqualTo(BoatWorkbenchPlan.PartGroup.Inside));
            if (p.kind is ShipParts.Kind.Mast or ShipParts.Kind.Yard) Assert.That(g, Is.EqualTo(BoatWorkbenchPlan.PartGroup.Rigging));
            if (p.kind is ShipParts.Kind.Wheel or ShipParts.Kind.Oar) Assert.That(g, Is.EqualTo(BoatWorkbenchPlan.PartGroup.Gear));
            if (p.kind == ShipParts.Kind.Keel) Assert.That(g, Is.EqualTo(BoatWorkbenchPlan.PartGroup.Hull));
        }
        foreach (int n in counts) Assert.That(n, Is.GreaterThan(0));
    }
}
