// What the Play together page says about playing together: each status and failure in a player's words, the raw error kept for the log, and this machine's address on its network to read out to a friend.
using System.Collections.Generic;

public static class NetWords
{
    public enum Why { NotFound, Full, Network, Other }

    public const string Alone = "Playing alone.";
    public const string AskingForCode = "Asking for a join code...";
    public const string HostFailed = "Could not host: another program may be using port 7777. Close it, or choose Host to play online.";
    public const string OnlineNotReady = "Playing online is not ready in this copy. Choose Host on this network.";
    public const string FriendClosed = "Your friend's game has closed. You are playing alone again.";
    public const string NeverReached = "Could not reach your friend's game. Ask them to host again, and join with the new code.";

    public static string Full(int most) => $"This crew is full: {Count(most)} play at most.";

    public static string Count(int n)
    {
        string[] words = { "none", "one", "two", "three", "four", "five", "six", "seven", "eight" };
        return n >= 0 && n < words.Length ? words[n] : n.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    public static Why WhyFailed(string error, string message)
    {
        string e = (error ?? "").ToLowerInvariant(), m = (message ?? "").ToLowerInvariant();
        if (e == "sessionnotfound" || e == "sessiondeleted" || e == "invalidparameter" || m.Contains("not found") || m.Contains("invalid") && m.Contains("code")) return Why.NotFound;
        if (m.Contains("full")) return Why.Full;
        string[] network = { "network", "connect", "internet", "timeout", "timed out", "resolve", "unreachable", "offline", "transport", "socket", "dns", "ssl", "certificate" };
        foreach (var word in network)
            if (e.Contains(word) || m.Contains(word)) return Why.Network;
        return Why.Other;
    }

    public static string JoinFailed(string code, Why why, int most)
    {
        string what = string.IsNullOrWhiteSpace(code) ? "Could not join" : "Could not join " + code.Trim().ToUpperInvariant();
        switch (why)
        {
            case Why.NotFound: return what + ": no game has that code now. Check it with your friend, or ask them to host again.";
            case Why.Full: return what + $": that crew is full, {Count(most)} play at most.";
            case Why.Network: return what + ": no answer from the internet. Check your connection and try again.";
            default: return what + ". Try again, or ask your friend to host again.";
        }
    }

    public static string HostOnlineFailed(Why why) => why == Why.Network
        ? "Could not host online: no answer from the internet. Check your connection, or choose Host on this network."
        : "Could not host online. Try again, or choose Host on this network.";

    public static string JoinAddressFailed(string address) => $"Could not join {Shown(address)}: check the address your friend reads on their Play together page.";

    public static string NoGameAt(string address) => $"No game found at {Shown(address)}. Check the address, and that your friend chose Host on this network.";

    public const string NetcodesOwn = "[Disconnect Event]";

    public static string FromTheHost(string reason) => string.IsNullOrEmpty(reason) || reason.StartsWith(NetcodesOwn) ? null : reason;

    public static string Gone(bool wasJoined, string address, string reason)
    {
        if (!string.IsNullOrEmpty(reason)) return reason;
        if (wasJoined) return FriendClosed;
        return IsAddress(address) ? NoGameAt(address) : NeverReached;
    }

    public static string Joining(string to) => $"Joining {Shown(to)}...";

    public static string Joined(string to) => string.IsNullOrWhiteSpace(to) ? "Joined." : $"Joined {Shown(to)}.";

    public static string HostingOnline(string code, int playing) => $"Hosting. Your join code: {code}. {Playing(playing)}";

    public static string HostingHere(string address, int playing) => address != null
        ? $"Hosting on this network. A friend types {address} in the box on their Play together page. {Playing(playing)}"
        : $"Hosting on this network. A friend types this computer's address in the box on their Play together page. {Playing(playing)}";

    public static string Playing(int n) => n <= 1 ? "Only you so far." : $"{n} playing.";

    public static string VersionRefusedHere(string theirs, string mine) => NetNumber.SameVersion(mine, theirs)
        ? $"A friend could not join: you both have Boat {Version(NetNumber.Plain(mine))}, but not the same copy of it. Play from the same copy, yours or theirs."
        : $"A friend on Boat {Version(NetNumber.Plain(theirs))} could not join: you have {Version(NetNumber.Plain(mine))}. Whoever has the older one should start Boat again to update.";

    public static string WorldRefusedHere(string differs) =>
        $"A friend could not join: their game was started another way than yours. They were told: {differs}";

    public static string Version(string v) => string.IsNullOrEmpty(v) ? "an unknown version" : v;

    public static bool IsAddress(string to)
    {
        if (string.IsNullOrWhiteSpace(to)) return false;
        string t = to.Trim();
        return t.Contains(".") || t.Contains(":") || t == "localhost";
    }

    static string Shown(string to) => string.IsNullOrWhiteSpace(to) ? "this computer" : to.Trim();

    public static string Talker(ulong clientId, ulong hostId = 0) => clientId == hostId ? "the host" : "player " + (clientId + 1);

    public const string VoicesOffline = "Voices work when you play online.";
    public const string VoicesFailed = "Voices could not start. Check your microphone, then Leave and join again.";

    public static string Voices(bool muted, IReadOnlyList<string> talking)
    {
        string line = muted ? "Your microphone is <b>muted</b>: M opens it." : "Your microphone is open: M mutes you.";
        return talking != null && talking.Count > 0 ? line + " Talking: " + string.Join(", ", talking) + "." : line;
    }

    public static string LanAddress(IEnumerable<string> addresses)
    {
        string other = null;
        if (addresses == null) return null;
        foreach (var a in addresses)
        {
            if (!IsIPv4(a, out var b) || b[0] == 127 || b[0] == 0 || b[0] == 169 && b[1] == 254) continue;
            if (b[0] == 192 && b[1] == 168 || b[0] == 10 || b[0] == 172 && b[1] >= 16 && b[1] <= 31) return a;
            other ??= a;
        }
        return other;
    }

    static bool IsIPv4(string a, out int[] parts)
    {
        parts = new int[4];
        var bits = (a ?? "").Split('.');
        if (bits.Length != 4) return false;
        for (int i = 0; i < 4; i++)
            if (!int.TryParse(bits[i], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out parts[i]) || parts[i] > 255) return false;
        return true;
    }
}
