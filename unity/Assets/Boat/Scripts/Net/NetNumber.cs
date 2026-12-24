// The number of what the network says, beside the game's version: a build not yet given out can carry the version of the last one that was and yet send other messages, and a friend let in on the version alone would understand nothing. Whoever changes a message or a shared value of Net/ raises it (NetVersionTests holds it by a sum of them all).
public static class NetNumber
{
    public const int Speaks = 15;

    public static string Named(string version) => version + ", network " + Speaks;
}
