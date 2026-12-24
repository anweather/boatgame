// The Play together page's words: a failed join or host said plainly with what to do next, never the service's own error, and this machine's address to read out.
using NUnit.Framework;

public class NetWordsTests
{
    [Test, Category("Smoke")]
    public void ASessionNotFoundAFullCrewAndANetworkErrorEachHaveTheirLine()
    {
        var notFound = NetWords.WhyFailed("SessionNotFound", "Session not found");
        Assert.AreEqual(NetWords.Why.NotFound, notFound);
        Assert.AreEqual(NetWords.Why.NotFound, NetWords.WhyFailed("Unknown", "lobby not found"));
        Assert.AreEqual(NetWords.Why.Full, NetWords.WhyFailed("Unknown", "Session is full"));
        Assert.AreEqual(NetWords.Why.Network, NetWords.WhyFailed("RequestFailedException", "Cannot connect to destination host"));
        Assert.AreEqual(NetWords.Why.Network, NetWords.WhyFailed("HttpException", "Request timeout"));
        Assert.AreEqual(NetWords.Why.Other, NetWords.WhyFailed("NullReferenceException", "Object reference not set to an instance of an object"));

        Assert.AreEqual("Could not join BCD678: no game has that code now. Check it with your friend, or ask them to host again.", NetWords.JoinFailed("bcd678", notFound, 4));
        Assert.AreEqual("Could not join BCD678: that crew is full, four play at most.", NetWords.JoinFailed("BCD678", NetWords.Why.Full, 4));
        Assert.AreEqual("Could not join BCD678: no answer from the internet. Check your connection and try again.", NetWords.JoinFailed("BCD678", NetWords.Why.Network, 4));
        StringAssert.DoesNotContain("Object reference", NetWords.JoinFailed("BCD678", NetWords.Why.Other, 4));
        StringAssert.Contains("Host on this network", NetWords.HostOnlineFailed(NetWords.Why.Network));
    }

    [Test, Category("Smoke")]
    public void AJoinByAddressThatNeverConnectedIsNotToldTheHostIsGone()
    {
        Assert.AreEqual(NetWords.NoGameAt("192.168.1.20"), NetWords.Gone(false, "192.168.1.20", null));
        Assert.AreEqual(NetWords.FriendClosed, NetWords.Gone(true, "192.168.1.20", ""));
        Assert.AreEqual(NetWords.NeverReached, NetWords.Gone(false, "BCD678", null));
        Assert.AreEqual(NetWords.Full(4), NetWords.Gone(false, "BCD678", NetWords.Full(4)));
        Assert.AreEqual("This crew is full: four play at most.", NetWords.Full(4));
    }

    [Test, Category("Smoke")]
    public void HostingOnThisNetworkSaysTheAddressAFriendTypes()
    {
        Assert.AreEqual("192.168.1.20", NetWords.LanAddress(new[] { "127.0.0.1", "169.254.3.4", "8.8.4.4", "192.168.1.20" }));
        Assert.AreEqual("10.0.0.5", NetWords.LanAddress(new[] { "10.0.0.5", "172.16.0.2" }));
        Assert.AreEqual("8.8.4.4", NetWords.LanAddress(new[] { "127.0.0.1", "8.8.4.4", "fe80::1" }));
        Assert.IsNull(NetWords.LanAddress(new[] { "127.0.0.1", "not an address" }));
        StringAssert.Contains("192.168.1.20", NetWords.HostingHere("192.168.1.20", 2));
        StringAssert.Contains("2 playing", NetWords.HostingHere("192.168.1.20", 2));
        StringAssert.DoesNotContain("port", NetWords.HostingHere("192.168.1.20", 1));
    }

    [Test, Category("Smoke")]
    public void TheHostIsTheHostAndPlayersCountFromOne()
    {
        Assert.AreEqual("the host", NetWords.Talker(0));
        Assert.AreEqual("player 2", NetWords.Talker(1));
        StringAssert.DoesNotContain("placed", NetWords.Voices(false, new[] { "the host" }));
        StringAssert.Contains("Talking: the host.", NetWords.Voices(false, new[] { "the host" }));
        StringAssert.Contains("Your microphone is open: M mutes you.", NetWords.Voices(false, null));
        StringAssert.Contains("muted", NetWords.Voices(true, null));
    }

    [Test]
    public void NetcodesOwnReasonIsNeverShownToAPlayer()
    {
        Assert.IsNull(NetWords.FromTheHost("[Disconnect Event][Client-0][TransportClientId-1][ClosedByRemote] The remote closed."));
        Assert.IsNull(NetWords.FromTheHost(""));
        Assert.AreEqual(NetWords.FriendClosed, NetWords.Gone(true, "BCD678", NetWords.FromTheHost("[Disconnect Event][Client-0]")));
        Assert.AreEqual(NetWords.Full(4), NetWords.Gone(false, "BCD678", NetWords.FromTheHost(NetWords.Full(4))));
    }
}
