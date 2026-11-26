// The game's version in a join (B336): a joiner sends it with its connection, and a host on another version refuses it with a line naming both, since the two would share a world by places in lists that differ between versions.
public static class NetVersion
{
    public static byte[] Data(string version) => System.Text.Encoding.UTF8.GetBytes(version ?? "");

    public static string Of(byte[] data) => data == null || data.Length == 0 ? "" : System.Text.Encoding.UTF8.GetString(data);

    public static string Refusal(string host, string joiner) => host == joiner ? null : $"The host plays version {host}; this game is version {(joiner.Length > 0 ? joiner : "unknown")}. Both must be the same.";
}
