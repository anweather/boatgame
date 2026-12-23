using System.Linq;
using NUnit.Framework;

// The ship's nine parts (TownParts) against the game's own cities and grounds: each great city's kind makes one and no two the same, every biome an island may be has exactly one, and a city's home ground makes the city's own part, so a small place is a taste of the city far off.
public class TownPartsPlacesTests
{
    [Test]
    public void EachKindOfCityMakesAPartOfItsOwn()
    {
        Assert.AreEqual(CityKinds.All.Select(k => k.id).OrderBy(x => x, System.StringComparer.Ordinal).ToArray(), TownParts.All.Select(p => p.city).OrderBy(x => x, System.StringComparer.Ordinal).ToArray());
        Assert.AreEqual(TownParts.All.Length, TownParts.All.Select(p => p.id).Distinct().Count());
        foreach (var k in CityKinds.All) Assert.AreSame(TownParts.OfCity(k.id), TownParts.Of("downs", k.id));
    }

    [Test]
    public void EveryGroundMakesExactlyOne()
    {
        foreach (var b in Biomes.All) Assert.AreEqual(1, TownParts.All.Count(p => p.grounds.Contains(b.id)), b.id);
        foreach (var p in TownParts.All)
            foreach (var g in p.grounds) Assert.IsNotNull(Biomes.Find(g), g);
    }

    [Test]
    public void ACitysHomeGroundMakesTheCitysPart()
    {
        foreach (var k in CityKinds.All)
            if (k.home != null) Assert.AreSame(TownParts.OfCity(k.id), TownParts.Of(k.home), k.id);
    }
}
