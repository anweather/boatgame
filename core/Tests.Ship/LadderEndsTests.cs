using NUnit.Framework;
using UnityEngine;

// The ends of the ship's ladders (B264): at the foot the climber's feet are at the rail and at the top they stop below the head, or over the nest's rim where the ladder goes to the nest; one steps off only there, at the top into the middle of the nest's floor; the body hangs outboard of the ladder all the way; and a hand that cannot reach its own rung takes the nearest it can.
public class LadderEndsTests
{
    [Test]
    public void OneStepsOffOnlyAtTheTopAndTheFoot()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            float top = ShipClimb.Top(i);
            Assert.IsTrue(ShipClimb.AtTheFoot(0f));
            Assert.IsFalse(ShipClimb.AtTheTop(i, 0f), $"ladder {i}");
            Assert.IsFalse(ShipClimb.AtTheFoot(top * 0.5f) || ShipClimb.AtTheTop(i, top * 0.5f), $"ladder {i}, half way up");
            Assert.IsTrue(ShipClimb.AtTheTop(i, top), $"ladder {i}");
            Assert.IsFalse(ShipClimb.AtTheFoot(top));
            float eyesOver = ShipClimb.EyesAt(i, top).y - ShipClimb.Head(i).y;
            if (ShipClimb.ToTheNest(i)) Assert.That(eyesOver, Is.InRange(0.2f, 0.6f), $"ladder {i}: the eyes over the nest's rim");
            else Assert.That(eyesOver, Is.InRange(-0.4f, 0f), $"ladder {i}: the head clear under the yard");
            Assert.AreEqual(ShipClimb.EyesAt(i, top), ShipClimb.EyesAt(i, top + 5f), "climbing on goes no higher");
            Assert.AreEqual(ShipClimb.FeetAt(i, 0f), ShipClimb.FeetAt(i, -5f), "nor down past its foot");
            Assert.AreEqual(ShipClimb.Foot(i).y, ShipClimb.FeetAt(i, 0f).y, 0.2f, "the feet at the rail");
        }
    }

    [Test]
    public void TheBodyHangsOutboardOfTheLadder()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
            for (float t = 0f; t <= ShipClimb.Top(i) - ShipClimb.EyesUp; t += 0.5f)
            {
                float side = ShipClimb.Of(i).side;
                Vector3 feet = ShipClimb.FeetAt(i, t), rung = ShipClimb.Foot(i) + ShipClimb.Along(i) * t;
                Assert.Greater((feet - rung).x * side, 0.05f, $"ladder {i} at {t}");
                Vector3 eyes = ShipClimb.EyesAt(i, t), by = ShipClimb.Foot(i) + ShipClimb.Along(i) * (t + ShipClimb.EyesUp);
                Assert.Greater((eyes - by).x * side, 0.05f, $"ladder {i}, the eyes at {t}");
            }
    }

    [Test]
    public void FromTheTopOneStepsOntoTheNestsFloorBesideItsMast()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            if (!ShipClimb.ToTheNest(i)) continue;
            var on = ShipClimb.StepOffAtHead(i);
            var mast = ShipClimb.Of(i).mast;
            Assert.AreEqual(ShipPlan.NestFloor, on.y);
            Assert.AreEqual(0.9f, new Vector2(on.x, on.z - mast.z).magnitude, 1e-3f, "within the nest's rail, off its mast");
            Assert.Greater(on.x * ShipClimb.Of(i).side, 0f, "on the side one came up");
        }
    }

    [Test]
    public void AHandThatCannotReachItsRungTakesTheNearest()
    {
        const int ladder = 0;
        var shoulder = ShipClimb.EyesAt(ladder, 0f);
        for (int hand = 0; hand < 2; hand++)
        {
            var want = ShipClimb.HandAt(ladder, 2f, hand);
            Assert.AreEqual(want, ShipClimb.HandWithin(ladder, 2f, hand, want, 0.6f), "in reach, its own");
            var got = ShipClimb.HandWithin(ladder, 2f, hand, shoulder, 0.6f);
            Assert.Less((got - shoulder).magnitude, 0.6f, $"hand {hand}");
        }
    }
}
