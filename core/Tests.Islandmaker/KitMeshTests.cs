// A building kit recipe as mesh data (C45, KitMesh): every face of every shape faces out of it, a shape costs the kit's own triangles (but the thatch, drawn as its plain pyramid or cone), every city's every building and piece of furniture is drawn in skins of known looks with every corner within the recipe's own bounds, and a recipe placed and turned is drawn there; a bone asked plain is its box, and a vertebra asked laid along an axis is a drum along that axis; a recipe's plain level (F47) squares its round shapes and leaves its small and thin parts out, costing no more than its whole, and its block level is its block list, or its box where it has none.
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
    public void ABoneAskedPlainIsItsBoxAndAVertebraLaidAlongAnAxisRunsAlongIt()
    {
        var size = new Vector3(3f, 0.4f, 0.3f);
        var plain = new KitMesh();
        plain.Add(new KitSolid(SolidShape.Box, "bone.vertebra", 0, Vector3.zero, size, Quaternion.identity, 0, 0f, BoneForm.Plain), Vector3.zero, Quaternion.identity);
        Assert.AreEqual(KitCost.Of(SolidShape.Box), plain.Triangles);
        var laid = new KitMesh();
        laid.Add(new KitSolid(SolidShape.Box, "bone.vertebra", 0, Vector3.zero, size, Quaternion.identity, 0, 0f, BoneForm.AlongX), Vector3.zero, Quaternion.identity);
        var fitted = new KitMesh();
        fitted.Add(new KitSolid(SolidShape.Box, "bone.vertebra", 0, Vector3.zero, size, Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
        var v = laid.skins.Single().vertices;
        Assert.That(v.Max(p => p.x) - v.Min(p => p.x), Is.EqualTo(size.x).Within(1e-3f));
        Assert.That(v.Max(p => p.y) - v.Min(p => p.y), Is.LessThanOrEqualTo(size.y + 1e-3f));
        Assert.That(v.Max(p => p.z) - v.Min(p => p.z), Is.LessThanOrEqualTo(size.z + 1e-3f));
        Assert.That(laid.Triangles, Is.LessThan(fitted.Triangles));
    }

    [Test]
    public void AShapeAskedPlainIsSquaredAndASmallOrThinPartIsLeftOut()
    {
        int Drawn(SolidShape shape, Vector3 size)
        {
            var m = new KitMesh { plain = true };
            m.Add(new KitSolid(shape, CityLooks.Stone, 0, Vector3.zero, size, Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
            return m.Triangles;
        }
        var big = new Vector3(1f, 2f, 1f);
        Assert.AreEqual(KitCost.Of(SolidShape.Box), Drawn(SolidShape.Round, big), "a round post as its box");
        foreach (var pointed in new[] { SolidShape.Cone, SolidShape.RoundThatch, SolidShape.Dome })
            Assert.AreEqual(KitCost.Of(SolidShape.Pyramid), Drawn(pointed, big), pointed + " as a pyramid");
        Assert.AreEqual(KitCost.Of(SolidShape.Prism), Drawn(SolidShape.Prism, big), "a gable kept");
        Assert.AreEqual(0, Drawn(SolidShape.Box, new Vector3(0.3f, 0.3f, 0.3f)), "a peg left out");
        Assert.AreEqual(0, Drawn(SolidShape.Round, new Vector3(0.05f, 3f, 0.05f)), "a rope or thin pole left out");
        Assert.AreEqual(KitCost.Of(SolidShape.Box), Drawn(SolidShape.Box, new Vector3(3f, 2f, 0.05f)), "a thin wall kept");
    }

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
        Assert.That(plain, Is.LessThan(whole / 2));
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

    [Test]
    public void AShingleRoofsFacetsMeetAtEveryBendAndTheRidge()
    {
        var r = new KitRecipe("chalk", "roof", BuildingRole.House, false, 6f, 8f, 1);
        KitParts.ShingleRoof(r, CityLooks.Stone, null, Vector3.zero, 6f, 8f, 3f, true, 0.6f, 3);
        var facets = r.near.Where(f => f.shape == SolidShape.Box).ToList();
        Assert.That(facets.Count, Is.EqualTo(6));
        for (int side = 0; side < 2; side++)
            for (int b = 0; b + 1 < 3; b++)
            {
                var lower = facets[side * 3 + b];
                var upper = facets[side * 3 + b + 1];
                var lowerTop = lower.at + lower.turn * Vector3.Scale(new Vector3(side == 0 ? 0.5f : -0.5f, 0.5f, 0f), lower.size);
                var upperFoot = upper.at + upper.turn * Vector3.Scale(new Vector3(side == 0 ? -0.5f : 0.5f, 0.5f, 0f), upper.size);
                var dir = upper.turn * new Vector3(side == 0 ? 1f : -1f, 0f, 0f);
                Assert.That(Vector3.Dot(lowerTop - upperFoot, dir), Is.GreaterThanOrEqualTo(-1e-4f), $"side {side}: the outer faces of facets {b} and {b + 1} leave a gap at their bend");
            }
        foreach (var side in new[] { 2, 5 })
        {
            var top = facets[side];
            var end = top.at + top.turn * new Vector3(side == 2 ? 0.5f : -0.5f, 0f, 0f) * top.size.x;
            Assert.That(side == 2 ? end.x : 6f - end.x, Is.GreaterThanOrEqualTo(3f - 1e-3f), $"facet {side} short of the ridge");
        }
    }
}
