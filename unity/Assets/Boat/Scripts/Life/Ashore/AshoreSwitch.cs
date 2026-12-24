// Whether the planted islands have their animals (#246): asked for on the command line, off; every copy of the game in a crew is to be started alike, and with -island-plants, which plants them.
public static class AshoreSwitch
{
    public const string Asked = "-animals-ashore";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
