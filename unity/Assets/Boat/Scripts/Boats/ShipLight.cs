using System.Collections.Generic;
using UnityEngine;

// The ship made as a home as she is drawn from further off (ShipMade): each of her skins with the pieces too small to see at that distance left out and the rest drawn with as few triangles as keep its shape within a pixel or so (KitCollapse, the kit's step that makes the towns light), their paint laid by the metre and their facing smoothed again over what is nearly flat.
public static class ShipLight
{
    public const float From = 40f, Back = 5f, Lines = 1440f, Fov = 60f, TolerancePixels = 1f, LeastPixels = 3.5f, Weld = 2000f, SmoothWithin = 0.8f, PaintMetres = 2f;

    public static float Pixel => From * 2f * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) / Lines;

    public static KitMesh.Skin Of(KitMesh.Skin k) => Of(k, Pixel * TolerancePixels, Pixel * LeastPixels);

    public static KitMesh.Skin Of(KitMesh.Skin k, float tolerance, float least)
    {
        var corner = Welded(k, out var points);
        var light = new KitMesh.Skin(k.look, k.part, k.cell);
        foreach (var list in Pieces(k, corner, points.Count))
        {
            var (net, triangles, size) = Own(list, points);
            if (size < least) continue;
            var kept = triangles.Count > 6 ? KitCollapse.Of(net, triangles, new int[triangles.Count / 3], tolerance).triangles : triangles;
            Lay(light, net, kept);
        }
        return light;
    }

    static int[] Welded(KitMesh.Skin k, out List<Vector3> points)
    {
        points = new List<Vector3>();
        var at = new Dictionary<(int, int, int), int>();
        var corner = new int[k.vertices.Count];
        for (int i = 0; i < corner.Length; i++)
        {
            var p = k.vertices[i];
            var key = (Mathf.RoundToInt(p.x * Weld), Mathf.RoundToInt(p.y * Weld), Mathf.RoundToInt(p.z * Weld));
            if (at.TryGetValue(key, out corner[i])) continue;
            at[key] = corner[i] = points.Count;
            points.Add(p);
        }
        return corner;
    }

    static IEnumerable<List<int>> Pieces(KitMesh.Skin k, int[] corner, int points)
    {
        var piece = new int[points];
        for (int i = 0; i < piece.Length; i++) piece[i] = i;
        int Root(int i)
        {
            while (piece[i] != i) i = piece[i] = piece[piece[i]];
            return i;
        }
        for (int t = 0; t < k.triangles.Count; t += 3)
        {
            int a = Root(corner[k.triangles[t]]);
            piece[Root(corner[k.triangles[t + 1]])] = a;
            piece[Root(corner[k.triangles[t + 2]])] = a;
        }
        var faces = new Dictionary<int, List<int>>();
        for (int t = 0; t < k.triangles.Count; t += 3)
        {
            int a = corner[k.triangles[t]], b = corner[k.triangles[t + 1]], c = corner[k.triangles[t + 2]];
            if (a == b || b == c || a == c) continue;
            int r = Root(a);
            if (!faces.TryGetValue(r, out var list)) faces[r] = list = new List<int>();
            list.Add(a);
            list.Add(b);
            list.Add(c);
        }
        return faces.Values;
    }

    static (Vector3[] net, List<int> triangles, float size) Own(List<int> piece, List<Vector3> points)
    {
        var own = new Dictionary<int, int>();
        var here = new List<Vector3>();
        var triangles = new List<int>(piece.Count);
        Vector3 lo = points[piece[0]], hi = lo;
        foreach (int v in piece)
        {
            if (!own.TryGetValue(v, out int o))
            {
                own[v] = o = here.Count;
                here.Add(points[v]);
                lo = Vector3.Min(lo, points[v]);
                hi = Vector3.Max(hi, points[v]);
            }
            triangles.Add(o);
        }
        return (here.ToArray(), triangles, (hi - lo).magnitude);
    }

    static void Lay(KitMesh.Skin into, Vector3[] points, List<int> triangles)
    {
        var round = new List<Vector3>[points.Length];
        var normals = new Vector3[triangles.Count / 3];
        for (int f = 0; f < normals.Length; f++)
        {
            Vector3 a = points[triangles[3 * f]], n = Vector3.Cross(points[triangles[3 * f + 1]] - a, points[triangles[3 * f + 2]] - a);
            normals[f] = n;
            for (int c = 0; c < 3; c++) (round[triangles[3 * f + c]] ??= new List<Vector3>()).Add(n);
        }
        for (int f = 0; f < normals.Length; f++)
        {
            var flat = normals[f].normalized;
            if (flat == Vector3.zero) continue;
            for (int c = 0; c < 3; c++)
            {
                int v = triangles[3 * f + c];
                var sum = Vector3.zero;
                foreach (var n in round[v])
                    if (Vector3.Dot(n.normalized, flat) > SmoothWithin) sum += n;
                var p = points[v];
                float x = Mathf.Abs(flat.x), y = Mathf.Abs(flat.y), z = Mathf.Abs(flat.z);
                into.triangles.Add(into.vertices.Count);
                into.vertices.Add(p);
                into.normals.Add(sum.sqrMagnitude > 0f ? sum.normalized : flat);
                into.uvs.Add((y >= x && y >= z ? new Vector2(p.z, p.x) : x >= z ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / PaintMetres);
            }
        }
    }
}
