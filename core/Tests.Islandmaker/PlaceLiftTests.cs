// The lift one arrives by (PlaceLift): it never goes down again, sets out where it says and ends at its head without a jolt, its barrel comes down as it goes up; the basket is a piece of its place's plan by its name, and nothing of the rock stands in its way.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PlaceLiftTests
{
    static readonly PlaceLift lift = PlaceList.Find(PeakHanging.Key).lift;

    [Test]
    public void ItRisesWithoutAStopOrAJolt()
    {
        Assert.AreEqual(PlaceLift.Rise, PlaceLift.Down(0f), 0.01f);
        Assert.AreEqual(0f, PlaceLift.Down(PlaceLift.Lasts), 0.01f);
        const float dt = 1f / 60f;
        float speed = (PlaceLift.Down(0f) - PlaceLift.Down(dt)) / dt, most = 0f;
        for (float s = dt; s < PlaceLift.Lasts; s += dt)
        {
            float now = (PlaceLift.Down(s) - PlaceLift.Down(s + dt)) / dt;
            Assert.GreaterOrEqual(now, -0.02f, $"it sinks at {s}");
            if (Mathf.Abs(s - PlaceLift.Grey) > 0.1f) Assert.Less(Mathf.Abs(now - speed), 0.6f, $"it jolts at {s}");
            speed = now;
            most = Mathf.Max(most, now);
        }
        Assert.That(most, Is.InRange(8f, 25f));
        Assert.Less(speed, 0.2f, "it stops with a jolt at its head");
    }

    [Test]
    public void TheBarrelGoesDownAsTheBasketComesUp()
    {
        foreach (float s in new[] { 0f, 20f, 50f, PlaceLift.Lasts })
            Assert.AreEqual(lift.basketAt.y + lift.barrelAt.y - PlaceLift.Rise, lift.BasketAt(s).y + lift.BarrelAt(s).y, 0.01f);
        Assert.AreEqual(lift.basketAt, lift.BasketAt(PlaceLift.Lasts));
    }

    [Test]
    public void ItCarriesOnlyWhoStandsInIt()
    {
        foreach (var inside in new[] { Vector3.zero, new Vector3(1f, 0.02f, -1f), new Vector3(0f, 1.2f, 0f) }) Assert.IsTrue(lift.Holds(inside), $"{inside}");
        foreach (var outside in new[] { new Vector3(0f, 0f, 1.6f), new Vector3(0f, -3f, 0f), new Vector3(-40f, 0f, 3f), new Vector3(0f, 742f, 0f) }) Assert.IsFalse(lift.Holds(outside), $"{outside}");
    }

    [Test]
    public void ItsPiecesAreInThePlanAndItsWayIsClear()
    {
        var plan = PlaceList.Find(PeakHanging.Key).Plan;
        foreach (string piece in new[] { lift.basket, lift.barrel }) Assert.AreEqual(1, plan.pieces.Count(p => p.recipe.type == piece), piece);
        var spot = TownSpots.Of(PeakHanging.Key).Value;
        for (float s = 0f; s <= PlaceLift.Lasts; s += 0.25f)
            foreach (var at in new[] { lift.BasketAt(s), lift.BarrelAt(s) })
                for (int k = 0; k < 4; k++)
                {
                    var p = at + new Vector3(k % 2 == 0 ? -1.3f : 1.3f, 1f, k / 2 == 0 ? -1.3f : 1.3f);
                    Assert.Less(PeakRock.Rock(p), -0.5f, $"rock in the lift's way {-PlaceLift.Down(s)} m down");
                }
    }
}
