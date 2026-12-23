// The switches to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), to the old song and the great storm heard, -song (#1628), and to the sound worked over by six at once, -ears (brief 221: it brings the second sounds and the recorded ones with it, a part of -all-new), all off by default: read by the sound's recipes and by the sky's thunder alike.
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
