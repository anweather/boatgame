// Whether the island maker's ordinary islands are raised with plants, ground and a footpath of their own kind (#202), or as before with home's shore plants on every one: asked for on the command line; every copy of the game in a crew is to be started alike, since their trees are solid.
public static class IslandPlantsSwitch
{
    public const string Asked = "-island-plants";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
