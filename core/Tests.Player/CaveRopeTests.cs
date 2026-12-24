using NUnit.Framework;
using UnityEngine;

// Ropes in a cave: climbed by looking up, quicker with knots, slid down by looking down; swinging and dying down; two friends on one, never apart by more than the rope between them and never shaking; a friend's hands that hold one and let two run; let down from above.
public sealed class CaveRopeTests
{
    static TriedCave Hall(bool knotted, float long_ = 8.6f)
    {
        var h = TriedCave.Shelf(9f);
        h.grips.Clear();
        h.ropes.Add(new CaveRope(new Vector3(0f, 9f, -2.5f), Vector3.zero, false, long_, knotted));
        for (int i = 0; i < 120; i++) h.ropes[0].Step(TriedCave.Dt, h.skin);
        return h;
    }

    static TriedCave.One OnIt(TriedCave h, int who = 0) => new(h, new Vector3(0f, 0f, -2.9f), who) { look = new Vector3(0f, 0.7f, 0.7f) };

    [TestCase(true)]
    [TestCase(false)]
    public void ARopeIsClimbedByLookingUp(bool knotted)
    {
        var one = OnIt(Hall(knotted));
        one.look = Vector3.forward;
        one.Until(() => one.hands.left.closed && one.hands.right.closed, true, true, 2f);
        one.look = Vector3.up;
        float took = one.Until(() => one.body.at.y > 4f, true, true, 40f);
        Assert.That(one.body.at.y, Is.GreaterThan(3.9f), $"at {one.body.at}");
        TestContext.Out.WriteLine($"{(knotted ? "knots" : "plain")}: four metres in {took:0.0} s");
        Assert.That(took, knotted ? Is.InRange(3f, 9f) : Is.InRange(6f, 18f));
    }

    [Test]
    public void AndDownByLookingDown()
    {
        var one = OnIt(Hall(false));
        one.look = Vector3.forward;
        one.Until(() => one.hands.left.closed && one.hands.right.closed, true, true, 2f);
        one.look = Vector3.up;
        one.Until(() => one.body.at.y > 3f, true, true, 40f);
        one.look = Vector3.down;
        one.Until(() => one.body.stands, true, true, 20f);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.05f));
        Assert.That(one.longest, Is.LessThan(0.4f));
    }

    [Test]
    public void ARopeOverAnEdgeBringsOneUpOnToIt()
    {
        var h = TriedCave.Shelf(9f);
        h.grips.Clear();
        h.ropes.Add(new CaveRope(new Vector3(0f, TriedCave.High + 0.1f, 3f), new Vector3(0f, TriedCave.High + 0.03f, 0.93f), true, 5.9f, true));
        for (int i = 0; i < 120; i++) h.ropes[0].Step(TriedCave.Dt, h.skin);
        var one = new TriedCave.One(h, new Vector3(0f, 0f, 0.5f)) { look = new Vector3(0f, 0.1f, 1f) };
        one.Until(() => one.hands.left.closed && one.hands.right.closed, true, true, 2f);
        one.look = Vector3.up;
        one.Until(() => one.body.at.y > 3.95f && one.body.stands, true, true, 40f);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High).Within(0.05f), $"at {one.body.at}");
    }

    [Test]
    public void TwoFriendsOnOneRopeSwingAndComeToRestWithoutShaking()
    {
        var h = Hall(true);
        var a = OnIt(h);
        a.look = Vector3.forward;
        a.Until(() => a.hands.left.closed && a.hands.right.closed, true, true, 2f);
        a.look = Vector3.up;
        a.Until(() => a.body.at.y > 3.2f, true, true, 40f);
        a.look = Vector3.forward;
        var b = OnIt(h, 1);
        b.look = Vector3.forward;
        for (int i = 0; i < 90; i++)
        {
            a.Step(true, true);
            b.Step(true, true, default, false);
        }
        b.look = Vector3.up;
        for (int i = 0; i < 400 && b.body.at.y < 1f; i++)
        {
            a.Step(true, true);
            b.Step(true, true, default, false);
        }
        b.look = Vector3.forward;
        var rope = h.ropes[0];
        Assert.That(rope.loads, Has.Count.EqualTo(2));
        for (int i = 0; i < 240; i++)
        {
            a.Step(true, true, Mathf.Sin(i * 0.03f) > 0f ? Vector3.right : Vector3.left);
            b.Step(true, true, default, false);
            float apart = (rope.loads[1].at - rope.loads[0].at).magnitude, most = rope.loads[1].along - rope.loads[0].along;
            Assert.That(apart, Is.LessThan(most + 0.06f), $"step {i}");
            Assert.That((rope.loads[0].at - rope.over).magnitude, Is.LessThan(rope.loads[0].along + 0.06f), $"step {i}");
        }
        float widest = 0f;
        for (int i = 0; i < 60 * 40; i++)
        {
            a.Step(true, true);
            b.Step(true, true, default, false);
        }
        var at = a.body.at;
        var under = b.body.at;
        for (int i = 0; i < 180; i++)
        {
            a.Step(true, true);
            b.Step(true, true, default, false);
            widest = Mathf.Max(widest, Mathf.Max((a.body.at - at).magnitude, (b.body.at - under).magnitude));
        }
        Assert.That(widest, Is.LessThan(0.05f));
        Assert.That(a.hands.climbs && b.hands.climbs, Is.True);
    }

    [Test]
    public void AFriendsHandsHoldOneAndLetTwoRunSlowly()
    {
        var rope = new CaveRope(new Vector3(0f, 9f, 0f), Vector3.zero, false, 5f, false) { holder = 7 };
        rope.Takes(0, 3f, new Vector3(0f, 6f, 0f), Vector3.zero, TriedCave.Dt);
        for (int i = 0; i < 120; i++) rope.Step(TriedCave.Dt, null);
        Assert.That(rope.length, Is.EqualTo(5f));
        rope.Takes(1, 4.5f, new Vector3(0f, 4.5f, 0f), Vector3.zero, TriedCave.Dt);
        for (int i = 0; i < 120; i++) rope.Step(TriedCave.Dt, null);
        Assert.That(rope.length, Is.EqualTo(5f + 2f * CaveRope.Runs).Within(0.02f));
        Assert.That(rope.loads[0].at.y, Is.LessThan(5.6f));
    }

    [Test]
    public void ARopeIsLetDownAndDrawnUpButNeverShorterThanWhoHangsOnIt()
    {
        var rope = new CaveRope(new Vector3(0f, 9f, 0f), Vector3.zero, false, 7f, false) { holder = 7 };
        rope.Lets(-5f);
        Assert.That(rope.length, Is.EqualTo(2f));
        rope.Lets(20f);
        Assert.That(rope.length, Is.EqualTo(7f));
        rope.Takes(0, 5f, new Vector3(0f, 4f, 0f), Vector3.zero, TriedCave.Dt);
        rope.Lets(-5f);
        Assert.That(rope.length, Is.EqualTo(5.3f).Within(1e-4f));
    }
}
