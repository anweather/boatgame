// The fallen blocks of CliffStones as they are drawn at a cliff's foot (-cliff-feet, 597): Worn has every edge taken off and its corners rounded, for a great block near the eye; Rounded has the plain shape's own faces with their light bent toward the corners, so a small stone is no brick. What a foot meets stays the plain shape.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffBlocks
{
    public const float WornFrom = 0.95f, Inset = 0.19f, Taken = 0.075f, Bends = 0.9f, Same = 0.01f;

    public readonly Vector3[] at, ways;
    public readonly int[] tris;

    CliffBlocks(List<Vector3> at, List<Vector3> ways, List<int> tris) => (this.at, this.ways, this.tris) = (at.ToArray(), ways.ToArray(), tris.ToArray());

    static readonly CliffBlocks[] worn = System.Array.ConvertAll(CliffStones.Cut, rock => Of(rock, true)), rounded = System.Array.ConvertAll(CliffStones.Cut, rock => Of(rock, false));

    public static CliffBlocks Of(int shape, float size, bool near) => near && size >= WornFrom ? worn[shape] : rounded[shape];

    static Vector3 Middle(Vector3[] ring)
    {
        var middle = Vector3.zero;
        foreach (var p in ring) middle += p / ring.Length;
        return middle;
    }

    static Vector3 Inward(Vector3[] ring, int k)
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

    static CliffBlocks Of(ConvexRock rock, bool worn)
    {
        var (at, ways, tris) = (new List<Vector3>(), new List<Vector3>(), new List<int>());

        Vector3 Corner(Vector3 p)
        {
            var sum = Vector3.zero;
            for (int f = 0; f < rock.rings.Count; f++)
                foreach (var q in rock.rings[f])
                    if ((q - p).sqrMagnitude < Same)
                    {
                        sum += rock.cuts[f].n.normalized;
                        break;
                    }
            return sum.normalized;
        }

        float Room(Vector3 p)
        {
            float least = Taken;
            foreach (var ring in rock.rings)
                foreach (var q in ring)
                    if ((q - p).sqrMagnitude < Same) least = Mathf.Min(least, 0.7f * Rim(ring));
            return least;
        }

        for (int f = 0; f < rock.rings.Count; f++)
        {
            var ring = rock.rings[f];
            var n = rock.cuts[f].n.normalized;
            var middle = Middle(ring);
            int first = at.Count, many = ring.Length;
            var area = Vector3.zero;
            for (int k = 1; k + 1 < many; k++) area += Vector3.Cross(ring[k] - ring[0], ring[k + 1] - ring[0]);
            bool outward = Vector3.Dot(area, n) >= 0f;
            void Tri(int a, int b, int c)
            {
                tris.Add(a);
                tris.Add(outward ? b : c);
                tris.Add(outward ? c : b);
            }

            for (int k = 0; k < many; k++)
            {
                at.Add(worn ? Vector3.Lerp(ring[k], middle, Inset) : ring[k]);
                ways.Add(worn ? n : (n + Corner(ring[k]) * Bends).normalized);
            }
            for (int k = 1; k + 1 < many; k++) Tri(first, first + k, first + k + 1);
            if (!worn) continue;
            foreach (var p in ring)
            {
                var corner = Corner(p);
                at.Add(p - corner * Room(p));
                ways.Add(corner);
            }
            for (int k = 0; k < many; k++)
            {
                int next = (k + 1) % many;
                Tri(first + k, first + many + k, first + next);
                Tri(first + next, first + many + k, first + many + next);
            }
        }
        return new CliffBlocks(at, ways, tris);
    }
}
