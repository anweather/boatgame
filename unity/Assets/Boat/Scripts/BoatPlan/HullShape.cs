using System.Collections.Generic;
using UnityEngine;

// A hull's mesh from its design (BoatDesign): sections across the hull at stations along it, lofted
// into a closed shell with a deck over the gunwales and caps at the ends, and a keel fin under it if it
// has one. The same mesh floats the boat (Hull) and, faceted, draws it; a coarser one (Collider) is its
// shape for knocking into things. Local axes: +z forward, +y up, the gunwale's middle at y = 0, the hull
// hanging below.
public static class HullShape
{
    public static Mesh Build(BoatDesign d) => Build(d, HullPlan.Stations, HullPlan.HalfSection);

    public static (int[] port, int[] starboard) Gunwale() => HullPlan.Gunwale();

    public static Mesh Collider(BoatDesign d) => Build(d, 8, 3);

    static Mesh Build(BoatDesign d, int stations, int halfSection)
    {
        var (verts, tris) = HullPlan.Shell(d, stations, halfSection);
        var mesh = new Mesh { name = d.name + " hull" };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        return mesh;
    }

    public static Mesh Look(BoatDesign d)
    {
        var hull = Build(d);
        if (d.awash) return d.carved ? Smooth(hull) : Faceted(hull);
        float wall = Wall(d);
        var inner = Build(Inset(d, wall));
        var (port, starboard) = Gunwale();
        var verts = new List<Vector3>(hull.vertices);
        var tris = new List<int>();
        Open(hull.triangles, port, starboard, 0, false, tris);
        int o = verts.Count;
        verts.AddRange(inner.vertices);
        Open(inner.triangles, port, starboard, o, true, tris);
        foreach (var side in new[] { port, starboard })
            for (int s = 0; s + 1 < side.Length; s++)
            {
                int r = verts.Count;
                verts.Add(verts[side[s]]); verts.Add(verts[side[s + 1]]);
                verts.Add(verts[o + side[s + 1]]); verts.Add(verts[o + side[s]]);
                var n = Vector3.Cross(verts[r + 1] - verts[r], verts[r + 2] - verts[r]);
                if (n.y < 0f) tris.AddRange(new[] { r, r + 1, r + 2, r, r + 2, r + 3 });
                else tris.AddRange(new[] { r, r + 2, r + 1, r, r + 3, r + 2 });
            }
        var m = new Mesh { name = d.name + " hull look" };
        m.SetVertices(verts);
        m.SetTriangles(tris, 0);
        return d.carved ? Smooth(m) : Faceted(m);
    }

    static float Wall(BoatDesign d) => d.carved ? Mathf.Max(0.035f, d.beam * 0.05f) : 0.025f;

    static BoatDesign Inset(BoatDesign d, float wall)
    {
        var i = JsonUtility.FromJson<BoatDesign>(JsonUtility.ToJson(d));
        i.beam = d.beam - 2f * wall;
        i.depth = d.depth - wall;
        i.keelDepth = 0f;
        return i;
    }

    static void Open(int[] t, int[] port, int[] starboard, int offset, bool inward, List<int> into)
    {
        var rim = new HashSet<int>(port);
        rim.UnionWith(starboard);
        for (int i = 0; i < t.Length; i += 3)
        {
            if (rim.Contains(t[i]) && rim.Contains(t[i + 1]) && rim.Contains(t[i + 2])) continue;
            into.Add(t[i] + offset);
            into.Add(t[inward ? i + 2 : i + 1] + offset);
            into.Add(t[inward ? i + 1 : i + 2] + offset);
        }
    }

    public static Mesh Smooth(Mesh hull)
    {
        var v = hull.vertices;
        var uv = new Vector2[v.Length];
        for (int i = 0; i < v.Length; i++) uv[i] = PlankUv(v[i]);
        hull.uv = uv;
        hull.RecalculateNormals();
        hull.RecalculateBounds();
        return hull;
    }

    static Vector2 PlankUv(Vector3 p) => new(p.z / 2f, (Mathf.Abs(p.x) - p.y) / 1.2f);

    public static Mesh Lid(BoatDesign d)
    {
        var hull = Build(d);
        var v = hull.vertices;
        var (port, starboard) = Gunwale();
        var verts = new List<Vector3>();
        var tris = new List<int>();
        for (int s = 0; s < port.Length; s++)
        {
            verts.Add(v[port[s]]);
            verts.Add(v[starboard[s]]);
        }
        for (int s = 0; s + 1 < port.Length; s++)
        {
            int a = s * 2, b = a + 1, c = a + 3, e = a + 2;
            tris.AddRange(new[] { a, c, b, a, e, c });
        }
        var lid = new Mesh { name = d.name + " lid" };
        lid.SetVertices(verts);
        lid.SetTriangles(tris, 0);
        lid.RecalculateBounds();
        return lid;
    }

    public static Mesh Faceted(Mesh hull)
    {
        var v = hull.vertices;
        var t = hull.triangles;
        var fv = new Vector3[t.Length];
        var ft = new int[t.Length];
        for (int i = 0; i < t.Length; i++)
        {
            fv[i] = v[t[i]];
            ft[i] = i;
        }
        var uv = new Vector2[fv.Length];
        for (int i = 0; i < fv.Length; i++) uv[i] = PlankUv(fv[i]);
        var m = new Mesh { name = hull.name + " (faceted)" };
        m.vertices = fv;
        m.uv = uv;
        m.triangles = ft;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    public static float HalfWidth(BoatDesign d, float z) => HullPlan.HalfWidth(d, z);
}
