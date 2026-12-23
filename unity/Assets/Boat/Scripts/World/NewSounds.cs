// The switch to the whole of the new sound, -ears (its water, wind, rain and fire those of -sound-3, its steps, wood, sail and thunder those of -sound-2), and those to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), and to the old song and the great storm heard, -song (#1628), all off by default: read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public const string SongFlag = "-song";

    public const string EarsFlag = "-ears";

    public const float LiftDb = 14f;

    public static bool Ears = CommandLine.Has(EarsFlag);

    public static float Unlifted => Ears ? (float)System.Math.Pow(10.0, -LiftDb / 20.0) : 1f;

    public static bool On = Ears || CommandLine.Has(Flag);

    public static bool Recorded = Ears || CommandLine.Has(RecordedFlag);

    public static bool Song = CommandLine.Has(SongFlag);
}
