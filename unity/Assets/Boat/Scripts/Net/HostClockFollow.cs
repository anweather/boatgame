// How a crew member's machine follows the host's clock (B386): from the host's last anchor (its clock at a moment of the network's time, and how fast it runs), but never more than MostAhead past the last network moment the host was heard at, and never back by a small step. The host's clock is Unity's game time, which drops what a slow frame takes past its 0.1 s most, so a host's hitch of half a second put its clock half a second behind the network's; the crew member ran on by the network's time meanwhile and was set back by the next anchor, its raft shown up to 2 m off the host's at the same shared moment. A joiner takes the host's clock only after its plans are made, so a join is numbered (Join, Leave) and one left meanwhile is not taken up (#1580).
public sealed class HostClockFollow
{
    public const double MostAhead = 0.2;

    double shown = double.NegativeInfinity;

    public double Shown => shown;

    int joining;

    public int Join() => ++joining;

    public void Leave() => joining++;

    public bool StillJoined(int join) => join == joining;

    public double At(double now, double server, float times, double heard, double serverNow)
    {
        double until = System.Math.Min(serverNow, System.Math.Max(heard, server) + MostAhead);
        double at = now + (until - server) * times;
        if (at < shown && shown - at <= 2.0 * MostAhead * System.Math.Max(1.0, times)) return shown;
        shown = at;
        return at;
    }
}
