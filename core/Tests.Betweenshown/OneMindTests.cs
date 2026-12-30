using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The rule of hands and the world kept of one mind, played as the game does it frame by frame: what the world puts into a hand stays there when that hand opens, what it takes out of one is gone from it, a long thing is taken by its nearer end wherever one looks at it, and whatever either does in whatever order, a frame later both say the same.
public class OneMindTests
{
    sealed class Flat : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    const double Dt = 1 / 60.0;
    BetweenTwo all;
    HandsBetween hands;
    SharedThing x;
    LooseState world;
    int whose, hand;
    double now;

    static readonly HandsOfOne body = new() { who = 0, chest = new Vector3(0f, 1.1f, 0f), left = new Vector3(-0.27f, 1.1f, 0.5f), right = new Vector3(0.27f, 1.1f, 0.5f) };

    void Begin(LooseKind kind, Vector3 a, Vector3 b)
    {
        (all, hands, world, now) = (new BetweenTwo { Kinds = LooseWays.Of }, new HandsBetween(), LooseState.Free, 10);
        x = all.Comes(LooseWays.Id(1), LooseWays.Of((int)kind), a, b);
    }

    void Frame(bool left, bool right, Vector3 look)
    {
        now += Dt;
        if (OneMind.TakenBack(x, world)) all.OutOfHand(x);
        if (OneMind.Given(x, world)) all.Gives(x, whose, hand, now);
        if (OneMind.LeftInTheAir(x, world)) world = LooseState.Free;
        all.Step(now, new[] { body }, new Flat());
        hands.Step(all, new HandsSeen { left = left, right = right, freeLeft = true, freeRight = true, eyes = new Vector3(0f, 1.6f, 0f), look = look, body = body }, now);
        world = x.Held ? LooseState.Held : x.flies ? LooseState.Thrown : world is LooseState.Held or LooseState.Thrown ? LooseState.Free : world;
        if (x.Held) (whose, hand) = (x.grips[0].who, x.grips[0].hand);
    }

    [Test]
    public void WhatIsPulledIntoAHandStaysWhenThatHandOpens()
    {
        Begin(LooseKind.Flax, new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        Frame(false, false, Vector3.back);
        (world, whose, hand) = (LooseState.Held, 0, ThingGrip.Left);
        for (int i = 0; i < 30; i++) Frame(true, false, Vector3.forward);
        for (int i = 0; i < 30; i++) Frame(false, false, Vector3.forward);
        Assert.That((x.Held, world), Is.EqualTo((true, LooseState.Held)));
        for (int i = 0; i < 6; i++) Frame(true, false, Vector3.forward);
        Frame(false, false, Vector3.forward);
        Assert.That((x.Held, world), Is.EqualTo((false, LooseState.Thrown)), "the next tap lets it go");
    }

    [Test]
    public void WhatTheWorldTakesBackIsInNoHand()
    {
        Begin(LooseKind.Torch, new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        Frame(true, false, Vector3.forward);
        Assert.That(world, Is.EqualTo(LooseState.Held));
        world = LooseState.Free;
        Frame(false, false, Vector3.forward);
        Assert.That((x.Held, x.flies, world), Is.EqualTo((false, false, LooseState.Free)));
    }

    [Test]
    public void ALongLogIsTakenByItsNearerEndWhereverOneLooks()
    {
        Begin(LooseKind.Timber, new Vector3(-2.4f, 0.3f, 1f), new Vector3(3.6f, 0.3f, 1f));
        Frame(true, true, new Vector3(0.6f, -1.3f, 1f));
        Assert.That((x.grips[0].Held, x.grips[1].Held), Is.EqualTo((true, false)));
        Begin(LooseKind.Timber, new Vector3(-3.6f, 0.3f, 1f), new Vector3(2.4f, 0.3f, 1f));
        Frame(true, true, new Vector3(-0.6f, -1.3f, 1f));
        Assert.That((x.grips[0].Held, x.grips[1].Held), Is.EqualTo((false, true)));
    }

    [Test]
    public void AnOarIsTakenByTheTipOneLooksAt()
    {
        Begin(LooseKind.Oar, new Vector3(1.6f, 0.05f, 0.6f), new Vector3(1.6f, 0.05f, 0.6f));
        Frame(false, true, new Vector3(0.3f, -1.5f, 0.6f));
        Assert.That(x.Held, Is.True, "what the world says is looked at is not asked about again");
    }

    [Test]
    public void AFrameLaterBothAreOfOneMindWhateverHappened([NUnit.Framework.Range(1, 6)] int seed)
    {
        var chance = new System.Random(seed);
        Begin(LooseKind.Coconut, new Vector3(0f, 1f, 1f), new Vector3(0f, 1f, 1f));
        bool left = false, right = false;
        var seen = Enumerable.Range(0, 6000).Select(_ =>
        {
            if (chance.NextDouble() < 0.08) left = !left;
            if (chance.NextDouble() < 0.08) right = !right;
            if (chance.NextDouble() < 0.02) world = LooseState.Free;
            if (chance.NextDouble() < 0.02) (world, whose, hand) = (LooseState.Held, 0, chance.Next(2));
            if (chance.NextDouble() < 0.02 && !x.Held && !x.flies) (x.a, x.b) = (Vector3.forward, Vector3.forward);
            Frame(left, right, (x.a - new Vector3(0f, 1.6f, 0f)).normalized);
            Assert.That((world == LooseState.Held, world == LooseState.Thrown), Is.EqualTo((x.Held, x.flies)));
            return world;
        }).ToHashSet();
        Assert.That(seen, Is.EquivalentTo(new[] { LooseState.Free, LooseState.Held, LooseState.Thrown }));
    }
}
