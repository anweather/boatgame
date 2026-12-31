using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The goods and bells of a town between friends (-town-hands, TownDeeds): the same loaf in the same hand on every machine whatever order the words come in, one loaf in one hand, what is kept for a friend who comes late, and what is left of it when the line breaks.
public class TownDeedsTests
{
    static readonly Vector2 Market = new(100f, 200f), Elsewhere = new(900f, 200f);

    static TownDone Done(TownDeed deed, int who, double stamp, int which = 0) => new() { deed = deed, who = who, stamp = stamp, which = which, at = new Vector3((float)stamp, 0f, 0f) };

    static TownDeeds Told(IEnumerable<TownDone> done, double now = 20.0)
    {
        var t = new TownDeeds();
        foreach (var d in done) t.Hears(Market, d, now);
        return t;
    }

    static IEnumerable<List<TownDone>> Orders(List<TownDone> of)
    {
        if (of.Count <= 1) return new[] { of };
        return of.SelectMany((d, i) => Orders(of.Where((_, k) => k != i).ToList()).Select(rest => rest.Prepend(d).ToList()));
    }

    [Test]
    public void OfTwoHandsOnOneLoafTheFirstHasItWhateverOrderTheWordsComeIn()
    {
        var done = new List<TownDone> { Done(TownDeed.Takes, 1, 10.00), Done(TownDeed.Takes, 0, 10.05), Done(TownDeed.Lays, 0, 10.4), Done(TownDeed.Lays, 1, 12.0), Done(TownDeed.Takes, 0, 14.0) };
        foreach (var order in Orders(done)) Assert.AreEqual(0, TownDeeds.Holder(Told(order).Of(Market, 0)));
        foreach (var order in Orders(done.Take(3).ToList())) Assert.AreEqual(1, TownDeeds.Holder(Told(order).Of(Market, 0)), "who came second lays down nothing");
        foreach (var order in Orders(done.Take(4).ToList())) Assert.AreEqual(12f, Told(order).Of(Market, 0)?.at.x);
    }

    [Test]
    public void AWordToldTwiceOrOfAnotherTownChangesNothing()
    {
        var t = Told(new[] { Done(TownDeed.Takes, 1, 10.0) });
        Assert.IsFalse(t.Hears(Market, Done(TownDeed.Takes, 1, 10.0), 20.0));
        Assert.AreEqual(1, t.All(Market).Count);
        Assert.IsNull(t.Of(Elsewhere, 0));
        Assert.IsNull(t.Of(Market, 1));
        Assert.IsFalse(t.Hears(Market, Done(TownDeed.Takes, 1, 900.0), 20.0), "a stamp of a clock that was put back");
    }

    [Test]
    public void AfterADayOfTakingAndPuttingBackTheHostHasLittleToTellAndAFriendWhoComesLateHasTheSame()
    {
        var host = new TownDeeds();
        for (int k = 0; k < 2000; k++) host.Hears(Market, Done(k % 2 == 0 ? TownDeed.Takes : TownDeed.PutsBack, k / 2 % 3, k, k / 2 % 5), k);
        host.Hears(Market, Done(TownDeed.Takes, 2, 2001.0, 3), 2001.0);
        Assert.Less(host.All(Market).Count, 20);
        var late = Told(host.All(Market).Reverse(), 2060.0);
        for (int good = 0; good < 5; good++) Assert.AreEqual(TownDeeds.Holder(host.Of(Market, good)), TownDeeds.Holder(late.Of(Market, good)), $"good {good}");
        Assert.AreEqual(2, TownDeeds.Holder(late.Of(Market, 3)));
    }

    [Test]
    public void ABellsStrokesAreKeptAsLongAsItsKeeperRemembersThem()
    {
        var t = new TownDeeds();
        t.Hears(Market, Done(TownDeed.Rings, 1, 100.0), 100.0);
        t.Hears(Market, Done(TownDeed.Rings, 0, 160.0), 160.0);
        t.Hears(Market, Done(TownDeed.Takes, 0, 1200.0), 1200.0);
        Assert.AreEqual(2, t.All(Market).Count(d => d.Struck));
        t.Hears(Market, Done(TownDeed.Takes, 0, 1320.0, 1), 1320.0);
        Assert.AreEqual(1, t.All(Market).Count(d => d.Struck));
    }

    [Test]
    public void WhenTheLineBreaksOneKeepsWhatIsInOnesOwnHandAndTheHostsLoafIsOnItsTable()
    {
        var t = new TownDeeds();
        Assert.IsTrue(t.Becomes(1));
        t.Hears(Market, Done(TownDeed.Takes, 0, 10.0, 0), 12.0);
        t.Hears(Market, Done(TownDeed.Takes, 1, 11.0, 1), 12.0);
        Assert.IsTrue(t.Becomes(0));
        Assert.IsFalse(t.Becomes(0));
        Assert.AreEqual(TownDeeds.Nobody, TownDeeds.Holder(t.Of(Market, 0)));
        Assert.AreEqual(0, TownDeeds.Holder(t.Of(Market, 1)));
    }

    [Test]
    public void WhatIsLaidDownElsewhereLiesThereTillTheMorningAndBroughtBackNothingIsOwed()
    {
        var hands = new TownHands();
        hands.goods.Add(new TownGood { who = "the baker's", good = HandWords.Bread, at = Vector3.up, size = Vector3.one * 0.2f, sold = true });
        var t = new TownGoodsTaken(hands, new Settlement(1, SettlementKind.Village, 24, new[] { "bread" }, new[] { "fish" }) { barters = true });
        t.Take(0, "us", "1", 3, true);
        t.Walks(0, "us", new Vector3(30f, 0f, 0f));
        t.LaidDown(0, 3);
        Assert.IsTrue(t.Lies(0, 3) && !t.InItsPlace(0));
        Assert.AreEqual(TownSays.Nods, t.Take(0, "us", "0", 3, true));
        Assert.AreEqual("0", t.HeldBy(0));
        t.Walks(0, "us", new Vector3(40f, 0f, 0f));
        Assert.AreEqual(1, t.Owed("us").Count, "owed once");
        Assert.IsTrue(t.PutBack(0, Vector3.up));
        Assert.IsEmpty(t.Owed("us"));
        t.Take(0, "us", "1", 3, true);
        t.LaidDown(0, 3);
        Assert.IsTrue(t.Lies(0, 4) && t.InItsPlace(0), "the table is laid again in the morning");
    }
}
