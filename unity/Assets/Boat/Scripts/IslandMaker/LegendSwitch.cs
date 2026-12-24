// Whether the creatures of legend are met in play (#1633, #1635): asked for on the command line, and only where the islands they are met on are raised and planted (-made-islands, -island-plants). Nothing is sent: every copy of the game in a crew is to be started alike.
public static class LegendSwitch
{
    public const string Asked = "-legends";

    public static bool On(string[] args, bool madeIslands, bool islandPlants) => System.Array.IndexOf(args, Asked) >= 0 && madeIslands && islandPlants;
}
