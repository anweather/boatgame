using System.Collections.Generic;
using UnityEngine;

// What is solid of a place drawn in many looks, as bare corners and triangles a square of it (582): laid down before anything is painted (DepthFirst), so that a wall behind a wall is not worked out only to be painted over. The very corners of what is painted later, each place once; the triangles in the order they came, facing the way they faced. Plain, made on a worker.
public sealed class SolidSquares
{
    public const float Wide = 24f;

    public sealed class Square
    {
        public readonly List<Vector3> at = new();
        public readonly List<int> tris = new();
        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        internal readonly Dictionary<(float, float, float), int> known = new();

        public float Away(Vector3 eye) => (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;

        internal void Corner(Vector3 p)
        {
            var key = (p.x, p.y, p.z);
            if (!known.TryGetValue(key, out int k))
            {
                known[key] = k = at.Count;
                at.Add(p);
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
            tris.Add(k);
        }
    }

    public readonly List<Square> squares = new();

    public SolidSquares(IEnumerable<(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)> meshes, float wide = Wide)
    {
        var found = new Dictionary<(int, int), Square>();
        foreach (var (at, tris) in meshes)
            for (int t = 0; t + 2 < tris.Count; t += 3)
            {
                Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
                var key = (Mathf.FloorToInt((a.x + b.x + c.x) / (3f * wide)), Mathf.FloorToInt((a.z + b.z + c.z) / (3f * wide)));
                if (!found.TryGetValue(key, out var square)) squares.Add(found[key] = square = new Square());
                square.Corner(a);
                square.Corner(b);
                square.Corner(c);
            }
        foreach (var square in squares) square.known.Clear();
    }
}
