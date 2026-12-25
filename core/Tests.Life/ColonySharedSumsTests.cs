// A colony's shared sums (B489): its fishing ground and its hunter's alarm, worked out once a frame for the whole colony, put every bird where working them out for each bird did (its heights retaken with #1590, whose circles fly over the hill and the trees, and all three with #1673, whose terns give up a perch a bigger bird has); and a flying bird keeps apart from at most five of its colony, never itself.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "sets the pace's day length and whether the hour stands still, which every bird reads")]
public class ColonySharedSumsTests
{
    static readonly float[] Hours = { 5.5f, 6.4f, 7.2f, 9f, 12f, 15.5f, 17.3f, 18.1f, 19f };
    static readonly double[] Clocks = { 0.0, 1234.5, 98765.25, 400321.75 };

    static List<Colony> Sample()
    {
        var all = new List<Colony>();
        Colony.Near(1, Vector2.zero, 4000f, all, new List<IslandPlan>());
        return all;
    }

    static void Steady(bool held, System.Action run)
    {
        var was = Pace.Settings;
        bool wasHeld = Colony.hourStandsStill;
        try
        {
            var day = was;
            day.dayMinutes = 20f;
            Pace.Use(day);
            Colony.hourStandsStill = held;
            run();
        }
        finally
        {
            Pace.Use(was);
            Colony.hourStandsStill = wasHeld;
        }
    }

    [Test]
    public void TheSampleHasAHunterAPirateAndTheirQuarry()
    {
        var all = Sample();
        Assert.That(all.Exists(c => c.kind.hunter && c.quarry != null), "a hunter with quarry");
        Assert.That(all.Exists(c => c.kind.pirate), "a pirate");
        Assert.That(all.Exists(c => c.hunter != null), "a colony with a hunter over it");
    }

    static void Each(System.Action<Colony, float, double, float, Vector2?> run)
    {
        foreach (var c in Sample())
            foreach (float hour in Hours)
                foreach (double clock in Clocks)
                    foreach (float storm in new[] { 0f, 0.6f })
                        run(c, hour, clock, storm, c.kind.pirate ? new Vector2(300f, -200f) : null);
    }

    [TestCase(false, 26712, 61280, -932688.80, -55492.190, 548639.20)]
    [TestCase(true, 26712, 51327, -879264.60, -72165.190, 502254.20)]
    public void EveryBirdIsWhereItWasBeforeTheSumsWereShared(bool held, int birds, int doings, double x, double y, double z)
    {
        Steady(held, () =>
        {
            var sum = Vector3.zero;
            int doing = 0, n = 0;
            Each((c, hour, clock, storm, prey) =>
            {
                var shared = c.Now(hour, clock, storm, prey);
                for (int i = 0; i < c.count; i++)
                {
                    var at = c.At(i, hour, clock, storm, shared);
                    sum += at.at - c.roost;
                    doing += (int)at.doing * (1 + (at.perched ? 1 : 0) + (at.diving ? 2 : 0));
                    n++;
                }
            });
            TestContext.Out?.WriteLine($"{n} birds, {doing}, {sum.x:0.00} {sum.y:0.000} {sum.z:0.00}");
            Assert.That(n, Is.EqualTo(birds));
            Assert.That(doing, Is.EqualTo(doings));
            Assert.That(sum.x, Is.EqualTo(x).Within(2.0));
            Assert.That(sum.y, Is.EqualTo(y).Within(2.0));
            Assert.That(sum.z, Is.EqualTo(z).Within(2.0));
        });
    }

    [Test]
    public void TheSharedSumsGiveEachBirdWhatItsOwnSumsGive([Values(false, true)] bool held)
    {
        Steady(held, () => Each((c, hour, clock, storm, prey) =>
        {
            var shared = c.Now(hour, clock, storm, prey);
            for (int i = 0; i < c.count; i++)
            {
                var a = c.At(i, hour, clock, storm, shared);
                var b = c.At(i, hour, clock, storm, prey);
                Assert.That(a.at, Is.EqualTo(b.at), $"{c.kind.name} {i} at {hour} h, {clock} s");
                Assert.That((a.doing, a.perched, a.diving), Is.EqualTo((b.doing, b.perched, b.diving)));
            }
        }));
    }

    [Test]
    public void ABirdKeepsApartFromAtMostFiveOthersOfItsColonyNeverItself()
    {
        for (int count = 1; count <= 200; count++)
            for (int bird = 0; bird < count; bird++)
            {
                var seen = new HashSet<int>();
                int near = Colony.NeighbourCount(count);
                Assert.That(near, Is.LessThanOrEqualTo(Colony.Neighbours));
                Assert.That(near, Is.EqualTo(System.Math.Min(count - 1, Colony.Neighbours)), $"a colony of {count}");
                for (int k = 0; k < near; k++)
                {
                    int j = Colony.Neighbour(bird, k, count);
                    Assert.That(j, Is.InRange(0, count - 1));
                    Assert.That(j, Is.Not.EqualTo(bird), $"bird {bird} of {count}");
                    Assert.That(seen.Add(j), $"bird {bird} of {count} pushes off {j} once");
                }
            }
    }
}
