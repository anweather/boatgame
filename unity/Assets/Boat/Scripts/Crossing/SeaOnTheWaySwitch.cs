// The switch the order in which the open sea is filled stands behind: -sea-on-the-way, off; the same for the whole crew, for one would steer round a rock the other does not see.
public static class SeaOnTheWaySwitch
{
    public const string Flag = "-sea-on-the-way";

    public static bool On => CommandLine.Has(Flag);
}
