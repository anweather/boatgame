using NUnit.Framework;
using UnityEngine;

// What a hand that closes and opens means: taken, dropped by a tap, thrown by a longer hold, caught by an open hand that closes in time, and a long thing held as long as a hand is closed.
public class HandsBetweenTests
{
    sealed class Flat : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    const double Dt = 1.0 / 60.0;
    readonly Flat flat = new();
    BetweenTwo all;
    HandsBetween hands;
    double now;
    static Vector3 look;

    static HandsSeen Seen(bool left, bool right) => new()
    {
        left = left, right = right, freeLeft = true, freeRight = true, able = true, eyes = new Vector3(0f, 1.6f, 0f), look = look,
        body = new HandsOfOne { chest = new Vector3(0f, 1.1f, 0f), left = new Vector3(-0.27f, 1.1f, 0.5f), right = new Vector3(0.27f, 1.1f, 0.5f) },
    };

    void For(double seconds, bool left, bool right)
    {
        for (double t = 0; t < seconds; t += Dt)
        {
            now += Dt;
            var s = Seen(left, right);
            hands.Step(all, s, now);
            all.Step(now, new[] { s.body }, flat);
        }
    }

    SharedThing Begin(SharedKind kind, Vector3 a, Vector3 b)
    {
        (all, hands, now, look) = (new BetweenTwo(), new HandsBetween(), 0, Vector3.forward);
        return all.Adds(kind, a, b);
    }

    [Test]
    public void ItStaysInTheHandUntilATapDropsItAndAHoldThrowsIt()
    {
        var x = Begin(new SharedKind(), new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        For(0.5, true, false);
        For(1, false, false);
        Assert.That(all.In(0, ThingGrip.Left), Is.EqualTo(x), "opened after the taking it stays");
        For(0.1, true, false);
        For(0.1, false, false);
        Assert.That((x.Held, x.going), Is.EqualTo((false, Vector3.zero)));
        look = new Vector3(0f, -1f, 0.4f);
        For(1, false, false);
        For(0.1, true, false);
        For(0.1, false, false);
        look = Vector3.forward;
        Assert.That(x.Held, Is.True, "picked up from the ground");
        For(0.8, true, false);
        For(0.05, false, false);
        Assert.That(x.flies, Is.True);
        Assert.That(x.going.z, Is.GreaterThan(6f));
    }

    [Test]
    public void TheOtherHandTakesItOver()
    {
        var x = Begin(new SharedKind(), new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        For(0.1, true, false);
        For(0.1, false, false);
        For(0.1, false, true);
        Assert.That((x.grips[0].who, x.grips[0].hand), Is.EqualTo((0, ThingGrip.Right)));
    }

    [Test]
    public void AHandThatReachedBeforeAnEarlierSaveWasOpenedTakesNothingByItself()
    {
        foreach (var (back, takes) in new[] { (false, false), (true, false) })
        {
            var x = Begin(new SharedKind(), new Vector3(0f, 1f, 9f), new Vector3(0f, 1f, 9f));
            now = 5000;
            For(1, true, false);
            if (back) WentBack.Tell(now, 4000, (one, was, to) => one.ClockWentBack(was, to));
            if (back) now = 4000;
            all.Loads("", now);
            x.a = x.b = new Vector3(0f, 1f, 1f);
            For(1, true, false);
            Assert.That(x.Held, Is.EqualTo(takes), $"the clock went back: {back}");
        }
    }

    [Test]
    public void AnOpenHandClosedInTimeCatchesAndAFistDoesNot()
    {
        foreach (var (closes, catches) in new[] { (0.75, true), (0.95, true), (0.1, false) })
        {
            var x = Begin(new SharedKind(), new Vector3(0f, 1.2f, 9f), new Vector3(0f, 1.2f, 9f));
            x.Flies(x.a, x.b, new Vector3(0f, 4.5f, -9f), 0);
            For(closes, false, false);
            For(1.4 - closes, false, true);
            Assert.That(x.Held, Is.EqualTo(catches), $"closed {closes} s after the throw");
        }
    }

    [Test]
    public void AHandTheUseRefusesTakesNothing()
    {
        var x = Begin(new SharedKind(), new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        hands.May = (_, h) => h == ThingGrip.Right;
        For(0.2, true, false);
        Assert.That(x.Held, Is.False);
        For(0.2, true, true);
        Assert.That(x.grips[0].hand, Is.EqualTo(ThingGrip.Right));
    }

    [Test]
    public void ALongThingIsHeldAsLongAsAHandIsClosedAndAKnockLetsItGo()
    {
        var x = Begin(new SharedKind { length = 5f, twoHands = true }, new Vector3(0f, 0.6f, 1f), new Vector3(0f, 0.6f, 6f));
        For(1, true, false);
        Assert.That((x.grips[0].hand, all.In(0, ThingGrip.Right)), Is.EqualTo((ThingGrip.Both, x)));
        For(0.1, false, false);
        Assert.That(x.Held, Is.False);
        look = new Vector3(0f, -1f, 0.4f);
        For(1, false, false);
        For(0.5, true, false);
        Assert.That(x.Held, Is.True);
        var down = Seen(true, true);
        down.able = false;
        hands.Step(all, down, now);
        Assert.That(x.Held, Is.False);
    }
}
