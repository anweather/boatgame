using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The driftwood fire's plain rules (#1662): off by default; three pieces close together and two rubbed long enough catch, never in rain; it burns by its wood and dies in rain; it is seen less far than the village's, its smoke by day only and further with weed on it.
public class BeachFireTests
{
    static readonly Air Clear = Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, 0f, 0f, 0f, Color.white);

    [Test]
    public void ItIsOffUnlessAskedFor() => Assert.IsFalse(BeachFire.On);

    [Test]
    public void ThreePiecesTogetherAreLaidAndTwoOrAScatterAreNot()
    {
        var two = new List<Vector2> { Vector2.zero, new(0.4f, 0f) };
        Assert.IsFalse(BeachFire.Laid(two));
        Assert.IsFalse(BeachFire.Laid(new List<Vector2>(two) { new(3f, 0f) }));
        Assert.IsTrue(BeachFire.Laid(new List<Vector2>(two) { new(0f, 0.5f) }));
    }

    [Test]
    public void TwoPiecesRubbedForItsTimeCatchAndRestingCoolsThem()
    {
        float heat = 0f;
        for (int i = 0; i < 21; i++) heat = BeachFire.Rubbed(heat, true, 0.5f, 0f, 1f);
        Assert.IsTrue(BeachFire.Catches(heat, true));
        Assert.IsFalse(BeachFire.Catches(heat, false), "nothing laid to catch");
        Assert.Less(BeachFire.Rubbed(0.5f, true, 0.1f, 0f, 1f), 0.5f, "hands hardly moving");
        Assert.Less(BeachFire.Rubbed(0.5f, false, 0.5f, 0f, 1f), 0.5f, "one piece");
        Assert.Less(BeachFire.Rubbed(0.5f, true, 0.5f, 0.5f, 1f), 0.5f, "in rain");
    }

    [Test]
    public void ThreePiecesOutlastTheRaftsPassageAndRainPutsItOut()
    {
        float fuel = 0f;
        for (int i = 0; i < BeachFire.Pieces; i++) fuel = BeachFire.Fed(fuel);
        Assert.Greater(fuel, 2836f / BoatPace.Raft, "the middle parting's way, unhurried");
        Assert.AreEqual(BeachFire.MostPieces * BeachFire.PieceBurns, BeachFire.Fed(1e6f), 1e-3f);
        Assert.AreEqual(fuel - 60f, BeachFire.Burnt(fuel, 0f, 60f), 0.1f);
        for (int s = 0; s < 120; s++) fuel = BeachFire.Burnt(fuel, 1f, 1f);
        Assert.Less(BeachFire.Flame(fuel), 0.5f, "two minutes of steady rain");
    }

    [Test]
    public void ItsGlowIsForTheDarkAndItsSmokeForTheDay()
    {
        float glow = BeachFire.GlowSeen(1f, true), smoke = BeachFire.SmokeSeen(1f, false, false, Clear), weed = BeachFire.SmokeSeen(1f, true, false, Clear);
        Assert.AreEqual(1575f, glow, 1f);
        Assert.Less(glow, BeachFire.VillageSeen);
        Assert.AreEqual(0f, BeachFire.GlowSeen(1f, false));
        Assert.AreEqual(0f, BeachFire.SmokeSeen(1f, true, true, Clear));
        Assert.Greater(weed, smoke);
        Assert.Greater(weed, 2000f);
        Assert.AreEqual(100f, BeachFire.GlowSeenInFog(1f, 40f), 1e-3f);
    }

    [Test]
    public void ThickAirHidesTheSmoke()
    {
        var thick = Air.Of(Air.Clear, 1f, 1f, 0.9f, 0f, 0f, 0f, 0f, Color.white);
        Assert.Less(BeachFire.SmokeSeen(1f, true, false, thick), BeachFire.SmokeSeen(1f, true, false, Clear));
    }
}
