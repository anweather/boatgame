// Whether the island with the dam and its lake stands in the world (702): -dam-isle, off, and then nothing of it is made and nothing asked for; every copy of the game in a crew is to be started alike, for it is land one walks on. -dam-start opens the game off its beach.
public static class DamSwitch
{
    public const string Asked = "-dam-isle", StartFlag = "-dam-start";

    public static readonly bool On = CommandLine.Has(Asked), Starts = On && CommandLine.Has(StartFlag);
}
