using System.Collections.Generic;
using UnityEngine;

// A body made of rings (K44): tubes lofted from ring to ring, each ring a middle, a half breadth and a half height square to the tube, so a neck, a trunk, a tail or a leg is a row of numbers. The same rows give the same count of points in the same order in every pose, so a mesh keeps its triangles and only its points move.
public sealed class LoftedBody
{
    public struct Ring
    {
        public Vector3 at;
        public float wide, high;

        public Ring(Vector3 at, float wide, float high)
        {
            this.at = at;
            this.wide = wide;
            this.high = high;
        }
    }

    public readonly List<Vector3> points = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<int> tris = new();

    public void Clear()
    {
        points.Clear();
        normals.Clear();
        colours.Clear();
        tris.Clear();
    }

    public void Tube(IList<Ring> rings, int sides, System.Func<float, Vector3, Color> colour)
    {
        int first = points.Count;
        for (int k = 0; k < rings.Count; k++)
        {
            var along = rings[Mathf.Min(k + 1, rings.Count - 1)].at - rings[Mathf.Max(k - 1, 0)].at;
            along = along.sqrMagnitude > 1e-10f ? along.normalized : Vector3.forward;
            var right = (Mathf.Abs(along.x) > 0.97f ? Vector3.forward - along * along.z : Vector3.right - along * along.x).normalized;
            var up = Vector3.Cross(along, right);
            for (int s = 0; s < sides; s++)
            {
                float a = s * Mathf.PI * 2f / sides, x = Mathf.Cos(a), y = Mathf.Sin(a);
                points.Add(rings[k].at + right * (x * rings[k].wide) + up * (y * rings[k].high));
                var normal = (right * (x / Mathf.Max(rings[k].wide, 1e-3f)) + up * (y / Mathf.Max(rings[k].high, 1e-3f))).normalized;
                normals.Add(normal);
                colours.Add(colour(k / (float)(rings.Count - 1), normal));
            }
        }
        for (int k = 0; k + 1 < rings.Count; k++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + k * sides + s, b = first + k * sides + (s + 1) % sides, c = a + sides, d = b + sides;
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        for (int end = 0; end < 2; end++)
        {
            int ring = first + (end == 0 ? 0 : rings.Count - 1) * sides;
            for (int s = 1; s + 1 < sides; s++)
            {
                if (end == 0) tris.AddRange(new[] { ring, ring + s, ring + s + 1 });
                else tris.AddRange(new[] { ring, ring + s + 1, ring + s });
            }
        }
    }

    public static Vector3 Knee(Vector3 hip, Vector3 foot, float thigh, float shin, Vector3 bend)
    {
        var to = foot - hip;
        float d = Mathf.Clamp(to.magnitude, Mathf.Abs(thigh - shin) + 0.001f, thigh + shin - 0.001f);
        var way = to.normalized;
        float along = (thigh * thigh - shin * shin + d * d) / (2f * d), out_ = Mathf.Sqrt(Mathf.Max(0f, thigh * thigh - along * along));
        var side = (bend - way * Vector3.Dot(bend, way)).normalized;
        return hip + way * along + side * out_;
    }
}
