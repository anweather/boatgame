using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The forest island's trees as shapes (B150, ForestShapes) in the core and the Editor: cheap enough to draw thousands (a whole tree under 1,500 triangles, a plain one under 300), a timber tree stood as tall as its plan says with buttresses wider than its trunk at the foot, a resin tree weeping amber that shines, a windfall as long as its log, and the same every run (D2). ForestShapeTests.Table() prints the counts.
public class ForestShapeTests
{
    static float Top(ForestShapes.Shape s)
    {
        float top = float.MinValue;
        foreach (var v in s.verts) top = Mathf.Max(top, v.y);
        return top;
    }

    static float WidestNear(ForestShapes.Shape s, float below)
    {
        float wide = 0f;
        foreach (var v in s.verts)
            if (v.y < below) wide = Mathf.Max(wide, new Vector2(v.x, v.z).magnitude);
        return wide;
    }

    public static string Table()
    {
        var text = new System.Text.StringBuilder("shape          | triangles whole | plain\n");
        text.AppendLine($"timber tree    | {ForestShapes.Timber(true).Tris,15} | {ForestShapes.Timber(false).Tris}");
        text.AppendLine($"resin tree     | {ForestShapes.Resin(true).Tris,15} | {ForestShapes.Resin(false).Tris}");
        text.AppendLine($"windfall       | {ForestShapes.Log(true).Tris,15} | {ForestShapes.Log(false).Tris}");
        return text.ToString();
    }

    [Test]
    public void CheapEnoughForThousands()
    {
        TestContext.Out?.WriteLine(Table());
        foreach (var whole in new[] { ForestShapes.Timber(true), ForestShapes.Resin(true), ForestShapes.Log(true) }) Assert.That(whole.Tris, Is.LessThan(1500));
        foreach (var plain in new[] { ForestShapes.Timber(false), ForestShapes.Resin(false), ForestShapes.Log(false) }) Assert.That(plain.Tris, Is.LessThan(300));
    }

    [Test]
    public void TimberStandsAsTallAsItsPlanWithButtresses()
    {
        var s = ForestShapes.Timber(true);
        float top = Top(s);
        Assert.That(top, Is.InRange(ForestShapes.TimberHeight * 0.97f, ForestShapes.TimberHeight * 1.03f));
        float trunk = ForestShapes.TimberGirth / (2f * Mathf.PI);
        Assert.That(WidestNear(s, 0.5f), Is.GreaterThan(trunk * 3f));
        var plan = IslandPlan.Forest(1);
        foreach (var t in ForestTrees.Place(plan))
        {
            if (t.kind != ForestTrees.Kind.Timber) continue;
            ForestShapes.Stand(t, plan.centre, out var at, out var turn, out var size);
            Assert.That(top * size.y, Is.InRange(t.height * 0.95f, t.height * 1.05f));
            Assert.That((turn * Vector3.up - (t.tip - t.foot).normalized).magnitude, Is.LessThan(0.01f));
            Assert.That(at.y, Is.EqualTo(t.foot.y));
        }
    }

    [Test]
    public void ResinWeepsAmberThatShines()
    {
        var s = ForestShapes.Resin(true);
        int amber = 0;
        foreach (var c in s.colors) if (c.a > 0.5f && c.r > c.b * 4f) amber++;
        Assert.That(amber, Is.GreaterThan(10));
        Assert.That(Top(s), Is.InRange(ForestShapes.ResinHeight * 0.95f, ForestShapes.ResinHeight * 1.08f));
    }

    [Test]
    public void AWindfallIsAsLongAsItsLog()
    {
        var plan = IslandPlan.Forest(1);
        int logs = 0;
        foreach (var t in ForestTrees.Place(plan))
        {
            if (t.kind != ForestTrees.Kind.Windfall) continue;
            logs++;
            ForestShapes.Stand(t, plan.centre, out var at, out var turn, out var size);
            var end = at + turn * Vector3.Scale(Vector3.forward, size);
            var tip = new Vector3(plan.centre.x + t.tip.x, t.tip.y, plan.centre.y + t.tip.z);
            Assert.That((end - tip).magnitude, Is.LessThan(0.05f));
            Assert.That(size.x, Is.EqualTo(t.Across * 0.5f).Within(1e-4f));
        }
        Assert.That(logs, Is.InRange(ForestTrees.FewestLogs, ForestTrees.MostLogs));
    }

    [Test]
    public void TheSameEveryRun()
    {
        var a = ForestShapes.Timber(true);
        var b = ForestShapes.Timber(true);
        Assert.That(b.verts.Count, Is.EqualTo(a.verts.Count));
        for (int i = 0; i < a.verts.Count; i += 7) Assert.That(b.verts[i], Is.EqualTo(a.verts[i]));
    }
}
