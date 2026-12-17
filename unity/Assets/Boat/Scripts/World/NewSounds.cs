// The switch to the second sounds, -sound-2 (E1335, E1338), off by default: read by the sound's recipes and by the sky's thunder alike.
public static class NewSounds
{
    public const string Flag = "-sound-2";

    public static bool On = CommandLine.Has(Flag);
}
