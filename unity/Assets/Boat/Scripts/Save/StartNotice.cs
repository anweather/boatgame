// What the menu says at the game's start (B337): the save's refusal when the save will not read, and the launcher's line about its updates (UpdateLine) when the launcher started the game, and that the game before stopped by itself (RunMark, #1730); the menu opens at the start only for the refusal.
public sealed class StartNotice
{
    public const string Picture = "-notice-picture";

    public readonly string Refused;
    public readonly string Update;
    public readonly string Stopped;

    public StartNotice(string refused, string update, string stopped = null)
    {
        Stopped = string.IsNullOrWhiteSpace(stopped) ? null : stopped.Trim();
        Refused = string.IsNullOrWhiteSpace(refused) ? null : refused.Trim();
        Update = string.IsNullOrWhiteSpace(update) ? null : update.Trim();
    }

    public static StartNotice Of(ISaveStore store, string name, ISaveFormat format, string running, string[] args, string stopped = null) =>
        new StartNotice(KeptSaves.Refused(store, name, format, running), UpdateLine.From(args), stopped);

    public bool SaveRefused => Refused != null;

    public bool Says => Refused != null || Update != null || Stopped != null;

    public bool OpensTheMenu(string[] args) => SaveRefused || PictureAsked(args) != null && Says;

    public string Text => Says ? string.Join("\n", System.Array.FindAll(new[] { Refused, Stopped, Update }, line => line != null)) : null;

    public static string PictureAsked(string[] args)
    {
        if (args == null) return null;
        int i = System.Array.IndexOf(args, Picture);
        return i >= 0 && i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]) ? args[i + 1] : null;
    }
}
