using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The things between two over a bad line, made here: a message takes 150 ms and more, some are lost, some come twice, some overtake each other. Whatever two or three players do with their hands, both grabbing in the same moment, one going away with it in hand, one coming late, a save opened, there is one answer for all: everything once, in one hand at most a place, and the same on every machine once the line has been quiet a second.
public class BadLineTests
{
    sealed class Beach : IGroundBetween
    {
        public float Ground(Vector3 at) => at.x > 12f ? -3f : 0f;
        public float Sea(Vector3 at) => -0.5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    sealed class MadeLine
    {
        readonly System.Random chance;
        readonly List<(double at, Action arrives)> under = new();
        public double late = 0.15, uneven = 0.1, lost = 0.25, twice = 0.1;

        public MadeLine(int seed) => chance = new System.Random(seed);

        public void Sends(double now, Action arrives)
        {
            if (chance.NextDouble() < lost) return;
            under.Add((now + late + uneven * chance.NextDouble(), arrives));
            if (chance.NextDouble() < twice) under.Add((now + late + 0.4 * chance.NextDouble(), arrives));
        }

        public void Brings(double now)
        {
            var come = under.Where(m => m.at <= now).OrderBy(m => m.at).ToList();
            under.RemoveAll(m => m.at <= now);
            foreach (var m in come) m.arrives();
        }
    }

    sealed class Machine
    {
        public int who;
        public BetweenTwo all;
        public HandsOfOne body;
        public bool here = true;
    }

    sealed class Crew
    {
        public const double Tick = 1.0 / 30.0;
        public readonly List<Machine> machines = new();
        public readonly MadeLine line;
        readonly Beach beach = new();
        public double now = 5000;
        int ticks;

        public Crew(int seed, int many)
        {
            line = new MadeLine(seed);
            for (int i = 0; i < many; i++) Comes(i);
        }

        public Machine Host => machines[0];

        public Machine Comes(int who)
        {
            var m = new Machine { who = who, all = new BetweenTwo(), body = Body(who, who * 0.8f, 0f) };
            m.all.Adds(new SharedKind { fresh = 1f }, new Vector3(0.6f, 0.1f, 0.6f), new Vector3(0.6f, 0.1f, 0.6f));
            m.all.Adds(new SharedKind { length = 5f, twoHands = true, floats = true }, new Vector3(0f, 0.1f, 1f), new Vector3(5f, 0.1f, 1f));
            m.all.Adds(new SharedKind { floats = true }, new Vector3(1f, 0.1f, 0.4f), new Vector3(1f, 0.1f, 0.4f));
            m.all.Becomes(who, who == 0, now);
            machines.Add(m);
            return m;
        }

        public static HandsOfOne Body(int who, float x, float z) => new() { who = who, chest = new Vector3(x, 1.1f, z), left = new Vector3(x - 0.27f, 1.1f, z + 0.5f), right = new Vector3(x + 0.27f, 1.1f, z + 0.5f) };

        public void Runs(double seconds, Action<Machine> does = null)
        {
            for (double end = now + seconds; now < end; now += Tick, ticks++)
            {
                line.Brings(now);
                var bodies = machines.Where(m => m.here).Select(m => m.body).ToList();
                foreach (var m in machines.Where(m => m.here))
                {
                    m.all.Step(now, bodies, beach);
                    does?.Invoke(m);
                    Whole(m);
                }
                if (ticks % 3 != 0) continue;
                foreach (var m in machines.Where(m => m.here && m != Host))
                {
                    if (m.all.Asked() is { } asked) line.Sends(now, () => Host.all.Hears(m.who, asked, now));
                    var told = Host.all.Told();
                    line.Sends(now, () => m.all.Hears(told));
                }
            }
        }

        static void Whole(Machine m)
        {
            Assert.That(m.all.things.Count, Is.EqualTo(3));
            foreach (var x in m.all.things)
                Assert.That(float.IsNaN(x.a.x + x.a.y + x.a.z + x.b.x + x.b.y + x.b.z), Is.False);
            foreach (var one in m.all.things.SelectMany(x => x.grips).Where(g => g.Held).GroupBy(g => g.who))
            {
                Assert.That(one.Count(), Is.LessThanOrEqualTo(2));
                Assert.That(one.Count(g => g.Uses(ThingGrip.Left)), Is.LessThanOrEqualTo(1), "one hand, one thing");
                Assert.That(one.Count(g => g.Uses(ThingGrip.Right)), Is.LessThanOrEqualTo(1), "one hand, one thing");
            }
        }

        public void Agree(string when)
        {
            line.lost = 0.0;
            Runs(3);
            foreach (var m in machines.Where(m => m.here && m != Host))
            {
                Assert.That(m.all.Unanswered, Is.Zero, when);
                for (int i = 0; i < 3; i++)
                {
                    var (x, h) = (m.all.things[i], Host.all.things[i]);
                    for (int e = 0; e < 2; e++) Assert.That((x.grips[e].who, x.grips[e].turn), Is.EqualTo((h.grips[e].who, h.grips[e].turn)), $"{when}: thing {i} end {e} seen by {m.who}");
                    Assert.That((x.stays, x.afloat, x.flies), Is.EqualTo((h.stays, h.afloat, h.flies)), when);
                    Assert.That((x.a - h.a).magnitude + (x.b - h.b).magnitude, Is.LessThan(1.2f), $"{when}: thing {i} lies in one place");
                    if (!x.Held) Assert.That((x.a - h.a).magnitude + (x.b - h.b).magnitude, Is.LessThan(0.01f), $"{when}: thing {i} let go lies in one place");
                }
            }
        }
    }

    [Test]
    public void BothGrabbingInTheSameMomentOneHasIt([NUnit.Framework.Range(1, 20)] int seed)
    {
        var crew = new Crew(seed, 3);
        crew.Runs(2);
        var done = new HashSet<int>();
        crew.Runs(1.5, m =>
        {
            if (m.who > 0 && done.Add(m.who)) Assert.That(m.all.Take(m.all.things[0], 0, ThingGrip.Left, m.body.chest, crew.now), Is.True, "each sees it in the own hand at once");
        });
        crew.Agree("both grabbed");
        Assert.That(crew.Host.all.things[0].grips[0].who, Is.EqualTo(1).Or.EqualTo(2));
        Assert.That(crew.Host.all.things[0].grips[0].turn, Is.EqualTo(1), "one answer, not one after the other");
    }

    [Test]
    public void BothEndsTakenInTheSameMomentAreBothHeld([NUnit.Framework.Range(1, 10)] int seed)
    {
        var crew = new Crew(seed, 3);
        crew.machines[1].body = Crew.Body(1, 0f, 0.6f);
        crew.machines[2].body = Crew.Body(2, 5f, 0.6f);
        crew.Runs(2);
        crew.machines[1].all.Take(crew.machines[1].all.things[1], 0, ThingGrip.Both, crew.machines[1].body.chest, crew.now);
        crew.machines[2].all.Take(crew.machines[2].all.things[1], 1, ThingGrip.Both, crew.machines[2].body.chest, crew.now);
        crew.Agree("two ends");
        Assert.That((crew.Host.all.things[1].grips[0].who, crew.Host.all.things[1].grips[1].who), Is.EqualTo((1, 2)));
    }

    [Test]
    public void WhatTheCatcherSawInReachIsCaught([NUnit.Framework.Range(1, 10)] int seed)
    {
        var crew = new Crew(seed, 3);
        crew.line.lost = 0.0;
        var (throws, catches) = (crew.machines[1], crew.machines[2]);
        catches.body = Crew.Body(2, 1.2f, 8f);
        crew.Runs(2);
        throws.all.Take(throws.all.things[0], 0, ThingGrip.Left, throws.body.chest, crew.now);
        crew.Runs(1);
        throws.all.LetGo(throws.all.things[0], throws.body.left, new Vector3(0f, 4.3f, 8f), crew.now);
        bool caught = false;
        crew.Runs(2, m =>
        {
            var x = m.all.things[0];
            if (m == catches && !caught && x.flies && (x.a - m.body.chest).magnitude < 1.2f) caught = m.all.Take(x, 0, ThingGrip.Right, m.body.chest, crew.now);
        });
        Assert.That(caught, Is.True);
        crew.Agree("caught");
        Assert.That((crew.Host.all.things[0].grips[0].who, crew.Host.all.things[0].grips[0].hand), Is.EqualTo((2, ThingGrip.Right)));
    }

    [Test]
    public void WhoGoesAwayWithItLeavesItBehind([NUnit.Framework.Range(1, 10)] int seed)
    {
        var crew = new Crew(seed, 3);
        crew.Runs(2);
        var goes = crew.machines[2];
        goes.all.Take(goes.all.things[0], 0, ThingGrip.Left, goes.body.chest, crew.now);
        crew.Runs(2);
        Assert.That(crew.Host.all.things[0].grips[0].who, Is.EqualTo(2));
        goes.here = false;
        crew.Runs(2);
        crew.Agree("gone");
        var left = crew.Host.all.things[0];
        Assert.That((left.Held, left.flies), Is.EqualTo((false, false)));
        Assert.That(new Vector2(left.a.x - goes.body.left.x, left.a.z - goes.body.left.z).magnitude, Is.LessThan(0.01f));
        goes.all.Becomes(0, true, crew.now);
        Assert.That(goes.all.things[0].grips[0].who, Is.EqualTo(0), "alone again the hand still has what it had, in a world of its own");
    }

    [Test]
    public void TheHostGoneEachIsAloneAndNothingHangsInTheAir()
    {
        var crew = new Crew(3, 3);
        crew.Runs(2);
        crew.Host.all.Take(crew.Host.all.things[0], 0, ThingGrip.Left, crew.Host.body.chest, crew.now);
        crew.Runs(2);
        var stays = crew.machines[1];
        Assert.That(stays.all.things[0].grips[0].who, Is.EqualTo(0));
        stays.all.Becomes(0, true, crew.now);
        stays.body.who = 0;
        for (int i = 0; i < 60; i++) stays.all.Step(crew.now += Crew.Tick, new[] { stays.body }, new Beach());
        Assert.That((stays.all.things[0].Held, stays.all.things[0].flies), Is.EqualTo((false, false)), "the host's hand, number 0 as one's own now is, holds nothing here");
        Assert.That(stays.all.Take(stays.all.things[2], 0, ThingGrip.Left, stays.body.chest, crew.now), Is.True);
    }

    [Test]
    public void WhoComesLateSeesWhatIsThere([NUnit.Framework.Range(1, 10)] int seed)
    {
        var crew = new Crew(seed, 2);
        crew.Runs(2);
        var first = crew.machines[1];
        first.all.Take(first.all.things[0], 0, ThingGrip.Right, first.body.chest, crew.now);
        crew.Host.all.Lays(crew.Host.all.things[1], new Vector3(3f, 1f, 3f), new Vector3(8f, 1f, 3f));
        crew.Runs(2);
        var late = crew.Comes(2);
        Assert.That(late.all.Take(late.all.things[0], 0, ThingGrip.Left, late.body.chest, crew.now), Is.False, "nobody takes a thing before being told where it is");
        crew.Runs(2);
        crew.Agree("late");
        Assert.That((late.all.things[0].grips[0].who, late.all.things[1].stays), Is.EqualTo((1, true)));
    }

    [Test]
    public void ASaveOpenedIsOneAnswerForAllAndAnAskFromBeforeItIsForgotten([NUnit.Framework.Range(1, 10)] int seed)
    {
        var crew = new Crew(seed, 3);
        crew.Runs(2);
        string before = crew.Host.all.Saved;
        crew.machines[1].all.Take(crew.machines[1].all.things[0], 0, ThingGrip.Left, crew.machines[1].body.chest, crew.now);
        crew.Host.all.Loads(before, crew.now);
        crew.Runs(2);
        crew.Agree("opened");
        Assert.That(crew.Host.all.things.Any(x => x.Held), Is.False);
        crew.machines[1].all.Take(crew.machines[1].all.things[0], 0, ThingGrip.Left, crew.machines[1].body.chest, crew.now);
        crew.Agree("taken after it");
        Assert.That(crew.Host.all.things[0].grips[0].who, Is.EqualTo(1));
    }

    [Test]
    public void AMinuteOfWildHandsEndsInOneAnswer([NUnit.Framework.Range(1, 30)] int seed)
    {
        var crew = new Crew(seed, 3);
        var chance = new System.Random(seed * 7919);
        int taken = 0;
        crew.Runs(60, m =>
        {
            float way = (float)chance.NextDouble() * 6.28f;
            var near = m.all.things[(int)(crew.now / 7.0) % 3].a;
            var at = Vector3.MoveTowards(m.body.chest, new Vector3(near.x, m.body.chest.y, near.z), 0.11f) + new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way)) * 0.12f;
            m.body = Crew.Body(m.who, at.x, at.z);
            if (chance.NextDouble() > 0.12) return;
            var x = m.all.things.OrderBy(t => (t.a - m.body.chest).magnitude * (1.0 + chance.NextDouble())).First();
            int end = chance.Next(x.kind.Ends);
            if (x.EndOf(m.who) >= 0 && chance.NextDouble() < 0.6) m.all.LetGo(x, m.body.left, new Vector3(Mathf.Cos(way) * 6f, 4f, Mathf.Sin(way) * 6f), crew.now);
            else if (m.all.Take(x, end, x.kind.twoHands ? ThingGrip.Both : chance.Next(2), m.body.chest, crew.now)) taken++;
            if (seed % 3 == 0 && chance.NextDouble() < 0.02 && m == crew.Host) m.all.Loads(m.all.Saved, crew.now);
        });
        crew.Agree($"wild {seed}");
        Assert.That(taken, Is.GreaterThan(20));
    }

    static (BetweenTwo host, BetweenTwo friend) Two(double now)
    {
        var both = new[] { new BetweenTwo(), new BetweenTwo() };
        foreach (var all in both) all.Adds(new SharedKind(), Vector3.up, Vector3.up);
        both[1].Becomes(1, false, now);
        both[0].Step(now, new[] { Crew.Body(0, 0f, 0f), Crew.Body(1, 0f, 0f) }, new Beach());
        both[1].Hears(both[0].Told());
        return (both[0], both[1]);
    }

    [Test]
    public void AnAskThatComesAgainLateIsNotDoneAgain()
    {
        var (host, friend) = Two(10);
        var x = friend.things[0];
        friend.Take(x, 0, ThingGrip.Left, Vector3.up, 10);
        friend.LetGo(x, Vector3.up, Vector3.zero, 10);
        var early = friend.Asked();
        friend.Take(x, 0, ThingGrip.Left, Vector3.up, 10);
        host.Hears(1, friend.Asked(), 10);
        host.Hears(1, early, 10);
        Assert.That((host.things[0].grips[0].who, host.things[0].grips[0].turn), Is.EqualTo((1, 3)));
    }

    [Test]
    public void ATellingOvertakenByANewerOneIsNotHeard()
    {
        var (host, friend) = Two(10);
        var early = host.Told();
        host.Take(host.things[0], 0, ThingGrip.Left, Vector3.up, 10);
        Assert.That(friend.Hears(host.Told()), Is.True);
        Assert.That(friend.Hears(early), Is.False);
        Assert.That(friend.things[0].grips[0].who, Is.EqualTo(0));
    }

    [Test]
    public void AnAskFromBeforeASaveWasOpenedIsAnsweredWithNothing()
    {
        var (host, friend) = Two(10);
        var x = friend.things[0];
        friend.Take(x, 0, ThingGrip.Left, Vector3.up, 10);
        friend.LetGo(x, Vector3.up, Vector3.zero, 10);
        friend.Take(x, 0, ThingGrip.Left, Vector3.up, 10);
        host.Loads("", 10);
        host.Loads("", 10);
        host.Hears(1, friend.Asked(), 10);
        Assert.That(host.things[0].Held, Is.False);
        Assert.That(friend.Hears(host.Told()), Is.True);
        Assert.That((friend.things[0].Held, friend.Unanswered), Is.EqualTo((false, 0)));
    }

    [Test]
    public void AMomentIsExactAfterManyDaysAndNonsenseIsLeftAlone()
    {
        double day = 86400 * 40 + 0.4375;
        var said = BetweenSaid.Asks(3, new[] { new HandAsk { number = 9, deed = HandDeed.Take, thing = 2, moment = day, from = Vector3.one } });
        Assert.That(BetweenSaid.Reads(said, out int load, out var asks), Is.True);
        Assert.That((load, asks[0].number, asks[0].moment), Is.EqualTo((3, 9, day)));
        var host = new BetweenTwo();
        host.Adds(new SharedKind(), Vector3.zero, Vector3.zero);
        host.Step(0, new[] { Crew.Body(1, 0f, 0f) }, new Beach());
        foreach (var bad in new[] { null, new float[0], new[] { 1f, 0f, 5f }, new[] { 9f, 0f, 0f }, said.Take(said.Length - 1).ToArray(), said.Select(_ => float.NaN).ToArray() })
            Assert.DoesNotThrow(() => host.Hears(1, bad, 0));
        Assert.That(host.things[0].Held, Is.False);
    }
}
