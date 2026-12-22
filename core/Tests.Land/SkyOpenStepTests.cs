// The sky openness's raising step, the half the core holds (experiment #1536, SkyOpenStepMade.cs): with its switch off, as the game is by default, it is not one of the raising steps and makes no map for an island whose ground is made.
using System.Linq;
using NUnit.Framework;

public class SkyOpenStepTests
{
    [Test]
    public void OffItIsNotOneOfTheRaisingSteps()
    {
        Assert.That(SkyOpenStep.On, Is.False);
        Assert.That(new SkyOpenStep().Taken, Is.False);
        Assert.That(RaisingStep.All.OfType<SkyOpenStep>(), Is.Empty);
        Assert.That(RaisingStep.ByMake.OfType<SkyOpenStep>(), Is.Empty);
        Assert.That(RaisingStep.ByRaise.OfType<SkyOpenStep>(), Is.Empty);
    }

    [Test]
    public void OffItMakesNoMapForAnIslandWhoseGroundIsMade()
    {
        var island = new RaisedIsland(IslandPlan.Wreck(1), 1);
        foreach (var step in RaisingStep.ByMake.OfType<GroundStep>()) step.Make(island);
        Assert.That(island.heights, Is.Not.Null);
        new SkyOpenStep().Make(island);
        Assert.That(island.Of<SkyOpenStep.Made>().map, Is.Null);
    }
}
