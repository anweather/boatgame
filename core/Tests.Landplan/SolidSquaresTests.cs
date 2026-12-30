using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What is solid laid as depth before it is painted (SolidSquares): every triangle of every look once, on the very corners it is painted on to the last bit, turned the way it was turned, or a wall would hide itself; and no place kept twice.
public class SolidSquaresTests
{
    static (IReadOnlyList<Vector3> at, IReadOnlyList<int> tris) Walls(int seed, int many)
    {
        List<Vector3> at = new();
        List<int> tris = new();
        float Of(int k) => (Mathf.Abs(Mathf.Sin(seed * 12.9898f + k * 78.233f)) * 43758.547f) % 1f;
        for (int k = 0; k < many; k++)
        {
            Vector3 p = new(Of(k * 3) * 90f - 45f, Of(k * 3 + 1) * 6f, Of(k * 3 + 2) * 90f - 45f), along = new(1.7f, 0f, 0.3f), up = new(0f, 2.9f, 0f);
            int first = at.Count;
            at.AddRange(new[] { p, p + up, p + along, p + along, p + up, p + along + up });
            for (int c = 0; c < 6; c++) tris.Add(first + c);
        }
        return (at, tris);
    }

    static IEnumerable<string> Faces(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        string Bits(Vector3 p) => $"{System.BitConverter.SingleToInt32Bits(p.x):x} {System.BitConverter.SingleToInt32Bits(p.y):x} {System.BitConverter.SingleToInt32Bits(p.z):x}";
        for (int t = 0; t < tris.Count; t += 3) yield return $"{Bits(at[tris[t]])}|{Bits(at[tris[t + 1]])}|{Bits(at[tris[t + 2]])}";
    }

    [Test]
    public void EveryTriangleIsLaidOnceOnItsVeryCornersAndTurnedAsItWas()
    {
        var looks = new[] { Walls(1, 300), Walls(2, 200), Walls(3, 1) };
        var laid = new SolidSquares(looks);
        Assert.That(laid.squares.SelectMany(s => Faces(s.at, s.tris)).OrderBy(f => f), Is.EqualTo(looks.SelectMany(l => Faces(l.at, l.tris)).OrderBy(f => f)));
        Assert.That(laid.squares, Has.Count.GreaterThan(4));
    }

    [Test]
    public void APlaceIsKeptOnceAndASquareKnowsItsReach()
    {
        foreach (var s in new SolidSquares(new[] { Walls(4, 250), Walls(4, 250) }).squares)
        {
            Assert.That(s.at.Distinct().Count(), Is.EqualTo(s.at.Count));
            foreach (var p in s.at) Assert.That(s.Away(p), Is.Zero);
            Assert.That(s.Away(s.hi + Vector3.right * 7f), Is.EqualTo(7f).Within(1e-4f));
        }
    }

    [Test]
    public void NothingSolidLaysNothing() => Assert.That(new SolidSquares(new (IReadOnlyList<Vector3>, IReadOnlyList<int>)[] { (new Vector3[0], new int[0]) }).squares, Is.Empty);
}
