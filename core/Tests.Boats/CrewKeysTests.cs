// Who a player is from one session to the next (B440): the lasting number decides, whatever the sign-in id of the launch, and a save written with the old ids is still read.
using NUnit.Framework;

public class CrewKeysTests
{
    [Test]
    public void TheSamePlayerIsTheSameAcrossLaunchesWithNewSignIns()
    {
        string monday = CrewKeys.Of(48213, "Xy7Q2monday", 1), tuesday = CrewKeys.Of(48213, "Pp0Ztuesday", 3);
        Assert.AreEqual(monday, tuesday);
        Assert.AreEqual("player 48213", monday);
        Assert.AreNotEqual(monday, CrewKeys.Of(91001, "Xy7Q2monday", 1), "another player's number is another player");
        Assert.AreEqual(CrewKeys.Of(7, null, 0), CrewKeys.Of(7, "hostingOnline", 0), "the host alone and the host online are one owner");
    }

    [Test]
    public void WithNoLastingNumberTheSignInThenTheClientDecide()
    {
        Assert.AreEqual("abc", CrewKeys.Of(0, "abc", 2));
        Assert.AreEqual("client 2", CrewKeys.Of(0, null, 2));
    }

    [Test]
    public void AnOldSavesCrewPlaceIsFoundByItsSignInOrItsNumber()
    {
        Assert.IsTrue(CrewKeys.Is("player 48213", 48213, "new", 1));
        Assert.IsTrue(CrewKeys.Is("oldSignIn", 48213, "oldSignIn", 1), "a save made in the same launch under the sign-in id");
        Assert.IsFalse(CrewKeys.Is("oldSignIn", 48213, "newSignIn", 1));
        Assert.IsFalse(CrewKeys.Is("", 48213, "", 1));
    }

    [Test]
    public void AnOldSavesRaftOwnersAreTheHostsOrNoOnes()
    {
        Assert.AreEqual("player 5", CrewKeys.OwnerFromSave("player 5", "player 9"));
        Assert.AreEqual("player 9", CrewKeys.OwnerFromSave("client 0", "player 9"), "the host's old key");
        Assert.IsNull(CrewKeys.OwnerFromSave("client 2", "player 9"), "another session's client number never comes back");
        Assert.IsNull(CrewKeys.OwnerFromSave("Xy7Q2oldSignIn", "player 9"), "an old sign-in id never comes back");
        Assert.IsNull(CrewKeys.OwnerFromSave("", "player 9"));
        Assert.IsNull(CrewKeys.OwnerFromSave("player 0", "player 9"));
    }
}
