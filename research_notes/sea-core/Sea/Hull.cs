using System;
using System.Collections.Generic;

namespace Sea
{
    /// <summary>A closed triangle mesh, outward-facing, in boat coordinates.</summary>
    public sealed class Mesh
    {
        public readonly List<Vec3> Vertices = new List<Vec3>();
        public readonly List<int> Triangles = new List<int>();

        public int TriangleCount => Triangles.Count / 3;

        /// <summary>The enclosed volume (m³): positive when the faces point out.</summary>
        public double Volume()
        {
            double v = 0;
            for (int t = 0; t < Triangles.Count; t += 3)
            {
                var a = Vertices[Triangles[t]];
                var b = Vertices[Triangles[t + 1]];
                var c = Vertices[Triangles[t + 2]];
                v += Vec3.Dot(a, Vec3.Cross(b, c)) / 6;
            }
            return v;
        }

        public void Append(Mesh other)
        {
            int start = Vertices.Count;
            Vertices.AddRange(other.Vertices);
            foreach (int i in other.Triangles) Triangles.Add(start + i);
        }
    }

    /// <summary>Builds hull meshes from their rules, so a hull's shape is data.</summary>
    public static class HullBuilder
    {
        const int Stations = 16;
        const int HalfSection = 6;

        public static Mesh Build(PieceRules p)
        {
            var at = Vec3.From(p.at);
            var m = p.kind == "box" ? Box(p.length, p.depth, p.beam) : Lofted(p);
            for (int i = 0; i < m.Vertices.Count; i++) m.Vertices[i] += at;
            return m;
        }

        /// <summary>A box centred on the origin, each face cut into a grid about <paramref name="cell"/> m apart (drag acts per triangle, so big faces need cutting).</summary>
        public static Mesh Box(double length, double height, double width, double cell = 0.5)
        {
            var m = new Mesh();
            var half = new Vec3(length / 2, height / 2, width / 2);
            // Each face: its normal axis and sign, and the two axes across it.
            int[][] faces = { new[] { 0, 1, 2 }, new[] { 1, 0, 2 }, new[] { 2, 0, 1 } };
            foreach (var f in faces)
                foreach (double sign in new[] { -1.0, 1.0 })
                    Face(m, half, f[0], f[1], f[2], sign, cell);
            return m;
        }

        static void Face(Mesh m, Vec3 half, int axis, int u, int v, double sign, double cell)
        {
            double[] h = { half.X, half.Y, half.Z };
            int nu = Math.Max(1, (int)Math.Ceiling(2 * h[u] / cell));
            int nv = Math.Max(1, (int)Math.Ceiling(2 * h[v] / cell));
            int start = m.Vertices.Count;
            for (int i = 0; i <= nu; i++)
                for (int j = 0; j <= nv; j++)
                {
                    var c = new double[3];
                    c[axis] = sign * h[axis];
                    c[u] = -h[u] + 2 * h[u] * i / nu;
                    c[v] = -h[v] + 2 * h[v] * j / nv;
                    m.Vertices.Add(new Vec3(c[0], c[1], c[2]));
                }
            for (int i = 0; i < nu; i++)
                for (int j = 0; j < nv; j++)
                {
                    int a = start + i * (nv + 1) + j;
                    Quad(m, a, a + nv + 1, a + nv + 2, a + 1, Vec3.Zero);
                }
        }

        // A hull lofted through sections: each a superellipse from the keel up to the gunwale,
        // its half beam narrowing toward the ends, the keel rising (rocker) and the gunwale
        // rising (sheer) there. The deck closes it, so the mesh is watertight: a swamped hull
        // floats only on its own material, as a real one does.
        static Mesh Lofted(PieceRules p)
        {
            var m = new Mesh();
            int ring = 2 * HalfSection + 1;
            double fullness = Math.Max(1, p.fullness);
            var axis = new Vec3[Stations + 1];
            for (int s = 0; s <= Stations; s++)
            {
                double u = -1 + 2.0 * s / Stations;
                double x = u * p.length / 2;
                double b = p.beam / 2 * Math.Max(0.04, Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(u), p.taper))));
                double top = p.sheer * u * u;
                double bottom = -p.depth * (1 - p.rocker * u * u);
                axis[s] = new Vec3(x, (top + bottom) / 2, 0);
                for (int j = -HalfSection; j <= HalfSection; j++)
                {
                    double phi = Math.PI / 2 * Math.Abs(j) / HalfSection;
                    double z = Math.Sign(j) * b * Math.Pow(Math.Sin(phi), 2 / fullness);
                    double y = top - (top - bottom) * Math.Pow(Math.Cos(phi), 2 / fullness);
                    m.Vertices.Add(new Vec3(x, y, z));
                }
            }

            for (int s = 0; s < Stations; s++)
            {
                var mid = (axis[s] + axis[s + 1]) / 2;
                int a = s * ring, b = (s + 1) * ring;
                for (int j = 0; j < ring - 1; j++)
                    Quad(m, a + j, b + j, b + j + 1, a + j + 1, mid);
                // The deck, port gunwale to starboard gunwale.
                Quad(m, a, a + ring - 1, b + ring - 1, b, mid + new Vec3(0, -p.depth, 0));
            }

            // The two ends, fanned from the middle of the section.
            foreach (int s in new[] { 0, Stations })
            {
                int centre = m.Vertices.Count;
                var c = Vec3.Zero;
                for (int j = 0; j < ring; j++) c += m.Vertices[s * ring + j];
                c /= ring;
                m.Vertices.Add(c);
                var inside = new Vec3(s == 0 ? c.X + 1 : c.X - 1, c.Y, c.Z);
                for (int j = 0; j < ring; j++)
                    Triangle(m, centre, s * ring + j, s * ring + (j + 1) % ring, inside);
            }
            return m;
        }

        static void Quad(Mesh m, int a, int b, int c, int d, Vec3 inside)
        {
            Triangle(m, a, b, c, inside);
            Triangle(m, a, c, d, inside);
        }

        // Adds a triangle facing away from a point inside the (convex) piece.
        static void Triangle(Mesh m, int a, int b, int c, Vec3 inside)
        {
            var pa = m.Vertices[a];
            var n = Vec3.Cross(m.Vertices[b] - pa, m.Vertices[c] - pa);
            if (n.LengthSq < 1e-14) return;
            var centre = (pa + m.Vertices[b] + m.Vertices[c]) / 3;
            bool outward = Vec3.Dot(n, centre - inside) >= 0;
            m.Triangles.Add(a);
            m.Triangles.Add(outward ? b : c);
            m.Triangles.Add(outward ? c : b);
        }
    }
}
