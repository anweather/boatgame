// The switch the first two things between two players stand behind: -between-two, off; the same for the whole crew, for both must have the same things.
public static class BetweenSwitch
{
    public const string Flag = "-between-two";

    public static bool On => CommandLine.Has(Flag);
}
