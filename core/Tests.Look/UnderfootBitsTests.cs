// The loose things near the eye (#1709, UnderfootBits) and what each kind's floor is made of (UnderfootFloor): the same things in the same places however one comes to them, few triangles, near the ground, none on a way, on a steep bank or under the sea, cones only where needles fall, cut leaves last and only with a sheet, and every colour of a floor one the shader can use.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UnderfootBitsTests
{
    const int MostTriangles = 8000;
    static readonly string[] Kinds = { "home", "pines", "jungle", "mangrove", "downs", "moor", "birdmount", "palms", "bamboo", "cone", "thorn", "rust", "salt", "dryreef", "ashgarden", "organ", "whalefall", "glass", "ice", "geode", "giant", "fungus", "glowmoss" };

    static UnderfootBits On(string kind, float crown = 0.2f, bool sand = false, Func<Vector2, bool> closed = null, Func<Vector2, float> ground = null, LeafSheet? sheet = null) => new()
    {
        seed = 7, floor = UnderfootFloor.Of(kind), ground = ground ?? (_ => 5f), crown = _ => crown, sand = _ => sand, closed = closed ?? (_ => false), sheet = sheet,
    };

    static HashSet<Vector3> Corners(ForestShapes.Shape s, Vector2 about, float within) => s.verts.Where(v => (new Vector2(v.x, v.z) - about).magnitude < within).ToHashSet();

    [Test]
    public void TheSameThingsLieThereWhicheverWayOneComes()
    {
        var bits = On("jungle");
        var here = Corners(bits.Round(Vector2.zero), new Vector2(4f, 0f), 5f);
        var there = Corners(bits.Round(new Vector2(9f, 3f)), new Vector2(4f, 0f), 5f);
        Assert.Greater(here.Count, 100);
        Assert.IsTrue(here.SetEquals(there));
    }

    [Test]
    public void FewTrianglesAndLowOnTheGround()
    {
        foreach (string kind in Kinds)
            foreach (bool sand in new[] { false, true })
            {
                var s = On(kind, sand: sand, sheet: IslandLeaves.Of(kind)).Round(new Vector2(100f, -40f));
                TestContext.Out?.WriteLine($"{kind}{(sand ? " on sand" : "")}: {s.Tris} triangles");
                Assert.Less(s.Tris, MostTriangles, kind);
                foreach (var v in s.verts) Assert.That(v.y, Is.InRange(4.8f, 5.2f), kind);
                Assert.AreEqual(s.verts.Count, s.normals.Count);
                Assert.AreEqual(s.verts.Count, s.colors.Count);
                Assert.AreEqual(s.verts.Count, s.sway.Count);
            }
    }

    [Test]
    public void NoneOnAWayASteepBankOrUnderTheSea()
    {
        var way = On("pines", closed: p => Mathf.Abs(p.x) < 1f).Round(Vector2.zero);
        Assert.Greater(way.Tris, 0);
        foreach (var v in way.verts) Assert.Greater(Mathf.Abs(v.x), 0.6f);
        Assert.AreEqual(0, On("pines", ground: p => 50f + 2f * p.x).Round(Vector2.zero).Tris);
        Assert.AreEqual(0, On("pines", ground: _ => -1f).Round(Vector2.zero).Tris);
    }

    [Test]
    public void ConesOnlyWhereNeedlesFall()
    {
        bool Cones(UnderfootBits b) => Enumerable.Range(0, 400).Any(k => b.What(Vector2.zero, k % 20 / 20f, k / 400f) == UnderfootBits.Bit.Cone);
        Assert.IsTrue(Cones(On("pines")));
        Assert.IsFalse(Cones(On("pines", crown: 0f)));
        Assert.IsFalse(Cones(On("jungle")));
    }

    [Test]
    public void CutLeavesComeLastAndOnlyWithASheet()
    {
        Assert.IsFalse(On("pines").Round(Vector2.zero).Cut);
        var s = On("pines", sheet: LeafSheet.Fells).Round(Vector2.zero);
        Assert.IsTrue(s.Cut);
        Assert.Greater(s.CutFrom, 0);
        for (int k = 0; k < s.tris.Count; k++) Assert.AreEqual(k >= s.CutFrom, s.cut[s.tris[k]] != Vector2.zero);
    }

    [Test]
    public void EveryFloorIsWhatTheShaderCanUse()
    {
        foreach (string kind in Kinds)
        {
            var f = UnderfootFloor.Of(kind);
            foreach (float v in new[] { f.needles, f.leaves, f.moss, f.roots, f.stones, f.mud, f.shells, f.dust }) Assert.That(v, Is.InRange(0f, 1f), kind);
            Assert.Greater(GroundPalette.Brightness(f.pale), GroundPalette.Brightness(f.litter), kind);
            foreach (var c in new[] { f.litter, f.pale, f.green, f.earth }) Assert.That(GroundPalette.Brightness(c), Is.InRange(0.08f, 0.9f), kind);
        }
        Assert.AreEqual(new Vector4(1f, 0f, 0.75f, 0.7f), UnderfootFloor.Of("pines").Strewn);
        Assert.AreEqual(1f, UnderfootFloor.Of("mangrove").Open.y);
    }
}
