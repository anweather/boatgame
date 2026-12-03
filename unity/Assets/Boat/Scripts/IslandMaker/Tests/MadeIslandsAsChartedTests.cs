using NUnit.Framework;

// The island maker's islands in the game are the ones the core charts (I11): the Editor works a float sum at double precision, so an island's recipe seed rounded otherwise in the game gave another island than the chart's at the same place (seed 1's square -2,3: the chart's large green downs, 1,672 m reach, against a medium one of 614 m).
public class MadeIslandsAsChartedTests
{
    [Test]
    public void TheGreenDownsAreTheChartsOwn()
    {
        var r = IslandRecipe.Roll(1, -2, 3);
        Assert.That(r.seed, Is.EqualTo(526499456));
        Assert.That(r.scale, Is.EqualTo(IslandScale.Large));
        Assert.That(IslandMaker.Fitted(r, out _).recipe.Reach, Is.EqualTo(1672f).Within(1f));
    }
}
