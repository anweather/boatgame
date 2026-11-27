// A building kit recipe as mesh data (C45, KitMesh): every face of every shape faces out of it, a shape costs the kit's own triangles (but the thatch, drawn as its plain pyramid or cone), every city's every building and piece of furniture is drawn in skins of known looks with every corner within the recipe's own bounds, and a recipe placed and turned is drawn there.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitMeshTests
{
    static readonly SolidShape[] Shapes = { SolidShape.Box, SolidShape.Prism, SolidShape.Pyramid, SolidShape.Thatch, SolidShape.Round, SolidShape.Cone, SolidShape.RoundThatch, SolidShape.Dome };

    [Test]
    public void EveryFaceOfEveryShapeFacesOut()
    {
        foreach (var shape in Shapes)
        {
            var m = new KitMesh();
            m.Add(new KitSolid(shape, CityLooks.Stone, 0, new Vector3(1f, 2f, 3f), new Vector3(2f, 3f, 4f), Quaternion.Euler(0f, 30f, 0f), 0), Vector3.zero, Quaternion.identity);
            var k = m.skins.Single();
            var centre = new Vector3(1f, 2f, 3f);
            for (int t = 0; t < k.triangles.Count; t += 3)
            {
                var a = k.vertices[k.triangles[t]];
                var b = k.vertices[k.triangles[t + 1]];
                var c = k.vertices[k.triangles[t + 2]];
                var wound = Vector3.Cross(b - a, c - a);
                var mid = (a + b + c) / 3f;
                Assert.That(Vector3.Dot(wound, mid - centre), Is.GreaterThan(0f), $"{shape}: triangle {t / 3} faces in");
                Assert.That(Vector3.Dot(wound.normalized, k.normals[k.triangles[t]]), Is.GreaterThan(0.99f), $"{shape}: triangle {t / 3}'s normal is not its face's");
            }
        }
    }

    [Test]
    public void AShapeCostsTheKitsOwnTrianglesButTheThatch()
    {
        foreach (var shape in new[] { SolidShape.Box, SolidShape.Prism, SolidShape.Pyramid, SolidShape.Round, SolidShape.Cone })
        {
            var m = new KitMesh();
            m.Add(new KitSolid(shape, CityLooks.Stone, 0, Vector3.zero, Vector3.one, Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
            Assert.AreEqual(KitCost.Of(shape), m.Triangles, shape.ToString());
        }
    }

    [Test]
    public void EveryCitysEveryRecipeIsDrawnInItsOwnLooksWithinItsBounds()
    {
        int recipes = 0, triangles = 0;
        foreach (var c in KitBuildings.All)
        {
            var all = c.types.Select(t => KitBuildings.Make(c, t, 1)).Concat(c.furniture.Select(f => KitBuildings.Furniture(c.id, f.name))).Where(r => r != null);
            foreach (var r in all)
            {
                var m = KitMesh.Of(r);
                Assert.AreEqual(r.near.Count, m.solids, $"{c.id} {r.type}");
                var lo = Vector3.one * float.MaxValue;
                var hi = Vector3.one * float.MinValue;
                foreach (var s in r.near)
                {
                    s.Bounds(out var a, out var b);
                    lo = Vector3.Min(lo, a);
                    hi = Vector3.Max(hi, b);
                }
                foreach (var k in m.skins)
                {
                    Assert.IsTrue(CityLooks.Known(k.look), $"{c.id} {r.type}: {k.look} is no look");
                    Assert.AreNotEqual(new Color(1f, 0f, 1f), KitMesh.ColourOf(k.look), $"{c.id} {r.type}: {k.look} has no colour");
                    foreach (var v in k.vertices) Assert.IsTrue(v.x >= lo.x - 1e-3f && v.y >= lo.y - 1e-3f && v.z >= lo.z - 1e-3f && v.x <= hi.x + 1e-3f && v.y <= hi.y + 1e-3f && v.z <= hi.z + 1e-3f, $"{c.id} {r.type}: {v} outside its bounds {lo} to {hi}");
                    Assert.AreEqual(k.vertices.Count, k.normals.Count);
                }
                recipes++;
                triangles += m.Triangles;
            }
        }
        TestContext.Out?.WriteLine($"{recipes} recipes drawn, {triangles} triangles");
        Assert.That(recipes, Is.GreaterThan(100));
    }

    [Test]
    public void ARecipePlacedAndTurnedIsDrawnThere()
    {
        var r = KitBuildings.Furniture("bone", "kelp stall");
        var at = KitMesh.Of(r);
        var moved = new KitMesh();
        var corner = new Vector3(10f, 1.5f, -4f);
        var turn = Quaternion.Euler(0f, 90f, 0f);
        moved.Add(r, corner, turn);
        for (int i = 0; i < at.skins.Count; i++)
            for (int v = 0; v < at.skins[i].vertices.Count; v++)
            {
                Assert.That((corner + turn * at.skins[i].vertices[v] - moved.skins[i].vertices[v]).magnitude, Is.LessThan(1e-4f));
                Assert.That((turn * at.skins[i].normals[v] - moved.skins[i].normals[v]).magnitude, Is.LessThan(1e-4f));
            }
    }
}
