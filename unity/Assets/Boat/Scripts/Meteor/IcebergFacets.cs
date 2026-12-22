using System.Collections.Generic;
using UnityEngine;

// An iceberg's facets as plain points (X25, IcebergShape draws them): each lump a faceted ring of ice round its place at three levels of detail (Whole within 300 m, Plain to 600 m, Block past that), its facets sorted into the ice, its cracks and what is under the sea, the spur a slab under the sea, a lump's collider the hull of its plain ring.
public static class IcebergFacets
{
    public enum Level { Whole, Plain, Block }

    public const float WholeWithin = 300f, PlainWithin = 600f;
    public const int WholeSides = 18, PlainSides = 7;

    static readonly (float y, float scale)[] WholeRings = { (-1f, 0.45f), (-0.45f, 1.08f), (-0.04f, 1.0f), (0.3f, 0.93f), (0.62f, 0.78f), (0.9f, 0.5f) };
    static readonly (float y, float scale)[] PlainRings = { (-1f, 0.5f), (-0.04f, 1.0f), (0.6f, 0.75f) };

    static Vector3 Off(Iceberg b, double along, double across, float y)
    {
        var (x, z) = b.Local(along, across);
        return new Vector3((float)x, y, (float)z);
    }

    static float Jitter(int seed, int ring, int side) => 0.84f + 0.16f * Seeded.Berg(seed, 1000 + ring * 64 + side);

    static Vector3[] Ring(Iceberg b, BergLump l, int sides, float y, float scale, int ring, float tiltAlong)
    {
        var points = new Vector3[sides];
        for (int i = 0; i < sides; i++)
        {
            double t = i * 2.0 * System.Math.PI / sides;
            float j = Jitter(l.Seed, ring, i);
            double along = l.Along + System.Math.Cos(t) * l.HalfLength * scale * j, across = l.Across + System.Math.Sin(t) * l.HalfWidth * scale * j;
            float lift = y > 0f ? (float)(System.Math.Cos(t) * tiltAlong) * y / (float)l.Top : 0f;
            points[i] = Off(b, along, across, y + lift);
        }
        return points;
    }

    static void Lump(Iceberg b, BergLump l, Level level, List<Vector3> verts, List<int>[] subs, ref int facet)
    {
        var rings = level == Level.Whole ? WholeRings : PlainRings;
        int sides = level == Level.Whole ? WholeSides : PlainSides;
        float tilt = (Seeded.Berg(l.Seed, 7) - 0.5f) * (float)l.Top * 0.3f;
        var made = new Vector3[rings.Length][];
        for (int r = 0; r < rings.Length; r++)
        {
            float y = rings[r].y < 0f ? rings[r].y * (float)l.Keel : rings[r].y * (float)l.Top;
            made[r] = Ring(b, l, sides, y, rings[r].scale, r, tilt);
        }
        for (int r = 0; r + 1 < rings.Length; r++)
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides;
                Tri(made[r][i], made[r + 1][i], made[r + 1][n], l.Seed, verts, subs, ref facet);
                Tri(made[r][i], made[r + 1][n], made[r][n], l.Seed, verts, subs, ref facet);
            }
        var apex = Off(b, l.Along + (Seeded.Berg(l.Seed, 8) - 0.5) * l.HalfLength * 0.4, l.Across + (Seeded.Berg(l.Seed, 9) - 0.5) * l.HalfWidth * 0.3, (float)l.Top);
        var foot = Off(b, l.Along, l.Across, -(float)l.Keel - 2f);
        var top = made[rings.Length - 1];
        var bottom = made[0];
        for (int i = 0; i < sides; i++)
        {
            int n = (i + 1) % sides;
            Tri(top[i], apex, top[n], l.Seed, verts, subs, ref facet);
            Tri(bottom[i], bottom[n], foot, l.Seed, verts, subs, ref facet);
        }
    }

    static void Tri(Vector3 a, Vector3 b, Vector3 c, int seed, List<Vector3> verts, List<int>[] subs, ref int facet)
    {
        float y = (a.y + b.y + c.y) / 3f;
        int sub = y < -0.6f ? 2 : Seeded.Berg(seed, 5000 + facet) < 0.17f ? 1 : 0;
        facet++;
        int at = verts.Count;
        verts.Add(a);
        verts.Add(b);
        verts.Add(c);
        subs[sub].Add(at);
        subs[sub].Add(at + 1);
        subs[sub].Add(at + 2);
    }

    static void Box(Vector3[] c, int sub, List<Vector3> verts, List<int>[] subs)
    {
        int[] faces = { 0, 1, 2, 3, 7, 6, 5, 4, 0, 4, 5, 1, 1, 5, 6, 2, 2, 6, 7, 3, 3, 7, 4, 0 };
        for (int f = 0; f < 6; f++)
        {
            var q = new[] { c[faces[f * 4]], c[faces[f * 4 + 1]], c[faces[f * 4 + 2]], c[faces[f * 4 + 3]] };
            foreach (var (i, j, k) in new[] { (0, 1, 2), (0, 2, 3), (2, 1, 0), (3, 2, 0) })
            {
                int at = verts.Count;
                verts.Add(q[i]);
                verts.Add(q[j]);
                verts.Add(q[k]);
                subs[sub].Add(at);
                subs[sub].Add(at + 1);
                subs[sub].Add(at + 2);
            }
        }
    }

    static Vector3[] Corners(Iceberg b, double fromAlong, double toAlong, double fromAcross, double toAcross, float bottom, float top) => new[]
    {
        Off(b, fromAlong, fromAcross, bottom), Off(b, toAlong, fromAcross, bottom), Off(b, toAlong, toAcross, bottom), Off(b, fromAlong, toAcross, bottom),
        Off(b, fromAlong, fromAcross, top), Off(b, toAlong, fromAcross, top), Off(b, toAlong, toAcross, top), Off(b, fromAlong, toAcross, top),
    };

    public static List<Vector3> Piece(Iceberg b, int piece, Level level, bool withSpur, List<int>[] subs)
    {
        var verts = new List<Vector3>();
        int facet = 0;
        foreach (var l in b.Lumps)
        {
            if (l.Piece != piece) continue;
            if (level == Level.Block)
                Box(Corners(b, l.Along - l.HalfLength * 0.8, l.Along + l.HalfLength * 0.8, l.Across - l.HalfWidth * 0.8, l.Across + l.HalfWidth * 0.8, -(float)l.Keel * 0.5f, (float)l.Top * 0.75f), 0, verts, subs);
            else Lump(b, l, level, verts, subs, ref facet);
        }
        if (withSpur && level != Level.Block) Box(SpurCorners(b), 2, verts, subs);
        return verts;
    }

    public static Vector3[] SpurCorners(Iceberg b)
    {
        var (from, to, across) = b.SpurPlace();
        double half = b.SpurReach * 0.5 + 3.0;
        return Corners(b, from, to, across - half, across + half, -(float)b.SpurDepth - 3f, -(float)b.SpurDepth);
    }
    public static List<Vector3> HullPoints(Iceberg b, BergLump l)
    {
        var verts = new List<Vector3>();
        foreach (var (y, scale) in PlainRings)
            verts.AddRange(Ring(b, l, PlainSides, y < 0f ? y * (float)l.Keel : y * (float)l.Top, scale, 0, 0f));
        verts.Add(Off(b, l.Along, l.Across, (float)l.Top));
        return verts;
    }

    public static List<int> HullTriangles(int points)
    {
        var tris = new List<int>();
        for (int i = 1; i + 1 < points; i++) tris.AddRange(new[] { 0, i, i + 1 });
        return tris;
    }

    public static readonly int[] SpurTriangles = { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 4, 5, 0, 5, 1, 1, 5, 6, 1, 6, 2, 2, 6, 7, 2, 7, 3, 3, 7, 4, 3, 4, 0 };

    public static List<Vector3> Growler(Iceberg b, int seed, float size, List<int>[] subs)
    {
        var l = new BergLump(0.0, 0.0, size * 0.6, size * 0.45, size * 0.35, size * 0.6, 0, seed);
        var verts = new List<Vector3>();
        int facet = 0;
        Lump(b, l, Level.Plain, verts, subs, ref facet);
        return verts;
    }

    public static Level LevelAt(float far) => far <= WholeWithin ? Level.Whole : far <= PlainWithin ? Level.Plain : Level.Block;
}
