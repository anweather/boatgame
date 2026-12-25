// A chunk of broken cliff as the graphics card takes it (#1660), packed on a worker so the main thread's share is one copy: its corners as they are and its triangles in two bytes a corner.
using System;

public readonly struct CliffPacked
{
    public const int MostCorners = 65535;

    public readonly CliffPiece.Corner[] corners;
    public readonly ushort[] tris;

    public CliffPacked(CliffPiece.Part part)
    {
        if (part.corners.Length > MostCorners) throw new ArgumentException($"{part.corners.Length} corners in one chunk of broken cliff");
        corners = part.corners;
        tris = Short(part.tris);
    }

    public CliffPacked(CliffPiece.Corner[] corners, ushort[] tris) => (this.corners, this.tris) = (corners, tris);

    public static ushort[] Short(int[] tris) => Array.ConvertAll(tris, t => (ushort)t);

    public bool Empty => tris == null || tris.Length == 0;

    public int Bytes => Empty ? 0 : corners.Length * CliffPiece.CornerBytes + tris.Length * 2;
}
