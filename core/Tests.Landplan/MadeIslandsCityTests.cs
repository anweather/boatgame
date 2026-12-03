// A great city's island is planned with its coarse shape (F46): its city's plan is there once the island maker makes it within MakeWithin (12 km), long before it is made whole (WholeWithin), so its skyline can be drawn from 12 km; it is kept while the island is made whole and let go with the island.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsCityTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    static IslandPlan At(Vector2 where, List<IslandPlan> near)
    {
        IslandPlan.Near(1, where, 100f, near);
        return near.Find(p => (p.centre - where).magnitude < 1f);
    }

    static void Until(System.Func<bool> done, string what)
    {
        for (int tries = 0; !done(); tries++)
        {
            Assert.That(tries, Is.LessThan(1800), what);
            System.Threading.Thread.Sleep(100);
        }
    }

    [Test]
    public void ACityIsPlannedFrom12KmAndLetGoWithItsIsland()
    {
        var source = MadeIslands.Use(true);
        string name = source.CityNameNear(1, World.HomeCentre, 60000f, out int key);
        var centre = source.CentreOf(1, key);
        var toHome = (World.HomeCentre - centre).normalized;
        var near = new List<IslandPlan>();
        IslandPlan.Focus = centre + toHome * 12000f;
        Assert.That(At(centre, near).outline, Is.True);
        Assert.That(source.CityPlanOf(1, key, out _), Is.Null);
        Until(() => source.CityPlanOf(1, key, out _) != null, $"{name}'s plan made from 12 km");
        var plan = source.CityPlanOf(1, key, out var shape);
        var island = At(centre, near);
        TestContext.Out?.WriteLine($"{name}: planned with its coarse shape at 12 km, {plan.plots.Count} plots; the island {(island.coarse ? "coarse" : island.outline ? "an outline" : "whole")}, its sites {(source.SitesOf(1, key) == null ? "not yet given" : "given")}");
        Assert.That(plan.name, Is.EqualTo(name));
        Assert.That(shape, Is.Not.Null);
        Assert.That(island.outline, Is.False);
        Assert.That(source.SitesOf(1, key), Is.Null, "not made whole from 12 km");

        IslandPlan.Focus = centre + toHome * 1000f;
        Until(() => source.SitesOf(1, key) != null, $"{name} made whole");
        Assert.That(source.SitesOf(1, key).city, Is.SameAs(plan), "made whole from the plan it already had");

        var away = centre + toHome * (MadeIslands.LetGoPast + 20000f);
        IslandPlan.Focus = away;
        IslandPlan.Near(1, away, 3000f, near);
        Until(() => source.CityPlanOf(1, key, out _) == null, $"{name} let go");
        Assert.That(source.Failed, Is.Null);
    }
}
