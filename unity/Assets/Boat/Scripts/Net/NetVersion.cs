// What a joiner sends with its connection and the host compares (B336, SameWorld): the game's version, since on another the two would share a world by places in lists that differ, and the switches that make its world, since with others the two would stand on different islands. A host refuses another version with a line naming both, and another world with one saying what differs and how to start the same. The version is said with the network's own number beside it (NetNumber). With no such switch the data is the version alone, as an older game sends it.
public static class NetVersion
{
    const char Then = '\n';

    public static byte[] Data(string version, string world = "") => System.Text.Encoding.UTF8.GetBytes((version ?? "") + (string.IsNullOrEmpty(world) ? "" : Then + world));

    static string Text(byte[] data) => data == null || data.Length == 0 ? "" : System.Text.Encoding.UTF8.GetString(data);

    public static string Of(byte[] data) => Text(data).Split(Then)[0];

    public static string WorldOf(byte[] data)
    {
        string text = Text(data);
        int at = text.IndexOf(Then);
        return at < 0 ? "" : text.Substring(at + 1);
    }

    public static string Refusal(string host, string joiner) => host == joiner ? null : $"Your friend plays Boat {host}; you have {(joiner.Length > 0 ? joiner : "an unknown version")}. Start Boat again to update, or ask your friend to.";

    public static string Refusal(string host, string started, byte[] joiner) => Refusal(host, Of(joiner)) ?? SameWorld.Refusal(started, WorldOf(joiner));
}
