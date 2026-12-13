// The ship's parts by their role (C179, the boat workbench's groups, BoatWorkbenchPlan.PartGroup): what each of ShipParts.All is for, her hull, her rigging, her gear or her inside below and in her rooms, so the workbench draws them apart (ShipLook.byRole) and counts her inside as inside, not hull.
public static class PartRoles
{
    static readonly string[] InsideOwners = { "lower deck", "cabin", "stern room", "hull's ceiling", "hull's frames", "mess table", "a bed", "a stool", "a sea chest", "a cask", "a water cask", "a sack", "a rolled hammock", "a bench", "a lantern" };
    static readonly string[] RiggingOwners = { "mast", "crow's nest", "rope ladder", "pole over the bow", "halyard" };

    public static BoatWorkbenchPlan.PartGroup Of(ShipParts.Part p)
    {
        switch (p.kind)
        {
            case ShipParts.Kind.BedFrame or ShipParts.Kind.Mattress or ShipParts.Kind.Blanket or ShipParts.Kind.Pillow or ShipParts.Kind.Lantern
                or ShipParts.Kind.Chest or ShipParts.Kind.Cask or ShipParts.Kind.Table or ShipParts.Kind.Bench or ShipParts.Kind.Sack
                or ShipParts.Kind.Hammock or ShipParts.Kind.Ceiling or ShipParts.Kind.Frame or ShipParts.Kind.Strap:
                return BoatWorkbenchPlan.PartGroup.Inside;
            case ShipParts.Kind.Mast or ShipParts.Kind.Yard or ShipParts.Kind.FurledSail or ShipParts.Kind.NestFloor or ShipParts.Kind.NestRim
                or ShipParts.Kind.Bowsprit or ShipParts.Kind.LadderRope or ShipParts.Kind.Rung or ShipParts.Kind.Flag or ShipParts.Kind.Deadeye
                or ShipParts.Kind.Lanyard or ShipParts.Kind.Block:
                return BoatWorkbenchPlan.PartGroup.Rigging;
            case ShipParts.Kind.WheelStand or ShipParts.Kind.Wheel or ShipParts.Kind.Spoke or ShipParts.Kind.Oar or ShipParts.Kind.Blade:
                return BoatWorkbenchPlan.PartGroup.Gear;
        }
        string owner = (p.owner ?? "").ToLowerInvariant();
        foreach (var w in InsideOwners) if (owner.Contains(w)) return BoatWorkbenchPlan.PartGroup.Inside;
        foreach (var w in RiggingOwners) if (owner.Contains(w)) return BoatWorkbenchPlan.PartGroup.Rigging;
        return p.kind == ShipParts.Kind.Coil ? BoatWorkbenchPlan.PartGroup.Gear : BoatWorkbenchPlan.PartGroup.Hull;
    }
}
