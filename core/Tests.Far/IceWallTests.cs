// The ice wall in the north (W03): its face and height fixed by the seed and the same each time round the world, kept near the world's northern edge; the cold and the mist as signs that grow toward it and are nothing at home, the mist coming and going over the hours by the seed; its strip whole and the same every run.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceWallTests
{
    [Test]
    public void TheFaceAndItsHeightAreTheSeedsAndTheSameEachTimeRound()
    {
        for (float x = World.West; x < World.East; x += 997f)
        {
            float face = IceWall.FaceZ(1, x), high = IceWall.Height(1, x);
            Assert.That(IceWall.FaceZ(1, x + World.Around), Is.EqualTo(face).Within(0.05f));
            Assert.That(face, Is.InRange(World.North - IceWall.Back - IceWall.BayDeep - IceWall.Ragged, World.North - 300f));
            Assert.That(high, Is.InRange(IceWall.Lowest - IceWall.Jag, IceWall.Highest + IceWall.Jag));
        }
        Assert.That(IceWall.FaceZ(1, 1234f), Is.Not.EqualTo(IceWall.FaceZ(2, 1234f)));
        Assert.That(IceWall.FaceZ(1, World.East - 0.01f), Is.EqualTo(IceWall.FaceZ(1, World.West)).Within(0.05f));
    }

    [Test]
    public void ItsSignsGrowTowardItAndAreNothingAtHome()
    {
        float home = World.HomeCentre.y;
        Assert.That(IceWall.Cold(home), Is.EqualTo(0f));
        Assert.That(float.IsPositiveInfinity(IceWall.See(1, new Vector2(0f, home), 500.0)));
        Assert.That(IceWall.Cold(IceWall.Line - 20000f), Is.InRange(0.05f, 0.6f));
        Assert.That(IceWall.Cold(IceWall.Line - 500f), Is.EqualTo(1f));
        float clearest = 0f, thickest = 0f;
        for (double t = 0.0; t < 6.0 * 3600.0; t += 60.0)
        {
            float see = IceWall.See(1, new Vector2(3000f, IceWall.Line), t);
            Assert.That(see, Is.InRange(IceWall.MistSee - 0.01f, IceWall.MistThinnest + 0.01f));
            clearest = Mathf.Max(clearest, see);
            thickest = Mathf.Max(thickest, IceWall.Thick(1, 3000f, t));
            Assert.That(IceWall.See(1, new Vector2(3000f, IceWall.Line - 2000f), t), Is.LessThan(IceWall.See(1, new Vector2(3000f, IceWall.Line - 8000f), t)));
        }
        Assert.That(thickest, Is.GreaterThan(0.8f));
        Assert.That(clearest, Is.GreaterThan(3000f));
        Assert.That(IceWall.See(1, new Vector2(3000f, IceWall.Line - 2000f), 777.0), Is.EqualTo(IceWall.See(1, new Vector2(3000f + World.Around, IceWall.Line - 2000f), 777.0)).Within(0.5f));
        Assert.That(IceWall.Near(new Vector2(0f, home)), Is.False);
    }

    [Test]
    public void ItsStripIsWholeAndTheSameEveryRun()
    {
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        IceWall.Strip(1, 500f, p, uv, t);
        int columns = Mathf.RoundToInt(2f * IceWall.Span / IceWall.Step) + 1;
        Assert.That(p.Count, Is.EqualTo(columns * IceWall.Rows));
        Assert.That(t.Count, Is.EqualTo((columns - 1) * (IceWall.Rows - 1) * 6));
        Assert.That(p[0].y, Is.LessThan(0f));
        float top = float.MinValue;
        foreach (var q in p) top = Mathf.Max(top, q.y);
        Assert.That(top, Is.GreaterThan(IceWall.Lowest));
        var again = new List<Vector3>();
        IceWall.Strip(1, 500f, again, uv, t);
        Assert.That(again, Is.EqualTo(p));
        Assert.That(IceWall.StripMiddle(500f + IceWall.MoveBy - 1f, 500f), Is.EqualTo(500f));
        Assert.That(IceWall.StripMiddle(500f + IceWall.MoveBy + 1f, 500f), Is.Not.EqualTo(500f));
    }
}
