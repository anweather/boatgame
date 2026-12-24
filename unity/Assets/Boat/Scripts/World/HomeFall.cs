// The switch for home's waterfall made again (#1709, -home-fall): off, the fall, its pool and its streams are drawn as before and none of the new is made or asked for; so too at the menu's low detail as the game starts.
public static class HomeFall
{
    public const string Flag = "-home-fall";

    public static bool On { get; set; } = CommandLine.Has(Flag);

    public static bool Chosen(bool asked, int detail) => asked && detail > 0;
}
