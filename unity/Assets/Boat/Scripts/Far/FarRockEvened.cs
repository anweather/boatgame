// The far walls of a rock that weathers round (679, granite without columns): a wall is one or two far triangles high, each in the light of whichever mass its middle lies in, and so a round stack looked fluted. Here every corner of a wall takes the mean facing and the mean colour of the wall round it that looks its own way, over some metres, so the light runs round a stack as it does close by.
using System.Collections.Generic;
using UnityEngine;

public static class FarRockEvened
{
    struct Part
    {
        public Vector3 middle, way, colour;
        public float wide;
    }

    public static void Lay(ForestFar.Shape on, int[] tris, System.Func<int, bool> wall, int first, float within)
    {
        var parts = new List<Part>();
        var near = new Dictionary<(int, int), List<int>>();
        var own = new Vector3[on.verts.Length];
        for (int f = 0; f < tris.Length / 3; f++)
        {
            if (!wall(f)) continue;
            int a = tris[3 * f], b = tris[3 * f + 1], c = tris[3 * f + 2];
            var part = PartOf(on, a, b, c);
            var looks = part.way.normalized;
            own[a] += looks * Vector3.Angle(on.verts[b] - on.verts[a], on.verts[c] - on.verts[a]);
            own[b] += looks * Vector3.Angle(on.verts[c] - on.verts[b], on.verts[a] - on.verts[b]);
            own[c] += looks * Vector3.Angle(on.verts[a] - on.verts[c], on.verts[b] - on.verts[c]);
            var cell = Cell(part.middle, within);
            if (!near.TryGetValue(cell, out var here)) near[cell] = here = new List<int>();
            here.Add(parts.Count);
            parts.Add(part);
        }
        LowWork.For(first, on.verts.Length, k =>
        {
            if (own[k] != Vector3.zero) Even(on, k, own[k].normalized, parts, near, within);
        });
    }

    static Part PartOf(ForestFar.Shape on, int a, int b, int c)
    {
        var way = Vector3.Cross(on.verts[b] - on.verts[a], on.verts[c] - on.verts[a]);
        Color p = on.colors[a], q = on.colors[b], r = on.colors[c];
        return new Part { middle = (on.verts[a] + on.verts[b] + on.verts[c]) / 3f, way = way, wide = way.magnitude, colour = new Vector3(p.r + q.r + r.r, p.g + q.g + r.g, p.b + q.b + r.b) / 3f };
    }

    static (int x, int z) Cell(Vector3 p, float within) => (Mathf.FloorToInt(p.x / within), Mathf.FloorToInt(p.z / within));

    static void Even(ForestFar.Shape on, int k, Vector3 own, List<Part> parts, Dictionary<(int, int), List<int>> near, float within)
    {
        Vector3 at = on.verts[k], way = Vector3.zero, colour = Vector3.zero;
        var (x, z) = Cell(at, within);
        float all = 0f;
        for (int c = 0; c < 9; c++)
        {
            if (!near.TryGetValue((x + c % 3 - 1, z + c / 3 - 1), out var here)) continue;
            foreach (int o in here)
            {
                var part = parts[o];
                float dx = part.middle.x - at.x, dz = part.middle.z - at.z, off = (dx * dx + dz * dz) / (within * within), share = Vector3.Dot(part.way, own) * (1f - off);
                if (off >= 1f || share <= 0f) continue;
                way += part.way / part.wide * share;
                colour += part.colour * share;
                all += share;
            }
        }
        if (all <= 0f) return;
        on.normals[k] = way.normalized;
        on.colors[k] = new Color(colour.x / all, colour.y / all, colour.z / all, on.colors[k].a);
    }
}
