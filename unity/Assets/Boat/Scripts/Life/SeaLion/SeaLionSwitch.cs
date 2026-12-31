// Whether sea lions lie on the rocks and one comes to a raft left on the sand (#1782): asked for on the command line, off; every copy of the game in a crew is to be started alike. The ones on the rocks want -animals-ashore, whose islands they live on.
public static class SeaLionSwitch
{
    public const string Asked = "-sea-lion";

    public static readonly bool On = CommandLine.Has(Asked);
}
