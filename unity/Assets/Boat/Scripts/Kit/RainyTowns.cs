// The switch for rain that wets the towns (#1110): off, every town is as dry in the rain as before. Plain C#, built in the core; TownRain hands the shaders what it turns on.
public static class RainyTowns
{
    public const string Flag = "-towns-in-the-rain";

    public static readonly bool On = CommandLine.Has(Flag);
}
