// The steps in home's paths as the island is raised (704, -steps-of-what-lies): nothing of home's ground moves, its grid of heights is the same to the bit with them and without; only under the steps the drawn ground is lower, and never at a house; the skin's rim lies on the grid; with the switch off nothing is there. What a foot stands on has no step over what a leg takes.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the steps in the paths on, which every island's making reads")]
public class PathStepsRaisedTests
{
    static RaisedIsland Home(bool steps)
    {
        PlanFacesFilled.Fill();
        bool was = IslandWorld.Current.PathSteps;
        IslandWorld.Current.PathSteps = steps;
        try
        {
            var plan = IslandPlan.Home(1);
            var island = new RaisedIsland(plan, 1);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or PathStepsStep or GroundLookStep) step.Make(island);
            return island;
        }
        finally
        {
            IslandWorld.Current.PathSteps = was;
        }
    }

    static float Grid(RaisedIsland island, Vector3 v) => IslandRocks.GroundAt(island.heights, island.n, island.step, island.plan.half, new Vector2(v.x, v.z));

    [Test]
    public void HomesGroundStaysAsItWasButUnderTheSteps()
    {
        RaisedIsland before = Home(false), now = Home(true);
        Assert.That(before.Of<PathStepsStep.Made>().flights, Is.Empty);
        Assert.That(before.Of<PathStepsStep.Made>().pieces, Is.Null);
        var g = now.Of<PathStepsStep.Made>();
        Assert.That(g.flights.Count, Is.GreaterThanOrEqualTo(3));
        Assert.That(now.heights, Is.EqualTo(before.heights));
        var skin = now.Of<GroundStep.Made>().skin;
        int lower = 0;
        for (int k = 0; k < skin.verts.Length; k++)
        {
            var (was, drawn) = (skin.verts[k], skin.Drawn[k]);
            Assert.That(drawn.y, Is.LessThanOrEqualTo(was.y));
            if (was.y - drawn.y < 1e-4f) continue;
            lower++;
            var local = new Vector2(was.x, was.z);
            Assert.That(g.flights.Any(f => f.Near(local, 0f)), $"lower at {local}");
            Assert.That(IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(now.plan, now.plan.centre + local), Is.False, $"a house over {local}");
        }
        Assert.That(lower, Is.GreaterThan(100));
        TestContext.Out?.WriteLine($"{g.flights.Count} flights, {g.flights.Sum(f => f.laid.steps.Count)} steps, {lower} corners of the skin lower");
    }

    [Test]
    public void AFootMeetsNoStepOverWhatALegTakes()
    {
        var island = Home(true);
        foreach (var f in island.Of<PathStepsStep.Made>().flights)
        {
            float before = f.laid.Height(f.laid.Point(0f));
            for (float along = 0.05f; along < f.laid.length; along += 0.05f)
            {
                float here = f.laid.Height(f.laid.Point(along));
                Assert.That(Mathf.Abs(here - before), Is.LessThan(0.3f), $"{f.stuff} at {f.laid.Point(along)}");
                before = here;
            }
        }
    }

    [Test]
    public void EveryPieceIsWholeInBothForms()
    {
        var pieces = Home(true).Of<PathStepsStep.Made>().pieces;
        foreach (var form in pieces.SelectMany(p => p.earth.Concat(p.things)))
        {
            Assert.That(form.normals.Length, Is.EqualTo(form.verts.Length));
            Assert.That(form.tris.All(t => t >= 0 && t < form.verts.Length));
        }
        Assert.That(pieces.Sum(p => p.earth[1].tris.Length + p.things[1].tris.Length), Is.LessThan(pieces.Sum(p => p.earth[0].tris.Length + p.things[0].tris.Length) / 6));
    }
}
