// The fallen blocks of CliffStones as they are drawn at a cliff's foot (-cliff-feet, 597): Worn has every edge taken off and its corners rounded, for a great block near the eye; Rounded has the plain shape's own faces with their light bent toward the corners, so a small stone is no brick. What a foot meets stays the plain shape.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffBlocks
{
    public const float WornFrom = 1.1f, Inset = 0.19f, Taken = 0.075f, Bends = 0.9f, Same = 0.01f;

    public readonly Vector3[] at, ways;
    public readonly int[] tris;

    CliffBlocks(List<Vector3> at, List<Vector3> ways, List<int> tris) => (this.at, this.ways, this.tris) = (at.ToArray(), ways.ToArray(), tris.ToArray());

    static readonly CliffBlocks[] worn = System.Array.ConvertAll(CliffStones.Cut, rock => Of(rock, true)), rounded = System.Array.ConvertAll(CliffStones.Cut, rock => Of(rock, false));

    public static CliffBlocks Of(int shape, float size, bool near) => near && size >= WornFrom ? worn[shape] : rounded[shape];

    internal static Vector3 Middle(Vector3[] ring)
    {
        var middle = Vector3.zero;
        foreach (var p in ring) middle += p / ring.Length;
        return middle;
    }

    internal static Vector3 Inward(Vector3[] ring, int k)
    {
        Vector3 a = ring[k], along = (ring[(k + 1) % ring.Length] - a).normalized, toward = Middle(ring) - a;
        return toward - along * Vector3.Dot(toward, along);
    }

    static float Rim(Vector3[] ring)
    {
        float least = float.MaxValue;
        for (int k = 0; k < ring.Length; k++) least = Mathf.Min(least, Inward(ring, k).magnitude);
        return Inset * least;
    }

    internal static bool On(Vector3[] ring, Vector3 p) => System.Array.Exists(ring, q => (q - p).sqrMagnitude < Same);

    internal static Vector3 Corner(ConvexRock rock, Vector3 p)
    {
        var sum = Vector3.zero;
        for (int f = 0; f < rock.rings.Count; f++)
            if (On(rock.rings[f], p)) sum += rock.cuts[f].n.normalized;
        return sum.normalized;
    }

    static float Room(ConvexRock rock, Vector3 p)
    {
        float least = Taken;
        foreach (var ring in rock.rings)
            if (On(ring, p)) least = Mathf.Min(least, 0.7f * Rim(ring));
        return least;
    }

    internal static bool Outward(Vector3[] ring, Vector3 n)
    {
        var area = Vector3.zero;
        for (int k = 1; k + 1 < ring.Length; k++) area += Vector3.Cross(ring[k] - ring[0], ring[k + 1] - ring[0]);
        return Vector3.Dot(area, n) >= 0f;
    }

    static CliffBlocks Of(ConvexRock rock, bool worn)
    {
        var (at, ways, tris) = (new List<Vector3>(), new List<Vector3>(), new List<int>());
        for (int f = 0; f < rock.rings.Count; f++) Face(rock, f, worn, at, ways, tris);
        return new CliffBlocks(at, ways, tris);
    }

    static void Face(ConvexRock rock, int f, bool worn, List<Vector3> at, List<Vector3> ways, List<int> tris)
    {
        var ring = rock.rings[f];
        Vector3 n = rock.cuts[f].n.normalized, middle = Middle(ring);
        int first = at.Count, many = ring.Length;
        bool outward = Outward(ring, n);
        void Tri(int a, int b, int c) => tris.AddRange(outward ? new[] { first + a, first + b, first + c } : new[] { first + a, first + c, first + b });

        foreach (var p in ring)
        {
            at.Add(worn ? Vector3.Lerp(p, middle, Inset) : p);
            ways.Add(worn ? n : (n + Corner(rock, p) * Bends).normalized);
        }
        for (int k = 1; k + 1 < many; k++) Tri(0, k, k + 1);
        if (!worn) return;
        foreach (var p in ring)
        {
            var corner = Corner(rock, p);
            at.Add(p - corner * Room(rock, p));
            ways.Add(corner);
        }
        for (int k = 0; k < many; k++)
        {
            int next = (k + 1) % many;
            Tri(k, many + k, next);
            Tri(next, many + k, many + next);
        }
    }
}
