// A city kind pictured from the core (T112, KindPicture and KitRaster): every recipe of the nine cities draws to a picture with something in it, the facts tell apart any two of a common type's four variations that differ in shape, some city's four houses differ, and the bone city's rib house (each of its four forms on its plot) and kelp hut measure within their guide's ranges over forty seeds; the plot the workbench lays a blueprint on is one it fits.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KindPictureTests
{
    static IEnumerable<KitRecipe> EveryRecipe()
    {
        foreach (var c in KitBuildings.All)
        {
            foreach (var t in c.types) yield return KindPicture.Laid(c, t.name)[0];
            foreach (var f in c.furniture) yield return KindPicture.One(c, f.name)[0];
        }
    }

    [Test]
    public void EveryRecipeOfTheNineCitiesDrawsToANonEmptyPicture()
    {
        int drawn = 0;
        foreach (var r in EveryRecipe())
        {
            var k = KindPicture.Close(r, 96, 64);
            Assert.That(k.Covered(1), Is.GreaterThan(12), $"{r.city} {r.type}: its picture holds {k.Covered(1)} pixels of it");
            var pic = k.Picture();
            Assert.That(pic.rgb.Distinct().Count(), Is.GreaterThan(8), $"{r.city} {r.type}: its picture is nearly one colour");
            drawn++;
        }
        Assert.That(drawn, Is.GreaterThan(9 * 10));
    }

    static bool SameMesh(KitMesh a, KitMesh b)
    {
        if (a.skins.Count != b.skins.Count) return false;
        foreach (var k in a.skins)
        {
            var o = b.skins.FirstOrDefault(s => s.look == k.look);
            if (o == null || o.vertices.Count != k.vertices.Count) return false;
            for (int i = 0; i < k.vertices.Count; i++)
                if ((o.vertices[i] - k.vertices[i]).sqrMagnitude > 1e-6f) return false;
        }
        return true;
    }

    [Test]
    public void TheFactsOfACommonTypesFourVariationsDifferWhereTheirShapesDo()
    {
        int differing = 0;
        var same = new List<string>();
        foreach (var c in KitBuildings.All)
            foreach (var t in c.types.Where(t => t.role == BuildingRole.House || t.role == BuildingRole.PoorHouse))
            {
                var laid = KindPicture.Laid(c, t.name);
                var facts = laid.Select((r, i) => KindPicture.FactsOf(r, i + 1)).ToList();
                var meshes = laid.Select(KitMesh.Of).ToList();
                for (int i = 0; i < laid.Count; i++)
                    for (int j = i + 1; j < laid.Count; j++)
                    {
                        bool shapesDiffer = !SameMesh(meshes[i], meshes[j]);
                        bool factsDiffer = facts[i].Key() != facts[j].Key();
                        Assert.That(factsDiffer, Is.EqualTo(shapesDiffer), $"{c.id} {t.name}: variations {i + 1} and {j + 1} {(shapesDiffer ? "differ in shape but not in their facts" : "are one shape but their facts differ")}");
                    }
                int shapes = facts.Select(f => f.Key()).Distinct().Count();
                if (shapes == laid.Count) differing++;
                if (shapes == 1) same.Add($"{c.id} {t.name}");
            }
        TestContext.Out?.WriteLine($"common types whose four laid variations are one shape: {string.Join(", ", same)}");
        Assert.That(differing, Is.GreaterThan(0), "no city's common type has four variations of four shapes");
    }

    [Test]
    public void TheChalkHousesFourVariationsAreFourShapes()
    {
        var c = KitBuildings.City("chalk");
        var house = c.types.First(t => t.role == BuildingRole.House);
        var facts = KindPicture.Laid(c, house.name).Select((r, i) => KindPicture.FactsOf(r, i + 1)).ToList();
        Assert.That(facts.Select(f => f.Key()).Distinct().Count(), Is.EqualTo(4));
        Assert.That(facts.Select(f => f.height).Distinct().Count(), Is.EqualTo(4), "the chalk house's roof rises with its age");
    }

    const float CrossedRibTips = 0.05f;

    [TestCase("rib house", BoneCityHouses.LowEndOn, 5f, 9f, 3.4f, 4.3f, 5.7f, 8.5f, 3.2f, 3.3f)]
    [TestCase("rib house", BoneCityHouses.Loft, 5f, 9f, 4f, 4.5f, 8.7f, 8.9f, 4.8f, 5.4f)]
    [TestCase("rib house", BoneCityHouses.SideOn, 9f, 5f, 6.9f, 8.7f, 4.2f, 4.4f, 3.2f, 3.9f)]
    [TestCase("rib house", BoneCityHouses.Double, 7.6f, 9f, 6.9f, 7.1f, 6.9f, 8.1f, 3.3f, 3.7f)]
    [TestCase("kelp hut", 0, 4f, 6f, 2.5f, 3.2f, 3.9f, 4.6f, 3.3f, 3.75f)]
    [TestCase("kelp hut", BoneCityHuts.PairOfHuts, 7.6f, 9f, 5.5f, 7.2f, 3f, 8.5f, 3.3f, 3.75f)]
    [TestCase("kelp hut", BoneCityHuts.PairOfHuts, 9f, 5f, 5.5f, 8.6f, 2.5f, 4.6f, 3.3f, 3.75f)]
    public void TheBoneCitysHousesMeasureAsTheirGuideSays(string type, int blueprint, float frontage, float depth, float wideLo, float wideHi, float deepLo, float deepHi, float highLo, float highHi)
    {
        var city = KitBuildings.City("bone");
        var t = city.types.First(k => k.name == type);
        Assert.Multiple(() =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var r = KitBlueprints.Has(type) ? KitBlueprints.Make("bone", type, frontage, depth, seed, blueprint) : KitBuildings.Make(city, t, seed, KitBuildings.Variants(seed, 1)[0]);
                var f = KindPicture.FactsOf(r, 1);
                TestContext.Out?.WriteLine($"{type} {blueprint} seed {seed}: {f.width:0.00} x {f.depth:0.00}, {f.height:0.00} m high");
                Assert.That(f.width, Is.InRange(wideLo, wideHi), $"seed {seed}: wide");
                Assert.That(f.depth, Is.InRange(deepLo, deepHi), $"seed {seed}: deep");
                Assert.That(f.height, Is.InRange(highLo, highHi + CrossedRibTips), $"seed {seed}: high");
                Assert.That(f.doors.Count, Is.GreaterThanOrEqualTo(1));
                Assert.That(f.triangles, Is.GreaterThan(0));
            }
        });
    }

    [Test]
    public void ThePlotTheWorkbenchLaysEachBlueprintOnIsOneItFits()
    {
        var t = System.Array.Find(KitBuildings.City("bone").types, k => k.name == "rib house");
        for (int b = 0; b < KitBlueprints.Count; b++)
        {
            var p = KitBlueprints.PlotFor(t.name, b, t.frontage, t.depth);
            Assert.That(KitBlueprints.Fit(t.name, b, p.x, p.y), $"blueprint {b} on {p}");
        }
        var all = KitBlueprints.PlotFor(t.name, -1, t.frontage, t.depth);
        for (int b = 0; b < KitBlueprints.Count; b++) Assert.That(KitBlueprints.Fit(t.name, b, all.x, all.y), $"blueprint {b} on every one's plot {all}");
    }
}
