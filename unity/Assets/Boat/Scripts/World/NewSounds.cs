// The switches to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), to the old song and the great storm heard, -song (#1628), and to the sounds of a town laid in the world, -town-sound; the first two off by default, the last two among the new parts everybody has (D66): read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public const string SongFlag = "-song";
    public const string TownFlag = "-town-sound";

    public static bool On = CommandLine.Has(Flag);

    public static bool Recorded = CommandLine.Has(RecordedFlag);

    public static bool Song = CommandLine.Has(SongFlag);
    public static bool Town = CommandLine.Has(TownFlag);
}
