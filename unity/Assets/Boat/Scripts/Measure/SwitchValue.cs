using System.Globalization;

// What was given after a measurer's switch on the command line (CommandLine, which names them all): a word, a number, or the folder it writes to.
public static class SwitchValue
{
    public static string After(string flag)
    {
        var args = CommandLine.Given;
        int at = System.Array.IndexOf(args, flag);
        return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
    }

    public static bool Number(string flag, out float number)
    {
        number = 0f;
        return After(flag) is { } word && float.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }

    public static float Number(string flag, float otherwise) => Number(flag, out float number) ? number : otherwise;

    public static bool Whole(string flag, out int number)
    {
        number = 0;
        return After(flag) is { } word && int.TryParse(word, out number);
    }

    public static string Folder(string flag, string toolsOwn) => After(flag) is { } word && !word.StartsWith("-") ? word : GameFolder.ForTool(toolsOwn);
}
