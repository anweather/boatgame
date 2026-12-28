// Every city's recipes as the kit's mesh data (C45, KitMesh; the kit's own shapes are core/Tests.Kit/KitShapesTests, C164): every city's every building and piece of furniture is drawn in skins of known looks with every corner within the recipe's own bounds, a recipe placed and turned is drawn there and laid mirrored is its mirror with its faces outward; a recipe's plain level (F47) costs no more than its whole, and its block level is its block list, or its box where it has none.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitMeshTests
{
    [Test]
    public void EveryRecipesPlainLevelCostsNoMoreThanItsWholeAndItsBlockIsItsBlockList()
    {
        long whole = 0, plain = 0, block = 0;
        foreach (var c in KitBuildings.All)
            foreach (var r in c.types.Select(t => KitBuildings.Make(c, t, 1)).Where(r => r != null))
            {
                var w = new KitMesh { leavesApart = true };
                w.Add(r, Vector3.zero, Quaternion.identity);
                var p = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
                p.Add(r, Vector3.zero, Quaternion.identity);
                var b = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
                b.AddBlock(r, Vector3.zero, Quaternion.identity);
                Assert.That(p.Triangles, Is.LessThanOrEqualTo(w.Triangles), $"{c.id} {r.type}");
                if (r.block.Count > 0) Assert.That(b.Triangles, Is.LessThanOrEqualTo(r.block.Count * KitCost.Of(SolidShape.Box)), $"{c.id} {r.type}");
                else Assert.AreEqual(r.near.Count > 0 ? KitCost.Of(SolidShape.Box) : 0, b.Triangles, $"{c.id} {r.type}: its box");
                foreach (var k in b.skins) Assert.IsTrue(CityLooks.Known(KitMesh.Outdoors(k.look)), $"{c.id} {r.type}: {k.look} is no look");
                whole += w.Triangles;
                plain += p.Triangles;
                block += b.Triangles;
            }
        TestContext.Out?.WriteLine($"every city's buildings: {whole} triangles whole, {plain} plain, {block} as blocks");
        Assert.That(plain, Is.LessThan(whole * 0.58f));
        Assert.That(block, Is.LessThan(plain / 4));
    }

    [Test]
    public void ARecipeWithNoBlockListIsItsBoxInItsLargestLook()
    {
        var r = BoneWall.Make(BoneWall.Parts[0].name, 6f, 1);
        Assert.AreEqual(0, r.block.Count, "the wall's parts have no block list");
        var b = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
        b.AddBlock(r, Vector3.zero, Quaternion.identity);
        Assert.AreEqual(KitCost.Of(SolidShape.Box), b.Triangles);
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        foreach (var s in r.near)
        {
            s.Bounds(out var a, out var z);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, z);
        }
        var v = b.skins.Single().vertices;
        Assert.That((new Vector3(v.Min(p => p.x), v.Min(p => p.y), v.Min(p => p.z)) - lo).magnitude, Is.LessThan(1e-3f));
        Assert.That((new Vector3(v.Max(p => p.x), v.Max(p => p.y), v.Max(p => p.z)) - hi).magnitude, Is.LessThan(1e-3f));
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
                var leaves = r.Leaves.SelectMany(l => l.Open).ToList();
                Assert.AreEqual(r.near.Count + r.within.Count + leaves.Count, m.solids, $"{c.id} {r.type}");
                var lo = Vector3.one * float.MaxValue;
                var hi = Vector3.one * float.MinValue;
                foreach (var s in r.near.Concat(r.within).Concat(leaves))
                {
                    s.Bounds(out var a, out var b);
                    lo = Vector3.Min(lo, a);
                    hi = Vector3.Max(hi, b);
                }
                foreach (var k in m.skins)
                {
                    Assert.IsTrue(CityLooks.Known(KitMesh.Outdoors(k.look)), $"{c.id} {r.type}: {k.look} is no look");
                    Assert.AreNotEqual(new Color(1f, 0f, 1f), KitMesh.ColourOf(k.look), $"{c.id} {r.type}: {k.look} has no colour");
                    foreach (var v in k.vertices) Assert.IsTrue(v.x >= lo.x - 0.02f && v.y >= lo.y - 0.02f && v.z >= lo.z - 0.02f && v.x <= hi.x + 0.02f && v.y <= hi.y + 0.02f && v.z <= hi.z + 0.02f, $"{c.id} {r.type}: {v} outside its bounds {lo} to {hi}");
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

    [Test]
    public void ARecipeLaidMirroredIsItsMirrorAcrossThePlotWithItsFacesOutward()
    {
        foreach (var r in new[] { KitBuildings.Make("bone", "rib house", 5f, 9f, 3), KitBuildings.Furniture("bone", "kelp stall") })
        {
            var plain = KitMesh.Of(r);
            var mirror = new KitMesh();
            mirror.Add(r, Vector3.zero, Quaternion.identity, true);
            Assert.AreEqual(plain.skins.Count, mirror.skins.Count, r.type);
            for (int i = 0; i < plain.skins.Count; i++)
            {
                var a = plain.skins[i];
                var b = mirror.skins[i];
                Assert.AreEqual(a.vertices.Count, b.vertices.Count);
                for (int v = 0; v < a.vertices.Count; v++)
                {
                    var want = new Vector3(r.frontage - a.vertices[v].x, a.vertices[v].y, a.vertices[v].z);
                    Assert.That((want - b.vertices[v]).magnitude, Is.LessThan(1e-4f), $"{r.type} {b.look} vertex {v}");
                    var n = new Vector3(-a.normals[v].x, a.normals[v].y, a.normals[v].z);
                    Assert.That((n - b.normals[v]).magnitude, Is.LessThan(1e-4f), $"{r.type} {b.look} normal {v}");
                }
                for (int t = 0; t < b.triangles.Count; t += 3)
                {
                    var p0 = b.vertices[b.triangles[t]];
                    var wound = Vector3.Cross(b.vertices[b.triangles[t + 1]] - p0, b.vertices[b.triangles[t + 2]] - p0);
                    if (wound.sqrMagnitude < 1e-10f) continue;
                    Assert.That(Vector3.Dot(wound.normalized, b.normals[b.triangles[t]]), Is.GreaterThan(0.99f), $"{r.type} {b.look}: mirrored triangle {t / 3} faces in");
                }
            }
        }
    }
}
