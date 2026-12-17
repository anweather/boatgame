// The reef's passes off the stream mouths (experiment #1234, off by default; -reef-passes turns it on): fresh, silty water keeps coral from growing off a stream's mouth, so each shallow break in the grown home's reef stands where a stream's mouth faces it across the lagoon (GrownHome), and a made island's reef with a river has a second gap off the river's mouth (IslandShape.riverPass); a valley on the shore marks a way through the reef.
public static class ReefPasses
{
    public const string Flag = "-reef-passes";

    public static bool On = CommandLine.Has(Flag);
}
