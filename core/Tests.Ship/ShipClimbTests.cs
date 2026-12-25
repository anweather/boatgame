// The ship's rope ladders and the crow's nest (B264): each ladder made fast at both ends (its foot at the rail, its head at the mast under its lower yard or under the crow's nest's rim, within 0.1 m); climbed on its outboard face, so the climber's body is never in a mast, and the climber and the ladder are never in that mast's course, the square sail hung forward of its yard (B312: the mizzen's ladders lay forward of its mast, through its set course); the hands on rungs within reach of the shoulders, going hand over hand; a ladder taken from where one stands by it, on the deck or in the nest; and the eye's height in the nest and how far the horizon and a 10 m palm top are seen from there.
using NUnit.Framework;
using UnityEngine;

public class ShipClimbTests
{
    static float Rail(float z) => ShipParts.Half(z) - 0.05f;

    [Test]
    public void EveryLadderIsMadeFastAtItsFootAndItsHead()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            var l = ShipClimb.Of(i);
            var foot = ShipClimb.Foot(i);
            float footGap = new Vector2(Mathf.Abs(foot.x) - Rail(foot.z), foot.y - ShipParts.RailTop(foot.z)).magnitude;
            var head = ShipClimb.Head(i);
            float headGap;
            if (ShipClimb.ToTheNest(i))
            {
                float r = new Vector2(head.x, head.z - l.mast.z).magnitude;
                headGap = new Vector2(r - (ShipPlan.NestRadius + 0.04f), head.y - (ShipPlan.NestFloor - 0.12f)).magnitude;
            }
            else headGap = new Vector2(head.x, head.z - l.mast.z).magnitude - l.mast.diameter * 0.5f;
            TestContext.Out?.WriteLine($"the {l.mast.name}'s {(l.side < 0 ? "port" : "starboard")} ladder: its foot {footGap:0.00} m off the rail, its head {headGap:0.00} m off {(ShipClimb.ToTheNest(i) ? "the nest's rim" : "the mast")}, {ShipClimb.Length(i):0.0} m long, leaning {l.Lean:0} degrees");
            Assert.That(footGap, Is.LessThanOrEqualTo(0.1f), $"the {l.mast.name}'s ladder's foot at the rail");
            Assert.That(Mathf.Abs(headGap), Is.LessThanOrEqualTo(0.1f), $"the {l.mast.name}'s ladder's head at the mast");
            if (!ShipClimb.ToTheNest(i)) Assert.That(head.y, Is.LessThan(l.mast.yards[0].high), "under the lower yard");
        }
    }

    [Test]
    public void TheClimberIsNeverInAMastOrItsCourse()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            var m = ShipClimb.Of(i).mast;
            float yardZ = m.z + m.diameter * 0.5f + m.diameter * 0.45f * 0.5f;
            float nearestMast = float.MaxValue, nearestSail = float.MaxValue, ladderSail = float.MaxValue;
            for (float t = 0f; t <= ShipClimb.Top(i); t += 0.1f)
            {
                var feet = ShipClimb.FeetAt(i, t);
                var eyes = ShipClimb.EyesAt(i, t);
                for (float f = 0f; f <= 1f; f += 0.1f)
                {
                    var p = Vector3.Lerp(feet, eyes, f);
                    if (p.y < m.truck) nearestMast = Mathf.Min(nearestMast, new Vector2(p.x, p.z - m.z).magnitude - m.diameter * 0.5f);
                    if (InTheCourse(m, p)) nearestSail = Mathf.Min(nearestSail, yardZ - p.z);
                }
                var rung = ShipClimb.Foot(i) + ShipClimb.Along(i) * Mathf.Min(t, ShipClimb.Length(i));
                if (InTheCourse(m, rung)) ladderSail = Mathf.Min(ladderSail, yardZ - rung.z);
            }
            TestContext.Out?.WriteLine($"ladder {i} ({m.name}): the body at least {nearestMast:0.00} m off the mast, {nearestSail:0.00} m aft of its course, the ladder {ladderSail:0.00} m aft of it");
            Assert.That(nearestMast, Is.GreaterThan(0.15f), $"ladder {i}: never in the {m.name}");
            Assert.That(nearestSail, Is.GreaterThan(0.3f), $"ladder {i}: the climber never in the {m.name}'s course");
            Assert.That(ladderSail, Is.GreaterThan(0.3f), $"ladder {i}: never through the {m.name}'s course");
        }
    }

    static bool InTheCourse(ShipPlan.Mast m, Vector3 p) => p.y < m.yards[0].high && p.y > ShipPlan.MainDeck + ShipPlan.SailFoot && Mathf.Abs(p.x) < m.yards[0].length * 0.5f;

    [Test]
    public void TheHandsHoldRungsWithinReachGoingHandOverHand()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            int moves = 0, lastL = -1, lastR = -1;
            float farthest = 0f;
            for (float t = 0f; t <= ShipClimb.Top(i); t += 0.05f)
            {
                var eyes = ShipClimb.EyesAt(i, t);
                var face = Quaternion.LookRotation(ShipClimb.Facing(i));
                for (int h = 0; h < 2; h++)
                {
                    var shoulder = eyes + face * new Vector3(h == 0 ? -0.18f : 0.18f, -0.2f, -0.26f);
                    farthest = Mathf.Max(farthest, (ShipClimb.HandAt(i, t, h) - shoulder).magnitude);
                }
                int l = ShipClimb.RungOf(i, t, 0), r = ShipClimb.RungOf(i, t, 1);
                Assert.That(l % 2, Is.EqualTo(0), "the left hand on the even rungs");
                if (l != lastL && lastL >= 0) { moves++; Assert.That(l - lastL, Is.EqualTo(2)); }
                if (r != lastR && lastR >= 0) moves++;
                lastL = l;
                lastR = r;
            }
            TestContext.Out?.WriteLine($"ladder {i}: {moves} hand moves up it, a hand at most {farthest:0.00} m from its shoulder");
            Assert.That(farthest, Is.LessThan(Grips.Reach), "within an arm's reach");
            Assert.That(moves, Is.GreaterThan(ShipClimb.Rungs(i) * ShipClimb.Top(i) / ShipClimb.Length(i) * 0.7f), "hand over hand");
        }
    }

    [Test]
    public void ALadderIsTakenFromTheDeckByItAndFromTheNest()
    {
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            var stand = ShipClimb.StepOffAtFoot(i);
            var eyes = stand + Vector3.up * ShipPlan.Eye;
            Assert.IsTrue(ShipClimb.Taken(eyes, ShipClimb.Foot(i) + ShipClimb.Along(i) * 1f - eyes, out int got, out float t), $"ladder {i} taken from the deck");
            Assert.AreEqual(i, got);
            Assert.That(t, Is.EqualTo(0f).Within(0.01f), "from its foot");
            if (!ShipClimb.ToTheNest(i)) continue;
            var nest = ShipClimb.StepOffAtHead(i);
            Assert.That(ShipWalk.SurfaceAt(nest + Vector3.up * 0.01f, out float y), Is.True, "stepped off into the nest");
            Assert.That(y, Is.EqualTo(ShipPlan.NestFloor).Within(0.01f));
            Assert.IsFalse(ShipWalk.Blocked(nest, out var by), $"room to stand ({by.name})");
            var up = nest + Vector3.up * ShipPlan.Eye;
            Assert.IsTrue(ShipClimb.Taken(up, ShipClimb.Head(i) - up, out got, out t), $"ladder {i} taken from the nest");
            Assert.AreEqual(i, got);
            Assert.That(t, Is.EqualTo(ShipClimb.Top(i)).Within(0.01f), "from its head");
        }
    }

    [Test, Category("Smoke")]
    public void FromTheNestTheHorizonAndAPalmTopAreSeenFarther()
    {
        float r = WorldShapes.NewGameKm * 1000f;
        float Horizon(float h) => Mathf.Sqrt(2f * r * h + h * h);
        float nestEye = ShipPlan.NestFloor + ShipPlan.Eye - ShipPlan.Waterline, deckEye = ShipPlan.MainDeck + ShipPlan.Eye - ShipPlan.Waterline;
        TestContext.Out?.WriteLine($"the eye in the crow's nest {nestEye:0.0} m over the sea (on the main deck {deckEye:0.0}); the horizon {Horizon(nestEye) / 1000f:0.0} km off ({Horizon(deckEye) / 1000f:0.0} from the deck); a 10 m palm's top seen to {(Horizon(nestEye) + Horizon(10f)) / 1000f:0.0} km ({(Horizon(deckEye) + Horizon(10f)) / 1000f:0.0} from the deck), on the {WorldShapes.NewGameKm:0} km world");
        Assert.That(nestEye, Is.InRange(21f, 23f));
        Assert.That(Horizon(nestEye), Is.GreaterThan(Horizon(deckEye) * 2.2f), "the horizon more than twice as far");
    }
}
