using NUnit.Framework;
using UnityEngine;

// The menu's hold on the world follows the session while it is open (B450): opened alone it holds the world; once this machine hosts or joins it lets go, so a friend never arrives in a stopped world; once the session ends it holds again; shut, it holds nothing.
public class MenuHoldTests
{
    sealed class Session : IPeers, IPlayTogether
    {
        public bool listening;
        public bool Together => listening;
        public bool Hosting => listening;
        public int Count => listening ? 2 : 1;
        public void TakeBoatsBack() { }
        public void TakeBoatBack(Transform boat) { }
        public void LetBoatsGo() { }
        public string Status => "";
        public string Voice => "";
        public MicIs Mic => MicIs.Off;
        public bool Muted => false;
        public void ToggleMute() { }
        public string StartsLike => null;
        public string JoiningTo => null;
        public void Host() => listening = true;
        public void HostOnline() => listening = true;
        public void Join(string address) => listening = true;
        public void JoinOnline(string code) => listening = true;
        public void Leave() => listening = false;
    }

    GameObject holder;
    PauseMenu menu;
    Session session;
    IPeers wasNet;
    IPlayTogether wasSession;

    [SetUp]
    public void Make()
    {
        wasNet = Peers.Net;
        wasSession = Peers.Session;
        session = new Session();
        Peers.Net = session;
        Peers.Session = session;
        holder = new GameObject("menu");
        menu = holder.AddComponent<PauseMenu>();
    }

    [TearDown]
    public void Unmake()
    {
        menu.Show(false);
        Object.DestroyImmediate(holder);
        Peers.Net = wasNet;
        Peers.Session = wasSession;
        GameClock.Hold(false);
    }

    [Test]
    public void OpenedAloneThenHostingLetsTheWorldGo()
    {
        menu.Show(true);
        Assert.IsTrue(GameClock.Held, "alone, the world stands still while the menu is open");
        session.Host();
        menu.FollowTheSession();
        Assert.IsFalse(GameClock.Held, "hosting from the open menu, the shared world goes on");
        session.Leave();
        menu.FollowTheSession();
        Assert.IsTrue(GameClock.Held, "left the session with the menu open: alone again, held again");
        menu.Show(false);
        Assert.IsFalse(GameClock.Held);
    }

    [Test]
    public void OpenedTogetherItNeverHolds()
    {
        session.Host();
        menu.Show(true);
        Assert.IsFalse(GameClock.Held);
        menu.FollowTheSession();
        Assert.IsFalse(GameClock.Held);
    }

    [Test]
    public void ShutItFollowsNothing()
    {
        menu.Show(false);
        session.Leave();
        menu.FollowTheSession();
        Assert.IsFalse(GameClock.Held);
    }
}
