// The line the launcher hands the game about its updates (T87, B337), for the start screen to show: plain C#, no Unity; the game reads it from its arguments and the launcher links this same file.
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
