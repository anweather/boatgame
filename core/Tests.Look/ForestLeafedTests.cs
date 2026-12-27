// The high forest island's near trees with a drawn edge (ForestLeafed): each as tall and about as wide as the ForestShapes tree it stands for, its trunk in the same place and as thick at a man's height, every corner with a normal and a place on the island's sheet but for the resin's amber and a log's ends, no dearer than its measure, and the same every run.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ForestLeafedTests
{
    static float Top(ForestShapes.Shape s) => s.verts.Max(v => v.y);

    static float Reach(ForestShapes.Shape s)
    {
        var outs = s.verts.Where(v => v.y > Top(s) * 0.15f).Select(v => new Vector2(v.x, v.z).magnitude).OrderBy(d => d).ToList();
        return outs[(int)(outs.Count * 0.98f)];
    }

    static bool Barked(Vector2 cut)
    {
        int cell = Mathf.FloorToInt((cut.x - Mathf.Floor(cut.x)) * CutLeaves.Across) + CutLeaves.Across * Mathf.FloorToInt((cut.y - Mathf.Floor(cut.y)) * CutLeaves.Down);
        return cell == IslandLeaves.CellOf(LeafSheet.Forest, LeafPicture.ForestBark);
    }

    [Test]
    public void EachIsAsTallAndAsWideAsTheTreeItStandsFor([Values] ForestTrees.Kind kind)
    {
        if (kind == ForestTrees.Kind.Windfall) return;
        ForestShapes.Shape was = ForestShapes.Of(kind, true), now = ForestLeafed.Of(kind);
        Assert.AreEqual(Top(was), Top(now), 0.08f * Top(was) + 0.12f);
        Assert.That(Reach(now) / Reach(was), Is.InRange(0.72f, 1.3f), $"{Reach(now)} for {Reach(was)}");
    }

    [Test]
    public void ItsTrunkIsWhereItWasAndAsThick([Values(ForestTrees.Kind.Timber, ForestTrees.Kind.Pine, ForestTrees.Kind.Spruce, ForestTrees.Kind.Aspen)] ForestTrees.Kind kind)
    {
        var s = ForestLeafed.Of(kind);
        float r = ForestShapes.GirthOf(kind) / (2f * Mathf.PI);
        var trunk = s.verts.Where((v, i) => v.y > 1.7f && v.y < 6.1f && Barked(s.cut[i])).ToList();
        Assert.Greater(trunk.Count, 8);
        var outs = trunk.Select(v => new Vector2(v.x, v.z).magnitude).OrderBy(d => d).ToList();
        Assert.That(outs[outs.Count / 2], Is.InRange(r * 0.75f, r * 1.4f));
    }

    [Test]
    public void EveryCornerIsWholeAndTheLeavesComeLast([Values] ForestTrees.Kind kind)
    {
        var s = ForestLeafed.Of(kind);
        Assert.AreEqual(s.verts.Count, s.normals.Count);
        Assert.AreEqual(s.verts.Count, s.colors.Count);
        Assert.AreEqual(s.verts.Count, s.sway.Count);
        Assert.AreEqual(s.verts.Count, s.cut.Count);
        Assert.IsTrue(s.normals.All(n => n.magnitude > 0.5f && n.magnitude < 1.6f));
        Assert.IsTrue(s.verts.All(v => !float.IsNaN(v.x + v.y + v.z)));
        bool plainToo = kind is ForestTrees.Kind.Resin or ForestTrees.Kind.Windfall;
        Assert.AreEqual(plainToo, s.CutFrom > 0);
        for (int i = 0; i < s.tris.Count; i++) Assert.AreEqual(i >= s.CutFrom, s.cut[s.tris[i]] != Vector2.zero);
    }

    [Test]
    public void NoDearerThanItsMeasure([Values] ForestTrees.Kind kind)
    {
        int tris = ForestLeafed.Of(kind).Tris, most = kind switch
        {
            ForestTrees.Kind.Timber or ForestTrees.Kind.Resin => 1250,
            ForestTrees.Kind.Spruce => 1000,
            ForestTrees.Kind.Pine or ForestTrees.Kind.Aspen => 700,
            ForestTrees.Kind.Windfall => 400,
            _ => 200,
        };
        TestContext.Out?.WriteLine($"{kind}: {ForestShapes.Of(kind, true).Tris} triangles, now {tris}");
        Assert.LessOrEqual(tris, most);
    }

    [Test]
    public void TheResinsAmberStillShines()
    {
        var s = ForestLeafed.Of(ForestTrees.Kind.Resin);
        Assert.Greater(s.colors.Where((c, i) => s.cut[i] == Vector2.zero && c.a > 0.5f && c.r > c.b * 4f).Count(), 30);
    }

    [Test]
    public void TheSameEveryRun([Values] ForestTrees.Kind kind) => CollectionAssert.AreEqual(ForestLeafed.Of(kind).verts, ForestLeafed.Of(kind).verts);
}
