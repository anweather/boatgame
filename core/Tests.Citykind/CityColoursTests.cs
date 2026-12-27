// The colours of a great city's walls and roofs (CityColours, #482): every kind of the catalog, on every ground it can be laid on, wears a colour of its own materials and never the stand-in's; its own kit's at home, whatever name its kit goes by; the hulks' tarred black walls under sailcloth; and a name nobody knows is said for the log.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityColoursTests
{
    static IEnumerable<(CityKind kind, CityTheme theme, Biome ground)> Laid() =>
        from k in CityKinds.All
        let t = CityKinds.Theme(k)
        from b in Biomes.All
        where t.home == b.id || t.biomes.ContainsKey(b.id)
        select (k, t, b);

    [Test]
    public void NoCityOnAnyGroundItCanBeLaidOnFallsToTheStandIn()
    {
        var fallen = new List<string>();
        foreach (var (kind, theme, ground) in Laid())
        {
            var m = CityMaterials.For(theme, ground);
            foreach (var entry in new[] { m.wall, m.roof })
                if (CityColours.Find(theme, m, entry) is not { a: 1f }) fallen.Add($"{kind.id} on {ground.id}: {entry}");
        }
        Assert.IsEmpty(fallen);
        Assert.Greater(Laid().Count(), CityKinds.All.Length * 5);
    }

    static readonly string[] RoofsOfNoColourYet = { "aloe", "bird's-nest fern", "blaeberry", "bracken", "coral heath", "dune grass", "ginger", "glasswort", "heliconia", "moss campion", "swamp fern", "wildflowers" };

    [Test]
    public void OnlyTheTwelveKnownPlantsAreStillWithoutAColour()
    {
        var without = Laid().SelectMany(l =>
        {
            var m = CityMaterials.For(l.theme, l.ground);
            return new[] { m.wall, m.roof }.Where(e => CityColours.Find(l.theme, m, e) is not { a: 1f });
        });
        CollectionAssert.IsSubsetOf(without.Distinct(), RoofsOfNoColourYet);
    }

    [Test]
    public void AtHomeAWallAndARoofAreItsOwnKitsLooks()
    {
        foreach (var k in CityKinds.All.Where(k => k.home != null))
        {
            var m = CityMaterials.For(CityKinds.Theme(k), Biomes.All.First(b => b.id == k.home));
            foreach (var entry in new[] { m.wall, m.roof })
                Assert.AreEqual(CityLooks.For(k.kit).Single(l => l.entry == entry).Colour, CityColours.Find(CityKinds.Theme(k), m, entry), $"{k.id}: {entry}");
        }
    }

    [Test]
    public void TheHulksAreBlackUnderSailclothOnEveryCoast()
    {
        foreach (var (_, theme, ground) in Laid().Where(l => l.kind.id == "hulks"))
        {
            var m = CityMaterials.For(theme, ground);
            var wall = CityColours.Find(theme, m, m.wall).Value;
            Assert.Less(wall.maxColorComponent, 0.15f, ground.id);
            Assert.AreEqual(KitMesh.ColourOf(CityLooks.OldSail), CityColours.Find(theme, m, m.roof), ground.id);
        }
    }

    [Test]
    public void ANameNobodyKnowsIsDrawnAsAStandInAndSaysSo()
    {
        var plan = new CityPlan { theme = CityKinds.Theme(CityKinds.Find("grid")), materials = new CityMaterials { biome = "salt", wall = "moonstone", roof = "date palm" } };
        Assert.IsNull(CityColours.Find(plan.theme, plan.materials, "moonstone"));
        var said = CityColours.Fallen(plan);
        Assert.That(said, Does.Contain("moonstone").And.Contain("grid").And.Not.Contain("date palm"));
        plan.materials.wall = "salt crust";
        Assert.IsNull(CityColours.Fallen(plan));
    }
}
