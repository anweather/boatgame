using System;
using UnityEngine;

// The ground's collider in tiles (I31): an island's grid of n by n points cut into square tiles of whole quads, each under the physics' fast midphase limit (Unity counts it as 2,097,152 of a mesh's indices: the valley isle's 839,808 triangles whole tripped it), neighbours sharing their edge row of points, so the tiles hold the grid's own heights and triangles; an island under the limit stays one tile.
public static class GroundTiles
{
    public const int MostIndices = 2097152;

    public sealed class Tile
    {
        public Vector3[] verts;
        public int[] tris;
    }

    public static int Across(int n)
    {
        int quads = n - 1, across = 1;
        while (Side(quads, across) * Side(quads, across) * 6 >= MostIndices) across++;
        return across;
    }

    static int Side(int quads, int across) => (quads + across - 1) / across;

    public static int From(int n, int across, int k) => (n - 1) * k / across;

    public static int To(int n, int across, int k) => (n - 1) * (k + 1) / across;

    public static Tile[] Cut(Vector3[] verts, int n, Func<int, int, bool> hole = null)
    {
        int across = Across(n);
        var tiles = new Tile[across * across];
        for (int tj = 0; tj < across; tj++)
            for (int ti = 0; ti < across; ti++)
            {
                int i0 = From(n, across, ti), j0 = From(n, across, tj);
                int w = To(n, across, ti) - i0 + 1, h = To(n, across, tj) - j0 + 1;
                var v = new Vector3[w * h];
                for (int j = 0; j < h; j++) Array.Copy(verts, (j0 + j) * n + i0, v, j * w, w);
                tiles[tj * across + ti] = new Tile { verts = v, tris = Grid(w, h, hole == null ? null : (i, j) => hole(i0 + i, j0 + j)) };
            }
        return tiles;
    }

    public static int[] Grid(int w, int h, Func<int, int, bool> hole = null)
    {
        int quads = (w - 1) * (h - 1);
        if (hole != null)
            for (int j = 0; j + 1 < h; j++)
                for (int i = 0; i + 1 < w; i++)
                    if (hole(i, j)) quads--;
        var tris = new int[quads * 6];
        int t = 0;
        for (int j = 0; j + 1 < h; j++)
            for (int i = 0; i + 1 < w; i++)
            {
                if (hole != null && hole(i, j)) continue;
                int a = j * w + i, b = a + 1, c = a + w, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        return tris;
    }
}
