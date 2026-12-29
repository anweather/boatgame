// The high thin cloud drawn as a sheet (#1814, after the user's photographs of 28 December 2026; off, -cirrus-sheet turns it on): one wide soft sheet of smoky patches with torn, curling edges and holes where the blue shows, a few places finely rippled, long folds that are grey where the sheet is thick, and few streaks; nearly white round the sun. In place of the combed threads (CirrusCombed), whose hairs run out from one point; how often it comes and how it thickens before a front stay the weather's word, and it drifts with the wind aloft on the same grid (CirrusGrid). Its tile is CirrusSmoke; it is drawn by a compiled form of its own (Keyword), so off costs nothing.
public static class CirrusSheet
{
    public const string Flag = "-cirrus-sheet", Keyword = "SKY_CIRRUS_SHEET";

    public static readonly bool On = Asked(CommandLine.Given);

    public static bool Asked(string[] args) => System.Array.IndexOf(args, Flag) >= 0 && CirrusCombed.Strength(args) > 0f;

    public static bool Drawn(string looks) => On && (looks == SkyLooks.All || looks == SkyLooks.Mixed);
}
