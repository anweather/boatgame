// Who a player is from one session to the next (B440): a crew member's place in a save and an own raft's owner are kept by the player's lasting number (Settings.PlayerNumber, made once and kept with the settings), the same across launches for the host and the joiner alike; the sign-in id, new each launch online, and the session's client number are only for a player with no lasting number. A save written before keeps its old ids: a crew place under a sign-in id is still found by that id, the host's old raft key (client 0) is the host's, and an owner who can never come back again (an old sign-in id, another session's client number) owns nothing, so the dock's bell can bring that raft again.
public static class CrewKeys
{
    public const string Player = "player ", Client = "client ", HostOfOld = "client 0";

    static readonly System.Collections.Generic.Dictionary<int, string> players = new();

    public static string OfPlayer(int lasting)
    {
        lock (players) return players.TryGetValue(lasting, out string known) ? known : players[lasting] = Player + lasting;
    }

    public static string Of(int lasting, string signIn, ulong client) =>
        lasting != 0 ? OfPlayer(lasting) : !string.IsNullOrEmpty(signIn) ? signIn : Client + client;

    public static bool Is(string saved, int lasting, string signIn, ulong client) =>
        !string.IsNullOrEmpty(saved) && (saved == Of(lasting, signIn, client) || !string.IsNullOrEmpty(signIn) && saved == signIn);

    public static bool Lasting(string key) => key != null && key.StartsWith(Player, System.StringComparison.Ordinal) && int.TryParse(key.Substring(Player.Length), out int n) && n != 0;

    public static string OwnerFromSave(string owner, string hostKey) =>
        string.IsNullOrEmpty(owner) ? null : Lasting(owner) ? owner : owner == HostOfOld ? hostKey : null;
}
