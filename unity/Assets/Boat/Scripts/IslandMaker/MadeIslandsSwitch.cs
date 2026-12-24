// Whether a run plays on the island maker's islands (I07): asked for on the command line, or kept on by the menu's Debug page for the next start; a run a tool drives (the scripted run, the bench, the views) ignores the kept choice, so it is never changed by what a player left on.
public static class MadeIslandsSwitch
{
    public const string Asked = "-made-islands";
    static readonly string[] driven = { "-tour", "-bench", "-views" };

    public static bool On(string[] args, bool kept)
    {
        if (System.Array.IndexOf(args, Asked) >= 0) return true;
        if (AllNew.LeftOut(args).Contains(Asked)) return false;
        foreach (var d in driven)
            if (System.Array.IndexOf(args, d) >= 0) return false;
        return kept;
    }
}
