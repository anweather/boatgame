// What a joiner sends with its connection and the host compares (B336, SameWorld): the game's version, since on another the two would share a world by places in lists that differ, and the switches that make its world, since with others the two would stand on different islands. A host refuses another version with a line naming both, and another world with one saying what differs and how to start the same. The version is said with the network's own number beside it (NetNumber) and what the build was made from (KeptIn, a short sum of the code and files the world is made by, which Editor/BuiltFromKept writes into it): two copies of one version whose land is worked out by other code are refused too, and one that cannot say what it was made from (the Editor's) is let in. With no such switch the data is the version alone, as an older game sends it.
public static class NetVersion
{
    const char Then = '\n';
    public const string KeptIn = "built-from.txt";

    public static byte[] Data(string version, string world = "") => System.Text.Encoding.UTF8.GetBytes((version ?? "") + (string.IsNullOrEmpty(world) ? "" : Then + world));

    static string Text(byte[] data) => data == null || data.Length == 0 ? "" : System.Text.Encoding.UTF8.GetString(data);

    public static string Of(byte[] data) => Text(data).Split(Then)[0];

    public static string WorldOf(byte[] data)
    {
        string text = Text(data);
        int at = text.IndexOf(Then);
        return at < 0 ? "" : text.Substring(at + 1);
    }

    public static string Refusal(string host, string joiner) => NetNumber.SameGame(host, joiner) ? null
        : NetNumber.SameVersion(host, joiner) ? $"You and your friend both have Boat {NetNumber.Plain(host)}, but not the same copy of it: the land would not lie the same for both of you. Play from the same copy, yours or your friend's."
        : $"Your friend plays Boat {NetNumber.Plain(host)}; you have {(NetNumber.Plain(joiner).Length > 0 ? NetNumber.Plain(joiner) : "an unknown version")}. Start Boat again to update, or ask your friend to.";

    public static string Refusal(string host, string started, byte[] joiner) => Refusal(host, Of(joiner)) ?? SameWorld.Refusal(started, WorldOf(joiner));
}
