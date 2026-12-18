// The switches to the second sounds, -sound-2 (E1335, E1338), and to the sounds made from real recordings, -sound-3 (T181), both off by default: read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public static bool On = CommandLine.Has(Flag);

    public static bool Recorded = CommandLine.Has(RecordedFlag);
}
