using System;

namespace Sea
{
    /// <summary>
    /// Lift and drag of a foil in a flow: keels, rudders, steering oars, sails. Thin-wing
    /// lift up to the stall, a flat plate's after it. A keel is what lets a boat sail across
    /// and up the wind; a boat without one slides off sideways (leeway).
    /// </summary>
    public static class Foil
    {
        /// <summary>
        /// The force of a flow <paramref name="flow"/> (the fluid's velocity relative to the foil)
        /// on a foil with chord <paramref name="chord"/> and span <paramref name="span"/> (unit vectors).
        /// </summary>
        public static Vec3 Force(Vec3 flow, Vec3 chord, Vec3 span, double area, double aspect, double stallDegrees,
            double density)
        {
            // Only the flow across the span matters.
            var f = flow - span * Vec3.Dot(flow, span);
            double speed = f.Length;
            if (speed < 1e-6 || area <= 0) return Vec3.Zero;
            var dir = f / speed;
            var normal = Vec3.Cross(span, chord).Normalized();

            // Angle of attack: the flow arriving at the leading edge, turned toward the normal.
            double alpha = Math.Atan2(-Vec3.Dot(dir, normal), -Vec3.Dot(dir, chord));
            if (alpha > Math.PI / 2) alpha -= Math.PI;
            if (alpha < -Math.PI / 2) alpha += Math.PI;
            double cl = Lift(alpha, aspect, stallDegrees * Math.PI / 180);
            double s = Math.Sin(alpha);
            double cd = 0.01 + cl * cl / (Math.PI * Math.Max(aspect, 0.3) * 0.8) + Stalled(alpha, stallDegrees) * 1.2 * s * s;

            // Lift square to the flow, in the plane across the span; drag along it.
            var liftDir = Vec3.Cross(span, dir).Normalized();
            double q = 0.5 * density * speed * speed * area;
            return liftDir * (q * cl) + dir * (q * cd);
        }

        static double Lift(double alpha, double aspect, double stall)
        {
            double slope = 2 * Math.PI / (1 + 2 / Math.Max(aspect, 0.3));
            double a = Math.Abs(alpha);
            if (a <= stall) return slope * alpha;
            // Past the stall: a flat plate, sin 2a, scaled to meet the lift at the stall.
            double peak = slope * stall;
            double plate = Math.Sin(2 * a) / Math.Sin(2 * stall) * peak;
            return Math.Sign(alpha) * Math.Min(peak, Math.Max(0, plate) * 0.8 + 0.2 * peak * Math.Cos(a));
        }

        static double Stalled(double alpha, double stallDegrees) =>
            Math.Abs(alpha) > stallDegrees * Math.PI / 180 ? 1 : 0;
    }

    /// <summary>
    /// A sail: lift and drag from the wind the boat feels (the true wind less its own motion,
    /// across the mast). Trimmed to the best drive forward each step, a crew that knows its
    /// sail. The force acts at the centre of effort, high up, so it heels the boat too.
    /// </summary>
    public sealed class Sail
    {
        const int TrimSteps = 42;
        readonly SailRules rules;

        public Sail(SailRules rules)
        {
            this.rules = rules;
        }

        /// <summary>The sail's angle off the centreline (radians, + to starboard) after the last step.</summary>
        public double Angle;
        /// <summary>The last force on the rig, as a fraction of what it takes (1 or more breaks it).</summary>
        public double Stress;
        public bool Broken;
        /// <summary>The last forward drive (N).</summary>
        public double Drive;

        /// <summary>The sail's force in boat coordinates, for apparent wind <paramref name="windLocal"/> in boat coordinates.</summary>
        public Vec3 Force(Vec3 windLocal, double airDensity, double reef)
        {
            Drive = 0;
            if (Broken || rules == null || rules.area <= 0) return Vec3.Zero;
            // The wind across the mast; the mast is the boat's up.
            var flow = new Vec3(windLocal.X, 0, windLocal.Z);
            double speed = flow.Length;
            if (speed < 1e-6) return Vec3.Zero;
            var dir = flow / speed;
            double area = rules.area * Math.Max(0, Math.Min(1, reef));
            double q = 0.5 * airDensity * speed * speed * area;
            double swing = rules.swing * Math.PI / 180;
            double closest = Math.Min(rules.closest, rules.swing) * Math.PI / 180;

            var best = Vec3.Zero;
            double bestDrive = double.NegativeInfinity;
            for (int i = 0; i < TrimSteps; i++)
            {
                // Half the steps on each side of the centreline, from closest out to swing.
                int half = TrimSteps / 2;
                double side = i < half ? -1 : 1;
                double beta = side * (closest + (swing - closest) * (i < half ? i : i - half) / (half - 1.0));
                var f = At(beta, dir, q);
                if (f.X > bestDrive + 1e-9)
                {
                    bestDrive = f.X;
                    best = f;
                    Angle = beta;
                }
            }
            Drive = best.X;
            return best;
        }

        Vec3 At(double beta, Vec3 dir, double q)
        {
            var chord = new Vec3(Math.Cos(beta), 0, Math.Sin(beta));
            double cos = Math.Abs(Vec3.Dot(chord, dir));
            double alpha = Math.Acos(Math.Min(1, cos));
            double cl = rules.liftMax * Math.Sin(2 * alpha);
            double s = Math.Sin(alpha);
            double cd = rules.dragMin + rules.dragSquare * s * s;
            var normal = new Vec3(-Math.Sin(beta), 0, Math.Cos(beta));
            if (Vec3.Dot(normal, dir) < 0) normal = -normal;
            var lift = (normal - dir * Vec3.Dot(normal, dir)).Normalized();
            return lift * (q * cl) + dir * (q * cd);
        }
    }
}
