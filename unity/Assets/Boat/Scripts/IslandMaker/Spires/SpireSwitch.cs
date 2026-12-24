// Whether the islands of spires stand in the world (brief 406): -spire-isles, off; every copy of the game in a crew is to be started alike, for they are land one walks into. -spire-start <great, middle or small> opens the game off the landing of the nearest of that size.
public static class SpireSwitch
{
    public const string Asked = "-spire-isles", StartFlag = "-spire-start";

    public static bool On { get; set; } = CommandLine.Has(Asked);

    public static SpireSize? StartOf(string[] given)
    {
        int i = given == null ? -1 : System.Array.IndexOf(given, StartFlag);
        return i >= 0 && i + 1 < given.Length && System.Enum.TryParse<SpireSize>(given[i + 1], true, out var size) ? size : null;
    }
}
