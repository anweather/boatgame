using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The drifting ice round an eye as it is handed to the card (W05), made on a worker at a moment of the world's clock: the pieces IceDrift lays there, which of the nearest ride the swell (riders, a place each in the ride's texture), and every piece's shape, normals and looks as vertices in Parts parts, one a frame's upload; how far each is sunk from sight now and Every seconds on.
public sealed class IceDriftMake
{
    public const int Parts = 6, RideMost = 512;
    public const float RideWithin = 360f;

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct Vertex
    {
        public Vector3 at, normal;
        public Vector2 middle, look, sink, ride;
    }

    public static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 2),
    };

    public double world;
    public Vector2 at;
    public int seed, changes;
    public IceBreaks.Seen seen;
    public readonly List<IceDrift.Piece> pieces = new();
    public readonly List<int> riders = new();
    public readonly Vertex[][] vertices = new Vertex[Parts][];
    public readonly int[][] triangles = new int[Parts][];

    public static IceDriftMake Of(int seed, Vector2 at, double now, List<Vector3> land, IceBreaks.Seen seen, int changes)
    {
        var m = new IceDriftMake { world = now, at = at, seed = seed, seen = seen, changes = changes };
        IceDrift.Near(seed, at, now, IceDrift.BergReach, land, m.pieces, seen);
        var shape = new List<Vector3>();
        var tris = new List<int>();
        var normals = new List<Vector3>();
        var riderOf = m.RidersOf();
        var verts = new List<Vertex>[Parts];
        var index = new List<int>[Parts];
        for (int k = 0; k < Parts; k++) { verts[k] = new List<Vertex>(); index[k] = new List<int>(); }
        for (int i = 0; i < m.pieces.Count; i++)
        {
            var p = m.pieces[i];
            float laterX = IceDrift.XAt(p.u, now + IceDriftDrawn.Every);
            float later = IceDrift.ClearanceOf(seed, p, laterX, now + IceDriftDrawn.Every, land, seen.Dent(laterX));
            float sinkNow = 1f - IceDrift.Shown(p.clear), sinkLater = 1f - IceDrift.Shown(later);
            if (sinkNow >= 1f && sinkLater >= 1f) continue;
            shape.Clear();
            tris.Clear();
            IceShape.Shape(seed, p, shape, tris, World.Distance(at, new Vector2(p.x, p.z)) > IceShape.CoarseFrom(p.kind) + 0.5f * IceDriftDrawn.MoveBy);
            Normals(shape, tris, normals);
            float widest = 0.01f;
            foreach (var q in shape) widest = Mathf.Max(widest, new Vector2(q.x, q.z).magnitude);
            int part = i % Parts;
            var into = verts[part];
            int start = into.Count;
            var middle = new Vector3(p.x, 0f, p.z);
            float rider = riderOf.TryGetValue(i, out int r) ? r : -1f;
            var look = new Vector2(p.size, 2f * (int)p.kind + p.shade * 0.98f);
            var sink = new Vector2(sinkNow, sinkLater);
            for (int k = 0; k < shape.Count; k++)
            {
                var q = shape[k];
                into.Add(new Vertex
                {
                    at = middle + q,
                    normal = normals[k],
                    middle = new Vector2(p.x, p.z),
                    look = look,
                    sink = sink,
                    ride = new Vector2(rider, 1f - new Vector2(q.x, q.z).magnitude / widest),
                });
            }
            foreach (int t in tris) index[part].Add(start + t);
        }
        for (int k = 0; k < Parts; k++)
        {
            m.vertices[k] = verts[k].ToArray();
            m.triangles[k] = index[k].ToArray();
        }
        return m;
    }

    Dictionary<int, int> RidersOf()
    {
        var nearest = new List<(float d, int i)>();
        for (int i = 0; i < pieces.Count; i++)
        {
            float d = World.Distance(at, new Vector2(pieces[i].x, pieces[i].z));
            if (d < RideWithin + IceDriftDrawn.MoveBy + 50f) nearest.Add((d, i));
        }
        nearest.Sort((a, b) => a.d.CompareTo(b.d));
        var riderOf = new Dictionary<int, int>();
        for (int k = 0; k < nearest.Count && k < RideMost; k++) riderOf[nearest[k].i] = k;
        for (int k = 0; k < riderOf.Count; k++) riders.Add(0);
        foreach (var kv in riderOf) riders[kv.Value] = kv.Key;
        return riderOf;
    }

    static void Normals(List<Vector3> points, List<int> tris, List<Vector3> into)
    {
        into.Clear();
        for (int i = 0; i < points.Count; i++) into.Add(Vector3.zero);
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            int a = tris[t], b = tris[t + 1], c = tris[t + 2];
            var n = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            into[a] += n;
            into[b] += n;
            into[c] += n;
        }
        for (int i = 0; i < into.Count; i++) into[i] = into[i].normalized;
    }
}
