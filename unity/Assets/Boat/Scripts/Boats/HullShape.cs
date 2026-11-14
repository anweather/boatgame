using System.Collections.Generic;
using UnityEngine;

// A hull's mesh from its design (BoatDesign): sections across the hull at stations along it, lofted
// into a closed shell with a deck over the gunwales and caps at the ends, and a keel fin under it if it
// has one. The same mesh floats the boat (Hull) and, faceted, draws it; a coarser one (Collider) is its
// shape for knocking into things. Local axes: +z forward, +y up, the gunwale's middle at y = 0, the hull
// hanging below.
public static class HullShape
{
    const int Stations = 18, HalfSection = 6;

    /// <summary>The hull for the water and for drawing: fine enough that each face's push acts near where it should.</summary>
    public static Mesh Build(BoatDesign d) => Build(d, Stations, HalfSection);

    /// <summary>The gunwale's corners in Build's mesh, stern to bow: the port side and the starboard side.
    /// Water comes over the side where these dip under the sea (Bilge).</summary>
    public static (int[] port, int[] starboard) Gunwale()
    {
        int ring = HalfSection * 2 + 1;
        var port = new int[Stations + 1];
        var starboard = new int[Stations + 1];
        for (int s = 0; s <= Stations; s++)
        {
            port[s] = s * ring;
            starboard[s] = s * ring + ring - 1;
        }
        return (port, starboard);
    }

    /// <summary>A coarse hull for the collider: PhysX's convex shapes take at most 255 faces.</summary>
    public static Mesh Collider(BoatDesign d) => Build(d, 8, 3);

    static Mesh Build(BoatDesign d, int stations, int halfSection)
    {
        var verts = new List<Vector3>();
        var tris = new List<int>();
        int ring = halfSection * 2 + 1;

        for (int s = 0; s <= stations; s++)
        {
            float u = s / (float)stations * 2f - 1f; // -1 stern .. 1 bow
            float z = u * d.length * 0.5f;
            float width = d.beam * 0.5f * Width(u, d.endSharpness);
            float rocker = d.endSharpness > 0f ? 0.35f : 0f;
            float draft = d.depth * (1f - rocker * u * u);
            float top = d.sheer * u * u;
            // Port gunwale, down round the bottom, up to the starboard gunwale.
            for (int j = 0; j < ring; j++)
            {
                float theta = j / (float)(ring - 1) * Mathf.PI; // 0 port .. pi starboard
                float c = Mathf.Cos(theta), sn = Mathf.Sin(theta);
                float e = 2f / d.sectionSquareness;
                float x = -Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), e) * Mathf.Max(width, 0.01f);
                float y = top - Mathf.Pow(Mathf.Abs(sn), e) * draft;
                verts.Add(new Vector3(x, y, z));
            }
        }

        // The shell: quads between neighbouring sections, facing out.
        for (int s = 0; s < stations; s++)
            for (int j = 0; j + 1 < ring; j++)
            {
                int a = s * ring + j, b = a + 1, c = a + ring, e = c + 1;
                Quad(tris, a, c, e, b);
            }
        // The deck across the gunwales.
        for (int s = 0; s < stations; s++)
        {
            int port = s * ring, star = s * ring + ring - 1;
            Quad(tris, port, star, star + ring, port + ring);
        }
        // Caps at the stern and the bow (a point for a sharp hull, a flat end for a raft).
        Cap(verts, tris, 0, ring, facingForward: false);
        Cap(verts, tris, stations * ring, ring, facingForward: true);

        if (d.keelDepth > 0.01f) Keel(verts, tris, d, stations);

        // The faces above are laid facing in; turn each round so it faces out (Unity's front face, and
        // Hull's normal, cross(b - a, c - a), point out of the hull).
        for (int i = 0; i < tris.Count; i += 3) (tris[i + 1], tris[i + 2]) = (tris[i + 2], tris[i + 1]);

        var mesh = new Mesh { name = d.name + " hull" };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        return mesh;
    }

    /// <summary>The hull's look: Build's shape open at the top (the deck is only there to close the shell for
    /// the water model), drawn inside and out, each face with its own corners for a faceted look. A raft
    /// keeps its deck: it's a deck of logs.</summary>
    public static Mesh Look(BoatDesign d)
    {
        var hull = Build(d);
        if (d.awash) return Faceted(hull);
        var (port, starboard) = Gunwale();
        var rim = new HashSet<int>(port);
        rim.UnionWith(starboard);
        var t = hull.triangles;
        var open = new List<int>();
        for (int i = 0; i < t.Length; i += 3)
        {
            if (rim.Contains(t[i]) && rim.Contains(t[i + 1]) && rim.Contains(t[i + 2])) continue; // the deck
            open.Add(t[i]); open.Add(t[i + 1]); open.Add(t[i + 2]);
        }
        int outside = open.Count;
        for (int i = 0; i < outside; i += 3) { open.Add(open[i]); open.Add(open[i + 2]); open.Add(open[i + 1]); } // the inside
        hull.SetTriangles(open, 0);
        return Faceted(hull);
    }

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
        var m = new Mesh { name = hull.name + " (faceted)" };
        m.vertices = fv;
        m.triangles = ft;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    /// <summary>Half the hull's width at the gunwale, at a place along it (m, local z).</summary>
    public static float HalfWidth(BoatDesign d, float z) => d.beam * 0.5f * Width(Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f), d.endSharpness);

    // The hull's width along it (1 amidships), u from -1 at the stern to 1 at the bow.
    static float Width(float u, float sharpness)
    {
        if (sharpness <= 0f) return 1f;
        float a = 1f - Mathf.Pow(Mathf.Abs(u), 2.2f);
        return Mathf.Pow(Mathf.Max(a, 0f), sharpness * 0.6f);
    }

    // Two triangles over a quad a b c d (wound facing in; Build turns them round).
    static void Quad(List<int> tris, int a, int b, int c, int d)
    {
        tris.Add(a); tris.Add(b); tris.Add(c);
        tris.Add(a); tris.Add(c); tris.Add(d);
    }

    static void Cap(List<Vector3> verts, List<int> tris, int start, int ring, bool facingForward)
    {
        var centre = Vector3.zero;
        for (int j = 0; j < ring; j++) centre += verts[start + j];
        centre /= ring;
        int c = verts.Count;
        verts.Add(centre);
        for (int j = 0; j < ring; j++)
        {
            int a = start + j, b = start + (j + 1) % ring;
            if (facingForward)
            {
                tris.Add(c); tris.Add(b); tris.Add(a);
            }
            else
            {
                tris.Add(c); tris.Add(a); tris.Add(b);
            }
        }
    }

    // A thin fin under the centreline: the keel. Side-on to the water it resists sliding sideways. It's laid
    // in short segments like the hull: each face's push acts at its middle (Kerner's model), which is right
    // for the force but only roughly right for the turn it gives, and the error grows with the face. Laid as
    // two long triangles a side, the sides' errors added up into a turn the boat couldn't steer out of.
    static void Keel(List<Vector3> verts, List<int> tris, BoatDesign d, int segments)
    {
        float half = d.length * 0.5f * d.keelLength, w = Mathf.Max(0.04f, d.beam * 0.025f);
        float top = -d.depth * 0.9f, bottom = -d.depth - d.keelDepth;
        int o = verts.Count;
        var middles = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float u = i / (float)segments * 2f - 1f;
            // Raked ends: the keel is shallower toward the bow and stern.
            float rake = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - Mathf.Abs(u)) / 0.3f));
            float low = Mathf.Lerp(top - 0.02f, bottom, rake);
            float z = u * half;
            verts.Add(new Vector3(-w, top, z)); // top, port
            verts.Add(new Vector3(w, top, z));  // top, starboard
            verts.Add(new Vector3(w, low, z));  // bottom, starboard
            verts.Add(new Vector3(-w, low, z)); // bottom, port
            middles[i] = new Vector3(0f, (top + low) * 0.5f, z);
        }
        for (int i = 0; i < segments; i++)
        {
            int a = o + i * 4, b = a + 4;
            var inside = (middles[i] + middles[i + 1]) * 0.5f;
            Facing(verts, tris, inside, a, a + 1, b + 1, b);         // top
            Facing(verts, tris, inside, a + 1, a + 2, b + 2, b + 1); // starboard
            Facing(verts, tris, inside, a + 2, a + 3, b + 3, b + 2); // bottom
            Facing(verts, tris, inside, a + 3, a, b, b + 3);         // port
        }
        var sternInside = (middles[0] + middles[1]) * 0.5f;
        var bowInside = (middles[segments] + middles[segments - 1]) * 0.5f;
        Facing(verts, tris, sternInside, o, o + 1, o + 2, o + 3);
        int e = o + segments * 4;
        Facing(verts, tris, bowInside, e, e + 1, e + 2, e + 3);
    }

    // A quad turned to face a point inside the shape (the shell's convention before Build turns everything out).
    static void Facing(List<Vector3> verts, List<int> tris, Vector3 inside, int a, int b, int c, int e)
    {
        var n = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
        var centre = (verts[a] + verts[b] + verts[c] + verts[e]) * 0.25f;
        if (Vector3.Dot(n, centre - inside) > 0f) Quad(tris, a, e, c, b);
        else Quad(tris, a, b, c, e);
    }
}
