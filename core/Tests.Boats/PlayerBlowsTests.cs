// A pole's swing on a player's body (B299): it meets a body it passes through and misses one beside it, a fast chop pushes the body a little along the swing, and a blow hard enough knocks a player down only when the host lets players hurt players.
using NUnit.Framework;
using UnityEngine;

public class PlayerBlowsTests
{
    static readonly Vector3 Feet = new Vector3(0f, 0f, 2f), Eyes = new Vector3(0f, 1.6f, 2f);

    [Test]
    public void AChopThroughTheBodyMeetsItAndOneBesideItMisses()
    {
        Assert.IsTrue(PlayerBlows.Meets(new Vector3(-0.5f, 1.2f, 2f), new Vector3(0.5f, 1.0f, 2f), Feet, Eyes, out var at));
        Assert.AreEqual(1.1f, at.y, 0.05f);
        Assert.IsTrue(PlayerBlows.Meets(new Vector3(0f, 2.2f, 2f), new Vector3(0f, 1.7f, 2f), Feet, Eyes, out _));
        Assert.IsFalse(PlayerBlows.Meets(new Vector3(-0.5f, 1.2f, 2.5f), new Vector3(0.5f, 1.0f, 2.5f), Feet, Eyes, out _));
        Assert.IsFalse(PlayerBlows.Meets(new Vector3(0f, 2.4f, 2f), new Vector3(0f, 2.1f, 2f), Feet, Eyes, out _));
    }

    [Test]
    public void AFastChopPushesTheBodyAlongTheSwingAndASlowOneHardly()
    {
        var pole = HeldPole.Oar;
        var fast = PlayerBlows.Stagger(pole, new Vector3(12f, -3f, 0f), Vector3.right);
        var slow = PlayerBlows.Stagger(pole, new Vector3(2f, 0f, 0f), Vector3.right);
        TestContext.Out?.WriteLine($"an oar's chop at 12 m/s pushes the body {fast.magnitude:0.00} m/s, at 2 m/s {slow.magnitude:0.000} m/s");
        Assert.Greater(fast.x, 0.1f);
        Assert.AreEqual(0f, fast.y);
        Assert.Less(slow.magnitude, fast.magnitude * 0.25f);
        Assert.AreEqual(Vector3.zero, PlayerBlows.Stagger(pole, new Vector3(-5f, 0f, 0f), Vector3.right));
        var eased = PlayerBlows.Eased(fast, 1f);
        Assert.Less(eased.magnitude, fast.magnitude * 0.05f);
    }

    [Test]
    public void AKnockingBlowKnocksAPlayerDownOnlyWhenTheHostLetsPlayersHurtPlayers()
    {
        var pole = HeldPole.Oar;
        float hard = PlayerBlows.Blow(pole, new Vector3(12f, 0f, 0f), Vector3.right);
        float soft = PlayerBlows.Blow(pole, new Vector3(2f, 0f, 0f), Vector3.right);
        Assert.GreaterOrEqual(hard, HeldPole.KnocksFrom);
        Assert.Less(soft, HeldPole.KnocksFrom);
        Assert.IsFalse(PlayerBlows.Knocks(hard, 2, 1, false));
        Assert.IsTrue(PlayerBlows.Knocks(hard, 2, 1, true));
        Assert.IsFalse(PlayerBlows.Knocks(soft, 2, 1, true));
    }
}
