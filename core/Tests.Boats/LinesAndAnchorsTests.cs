using NUnit.Framework;
using UnityEngine;

// The lines a hand works and what they hold: the stone is let go, lies on the bed, holds a third as much on a short line and comes up again as it is hauled; over water deeper than its line a boat with a cone bends that on instead; a line taken in or shown is as it was left; a boat at her post is pulled back only once her line is taut; and the harpoon's line tows the ship to a rock and lets her go when it is cut.
public class LinesAndAnchorsTests
{
    const float Step = 0.02f;

    static float Work(Anchor anchor, PlainBody body, float work, float bed, float seconds, System.Func<bool> until = null)
    {
        float t = 0f;
        for (; t < seconds && (until == null || !until()); t += Step) anchor.Step(body, work, _ => bed, Step);
        return t;
    }

    [Test]
    public void TheStoneIsLetGoLiesOnTheBedAndComesUpAsItIsHauled()
    {
        var anchor = new Anchor { cleat = new Vector3(0f, 0.2f, 2f) };
        var body = new PlainBody { mass = 820f };
        Work(anchor, body, 1f, -5f, 10f, () => anchor.OnBed);
        Assert.IsTrue(anchor.Holding, "it has found the bottom");
        Assert.AreEqual(-4.85f, anchor.Stone.y, 0.01f);
        Work(anchor, body, 1f, -5f, 10f, () => anchor.Out >= 12f);
        float before = anchor.Out;
        float hauled = Work(anchor, body, -1f, -5f, 30f, () => !anchor.OnBed);
        Assert.Less(anchor.Out, before);
        Assert.That(hauled, Is.InRange(3f, 6f), "six metres of slack at a hand's pace");
        Assert.Greater(anchor.Out, 4f, "it breaks out with the line up and down, not before the slack is in");
        Work(anchor, body, -1f, -5f, 30f, () => anchor.Out <= 0f);
        Assert.AreEqual(0f, anchor.Out, "aboard");
        Assert.IsFalse(anchor.Holding);
    }

    [Test]
    public void TheStoneHoldsAThirdAsMuchOnAShortLineAsOnThreeDepthsOfIt()
    {
        static float Holds(float line)
        {
            var anchor = new Anchor();
            anchor.Restore(new Vector3(0f, -5f, line), line, true);
            anchor.Step(new PlainBody { mass = 820f }, 0f, _ => -5.15f, Step);
            return anchor.Holds;
        }
        Assert.AreEqual(820f * 5f, Holds(16f), 1f, "three depths out");
        Assert.AreEqual(820f * 5f * 0.3f, Holds(5.5f), 1f, "nearly straight down");
        Assert.That(Holds(10f), Is.InRange(820f * 5f * 0.4f, 820f * 5f * 0.8f), "two depths");
    }

    [Test]
    public void NoMoreThanThirtySixMetresOfLineRunsOutAndOverDeeperWaterTheStoneHangs()
    {
        var anchor = new Anchor();
        Work(anchor, new PlainBody { mass = 820f }, 1f, -80f, 12f);
        Assert.AreEqual(36f, anchor.Out, 1e-3f);
        Assert.IsFalse(anchor.OnBed);
        Assert.AreEqual(-36f, anchor.Stone.y, 1e-3f);
        anchor.Restore(Vector3.zero, 90f, true);
        Assert.AreEqual(36f, anchor.Out, "a save with more line than she has");
        anchor.Restore(Vector3.zero, 0f, true);
        Assert.IsFalse(anchor.OnBed, "with none out the stone is aboard");
    }

    [Test]
    public void AnAnchorTakenInHoldsNothing()
    {
        var stone = new Anchor();
        stone.Restore(new Vector3(0f, -5f, 30f), 10f, true);
        var body = new PlainBody { mass = 820f };
        stone.Step(body, 0f, _ => -5.15f, Step);
        Assert.Greater(stone.Pull, 0f);
        Assert.IsTrue(stone.Dragging);
        stone.Stow();
        Assert.AreEqual((0f, false, false, 0f), (stone.Out, stone.OnBed, stone.Dragging, stone.Pull));

        var cone = new SeaAnchor(BoatDesign.Ship);
        cone.Restore(new Vector3(0f, -2f, 900f), 500f);
        Assert.AreEqual(BoatDesign.Ship.seaAnchorLine, cone.Out, "no more line than she has");
        cone.Step(new PlainBody { mass = 143000f }, 0f, _ => 0f, Step);
        Assert.Greater(cone.Pull, 0f);
        cone.Stow();
        Assert.AreEqual((0f, false, 0f), (cone.Out, cone.Taut, cone.Pull));
        Assert.IsFalse(cone.Streamed);
    }

    [Test]
    public void AnotherPlayersCopyShowsTheAnchorAndTheConeWhereTheyLie()
    {
        var stone = new Anchor();
        stone.Show(new Vector3(3f, -6f, 4f), 14f, true);
        Assert.AreEqual((new Vector3(3f, -6f, 4f), 14f, true, true), (stone.Stone, stone.Out, stone.OnBed, stone.Holding));
        var cone = new SeaAnchor(BoatDesign.Canoe);
        cone.Show(new Vector3(1f, -2f, 20f), 18f, true);
        Assert.AreEqual((new Vector3(1f, -2f, 20f), 18f, true, true), (cone.Cone, cone.Out, cone.Taut, cone.Streamed));
    }

    [Test]
    public void TheConeIsBentOnOnlyWhereTheStoneFindsNoBottomAndOnlyByABoatThatHasOne()
    {
        static bool Cone(BoatDesign d, float deep)
        {
            var body = new PlainBody { mass = d.mass };
            var step = new BoatStep(d, d.sailArea, BoatFireTests.WaterOf(d), new System.Collections.Generic.List<ICrew>(), body, _ => 0f, _ => -deep, _ => Vector3.zero);
            return step.BendsOnTheCone(d, Vector3.zero);
        }
        Assert.IsFalse(Cone(BoatDesign.Canoe, 20f), "in twenty metres the stone holds");
        Assert.IsTrue(Cone(BoatDesign.Canoe, 60f));
        Assert.IsFalse(Cone(BoatDesign.Raft, 60f), "a raft has no cone");
    }

    [Test]
    public void ABoatAtHerPostIsPulledBackOnlyOnceHerLineIsTaut()
    {
        static Vector3 Pull(float off, Vector3 going)
        {
            var d = BoatDesign.Raft;
            var body = new PlainBody { mass = 800f, position = new Vector3(0f, 50f, 0f), velocity = going };
            var step = new BoatStep(d, 0f, BoatFireTests.WaterOf(d), new System.Collections.Generic.List<ICrew>(), body, _ => 0f, _ => -100f, _ => going)
            {
                tied = true,
                tieLength = 4f,
                post = new Vector3(off, 50f, 0f),
            };
            step.Step(d, 0f, 0f, 0f, 0, true, Step);
            return body.Force;
        }
        Assert.AreEqual(0f, Pull(3.9f, Vector3.zero).x, 1e-3f, "slack");
        Assert.AreEqual(800f * 6f * 0.5f, Pull(4.5f, Vector3.zero).x, 1f, "half a metre past her line's end");
        Assert.Greater(Pull(4.5f, new Vector3(-0.2f, 0f, 0f)).x, Pull(4.5f, Vector3.zero).x, "harder while she still goes away");
    }

    static readonly Vector3 Rock = new Vector3(0f, 2f, 40f);

    static HarpoonGun InARock(PlainBody ship)
    {
        var gun = new HarpoonGun();
        HarpoonGun.Strikes strikes = (Vector3 from, Vector3 to, out IBody body, out Vector3 at) =>
        {
            body = null;
            at = Rock;
            return to.z >= Rock.z;
        };
        gun.Fire(ship.position, Vector3.forward, Vector3.zero);
        for (int i = 0; i < 200 && gun.Now == HarpoonGun.State.Flying; i++) gun.Step(ship, Vector3.zero, 0f, strikes, Step);
        return gun;
    }

    [Test]
    public void AHarpoonInARockTowsTheShipToItAndCutFreeLetsHerGo()
    {
        var ship = new PlainBody { mass = 30000f, position = new Vector3(0f, 8f, 0f) };
        var gun = InARock(ship);
        Assert.IsTrue(gun.HeldFast);
        Assert.AreEqual(Rock, gun.HarpoonAt);
        ship.position = new Vector3(0f, 2f, 40f - 61f);
        ship.Pushes.Clear();
        gun.Step(ship, Vector3.zero, 0f, null, Step);
        Assert.AreEqual(30000f * 6f, ship.Force.z, 100f, "a metre past the line's sixty");
        Assert.AreEqual(61f, gun.Out, 1e-3f);
        ship.velocity = new Vector3(0f, 0f, -1f);
        ship.Pushes.Clear();
        gun.Step(ship, Vector3.zero, 0f, null, Step);
        Assert.Greater(ship.Force.z, 30000f * 7f, "harder while she draws away");
        gun.Wind(4f);
        Assert.AreEqual(HarpoonGun.State.Holding, gun.Now, "it cannot be wound with the harpoon fast");
        gun.Cut();
        ship.Pushes.Clear();
        gun.Step(ship, Vector3.zero, 0f, null, Step);
        Assert.AreEqual(0, ship.Pushes.Count);
        Assert.AreEqual((0f, false), (gun.Out, gun.LineOut));
    }

    [Test]
    public void AHarpoonHoldsWhereItStruckAThingFarFromTheWorldsMiddle()
    {
        var raft = new PlainBody { mass = 800f, position = new Vector3(500f, 1f, -300f), rotation = Quaternion.Euler(0f, 90f, 0f) };
        var gun = new HarpoonGun();
        var at = raft.position + new Vector3(0.5f, 0.5f, 1f);
        gun.Hold(raft, at);
        Assert.Less((gun.HarpoonAt - at).magnitude, 1e-3f);
        raft.position += new Vector3(7f, 0f, 0f);
        Assert.Less((gun.HarpoonAt - at - new Vector3(7f, 0f, 0f)).magnitude, 1e-3f, "carried with it");
    }

    [Test]
    public void TheShipAndARaftOnTheLineArePulledTogetherAlike()
    {
        var ship = new PlainBody { mass = 30000f };
        var raft = new PlainBody { mass = 1000f, position = new Vector3(0f, 0f, 62f) };
        var gun = new HarpoonGun();
        gun.Hold(raft, raft.position);
        gun.Step(ship, Vector3.zero, 0f, null, Step);
        Assert.Greater(ship.Force.z, 0f);
        Assert.AreEqual(-ship.Force.z, raft.Force.z, 1e-2f);
        Assert.Less(ship.Force.z, 1000f * 6f * 2f, "no harder than the raft's own weight on it");
    }
}
