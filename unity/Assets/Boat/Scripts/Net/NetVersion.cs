// The game's version in a join (B336): a joiner sends it with its connection, and a host on another version refuses it with a line naming both, since the two would share a world by places in lists that differ between versions.
public static class NetVersion
{
    public static byte[] Data(string version) => System.Text.Encoding.UTF8.GetBytes(version ?? "");

    public static string Of(byte[] data) => data == null || data.Length == 0 ? "" : System.Text.Encoding.UTF8.GetString(data);

    public static string Refusal(string host, string joiner) => host == joiner ? null : $"Your friend plays Boat {host}; you have {(joiner.Length > 0 ? joiner : "an unknown version")}. Start Boat again to update, or ask your friend to.";
}
