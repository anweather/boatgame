// The blocks of a heap as they are drawn (brief 712, -real-heaps): each face knows how far from its edge a place on it lies, so that the paint can rub the edge round (HeapBlock.hlsl), and the light at a corner comes from all its faces. A great block near the eye has its edges truly taken off, a little where it broke lately and more where it is old; a middling one keeps its outline; from farther off it is the plain shape. What a foot meets stays the plain shape. What lies deep in the heap is left out.
using System.Collections.Generic;
using UnityEngine;

public sealed class HeapShapes
{
    public const float TakenFrom = HeapBlocks.GreatFrom, ToldFrom = 0.4f, EdgeMost = 1f;
    const float InsetOld = 0.16f, InsetFresh = 0.07f, TakenOld = 0.055f, TakenFresh = 0.022f, InTheHeap = -0.6f, Plain = 9f;

    public readonly Vector3[] at, ways;
    public readonly float[] inward;
    public readonly int[] tris;

    HeapShapes(List<Vector3> at, List<Vector3> ways, List<float> inward, List<int> tris) => (this.at, this.ways, this.inward, this.tris) = (at.ToArray(), ways.ToArray(), inward.ToArray(), tris.ToArray());

    static readonly HeapShapes[] plain = All(0f, 0f), told = All(-1f, 0f), old = All(InsetOld, TakenOld), fresh = All(InsetFresh, TakenFresh);

    static HeapShapes[] All(float inset, float taken) => System.Array.ConvertAll(CliffStones.Cut, rock => Of(rock, inset, taken));

    public static HeapShapes Of(in CliffStone stone, bool near) => (!near || stone.size < ToldFrom ? plain : stone.size < TakenFrom ? told : stone.fresh ? fresh : old)[stone.shape];

    static HeapShapes Of(ConvexRock rock, float inset, float taken)
    {
        List<Vector3> at = new(), ways = new();
        List<float> inward = new();
        List<int> tris = new();
        for (int f = 0; f < rock.rings.Count; f++) Face(rock, f, inset, taken, at, ways, inward, tris);
        return new HeapShapes(at, ways, inward, tris);
    }

    static float Least(Vector3[] ring)
    {
        float least = float.MaxValue;
        for (int k = 0; k < ring.Length; k++) least = Mathf.Min(least, CliffBlocks.Inward(ring, k).magnitude);
        return least;
    }

    static float Room(ConvexRock rock, Vector3 p, float inset, float taken)
    {
        if (taken <= 0f) return 0f;
        foreach (var ring in rock.rings)
            if (CliffBlocks.On(ring, p)) taken = Mathf.Min(taken, 0.7f * inset * Least(ring));
        return taken;
    }

    static void Face(ConvexRock rock, int f, float inset, float taken, List<Vector3> at, List<Vector3> ways, List<float> inward, List<int> tris)
    {
        var ring = rock.rings[f];
        Vector3 n = rock.cuts[f].n.normalized, middle = CliffBlocks.Middle(ring);
        int first = at.Count, many = ring.Length;
        bool outward = CliffBlocks.Outward(ring, n);
        float least = Least(ring), deepest = InTheHeap * CliffStones.HalfHigh(rock);
        void Tri(int a, int b, int c)
        {
            if (Mathf.Max(at[first + a].y, Mathf.Max(at[first + b].y, at[first + c].y)) < deepest) return;
            tris.AddRange(outward ? new[] { first + a, first + b, first + c } : new[] { first + a, first + c, first + b });
        }
        void Add(Vector3 p, Vector3 way, float deep)
        {
            at.Add(p);
            ways.Add(way);
            inward.Add(deep);
        }

        foreach (var p in ring)
        {
            var corner = CliffBlocks.Corner(rock, p);
            Add(p - corner * Room(rock, p, inset, taken), corner, inset == 0f ? Plain : 0f);
        }
        if (inset <= 0f)
        {
            if (inset == 0f)
            {
                for (int k = 1; k + 1 < many; k++) Tri(0, k, k + 1);
                return;
            }
            Add(middle, n, least);
            for (int k = 0; k < many; k++) Tri(many, k, (k + 1) % many);
            return;
        }
        foreach (var p in ring) Add(Vector3.Lerp(p, middle, inset), n, inset * least);
        for (int k = 1; k + 1 < many; k++) Tri(many, many + k, many + k + 1);
        for (int k = 0; k < many; k++)
        {
            int next = (k + 1) % many;
            Tri(k, next, many + k);
            Tri(next, many + next, many + k);
        }
    }
}
