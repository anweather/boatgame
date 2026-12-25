// The ship's crew seen at her lines (B363): a hand stands at rest by its mast; when her sail is raised it walks to the halyard, hauls while the line moves and a little after, and walks back; a sheet trimmed sends it to the sheet; a player holding the line takes its place and it is not drawn; read only from the sail's set and sheet, so two machines place the same hand alike, the guest at its own frame rate and given the sail's values only as they arrive (#1396).
using System.Collections.Generic;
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

    static (float set, float sheet) Ordered(double t)
    {
        float set = Mathf.Clamp01((float)(t - 1.0) * WheelOrders.HaulRate);
        if (t > 9.0) set = Mathf.Max(0.5f, 1f - (float)(t - 9.0) * WheelOrders.HaulRate);
        float sheet = 40f + Mathf.Clamp((float)(t - 5.0) * WheelOrders.TrimRate, 0f, 45f);
        return (set, sheet);
    }

    static List<(double t, ShipLineHands.Doing doing, Vector3 at)> Seen(double dt, int sentEvery, double seconds)
    {
        var h = Placed();
        var seen = new List<(double, ShipLineHands.Doing, Vector3)>();
        var got = Ordered(0.0);
        int steps = (int)System.Math.Round(seconds / dt);
        for (int s = 1; s <= steps; s++)
        {
            if (s % sentEvery == 0) got = Ordered(s * dt);
            h.Step(0, got.set, got.sheet, false, (float)dt);
            seen.Add((s * dt, h.hands[0].doing, h.hands[0].at));
        }
        return seen;
    }

    [Test]
    public void TwoMachinesAtTheirOwnFrameRatesWithTheSailSentInStepsPlaceTheSameHand()
    {
        const double Guest = 1.0 / 23.0;
        const int SentEvery = 3;
        const double Late = (SentEvery + 1) * Guest;
        var host = Seen(1.0 / 60.0, 1, 16.0);
        var guest = Seen(Guest, SentEvery, 16.0);
        var doings = new HashSet<ShipLineHands.Doing>();
        foreach (var g in guest)
        {
            var near = host.FindAll(x => x.t <= g.t + Guest + 1e-6 && x.t >= g.t - Late - 1e-6);
            doings.Add(g.doing);
            Assert.That(near.Exists(x => x.doing == g.doing), Is.True, $"{g.t:0.00} s: the guest's hand {g.doing}, the host's {near[near.Count / 2].doing} as late as the sail's values reach the guest");
            Assert.That(near.Exists(x => Vector3.Distance(x.at, g.at) < 0.1f), Is.True, $"{g.t:0.00} s: the guest's hand at {g.at}, the host's at {near[near.Count / 2].at}");
        }
        Assert.That(doings, Is.EquivalentTo(new[] { ShipLineHands.Doing.Resting, ShipLineHands.Doing.Walking, ShipLineHands.Doing.Hauling, ShipLineHands.Doing.Trimming }), "the run walks, hauls, trims and rests");
    }
}
