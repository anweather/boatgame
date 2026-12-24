// The switch for home's waterfall made again (#1709, -home-fall): off, the fall, its pool and its streams are drawn as before and none of the new is made or asked for.
public static class HomeFall
{
    public const string Flag = "-home-fall";

    public static bool On { get; set; } = CommandLine.Has(Flag);
}
