// The session as the game sees it (R22, the 5e game's IPeers): whether this machine plays together, hosts and with how many, and the menu's ways to host, join and leave; the network fills it (Net/NetPeers, NetSession), so the player and the menu never name it.
public interface IPeers
{
    bool Together { get; }
    bool Hosting { get; }
    int Count { get; }
    void TakeBoatsBack();
    void TakeBoatBack(UnityEngine.Transform boat);
    void LetBoatsGo();
}

public enum MicIs { Off, Open, Muted }

public interface IPlayTogether
{
    string Status { get; }
    string Voice { get; }
    MicIs Mic { get; }
    bool Muted { get; }
    void ToggleMute();
    string StartsLike { get; }
    string JoiningTo { get; }
    void Host();
    void HostOnline();
    void Join(string address);
    void JoinOnline(string code);
    void Leave();
}

public static class Peers
{
    sealed class NoOne : IPeers
    {
        public bool Together => false;
        public bool Hosting => false;
        public int Count => 1;
        public void TakeBoatsBack() { }
        public void TakeBoatBack(UnityEngine.Transform boat) { }
        public void LetBoatsGo() { }
    }

    static readonly IPeers noOne = new NoOne();
    static IPeers net;

    public static IPeers Net
    {
        get => net ?? noOne;
        set => net = value;
    }

    public static IPlayTogether Session { get; set; }
}
