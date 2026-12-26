// The switches to the second sounds, -sound-2 (E1335, E1338), to the sounds made from real recordings, -sound-3 (T181), to the old song and the great storm heard, -song (#1628), to the sounds of a town laid in the world, -town-sound, and to the whole of the new sound, worked over by six and joined into one, -ears (it brings the choice of the second sounds and the recorded ones with it; the word speakers after it: no lag between the two ears); the first two off by default, the others among the new parts everybody has (D66): read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public const string RecordedFlag = "-sound-3";

    public const string SongFlag = "-song";
    public const string TownFlag = "-town-sound";

    public const string EarsFlag = "-ears";

    public const float LiftDb = 14f;

    public static bool Ears = CommandLine.Has(EarsFlag);

    public static readonly bool EarsOnSpeakers = CommandLine.After(EarsFlag) == "speakers";

    public static float Unlifted => Ears ? (float)System.Math.Pow(10.0, -LiftDb / 20.0) : 1f;

    public static bool On = Ears || CommandLine.Has(Flag);

    public static bool Recorded = Ears || CommandLine.Has(RecordedFlag);

    public static bool Song = CommandLine.Has(SongFlag);
    public static readonly bool Town = CommandLine.Has(TownFlag);

    public const string VoicesFlag = "-ears-voices";

    public static int Voices = (int)CommandLine.Strength(CommandLine.Given, VoicesFlag, 2f, 3f);
}
