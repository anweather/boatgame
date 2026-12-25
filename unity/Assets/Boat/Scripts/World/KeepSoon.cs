// Something has just happened that a crew would hate to lose (#1730): a piece of the ship paid, a job paid, a night slept, a new shore landed on, a chapter of a story. Whoever sees it happen asks here, and whoever keeps the game (KeepingTime, in the menu) sees that somebody asked, so neither names the other. Only a count and the last reason, never what to save.
public sealed class KeepSoon
{
    static readonly KeepSoon here = new();

    int asked;
    string why = "";

    public static int Asked => here.asked;
    public static string Why => here.why;

    public static void Ask(string why)
    {
        here.why = why;
        here.asked++;
    }
}
