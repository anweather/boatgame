using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The crew's wings (WingKeeping), alone and played by two and three machines with the wire between them slow: two reach for one wing at once and one gets it, a friend goes away in the air and nobody is left with their wing, the game is saved in the air and nobody wakes there, what is lost hangs there again by the second morning.
public class WingKeepingTests
{
    static readonly Vector3 There = new(-4210.5f, 0.25f, 311f);

    [Test]
    public void OneEachAndNoneInAStorm()
    {
        var k = new WingKeeping();
        Assert.IsFalse(k.Take(0, 7, 0.5f), "lashed");
        Assert.IsTrue(k.Take(0, 7, 0f));
        Assert.IsFalse(k.Take(1, 7, 0f), "one has one already");
        Assert.IsFalse(k.Take(0, 8, 0f), "it is on somebody's back");
        Assert.IsTrue(k.Take(1, 8, 0f));
        Assert.IsFalse(k.Take(0, 9, 0f));
        Assert.IsFalse(k.Take(2, 9, 0f));
        Assert.IsTrue(k.PutBack(7));
        Assert.IsTrue(k.Take(0, 9, 0f));
        Assert.IsFalse(k.PutBack(7), "nothing to put back");
    }

    [Test]
    public void WhereItComesDownItLies([Values] WingComesDown how)
    {
        var k = new WingKeeping();
        k.Take(1, 3, 0f);
        Assert.IsTrue(k.Leaps(3));
        Assert.AreEqual(how != WingComesDown.Flies, k.ComesDown(3, how, There, 1.5f, 4));
        var expected = how switch
        {
            WingComesDown.Flies => WingLies.Aloft, WingComesDown.OnItsFeet => WingLies.Carried, WingComesDown.InTheNets => WingLies.OnTheRack, WingComesDown.InTheTrees => WingLies.Broken, _ => WingLies.Afloat,
        };
        Assert.AreEqual(expected, k.wings[1].lies);
        Assert.AreEqual(WingLies.OnTheRack, k.wings[0].lies);
        if (expected is WingLies.Afloat or WingLies.Broken) Assert.IsFalse(k.Take(1, 3, 0f), "a wet or a broken wing is no wing");
    }

    [Test]
    public void ALostWingHangsThereAgainOnTheSecondMorning()
    {
        var k = new WingKeeping();
        k.Take(0, 1, 0f);
        k.Leaps(1);
        k.ComesDown(1, WingComesDown.Plunged, There, 0f, 10);
        Assert.IsFalse(k.Morning(11));
        Assert.AreEqual(WingLies.Afloat, k.wings[0].lies);
        Assert.IsTrue(k.Morning(12));
        Assert.AreEqual(WingLies.OnTheRack, k.wings[0].lies);
        Assert.IsFalse(k.Morning(13), "it says so once");
    }

    [Test]
    public void OneLaidOnABeachIsTakenUpAgain()
    {
        var k = new WingKeeping();
        k.Take(0, 1, 0f);
        k.Leaps(1);
        k.ComesDown(1, WingComesDown.OnItsFeet, There, 0f, 3);
        Assert.IsTrue(k.LaysDown(1, There, 0.5f, 3));
        Assert.IsTrue(k.Take(0, 2, 0.9f), "only the rack's are lashed");
    }

    [Test]
    public void WhatIsToldIsHeard()
    {
        var k = new WingKeeping();
        k.Take(0, 4, 0f);
        k.Take(1, 5, 0f);
        k.Leaps(5);
        k.ComesDown(5, WingComesDown.AlongTheWaves, There, -1.25f, 9);
        var o = new WingKeeping();
        o.Hears(k.Text);
        Assert.AreEqual(k.Text, o.Text);
        Assert.Less((o.wings[1].at - There).magnitude, 0.01f);
        o.Hears("");
        Assert.IsTrue(o.wings.All(w => w.lies == WingLies.OnTheRack));
    }

    [Test]
    public void NobodyIsSavedInTheAir()
    {
        var k = new WingKeeping();
        Assert.AreEqual("", k.Saved, "an old save stays as it was");
        k.Take(0, 4, 0f);
        k.Leaps(4);
        Assert.AreEqual("", k.Saved);
        Assert.AreEqual(WingLies.Aloft, k.wings[0].lies, "saving took it from whoever flies");
        k.Take(1, 5, 0f);
        k.Leaps(5);
        k.ComesDown(5, WingComesDown.InTheTrees, There, 0f, 2);
        var woken = new WingKeeping();
        woken.Hears(k.Saved);
        Assert.AreEqual(WingLies.OnTheRack, woken.wings[0].lies);
        Assert.AreEqual(WingLies.Broken, woken.wings[1].lies);
    }

    sealed class Table
    {
        public readonly WingKeeping[] knows;
        readonly List<(double at, int to, Action<WingKeeping> what)> wire = new();
        readonly double slow;
        double now;

        public Table(int machines, double slow)
        {
            knows = Enumerable.Range(0, machines).Select(_ => new WingKeeping()).ToArray();
            this.slow = slow;
        }

        public void Asks(int who, Func<WingKeeping, bool> deed)
        {
            void Decided(WingKeeping host)
            {
                if (deed(host)) Tells();
            }
            if (who == 0) Decided(knows[0]);
            else wire.Add((now + slow * (1.0 + 0.1 * who), 0, Decided));
        }

        void Tells()
        {
            string said = knows[0].Text;
            for (int i = 1; i < knows.Length; i++) wire.Add((now + slow * (1.0 + 0.1 * i), i, k => k.Hears(said)));
        }

        public void Runs(double seconds)
        {
            for (double till = now + seconds; now < till; now += 0.02)
                foreach (var m in wire.Where(m => m.at <= now).OrderBy(m => m.at).ToList())
                {
                    wire.Remove(m);
                    m.what(knows[m.to]);
                }
        }

        public void Agree()
        {
            foreach (var k in knows) Assert.AreEqual(knows[0].Text, k.Text);
        }
    }

    [Test]
    public void TwoReachForOneWingAndOneHasIt([Values(0.03, 0.2, 0.6)] double slow)
    {
        var t = new Table(2, slow);
        t.Asks(1, k => k.Take(0, 1, 0f));
        t.Runs(slow * 0.5);
        t.Asks(0, k => k.Take(0, 0, 0f));
        t.Runs(3.0);
        t.Agree();
        Assert.AreEqual(0, t.knows[1].wings[0].who, "the host decides, by who asked it first");
        Assert.AreEqual(-1, t.knows[1].Of(1));
        t.Asks(1, k => k.Take(1, 1, 0f));
        t.Runs(3.0);
        t.Agree();
        Assert.AreEqual(1, t.knows[1].Of(1), "there is another for the friend");
    }

    [Test]
    public void AFriendWhoGoesAwayInTheAirLeavesTheirWingOnTheRack()
    {
        var t = new Table(3, 0.15);
        t.Asks(1, k => k.Take(0, 1, 0f));
        t.Asks(2, k => k.Take(1, 2, 0f));
        t.Runs(1.0);
        t.Asks(1, k => k.Leaps(1));
        t.Asks(2, k => k.Leaps(2));
        t.Runs(1.0);
        t.Agree();
        t.Asks(0, k => k.Goes(1));
        t.Runs(1.0);
        t.Agree();
        Assert.AreEqual(WingLies.OnTheRack, t.knows[2].wings[0].lies);
        Assert.AreEqual(WingLies.Aloft, t.knows[2].wings[1].lies, "the other flies on");
        t.Asks(2, k => k.ComesDown(2, WingComesDown.AlongTheWaves, There, 0f, 1));
        t.Runs(1.0);
        t.Agree();
        Assert.AreEqual(WingLies.Afloat, t.knows[0].wings[1].lies);
    }

    [Test]
    public void WhoeverTheLineBreaksForKeepsTheirOwnWingAndNotTheHosts()
    {
        const int host = 0, friend = 1, alone = 0;
        var k = new WingKeeping();
        k.Take(0, host, 0f);
        k.Leaps(host);
        k.Take(1, friend, 0f);
        k.Leaps(friend);
        k.Becomes(friend, alone);
        Assert.AreEqual(1, k.Of(alone), "the wing one flies with");
        Assert.AreEqual(WingLies.Aloft, k.wings[1].lies);
        Assert.AreEqual(WingLies.OnTheRack, k.wings[0].lies, "the host's hangs there again for whoever goes on alone");
    }

    [Test]
    public void WhoeverTheLineBreaksForWithEmptyHandsHasNoWing()
    {
        var k = new WingKeeping();
        k.Take(0, 0, 0f);
        k.Leaps(0);
        k.Becomes(1, 0);
        Assert.AreEqual(-1, k.Of(0), "one found the host's wing in one's hands and could never take another");
        Assert.IsTrue(k.Take(0, 0, 0f));
    }

    [Test]
    public void WhoeverIsSavedWhereNothingWillBeStandsWhereWhoKeepsItSays()
    {
        FairPlace.Reset();
        Vector3? OnTheBeam(int who, Vector3 feet) => who == 2 ? There : null;
        int opened = 0;
        void Opens() => opened++;
        FairPlace.Knows(OnTheBeam);
        FairPlace.Loaded += Opens;
        Assert.AreEqual(There, FairPlace.Of(2, Vector3.one));
        Assert.AreEqual(Vector3.one, FairPlace.Of(1, Vector3.one));
        FairPlace.Opened();
        FairPlace.Forgets(OnTheBeam);
        FairPlace.Loaded -= Opens;
        FairPlace.Opened();
        Assert.AreEqual(1, opened);
        Assert.AreEqual(Vector3.one, FairPlace.Of(2, Vector3.one));
    }
}
