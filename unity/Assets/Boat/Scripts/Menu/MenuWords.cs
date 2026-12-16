// What the menu says that changes with what the player does: the join code screen's title, hint and middle word, and the Play together page's Join row.
public static class MenuWords
{
    public const string CodeTitle = "Your friend's join code";
    public const string CodeHintKeys = "Type the code, or click its letters · Backspace or right click takes one back · Enter joins · Esc goes back";
    public const string CodeHintPad = "Point the stick at a letter, A takes it · X takes one back · B goes back";
    public const string TypedBox = "Or type a join code or an address";
    public const string JoinWithCode = "Join with a code";

    public static string CodeHint(bool byPad) => byPad ? CodeHintPad : CodeHintKeys;

    public static string CodeMiddle(string code, int length, char? aimed)
    {
        int have = code?.Length ?? 0;
        if (have >= length) return "Join";
        if (aimed.HasValue) return aimed.Value.ToString();
        return $"{length - have} more";
    }

    public static bool IsAddress(string typed)
    {
        string t = (typed ?? "").Trim();
        return t.Contains(".") || t == "localhost";
    }

    public static string JoinTyped(string typed)
    {
        string t = (typed ?? "").Trim();
        return IsAddress(t) ? $"Join {t} on this network" : "Join " + t.ToUpperInvariant();
    }
}
