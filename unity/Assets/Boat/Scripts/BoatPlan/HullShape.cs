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

    /// <summary>A coarse hull for the collider: PhysX's convex shapes take at most 255 faces.</summary>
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

    /// <summary>The hull's look: Build's shape open at the top (the deck is only there to close the shell for
    /// the water model), with a wall as thick as the wood: a second, smaller hull inside it facing in, and a
    /// rim across the top between them. Planked hulls are faceted (each plank a flat); a carved one (a
    /// dugout) is smooth. A raft keeps its deck: it's a deck of logs.</summary>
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
        // The rim: the top of the wall, its own corners so its edges stay sharp.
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

    // How thick the hull's wood is (m): a dugout's carved wall, or a plank.
    static float Wall(BoatDesign d) => d.carved ? Mathf.Max(0.035f, d.beam * 0.05f) : 0.025f;

    // The inside of the wall: the same hull, narrower and shallower by the wall, with no keel.
    static BoatDesign Inset(BoatDesign d, float wall)
    {
        var i = JsonUtility.FromJson<BoatDesign>(JsonUtility.ToJson(d));
        i.beam = d.beam - 2f * wall;
        i.depth = d.depth - wall;
        i.keelDepth = 0f;
        return i;
    }

    // A shell's triangles without its deck (the ones wholly on the gunwale), moved by offset, turned to face in if asked.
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

    /// <summary>The same shape with soft normals: a carved hull, smooth all round.</summary>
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

    // Planks run along the hull: u along it, v round the girth from the keel (a texture every 2 m along,
    // every 1.2 m round).
    static Vector2 PlankUv(Vector3 p) => new(p.z / 2f, (Mathf.Abs(p.x) - p.y) / 1.2f);

    /// <summary>The lid over an open hull, across the gunwales: never drawn, it keeps the sea from showing
    /// inside the boat (HullMask.shader).</summary>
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

    /// <summary>The same shape, each face with its own corners, for a faceted look.</summary>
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
