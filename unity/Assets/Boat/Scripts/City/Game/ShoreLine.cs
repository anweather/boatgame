using System.Collections.Generic;
using UnityEngine;

// The rope the village's people go ashore along (#1631), from the ship's bow to a stake driven in the new island's sand, as points of its line: down from the bow to the water, lying on it at the height of a swimmer's hands, up over the last of the beach to the stake. They come down her ladder, reach it where it is nearest and haul themselves along it (AboardAlive, Landfall). Worked out from where the ship lies, so every machine has the same; drawn by ShoreLineShown and by the kit bench.
public static class ShoreLine
{
    public const float StakeIn = 2.4f, StakeHigh = 0.85f, OnTheWater = 0.04f, FallsIn = 7f, RisesIn = 6f, Ahead = 4f, Thick = 0.022f, ComesBeside = 0.34f;
    public const int Parts = 44;
    public static readonly Vector3 AtTheBow = new(0f, ShipPlan.MainDeck + 1.1f, ShipPlan.Bow - 0.6f);

    public static Vector2 Joins(Vector2 bow, Vector2 shore, Vector2 foot)
    {
        var along = shore - bow;
        float far = along.magnitude;
        if (far < 1f) return shore;
        along /= far;
        float at = Mathf.Clamp(Vector2.Dot(foot - bow, along) + Ahead, FallsIn, Mathf.Max(FallsIn, far - RisesIn));
        return bow + along * at + new Vector2(along.y, -along.x) * ComesBeside;
    }

    public static Vector3[] Points(Vector3 bow, Vector2 shore, Vector2 inland, float sea, System.Func<Vector2, float> ground)
    {
        var from = new Vector2(bow.x, bow.z);
        var to = shore + inland * StakeIn;
        float far = (to - from).magnitude;
        var points = new Vector3[Parts + 1];
        for (int k = 0; k <= Parts; k++)
        {
            float u = (float)k / Parts, gone = u * far, left = far - gone;
            var p = Vector2.Lerp(from, to, u);
            float lies = Mathf.Max(sea + OnTheWater, ground(p) + 0.03f), falls = Mathf.Clamp01(1f - gone / FallsIn), rises = Mathf.Clamp01(1f - left / RisesIn);
            float y = Mathf.Lerp(lies, bow.y, falls * falls);
            points[k] = new Vector3(p.x, Mathf.Lerp(y, Mathf.Max(lies, ground(to) + StakeHigh), rises * rises), p.y);
        }
        return points;
    }

    public static void Tube(IReadOnlyList<Vector3> line, int sides, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
    {
        vertices.Clear();
        normals.Clear();
        triangles.Clear();
        for (int k = 0; k < line.Count; k++)
        {
            var way = (line[Mathf.Min(k + 1, line.Count - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;
            var side = Vector3.Cross(Vector3.up, way).normalized;
            var up = Vector3.Cross(way, side);
            for (int s = 0; s < sides; s++)
            {
                float a = 2f * Mathf.PI * s / sides;
                var n = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                vertices.Add(line[k] + n * Thick);
                normals.Add(n);
                if (k == 0) continue;
                int here = k * sides + s, next = k * sides + (s + 1) % sides;
                triangles.AddRange(new[] { here - sides, here, next, here - sides, next, next - sides });
            }
        }
    }
}
