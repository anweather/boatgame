// The switch the shores told of and what lies half way to them stand behind: -somebody-knows, off; the same for the whole crew, for the words one hears are the words the other hears.
public static class SomebodyKnowsSwitch
{
    public const string Flag = "-somebody-knows";

    public static bool On => CommandLine.Has(Flag);
}
