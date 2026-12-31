// Whether the island with the Japanese castle stands in the world (#1823): -castle-isle, off, and then nothing of it is made and nothing asked for; every copy of the game in a crew is to be started alike, for it is land one walks on. -castle-start opens the game before its sea gate.
public static class CastleIsleSwitch
{
    public const string Asked = "-castle-isle", StartFlag = "-castle-start";

    public static readonly bool On = CommandLine.Has(Asked), Starts = On && CommandLine.Has(StartFlag);
}
