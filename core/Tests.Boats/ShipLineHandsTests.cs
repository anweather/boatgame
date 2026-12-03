// The ship's crew seen at her lines (B363): a hand stands at rest by its mast; when her sail is raised it walks to the halyard, hauls while the line moves and a little after, and walks back; a sheet trimmed sends it to the sheet; a player holding the line takes its place and it is not drawn; read only from the sail's set and sheet, so two machines given the same values place the same hand alike.
using NUnit.Framework;
using UnityEngine;

public class ShipLineHandsTests
{
    const float Dt = 1f / 60f;

    static ShipLineHands Placed()
    {
        var h = new ShipLineHands(1);
        h.Place(0, new Vector3(0.12f, 0.1f, 2f), new Vector3(3.2f, -0.6f, 0.4f), -0.6f);
        return h;
    }

    static void Run(ShipLineHands h, float seconds, ref float set, float setTo, ref float sheet, float sheetTo, bool held = false)
    {
        for (float t = 0f; t < seconds; t += Dt)
        {
            set = Mathf.MoveTowards(set, setTo, WheelOrders.HaulRate * Dt);
            sheet = Mathf.MoveTowards(sheet, sheetTo, WheelOrders.TrimRate * Dt);
            h.Step(0, set, sheet, held, Dt);
        }
    }

    [Test]
    public void SailAskedForTheHandWalksToTheHalyardHaulsAndWalksBack()
    {
        var h = Placed();
        float set = 0f, sheet = 40f;
        Run(h, 1f, ref set, 0f, ref sheet, 40f);
        var hand = h.hands[0];
        Assert.AreEqual(ShipLineHands.Doing.Resting, hand.doing);
        Assert.Less(Vector3.Distance(hand.at, hand.rest), 0.01f);
        bool walked = false, hauled = false;
        for (float t = 0f; t < 3f; t += Dt)
        {
            set = Mathf.MoveTowards(set, 1f, WheelOrders.HaulRate * Dt);
            h.Step(0, set, sheet, false, Dt);
            walked |= hand.doing == ShipLineHands.Doing.Walking;
            hauled |= hand.doing == ShipLineHands.Doing.Hauling;
        }
        Assert.IsTrue(walked, "walked to the halyard");
        Assert.IsTrue(hauled, "hauled");
        Assert.Less(Vector3.Distance(hand.at, hand.halyard), 0.01f);
        Run(h, 6f, ref set, 1f, ref sheet, 40f);
        Assert.AreEqual(ShipLineHands.Doing.Resting, hand.doing, "back at rest once the sail is up");
        Assert.Less(Vector3.Distance(hand.at, hand.rest), 0.01f);
    }

    [Test]
    public void ASheetTrimmedSendsTheHandToTheSheet()
    {
        var h = Placed();
        float set = 1f, sheet = 40f;
        Run(h, 1f, ref set, 1f, ref sheet, 40f);
        Run(h, 2.5f, ref set, 1f, ref sheet, 85f);
        var hand = h.hands[0];
        Assert.Less(Vector3.Distance(hand.at, hand.sheet), Vector3.Distance(hand.at, hand.rest), "toward the sheet");
    }

    [Test]
    public void APlayerHoldingTheLineTakesTheHandsPlace()
    {
        var h = Placed();
        float set = 0f, sheet = 40f;
        Run(h, 2f, ref set, 1f, ref sheet, 40f, held: true);
        Assert.IsFalse(h.hands[0].Shown);
        Run(h, 0.1f, ref set, 1f, ref sheet, 40f);
        Assert.IsTrue(h.hands[0].Shown);
    }

    [Test]
    public void TwoMachinesGivenTheSameLinesPlaceTheSameHand()
    {
        var a = Placed();
        var b = Placed();
        float set = 0f, sheet = 40f;
        for (float t = 0f; t < 8f; t += Dt)
        {
            set = Mathf.MoveTowards(set, t < 4f ? 1f : 0.5f, WheelOrders.HaulRate * Dt);
            a.Step(0, set, sheet, false, Dt);
            b.Step(0, set, sheet, false, Dt);
            Assert.AreEqual(a.hands[0].at, b.hands[0].at);
            Assert.AreEqual(a.hands[0].doing, b.hands[0].doing);
        }
    }
}
