// The switch the whales stand behind (#1502): -whales, off; the same for the whole crew, since a whale one player sees and another does not is no whale.
public static class WhalesSwitch
{
    public const string Flag = "-whales";

    public static bool On => CommandLine.Has(Flag);
}
