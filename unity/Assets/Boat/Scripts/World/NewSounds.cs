// The switches to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), to the old song and the great storm heard, -song (#1628), and to everything heard anew, -ears (briefs 221 to 226: here one's own hands and feet, 223; -sound-2 and -sound-3 come with it), all off by default: read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public const string SongFlag = "-song";

    public const string EarsFlag = "-ears";

    public static bool Ears = CommandLine.Has(EarsFlag);

    public static bool On = Ears || CommandLine.Has(Flag);

    public static bool Recorded = Ears || CommandLine.Has(RecordedFlag);

    public static bool Song = CommandLine.Has(SongFlag);
}
