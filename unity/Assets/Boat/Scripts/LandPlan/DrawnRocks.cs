using System.Collections.Generic;
using UnityEngine;

// An island's rocks drawn in squares (B409): the rocks' one mesh cut by where each triangle's middle lies into squares of Square metres, each square's triangles with only the corners they use, so each square is culled on its own from the view and from each shadow (before, the whole island's rocks were drawn into every shadow cascade from anywhere near it). The collider keeps the one mesh.
public static class DrawnRocks
{
    public const float Square = 256f;

    public sealed class Piece
    {
        public readonly List<int> corners = new();
        public readonly List<int> tris = new();
    }

    public static List<Piece> Cut(Vector3[] verts, int[] tris, float square = Square)
    {
        var bySquare = new Dictionary<long, Piece>();
        var order = new List<Piece>();
        var maps = new Dictionary<Piece, Dictionary<int, int>>();
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            var middle = (verts[tris[t]] + verts[tris[t + 1]] + verts[tris[t + 2]]) / 3f;
            long key = ((long)Mathf.FloorToInt(middle.x / square) << 32) ^ (uint)Mathf.FloorToInt(middle.z / square);
            if (!bySquare.TryGetValue(key, out var piece))
            {
                piece = new Piece();
                bySquare[key] = piece;
                order.Add(piece);
                maps[piece] = new Dictionary<int, int>();
            }
            var map = maps[piece];
            for (int c = 0; c < 3; c++)
            {
                int v = tris[t + c];
                if (!map.TryGetValue(v, out int at))
                {
                    at = piece.corners.Count;
                    map[v] = at;
                    piece.corners.Add(v);
                }
                piece.tris.Add(at);
            }
        }
        return order;
    }
}
