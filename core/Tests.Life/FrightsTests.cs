// The birds go up when a great wave is called (the user, 24 December): those perched near leave their places within seconds, ring over the roost and come back down, with no leap, and those of far islands never stir.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "tells the birds of a fright, which every colony reads")]
public class FrightsTests
{
    const double When = 5000.0;
    const float Night = 1f;

    static List<Colony> all;

    [SetUp]
    public void Birds()
    {
        Frights.Clear();
        all = new List<Colony>();
        Colony.Near(1, Vector2.zero, 6000f, all, new List<IslandPlan>());
    }

    [TearDown]
    public void Calm() => Frights.Clear();

    static BirdAt At(Colony c, int i, double clock) => c.At(i, Night, clock, 0f, c.Now(Night, clock, 0f));

    static Vector2 Roost(Colony c) => new(c.roost.x, c.roost.z);

    [Test]
    public void ThePerchedGoUpAndComeBackWithoutALeap()
    {
        var c = all.First(x => x.count > 5 && Enumerable.Range(0, x.count).All(i => At(x, i, When).perched));
        Frights.Tell(Roost(c) + Vector2.right * 100f, When);
        for (int i = 0; i < Mathf.Min(c.count, 20); i++)
        {
            var home = At(c, i, When);
            Assert.That(home.perched, Is.True);
            var up = At(c, i, When + 8.0);
            Assert.That(up.perched, Is.False);
            Assert.That(up.at.y, Is.GreaterThan(home.at.y + 3f));
            var was = home.at;
            for (double t = 0.0; t < 40.0; t += 0.1)
            {
                var now = At(c, i, When + t).at;
                Assert.That((now - was).magnitude, Is.LessThan(5f));
                was = now;
            }
            Assert.That(At(c, i, When + 40.0).perched, Is.True, "back again");
        }
    }

    [Test]
    public void FarBirdsNeverStir()
    {
        var c = all[0];
        Frights.Tell(Roost(c) + Vector2.right * (Frights.Gone + 1f), When);
        for (double t = 0.0; t < 40.0; t += 1.0) Assert.That(c.Now(12f, When + t, 1f).alarm, Is.Zero);
    }
}
