using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The crew as a player sees them at work: a hop goes up and comes down; the feet stand on the raft's logs and down in a canoe's bottom; while the world is hurried their hands keep a body's pace and are back with the work soon after; a line of sight is cut only by the cloth it goes through; the ship's hand at a halyard faces it, hauls with moving arms, and stands inboard of a sheet on either side; a hand on a rope slides along it and never past its reach.
public class CrewAtWorkTests
{
    [Test]
    public void AHopGoesUpAndComesDown()
    {
        Assert.AreEqual(0f, CrewSums.Hop(3f, 0f));
        Assert.AreEqual(0.46f, CrewSums.Hop(3f, 0.3f), 0.01f, "at its top, under half a metre");
        Assert.Less(CrewSums.Hop(3f, 0.55f), 0.2f, "coming down");
        Assert.AreEqual(0f, CrewSums.Hop(3f, 0.7f), "landed, and not through the deck");
    }

    [Test]
    public void TheFeetStandOnARaftsLogsDownInACanoeAndOnADeckWhereThereIsOne()
    {
        Assert.AreEqual(0.02f, CrewSums.Floor(BoatDesign.Raft));
        Assert.AreEqual(-0.29f, CrewSums.Floor(BoatDesign.Canoe), 0.01f);
        Assert.AreEqual(-0.3f, CrewSums.Floor(new BoatDesign { depth = 1f, deckBelow = 0.3f }));
    }

    [Test]
    public void HurriedTheHandsKeepABodysPaceAndAreBackWithTheWorkSoonAfter()
    {
        float shown = 0f, done = 0f, behind = 0f;
        for (int i = 0; i < 40; i++)
        {
            float was = done - behind;
            done += 0.01f * 6f;
            behind = CrewSums.Behind(behind, 0.01f * 6f, 0f, 6f, 0.02f);
            shown = done - behind;
            Assert.AreEqual(0.01f, shown - was, 1e-4f, "a sixth of the hurried work, as at any other time");
        }
        Assert.That(CrewSums.Behind(0.4f, 0.01f, 1f, 1f, 0.5f), Is.InRange(0.1f, 0.2f), "half a second on, a third of it is left");
        Assert.AreEqual(0f, CrewSums.Behind(0.4f, 0.01f, 1f, 1f, 5f), 1e-3f);
        Assert.AreEqual(-0.4f, CrewSums.Behind(0.6f, 0f, 1f, 6f, 0f), 1e-5f, "more than half a stroke behind is caught up the short way");
        Assert.AreEqual(1f, CrewSums.BodyPace(0.5f), "never slower than they move");
    }

    static Vector3[] Cloth(int across, int up)
    {
        var points = new Vector3[(across + 1) * (up + 1)];
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= across; i++) points[j * (across + 1) + i] = new Vector3(5f + i, 2f + j, 10f);
        return points;
    }

    [Test]
    public void ALineOfSightIsCutOnlyByTheClothItGoesThrough()
    {
        var cloth = Cloth(3, 2);
        float Cut(float x, float y, float to = 13f) => CrewSums.GridCut(new Vector3(x, y, 9f), new Vector3(x, y, to), cloth, 3, 2);
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(0.25f, Cut(5.2f + i, 2.2f + j), 1e-4f, $"panel {i}, {j}, its lower half");
                Assert.AreEqual(0.25f, Cut(5.8f + i, 2.8f + j), 1e-4f, $"panel {i}, {j}, its upper half");
            }
        foreach (var (x, y) in new[] { (4.8f, 3f), (8.2f, 3f), (6.5f, 1.8f), (6.5f, 4.2f) })
            Assert.IsTrue(float.IsPositiveInfinity(Cut(x, y)), $"past its edge at {x}, {y}");
        Assert.IsTrue(float.IsPositiveInfinity(Cut(6.5f, 3.2f, 9.9f)), "it ends short of the cloth");
        Assert.IsTrue(float.IsPositiveInfinity(Cut(6.5f, 3.2f, 5f)), "it goes the other way");
        Assert.IsTrue(float.IsPositiveInfinity(CrewSums.GridCut(Vector3.zero, Vector3.forward, null, 3, 2)), "no sail");
        Assert.IsTrue(float.IsPositiveInfinity(CrewSums.GridCut(Vector3.zero, Vector3.forward, new Vector3[4], 3, 2)));
    }

    [Test]
    public void TheHandAtTheHalyardFacesItAndHaulsWithMovingArms()
    {
        var hands = new ShipLineHands(1);
        hands.Place(0, new Vector3(0.1f, 1f, 2f), new Vector3(3f, 0f, 0f), -0.5f);
        var hand = hands.hands[0];
        const float dt = 1f / 60f;
        hands.Step(0, 0f, 40f, false, dt);
        Assert.AreEqual(0f, ShipLineHands.ArmsUp(hand), "at rest, the arms are down");
        float low = 1f, high = 0f, set = 0f;
        bool walked = false;
        for (float t = 0f; t < 4f; t += dt)
        {
            set += 0.2f * dt;
            hands.Step(0, set, 40f, false, dt);
            if (hand.doing == ShipLineHands.Doing.Walking)
            {
                walked = true;
                Assert.Greater(Vector3.Dot(hand.facing, hand.halyard - hand.at + hand.facing * 0.1f), 0f, "it looks where it walks");
            }
            if (hand.doing != ShipLineHands.Doing.Hauling) continue;
            Assert.Less(Vector3.Angle(hand.facing, new Vector3(0f, 0f, 1f)), 1f, "facing the mast's line, level");
            low = Mathf.Min(low, ShipLineHands.ArmsUp(hand));
            high = Mathf.Max(high, ShipLineHands.ArmsUp(hand));
        }
        Assert.IsTrue(walked);
        Assert.AreEqual(0f, low, 0.02f, "hand over hand: down");
        Assert.AreEqual(1f, high, 0.02f, "and up");
        hands.Step(0, set, 40f, true, dt);
        Assert.Less((hand.at - hand.rest).magnitude, 1e-4f, "a player has the line: back in its place at once");
        Assert.IsFalse(hand.Shown);
    }

    [Test]
    public void TheHandAtASheetStandsInboardOfItOnEitherSide()
    {
        var hands = new ShipLineHands(2);
        hands.Place(0, Vector3.zero, new Vector3(3f, 0f, 1f), -0.5f);
        hands.Place(1, Vector3.zero, new Vector3(-3f, 0f, 1f), -0.5f);
        Assert.AreEqual(2.45f, hands.hands[0].sheet.x, 1e-4f);
        Assert.AreEqual(-2.45f, hands.hands[1].sheet.x, 1e-4f);
    }

    [Test]
    public void AHandOnARopeSlidesAlongItAsItIsWorkedAndNeverPastItsReach()
    {
        Vector3 a = new Vector3(1f, 1f, 2f), b = new Vector3(4f, 1f, 2f), shoulder = new Vector3(2f, 1.4f, 2f);
        Assert.AreEqual(new Vector3(2f, 1f, 2f), Grips.Nearest(a, b, shoulder));
        Assert.AreEqual(a, Grips.Nearest(a, b, new Vector3(-5f, 0f, 0f)), "no further than the rope's end");
        float least = float.MaxValue, most = float.MinValue;
        for (float worked = 0f; worked < Grips.Stroke; worked += 0.01f)
        {
            var hand = Grips.Hand(Grips.Kind.Line, a, b, shoulder, worked);
            Assert.AreEqual(1f, hand.y, 1e-4f, "on the rope");
            Assert.LessOrEqual((hand - shoulder).magnitude, Grips.Reach + 1e-3f);
            least = Mathf.Min(least, hand.x);
            most = Mathf.Max(most, hand.x);
        }
        Assert.That(most - least, Is.InRange(0.4f, 0.46f), "a hand's stroke along it");
        Assert.AreEqual(2f, (least + most) * 0.5f, 0.02f, "before the shoulder and past it alike");
        Assert.Less(Grips.Hauled(0.3f), Grips.Hauled(0.1f), "drawn in as it is hauled");
        Assert.AreEqual(new Vector3(2f, 1f, 2f), Grips.Hand(Grips.Kind.Bar, a, b, shoulder, 0.2f), "a bar is held where it is taken");
        var far = Grips.Hand(Grips.Kind.Line, a, b, shoulder + Vector3.up * 5f, 0f, Grips.Reach, true);
        Assert.AreEqual(Grips.Reach, (far - shoulder - Vector3.up * 5f).magnitude, 1e-3f, "a loose rope comes to the hand");
    }
}
