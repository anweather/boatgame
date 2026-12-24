// The ship with the village in her, heard (AboardHeard): each of the twenty-four sets as many feet on the plank as it is long, one behind another, the heavy lower than the light; nobody's child is heard asleep by day, on deck or ashore; the cable only while she lies still; and the drip of frames changes none of it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AboardHeardTests
{
    static readonly Vector3 Foot = Vector3.zero, Head = new(4f, 1.5f, 0f);

    static PeopleCarried Boarding()
    {
        var told = new PeopleCarried();
        for (int i = 0; i < CarryPlan.People; i++) told.people[i] = new CarriedOne { where = CarriedAt.Boarding, gate = 10.0 + PeopleCarried.GangwayApart * i };
        return told;
    }

    static List<HeardThing> Over(double from, double to, double step, System.Action<double, double, List<HeardThing>> rule)
    {
        var heard = new List<HeardThing>();
        for (int k = 0; from + k * step < to; k++) rule(from + k * step, from + (k + 1) * step, heard);
        return heard;
    }

    [Test]
    public void EveryFootIsOnThePlankOnce()
    {
        var told = Boarding();
        int steps = AboardHeard.Steps((Head - Foot).magnitude);
        foreach (double step in new[] { 1.0 / 64.0, 1.0 / 16.0 })
        {
            var heard = Over(0.0, 60.0, step, (a, b, h) => AboardHeard.Plank(told, Foot, Head, a, b, h));
            Assert.AreEqual(CarryPlan.People * steps, heard.Count, CarryPlan.People);
            Assert.IsTrue(heard.All(h => h.at.x >= 0f && h.at.x <= Head.x));
        }
    }

    [Test]
    public void ASmallOneIsLighter()
    {
        List<HeardThing> Of(int who)
        {
            var told = new PeopleCarried();
            told.people[who] = new CarriedOne { where = CarriedAt.Boarding, gate = 1.0 };
            return Over(0.0, 8.0, 1.0 / 64.0, (a, b, h) => AboardHeard.Plank(told, Foot, Head, a, b, h));
        }
        int child = Enumerable.Range(0, CarryPlan.People).First(i => CarryPlan.AgeOf(i) == AgeBand.Child), grown = Enumerable.Range(0, CarryPlan.People).First(i => CarryPlan.AgeOf(i) == AgeBand.Grown);
        Assert.Greater(Of(child).Average(h => h.pitch), Of(grown).Average(h => h.pitch));
        Assert.Less(Of(child).Average(h => h.loud), Of(grown).Average(h => h.loud));
    }

    [Test]
    public void TheChildrenAreHeardAsleepOnlyAtNightAboard()
    {
        var told = new PeopleCarried { now = DeckHours.Night };
        Assert.IsEmpty(Over(0.0, 30.0, 0.02, (a, b, h) => AboardHeard.Asleep(told, a, b, h)));
        for (int i = 0; i < CarryPlan.People; i++) told.people[i] = new CarriedOne { where = CarriedAt.Aboard };
        int children = Enumerable.Range(0, CarryPlan.People).Count(i => CarryPlan.AgeOf(i) == AgeBand.Child && CarryPlan.SeatOf(i, DeckHours.Night).Lies);
        Assert.Greater(children, 4);
        Assert.AreEqual(children * 30.0 / (AboardHeard.BreathEvery + 0.25), Over(0.0, 30.0, 0.02, (a, b, h) => AboardHeard.Asleep(told, a, b, h)).Count, children);
        told.now = DeckHours.Day;
        Assert.IsEmpty(Over(0.0, 30.0, 0.02, (a, b, h) => AboardHeard.Asleep(told, a, b, h)));
    }

    [Test]
    public void TheCableSpeaksWhileSheLiesStill()
    {
        Assert.That(Over(0.0, 130.0, 0.02, (a, b, h) => AboardHeard.Cable(Vector3.zero, 0.1f, a, b, h)).Count, Is.InRange(9, 11));
        Assert.IsEmpty(Over(0.0, 130.0, 0.02, (a, b, h) => AboardHeard.Cable(Vector3.zero, 3f, a, b, h)));
    }

    [Test]
    public void FeetAreHeardInTheShallowsAndNotOnTheSand()
    {
        var walks = new LiveNow { seen = true, walks = true, act = PersonActs.Of("walking") };
        int Steps(float deep)
        {
            int n = 0;
            for (int k = 1; k < 500; k++)
            {
                float was = walks.actTime;
                walks.actTime = k * 0.02f;
                if (AboardHeard.Wades(walks, was, deep)) n++;
            }
            walks.actTime = 0f;
            return n;
        }
        Assert.AreEqual(9.98f / walks.act.seconds * 2f, Steps(0.3f), 1.01f);
        Assert.AreEqual(0, Steps(-0.2f));
    }
}
