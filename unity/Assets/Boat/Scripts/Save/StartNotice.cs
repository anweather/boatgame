// What the menu says at the game's start (B337): the save's refusal when the save will not read, and the launcher's line about its updates (UpdateLine) when the launcher started the game; the menu opens at the start only for the refusal.
public sealed class StartNotice
{
    public const string Picture = "-notice-picture";

    public readonly string Refused;
    public readonly string Update;

    public StartNotice(string refused, string update)
    {
        Refused = string.IsNullOrWhiteSpace(refused) ? null : refused.Trim();
        Update = string.IsNullOrWhiteSpace(update) ? null : update.Trim();
    }

    public static StartNotice Of(ISaveStore store, string name, ISaveFormat format, string running, string[] args) =>
        new StartNotice(SaveGame.Refused(store, name, format, running), UpdateLine.From(args));

    public bool SaveRefused => Refused != null;

    public bool Says => Refused != null || Update != null;

    public bool OpensTheMenu(string[] args) => SaveRefused || PictureAsked(args) != null && Says;

    public string Text => Refused != null && Update != null ? Refused + "\n" + Update : Refused ?? Update;

    public static string PictureAsked(string[] args)
    {
        if (args == null) return null;
        int i = System.Array.IndexOf(args, Picture);
        return i >= 0 && i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]) ? args[i + 1] : null;
    }
}
