// The rocks drawn in squares (B409): every triangle of the one mesh lands in exactly one piece, with its corners where they were, and each piece holds only the triangles whose middle is in its square.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DrawnRocksTests
{
    [Test]
    public void EveryTriangleIsInOnePieceWithItsCorners()
    {
        var verts = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < 40; i++)
        {
            var at = new Vector3(i * 37f - 700f, i % 5, (i * 91) % 1300 - 650f);
            int first = verts.Count;
            verts.Add(at);
            verts.Add(at + new Vector3(2f, 1f, 0f));
            verts.Add(at + new Vector3(0f, 1f, 2f));
            verts.Add(at + new Vector3(-2f, 0.5f, -1f));
            tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        var pieces = DrawnRocks.Cut(verts.ToArray(), tris.ToArray());
        Assert.Greater(pieces.Count, 1, "the rocks are cut into more than one square");
        var seen = new List<(Vector3, Vector3, Vector3)>();
        foreach (var piece in pieces)
        {
            Assert.AreEqual(0, piece.tris.Count % 3);
            var middles = new HashSet<(int, int)>();
            for (int t = 0; t < piece.tris.Count; t += 3)
            {
                var a = verts[piece.corners[piece.tris[t]]];
                var b = verts[piece.corners[piece.tris[t + 1]]];
                var c = verts[piece.corners[piece.tris[t + 2]]];
                seen.Add((a, b, c));
                var m = (a + b + c) / 3f;
                middles.Add((Mathf.FloorToInt(m.x / DrawnRocks.Square), Mathf.FloorToInt(m.z / DrawnRocks.Square)));
            }
            Assert.AreEqual(1, middles.Count, "a piece is one square's");
            Assert.AreEqual(new HashSet<int>(piece.corners).Count, piece.corners.Count, "a piece keeps each corner once");
        }
        var whole = new List<(Vector3, Vector3, Vector3)>();
        for (int t = 0; t < tris.Count; t += 3) whole.Add((verts[tris[t]], verts[tris[t + 1]], verts[tris[t + 2]]));
        CollectionAssert.AreEquivalent(whole, seen);
    }
}
