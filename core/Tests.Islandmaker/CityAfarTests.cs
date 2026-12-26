using System;
using NUnit.Framework;
using UnityEngine;

// A great city's buildings past their near line (#1766): every kind of the bone city plain at no more triangles than its large parts have, and as a block of ten or fourteen that stands in the building's own room, whichever way it is laid, mirrored too.
public class CityAfarTests
{
    static KitMesh Parts(KitRecipe r)
    {
        var m = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
        m.Add(r, Vector3.zero, Quaternion.identity);
        return m;
    }

    [Test]
    public void EveryKindKeepsItsPriceAndItsRoom()
    {
        var city = KitBuildings.City("bone");
        foreach (var t in city.types)
        {
            var r = KitBuildings.Make(city, t, 13, 0);
            KitMesh plain = new(), block = new();
            CityAfar.Seen(r, plain, block, Vector3.zero, Quaternion.identity, false);
            Assert.That(plain.Triangles, Is.LessThanOrEqualTo(Parts(r).Triangles), t.name);
            Assert.That(block.Triangles, Is.InRange(5, 14), t.name);
            var whole = new AfarWhole(KitMesh.Of(r));
            foreach (var p in block.skins[0].vertices)
                for (int c = 0; c < 3; c++) Assert.That(p[c], Is.InRange(whole.lo[c] - 0.6f, whole.hi[c] + 0.6f), t.name);
        }
    }

    [Test]
    public void AMirroredHouseFacesOutwardStill()
    {
        var city = KitBuildings.City("bone");
        var r = KitBuildings.Make(city, Array.Find(city.types, t => t.name == "rib house"), 13, 0);
        foreach (bool mirrored in new[] { false, true })
        {
            KitMesh plain = new(), block = new();
            CityAfar.Seen(r, plain, block, Vector3.zero, Quaternion.identity, mirrored);
            var k = block.skins[0];
            var middle = Vector3.zero;
            foreach (var v in k.vertices) middle += v / k.vertices.Count;
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                Vector3 a = k.vertices[k.triangles[i]], b = k.vertices[k.triangles[i + 1]], c = k.vertices[k.triangles[i + 2]];
                Assert.That(Vector3.Dot(Vector3.Cross(b - a, c - a), a - middle), Is.GreaterThan(0f));
            }
        }
    }
}
