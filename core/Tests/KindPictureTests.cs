// A city kind pictured from the core (T112, KindPicture and KitRaster): every recipe of the nine cities draws to a picture with something in it, the facts tell apart any two of a common type's four variations that differ in shape, some city's four houses differ, and the bone city's rib house and kelp hut measure as their guide says.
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

    [TestCase("rib house", 4.14f, 7.02f, 3.28f)]
    [TestCase("kelp hut", 2.97f, 4.31f, 2.83f)]
    public void TheBoneCitysHousesMeasureAsTheirGuideSays(string type, float wide, float deep, float high)
    {
        var f = KindPicture.FactsOf(KindPicture.Laid(KitBuildings.City("bone"), type)[0], 1);
        TestContext.Out?.WriteLine($"{type}: {f.width:0.00} x {f.depth:0.00}, {f.height:0.00} m high");
        Assert.That(f.width, Is.EqualTo(wide).Within(0.1f));
        Assert.That(f.depth, Is.EqualTo(deep).Within(0.1f));
        Assert.That(f.height, Is.EqualTo(high).Within(0.1f));
        Assert.That(f.doors.Count, Is.EqualTo(1));
        Assert.That(f.triangles, Is.GreaterThan(0));
    }
}
