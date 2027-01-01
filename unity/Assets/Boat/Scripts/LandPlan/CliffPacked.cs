// A chunk of broken cliff as the graphics card takes it (#1660), packed on a worker so the main thread's share is one copy: its corners as they are, or with the planes of the edges near them where they wear (CliffEdges, 711), and its triangles in two bytes a corner.
using System;
using UnityEngine;

public readonly struct CliffPacked
{
    public const int MostCorners = 65535;

    public readonly CliffPiece.Corner[] corners;
    public readonly ushort[] tris;
    public readonly CliffWornCorner[] worn;

    public static CliffPacked Worn(CliffPiece.Part part, Func<CliffPiece.Corner, bool> wears = null)
    {
        if (part.corners.Length > MostCorners) throw new ArgumentException($"{part.corners.Length} corners in one chunk of broken cliff");
        var (corners, tris) = CliffEdges.Of(part.corners, part.tris, part.curtain, wears);
        return new CliffPacked(corners, tris);
    }

    CliffPacked(CliffWornCorner[] worn, ushort[] tris) => (corners, this.worn, this.tris) = (null, worn, tris);

    public CliffPacked(CliffPiece.Part part)
    {
        worn = null;
        if (part.corners.Length > MostCorners) throw new ArgumentException($"{part.corners.Length} corners in one chunk of broken cliff");
        corners = part.corners;
        tris = Short(part.tris);
    }

    public CliffPacked(CliffPiece.Corner[] corners, ushort[] tris) => (this.corners, this.tris, worn) = (corners, tris, null);

    public static ushort[] Short(int[] tris) => Array.ConvertAll(tris, t => (ushort)t);

    public Vector3[] Places => worn != null ? Array.ConvertAll(worn, c => c.at) : Array.ConvertAll(corners, c => c.at);

    public bool Empty => tris == null || tris.Length == 0;

    public int Bytes => Empty ? 0 : (worn != null ? worn.Length * CliffWornCorner.Bytes : corners.Length * CliffPiece.CornerBytes) + tris.Length * 2;
}
