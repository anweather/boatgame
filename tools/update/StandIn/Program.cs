// A stand-in for the built game in the updater's tests (T87): it says which version started, with what the launcher told it, and ends; it reads its save and never writes it.
using System;
using System.IO;

public static class Program
{
    public static int Main(string[] args)
    {
        string here = AppContext.BaseDirectory;
        string versionFile = Path.Combine(here, "Boat_Data", "version.txt");
        string version = File.Exists(versionFile) ? File.ReadAllText(versionFile).Trim() : "unknown";
        string log = null, line = "", saves = null;
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] == "-standin-log") log = args[i + 1];
            else if (args[i] == "-update-line") line = args[i + 1];
            else if (args[i] == "-save-folder") saves = args[i + 1];
        }
        string save = saves == null ? "no save folder" : File.Exists(Path.Combine(saves, "save.json")) ? $"save read, {new FileInfo(Path.Combine(saves, "save.json")).Length} bytes" : "no save";
        if (log != null) File.AppendAllText(log, $"{DateTime.Now:O} started {version} from {here} | {line} | {save}\n");
        return 0;
    }
}
