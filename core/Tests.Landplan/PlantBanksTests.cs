// What holds on an island's steep banks (PlantBanks): a living hide has no turf, no roots and no ledge of earth on its flank (#1821), only what grows on the rest of it; a bank of earth keeps its moss.
using System.Linq;
using NUnit.Framework;

public class PlantBanksTests
{
    static readonly IslandPlant[] OfEarth = { IslandPlant.BankMoss, IslandPlant.BankLedge, IslandPlant.HangingRoots, IslandPlant.WetStreak };

    [Test]
    public void NothingOfEarthHoldsOnALivingHide()
    {
        var back = PlantRules.Of(PlantFields.GiantBiome).Where(r => !r.onBanks).Select(r => r.kind).ToList();
        var flank = PlantBanks.Of(PlantFields.GiantBiome).ToList();
        Assert.That(flank, Is.Not.Empty);
        Assert.That(flank.Select(r => r.kind).Intersect(OfEarth), Is.Empty);
        Assert.That(flank.All(r => back.Contains(r.kind) && PlantBanks.Is(r.kind)));
        Assert.That(PlantRules.Of(PlantFields.GiantBiome).Select(r => r.kind).Intersect(OfEarth), Is.Empty);
    }

    [Test]
    public void ABankOfEarthKeepsItsMoss([Values("downs", "jungle", "moor", "cone")] string biome) => Assert.That(PlantBanks.Of(biome).Any(r => r.kind == IslandPlant.BankMoss));
}
