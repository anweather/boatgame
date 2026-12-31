// What a foot, a hull and a thrown thing meet on an island's broken cliffs (#1660): a chunk's skin as points and triangles alone, its flat faces merged, with its stones: at 2 m, everywhere, the big stones are in the skin; at 1 m, near, each stone over CliffStones.Solid is a convex solid of its own, so nothing catches on the inside of one.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffSolid
{
    public CliffKey key;
    public Vector3[] at;
    public int[] tris;
    public Vector3 lo, hi;
    public List<CliffStone> stones;

    public bool Empty => tris.Length == 0;

    public static CliffSolid Made(BrokenCliffs of, CliffKey key)
    {
        var (at, tris, _) = CliffPiece.Skin(of, key, out _);
        return Of(of, key, at, tris);
    }

    public static CliffSolid Of(BrokenCliffs of, CliffKey key, Vector3[] at, int[] tris)
    {
        var solid = new CliffSolid { key = key, at = at, tris = tris, stones = CliffPiece.StonesOf(of, key) };
        if (key.level <= CliffKey.Feet && solid.stones.Count > 0)
        {
            var points = new List<Vector3>(at);
            var all = new List<int>(tris);
            foreach (var s in solid.stones) Lay(s, points, all);
            solid.at = points.ToArray();
            solid.tris = all.ToArray();
            solid.stones.Clear();
        }
        else if (of.stoned)
        {
            var points = new List<Vector3>(at);
            var all = new List<int>(tris);
            foreach (var s in solid.stones)
                if (s.size < HeapBlocks.GreatFrom) Lay(s, points, all);
            (solid.at, solid.tris) = (points.ToArray(), all.ToArray());
            solid.stones.RemoveAll(s => s.size < HeapBlocks.GreatFrom);
        }
        solid.lo = Vector3.one * float.MaxValue;
        solid.hi = Vector3.one * float.MinValue;
        foreach (var p in solid.at)
        {
            solid.lo = Vector3.Min(solid.lo, p);
            solid.hi = Vector3.Max(solid.hi, p);
        }
        return solid;
    }

    public static void Lay(CliffStone stone, List<Vector3> at, List<int> tris)
    {
        var (points, faces) = Shape(stone.shape);
        int first = at.Count;
        foreach (var p in points) at.Add(stone.Place(p));
        foreach (int f in faces) tris.Add(first + f);
    }

    static readonly (Vector3[] at, int[] tris)[] shapes = System.Array.ConvertAll(CliffStones.Cut, Cut);

    public static int Shapes => shapes.Length;

    public static (Vector3[] at, int[] tris) Shape(int shape) => shapes[shape];

    static (Vector3[], int[]) Cut(ConvexRock rock)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        for (int f = 0; f < rock.rings.Count; f++)
        {
            var ring = rock.rings[f];
            int first = at.Count;
            at.AddRange(ring);
            for (int k = 1; k + 1 < ring.Length; k++)
            {
                bool outward = Vector3.Dot(Vector3.Cross(ring[k] - ring[0], ring[k + 1] - ring[0]), rock.cuts[f].n) >= 0f;
                tris.Add(first);
                tris.Add(first + (outward ? k : k + 1));
                tris.Add(first + (outward ? k + 1 : k));
            }
        }
        return (at.ToArray(), tris.ToArray());
    }
}
