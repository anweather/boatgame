// Whether the grown home island's hill and woods are raised planted as six places of their own (#202, -home-planted), or as before (off): read before the home's plan is made; every copy of the game in a crew is to be started alike, since the trees are solid.
public static class HomePlantedSwitch
{
    public const string Asked = "-home-planted";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
