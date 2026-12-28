using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The squares of a kind's own shape (#1794): what a form says of its rim, its water and its steps holds together, no two kinds' markets have the same shape, and of a wall over 3 m only what has no room is left whole.
public sealed class SquareFormTests
{
    static SquareForm[] Forms() => new[]
    {
        SquareForm.Oblong(new Vector2(10f, 5f), new Vector2(1f, 1f), 3f, 40f, 16f), SquareForm.Wedge(new Vector2(-4f, 7f), Vector2.up, 3f, 60f, 34f, 11f, 0.05f),
        SquareForm.Flight(Vector2.zero, Vector2.right, 3f, 34f, 24f, 6.8f, 0.6f), SquareForm.Basin(Vector2.one, new Vector2(0.3f, 1f), 3f, 44f, 27f, 7f),
    };

    [TestCaseSource(nameof(Forms))]
    public void TheRimIsWhereItsReachEnds(SquareForm f)
    {
        for (int k = 0; k < 40; k++)
        {
            float a = k * Mathf.PI / 20f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float reach = f.Reach(way);
            Assert.That(f.Off(f.at + way * reach), Is.EqualTo(0f).Within(0.01f), $"{f.shape} at {k}");
            Assert.That(f.Off(f.at + way * (reach - 1f)), Is.LessThan(0f));
            Assert.That(f.Off(f.at + way * (reach + 1f)), Is.GreaterThan(0f));
        }
    }

    [Test]
    public void EachStepOfAFlightIsLevelAndTheNextIsOneRiseHigher()
    {
        var f = SquareForm.Flight(Vector2.zero, Vector2.right, 3f, 34f, 24f, 6.8f, 0.6f);
        Assert.That(f.YAt(new Vector2(-3f, 8f)), Is.EqualTo(3f).Within(1e-4f));
        Assert.That(f.YAt(new Vector2(6.8f, 1f)), Is.EqualTo(3.6f).Within(1e-4f));
        Assert.That(f.OnAnEdge(new Vector2(3.4f, 0f)), Is.True);
        Assert.That(f.OnAnEdge(Vector2.zero), Is.False);
    }

    [Test]
    public void NoTwoKindsMarketsHaveTheSameShape()
    {
        var shapes = CityPromisesTests.Kept.Select(k => CityRecipes.Kept(k).market).Select(m => (m.square.shape, m.middle)).ToArray();
        Assert.That(shapes, Is.Unique);
        Assert.That(shapes.Select(s => s.shape), Has.All.Matches<string>(s => SquareForm.Shapes.Contains(s)));
    }
}
