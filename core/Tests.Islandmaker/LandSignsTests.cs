// The signs an island gives past where it is seen (LandSigns): off by default; a low bare empty island gives none, so a sign is never a lie; the standing cloud is a high island's and by day only, the green a lagoon's and only under a cloud, smoke by day and glow by night where people or fire are; a storm hides them all; the same answer twice; and a sign goes under the curve and into the haze with distance.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LandSignsTests
{
    static PlacedIsland Island(string biome, float peak, ReefKind reef = ReefKind.None) => new()
    {
        centre = new Vector2(500f, -300f),
        recipe = new IslandRecipe { biome = System.Array.Find(Biomes.All, b => b.id == biome), peak = peak, radius = 300f, reef = reef },
    };

    static LandSignKind[] Of(PlacedIsland p, LandPeople people, float hour, float cloud = 0.4f, float storm = 0f, bool burns = false)
    {
        var into = new List<LandSign>();
        LandSigns.Of(p, people, burns, hour, cloud, storm, into);
        Assert.IsTrue(into.All(s => s.at == p.centre), "a sign stands over its island");
        return into.Select(s => s.kind).ToArray();
    }

    [Test]
    public void TheyAreOff() => Assert.IsFalse(LandSigns.On);

    [Test]
    public void ALowEmptyIslandGivesNone()
    {
        foreach (float hour in new[] { 3f, 8f, 13f, 22f }) Assert.IsEmpty(Of(Island("palms", 20f), LandPeople.None, hour));
    }

    [Test]
    public void AHighIslandsCloudStandsAllDayAndNotByNight()
    {
        foreach (float hour in new[] { 7f, 13f, 17f }) CollectionAssert.AreEqual(new[] { LandSignKind.StandingCloud }, Of(Island("jungle", 180f), LandPeople.None, hour));
        Assert.IsEmpty(Of(Island("jungle", 180f), LandPeople.None, 23f));
    }

    [Test]
    public void ALagoonsGreenNeedsACloudToShowOn()
    {
        CollectionAssert.AreEqual(new[] { LandSignKind.LagoonGreen }, Of(Island("palms", 20f, ReefKind.Barrier), LandPeople.None, 12f));
        Assert.IsEmpty(Of(Island("palms", 20f, ReefKind.Barrier), LandPeople.None, 12f, cloud: 0.1f));
    }

    [Test]
    public void PeopleSmokeByDayAndOnlyACityOrABurningIslandGlows()
    {
        CollectionAssert.AreEqual(new[] { LandSignKind.Smoke }, Of(Island("palms", 20f), LandPeople.Village, 12f));
        Assert.IsEmpty(Of(Island("palms", 20f), LandPeople.Village, 23f));
        CollectionAssert.AreEqual(new[] { LandSignKind.Glow }, Of(Island("palms", 20f), LandPeople.City, 23f));
        CollectionAssert.AreEqual(new[] { LandSignKind.Glow }, Of(Island("palms", 200f), LandPeople.None, 23f, burns: true));
    }

    [Test]
    public void AStormHidesThemAll()
    {
        foreach (float hour in new[] { 12f, 23f }) Assert.IsEmpty(Of(Island("palms", 200f, ReefKind.Barrier), LandPeople.City, hour, storm: 0.8f, burns: true));
    }

    [Test]
    public void ASignGoesUnderTheCurveAndIntoTheHaze()
    {
        var smoke = new LandSign(LandSignKind.Smoke, Vector2.zero, 10f, 260f, 90f, 0.2f);
        Assert.IsTrue(LandSigns.Seen(smoke, 40f, 15000f, 0.7f));
        Assert.IsFalse(LandSigns.Seen(smoke, 345f, 40000f, 0.7f));
        Assert.IsFalse(LandSigns.Seen(smoke, 40f, 15000f, 0.1f));
        Assert.That(LandSigns.Hidden(2f, 20000f, 2000000f), Is.EqualTo(74f).Within(1f));
        Assert.AreEqual(0f, LandSigns.Hidden(2f, 2000f, 2000000f));
    }
}
