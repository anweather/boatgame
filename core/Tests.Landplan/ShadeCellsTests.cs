// What throws a village's shade (#1647): whole, every face of every thing once, one laid on another's back too; light, without what is indoors or too small to tell, never standing out of the thing it stands for, and as wide as it to within a finger.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShadeCellsTests
{
    static void Ball(List<Vector3> at, List<int> tris, Vector3 middle, float r, int rings = 16)
    {
        Vector3 On(int i, int j)
        {
            float a = Mathf.PI * i / rings, b = 2f * Mathf.PI * (j % rings) / rings;
            return middle + new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b)) * r;
        }
        for (int i = 0; i < rings; i++)
            for (int j = 0; j < rings; j++)
                foreach (var t in new[] { new[] { On(i, j), On(i, j + 1), On(i + 1, j) }, new[] { On(i + 1, j), On(i, j + 1), On(i + 1, j + 1) } })
                {
                    if ((t[0] - t[1]).magnitude < 1e-4f || (t[1] - t[2]).magnitude < 1e-4f || (t[2] - t[0]).magnitude < 1e-4f) continue;
                    foreach (var p in t)
                    {
                        tris.Add(at.Count);
                        at.Add(p);
                    }
                }
    }

    static ShadeCells.Skin Balls(float r, bool indoors, params Vector3[] middles)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        foreach (var m in middles) Ball(at, tris, m, r);
        return new ShadeCells.Skin(at, tris, indoors);
    }

    static readonly Vector3 Here = new(3f, 2f, 4f), There = new(24f, 2f, -16f);

    [Test]
    public void WholeItHoldsEveryFaceOnce()
    {
        var leaf = new ShadeCells.Skin(new[] { new Vector3(-30f, 0f, 0f), new Vector3(-29.7f, 0f, 0f), new Vector3(-30f, 0f, 0.3f) }, new[] { 0, 1, 2, 0, 2, 1 }, false);
        var ball = Balls(0.8f, false, Here, There);
        var cells = new ShadeCells(new[] { ball, leaf, Balls(0.5f, true, Here) }).cells;
        Assert.AreEqual(3 * ball.tris.Count / 3 / 2 + 1, cells.Sum(c => c.shapes[0].Triangles), "three balls and one side of the leaf");
        Assert.AreEqual(1, cells.Sum(c => c.shapes[1].tris.Length > 0 && c.hi.y < 0.1f ? c.shapes[1].Triangles : 0));
    }

    [Test]
    public void LightItStandsInsideWhatItStandsFor()
    {
        var cells = new ShadeCells(new[] { Balls(0.8f, false, Here), Balls(0.02f, false, There), Balls(0.5f, true, There) }).cells;
        for (int l = 1; l < 3; l++)
        {
            Assert.Less(cells.Sum(c => c.shapes[l].Triangles), cells.Sum(c => c.shapes[0].Triangles) / 2);
            foreach (var p in cells.SelectMany(c => c.shapes[l].at))
            {
                float off = (p - Here).magnitude;
                Assert.LessOrEqual(off, 0.8f + 1e-3f, "nothing small or indoors is left, and nothing stands out of the ball");
                Assert.GreaterOrEqual(off, 0.8f - 3f * ShadeCells.Slack[l - 1]);
            }
        }
    }

    [Test]
    public void ASheetStaysWhereItIs()
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        for (int k = 0; k < 144; k++) at.Add(new Vector3(k % 12 * 0.2f, 3f, k / 12 * 0.2f));
        for (int j = 0; j < 11; j++)
            for (int i = 0; i < 11; i++) tris.AddRange(new[] { j * 12 + i, j * 12 + i + 1, j * 12 + i + 12, j * 12 + i + 1, j * 12 + i + 13, j * 12 + i + 12 });
        foreach (var shape in new ShadeCells(new[] { new ShadeCells.Skin(at, tris, false) }).cells.Single().shapes)
        {
            Assert.Greater(shape.Triangles, 0);
            foreach (var p in shape.at) Assert.IsTrue(shape.ways[0].y > 0f ? p.y is <= 3.0001f and > 2.98f : p.y is >= 2.9999f and < 3.02f, "an awning moved toward the side it faces would lie in its own shade");
            Assert.AreEqual(0, shape.tris.Length);
            Assert.LessOrEqual(shape.sheets.Length, tris.Count, "laid once, for only its own side is painted");
            Assert.IsTrue(shape.ways.All(w => Mathf.Abs(Mathf.Abs(w.y) - 1f) < 1e-4f), "and faces its own way");
        }
    }

    [Test]
    public void AThinBoardIsNotTurnedInsideOut()
    {
        var at = new List<Vector3>();
        for (int k = 0; k < 8; k++) at.Add(new Vector3((k & 1) * 1.2f, (k >> 1 & 1) * 0.8f, (k >> 2) * 0.012f));
        var tris = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
        foreach (var shape in new ShadeCells(new[] { new ShadeCells.Skin(at, tris, false) }).cells.Single().shapes)
            foreach (var (p, way) in shape.at.Zip(shape.ways))
            {
                Assert.IsTrue(p.z is >= -1e-5f and <= 0.01201f, "inside the board");
                if (Mathf.Abs(way.z) > 0.5f) Assert.AreEqual(way.z > 0f, p.z > 0.006f, "each side still on its own side");
            }
    }

    [Test]
    public void TheSquareAboutTheEyeIsWhole()
    {
        Assert.AreEqual(0, ShadeCells.LevelAt(0f, 0));
        Assert.AreEqual(1, ShadeCells.LevelAt(ShadeCells.From[0] + 0.1f, 0));
        Assert.AreEqual(2, ShadeCells.LevelAt(400f, 0));
        Assert.AreEqual(1, ShadeCells.LevelAt(ShadeCells.From[0] * 0.95f, 1));
    }
}
