// Whether one player's harm reaches another (D24, B492): the host's one setting covers every harm a player does another (a hook's or an oar's blow, a lightning charm's bolt), a player's own charm still reaches its caster, and what no player cast (the world's own) is never held back.
using NUnit.Framework;

public class PlayerHarmTests
{
    [Test]
    public void AnotherPlayersHarmReachesYouOnlyWhenTheHostLetsPlayersHurtPlayers()
    {
        Assert.IsFalse(PlayerHarm.Hurts(by: 2, struck: 1, playersHurtPlayers: false));
        Assert.IsTrue(PlayerHarm.Hurts(by: 2, struck: 1, playersHurtPlayers: true));
    }

    [Test]
    public void YourOwnCharmReachesYouWhateverTheSetting()
    {
        Assert.IsTrue(PlayerHarm.Hurts(by: 1, struck: 1, playersHurtPlayers: false));
        Assert.IsTrue(PlayerHarm.Hurts(by: 1, struck: 1, playersHurtPlayers: true));
    }

    [Test]
    public void WhatNoPlayerCastHurtsWhateverTheSetting()
    {
        Assert.IsTrue(PlayerHarm.Hurts(PlayerHarm.NoPlayer, struck: 1, playersHurtPlayers: false));
        Assert.IsTrue(PlayerHarm.Hurts(PlayerHarm.NoPlayer, struck: PlayerHarm.NoPlayer, playersHurtPlayers: false));
    }

    [Test]
    public void ACasterNotHeardIsAnotherPlayer()
    {
        Assert.IsFalse(PlayerHarm.Hurts(PlayerHarm.NotHeard, struck: 0, playersHurtPlayers: false));
        Assert.IsTrue(PlayerHarm.Hurts(PlayerHarm.NotHeard, struck: 0, playersHurtPlayers: true));
    }
}
