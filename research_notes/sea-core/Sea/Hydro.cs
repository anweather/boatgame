using System;

namespace Sea
{
    /// <summary>
    /// The water's push on a hull, triangle by triangle (after Jacques Kerner, "Water
    /// interaction model for boats in video games", 2015). Each triangle is cut at the
    /// water's surface; each submerged piece gets hydrostatic pressure (buoyancy, and the
    /// righting or tipping of the hull), skin friction along it, pressure drag or suction
    /// against it, and damping square to it. The shape of the hull does the work, so a hull's
    /// behaviour comes from its mesh, not from tuned numbers per boat.
    /// </summary>
    public sealed class Hydro
    {
        readonly SeaRules rules;

        public Hydro(SeaRules rules)
        {
            this.rules = rules;
        }

        /// <summary>What the last step measured.</summary>
        public double DisplacedVolume, WettedArea, DeckAwash;

        /// <summary>
        /// Applies the water and the wind to a hull whose world vertices are
        /// <paramref name="world"/>, their heights above the local surface
        /// <paramref name="above"/> (negative under water) and the water's velocity at each
        /// <paramref name="flow"/> (sampled once per vertex: a triangle uses its corners' mean).
        /// </summary>
        public void Apply(Body body, Mesh mesh, Vec3[] world, double[] above, Vec3[] flow, SeaState sea, double length)
        {
            DisplacedVolume = 0;
            WettedArea = 0;
            double rho = rules.waterDensity, g = rules.gravity;
            double speed = body.Velocity.Flat.Length;
            double reynolds = Math.Max(1e5, speed * Math.Max(length, 0.5) / rules.viscosity);
            double lg = Math.Log10(reynolds) - 2;
            double cf = 0.075 / (lg * lg);

            var poly = new Vec3[4];
            var depth = new double[4];
            var tris = mesh.Triangles;
            for (int i = 0; i < tris.Count; i += 3)
            {
                int a = tris[i], b = tris[i + 1], c = tris[i + 2];
                var pa = world[a];
                var normal = Vec3.Cross(world[b] - pa, world[c] - pa);
                double twiceArea = normal.Length;
                if (twiceArea < 1e-12) continue;
                normal /= twiceArea;

                int n = Clip(world, above, a, b, c, poly, depth);
                if (n < 3)
                {
                    Windage(body, sea, pa, world[b], world[c], normal, twiceArea / 2);
                    continue;
                }
                var water = (flow[a] + flow[b] + flow[c]) / 3;
                for (int k = 1; k < n - 1; k++)
                    Submerged(body, water, poly[0], poly[k], poly[k + 1], depth[0], depth[k], depth[k + 1],
                        normal, rho, g, cf);
            }
            WaveMaking(body, sea, length);
        }

        // The waves the hull makes as it moves: a drag against its motion through the water,
        // from its weight (what it displaces) and its Froude number.
        void WaveMaking(Body body, SeaState sea, double length)
        {
            var w = rules.hydro.waveMaking;
            if (w == null || w.coefficient <= 0 || DisplacedVolume <= 0) return;
            var v = (body.Velocity - sea.Current).Flat;
            double speed = v.Length;
            if (speed < 1e-6) return;
            double fr = speed / Math.Sqrt(rules.gravity * Math.Max(length, 0.5));
            double weight = DisplacedVolume * rules.waterDensity * rules.gravity;
            double r = w.coefficient * weight * Math.Pow(fr / w.hullSpeed, w.power);
            body.AddForce(v * (-r / speed));
        }

        // Cuts the triangle a, b, c to the part under water, as a polygon of 3 or 4 points with
        // each point's depth below the surface. Returns the point count (0 when dry).
        static int Clip(Vec3[] world, double[] above, int a, int b, int c, Vec3[] poly, double[] depth)
        {
            int n = 0;
            int[] idx = { a, b, c };
            for (int e = 0; e < 3; e++)
            {
                int i = idx[e], j = idx[(e + 1) % 3];
                double hi = above[i], hj = above[j];
                if (hi <= 0)
                {
                    poly[n] = world[i];
                    depth[n++] = -hi;
                }
                if ((hi <= 0) != (hj <= 0))
                {
                    double f = hi / (hi - hj);
                    poly[n] = world[i] + (world[j] - world[i]) * f;
                    depth[n++] = 0;
                }
            }
            return n;
        }

        void Submerged(Body body, Vec3 water, Vec3 p0, Vec3 p1, Vec3 p2, double d0, double d1, double d2,
            Vec3 normal, double rho, double g, double cf)
        {
            double area = Vec3.Cross(p1 - p0, p2 - p0).Length / 2;
            if (area < 1e-10) return;
            var centre = (p0 + p1 + p2) / 3;
            double depth = (d0 + d1 + d2) / 3;

            // Hydrostatic pressure, square to the face, at its centre of pressure: the pressure
            // grows with depth across the face, so it acts below the centroid. That shift is what
            // rights (or tips) a hull. For depths d_i at corners p_i it's sum p_i (D + d_i) / 4D.
            double sum = d0 + d1 + d2;
            if (sum > 1e-9)
            {
                var cp = (p0 * (sum + d0) + p1 * (sum + d1) + p2 * (sum + d2)) / (4 * sum);
                body.AddForceAt(normal * (-rho * g * depth * area), cp);
            }
            DisplacedVolume -= Vec3.Dot(normal, Vec3.Up) * depth * area;
            WettedArea += area;
            var f = Vec3.Zero;

            var v = body.PointVelocity(centre) - water;
            double vl = v.Length;
            if (vl > 1e-6)
            {
                var h = rules.hydro;
                double vn = Vec3.Dot(v, normal);
                double cos = vn / vl;

                // Skin friction along the face.
                var vt = v - normal * vn;
                f -= vt * (0.5 * rho * cf * area * vt.Length);

                // Pressure drag into the water, suction away from it.
                if (cos > 0)
                    f -= normal * (rho * area * h.pressure.quadratic * vl * vl * Math.Pow(cos, h.pressure.falloff));
                else
                    f += normal * (rho * area * h.suction.quadratic * vl * vl * Math.Pow(-cos, h.suction.falloff));

                // Damping square to the face: the energy a moving hull sends off as waves.
                f -= normal * (rho * area * h.normalDamping * vn);
            }

            // Eddies shed as the hull turns (rolls and pitches) through the water.
            double vr = Vec3.Dot(Vec3.Cross(body.AngularVelocity, centre - body.Position), normal);
            f -= normal * (rho * area * rules.hydro.rollDamping * Math.Abs(vr) * vr);
            body.AddForceAt(f, centre);
        }

        void Windage(Body body, SeaState sea, Vec3 p0, Vec3 p1, Vec3 p2, Vec3 normal, double area)
        {
            var centre = (p0 + p1 + p2) / 3;
            var v = body.PointVelocity(centre) - sea.Wind;
            double vl = v.Length;
            if (vl < 1e-6) return;
            double cos = Vec3.Dot(v, normal) / vl;
            if (cos <= 0) return;
            body.AddForceAt(normal * (-0.5 * rules.airDensity * rules.hydro.windage * area * vl * vl * cos), centre);
        }
    }
}
