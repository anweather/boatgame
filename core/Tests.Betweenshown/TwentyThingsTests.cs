using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Twenty loose things of every kind and three players with wild hands over a bad line made here (150 to 250 ms each way, a quarter lost, some twice, some overtaking): taken from the ground, out of a friend's hand and out of the air, thrown, laid in their places, some gone and some new, while the world of the machine that keeps them moves what lies. At the end there is one answer: the same things on every machine, each in one hand at most and in one place.
public class TwentyThingsTests
{
    sealed class Shore : IGroundBetween
    {
        public float Ground(Vector3 at) => at.x > 9f ? -3f : 0f;
        public float Sea(Vector3 at) => -0.4f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    sealed class Line
    {
        readonly System.Random chance;
        readonly List<(double at, Action arrives)> under = new();
        public double lost = 0.25;

        public Line(int seed) => chance = new System.Random(seed);

        public void Sends(double now, Action arrives)
        {
            if (chance.NextDouble() < lost) return;
            under.Add((now + 0.15 + 0.1 * chance.NextDouble(), arrives));
            if (chance.NextDouble() < 0.1) under.Add((now + 0.15 + 0.4 * chance.NextDouble(), arrives));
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
        public BetweenTwo all = new() { Kinds = LooseWays.Of };
        public HandsOfOne body;
        public int fell;
    }

    static readonly LooseKind[] twenty =
    {
        LooseKind.Torch, LooseKind.Torch, LooseKind.Coconut, LooseKind.Coconut, LooseKind.Coconut, LooseKind.Fish, LooseKind.Fish, LooseKind.Bucket, LooseKind.Basket, LooseKind.Egg,
        LooseKind.Egg, LooseKind.Flax, LooseKind.Flax, LooseKind.Mould, LooseKind.Hook, LooseKind.Oar, LooseKind.Parcel, LooseKind.Log, LooseKind.Timber, LooseKind.LidLamp,
    };

    sealed class Crew
    {
        public const double Tick = 1.0 / 30.0;
        public readonly List<Machine> machines = new();
        public readonly Line line;
        readonly Shore shore = new();
        readonly Dictionary<int, Vector3> rolls = new();
        public double now = 5000;
        public HandsOfOne? dog;
        public double eggsWait;
        readonly Dictionary<int, double> breaks = new();
        int ticks, next = 500;

        public Crew(int seed, int many)
        {
            line = new Line(seed);
            for (int i = 0; i < many; i++) Comes(i);
            for (int i = 0; i < twenty.Length; i++) New(twenty[i], new Vector3(i % 5 * 1.1f - 2f, 0.09f, i / 5 * 1.1f - 1f));
        }

        public Machine Host => machines[0];

        public SharedThing New(LooseKind kind, Vector3 at) => Host.all.Comes(LooseWays.Id(next++), LooseWays.Of((int)kind), at, at + (kind == LooseKind.Timber ? Vector3.right * Haul.TimberLength : Vector3.zero));

        public Machine Comes(int who)
        {
            var m = new Machine { who = who, body = Body(who, who * 0.9f, 0f) };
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
                var bodies = machines.Select(m => m.body).ToList();
                if (dog is { } d) bodies.Add(d);
                foreach (var m in machines)
                {
                    m.all.Step(now, bodies, shore);
                    m.fell += m.all.ended.Count;
                    if (m == Host) World();
                    does?.Invoke(m);
                    Whole(m);
                }
                if (ticks % 3 != 0) continue;
                foreach (var m in machines.Skip(1))
                {
                    if (m.all.Asked() is { } asked) line.Sends(now, () => Host.all.Hears(m.who, asked, now));
                    var told = Host.all.Told();
                    line.Sends(now, () => m.all.Hears(told));
                }
            }
        }

        void World()
        {
            foreach (var x in Host.all.ended.ToList())
                if (WhatItDoes.Breaks(LooseWays.Kind(x), x.met, false)) breaks[x.id] = now + eggsWait;
                else rolls[x.id] = WhatItDoes.GoesOn(LooseWays.Kind(x), x.met, x.bumped >= 0);
            foreach (var (id, at) in breaks.ToList())
            {
                if (now < at) continue;
                breaks.Remove(id);
                if (Host.all.Find(id) is { OfTheWorld: true } egg) Host.all.Goes(egg);
            }
            foreach (var (x, ask) in Host.all.laid) (x.a, x.b) = (ask.from, ask.from + (x.b - x.a));
            Host.all.laid.Clear();
            foreach (int id in rolls.Keys.ToList())
            {
                if (Host.all.Find(id) is not { OfTheWorld: true } x || rolls[id].magnitude < 0.05f)
                {
                    rolls.Remove(id);
                    continue;
                }
                var by = rolls[id] * (float)Tick;
                rolls[id] *= 0.93f;
                (x.a, x.b) = (x.a + by, x.b + by);
            }
        }

        static void Whole(Machine m)
        {
            Assert.That(m.all.things.Select(x => x.id).Distinct().Count(), Is.EqualTo(m.all.things.Count), "no thing twice");
            foreach (var x in m.all.things) Assert.That(float.IsNaN(x.a.x + x.a.y + x.a.z + x.b.x + x.b.y + x.b.z), Is.False);
            foreach (var one in m.all.things.SelectMany(x => x.grips).Where(g => g.Held).GroupBy(g => g.who))
            {
                Assert.That(one.Count(g => g.Uses(ThingGrip.Left)), Is.LessThanOrEqualTo(1), "one hand, one thing");
                Assert.That(one.Count(g => g.Uses(ThingGrip.Right)), Is.LessThanOrEqualTo(1), "one hand, one thing");
            }
        }

        public void Agree(string when)
        {
            line.lost = 0.0;
            Runs(5);
            foreach (var m in machines.Skip(1))
            {
                Assert.That((m.all.Unanswered, m.all.Whole), Is.EqualTo((0, true)), when);
                Assert.That(m.all.things.Select(x => (x.id, x.kind.number)), Is.EqualTo(Host.all.things.Select(x => (x.id, x.kind.number))), when);
                foreach (var h in Host.all.things)
                {
                    var x = m.all.Find(h.id);
                    string what = $"{when}: {LooseWays.Kind(h)} {h.id} seen by {m.who}";
                    for (int e = 0; e < 2; e++) Assert.That((x.grips[e].who, x.grips[e].turn, x.grips[e].hand), Is.EqualTo((h.grips[e].who, h.grips[e].turn, h.grips[e].hand)), what);
                    Assert.That((x.flies, x.place, x.slot, x.on), Is.EqualTo((h.flies, h.place, h.slot, h.on)), what);
                    if (!x.Held) Assert.That((x.a - h.a).magnitude, Is.LessThan(0.05f), what);
                }
            }
        }
    }

    [Test]
    public void AMinuteOfWildHandsOnTwentyThingsEndsInOneAnswer([NUnit.Framework.Range(1, 24)] int seed)
    {
        var crew = new Crew(seed, 3);
        var chance = new System.Random(seed * 104729);
        int taken = 0, handed = 0, caught = 0, laid = 0;
        crew.Runs(60, m =>
        {
            if (m.all.things.Count == 0) return;
            float way = (float)chance.NextDouble() * 6.28f;
            var at = Vector3.MoveTowards(m.body.chest, new Vector3(0f, 1.1f, 0f), 0.04f) + new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way)) * 0.12f;
            m.body = Crew.Body(m.who, at.x, at.z);
            if (m == crew.Host && chance.NextDouble() < 0.004) crew.New(LooseKind.Egg, new Vector3(0f, 0.09f, 0f));
            if (m == crew.Host && chance.NextDouble() < 0.002) crew.New(LooseKind.Flax, at);
            if (chance.NextDouble() > 0.2) return;
            var x = m.all.things.OrderBy(t => (t.EndAt(0, crew.now) - m.body.chest).magnitude * (1.0 + chance.NextDouble())).First();
            var mine = m.all.In(m.who, chance.Next(2));
            if (mine != null && chance.NextDouble() < 0.5)
            {
                if (chance.NextDouble() < 0.2 && m.all.Lay(mine, new HandAsk { from = m.body.left, turn = Quaternion.identity, place = ThingPlace.Stood, slot = chance.Next(6), where = 4 }, crew.now)) laid++;
                else m.all.LetGo(mine, m.body.left, new Vector3(Mathf.Cos(way) * 7f, 4f, Mathf.Sin(way) * 7f), crew.now);
                return;
            }
            bool held = x.Held, flew = x.flies;
            int end = chance.Next(x.kind.Ends);
            if (!m.all.Take(x, end, x.kind.twoHands ? ThingGrip.Both : chance.Next(2), m.body.chest, crew.now)) return;
            taken++;
            if (held) handed++;
            if (flew) caught++;
        });
        crew.Agree($"wild {seed}");
        Assert.That((taken > 60, handed > 5, caught > 5, laid > 2), Is.EqualTo((true, true, true, true)), $"{taken} taken, {handed} out of a hand, {caught} out of the air, {laid} laid");
    }

    [Test]
    public void WhoComesLateHasTwoHundredThingsInAFewSeconds()
    {
        var crew = new Crew(5, 2);
        for (int i = 0; i < 180; i++) crew.New(LooseKind.Flax, new Vector3(i % 20 * 0.3f - 5f, 0.09f, i / 20 * 0.4f + 6f));
        crew.Runs(4);
        var late = crew.Comes(2);
        double at = crew.now;
        while (!late.all.Whole && crew.now < at + 20) crew.Runs(0.1);
        Assert.That(crew.now - at, Is.LessThan(5.0));
        crew.Agree("late");
    }

    [Test]
    public void WhatLiesStillCostsTheLineNextToNothing()
    {
        var crew = new Crew(5, 2);
        crew.Runs(4);
        Assert.That(crew.Host.all.Stirs(), Is.False, "nothing is said but the page that goes round");
        var most = crew.Host.all.Told().Length;
        Assert.That(most, Is.LessThan(BetweenSaid.Head + 4 + BetweenOwed.Page * BetweenSaid.ThingWide));
        crew.Host.all.Take(crew.Host.all.things[2], 0, ThingGrip.Left, crew.Host.all.things[2].a, crew.now);
        Assert.That(crew.Host.all.Stirs(), Is.True);
    }

    [Test]
    public void AFlightEndsOnceOnEachMachine([NUnit.Framework.Range(1, 8)] int seed)
    {
        var crew = new Crew(seed, 2);
        crew.Runs(3);
        var friend = crew.machines[1];
        foreach (var m in crew.machines) m.fell = 0;
        var nut = friend.all.things.First(x => LooseWays.Kind(x) == LooseKind.Coconut);
        friend.body = Crew.Body(1, nut.a.x, nut.a.z);
        Assert.That(friend.all.Take(nut, 0, ThingGrip.Right, friend.body.chest, crew.now), Is.True);
        crew.Runs(1);
        friend.all.LetGo(nut, friend.body.right, seed % 2 == 0 ? Vector3.zero : new Vector3(-5f, 5f, 0f), crew.now);
        crew.Runs(4);
        Assert.That(crew.machines.Select(m => m.fell), Is.All.EqualTo(1));
        crew.Agree("thrown once");
    }

    [Test]
    public void AnEggCaughtAtTheLastMomentIsWholeThoughTheAskComesLate([NUnit.Framework.Range(1, 8)] int seed)
    {
        var crew = new Crew(seed, 2) { eggsWait = WhatItDoes.LateCatch };
        crew.Runs(3);
        crew.line.lost = 0.0;
        var friend = crew.machines[1];
        var egg = crew.New(LooseKind.Egg, new Vector3(0f, 0.09f, 5f));
        crew.Runs(1);
        friend.body = Crew.Body(1, 0f, 5f);
        crew.Host.body = Crew.Body(0, 0f, 0f);
        (egg.a, egg.b) = (new Vector3(0f, 1f, 0.5f), new Vector3(0f, 1f, 0.5f));
        crew.Host.all.Take(egg, 0, ThingGrip.Left, crew.Host.body.chest, crew.now);
        crew.Host.all.LetGo(egg, new Vector3(0f, 1.2f, 0.5f), new Vector3(0f, 3f, 5.5f), crew.now);
        bool caught = false;
        crew.Runs(2, m =>
        {
            if (m != friend || caught || m.all.Find(egg.id) is not { flies: true } seen || seen.a.y > 0.4f || seen.Going(crew.now).y > 0f) return;
            caught = m.all.Take(seen, 0, ThingGrip.Right, m.body.chest, crew.now);
        });
        Assert.That(caught, Is.True);
        crew.Agree("the last moment");
        Assert.That(crew.Host.all.Find(egg.id)?.grips[0].who, Is.EqualTo(1));
    }

    [Test]
    public void TheDogIsOneMoreMouthAndAHandTakesItOutOfThere()
    {
        var crew = new Crew(4, 2);
        crew.Runs(3);
        var nut = crew.Host.all.things.First(x => LooseWays.Kind(x) == LooseKind.Coconut);
        var mouth = nut.a + new Vector3(0f, 0.4f, 0.3f);
        crew.dog = new HandsOfOne { who = LooseWays.Dog, chest = mouth, left = mouth, right = mouth };
        crew.Runs(0.1);
        Assert.That(crew.Host.all.Gives(nut, LooseWays.Dog, ThingGrip.Right, crew.now), Is.True);
        crew.Runs(2);
        var friend = crew.machines[1];
        var seen = friend.all.Find(nut.id);
        Assert.That((seen.grips[0].who, (seen.a - mouth).magnitude < 0.01f), Is.EqualTo((LooseWays.Dog, true)));
        friend.body = Crew.Body(1, mouth.x, mouth.z - 0.8f);
        Assert.That(friend.all.Take(seen, 0, ThingGrip.Left, friend.body.chest, crew.now), Is.True);
        crew.Agree("out of his mouth");
        Assert.That(nut.grips[0].who, Is.EqualTo(1));
        Assert.That(crew.Host.all.Gives(nut, LooseWays.Dog, ThingGrip.Right, crew.now), Is.False);
        friend.all.LetGo(friend.all.Find(nut.id), mouth, Vector3.zero, crew.now);
        crew.Runs(2);
        Assert.That(crew.Host.all.Gives(nut, LooseWays.Dog, ThingGrip.Right, crew.now), Is.True);
        crew.dog = null;
        crew.Agree("he went to lie down");
        Assert.That(nut.Held, Is.False, "he lays it down");
    }

    [Test]
    public void AThingInTheHandsOfTheWorldAgainIsInNobodys()
    {
        var crew = new Crew(2, 2);
        crew.Runs(3);
        var friend = crew.machines[1];
        var x = friend.all.things[0];
        friend.all.Take(x, 0, ThingGrip.Left, x.a + Vector3.up, crew.now);
        crew.Runs(2);
        crew.Host.all.OutOfHand(crew.Host.all.things[0]);
        crew.Agree("washed up");
        Assert.That(friend.all.In(1, ThingGrip.Left), Is.Null);
        var given = crew.New(LooseKind.Fish, Vector3.up);
        Assert.That(crew.Host.all.Gives(given, 1, ThingGrip.Left, crew.now), Is.True, "bought at a stall, straight into the hand");
        Assert.That(crew.Host.all.Gives(crew.New(LooseKind.Fish, Vector3.up), 1, ThingGrip.Left, crew.now), Is.False, "a full hand gets nothing more");
        crew.Agree("given");
        Assert.That(friend.all.In(1, ThingGrip.Left).id, Is.EqualTo(given.id));
    }
}
