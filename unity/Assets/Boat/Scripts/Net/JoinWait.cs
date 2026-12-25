// How long a host waits for a joiner whose own start is slow (B505): a joiner started near a great city grows the home island for about half a minute before it answers, and the host's ten seconds for a join's approval (Netcode's ClientConnectionBufferTimeout) dropped it as it joined; the transport's thirty seconds of silence (DisconnectTimeoutMS) left it three to spare. NetSession.Prepare sets both from here.
public static class JoinWait
{
    public const float SlowestStartSeen = 27f;

    public const int ApprovalSeconds = 90;

    public const int SilenceMs = 60000;

    public const int LeavingMs = 8000;

    public static bool LeavesTheOldFirst(bool together, bool sessionKept, bool voiceKept) => !together && (sessionKept || voiceKept);

    public static bool Holds(float startSeconds) => ApprovalSeconds > startSeconds && SilenceMs / 1000f > startSeconds;
}
