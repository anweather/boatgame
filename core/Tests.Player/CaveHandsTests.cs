using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// Hands in a cave: both closed and looking up is climbing up, looking down is climbing down, both open is falling; over the edge at the top, over the edge from the top; a torch in one hand; a friend's hand; hands that tire and hands that do not; and an hour of senseless play in which nobody is ever in the rock.
public sealed class CaveHandsTests
{
    static readonly Vector3 Up = new Vector3(0f, 0.75f, 0.66f), Down = new Vector3(0f, -0.8f, 0.6f);

    static TriedCave.One AtTheWall(TriedCave hall, CaveBodyNumbers n = null) => new(hall, new Vector3(0.4f, 0f, 0.55f), 0, n) { look = Up };

    [Test]
    public void LookingUpWithBothHandsClosedIsUpAndOverTheEdge()
    {
        var one = AtTheWall(TriedCave.Shelf());
        float took = one.Until(() => one.body.stands && one.body.at.y > 3.9f, true, true);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High).Within(0.05f), $"at {one.body.at}, hands {one.hands.left.at} {one.hands.right.at}");
        Assert.That(took, Is.InRange(3f, 10f));
    }

    [Test]
    public void OneHandAloneHoldsAndGoesNowhere()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.Until(() => one.body.at.y > 1.2f, true, true);
        for (int i = 0; i < 90; i++) one.Step(true, false);
        float y = one.body.at.y;
        one.look = Vector3.back;
        for (int i = 0; i < 300; i++) one.Step(true, false);
        Assert.That(one.hands.climbs, Is.True);
        Assert.That(one.body.at.y, Is.EqualTo(y).Within(0.02f));
    }

    [Test]
    public void LookingDownIsClimbingDownAndEndsOnTheFeet()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.Until(() => one.body.at.y > 2.2f, true, true);
        one.look = Down;
        float took = one.Until(() => !one.hands.climbs && one.body.stands, true, true);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.03f), $"after {took}");
        Assert.That(one.longest, Is.LessThan(0.3f));
    }

    [Test]
    public void BothOpenIsFalling()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.Until(() => one.body.at.y > 2f, true, true);
        float from = one.body.at.y;
        for (int i = 0; i < 120; i++) one.Step(false, false);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.01f));
        Assert.That(one.longest, Is.EqualTo(from).Within(0.25f));
    }

    [Test]
    public void FromTheEdgeOneLetsOneselfOverAndHasNearlyTwoMetresLessToFall()
    {
        var hall = TriedCave.Shelf(9f);
        var one = new TriedCave.One(hall, new Vector3(0.4f, TriedCave.High, 1.35f)) { look = new Vector3(0f, -0.9f, -0.45f) };
        for (int i = 0; i < 120; i++) one.Step(false, false, Vector3.back);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High).Within(0.01f), "walked off by itself");
        float took = one.Until(() => one.hands.climbs && !one.body.Going, true, true, 6f);
        Assert.That(one.hands.climbs, Is.True, $"at {one.body.at}, hands {one.hands.left.closed} {one.hands.right.closed}");
        for (int i = 0; i < 90; i++) one.Step(true, true);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High - CaveHands.Hung).Within(0.15f));
        for (int i = 0; i < 90; i++) one.Step(false, false);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.01f));
        Assert.That(one.longest, Is.InRange(1.8f, 2.4f));
    }

    [Test]
    public void LookingAlongALedgeIsGoingAlongIt()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.Until(() => one.body.at.y > 1.2f, true, true);
        one.look = new Vector3(0.9f, 0f, 0.4f);
        one.Until(() => one.body.at.x > 1.9f, true, true, 12f);
        Assert.That(one.body.at.x, Is.GreaterThan(1.8f));
        Assert.That(one.body.at.y, Is.GreaterThan(0.9f));
    }

    [Test]
    public void WithATorchInOneHandTheOtherGoesUpAloneAndSlower()
    {
        var free = AtTheWall(TriedCave.Shelf());
        float quick = free.Until(() => free.body.stands && free.body.at.y > 3.9f, true, true);
        var one = AtTheWall(TriedCave.Shelf());
        one.hands.torchHand = 1;
        float slow = one.Until(() => one.body.stands && one.body.at.y > 3.9f, true, false);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High).Within(0.05f), $"at {one.body.at}");
        Assert.That(one.hands.teeth, Is.False);
        Assert.That(slow, Is.InRange(quick * 1.4f, quick * 3.5f));
        TestContext.Out.WriteLine($"{quick:0.0} s with both hands, {slow:0.0} s with a torch in one");
    }

    [Test]
    public void TheTorchsOwnHandClosedPutsTheTorchBetweenTheTeethUntilOneStands()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.hands.torchHand = 1;
        one.Until(() => one.body.at.y > 1f, true, true);
        Assert.That(one.hands.teeth, Is.True);
        one.Until(() => one.body.stands && one.body.at.y > 3.9f, true, true);
        one.Step(false, false);
        Assert.That(one.hands.teeth, Is.False);
    }

    [Test]
    public void AFriendsHandBringsOneUpWhereNothingElseCouldBeReached()
    {
        var hall = TriedCave.Shelf(9f);
        hall.grips.Clear();
        hall.Block(Vector3.zero, Vector3.zero);
        var palm = new CaveGrip(CaveGrip.Kind.Palm, new Vector3(0.4f, 2.25f, 0.9f), new Vector3(0.4f, 2.25f, 0.9f), Vector3.back);
        var one = AtTheWall(hall);
        for (int i = 0; i < 120; i++) one.Step(true, true);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.01f));
        hall.grips.Add(palm);
        for (int i = 0; i < 600 && one.body.at.y < 3.9f; i++)
        {
            one.Step(true, true);
            if (one.hands.climbs && palm.a.y < 3.95f) palm.a = palm.b = palm.a + Vector3.up * (0.5f * TriedCave.Dt);
        }
        for (int i = 0; i < 60; i++) one.Step(false, false);
        Assert.That(one.body.at.y, Is.EqualTo(TriedCave.High).Within(0.05f), $"at {one.body.at}");
    }

    [Test]
    public void HandsThatTireSayItLongBeforeTheySlipAndRestOnTheFeet()
    {
        var one = AtTheWall(TriedCave.Shelf(), new CaveBodyNumbers { tires = true });
        one.Until(() => one.body.at.y > 1.5f, true, true);
        one.look = Vector3.forward;
        float trembles = one.Until(() => one.hands.Trembling > 0f, true, true, 200f), slips = one.Until(() => !one.hands.left.closed || !one.hands.right.closed, true, true, 200f);
        Assert.That(slips, Is.GreaterThan(15f), "seconds between the first trembling and a hand that slips");
        one.Until(() => one.body.stands, true, true, 200f);
        Assert.That(one.body.at.y, Is.EqualTo(0f).Within(0.05f));
        for (int i = 0; i < 60 * 5; i++) one.Step(false, false);
        Assert.That(one.hands.tired, Is.EqualTo(0f));
        TestContext.Out.WriteLine($"trembles after {trembles:0} s, slips {slips:0} s later");
    }

    [Test]
    public void HandsThatLastForEverHoldForEver()
    {
        var one = AtTheWall(TriedCave.Shelf());
        one.Until(() => one.body.at.y > 1.5f, true, true);
        one.look = Vector3.forward;
        for (int i = 0; i < 60 * 300; i++) one.Step(true, false);
        Assert.That(one.hands.climbs, Is.True);
    }

    [Test]
    public void AnHourOfSenselessPlayAndNobodyIsInTheRock()
    {
        var faults = new ConcurrentBag<string>();
        Parallel.For(0, 30, seed =>
        {
            var hall = TriedCave.Shelf(0.45f, (CaveGrip.Kind)(seed % 3));
            hall.ropes.Add(new CaveRope(new Vector3(-2f, TriedCave.High + 0.1f, 3f), new Vector3(-2f, TriedCave.High + 0.05f, 0.9f), true, 6f, seed % 2 == 0));
            hall.ropes.Add(new CaveRope(new Vector3(0f, 9f, -2f), Vector3.zero, false, 8f, seed % 2 == 1));
            var one = new TriedCave.One(hall, new Vector3(-1.5f + seed % 3, 0f, 0.3f));
            var r = new System.Random(seed);
            bool l = false, h = false, leaps = false;
            var wish = Vector3.zero;
            for (int i = 0; i < 60 * 120; i++)
            {
                if (i % 40 == 0)
                {
                    l = r.NextDouble() < 0.75;
                    h = r.NextDouble() < 0.75;
                    leaps = r.NextDouble() < 0.2;
                    if (r.NextDouble() < 0.5) one.look = new Vector3((float)r.NextDouble() - 0.5f, (float)r.NextDouble() * 2.4f - 1.1f, (float)r.NextDouble() * 1.4f - 0.4f).normalized;
                    wish = r.NextDouble() < 0.6 ? new Vector3((float)r.NextDouble() - 0.5f, 0f, (float)r.NextDouble() - 0.4f).normalized : Vector3.zero;
                    if (seed % 5 == 4) one.hands.torchHand = 1;
                }
                var was = one.body.Chest;
                foreach (var rope in hall.ropes) rope.Step(TriedCave.Dt, hall.skin);
                one.hands.Step(TriedCave.Dt, l, h, one.look, wish);
                if (!one.hands.climbs) one.body.Step(TriedCave.Dt, wish, false, leaps);
                var b = one.body;
                string at = $"seed {seed}, second {i / 60f:0.0}, at {b.at}, tall {b.tall:0.00}, climbs {one.hands.climbs}";
                if (!float.IsFinite(b.at.x + b.at.y + b.at.z + b.eyes)) faults.Add($"{at}: no number");
                else if (!b.Fits(b.at.x, b.at.y, b.at.z, b.tall)) faults.Add($"{at}: in the rock");
                else if (!b.skin.Sees(was, b.Chest)) faults.Add($"{at}: through the rock");
                else if ((was - b.Chest).magnitude > 0.5f) faults.Add($"{at}: a leap of {(was - b.Chest).magnitude:0.00}");
                if (faults.Count > 12) return;
            }
        });
        Assert.That(faults, Is.Empty, string.Join("\n", faults));
    }
}
