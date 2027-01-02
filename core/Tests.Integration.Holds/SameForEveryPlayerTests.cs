// Each player makes an island on their own machine, so it must be the same whatever number of cores it has (#1832): made by one thread, by two and by as many as the machine gives, all that is placed on it (ground, rocks, stones, plants, houses, steps, river stones, fallen and wedged stones) has the same prints, part by part (IslandPrints). Small islands of seven kinds in every run; the long set has home, a jungle by a river, a volcano and two more.
using System;
using NUnit.Framework;

[NonParallelizable]
public class SameForEveryPlayerTests
{
    static void Same(string place)
    {
        var one = IslandPrints.Of(place, 1);
        Assert.That(one.Count, Is.GreaterThan(10));
        Assert.That(IslandPrints.Of(place, 2), Is.EqualTo(one), "made by two threads");
        Assert.That(IslandPrints.Of(place, Math.Max(4, Environment.ProcessorCount)), Is.EqualTo(one), "made by as many as the machine has");
    }

    [TestCase("6/536018977"), TestCase("2/537067362"), TestCase("2/537329526"), TestCase("2/536805219"), TestCase("2/535101552"), TestCase("6/535756688"), TestCase("2/536936307")]
    public void ASmallIslandIsTheSameHoweverManyThreadsMakeIt(string place) => Same(place);

    [Category("Long")]
    [TestCase("1/home"), TestCase("3/534970256"), TestCase("4/539426816"), TestCase("4/534577168"), TestCase("4/539033440")]
    public void AGreatIslandIsTheSameHoweverManyThreadsMakeIt(string place) => Same(place);
}
