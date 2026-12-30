// The third note played as the game plays it, with no Unity (brief 390): two machines, the one that decides and a friend's that hears of it a tenth of a second late, both by the world's own clock. One goes from the child to the net to the shut door; a friend does; both hear the chord at the same moment; one hums wrong, late, or at nobody; a friend goes away in the middle, or the one who decides does; somebody joins half way; nobody comes at all, and the town puts the note in itself. After every one of them they wait again the next day, and nothing is ever changed while somebody is near.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThirdPlayedTests
{
    const float Dt = 1f / 30f, Late = 0.1f, Told = 0.5f, Day = 2400f, HourSeconds = Day / 24f;

    static readonly Vector3 Off = new(1.3f, 0f, 1f), Away = new(60f, -20f, 40f);

    sealed class Body
    {
        public int who;
        public Vector3 at = Away, was = Away;
        public float look;
        public bool hand;
        public readonly ThirdHum hum = new();
    }

    sealed class Machine
    {
        public int who;
        public bool decides;
        public ThirdKeeping kept;
        public readonly ThirdSung sung = new();
        public readonly Dictionary<int, ThirdOne> heard = new();
        public readonly List<(string what, double at)> rang = new();
        readonly bool[] rings = new bool[3];

        public void Notes()
        {
            for (int i = 0; i < 3; i++)
            {
                bool now = sung.rings[i] > 0.05f && kept.State(i) is ThirdState.Laughs or ThirdState.Filled or ThirdState.Full && sung.rings[i] > 0.05f;
                if (now && !rings[i]) rang.Add(($"{i}", kept.clock));
                rings[i] = now;
            }
        }
    }

    sealed class Reef
    {
        public double clock = 100000.0;
        public float hour;
        public int day = 7;
        public readonly List<Machine> machines = new();
        public readonly List<Body> bodies = new();
        readonly List<(double at, Action does)> post = new();
        double told;

        public Reef(int players, float hour = 10f)
        {
            this.hour = hour;
            for (int i = 0; i < players; i++) Joins(i, i == 0);
        }

        static bool Night(float hour) => hour > 21.6f || hour < 1.7f;

        public Machine Joins(int who, bool decides)
        {
            var m = new Machine { who = who, decides = decides, kept = new ThirdKeeping(clock, day, Night(hour)) };
            machines.Add(m);
            bodies.Add(new Body { who = who });
            return m;
        }

        public void Leaves(int who)
        {
            machines.RemoveAll(m => m.who == who);
            bodies.RemoveAll(b => b.who == who);
            foreach (var m in machines) m.heard.Remove(who);
            if (machines.Count > 0 && !machines.Any(m => m.decides)) machines[0].decides = true;
        }

        public ThirdKeeping Host => machines.First(m => m.decides).kept;

        public Body this[int who] => bodies.First(b => b.who == who);

        void Hums(Body b, Machine own)
        {
            b.hum.Step(Dt, clock, b.hand, 1, true, true, b.look, r => own.kept.Drawn(b.who, r));
            float pace = Vector3.Distance(b.at, b.was) / Dt;
            b.was = b.at;
            var one = new ThirdOne { who = b.who, at = b.at, ratio = b.hum.ratio, loud = b.hum.loud, since = b.hum.since, pace = pace };
            own.heard[b.who] = one;
            foreach (var m in machines) if (m != own) post.Add((clock + Late, () => { if (bodies.Any(o => o.who == one.who)) m.heard[one.who] = one; }));
        }

        void Tell()
        {
            var host = machines.First(m => m.decides);
            if (!host.kept.changed && clock < told) return;
            (host.kept.changed, told) = (false, clock + Told);
            string text = host.kept.Text();
            foreach (var m in machines) if (m != host) post.Add((clock + Late, () => { if (!m.decides) Assert.IsTrue(m.kept.Read(text), text); }));
        }

        public void Step()
        {
            clock += Dt;
            hour += Dt / HourSeconds;
            if (hour >= 24f) (hour, day) = (hour - 24f, day + 1);
            foreach (var (at, does) in post.Where(p => p.at <= clock).ToArray()) does();
            post.RemoveAll(p => p.at <= clock);
            foreach (var b in bodies) Hums(b, machines.First(m => m.who == b.who));
            foreach (var m in machines)
            {
                var near = m.heard.Values.Where(o => Vector3.Distance(o.at, ThirdKeeping.Door) < 90f && o.at != Away).ToList();
                m.kept.Step(Dt, clock, day, Night(hour), ThirdKeeping.TownSince(hour, HourSeconds), m.decides, near);
                m.sung.Step(m.kept, Dt, m.heard.TryGetValue(m.who, out var o) ? o.at : Away);
                m.Notes();
            }
            if (machines.Count > 0) Tell();
        }

        public void Waits(float s, Action<float> each = null)
        {
            for (float t = 0f; t < s; t += Dt)
            {
                each?.Invoke(t);
                Step();
            }
        }

        public bool Until(Func<bool> so, float most, Action<float> each = null)
        {
            for (float t = 0f; t < most && !so(); t += Dt)
            {
                each?.Invoke(t);
                Step();
            }
            return so();
        }

        public void By(Body b, Vector3 at) => b.at = at;

        public void Hums(Body b, int i, float seconds, float off = 0f)
        {
            b.look = ThirdNote.LookFor(ReefChord.Of(ThirdKeeping.Family(i), Host.Free(i)) + off);
            b.hand = true;
            Waits(seconds);
            b.hand = false;
            Waits(0.4f);
        }

        public void Fills(Body b, int i, ThirdState to)
        {
            for (int k = 0; k < 6 && Host.State(i) != to; k++)
            {
                By(b, Host.At(i) + Off);
                Hums(b, i, 3.5f);
            }
            Assert.That(Host.State(i), Is.EqualTo(to), Host.Text());
        }

        public void Pulls(Body b, int most = 12)
        {
            By(b, ThirdKeeping.NetAt + Off);
            b.look = ThirdNote.LookFor(ReefChord.Of(ThirdKeeping.Family(ThirdKeeping.Net), 2));
            var own = machines.First(m => m.who == b.who).kept;
            Until(() => Host.State(ThirdKeeping.Net) == ThirdState.Full, most * ThirdNote.PullEvery, _ => b.hand = own.Pull.t > ThirdNote.PullAt && own.Pull.t < 2f);
            b.hand = false;
        }
    }

    static void TheNextDayIsRight(Reef r)
    {
        foreach (var b in r.bodies) (b.at, b.hand) = (Away, false);
        int day = r.day;
        Assert.That(r.Until(() => r.day > day && r.hour > 8f, Day * 1.5f));
        var fresh = new ThirdKeeping(r.clock, r.day, false);
        foreach (var m in r.machines)
        {
            for (int i = 0; i < 3; i++) Assert.That(m.kept.State(i), Is.EqualTo(fresh.State(i)), $"{i}: {m.kept.Text()}");
            Assert.That((m.kept.station, m.kept.round, m.kept.townIn), Is.EqualTo((0, 0, 0.0)));
            Assert.That(m.kept.net, Is.LessThan(ThirdNote.NetDeep));
            Assert.That(m.kept.At(ThirdKeeping.Child), Is.EqualTo(ThirdKeeping.Stations[0]));
        }
    }

    static void TheChildLaughs(Reef r, Body b)
    {
        r.Fills(b, ThirdKeeping.Child, ThirdState.Laughs);
        Assert.That(r.Until(() => r.Host.State(ThirdKeeping.Child) != ThirdState.Laughs, 6f));
        r.Until(() => !r.Host.ChildSwims, 8f);
    }

    static void ItGoesWell(int players, int plays)
    {
        var r = new Reef(players);
        var b = r[plays];
        foreach (var o in r.bodies) o.at = ThirdKeeping.Begins;
        TheChildLaughs(r, b);
        Assert.That(r.Host.station, Is.EqualTo(1));
        TheChildLaughs(r, b);
        TheChildLaughs(r, b);
        Assert.That(r.Host.station, Is.EqualTo(2));
        r.Pulls(b);
        Assert.That(r.Host.State(ThirdKeeping.Net), Is.EqualTo(ThirdState.Full));
        Assert.That(r.Until(() => r.Host.State(ThirdKeeping.Child) == ThirdState.Hushed && !r.Host.ChildSwims, 16f), r.Host.Text());
        r.Fills(b, ThirdKeeping.Alone, ThirdState.Filled);
        r.Waits(3f);
        foreach (var m in r.machines) Assert.That(m.kept.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Filled));
        TheNextDayIsRight(r);
    }

    [Test]
    public void OneAloneGoesFromTheChildToTheNetToTheDoor() => ItGoesWell(1, 0);

    [Test]
    public void AFriendWhoseMachineDoesNotDecideDoesTheSame() => ItGoesWell(2, 1);

    [Test]
    public void BothHearTheChordAtTheSameMoment()
    {
        foreach (int who in new[] { 0, 1 })
        {
            var r = new Reef(2);
            foreach (var b in r.bodies) b.at = ThirdKeeping.Begins;
            r.Fills(r[who], ThirdKeeping.Child, ThirdState.Laughs);
            r.Pulls(r[who]);
            r.Fills(r[who], ThirdKeeping.Alone, ThirdState.Filled);
            r.Waits(1f);
            var (mine, friends) = (r.machines[0].rang, r.machines[1].rang);
            Assert.That(mine.Select(x => x.what), Is.EqualTo(new[] { "0", "1", "2" }));
            Assert.That(friends.Select(x => x.what), Is.EqualTo(mine.Select(x => x.what)));
            for (int i = 0; i < mine.Count; i++) Assert.That(friends[i].at, Is.EqualTo(mine[i].at).Within(Dt * 0.5), mine[i].what);
        }
    }

    [Test]
    public void WhatIsHummedIsTheSameOnBothMachinesWhileNobodySings()
    {
        var r = new Reef(2);
        foreach (var b in r.bodies) b.at = ThirdKeeping.Begins;
        float apart = 0f, most = 0f;
        r.Waits(1f);
        r.Waits(20f, _ =>
        {
            for (int i = 0; i < 3; i++)
                for (int n = 0; n < 3; n++)
                {
                    float a = r.machines[0].sung.notes[i][n], c = r.machines[1].sung.notes[i][n];
                    (apart, most) = (Mathf.Max(apart, Mathf.Abs(a - c)), Mathf.Max(most, a));
                }
        });
        Assert.That(most, Is.GreaterThan(0.5f));
        Assert.That(apart, Is.LessThan(0.02f));
    }

    [Test]
    public void AWrongNoteAndAHumAtNobodyChangeNothing()
    {
        var r = new Reef(2);
        r.By(r[0], ThirdKeeping.AloneAt + Off);
        r.By(r[1], ThirdKeeping.NetAt + Off);
        r[1].look = ThirdNote.LookFor(2.5f);
        r.Waits(40f, t =>
        {
            r[0].look = 4f;
            r[0].hand = t % 15f < 11f;
            r[1].hand = r.machines[1].kept.Pull.t > 2.3f;
        });
        Assert.That(r.Host.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Asks));
        Assert.That(r.Host.State(ThirdKeeping.Net), Is.EqualTo(ThirdState.Hauls));
        r[0].hand = r[1].hand = false;
        r.Fills(r[0], ThirdKeeping.Alone, ThirdState.Filled);
        TheNextDayIsRight(r);
    }

    [Test]
    public void StayingBesideTheDoorIsAnAnswerAndANoteStillAfterIt()
    {
        var r = new Reef(2);
        r.By(r[1], ThirdKeeping.AloneAt + Off);
        r.Waits(14f);
        foreach (var m in r.machines) Assert.That(m.kept.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Kept));
        r.Fills(r[1], ThirdKeeping.Alone, ThirdState.Filled);
        TheNextDayIsRight(r);
    }

    [Test]
    public void AFriendWhoLeavesInTheMiddleOfAHumLeavesNoHumBehind()
    {
        var r = new Reef(2);
        foreach (var b in r.bodies) b.at = ThirdKeeping.Begins;
        r[1].look = ThirdNote.LookFor(1.5f) + 3f;
        r[1].hand = true;
        r.Waits(1f);
        Assert.That(r.Host.Best(ThirdKeeping.Child).own, Is.GreaterThan(0f));
        r.Leaves(1);
        r.Waits(1f);
        Assert.That(r.Host.Best(ThirdKeeping.Child).own, Is.EqualTo(0f));
        TheChildLaughs(r, r[0]);
        TheNextDayIsRight(r);
    }

    [Test]
    public void AFriendWhoLeavesTheNetHalfWayLeavesItWhereItIsAndItSlipsNoFurtherThanItsHauler()
    {
        var r = new Reef(2);
        r.Pulls(r[1], 4);
        float net = r.Host.net;
        Assert.That(net, Is.InRange(1f, 2.9f));
        r.Leaves(1);
        r.Waits(10f);
        Assert.That(r.Host.net, Is.GreaterThanOrEqualTo(net - 0.01f));
        r.Pulls(r[0]);
        Assert.That(r.Host.State(ThirdKeeping.Net), Is.EqualTo(ThirdState.Full));
        TheNextDayIsRight(r);
    }

    [Test]
    public void WhenTheOneWhoDecidesGoesTheOtherGoesOnFromThere()
    {
        var r = new Reef(2);
        foreach (var b in r.bodies) b.at = ThirdKeeping.Begins;
        TheChildLaughs(r, r[1]);
        r.Pulls(r[1], 4);
        r.Waits(1f);
        var (station, net) = (r.Host.station, r.Host.net);
        r.Leaves(0);
        r.Step();
        Assert.That((r.Host.station, r.Host.net), Is.EqualTo((station, net)));
        r.Pulls(r[1]);
        r.Fills(r[1], ThirdKeeping.Alone, ThirdState.Filled);
        TheNextDayIsRight(r);
    }

    [Test]
    public void WhoeverJoinsHalfWaySeesItAsItIs()
    {
        var r = new Reef(1);
        r[0].at = ThirdKeeping.Begins;
        TheChildLaughs(r, r[0]);
        r.Pulls(r[0], 3);
        r.Fills(r[0], ThirdKeeping.Alone, ThirdState.Filled);
        var late = r.Joins(1, false);
        r[1].at = ThirdKeeping.AloneAt + Off;
        r.Waits(1.5f);
        for (int i = 0; i < 3; i++)
        {
            Assert.That(late.kept.State(i), Is.EqualTo(r.Host.State(i)));
            Assert.That(Vector3.Distance(late.kept.At(i), r.Host.At(i)), Is.LessThan(0.01f));
            Assert.That(late.kept.Since(i), Is.EqualTo(r.Host.Since(i)).Within(0.02f));
        }
        Assert.That(late.kept.net, Is.EqualTo(r.Host.net).Within(0.01f));
        Assert.That(late.rang, Has.None.Matches<(string what, double at)>(x => x.what == "0"));
        TheNextDayIsRight(r);
    }

    [Test]
    public void WhenNobodyComesTheTownPutsTheNoteInItselfAndTheNextDayAllWaitAgain()
    {
        var r = new Reef(2);
        r.Until(() => r.hour > 20.5f, Day);
        Assert.That(r.Host.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Filled));
        Assert.That(r.Host.townIn, Is.EqualTo(0.0));
        Assert.That(r.Host.State(ThirdKeeping.Child), Is.EqualTo(ThirdState.Asks));
        TheNextDayIsRight(r);
    }

    [Test]
    public void OneOfUsPutsItInAtTheHourOfTheLampsBeforeTheNeighboursDo()
    {
        var r = new Reef(2, 18.5f);
        r[1].at = new Vector3(-14f, -22f, 12f);
        r[1].look = ThirdNote.LookFor(2.5f);
        r.Until(() => r.Host.town is { } t && ThirdNote.TownLacks(t), 80f);
        r[1].hand = true;
        r.Waits(3.5f);
        r[1].hand = false;
        foreach (var m in r.machines)
        {
            Assert.That(m.kept.townIn, Is.GreaterThan(0.0));
            Assert.That(m.sung.takes, Is.GreaterThan(0.8f));
        }
        Assert.That(r.machines[1].sung.townHums, Is.EqualTo(r.machines[0].sung.townHums).Within(0.01f));
        TheNextDayIsRight(r);
    }

    [Test]
    public void NobodyComesOrGoesWhileSomebodyIsNear()
    {
        var r = new Reef(1, 21f);
        r[0].at = ThirdKeeping.AloneAt + Off * 3f;
        r.Until(() => r.hour is > 9f and < 10f, Day);
        Assert.That(r.Host.State(ThirdKeeping.Alone), Is.Not.EqualTo(ThirdState.Asleep));
        r[0].at = Away;
        r.Waits(1f);
        Assert.That(r.Host.all[ThirdKeeping.Alone].day, Is.EqualTo(r.day));
        Assert.That(r.Host.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Asks));
    }

    [Test]
    public void AHandThatWasClosedOnSomethingHumsNothing()
    {
        var hum = new ThirdHum();
        for (int i = 0; i < 30; i++) hum.Step(Dt, i, true, 0, i > 10, true, 0f, r => r);
        Assert.That(hum.loud, Is.EqualTo(0f));
        hum.Step(Dt, 31, false, 0, true, true, 0f, r => r);
        for (int i = 0; i < 30; i++) hum.Step(Dt, 32 + i, true, 0, i == 0, true, 0f, r => r);
        Assert.That((hum.Sounds, hum.hand), Is.EqualTo((true, 0)));
        for (int i = 0; i < 480; i++) hum.Step(Dt, 80 + i, true, 0, true, true, 0f, r => r);
        Assert.That(hum.Sounds, Is.False);
        for (int i = 0; i < 9; i++) hum.Step(Dt, 600 + i, true, 0, true, false, 0f, r => r);
        Assert.That(hum.Closed, Is.False);
    }

    [Test]
    public void ALineThatIsNotOursIsNotRead()
    {
        var k = new ThirdKeeping(5.0, 1, false);
        string text = k.Text();
        Assert.That(k.Read(text) && k.Text() == text);
        Assert.That(k.Read(text + " 1") || k.Read("2" + text.Substring(1)) || k.Read("") || k.Read(text.Replace(" ", " x")), Is.False);
        Assert.That(text.Length, Is.LessThan(250));
    }

    [Test]
    public void TheThirdNoteGoesOnFromWhereItWas()
    {
        var kept = new ThirdKeeping(5000.0, 1, false);
        kept.clock = 5000.0 + 20.0;
        kept.all[ThirdKeeping.Net].Goes(ThirdState.Full, 5000.0 + 25.0);
        float since = kept.Since(ThirdKeeping.Net);
        kept.ClockWentBack(5000.0 + 20.0, 4000.0);
        Assert.AreEqual(since, kept.Since(ThirdKeeping.Net), 1e-3f);
        Assert.IsFalse(kept.all[ThirdKeeping.Net].Turned(4000.0 + 4.0));
        Assert.IsTrue(kept.all[ThirdKeeping.Net].Turned(4000.0 + 6.0));
        Assert.AreEqual(double.MaxValue, kept.all[ThirdKeeping.Child].turns, "one that waits for nothing still waits for nothing");
    }
}
