// The switch somebody of a village asks to come along on the raft behind: -somebody-comes, off; the same for the whole crew, for both must see who sits there.
public static class SomebodyComesSwitch
{
    public const string Flag = "-somebody-comes";

    public static readonly bool On = CommandLine.Has(Flag);
}
