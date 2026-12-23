// The switches to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), to the old song and the great storm heard, -song (#1628), to the sounds of a town laid in the world, -town-sound, and to the places heard by ear, -ears (rooms, walls, woods, height, distance, two ears; it turns -sound-2 and -sound-3 on too; the word speakers after it: no lag between the ears), all off by default: read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public const string SongFlag = "-song";
    public const string TownFlag = "-town-sound";

    public const string EarsFlag = "-ears";

    public static bool Ears = CommandLine.Has(EarsFlag);

    public static bool EarsOnSpeakers = CommandLine.After(EarsFlag) == "speakers";

    public static bool On = CommandLine.Has(Flag) || Ears;

    public static bool Recorded = CommandLine.Has(RecordedFlag) || Ears;

    public static bool Song = CommandLine.Has(SongFlag);
    public static bool Town = CommandLine.Has(TownFlag);
}
