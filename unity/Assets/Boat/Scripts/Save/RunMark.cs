using System.Globalization;
using System.IO;

// The mark a run of the game leaves while it lasts (#1730): written as it starts, taken away as it ends however it is left, so one still there at the next start is of a game that stopped by itself (a crash, a power cut). It holds which run made it (its process, when that began and its name), so a game started again by the one before never takes the other's away nor is taken for its crash, and one whose game still runs is no crash either, but a second copy, which is said (Twice) once it is clear that the first is not only just closing. With it the log of the run that stopped, copied beside the playtest notes for the player to send.
public static class RunMark
{
    public const string Name = "running.txt", LogNow = "Player.log", LogBefore = "Player-prev.log";
    public const string Stopped = "Boat stopped by itself last time.";

    public static string Of(int process, long began, string program) => string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", process, began, program);

    public static bool Left(ISaveStore store, string mine, System.Func<int, string, bool> runs)
    {
        if (!store.Has(Name)) return false;
        string mark = store.Text(Name).Trim();
        if (mark == mine) return false;
        var parts = mark.Split(new[] { ' ' }, 3);
        return parts.Length < 3 || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int process) || !runs(process, mark);
    }

    public const string Twice = "Boat is open twice on this computer, and both keep the same evening. Please close one.";
    public const float GoesWithin = 20f;

    public static string Another(ISaveStore store, string mine, System.Func<int, string, bool> runs)
    {
        if (!store.Has(Name)) return null;
        string mark = store.Text(Name).Trim();
        return mark != mine && StillThere(mark, runs) ? mark : null;
    }

    public static bool StillThere(string mark, System.Func<int, string, bool> runs) =>
        int.TryParse(mark.Split(' ')[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int process) && runs(process, mark);

    public static void Begin(ISaveStore store, string mine) => store.Put(Name, mine);

    public static void End(ISaveStore store, string mine)
    {
        if (store.Has(Name) && store.Text(Name).Trim() == mine) store.Remove(Name);
    }

    public static string Says(System.DateTime? goesOnFrom, System.DateTime now) =>
        goesOnFrom is { } at && at != System.DateTime.MaxValue ? Stopped + " It goes on from " + KeptSaves.GoesOnFrom(at, now) + "." : Stopped;

    public static string KeepLog(string logNow, string notes, System.DateTime now)
    {
        if (string.IsNullOrEmpty(logNow) || Path.GetFileName(logNow) != LogNow) return null;
        string before = Path.Combine(Path.GetDirectoryName(logNow) ?? "", LogBefore);
        if (!File.Exists(before)) return null;
        Directory.CreateDirectory(notes);
        string into = Path.Combine(notes, now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + "-stopped.log");
        File.Copy(before, into, true);
        return into;
    }
}
