// The switch for an island that runs with water after rain (#1748, -after-the-rain, on for everybody, -not after-the-rain): off, nothing of it is worked out, made or drawn, and the sea is drawn by the programs it had.
public static class AfterTheRain
{
    public const string Flag = "-after-the-rain";

    public static readonly bool On = CommandLine.Has(Flag);
}
