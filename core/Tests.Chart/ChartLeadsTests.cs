// The crew's leading marks on its chart (#1782): a pair goes on when somebody is near it and not before, stays while nobody is there to see, comes off when somebody is and it stands no more, is kept by the save, joins from a friend's chart, and is drawn.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChartLeadsTests
{
    static readonly Vector2 Beach = World.HomeCentre + new Vector2(80f, 60f), Far = Beach + new Vector2(5000f, 0f);
    static readonly LeadingLine[] Pair = { new(Beach, Beach + new Vector2(-60f, -20f)) }, None = System.Array.Empty<LeadingLine>();

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    static Chart Found()
    {
        var chart = new Chart(1);
        Assert.IsTrue(chart.Leads(Pair, new[] { Beach + new Vector2(0f, 100f) }, 250f));
        return chart;
    }

    [Test]
    public void APairNobodyIsNearIsNotKnown()
    {
        var chart = new Chart(1);
        Assert.IsFalse(chart.Leads(Pair, new[] { Far }, 250f));
        Assert.IsEmpty(chart.leads);
    }

    [Test]
    public void ItStaysUntilSomebodySeesItGone()
    {
        var chart = Found();
        int version = chart.Version;
        Assert.IsFalse(chart.Leads(Pair, new[] { Beach }, 250f), "seen again it is the same pair");
        Assert.IsFalse(chart.Leads(None, new[] { Far }, 250f));
        Assert.AreEqual(1, chart.leads.Count);
        Assert.AreEqual(version, chart.Version);
        Assert.IsTrue(chart.Leads(None, new[] { Far, Beach }, 250f));
        Assert.IsEmpty(chart.leads);
    }

    [Test]
    public void ItIsKeptByTheSaveAndJoinsAFriendsChart()
    {
        var chart = Found();
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(ChartSaved.Write(chart), 1, null, out var again));
        CollectionAssert.AreEqual(chart.leads, again.leads);
        var friend = new Chart(1);
        friend.Join(chart);
        friend.Join(chart);
        CollectionAssert.AreEqual(chart.leads, friend.leads);
    }

    [Test]
    public void ItIsDrawn()
    {
        static Chart Walked(Chart c)
        {
            c.Sailed(Beach + new Vector2(200f, 200f), "Raft", AskBoat.Raft);
            c.Landed(Beach);
            return c;
        }
        var with = ChartDrawing.Draw(Walked(Found())).rgb;
        var without = ChartDrawing.Draw(Walked(new Chart(1))).rgb;
        int changed = Enumerable.Range(0, with.Length / 3).Count(k => with[k * 3] != without[k * 3]);
        Assert.Greater(changed, 60);
        Assert.Less(changed, with.Length / 3 / 50);
    }
}
