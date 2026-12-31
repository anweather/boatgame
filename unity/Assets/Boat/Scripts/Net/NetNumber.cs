// The number of what the network says, beside the game's version: a build not yet given out can carry the version of the last one that was and yet send other messages, and a friend let in on the version alone would understand nothing. Whoever changes a message or a shared value of Net/ raises it (NetVersionTests holds it by a sum of them all). After it stands what the build was made from, when it can say: two builds of one version and one number can still have other land.
public static class NetNumber
{
    public const int Speaks = 25;

    public const string Built = ", built from ";

    public static string Named(string version, string builtFrom = null) => version + ", network " + Speaks + (string.IsNullOrEmpty(builtFrom) ? "" : Built + builtFrom);

    static int At(string named) => named.IndexOf(Built, System.StringComparison.Ordinal);

    public static string Plain(string named) => named == null ? "" : At(named) < 0 ? named : named.Substring(0, At(named));

    static string From(string named) => named == null || At(named) < 0 ? "" : named.Substring(At(named) + Built.Length);

    public static bool SameVersion(string host, string joiner) => Plain(host) == Plain(joiner);

    public static bool SameGame(string host, string joiner)
    {
        string mine = From(host), theirs = From(joiner);
        return SameVersion(host, joiner) && (mine == theirs || mine.Length == 0 || theirs.Length == 0);
    }
}
