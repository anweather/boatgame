// The switch the first signs of the three far cities stand behind: -hear-of-the-cities, off; the same for the whole crew.
public static class HearOfTheCitiesSwitch
{
    public const string Flag = "-hear-of-the-cities";

    public static bool On => CommandLine.Has(Flag);
}
