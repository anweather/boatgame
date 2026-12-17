// The plain sums a boat shares with the crew (CrewSums): a hop on a deck rises on 2.4 m/s and comes back to the deck, never through it, a kneeling crew's weight is 0.55 m over the deck, and each design's floor (Boat.Floor) is where the crew stand: just over a raft's awash deck, on a decked boat's deck, and inside every other hull between its bottom and its gunwale.
using NUnit.Framework;
using UnityEngine;

public class CrewSumsTests
{
    const float HopUp = 2.4f;

    [Test]
    public void AHopRisesAndComesBackToTheDeck()
    {
        float top = HopUp * HopUp / (2f * 9.81f);
        float landing = 2f * HopUp / 9.81f;
        Assert.AreEqual(0f, CrewSums.Hop(HopUp, 0f));
        Assert.AreEqual(top, CrewSums.Hop(HopUp, landing * 0.5f), 0.005f, "a hop's top is v squared over twice g");
        Assert.Greater(CrewSums.Hop(HopUp, landing * 0.25f), 0f);
        Assert.AreEqual(0f, CrewSums.Hop(HopUp, landing + 0.01f));
    }

    [Test]
    public void AHopNeverGoesBelowTheDeck()
    {
        for (float t = -1f; t < 3f; t += 0.01f)
            Assert.GreaterOrEqual(CrewSums.Hop(HopUp, t), 0f, $"at {t:0.00} s");
    }

    [Test]
    public void TheRaftsCrewStandOnItsAwashDeck()
    {
        var raft = BoatDesign.Raft;
        Assume.That(raft.awash);
        float floor = CrewSums.Floor(raft);
        Assert.GreaterOrEqual(floor, 0f);
        Assert.Less(floor, 0.1f);
    }

    [Test]
    public void ADeckedBoatsCrewStandOnHerDeck()
    {
        var ship = BoatDesign.Ship;
        Assume.That(ship.deckBelow, Is.GreaterThan(0f));
        Assert.AreEqual(-ship.deckBelow, CrewSums.Floor(ship), 1e-5f);
    }

    [TestCase("Canoe")]
    [TestCase("MotorCanoe")]
    [TestCase("Longship")]
    public void AnOpenHullsCrewStandInsideHerBetweenBottomAndGunwale(string name)
    {
        var d = name switch { "Canoe" => BoatDesign.Canoe, "MotorCanoe" => BoatDesign.MotorCanoe, _ => BoatDesign.Longship };
        Assume.That(d.awash, Is.False);
        Assume.That(d.deckBelow, Is.EqualTo(0f));
        float floor = CrewSums.Floor(d);
        Assert.Less(floor, 0f, "below the gunwale");
        Assert.Greater(floor, -d.depth, "above her bottom");
    }

    [Test]
    public void AKneelingCrewsWeightIsFiftyFiveCentimetresOverTheDeck()
    {
        Assert.AreEqual(0.55f, CrewSums.KneelHigh, 1e-6f, "Boats/CLAUDE.md: the middle 0.55 m over the deck as they kneel");
    }
}
