using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A thing between two players on one machine, without a network: taken, handed over at arm's length, thrown and caught, carried by two, let go, fallen in the water, saved and opened again.
public class HandsOverTests
{
    sealed class Beach : IGroundBetween
    {
        public float Ground(Vector3 at) => at.x > 50f ? -3f : 0f;
        public float Sea(Vector3 at) => -0.5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => from.z < 20f && to.z >= 20f ? Vector3.Lerp(from, to, (20f - from.z) / (to.z - from.z)) + Vector3.back * 0.05f : null;
    }

    static readonly Beach ground = new();

    static HandsOfOne At(int who, float x, float z) => new() { who = who, chest = new Vector3(x, 1.1f, z), left = new Vector3(x - 0.27f, 1.1f, z + 0.5f), right = new Vector3(x + 0.27f, 1.1f, z + 0.5f) };

    static HandAsk Take(SharedThing x, int hand, Vector3 from, double at, int end = 0) => new() { deed = HandDeed.Take, thing = x.id, end = end, hand = hand, seen = x.grips[end].turn, from = from, moment = at };

    static BetweenTwo With(SharedKind kind, Vector3 a, Vector3 b, out SharedThing x)
    {
        var all = new BetweenTwo();
        x = all.Adds(kind, a, b);
        return all;
    }

    [Test]
    public void AFriendAtArmsLengthTakesItOutOfTheHand()
    {
        var all = With(new SharedKind(), new Vector3(0f, 0.1f, 0.6f), new Vector3(0f, 0.1f, 0.6f), out var x);
        HandsOfOne me = At(0, 0f, 0f), near = At(1, 0f, 1.6f), far = At(2, 0f, 6f);
        all.Step(0, new[] { me, near, far }, ground);
        Assert.That(all.Take(x, 0, ThingGrip.Left, me.chest, 0), Is.True);
        all.Step(0.1, new[] { me, near, far }, ground);
        Assert.That((x.a - me.left).magnitude, Is.LessThan(0.001f), "it goes where the hand is");
        Assert.That(HandsOnThings.Does(all.things, 2, Take(x, ThingGrip.Left, far.chest, 0.2), 0f), Is.False, "nobody reaches six metres");
        Assert.That(HandsOnThings.Does(all.things, 1, Take(x, ThingGrip.Right, near.chest, 0.2), 0f), Is.True);
        Assert.That((x.grips[0].who, x.grips[0].hand), Is.EqualTo((1, ThingGrip.Right)));
        Assert.That(all.LetGo(x, me.left, Vector3.zero, 0.3), Is.False, "a hand it has gone from lets nothing go");
    }

    [Test]
    public void AFullHandTakesNothingAndTheOtherHandTakesItOver()
    {
        var all = With(new SharedKind(), Vector3.up, Vector3.up, out var x);
        var y = all.Adds(new SharedKind(), Vector3.up, Vector3.up);
        var me = At(0, 0f, 0f);
        Assert.That(all.Take(x, 0, ThingGrip.Left, me.chest, 0), Is.True);
        Assert.That(all.Take(y, 0, ThingGrip.Left, me.chest, 0), Is.False);
        Assert.That(all.Take(x, 0, ThingGrip.Right, me.chest, 0), Is.True);
        Assert.That(all.Take(y, 0, ThingGrip.Left, me.chest, 0), Is.True);
        Assert.That((all.In(0, ThingGrip.Left), all.In(0, ThingGrip.Right)), Is.EqualTo((y, x)));
    }

    [Test]
    public void ThrownItFliesTheSameHoweverOftenItIsLookedAtAndIsCaught()
    {
        var places = new List<Vector3>();
        foreach (double step in new[] { 0.007, 0.033, 0.1 })
        {
            var all = With(new SharedKind(), Vector3.up, Vector3.up, out var x);
            HandsOfOne me = At(0, 0f, 0f), friend = At(1, 0f, 8f);
            all.Take(x, 0, ThingGrip.Left, me.chest, 0);
            all.LetGo(x, x.a, new Vector3(0f, 4f, 8f), 1);
            for (double t = 1; t < 1.7; t += step) all.Step(t, new[] { me, friend }, ground);
            all.Step(1.7, new[] { me, friend }, ground);
            places.Add(x.a);
            Assert.That(HandsOnThings.Does(all.things, 1, Take(x, ThingGrip.Left, friend.chest, 1.0), 0f), Is.False, "too early it is out of reach");
        }
        Assert.That((places[0] - places[1]).magnitude + (places[1] - places[2]).magnitude, Is.LessThan(0.001f));
        var caught = With(new SharedKind(), Vector3.up, Vector3.up, out var c);
        caught.Take(c, 0, ThingGrip.Left, Vector3.up, 0);
        caught.LetGo(c, c.a, new Vector3(0f, 4f, 8f), 1);
        var two = new[] { At(0, 0f, 0f), At(1, 0f, 8f) };
        for (double t = 1; t <= 1.85; t += 0.05) caught.Step(t, two, ground);
        Assert.That(c.flies, Is.True);
        Assert.That(HandsOnThings.Does(caught.things, 1, Take(c, ThingGrip.Left, two[1].chest, 1.85), 0f), Is.True);
        Assert.That(c.flies, Is.False);
    }

    [Test]
    public void AWallStopsItAndItFallsAtItsFoot()
    {
        var all = With(new SharedKind(), new Vector3(0f, 1f, 15f), new Vector3(0f, 1f, 15f), out var x);
        all.Take(x, 0, ThingGrip.Left, new Vector3(0f, 1f, 15f), 0);
        all.LetGo(x, x.a, new Vector3(0f, 2f, 12f), 0);
        for (double t = 0; t < 4; t += 0.05) all.Step(t, new[] { At(0, 0f, 14f) }, ground);
        Assert.That(x.a.z, Is.EqualTo(19.95f).Within(0.01f));
        Assert.That(x.a.y, Is.EqualTo(0.1f).Within(0.001f));
    }

    [Test]
    public void InTheWaterWoodFloatsAndAStoneIsBackWhereItBegan()
    {
        foreach (bool floats in new[] { true, false })
        {
            var all = With(new SharedKind { floats = floats, fresh = 1f }, new Vector3(49f, 1f, 0f), new Vector3(49f, 1f, 0f), out var x);
            all.Take(x, 0, ThingGrip.Left, x.a, 0);
            x.mark = 0.3f;
            all.LetGo(x, x.a, new Vector3(6f, 1f, 0f), 0);
            for (double t = 0; t < 1.4; t += 0.05) all.Step(t, new[] { At(0, 48f, 0f) }, ground);
            Assert.That((x.afloat, x.Sunk), Is.EqualTo((floats, !floats)));
            Assert.That(x.a.y, Is.EqualTo(-0.4f).Within(0.001f));
            for (double t = 1.4; t < 4; t += 0.05) all.Step(t, new[] { At(0, 48f, 0f) }, ground);
            Assert.That(x.a == x.homeA, Is.EqualTo(!floats));
            Assert.That(x.mark, Is.EqualTo(floats ? 0.3f : 1f));
        }
    }

    [Test]
    public void TheEndsOfALongThingFollowTheTwoAndAloneItTrails()
    {
        var mast = new SharedKind { length = 5f, twoHands = true, floats = true };
        var all = With(mast, new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0.1f, 5f), out var x);
        HandsOfOne me = At(0, 0f, -0.5f), friend = At(1, 0f, 4.5f);
        all.Step(0, new[] { me, friend }, ground);
        Assert.That(all.Take(x, 0, ThingGrip.Both, me.chest, 0), Is.True);
        all.Step(0.1, new[] { me, friend }, ground);
        Assert.That((x.b.y, (x.b - x.a).magnitude), Is.EqualTo((0.1f, 5f)).Using<(float, float)>((p, q) => Mathf.Abs(p.Item1 - q.Item1) + Mathf.Abs(p.Item2 - q.Item2) < 0.002f ? 0 : 1));
        Assert.That(HandsOnThings.Does(all.things, 1, Take(x, ThingGrip.Both, friend.chest, 0.1, 1), 0f), Is.True);
        friend = At(1, 3f, 3f);
        all.Step(0.2, new[] { me, friend }, ground);
        Assert.That((x.b - x.a).magnitude, Is.EqualTo(5f).Within(0.001f));
        Assert.That(Vector3.Angle(x.b - x.a, friend.Palm(2) - me.Palm(2)), Is.LessThan(0.1f));
        all.Step(0.3, new[] { me, At(1, 0f, 9f) }, ground);
        Assert.That((x.grips[0].who, x.grips[1].Held), Is.EqualTo((0, false)), "too far apart the later pair of hands loses it");
        Assert.That(all.LetGo(x, me.left, new Vector3(0f, 9f, 9f), 0.4), Is.True);
        Assert.That(x.going, Is.EqualTo(new Vector3(0f, 9f, 9f)).Or.EqualTo(Vector3.zero));
        for (double t = 0.4; t < 3; t += 0.05) all.Step(t, new[] { me }, ground);
        Assert.That((x.flies, x.a.y, x.b.y), Is.EqualTo((false, 0.1f, 0.1f)));
    }

    [Test]
    public void TwoWhoWalkEachTheirOwnWayStayALengthApart()
    {
        Vector3 a = Vector3.zero, b = new(0f, 0f, 5f);
        for (int i = 0; i < 600; i++)
        {
            const float dt = 1f / 60f;
            var sa = LongCarry.Walks(new Vector3(0f, 0f, -0.4f * dt), a, b, 5f, dt);
            var sb = LongCarry.Walks(new Vector3(0.3f * dt, 0f, 0.4f * dt), b, a, 5f, dt);
            (a, b) = (a + sa, b + sb);
            Assert.That((a - b).magnitude, Is.EqualTo(5f).Within(0.5f));
        }
    }

    [Test]
    public void ASaveOpenedHasEverythingOnceAndNothingInMidAir()
    {
        BetweenTwo Made(out SharedThing stone, out SharedThing mast, out SharedThing nut)
        {
            var all = new BetweenTwo();
            stone = all.Adds(new SharedKind { fresh = 1f }, Vector3.up, Vector3.up);
            mast = all.Adds(new SharedKind { length = 5f, twoHands = true }, Vector3.zero, new Vector3(0f, 0f, 5f));
            nut = all.Adds(new SharedKind(), new Vector3(9f, 6f, 9f), new Vector3(9f, 6f, 9f), true);
            return all;
        }
        var was = Made(out var s, out var m, out var n);
        var me = At(0, 3f, 3f);
        was.Take(s, 0, ThingGrip.Left, Vector3.up, 0);
        s.mark = 0.4f;
        was.Step(0, new[] { me }, ground);
        was.Lays(m, new Vector3(1f, 1f, 1f), new Vector3(1f, 1f, 6f));
        var opened = Made(out var s2, out var m2, out var n2);
        opened.Take(n2, 0, ThingGrip.Left, n2.a, 0);
        opened.Loads(was.Saved, 100);
        Assert.That((s2.Held, m2.stays, n2.stays, n2.a), Is.EqualTo((false, true, true, n2.homeA)));
        Assert.That((m2.a - m.a).magnitude, Is.LessThan(0.01f));
        for (double t = 100; t < 103; t += 0.05) opened.Step(t, new[] { me }, ground);
        Assert.That((s2.flies, s2.a.y, s2.mark), Is.EqualTo((false, 0.1f, 0.4f)));
        Assert.That(new Vector2(s2.a.x - me.left.x, s2.a.z - me.left.z).magnitude, Is.LessThan(0.01f));
        opened.Loads("", 104);
        Assert.That((s2.a, m2.stays), Is.EqualTo((s2.homeA, false)));
        Assert.DoesNotThrow(() => opened.Loads("1|7 x|0 0 1 NaN 2 3 4 5 6|zz", 105));
    }
}
