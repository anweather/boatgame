// The ship's parts by their role (C179, the boat workbench's groups, BoatWorkbenchPlan.PartGroup): what each of ShipParts.All is for, her hull, her rigging, her gear or her inside below and in her rooms, so the workbench draws them apart (ShipLook.byRole) and counts her inside as inside, not hull.
public static class PartRoles
{
    static readonly string[] InsideOwners = { "lower deck", "cabin", "stern room", "hull's ceiling", "hull's frames", "mess table", "a bed", "a stool", "a sea chest", "a cask", "a water cask", "a sack", "a rolled hammock", "a bench", "a lantern" };
    static readonly string[] RiggingOwners = { "mast", "crow's nest", "rope ladder", "pole over the bow", "halyard" };

    public static BoatWorkbenchPlan.PartGroup Of(BuiltParts.Part p)
    {
        switch (p.kind)
        {
            case BuiltParts.Kind.BedFrame or BuiltParts.Kind.Mattress or BuiltParts.Kind.Blanket or BuiltParts.Kind.Pillow or BuiltParts.Kind.Lantern
                or BuiltParts.Kind.Chest or BuiltParts.Kind.Cask or BuiltParts.Kind.Table or BuiltParts.Kind.Bench or BuiltParts.Kind.Sack
                or BuiltParts.Kind.Hammock or BuiltParts.Kind.Ceiling or BuiltParts.Kind.Frame or BuiltParts.Kind.Strap:
                return BoatWorkbenchPlan.PartGroup.Inside;
            case BuiltParts.Kind.Mast or BuiltParts.Kind.Yard or BuiltParts.Kind.FurledSail or BuiltParts.Kind.NestFloor or BuiltParts.Kind.NestRim
                or BuiltParts.Kind.Bowsprit or BuiltParts.Kind.LadderRope or BuiltParts.Kind.Rung or BuiltParts.Kind.Flag or BuiltParts.Kind.Deadeye
                or BuiltParts.Kind.Lanyard or BuiltParts.Kind.Block:
                return BoatWorkbenchPlan.PartGroup.Rigging;
            case BuiltParts.Kind.WheelStand or BuiltParts.Kind.Wheel or BuiltParts.Kind.Spoke or BuiltParts.Kind.Oar or BuiltParts.Kind.Blade:
                return BoatWorkbenchPlan.PartGroup.Gear;
        }
        string owner = (p.owner ?? "").ToLowerInvariant();
        foreach (var w in InsideOwners) if (owner.Contains(w)) return BoatWorkbenchPlan.PartGroup.Inside;
        foreach (var w in RiggingOwners) if (owner.Contains(w)) return BoatWorkbenchPlan.PartGroup.Rigging;
        return p.kind == BuiltParts.Kind.Coil ? BoatWorkbenchPlan.PartGroup.Gear : BoatWorkbenchPlan.PartGroup.Hull;
    }
}
