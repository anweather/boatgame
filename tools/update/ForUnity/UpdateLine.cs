// The line the launcher hands the game about its updates (T87), for the start screen to show: plain C#, no Unity; the launcher links this file, and the game takes it as it is.
public static class UpdateLine
{
    public const string Flag = "-update-line";

    public static string From(string[] args)
    {
        if (args == null) return null;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == Flag && !string.IsNullOrWhiteSpace(args[i + 1])) return args[i + 1].Trim();
        return null;
    }
}
