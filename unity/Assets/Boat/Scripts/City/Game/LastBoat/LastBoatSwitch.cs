// The last boat (-last-boat, off; docs/work/reviews/the-last-boat): on an evening at home after the first, old Neth is still out with his canoe and cannot find the gap in the reef, until two lamps stand in line for him (LastBoat). It wants the home village's people (-people). Every player in a crew must start with the same.
public static class LastBoatSwitch
{
    public const string Flag = "-last-boat";

    public static readonly bool On = CommandLine.Has(Flag);
}
