using System.Collections.Generic;
using System.Text;

// Where a run of the game keeps what it writes (T73): a folder given on the command line (-save-folder) or in the environment (BOAT_SAVE_FOLDER), as every tool gives one, else the player's own; with a folder given, the settings are kept in a text file in it and not in the player's.
public static class SaveFolder
{
    public const string Flag = "-save-folder";
    public const string Variable = "BOAT_SAVE_FOLDER";
    public const string SettingsName = "settings.txt";

    public static string Given(string[] args, string fromEnvironment)
    {
        int i = System.Array.IndexOf(args ?? new string[0], Flag);
        if (i >= 0 && i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1])) return args[i + 1];
        return string.IsNullOrWhiteSpace(fromEnvironment) ? null : fromEnvironment;
    }

    public static Dictionary<string, string> SettingsFrom(string text)
    {
        var values = new Dictionary<string, string>();
        foreach (var raw in (text ?? "").Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            int eq = line.IndexOf('=');
            if (eq > 0) values[line.Substring(0, eq)] = line.Substring(eq + 1);
        }
        return values;
    }

    public static string SettingsText(Dictionary<string, string> values)
    {
        var keys = new List<string>(values.Keys);
        keys.Sort(System.StringComparer.Ordinal);
        var text = new StringBuilder();
        foreach (var k in keys) text.Append(k).Append('=').Append(values[k]).Append('\n');
        return text.ToString();
    }
}
