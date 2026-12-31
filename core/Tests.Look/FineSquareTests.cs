using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// An island's fine ground cut to squares (FineSquare, brief 683): every triangle in one square and no other, its three points where they were and the same way round, no square wider than its own size and a triangle, and its cells made of its own triangles.
public class FineSquareTests
{
    const int Side = 301;

    static (List<Vector3> at, int[] tris) Ground()
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        for (int j = 0; j < Side; j++)
            for (int i = 0; i < Side; i++) at.Add(new Vector3(i * 0.7f - 90f, Mathf.Sin(i * 0.1f) + Mathf.Cos(j * 0.13f), j * 0.7f - 110f));
        for (int j = 0; j < Side - 1; j++)
            for (int i = 0; i < Side - 1; i++)
            {
                int k = j * Side + i;
                tris.AddRange(new[] { k, k + Side, k + 1, k + 1, k + Side, k + Side + 1 });
            }
        return (at, tris.ToArray());
    }

    static List<(int, int, int)> Triangles(IEnumerable<int> tris) => tris.Chunk(3).Select(t => (t[0], t[1], t[2])).OrderBy(t => t).ToList();

    [Test]
    public void EveryTriangleLiesInOneSquareAsItWas([Values] bool celled)
    {
        var (at, tris) = Ground();
        var was = Triangles(tris);
        var squares = FineSquare.Of(at, tris, celled);
        Assert.That(Triangles(squares.SelectMany(s => s.tris.Select(t => s.corners[t]))), Is.EqualTo(was));
        Assert.That(squares.All(s => s.cells != null == celled));
    }

    [Test]
    public void ASquareIsNoWiderThanItsSizeAndHoldsItsPoints()
    {
        var (at, tris) = Ground();
        var squares = FineSquare.Of(at, tris, true);
        Assert.That(squares.Length, Is.InRange(16, 25));
        foreach (var s in squares)
        {
            Assert.That(Mathf.Max(s.hi.x - s.lo.x, s.hi.z - s.lo.z), Is.LessThanOrEqualTo(FineSquare.Wide + 1.4f));
            foreach (int c in s.corners) Assert.That(Vector3.Max(s.lo, Vector3.Min(s.hi, at[c])), Is.EqualTo(at[c]));
        }
    }

    [Test]
    public void ItsCellsAreAskedAboutTheGroundsOwnPoints()
    {
        var (at, tris) = Ground();
        bool Low(int a, int b, int c) => at[a].z + at[b].z + at[c].z < 0f;
        var squares = FineSquare.Of(at, tris, true, (a, b, c) => Low(a, b, c) ? UnderfootLies.Nothing : UnderfootLies.Something);
        foreach (var s in squares)
        {
            var low = s.tris.Select(t => s.corners[t]).Chunk(3).Select(t => Low(t[0], t[1], t[2])).ToList();
            Assert.That(low, Is.EqualTo(low.OrderBy(l => l)), "what lies on nothing comes last");
        }
    }
}
