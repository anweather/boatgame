// The building kit's own shapes (C164, out of KitMeshTests): every face of every shape faces out, a shape costs the kit's own triangles but the thatch, a bone asked plain is its box and laid along an axis runs along it, a shape asked plain is squared and a small or thin part left out, a shingle roof's facets meet at every bend and the ridge, a shape reaches as far as it is drawn, and a wall is whole but for its door and windows.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitShapesTests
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
                Assert.That(Vector3.Dot(wound.normalized, k.normals[k.triangles[t]]), Is.GreaterThan(shape is SolidShape.Round or SolidShape.Smooth or SolidShape.Dome ? 0.75f : 0.99f), $"{shape}: triangle {t / 3}'s normal is not its face's");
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

    static int Weighs(SolidShape shape, string look, Vector3 size, BoneForm form = BoneForm.Fitted, float up = 1f)
    {
        var m = new KitMesh();
        m.Add(new KitSolid(shape, look, 0, new Vector3(0f, up, 0f), size, Quaternion.identity, 0, 0f, form), Vector3.zero, Quaternion.identity);
        return m.Triangles;
    }

    [Test]
    public void ASlightBoneAndASlightPoleHaveFewerSidesThanAStoutOne()
    {
        Assert.That(Weighs(SolidShape.Round, "bone.vertebra", new Vector3(0.36f, 0.3f, 0.36f)), Is.LessThan(Weighs(SolidShape.Round, "bone.vertebra", new Vector3(0.7f, 0.5f, 0.7f)) * 0.6f));
        Assert.That(Weighs(SolidShape.Round, CityLooks.Pole, new Vector3(0.15f, 3f, 0.15f)), Is.EqualTo(16));
        Assert.That(Weighs(SolidShape.Round, CityLooks.Pole, new Vector3(0.7f, 5f, 0.7f)), Is.EqualTo(KitCost.Of(SolidShape.Round)));
        Assert.That(Weighs(SolidShape.Round, CityLooks.Pole, new Vector3(0.15f, 0.3f, 0.15f)), Is.EqualTo(KitCost.Of(SolidShape.Round)), "a roll on a counter keeps its round end");
    }

    [Test]
    public void ABoxInARowIsDrawnWithoutTheFacesItsNeighboursHide()
    {
        var size = new Vector3(0.8f, 1.1f, 0.12f);
        Assert.AreEqual(4, Weighs(SolidShape.Box, CityLooks.Stone, size, BoneForm.InARow));
        Assert.AreEqual(6, Weighs(SolidShape.Box, CityLooks.Stone, size, BoneForm.OverARow));
        Assert.AreEqual(10, Weighs(SolidShape.Box, CityLooks.Stone, size, BoneForm.InTheGround));
        Assert.AreEqual(KitCost.Of(SolidShape.Box), Weighs(SolidShape.Box, CityLooks.Stone, size, BoneForm.Plain));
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

    [Test]
    public void AShapeReachesAsFarAsItIsDrawnWhicheverWayItIsTurned()
    {
        foreach (var shape in Shapes.Where(x => x != SolidShape.Thatch && x != SolidShape.RoundThatch))
            foreach (var turn in new[] { Quaternion.identity, Quaternion.Euler(0f, 30f, 0f), Quaternion.Euler(25f, 70f, 0f) })
            {
                var solid = new KitSolid(shape, CityLooks.Stone, 0, new Vector3(5f, 2f, -3f), new Vector3(2f, 3f, 4f), turn, 0);
                solid.Bounds(out var lo, out var hi);
                var m = new KitMesh();
                m.Add(solid, Vector3.zero, Quaternion.identity);
                var v = m.skins.Single().vertices;
                void Reaches(float asked, float drawn, string side) => Assert.That(asked, Is.EqualTo(drawn).Within(0.35f), $"{shape} turned {turn}: {side}");
                Reaches(lo.x, v.Min(p => p.x), "its left");
                Reaches(hi.x, v.Max(p => p.x), "its right");
                Reaches(lo.y, v.Min(p => p.y), "its foot");
                Reaches(hi.y, v.Max(p => p.y), "its top");
                Reaches(lo.z, v.Min(p => p.z), "its front");
                Reaches(hi.z, v.Max(p => p.z), "its back");
            }
    }

    static readonly KitOpening Door = new(3f, 1f, 2f), Window = new(1.2f, 0.8f, 1f, 0.9f), Loft = new(1.4f, 0.4f, 0.4f, 2.3f);

    static bool InAnOpening(float along, float up) =>
        new[] { Door, Window, Loft }.Any(o => along > o.at && along < o.at + o.wide && up > o.sill && up < o.sill + o.high);

    [Test]
    public void AWallIsWholeButForItsDoorAndWindows()
    {
        foreach (bool alongX in new[] { true, false })
            foreach (string corner in new[] { null, CityLooks.Stone })
                foreach (float plinth in new[] { 0f, 0.5f })
                {
                    var r = new KitRecipe("chalk", "wall", BuildingRole.House, false, 8f, 8f, 1);
                    var foot = new Vector3(1f, 0f, 1f);
                    KitParts.Wall(r, CityLooks.WornPlank, corner, CityLooks.Stone, foot, alongX, 6f, 3f, 0.2f, plinth, Door, Window, Loft);
                    var stone = r.near.Where(s => s.look != CityLooks.Opening).ToList();
                    for (float along = 0.05f; along < 6f; along += 0.1f)
                        for (float up = 0.05f; up < 3f; up += 0.1f)
                        {
                            var at = foot + (alongX ? new Vector3(along, up, 0.1f) : new Vector3(0.1f, up, along));
                            bool wall = stone.Any(s => KitLeaf.Holds(s, at));
                            if (InAnOpening(along, up) && up > plinth) Assert.IsFalse(wall, $"a window or door walled up {along:0.00} m along, {up:0.00} m up (plinth {plinth}, along x {alongX})");
                            else if (!InAnOpening(along, up)) Assert.IsTrue(wall, $"a hole in the wall {along:0.00} m along, {up:0.00} m up (plinth {plinth}, along x {alongX})");
                        }
                    Assert.AreEqual(3, r.near.Count(s => s.look == CityLooks.Opening), "each opening filled once");
                }
    }
}
